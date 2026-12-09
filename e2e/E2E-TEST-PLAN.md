# E2E Test Plan — njord + ha-njord

Agent-orchestrated end-to-end test against a real Docker stack.
gRPC + REST. Real Open-Meteo API. 6 domains (Forecast, Ensemble, AirQuality, Flood, Marine, Seasonal),
30 alert types, 23 observation sensors, 3 composite scores, forecast stability,
confidence signals, lifestyle features, multi-model weather comparison.

## Section Index

| Section | Name | Steps | Agent |
|---------|------|-------|-------|
| S0 | Stack Setup | 4 | Opus |
| S1 | HA Onboarding + Token | 6 | Opus |
| S2 | Integration Setup | 3 | Opus |
| S3 | Entity Registration | 6 | Opus |
| S4 | Domain Data: Weather | 5 | Haiku #1 |
| S4b | Domain Data: Ensemble Weather | 4 | Haiku #1 |
| S5 | Domain Data: Air Quality | 4 | Haiku #1 |
| S5b | Domain Data: Marine | 4 | Haiku #1 |
| S6 | Domain Data: Flood | 3 | Haiku #1 |
| S6b | Lifestyle Sensors | 4 | Haiku #1 |
| S6c | Forecast + Trend Sensors | 4 | Haiku #1 |
| S7 | Alert Binary Sensors | 4 | Haiku #2 |
| S7b | Score Sensors | 4 | Haiku #2 |
| S7d | Composite Score Sensors | 4 | Haiku #2 |
| S7e | Forecast Stability | 3 | Haiku #2 |
| S7f | Alert Confidence Attributes | 3 | Haiku #2 |
| S7c | Condition Sensors | 6 | Haiku #2 |
| S7g | Diagnostic Attributes | 3 | Haiku #2 |
| S8 | gRPC: GetManifest + GetStatus | 2 | Haiku #2 |
| S9 | gRPC: Subscribe | 2 | Haiku #2 |
| S10 | gRPC: GetStatus + TriggerPoll | 5 | Haiku #3 |
| S11 | Server + Diagnostics Entities | 5 | Haiku #3 |
| S12 | Health Endpoints | 2 | Haiku #3 |
| S13 | Multi-Cycle: TriggerPoll × 2 | 4 | Opus |
| S14 | Budget Tracking | 3 | Opus |
| S15 | Teardown | 3 | Opus |
| | **Total** | **~98** | |

---

## Stack

| Service | Image | Ports |
|---------|-------|-------|
| njord | Built from Dockerfile | 8080 (HTTP), 8081 (gRPC) |
| homeassistant | HA stable | 8123 |

### Configuration

- **Location:** Barcelona (explicit coordinates 41.3874 / 2.1686 in the compose file, coastal for full Marine coverage)
- **Weather:** ForecastDays=4, 3 ensemble models (`ecmwf_ifs025_ensemble_mean`, `ecmwf_aifs025_ensemble_mean`, `ukmo_global_ensemble_mean_20km`)
- **Features:** ALL enabled (93 feature toggles: 68 regular + 23 observations + ForecastStability + OutdoorDay + GardenCare + ExerciseWindow; `HeatPumpCop` with `TargetTemperature=35`)
- **Resolved domains:** Forecast, Ensemble, AirQuality, Flood, Marine, Seasonal (all 6 domains resolve for Barcelona)

### Expected Entities

Derived from config: 1 location (Barcelona), all 93 features enabled, 3 ensemble models.
Actual count is data-dependent: features that return null produce no entity.

| Platform | Count | Pattern | Notes |
|----------|-------|---------|-------|
| weather | 4 | `weather.barcelona` + 3 model entities | 1 primary (best_match) + 1 per ensemble model |
| sensor (observations) | ~23 | `barcelona_*_observation` | One per observation feature; AQ, marine, flood, forecast observations |
| sensor (lifestyle) | ~30 | `barcelona_commute`, `barcelona_exercise`, `barcelona_bbq`, `barcelona_laundry`, `barcelona_outdoor`, `barcelona_solar_yield`, `barcelona_surf`, `barcelona_ventilation`, `barcelona_night_ventilation`, `barcelona_gardening`, `barcelona_confidence_trend`, `barcelona_front_approaching`, `barcelona_pollen_trend`, `barcelona_ragweed_pollen`, `barcelona_granular_aqi`, `barcelona_elevated_wind`, `barcelona_ocean_currents`, `barcelona_snow_depth_watch`, `barcelona_soil_moisture`, `barcelona_evapotranspiration`, `barcelona_growing_degree`, `barcelona_flood_timeline`, `barcelona_ensemble_model_comparison`, `barcelona_forecast_model_comparison`, `barcelona_seasonal_outlook`, ... | Data-dependent; some produce null and no entity appears |
| sensor (scores) | 7 | `barcelona_allergy_severity`, `barcelona_sleep_quality`, `barcelona_asthma_risk`, `barcelona_spray_window`, `barcelona_outdoor_day`, `barcelona_garden_care`, `barcelona_exercise_window` | Score sensors 0-100 |
| sensor (trends) | 1 | `barcelona_forecast_stability` | ForecastStability: overall stability signal |
| sensor (conditions) | 6 | `barcelona_heat_pump_cop`, `barcelona_irrigation_need`, `barcelona_frost_depth`, `barcelona_inversion_detection`, `barcelona_atmospheric_stability`, `barcelona_cloud_ceiling` | Condition sensors with typed values in `extra` map |
| sensor (server) | 4 | `server_monthly_usage`, `server_daily_usage`, `server_version`, `server_uptime` | Global diagnostics |
| binary_sensor (alerts) | 30 | `barcelona_{frost,heat,storm,...}` | No `_alert` suffix. Incl. `compound_heat_stress`, `migraine_risk`, `fire_risk`, `coastal_flood`, `pollen_blast`, `smog_risk`, `shower` |
| button | 1 | `button.server_trigger_poll` | Global manual poll trigger |
| **Total** | **~101** | | Updated 2026-12-08. Entity count is data-dependent. All 6 domains resolve for Barcelona. |

---

## S0 — Stack Setup

1. `docker compose -f e2e/docker-compose.e2e.yml down -v`
2. `docker compose -f e2e/docker-compose.e2e.yml up -d --build`
3. Poll `http://localhost:8080/alive` → HTTP 200 (timeout 60s)
4. Poll `http://localhost:8123/` → HTTP 200 or 302 (timeout 120s)

---

## S1 — HA Onboarding + Token

Try claude-in-chrome first, API fallback if extension unavailable.

1. Check onboarding state: `GET /api/onboarding`
2. Create user: `POST /api/onboarding/users` → `auth_code`
3. Exchange for token: `POST /auth/token`
4. Complete remaining onboarding steps (analytics, core config)
5. Create long-lived access token via websocket `auth/long_lived_access_token`
6. Verify: `GET /api/` with `Authorization: Bearer <token>` → 200

---

## S2 — Integration Setup

1. `POST /api/config/config_entries/flow` with `{"handler":"njord"}`
2. `POST /api/config/config_entries/flow/<flow_id>` with `{"host":"njord","port":8081}`
3. Record `entry_id` from response (no feature step: features are configured in njord)

---

## S3 — Entity Registration

1. Poll `/api/states` until weather entity appears (5s interval, 120s timeout)
2. Count entities matching njord platform: expect ~101 (data-dependent)
3. Verify `weather.barcelona` exists with state in HA condition list
4. Verify at least 1 observation sensor exists (pattern: `sensor.barcelona_*_observation`)
5. Verify at least 1 alert binary_sensor exists (pattern: `binary_sensor.barcelona_*`)
6. Verify `button.server_trigger_poll` exists

---

## Parallel Block — Spawn 3 Haiku Subagents

After S3 completes, spawn three subagents in a single message.

---

## S4 — Domain Data: Weather (Haiku #1)

1. `weather.barcelona` has `temperature` attribute (numeric)
2. `weather.barcelona` has `humidity` attribute (numeric, 0-100)
3. `weather.barcelona` has `wind_speed` attribute (numeric, ≥ 0)
4. `POST /api/services/weather/get_forecasts?return_response` with `{"entity_id":"weather.barcelona","type":"hourly"}` → `service_response["weather.barcelona"].forecast` is a non-empty list (daily is unsupported)
5. `weather.barcelona` state is a valid HA weather condition string

---

## S4b — Domain Data: Ensemble Weather (Haiku #1)

3 ensemble model weather entities (one per configured model) alongside the primary best_match entity.

1. At least 1 ensemble weather entity exists matching `weather.barcelona_*` (e.g. `weather.barcelona_ecmwf_ifs025_ensemble_mean`)
2. Each ensemble weather entity has `temperature` attribute (numeric)
3. Each ensemble weather entity has `humidity` attribute (numeric, 0-100)
4. Each ensemble weather entity state is a valid HA weather condition string

---

## S5 — Domain Data: Air Quality (Haiku #1)

1. `sensor.barcelona_pm25_observation` has numeric state >= 0
2. `sensor.barcelona_ozone_observation` has numeric state >= 0
3. `sensor.barcelona_pm10_observation` has numeric state >= 0 (enabled in compose)
4. AQ observation sensors have `unit_of_measurement` attribute

---

## S5b — Domain Data: Marine (Haiku #1)

Marine observations for coastal Barcelona. All should resolve since Marine domain is active for coastal locations.

1. `sensor.barcelona_wave_height_observation` has numeric state >= 0 with `unit_of_measurement` attribute
2. `sensor.barcelona_water_temperature_observation` has numeric state with `unit_of_measurement` attribute
3. `sensor.barcelona_wave_period_observation` has numeric state >= 0 with `unit_of_measurement` attribute
4. `sensor.barcelona_wave_direction_observation` has numeric state (0-360) with `unit_of_measurement` attribute

---

## S6 — Domain Data: Flood (Haiku #1)

1. `sensor.barcelona_flood_discharge_observation` — Barcelona is coastal, Flood domain may not resolve; SKIP if entity not found or unavailable
2. If present and available: numeric state >= 0 with `unit_of_measurement` attribute
3. If present and available: discharge value is plausible (0-10000 m3/s)

---

## S6b — Lifestyle Sensors (Haiku #1)

Lifestyle sensors are a mix of Scores (numeric 0-100 state) and Conditions (on/off state with values in attributes). Data-dependent: some may not appear if the feature rule returns null.

1. **Score sensors** (numeric state 0-100): at least 2 of `sensor.barcelona_bbq`, `sensor.barcelona_laundry`, `sensor.barcelona_outdoor` exist with numeric state
2. **Condition sensors** (on/off state): at least 2 of `sensor.barcelona_commute`, `sensor.barcelona_exercise`, `sensor.barcelona_ventilation`, `sensor.barcelona_night_ventilation`, `sensor.barcelona_gardening` exist with state in {"on", "off"}
3. `sensor.barcelona_solar_yield` exists with state in {"on", "off"}; if "on": attributes include `value` (numeric >= 0)
4. `sensor.barcelona_surf` — SKIP if not present (requires swell data); if present: state in {"on", "off"} with attributes

---

## S6c — Forecast + Trend Sensors (Haiku #1)

Model comparison and trend sensors. Data-dependent: some require multiple polls or specific conditions.

1. `sensor.barcelona_ensemble_model_comparison` exists; if available: attributes include per-model keys (e.g. `<model>_<date>_precip`, `<model>_<date>_min`)
2. `sensor.barcelona_forecast_model_comparison` — not expected in E2E (requires 2+ explicit Forecast models; E2E uses best_match only). SKIP.
3. `sensor.barcelona_confidence_trend` — may be "unavailable" (needs 2+ polls); if available: numeric state (ensemble spread value) with `direction` and `magnitude` in attributes
4. `sensor.barcelona_seasonal_outlook` — SKIP if not present (Seasonal domain may be slow); if present: attributes include monthly anomaly and confidence data

---

## S7 — Alert Binary Sensors (Haiku #2)

1. 30 alert binary_sensors exist (named `binary_sensor.barcelona_<feature>`, no `_alert` suffix)
2. Each has `state` in {"on", "off", "unavailable"} (unavailable = not yet evaluated or domain not resolved)
3. At least these specific alerts exist: `frost`, `heat`, `storm`, `uv`, `pollen`, `compound_heat_stress`, `migraine_risk`, `fire_risk`, `coastal_flood`, `smog_risk`, `pollen_blast`, `shower`
4. At least 1 alert is "on" (triggered) when weather data is available

---

## S7b — Score Sensors (Haiku #2)

1. `sensor.*_allergy_severity` has numeric state 0-100
2. `sensor.*_sleep_quality` has numeric state 0-100
3. `sensor.*_asthma_risk` has numeric state 0-100
4. `sensor.*_spray_window` has numeric state 0-100

---

## S7d — Composite Score Sensors (Haiku #2)

Phase 2 composite scores combine multi-domain data into weighted 0-100 scores with best time windows.

1. `sensor.*_outdoor_day` has numeric state 0-100; attributes include `confidence` (numeric 0-1), `confidence_level` (string in {"low","medium","high","unspecified"}), `best_start` (ISO datetime string), `best_hours` (integer >= 1)
2. `sensor.*_garden_care` has numeric state 0-100; attributes include `confidence`, `confidence_level`, `best_start`, `best_hours`
3. `sensor.*_exercise_window` has numeric state 0-100; attributes include `confidence`, `confidence_level`, `best_start`, `best_hours`
4. All three composite scores have `best_start` that is a valid ISO datetime in the future (or today)

---

## S7e — Forecast Stability (Haiku #2)

Phase 1 ForecastStability trend entity exposes per-variable stability signals.
Note: ForecastStability requires PollDepth 3 (at least 3 polls). After only 1 poll cycle, the entity may not appear or may show "unknown". After multi-cycle (S13), re-check.

1. `sensor.*_forecast_stability` exists (may be "unknown" after first poll)
2. If available and not "unknown": state is one of {"stable", "drifting", "volatile"}
3. If available and not "unknown": attributes include `overall` (string), `variables` (dict mapping variable names to stability signals)

---

## S7f — Alert Confidence Attributes (Haiku #2)

Phase 1 combined confidence: all alert binary sensors now compute confidence from ensemble spread + forecast stability instead of hard-coding Medium.

1. Pick any "on" alert binary_sensor → attributes include `confidence` (numeric 0-1) and `confidence_level` (string in {"low","medium","high"})
2. `confidence_level` is not always "medium" — with real ensemble data, the combined confidence can produce "low" or "high"
3. Pick any score sensor (e.g. `allergy_severity`) → attributes include `confidence` and `confidence_level`

---

## S7c — Condition Sensors (Haiku #2)

Conditions are binary ("on"/"off") in HA with typed values in the `extra` attributes map.
Convention: `value` = primary numeric, `state` = enum classification (see `ConditionValueMappingExtensions`).

1. `sensor.*_heat_pump_cop` state in {"on", "off", "unavailable"}; attributes include `value` (COP, numeric > 0), `best_cop`, `best_hour`
2. `sensor.*_irrigation_need` state in {"on", "off", "unavailable"}; attributes include `state` (advice enum), `soil_moisture_percent`, `rain_expected_mm`, `et_mm`
3. `sensor.*_frost_depth` state in {"on", "off", "unavailable"}; attributes include `value` (depth cm, numeric >= 0), `snow_insulation_cm`, `soil_temperature_c`
4. `sensor.*_inversion_detection` state in {"on", "off", "unavailable"}; attributes include `state` (strength enum), `temperature_difference_c`, `boundary_layer_height_m`, `inversion_type`
5. `sensor.*_atmospheric_stability` state in {"on", "off", "unavailable"}; attributes include `state` (stability class enum), `cape_j_per_kg`, `cin_j_per_kg`, `lifted_index`
6. `sensor.*_cloud_ceiling` state in {"on", "off", "unavailable"}; attributes include `value` (ceiling m, numeric >= 0), `cloud_cover_low_percent`, `cloud_cover_mid_percent`, `cloud_cover_high_percent`

---

## S7g — Diagnostic Attributes (Haiku #2)

Condition sensors emit diagnostic attributes even when inactive (state "off"). Verifies the fix from 5491504a.

1. `sensor.*_inversion_detection` — when state is "off": attributes still include `temperature_difference_c` and `boundary_layer_height_m` (not null/missing)
2. `sensor.*_atmospheric_stability` — when state is "off" or "on": attributes include `cape_j_per_kg` and `lifted_index`
3. `sensor.*_cloud_ceiling` — attributes include `cloud_cover_low_percent`, `cloud_cover_mid_percent`, `cloud_cover_high_percent` regardless of state

---

## S8 — gRPC: GetManifest + GetStatus (Haiku #2)

Using `grpcurl` with `-plaintext -import-path protos -proto njord/njord.proto localhost:8081 njord.NjordService/<RPC>`:

1. `GetManifest` returns entity definitions; verify Barcelona location present with alert, score, condition, observation entities
2. `GetStatus` returns budget info: `monthlyUsed` >= 0, `monthlyLimit` > 0, `activeEnrichments` list non-empty

---

## S9 — gRPC: Subscribe (Haiku #2)

1. `Subscribe` with `-max-time 3` returns entity state snapshot (scores, conditions, alerts, observations)
2. Snapshot contains at least 10 entity states (grpcurl exits with code 68 DeadlineExceeded, which is expected)

---

## S10 — gRPC: GetStatus + TriggerPoll (Haiku #3)

Using `grpcurl` with `-plaintext -import-path protos -proto njord/njord.proto localhost:8081 njord.NjordService/<RPC>`:

1. `GetManifest` returns at least 1 location named "Barcelona" with entity definitions
2. `GetStatus` -> `budget` has `monthlyUsed` >= 0 and `monthlyLimit` > 0
3. `GetStatus` -> `activeEnrichments` count >= 85 (all features enabled); poll state is reported per location
4. `TriggerPoll` with `{}` -> `triggeredCount` >= 1
5. After trigger: `GetStatus` shows incremented `monthlyUsed`

---

## S11 — Server + Diagnostics Entities (Haiku #3)

1. `sensor.server_monthly_usage` has numeric state (a percentage, `suggested_display_precision=1`; rounds to 0.0 early in the test since 23/300000 = 0.008%)
2. `sensor.server_daily_usage` has numeric state (a percentage of daily limit)
3. `sensor.server_version` state has a non-empty state (`0.0.0-dev` in local builds)
4. `sensor.server_uptime` has numeric state (hours, `suggested_display_precision=1`; rounds to 0.0 for the first ~6 minutes)
5. `button.server_trigger_poll` exists

---

## S12 — Health Endpoints (Haiku #3)

1. `GET /healthz` -> 200 with plain text `Healthy` or `Degraded`
2. `GET /alive` -> 200

---

## S13 — Multi-Cycle: TriggerPoll × 2 (Opus)

1. Record initial `monthly_used` from `GetStatus`
2. `TriggerPoll` location "Barcelona" → `triggeredCount` ≥ 1
3. Wait 30s for poll round to complete
4. Verify `monthly_used` increased (expect increment ~12, sum of call weights of resolved domains)

---

## S14 — Budget Tracking (Opus)

1. `GetStatus` → `daily_used` > 0
2. `GetStatus` → `monthly_limit` = 300000 (free tier default)
3. Budget reflects actual API calls made during the test

---

## S15 — Teardown (Opus)

1. Remove integration: `DELETE /api/config/config_entries/entry/<entry_id>`
2. Verify njord entities removed from `/api/states`
3. `docker compose -f e2e/docker-compose.e2e.yml down -v`
