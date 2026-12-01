## ADDED Requirements

### Requirement: OTel resource includes service instance identifier

The OpenTelemetry resource configuration SHALL include a `service.instance.id` attribute that uniquely identifies the running instance.

#### Scenario: Docker container reports hostname as instance ID

- **WHEN** the njord service starts in a Docker container
- **THEN** the OTel resource SHALL include `service.instance.id` set to the container hostname
- **THEN** Prometheus scraping from multiple replicas SHALL distinguish each instance
