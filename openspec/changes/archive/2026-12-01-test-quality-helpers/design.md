## Context

Validator tests use `Assert.True(result.Succeeded)` which gives no info on failure. Feature tests use `Assert.Null(Run(...))` with similar poor diagnostics. Timeout spellings are inconsistent.

## Goals / Non-Goals

**Goals:**
- Add two assertion helpers with diagnostic messages to `Njord.Tests.Shared`.
- Migrate all existing call sites to use the new helpers.
- Standardize timeout formatting.

**Non-Goals:**
- Adding new test coverage or test infrastructure.

## Decisions

**ValidationAssert.Succeeded**: Uses `Assert.True(result.Succeeded, message)` where the message joins all `result.Failures` entries. This follows the existing `SingleFailure` pattern in the same class.

**FeatureAssert.NoResult**: Uses `Assert.True(result is null, message)` where the message includes `GetType().Name` and the record's ToString. This leverages C# record `ToString()` for full state dump.

**Timeout standardization**: Use `30_000` style (C# digit separator) consistently. This is the more common style already in the codebase (64 occurrences vs 39 without separators).

## Risks / Trade-offs

No risks. All changes are test-only. The assertion behavior is equivalent; only the failure messages improve.
