using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Npgsql;
using StackExchange.Redis;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
namespace MovieAPI.ServiceDefaults;

public static class Extensions
{
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        var postgresConn = builder.Configuration.GetConnectionString("PostgreSql");
        var redisConn = builder.Configuration.GetConnectionString("Redis");
        var azureBusConn = builder.Configuration.GetConnectionString("AzureBus");

        // Temel Aspire servisleri - Sadece bağlantı bilgisi varsa ekle
        if (!string.IsNullOrEmpty(postgresConn))
            builder.AddNpgsqlDataSource("PostgreSql");
            
        if (!string.IsNullOrEmpty(redisConn))
            builder.AddRedisClient("Redis");

        if (!string.IsNullOrEmpty(azureBusConn))
            builder.AddAzureServiceBusClient("AzureBus");

        // APP INSIGHTS - DOĞRU KULLANIM
        var appInsightsConnection = builder.Configuration.GetConnectionString("appinsights")
            ?? builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

        if (!string.IsNullOrEmpty(appInsightsConnection))
        {
            // 🔥 ARTIK ÇALIŞACAK - Azure.Monitor.OpenTelemetry.AspNetCore paketinden geliyor
            builder.Services.AddOpenTelemetry()
                .UseAzureMonitor(options =>
                {
                    options.ConnectionString = appInsightsConnection;
                });
        }

        // Health Checks
        var healthChecks = builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy());

        if (!string.IsNullOrEmpty(postgresConn))
            healthChecks.AddNpgSql(postgresConn);

        if (!string.IsNullOrEmpty(redisConn))
            healthChecks.AddRedis(redisConn);

        if (!string.IsNullOrEmpty(azureBusConn))
            healthChecks.AddAzureServiceBusQueue(azureBusConn, "moviequeue");

        return builder;
    }
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        // Health check endpoint'i
        app.MapHealthChecks("/health");

        // Opsiyonel: Diğer default endpoint'ler
        app.MapGet("/", () => "MovieAPI is running!");

        return app;
    }
}
