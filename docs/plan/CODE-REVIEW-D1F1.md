# CODE-REVIEW-D1F1 — [Medium] The docking and navigation controls have no behaviour tests

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-d1f1-dock-tests`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** TEST-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Cover building from a model, dropping on the centre and each edge, collapsing, closing and the two pane flags with headless mouse input; cover the rail's two-list selection.

## 2. Context

The largest control of the library, which moves and closes the user's panes, is only checked for "the template applies". Three of this report's findings sit in that untested code.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:226-660`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs:142-199`
- `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs:168-285`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs:82-88`

**Rule** — review-standards `reference/tests.md` §Presence; xunit-v3.

## 3. Acceptance criteria

- [x] Each behaviour named above has a test driven by real headless input.
- [x] The suite stays under 15 s.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
