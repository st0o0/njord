# njörðr

## Project

njord - Multi-domain weather intelligence for Home Assistant. A .NET service (Docker container)
on Akka.NET + Akka.Streams: polls the Open-Meteo APIs (weather forecast, ensemble, air quality,
flood, marine) per location, evaluates feature rules on the data, and serves it to Home Assistant
over gRPC (the ha-njord integration).

## Conventions reference

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.
- Terp / Terp.Akka are the foundation library: use them before hand-rolling hosting, actor registration, actor lookup or backoff. Rules: https://anvil.st0o0.net/terp/usage, API index: https://terp.noneedconcept.org/llms.txt

Below are Njord-specific extensions and overrides. When a rule here conflicts with Anvil, this file wins.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`. Exception: the `ApiVariableNames` lookup in `Njord.OpenMeteo` (see `.claude/rules/backend-conventions.md`, section C#).
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

### Akka.NET

- Domain state lives in its own `<Actor>State.cs` (never as fields on the actor, never nested), changed only through `Apply(...)`; never send the state object to callers. Njord state is an immutable record (see `.claude/rules/backend-conventions.md`, section Akka).
- Never pass `IActorRef` as a constructor parameter; resolve actors with `Context.GetActor<TMarker>()` / `TryGetActor<TMarker>()`, and create actors with DI dependencies via `resolver.Props<T>()` in production code (tests: see `.claude/rules/testing.md`).
- Use `PipeTo(Self, success:, failure:)` with a project-owned `XxxFailed(Exception Cause)` record; never `ContinueWith`.
- Akka.Streams: check the built-in stages first (for asking an actor the `.Ask<T>(actor, timeout)` stage); write a custom `GraphStage` or `SelectAsync` + `actor.Ask` only when no built-in stage does the job.
- Akka.Streams: stage lambdas use only their parameters and injected services; never close over actor fields, `Context`, `Sender` or other mutable state. A stream continues after a failing element only via Terp's `.ResumeOnError(log)`; never a silent resume strategy.
- Persistence: snapshot only `_state.GetPersistenceState()` at an interval (`LastSequenceNr % SnapshotInterval == 0`), never unconditionally; persistence DTOs are extend-only records. Never call `Persist`/`PersistAll` inside a `DeferAsync` callback: the events are written, but commands are no longer stashed and the actor stops processing commands afterwards.
- A backoff supervisor is optional; if a persistent actor is wrapped, use `BackoffOnStop`, never `BackoffOnFailure`; shard and region entities are never wrapped.
- Actors log with `ILoggingAdapter` (`Context.GetLogger()`), never `ILogger`; test actors with `TestProbe`s and never mock actors.

Details: `/akka/actor-design/`, `/akka/state-management/`, `/akka/messaging/`, `/akka/persistence/`, `/akka/streams/`, `/akka/supervision/`, `/akka/cluster/`, `/testing/actor-testing/`, `/observability/logging/`.

### API

- Options: register with `AddNjordOptions<T>()` / `AddNjordOptions<T, TValidator>()` (they bind `T.SectionName` and call `ValidateOnStart()`; options derived from other options and without a config section, such as `ActiveModels`, `DomainCallConfig` and `DomainRequirements`, use plain `AddOptions<T>()`) with a dedicated `IValidateOptions<T>` class, not an inline `.Validate(...)` lambda; never register `new MyOptions(...)` as a singleton.

Details: `/api/minimal-api/`, `/api/models-and-mapping/`, `/config/options-pattern/`, `/config/dependency-injection/`.

### Terp

- Use Terp before hand-rolling hosting, actor registration, actor lookup or backoff; check `https://terp.noneedconcept.org/llms.txt` before adding a helper.
- Configure the host with one `XxxSetup : ISetup<TTarget>` per concern, listed explicitly via `builder.Setups().Add<T>()` / `app.Setups().Add<T>()`; no registrations dumped in `Program.cs`.
- One actor system per host: a single class deriving from `ActorSystemSetup`; libraries declare actors with `IActorRegistration` (`services.AddActorRegistration<T>()`), applied with `builder.ApplyRegistrations(serviceProvider)` in `BuildSystem`.
- Find actors with `Context.GetActor<TMarker>()`, create them with `ResolveActor<T>()` / `Context.ResolveChildActor<T>(name)`; for per-entity actors use `WithEntityRegion<TKey>` with `IWithEntityId`, not a custom child-per-entity parent.
- Servus and Servus.Akka are retired: never add them to a project.

Details: `/terp/usage/`.

## Solution structure

10 production projects, one test project each (except Host), plus `Njord.Tests.Shared`.
The project tree is in `.claude/rules/solution-layout.md` (see Area guides).

Reference direction: Persistence <- Core <- Messages <- feature libraries
(OpenMeteo, Budget, Polling, Pipeline, Features, Grpc) <- Host. Core is the foundation (vocabulary +
domain logic + actor infra); Messages references Core and Akka.Streams (for ISinkRef/ISourceRef). Feature
libraries reference `Njord.Core` and `Njord.Messages`, never each other, never the Host; they reach each
other's actors through the markers in `ActorKeys.cs`. Registration stays central in the Host.

## Architecture guardrails

- **Feature-driven config.** The operator sets locations and feature toggles; the rest is derived.
  Fetched domains = union of the `Requirements` of the enabled features (`DomainRequirements`, OR-ed at startup and registered as `IOptions<DomainRequirements>`).
- **Every feature is a `FeatureRule<TInput>`** (an `IFeatureRule`) in `Njord.Features/<OutputKind>/<Feature>/`: a
  `FeatureDescriptor` (`Output` (`OutputKind`), `Category`, `Name` (the config section name), `Requirements`: a `DomainRequirements` of
  per-domain `XxxParams` flags, `PollDepth`, `EntityMetadata`: platform/device_class/icon/unit for HA entity definition), `Enabled` from its own config, `Project(LocationForecast)` to a typed
  input (null skips the rule) and `Evaluate(FeatureContext<TInput>)` returning one result event or null. Required
  flags gate dispatch (missing data skips the rule), `Optional*` flags are requested from the API but never gate.
  `FeatureEngine` runs only the enabled rules whose domain got new data and hands them a ring of the last
  `PollDepth + 1` forecasts for trends.
- **Every feature owns its config class** `<Name>Config : IConfigSection` with `SectionName`
  `Njord:Features:<Name>` (flat, no category in the path), `Enabled` and its options (thresholds); an optional
  `<Name>ConfigValidator`. Configs with array properties implement `IHasArrayDefaults` (array initialized to `[]`,
  defaults in a `static` property, filled by `ApplyDefaults()`). Registered via `AddFeature<TRule, TConfig>()` or
  `AddFeature<TRule, TConfig, TValidator>()` in `AddFeatures`. Feature names are globally unique; the description
  lives only in `docs/data/features.json` (hand-maintained, with the options and defaults).
- **Feature libraries are plain libraries.** `Njord.Features` references only Core and below; no feature project
  references another or an adapter (Grpc).
- **One `PollWorker` per location, per-domain independent timers.** No rounds, no waiting for all
  domains; each domain polls at its own configured interval (defaults from API update frequencies) with adaptive drift.
- **Streams for data flow, actors for lifecycle; the stable side owns the hubs.** Domain data and
  pipeline events travel as Akka.Streams (StreamRefs); requests, outcomes and scheduling as messages.
- **Gateway is stream-only.** PollWorker sends `FetchDomain` via Tell; the gateway's stream checks
  the budget gate (`BudgetGateStage`), fetches concurrently (`SelectAsyncUnordered`), routes replies
  (`FetchDomainCompleted`/`Failed`/`Rejected`) to the poll-worker shard region via `WireTap`, and feeds
  successes straight to the pipeline SinkRef (the stream's main sink). PollWorker owns a reply-timeout
  timer. `FetchDomainResponse` implements `IWithLocationId` for shard routing.
- **Pipeline owns both hubs** (`MergeHub` in, `BroadcastHub` out). All analysis state lives in the
  `FeatureEngine` closure, so a gateway restart loses nothing.
- **Never `Zip` domain sub-streams.** Domains arrive independently; rules see the current
  `LocationForecast` and, through the ring, earlier ones for trends.
- **Consumers are output adapters via SourceRef** (`GrpcConsumer`); no relay
  actors. No consumer slows the hub: bounded drop-oldest buffers.
- **gRPC is an adapter.** Resolve a marker, `ActorAsk` with a `Njord.Messages` message, map with `ToProto()`.
  `NjordGrpcService` (base `Proto.NjordService.NjordServiceBase`) is the single gRPC service.
- **Entity-first gRPC.** `EntityRegistry` builds entity definitions from `FeatureDescriptor.EntityMetadata` x
  locations at startup. `NjordGrpcService.GetManifest` returns them. `Subscribe` provides a unified stream
  (snapshot-on-connect, `EntityStateUpdate`, availability events).
  Mapping is generic per `OutputKind` (7 value types in `Mapping/`) instead of per feature.
  `EntityRegistry` maps `(FeatureResult type, location)` to entity_id. `GrpcConsumer` maintains entity
  state (`EntityStates`/`StaleEntities`) with a `BroadcastHub<Proto.EntityEvent>`.
  Proto-generated types live in `Njord.Grpc.Proto` and are referenced with the `Proto.` prefix.
- **`Njord.Messages` refs Core and Akka.Streams** (for `ISinkRef`/`ISourceRef`); all inter-actor messages
  including stream handshakes live in Messages (namespaces: Fetch, Polling, Stream, Results).
- **Rules emit typed `FeatureResult`s** (`AlertResult`, `ScoreResult`, `ConditionResult`, `TrendResult`,
  `ForecastResult`, `WeatherResult`, `ObservationResult` and their feature-specific records); gRPC delivers
  each as an `EntityStateUpdate` (per-OutputKind oneof).
- **`TimeProvider` everywhere**, never `DateTime.Now`/`UtcNow`.
- **Zone rules are tests** (`ArchitectureTests`): Persistence references no other Njord
  project, Core references neither Messages nor feature libraries, Messages reference no feature library, no
  Akka in Persistence and only Akka.Streams in Messages, feature libraries reference no other feature library and
  no adapter (Grpc), Grpc references no feature library, all classes sealed.

## Build & test

All commands run from `src/` (where `global.json` lives):

```powershell
dotnet build Njord.slnx
dotnet format Njord.slnx --verify-no-changes
```

Tests are xUnit v3 on Microsoft.Testing.Platform. Run the whole solution with
`dotnet test --solution Njord.slnx` from `src/`; run a single test project with `dotnet run --project <path>`:

```powershell
dotnet run --project Njord.Core.Tests/Njord.Core.Tests.csproj
dotnet run --project Njord.Core.Tests/Njord.Core.Tests.csproj -- -class "<FullyQualifiedName>"
```

All projects sequentially (each is its own process; parallel runs slow the actor tests):

```bash
for p in Njord.*Tests; do
  [ "$p" = Njord.Tests.Shared ] && continue
  dotnet run --project "$p/$p.csproj" --no-build
done
```

After any change run ALL test projects. Fix stale AGENTS.md/CLAUDE.md content as soon as you notice it.

Run the service with Docker Compose from the repo root (`docker compose -f docker-compose.dev.yml up -d --build`), never with `dotnet run`. Layers: `appsettings.json` (logging, Kestrel only),
`appsettings.Development.json`, environment variables (`Njord__Persistence__DataPath`), `appsettings.Example.json`
(template), `docker-compose.example.yml` (repo root).

Other checks (repo root, local only): `openspec validate --all --no-interactive`,
`bash scripts/check-openspec-root.sh`, mutation testing `bash scripts/run-mutation.sh [Project]` (no argument: all targets in `src/mutation-targets.txt`).
Full-stack verification is the `e2e-test` skill (`.claude/skills/e2e-test/SKILL.md`, `e2e/E2E-TEST-PLAN.md`).

## Conventions

- OpenSpec lives only in `<repo root>/openspec`. Never delete `openspec/changes/archive`.
- **Git: NEVER `git push`**, the user pushes. Conventional Commits (commitlint), single-line message.
- Versioning is release-please; never edit `<Version>` in `src/Directory.Build.props`.
- Central package management: versions only in `src/Directory.Packages.props`; use `dotnet add package`.
- While 0.x, breaking changes are fine (`refactor!:`), including persistence records.

## Area guides

Area-specific rules and architecture live in `.claude/rules/`. Claude Code loads a file
automatically when it reads or edits a matching path; every other agent reads the matching
file before working in that area.

| Working on | Read |
|------------|------|
| Project tree, what lives in which project | `solution-layout.md` |
| Actor topology, singletons, shard regions | `backend-architecture.md` |
| Any C# under `src/` (C# and Akka overrides, persistence records, health checks, metrics) | `backend-conventions.md` |
| Forecast/Ensemble/Seasonal domains, polling, budget, feature toggles, gRPC contract decisions | `domains-and-polling.md` |
| Options, config sections, feature configs, Config Builder | `options-and-config.md` |
| Tests | `testing.md` |

## References

- Open-Meteo API: https://open-meteo.com/en/docs
- Weather ensemble: `https://api.open-meteo.com/v1/ensemble`; air quality, flood and
  marine each use their own host (`air-quality-api`, `flood-api`, `marine-api` `.open-meteo.com`). No API key. Free tier non-commercial: 600/min, 5k/h, 10k/day, 300k/month.
- Every URL is built by `ClientRequest` (`QueryHelpers`): invariant-culture coordinates, `timeformat=unixtime`,
  `timezone=UTC`. Wind in m/s. Values beyond a horizon are `null`; HTTP 400 carries
  `{"error":true,"reason":...}`.
