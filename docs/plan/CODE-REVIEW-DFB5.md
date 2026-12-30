# CODE-REVIEW-DFB5 — [High] A docking drag goes on after the pointer capture is lost

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-dfb5-dock-capture`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

End the drag, and hide the preview, on `PointerCaptureLost`; drop a pending tab press the same way, and ignore moves without the left button.

## 2. Context

When the capture goes away during a drag (another window takes the pointer, a dialog opens), nothing ends the drag. The drop preview stays on screen, follows the pointer without any button pressed, and the next click anywhere moves the pane. A probe reproduced it: the layout was split by a release that belonged to no drag.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:64-72`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:273-306`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs:177-192`

**Rule** — review-standards `reference/xaml.md` §Code-behind.

## 3. Acceptance criteria

- [x] Losing the capture hides the preview and leaves the layout as it was.
- [x] A later move or release does nothing.
- [x] A normal drop still docks the pane.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
