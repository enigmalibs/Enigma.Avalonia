# CODE-REVIEW-3EF9 — [Medium] Two showcase view models use the container as a service locator

**Completed:** 2026-12-30
**Branch:** `review/code-review-3ef9-page-factory`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Two showcase view models pulled pages out of `IServiceProvider`, and the navigation guide taught the same.
Both now depend on an `IPageFactory`; `MainWindowViewModel` takes four dependencies instead of six.

## Files touched

- Modified: `docs/guides/navigation.md`, `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs`
- Created: `samples/Enigma.Avalonia.Desktop.Showcase/Services/IPageFactory.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/Services/PageFactory.cs`

## Decisions taken at build time

- **The factory stays in the showcase.** The library's extension point is `INavigationService.PageFactory`, a
  delegate; an interface of its own would tie it to one container style.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/navigation.md`: the container sample registers a factory, and the view model below it uses it.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 481 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- All eleven rail pages were opened and rendered off screen; the two commands of the Navigation page open the
  unlisted page (no rail entry selected) and Settings (its entry selected).
- Every C# and XAML snippet of the navigation guide was compiled in a scratch project: 0 warnings.
- Fix cycles used: 0 of 3.
