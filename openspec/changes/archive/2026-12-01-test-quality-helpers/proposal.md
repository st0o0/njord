## Why

A test quality audit found 68 bare `Assert.True(result.Succeeded)` calls in validator tests and 91 `Assert.Null(Run(...))` calls in feature tests that produce zero diagnostic context on failure. Timeout value spellings are also inconsistent across test projects (mix of `30000` and `30_000`).

## What Changes

- Add `ValidationAssert.Succeeded(ValidateOptionsResult)` to `Njord.Tests.Shared` for validator success assertions with diagnostic messages.
- Add `FeatureAssert.NoResult(PipelineEvent?)` to `Njord.Tests.Shared` for feature "no result" assertions with diagnostic messages.
- Update all `Assert.True(*.Succeeded)` call sites (68 occurrences across 45 files) to use `ValidationAssert.Succeeded`.
- Update all `Assert.Null(Run(` call sites (91 occurrences across 56 files) to use `FeatureAssert.NoResult`.
- Standardize all timeout values to use underscore separators (`30_000` not `30000`).

## Non-goals

- Coverage gaps (new test classes for clients, gateway, etc.) -- separate effort.
- Test categorization/tagging (Traits) -- infrastructure change, separate effort.
- Integration test expansion -- separate effort.
- Expanding Verify snapshot usage -- separate effort.
- No API budget impact.

## Capabilities

### New Capabilities

- `test-assertion-helpers`: Assertion helpers and standardized formatting for test diagnostics.

### Modified Capabilities

(none)

## Impact

- `Njord.Tests.Shared/ValidationAssert.cs` -- add Succeeded method
- `Njord.Tests.Shared/FeatureAssert.cs` -- new file
- 45 validator test files -- replace Assert.True with ValidationAssert.Succeeded
- 56 feature test files -- replace Assert.Null(Run()) with FeatureAssert.NoResult(Run())
- ~26 test files -- standardize timeout spellings to use underscores
