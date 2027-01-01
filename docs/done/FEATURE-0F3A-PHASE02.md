# FEATURE-0F3A-PHASE02 — Editors look

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-chosen-looks

## Summary

The thirteen editors take the look lab's `Ink`, with a 1 px frame until the editor has the focus. The
field is on the window's own tone with 4 px corners, the title is semi-bold in the foreground tone, and
the unit sits on a band of its own. The frame is 1 px at rest, under the pointer and in error, and 2 px
in the accent — or in the error tone — with the focus. Nothing moves when it grows.

## Files touched

- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorFrameTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Controls/Editors/BaseEditor.axaml`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Editors/MultiLineTextEditor.axaml`,
  `docs/guides/editors.md`, `docs/guides/theming.md`, `docs/roadmap.md`, `docs/plan/FEATURE-0F3A.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Padding | The library's `10,6`, not `Ink`'s `10,5` | `Ink` had a 2 px frame in every state. With a 1 px frame and a 1 px margin, `10,6` draws the field exactly as high as `Ink` did, and the height of a single-line editor does not change for applications |
| Corners of the unit's band | A rounded clip inside the frame | The band's square corners would cover the 1 px frame's rounded ones |
| Minimum height of `MultiLineTextEditor` | The library's 76, not `Ink`'s 80 | The lab gave no reason to change a layout |

## Deviations & follow-ups

- `MultiLineTextEditor` with a unit or action content is 2 px taller than before: `Ink` has a little more
  room under that row.
- **For the next release notes:** the editors' fill under the pointer and with the focus no longer
  changes, only the frame does. An application that restyles `PART_Border`'s thickness for one state sets
  its margin too; the guide now says so, and its sample does it.
- **The framework's `TextBox` and `ComboBox` were left alone** (plan §7). In Dark they sit next to the
  editors without a visible difference; in Light their fill is greyer than the editors' new one. Bringing
  them in line means changing palette values that Mobile ships too.
- The unit of `MultiLineTextEditor` keeps the tertiary tone, as before and as in the lab; it is faint in
  Dark.

## Documentation sweep

`editors.md` (the frame, and the margin in the error sample), `theming.md` (the roles of nine colours).

## Build/test evidence

- Baseline: see `docs/done/FEATURE-0F3A-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 714 passed, 0 failed, 0 skipped.
- Tests added: `EditorFrameTests`, 8 cases, each claim for both templates with a real pointer and a real
  focus — 1 px at rest and under the pointer and 2 px with the focus, the focus on the action button, an
  error with and without the focus, and the position of the editor, title, leading content, text, unit and
  action content before and after the focus.
- Rendered off-screen, Dark and Light: every state of both templates, next to a `TextBox` and a
  `ComboBox`; the corners of the unit's band enlarged, with and without an action button; the keyboard
  focus ring of an action button, whole inside the clip; the showcase's *Editors* page.
- Fix cycles used: 0 of 3.
