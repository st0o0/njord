## ADDED Requirements

### Requirement: Ensemble response deserialization uses source-generated context

All `JsonSerializer.Deserialize` calls in `EnsembleResponseMappingExtensions` SHALL use the `OpenMeteoJsonContext` source-generated serializer instead of reflection-based overloads.

#### Scenario: Time array deserialization uses source-gen

- **WHEN** `EnsembleResponseMappingExtensions` deserializes the time array from the API response
- **THEN** it SHALL use `OpenMeteoJsonContext.Default` metadata for `long[]`

#### Scenario: Value array deserialization uses source-gen

- **WHEN** `EnsembleResponseMappingExtensions` deserializes variable value arrays from the API response
- **THEN** it SHALL use `OpenMeteoJsonContext.Default` metadata for `double?[]`

### Requirement: OpenMeteoJsonContext declares all production deserialization types

The `OpenMeteoJsonContext` SHALL declare `[JsonSerializable]` attributes for every type deserialized by `JsonSerializer.Deserialize` in production code within `Njord.OpenMeteo`.

#### Scenario: Primitive array types are declared

- **WHEN** production code deserializes `long[]` or `double?[]`
- **THEN** `OpenMeteoJsonContext` SHALL have corresponding `[JsonSerializable(typeof(...))]` attributes
