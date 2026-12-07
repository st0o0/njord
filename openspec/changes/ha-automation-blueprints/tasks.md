## 1. ha-njord attribute mapping

- [x] 1.1 Review current ha-njord entity mapping in `D:\GIT\ha-njord` to understand how gRPC EntityStateUpdate fields become HA entity attributes.
- [x] 1.2 Add `confidence` (float) and `confidence_level` (string) attributes to alert entity mapping in ha-njord for all alert entity types.
- [x] 1.3 Add `confidence`, `confidence_level`, `best_start` (ISO string), `best_hours` (int) attributes to score entity mapping in ha-njord.
- [x] 1.4 Add `overall` (string), `variables` (dict) attributes to trend entity mapping for ForecastStability in ha-njord.
- [x] 1.5 Tests in ha-njord for the new attribute mapping.

## 2. Blueprint YAML files

- [x] 2.1 Create `docs/blueprints/` directory in njord repo.
- [x] 2.2 Write `docs/blueprints/confidence-gated-alert.yaml`: HA blueprint with inputs for alert entity, confidence threshold, action. Triggers on state change to "on", conditions on confidence attribute.
- [x] 2.3 Write `docs/blueprints/weather-window-scheduler.yaml`: HA blueprint with inputs for score entity, min score, action. Reads best_start attribute, schedules action via `at` trigger.
- [x] 2.4 Write `docs/blueprints/stability-guard.yaml`: HA blueprint with inputs for stability entity, guarded automation, max wait. Checks overall attribute, delays if volatile.
- [x] 2.5 Write `docs/blueprints/day-planner.yaml`: HA blueprint with inputs for notification service, score entities, time. Sends morning summary.

## 3. Documentation

- [x] 3.1 Create `docs/blueprints/index.md`: overview page listing all blueprints with descriptions.
- [x] 3.2 Create `docs/blueprints/confidence-gated-alert.md`: usage guide with screenshots/examples.
- [x] 3.3 Create `docs/blueprints/weather-window-scheduler.md`: usage guide.
- [x] 3.4 Create `docs/blueprints/stability-guard.md`: usage guide.
- [x] 3.5 Create `docs/blueprints/day-planner.md`: usage guide.
- [x] 3.6 Add blueprints section to VitePress sidebar navigation in `docs/.vitepress/config.ts`.

## 4. Validation

- [x] 4.1 Validate blueprint YAML syntax (HA blueprint schema).
- [x] 4.2 Verify ha-njord tests pass.
- [x] 4.3 Verify docs site builds with `pnpm -C docs build`.
