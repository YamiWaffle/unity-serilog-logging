# Third-party notices

Unity Package Manager resolves the following dependencies for YamiWaffle Serilog Logging 0.1.0. The versions below are the versions requested in `package.json`. See the installed packages for their copyright notices and full license terms.

| Package | Version | License | Use |
| --- | --- | --- | --- |
| `com.serilog.sinks.unity3d` | 3.0.0 | [MIT](https://github.com/KuraiAndras/Serilog.Sinks.Unity3D/blob/master/LICENSE.md) | Unity Console output |
| `org.nuget.serilog` | 4.3.1 | Apache-2.0 | Structured logging |
| `org.nuget.serilog.extensions.logging` | 10.0.0 | Apache-2.0 | Microsoft logging provider |
| `com.unity.test-framework` | 1.6.0 | Unity Companion License | Edit Mode and Play Mode tests |

`org.nuget.serilog.extensions.logging` also brings in `org.nuget.microsoft.extensions.logging` 10.0.0 (MIT), which depends on `org.nuget.microsoft.extensions.logging.abstractions` 10.0.0 (MIT). For the complete dependency tree and resolved versions, see the consuming project's `Packages/packages-lock.json`.
