# AGENTS.md

## What this repo is

Desktop app for modelling an optical USB mouse. Nodes on the worktop define
trajectories (actions, speed); a virtual cursor moves on a Paint-like virtual
screen while USB packets form. Mouse/USB-descriptor properties are editable and
persisted in a project file. .NET 11 (`net11.0`), Avalonia 12.2.1, MVVM
(CommunityToolkit.Mvvm), ProTranslate. Cross-platform target: Windows and
GNU/Linux.

Projects:

- `src/MouseLab.Core`: domain models, DTOs, matrices, mouse/settings/translated
  option types. Third-party deps: only CommunityToolkit.Mvvm and ProTranslate.Core.
- `src/MouseLab.Services`: domain services (`ModelingEnv`, move finder, matrix
  transforms), `ProjectJsonContext`, `DockJsonSetup`; depends on Core plus Dock
  model/serializer.
- `src/MouseLabAvaloniaDesktop`: Avalonia app: views, view models, DI, Dock/UI/
  project-file services.
- `src/Tests/MouseLabAvaloniaDesktop.Tests`: one xUnit project referencing the
  desktop app.

Feature placement: add new features in `MouseLabAvaloniaDesktop` first. Promote
code into `MouseLab.Core`/`MouseLab.Services` only during refactoring, or when
the change directly belongs in that project (for example a DTO or shared domain
service). Do not pre-emptively move app code into the libraries.

Project/folder names do not match namespaces: Core still uses
`MouseLabAvaloniaDesktop.Models.*` and `.Providers`; Services uses
`MouseLabAvaloniaDesktop.Services.*`. Preserve existing namespaces when moving
files unless intentionally doing a rename.

`docs/` mostly describes an older solution (`MouseLabAvaloniaApp`,
`MouseLab.Common`, welcome window); trust code and this file. Localization rules
in `docs/localization.md` and `Assets/Translations/README.md` still apply.

## Commands

Solution is `MouseLabSolution.slnx` at the **repo root** (not `src/`). Package
versions are centralized in root `Directory.Packages.props`; SDK is pinned by
`global.json` (`11.0.101`, `latestFeature`).

```bash
dotnet build MouseLabSolution.slnx                         # must stay 0 warnings
dotnet test src/Tests/MouseLabAvaloniaDesktop.Tests/MouseLabAvaloniaDesktop.Tests.csproj
dotnet build MouseLabSolution.slnx -c Release
```

Release enables `PublishAot=true` and trim/AOT analyzers; Debug disables those
analyzers. NativeAOT publish is slow: run it **only when the user explicitly
asks**. On Linux use `-r linux-x64` (not `-r win-x64`). Publish must stay
warning-free.

There is no CI, pre-commit hooks, `.editorconfig`, or `Directory.Build.props`.
The app is `WinExe`; verify behaviour by running it or via VM unit tests.

## Architecture that is not obvious from filenames

- `App` creates `AppServices.CreateDefault()` and assigns `desktop.MainWindow`
  with `DataContext = MainViewModel`. `AppServices` owns the `ServiceProvider`
  and is disposed on `desktop.Exit`; don't use `using ServiceProvider` (it would
  kill singletons before the window is shown). Call `UseProTranslateAvalonia()`
  right after `BuildServiceProvider()`; otherwise the static binding source has
  an empty provider.
- `MainWindow` hosts `MenuView` and a `DockControl` bound to
  `MainViewModel.Layout`. `DockFactory` builds a left `ToolDock` with the mouse
  tool, a center `DocumentDock` with `WorktopDocument`, and a right `ToolDock`
  with node list, connection list, node properties (including movement
  settings), and connection properties.
- Dock layout shape matters: keep the sample-style nested
  `ProportionalDock` / `ToolDock` / splitter structure. Putting the tool dock
  directly in `RootDock.VisibleDockables` made tools invisible.
- `ViewLocator` uses `StaticViewLocator` mappings via `[StaticViewMapping]`.
  Dock passes the `IDockable`, so `Build`/`Match` unwrap `IDockable.Context` and
  set `DataContext` explicitly. Add every new VM→View pair as an attribute.
  Never resolve views by computed type name (`Type.GetType` + Activator) — AOT
  gives no build warning and fails at runtime.
- `ModelingEnv` owns the domain `WorktopModel` (nodes + chain connections),
  bitmap, and seed. `WorktopViewModel` mirrors it into `ObservableCollection`s
  and rebuilds on `WorktopModelChanged`.
- `ProjectService` persists UI/modeling settings, seed, resolution, nodes,
  connections, dock layout JSON, and mouse via `ProjectSnapshot` DTOs. All
  DTO/enum types must be registered in `ProjectJsonContext`
  (`src/MouseLab.Services/ProjectJsonContext.cs`); reflection-based JSON is
  disabled. `ProjectService.SaveProject` requires the file to exist;
  `ProjectFileService` creates an empty `.json` for new paths.

## Coordinate spaces

- `NodeViewModel.X/Y` are **ints**, canvas top-left of an 8×8 node.
- Domain node position is the **image-space center** in worktop pixels.
- Convert with `center = canvasTopLeft - WorktopPosition + Width/2` and back
  with `canvasTopLeft = center + WorktopPosition - Width/2`.
- `WorktopPosition` is the 10% margin around the bitmap; available canvas size
  is bitmap size plus twice that margin.
- `ModelingEnv.GenerateNewWorktop(resolution, requestedSeed)` uses a random seed
  when `requestedSeed` is null and stores the effective seed in `Seed`.

## Interaction gotchas

- Pointer work lives in `Behaviors/` as separate classes. `CanvasPointerBehavior`
  is attached to `mainCanvas`; `NodeDragBehavior`/`NodeDeleteBehavior` are on
  node views, `ConnectionPointerBehavior` on connection views, and
  `BezierHandleDragBehavior` on Bézier handles.
- `PanOnly` switches `ZoomBorder.PanButton` to Left. Do not set `e.Handled=true`
  on a left press in that mode — it blocks panning over nodes/connections.
- Node/connection/movement property tools edit drafts with a dirty guard;
  Save applies to domain and clears it, and external changes refresh the draft
  only when there are no pending edits. Exception: edits/add/remove in the
  button-action list mutate the model immediately.

## Localization — rules that break silently

- Never use `{Translate ...}` or `{Format ...}` in XAML. Use
  `{Binding Strings.SomeKey}`. Generated names flatten dotted keys:
  `Worktop.Seed` becomes `Strings.WorktopSeed`. The markup extensions are
  Avalonia-broken and reflection-based.
- Catalogs are compiled from `Strings.*.json` via `AdditionalFiles` and excluded
  from `AvaloniaResource`; editing JSON requires a rebuild.
- Every key must exist in both catalogs (`PTA003`), JSON cannot contain comments,
  a missing key renders the key text, empty string is a valid translation.
- A translated ComboBox item needs an `ItemTemplate` bound to
  `DisplayName.Value` from `Strings.Observe_*()`; `ToString()` snapshots freeze
  at the startup culture.
- `Observe_*()` strings are owned by the caller: dispose them (`IDisposable`),
  since `ProTranslateStrings.Dispose()` does not. App VMs using UI strings inherit
  `TranslatedViewModelBase` and call `base.Dispose(disposing)`.

## AOT / style constraints

- `AvaloniaUseCompiledBindingsByDefault=true`; keep Release build and publish
  warning-free.
- JSON must use generated contexts; no reflection-based serializer overloads,
  `DataAnnotations`, or attribute-driven validation. Use hand-written `TryParse`,
  error flags, `RelayCommand(CanExecute)`, and `Classes.error`.
- Keep `InvariantGlobalization` off: `ru-RU` lookup breaks.
- StaticViewLocator: keep `GenerateRuntimeTypeFallbackMethods=false`.
- Source comments are written in Russian. Follow each file's namespace style
  (file-scoped vs block-scoped); do not "fix" unrelated style.
- Design-time VMs are set in code-behind with `DesignDataContext.Set(this, vm)`
  (Debug-only wrapper around `Design.SetDataContext` that disposes `IDisposable`
  VMs on `Unloaded`); never put a VM in `<Design.DataContext>` in XAML.
