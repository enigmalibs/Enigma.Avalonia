# FEATURE-688D-PHASE05 — Shell guide and READMEs

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

The shell has its guide, `docs/guides/shell.md`, in the shape of the others: regions and properties,
key types, seven usage sections, a table of what was verified on which platform, notes. The guides
index, the packed README (introduction, features, quick start steps 3 and 4), `CLAUDE.md` and the
navigation, dialogs and theming guides now say that a shell window exists and what it changes for
them. This dev changes documentation only.

## Files touched

- **Created** `docs/guides/shell.md`, and this file
- **Modified** `docs/guides/README.md`, `docs/guides/navigation.md`,
  `docs/guides/dialogs-overlay-infobar.md`, `docs/guides/theming.md`, `README.md`, `CLAUDE.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-688D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The README's quick start | Steps 3 and 4 use the shell; a closing paragraph keeps the plain-window path, pointing at the dialogs guide | The shell removes the step a newcomer gets wrong (placing three hosts last in a root `Panel`), and the quick start is still five steps |
| The dialogs guide's host section | Kept as it is, with the shell's shortcut stated before and after it | A plain window is still supported, and that section is its only documentation |
| Samples in the guide | Whole files, not fragments | They are what was compiled; a reader can paste them |
| Where the platform statement goes | Its own section with a table, before the notes | The plan makes it an acceptance criterion; in a note it would be missed |
| The title-bar button style | Shown in full in the guide | PHASE04 found that a Fluent button in the title bar turns into a grey box while a dialog is open |
| Obsolete `TextBox.Watermark` | The guide uses `PlaceholderText` | Avalonia 12.1.4 reports `Watermark` as obsolete (`AVLN5001`), found by compiling the sample |
| `RELEASENOTES.md`, the *What's new* callout, the version | Untouched | The plan leaves them to the next release item |

## Deviations & follow-ups

- The `enigma-avalonia-desktop` house skill (outside this repository, FEATURE-16A9) documents 1.2.0
  and knows nothing of the shell. It belongs to the release that ships the shell.
- The next release item has to add the shell, the display modes and the rail fix of PHASE04 to
  `RELEASENOTES.md` and to the README's *What's new* callout.
- No other guide uses the obsolete `TextBox.Watermark` (searched).

## Documentation sweep

This dev is the sweep for FEATURE-688D. Beyond the files the plan names, `docs/guides/theming.md`
said that the theme never paints a window; a `ShellWindow` is now named as the exception.
`src/Enigma.Avalonia.Mobile/README.md` and `docs/guides/mobile.md` do not mention desktop windows and
are unchanged.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped. No source changed.
- Fix cycles used: 0 of 3.
- **Every snippet of `docs/guides/shell.md` compiles**: its ten code blocks were extracted by a script,
  unchanged, into a scratch project outside the repository that references the library, with
  `ImplicitUsings` off and warnings as errors: 0 warnings, 0 errors. The project adds only what the
  snippets name without declaring (two pages, two ViewModels, three code-behinds, `App.axaml`).
- The same project then ran them on the headless platform, the guide's `App` under a classic desktop
  lifetime: menu, rail in the chosen display mode, status bar, panel, the service's page as content,
  a rail selection changing the page, `ShellLayouts.Compact`, the `User`-role badge receiving its
  press, the two-way panel binding written back by the panel's close button. Frames checked by eye,
  Dark and Light.
- **The README's quick start compiles and runs** the same way: steps 1, 3 and 5 as files, steps 2 and
  4 wrapped unchanged in a method; the dialog of step 5 opens in the shell's host.
- The sentences added to the navigation, dialogs and theming guides contain no code block; the
  members they name (`BorderThickness`, `DialogHost`, `DialogMaxWidth`…) were checked against the source.
- **Not exercised:** nothing was run on Windows or macOS, which the guide states.
