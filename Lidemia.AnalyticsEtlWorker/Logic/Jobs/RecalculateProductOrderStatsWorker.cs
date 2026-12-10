// Created on 09/12/2026 11:56 by Laserson

using Lidemia.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Lidemia.AnalyticsEtlWorker.Logic.Jobs;

public class RecalculateProductOrderStatsWorker : BackgroundService
{
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly ILogger<RecalculateProductOrderStatsWorker> logger;

    public RecalculateProductOrderStatsWorker(IServiceScopeFactory serviceScopeFactory, ILogger<RecalculateProductOrderStatsWorker> logger)
    {
        this.serviceScopeFactory = serviceScopeFactory;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Constants.Delays.OneHour);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var scope = this.serviceScopeFactory.CreateAsyncScope();
        }
    }
}