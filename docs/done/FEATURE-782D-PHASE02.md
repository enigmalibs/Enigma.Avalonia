# FEATURE-782D-PHASE02 — Replace Enigma.Core in the editors

**Completed:** 2026-12-30
**Branch:** `feature/feature-782d-phase02-drop-enigma-core`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`Base64Editor` and `HexadecimalEditor` encode and decode with `System.Convert`. The package no longer
brings `Enigma.Core`, nor `BouncyCastle.Cryptography` through it. What the editors accept, reject and
write is unchanged.

## Files touched

- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Editors/Base64Editor.cs`, `HexadecimalEditor.cs`
- **Modified** `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj`, `Directory.Packages.props`
- **Modified** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`
- **Modified** `README.md`, `SECURITY.md`, `docs/RELEASE.md`, `docs/guides/editors.md`
- **Modified** `docs/roadmap.md`, `docs/plan/FEATURE-782D.md` · **Created** this file

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Keep service classes | No: each editor calls `Convert` itself | One or two calls each; an internal service would only forward them |
| Reject invalid text | The `Try…` / status-returning overloads | Typing goes through invalid states at every keystroke, which used to throw and swallow an exception each time |

## Deviations & follow-ups

- An application that used `Enigma.Core` types without referencing the package itself now has to
  reference it. For the 1.4.0 notes.

## Documentation sweep

README *Installation*, `SECURITY.md` *Scope*, the runbook's dependency check and the editors guide:
updated. `RELEASENOTES.md` keeps its history.

## Build/test evidence

- Old against new, in a throwaway console project referencing `Enigma.Core` 1.0.0: 1,492,513
  decodings of valid, whitespace-noised, mutated and random text, 0 differences in what is accepted or
  in the bytes; encoders identical on 300,000 random arrays. A deliberately wrong decoder was caught,
  so the comparison can fail.
- `dotnet list package --include-transitive` on Desktop: no `Enigma.Core`, no `BouncyCastle`.
- Build 0 warnings, 0 errors; 353 passed, 0 failed, 0 skipped (13 cases added). Baseline: see
  `FEATURE-782D-PHASE01`. Fix cycles used: 0 of 3.
