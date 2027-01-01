# FEATURE-688D-PHASE03 — Add… configuration API

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

A shell is configured in four lines: `AddTopMenuBar`, `AddNavigationBar`, `AddStatusBar` and
`AddRightPanel`, each taking an action on an options object that exposes the real control, each
returning the window. `AddNavigationBar` can be given an `INavigationService`: the rail then shows its
entries, the two selections are one, and the window's content is the service's current page. A rail
added this way follows the side it is placed on (orientation and separator), which needed
`NavigationView` to draw its separator from its own `BorderThickness`.

## Files touched

- **Created** in `src/Enigma.Avalonia.Desktop/Controls/Shell/`: `ShellWindowExtensions.cs`,
  `ShellMenuBarOptions.cs`, `ShellNavigationBarOptions.cs`, `ShellStatusBarOptions.cs`,
  `ShellRightPanelOptions.cs`, `ShellNavigationLink.cs`, `ShellChrome.cs`, `ShellHostLayer.cs`
- **Created** in `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/`: `ShellWindowConfigurationTests.cs`,
  `ShellNavigationServiceTests.cs`, `ShellNavigationFakes.cs`; and this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellWindow.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationViewTests.cs`, `docs/roadmap.md`,
  `docs/plan/FEATURE-688D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where the four methods live | C# 14 extension members in `ShellWindowExtensions`, same namespace as the window | They only use the window's public properties, the library writes its other helpers this way (`InfoBarServiceExtensions`), and `ShellWindow.cs` was already past the 500 lines the house review flags |
| The control in the options | Get-only (`Menu`, `View`, `StatusBar`), created by the options | The shortcuts (`Items`, `DisplayMode`, `LeftItems`…) forward to it, so the order of the lines in the action never matters. An application with a control of its own sets the window's property instead |
| `PaneSize` in the options | Forwards to the rail; unset, the theme's size for the display mode applies | A nullable copy applied afterwards would be one more rule to learn |
| `AddText` | `AddText(string? text = null, bool right = false)` returning the `TextBlock` | The application keeps it to change or bind the text later |
| Following the service | Through `INotifyPropertyChanged`, which `NavigationService` implements | `INavigationService` has no change event, and adding a member would break every implementer. A service without it is refused with an `ArgumentException` before the window is touched |
| Content before the first page | Left as the application set it | A placeholder stays until the service has a page; afterwards the content is the service's, `null` included |
| Ending the link | On `Closed`, and when `NavigationBar` is no longer the rail (replaced, or set to `null`) | The link listens to the window, so `ShellWindow` keeps no state for it |
| What ending does | Unsubscribes, empties the rail, and clears the content if it is the service's page | Entries and pages are controls: left in a closed window they would hold it, and could not be shown in another |
| Shape of the rail | Orientation and `BorderThickness` set from the side, and again when `NavigationBarPlacement` changes | PHASE04 switches the side while the application runs. A rail set through the property is left alone |
| `IsRightPanelOpen` in `AddRightPanel` | `SetCurrentValue` | A binding set in XAML survives and receives the value |
| `NavigationView` separator | `BorderThickness` of the control: theme default `0,0,1,0`, `0,1,0,0` when horizontal | Today's two values, now overridable; nothing in the solution set it before |

## Deviations & follow-ups

- **Extension members instead of instance methods** (plan §3.3, amended). Calling code is the same,
  except inside a class derived from `ShellWindow`, where the receiver has to be written:
  `this.AddTopMenuBar(…)`. PHASE05's guide has to say so.
- **`ShellWindow.cs` split.** The chrome logic went to `ShellChrome` and the three hosts to
  `ShellHostLayer`, both internal. The file is 574 lines, of which about 350 declare its 16 properties
  and their documentation; the review standard's mark is about 500. Going lower means a title-bar
  control of its own, which is a redesign, not a split.
- **Acceptance 3, as built.** After `Close`, the window no longer listens to the service (tested by
  counting handlers) and none of the service's entries or pages has a parent (tested). The window
  object is collected once the service's entries are drawn in another window (tested with
  `GC.Collect`). If they are never drawn again, it stays reachable, through Avalonia and not through
  this library: a `Border` taken out of a window whose renderer has stopped keeps a composition visual
  naming its old parent (`Border._borderVisual → _parent → … → Window`, found by walking the object
  graph). A plain `Border` kept by a plain application after closing a plain `Window` does the same.
  Observed on the headless platform; the compositor is the same code on every platform.
- `docs/guides/navigation.md` does not mention that the rail's separator is its `BorderThickness`.
  Nothing there is wrong; the line belongs to PHASE05, which edits that guide.

## Documentation sweep

Nothing that exists was made wrong by this dev. The plan's §3.3 was amended (extension members).

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 694 passed, 0 failed, 0 skipped.
- Tests added: `ShellWindowConfigurationTests` (22 cases), `ShellNavigationServiceTests` (13), two
  cases in `NavigationViewTests` for the separator. The 657 earlier tests pass unchanged after the
  split of `ShellWindow.cs`.
- The collection test was run five times in a row (once in the whole suite, four times on its class):
  passed each time.
- Rendered off-screen, Dark and Light: a shell configured only through the four methods, with a
  `NavigationService`, on the four sides and in three display modes; the separator faces the content.
- **Not exercised:** Windows and macOS; the real X11 backend was not run again for this dev, which
  changes no chrome.
- Fix cycles used: 1 of 3. The first run had one failing test, which asked for a closed window to be
  collected while the service's entries were never shown again; the cause is the Avalonia behaviour
  described above, and the test now covers the case that holds.
