# CODE-REVIEW-6A30 — [Medium] The packed READMEs have dead links and a wrong count

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-6a30-readme-links`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** STYLE-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Link the licence to `https://licenses.nuget.org/MIT`, name repository files in plain text, and write thirteen.

## 2. Context

Both files are the packages' nuget.org pages, and nuget.org resolves no relative link: the licence badge, the licence and the release notes lead nowhere. README and package description also promise fourteen typed editors; there are thirteen.

**Locations** (at `21a87b8`)
- `README.md:4`
- `README.md:18`
- `README.md:31`
- `README.md:194`
- `src/Enigma.Avalonia.Mobile/README.md:4`
- `src/Enigma.Avalonia.Mobile/README.md:96`
- `docs/guides/README.md:43`
- `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj:35`

**Rule** — dotnet-release *Release documents*, link rule.

## 3. Acceptance criteria

- [x] No relative link in either packed README.
- [x] Every count matches the code.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
