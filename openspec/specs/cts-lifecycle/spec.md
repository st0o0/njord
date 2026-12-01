## ADDED Requirements

### Requirement: Actor CancellationTokenSource disposed in PostStop

Actors that own a `CancellationTokenSource` SHALL call both `Cancel()` and `Dispose()` in their `PostStop` override to release kernel resources immediately.

#### Scenario: OpenMeteoGateway PostStop disposes CTS

- **WHEN** the OpenMeteoGateway actor is stopped
- **THEN** `PostStop` SHALL cancel and dispose the `_stopped` CancellationTokenSource
