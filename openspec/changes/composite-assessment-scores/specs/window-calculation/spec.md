## ADDED Requirements

### Requirement: Best window calculation helper
The system SHALL provide a static helper method that, given a sequence of `(DateTimeOffset, double score)` hourly entries and a window width in hours, returns the best contiguous window: `(DateTimeOffset Start, int Hours, double AverageScore)`. "Best" means highest average score within the window. When fewer hourly entries exist than the window width, the helper SHALL use all available entries.

#### Scenario: Clear best window
- **WHEN** hourly scores are [30, 40, 80, 90, 85, 70, 50, 30] and window = 3
- **THEN** the best window SHALL be hours 2-4 (scores 80, 90, 85) with average 85.0

#### Scenario: Uniform scores
- **WHEN** all hourly scores are 60 and window = 4
- **THEN** the best window SHALL be the first 4 hours with average 60.0

#### Scenario: Fewer hours than window
- **WHEN** only 2 hourly entries exist and window = 4
- **THEN** the best window SHALL use the 2 available hours

#### Scenario: Empty input
- **WHEN** no hourly entries exist
- **THEN** the helper SHALL return null

### Requirement: Window calculation respects daylight
The helper SHALL accept an optional daylight filter (IsDay flag). When provided, only hours with IsDay > 0 SHALL be considered for the window. When all hours are nighttime, the filter SHALL be ignored and all hours considered.

#### Scenario: Daylight-only window
- **WHEN** hourly entries span 00:00-23:00, IsDay is provided, and daylight hours are 06:00-20:00
- **THEN** the window search SHALL only consider hours 06:00-20:00

#### Scenario: All nighttime
- **WHEN** all hours have IsDay = 0 (polar night scenario)
- **THEN** the window search SHALL fall back to all hours
