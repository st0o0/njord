---
paths:
  - "src/**/*.cs"
---

# Backend conventions

### C# (Njord-specific extensions)

Base rules: see Anvil C# Conventions. Additional Njord rules:

- Enum-to-wire and enum-to-enum mapping: extension method with exhaustive `switch`, names
  `ToProto()`, `ToDomain()`, `ToApiVariable()`. Hand-written wire mappings get one Theory per
  direction (`<Name>MappingTests`).
  API variable string names use `[JsonStringEnumMemberName]` on per-domain API enums in `Njord.OpenMeteo`
  with a cached `FrozenDictionary` lookup (`ApiVariableNames`), outside the switch convention.
- Every static class with `this` methods ends in `Extensions` and lives in a file of the same name; state
  extensions live next to, not inside, the state record.
- Mappings are extension methods in static classes named `<Domain><Target>MappingExtensions` (file name = class
  name): no state, never in actors; names `ToProto`, `ToDomain`, `ToMessage`, never `Map*`.
  Protobuf timestamps via `ToTimestamp()`.
- No em dashes in code, docs or commit messages.

### Akka (Njord-specific extensions)

Base rules (actor design, messaging, persistence, state management): see Anvil Akka.NET conventions.
Njord-specific patterns and overrides below. Rules apply to production code.

- **Terp setup chain.** `XxxSetup : ISetup<T>` (Terp.Hosting), chained via `builder.Setups().Add<T>()`
  in `Program.cs`; `AkkaSetup : ActorSystemSetup` (Terp.Akka.Hosting) is the single actor system.
  Each library registers its actors via `services.AddActorRegistration<T>()`
  (`Terp.Akka.Hosting.IActorRegistration`); `AkkaSetup.BuildSystem` calls
  `builder.ApplyRegistrations(serviceProvider)` to apply them all.
- **Actor resolution by marker.** `Context.TryGetActor<IPollManager>(out var m)` - markers in `ActorKeys.cs`.
- **PipeTo mappers are pure** - log in the result handler, not in the mapper:
  ```csharp
  pipeline.Ask<RequestForecastSinkResponse>(new RequestForecastSink(_attachId), _timeouts.Admission).PipeTo(Self,
      success: response => response,
      failure: ex => new RequestForecastSinkFailed(_attachId, ex));
  ```
- **Naming override.** Beyond Anvil's `*Manager`/`*Worker`/`*Actor`, Njord allows domain-role names
  for actors that don't fit those categories (`BudgetTracker`, `OpenMeteoGateway`, `ForecastPipeline`).
  `*State` is reserved for immutable state records.
- **State is an immutable record** (differs from Anvil's mutable `sealed class` pattern).
  `<Actor>State.cs` is an immutable record (never nested); `Empty` static; `Apply(event)` returns
  a new state; `ProcessCommand` returns `(State, Event)` for persistent actors. Logic lives in
  state extensions, not inside the record.
- **Messages extension.** `VerbNounRejected` where the domain has it, in addition to
  `Completed`/`Failed`. `Failed` always carries `Exception Cause`.
- **Sharding.** One `ShardMessageExtractor` in `Njord.Polling` matching `IWith*Id` interfaces, never
  concrete types. PollWorker opts out of passivation.
- **Logging.** `private readonly ILoggingAdapter _log = Context.GetLogger();` (inline, readonly, `_log`).
  Akka logs through the host logger factory (`AddLoggerFactory()` in `AkkaSetup`).
- **Persistence records** in `Njord.Persistence` are positional, `DateTimeOffset`/`TimeSpan` (never ticks),
  past-tense events (`DomainPolled`), `Persisted<Name>State` snapshots, new members nullable or defaulted,
  closed sets as `Persisted*` enums with explicit values.
  State <-> record mapping in `<Owner>PersistenceMappingExtensions`, state -> contract in
  `<Owner>MessageMappingExtensions`. Every enum starts with `Unknown = 0` (`[Flags]` enums with `None = 0`); persistence enums also have explicit `int` values that are never changed, reordered or reused, pinned in `WireFormatTests` (the Akka.NET Newtonsoft serializer stores `$type` names and numbers, and omits default values, so an absent enum property reads as `Unknown`). A stored `Unknown` is rejected by the `ToDomain` switches, never mapped to a real member. `PollingStarted.DomainIntervals` is a list of `PersistedDomainInterval(Domain, Interval)` entries, not a dictionary. The stored format changed in the release that introduced `Unknown = 0` in the persistence enums: journals and snapshots written by earlier versions cannot be read (recovery throws on the stored `Unknown`), so the data directory must be reset when upgrading. After `SaveSnapshotSuccess`: `DeleteMessages(seqNr)` +
  `DeleteSnapshots(seqNr - 1)`.
- **Health checks ask the actors** (`PipelineHealthCheck` -> `PollManager`, `BudgetHealthCheck` ->
  `BudgetTracker`) with a 3 s timeout, degrade when the actor is missing or silent, and keep the
  rule in an `internal static Evaluate(...)`. The host adds `data-directory` (Sqlite only).
  `/healthz`: 200 Healthy/Degraded, 503 Unhealthy; `/alive` is unconditional.

### Metrics

Base metrics pattern (one meter per domain, naming, tags): see Anvil Observability conventions.

- Meters: `Njord.OpenMeteo`, `Njord.Budget`, `Njord.Polling`, `Njord.Pipeline` - each in an
  `internal static class Telemetry` with `MeterName` and `internal static readonly` instruments;
  `TelemetrySetup` registers them via `.AddMeter()`, so a new meter is added there.
- Names `njord_<area>_<name>` in snake_case. Exported via OpenTelemetry Prometheus exporter.
