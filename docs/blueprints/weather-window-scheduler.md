---
title: Weather Window Scheduler
---

# Weather Window Scheduler

Schedule an action during the best weather window identified by one of njord's composite score features. Instead of reacting to current conditions, this blueprint reads the predicted best time window and triggers your action at the right moment.

## How It Works

njord's composite scores (OutdoorDay, GardenCare, ExerciseWindow) evaluate multiple weather dimensions and identify the best upcoming time window. Each score entity exposes `best_start` (ISO datetime) and `best_hours` (window length) as attributes. This blueprint checks whether the score meets your minimum threshold and, if so, notifies you with the optimal window.

## Required Features

At least one composite score feature must be enabled in your njord configuration (all are disabled by default):

| Feature | What it scores |
|---------|---------------|
| OutdoorDay | General outdoor comfort (temperature, precipitation, air quality, UV, clouds) |
| GardenCare | Gardening conditions (soil moisture, weather, temperature, air quality) |
| ExerciseWindow | Exercise suitability (thermal comfort, air quality, precipitation, UV, wind) |

## Inputs

| Input | Type | Default | Description |
|-------|------|---------|-------------|
| `score_entity` | Entity (sensor) | -- | The njord composite score entity |
| `min_score` | Number (0--100) | 60 | Minimum score to trigger |
| `action` | Action | -- | The action to perform when a good window is found |

## Example

Get a notification when the outdoor day score is good enough for a walk:

1. Import the blueprint
2. Set **Score Entity** to `sensor.njord_vienna_outdoor_day`
3. Set **Min Score** to `65`
4. Set **Action** to:

```yaml
service: notify.mobile_app
data:
  title: "Good Day for Outdoors"
  message: >-
    Outdoor score: {{ states('sensor.njord_vienna_outdoor_day') }}/100
    ({{ state_attr('sensor.njord_vienna_outdoor_day', 'confidence_level') }} confidence).
    Best window: {{ state_attr('sensor.njord_vienna_outdoor_day', 'best_start') }}
    for {{ state_attr('sensor.njord_vienna_outdoor_day', 'best_hours') }} hours.
```

## Tips

- **Different thresholds for different activities**: A BBQ might need a score of 75+, while a walk is fine at 50+. Create multiple automations with different thresholds.
- **Combine with calendar**: Use the `best_start` attribute in a template to only act on windows that fall within your free time.
- **Score entity updates hourly**: The best window shifts as new forecast data arrives. The blueprint triggers on each score update that meets your threshold.
