# CODE-REVIEW-B4CA — [Low] Three files hold several responsibilities

**Completed:** 2026-12-30
**Branch:** `review/code-review-b4ca-oversized-files`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Three files held several jobs each, between 610 and 730 lines. `DockingHost` now runs the drag and leaves the
layout to `DockLayoutBuilder` and `DockLayoutTree`; `ContentDialog` leaves its buttons and its focus to
`DialogButton` and `DialogFocus`. The largest file has 492 lines.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/ServicesTestingPageView.axaml`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockingHost.cs`, `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ByteArrayEditorTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationServiceTests.cs`
- Created: `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/DemoContent.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/DialogDemoViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/InfoBarDemoViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/OverlayDemoViewModel.cs`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/DialogButton.cs`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/DialogFocus.cs`, `src/Enigma.Avalonia.Desktop/Controls/Dismissal.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockLayoutBuilder.cs`, `src/Enigma.Avalonia.Desktop/Controls/Docking/DockLayoutTree.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationFailureTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationFakes.cs`

## Decisions taken at build time

- **`Dismissal` is shared by `ContentDialog` and `InfoBar`**: both reported a closing exactly once with the same
  code.
- **All new classes of the library are internal.**
- **Two test files split as well**, because this run had made them longer than the limit.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- The public and protected members of the assembly, listed by reflection before and after, are identical.
- The tests moved between files without a change to an assertion; the number of tests is the same.
- The services page was driven off screen: dialogs, their limits, the overlay and the question on closing.
- Fix cycles used: 0 of 3.
