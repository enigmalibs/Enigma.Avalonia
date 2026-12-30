# CODE-REVIEW-B625 — [High] Two overlapping dialogs receive the same answer

**Completed:** 2026-12-30
**Branch:** `review/code-review-b625-dialog-overlap`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A second `ShowAsync` rewrote the open dialog, and one click answered both callers. The service now shows
dialogs one after the other, in the order of the calls; the control itself refuses to be shown twice.

## Files touched

- Modified: `docs/guides/dialogs-overlay-infobar.md`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/MainWindow.axaml.cs`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `src/Enigma.Avalonia.Desktop/Services/ContentDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/IContentDialogService.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/ContentDialogServiceTests.cs`

## Decisions taken at build time

- **The next dialog opens in its own dispatcher job**, after the caller of the previous one has its answer.
- **The queue belongs to the host.** Registering another host starts a new queue, so a dialog abandoned with
  its window cannot hold back the next window's dialogs.
- **A dialog asked for from inside an open dialog waits as well.** The guide says so: ask in the content of
  the open dialog, or close it first.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/dialogs-overlay-infobar.md`: the queue, and the exception on the control.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 450 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: five tests, on the order of the dialogs, on the answers, on a `configure` that throws, on a replaced
  host and on the control.
- Fix cycles used: 0 of 3.
