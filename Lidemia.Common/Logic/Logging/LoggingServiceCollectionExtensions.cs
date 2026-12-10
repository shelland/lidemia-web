// Created on 29/11/2021 22:12 by Andrey Laserson

using Lidemia.Core.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Filters;
using Serilog.Sinks.OpenSearch;
using Serilog.Sinks.SystemConsole.Themes;

namespace Lidemia.Common.Logic.Logging;

public static class LoggingServiceCollectionExtensions
{
    public static void RegisterLogging(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        const string outputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}][{SourceContext}] {Message:lj}{NewLine}{Exception}";

        var openSearchUrl = configuration["LocalServices:OpenSearch:Url"].NotNull();

        var appName = configuration["AppId:AppName"];
        var appEnv = configuration["AppId:Environment"];

        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.With<CorrelationIdEnricher>()
            .WriteTo.Console(outputTemplate: outputTemplate, theme: AnsiConsoleTheme.Code)
            .WriteTo.OpenSearch(new OpenSearchSinkOptions(new Uri(openSearchUrl))
            {
                IndexFormat = $"logs-{appName}-{appEnv}-{{0:yyyy.MM.dd}}",
                AutoRegisterTemplate = true,
            })
            .Filter.ByExcluding(Matching.FromSource("Microsoft"))
            .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore"))
            .Filter.ByExcluding(Matching.FromSource("System"))
            .CreateLogger();

        serviceCollection.AddLogging(cfg =>
        {
            cfg.ClearProviders();
            cfg.AddSerilog(logger);
        });
    }
}