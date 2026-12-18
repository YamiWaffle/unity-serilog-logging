using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Sinks.Unity3D;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace YamiWaffle.Unity.Serilog.Logging
{
    /// <summary>Provides the shared Microsoft logging factory and its Serilog threshold.</summary>
    public static class LoggerUtility
    {
        private const string DefaultOutputTemplate = "[{Level:u3}][{SourceContext}] {Message:j}{NewLine}{Exception}";

        // The switch reads minimumLogLevel during static initialization.
        private static LogLevel minimumLogLevel = LogLevel.Debug;
        private static readonly LoggingLevelSwitch _logLevelSwitch = CreateLoggingLevelSwitch();
        private static ILoggerFactory _loggerFactory;

        /// <summary>Gets the factory that routes events to the Unity Console through Serilog.</summary>
        /// <remarks>The factory is created on first access. Leave it alive for other callers.</remarks>
        public static ILoggerFactory LoggerFactory => _loggerFactory ??= CreateLoggerFactory();

        /// <summary>Gets or sets the lowest severity accepted by the shared factory.</summary>
        /// <value>The initial threshold is <see cref="LogLevel.Debug"/>.</value>
        /// <remarks>Changes also affect existing loggers created by the factory.</remarks>
        /// <exception cref="System.NotSupportedException">The value is <see cref="LogLevel.None"/> or undefined.</exception>
        public static LogLevel MinimumLogLevel
        {
            get => minimumLogLevel;
            set
            {
                if (minimumLogLevel == value)
                {
                    return;
                }

                var newLogLevel = LogLevelConverter.MicrosoftLogLevel2SerilogLogLevel(value);
                minimumLogLevel = value;
                _logLevelSwitch.MinimumLevel = newLogLevel;
            }
        }

        private static LoggingLevelSwitch CreateLoggingLevelSwitch()
        {
            return new LoggingLevelSwitch(LogLevelConverter.MicrosoftLogLevel2SerilogLogLevel(minimumLogLevel));
        }

        private static ILoggerFactory CreateLoggerFactory()
        {
            var loggerConfig = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .MinimumLevel.ControlledBy(_logLevelSwitch)
                .WriteTo.Unity3D(outputTemplate: DefaultOutputTemplate);

            var factory = new LoggerFactory();
            factory.AddSerilog(loggerConfig.CreateLogger());

            return factory;
        }
    }
}
