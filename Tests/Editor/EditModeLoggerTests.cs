using Microsoft.Extensions.Logging;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace YamiWaffle.Unity.Serilog.Logging.Editor.Tests
{
    public class EditModeLoggerTests
    {
        [Test]
        public void DefaultMinimumLogLevel_EnablesDebugAndFiltersTrace()
        {
            // Check the startup state before any assignment can update the shared switch.
            var logger = LoggerUtility.LoggerFactory.CreateLogger<EditModeLoggerTests>();

            Assert.AreEqual(Microsoft.Extensions.Logging.LogLevel.Debug, LoggerUtility.MinimumLogLevel);
            Assert.IsTrue(logger.IsDebugEnabled(), "Debug should be enabled at the default Debug threshold.");
            Assert.IsFalse(logger.IsTraceEnabled(), "Trace should be filtered at the default Debug threshold.");
        }

        [Test]
        public void LogInformation_InEditMode_WritesCategoryAndMessage()
        {
            var logger = LoggerUtility.LoggerFactory.CreateLogger<EditModeLoggerTests>();
            LogAssert.Expect(LogType.Log, $"[INF][{GetType().FullName}] Starting level 3");
            logger.LogInformation("Starting level {LevelNumber}", 3);
        }
    }
}
