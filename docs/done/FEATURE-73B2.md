# FEATURE-73B2 — Release 1.4.0 of both packages

**Completed:** 2026-12-30
**Branch:** `feature/feature-73b2-release-1-4-0`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` carry 1.4.0, their release notes, and documents that
match them. Both packages were built with `packaging/pack.sh` in a scratch clone, inspected and deleted. The
merge, the tag, the publishing pack and the two pushes are left to the maintainer (`docs/RELEASE.md`).

## Files touched

- Modified: both library project files, `RELEASENOTES.md`, `README.md`, `src/Enigma.Avalonia.Mobile/README.md`,
  `SECURITY.md`, `docs/RELEASE.md`, `docs/guides/data-collectionview.md`

## Decisions taken at build time

- **The version stays 1.4.0 although `net8.0` is gone.** The specification asks for the next minor version. The
  notes say that this goes back on the 1.3.0 notes, and what an application on .NET 8 or 9 can do.
- **Mobile's notes call 1.4.0 its second release:** 1.3.0 is on nuget.org.
- **The code samples were compiled, not only read,** against the packed 1.4.0 and not the project.

## Deviations & follow-ups

- `packaging/pack.ps1` and `packaging/pack.bat` were not run: there is no PowerShell or cmd on this machine.
- The `enigma-avalonia-desktop` house skill still describes 1.2.0. It lives outside this repository.

## Build/test evidence

- `dotnet build Enigma.Avalonia.slnx -c Release` after a clean: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Avalonia.slnx -c Release`: 556 passed, 0 failed, 0 skipped.
- Pack-verify: `artifacts/` held the two `.nupkg` and nothing else. Each has its own non-empty README without a
  relative link, `LICENSE.md`, its icon, one `net10.0` group, its assembly and its XML documentation, and names
  the commit it was packed from. Desktop depends on `Avalonia` and `Avalonia.Themes.Fluent` 12.1.4 and
  `CommunityToolkit.Mvvm` 8.4.2; Mobile on the first two only.
- Code samples, each compiled against those packages. Types the text leaves to the reader were stubbed.

| File                                 | Samples | Compiled | Mismatches                    |
|--------------------------------------|---------|----------|-------------------------------|
| `README.md`                          | 5       | 5        | 0                             |
| Mobile `README.md`                   | 2       | 2        | 0                             |
| `RELEASENOTES.md` (1.4.0)            | 1       | 1        | 0                             |
| `data-collectionview.md`             | 5       | 5        | 1 comment, out of date; fixed |
| `dialogs-overlay-infobar.md`         | 5       | 5        | 0                             |
| `docking.md`                         | 5       | 5        | 0                             |
| `editors.md`                         | 13      | 13       | 0                             |
| `file-folder-dialogs.md`             | 6       | 6        | 0                             |
| `mobile.md`                          | 5       | 5        | 0                             |
| `navigation.md`                      | 7       | 7        | 0                             |
| `ribbon.md`                          | 5       | 5        | 0                             |
| `settings-cards.md`                  | 6       | 6        | 0                             |
| `theming.md`                         | 9       | 9        | 0                             |
| **Total**                            | **74**  | **74**   | **1**                         |
