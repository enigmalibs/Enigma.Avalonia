# CODE-REVIEW-79F3 — [Low] The password demo prints the password

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-79f3-password-echo`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SEC-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Report its length only.

## 2. Context

The typed password is written in clear on the page, in the sample people copy.

**Locations** (at `21a87b8`)
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:234-236`

**Rule** — review-standards `reference/security.md` §Data at rest and in the UI.

## 3. Acceptance criteria

- [x] The page never shows the typed text.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
