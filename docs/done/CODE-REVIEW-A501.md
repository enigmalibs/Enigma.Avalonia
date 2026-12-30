# CODE-REVIEW-A501 — [Medium] `NavigationView` ignores entries that arrive after its template

**Completed:** 2026-12-30
**Branch:** `review/code-review-a501-late-entries`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A rail filled after it was on screen, after a sign-in for example, laid out its entries wrongly and showed no
selection. It now follows `Items` and `FooterItems` at any time, whether they are changed or replaced.

## Files touched

- Modified: `docs/guides/navigation.md`, `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationViewTests.cs`

## Decisions taken at build time

- **The rail listens to its own lists**, not to the application's collections. The lists already follow those,
  through weak events.
- **The highlighting is posted.** The list adjusts its own selection to the same change, and setting it in
  between could be undone or shifted by that adjustment.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/navigation.md`: the advice to fill the collections first is gone.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 515 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: eight cases: both orientations, late entries in both lists, added or replaced, changes around the
  selected entry, and the rail's lifetime.
- The cycle was the lifetime test, which did not let the renderer draw the frame that releases the rail.
- Fix cycles used: 1 of 3.
