using Microsoft.Extensions.Logging;

namespace YamiWaffle.Unity.Serilog.Logging
{
    /// <summary>Checks which Microsoft logging levels a logger accepts.</summary>
    public static class ILoggerExtensions
    {
        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Trace"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Trace events are enabled.</returns>
        public static bool IsTraceEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Trace);
        }

        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Debug"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Debug events are enabled.</returns>
        public static bool IsDebugEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Debug);
        }

        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Information"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Information events are enabled.</returns>
        public static bool IsInformationEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Information);
        }

        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Warning"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Warning events are enabled.</returns>
        public static bool IsWarningEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Warning);
        }

        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Error"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Error events are enabled.</returns>
        public static bool IsErrorEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Error);
        }

        /// <summary>Checks whether the logger accepts <see cref="LogLevel.Critical"/> events.</summary>
        /// <param name="logger">The logger to query.</param>
        /// <returns>True if Critical events are enabled.</returns>
        public static bool IsCriticalEnabled(this ILogger logger)
        {
            return logger.IsEnabled(LogLevel.Critical);
        }
    }
}
