# FEATURE-65F8 — Release 1.6.0 of both packages

**Completed:** 2027-01-02
**Run:** feature/2027-01-02-release-1-6-0

## Summary

`Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` carry 1.6.0, their release notes, and documents that
match them. Desktop ships the title bar button and the new frame of the shell window on X11; Mobile does not
change, and its notes say so. Both packages were packed into a scratch directory, inspected and deleted. The
merge, the tag, the publishing pack and the two pushes are left to the maintainer (`docs/RELEASE.md`).

## Files touched

- **Created** this file
- **Modified** both library project files, `RELEASENOTES.md`, `README.md`,
  `src/Enigma.Avalonia.Mobile/README.md`, `SECURITY.md`, `docs/roadmap.md`, `docs/plan/FEATURE-65F8.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The "narrower resize band" of `FEATURE-BADB` | Not announced; the notes say that the edges are grabbed as before | 1.5.0 kept 8 px for the shadow and was resized from all of it, so its band was the same 9 px. Only the reach of the corners is new |
| The shadow that was cut off | Under *Fixes*, its wider room under *Changed Looks & Migration* | The first is a defect of 1.5.0; the second has a cost a user can see |
| Windows and macOS | Said again in the notes | It was still not run there |
| A replaced template of `ShellWindow` | One migration entry, for `PART_Frame` | Without that part the content keeps square corners inside a rounded border |
| Desktop's description and tags | Unchanged | They name the shell window already |
| Copyright year | 2026, unchanged | It is the year of first publication, and `LICENSE.md` has the same |

## Deviations & follow-ups

- The shell window has still not been run on Windows or macOS.
- On X11 a tiled shell window has a gap of 40 px around it, where 1.5.0 had 8. The notes say so. Removing it
  takes Xlib calls of the library's own, or an Avalonia that tells the window manager where the shadow is.
- **The SDK's package validation skips itself without a word** when it ran before on the same build: it is
  keyed on a marker file in `obj/`, whatever the baseline or the mode asked for. The first strict runs here
  compared nothing. Give `_ApiCompatValidatePackageSemaphoreFile` a new path for each run, and check that an
  older baseline does report differences.
- `packaging/pack.sh` was not run: it starts with `git clean -dxf`. It has not changed since 1.4.0, and the
  check used the `dotnet pack` command it contains.
- The nuspec of the checked packages names the planning commit, as expected before the merge. The published
  ones must be packed from `main`, as `docs/RELEASE.md` §2 says.
- The `enigma-avalonia-desktop` house skill lives outside this repository and was not looked at.

## Documentation sweep

The callouts, the feature list, `SECURITY.md` and the notes are this dev's own subject. `CLAUDE.md`,
`docs/RELEASE.md` and the guides name no version that this release makes wrong.

## Build/test evidence

- **Baseline of the run** (branch `feature/2027-01-02-release-1-6-0` at `ddeedad`, before this dev's first
  change): `dotnet build Enigma.Avalonia.slnx -c Release --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx -c Release` 808 passed, 0 failed, 0 skipped.
- After this dev, the same two commands: 0 warnings, 0 errors; 808 passed, 0 failed, 0 skipped. No test added:
  no code changes.
- Packages: no vulnerable and no deprecated one. Outdated, and held for the reasons in
  `Directory.Packages.props`: the Avalonia set, `Microsoft.Extensions.Hosting`, `xunit.v3`.
- Pack-verify: the two `.nupkg` and nothing else. Each has its own README, identical to the one in the
  repository and without a relative link, `LICENSE.md`, its icon, one `net10.0` group, its assembly and its XML
  documentation. Desktop depends on `Avalonia` and `Avalonia.Themes.Fluent` 12.1.4 and `CommunityToolkit.Mvvm`
  8.4.2; Mobile on the first two only.
- API against the published 1.5.0: no breaking change in either package. In strict mode, which lists additions
  too, Desktop has one new type, `ShellTitleBarButton`, and Mobile nothing but its version. Against 1.4.0, as a
  control, the same command lists the types 1.5.0 added.
- Mobile: no file under its project, nor any file it links from Desktop, differs between the `1.5.0` tag and
  the start of this run.
- Code samples, extracted by a script and compiled against the packed 1.6.0, warnings as errors, with a package
  folder of their own. What the text leaves to the reader was stubbed. A sample broken on purpose failed the
  build. `shell.md` is the only guide changed since the tag.

| File                                   | Samples | Compiled | Mismatches | Uncertain |
|----------------------------------------|---------|----------|------------|-----------|
| `README.md`                            | 6       | 6        | 0          | 0         |
| `src/Enigma.Avalonia.Mobile/README.md` | 2       | 2        | 0          | 0         |
| `RELEASENOTES.md` (1.6.0)              | 1       | 1        | 0          | 0         |
| `shell.md`                             | 10      | 10       | 0          | 0         |
| **Total**                              | **19**  | **19**   | **0**      | **0**     |

- Fix cycles used: 0 of 3.
