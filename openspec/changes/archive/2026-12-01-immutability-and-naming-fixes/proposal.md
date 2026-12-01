## Why

A codebase audit found a copy-paste bug in `BudgetSetup` where the BackoffSupervisor child actor is named `"gateway"` instead of `"budget-tracker"`, producing wrong actor paths and log categories in production. The same audit flagged mutable `Dictionary` types on the `StartPolling` message and `PollManagerState` record, violating the project convention that messages and state records must be immutable.

## What Changes

- Fix the BackoffOnFailure child actor name in `BudgetSetup` from `"gateway"` to `"budget-tracker"`.
- Change `StartPolling.DomainIntervals` from `Dictionary<int, TimeSpan>` to `IReadOnlyDictionary<int, TimeSpan>`.
- Change `PollManagerState.DomainIntervals` from `Dictionary<int, TimeSpan>` to `IReadOnlyDictionary<int, TimeSpan>`.
- Change `PollManager.BuildDomainIntervals` return type to `IReadOnlyDictionary<int, TimeSpan>`.

## Non-goals

- **DomainCallConfig setters**: The `{ get; set; }` properties are required by the `IConfigureOptions<T>.Configure` pattern. Not a violation.
- **PollingStarted persistence record**: Keeps concrete `Dictionary` for Newtonsoft.Json deserialization compatibility.
- **PersistedPollWorkerState**: Keeps concrete `List` for the same reason.
- No API budget impact: this change does not alter polling behavior.

## Capabilities

### New Capabilities

- `immutability-fixes`: Fix actor naming bug and enforce immutable collection types on messages and state records in the polling subsystem.

### Modified Capabilities

(none)

## Impact

- `Njord.Budget/Configuration/BudgetSetup.cs` -- actor name fix
- `Njord.Messages/Polling/StartPolling.cs` -- type change
- `Njord.Polling/PollManagerState.cs` -- type change
- `Njord.Polling/PollManager.cs` -- return type change
- No test changes expected: `Dictionary<K,V>` implements `IReadOnlyDictionary<K,V>`, so all existing test call sites remain valid.
