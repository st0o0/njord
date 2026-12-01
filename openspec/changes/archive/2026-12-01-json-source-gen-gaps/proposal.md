## Why

`EnsembleResponseMappingExtensions` deserializes `long[]` and `double?[]` using reflection-based `JsonSerializer.Deserialize<T>` instead of the source-generated `OpenMeteoJsonContext`. This runs on the fetch hot path (every poll cycle per location) and breaks AOT-readiness. The `ForecastResponseMappingExtensions` has a related issue (GetRawText + JsonNode.Parse double-parse) but that requires a deeper structural change and is deferred.

## What Changes

- Add `[JsonSerializable(typeof(long[]))]` and `[JsonSerializable(typeof(double?[]))]` to `OpenMeteoJsonContext`.
- Replace the two reflection-based `JsonSerializer.Deserialize<T>` calls in `EnsembleResponseMappingExtensions` with source-gen overloads.

## Non-goals

- Changing `ForecastResponseMappingExtensions` GetRawText + JsonNode.Parse pattern (requires structural change to response DTOs).
- Changing test code that uses reflection-based deserialization (not on a hot path, not AOT-relevant).
- No API budget impact.

## Capabilities

### New Capabilities

- `json-source-gen-completeness`: Ensure all JSON deserialization in production code uses the source-generated context.

### Modified Capabilities

(none)

## Impact

- `Njord.OpenMeteo/Http/OpenMeteoJsonContext.cs` -- add 2 type declarations
- `Njord.OpenMeteo/Ensemble/EnsembleResponseMappingExtensions.cs` -- change 2 Deserialize calls
