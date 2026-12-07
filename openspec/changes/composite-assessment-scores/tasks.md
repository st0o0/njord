## 1. ScoreFeatureResult confidence extension

- [x] 1.1 Add `ConfidenceLevel Level` and `double Confidence` to `ScoreFeatureResult` base in `src/Njord.Messages/Results/TypedFeatureResults.cs`. Update all existing score result records (OutdoorScoreResult, BbqScoreResult, LaundryScoreResult, SprayWindowScoreResult, SleepQualityScoreResult, AllergySeverityScoreResult, AsthmaRiskScoreResult) to include Level and Confidence parameters.
- [x] 1.2 Update existing score features in `src/Njord.Features/Scores/` to compute confidence via `CombinedConfidence.Compute`. Add OptionalEnsemble to their DomainRequirements. Update input types where needed.
- [x] 1.3 Update all existing score tests in `src/Njord.Features.Tests/Scores/` for the new constructor parameters and confidence computation.

## 2. Composite input types

- [x] 2.1 Add `ForecastAqEnsembleInput` and `ForecastAqMarineEnsembleInput` to `src/Njord.Core/Domain/FeatureInputs.cs` with nullable optional fields (Ensemble, Marine).

## 3. Shared scoring helpers

- [x] 3.1 Add `src/Njord.Features/Scores/Shared/ComfortScoring.cs`: static methods `ComfortScore(temperature, humidity, windSpeed)`, `PrecipitationRiskScore(precipitation, probability)`, `WindComfortScore(windSpeed)`, each returning 0.0-1.0.
- [x] 3.2 Add `src/Njord.Features/Scores/Shared/AirQualityScoring.cs`: `AirQualityScore(pm25, pollen)` returning 0.0-1.0.
- [x] 3.3 Add `src/Njord.Features/Scores/Shared/UvSafetyScoring.cs`: `UvSafetyScore(uvIndex)` returning 0.0-1.0.
- [x] 3.4 Add `src/Njord.Features/Scores/Shared/WindowCalculation.cs`: `BestWindow` static method per spec.
- [x] 3.5 Tests in `src/Njord.Features.Tests/Scores/Shared/`: ComfortScoringTests, AirQualityScoringTests, UvSafetyScoringTests, WindowCalculationTests.

## 4. OutdoorDay composite

- [x] 4.1 Add `OutdoorDayConfig` to `src/Njord.Features/Scores/OutdoorDay/OutdoorDayConfig.cs` (Enabled false, WindowHours 4).
- [x] 4.2 Add `OutdoorDayScoreResult` to `src/Njord.Messages/Results/Scores/OutdoorDayScoreResult.cs`.
- [x] 4.3 Add `OutdoorDayScore` feature to `src/Njord.Features/Scores/OutdoorDay/OutdoorDayScore.cs`: uses ForecastAqEnsembleInput, weighted sub-scores, window calculation, combined confidence.
- [x] 4.4 Register via `AddFeature` in `ServiceCollectionExtensions.AddFeatures`.
- [x] 4.5 Tests in `src/Njord.Features.Tests/Scores/OutdoorDay/OutdoorDayScoreTests.cs`.

## 5. GardenCare composite

- [x] 5.1 Add `GardenCareConfig` to `src/Njord.Features/Scores/GardenCare/GardenCareConfig.cs` (Enabled false, WindowHours 4).
- [x] 5.2 Add `GardenCareScoreResult` to `src/Njord.Messages/Results/Scores/GardenCareScoreResult.cs`.
- [x] 5.3 Add `GardenCareScore` feature to `src/Njord.Features/Scores/GardenCare/GardenCareScore.cs`.
- [x] 5.4 Register via `AddFeature`.
- [x] 5.5 Tests in `src/Njord.Features.Tests/Scores/GardenCare/GardenCareScoreTests.cs`.

## 6. ExerciseWindow composite

- [x] 6.1 Add `ExerciseWindowConfig` to `src/Njord.Features/Scores/ExerciseWindow/ExerciseWindowConfig.cs` (Enabled false, WindowHours 4).
- [x] 6.2 Add `ExerciseWindowScoreResult` to `src/Njord.Messages/Results/Scores/ExerciseWindowScoreResult.cs`.
- [x] 6.3 Add `ExerciseWindowScore` feature to `src/Njord.Features/Scores/ExerciseWindow/ExerciseWindowScore.cs`: uses ForecastAqMarineEnsembleInput.
- [x] 6.4 Register via `AddFeature`.
- [x] 6.5 Tests in `src/Njord.Features.Tests/Scores/ExerciseWindow/ExerciseWindowScoreTests.cs`.

## 7. Documentation and registration

- [x] 7.1 Add OutdoorDay, GardenCare, ExerciseWindow entries to `docs/data/features.json`.

## 8. Validation

- [x] 8.1 `dotnet build src/Njord.slnx` -- zero warnings.
- [x] 8.2 `dotnet format src/Njord.slnx --verify-no-changes`.
- [x] 8.3 Run all test projects per AGENTS.md validation commands.
