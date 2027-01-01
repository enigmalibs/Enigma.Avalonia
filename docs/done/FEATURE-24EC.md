# FEATURE-24EC — Release 1.5.0 of both packages

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-release-1-5-0

## Summary

`Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` carry 1.5.0, their release notes, and documents that
match them. Desktop ships the shell window, the navigation display modes and the new looks of the rail and the
editors; Mobile does not change, and its notes say so. Both packages were packed into a scratch directory,
inspected and deleted. The merge, the tag, the publishing pack and the two pushes are left to the maintainer
(`docs/RELEASE.md`).

## Files touched

- **Created** this file
- **Modified** both library project files, `RELEASENOTES.md`, `README.md`,
  `src/Enigma.Avalonia.Mobile/README.md`, `SECURITY.md`, `docs/roadmap.md`, `docs/plan/FEATURE-24EC.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Heading for the new looks | *Changed Looks & Migration*, not *Breaking Changes & Migration* | No API and no behaviour breaks; only styles that restyle the rail or the editors have something to change |
| Desktop's description and tags | They name the shell window; "navigation shell" became "navigation rail" | The shell is now a control of its own |
| Scope of the snippet gate | The documents changed since the 1.4.0 tag | The others were compiled for 1.4.0, and the API comparison shows that nothing they use is gone |
| Comparing the API | The SDK's package validation against the published 1.4.0, switched on from the command line | It needs no change in the project files |
| Copyright year | 2026, unchanged | It is the year of first publication, and `LICENSE.md` has the same |

## Deviations & follow-ups

- The shell window has still not been run on Windows or macOS. The release notes and the package's own notes
  say so.
- `packaging/pack.sh` was not run: it starts with `git clean -dxf`. It has not changed since it was verified
  for 1.4.0, and the check used the `dotnet pack` command it contains.
- The nuspec of the checked packages names the planning commit, as expected before the merge. The published
  ones must be packed from `main`, as `docs/RELEASE.md` §2 says.
- The `enigma-avalonia-desktop` house skill still describes 1.2.0. It lives outside this repository.

## Documentation sweep

The callouts, `SECURITY.md` and the notes are this dev's own subject. `CLAUDE.md`, `docs/RELEASE.md` and the
guides name no version that this release makes wrong.

## Build/test evidence

- **Baseline of the run** (branch `feature/2027-01-01-release-1-5-0` at `7f5f62d`, before this dev's first
  change): `dotnet build Enigma.Avalonia.slnx -c Release --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx -c Release` 714 passed, 0 failed, 0 skipped.
- After this dev, the same two commands: 0 warnings, 0 errors; 714 passed, 0 failed, 0 skipped. No test added:
  no code changes.
- Packages: no vulnerable and no deprecated one. Outdated, and held for the reasons in
  `Directory.Packages.props`: the Avalonia set, `Microsoft.Extensions.Hosting`, `xunit.v3`.
- Pack-verify: the two `.nupkg` and nothing else. Each has its own README, identical to the one in the
  repository and without a relative link, `LICENSE.md`, its icon, one `net10.0` group, its assembly and its XML
  documentation. Desktop depends on `Avalonia` and `Avalonia.Themes.Fluent` 12.1.4 and `CommunityToolkit.Mvvm`
  8.4.2; Mobile on the first two only.
- API against the published 1.4.0: no breaking change in either package. In strict mode, which lists additions
  too, Desktop has nine new types and `NavigationView.DisplayMode`, and Mobile has nothing but its version.
- Mobile: no file under its project, nor any file it links from Desktop, differs between the `1.4.0` tag and
  the start of this run.
- Code samples, extracted by a script and compiled against the packed 1.5.0, warnings as errors. What the text
  leaves to the reader was stubbed. A sample broken on purpose failed the build.

| File                         | Samples | Compiled | Mismatches | Uncertain |
|------------------------------|---------|----------|------------|-----------|
| `README.md`                  | 6       | 6        | 0          | 0         |
| `RELEASENOTES.md` (1.5.0)    | 1       | 1        | 0          | 0         |
| `shell.md`                   | 10      | 10       | 0          | 0         |
| `navigation.md`              | 11      | 11       | 0          | 0         |
| `editors.md`                 | 13      | 13       | 0          | 0         |
| `theming.md`                 | 9       | 9        | 0          | 0         |
| `dialogs-overlay-infobar.md` | 5       | 5        | 0          | 0         |
| **Total**                    | **55**  | **55**   | **0**      | **0**     |

- Fix cycles used: 0 of 3.
