# CODE-REVIEW-3D59 — [High] Dialog buttons execute commands whose `CanExecute` says no

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-3d59-dialog-canexecute`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** MVVM-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Disable the button while its command cannot execute, following `CanExecuteChanged` as long as the dialog is open, and never execute a refused command.

## 2. Context

The three buttons call `Execute` without asking `CanExecute`, and they look enabled. A command guarded against an invalid form or a missing right runs anyway from a dialog, while the same command on a `Button` would not.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs:458-476`

**Rule** — communitytoolkit-mvvm *Commands*.

## 3. Acceptance criteria

- [ ] A button whose command cannot execute is disabled and never runs it.
- [ ] It follows `CanExecuteChanged` while the dialog is open.
- [ ] `Is…ButtonEnabled` still works, alone or combined.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
