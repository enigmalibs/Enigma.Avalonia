# BUG-2F62-PHASE01 — Settings cards

**Completed:** 2026-12-30
**Branch:** `bugfix/bug-2f62-phase01-settings-cards`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`SettingsCard` and `SettingsCardExpander` act on the left button only (a touch or a pen counts as one).
Right and middle presses are left unhandled, so a `ContextFlyout` set by the application opens on right
click without also running the command or expanding the card.

## Files touched

- **Modified** `src/Enigma.Avalonia.Desktop/Controls/SettingsCard.cs`, `SettingsCardExpander.cs`
- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/SettingsCardPointerTests.cs`, this file
- **Modified** `docs/guides/settings-cards.md`, `docs/roadmap.md`, `docs/plan/BUG-2F62.md`

## Deviations & follow-ups

None. No built-in context menu, as planned: its entries depend on the application.

## Documentation sweep

`docs/guides/settings-cards.md`: the left-button rule and a context-menu sample. Nothing else stale.

## Build/test evidence

- Before the fix, 6 of the 8 new cases failed (right and middle clicks acted); all 8 pass after it.
- Build 0 warnings, 0 errors; 381 passed, 0 failed, 0 skipped. Baseline: see `FEATURE-782D-PHASE01`.
- Every snippet of the guide, extracted from the file, compiles with 0 warnings.
- Fix cycles used: 0 of 3.
