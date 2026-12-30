# FEATURE-73B2 — Release 1.4.0 of both packages

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-73b2-release-1-4-0`
**Run:** feature/2026-12-30-accent-net10-release
**Depends on:** every item above it in this run

## 1. Objective

Make `Enigma.Avalonia.Desktop` and `Enigma.Avalonia.Mobile` 1.4.0 ready to push: versions, notes,
documents and a verified package each. The merge, the tag, the publishing pack and the two pushes are
printed for the maintainer, never run.

## 2. Context

- `Enigma.Avalonia.Mobile` 1.3.0 is already on nuget.org, so 1.4.0 is its **second** version and the
  notes must not call it the first.
- The published 1.3.0 notes said `net8.0` "stays for the 1.x line". 1.4.0 drops it: the notes must say
  so plainly, under *Breaking Changes & Migration* and *Compatibility*.
- This run also changes behaviour a consumer can notice: dialogs take the focus, wait for one another,
  and disable a button whose command cannot execute.

## 3. Steps

1. `<Version>` 1.4.0 and `<PackageReleaseNotes>` in both library projects; descriptions checked against
   the code.
2. `RELEASENOTES.md`: a v1.4.0 section above 1.3.0, with every dependency `old → new` and the packages
   held back.
3. Both READMEs: the what's-new callout, the target framework, the accent palette. `SECURITY.md`: 1.4.x.
4. Snippet gate over every guide and README touched by the run, recorded as a table.
5. Release build and tests.
6. Pack-verify in a scratch clone: two `.nupkg` and nothing else; nuspec, README, licence, icon, single
   `net10.0` group, dependency floors. Then delete it.
7. Print the runbook of `docs/RELEASE.md`.

## 4. Acceptance criteria

- [ ] Both packages carry 1.4.0 and accurate notes.
- [ ] The dropped `net8.0` and every behaviour change are in the release notes.
- [ ] No relative link in a packed README.
- [ ] The scratch pack holds two valid packages and nothing else.
- [ ] Zero warnings and the whole suite green in Release.
- [ ] Nothing is tagged, pushed or published.

## 5. Out of scope

Tagging, pushing, publishing, and the `enigma-avalonia-desktop` house skill, which lives outside this
repository.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Version | 1.4.0 | The draft asks for the next minor version | 2.0.0: SemVer's answer to a dropped framework, but not what was asked; the notes flag it instead |
| Mobile's notes | "Second release", same version | 1.3.0 is published | Presenting it as the first version |
