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
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`. Exception: the `ApiVariableNames` lookup in `Njord.OpenMeteo` (see C# section below).
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

### Akka.NET

- Domain state lives in its own `<Actor>State.cs` (never as fields on the actor, never nested), changed only through `Apply(...)`; never send the state object to callers. Njord state is an immutable record (see Akka section below).
- Never pass `IActorRef` as a constructor parameter; resolve actors with `Context.GetActor<TMarker>()` / `TryGetActor<TMarker>()`, and create actors with DI dependencies via `resolver.Props<T>()` in production code (tests: see Tests section below).
- Use `PipeTo(Self, success:, failure:)` with a project-owned `XxxFailed(Exception Cause)` record; never `ContinueWith`.
- Akka.Streams: check the built-in stages first (for asking an actor the `.Ask<T>(actor, timeout)` stage); write a custom `GraphStage` or `SelectAsync` + `actor.Ask` only when no built-in stage does the job.
- Akka.Streams: stage lambdas use only their parameters and injected services; never close over actor fields, `Context`, `Sender` or other mutable state. A stream continues after a failing element only via Terp's `.ResumeOnError(log)`; never a silent resume strategy.
- Persistence: snapshot only `_state.GetPersistenceState()` at an interval (`LastSequenceNr % SnapshotInterval == 0`), never unconditionally; persistence DTOs are extend-only records. Never call `Persist`/`PersistAll` inside a `DeferAsync` callback: the events are written, but commands are no longer stashed and the actor stops processing commands afterwards.
- A backoff supervisor is optional; if a persistent actor is wrapped, use `BackoffOnStop`, never `BackoffOnFailure`; shard and region entities are never wrapped.
- Actors log with `ILoggingAdapter` (`Context.GetLogger()`), never `ILogger`; test actors with `TestProbe`s and never mock actors.

Details: `/akka/actor-design/`, `/akka/state-management/`, `/akka/messaging/`, `/akka/persistence/`, `/akka/streams/`, `/akka/supervision/`, `/akka/cluster/`, `/testing/actor-testing/`, `/observability/logging/`.

### API

- Options: `AddOptions<T>().Bind(section).ValidateOnStart()` with a dedicated `IValidateOptions<T>` class, not an inline `.Validate(...)` lambda; never register `new MyOptions(...)` as a singleton.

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

```
src/
  Njord.slnx
  Njord.Core/           # (-> Persistence) foundation: vocabulary, domain logic, actor infrastructure
    DomainKind.cs       #   Forecast, Ensemble, AirQuality, Flood, Marine, Seasonal
    Location.cs         #   Location record (Name, Latitude, Longitude)
    Forecast/           #   ForecastPoint, ForecastParams, EnsemblePoint, EnsembleParams, DomainForecast<T>
    AirQuality/         #   AirQualityPoint, AirQualityParams
    Flood/              #   FloodPoint, FloodParams
    Marine/             #   MarinePoint, MarineParams
    Seasonal/           #   SeasonalPoint, SeasonalParams, SeasonalWeeklyPoint, SeasonalWeeklyParams
    ActorKeys.cs        #   marker interfaces for every resolvable actor
    Actors/             #   SupervisorDefaults, StreamSupervision, actor marker interfaces (ShardMessageExtractor in Polling)
    Domain/             #   FeatureDescriptor, FeatureCategory, FeatureContext,
                        #   FeatureInputs (typed inputs), DomainRequirements,
                        #   LocationForecast, RingBuffer, ForecastQueries, OutputKind
    Configuration/      #   IConfigSection, IHasArrayDefaults, NjordOptions (with FindLocation), LocationOptions,
                        #   PollingOptions, Health/HealthOptions, AddNjordOptions (+ validators)
    Polling/            #   CallWeight (fractional), DomainCallConfig, RequestBudget (free-tier constants, DailyLimit), FetchTimeouts
  Njord.Messages/       # Contracts (-> Core, Akka.Streams for ISinkRef/ISourceRef):
                        #   Alerts/ (enums, thresholds), Budget/ (QueryBudgetStatus, RecordApiCall),
                        #   Config/ (CatalogResult), Fetch/ (FetchDomain*, FetchResult*),
                        #   Polling/ (StartPolling, StopPolling, PollWorkerReport, QueryPoll*, PollTarget),
                        #   Stream/ (DomainDataReceived, PipelineEvent, RequestForecast/Pipeline*),
                        #   Results/ (FeatureResult, IFeatureRule, FeatureRule<T>,
                        #     Alerts/, Scores/, Conditions/, Trends/, Forecasts/)
  Njord.Persistence/    # Extend-only records, no Njord refs: Events/Budget, Events/Polling
  Njord.OpenMeteo/      # (-> Core) folders per domain: Forecast/, Ensemble/, AirQuality/, Flood/, Marine/, Seasonal/
                        #   (client, API variable enum, response DTO, mapping extensions per domain),
                        #   Gateway/ (OpenMeteoGateway, stream-based dispatch), Budget/ (GatewayBudgetGate),
                        #   Http/ (ClientRequest, OpenMeteoEndpoints, OpenMeteoJsonContext),
                        #   Mapping/ (shared: DomainKindMappingExtensions, ForecastTrimmingExtensions, SeriesAccess),
                        #   Configuration/ (AirQuality/Marine/Seasonal/Solar options)
  Njord.Budget/         # BudgetTracker (persistent), usage accounting, health check
  Njord.Polling/        # PollManager, PollWorker (+ state, mappings), polling Telemetry, Configuration/ (BudgetGuard, PollingOptionsValidator)
  Njord.Pipeline/       # Stream/ (ForecastPipeline, FeatureEngine), Health/ (PipelineHealthCheck), Telemetry
  Njord.Features/       # (-> Core) every feature: <OutputKind>/<Feature>/ with FeatureRule + <Name>Config (+ validator)
                        #   side by side (Alerts/ Scores/ Conditions/ Trends/ Forecasts/ Weather/ Observations/),
                        #   <Kind>/Shared/ and top-level Shared/ (Scoring), ServiceCollectionExtensions.AddFeatures;
                        #   typed inputs stay in Core
  Njord.Grpc/           # NjordGrpcService, ManifestBuilder, EntityIdLookup, GrpcConsumer (entity state),
                        #   ActorAsk, Mapping/ (per-OutputKind mappers, namespace Njord.Grpc.Mapping)
  Njord/                # Host: Program.cs (setup chain), Configuration/ (setups: ISetup<T> classes), Health/

  Njord.Messages.Tests/ Njord.Persistence.Tests/ Njord.Core.Tests/
  Njord.OpenMeteo.Tests/ Njord.Budget.Tests/ Njord.Pipeline.Tests/ Njord.Polling.Tests/
  Njord.Features.Tests/ Njord.Grpc.Tests/
  Njord.IntegrationTests/       # whole host via TestServer (same setup chain as Program.cs)
  Njord.Architecture.Tests/     # ArchUnitNET rules (ArchitectureTests)
  Njord.Tests.Shared/           # small shared fakes and builders (not a test project)
protos/njord/                   # gRPC contract: njord.proto (package njord, csharp_namespace Njord.Grpc.Proto;
                                #   NjordService: GetManifest, Subscribe, GetStatus, TriggerPoll)
docs/                           # VitePress site incl. the Config Builder (docs/.vitepress/theme/builder)
```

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
  the budget gate (synchronous `Select`), fetches concurrently (`SelectAsyncUnordered`), routes replies
  (`FetchDomainCompleted`/`Failed`/`Rejected`) to the poll-worker shard region via `AlsoTo`, and feeds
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
- **Entity-first gRPC.** `ManifestBuilder` builds entity definitions from `FeatureDescriptor.EntityMetadata` x
  locations at startup. `NjordGrpcService.GetManifest` returns them. `Subscribe` provides a unified stream
  (snapshot-on-connect, `EntityStateUpdate`, availability events).
  Mapping is generic per `OutputKind` (7 value types in `Mapping/`) instead of per feature.
  `EntityIdLookup` maps `(FeatureResult type, location)` to entity_id. `GrpcConsumer` maintains entity
  state (`EntityStates`/`StaleEntities`) with a `BroadcastHub<Proto.EntityEvent>`.
  Proto-generated types live in `Njord.Grpc.Proto` and are referenced with the `Proto.` prefix.
- **`Njord.Messages` refs Core and Akka.Streams** (for `ISinkRef`/`ISourceRef`); all inter-actor messages
  including stream handshakes live in Messages (namespaces: Fetch, Polling, Stream, Results).
- **Rules emit typed `FeatureResult`s** (`AlertResult`, `ScoreResult`, `ConditionResult`, `TrendResult`,
  `ForecastResult`, `WeatherResult`, `ObservationResult` and their feature-specific records); gRPC delivers
  each as an `EntityStateUpdate` (per-OutputKind oneof).
- **`TimeProvider` everywhere**, never `DateTime.Now`/`UtcNow`.
- **Zone rules are tests** (`ArchitectureTests`): Forecast/Messages/Persistence reference no other Njord
  project (Messages only Forecast), no Akka in Messages/Persistence, domain projects independent, all classes sealed.

## Actor topology

```
SINGLETONS (Cluster Singleton)
├─ PollManager (non-persistent, BackoffOnFailure, IWithTimers)    [Polling]
│  └─ one target per location; StartPolling/StopPolling, poll states + health from reports
├─ OpenMeteoGateway (non-persistent, BackoffOnFailure)             [OpenMeteo]
│  └─ GatewayBudgetGate -> typed clients: Forecast, Ensemble, AirQuality, Flood, Marine, Seasonal
├─ ForecastPipeline (non-persistent, BackoffOnFailure)             [Pipeline]
│  └─ MergeHub<DomainDataReceived> -> FeatureEngine -> IFeatureRule[] -> BroadcastHub<PipelineEvent>
├─ BudgetTracker (persistent, BackoffOnStop)                       [Budget]
└─ GrpcConsumer (SourceRef consumer, BackoffOnFailure, entity stream + availability)  [Grpc]

SHARD REGIONS (Sharded Entity)
└─ PollWorker (persistent, entity = location, "poll-worker", no passivation)  [Polling]
   └─ per-domain timers -> FetchDomain -> OpenMeteoGateway; persists DomainPolled; reports to PollManager
```

## Decisions

- **Forecast + Ensemble split.** Primary weather comes from the deterministic Forecast API
  (`api.open-meteo.com/v1/forecast`, `ForecastClient`, `DomainKind.Forecast`) using best_match
  (automatic high-resolution model blending, 1-9 km). Ensemble spread and comparison models come
  from the Ensemble Mean API (`ensemble-api.open-meteo.com/v1/ensemble`, `EnsembleClient`,
  `DomainKind.Ensemble`). Each API has its own options: `Njord:Forecast` (`ForecastDays`, `PastHours`,
  optional `Models`, empty = best_match) and `Njord:Ensemble` (`ForecastDays`, `Models`, default
  `["ecmwf_ifs025_ensemble_mean", "ncep_gefs025_ensemble_mean", "google_weathernext2_ensemble_mean"]`, the ensemble-mean models for comparison; spread variables: temperature, precipitation, wind speed/direction/gusts, 100 m wind, pressure, surface pressure, cloud cover, CAPE, snowfall, rain, dew point, humidity, wet bulb). The requested variables
  follow the enabled features: the `Requirements` of all enabled features are OR-ed into
  `DomainRequirements` (with base params; consumers take `IOptions<DomainRequirements>`) and mapped to
  API names by `ParamMappings.ToApiNames()`; the clients only build the URL. `FeatureEngine` skips a
  rule whose required fields are missing from the stream (`LocationForecast.HasFields`). `BudgetGuard`
  uses the same resolved requirements and `DomainCallConfig` (built by the Host from the per-domain Options): every required
  domain costs `ceil(variables / 10) * (days / 14.0)` (fractional days, `CallWeight.Of`); Forecast times
  `max(1, modelCount)`, Ensemble times `modelCount` (spread-only: no model multiplier), Flood ensemble adds 4,
  Seasonal is 30 requests/month at `max(formula, 1.3)`.
- **Per-domain forecast days.** `Njord:Forecast` (4, max 16), `Njord:Ensemble` (4, max 35), `Njord:AirQuality` (5,
  max 7), `Njord:Marine` (8, max 16), `Njord:Flood` (92, max 210).
- **Feature-driven configuration.** One toggle per feature in `Njord:Features:<Name>` (89 features; categories in
  `docs/data/features.json` are UI metadata; env `Njord__Features__<Name>__Enabled`). 21 are on by default: the 15
  weather alerts (`Frost`, `Heat`, `Storm`, `HeavyRain`, `Uv`, `Fog`, `Snow`, `PressureDrop`, `Thunderstorm`,
  `Ice`, `WindChill`, `Visibility`, `TropicalNight`, `Humidity`, `RainProbability`), `Commute`, `Pollen`,
  `Pm25`, `ForecastModelComparison`, `EnsembleModelComparison`, `Weather`; everything else is off. The entity set follows locations x enabled features.
- **Per-domain discovery.** Every domain of a location learns its own cycle and polls independently.
- **Domains:** `Forecast`, `Ensemble`, `AirQuality`, `Flood`, `Marine`, `Seasonal` (`DomainKind`); the gateway fetches all of them.
- **Explicit coordinates.** A location is `Name`, `Latitude` and `Longitude`, all required (`NjordOptionsValidator`).
- **Free tier assumed** (non-commercial): budget defaults to 300k/month, 600/min, optional
  `Polling:BudgetOverride`. Startup validates projected usage (`BudgetGuard`: locations x required
  domains x poll cycles x call weight) against 80 % of the monthly budget.
- **Any change to polling needs a budget estimate** against 300k/month, 10k/day, and politeness toward
  a free service. Every domain weighs `ceil(variables / 10) * (forecastDays / 14.0)` calls (Ensemble times `modelCount`, spread-only: 1 model).
- **Seasonal is a normal domain** (`DomainKind.Seasonal`, `SeasonalPoint`, `TimeResolution.Monthly`, weekly: `TimeResolution.Weekly`): the gateway fetches
  `seasonal-api.open-meteo.com` for `SeasonalOutlook`, the PollWorker learns its roughly daily cycle, `BudgetGuard`
  counts it as 30 calls/month/location instead of once per poll cycle. The API delivers ensemble-mean
  `temperature_2m_anomaly` (K) and `precipitation_anomaly` (mm; `SeasonalOutlook` converts to % of the normal
  month with `precipitation_mean`); confidence follows the lead time. `Njord:Seasonal:ForecastMonths` (3) limits the months kept.
  `Njord:Seasonal:Model` is optional (default empty = the API default, no `&models=` sent). The live monthly endpoint only accepts
  the three variables `temperature_2m_anomaly`, `precipitation_anomaly` and `precipitation_mean` (absolute monthly variables return HTTP 400). Weekly probabilistic data (`TimeResolution.Weekly`,
  `SeasonalWeeklyPoint`: EFI, Shift of Tails, anomaly probabilities) comes from a separate `&weekly=` request
  (`SeasonalClient.FetchWeeklyAsync`, requirements in `DomainRequirements.SeasonalWeekly`); no feature consumes it yet.
- **Base parameters.** `DomainRequirements.WithBaseParams` always requests `weather_code` for a required Forecast domain; `BudgetGuard` and the Config Builder count it.
- **Failure backoff.** A failed fetch retries after 60 s, doubling per consecutive failure up to the poll interval (`FailureBackoff`); rate limit and budget rejections wait at least 5 min. The count is persisted in `DomainPolled.ConsecutiveFailures` and reset by a successful fetch.
- Poll interval 60 min and discovery interval 20 min are config values.
- Wire text for closed sets comes from explicit mappings, never `ToString()`.
- Feels-like is `apparent_temperature` from the API, no own computation.
- Thresholds live in the feature's own config (`Njord:Features:<Name>`, e.g. three-step severity arrays), validated by its `<Name>ConfigValidator`.
- Options are read at startup (`IOptions<T>`); no hot reload, no runtime config writer.
- **Entity-first gRPC API.** `protos/njord/njord.proto` (package `njord`, `csharp_namespace = "Njord.Grpc.Proto"`)
  defines `NjordService` with `GetManifest` (entity definitions from `FeatureDescriptor.EntityMetadata` x
  locations), `Subscribe` (unified entity stream with snapshot-on-connect and availability), `GetStatus`,
  `TriggerPoll`. Seven generic value types per `OutputKind` (`WeatherValue`, `AlertValue`, `ScoreValue`,
  `ConditionValue`, `TrendValue`, `ForecastValue`, `ObservationValue`) replace per-feature oneof cases.
  Adding a new feature requires no proto or ha-njord changes.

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
  gateway.Ask<FetchDomainResponse>(new FetchDomain(location, domain), timeout).PipeTo(Self,
      success: reply => new DomainFetchReplied(domain, reply),
      failure: ex => new DomainFetchReplied(domain, AskFailure(location, domain, timeout, ex)));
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
  `ActorCategoryLogger` writes the class's full type name as category; `akka.loglevel` follows the
  lowest `Serilog:MinimumLevel`.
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

### Tests (Njord-specific extensions)

Base assertion and test philosophy rules: see Anvil Testing conventions. Njord-specific patterns:

- Layout mirrors production 1:1: `Foo.cs` -> `FooTests.cs`, `FooState.cs` -> `FooStateTests.cs`.
  Topic splits (`FooRetryTests`) only when one file gets large. Names are `Snake_case_sentences`.
- Actor tests derive from `Akka.Hosting.TestKit.TestKit`. Collaborators are `CreateTestProbe()` probes
  registered in `ActorRegistry.For(Sys).Register<IMarker>(probe)` (register every marker the actor
  resolves); many probes go in a `TestProbes` record. Create the actor with
  `Sys.ActorOf(Props.Create(() => new X(...)))`; never `resolver.Props<T>()`, never an `ActorSystem` by hand.
  Never reuse an actor name after `GracefulStop`.
- State records are tested as plain xUnit `<Name>StateTests` (3-5 facts: Apply, ProcessCommand,
  snapshot round trip); actors test message routing and lifecycle only.
- Retry-backoff tests pass a short `BackoffPolicy`.
- `FakeTimeProvider` or a fixed timestamp, never `DateTime.UtcNow`.
- NSubstitute only for plain interfaces (never actors, use probes): `Received(1)` with `Arg.Is`.
- No `!.` except `JsonNode` indexers. Pass `TestContext.Current.CancellationToken` (xUnit1051 is an error).
- No data-only, constructor, property or DI-wiring tests.
- `Njord.IntegrationTests` use a fixture with probes. `Njord.Tests.Shared` stays small
  (options monitor, builders, fakes). Verify snapshots only for persistence records.
- After any change run ALL test projects (snapshot tests catch breaks elsewhere).

### Metrics

Base metrics pattern (one meter per domain, naming, tags): see Anvil Observability conventions.

- Meters: `Njord.OpenMeteo`, `Njord.Budget`, `Njord.Polling`, `Njord.Pipeline` - each in an
  `internal static class Telemetry` with `MeterName` and `internal static readonly` instruments;
  `TelemetrySetup` registers them via `.AddMeter()`, so a new meter is added there.
- Names `njord_<area>_<name>` in snake_case. Exported via OpenTelemetry Prometheus exporter.

## Options

One `sealed` class per concern implementing `IConfigSection` (`static abstract SectionName`), registered with
`AddNjordOptions<T>()` (`BindConfiguration(T.SectionName).ValidateOnStart()`) or `AddNjordOptions<T, TValidator>()`
when it has cross-field rules (`IValidateOptions<T>`). Options live with their owner (Polling/Health
in `Njord.Core`, Forecast/Ensemble/Flood/AirQuality/Marine/Seasonal/Solar in `Njord.OpenMeteo`, `GrpcOptions` in `Njord.Grpc`, `PollingOptionsValidator`
and `BudgetGuard` in `Njord.Polling`, `PersistenceOptions` in `Njord.Core`, feature options in each `<Name>Config`).
Defaults are property initializers. Naming: `private const string SectionName` + explicit interface implementation.

**Array defaults**: .NET's config binder appends to existing arrays instead of replacing (dotnet/runtime#36569).
Classes with array properties implement `IHasArrayDefaults`: initialize to `[]`, expose defaults as a `static`
property, fill in `ApplyDefaults()`. `AddNjordOptions` auto-registers `PostConfigure` when it detects the
interface. Manual `PostConfigure` is reserved for derived values (`PollingOptions.Budget`), never for defaults.

**Feature registration**: `AddFeature<TRule, TConfig>()` or `AddFeature<TRule, TConfig, TValidator>()` in
`AddFeatures` - one line per feature (registers options + IFeatureRule singleton).

| Section | Class | Content |
|---------|-------|---------|
| `Njord` | `NjordOptions` | `Locations` (`Name`, `Latitude`, `Longitude`, all required) |
| `Njord:Forecast` | `ForecastOptions` | `ForecastDays` (4, 1..16), `PastHours` (0, 0..96), `Models` (empty = best_match) |
| `Njord:Ensemble` | `EnsembleOptions` | `ForecastDays` (4, 1..35), `Models` (`["ecmwf_ifs025_ensemble_mean", "ncep_gefs025_ensemble_mean", "google_weathernext2_ensemble_mean"]`, required, non-empty, no duplicates) |
| `Njord:AirQuality` | `AirQualityOptions` | `ForecastDays` (5, 1..7), `Region` (`Global`, enum) |
| `Njord:Marine` | `MarineOptions` | `ForecastDays` (8, 1..16) |
| `Njord:Seasonal` | `SeasonalOptions` | `ForecastMonths` (3, 1..7), `Model` (empty = API default) |
| `Njord:Solar` | `SolarOptions` | `Tilt` (30, 0..90), `Azimuth` (180, 0..360); used by Forecast/Ensemble clients for GTI |
| `Njord:Flood` | `FloodOptions` | `ForecastDays` (92, 1..210), `IncludeEnsemble` (false) |
| `Njord:Features:<Name>` | `<Name>Config` | `Enabled` (default from the descriptor) plus the feature's options |
| `Njord:Polling` | `PollingOptions` | `PollInterval` (60 min, global floor), `Domains` (per-domain interval overrides), `BudgetOverride`, `Budget` (derived, default `OpenMeteoFreeTier`) |
| `Njord:Grpc` | `GrpcOptions` | `KeepAliveInterval` (30 s, positive and below the 90 s stream idle timeout); keep-alive for idle entity streams |
| `Njord:Persistence` | `PersistenceOptions` | `ConnectionString` (set = PostgreSQL, absent = SQLite), `DataPath` |
| `Njord:Health` | `HealthOptions` | poll overdue/stalled factors, budget degraded % |

### Config patterns

**Domain options** live in the lowest project that reaches all consumers: `Njord.Core` when multiple
feature libraries need them, `Njord.OpenMeteo` when only OpenMeteo clients use them, the Host when
only the host needs them. Each has its own `<Type>Validator : IValidateOptions<T>`.

**Feature configs** (`<Name>Config : IConfigSection`) follow tiers:
- **Tier 1 (Enabled-only)**: just `Enabled`, no validator, no `IHasArrayDefaults`.
- **Tier 2 (Scalar thresholds)**: `Enabled` + scalar properties, validator when invariants exist.
- **Tier 3 (Array thresholds)**: `Enabled` + `Thresholds[]` + `IHasArrayDefaults` + validator
  (ascending order, correct length). Every array-threshold alert has a validator.
- **Tier 4 (Multi-parameter)**: `Enabled` + multiple properties + validator.

Alerts that scan a forecast window expose `WindowHours` (default 24) so the operator can
narrow the lookahead. Validators check `WindowHours >= 1`.

The Config Builder (`docs/.vitepress/theme/builder`: `types.ts`, `budget.ts`, `serializer.ts`,
`ConfigBuilder.vue`, data in `docs/data/features.json` (hand-maintained, incl. per-feature options)) mirrors the toggles, their required domains, per-feature marginal cost and the
`BudgetGuard` formula; change them together with the options and `docker-compose.example.yml`.

## References

- Open-Meteo API: https://open-meteo.com/en/docs
- Weather ensemble: `https://api.open-meteo.com/v1/ensemble`; air quality, flood and
  marine each use their own host (`air-quality-api`, `flood-api`, `marine-api` `.open-meteo.com`). No API key. Free tier non-commercial: 600/min, 5k/h, 10k/day, 300k/month.
- Every URL is built by `ClientRequest` (`QueryHelpers`): invariant-culture coordinates, `timeformat=unixtime`,
  `timezone=UTC`. Wind in m/s. Values beyond a horizon are `null`; HTTP 400 carries
  `{"error":true,"reason":...}`.
