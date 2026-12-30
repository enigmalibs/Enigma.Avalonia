# CODE-REVIEW-DFB5 — [High] A docking drag goes on after the pointer capture is lost

**Completed:** 2026-12-30
**Branch:** `review/code-review-dfb5-dock-capture`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A docking drag now ends when something else takes the pointer. Before, the preview stayed on screen,
followed the pointer without any button pressed, and the next click moved the pane.

## Files touched

- Modified: `docs/guides/docking.md`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/DockingDragTests.cs`

## Decisions taken at build time

- **A move without the left button also ends the drag.** Capture can go to a control inside the host, and
  then no capture-lost event reaches the panel.
- **No keyboard cancel**: `Escape` during a drag is a feature nobody asked for; the finding is about a drag
  that nothing can end.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/docking.md`: an abandoned drag leaves the layout as it was.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 439 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: a normal drop on an edge, a lost capture during the drag and before its threshold, and a move
  without the button.
- The cycle was a wrong lookup in the new tests, not in the control.
- Fix cycles used: 1 of 3.
