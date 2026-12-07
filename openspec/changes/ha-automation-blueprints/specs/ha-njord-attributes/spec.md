## ADDED Requirements

### Requirement: Alert entities expose confidence attributes
ha-njord SHALL map the `confidence` (double, 0-100) and `confidence_level` (string: "low", "medium", "high") fields from njord alert entities to HA entity attributes on binary_sensor entities.

#### Scenario: Frost alert attributes
- **WHEN** njord sends a FrostAlertResult with Confidence 85 and Level High
- **THEN** the HA binary_sensor.njord_frost entity SHALL have attributes `confidence: 85` and `confidence_level: "high"`

### Requirement: Score entities expose window attributes
ha-njord SHALL map `best_start` (ISO datetime string), `best_hours` (int), and `confidence` / `confidence_level` from njord score entities to HA sensor entity attributes.

#### Scenario: OutdoorDay score attributes
- **WHEN** njord sends an OutdoorDayScoreResult with Score 78, BestStart 2026-12-08T10:00:00Z, BestHours 4, Confidence 72, Level Medium
- **THEN** the HA sensor.njord_outdoor_day entity SHALL have state "78" and attributes `best_start`, `best_hours`, `confidence`, `confidence_level`

### Requirement: Stability trend entity exposes breakdown attributes
ha-njord SHALL map `overall` (string: "stable", "drifting", "volatile", "unknown") and `variables` (dict of variable name to signal string) from the ForecastStability trend entity to HA sensor attributes.

#### Scenario: ForecastStability attributes
- **WHEN** njord sends a ForecastStabilityResult with Overall Stable and Variables {Temperature: Stable, WindSpeed: Drifting}
- **THEN** the HA sensor.njord_forecast_stability entity SHALL have state "stable" and attributes `variables: {temperature: "stable", wind_speed: "drifting"}`
