# CODE-REVIEW-803B — [Low] Stale comments and unused leftovers

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-803b-leftovers`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** STYLE-04 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Remove the first two; rewrite the comments to stand on their own.

## 2. Context

A popup field nothing reads, a style class nothing defines, comments that name phases and plan sections without their plan, and one that says the default button takes the accent, which it does not.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonDropDownButton.cs:18`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/InfoBar.axaml:53`
- `src/Enigma.Avalonia.Desktop/Themes/Brushes.axaml:43`
- `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs:108`
- `samples/Enigma.Avalonia.Desktop.Showcase/Program.cs:13`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs:135`

**Rule** — review-standards `reference/style.md` §Dead and stale code.

## 3. Acceptance criteria

- [x] None of the six is left.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
