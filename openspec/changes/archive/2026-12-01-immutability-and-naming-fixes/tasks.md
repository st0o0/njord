## 1. Bug Fix

- [x] 1.1 In `src/Njord.Budget/Configuration/BudgetSetup.cs:28`, change `"gateway"` to `"budget-tracker"` in the `BackoffOnFailure` call.

## 2. Immutability

- [x] 2.1 In `src/Njord.Messages/Polling/StartPolling.cs`, change `Dictionary<int, TimeSpan>` to `IReadOnlyDictionary<int, TimeSpan>` for the `DomainIntervals` parameter.
- [x] 2.2 In `src/Njord.Polling/PollManagerState.cs:32`, change `Dictionary<int, TimeSpan>` to `IReadOnlyDictionary<int, TimeSpan>` for the `DomainIntervals` property.
- [x] 2.3 In `src/Njord.Polling/PollManager.cs`, change the `BuildDomainIntervals` return type to `IReadOnlyDictionary<int, TimeSpan>`.

## 3. Validation

- [x] 3.1 Build the solution: `dotnet build Njord.slnx`
- [x] 3.2 Run affected test suites:
  - `dotnet run --project Njord.Polling.Tests/Njord.Polling.Tests.csproj`
  - `dotnet run --project Njord.Budget.Tests/Njord.Budget.Tests.csproj`
  - `dotnet run --project Njord.Persistence.Tests/Njord.Persistence.Tests.csproj`
  - `dotnet run --project Njord.IntegrationTests/Njord.IntegrationTests.csproj`
- [x] 3.3 Run format check: `dotnet format Njord.slnx --verify-no-changes`
