## ADDED Requirements

### Requirement: Correlate uses linear-time merge

`ForecastQueries.Correlate` SHALL use a two-pointer merge approach that is O(n+m) instead of O(n^2), exploiting the fact that both input forecast arrays are sorted by `ValidFrom`.

#### Scenario: Same results as nested loop

- **WHEN** `Correlate` is called with two forecast arrays whose points overlap
- **THEN** the result SHALL contain the same (First, Second) pairs as the previous nested-loop implementation

#### Scenario: Empty inputs

- **WHEN** either input forecast has no points
- **THEN** the result SHALL be empty

### Requirement: FeatureEngine skip-path avoids per-call allocations

The FeatureEngine skip-path telemetry SHALL NOT allocate new objects per skipped feature. Tag values and handler names SHALL be cached.

#### Scenario: Skipped feature emits metric without allocation

- **WHEN** a feature is skipped due to missing data
- **THEN** the metric tag values SHALL come from cached fields, not from new allocations

### Requirement: SeriesAccess.AnyAt avoids jagged array allocation

`SeriesAccess.AnyAt` SHALL accept its series parameter as `params ReadOnlySpan<double?[]?>` to avoid allocating a jagged array on each call.

#### Scenario: AnyAt returns true when any series has a value

- **WHEN** `AnyAt` is called with an index and multiple series, at least one having a non-null value at that index
- **THEN** it SHALL return true
