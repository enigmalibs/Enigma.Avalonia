# CODE-REVIEW-D1F1 — [Medium] The docking and navigation controls have no behaviour tests

**Completed:** 2026-12-30
**Branch:** `review/code-review-d1f1-dock-tests`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The docking host, the library's largest control, was only checked for "the template applies". Its layout
operations now have tests that press, move and release the mouse, and so does the rail's shared selection.

## Files touched

- Modified: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/DockingDragTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationViewTests.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/DockingDriver.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/DockingLayoutTests.cs`

## Decisions taken at build time

- **`DockingDriver` holds the mouse work**, and describes a layout in a line such as `H(A+B*|V(C*|D*))`. The
  drag tests of an earlier item use it too.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 542 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: 19 cases. Five deliberate breaks of the code (a swapped drop zone, no collapse, a swapped split, a
  drop on the own centre, a rail list left selected) each failed at least one of them.
- The whole suite runs in 7 s, under the 15 s limit.
- Fix cycles used: 0 of 3.
