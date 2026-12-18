using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace YamiWaffle.Unity.Serilog.Logging
{
    /// <summary>Stores custom loggers by their exact registration type.</summary>
    /// <remarks>Unity clears registrations during subsystem registration, before the first scene loads.</remarks>
    public static class ExtendedLoggerCentral
    {
        private static readonly Dictionary<Type, IExtendedLogger> LoggerDict = new ();

        /// <summary>Registers one logger under the specified key type.</summary>
        /// <typeparam name="TInterface">The key used to retrieve the logger.</typeparam>
        /// <typeparam name="TImplement">The concrete type implementing the key interface.</typeparam>
        /// <param name="logger">The instance to register. Null is ignored.</param>
        /// <exception cref="InvalidOperationException">The key already has a registration.</exception>
        public static void AddLogger<TInterface, TImplement>(TImplement logger)
            where TImplement : class, TInterface
            where TInterface : IExtendedLogger
        {
            if (logger == null)
            {
                return;
            }

            var interfaceType = typeof(TInterface);
            lock (LoggerDict)
            {
                if (!LoggerDict.TryAdd(interfaceType, logger))
                {
                    throw new InvalidOperationException($"Logger for {interfaceType.Name} already exists.");
                }
            }
        }

        /// <summary>Looks up a custom logger by its registration type.</summary>
        /// <typeparam name="TInterface">The exact key type used at registration.</typeparam>
        /// <param name="logger">The registered instance, or null if the key is absent.</param>
        /// <returns>True if a logger was found.</returns>
        public static bool TryGetLogger<TInterface>(out TInterface logger)
            where TInterface : class, IExtendedLogger
        {
            logger = null;

            var interfaceType = typeof(TInterface);
            lock (LoggerDict)
            {
                if (LoggerDict.TryGetValue(interfaceType, out var foundLogger))
                {
                    logger = foundLogger as TInterface;
                    return logger != null;
                }
            }

            return false;
        }

        /// <summary>Disposes registrations that implement <see cref="IDisposable"/> and clears all keys.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ClearAll()
        {
            lock (LoggerDict)
            {
                foreach (var disposable in LoggerDict.Values.OfType<IDisposable>().ToArray())
                {
                    disposable.Dispose();
                }

                LoggerDict.Clear();
            }
        }
    }
}
