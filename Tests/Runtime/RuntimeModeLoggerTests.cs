using System;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Serilog.Events;
using UnityEngine;
using UnityEngine.TestTools;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace YamiWaffle.Unity.Serilog.Logging.Tests
{
    public class RuntimeModeLoggerTests
    {
        private LogLevel _originalLevel;

        [SetUp]
        public void Init() => _originalLevel = LoggerUtility.MinimumLogLevel;

        [TearDown]
        public void Cleanup() => LoggerUtility.MinimumLogLevel = _originalLevel;

        [TestCase(LogLevel.Trace, LogEventLevel.Verbose)]
        [TestCase(LogLevel.Debug, LogEventLevel.Debug)]
        [TestCase(LogLevel.Information, LogEventLevel.Information)]
        [TestCase(LogLevel.Warning, LogEventLevel.Warning)]
        [TestCase(LogLevel.Error, LogEventLevel.Error)]
        [TestCase(LogLevel.Critical, LogEventLevel.Fatal)]
        public void SupportedLevels_MapInBothDirections(LogLevel microsoft, LogEventLevel serilog)
        {
            Assert.AreEqual(serilog, LogLevelConverter.MicrosoftLogLevel2SerilogLogLevel(microsoft));
            Assert.AreEqual(microsoft, LogLevelConverter.SerilogLogLevel2MicrosoftLogLevel(serilog));
        }

        [TestCase(LogLevel.None)]
        [TestCase((LogLevel)int.MaxValue)]
        public void UnsupportedMicrosoftLevel_Throws(LogLevel level)
        {
            Assert.Throws<NotSupportedException>(() =>
                LogLevelConverter.MicrosoftLogLevel2SerilogLogLevel(level));
        }

        [Test]
        public void UndefinedSerilogLevel_Throws()
        {
            Assert.Throws<NotSupportedException>(() =>
                LogLevelConverter.SerilogLogLevel2MicrosoftLogLevel((LogEventLevel)int.MaxValue));
        }

        [TestCase(LogLevel.None)]
        [TestCase((LogLevel)int.MaxValue)]
        public void InvalidThreshold_ThrowsAndPreservesActiveFilter(LogLevel level)
        {
            var logger = LoggerUtility.LoggerFactory.CreateLogger<RuntimeModeLoggerTests>();
            LoggerUtility.MinimumLogLevel = LogLevel.Warning;
            Assert.Throws<NotSupportedException>(() => LoggerUtility.MinimumLogLevel = level);
            Assert.AreEqual(LogLevel.Warning, LoggerUtility.MinimumLogLevel);
            Assert.IsFalse(logger.IsInformationEnabled());
            Assert.IsTrue(logger.IsWarningEnabled());
        }

        [TestCase(LogLevel.Trace)]
        [TestCase(LogLevel.Debug)]
        [TestCase(LogLevel.Information)]
        [TestCase(LogLevel.Warning)]
        [TestCase(LogLevel.Error)]
        [TestCase(LogLevel.Critical)]
        public void ExistingLogger_ReflectsThresholdInAllHelpers(LogLevel threshold)
        {
            var logger = LoggerUtility.LoggerFactory.CreateLogger<RuntimeModeLoggerTests>();
            LoggerUtility.MinimumLogLevel = threshold;
            Assert.AreEqual(threshold, LoggerUtility.MinimumLogLevel);
            Assert.AreEqual(threshold <= LogLevel.Trace, logger.IsTraceEnabled());
            Assert.AreEqual(threshold <= LogLevel.Debug, logger.IsDebugEnabled());
            Assert.AreEqual(threshold <= LogLevel.Information, logger.IsInformationEnabled());
            Assert.AreEqual(threshold <= LogLevel.Warning, logger.IsWarningEnabled());
            Assert.AreEqual(threshold <= LogLevel.Error, logger.IsErrorEnabled());
            Assert.AreEqual(threshold <= LogLevel.Critical, logger.IsCriticalEnabled());
        }

        [Test]
        public void ReassigningThreshold_PreservesFilterAndSharedFactory()
        {
            var factory = LoggerUtility.LoggerFactory;
            var logger = factory.CreateLogger("Network");
            LoggerUtility.MinimumLogLevel = LogLevel.Error;
            LoggerUtility.MinimumLogLevel = LogLevel.Error;
            Assert.AreSame(factory, LoggerUtility.LoggerFactory);
            Assert.IsFalse(logger.IsWarningEnabled());
            Assert.IsTrue(logger.IsErrorEnabled());
        }

        [TestCase(LogLevel.Trace, "VRB", LogType.Log)]
        [TestCase(LogLevel.Debug, "DBG", LogType.Log)]
        [TestCase(LogLevel.Information, "INF", LogType.Log)]
        [TestCase(LogLevel.Warning, "WRN", LogType.Warning)]
        [TestCase(LogLevel.Error, "ERR", LogType.Error)]
        [TestCase(LogLevel.Critical, "FTL", LogType.Error)]
        public void ConsoleOutput_MapsSeverityAndFormatsProperties(LogLevel level, string prefix, LogType type)
        {
            LoggerUtility.MinimumLogLevel = LogLevel.Trace;
            var logger = LoggerUtility.LoggerFactory.CreateLogger<RuntimeModeLoggerTests>();
            LogAssert.Expect(type, $"[{prefix}][{GetType().FullName}] Attempt 2");
            logger.Log(level, "Attempt {Number}", 2);
        }

        [Test]
        public void ChangingThreshold_FiltersThenRestoresConsoleOutput()
        {
            var logger = LoggerUtility.LoggerFactory.CreateLogger("Network");
            int received = 0;
            void CountMessages(string message, string stack, LogType type)
            {
                if (message == "[INF][Network] Connecting")
                    received++;
            }

            Application.logMessageReceived += CountMessages;
            try
            {
                LoggerUtility.MinimumLogLevel = LogLevel.Warning;
                logger.LogInformation("Connecting");
                Assert.AreEqual(0, received);
                LoggerUtility.MinimumLogLevel = LogLevel.Information;
                logger.LogInformation("Connecting");
                Assert.AreEqual(1, received);
            }
            finally
            {
                Application.logMessageReceived -= CountMessages;
            }
        }
    }
}
