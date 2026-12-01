## Why

A codebase audit flagged minor DI registration hygiene issues: a duplicate `TimeProvider.System` registration in `GrpcSetup` (already registered by `CoreSetup`) and an `HttpMetricsHandler` newed up via factory lambda instead of resolved through DI.

## What Changes

- Remove `TryAddSingleton(TimeProvider.System)` from `GrpcSetup` — Core already registers it, and Grpc depends on Core.
- Change `HttpMetricsHandler` registration from `AddHttpMessageHandler(() => new HttpMetricsHandler())` to `AddHttpMessageHandler<HttpMetricsHandler>()` with a transient DI registration.

## Non-goals

- **HealthSetup config binding**: The manual `PersistenceOptions` binding in `HealthSetup` runs at service registration time (before the provider is built). Using `IOptions<T>` requires a built provider. The only alternative is deferring the health check decision to runtime, which overcomplicates a startup-only conditional. Kept as-is.
- No API budget impact.

## Capabilities

### New Capabilities

- `di-registration-hygiene`: Remove duplicate service registrations and prefer DI resolution over factory lambdas for message handlers.

### Modified Capabilities

(none)

## Impact

- `Njord.Grpc/Configuration/GrpcSetup.cs` — remove one line
- `Njord.OpenMeteo/Configuration/OpenMeteoSetup.cs` — change handler registration pattern
