## ADDED Requirements

### Requirement: BudgetTracker actor path uses correct name

The BackoffSupervisor child actor for `BudgetTracker` SHALL be named `"budget-tracker"`, matching the supervisor's purpose and the actor it wraps.

#### Scenario: BudgetTracker actor path in logs

- **WHEN** the BudgetTracker actor starts under its BackoffSupervisor
- **THEN** the actor path SHALL contain `budget-tracker` as the child name, not `gateway`

### Requirement: StartPolling message exposes read-only domain intervals

The `StartPolling` message SHALL expose its domain intervals collection as `IReadOnlyDictionary<int, TimeSpan>` to enforce message immutability at the type level.

#### Scenario: StartPolling constructed with dictionary

- **WHEN** `PollManager` constructs a `StartPolling` message with domain intervals
- **THEN** the `DomainIntervals` property SHALL be typed as `IReadOnlyDictionary<int, TimeSpan>`
- **THEN** existing callers passing `Dictionary<int, TimeSpan>` SHALL compile without changes

### Requirement: PollManagerState exposes read-only domain intervals

The `PollManagerState` record SHALL store domain intervals as `IReadOnlyDictionary<int, TimeSpan>` to enforce state immutability at the type level.

#### Scenario: PollManagerState created with intervals

- **WHEN** `PollManagerState.Create` builds a new state with domain intervals
- **THEN** the `DomainIntervals` property SHALL be typed as `IReadOnlyDictionary<int, TimeSpan>`

### Requirement: BuildDomainIntervals returns read-only dictionary

The `PollManager.BuildDomainIntervals` method SHALL return `IReadOnlyDictionary<int, TimeSpan>` instead of a mutable `Dictionary`.

#### Scenario: BuildDomainIntervals return type

- **WHEN** `BuildDomainIntervals` computes intervals from polling options and domain requirements
- **THEN** the return type SHALL be `IReadOnlyDictionary<int, TimeSpan>`
