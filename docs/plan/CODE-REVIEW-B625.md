# CODE-REVIEW-B625 — [High] Two overlapping dialogs receive the same answer

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-b625-dialog-overlap`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** ASYNC-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Let the service show one dialog at a time: a second call waits until the first has closed. The control itself refuses `ShowAsync` while it is open.

## 2. Context

A second `ShowAsync` rewrites the open dialog in place, and one click then answers both callers. In the showcase, closing the window over a "Discard changes" dialog and choosing *Leave* also tells the first caller `Primary`: the question the user never answered is taken as a yes. A probe confirmed `Primary` for both.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/ContentDialogService.cs:62-70`
- `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs:511-526`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/MainWindow.axaml.cs:39-45`

**Rule** — dotnet-async *General rules*; review-standards `reference/solid.md` §Single responsibility.

## 3. Acceptance criteria

- [x] Overlapping service calls show one after the other, each with its own answer.
- [x] `configure` runs when its dialog's turn comes.
- [x] An exception in `configure` does not block the queue.
- [x] The guide documents the queue.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Second call on the service | Wait in turn | Both questions get a real answer | Throwing: every caller would need a guard. Cancelling the first: it would answer for the user |
| Second call on the control itself | `InvalidOperationException` | A control used directly has no queue, and a wrong answer is worse than an error | Joining the open dialog: that is the defect |
