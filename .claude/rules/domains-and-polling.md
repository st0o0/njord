---
paths:
  - "src/Njord.OpenMeteo/**"
  - "src/Njord.Polling/**"
  - "src/Njord.Budget/**"
  - "src/Njord.Core/Polling/**"
  - "src/Njord.Core/Domain/**"
  - "src/Njord.Features/**"
  - "protos/**"
---

# Domains, polling and budget decisions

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
  API names by the per-domain `ToApiNames()` extensions (`*ApiVariableMappingExtensions`); the clients only build the URL. `FeatureEngine` skips a
  rule whose required fields are missing from the stream (`LocationForecast.HasFields`). `BudgetGuard`
  uses the same resolved requirements and `DomainCallConfig` (built by the Host from the per-domain Options): every required
  domain costs `ceil(variables / 10) * (days / 14.0)` (fractional days, `CallWeight.Of`); Forecast times
  `max(1, modelCount)`, Ensemble times `modelCount` (spread-only: no model multiplier), Flood ensemble adds 4,
  Seasonal is 30 requests/month at `max(formula, 1.3)`.
- **Per-domain forecast days.** `Njord:Forecast` (4, max 16), `Njord:Ensemble` (4, max 35), `Njord:AirQuality` (5,
  max 7), `Njord:Marine` (8, max 16), `Njord:Flood` (92, max 210).
- **Feature-driven configuration.** One toggle per feature in `Njord:Features:<Name>` (93 features; categories in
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
