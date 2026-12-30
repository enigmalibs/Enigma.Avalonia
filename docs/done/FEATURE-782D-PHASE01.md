# FEATURE-782D-PHASE01 — Drop the net8.0 target

**Completed:** 2026-12-30
**Branch:** `feature/feature-782d-phase01-drop-net8`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`Enigma.Avalonia.Desktop` targets `net10.0` alone, like every other project of the solution. .NET 8
has been out of support since 2026-11-10. No source file depended on the target framework.

## Files touched

- **Modified** `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Enigma.Avalonia.Desktop.UnitTests.csproj` (comment only)
- **Modified** `README.md`, `CLAUDE.md`, `docs/RELEASE.md`
- **Modified** `docs/roadmap.md`, `docs/plan/FEATURE-782D.md` · **Created** this file

## Deviations & follow-ups

- The 1.3.0 release notes say that `net8.0` "stays for the 1.x line". 1.4.0 breaks that sentence, so
  its own notes have to say so under *Breaking Changes & Migration* (release item of this run).
- `<PackageReleaseNotes>` still describes 1.3.0: rewritten by the release item.

## Documentation sweep

README *Targets* line, `CLAUDE.md` commands and architecture, `docs/RELEASE.md` checks: updated with
the change. `RELEASENOTES.md` keeps its history as written.

## Build/test evidence

- **Run baseline** (run branch, commit `6fb97c5`): `dotnet build Enigma.Avalonia.slnx --no-incremental`
  0 warnings, 0 errors; `dotnet test --solution Enigma.Avalonia.slnx` 340 passed, 0 failed, 0 skipped.
  Clean, so every dev of this run is held to zero warnings and every test passing.
- After the change: 0 warnings, 0 errors; 340 passed, 0 failed, 0 skipped. Fix cycles used: 0 of 3.
