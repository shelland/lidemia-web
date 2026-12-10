// Created on 02/09/2026 21:20 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Lidemia.AnalyticsDataAccess.Context;

public class LidemiaDbContextFactory : IDesignTimeDbContextFactory<LidemiaAnalyticsDbContext>
{
    public LidemiaAnalyticsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LidemiaAnalyticsDbContext>();
        const string connectionString = "Host=127.0.0.1;Port=5432;Database=lidemia-dev;Username=postgres;Password=postgres";

        optionsBuilder.ConfigureDbContext(connectionString, LidemiaAnalyticsDbContext.Logger, null);
        return new LidemiaAnalyticsDbContext(optionsBuilder.Options);
    }
}