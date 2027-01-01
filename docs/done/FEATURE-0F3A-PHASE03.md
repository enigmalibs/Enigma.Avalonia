# FEATURE-0F3A-PHASE03 — Remove the look lab

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-chosen-looks

## Summary

The showcase's temporary *Look lab* is gone: every family it compared has its answer. Navigation and the
editors have their new look in the library (PHASE01, PHASE02); the settings cards, the content dialog, the
overlay and the info bar keep the one they had.

## Files touched

- **Created** this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs` (the rail
  entry), `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs` (the two
  registrations), `docs/roadmap.md`, `docs/plan/FEATURE-0F3A.md`
- **Deleted** `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/`, 41 files

## Decisions taken at build time

None: the deletion is the one `FEATURE-AA4E` §2 announced.

## Deviations & follow-ups

- The suggestions that were not chosen stay readable in the history, up to commit `50443fd`.
- The follow-ups `FEATURE-AA4E` recorded for the overlay (`ProgressOverlayCard`, the overlay guide) and for
  the scrim lapse: both controls keep their look.

## Documentation sweep

No guide, README or agent file mentioned the lab.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-0F3A-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 714 passed, 0 failed, 0 skipped. No test added: the
  showcase has no test project.
- A search for the lab's names finds them in `docs/plan/`, `docs/done/` and the roadmap only.
- The showcase was started off-screen, through its own startup code, and its 12 pages opened one after the
  other, Dark and Light: no `NavigationFailed`, and the entry of the page on screen is the only one marked.
- Fix cycles used: 0 of 3.
