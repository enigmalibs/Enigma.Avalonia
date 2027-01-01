# FEATURE-AA4E-PHASE02 — Dialog, overlay, info bar

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

Three more tabs in the showcase's temporary *Look lab*: the content dialog, the overlay and the info
bar, each as it is today and in three named suggestions. Nothing in the library changes.

| Family | Crisp | Soft | Accent |
|---|---|---|---|
| Content dialog | `Frame` — 2 px frame, 6 px corners, title and buttons each on a band cut off by a rule | `Halo` — no border, 18 px corners, wide soft shadow, icon in a disc beside the title, buttons of equal width | `Marquee` — today's shape under an accent bar, icon in the accent colour on a tinted chip |
| Overlay | `Veil` — flat scrim in the palette's overlay tone, card in a 2 px frame | `Mist` — the page fades into the window's own colour, card with 18 px corners and a soft shadow | `Spotlight` — a scrim that leaves the middle clear, card in an accent hairline with an accent glow |
| Info bar | `Banner` — 2 px frame in the severity's border tone, icon on a tinted band | `Toast` — as wide as its text and centred, 16 px corners, icon in a tinted disc | `Stripe` — today's shape, a stripe and the icon in the severity's colour |

## Files touched

- **Created** in `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/`: `LookStage.cs`,
  `LookStage.axaml`, `KeepOpen.cs`, `ContentDialogLookView.axaml(.cs)`, `OverlayLookView.axaml(.cs)`,
  `InfoBarLookView.axaml(.cs)`, and in `Looks/`: `ContentDialogFrame.axaml`,
  `ContentDialogHalo.axaml`, `ContentDialogMarquee.axaml`, `OverlayVeil.axaml`, `OverlayMist.axaml`,
  `OverlaySpotlight.axaml`, `InfoBarBanner.axaml`, `InfoBarToast.axaml`, `InfoBarStripe.axaml`; and
  this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/LookLabPageView.axaml` (three tabs,
  the stage's dictionary), `docs/roadmap.md`, `docs/plan/FEATURE-AA4E.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What a preview hosts | A control of its own, open, on a stage of its own (`LookStage`: a mock page, clipped) | A scrim can only be judged over something, and the application's three hosts stay untouched |
| Focus | `FocusMainButton="False"` on the previewed dialogs | An open dialog takes the focus when it enters the window; four of them would fight over it |
| A preview that closes | `KeepOpen`, an attached property, opens it again at once | The controls stay live — buttons hover, press, take the keyboard — and no frame is left empty |
| The scrim of the dialogs | Each dialog look uses the scrim of the overlay of its direction | A direction chosen as a whole is coherent; the two can still be mixed |
| The card of an overlay | The three suggestions draw it themselves, from `Background` and `Padding` | The application then supplies only the content. Today the content brings its own card, as under *Current* |
| The fill of an info bar | The raised surface in all three; the severity on one element | That is the suggestion: today the whole bar is tinted |
| Icon colour on a tint | The text colour, as today; the severity's own colour only on the neutral surface (`Stripe`) | The accent on the info tint is 1.6 : 1 in Dark |
| The vignette | A radial gradient from clear to `EnigmaOverlayColor`, over half of `EnigmaOverlayBrush` | Follows both variants with the palette's own colour; no new key |
| The glow of `Spotlight` | A blurred layer of `EnigmaAccentBrush` behind the card | A shadow's colour is a literal, and the accent can be changed at run time |
| The info bar's close button | A small template of its own, its states set on the button | A style of a control theme may cross one template only (below) |
| The 24 px an info bar stands off its host by | Kept in every template; the previews take it back with a negative margin | The themes stay what the library would ship |

## Deviations & follow-ups

- **Found on the first frames, fixed before the suite ran:** the info bar themes styled the close
  button's presenter through two `/template/` steps. That compiles, and throws when the theme is
  first read — *ControlTemplate styles cannot contain multiple template selectors* — so the whole
  page failed to load. The showcase reports it (`NavigationFailed`); the build and the test suite do
  not see it.
- If an overlay look is chosen, `ProgressOverlayCard` and the overlay guide follow: the card moves
  into the overlay. Content that keeps its own card sets `Background="Transparent"` and `Padding="0"`.
- If the dialog and the overlay are chosen from different directions, one scrim has to be picked.
- `Halo` and `Mist` fade the scrim layer with `Opacity`, so an `OverlayBrush` set by the application
  is faded too. The final theme should decide whether that is wanted.
- In Light the pressed close button is as dark as the hovered one: the palette has one tone there.
- In Dark the shadows of `Halo`, `Mist` and `Toast` are faint, as any shadow on a dark page.

## Documentation sweep

Nothing documents the showcase's pages; nothing was made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped.
- Fix cycles used: 0 of 3.
- Rendered off-screen at 1280 × 1240, Dark and Light, the three tabs: every card is inside its
  stage (measured: the dialog cards are 374–400 px wide in a 519 px stage), and every shadow stops
  at its frame.
- Read from the running page, for each tab: with the focus on a tab header, selecting the tab leaves
  it there; the window's `DialogHost`, `OverlayHost` and `InfoBarHost` are closed and the window is
  not `:modal`, before and after the clicks below.
- With real pointer events on the headless platform: in each of the four dialogs, the three buttons
  and a press on the scrim report `Primary`, `Secondary`, `Close`, `None`, and the dialog is open
  again; every dialog has `PART_Overlay`, `PART_Card` and the three button parts. In each of the
  sixteen info bars the close button closes the bar, and it is open again.
- With the pointer-over and pressed states forced on close buttons: both show, in both variants.
- The settings-card tab and the page at 1280 × 900 rendered again: unchanged.
