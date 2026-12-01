## Context

Minor DI hygiene: a redundant TimeProvider registration and a handler created outside DI.

## Goals / Non-Goals

**Goals:**
- Single registration of TimeProvider.System in CoreSetup.
- HttpMetricsHandler resolved through DI for future extensibility.

**Non-Goals:**
- Changing HealthSetup config binding pattern (requires provider at registration time).

## Decisions

**Remove TryAddSingleton, don't move it**: CoreSetup always runs before GrpcSetup in the setup chain. The TryAdd is a no-op.

**Register HttpMetricsHandler as transient**: DelegatingHandler instances are per-request by design when used with IHttpClientFactory. Transient is the correct lifetime.

## Risks / Trade-offs

No risks. Both changes are behaviorally identical.
