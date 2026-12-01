## Context

The Ensemble response mapping uses `JsonSerializer.Deserialize<long[]>()` and `JsonSerializer.Deserialize<double?[]>()` without the source-generated context, falling back to reflection.

## Goals / Non-Goals

**Goals:**
- Add missing types to `OpenMeteoJsonContext` and use the typed metadata overloads.

**Non-Goals:**
- Restructuring `ForecastResponse.Hourly` from `Dictionary<string, JsonElement>` to avoid the GetRawText + JsonNode.Parse pattern (larger refactor, deferred).

## Decisions

**Use `JsonSerializer.Deserialize(rawText, OpenMeteoJsonContext.Default.Int64Array)` pattern**: The source-gen context exposes typed metadata properties. For `long[]` the property is `Int64Array`, for `double?[]` it's `NullableDoubleArray`. This avoids reflection and enables AOT trimming.

## Risks / Trade-offs

No risks. The serialization behavior is identical; only the code path changes from reflection to source-generated.
