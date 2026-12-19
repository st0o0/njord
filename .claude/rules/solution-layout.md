---
paths:
  - "src/**"
---

# Solution layout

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
    Actors/             #   SupervisorDefaults (ShardMessageExtractor in Polling)
    Domain/             #   FeatureDescriptor, FeatureCategory, FeatureContext,
                        #   FeatureInputs (typed inputs), DomainRequirements,
                        #   LocationForecast, RingBuffer, ForecastQueries, OutputKind
    Configuration/      #   IConfigSection, IHasArrayDefaults, NjordOptions (with FindLocation), LocationOptions,
                        #   PollingOptions, HealthOptions, PersistenceOptions, ActiveModels, OptionsRegistrationExtensions (AddNjordOptions) (+ validators)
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
                        #   Gateway/ (OpenMeteoGateway, stream-based dispatch), Budget/ (BudgetGateStage),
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
  Njord.Grpc/           # NjordGrpcService, EntityRegistry, GrpcConsumer (entity state),
                        #   ActorAskExtensions, Mapping/ (per-OutputKind mappers, namespace Njord.Grpc.Mapping)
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
