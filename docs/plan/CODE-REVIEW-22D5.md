# CODE-REVIEW-22D5 — [High] A selection made while a page is loading leaves the rail on a page that never opens

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-22d5-rail-page`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** ASYNC-03 in `docs/review/2026-12-30-solution.md`

## 1. Objective

When a navigation ends, compare the selection with the page on screen and go to the selected item if they differ; the last selection wins.

## 2. Context

While `OnAppearingAsync` of page A runs, a click on B moves the highlight to B and the navigation is dropped. When A has loaded, the rail still says B, the content is A, and clicking B again does nothing because it is already selected. The guide documents the trap; the user still falls into it.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs:54-67`
- `src/Enigma.Avalonia.Desktop/Services/NavigationService.cs:146-190`

**Rule** — dotnet-async *General rules*; review-standards `reference/exceptions.md` §Async and cancellation.

## 3. Acceptance criteria

- [x] The item selected during a navigation is opened when that navigation ends; with several, the last one.
- [x] A veto puts the rail back on the page on screen.
- [x] `NavigateToAsync` during a navigation is still dropped, as documented.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| What to do with the click | Remember it and navigate afterwards | The user asked for that page | Putting the highlight back: the click would look ignored |
