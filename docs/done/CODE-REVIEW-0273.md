# CODE-REVIEW-0273 — [Medium] Rows with equal sort keys change order when the view refreshes

**Completed:** 2026-12-30
**Branch:** `review/code-review-0273-stable-sort`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Refreshing a sorted view could shuffle the rows whose sort keys are equal, so adding one row moved others on
screen. Equal keys now keep the order they have in the source, ascending and descending.

## Files touched

- Modified: `docs/guides/data-collectionview.md`, `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Data/CollectionViewSortingTests.cs`

## Decisions taken at build time

- **LINQ's `Order`** replaces `List<T>.Sort`: it is documented as stable, and the comparison is unchanged.

## Deviations & follow-ups

- The test that deliberately ignored the order of tied items is replaced by one that checks it.

## Documentation sweep

- `docs/guides/data-collectionview.md`: the sort is stable; the advice to add a tie-breaker is gone.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 471 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: forty rows over two keys, in both directions.
- Fix cycles used: 0 of 3.
