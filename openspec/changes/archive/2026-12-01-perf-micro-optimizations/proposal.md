## Why

A performance audit identified three micro-optimization opportunities in hot paths: an O(n^2) correlation loop, per-call telemetry tag allocations, and a params array allocation inside a data-mapping loop.

## What Changes

- **ForecastQueries.Correlate**: Replace O(n^2) nested loop with O(n+m) two-pointer merge. Both input arrays are sorted by `ValidFrom`.
- **FeatureEngine telemetry tags**: Cache the skip-path tag values as static fields instead of allocating `KeyValuePair` per skipped feature. Cache handler names on first use.
- **SeriesAccess.AnyAt**: Replace `params double?[]?[]` with `params ReadOnlySpan<double?[]?>` to avoid jagged array allocation per call in a loop.

## Non-goals

- **FeatureRule.BuildContext List allocation**: Skipped. `List<TInput>(depth + 1)` with depth 0-2 is a 1-3 element list built once per feature per poll. The complexity of stackalloc + API changes is not worth it.
- **ClientRequest.Uri params + LINQ**: Skipped. Called once per API request (every 60 min per domain per location). Not a hot path.
- No API budget impact.

## Capabilities

### New Capabilities

- `perf-micro-optimizations`: Reduce allocations and improve algorithmic complexity in polling-cycle hot paths.

### Modified Capabilities

(none)

## Impact

- `Njord.Core/Domain/ForecastQueries.cs` -- Correlate algorithm change
- `Njord.Pipeline/Stream/FeatureEngine.cs` -- telemetry tag caching
- `Njord.OpenMeteo/Mapping/SeriesAccess.cs` -- params span
