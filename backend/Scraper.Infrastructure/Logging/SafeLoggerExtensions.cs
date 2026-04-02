using Microsoft.Extensions.Logging;

namespace Scraper.Infrastructure.Logging;

public static class SafeLoggerExtensions
{
    public static void LogInformationSafe(this ILogger logger, string message, params object?[] args)
    {
        TryLog(() => logger.LogInformation(message, args));
    }

    public static void LogWarningSafe(this ILogger logger, string message, params object?[] args)
    {
        TryLog(() => logger.LogWarning(message, args));
    }

    public static void LogWarningSafe(this ILogger logger, Exception exception, string message, params object?[] args)
    {
        TryLog(() => logger.LogWarning(exception, message, args));
    }

    public static void LogErrorSafe(this ILogger logger, Exception exception, string message, params object?[] args)
    {
        TryLog(() => logger.LogError(exception, message, args));
    }

    private static void TryLog(Action logAction)
    {
        try
        {
            logAction();
        }
        catch
        {
            // Logging should never destabilize local worker execution.
        }
    }
}
