# CODE-REVIEW-22D5 — [High] A selection made while a page is loading leaves the rail on a page that never opens

**Completed:** 2026-12-30
**Branch:** `review/code-review-22d5-rail-page`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A click on the rail while a page was loading moved the highlight and nothing else: the page never changed,
and a second click did nothing. The service now remembers which item the page on screen belongs to, and goes
on until the selection matches it.

## Files touched

- Modified: `docs/guides/navigation.md`, `src/Enigma.Avalonia.Desktop/Services/INavigationService.cs`, `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationServiceTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/TaskAssert.cs`

## Decisions taken at build time

- **Items selected in between are skipped**, not opened one after the other: only the last one counts.
- **`NavigateToAsync` returns after the follow-up navigation**, so the state it leaves is final.
- **A page that selects another item while it loads is followed** (a redirect to a sign-in page). It used to
  leave the rail on the target and the redirecting page on screen.
- The phase name `TryNavigateToItemAsync` stays: it is documented and applications may compare it.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/navigation.md`: the introduction and three notes, which described the defect as a limit.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 454 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: four tests, for the selection during a load and during `NavigateToAsync`, a veto after two
  selections, and a redirect. The test pinning dropped `NavigateToAsync` calls is unchanged.
- Fix cycles used: 0 of 3.
