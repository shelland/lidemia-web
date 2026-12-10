// Created on 01/09/2026 16:34 by Laserson

using Lidemia.Core.Extensions;
using Lidemia.DataAccess.Common;
using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Common.Logic.Interceptors;
using Lidemia.DataAccess.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Scrutor;

namespace Lidemia.DataAccess;

public static class DataAccessModule
{
    public static IServiceCollection AddDataAccessModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Main").NotNull();
        services.AddDbContext<LidemiaDbContext>((sp, x) => x.ConfigureDbContext(connectionString, LidemiaDbContext.Logger, sp));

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

        var slowQueryTimeout = TimeSpan.FromMilliseconds(500);

        services.AddSingleton<SlowQueriesInterceptor>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<SlowQueriesInterceptor>>();
            return new SlowQueriesInterceptor(logger, slowQueryTimeout);
        });

        return services;
    }
}

public interface IDataAccessModule;