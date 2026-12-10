// Created on 08/12/2026 13:32 by Laserson

using Lidemia.AnalyticsDataAccess.Context;
using Lidemia.Core.Extensions;
using Lidemia.DataAccess.Common;
using Lidemia.DataAccess.Common.Extensions;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace Lidemia.AnalyticsDataAccess;

public static class AnalyticsDataAccessModule
{
    public static IServiceCollection AddAnalyticsDataAccessModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AnalyticsMain").NotNull();
        services.AddDbContext<LidemiaAnalyticsDbContext>((sp, x) =>
        {
            x.ConfigureWarnings(w => w.Ignore(RelationalEventId.MigrationsNotFound));
            x.ConfigureDbContext(connectionString, LidemiaAnalyticsDbContext.Logger, sp);
        });

        services.Scan(x =>
        {
            x.FromAssemblyOf<IDataAccessModule>()
                .AddClasses()
                .UsingAttributes();

            x.FromAssemblyOf<IDataAccessCommon>()
                .AddClasses()
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .UsingAttributes();
        });

        return services;
    }
}

public interface IDataAccessModule;