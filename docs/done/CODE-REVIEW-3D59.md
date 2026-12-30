# CODE-REVIEW-3D59 — [High] Dialog buttons execute commands whose `CanExecute` says no

**Completed:** 2026-12-30
**Branch:** `review/code-review-3d59-dialog-canexecute`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The three dialog buttons executed their command whatever `CanExecute` said. A button is now enabled when its
flag and its command both agree, and it follows `CanExecuteChanged` while the dialog is open.

## Files touched

- Modified: `docs/guides/dialogs-overlay-infobar.md`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `src/Enigma.Avalonia.Desktop/Themes/Controls/ContentDialog.axaml`
- Created: `src/Enigma.Avalonia.Desktop/Controls/CommandWatcher.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogCommandTests.cs`

## Decisions taken at build time

- **The control enables the buttons, not the template.** The three `IsEnabled` template bindings are gone; an
  application with its own template gets the same behaviour.
- **A click the command refuses leaves the dialog open.** Closing it with `Primary` would report as done
  something that was not.
- **The dialog listens to its commands only while it is open in a window**: a view model's command would
  otherwise keep a closed window's dialog alive.
- `CommandWatcher` is internal and shared with the ribbon and card fix that follows.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/dialogs-overlay-infobar.md`: the rows on the commands and on the flags.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 464 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: eleven cases on the three buttons, on flags combined with commands, on a late refusal and on the
  number of listeners.
- The cycle replaced a garbage-collection test that also measured what the headless window holds; the test
  now counts the command's listeners.
- Fix cycles used: 1 of 3.
