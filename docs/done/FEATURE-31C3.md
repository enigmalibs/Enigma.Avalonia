# FEATURE-31C3 — ContentDialog focuses its main button

**Completed:** 2026-12-30
**Branch:** `feature/feature-31c3-dialog-focus`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A `ContentDialog` focuses its main button when it opens, visibly, so `Enter` presses it and `Escape`
closes the dialog. `DefaultButton` names that button. `FocusMainButton` (default `true`) turns it off,
per dialog or on the host. On close, the element that had the focus before gets it back.

## Files touched

- **Modified** `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `DefaultButton.cs`,
  `src/Enigma.Avalonia.Desktop/Services/ContentDialogService.cs`
- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogFocusTests.cs`, this file
- **Modified** `tests/…/Services/ContentDialogServiceTests.cs`, `tests/…/TestAppBuilder.cs`
- **Modified** `samples/…/ViewModels/ServicesTestingPageViewModel.cs`,
  `docs/guides/dialogs-overlay-infobar.md`, `docs/roadmap.md`, `docs/plan/FEATURE-31C3.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| When to restore the focus | After the close, not during it | The button that opened the dialog is usually disabled until its async command ends |
| Two dialogs in a row on one host | The focus goes back after the last one | Nothing has the focus between the two, so the first element is kept |
| Old template parts' handlers | Detached before attaching new ones | The parts are now fields; gotcha 7 |

## Deviations & follow-ups

- **Behaviour change** for existing applications: dialogs now take the focus. For the 1.4.0 notes.
- **Intermittent test-run error, fixed here.** About 1 desktop run in 12 ended with "The calling thread
  cannot access this object": plain tests ran beside the headless session while it was being set up.
  The desktop tests now run one at a time (`TestAppBuilder.cs`). Not seen in 24 runs of the baseline, so
  this run's new tests may have made it likelier; the library is not involved.

## Documentation sweep

The dialogs guide said that `DefaultButton` "declares intent only": rewritten, with a section on the
focus. Nothing else stale.

## Build/test evidence

- Build 0 warnings, 0 errors; 408 passed, 0 failed, 0 skipped (17 added). Baseline: see
  `FEATURE-782D-PHASE01`.
- After the parallelism change: 60 desktop runs out of 60 without an error.
- Showcase rendered off-screen: the focus is on *Confirm* in one dialog and in the field of the other.
- The snippet added to the guide compiles with 0 warnings.
- Fix cycles used: 1 of 3 (a new test re-applied the template while the dialog was hidden).
