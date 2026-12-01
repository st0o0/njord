## ADDED Requirements

### Requirement: Validator success assertions show failure details

`ValidationAssert.Succeeded` SHALL assert that a `ValidateOptionsResult` succeeded and, on failure, include the validation failure messages in the assertion output.

#### Scenario: Validation succeeds

- **WHEN** a `ValidateOptionsResult` with `Succeeded = true` is passed to `ValidationAssert.Succeeded`
- **THEN** the assertion SHALL pass silently

#### Scenario: Validation fails

- **WHEN** a `ValidateOptionsResult` with `Succeeded = false` is passed to `ValidationAssert.Succeeded`
- **THEN** the assertion SHALL fail with a message containing the validation failure strings

### Requirement: Feature no-result assertions show unexpected result type

`FeatureAssert.NoResult` SHALL assert that a `PipelineEvent?` is null and, on failure, include the result type name and string representation in the assertion output.

#### Scenario: Null result passes

- **WHEN** a null `PipelineEvent?` is passed to `FeatureAssert.NoResult`
- **THEN** the assertion SHALL pass silently

#### Scenario: Non-null result fails with diagnostics

- **WHEN** a non-null `PipelineEvent` is passed to `FeatureAssert.NoResult`
- **THEN** the assertion SHALL fail with a message containing the result type name and its string representation

### Requirement: Timeout values use underscore digit separators

All `Timeout = <value>` literals in test attributes SHALL use underscore-separated numeric literals (e.g. `30_000` not `30000`).

#### Scenario: Consistent formatting

- **WHEN** any test method has a `Timeout` attribute value
- **THEN** values of 1000 or greater SHALL use underscore separators
