# CODE-REVIEW-8FF6 — [Medium] `NavigationFailed` can be raised off the UI thread

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-8ff6-failed-thread`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** ASYNC-04 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Await the navigation in a method with its own `catch`, so that the event is raised where the navigation started.

## 2. Context

The last-resort branch reports from a `ContinueWith` continuation, which runs on a pool thread. A handler that shows the error, the obvious thing to do, then fails with a cross-thread exception and hides the original one.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs:61-65`

**Rule** — dotnet-async *UI-thread marshaling*.

## 3. Acceptance criteria

- [ ] Every phase is reported on the thread that navigated.
- [ ] No `!` is needed any more.
- [ ] The guide drops its warning.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
