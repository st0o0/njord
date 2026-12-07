---
title: Stability Guard
---

# Stability Guard

Wrap any weather-triggered automation with a forecast stability check. When the forecast is volatile -- predictions are changing significantly between polls -- this blueprint delays the action and re-checks after the next update. This prevents wasted actions based on unstable forecasts.

## How It Works

njord's ForecastStability feature tracks how much forecasts change between consecutive polls. The stability entity exposes an `overall` attribute with one of four values: `stable`, `drifting`, `volatile`, or `unknown`. This blueprint monitors a trigger entity (like an alert) and checks the stability entity before allowing the action to proceed.

- **Stable or Drifting**: The action proceeds immediately.
- **Volatile**: The blueprint waits for the configured interval and re-checks. If still volatile after the maximum wait, the action proceeds anyway (better to act late than never).

## Required Features

- **ForecastStability** must be enabled (disabled by default)
- A trigger entity whose state changes should be guarded (any njord entity)

## Inputs

| Input | Type | Default | Description |
|-------|------|---------|-------------|
| `stability_entity` | Entity (sensor) | -- | The njord ForecastStability entity |
| `trigger_entity` | Entity | -- | The entity whose state change triggers the automation |
| `trigger_state` | String | `on` | The state value that triggers the action |
| `max_wait_minutes` | Number | 120 | Maximum time to wait for stability before proceeding anyway |
| `action` | Action | -- | The action to perform when conditions are met |

## Example

Guard a frost alert action with a stability check:

1. Import the blueprint
2. Set **Stability Entity** to `sensor.njord_vienna_forecast_stability`
3. Set **Trigger Entity** to `binary_sensor.njord_vienna_frost`
4. Set **Trigger State** to `on`
5. Set **Max Wait** to `120` (minutes)
6. Set **Action** to turn on the garden heating

```yaml
service: switch.turn_on
target:
  entity_id: switch.garden_heating
```

## Tips

- **Irrigation control**: Avoid watering the garden when the rain forecast is volatile. Guard a "no rain expected" condition with stability to prevent wasting water on a forecast that might change.
- **Heating and cooling**: Guard HVAC actions to avoid cycling when the temperature forecast is unstable.
- **Stack with confidence**: Use the [Confidence-Gated Alert](./confidence-gated-alert) blueprint for the trigger and the Stability Guard to double-check. High confidence + stable forecast = highest certainty.
- **Per-variable stability**: The stability entity also exposes per-variable breakdowns in its `variables` attribute. Advanced users can build template conditions that check specific variables (e.g., only guard on temperature stability).
