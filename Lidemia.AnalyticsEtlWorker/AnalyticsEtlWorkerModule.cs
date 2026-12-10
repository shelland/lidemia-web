// Created on 09/12/2026 11:57 by Laserson

using Lidemia.AnalyticsDataAccess;
using Lidemia.AnalyticsEtlWorker.Logic.Jobs;
using Lidemia.DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lidemia.AnalyticsEtlWorker;

public static class AnalyticsEtlWorkerModule
{
    public static IServiceCollection AddAnalyticsModule(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddDataAccessModule(configuration);
        service.AddAnalyticsDataAccessModule(configuration);

        service.AddHostedService<RecalculateProductOrderStatsWorker>();

        return service;
    }
}