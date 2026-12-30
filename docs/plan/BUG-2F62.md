# BUG-2F62 — Buttons react to the right mouse button

**Status:** IN PROGRESS
**Type:** BUG
**Branches:** `bugfix/bug-2f62-phase01-settings-cards`, `bugfix/bug-2f62-phase02-ribbon-buttons`
**Run:** feature/2026-12-30-accent-net10-release

## 1. Objective

Clickable controls act on the **left** button (or touch, or pen) only. The right button is left to the
application, for a context menu.

## 2. Context

`SettingsCard.OnPointerPressed`, `SettingsCardExpander.OnHeaderPointerPressed` and the three ribbon
buttons' `OnPointerPressed` never look at which button was pressed, so a right or middle click runs
the command, expands the card or toggles the button, and marks the event handled.

## 3. PHASE01 — Settings cards

**Status:** DONE

1. Both cards return early, unhandled and without `:pressed`, unless the left button is pressed.
2. Tests with real headless mouse input: left acts, right and middle do nothing, a `ContextFlyout` set
   by the application opens on right click.
3. `docs/guides/settings-cards.md`: the left-button rule and a context-menu sample.

**Acceptance**
- [x] Right and middle clicks neither execute, expand, nor show the pressed state.
- [x] A `ContextFlyout` on either card opens on right click.

## 4. PHASE02 — Ribbon buttons

**Status:** TODO

1. The same rule in `RibbonButton`, `RibbonToggleButton` and `RibbonDropDownButton`, with tests.
2. `docs/guides/ribbon.md` where it describes the press.

**Acceptance**
- [ ] Right and middle clicks do nothing on the three ribbon buttons; left behaves as before.

## 5. Out of scope

Keyboard activation (`FEATURE-66EB`); acting on release instead of press.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Built-in context menus | None | What belongs in the menu (reset, copy, pin…) depends on the application; an empty or generic one would have to be removed by every consumer | A default *Copy* / *Reset* menu |
| Ribbon buttons | Fixed too | Same cause, same surprise | Leaving a known bug of the same kind |
