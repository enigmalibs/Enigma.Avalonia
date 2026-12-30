# FEATURE-2C88 — Package icons & pack scripts

**Status:** IN PROGRESS
**Type:** FEATURE
**Branches:** `feature/feature-2c88-phase01-package-icons`, `feature/feature-2c88-phase02-pack-scripts`
**Run:** feature/2026-12-30-accent-net10-release

## 1. Objective

Both packages show their icon on nuget.org, and one command builds both artifacts, as in Enigma.Icons.

## 2. PHASE01 — Package icons

**Status:** DONE

1. Copy `enigma-avalonia-desktop-128.png` and `enigma-avalonia-mobile-128.png` from the Branding
   repository to `packaging/icon/`.
2. `<PackageIcon>` and the packed `None` item in each csproj.

**Acceptance**
- [x] Each `.nupkg` holds its own icon and its nuspec names it.

## 3. PHASE02 — Pack scripts & runbook

**Status:** TODO

1. `packaging/pack.sh`, `pack.ps1`, `pack.bat`, adapted from Enigma.Icons: check the tools, the
   repository root and that both versions match, then `git clean -dxf`, then pack both libraries into
   `artifacts/`.
2. `docs/RELEASE.md` §4 and `CLAUDE.md` *Commands* use them and warn about `git clean`.

**Acceptance**
- [ ] `pack.sh`, run in a clone, leaves exactly two `.nupkg` in `artifacts/`.
- [ ] It stops before deleting anything when the versions differ.
- [ ] Neither script pushes or tags.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Icon size | 128 × 128 | The size NuGet recommends, and the one Enigma.Icons and Enigma.Core use | 256, 64 |
| `git clean -dxf` in the scripts | Kept | Same behaviour as Enigma.Icons, as asked, and a release is built from clean sources | A softer clean that differs between the two repositories |
| Testing the scripts | In a clone in the scratch directory | `git clean` must never run in the working repository | Running them here |
