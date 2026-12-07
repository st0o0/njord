## Why

Most features hard-code `ConfidenceLevel.Medium` instead of computing confidence from actual data. njord already has two signals that could inform confidence -- Ensemble spread (model disagreement at a point in time) and forecast history in the RingBuffer (how much the prediction for a given hour drifts across consecutive polls) -- but only a handful of alerts use the first and none use the second. Making confidence a real, computed signal turns njord from "threshold crossed → alert" into "threshold crossed, and here is how sure we are", which no other HA weather integration provides.

## What Changes

- Introduce a **StabilityMap** that the FeatureEngine pre-computes from the RingBuffer before the feature loop. For each `ForecastParams` variable it classifies forecast stability as Stable, Drifting or Volatile based on how much the predicted value for the same target hour changed across the last N polls.
- Add StabilityMap to `FeatureContext<T>` so every feature can read it.
- Migrate all Forecast-only features from `ForecastInput` to `ForecastEnsembleInput` (Ensemble remains optional) so they can look up Ensemble spread for their key variable.
- Replace hard-coded `ConfidenceLevel.Medium` with a combined confidence function: `f(Ensemble spread, Forecast stability)`. Features that already use spread keep their logic and gain stability as a second input.
- Add a new **ForecastStability** trend feature (`OutputKind.Trend`) that exposes per-location stability as an HA entity with per-variable breakdowns in attributes.
- No polling changes; no additional API calls; no budget impact (Ensemble data is already fetched when any Ensemble-consuming feature is enabled).

## Capabilities

### New Capabilities
- `stability-map`: Per-variable forecast stability computation from the RingBuffer, classification (Stable/Drifting/Volatile), and integration into FeatureContext.
- `combined-confidence`: Confidence function that merges Ensemble spread and forecast stability into a single ConfidenceLevel, replacing hard-coded Medium defaults.
- `forecast-stability-trend`: New Trend feature exposing overall and per-variable stability direction as an HA entity.

### Modified Capabilities
- `feature-rule-abstraction`: FeatureContext gains a StabilityMap field; BuildContext computes and passes it.
- `feature-engine`: Engine computes StabilityMap from the ring before the feature loop and passes it through to BuildContext.

## Impact

- `Njord.Core/Domain/`: new StabilityMap type, FeatureContext change.
- `Njord.Messages/Results/`: FeatureRule.BuildContext signature change, new ForecastStabilityResult.
- `Njord.Pipeline/Stream/FeatureEngine.cs`: stability computation before feature loop.
- `Njord.Features/Alerts/`: ~15 Forecast-only alerts switch input type and gain computed confidence.
- `Njord.Features/Trends/ForecastStability/`: new feature + config.
- `docs/data/features.json`: new ForecastStability entry.
- Tests across Core, Messages, Pipeline, Features.
- No proto changes (TrendValue mapping is generic). No ha-njord changes.

## Non-goals

- No new `OutputKind` (Trend already exists).
- Composite assessment scores (Phase 2) and Action entities (Phase 3) are separate changes.
- No changes to polling intervals, budget, or API call volume.
- No persistence changes (StabilityMap is derived at runtime, not stored).
