using FluentValidation;
using Lidemia.Common;
using Lidemia.Common.Logic.Bus;
using Lidemia.Common.Logic.Logging;
using Lidemia.Core;
using Lidemia.Core.Extensions;
using Lidemia.Core.Models.Configuration;
using Lidemia.Hubs;
using Lidemia.Logic;
using Lidemia.Logic.Extensions;
using Lidemia.ServiceDefaults;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Net;

namespace Lidemia;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        builder.Configuration.AddEnvironmentVariables();

        builder.Services.Configure<AppIdSettings>(builder.Configuration.GetSection("AppId"));
        builder.Services.Configure<RecaptchaSettingsModel>(builder.Configuration.GetSection("Integrations:Recaptcha"));
        builder.Services.Configure<LocalServicesSettingsModel>(builder.Configuration.GetSection("LocalServices"));
        builder.Services.Configure<ApplicationSettingsModel>(builder.Configuration.GetSection("Application"));
        builder.Services.Configure<IntegrationsSettingsModel>(builder.Configuration.GetSection("Integrations"));
        builder.Services.Configure<StorageSettingsModel>(builder.Configuration.GetSection("Storage"));

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownProxies.Clear();
            options.KnownProxies.Add(IPAddress.Parse("172.18.0.1"));
        });

        builder.Services
            .AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration.GetValue<string>("Application:EncryptionKeysDirectory").NotNull()))
            .SetApplicationName(Constants.AppName);

        // Add services to the container.
        builder.Services.AddControllersWithViews()
            .AddJson()
            .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix);

        builder.Services.RegisterLogging(builder.Configuration);
        builder.Services.RegisterAuth(builder.Configuration);
        builder.Services.RegisterLocalization();

        builder.Services.AddHealthChecks().AddCheck<DbHealthCheck>("DbHealth");

        builder.Logging.AddOpenTelemetry(options =>
        {
            options
                .SetResourceBuilder(
                    ResourceBuilder.CreateDefault()
                        .AddService("lidemia-web-ui"))
                /*.AddConsoleExporter()*/;
        });

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("lidemia-web-ui"))
            .WithTracing(tracing => tracing
                    .AddAspNetCoreInstrumentation().AddSource("Lidemia.Orders")
                /*.AddConsoleExporter()*/)
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    // .AddConsoleExporter()
                    .AddPrometheusExporter().AddMeter("Microsoft.AspNetCore.Hosting",
                        "Microsoft.AspNetCore.Server.Kestrel");
            });


        builder.Services.AddProfiler();
        builder.Services.RegisterModules(builder.Configuration);

        builder.Services.AddSignalR();

        builder.Services.AddValidatorsFromAssembly(typeof(ICommonModule).Assembly);
        builder.Services.RegisterBus(builder.Configuration);

        builder.Services.AddBundles();

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddRateLimiting();

        var appId = builder.Configuration.GetSection("AppId").Get<AppIdSettings>().NotNull();
        
        builder.Services.AddStackExchangeRedisCache(opts =>
        {
            opts.InstanceName = appId.ToString();
            opts.Configuration = builder.Configuration["LocalServices:Redis:ConnectionString"];
        });

        var dbContextTypes = builder
            .Services
            .Where(sd => sd.ServiceType.IsSubclassOf(typeof(DbContext)) && !sd.ServiceType.IsAbstract)
            .Select(sd => sd.ServiceType)
            .Distinct()
            .ToList();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            // app.UseExceptionHandler("/Home/Error");
        }

        app.UseMiniProfiler();

        app.MapDefaultEndpoints();
        app.UseStaticFiles();
        app.UseWhen(x => !x.Request.Path.StartsWithSegments("/metrics"), x => x.UseMiddleware<CorrelationIdMiddleware>());
        app.UseRateLimiter();
        app.MapControllers();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRequestLocalization();

        // app.MapStaticAssets().DisableHttpMetrics();
        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.MapHub<DirectChatHub>("/hubs/direct");

        app.MapPrometheusScrapingEndpoint().DisableHttpMetrics();
        app.MapHealthChecks("/healthz").DisableHttpMetrics();

        app.AddBundles();

        await app.Services.GetRequiredService<InMemoryDictionaries>().Init();
        
        await app.RunMigrations(dbContextTypes);
        await app.RunAsync();
    }
}