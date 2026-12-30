# CODE-REVIEW-EF9F — [High] Closing a dialog or info bar through `IsOpen` leaves its `ShowAsync` pending for ever

**Completed:** 2026-12-30
**Branch:** `review/code-review-ef9f-isopen-close`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Setting `IsOpen` to `false`, from code or a binding, closed the surface but left `ShowAsync` pending for
ever, with the command that awaited it. Every closing is now reported, once.

## Files touched

- Modified: `docs/guides/dialogs-overlay-infobar.md`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ClosingThroughIsOpenTests.cs`

## Decisions taken at build time

- **A closing through `IsOpen` is reported in a later dispatcher job.** Code that awaits one dialog often
  opens the next, and changing `IsOpen` again while the first change is being delivered would hand bindings
  the two values in the wrong order. Buttons, `Close()` and `HideAsync()` still report synchronously.
- **Each opening has its own task.** A dialog shown before the previous closing was reported keeps its own
  answer.
- **`Close()` on a bar that is not open no longer raises `Closed`**, as planned. `HideAsync()` on a closed
  dialog never did.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/dialogs-overlay-infobar.md`: what `IsOpen` does, and when `Closed` is raised.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 445 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: six tests on both controls, including a dialog opened before the previous closing was reported.
- Fix cycles used: 0 of 3.
