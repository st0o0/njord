## MODIFIED Requirements

### Requirement: Single stateful evaluation stage
The `FeatureEngine` SHALL be a single class that holds a `RingBuffer<LocationForecast>` per location, evaluates all enabled features sequentially, and returns `PipelineEvent` results. Before the feature loop, the engine SHALL compute a `StabilityMap` from the location's ring buffer for the current time and pass it to `BuildContext`.

#### Scenario: Feature evaluation on domain data arrival
- **WHEN** a `DomainDataReceived` event arrives for a location
- **THEN** the engine SHALL update that location's `LocationForecast`, push it into the ring buffer, compute the StabilityMap from the ring, and for each enabled feature whose requirements are met: project the input, build the context with the StabilityMap, call `Evaluate`, and emit the non-null results as `PipelineEvent`s

#### Scenario: Feature skipped when requirements not met
- **WHEN** a feature requires Forecast and AirQuality, but only Forecast data is available
- **THEN** the engine SHALL skip that feature (its `Project` returns null) and not emit any result for it

#### Scenario: StabilityMap computed once per process call
- **WHEN** the engine processes a DomainDataReceived event with 20 enabled features
- **THEN** the StabilityMap SHALL be computed exactly once (before the feature loop), not per feature

#### Scenario: StabilityMap uses target hour of now
- **WHEN** the engine processes data at 14:00 UTC
- **THEN** the StabilityMap SHALL compare how each variable's value at 14:00 changed across the ring entries

#### Scenario: Model-specific data does not trigger stability computation
- **WHEN** a DomainDataReceived event arrives with a non-null ModelId
- **THEN** the engine SHALL NOT compute a StabilityMap (model-specific data only updates model dictionaries and runs the weather rule)
