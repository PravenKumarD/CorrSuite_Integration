using System.Reflection;
using System.Runtime.InteropServices;
using app.logging.common;
using corr.integration.background.service;
using corr.integration.common;
using corr.integration.common.interceptor;
using corr.integration.core.handler;
using corr.integration.core.repo;
using corr.integration.daolayer;
using corr.integration.datascanner.Extensions;
using corr.integration.domain;
using corr.integration.metrics.counters;
using corr.integration.msgdispatcher.handler;
using eps.radius.core.config;
using eps.radius.core.Extensions;
using Serilog;

namespace corr.integration.datascanner;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        Log.Information("Starting DataScanner application...");

        var configuration = builder.Configuration;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            builder.Host.UseWindowsService();
        }
        // string? DBConnectionString = configuration.GetConnectionString(Constants.DB_CONNECTION_STRING_NAME);
        // if (string.IsNullOrEmpty(DBConnectionString)) {
        //     throw new Exception($"Connection string '{Constants.DB_CONNECTION_STRING_NAME}' not found in configuration.");
        // }
        string dbType = SupportedDbTypes.DB_TYPE_SQL;
        string? IntgDbString = configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_SQL);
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
            if (loaded)
            {
                if (configManager.IsConfifured())
                {
                    configManager.SetConfiguration(builder.Configuration);
                    configured = true;
                }
                else
                {
                    // Wait for 5 second and try again
                    Console.WriteLine("Waiting for configuration to be done...");
                    Thread.Sleep(5000);
                }
            }
            else
            {
                Console.WriteLine("Failed to load configuration. Retrying...");
                // Wait for 5 second and try again
                Thread.Sleep(5000);
            }
        } while (!configured);

        string logLevel = configManager.GetConfig("LogLevel") ?? "Information";
        bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        SerilogConfig.Configure("DataScanner", logLevel, isWindows);
        builder.Host.UseSerilog(Log.Logger);
        SerilogConfig.LogTestMessages();

        // Add Version to DB
        SaveVersions(configManager, builder);

        // Add Background Services
        builder.Services.AddHostedService<CorrDataScanner>();
        builder.Services.AddHostedService<CorrBulkDataScanner>();
        builder.Services.AddHostedService<CorrImportDataScanner>();
        
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

        builder.AddSwagger();
        builder.Services.AddEndpointsApiExplorer();

        builder.AddOpenTelemetry();
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        builder.Services.AddHttpContextAccessor();
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.AddApplicationServices();
        builder.InitializeDapper();
        builder.AddAppCoreServices(configuration);

        builder.Services.AddSingleton<ICommonMetricService, CommonMetricService>();
        builder.Services.AddScoped<IMessageDispatcher, MessageDispatcher>();
        builder.Services.AddScoped<IBoardGradeRepo, BoardGradeRepo>();
        builder.Services.AddScoped<IMachineDao, MachineDao>();
        builder.Services.AddScoped(typeof(IAutomator<>), typeof(Automator<>));
        builder.Services.AddScoped<IAcknowledgeHandlerContext, AcknowledgeHandlerContext>();
        builder.Services.AddSingleton<IAcknowledgeHandlerContextAccessor, AcknowledgeHandlerContextAccessor>();
        builder.Services.AddSingleton<IImportAcknowledgeHandlerContext, ImportAcknowledgeHandlerContext>();
        builder.Services.AddSingleton<IImportAcknowledgeHandlerContextAccessor, ImportAcknowledgeHandlerContextAccessor>();
        
        builder.Services.InitializeExportHandlers();
        builder.Services.InitializeImportHandlers();
        
        builder.Services.AddHttpClient("automator", client =>
        {
            client.BaseAddress = new Uri(configuration.GetValue<string>("Automator:Server"));
            client.Timeout = TimeSpan.FromMilliseconds(double.Parse(configuration["Automator:DefaultTimeout"] ?? "60000"));
            string? apiKey = configuration["Automator:ApiKey"];
            if (!string.IsNullOrEmpty(apiKey))
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + configuration["Automator:ApiKey"]);
            }
        });

        var app = builder.Build();

        // app.UseMiddleware<AuthMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.MapPrometheusScrapingEndpoint();
        app.UseOpenTelemetryPrometheusScrapingEndpoint();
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
                configManager.SaveVersion(ModuleNames.MODULE_DATA_SCANNER, value);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in saving version to DB: " + ex.Message);
            }
        }    
    }
}