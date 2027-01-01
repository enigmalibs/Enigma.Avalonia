# FEATURE-AA4E-PHASE01 — Lab page, settings cards

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

The showcase has a temporary *Look lab* page, one tab per control family, where each restyling
suggestion is drawn in a named frame next to today's look. This dev builds the page and the first
tab: `SettingsCard` and `SettingsCardExpander` as they are now, then as **Slate** (crisp), **Cloud**
(soft) and **Beacon** (accent). Nothing in the library changes.

| Name | Direction | What it changes |
|---|---|---|
| `Slate` | Crisp | 2 px border, 6 px corners, the icon on a band of its own cut off by a rule; a 2 px rule above the expander's content |
| `Cloud` | Soft | No border, 14 px corners, a shadow that grows under the pointer, the icon in a disc let into the card, more padding; the expander's content in an inset panel |
| `Beacon` | Accent | Today's shape; the icon in the accent colour on a tinted chip; an accent stripe and border on the card under the pointer and on the open expander |

## Files touched

- **Created** in `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/`: `LookLabPageView.axaml(.cs)`,
  `LookLabPageViewModel.cs`, `LookPreview.cs`, `LookPreview.axaml`, `SettingsCardsLookView.axaml(.cs)`,
  `Looks/SettingsCardSlate.axaml`, `Looks/SettingsCardCloud.axaml`, `Looks/SettingsCardBeacon.axaml`;
  and this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/MainWindowViewModel.cs` (rail
  entry), `samples/Enigma.Avalonia.Desktop.Showcase/ServiceCollectionExtensions.cs` (two
  registrations), `docs/roadmap.md`, `docs/plan/FEATURE-AA4E.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How a frame gets its look | The frame (`LookPreview`) carries a class; a style of the tab sets `Theme` on the controls inside it | The five samples are written once, as a `DataTemplate`, and drawn four times: every look shows exactly the same content |
| The frame | A small control, `LookPreview` (name, direction, one-line summary), with no background | The samples are judged against the window's own background; a tab reads as a list of named looks |
| Sample state | One `IsSampleOn` and one command for every frame | The looks are compared in the same state; the text above the grid shows that clicks arrive |
| Layout | Two columns: today's look and `Slate`, then `Cloud` and `Beacon` | Cards need their width; four columns leave 280 px each at the default size |
| Shadows | Literal black with alpha, as the library's dialog, overlay and info bar already do | A shadow is not a palette colour, and it has to be darker than any surface in both variants |
| Tints | The accent brush on a layer with `Opacity`, under the icon | No new palette key |
| Transitions | `Cloud` eases background and shadow, `Beacon` eases its stripe; `Slate` has none | Part of each direction's character |
| One dictionary per look | `Looks/SettingsCard<Name>.axaml`, two themes each | The first version, one file for the family, was 629 lines; and a chosen look is now one file to move |
| Where the lab is wired | One rail entry and two registrations, each marked *Temporary (FEATURE-AA4E)* | Everything else is in the `LookLab` folder |

## Deviations & follow-ups

- **One dictionary per look, not per family** (plan §3, amended): see the table.
- At the default window size (1280 × 900) the first row — today's look and `Slate` — is in view and
  the second is one scroll away; all four are in view from about 1500 px of height.
- In the Dark variant `Cloud`'s shadow is nearly invisible, as any shadow on a dark background: there
  the look rests on its corners, its padding and the inset disc.
- The showcase has no test project; the lab is checked on frames, as the plan says.

## Documentation sweep

Nothing documents the showcase's pages; nothing was made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped.
- Fix cycles used: 0 of 3.
- Rendered off-screen at 1280 × 1500, Dark and Light: the four frames at rest; with the pointer-over
  state forced on the clickable card, the card hosting a control and both expanders; with the pressed
  state forced. In each look: hover and pressed change the clickable card and not the one hosting a
  control, the open expander highlights its header only, the disabled card is dimmed.
- Read from the running page: every card and expander inside `Slate`, `Cloud` and `Beacon` has a lab
  theme, those under *Current* have none, and each expander template has its `PART_Header`.
- With real pointer events on the headless platform, in each of the four frames: a press on the
  closed expander opens it, a press on the open one closes it, a press on the disabled card runs
  nothing.
- Also rendered at the default 1280 × 900, both variants: the rail shows its 13 entries without
  scrolling.
