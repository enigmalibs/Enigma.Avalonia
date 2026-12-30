# CODE-REVIEW-F313 — [Low] Registering a null host is accepted and reported later, wrongly

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-f313-null-host`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** EXC-03 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Refuse null in the five methods with `ArgumentNullException.ThrowIfNull`.

## 2. Context

A null host passes start-up, and the first dialog fails with "has not been registered", which sends the reader to the wrong place. `ContentDialogService` fails at once, but with a `NullReferenceException`.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/InfoBarService.cs:23-26`
- `src/Enigma.Avalonia.Desktop/Services/OverlayService.cs:24-27`
- `src/Enigma.Avalonia.Desktop/Services/FileDialogService.cs:24-25`
- `src/Enigma.Avalonia.Desktop/Services/FolderDialogService.cs:24-25`
- `src/Enigma.Avalonia.Desktop/Services/ContentDialogService.cs:31-35`

**Rule** — review-standards `reference/exceptions.md` §Throwing.

## 3. Acceptance criteria

- [x] The five methods throw `ArgumentNullException`.
- [x] The interfaces document it.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
