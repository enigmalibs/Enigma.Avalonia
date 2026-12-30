# BUG-2F62-PHASE02 — Ribbon buttons

**Completed:** 2026-12-30
**Branch:** `bugfix/bug-2f62-phase02-ribbon-buttons`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`RibbonButton`, `RibbonToggleButton` and `RibbonDropDownButton` had the settings cards' bug and take the
same fix: only the left button acts, any other press is left unhandled.

## Files touched

- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonButton.cs`, `RibbonToggleButton.cs`,
  `RibbonDropDownButton.cs`
- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/RibbonPointerTests.cs`, this file
- **Modified** `docs/guides/ribbon.md`, `docs/roadmap.md`, `docs/plan/BUG-2F62.md`

## Deviations & follow-ups

- The library's other press handlers were checked: the docking tab strip already filters on the left
  button; the dialog's backdrop still closes on any button, as planned.

## Documentation sweep

`docs/guides/ribbon.md`: one note. Nothing else stale.

## Build/test evidence

- Before the fix, 6 of the 9 button cases failed; all pass after it, plus a context-menu test.
- Build 0 warnings, 0 errors; 391 passed, 0 failed, 0 skipped. Baseline: see `FEATURE-782D-PHASE01`.
- Fix cycles used: 0 of 3.
