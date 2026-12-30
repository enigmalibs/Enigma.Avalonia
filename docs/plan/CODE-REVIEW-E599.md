# CODE-REVIEW-E599 — [Medium] Choosing a ribbon menu item leaves the menu open

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-e599-menu-close`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-03 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Close the drop-down when one of its items is clicked.

## 2. Context

The command runs and the menu stays over the content until the user clicks elsewhere, unlike any other menu. Each application has to bind `IsDropDownOpen` and close it from every command.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonDropDownButton.cs:61-82`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonDropDownButton.axaml:46-66`

**Rule** — enigma-avalonia-desktop `reference/ribbon.md`; docs/guides/ribbon.md *Notes*.

## 3. Acceptance criteria

- [x] Clicking an item runs its command and closes the menu.
- [x] Closing it from the command, as the guide used to advise, still works.
- [x] Guide and showcase drop the workaround.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
