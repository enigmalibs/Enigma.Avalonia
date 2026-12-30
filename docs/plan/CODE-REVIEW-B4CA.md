# CODE-REVIEW-B4CA — [Low] Three files hold several responsibilities

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-b4ca-oversized-files`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** STYLE-03 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Move the layout building and the tree editing to internal classes, one demo to one view model, and the focus handling to its own class.

## 2. Context

`DockingHost` builds the layout from the model, edits the tree and runs the drag; the services page holds three independent demos; `ContentDialog` mixes its state with focus handling.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:1-688`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:1-582`
- `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs:1-527`

**Rule** — review-standards `reference/style.md` §Usings and files, `reference/solid.md` §Single responsibility.

## 3. Acceptance criteria

- [x] No file over 500 lines.
- [x] The public API is unchanged.
- [x] The suite passes without changes to its assertions.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
