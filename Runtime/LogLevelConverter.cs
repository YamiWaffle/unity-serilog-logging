using System;
using Microsoft.Extensions.Logging;
using Serilog.Events;

namespace YamiWaffle.Unity.Serilog.Logging
{
    /// <summary>
    /// Converts between <see cref="Microsoft.Extensions.Logging.LogLevel"/> and <see cref="LogEventLevel"/>.
    /// </summary>
    internal static class LogLevelConverter
    {
        /// <summary>
        /// Convert <see cref="Microsoft.Extensions.Logging.LogLevel"/> to <see cref="LogEventLevel"/>.
        /// </summary>
        /// <param name="level">The Microsoft level to convert.</param>
        /// <returns>The corresponding Serilog level.</returns>
        /// <exception cref="NotSupportedException">The level is LogLevel.None or undefined.</exception>
        public static LogEventLevel MicrosoftLogLevel2SerilogLogLevel(LogLevel level)
        {
            return level switch
            {
                LogLevel.Trace => LogEventLevel.Verbose,
                LogLevel.Debug => LogEventLevel.Debug,
                LogLevel.Information => LogEventLevel.Information,
                LogLevel.Warning => LogEventLevel.Warning,
                LogLevel.Error => LogEventLevel.Error,
                LogLevel.Critical => LogEventLevel.Fatal,
                _ => throw new NotSupportedException($"Not supported '{level}' level.")
            };
        }

        /// <summary>
        /// Convert <see cref="LogEventLevel"/> to <see cref="Microsoft.Extensions.Logging.LogLevel"/>.
        /// </summary>
        /// <param name="level">The Serilog level to convert.</param>
        /// <returns>The corresponding Microsoft level.</returns>
        /// <exception cref="NotSupportedException">The level is undefined.</exception>
        public static LogLevel SerilogLogLevel2MicrosoftLogLevel(LogEventLevel level)
        {
            return level switch
            {
                LogEventLevel.Verbose => LogLevel.Trace,
                LogEventLevel.Debug => LogLevel.Debug,
                LogEventLevel.Information => LogLevel.Information,
                LogEventLevel.Warning => LogLevel.Warning,
                LogEventLevel.Error => LogLevel.Error,
                LogEventLevel.Fatal => LogLevel.Critical,
                _ => throw new NotSupportedException($"Not supported '{level}' level.")
            };
        }
    }
}
