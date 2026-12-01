## 1. New Mapping Extensions

- [x] 1.1 Create `src/Njord.Core/Domain/FeatureCategoryMappingExtensions.cs` with `ToWireName()` exhaustive switch for all 7 `FeatureCategory` values.
- [x] 1.2 Create `src/Njord.Core/DomainKindWireMappingExtensions.cs` with `ToWireName()` exhaustive switch for all 6 `DomainKind` values.

## 2. Replace ToString Sites

- [x] 2.1 In `src/Njord.Grpc/Mapping/ManifestMappingExtensions.cs:21`, replace `Category.ToString().ToLowerInvariant()` with `Category.ToWireName()`.
- [x] 2.2 In `src/Njord.Polling/PollWorkerMessageMappingExtensions.cs:14`, replace `d.Domain.ToString()` with `d.Domain.ToWireName()`.
- [x] 2.3 In `src/Njord.Polling/PollManager.cs:121`, replace `targets.Select(t => t.ToString())` with `targets.Select(t => t.Location.Name)`.

## 3. Tests

- [x] 3.1 Create `src/Njord.Core.Tests/Domain/FeatureCategoryMappingTests.cs` with Theory covering all enum values and exhaustiveness.
- [x] 3.2 Create `src/Njord.Core.Tests/DomainKindWireMappingTests.cs` with Theory covering all enum values and exhaustiveness.

## 4. Validation

- [x] 4.1 Build the solution: `dotnet build Njord.slnx`
- [x] 4.2 Run all test suites.
- [x] 4.3 Run format check: `dotnet format Njord.slnx --verify-no-changes`
