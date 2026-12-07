## ADDED Requirements

### Requirement: StabilitySignal enum
The system SHALL provide a `StabilitySignal` enum with values `Unknown = 0`, `Stable = 1`, `Drifting = 2`, `Volatile = 3`.

#### Scenario: Enum values
- **WHEN** the StabilitySignal enum is inspected
- **THEN** it SHALL contain Unknown, Stable, Drifting, Volatile with explicit int values starting at 0

### Requirement: VariableStability record
The system SHALL provide a `VariableStability` readonly record struct with properties `StabilitySignal Signal` and `double Magnitude` (the standard deviation of the same-hour values across polls). When fewer than 2 data points exist for a variable, `Signal` SHALL be `Unknown` and `Magnitude` SHALL be 0.

#### Scenario: Insufficient data
- **WHEN** fewer than 2 polls have occurred for a variable's target hour
- **THEN** VariableStability SHALL be (Unknown, 0.0)

#### Scenario: Low deviation
- **WHEN** the standard deviation of a variable's same-hour values across 3+ polls is below the stable threshold
- **THEN** Signal SHALL be Stable

#### Scenario: Monotonic drift
- **WHEN** values trend consistently in one direction (each poll changes in the same direction) and the standard deviation exceeds the stable threshold
- **THEN** Signal SHALL be Drifting

#### Scenario: High deviation without consistent direction
- **WHEN** the standard deviation exceeds the volatile threshold and values do not trend consistently
- **THEN** Signal SHALL be Volatile

### Requirement: StabilityMap type
The system SHALL provide a `StabilityMap` type that maps `ForecastParams` flags to `VariableStability`. It SHALL expose a `Get(ForecastParams variable)` method returning the stability for a single variable flag, and an `Overall` property returning the worst signal across all tracked variables.

#### Scenario: Lookup single variable
- **WHEN** `Get(ForecastParams.Temperature)` is called on a StabilityMap containing temperature data
- **THEN** it SHALL return the VariableStability for temperature

#### Scenario: Lookup missing variable
- **WHEN** `Get(ForecastParams.Precipitation)` is called but the map has no precipitation data
- **THEN** it SHALL return (Unknown, 0.0)

#### Scenario: Overall reflects worst signal
- **WHEN** a StabilityMap contains Temperature=Stable, WindSpeed=Drifting, Pressure=Stable
- **THEN** Overall SHALL be Drifting

### Requirement: StabilityMap is empty by default
An `Empty` static property SHALL return a StabilityMap with no entries and Overall = Unknown.

#### Scenario: Empty map
- **WHEN** StabilityMap.Empty is used
- **THEN** Overall SHALL be Unknown and Get for any variable SHALL return (Unknown, 0.0)

### Requirement: StabilityMap computation from RingBuffer
The system SHALL provide a static factory method that computes a StabilityMap from a `RingBuffer<LocationForecast>` and a target `DateTimeOffset`. For each `ForecastParams` variable present in the ring's forecasts, the method SHALL collect the value at the target hour from each ring entry, compute the standard deviation, classify drift direction, and produce a VariableStability.

#### Scenario: Stable temperature across 4 polls
- **WHEN** 4 ring entries each predict 20.0, 20.1, 20.0, 19.9 for the same target hour
- **THEN** Temperature stability SHALL be Stable with a small magnitude

#### Scenario: Drifting wind across 4 polls
- **WHEN** 4 ring entries predict wind speed 5.0, 7.0, 9.0, 11.0 for the same target hour (monotonic increase)
- **THEN** WindSpeed stability SHALL be Drifting

#### Scenario: Volatile precipitation across 4 polls
- **WHEN** 4 ring entries predict precipitation 0.0, 5.0, 0.5, 8.0 for the same target hour
- **THEN** Precipitation stability SHALL be Volatile with a high magnitude
