## Why

Today njord scores (Outdoor, BBQ, Laundry, etc.) evaluate a single domain in isolation. A user asking "is this a good day for outdoor activity?" gets an Outdoor score based on temperature, wind and rain -- but it ignores air quality, UV, pollen, ensemble confidence and forecast stability. The whole point of njord is that it has all these domains; Composite Assessment Scores are the features that *use* that breadth. No other HA weather integration can correlate 4+ domains into a single actionable score with a time-window recommendation and a confidence signal.

Depends on: `forecast-confidence-and-stability` (Phase 1) for StabilityMap and combined confidence.

## What Changes

- Introduce **Composite Assessment** features: multi-domain Score features that read from 3+ domains, produce a 0-100 score with confidence, and identify the best time window within the forecast horizon.
- Initial composites: **OutdoorDay** (Forecast + AQ + Ensemble), **GardenCare** (Forecast + AQ + Ensemble), **ExerciseWindow** (Forecast + AQ + Ensemble + Marine for coastal locations).
- Composites are standard `FeatureRule<T>` implementations with broad input types. They use shared scoring helpers to avoid duplicating threshold logic already in existing features.
- Each composite identifies the best contiguous window (N hours with the highest average score) and exposes it as `BestStart` / `BestHours` on `ScoreFeatureResult`.
- Composites use combined confidence from Phase 1.
- Extend existing Score features (Outdoor, BBQ, Laundry, SprayWindow, SleepQuality) to also use combined confidence (they currently have no confidence signal).
- No polling changes; no additional API calls; no budget impact.

## Capabilities

### New Capabilities
- `composite-scores`: Multi-domain composite assessment features (OutdoorDay, GardenCare, ExerciseWindow) with broad input types, weighted sub-scores, time-window calculation and confidence.
- `score-confidence`: Extend ScoreFeatureResult with a Confidence field and wire existing Score features to use combined confidence.
- `window-calculation`: Shared time-window calculation helper: given hourly scores, find the best contiguous N-hour window.

### Modified Capabilities
- `feature-rule-abstraction`: New multi-domain input types for composite features (e.g. ForecastAqEnsembleInput).

## Impact

- `Njord.Core/Domain/FeatureInputs.cs`: new composite input record types.
- `Njord.Messages/Results/TypedFeatureResults.cs`: add Confidence to ScoreFeatureResult.
- `Njord.Features/Scores/Shared/`: new WindowCalculation and scoring helpers.
- `Njord.Features/Scores/OutdoorDay/`, `GardenCare/`, `ExerciseWindow/`: new composite features + configs + validators.
- `Njord.Features/Scores/`: existing scores gain confidence.
- `docs/data/features.json`: new entries.
- Tests across Features, Messages.
- No proto changes (ScoreValue mapping is already generic).

## Non-goals

- Action entities / HA blueprints (Phase 3).
- Replacing existing single-domain scores (Outdoor, BBQ remain as simpler alternatives).
- Dynamic per-user weighting (composites use fixed weights from config).
- No budget impact (composites consume data already fetched for their sub-domain features).
