# FEATURE-7D44-PHASE02 — Showcase switch and guide

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

The showcase's Navigation page has a *Display mode* card that switches the main rail while the
application runs, and the navigation guide documents `NavigationView.DisplayMode` and the four modes.

## Files touched

- **Created** `samples/Enigma.Avalonia.Desktop.Showcase/Services/ShellSettings.cs`, this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs`,
  `ViewModels/MainWindowViewModel.cs`, `ViewModels/NavigationDemoPageViewModel.cs`,
  `Views/MainWindow.axaml`, `Views/NavigationDemoPageView.axaml`, `docs/guides/navigation.md`,
  `docs/guides/README.md`, `README.md`, `docs/roadmap.md`, `docs/plan/FEATURE-7D44.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How a page changes the main window's rail | A `ShellSettings` singleton that the window binds to and the page sets | The page ViewModel would otherwise take the window's ViewModel, and with it the whole shell, to change one value |
| What the selector shows | The enum's member names, in a `ComboBox` | It is a developer's showcase: the name shown is the one to write |
| Where the mode is kept | In memory only | The showcase persists no setting; it starts in the default mode |

## Deviations & follow-ups

- `ShellSettings` holds one value today. `FEATURE-688D-PHASE04` moves the showcase onto the shell window
  and is expected to add to it.

## Documentation sweep

The edits are this dev's own subject: `docs/guides/navigation.md` (the property and the enum in the
tables, `LabelMaxWidth`, `Header` and `IconData` rows corrected, a *Choosing how the entries are drawn*
section, the entry's parts and pseudo-classes in the notes), `docs/guides/README.md` (index line),
`README.md` (feature line). Nothing else is stale: `CLAUDE.md` names no navigation member, and
`RELEASENOTES.md` is written at release time.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 586 passed, 0 failed, 0 skipped.
- No test added: the dev changes the showcase and the documentation, and the library behaviour it
  shows is covered by `NavigationDisplayModeTests`.
- The showcase's main window was rendered off-screen on the Navigation page in each of the four modes,
  Dark and Light, by setting `ShellSettings.NavigationDisplayMode`: the rail and the card follow.
- The three XAML snippets and the C# snippet added to the guide were compiled, with compiled bindings,
  in a scratch project outside the repository: 0 errors.
- Not exercised: the application on a real desktop session. The switch was driven through the
  ViewModel, not by clicking the `ComboBox`.
- Fix cycles used: 0 of 3.
