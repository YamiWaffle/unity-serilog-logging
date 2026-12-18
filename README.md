# YamiWaffle Serilog Logging

Use `Microsoft.Extensions.Logging` in Unity without configuring a Serilog sink in each scene. The shared logger factory routes messages through Serilog and `com.serilog.sinks.unity3d` to the Unity Console. Each entry includes the severity and the logger category.

## Installation

Version `0.1.0` targets Unity **6000.3.29f1**. For Git installation, make sure the Unity Editor can run `git`. Configure the registries first, then choose one installation method.

### Configure scoped registries

Merge these entries into `scopedRegistries` in your project's `Packages/manifest.json`. Preserve existing dependencies and registries. If a URL already exists, add the missing scope to that entry.

```json
{
  "scopedRegistries": [
    {
      "name": "Unity NuGet",
      "url": "https://unitynuget-registry.openupm.com",
      "scopes": [
        "org.nuget"
      ]
    },
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": [
        "com.serilog.sinks.unity3d"
      ]
    }
  ]
}
```

### Install via Git URL

In **Window → Package Management → Package Manager**, select **+ → Install package from Git URL**. Paste the following URL and select **Install**.

```text
https://github.com/YamiWaffle/unity-serilog-logging.git#v0.1.0
```

### Install via project manifest

Alternatively, merge this entry into the existing `dependencies` object in `Packages/manifest.json`. Keep the registry settings above.

```json
{
  "dependencies": {
    "io.yamiwaffle.unity.serilog-logging": "https://github.com/YamiWaffle/unity-serilog-logging.git#v0.1.0"
  }
}
```

Both Git methods pin version `0.1.0`. To upgrade, change the tag after `#` in the project manifest to the desired [release](https://github.com/YamiWaffle/unity-serilog-logging/releases).

### Install from disk

Download and extract the [source archive for `v0.1.0`](https://github.com/YamiWaffle/unity-serilog-logging/archive/refs/tags/v0.1.0.zip) or use a local checkout. In Package Manager, select **+ → Install package from disk** and choose the `package.json` at the root of the extracted folder. If the package is already embedded in your project's `Packages/` folder, only the registry configuration is needed.

### Reference the assembly

If your scripts use an assembly definition, add `YamiWaffle.Unity.Serilog.Logging` to its **Assembly Definition References**. Scripts in the default `Assembly-CSharp` assembly can use the package directly.

Unity resolves `Microsoft.Extensions.Logging` through `Serilog.Extensions.Logging`. The package uses the Unity3D sink for Console output and Unity Test Framework for its tests. You do not need to copy DLLs into `Assets`.

## Write your first message

Create `LevelStart.cs` in `Assets`, attach it to an active GameObject, and enter Play mode.

```csharp
using Microsoft.Extensions.Logging;
using UnityEngine;
using YamiWaffle.Unity.Serilog.Logging;

public sealed class LevelStart : MonoBehaviour
{
    private void Start()
    {
        var logger = LoggerUtility.LoggerFactory.CreateLogger<LevelStart>();
        logger.LogInformation("Starting level {LevelNumber}", 3);
    }
}
```

Open **Window → General → Console** and look for this entry.

```text
[INF][LevelStart] Starting level 3
```

`CreateLogger<LevelStart>()` uses the type name as its category. If you put the class in a namespace, the category includes that namespace. The message template keeps `LevelNumber` as a named property while the Console displays its value.

The default minimum level is `Debug`. To see trace messages, set `LoggerUtility.MinimumLogLevel = LogLevel.Trace;` before logging.

## Next steps

- [Filter messages and check enabled levels](Documentation~/index.md#filter-messages)
- [Register a custom logger](Documentation~/index.md#register-a-custom-logger)
- [Troubleshoot missing messages and assembly errors](Documentation~/index.md#troubleshooting)
- [Run the package tests](Documentation~/index.md#run-the-package-tests)
- [Change log](CHANGELOG.md) · [GitHub repository](https://github.com/YamiWaffle/unity-serilog-logging)

## License

YamiWaffle Serilog Logging is licensed under the [MIT License](LICENSE.md).

Third-party dependencies retain their own licenses. See [Third-party notices](Third%20Party%20Notices.md) for details.
