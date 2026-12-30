# CODE-REVIEW-D152 — [Low] Null-forgiving operators without their justification

**Completed:** 2026-12-30
**Branch:** `review/code-review-d152-null-forgiving`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The solution asks for a reason on every `!`. Three in the library and some forty in the tests had none. The
library needs none any more, and the tests fail with a message that names what is missing.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockTabGroup.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/BaseEditorOfT.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ByteArrayEditor.cs`, `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogBackgroundTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogFocusTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/DockingDriver.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarPaletteTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/SettingsCardPointerTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Data/CollectionViewBindingTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/TestAppBuilder.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ResourceKeyTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ThemeSource.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ThemeVariantTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Theming/AccentPaletteTests.cs`, `tests/Enigma.Avalonia.Mobile.UnitTests/TestAppBuilder.cs`, `tests/Enigma.Avalonia.Mobile.UnitTests/Themes/PaletteSource.cs`, `tests/Enigma.Avalonia.Mobile.UnitTests/Themes/PaletteTests.cs`, `tests/Enigma.Avalonia.Mobile.UnitTests/Theming/AccentPaletteTests.cs`

## Decisions taken at build time

- **`TestApp.Running`** replaces `Application.Current!`, and says which attribute the test lacks.
- **What stays**: `!` with its reason on the line, and `null!` where a test passes null on purpose.
- **Unused `using` directives removed too**: this change left some, and the search found the others.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- A search of the code lists every operator left, each with its reason or a null passed on purpose.
- Fix cycles used: 0 of 3.
