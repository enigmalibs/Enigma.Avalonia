# CODE-REVIEW-6A30 — [Medium] The packed READMEs have dead links and a wrong count

**Completed:** 2026-12-30
**Branch:** `review/code-review-6a30-readme-links`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Both READMEs are the packages' pages on nuget.org, where a relative link leads nowhere: the licence badge, the
licence and the release notes were dead. They now link to a page that exists or name the file.

## Files touched

- Modified: `README.md`, `docs/guides/README.md`, `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj`, `src/Enigma.Avalonia.Mobile/README.md`

## Decisions taken at build time

- **Two more claims corrected**, in the README and the package description: the library has editors for nine
  numeric types, not "every built-in numeric type" (there is none for `byte`), and none for "raw" byte arrays.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 552 tests, bad=0, 3s (run baseline: see `FEATURE-782D-PHASE01`).
- Every link left in the two files is absolute. Counted in the code: 13 editors, 31 colours, 28 brushes, six
  dialog sizes, four severities.
- Fix cycles used: 0 of 3.
