## ADDED Requirements

### Requirement: Composite input types
The system SHALL provide additional readonly record struct input types for composite features:
- `ForecastAqEnsembleInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<AirQualityPoint> AirQuality, DomainForecast<EnsemblePoint>? Ensemble)` -- for composites needing weather + air quality + optional ensemble.
- `ForecastAqMarineEnsembleInput(DomainForecast<ForecastPoint> Forecast, DomainForecast<AirQualityPoint> AirQuality, DomainForecast<MarinePoint>? Marine, DomainForecast<EnsemblePoint>? Ensemble)` -- for composites needing weather + air quality + optional marine + optional ensemble.

#### Scenario: Composite feature with three domains
- **WHEN** OutdoorDay is defined requiring Forecast + AQ + OptionalEnsemble
- **THEN** it SHALL use `ForecastAqEnsembleInput` with nullable Ensemble

#### Scenario: Composite feature with four domains
- **WHEN** ExerciseWindow is defined requiring Forecast + AQ + OptionalMarine + OptionalEnsemble
- **THEN** it SHALL use `ForecastAqMarineEnsembleInput` with nullable Marine and Ensemble
