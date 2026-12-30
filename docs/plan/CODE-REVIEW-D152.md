# CODE-REVIEW-D152 — [Low] Null-forgiving operators without their justification

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-d152-null-forgiving`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** STYLE-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Remove those the compiler does not need, replace the rest with a real check or one justified accessor per test project.

## 2. Context

The solution rule asks for a commented reason on every `!`; these have none, so a reader cannot tell a proof from a hope.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs:190`
- `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs:406`
- `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs:274`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogBackgroundTests.cs:36`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarPaletteTests.cs:64`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs:280`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs:148`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Theming/AccentPaletteTests.cs:38-87`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ResourceKeyTests.cs:85-193`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ThemeSource.cs:61-153`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ThemeVariantTests.cs:33-42`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Data/CollectionViewBindingTests.cs:111`
- `tests/Enigma.Avalonia.Mobile.UnitTests/Themes/PaletteTests.cs:37-191`
- `tests/Enigma.Avalonia.Mobile.UnitTests/Themes/PaletteSource.cs:42-63`
- `tests/Enigma.Avalonia.Mobile.UnitTests/Theming/AccentPaletteTests.cs:37-47`

**Rule** — CLAUDE.md *Solution rules*.

## 3. Acceptance criteria

- [x] Every remaining `!` carries its reason, or is an intentional null argument in a test.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
