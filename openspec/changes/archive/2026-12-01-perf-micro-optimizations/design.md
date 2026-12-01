## Context

Three micro-optimization sites identified in polling-cycle paths. All are mechanical changes with no behavioral impact.

## Goals / Non-Goals

**Goals:**
- Reduce Correlate from O(n^2) to O(n+m)
- Eliminate per-skip allocations in FeatureEngine
- Eliminate params array allocation in SeriesAccess.AnyAt

**Non-Goals:**
- Changing FeatureRule.BuildContext (1-3 element List, not worth complexity)
- Changing ClientRequest.Uri (called once per 60-min poll, not hot)

## Decisions

**Correlate two-pointer**: Advance j while `b.ValidFrom + secondSpan <= a.ValidFrom`, then scan forward from j while `b.ValidFrom < aEnd`. Both arrays are time-sorted, so this finds all overlapping pairs in one pass.

**FeatureEngine tag caching**: Replace inline `new KeyValuePair` with a `static readonly` reason tag. Cache handler names in a `Dictionary<Type, string>` on first use to avoid `GetType().Name` per skip.

**SeriesAccess.AnyAt ReadOnlySpan**: Replace `params double?[]?[]` with `params ReadOnlySpan<double?[]?>`. Replace `.Any()` LINQ with a manual foreach since LINQ doesn't work on spans.

## Risks / Trade-offs

Correlate: The two-pointer approach produces identical results for sorted inputs. All `DomainForecast<T>.Points` are sorted by `ValidFrom` by construction.
