---
title: Day Planner
---

# Day Planner

Send a morning notification summarizing the day's composite weather scores and best time windows. Start your day knowing whether conditions are good for outdoor activities, gardening, or exercise -- and when the best window is.

## How It Works

At a configured time each morning, this blueprint reads one or more njord composite score entities and assembles a summary notification. Each score includes the numeric value (0--100), the confidence level, and the best time window if the score is above a minimum threshold.

## Required Features

At least one composite score feature must be enabled:

| Feature | What it scores |
|---------|---------------|
| OutdoorDay | General outdoor comfort |
| GardenCare | Gardening conditions |
| ExerciseWindow | Exercise suitability |

## Inputs

| Input | Type | Default | Description |
|-------|------|---------|-------------|
| `notify_service` | Text | -- | The notification service to call (e.g., `notify.mobile_app`) |
| `outdoor_entity` | Entity (sensor) | -- | OutdoorDay score entity (optional, leave empty to skip) |
| `garden_entity` | Entity (sensor) | -- | GardenCare score entity (optional, leave empty to skip) |
| `exercise_entity` | Entity (sensor) | -- | ExerciseWindow score entity (optional, leave empty to skip) |
| `notification_time` | Time | 07:00 | When to send the morning summary |
| `min_score` | Number (0--100) | 40 | Minimum score to include a window in the summary |

## Example

Get a daily summary at 7:30 AM with outdoor and exercise scores:

1. Import the blueprint
2. Set **Notification Service** to `notify.mobile_app`
3. Set **Outdoor Entity** to `sensor.njord_vienna_outdoor_day`
4. Set **Exercise Entity** to `sensor.njord_vienna_exercise_window`
5. Leave **Garden Entity** empty
6. Set **Notification Time** to `07:30`

The notification might look like:

```
Morning Weather Summary

Outdoor: 82/100 (high confidence)
  Best window: 10:00 - 14:00

Exercise: 71/100 (medium confidence)
  Best window: 08:00 - 12:00
```

## Tips

- **Customize timing**: Early risers can set it to 06:00; weekend-only planners can combine with a time condition.
- **Score threshold**: Set `min_score` to 0 to always see all scores, or raise it to only see actionable days.
- **Multiple locations**: If you have multiple njord locations configured, create one Day Planner per location using its score entities.
- **Actionable follow-up**: Pair with the [Weather Window Scheduler](./weather-window-scheduler) to both see the summary and get a reminder when the window starts.
