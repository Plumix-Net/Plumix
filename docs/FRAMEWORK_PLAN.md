# Framework Master Plan

This is the single source of truth for framework status, direction, and implementation priorities.

## AI Semantic Snapshot

Use this block as the fastest machine-readable status summary.

```yaml
framework_plan_version: 2
last_updated: 2026-12-30
north_star: "Flutter-like widget/rendering framework in C# with thin hosts: Impeller on Android/iOS, Avalonia on desktop/browser."
current_phase: "Stable release 3.50.4.1 / material 1.14.0.1 / cupertino 1.1.8.1; next is host work and the following upstream pin (docs/ai/BACKLOG.md)."
latest_release: "3.50.4.1 / material 1.14.0.1 / cupertino 1.1.8.1 (2026-12-30); versions follow upstream (docs/VERSIONING.md)"
flutter_pin: "3.50.4 (fd84ba6db81); material_ui 1.14.0; cupertino_ui 1.1.8 — see AGENTS.md"
open_work: "docs/ai/BACKLOG.md (control-level and host-level gaps), docs/ai/DIVERGENCES.md"
status:
  widget_element_state_lifecycle: done
  render_pipeline_layout_paint_compositing_semantics: done
  ui_geometry_companions_and_rounded_shape_contracts: done
  native_path_geometry_boolean_operations_and_metrics: done
  native_paragraph_metrics_variable_fonts_and_paints: done
  scheduler_ticker_frame_flow: done
  gesture_arena_and_recognizers: done
  navigation_stack_and_observers: done
  scroll_sliver_list_grid_pipeline: done
  desktop_widget_host_app_flow: done
  material_library_rewrite: done
  cupertino_library_port: done
  browser_android_ios_sample_hosts: done
  docs_alignment_and_tracking: done
milestones:
  - { id: M1, title: "Core parity hardening", status: done }
  - { id: M2, title: "Input/focus/accessibility completion", status: done }
  - { id: M3, title: "Port-first widget set expansion", status: done }
  - { id: M4, title: "Material library rewrite", status: done }
  - { id: M5, title: "Cross-host sample parity and stability", status: done }
  - { id: M6, title: "Cupertino library port", status: done }
  - { id: RC, title: "API freeze, then parity releases 3.47.0 / material 1.11.1 / cupertino 1.1.7", status: done }
```

## Confirmed Done (Repository Baseline)

- [x] Flutter-like core abstractions exist and are wired: `Widget -> Element -> RenderObject`.
- [x] Stateful lifecycle and build scheduling include per-owner focus managers and per-root build scopes.
- [x] Inherited dependency model is implemented (`InheritedWidget`, `InheritedModel`, `InheritedNotifier`).
- [x] Render pipeline is implemented (`PipelineOwner`, layout/compositing/paint/semantics phases).
- [x] Layer tree primitives are implemented (offset/opacity/transform/clip/picture layers), built into retained
  dart:ui scenes (`SceneBuilder`, `addRetained`) that hosts rasterize.
- [x] Gesture system is implemented (pointer router, arena, tap/drag/long-press recognizers).
- [x] Navigation stack is implemented (`Navigator`, routes, named routes, observers, back handling).
- [x] Scroll/sliver stack is implemented (`Scrollable`, `Viewport`, sliver lists/grids, keep-alive, notifications).
- [x] Binding-owned `RunApp`/`RunWidget` bootstrap drives the desktop `WidgetHost` implicit view.
- [x] Sample gallery demonstrates navigation, scrolling, and editable text/focus demos through framework widgets.
- [x] Automated test project exists and covers lifecycle, rendering, layers, semantics, gestures, navigation, and scrolling.
- [x] Hot reload is supported via .NET Hot Reload + Flutter's reassemble flow (`HotReloadManager` → `BindingBase.ReassembleApplication`, `Element.Reassemble`), preserving `State` across code patches.
- [x] Every widget family in `material_ui/lib/src/` is ported and the Material theming foundation is closed in both Material 2 and Material 3 (M4, closed 2026-08-15).

## Milestones

### M1–M4

`done` (M1 2026-03-10, M2 2026-03-11, M3 2026-03-12, M4 2026-08-15). Their bodies were retired on
2026-08-16; the shipped result is the repository itself plus the summary in `CHANGELOG.md`. What
remains from those passes is tracked as rows in `docs/ai/DIVERGENCES.md`, qualified markers in
`docs/ai/PORT_MAP.md` (*Ports with a qualified marker*), and `docs/ai/BACKLOG.md`.

### M5–M6

`done` (2026-10-27): the Android, iOS and browser hosts build and run the sample; every `cupertino_ui/lib/src/`
file is a strict port and every Material `.Adaptive` factory composes its Cupertino widget.

### Parity releases

`done` (2026-12-23): the public API was frozen and `Plumix 3.47.0`, `Plumix.Material 1.11.1` and
`Plumix.Cupertino 1.1.7` shipped without `-preview`. A fourth-segment release only fixes; a `Breaking:` entry waits
for the next upstream pin. Release gates: `docs/VERSIONING.md`.

The Flutter pin moved to 3.50.4 on 2026-12-30: every framework, embedding and web-semantics change since 3.47.0 is
ported or listed in `docs/ai/DIVERGENCES.md`.

## Backlog Candidates

- Native accessibility bridges: shipped for every host (Avalonia automation, iOS, browser); gaps in `docs/ai/BACKLOG.md`.
- Performance instrumentation and frame diagnostics tooling.
- Expanded documentation for migration recipes from Flutter (Dart) widgets to C#.

## Update Protocol (For Humans and AI Agents)

This document owns exactly one thing: milestone status and roadmap direction.

- Always update this file when milestone status changes (`done`, `in_progress`, `planned`, `blocked`).
- For every meaningful feature change, update both:
  - semantic status (this document),
  - historical record (`CHANGELOG.md`).
- Porting workflow and delivery-unit rules live in `docs/ai/PORTING_MODE.md`; architecture/package/versioning rules live in `docs/ai/INVARIANTS.md`. Do not restate them here.
- **Size budget: this file must stay under 10 KB.** Every agent reads it on every task, so growth here is
  a tax on every port. Do not append per-control completion notes — those belong in `CHANGELOG.md`.
  When a milestone closes, replace its body with a one-line status; do not archive the body anywhere
  (git history keeps it).
