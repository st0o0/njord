## MODIFIED Requirements

### Requirement: FeatureContext includes poll history
`FeatureContext<TInput>` SHALL provide `Current` (the latest projected input), `History` (a list of projected inputs from past polls, most recent first, length = `PollDepth + 1`), `Now` (`DateTimeOffset`), and `Stability` (`StabilityMap`). When fewer polls than `PollDepth` have occurred since startup, `History` SHALL contain only the available entries. When fewer than 2 polls exist, `Stability` SHALL be `StabilityMap.Empty`.

#### Scenario: Feature with PollDepth 0 receives current only
- **WHEN** a feature declares `PollDepth = 0`
- **THEN** `FeatureContext.History` SHALL have exactly one entry (the current input)

#### Scenario: Feature with PollDepth 8 receives up to 9 entries
- **WHEN** a feature declares `PollDepth = 8` and 20 polls have occurred
- **THEN** `FeatureContext.History` SHALL have exactly 9 entries (current + 8 previous)

#### Scenario: Insufficient polls
- **WHEN** a feature declares `PollDepth = 8` but only 3 polls have occurred
- **THEN** `FeatureContext.History` SHALL have 3 entries, not 9

#### Scenario: Stability available on context
- **WHEN** a feature evaluates after 4 polls for a location
- **THEN** `FeatureContext.Stability` SHALL contain a computed StabilityMap with entries for all ForecastParams variables present in the ring

#### Scenario: Stability empty on first poll
- **WHEN** a feature evaluates on the first poll for a location
- **THEN** `FeatureContext.Stability` SHALL be StabilityMap.Empty

### Requirement: Alert confidence from ensemble spread
Alert features that require ensemble data SHALL access confidence through the ensemble forecast in their typed input, not through a field on ForecastPoint. Confidence SHALL be derived by combining Ensemble spread (via `ConfidenceThresholds.LevelFor`) with forecast stability (via `FeatureContext.Stability`) using the combined confidence function. When ensemble data is absent, the spread component SHALL be `ConfidenceLevel.Unknown` and confidence SHALL be determined by stability alone (via the combined function). The hard-coded `ConfidenceLevel.Medium` default SHALL no longer be used.

#### Scenario: Alert with ensemble and stability calculates combined confidence
- **WHEN** FrostAlert evaluates with ensemble data showing low temperature spread and temperature stability Stable
- **THEN** it SHALL combine High (from spread) with Stable (from stability) to produce High confidence

#### Scenario: Alert without ensemble uses stability-only confidence
- **WHEN** PressureDropAlert evaluates without ensemble data and pressure stability is Drifting
- **THEN** confidence SHALL combine Unknown (no spread) with Drifting to produce Medium confidence

#### Scenario: Ensemble data not yet polled
- **WHEN** FrostAlert evaluates but the Ensemble domain has not completed its first poll
- **THEN** `Project` SHALL return null (required domain missing) and the alert SHALL not fire until both Forecast and Ensemble data are available

#### Scenario: Alert that previously hard-coded Medium now computes confidence
- **WHEN** SmogRiskAlert evaluates (previously used ConfidenceLevel.Medium)
- **THEN** confidence SHALL be computed from the combined function using its key variables' spread and stability
