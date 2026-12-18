using System;
using NUnit.Framework;

namespace YamiWaffle.Unity.Serilog.Logging.Tests
{
    public class ExtendedLoggerCentralTests
    {
        private interface ICombatLog : IExtendedLogger { }
        private interface IInventoryLog : IExtendedLogger { }

        private sealed class TestLogger : ICombatLog, IInventoryLog { }

        private sealed class DisposableLogger : ICombatLog, IDisposable
        {
            public int DisposeCount { get; private set; }

            public void Dispose() => DisposeCount++;
        }

        [TearDown]
        public void Cleanup() => ExtendedLoggerCentral.ClearAll();

        [Test]
        public void TryGetLogger_ReturnsOriginalInstanceForEachKey()
        {
            var combat = new TestLogger();
            var inventory = new TestLogger();
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(combat);
            ExtendedLoggerCentral.AddLogger<IInventoryLog, TestLogger>(inventory);

            Assert.IsTrue(ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out var first));
            Assert.AreSame(combat, first);
            Assert.IsTrue(ExtendedLoggerCentral.TryGetLogger<IInventoryLog>(out var second));
            Assert.AreSame(inventory, second);
        }

        [Test]
        public void TryGetLogger_UnregisteredKeyReturnsFalseAndNull()
        {
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(new TestLogger());
            Assert.IsFalse(ExtendedLoggerCentral.TryGetLogger<IInventoryLog>(out var logger));
            Assert.IsNull(logger);
        }

        [Test]
        public void AddLogger_NullLeavesKeyAvailable()
        {
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(null);
            Assert.IsFalse(ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out _));
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(new TestLogger());
            Assert.IsTrue(ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out _));
        }

        [Test]
        public void AddLogger_DuplicateThrowsAndPreservesOriginal()
        {
            var original = new TestLogger();
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(original);
            Assert.Throws<InvalidOperationException>(() =>
                ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(new TestLogger()));
            Assert.IsTrue(ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out var logger));
            Assert.AreSame(original, logger);
        }

        [Test]
        public void ClearAll_RemovesEveryKey()
        {
            ExtendedLoggerCentral.AddLogger<ICombatLog, TestLogger>(new TestLogger());
            ExtendedLoggerCentral.AddLogger<IInventoryLog, TestLogger>(new TestLogger());
            ExtendedLoggerCentral.ClearAll();

            Assert.IsFalse(ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out _));
            Assert.IsFalse(ExtendedLoggerCentral.TryGetLogger<IInventoryLog>(out _));
        }

        [Test]
        public void ClearAll_DisposesRegistrationOnlyOnceAcrossRepeatedClears()
        {
            var logger = new DisposableLogger();
            ExtendedLoggerCentral.AddLogger<ICombatLog, DisposableLogger>(logger);
            ExtendedLoggerCentral.ClearAll();
            Assert.AreEqual(1, logger.DisposeCount);
            ExtendedLoggerCentral.ClearAll();
            Assert.AreEqual(1, logger.DisposeCount);
        }
    }
}
