using System.Runtime.InteropServices;
using app.logging.common;
using corr.integration.appconfig.Extensions;
using corr.integration.common;
using corr.integration.core.handler;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.intg.handler;
using eps.radius.core.config;
using eps.radius.core.Extensions;
using Microsoft.Extensions.FileProviders;
using Serilog;

namespace corr.integration.config;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var configuration = builder.Configuration;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            builder.Host.UseWindowsService();
        }

        string? IntgDbString = configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_SQL);
        string dbType = SupportedDbTypes.DB_TYPE_SQL;
        if (string.IsNullOrEmpty(IntgDbString))
        {
            IntgDbString = configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_PG);
            dbType = SupportedDbTypes.DB_TYPE_PG;
        }
        if (string.IsNullOrEmpty(IntgDbString))
        {
            throw new Exception($"Connection string '{Constants.DB_CONNECTION_INTG_DB_PG}' not found in configuration.");
        }

        bool configured = false;
        ConfigManager configManager = new ConfigManager(IntgDbString, dbType);
        do
        {
            bool loaded = configManager.LoadConfig();
            if (!loaded)
            {
                Console.WriteLine("Failed to load configuration. Retrying...");
                // Wait for 5 seconds and try again
                Thread.Sleep(5000);
            }
            else
            {
                configured = true;
            }
        } while (!configured);
        
        string logLevel = configManager.GetConfig("LogLevel") ?? "Information";
        bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        SerilogConfig.Configure("AppConfig", logLevel, isWindows);
        builder.Host.UseSerilog(Log.Logger);
        SerilogConfig.LogTestMessages();

        SaveVersions(configManager, builder);

        // string text = File.ReadAllText("../version.txt");
        try
        {
            string exePath = builder.Environment.WebRootPath;
            Log.Information("Exe Location is " + exePath);
        }
        catch (Exception ex)
        {
            Log.Error(ex.ToString());
        }
        Log.Information("Current Directory is " + Directory.GetCurrentDirectory());

        // ConfigManager configManager = new ConfigManager(IntgDbString);
        // configManager.SetConfiguration(builder.Configuration);
        builder.AddAppCoreServices(configuration);
        builder.Services.AddScoped<IConfigHandler, ConfigHandler>();
        builder.Services.AddScoped<IAppConfigRepo, AppConfigRepo>();
        builder.Services.AddScoped<IEventListenerRepo, EventListenerRepo>();
        builder.Services.AddScoped<IEventListenerHandler, EventListenerHandler>();
        builder.Services.AddScoped<IImportEventListenerHandler, ImportEventListenerHandler>();
        builder.Services.AddScoped<IImportEventListenerRepo, ImportEventListenerRepo>();
        builder.Services.AddScoped<ITopicMapRepo, TopicMapRepo>();
        builder.Services.AddScoped<ITopicMapHandler, TopicMapHandler>();
        builder.Services.AddScoped<IAcknowledgeHandlerContext, AcknowledgeHandlerContext>();
        builder.Services.AddScoped<IAppVersionRepo, AppVersionRepo>();
        builder.Services.AddScoped<ILogHandler, LogHandler>();


        builder.InitializeDapper();

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

        builder.AddSwagger();

        var app = builder.Build();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("Root is -----");
            //app.UseDefaultFiles(new DefaultFilesOptions
            //{
            //    FileProvider = new PhysicalFileProvider(
            //        Path.Combine(builder.Environment.WebRootPath ?? "wwwroot", "browser")),
            //    RequestPath = ""
            //});

            //app.UseStaticFiles(new StaticFileOptions
            //{
            //    FileProvider = new PhysicalFileProvider(
            //        Path.Combine(builder.Environment.WebRootPath ?? "wwwroot", "browser")),
            //    RequestPath = ""
            //});
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.MapControllers();
        app.Run();
    }

    private static void SaveVersions(ConfigManager configManager, WebApplicationBuilder builder)
    {
        string envVariableName = Constants.APP_VERSION_ENV_VARIABLE;
        string? value = Environment.GetEnvironmentVariable(envVariableName);
        Console.WriteLine("Version: " + value);
        // If Version is null, then look for the version.txt file.
        if (string.IsNullOrEmpty(value))
        {
            string versionFilePath = Path.Combine(builder.Environment.WebRootPath ?? "bin/Debug", "../../version.txt");
            if (File.Exists(versionFilePath))
            {
                string versionText = File.ReadAllText(versionFilePath);
                // Parse and get the version value. appversion=v12.1.1
                Console.WriteLine("Version File Content is " + versionText);
                if (!string.IsNullOrEmpty(versionText))
                {
                    string[] vers = versionText.Split("=");
                    if (vers.Length > 1)
                    {
                        value = vers[1].Trim();
                    }
                }
                else
                {
                    Console.WriteLine("Version could not be retrieved");
                }
            }
            else
            {
                Console.WriteLine("Version file not found at " + versionFilePath);
            }
        }
        Console.WriteLine("Version retrieved is " + value);
        if (!string.IsNullOrEmpty(value))
        {
            try
            {
                configManager.SaveVersion(ModuleNames.MODULE_CONFIG_APP, value);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in saving version to DB: " + ex.Message);
            }
        }    
    }
}