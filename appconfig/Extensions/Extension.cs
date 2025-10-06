using System.Data;
using System.Data.SqlClient;
using eps.radius.common.Interface;
using corr.integration.core.repo;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace corr.integration.appconfig.Extensions;

internal static class Extensions {

    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        RegisterServices(builder.Services);
    }
    private static void RegisterServices(IServiceCollection services)
    {
        // Define types that need matching
        Type scopedService = typeof(IScopedService);
        Type singletonService = typeof(ISingletonService);
        Type transientService = typeof(ITransientService);

        var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => scopedService.IsAssignableFrom(p) || transientService.IsAssignableFrom(p) || singletonService.IsAssignableFrom(p) && !p.IsInterface).Select(s => new
                {
                    Service = s.GetInterface($"I{s.Name}"),
                    Implementation = s
                }).Where(x => x.Service != null);

        foreach (var type in types)
        {
            if (scopedService.IsAssignableFrom(type.Service))
            {
                services.AddScoped(type.Service, type.Implementation);
            }

            if (transientService.IsAssignableFrom(type.Service))
            {
                services.AddTransient(type.Service, type.Implementation);
            }

            if (singletonService.IsAssignableFrom(type.Service))
            {
                services.AddSingleton(type.Service, type.Implementation);
            }
        }
    }
    public static void AddSwagger(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSwaggerGen(c =>
        {
            c.SchemaGeneratorOptions = new SchemaGeneratorOptions {SchemaIdSelector = type => type.FullName};
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "CTI Integration API", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Name = "Authorization",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement()
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                    new List<string>()
                }
            });
        });
    }

    public static void InitializeDapper(this WebApplicationBuilder builder)
    {
        
        builder.Services.AddTransient<ICorrBizDBConnection>(sp =>
            new CorrCustomDbConnection(builder.Configuration.GetConnectionString("CorrBizDBConnectionString") ?? string.Empty));
            
        var connectionString = builder.Configuration.GetConnectionString("CorrDBConnectionString");
        if (!string.IsNullOrEmpty(connectionString))
        {
            builder.Services.AddTransient<ICorrTransDBConnection>(sp =>
             new CorrCustomDbConnection(connectionString));
        }
        // builder.Services.AddTransient<IDbConnection>(sp =>
        //     new SqlConnection(builder.Configuration.GetConnectionString("CorrBizDBConnectionString")));
    }
}