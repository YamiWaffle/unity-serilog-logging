# YamiWaffle Serilog Logging manual

Start with [installation and your first Console message](../README.md). All package APIs live in `YamiWaffle.Unity.Serilog.Logging`. Import `Microsoft.Extensions.Logging` for `CreateLogger<T>()`, `LogInformation()`, and the other standard logging methods.

## Filter messages

The shared factory starts at `LogLevel.Debug`. It accepts debug messages and higher levels immediately. To include trace messages, set `LoggerUtility.MinimumLogLevel = LogLevel.Trace;`.

You can change the threshold at runtime. The change affects all loggers from the shared factory, including loggers you created earlier. For example, call `LogSettings.ShowWarnings()` to hide routine messages.

```csharp
using Microsoft.Extensions.Logging;
using YamiWaffle.Unity.Serilog.Logging;

public static class LogSettings
{
    public static void ShowWarnings()
    {
        var logger = LoggerUtility.LoggerFactory.CreateLogger("Network");
        LoggerUtility.MinimumLogLevel = LogLevel.Warning;

        logger.LogInformation("Connecting"); // Filtered out
        logger.LogWarning("Retry {Attempt}", 2); // [WRN][Network] Retry 2
    }
}
```

### Level reference

Each threshold includes that row and all rows below it. The last column lists the extension methods on `Microsoft.Extensions.Logging.ILogger`.

| Microsoft LogLevel | Serilog level | Prefix | Unity LogType | Enabled check |
| --- | --- | --- | --- | --- |
| Trace | Verbose | VRB | Log | `IsTraceEnabled()` |
| Debug | Debug | DBG | Log | `IsDebugEnabled()` |
| Information | Information | INF | Log | `IsInformationEnabled()` |
| Warning | Warning | WRN | Warning | `IsWarningEnabled()` |
| Error | Error | ERR | Error | `IsErrorEnabled()` |
| Critical | Fatal | FTL | Error | `IsCriticalEnabled()` |

Setting `MinimumLogLevel` to `LogLevel.None` or an unknown value throws `NotSupportedException`. The previous threshold stays in effect.

Use an enabled check before doing expensive work. Each helper calls `ILogger.IsEnabled` for the corresponding level. In this example, the snapshot is built only when debug logging is enabled.

```csharp
using System;
using Microsoft.Extensions.Logging;
using YamiWaffle.Unity.Serilog.Logging;

public static class Diagnostics
{
    public static void LogSnapshot(ILogger logger, Func<string> buildSnapshot)
    {
        if (logger.IsDebugEnabled())
            logger.LogDebug("Inventory snapshot {Snapshot}", buildSnapshot());
    }
}
```

## How messages reach Unity

`LoggerUtility.LoggerFactory` creates a shared `ILoggerFactory` on first access. Cache the logger in your component or pass it to a service. Leave the factory alive when the component is destroyed because other callers reuse it.

The Microsoft logging provider passes events to Serilog. Serilog enriches them from the log context, applies the level switch, and sends them to the Unity3D sink. The sink uses `UnityEngine.Debug.unityLogger`. The shared factory writes only to Unity. The package does not install a file sink or create a separate Serilog log file.

The Console template is `[{Level:u3}][{SourceContext}] {Message:j}{NewLine}{Exception}`. The first field is the three-letter severity. The second is the category from `CreateLogger<T>()` or `CreateLogger("Network")`. Pass exceptions as the first argument to `LogError`, as in `logger.LogError(ex, "Could not load slot {Slot}", slot)`, to include exception details after the message.

## Register a custom logger

Use `IExtendedLogger` when several systems need to share a domain-specific logging API. It is an empty marker interface. Your implementation decides how to write each message. Registering it does not add a Serilog sink or intercept ordinary log calls.

Save this example as `CombatLogging.cs`. The startup callback registers one instance before the first scene loads. Call `CombatLogging.ReportHit(12)` from gameplay code to see `[INF][CombatLog] Damage taken 12`.

```csharp
using Microsoft.Extensions.Logging;
using UnityEngine;
using YamiWaffle.Unity.Serilog.Logging;

public interface ICombatLog : IExtendedLogger
{
    void Hit(int damage);
}

public sealed class CombatLog : ICombatLog
{
    private readonly ILogger<CombatLog> logger =
        LoggerUtility.LoggerFactory.CreateLogger<CombatLog>();

    public void Hit(int damage) =>
        logger.LogInformation("Damage taken {Damage}", damage);
}

public static class CombatLogging
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        ExtendedLoggerCentral.AddLogger<ICombatLog, CombatLog>(new CombatLog());
    }

    public static void ReportHit(int damage)
    {
        if (ExtendedLoggerCentral.TryGetLogger<ICombatLog>(out var log))
            log.Hit(damage);
    }
}
```

### Registry behavior

- `AddLogger<TInterface, TImplement>(logger)` stores the instance under the exact type `TInterface`. A null instance is ignored. Registering the same key twice throws `InvalidOperationException`.
- `TryGetLogger<TInterface>(out logger)` returns `true` with the registered instance or `false` with a null result. Use the same key type for both calls.
- At Unity's `SubsystemRegistration` phase, the registry calls `Dispose()` on stored values implementing `IDisposable` and clears all entries. Register after that phase. Loading another scene does not clear the registry.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Package Manager cannot resolve a dependency | Check both registry URLs and scopes in the [installation steps](../README.md#installation). The scopes belong in the project's manifest. |
| Package Manager cannot find a Git revision | Check that Git is available to the Editor and copy the full [Git URL](../README.md#install-via-git-url), including `#v0.1.0`. Check the [available tags](https://github.com/YamiWaffle/unity-serilog-logging/tags) when installing another version. |
| The compiler reports an ambiguous ILogger | Use `Microsoft.Extensions.Logging.ILogger` explicitly when importing UnityEngine or Serilog. |
| CreateLogger or LogInformation is missing | Import `Microsoft.Extensions.Logging` and check the assembly definition reference. If you override precompiled references, include `Microsoft.Extensions.Logging.Abstractions.dll`. |
| An expected message is missing | Check the logger's enabled method, then check the Console severity toggles and search box. Both Critical and Error use Unity's Error toggle. |
| A duplicate registration throws when changing scenes | Move registration out of per-scene components and into a single startup callback. |

## Run the package tests

1. Install the package in a clean Unity project using the [installation steps](../README.md#installation). Unity Package Manager resolves Unity Test Framework with the package.
2. Add `io.yamiwaffle.unity.serilog-logging` to the top-level `testables` array in `Packages/manifest.json`. Preserve any existing entries.
3. Open **Window → General → Test Runner**. Run `YamiWaffle.Unity.Serilog.Logging.Editor.Tests` in **EditMode**, then `YamiWaffle.Unity.Serilog.Logging.Tests` in **PlayMode**.

Run the startup test in a fresh editor session before other code changes the shared threshold. Edit Mode checks the default Debug filter and formatted output. Play Mode verifies both conversion directions, unsupported inputs, the six enabled checks, and the severity and text of Console messages. Registry tests use local test doubles and clear the shared registry after each test. Use a dedicated test project to avoid disposing registrations from your game.
