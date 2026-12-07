## ADDED Requirements

### Requirement: OutdoorDay composite assessment
The system SHALL provide an `OutdoorDay` feature of `OutputKind.Score`, `FeatureCategory.Lifestyle`. It SHALL require Forecast (Temperature, Humidity, WindSpeed, Precipitation, UvIndex, CloudCover), AirQuality (Pm25, Pollen), and OptionalEnsemble (TemperatureSpread). It SHALL produce a 0-100 composite score from weighted sub-scores: comfort (temperature + humidity + wind, weight 0.4), precipitation risk (weight 0.2), air quality (PM2.5 + pollen, weight 0.2), UV safety (weight 0.1), cloud cover (weight 0.1). It SHALL identify the best contiguous window using the window calculation helper. Confidence SHALL use the combined confidence function from Phase 1.

#### Scenario: Good outdoor day
- **WHEN** temperature is 20-25 C, humidity 40-60%, wind < 20 km/h, no rain, PM2.5 < 10, UV < 6, pollen low
- **THEN** the score SHALL be >= 80 and the best window SHALL cover most daylight hours

#### Scenario: Poor outdoor day
- **WHEN** heavy rain forecast all day, PM2.5 > 50, temperature < 5 C
- **THEN** the score SHALL be < 30

#### Scenario: Partial day with morning window
- **WHEN** morning is clear and warm but afternoon has thunderstorms
- **THEN** the best window SHALL identify the morning hours and the score SHALL reflect the best window, not the full day average

#### Scenario: Missing air quality data
- **WHEN** AirQuality domain has not polled yet
- **THEN** the feature SHALL not evaluate (Project returns null)

### Requirement: GardenCare composite assessment
The system SHALL provide a `GardenCare` feature of `OutputKind.Score`, `FeatureCategory.Lifestyle`. It SHALL require Forecast (Temperature, Humidity, WindSpeed, Precipitation, SoilMoisture0To1Cm, Evapotranspiration), AirQuality (Pm25), and OptionalEnsemble (TemperatureSpread). It SHALL produce a 0-100 score weighted: soil conditions (moisture + evapotranspiration, weight 0.3), weather window (no rain + mild wind, weight 0.3), temperature comfort for plants (weight 0.2), air quality for outdoor work (weight 0.2). Best window SHALL prefer consecutive dry hours.

#### Scenario: Ideal gardening day
- **WHEN** soil moist, no rain, mild temperature 15-25 C, low wind, good air
- **THEN** score SHALL be >= 75

#### Scenario: Post-rain day
- **WHEN** rain stops at 10:00, soil very moist, afternoon dry
- **THEN** best window SHALL start after rain stops and score SHALL reflect manageable conditions

### Requirement: ExerciseWindow composite assessment
The system SHALL provide an `ExerciseWindow` feature of `OutputKind.Score`, `FeatureCategory.Lifestyle`. It SHALL require Forecast (Temperature, ApparentTemperature, Humidity, WindSpeed, Precipitation, UvIndex), AirQuality (Pm25), OptionalEnsemble (TemperatureSpread), and OptionalMarine (SwellWaveHeight for coastal locations). It SHALL produce a 0-100 score weighted: thermal comfort (apparent temperature in sport zone 10-22 C, weight 0.3), air quality (PM2.5, weight 0.25), precipitation risk (weight 0.2), UV exposure (weight 0.15), wind comfort (weight 0.1). Marine data, when available, SHALL add a coastal activity bonus for calm seas.

#### Scenario: Perfect running weather
- **WHEN** apparent temperature 15 C, low humidity, no rain, PM2.5 < 15, UV moderate
- **THEN** score SHALL be >= 85

#### Scenario: Too hot for exercise
- **WHEN** apparent temperature > 35 C, high humidity, PM2.5 elevated
- **THEN** score SHALL be < 30 and confidence SHALL reflect forecast certainty

### Requirement: Composite config pattern
Each composite feature SHALL have a config class `<Name>Config : IConfigSection` with section name `Njord:Features:<Name>`, `Enabled` (default false), and `WindowHours` (default 4, the width of the best-window search). Optionally sub-score weight overrides.

#### Scenario: Default config
- **WHEN** no config override is provided
- **THEN** OutdoorDay SHALL be disabled with WindowHours = 4

#### Scenario: Custom window
- **WHEN** user sets WindowHours = 6
- **THEN** the best window search SHALL find the best contiguous 6-hour block
