// Created on 20/11/2021 17:02 by Andrey Laserson

using Lidemia.DataAccess.Common.Logic.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Lidemia.DataAccess.Common.Extensions;

public static class DbContextOptionsBuilderExtensions
{
    public static void ConfigureDbContext(this DbContextOptionsBuilder builder, string connectionString, ILoggerFactory loggerFactory, IServiceProvider? sp)
    {
        builder.EnableSensitiveDataLogging();
        builder.EnableDetailedErrors();

        var dataBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataBuilder.EnableDynamicJson();
        dataBuilder.EnableParameterLogging();
        var dataSource = dataBuilder.Build();

        var optionsBuilder = builder.UseNpgsql(dataSource, db =>
            {
                //db.MigrationsAssembly(Assembly.GetCallingAssembly().FullName);
                db.UseNetTopologySuite(geographyAsDefault: true);
                db.EnableRetryOnFailure(3);
            })
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .UseSnakeCaseNamingConvention()
            .UseLoggerFactory(loggerFactory);

        if (sp == null)
        {
            return;
        }

        var slowQueryInterceptor = sp.GetRequiredService<SlowQueriesInterceptor>();
        optionsBuilder.AddInterceptors(slowQueryInterceptor);
    }
}