// Created on 28/02/2023 19:15 by shell

using Lidemia.Core.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Lidemia.Logic.Extensions;

public static class DbContextExtensions
{
    public static async Task RunMigrations(this WebApplication app, IEnumerable<Type> dbContextTypes)
    {
        await using var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateAsyncScope();

        foreach (var contextType in dbContextTypes)
        {
            var context = (DbContext)scope.ServiceProvider.GetService(contextType).NotNull();
            await context.Database.MigrateAsync();
        }
    }
}