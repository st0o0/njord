---
paths:
  - "src/**/*.cs"
---

# Backend architecture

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
