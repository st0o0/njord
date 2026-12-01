## ADDED Requirements

### Requirement: TimeProvider registered exactly once

`TimeProvider.System` SHALL be registered as a singleton in `CoreSetup` only. No other setup class SHALL register it.

#### Scenario: GrpcSetup does not register TimeProvider

- **WHEN** `GrpcSetup.Setup` configures services
- **THEN** it SHALL NOT call `TryAddSingleton(TimeProvider.System)` or any other TimeProvider registration

### Requirement: HttpMetricsHandler resolved through DI

`HttpMetricsHandler` SHALL be registered as a transient service and resolved by the HTTP client builder via `AddHttpMessageHandler<HttpMetricsHandler>()` instead of a factory lambda.

#### Scenario: Handler resolved from container

- **WHEN** `AddDomainClient` configures the HTTP client pipeline
- **THEN** `HttpMetricsHandler` SHALL be added via `AddHttpMessageHandler<HttpMetricsHandler>()`
