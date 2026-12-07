## Context

After Phase 1 (`forecast-confidence-and-stability`), every feature has access to StabilityMap and combined confidence. Existing Score features (Outdoor, BBQ, etc.) produce single-domain scores without confidence. This change builds multi-domain composite scores that leverage the full breadth of njord's data and adds confidence to all Score results.

### Applicable Anvil pages

- `/csharp/type-design/` -- input records as readonly record structs, sealed result records.
- `/csharp/coding-standards/` -- static helpers, extension methods ending in Extensions.
- `/testing/philosophy/` and `/testing/assertions/` -- exact-value assertions for scoring helpers.

## Goals / Non-Goals

**Goals:**
- Multi-domain composite scores that answer "what kind of day is this?" not just "is value X above threshold Y?"
- Best-window calculation: "the best 4 hours for outdoor activity are 10:00-14:00".
- Confidence on all Score results.
- Shared scoring helpers to avoid duplicating threshold logic.

**Non-Goals:**
- Replacing existing single-domain scores (they remain as lightweight alternatives).
- User-configurable sub-score weights (fixed in config, overridable per-feature).
- Action entities / HA blueprints (Phase 3).
- Proto changes.

## Decisions

### D1: Composites are standard FeatureRule implementations

**Choice:** Each composite is a `FeatureRule<T>` with a broad input type. No new engine layer.

**Alternatives considered:**
- *Second pipeline stage consuming FeatureResults*: Would avoid re-reading raw data but introduces ordering dependencies and a new architectural concept. Over-engineering for 3 features.

**Rationale:** The FeatureEngine already handles multi-domain features (CompoundHeatStress, SmogRisk). Composites are just broader. Shared scoring helpers extract reusable logic.

### D2: Sub-scores via shared static helpers

**Choice:** Scoring logic extracted into `Njord.Features/Scores/Shared/` as static methods: `ComfortScore`, `PrecipitationRiskScore`, `AirQualityScore`, `UvSafetyScore`, `WindComfortScore`. Each returns a 0-1 normalized value. The composite multiplies by weight and sums.

**Rationale:** Existing features like SurfConditionsRule already use this pattern (static helpers in Shared/). Helpers are independently testable.

### D3: Window calculation as a generic helper

**Choice:** `WindowCalculation.BestWindow(IReadOnlyList<(DateTimeOffset Time, double Score)> hourly, int windowHours, Func<DateTimeOffset, bool>? daylightFilter)` in `Njord.Features/Scores/Shared/`. Returns `(DateTimeOffset Start, int Hours, double AverageScore)?`.

**Rationale:** Reusable by all composites and potentially by existing scores (BBQ, SprayWindow already have time-based logic).

### D4: ScoreFeatureResult gains Confidence

**Choice:** Add `ConfidenceLevel Level` and `double Confidence` to `ScoreFeatureResult` base. Breaking for existing score result constructors but all are internal to Njord.Features.

**Rationale:** Scores should carry the same confidence signal as alerts. Users can filter automations by confidence for scores too.

### D5: Optional domains via nullable input fields

**Choice:** Composite input types use nullable fields for optional domains (Marine, Ensemble). `Project` succeeds when required domains are present; optional nulls are handled in `Evaluate`.

**Rationale:** Consistent with Phase 1's approach for ForecastEnsembleInput.

## Risks / Trade-offs

**[Risk] Sub-score weights are subjective** → Mitigation: Defaults are reasonable starting points. Weights are configurable in each composite's config. The window calculation is objective.

**[Risk] Composites duplicate some threshold logic from alerts** → Mitigation: Shared helpers normalize to 0-1 scores. They don't duplicate the alert severity classification; they produce a different signal (continuous score vs. discrete severity).

**[Risk] ScoreFeatureResult base change breaks existing score constructors** → Mitigation: All scores are in Njord.Features, all tests in Njord.Features.Tests. The change is mechanical (add Level/Confidence parameters).

## Open Questions

None.
