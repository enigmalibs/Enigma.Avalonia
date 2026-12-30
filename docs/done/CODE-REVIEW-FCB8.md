# CODE-REVIEW-FCB8 — [Medium] `CollectionViewSource` depends on the order its members are set

**Completed:** 2026-12-30
**Branch:** `review/code-review-fcb8-source-order`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A `Filter` handler added after `Source` was ignored in silence, and a description added before it was
observed twice and went on refreshing the view after its removal. The members can now be set in any order.

## Files touched

- Modified: `docs/guides/data-collectionview.md`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/CollectionViewPageViewModel.cs`, `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Data/CollectionViewSourceTests.cs`

## Decisions taken at build time

- **Adding or removing a `Filter` handler refreshes the view.** The event has explicit accessors for that; its
  type and name are unchanged.
- **The two lists report a `Clear()` as a removal** (`ResetBehavior.Remove`), so one collection handler sees
  every description come and go. The four attach and detach helpers are gone.

## Deviations & follow-ups

- The test that pinned the ignored filter is replaced by one that requires it to apply.

## Documentation sweep

- `docs/guides/data-collectionview.md`: the example, the refresh table and the notes.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 470 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: five cases, on late filters, on edits before and after the source, and on removed and cleared
  descriptions.
- Fix cycles used: 0 of 3.
