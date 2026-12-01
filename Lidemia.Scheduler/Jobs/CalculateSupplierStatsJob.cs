// Created on 17/09/2026 21:55 by Laserson

using Lidemia.Common.BusinessLogic.Services.Data.Abstract;
using Lidemia.Core;
using Lidemia.DataAccess.Repository.Abstract;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Lidemia.Scheduler.Jobs;

public class CalculateSupplierStatsJob : BackgroundService
{
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly ILogger<CalculateSupplierStatsJob> logger;

    public CalculateSupplierStatsJob(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CalculateSupplierStatsJob> logger)
    {
        this.serviceScopeFactory = serviceScopeFactory;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Constants.Delays.OneMinute);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var dict = new Dictionary<long, (int TotalOrders, int TotalProducts, double AverageRate)>();

            await using var scope = this.serviceScopeFactory.CreateAsyncScope();
            var orderService = scope.ServiceProvider.GetRequiredService<ISupplierOrderService>();
            var stats = await orderService.GetSuppliersOrdersStats(stoppingToken);
            var supplierStatsRepo = scope.ServiceProvider.GetRequiredService<ISupplierStatsRepository>();
            

        }
    }
}