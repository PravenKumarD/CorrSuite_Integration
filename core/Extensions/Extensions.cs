
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using corr.transact.dbcontext;
using corr.integration.common;
using corr.integration.context;
using corr.ctidb.dbcontext;

namespace eps.radius.core.Extensions;

public static class ServiceExtensions
{
    public static void AddAppCoreServices(this IHostApplicationBuilder builder, IConfiguration configuration)
    {
        builder.Services.AddDbContext<CorrTransactDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString(Constants.DB_CONNECTION_STRING_NAME));
            //options.UseInternalServiceProvider(serviceProvider);
        });

        builder.Services.AddDbContext<CorrTransactReadonlyDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString(Constants.DB_CONNECTION_STRING_NAME));
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        builder.Services.AddDbContext<CorrDataDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString(Constants.DB_CONNECTION_BIZ_DB));
            //options.UseInternalServiceProvider(serviceProvider);
        });

        // Integration DB context
        //builder.Services.AddDbContext<IntgDbContext>((serviceProvider, options) =>
        //{
        //    options.UseNpgsql(configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB));
        //});

        builder.Services.AddDbContext<IntgDbContext>((serviceProvider, options) =>
        {
            string sqlConnStr = configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_SQL);
            if (!string.IsNullOrEmpty(sqlConnStr))
            {
                options.UseSqlServer(configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_SQL));
            }
            else
            {
                options.UseNpgsql(configuration.GetConnectionString(Constants.DB_CONNECTION_INTG_DB_PG));
            }
        });
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
    }
}