# FEATURE-AA4E-PHASE04 — Editors

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

An *Editors* tab in the showcase's temporary *Look lab*, the last of its six: the same six live
editors in today's look, then in **Ink**, **Pebble** and **Underline**. Nothing in the library
changes. With this phase the lab covers every family the item planned.

| Name | Direction | What it changes |
|---|---|---|
| `Ink` | Crisp | A 2 px frame in every state and 4 px corners, on the window's own tone; a bolder title; the unit on a band cut off by a rule. The focus changes the frame's colour, nothing else |
| `Pebble` | Soft | No border, 10 px corners, a filled field with more room; the unit as plain text. The focus draws an accent ring with a halo around it |
| `Underline` | Accent | A filled field with no frame, standing on a line; the unit as plain text. The focus grows an accent line from the middle and gives the title the accent |

## Files touched

- **Created** in `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/`: `EditorsLookView.axaml(.cs)`,
  `Looks/EditorInk.axaml`, `Looks/EditorPebble.axaml`, `Looks/EditorUnderline.axaml`; and this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/LookLabPageView.axaml` (the tab),
  `docs/roadmap.md`, `docs/plan/FEATURE-AA4E.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The samples | Six live editors per look: empty with a watermark, an `IntEditor` with a unit, a disabled one, one with a leading icon and an action button, one in error, and the multi-line editor with a unit and an action | Every slot and every state of the templates, in the fewest rows; live, so the focus is one click away |
| How the error is shown | `HasValidationError` and `ValidationErrorMessage` set on the editor | A text editor never computes an error of its own, so the state stays while the user types in it |
| How the focus is marked without moving anything | `Ink`: the frame is 2 px in every state. `Pebble`: the 2 px ring is there in every state, transparent at rest, and the halo is drawn outside the field's bounds. `Underline`: the line lies over the field | Today's theme swaps a 1 px border and a 1 px margin for a 2 px border; it balances, but only as long as both numbers are kept in step |
| Themes per look | Two: one for the single-line editors, one for `MultiLineTextEditor` | As in the library, where the two differ in layout only |
| Hover in `Ink` | The frame takes the tertiary tone | A frame look answers in its frame; the field's tone stays the window's |
| The unit in `Ink` | A band of its own behind a 2 px rule, in the foreground tone | The crisp direction draws bands and rules; the two others keep the unit as quiet text |

## Deviations & follow-ups

- The focus frames of the lab were made by forcing the `:focus` state on several editors at once; a
  real focus is one control. The measurements below use a real focus.
- `:focus-within` — the focus on the action button — is styled like `:focus` in every suggestion, as
  in the library, and was not rendered.
- The standard `TextBox`, `ComboBox` and the other Fluent controls the theme restyles are not in the
  lab: a chosen editor look will want them to follow, and that belongs to the final implementation.
- The lab is complete. The next item is the final implementation, ordered by name; it deletes
  `LookLab/`, its rail entry and its two registrations, and carries the follow-ups of the four
  phases' records (a `:selected` state on `NavigationItem`, `ProgressOverlayCard`, the guides).

## Documentation sweep

Nothing documents the showcase's pages; nothing was made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped.
- Fix cycles used: 0 of 3.
- Rendered off-screen at 1280 × 1560, Dark and Light: at rest, with the focus state forced, and with
  the pointer-over state forced. In every suggestion the focus, the error (alone and with the focus)
  and the disabled editor are distinct from the plain editor, in both variants.
- Read from the running page: the six editors of each suggestion have lab themes, today's have none;
  no part of the library's templates is missing (`PART_Title`, `PART_Border`, `PART_LeadingContent`,
  `PART_Watermark`, `PART_TextPresenter`, `PART_UnitLabel`, `PART_ActionContent`,
  `PART_ErrorMessage`); the error message is visible; the disabled editor is at half opacity; no
  editor takes the focus when the tab opens.
- **The text does not move:** each of the five enabled editors of every look was given the real
  focus in turn, and the bounds of its text, of its watermark and of the editor itself, measured in
  the window before and after, are identical — twenty editors, Dark and Light.
- Typed into the `IntEditor` of each look: `12x` raises the editor's own error (`Invalid value
  '12x'`), `1440` clears it and gives the value 1440.
