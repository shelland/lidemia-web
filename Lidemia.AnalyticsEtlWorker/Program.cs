using Lidemia.Common;
using Lidemia.Common.Logic.Logging;
using Microsoft.Extensions.Hosting;

namespace Lidemia.AnalyticsEtlWorker;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.RegisterLogging(builder.Configuration);
        builder.Services.AddAnalyticsModule(builder.Configuration);
        builder.Services.AddCommonModule();

        using var app = builder.Build();
        await app.RunAsync();
    }
}