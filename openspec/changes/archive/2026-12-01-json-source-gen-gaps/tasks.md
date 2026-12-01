## 1. Source-gen declarations

- [x] 1.1 Add `[JsonSerializable(typeof(long[]))]` and `[JsonSerializable(typeof(double?[]))]` to `src/Njord.OpenMeteo/Http/OpenMeteoJsonContext.cs`.

## 2. Update call sites

- [x] 2.1 In `src/Njord.OpenMeteo/Ensemble/EnsembleResponseMappingExtensions.cs:31`, replace `JsonSerializer.Deserialize<long[]>(...)` with the source-gen overload using `OpenMeteoJsonContext.Default`.
- [x] 2.2 In `src/Njord.OpenMeteo/Ensemble/EnsembleResponseMappingExtensions.cs:72`, replace `JsonSerializer.Deserialize<double?[]>(...)` with the source-gen overload using `OpenMeteoJsonContext.Default`.

## 3. Validation

- [x] 3.1 Build: `dotnet build Njord.slnx`
- [x] 3.2 Run all test suites
- [x] 3.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
