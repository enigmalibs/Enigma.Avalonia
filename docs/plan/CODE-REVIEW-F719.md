# CODE-REVIEW-F719 — [Medium] Failures nobody listens for leave no trace

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-f719-failure-trace`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** EXC-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Log every navigation failure through Avalonia's logger; in the showcase, report `NavigationFailed` in the info bar and the log, and register the three global handlers, logging at `Critical`.

## 2. Context

A page factory that throws empties the content area, and if nobody subscribed to `NavigationFailed`, as in the showcase, the exception is gone. The showcase has no last-resort handler either, although its `appsettings.json` configures log levels no class uses.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs:230-233`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs:60`
- `samples/Enigma.Avalonia.Desktop.Showcase/App.axaml.cs:42-83`

**Rule** — review-standards `reference/exceptions.md` §Global handlers, `reference/logging.md` §Levels.

## 3. Acceptance criteria

- [ ] A failure without a subscriber reaches Avalonia's log sink.
- [ ] The showcase shows and logs navigation failures.
- [ ] Unhandled UI, task and domain exceptions are logged.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
