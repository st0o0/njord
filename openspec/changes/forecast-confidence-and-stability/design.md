## Context

Today `FeatureContext<TInput>` carries `Current`, `History`, `Now`. Most alert features hard-code `ConfidenceLevel.Medium`; only ~10 alerts look up Ensemble spread via `ConfidenceThresholds.LevelFor()`. The RingBuffer stores recent `LocationForecast` entries but no feature uses the cross-poll history to assess forecast stability.

The FeatureEngine already computes the ring and iterates features. StabilityMap computation slots naturally before the feature loop. FeatureContext is the right place for the stability signal because features already receive it and use its fields.

### Applicable Anvil pages

- `/csharp/type-design/` -- StabilityMap, VariableStability, StabilitySignal follow value-type guidance (readonly record struct, enum with Unknown = 0).
- `/csharp/enum-conventions/` -- StabilitySignal starts with Unknown = 0, explicit int values.
- `/testing/philosophy/` and `/testing/assertions/` -- exact-value assertions, no Thread.Sleep.
- `/akka/state-management/` -- StabilityMap is derived at runtime, not persisted; no state changes needed.
- `/akka/streams/` -- No stream topology changes; FeatureEngine remains a closure in the pipeline.

## Goals / Non-Goals

**Goals:**
- Every forecast-consuming feature computes confidence from data instead of hard-coding Medium.
- Forecast stability (how much predictions drift between polls) becomes a first-class signal.
- Combined confidence merges Ensemble spread and forecast stability into one ConfidenceLevel.
- A new ForecastStability trend entity exposes stability to HA for use in automations.

**Non-Goals:**
- Composite assessment scores (Phase 2 change).
- Action entities / HA blueprints (Phase 3 change).
- Persistence of StabilityMap (it is derived every process cycle).
- Changes to polling intervals, budget, or API calls.
- Proto changes (TrendValue mapping is already generic).

## Decisions

### D1: StabilityMap lives on FeatureContext, not on LocationForecast

**Choice:** Add `StabilityMap Stability` to `FeatureContext<TInput>`.

**Alternatives considered:**
- *On LocationForecast*: Would require storing derived data in the data model and updating it on every ring push. LocationForecast is a data record, not a computation result.
- *As a separate service/actor*: Over-engineering; the computation is stateless and cheap.

**Rationale:** StabilityMap is derived from the ring, specific to the current evaluation time. It is conceptual metadata about the forecast, not forecast data itself. FeatureContext is already the "evaluation environment" a feature sees.

### D2: StabilityMap computed once per FeatureEngine.Process call

**Choice:** Compute before the feature loop, pass to all features.

**Rationale:** All features evaluate against the same ring state and the same `now`. Computing per-feature would waste cycles and could yield inconsistent signals within one processing cycle.

### D3: Stability classification uses standard deviation + direction

**Choice:** 
- `σ < StableThreshold` → Stable
- `σ >= VolatileThreshold` and no monotonic direction → Volatile  
- Otherwise (monotonic direction, σ between thresholds) → Drifting

Monotonic direction: each successive poll changes the same-hour value in the same direction (all increases or all decreases), with tolerance for exact equality.

**Alternatives considered:**
- *Mean absolute error*: Less standard, harder to explain thresholds.
- *Fixed delta from first to last*: Misses oscillation (Volatile disguised as small net change).

**Rationale:** Standard deviation captures both magnitude and spread. Direction check distinguishes "models are converging on a new value" (Drifting) from "models can't decide" (Volatile).

### D4: Combined confidence as a truth table, not a formula

**Choice:** A static lookup of (ConfidenceLevel, StabilitySignal) → ConfidenceLevel, defined in the spec.

**Alternatives considered:**
- *Weighted numeric formula*: More flexible but harder to test, explain, and configure.
- *Min of the two signals*: Too pessimistic (Low spread + Stable = Medium is a reasonable rescue).

**Rationale:** A truth table is deterministic, fully testable with one Theory, and trivially explainable in documentation. The 16 cells cover all combinations.

### D5: Forecast-only alerts migrate to ForecastEnsembleInput

**Choice:** Features like `FogAlert`, `IceAlert`, `HumidityAlert` etc. that currently use `ForecastInput` switch to `ForecastEnsembleInput`. They add `OptionalEnsemble` (or just the spread param they care about) to their `DomainRequirements.Ensemble`. When Ensemble is null (not polled yet), they still work -- `Project` succeeds because the Ensemble requirement is in `OptionalEnsemble`, not the required `Ensemble` field.

**Wait -- existing behavior check:** Currently `ForecastEnsembleInput` requires both Forecast and Ensemble in `Project`. For this change, the Ensemble needs to be optional for features that don't strictly require it. Two approaches:
- Use `OptionalEnsemble` in DomainRequirements (data is requested but doesn't gate the feature).
- Make `ForecastEnsembleInput.Ensemble` nullable.

**Choice:** Make Ensemble nullable in `ForecastEnsembleInput` and use `OptionalEnsemble` in DomainRequirements. Features that strictly need Ensemble for their core logic (FireRisk) keep it in required; features that only want it for confidence use `OptionalEnsemble`.

**Rationale:** Features should not stop working just because Ensemble hasn't polled yet. Confidence degrades gracefully (Unknown spread → stability-only).

### D6: ForecastStability is a standard Trend feature

**Choice:** Implemented as `FeatureRule<ForecastInput>`, OutputKind.Trend, registered via `AddFeature`. Reads StabilityMap from FeatureContext.Stability. Does not need Ensemble (stability is about forecast history, not model disagreement).

**Rationale:** Fits the existing pattern. No special treatment needed.

### D7: Default thresholds

- `StableThreshold = 0.5` -- values within 0.5 units (°C, m/s, hPa) across polls are stable. This is generous; real forecast variation for temperature is often 1-2°C between polls.
- `VolatileThreshold = 2.0` -- values varying by 2+ units are volatile.

These are configurable via `ForecastStabilityConfig`. The StabilityMap factory uses the thresholds passed to it, not global config, keeping it testable.

## Risks / Trade-offs

**[Risk] Features that required `ForecastInput` gain an Ensemble dependency for confidence** → Mitigation: Use `OptionalEnsemble` in DomainRequirements. Features still fire without Ensemble; confidence is just less informed.

**[Risk] StabilityMap is meaningless after restart (empty ring)** → Mitigation: StabilityMap.Empty yields Unknown for all variables; combined confidence falls back to spread-only or Medium. Features are not worse than today until the ring fills.

**[Risk] Standard deviation may be misleading with only 2 data points** → Mitigation: With 2 points, σ is just half the absolute difference. This is acceptable; it gives a rough signal. Features with PollDepth 0 get StabilityMap.Empty (only 1 ring entry).

**[Risk] Per-variable thresholds may need different scales** → Trade-off: Temperature varies in °C (small numbers), precipitation in mm (can be 0-50). A single threshold pair works as a starting point because the standard deviation naturally scales with the variable's range. If this proves insufficient, per-variable threshold overrides can be added later in ForecastStabilityConfig.

## Open Questions

None -- the scope is bounded and all decisions are made. If per-variable thresholds prove necessary, that is a follow-up change.
