# CODE-REVIEW-3DDE — [Medium] Two controls mishandle a second template

**Completed:** 2026-12-30
**Branch:** `review/code-review-3dde-second-template`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A control can get a second template while in use, from a style for example. The info bar then listened to its
old button too, and the docking host built its first layout again: closed panes came back.

## Files touched

- Modified: `docs/guides/docking.md`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs`, `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs`, `src/Enigma.Avalonia.Desktop/Controls/Ribbon/Ribbon.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/SecondTemplateTests.cs`

## Decisions taken at build time

- **The first layout is built once.** From then on it belongs to the user, even when every pane was closed.
- **The tab strips keep their two-way binding.** It clears the selection when the selected pane is removed. It
  also cleared it while the old template was taken down, so the control remembers its tab across the change.

## Deviations & follow-ups

- The lost tab selection was not in the review: the test of this item found it, in `DockTabGroup` and `Ribbon`.

## Documentation sweep

- `docs/guides/docking.md`: the note on `Panes` says that a later template takes the layout over.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 521 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: six cases that replace the template of a control in use.
- Three cycles, the maximum: a more realistic template swap in the test (one build in it did not compile),
  then the docking group, then the ribbon.
- Fix cycles used: 3 of 3.
