## 1. Core types (StabilityMap)

- [x] 1.1 Add `StabilitySignal` enum to `src/Njord.Core/Domain/StabilitySignal.cs` (Unknown=0, Stable=1, Drifting=2, Volatile=3) and `VariableStability` readonly record struct (Signal, Magnitude) to same file.
- [x] 1.2 Add `StabilityMap` to `src/Njord.Core/Domain/StabilityMap.cs`: dictionary of ForecastParams → VariableStability, `Get(ForecastParams)`, `Overall` property (worst signal), `Empty` static property, static factory `Compute(RingBuffer<LocationForecast>, DateTimeOffset, double stableThreshold, double volatileThreshold)`.
- [x] 1.3 Tests in `src/Njord.Core.Tests/Domain/StabilityMapTests.cs`: Empty map, single variable stable/drifting/volatile, multiple variables with Overall, insufficient data (< 2 polls), monotonic direction detection.

## 2. Combined confidence

- [x] 2.1 Add `CombinedConfidence.Compute(ConfidenceLevel spread, StabilitySignal stability)` static method to `src/Njord.Messages/Alerts/CombinedConfidence.cs` implementing the truth table from the spec.
- [x] 2.2 Tests in `src/Njord.Messages.Tests/Alerts/CombinedConfidenceTests.cs`: Theory covering all 16 combinations from the truth table.

## 3. FeatureContext and FeatureRule changes

- [x] 3.1 Add `StabilityMap Stability` parameter to `FeatureContext<TInput>` in `src/Njord.Core/Domain/FeatureContext.cs` (default `StabilityMap.Empty` for backward compat in tests).
- [x] 3.2 Update `FeatureRule<TInput>.BuildContext` in `src/Njord.Messages/Results/FeatureRule.cs` to compute StabilityMap internally from the ring (no IFeatureRule signature change needed).
- [x] 3.3 IFeatureRule.Execute signature unchanged -- StabilityMap is computed inside BuildContext. No callers need updating.
- [x] 3.4 No test changes needed -- backward compatible via internal computation.

## 4. FeatureEngine stability computation

- [x] 4.1 StabilityMap is now computed inside `FeatureRule.BuildContext` -- FeatureEngine does not need to compute or pass it. No FeatureEngine changes required.
- [x] 4.2 Tests in `src/Njord.Pipeline.Tests/Stream/FeatureEngineTests.cs`: verify StabilityMap is computed and passed to features, verify not computed for model-specific data.

## 5. Make ForecastEnsembleInput Ensemble nullable

- [x] 5.1 Change `ForecastEnsembleInput.Ensemble` to `DomainForecast<EnsemblePoint>?` in `src/Njord.Core/Domain/FeatureInputs.cs`. Update all existing consumers (FireRisk, CoastalFlood, etc.) to handle nullable Ensemble.
- [x] 5.2 Add `OptionalEnsemble` field to `DomainRequirements` in `src/Njord.Core/Domain/DomainRequirements.cs` if not already present. Verify HasFields does not gate on optional params.

## 6. Migrate Forecast-only alerts to ForecastEnsembleInput + combined confidence

- [x] 6.1 Migrate alerts that currently use `ForecastInput` and hard-code `ConfidenceLevel.Medium`: FogAlert, IceAlert, HumidityAlert, PressureDropAlert, VisibilityAlert, TropicalNightAlert, ShowerAlert, RainProbabilityAlert, MigraineRiskAlert. Each: change input type to `ForecastEnsembleInput`, add spread param to OptionalEnsemble in requirements, update `Project` to accept null Ensemble, replace hard-coded confidence with `CombinedConfidence.Compute(spread, stability)`.
- [x] 6.2 Update alerts that already use Ensemble spread (FrostAlert, HeatAlert, StormAlert, HeavyRainAlert, SnowAlert, WindChillAlert, ThunderstormAlert, FireRisk, CoastalFlood) to also integrate stability via `CombinedConfidence.Compute`.
- [x] 6.3 Update multi-domain alerts that hard-code confidence (SmogRiskAlert, CompoundHeatStressAlert, PollenBlastAlert, SwimmingConditionsAlert) to use combined confidence.
- [x] 6.4 Update all affected alert tests in `src/Njord.Features.Tests/Alerts/` to verify confidence is computed rather than hard-coded. Add test cases for with-ensemble and without-ensemble scenarios.

## 7. ForecastStability trend feature

- [x] 7.1 Add `ForecastStabilityConfig` to `src/Njord.Features/Trends/ForecastStability/ForecastStabilityConfig.cs` (Enabled default false, StableThreshold 0.5, VolatileThreshold 2.0).
- [x] 7.2 Add `ForecastStabilityResult` to `src/Njord.Messages/Results/Trends/ForecastStabilityResult.cs` extending TrendFeatureResult.
- [x] 7.3 Add `ForecastStability` feature to `src/Njord.Features/Trends/ForecastStability/ForecastStability.cs`: reads Stability from FeatureContext, returns ForecastStabilityResult.
- [x] 7.4 Register in `ServiceCollectionExtensions.AddFeatures` via `AddFeature<ForecastStability, ForecastStabilityConfig>()`.
- [x] 7.5 Add entry to `docs/data/features.json`.
- [x] 7.6 Tests in `src/Njord.Features.Tests/Trends/ForecastStabilityTests.cs`.

## 8. Validation

- [x] 8.1 `dotnet build src/Njord.slnx` -- zero warnings.
- [x] 8.2 `dotnet format src/Njord.slnx --verify-no-changes`.
- [x] 8.3 Run all test projects: `dotnet run --project src/Njord.Core.Tests/Njord.Core.Tests.csproj`, `dotnet run --project src/Njord.Messages.Tests/Njord.Messages.Tests.csproj`, `dotnet run --project src/Njord.Pipeline.Tests/Njord.Pipeline.Tests.csproj`, `dotnet run --project src/Njord.Features.Tests/Njord.Features.Tests.csproj`, `dotnet run --project src/Njord.Grpc.Tests/Njord.Grpc.Tests.csproj`, `dotnet run --project src/Njord.OpenMeteo.Tests/Njord.OpenMeteo.Tests.csproj`, `dotnet run --project src/Njord.Budget.Tests/Njord.Budget.Tests.csproj`, `dotnet run --project src/Njord.Polling.Tests/Njord.Polling.Tests.csproj`, `dotnet run --project src/Njord.Architecture.Tests/Njord.Architecture.Tests.csproj`, `dotnet run --project src/Njord.IntegrationTests/Njord.IntegrationTests.csproj`.
- [x] 8.4 Verify `dotnet run --project src/Njord.Persistence.Tests/Njord.Persistence.Tests.csproj` still passes (no persistence changes but snapshot tests may catch breaks).
