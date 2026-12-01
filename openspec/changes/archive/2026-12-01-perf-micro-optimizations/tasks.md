## 1. Correlate two-pointer

- [x] 1.1 Rewrite `ForecastQueries.Correlate` in `src/Njord.Core/Domain/ForecastQueries.cs` to use a two-pointer merge.

## 2. FeatureEngine tag caching

- [x] 2.1 In `src/Njord.Pipeline/Stream/FeatureEngine.cs`, cache the skip-path telemetry tags and handler names.

## 3. SeriesAccess span

- [x] 3.1 In `src/Njord.OpenMeteo/Mapping/SeriesAccess.cs`, change `AnyAt` params to `ReadOnlySpan` and replace LINQ with a loop.

## 4. Validation

- [x] 4.1 Build: `dotnet build Njord.slnx`
- [x] 4.2 Run all test suites
- [x] 4.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
