# Change log

## [0.1.0](https://github.com/YamiWaffle/unity-serilog-logging/releases/tag/v0.1.0) — 2026-12-19

### Added

- Added a shared `ILoggerFactory` that sends Microsoft.Extensions.Logging events to the Unity Console through Serilog.
- Added runtime severity filtering and six `ILogger` extension methods for checking enabled levels.
- Added `IExtendedLogger` and `ExtendedLoggerCentral` for registering and retrieving custom loggers by type.
- Added Edit Mode and Play Mode tests for Console output, level conversion, filtering, and logger registration.
- Documented Git URL, project manifest, and local installation.

### Changed

- Removed the unused Serilog.Sinks.File dependency and replaced Moq with local test doubles.
- Documented the public API in XML comments and corrected the level conversion descriptions.
- Added checks for all six Console severity mappings, invalid thresholds, and custom logger cleanup. Valid conversions and unsupported inputs now have separate assertions.

### Fixed

- Initialized the Serilog level switch at `Debug` so the first logger filters out `Trace` messages without any startup configuration.
- Added an Edit Mode regression test that checks both levels before the first threshold change.
