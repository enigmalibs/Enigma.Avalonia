# FEATURE-2C88-PHASE02 — Pack scripts & runbook

**Completed:** 2026-12-30
**Branch:** `feature/feature-2c88-phase02-pack-scripts`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`packaging/pack.sh`, `pack.ps1` and `pack.bat`, adapted from Enigma.Icons, build both packages into
`artifacts/`. They check the tools, the repository root and that both versions match before
`git clean -dxf` deletes anything. They neither tag nor push.

## Files touched

- **Created** `packaging/pack.sh`, `packaging/pack.ps1`, `packaging/pack.bat`, this file
- **Modified** `docs/RELEASE.md`, `CLAUDE.md`, `docs/roadmap.md`, `docs/plan/FEATURE-2C88.md`

## Deviations & follow-ups

- **`pack.ps1` and `pack.bat` were not run**: there is no PowerShell on this machine. They differ from the
  Enigma.Icons scripts by the library names and the help text only.

## Documentation sweep

`docs/RELEASE.md` §4 (the script, the `git clean` warning, the icon check) and `CLAUDE.md` *Commands*.

## Build/test evidence

- `pack.sh` in throwaway clones, started from another directory: leaves the two `.nupkg` and nothing
  else, with no warning; with different versions, or in a copy nested in another repository, it exits
  with 1 and an untracked test file is still there.
- Build 0 warnings, 0 errors; 408 passed, 0 failed, 0 skipped. Baseline: see `FEATURE-782D-PHASE01`.
- Fix cycles used: 0 of 3.
