# CODE-REVIEW-F719 — [Medium] Failures nobody listens for leave no trace

**Completed:** 2026-12-30
**Branch:** `review/code-review-f719-failure-trace`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A page that failed to open emptied the content area without a word when nobody listened to `NavigationFailed`,
and the showcase was such an application. It also had no handler of last resort.

## Files touched

- Modified: `docs/guides/navigation.md`, `samples/Enigma.Avalonia.Desktop.Showcase/App.axaml.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/MainWindow.axaml.cs`, `src/Enigma.Avalonia.Desktop/Services/INavigationService.cs`, `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/NavigationServiceTests.cs`
- Created: `samples/Enigma.Avalonia.Desktop.Showcase/Services/FailureReporter.cs`

## Decisions taken at build time

- **Area `Control`, level `Error`.** `.LogToTrace()` shows both with its defaults.
- **`FailureReporter` holds all four handlers** of the showcase, and starts before the first page opens.
- **A crash stays a crash.** The global handlers log at `Critical`, write the log out, and mark nothing as
  handled: the application's state is unknown by then.
- **The question before closing moved to the view model**, which logs a failure to ask it and lets the window
  close. In the window, an exception would have escaped from an `async void` handler.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/navigation.md`: *Reacting to failures* names the log, its level and its area.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 522 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: a test with a recording log sink.
- In the showcase, run off screen, a page factory that throws, a lost task, and a crash on the UI thread and on
  another thread were provoked: each was logged once, the first one also shown in the info bar. Closing the
  window twice asked once; *Cancel* kept it, *Leave* closed it.
- Fix cycles used: 0 of 3.
