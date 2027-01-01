# FEATURE-24EC — Release 1.5.0 of both packages

**Status:** TODO
**Type:** FEATURE
**Run:** feature/2027-01-01-release-1-5-0

## 1. Objective

Make `Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` 1.5.0 ready to push: versions, notes, documents
and a verified package each. The merge, the tag, the publishing pack and the two pushes are printed for the
maintainer, never run.

## 2. Context & constraints

- 1.4.0 of both packages is on nuget.org and tagged `1.4.0` (bare tags). The draft asks for `x.y+1.z`: 1.5.0.
- Since that tag, Desktop has gained the navigation display modes (`FEATURE-7D44`), the shell window
  (`FEATURE-688D`) and the chosen looks of the rail and the editors (`FEATURE-0F3A`). Their completion
  records list what the release notes have to say.
- **Mobile has not changed.** No file it compiles, linked ones included, differs from the tag. It is released
  only because the two packages are versioned in lockstep (`CLAUDE.md`, *Solution rules*), and its notes have
  to say so.
- The shell's window chrome has been run on the headless platform and on X11 only, never on Windows or macOS
  (`docs/guides/shell.md`). The notes say so.
- `docs/RELEASE.md` is the runbook of this repository and needs no change for a minor version.

## 3. Steps

1. `<Version>` 1.5.0 and `<PackageReleaseNotes>` in both library projects; Desktop's description and tags
   name the shell window.
2. `RELEASENOTES.md`: a v1.5.0 section above 1.4.0 — new features, the rail fix, what looks different and how
   to migrate a restyled rail or editor, dependencies and what is held back, compatibility.
3. The what's-new callout of both READMEs. `SECURITY.md`: 1.5.x.
4. Dependency check: outdated, vulnerable and deprecated packages.
5. Snippet gate over every guide and README changed since the 1.4.0 tag, recorded as a table.
6. Release build and tests.
7. Pack-verify both libraries into a scratch directory: two `.nupkg` and nothing else; nuspec, README,
   licence, icon, single `net10.0` group, dependency floors; the public API compared with the published
   1.4.0. Then delete it.
8. Print the runbook of `docs/RELEASE.md`.

## 4. Acceptance criteria

- [ ] Both packages carry 1.5.0 and accurate notes; Mobile's say that nothing changes in it.
- [ ] Every change a consumer can notice since 1.4.0 is in the release notes.
- [ ] No relative link in a packed README.
- [ ] No public member of 1.4.0 is missing from 1.5.0, checked by a tool.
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
| Security, authentication | Packages checked for known vulnerabilities (step 4); `SECURITY.md` names 1.5.x |
| Input validation & abuse | Not applicable: no code changes |
| Performance & scalability | Not applicable: no code changes |
| Concurrency | Not applicable: no code changes |
| Error handling & resilience | Not applicable: no code changes |
| UX edge cases | Not applicable: no code changes |
| Accessibility & i18n | Not applicable here; `FEATURE-66EB` stays deferred |
| Observability | Not applicable: no code changes |
| Data migration & compatibility | Notes: migration of restyled rails and editors; the API is compared with 1.4.0 |
| Deployment & operations | The runbook is printed; the package is verified first |
| Licensing & dependencies | No dependency added or moved, so the audit of 1.4.0 stands |
| Testing | The whole suite in Release; no new test, since no behaviour changes |
| Documentation | Notes, callouts, `SECURITY.md`, snippet gate |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Version | 1.5.0 | The draft asks for the next minor version, and no public member is removed | 2.0.0: the changed looks are a matter of appearance, and the notes flag them |
| Mobile, which has not changed | Released at 1.5.0, its notes saying that nothing changes in it | The draft asks for both, and the lockstep rule releases both under one tag | Leaving Mobile at 1.4.0, which breaks the rule and the check in `pack.sh` |
| Work-item shape | One phase | The house shape of a routine release | Four phases, which is for a first release |
| Avalonia 12.1.4 | Held, although 12.2.2 is out | The policy written in `Directory.Packages.props`: it is the consumer's minimum, and no library needs a newer API | 12.2.2, which forces every consumer to move |
| `Microsoft.Extensions.Hosting` 10.x, `xunit.v3` 3.x | Held | The reasons written in `Directory.Packages.props` still hold | 11.x is not LTS; 4.x is refused by `Avalonia.Headless.XUnit` |
| Target framework | `net10.0`, unchanged | Already the house set | — |
| The shell on Windows and macOS | Stated as not run, in the notes | A consumer on those systems has to know before updating | Leaving it to the guide alone |
| Where to pack for the check | A scratch directory, with `dotnet pack` | `packaging/pack.sh` starts with `git clean -dxf`, which a run may not do; the script has not changed since it was verified for 1.4.0 | Running the script here |
