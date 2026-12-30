# CODE-REVIEW-3EF9 — [Medium] Two showcase view models use the container as a service locator

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-3ef9-page-factory`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-06 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Move page creation behind an `IPageFactory` registered in the container, the only class that sees the provider; remove the two unused services.

## 2. Context

They take `IServiceProvider` and pull views and view models out of it, so their real dependencies are invisible, and the reference wiring teaches the pattern. `MainWindowViewModel` also takes six dependencies, two of which nothing reads. Medium rather than High: the showcase is never shipped.

**Locations** (at `21a87b8`)
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs:42-54`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs:90-94`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs:133-140`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs:51-60`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs:159-168`

**Rule** — dotnet-di-design; review-standards `reference/solid.md` §Dependency inversion.

## 3. Acceptance criteria

- [x] No view model receives `IServiceProvider`.
- [x] `MainWindowViewModel` takes only what it uses.
- [x] Every page still opens.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
