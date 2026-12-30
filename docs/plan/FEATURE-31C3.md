# FEATURE-31C3 — ContentDialog focuses its main button

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-31c3-dialog-focus`
**Run:** feature/2026-12-30-accent-net10-release

## 1. Objective

When a `ContentDialog` opens, its main button has the keyboard focus, so `Enter` confirms and `Escape`
cancels without touching the mouse. A property turns it off.

## 2. Context

- Nothing moves the focus today: it stays on the control behind the dialog, so `Enter` presses that
  control again, and `Escape` never reaches the dialog's `OnKeyDown`.
- `DefaultButton` exists and "declares intent only".
- `ContentDialogService` drives one host and resets its properties before each dialog.

## 3. Design

- `bool FocusMainButton`, styled property, default `true`.
- **Main button:** the one `DefaultButton` names when it can take focus; otherwise the first of primary,
  secondary, close that is visible and enabled.
- Runs after the layout pass that shows the dialog, and only when nothing inside the dialog has the
  focus already, so content that focuses its own field keeps it.
- The focus is shown (`NavigationMethod.Tab`), because the user must see what `Enter` will press.
- On close, the control that had the focus before gets it back, if the focus was still in the dialog.
- The service restores `FocusMainButton` before each dialog to the value the host had when it was
  registered, so an application-wide `FocusMainButton="False"` in XAML holds and a per-dialog value does
  not leak into the next one.

## 4. Steps

1. The property, the focus on open, the restore on close.
2. The service's reset.
3. Tests: each `DefaultButton` value, disabled and hidden buttons, opt-out, content that focuses itself,
   `Enter` and `Escape`, focus restored, no leak between two service dialogs, host-level opt-out.
4. `docs/guides/dialogs-overlay-infobar.md`: the property, `DefaultButton`'s real effect, the notes.
5. Showcase: a dialog that opts out.

## 5. Acceptance criteria

- [ ] A dialog opened through the service or `ShowAsync` has its main button focused by default.
- [ ] `FocusMainButton = false` leaves the focus where it was.
- [ ] Focus returns to the previous control when the dialog closes.
- [ ] `Escape` closes a dialog that was just opened.

## 6. Out of scope

Trapping `Tab` inside the dialog and automation peers: `FEATURE-66EB`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Name | `FocusMainButton` | Proposed by the draft | `AutoFocusButton` |
| Which button is main | `DefaultButton`, else the first usable one | Gives the existing property a real meaning, and covers message dialogs that only have a close button | Primary only |
| Restoring the focus | Included | Taking the focus without giving it back would lose the keyboard user's place | Leaving it to the application |
