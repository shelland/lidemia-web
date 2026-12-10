// Created on 08/12/2026 13:34 by Laserson

using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Lidemia.AnalyticsDataAccess.Context;

public partial class LidemiaAnalyticsDbContext : DbContext
{
    public LidemiaAnalyticsDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        OnModelCreatingPartial(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}