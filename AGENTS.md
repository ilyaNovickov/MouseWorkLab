# AGENTS.md

## What this repo is

Desktop app for modelling an optical USB mouse. Nodes on the worktop define
trajectories (actions, speed); a virtual cursor moves on a Paint-like virtual
screen while USB packets form. Mouse/USB-descriptor properties are editable and
persisted in a project file. C# 14, .NET 10, Avalonia 12.1.6, MVVM
(CommunityToolkit.Mvvm). Cross-platform target: Windows and GNU/Linux.

All application code lives in `src/MouseLabAvaloniaDesktop`. There are no
`MouseLab.Core`/`MouseLab.Services` projects. `MouseLabAvaloniaDesktop.Generators`
is an analyzer-only source-generator project, not used by app code yet. Service
classes (`*Service`) intentionally have no interfaces for now. Tests live in
`src/Tests/` (one xUnit project).

`docs/` describes an older solution (`MouseLab.Core`, welcome window, settings
services). Treat it as historical, except for the localization rules below.

## Commands

Solution is `MouseLabSolution.slnx` at the **repo root** (not `src/`).
Package versions are centralized in root `Directory.Packages.props`.

```bash
dotnet build MouseLabSolution.slnx                         # must stay 0 warnings
dotnet test src/Tests/MouseLabAvaloniaDesktop.Tests/MouseLabAvaloniaDesktop.Tests.csproj
dotnet build MouseLabSolution.slnx -c Release
```

NativeAOT publish is slow: run it **only when the user explicitly asks**.
`PublishAot=true` is already in the csproj; do **not** pass
`-p:PublishAot=true` as a global property — it breaks the netstandard2.0
generator project (`NETSDK1207`). On Linux, `-r win-x64` fails cross-OS; use
`-r linux-x64`. The publish must stay warning-free.

There is no CI, pre-commit hooks, `.editorconfig`, or `Directory.Build.props`.
The app is `WinExe`; verify behaviour by running it or via VM unit tests.

## Architecture that is not obvious from filenames

- `App` creates `AppServices.CreateDefault()` and assigns `desktop.MainWindow`
  with `DataContext = MainViewModel`. `AppServices` owns the `ServiceProvider`
  and is disposed on `desktop.Exit`; don't use `using ServiceProvider` (it would
  kill singletons before the window is shown).
- `MainWindow` hosts `MenuView` and a `DockControl` bound to `MainViewModel.Layout`.
  `DockFactory` builds the layout: one `WorktopViewModel` document plus four
  tools in the right `ToolDock` (node list, connection list, node properties,
  connection properties).
- Dock layout shape matters: keep the sample-style nested
  `ProportionalDock` / `ToolDock` / splitter structure. Putting the tool dock
  directly in `RootDock.VisibleDockables` made tools invisible.
- `ViewLocator` uses `StaticViewLocator` mappings via `[StaticViewMapping]`.
  Dock passes the `IDockable`, so `Build`/`Match` unwrap `IDockable.Context` and
  set `DataContext` explicitly. Add every new VM→View pair as an attribute.
  Never resolve views by computed type name (`Type.GetType` + Activator) — AOT
  gives no build warning and fails at runtime.
- `ModelingEnv` owns the domain `WorktopModel` (nodes + chain connections) and
  the worktop bitmap/seed. `WorktopViewModel` mirrors it into
  `ObservableCollection`s and rebuilds on `WorktopModelChanged`.
- `ProjectService` persists `UiSettings`, `ModelingSettings`, seed, resolution,
  nodes and connections via `ProjectSnapshot` DTOs. All DTOs must be registered
  in `ProjectJsonContext` (source-generated JSON).

## Coordinate spaces

- `NodeViewModel.X/Y` are **ints**, canvas top-left of an 8×8 node.
- Domain node position is the **image-space center** in worktop pixels.
- Convert with `center = canvasTopLeft - WorktopPosition + Width/2` and back
  with `canvasTopLeft = center + WorktopPosition - Width/2`.
- `ModelingEnv.GenerateNewWorktop(resolution, requestedSeed)` uses a random seed
  when `requestedSeed` is null and stores the effective seed in `Seed`.

## Interaction gotchas

- Pointer work lives in `Behaviors/` as separate classes. `CanvasPointerBehavior`
  is attached to `mainCanvas`; node drag/delete and Bézier handle drag are
  attached to their views.
- `PanOnly` switches `ZoomBorder.PanButton` to Left. Do not set `e.Handled=true`
  on a left press in that mode — it blocks panning over nodes/connections.
- Property tools edit drafts, not live objects. Each has an explicit dirty flag;
  Save applies to domain and clears it. External node/connection changes refresh
  the draft only when there are no pending edits.

## Localization — rules that break silently

Full detail in `docs/localization.md` and
`src/MouseLabAvaloniaDesktop/Assets/Translations/README.md`.

- Never use `{Translate ...}` or `{Format ...}` in XAML. Use
  `{Binding Strings.SomeKey}`. The markup extensions are Avalonia-broken and
  reflection-based.
- Catalogs are compiled from `Strings.*.json` via `AdditionalFiles` and excluded
  from `AvaloniaResource`; editing JSON requires a rebuild.
- Every key must exist in both catalogs (`PTA003`), JSON cannot contain comments,
  a missing key renders the key text, empty string is a valid translation.
- A translated ComboBox item needs an `ItemTemplate` bound to
  `DisplayName.Value` from `Strings.Observe_*()`; `ToString()` snapshots freeze
  at the startup culture.
- `Observe_*()` strings are owned by the caller: dispose them (`IDisposable`),
  since `ProTranslateStrings.Dispose()` does not.

## AOT / style constraints

- `AvaloniaUseCompiledBindingsByDefault=true`; trim/AOT analyzers run on a normal
  build. Keep builds warning-free.
- JSON must use the generated context; no reflection-based serializer overloads,
  `DataAnnotations`, or attribute-driven validation. Use hand-written `TryParse`,
  error flags, `RelayCommand(CanExecute)` and `Classes.error`.
- Keep `InvariantGlobalization` off: `ru-RU` lookup breaks.
- StaticViewLocator: keep `GenerateRuntimeTypeFallbackMethods=false`.
- Comments in the app project are written in Russian. Follow the file's
  namespace style (file-scoped vs block-scoped); do not "fix" it.
- Design-time VMs are set in code-behind with `Design.SetDataContext`; never put
  a VM in `<Design.DataContext>` in XAML.
