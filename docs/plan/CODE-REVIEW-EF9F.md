# CODE-REVIEW-EF9F — [High] Closing a dialog or info bar through `IsOpen` leaves its `ShowAsync` pending for ever

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ef9f-isopen-close`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** ASYNC-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Raise `Closed` when `IsOpen` goes from `true` to `false`, whatever changed it; report `DialogResult.None` when no button answered.

## 2. Context

`Closed` is raised by the closing methods, not by the state change. Setting `IsOpen` to `false`, from code or through a binding, closes the surface but never completes the task: the awaiting code never resumes and its `AsyncRelayCommand` stays disabled until the application restarts.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs:480-526`
- `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs:134-169`

**Rule** — dotnet-async *General rules*; review-standards `reference/exceptions.md` §Async and cancellation.

## 3. Acceptance criteria

- [x] `IsOpen = false` completes `ShowAsync` on both controls, with `None` for the dialog.
- [x] `Closed` is raised once per closing.
- [x] A result from an earlier dialog is never reported again.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| `Close()` on a bar that is not open | No longer raises `Closed` | Nothing has closed | Keeping the event: it would complete nothing and mislead listeners |
