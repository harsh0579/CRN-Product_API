using Serilog;

namespace CRN.ProductApi.Infrastructure.Logging;

/// <summary>
/// Central place for structured-logging setup, kept out of Program.cs so logging
/// configuration lives in the Infrastructure layer rather than the composition root.
/// </summary>
public static class SerilogConfigurator
{
    public static LoggerConfiguration Configure(LoggerConfiguration configuration)
    {
        return configuration
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .WriteTo.Console();
    }
}
