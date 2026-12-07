## ADDED Requirements

### Requirement: ForecastStability trend feature
The system SHALL provide a `ForecastStability` feature of `OutputKind.Trend` and `FeatureCategory.Insight`. It SHALL declare `PollDepth = 3` (needs at least 3 polls to distinguish drift from volatility). It SHALL require `Forecast(Temperature)` as its minimum domain requirement. Its `EntityMetadata` SHALL use `EntityPlatform.Sensor`.

#### Scenario: Feature descriptor
- **WHEN** the ForecastStability descriptor is inspected
- **THEN** Output SHALL be Trend, Category SHALL be Insight, PollDepth SHALL be 3, and EntityMetadata.Platform SHALL be Sensor

### Requirement: ForecastStability evaluates from StabilityMap
The feature SHALL read the `StabilityMap` from `FeatureContext.Stability`. It SHALL return a `ForecastStabilityResult` containing the overall `StabilitySignal`, the per-variable breakdown, and the number of variables tracked.

#### Scenario: Stable forecast
- **WHEN** the StabilityMap shows all tracked variables as Stable
- **THEN** the result SHALL have Overall = Stable

#### Scenario: Mixed stability
- **WHEN** Temperature is Stable, WindSpeed is Drifting, and Precipitation is Volatile
- **THEN** the result SHALL have Overall = Volatile (worst of tracked variables) and the per-variable breakdown SHALL list all three

#### Scenario: Insufficient polls
- **WHEN** fewer than 2 polls have occurred (all variables Unknown)
- **THEN** the feature SHALL return a result with Overall = Unknown

### Requirement: ForecastStabilityResult type
The result SHALL be a sealed record extending `TrendFeatureResult` with properties: `StabilitySignal Overall`, `IReadOnlyDictionary<string, VariableStability> Variables` (keyed by variable name), `int TrackedCount`.

#### Scenario: Result carries variable breakdown
- **WHEN** a ForecastStabilityResult is emitted
- **THEN** the Variables dictionary SHALL contain one entry per ForecastParams variable present in the StabilityMap, keyed by the variable name (e.g. "Temperature", "WindSpeed")

### Requirement: ForecastStabilityConfig
The feature SHALL have a `ForecastStabilityConfig : IConfigSection` with section name `Njord:Features:ForecastStability`. It SHALL expose `Enabled` (default: false), `StableThreshold` (default: 0.5, the max standard deviation for Stable), and `VolatileThreshold` (default: 2.0, the min standard deviation for Volatile). Values between the two thresholds and showing monotonic direction SHALL be classified as Drifting.

#### Scenario: Default config
- **WHEN** no configuration override is provided
- **THEN** ForecastStability SHALL be disabled with StableThreshold = 0.5 and VolatileThreshold = 2.0

#### Scenario: Custom thresholds
- **WHEN** the user sets StableThreshold = 0.3 and VolatileThreshold = 1.5
- **THEN** classification SHALL use those thresholds instead of defaults

### Requirement: Feature registration
ForecastStability SHALL be registered via `AddFeature<ForecastStability, ForecastStabilityConfig>()` in `AddFeatures`, and its entry SHALL be added to `docs/data/features.json`.

#### Scenario: Feature appears in manifest
- **WHEN** ForecastStability is enabled and GetManifest is called
- **THEN** the manifest SHALL include a sensor entity for ForecastStability per location
