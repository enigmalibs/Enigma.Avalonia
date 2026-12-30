# CODE-REVIEW-3DDE — [Medium] Two controls mishandle a second template

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-3dde-second-template`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-05 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Detach the previous button in `InfoBar`; in `DockingHost` move the existing layout to the new template, and never wire a group twice.

## 2. Context

CLAUDE.md gotcha 7: `OnApplyTemplate` can run more than once. `InfoBar` keeps the old close button wired. `DockingHost` builds its first layout again: panes the user closed come back and the arrangement is lost.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs:118-125`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:192-222`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:97-104`

**Rule** — CLAUDE.md gotcha 7; review-standards `reference/exceptions.md` §Disposal and `finally`.

## 3. Acceptance criteria

- [ ] The old close button no longer closes the bar.
- [ ] A new template keeps the docking layout, closed panes included.
- [ ] Setting the same root twice raises each event once.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
