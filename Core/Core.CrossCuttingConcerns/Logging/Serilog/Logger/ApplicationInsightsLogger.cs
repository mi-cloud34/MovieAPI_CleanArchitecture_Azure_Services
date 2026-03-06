using Core.CrossCuttingConcerns.Logging.Serilog.ConfigurationModels;
using Core.CrossCuttingConcerns.Logging.Serilog.Messages;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Sinks.ApplicationInsights.TelemetryConverters;

namespace Core.CrossCuttingConcerns.Logging.Serilog.Logger;

public class ApplicationInsightsLogger : LoggerServiceBase
{
    public ApplicationInsightsLogger(IConfiguration configuration)
    {
        var logConfig = configuration
            .GetSection("ApplicationInsights")
            .Get<ApplicationInsightsLogConfiguration>()
            ?? throw new Exception(SerilogMessages.NullOptionsMessage);

        Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.ApplicationInsights(
                logConfig.ConnectionString,
                new TraceTelemetryConverter()
            )
            .CreateLogger();
    }
}
