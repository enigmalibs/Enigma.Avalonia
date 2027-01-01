# FEATURE-65F8 — Release 1.6.0 of both packages

**Status:** TODO
**Type:** FEATURE
**Run:** feature/2027-01-02-release-1-6-0

## 1. Objective

Make `Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` 1.6.0 ready to push: versions, notes, documents
and a verified package each. The merge, the tag, the publishing pack and the two pushes are printed for the
maintainer, never run.

## 2. Context & constraints

- 1.5.0 of both packages is on nuget.org and tagged `1.5.0` (bare tags). The draft asks for `x.y+1.z`: 1.6.0.
- Since that tag only the shell window of Desktop has changed: its title bar, shadow and corners
  (`FEATURE-1ED3`, then `FEATURE-7918`), the new `ShellTitleBarButton` (`FEATURE-7918`) and where the window
  is resized from (`FEATURE-BADB`). Their completion records list what the release notes have to say.
- **The notes compare with 1.5.0, not with the steps in between.** The three items changed the same values
  one after the other, so their records describe states no consumer had. Read from the `1.5.0` tag:

  | | 1.5.0 | 1.6.0 |
  |---|---|---|
  | Title bar height | 40 | 44 |
  | Corner radius, X11 | square | 8 |
  | Room of the shadow, X11 | 8 px, the shadow cut off in it | 40 px, the shadow ends in it |
  | Resized from, X11 | the border and the 8 px next to it | the same; corners reach 16 px along the edges |

  The "narrower band" of `FEATURE-BADB` is narrower than the 40 px room only: it is no change since 1.5.0.
- **The wider room has a price on X11**, which the notes have to state: it is an invisible part of the
  window. A click there does not reach a window behind, and the window manager places, snaps and tiles the
  window by its outer edge.
- **Mobile has not changed.** No file it compiles, linked ones included, differs from the tag. It is released
  only because the two packages are versioned in lockstep (`CLAUDE.md`, *Solution rules*), and its notes have
  to say so.
- The shell's window chrome has been run on the headless platform and on X11 only, never on Windows or macOS.
  The notes say so again.
- `docs/RELEASE.md` is the runbook of this repository and needs no change for a minor version.

## 3. Steps

1. `<Version>` 1.6.0 and `<PackageReleaseNotes>` in both library projects.
2. `RELEASENOTES.md`: a v1.6.0 section above 1.5.0 — the new button, the frame on X11, the shadow fix, what
   looks different and what to change, dependencies and what is held back, compatibility.
3. The what's-new callout of both READMEs; the shell entry of the root README's feature list names the
   button. `SECURITY.md`: 1.6.x.
4. Dependency check: outdated, vulnerable and deprecated packages.
5. Snippet gate over every guide and README changed since the 1.5.0 tag, recorded as a table.
6. Release build and tests.
7. Pack-verify both libraries into a scratch directory: two `.nupkg` and nothing else; nuspec, README,
   licence, icon, single `net10.0` group, dependency floors; the public API compared with the published
   1.5.0. Then delete it.
8. Print the runbook of `docs/RELEASE.md`.

## 4. Acceptance criteria

- [ ] Both packages carry 1.6.0 and accurate notes; Mobile's say that nothing changes in it.
- [ ] Every change a consumer can notice since 1.5.0 is in the release notes, measured against 1.5.0.
- [ ] No relative link in a packed README.
- [ ] No public member of 1.5.0 is missing from 1.6.0, checked by a tool.
- [ ] The scratch pack holds two valid packages and nothing else.
- [ ] Zero warnings and the whole suite green in Release.
- [ ] Nothing is tagged, pushed or published.

## 5. Out of scope

- Merging, tagging, pushing and publishing.
- Any change to the libraries' code or themes.
- Running the shell on Windows or macOS.
- The `enigma-avalonia-desktop` house skill, which lives outside this repository.

## 6. Beyond the draft

| Dimension | How it was resolved |
|---|---|
| Security, authentication | Packages checked for known vulnerabilities (step 4); `SECURITY.md` names 1.6.x |
| Input validation & abuse | Not applicable: no code changes |
| Performance & scalability | Not applicable: no code changes |
| Concurrency | Not applicable: no code changes |
| Error handling & resilience | Not applicable: no code changes |
| UX edge cases | Not applicable: no code changes |
| Accessibility & i18n | The notes say that the new button is no tab stop by default; `FEATURE-66EB` stays deferred |
| Observability | Not applicable: no code changes |
| Data migration & compatibility | Notes: migration of a title bar laid out against 1.5; the API is compared with 1.5.0 |
| Deployment & operations | The runbook is printed; the package is verified first |
| Licensing & dependencies | No dependency added or moved, so the audit of 1.4.0 stands |
| Testing | The whole suite in Release; no new test, since no behaviour changes |
| Documentation | Notes, callouts, feature list, `SECURITY.md`, snippet gate |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Version | 1.6.0 | The draft asks for the next minor version; a control is new and no public member is removed | 1.5.1: a new public type is not a patch |
| Where to cut the run from | The current `HEAD`, the branch of `FEATURE-BADB` | It holds the 12 commits this release is about; `develop` has none of them yet | `develop`: there would be nothing to release |
| Mobile, which has not changed | Released at 1.6.0, its notes saying that nothing changes in it | The lockstep rule releases both under one tag | Leaving Mobile at 1.5.0, which breaks the rule and the check in `pack.sh` |
| Work-item shape | One phase | The house shape of a routine release | Four phases, which is for a first release |
| The 40 px room on X11 | Stated in the notes, with the way to replace the decorations | A user of a tiling desktop sees it at once | Leaving it to the guide alone |
| Avalonia 12.1.4 | Held, although 12.2.2 is out | The policy written in `Directory.Packages.props`: it is the consumer's minimum, and no library needs a newer API | 12.2.2, which forces every consumer to move |
| `Microsoft.Extensions.Hosting` 10.x, `xunit.v3` 3.x | Held | The reasons written in `Directory.Packages.props` still hold | 11.x is not LTS; 4.x is refused by `Avalonia.Headless.XUnit` |
| Target framework | `net10.0`, unchanged | Already the house set | — |
| Where to pack for the check | A scratch directory, with `dotnet pack` | `packaging/pack.sh` starts with `git clean -dxf`, which a run may not do; the script has not changed since 1.4.0 | Running the script here |
