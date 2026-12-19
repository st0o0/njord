---
paths:
  - "src/**/Configuration/**"
  - "src/**/*Options*.cs"
  - "src/Njord.Features/**/*Config*.cs"
  - "docs/.vitepress/theme/builder/**"
  - "docs/data/**"
  - "docker-compose.example.yml"
---

# Options and configuration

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

**Derived options** have no config section and do not implement `IConfigSection`: they are registered with plain
`AddOptions<T>()` and filled from other options. `ActiveModels` (`PostConfigure` from Forecast/Ensemble options) and
`DomainCallConfig` (`ConfigureDomainCallConfig`) in `DomainSetup`, `DomainRequirements` (`DomainRequirementsFactory`,
an `IOptionsFactory<T>`) in `AddFeatures`. Do not move them to `AddNjordOptions`: it would bind them to a section.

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
