## Why

The OTel resource configuration lacks a `service.instance.id`, which means multi-instance deployments (e.g. replicated Docker containers) cannot distinguish metrics sources in Prometheus scraping.

## What Changes

- Add `service.instance.id` to the OpenTelemetry resource in `TelemetrySetup`, using `Environment.MachineName` (which returns the container hostname in Docker).

## Non-goals

- **IMeterFactory migration**: The 4 Telemetry classes use static meters accessed from Akka actors and stream stages. These are long-lived singletons, not DI-scoped services. Threading IMeterFactory through actor constructors and stream closures adds complexity for marginal benefit in a Docker service. The existing pattern (static meters + `.AddMeter()`) is the standard Akka.NET telemetry convention.
- **Distributed tracing (ActivitySource / WithTracing)**: A significant feature addition, not a cleanup. Deferred to a dedicated change.
- **TagList for metric tags**: Partially addressed in WP5 (cached telemetry tags in FeatureEngine). Remaining sites are low-impact.
- **HttpMetricsHandler DI registration**: Addressed in WP6.
- No API budget impact.

## Capabilities

### New Capabilities

- `otel-instance-id`: Add service instance identification to the OpenTelemetry resource for multi-instance deployments.

### Modified Capabilities

(none)

## Impact

- `Njord/Configuration/TelemetrySetup.cs` -- add service.instance.id to resource configuration.
