# CODE-REVIEW-8FF6 — [Medium] `NavigationFailed` can be raised off the UI thread

**Completed:** 2026-12-30
**Branch:** `review/code-review-8ff6-failed-thread`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

One phase of `NavigationFailed`, the last resort of a rail selection, was raised from a pool thread. A handler
that showed the error on screen failed itself, and hid the original exception.

## Files touched

- Modified: `docs/guides/navigation.md`, `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationServiceTests.cs`

## Decisions taken at build time

- **The phase keeps its name**, `TryNavigateToItemAsync`: applications may compare it.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/navigation.md`: the warning about that phase is replaced by the guarantee.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 523 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: a test where the page answers from another thread and a subscriber of `CurrentPage` throws.
- Fix cycles used: 0 of 3.
