## Context

A codebase audit identified a copy-paste bug and three mutable collection types that violate project conventions. All changes are in the polling subsystem and are mechanical type/string fixes.

## Goals / Non-Goals

**Goals:**
- Fix the BudgetTracker child actor name from `"gateway"` to `"budget-tracker"`.
- Enforce immutability at the type level for `StartPolling.DomainIntervals` and `PollManagerState.DomainIntervals`.

**Non-Goals:**
- Changing persistence records (`PollingStarted`, `PersistedPollWorkerState`) -- they need concrete mutable types for Newtonsoft.Json deserialization.
- Changing `DomainCallConfig` -- its mutable setters are required by the `IConfigureOptions<T>` pattern.

## Decisions

**Use `IReadOnlyDictionary<int, TimeSpan>` over `ImmutableDictionary`**: The dictionary is built once in `PollManager.BuildDomainIntervals` and never mutated. `IReadOnlyDictionary` is the lightest contract that prevents mutation without forcing a copy. `Dictionary<K,V>` already implements `IReadOnlyDictionary<K,V>`, so no allocation changes occur.

**Keep `PollManager.BuildDomainIntervals` returning `Dictionary` internally, cast at the boundary**: The method builds a dictionary incrementally. It returns the concrete dictionary, and the `IReadOnlyDictionary` typing on `PollManagerState` and `StartPolling` enforces the read-only contract at the consumer boundary.

## Risks / Trade-offs

No risks. All changes are source-compatible: `Dictionary<K,V>` is assignable to `IReadOnlyDictionary<K,V>`, so callers (including tests) require no changes.
