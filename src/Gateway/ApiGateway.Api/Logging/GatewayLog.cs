namespace ApiGateway.Api.Logging;

internal static partial class GatewayLog
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Wrote {RouteCount} routes to {RuntimeConfigPath}")]
    public static partial void RuntimeConfigurationWritten(ILogger logger, int routeCount, string runtimeConfigPath);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Database initialization is disabled.")]
    public static partial void DatabaseInitializationDisabled(ILogger logger);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Error, Message = "Unhandled error. CorrelationId: {CorrelationId}")]
    public static partial void UnhandledError(ILogger logger, Exception exception, string correlationId);
}

