# CODE-REVIEW-96F7 — [High] A `CollectionView` keeps every discarded page alive

**Completed:** 2026-12-30
**Branch:** `review/code-review-96f7-view-leak`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A page over a singleton view model's collection left its `CollectionView` behind on every visit: the source
kept the view, the view kept the page through its filter, and each one went on filtering and sorting. The
source now holds its views weakly.

## Files touched

- Modified: `docs/guides/data-collectionview.md`, `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Data/CollectionViewLifetimeTests.cs`

## Decisions taken at build time

- **Avalonia's own `WeakEvents.CollectionChanged`** is used, as its `ItemsControl` does, through a private
  listener: `CollectionView` gains no public member.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/data-collectionview.md`: hold a reference to a hand-built view that no control is bound to.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 466 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: two tests. Five dropped views and their pages are collected while the source lives; a view that is
  still held goes on refreshing after a collection.
- Fix cycles used: 0 of 3.
