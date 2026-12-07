---
title: Confidence-Gated Alert
---

# Confidence-Gated Alert

Trigger an action only when a njord alert is active **and** the forecast confidence exceeds a threshold you set. This prevents automations from firing on low-confidence predictions that are likely to change.

## How It Works

njord computes a confidence score (0--100) for every alert by combining ensemble spread and forecast stability. This blueprint adds a condition: the alert must be on **and** its `confidence` attribute must be at or above your threshold before the action runs.

## Required Features

Any alert feature works with this blueprint:

- Weather alerts: Frost, Heat, Storm, HeavyRain, UV, Fog, Snow, Thunderstorm, Ice, WindChill, Visibility, TropicalNight, Humidity, RainProbability, PressureDrop
- Air quality alerts: SmogRisk, CompoundHeatStress, PollenBlast
- Multi-domain alerts: FireRisk, CoastalFlood, ShowerAlert, MigraineRisk, SwimmingConditions

## Inputs

| Input | Type | Default | Description |
|-------|------|---------|-------------|
| `alert_entity` | Entity (binary_sensor) | -- | The njord alert entity to monitor |
| `confidence_threshold` | Number (0--100) | 70 | Minimum confidence to trigger |
| `action` | Action | -- | The action to perform when conditions are met |

## Example

Monitor the frost alert and send a notification only when confidence is 70 or higher:

1. Import the blueprint
2. Set **Alert Entity** to `binary_sensor.njord_vienna_frost`
3. Set **Confidence Threshold** to `70`
4. Set **Action** to send a notification:

```yaml
service: notify.mobile_app
data:
  title: "Frost Warning"
  message: >-
    Frost expected with {{ state_attr('binary_sensor.njord_vienna_frost', 'confidence') }}%
    confidence. Expected in {{ state_attr('binary_sensor.njord_vienna_frost', 'hours_until') }} hours.
```

## Tips

- **Multi-tier alerting**: Create two automations from this blueprint -- one at confidence 50 (informational push) and one at confidence 80 (urgent action like turning on heating).
- **Combine with severity**: The alert entity also exposes a `severity` attribute (none, yellow, orange, red). Use a template condition in your action to escalate based on both confidence and severity.
- **Multiple locations**: Create one automation per location-alert pair. Each njord alert entity is location-specific.
