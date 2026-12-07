## ADDED Requirements

### Requirement: ScoreFeatureResult carries confidence
`ScoreFeatureResult` SHALL include `ConfidenceLevel Level` and `double Confidence` properties. These follow the same pattern as `AlertFeatureResult`.

#### Scenario: Score result includes confidence
- **WHEN** any Score feature produces a result
- **THEN** the result SHALL carry a ConfidenceLevel derived from the combined confidence function

#### Scenario: Existing scores gain confidence
- **WHEN** OutdoorScore, BbqScore, LaundryScore, SprayWindowScore, SleepQualityScore evaluate
- **THEN** each SHALL compute confidence using combined confidence (spread from OptionalEnsemble + stability from FeatureContext.Stability) instead of omitting it

### Requirement: Existing scores migrate to optional ensemble
Existing Score features (Outdoor, BBQ, Laundry, SprayWindow, SleepQuality, AllergySeverity, AsthmaRisk) that use ForecastInput or ForecastAqInput SHALL add OptionalEnsemble to their DomainRequirements for confidence computation. They SHALL NOT require Ensemble for core logic; Ensemble absence degrades confidence but does not prevent evaluation.

#### Scenario: BBQ score without ensemble
- **WHEN** BbqScore evaluates and Ensemble data is not available
- **THEN** confidence SHALL use Unknown for spread and stability-only via combined function

#### Scenario: BBQ score with ensemble
- **WHEN** BbqScore evaluates with Ensemble data showing low spread and stable forecast
- **THEN** confidence SHALL be High
