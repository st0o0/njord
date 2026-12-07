---
title: Automation Blueprints
---

# Automation Blueprints

njord provides pre-built Home Assistant automation blueprints that leverage its unique intelligence signals -- forecast confidence, stability tracking, and composite weather windows. These blueprints let you build smarter automations that go beyond simple threshold alerts.

## Available Blueprints

| Blueprint | Description |
|-----------|-------------|
| [Confidence-Gated Alert](./confidence-gated-alert) | Only trigger actions when an alert is active **and** confidence exceeds your threshold |
| [Weather Window Scheduler](./weather-window-scheduler) | Schedule actions during the best weather window identified by composite scores |
| [Stability Guard](./stability-guard) | Delay weather-triggered actions when the forecast is volatile |
| [Day Planner](./day-planner) | Send a morning summary with composite scores and best time windows |

## How to Import

### Option 1: Import via URL

In Home Assistant, go to **Settings > Automations & Scenes > Blueprints** and click **Import Blueprint**. Paste the raw YAML URL from the njord docs site.

### Option 2: Copy and Paste

Copy the YAML from the blueprint page and save it as a file in your Home Assistant `blueprints/automation/njord/` directory. Restart Home Assistant to pick it up.

## Requirements

- njord running and connected via the [ha-njord integration](/home-assistant/)
- The features referenced by each blueprint must be enabled in your njord configuration
- Home Assistant 2024.1 or later

::: tip
Most composite score features (OutdoorDay, GardenCare, ExerciseWindow) and ForecastStability are disabled by default. Enable them in your njord configuration before using the blueprints that reference them. See [Features & Budget](/getting-started/features) for details.
:::
