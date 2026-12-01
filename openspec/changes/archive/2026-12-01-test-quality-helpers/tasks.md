## 1. Assertion Helpers

- [x] 1.1 Add `Succeeded(ValidateOptionsResult)` to `src/Njord.Tests.Shared/ValidationAssert.cs`
- [x] 1.2 Add `src/Njord.Tests.Shared/FeatureAssert.cs` with `NoResult(PipelineEvent?)`

## 2. Migrate Call Sites

- [x] 2.1 Replace all `Assert.True(*.Succeeded)` with `ValidationAssert.Succeeded(*)` across validator test files
- [x] 2.2 Replace all `Assert.Null(Run(` with `FeatureAssert.NoResult(Run(` across feature test files

## 3. Timeout Standardization

- [x] 3.1 Replace all `Timeout = NNNNN` (without underscores) with underscore-separated equivalents

## 4. Validation

- [x] 4.1 Build: `dotnet build Njord.slnx`
- [x] 4.2 Run all test suites
- [x] 4.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
