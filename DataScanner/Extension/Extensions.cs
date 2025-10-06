using System.Data;
using System.Data.SqlClient;
using corr.integration.core.repo;
using corr.integration.exporthandler;
using corr.integration.handler.factory;
using corr.integration.importhandler;
using eps.radius.common.Interface;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace corr.integration.datascanner.Extensions;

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

    public static void AddOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOpenTelemetry()
        .WithMetrics(configure =>
        {
            configure.AddPrometheusExporter();
            configure.AddMeter("Microsoft.AspNetCore.Hosting",
                         "Microsoft.AspNetCore.Server.Kestrel",
                         "Microsoft.AspNetCore.Routing",
                         "Microsoft.AspNetCore.Diagnostics",
                         "System.Net.Http",
                         "CustomMetrics");
            configure.AddView("http.server.request.duration",
                new ExplicitBucketHistogramConfiguration
                {
                    Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
                       0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
                });
            configure.AddView("http.server.active_requests",
            new ExplicitBucketHistogramConfiguration
            {
                Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
                       0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
            });
            configure.AddView("aspnetcore.routing.match_attempts",
            new ExplicitBucketHistogramConfiguration
            {
                Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
                       0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
            });
            configure.AddView("aspnetcore.diagnostics.exceptions",
           new ExplicitBucketHistogramConfiguration
           {
               Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
                       0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
           });
        })
        .WithTracing(cfg =>
        {
            cfg.AddAspNetCoreInstrumentation().
            AddHttpClientInstrumentation();
        });

        builder.Services.AddMetrics();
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
        
    }

    public static void InitializeExportHandlers(this IServiceCollection services)
    {
        var exportHandlerFactory = ExportHandlerFactory.Instance;
        Type dataExportHandlers = typeof(IEventHandler);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => dataExportHandlers.IsAssignableFrom(p) && !p.IsInterface).Select(s => new
            {
                Service = s.GetInterface($"I{s.Name}"),
                Implementation = s
            }).Where(x => x.Service != null);

        foreach (var type in types)
        {
            if (dataExportHandlers.IsAssignableFrom(type.Service))
            {
                services.AddSingleton(type.Service, type.Implementation);
                exportHandlerFactory.Register(type.Service);
            }
        }
    }

    public static void InitializeImportHandlers(this IServiceCollection services)
    {
        var importHandlerFactory = ImportHandlerFactory.Instance;
        Type dataImportHandlers = typeof(IImportEventHandler);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => dataImportHandlers.IsAssignableFrom(p) && !p.IsInterface).Select(s => new
            {
                Service = s.GetInterface($"I{s.Name}"),
                Implementation = s
            }).Where(x => x.Service != null);

        foreach (var type in types)
        {
            if (dataImportHandlers.IsAssignableFrom(type.Service))
            {
                services.AddSingleton(type.Service, type.Implementation);
                importHandlerFactory.Register(type.Service);
            }
        }
    }
}