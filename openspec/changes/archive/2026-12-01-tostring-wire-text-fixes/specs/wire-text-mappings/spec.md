## ADDED Requirements

### Requirement: FeatureCategory has an explicit wire name mapping

The system SHALL provide an exhaustive switch-based `ToWireName()` extension method for `FeatureCategory` that returns lowercase wire names.

#### Scenario: Every FeatureCategory value maps to a non-empty lowercase string

- **WHEN** `ToWireName()` is called on any `FeatureCategory` value
- **THEN** it SHALL return a non-empty lowercase string
- **THEN** every defined enum value SHALL be covered by the switch

### Requirement: DomainKind has an explicit wire name mapping

The system SHALL provide an exhaustive switch-based `ToWireName()` extension method for `DomainKind` that returns lowercase wire names.

#### Scenario: Every DomainKind value maps to a non-empty lowercase string

- **WHEN** `ToWireName()` is called on any `DomainKind` value
- **THEN** it SHALL return a non-empty lowercase string
- **THEN** every defined enum value SHALL be covered by the switch

### Requirement: Wire text uses explicit mappings instead of ToString

The gRPC manifest mapping, poll state mapping, and trigger-poll response SHALL use explicit mapping methods or direct property access instead of `ToString()` on enums or records.

#### Scenario: ManifestMappingExtensions uses ToWireName for category

- **WHEN** an entity definition is built from a FeatureDescriptor
- **THEN** the category field SHALL use `FeatureCategory.ToWireName()`, not `ToString()`

#### Scenario: PollWorkerMessageMappingExtensions uses ToWireName for domain

- **WHEN** a DomainPollStateEntry is built from domain poll state
- **THEN** the domain name SHALL use `DomainKind.ToWireName()`, not `ToString()`

#### Scenario: PollManager uses Location.Name for trigger response

- **WHEN** a TriggerImmediatePollCompleted is built from poll targets
- **THEN** the target list SHALL use `Location.Name`, not `PollTarget.ToString()`
