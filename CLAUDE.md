# CLAUDE.md

Agent instructions for the Enigma.Avalonia solution. This file is internal — it is never packed into
the NuGet package.

## Commands

```bash
# Build the whole solution (Desktop and Mobile libraries, showcase, tests — all net10.0)
dotnet build Enigma.Avalonia.slnx

# Run the whole test suite (xUnit v3 under Microsoft.Testing.Platform)
dotnet test --solution Enigma.Avalonia.slnx

# Run the showcase app — needs a real desktop session; a headless shell cannot show it
dotnet run --project samples/Enigma.Avalonia.Desktop.Showcase

# Pack the two libraries into artifacts/ (release time only — the full runbook is docs/RELEASE.md).
# The user runs it: it starts with `git clean -dxf`, which deletes every untracked file.
./packaging/pack.sh          # or packaging/pack.ps1, packaging/pack.bat
```

The SDK is pinned in `global.json` (10.0.100, `rollForward: latestFeature`), which also selects
Microsoft.Testing.Platform as the test runner — hence `dotnet test --solution`, not a bare
`dotnet test`.

## Architecture

Five projects, one direction of dependency:

```
src/Enigma.Avalonia.Desktop/            packable control library   (net10.0)
  Controls/    ContentDialog · Docking · Editors · InfoBar · Navigation · Ribbon · Shell
               + Overlay, SettingsCard, SettingsCardExpander
  Services/    the six interfaces + implementations, and their extension methods
  Data/        CollectionView, CollectionViewSource, sorting/filtering/grouping types
  Themes/      Colors.axaml · Brushes.axaml · Controls/**  — merged by Fluent.axaml
  Theming/     AccentPalette — the whole theme's accent from one colour
        ▲                            ▲
        │ ProjectReference           │ ProjectReference
samples/Enigma.Avalonia.Desktop.Showcase/    non-packable desktop app (net10.0)
tests/Enigma.Avalonia.Desktop.UnitTests/     xUnit v3 + Avalonia.Headless (net10.0)

src/Enigma.Avalonia.Mobile/             packable theme library     (net10.0) — no controls, no services
  Themes/      Fluent.axaml, merging Desktop's Colors.axaml · Brushes.axaml (linked, not copied)
  Theming/     Desktop's AccentPalette.cs (linked, not copied)
        ▲
        │ ProjectReference
tests/Enigma.Avalonia.Mobile.UnitTests/      xUnit v3 + Avalonia.Headless (net10.0)
```

Neither the showcase nor the tests are referenced by a library, and the two libraries do not
reference each other: Mobile shares Desktop's palette by compiling the same files (gotcha 11). The showcase is the place to see
every control working; the tests embed the library's theme XAML as `EmbeddedResource` (the XAML
compiler makes it unreadable from the library assembly) and assert on it as text.

The library ships two kinds of thing, and the distinction runs through everything: **controls** are
`TemplatedControl`s styled by `Themes/Fluent.axaml`, and **services** are DI interfaces in
`Enigma.Avalonia.Desktop.Services`. Three services (`IContentDialogService`, `IOverlayService`,
`IInfoBarService`) require a `RegisterHost` call against a host control placed in the window; two
(`IFileDialogService`, `IFolderDialogService`) require `SetStorageProvider`. All five calls happen at
startup, before the window is shown — `samples/…/App.axaml.cs` is the reference wiring.

`Controls/Shell` is the one control that is a window: `ShellWindow` draws its own title bar, owns the
three host controls (`DialogHost`, `OverlayHost`, `InfoBarHost`) and has four optional regions, filled
through properties or through the `Add…` extension members of `ShellWindowExtensions`. The showcase's
main window is one. Its chrome has only been run on the headless platform and on X11 — never on
Windows or macOS; `docs/guides/shell.md` keeps the list.

## Solution rules

- **Zero-warning builds.** `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` are on solution-wide.
- **`ImplicitUsings` is `disable`** everywhere; every file declares its own `using` directives.
- **`Nullable` is enable**; no `!` without a commented justification.
- **XML doc comments on every public member** of the library — `GenerateDocumentationFile` makes
  CS1591 a build error.
- **Central Package Management.** *Dependency* versions live only in `Directory.Packages.props`; no
  `PackageReference` carries a `Version=` attribute. This says nothing about the library's own
  `<Version>` property — that is the package version and belongs in the library csproj (below). The
  Avalonia set is version-coupled — bump the whole set together, never one package. There is no
  `Avalonia.Diagnostics` package for Avalonia 12; never reintroduce that id.
- **Packaging metadata lives in each library csproj**, in its own `PropertyGroup`: the twelve
  release properties, including `<Version>`, plus `PackageIcon` and the `ItemGroup` that packs a
  `README.md`, the root `LICENSE.md` and the library's icon from `packaging/icon/`. Desktop packs the root `README.md`; Mobile packs its own
  `src/Enigma.Avalonia.Mobile/README.md`. **The two libraries are versioned in lockstep** — one bare
  tag releases both, at the same `<Version>`. **A release ships exactly one file, the `.nupkg`** — never add
  `GeneratePackageOnBuild`, `IncludeSymbols`, `SymbolPackageFormat`, `PublishRepositoryUrl` or
  `EmbedUntrackedSources`, and never pass `--include-symbols` to `dotnet pack`. Packing is an
  explicit release step, not something a local build does.
- **No `CancellationToken` and no `ConfigureAwait(false)` in the library's async API.** Both are
  deliberate; do not "fix" them. A dialog, an overlay or an info bar is cancelled by hiding it
  (`HideAsync`), Avalonia's pickers take no token, and adding a parameter to a public interface breaks
  everyone who implements or mocks it. The continuations of the services touch controls, so they have
  to come back to the UI thread, which `ConfigureAwait(false)` would prevent.
- **`LangVersion` 14**, set once in `Directory.Build.props` — never repeated in a csproj. The same
  goes for `Nullable`, `ImplicitUsings` and `TreatWarningsAsErrors`.
- **`.slnx`, never `.sln`.** Solution folders `/src/`, `/samples/`, `/tests/`.
- **Every text file is LF with a final newline.**
- **Never commit.** The user owns every commit, tag and push.

## Gotchas

These cost real time when rediscovered. Read them before touching the corresponding area.

1. **The `Enigma.Avalonia.*` / `Avalonia.*` namespace collision.** Inside namespace
   `Enigma.Avalonia.Desktop.*`, an inline reference to `Avalonia.Something` resolves against
   `Enigma.Avalonia` and fails to compile. The fix is to put `using` directives at **file scope,
   above the `namespace` declaration**, where they resolve in the global namespace. Reach for
   `global::Avalonia.…` only where a using cannot express it.

2. **`AVLN*` XAML warnings are not promoted by `TreatWarningsAsErrors`.** Avalonia's XAML compiler
   emits them from an MSBuild task, so the build can print `Build succeeded` while carrying XAML
   warnings. **Read the warning count** on every project that compiles `.axaml`; never trust the exit
   code alone.

3. **Compiled bindings need `x:DataType`.** `AvaloniaUseCompiledBindingsByDefault` is on, so every
   `UserControl` root and every `DataTemplate` that uses `{Binding}` needs an explicit `x:DataType`
   or the build fails with `AVLN2100`.

4. **A new control is three files, not one.** Custom controls are `TemplatedControl`s: the class goes
   in `Controls/`, its template goes in `Themes/Controls/`, and the template dictionary must be added
   as a `ResourceInclude` in `Themes/Fluent.axaml`. A template file that exists but is never merged
   compiles, ships, and applies to nothing. (`ResourceKeyTests` enforces this.)

5. **`{TemplateBinding}` is one-way only.** A two-way template binding must be written
   `{Binding …, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}`.

6. **Hit testing needs a non-null `Background`.** A control with `Background="{x:Null}"` — or none at
   all — does not receive pointer events over its empty area.

7. **`OnApplyTemplate` can run more than once.** Detach the previous handlers before attaching new
   ones, or events fire two, three, *n* times.

8. **Property and command style.** Semi-auto properties with `SetProperty`
   (`public string? Foo { get; set => SetProperty(ref field, value); }`) and `IRelayCommand`
   properties initialised in the constructor. **Never** `[ObservableProperty]` or `[RelayCommand]`;
   classes are not `partial`.

9. **Releasing is the user's job.** `docs/RELEASE.md` is printed and followed by hand, never
   executed. The NuGet API key is never stored, committed or echoed.

10. **Where the truth lives.** `docs/roadmap.md` is the registry of every work item;
    `docs/plan/<ID>.md` holds the full plan for one item; `docs/done/<ID>.md` records what a finished
    dev actually did. Read the plan before implementing, and update all three as the workflow
    requires. `docs/guides/` is the user-facing documentation and must stay in step with the public
    API.

11. **The palette has one source and two packages.** `src/Enigma.Avalonia.Desktop/Themes/Colors.axaml`
    and `Brushes.axaml` are compiled into `Enigma.Avalonia.Mobile` too, as linked `AvaloniaResource`
    items — an edit there ships in both packages, and `Enigma.Avalonia.Mobile.UnitTests` checks the
    mobile assembly against those source files. Never copy them into the mobile project. The same goes
    for `Theming/AccentPalette.cs`, the mobile assembly's only C# type: one linked file, whose
    namespace is chosen by the `ENIGMA_AVALONIA_MOBILE` constant. Nothing loads the mobile assembly
    until compiled XAML or C# code references it: a `ResourceInclude` built in C# fails with "No
    precompiled XAML found" when nothing else has loaded it yet. Merge its dictionary from `App.axaml`,
    as its test fixture (`TestApp.axaml`) does.
