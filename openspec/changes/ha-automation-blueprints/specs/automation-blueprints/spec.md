## ADDED Requirements

### Requirement: Confidence-gated alert blueprint
The system SHALL provide an HA automation blueprint YAML file that triggers an action when a njord alert entity turns on AND the confidence attribute exceeds a user-configurable threshold. The blueprint SHALL accept inputs: alert entity ID, confidence threshold (default 70), and action to perform.

#### Scenario: Alert fires with high confidence
- **WHEN** the user imports the blueprint, selects binary_sensor.njord_frost, sets confidence threshold 70, and frost alert activates with confidence 85
- **THEN** the automation SHALL trigger the configured action

#### Scenario: Alert fires with low confidence
- **WHEN** frost alert activates with confidence 50 and threshold is 70
- **THEN** the automation SHALL NOT trigger

### Requirement: Weather window scheduler blueprint
The system SHALL provide an HA automation blueprint that schedules an action during the best window identified by a composite score entity. The blueprint SHALL read `best_start` and `best_hours` attributes from the score entity and trigger the action at `best_start`. Inputs: score entity ID, minimum score threshold (default 60), and action to perform.

#### Scenario: Good window found
- **WHEN** OutdoorDay score is 75 with best_start 10:00 and best_hours 4
- **THEN** the automation SHALL schedule the action at 10:00

#### Scenario: Score below threshold
- **WHEN** OutdoorDay score is 40 and threshold is 60
- **THEN** the automation SHALL NOT schedule any action

### Requirement: Forecast stability guard blueprint
The system SHALL provide an HA automation blueprint that wraps another automation with a stability check. It SHALL delay execution when the ForecastStability entity shows Volatile, waiting for the next poll cycle. Inputs: stability entity ID, guarded automation entity ID, max wait polls (default 2).

#### Scenario: Stable forecast
- **WHEN** the guarded automation triggers and ForecastStability overall is Stable
- **THEN** the guarded automation SHALL proceed immediately

#### Scenario: Volatile forecast
- **WHEN** the guarded automation triggers and ForecastStability overall is Volatile
- **THEN** the blueprint SHALL delay and re-check after the next poll (up to max_wait_polls times)

### Requirement: Composite day planner blueprint
The system SHALL provide an HA automation blueprint that sends a morning notification summarizing the day's composite scores and best windows. Inputs: notification service, score entities to include (list), notification time (default 07:00).

#### Scenario: Morning notification
- **WHEN** the configured time arrives and OutdoorDay score is 82 with window 10:00-14:00
- **THEN** the notification SHALL include the score, the window, and the confidence level

### Requirement: Blueprint documentation
Each blueprint SHALL have a corresponding documentation page in `docs/blueprints/` explaining: what it does, what njord features it requires, how to import it, and what inputs to configure.

#### Scenario: User finds blueprint docs
- **WHEN** a user visits the njord docs site blueprints section
- **THEN** they SHALL see a list of available blueprints with descriptions and import instructions
