## ADDED Requirements

### Requirement: Combined confidence function
The system SHALL provide a `CombinedConfidence` static method that takes a `ConfidenceLevel` from Ensemble spread and a `StabilitySignal` from forecast stability and returns a final `ConfidenceLevel`. The combination logic SHALL be:

| Spread Level | Stability | Result |
|---|---|---|
| High | Stable | High |
| High | Drifting | Medium |
| High | Volatile | Medium |
| High | Unknown | High |
| Medium | Stable | Medium |
| Medium | Drifting | Medium |
| Medium | Volatile | Low |
| Medium | Unknown | Medium |
| Low | Stable | Medium |
| Low | Drifting | Low |
| Low | Volatile | Low |
| Low | Unknown | Low |
| Unknown | Stable | Medium |
| Unknown | Drifting | Medium |
| Unknown | Volatile | Low |
| Unknown | Unknown | Medium |

#### Scenario: Both signals agree high
- **WHEN** Ensemble spread indicates High confidence and forecast stability is Stable
- **THEN** combined confidence SHALL be High

#### Scenario: Spread high but forecast volatile
- **WHEN** Ensemble spread indicates High confidence but stability is Volatile
- **THEN** combined confidence SHALL degrade to Medium

#### Scenario: Low spread with stability rescue
- **WHEN** Ensemble spread indicates Low confidence but stability is Stable
- **THEN** combined confidence SHALL be Medium (stability partially compensates)

#### Scenario: Both signals indicate uncertainty
- **WHEN** Ensemble spread indicates Low and stability is Volatile
- **THEN** combined confidence SHALL be Low

#### Scenario: Missing ensemble, stable forecast
- **WHEN** Ensemble spread is Unknown (no ensemble data) and stability is Stable
- **THEN** combined confidence SHALL be Medium

### Requirement: Alerts use combined confidence
Every alert feature that consumes Forecast data SHALL compute confidence using the combined function. Features that also consume Ensemble data SHALL pass the spread-based ConfidenceLevel; features without Ensemble SHALL pass `ConfidenceLevel.Unknown` for the spread component. All features SHALL pass the StabilitySignal for their key variable from `FeatureContext.Stability`.

#### Scenario: Frost alert with ensemble and stability
- **WHEN** FrostAlert evaluates with ensemble spread indicating High and temperature stability Stable
- **THEN** confidence SHALL be High (combined from both signals)

#### Scenario: PressureDrop alert without ensemble
- **WHEN** PressureDropAlert evaluates without ensemble data and pressure stability is Drifting
- **THEN** confidence SHALL use Unknown for spread and Drifting for stability, resulting in Medium

#### Scenario: Alert that already used spread gains stability input
- **WHEN** StormAlert evaluates (already uses ensemble spread) and wind stability is Volatile
- **THEN** confidence SHALL combine the spread-based level with Volatile stability, potentially degrading confidence
