# Module Index

Purpose: quickly select the smallest context that still lets the agent close one task end-to-end.

Related docs:

- `docs/ai/INVARIANTS.md`
- `docs/ai/PORTING_MODE.md`
- `docs/ai/TEST_MATRIX.md`
- `docs/ai/PARITY_MATRIX.md`
- `docs/ai/DIVERGENCES.md`
- `docs/ai/BACKLOG.md`

Current milestone/priority lives only in `docs/FRAMEWORK_PLAN.md` (see its `AI Semantic Snapshot` block); this file does not duplicate it.

## Quick Start

1. Follow the read order from `AGENTS.md` (Context Budget Protocol).
2. For Dart-to-C# ports, execute `docs/ai/PORT_PLAYBOOK.md`. `docs/ai/PORT_MAP.md` resolves the
   Flutter file for an already-ported control (and the tests/demos that go with it) without searching;
   sources over ~800 lines go through `docs/ai/DART_SPEC_PROTOCOL.md`.
3. Pick one subsystem below, open its `Read First` files, then expand along the control you are closing: `src/Plumix.Material/<Control>.cs` + `<Control>Theme.cs` + `src/Plumix.Tests/Material<Control>Tests.cs` + demo pages in both samples.
4. Enter unfamiliar subsystems through their tests, not through hotspot implementation files.

## Subsystems

### Material Layer

- Goal: Flutter-like Material theming/app-shell/control primitives in framework layers.
- Read First:
  - `src/Plumix.Material/ThemeData.cs`
  - `src/Plumix.Material/Theme.cs`
  - `src/Plumix.Material/ColorScheme.cs`, `ColorSchemeDefaults.cs` (contrast baselines), `ColorQuantizer.cs`
    (`FromImageProvider`)
  - `src/Plumix.Material/Typography.cs`
  - `src/Plumix.Material/ElevationOverlay.cs`
  - `src/Plumix.Material/App.cs`
  - `src/Plumix.Material/PageTransitionsTheme.cs`
  - `src/Plumix.Material/AppBarTheme.cs`
  - `src/Plumix.Material/Scaffold.cs`
  - `src/Plumix.Material/DrawerController.cs`
  - `src/Plumix.Material/ButtonStyleButton.cs`
  - `src/Plumix.Material/ButtonStyle.cs`
  - `src/Plumix.Material/MaterialLocalizations.cs`
- Then per target control: control file + its theme file + its `src/Plumix.Tests/Material*Tests.cs` + demo pages (`src/Sample/Plumix.Sample/Demos/Material/*`, `dart_sample/lib/demos/material/*`).
- Material color/typography work enters through `ColorScheme.cs`, `Typography.cs`, and `ThemeData.cs`, with focused
  coverage in `MaterialColorSchemeTests.cs`, `MaterialColorsTests.cs` and `MaterialThemeAnimationTests.cs`.
- The `Theme` widget itself is a `StatelessWidget` that installs `InheritedMaterialTheme` (Dart's
  `_InheritedTheme`); that split, `Theme.Of` and `BrightnessOf`/`MaybeBrightnessOf` are covered by
  `MaterialThemeWidgetTests.cs`.
- The palette itself is `MaterialColor.cs` (swatch types) plus the generated `Colors.g.cs`
  (`scripts/generate_material_colors.py`), on top of core `src/Plumix/Painting/ColorSwatch.cs`.
  `Plumix.Material.Colors` shadows `Avalonia.Media.Colors`; projects importing both alias one of
  them (`src/Plumix.Tests/GlobalUsings.cs`, which binds `Colors` to the CSS set in `CssColors.cs`).
- The colour itself is core `src/Plumix/UI/Color.cs` (dart:ui `Color`/`ColorSpace`, a non-sealed class);
  every project binds the unqualified name with `global using Color = Plumix.UI.Color;` in its
  `GlobalUsings.cs`. `ColorSwatch`, `CupertinoDynamicColor` and `WidgetStateColor` derive from it
  (`ColorTests.cs`, `ColorSubtypeTests.cs`).
- M3 Expressive buttons: shared tokens in `ButtonDefaultsM3E.cs`, the rest in `ElevatedButtonDefaultsM3E.cs`,
  `FilledButtonDefaultsM3E.cs`, `OutlinedButtonDefaultsM3E.cs`, `TextButtonDefaultsM3E.cs` and
  `IconButtonDefaultsM3E.cs`; the theme lookup in `StyleVariantLookup.cs`; springs in `Motion.cs` (`*M3EDartParityTests.cs`).
- M3 Expressive FAB: `FloatingActionButtonM3E.cs`; loading indicator: `LoadingIndicator.cs` + `LoadingIndicatorTheme.cs`.
- Shape morphing: `MaterialShapes.cs` (presets), `MaterialShapeBorder.cs`, geometry in `Shapes/*.cs`
  (`RoundedPolygon`, `Morph`), covered by `RoundedPolygonDartParityTests.cs`, `ShapeGeometryDartParityTests.cs`,
  `MaterialShapeBorderDartParityTests.cs`.
- Badges enter through `Badge.cs` + `BadgeTheme.cs`; physical/logical alignment resolution uses core
  `Rendering/AlignmentGeometry.cs`, with focused coverage in `MaterialBadgeTests.cs`.
- Paired composition controls such as `GridTile` + `GridTileBar` share one focused test/demo surface when their Flutter implementations are directly coupled.
- Animated Material icons enter through `AnimatedIcon.cs` + generated `AnimatedIcons.Data.g.cs`; shared animation
  repaint ownership lives in core `Rendering/CustomPaint.cs`, with coverage in `MaterialAnimatedIconTests.cs`.
- AppBar action controls enter through `ActionButtons.cs` + `ActionIconTheme.cs`, with implied-leading integration covered in `MaterialScaffoldTests.cs`.
- App-bar and drawer shell control state enters through `AppBarTheme.cs` + `DrawerController.cs`; local theme
  precedence and standalone/Scaffold drawer choreography are covered in `MaterialScaffoldTests.cs`.
- Legacy Material buttons enter through `MaterialButton.cs` + `ButtonTheme.cs`; the shared `RawMaterialButton` is in `MaterialButton.cs`, with focused coverage in `MaterialLegacyButtonTests.cs`.
- Drawer header controls enter through `DrawerHeader.cs`, with geometry and account-details behavior covered in `MaterialDrawerHeaderTests.cs`.
- Transient message controls enter through `SnackBar.cs` + `SnackBarTheme.cs` and `MaterialBanner.cs` +
  `MaterialBannerTheme.cs`; their independent queue/presentation lifecycles live in `ScaffoldMessenger.cs`, with
  Scaffold placement in `Scaffold.cs` and focused coverage in `MaterialSnackBarTests.cs`/`MaterialBannerTests.cs`.
- Bottom sheets enter through `BottomSheet.cs` + `BottomSheetTheme.cs`; persistent presentation integrates with `Scaffold.cs` (body scrim, FAB visibility, `DraggableScrollableActuator`/local history), modal presentation with `Widgets/Navigation.cs`, and focused coverage lives in `MaterialBottomSheetTests.cs`.
- Modal barriers are owned by `ModalRoute` in `Widgets/Navigation.cs` (`BuildModalBarrier` plus the barrier/label/curve members) and rendered by `Widgets/ModalBarrier.cs`; routes must not compose their own barrier in `BuildPage`. Coverage lives in `ModalRouteBarrierTests.cs` and `ModalBarrierTests.cs`.
- Sliver app bars enter through `SliverAppBar.cs` + `FlexibleSpaceBar.cs`; persistent-header layout lives in `Widgets/Scroll.cs` and `Rendering/Sliver.cs`, with focused coverage in `MaterialSliverAppBarTests.cs`.
- Material text inputs enter through `TextField.cs` + `TextFormField.cs` + `InputDecorator.cs` + `InputDecoratorTheme.cs`; form lifecycle lives in core `Widgets/Form.cs`, editing/IME behavior stays in `Widgets/TextInput.cs` (its own `Scrollable`, caret-on-screen, IME geometry and floating cursor in `Widgets/EditableText.cs`, the keyboard `Actions` in `EditableText.Actions.cs`, `_formatAndSetValue`/clipboard in `EditableText.Editing.cs`, scribble in `EditableText.Scribble.cs`, undo in `Widgets/UndoHistory.cs`, pointer gestures in `Widgets/TextSelectionGestureDetector.cs`; the host's unhandled keys go to `UI/HostTextInputPlugin.cs`; covered by the `EditableText*DartParityTests.cs`, `UndoHistoryDartParityTests.cs` and `TextSelectionGestureDetectorDartParityTests.cs`), and focused coverage is split across `FormTests.cs` and `MaterialTextFieldTests.cs`.
- Platform text input: the framework side of `flutter/textinput` is `UI/TextInput.cs` (`TextInputConnection`,
  inbound dispatch); the host side is `UI/HostTextInputPlugin.cs` (the engine's macOS/Windows plugin over
  `UI/TextInputModel.cs`), wired to Avalonia's IME and unhandled keys in `FlutterHost.cs`. Tests mock the platform
  side with `TestTextInput.cs` (flutter_test's) or drive the real plugin with its `HostTextInput` helper. Coverage:
  `HostTextInputPluginTests.cs`, `TextInputModelTests.cs`, `EditableTextInputConnectionDartParityTests.cs`.
- Text layout enters through `Painting/TextPainter.cs`, which builds a dart:ui-shaped `UI/Paragraph.cs` with
  `UI/ParagraphBuilder.cs`, which asks the host's `UI/TextBackend.cs` for an engine. In `src/Plumix.Avalonia`,
  `AvaloniaParagraph.cs` owns native run/strut/selection metrics, `ParagraphShaping.cs` resolves per-run
  spacing/features and `VariableFont.cs` shapes and draws the same HarfBuzz variable instance;
  `ParagraphDecorations.cs` follows pinned SkParagraph patterns, `AvaloniaFonts.cs`/`HostSystemFonts.cs` own fonts.
  `UI/HeadlessParagraph.cs` (core) supplies FlutterTest metrics without a platform and records
  `UI/FlutterTestText.cs` entries that the host's `FlutterTestGlyphDraw.cs` paints. `RenderParagraph.cs` delegates
  to the painter. Coverage: `TextPainterTests.cs`, `RenderParagraphTests.cs`, `ParagraphEngineTests.cs`,
  `AvaloniaParagraphDartParityTests.cs` (bundled Ahem and variable Roboto Slab, including raster pixels).
- Material read-only selection enters through `SelectableText.cs` + `SelectionArea.cs` + `TextSelectionTheme.cs`;
  core default inheritance lives in `Widgets/DefaultSelectionStyle.cs` and `Widgets/InheritedTheme.cs`;
  shared registration, keyboard/copy flow, and multi-paragraph coordination live in core `Widgets/Selection.cs`,
  while glyph hit testing/highlight paint live in `RenderParagraph.cs`. Focused coverage is in
  `MaterialSelectionTests.cs`.
- Magnifiers enter through core `Widgets/Magnifier.cs` + `Rendering/Magnifier.cs`, Material `Magnifier.cs`, and
  Cupertino `CupertinoMagnifier.cs`; the lens layer is in `Rendering/Layer.cs` and its backdrop capture in the scene
  rasterizer (`UI/FlowLayers.cs`, `MagnifierFlowLayer`), with focused
  coverage in `MagnifierTests.cs`.
- Tooltips enter through core `Widgets/RawTooltip.cs` and Material `Tooltip.cs` + `TooltipTheme.cs`; overlay geometry
  uses `Widgets/Overlay.cs` and `CustomSingleChildLayout.cs`, while hover/touch ownership uses `Widgets/Listener.cs`,
  with focused coverage in `RawTooltipTests.cs` and `MaterialTooltipTests.cs`.
- Radio grouping enters through core `Widgets/RadioGroup.cs` + `RawRadio.cs`; shared geometry/bidi policy and nested
  group flattening live in `Widgets/FocusTraversal.cs`; Material `Radio.cs` and `RadioListTile.cs` consume the registry
  contract, with group, keyboard, animation, and semantics coverage in `RadioGroupRawRadioTests.cs` plus the existing
  Material radio suites; `src/Plumix.Cupertino/CupertinoRadio.cs` is the macOS-styled `RawRadio` builder that
  `Radio.Adaptive` composes on iOS/macOS, covered by `CupertinoRadioTests.cs`.
- Material text-selection toolbar controls enter through `TextSelectionToolbar.cs` and
  `DesktopTextSelectionToolbar.cs`; delegated viewport placement and size transitions live in core
  `Widgets/TextSelectionToolbarLayoutDelegate.cs`, `Widgets/DesktopTextSelectionToolbarLayoutDelegate.cs`,
  `Widgets/AnimatedSize.cs`, and their rendering counterparts, with focused coverage in
  `MaterialDesktopTextSelectionToolbarTests.cs` and `ImplicitAnimationsTests.cs`.
- Cupertino text-selection toolbar controls enter through `src/Plumix.Cupertino/CupertinoTextSelectionToolbar.cs`,
  `CupertinoDesktopTextSelectionToolbar.cs`, their button/adaptive/spell-check files, and `CupertinoTheme.cs`;
  Material adaptive routing consumes them on iOS/macOS, while the Android sample host registers the native default
  spell-check handler. Coverage shares `MaterialDesktopTextSelectionToolbarTests.cs`.
- Cupertino text and search fields enter through `src/Plumix.Cupertino/CupertinoTextField.cs` and
  `CupertinoSearchTextField.cs`; editing, restoration, formatter, cursor and input-service behavior stays in core
  `Widgets/TextInput.cs`, `UI/TextFormatter.cs` and `Rendering/Editable.cs`, with focused coverage in
  `CupertinoTextFieldTests.cs` and `CupertinoSearchTextFieldTests.cs`.
- Cupertino mobile/desktop selection controls enter through `CupertinoTextSelectionControls.cs` and
  `CupertinoDesktopTextSelectionControls.cs`; Material `TextField` and `SelectableText` choose their handle-only
  instances on iOS/macOS. Coverage lives in `CupertinoTextSelectionControlsTests.cs`.
- Material search routes enter through `SearchDelegate.cs` alongside `SearchAnchor.cs`; route ownership uses core `Widgets/Navigation.cs`, query editing stays on `Widgets/TextInput.cs`, and focused coverage lives in `MaterialSearchTests.cs`.
- Autocomplete enters through core `Widgets/Autocomplete.cs` and Material `Autocomplete.cs`; direct options presentation
  uses `Widgets/Overlay.cs` + `TapRegion.cs`, availability announcements use `UI/SemanticsService.cs`, and focused
  coverage lives in `MaterialAutocompleteTests.cs`.
- Dialog-family controls (`Dialog`, `AlertDialog`, `SimpleDialog`, `SimpleDialogOption`) enter through `Dialog.cs` +
  `DialogTheme.cs`; modal stacking/result behavior uses core `Widgets/ModalBarrier.cs` + `Widgets/Navigation.cs` and
  is covered by `ModalBarrierTests.cs` + `MaterialDialogTests.cs`.
- Popup-menu controls (`PopupMenuButton`, item/checked/divider entries) enter through `PopupMenu.cs` + `PopupMenuTheme.cs`; anchor geometry and route lifecycle also touch `Widgets/Navigation.cs`/`Widgets/Scroll.cs` and are covered by `MaterialPopupMenuTests.cs`.
- Legacy Material dropdown controls enter through `Dropdown.cs` + `DropdownButtonFormField.cs`; form lifecycle lives in core `Widgets/Form.cs`, selected-size behavior uses core `IndexedStack`, and positioned route/scroll/focus/form behavior is covered by `MaterialDropdownTests.cs`.
- Modern Material dropdown controls enter through `DropdownMenu.cs` + `DropdownMenuFormField.cs` +
  `DropdownMenuTheme.cs`; cascading controls and accelerators enter through `MenuAnchor.cs` +
  `MenuAccelerator.cs`, with Alt observation in core `UI/HardwareKeyboard.cs` and focus-local dispatch through core
  `Widgets/Shortcuts.cs`; filtering/search/controller/form behavior is covered by `MaterialDropdownTests.cs`, and
  accelerator behavior by `MaterialMenuAcceleratorTests.cs`.
- Disclosure/progress controls enter through `ExpandIcon.cs` + `Stepper.cs`; integration with expansion controls and vertical/horizontal step behavior is covered by `MaterialStepperTests.cs`.
- About/license controls enter through `About.cs` plus core `Foundation/Licenses.cs` and `Widgets/Title.cs`;
  dialog/list/detail navigation, title-derived application names, and registry parsing are covered by
  `MaterialAboutTests.cs`.
- Bottom/action bar controls enter through `BottomAppBar.cs` + `BottomAppBarTheme.cs` and `ButtonBar.cs` + `ButtonBarTheme.cs`; standard FAB placement/animator contracts enter through `FloatingActionButtonLocation.cs` and `Scaffold.cs`, with focused coverage in `MaterialFloatingActionButtonLocationTests.cs`.
- Data-table controls enter through `DataTable.cs` + `DataTableTheme.cs` and `PaginatedDataTable.cs`; shared column negotiation lives in core `Widgets/Table.cs` + `Rendering/Table.cs`, with coverage in `MaterialDataTableTests.cs`.
- Row-wide data-table ink enters through `TableRowInkWell` in `InkWell.cs`; its source rectangle comes from
  core `RenderTable.GetRowBox`, with geometry/composition coverage in `MaterialDataTableTests.cs`.
- Material scrollbars enter through `src/Plumix.Material/Scrollbar.cs` + `ScrollbarTheme.cs`; the painter, the `RawScrollbarState` interaction API and its thumb/track recognizers live in core `Widgets/Scrollbar.cs`, with adaptive defaults in `src/Plumix.Cupertino/CupertinoScrollbar.cs` and focused coverage in `MaterialScrollbarTests.cs`.
- Windowing (experimental, gated by `Foundation/Features.cs`) enters through core `Widgets/Windowing.cs` (controllers,
  owner) + `WindowingWidgets.cs` (window widgets, `WindowScope`, `WindowRegistry`/`WindowManager`) +
  `WindowPositioner.cs` and `Widgets/RawDialog.cs` (`showRawDialog`); the desktop owner is `src/Plumix.Avalonia/AvaloniaWindowing.cs`,
  with coverage in `WindowingTests.cs` and `WindowPositionerTests.cs`.
- Reorderable lists enter through core `Widgets/ReorderableList.cs` and Material `ReorderableListView.cs`; inherited
  and explicit proxy bounds come from core `Widgets/DragBoundary.cs`. Gesture-arena drag ownership, keyed sliver
  items, gap animation, variable extents, boundary clamping, and callback normalization are covered by
  `MaterialReorderableListTests.cs` and `ReorderableListDartParityTests.cs`; `ReorderableList.DragInfo.cs` owns the
  multi-drag client and proxy, using the shared `Gestures/MultiDragGestureRecognizer.cs` recognizers.
- Animated lists enter through core `Widgets/AnimatedList.cs`; logical/physical index translation, incoming/outgoing
  item animations, separated coordination, and keyed sliver remapping are covered by `AnimatedListTests.cs`.
- Animated grids enter through core `Widgets/AnimatedGrid.cs`; grid delegate layout, logical/physical index
  translation, incoming/outgoing animations, and keyed sliver remapping are covered by `AnimatedListTests.cs`.
- Material tabs enter through `src/Plumix.Material/Tabs.cs` + `TabController.cs` + `TabPageSelector.cs` + `TabBarTheme.cs`; page motion lives in core `Widgets/PageView.cs`/`Rendering/SliverFill.cs`, indicator layout/paint in `Tabs.cs`, and focused coverage in `MaterialTabsTests.cs`.
- Application shells enter through core `Widgets/App.cs` + `Localizations.cs` and Material `App.cs`; theme motion
  and Material page routing use `Theme.cs` + `ThemeData.cs` + `PageTransitionsTheme.cs`, while route ownership and
  deep-link initial generation live in core `Widgets/Navigation.cs`. Route snapshots and predictive-back dispatch
  enter through core `Widgets/SnapshotWidget.cs`, `Rendering/SnapshotWidget.cs`, and `Widgets/AppLifecycleListener.cs`;
  Cupertino leading-edge drags share the route gesture lifecycle and settle through the route animation controller.
  Focused coverage is in `ApplicationWidgetsTests.cs`, `MaterialThemeAnimationTests.cs`, `NavigationTests.cs`, and
  `MaterialPageTransitionsTests.cs`.
- Material elevation color treatment enters through `ElevationOverlay.cs`; `Material.cs` consumes its M2/M3 policy,
  while component surface helpers share its tint interpolation. Focused coverage is in
  `MaterialElevationOverlayTests.cs`.
- Material ink reactions enter through `src/Plumix.Material/InkWell.cs` (`InkResponse`, `InteractiveInkFeature`);
  every splash/highlight/decoration is an `InkFeature` painted by the nearest `Material` (`Material.cs`), one file per
  Dart file (`InkSplash.cs`, `InkRipple.cs`, `InkSparkle.cs`, `InkHighlight.cs`, `NoSplash.cs`, `Ink.cs`). Coverage:
  `InkWellDartParityTests.cs`, `InkPaintDartParityTests.cs`, `MaterialInkResponseTests.cs`.
- Material date/time/range pickers enter through `src/Plumix.Material/CalendarDatePicker.cs` + `InputDatePickerFormField.cs` + `DatePickerDialog.cs` + `DateRangePickerDialog.cs` + `TimePickerDialog.cs` + `Date.cs`/`Time.cs` + their theme files; form lifecycle lives in core `Widgets/Form.cs`, dialog presentation uses `Dialog.cs`, localization hooks live in `MaterialLocalizations.cs`, and focused coverage lives in `DatePickerDartParityTests.cs`, `CalendarDatePickerDartParityTests.cs`, `MaterialTimePickerDialogTests.cs`, `MaterialTimePickerRestorationTests.cs` and `MaterialTimePickerThemeTests.cs`. The dial listens to `Painting/SystemFonts.cs` via `flutter/system`; the font-relayout helper lives in `Rendering/RelayoutWhenSystemFontsChange.cs` (sliders use it); host notifications and other consumers remain in `BACKLOG.md`.
- Primary Tests:
  - `src/Plumix.Tests/MaterialScaffoldTests.cs`
  - `src/Plumix.Tests/MaterialButtonsTests.cs`
  - Control-specific `src/Plumix.Tests/Material<Control>Tests.cs`
- Small core pieces: `Rendering/BorderRadius.cs` and `FractionalOffset.cs`, `Physics/GravitySimulation.cs`,
  `Rendering/SemanticsLabelBuilder.cs`, `Widgets/OrientationBuilder.cs`, `ScrollAwareImageProvider.cs`,
  `WidgetStateOutlinedBorder.cs`, `SemanticsDebugger.cs`, `FlutterLogo.cs` (widget and painting); Cupertino debug
  checks are in `CupertinoDebug.cs`.
- The macOS menu bar (`PlatformMenuBar`) is served by `src/Plumix.Avalonia/HostMenuPlugin.cs`
  (`HostMenuPluginTests.cs`); Android system UI modes and orientations by `AndroidPlatformChannel.cs`.

### Cupertino Layer

- Goal: strict ports of `cupertino_ui/lib/src/*` into `src/Plumix.Cupertino` (depends only on `Plumix`;
  Material composes it for `.Adaptive` factories).
- Read First:
  - `src/Plumix.Cupertino/CupertinoApp.cs` (navigator/router shell, app theme/localizations/selection,
    `CupertinoScrollBehavior`)
  - `src/Plumix.Cupertino/CupertinoTheme.cs` (`CupertinoThemeData`, `CupertinoTheme`, `CupertinoDynamicColor`,
    `CupertinoColors`, `CupertinoUserInterfaceLevel` — a subset today; the foundation rows in the TODO tighten it)
  - `src/Plumix.Cupertino/CupertinoLocalizations.cs`
  - `src/Plumix.Cupertino/CupertinoDialog.cs`, `CupertinoDialogRoute.cs` (dialog family + `showCupertinoDialog`)
  - `src/Plumix.Cupertino/CupertinoRoute.cs` (page routes/descriptions, page/fullscreen transitions,
    leading-edge back gestures, modal popup route + `ShowCupertinoModalPopup`)
  - `src/Plumix.Cupertino/CupertinoTextSelectionToolbar.cs` + `CupertinoTextSelectionToolbarButton.cs`
    (+ desktop/adaptive/spell-check variants) — the text-selection toolbar family
  - `src/Plumix.Material/PageTransitionsTheme.cs` (the compatibility `CupertinoPageTransitionsBuilder` adapter
    delegates to the Cupertino-owned implementation)
- Then per target control: `src/Plumix.Cupertino/Cupertino<Control>.cs` + `src/Plumix.Tests/Cupertino<Control>Tests.cs`
  + demo pages (`src/Sample/Plumix.Sample/Demos/Cupertino/*`, `dart_sample/lib/demos/cupertino/*`).
- Existing controls (`CupertinoScrollbar`, `CupertinoMagnifier`, the selection toolbars) were
  written to serve Material adaptive controls; several carry `(reference)`/`(adapted)` markers — diff against
  Dart before extending them.
- Cupertino tab bars enter through `src/Plumix.Cupertino/CupertinoTabBar.cs`; the shared
  `BottomNavigationBarItem` lives in core `Widgets`, with focused coverage in `CupertinoTabBarTests.cs`.
- Cupertino tab scaffolds enter through `src/Plumix.Cupertino/CupertinoTabScaffold.cs`; controller/restoration,
  lazy offstage tab caching, per-tab focus, and inset behavior are covered in `CupertinoTabScaffoldTests.cs`.
- Cupertino sheets enter through `src/Plumix.Cupertino/CupertinoSheet.cs`; route delegation, nested navigation,
  drag/scroll handoff and system-overlay sampling are covered in `CupertinoSheetTests.cs` and
  `AnnotatedRegionTests.cs`.
- Per-tab navigation enters through `src/Plumix.Cupertino/CupertinoTabView.cs`; it owns a core `Navigator`,
  Cupertino page-route generation, Hero observation and active-tab back handling, with focused coverage in
  `CupertinoTabViewTests.cs`.
- Cupertino list rows and disclosure enter through `CupertinoListTile.cs` + `CupertinoExpansionTile.cs`; expansion
  uses core `Expansible` and `OverlayPortal`, with focused coverage in the matching Cupertino test files.
- Cupertino list sections enter through `CupertinoListSection.cs`; rounded-superellipse clipping uses core
  `Widgets/Clip.cs`, with focused coverage in `CupertinoListSectionTests.cs`.
- Cupertino form rows and sections enter through `CupertinoFormRow.cs`, `CupertinoTextFormFieldRow.cs` and
  `CupertinoFormSection.cs`; the text row owns controller/form synchronization, while the section delegates
  base/inset decoration and divider layout to `CupertinoListSection.cs`, with focused coverage in the matching
  Cupertino form test files.
- Cupertino wheel pickers enter through `src/Plumix.Cupertino/CupertinoPicker.cs`; scrolling and layout live in
  core `Widgets/ListWheelScrollView.cs`, with focused coverage in `CupertinoPickerTests.cs`.
- Cupertino date and duration wheels enter through `src/Plumix.Cupertino/CupertinoDatePicker.cs`; localized order,
  bounds/predicate correction and timer labels compose `CupertinoPicker`, with focused coverage in
  `CupertinoDatePickerTests.cs`.
- Cupertino pull-to-refresh enters through `src/Plumix.Cupertino/CupertinoRefresh.cs`; overscroll and held-extent
  layout stay in its sliver render object, with focused coverage in `CupertinoRefreshTests.cs`.
- Cupertino segmented controls enter through `src/Plumix.Cupertino/CupertinoSegmentedControl.cs`; equalized layout,
  exact rounded-superellipse paint and rectangular hit testing stay in its render object, with focused coverage in
  `CupertinoSegmentedControlTests.cs`.
- Focus halos enter through `src/Plumix.Cupertino/CupertinoFocusHalo.cs`; descendant focus ownership lives in
  core `Widgets/Focus.cs`/`Widgets/FocusScope.cs`, with shape/color primitives in `Rendering/RoundedSuperellipseBorder.cs` and
  `Painting/HSLColor.cs`. Coverage lives in `CupertinoFocusHaloTests.cs` and `FocusTests.cs`.
- Primary Tests:
  - `src/Plumix.Tests/CupertinoAppTests.cs`
  - `src/Plumix.Tests/CupertinoLocalizationsTests.cs`
  - `src/Plumix.Tests/CupertinoDialogTests.cs`
  - `src/Plumix.Tests/CupertinoRouteTests.cs`
  - `src/Plumix.Tests/CupertinoFocusHaloTests.cs`
  - `src/Plumix.Tests/MaterialDesktopTextSelectionToolbarTests.cs`, `MaterialSelectionTests.cs` (toolbar family)
  - Adaptive coverage inside `MaterialCheckboxTests.cs`, `MaterialRadioTests.cs`, `MaterialSwitchTests.cs`,
    `SliderDartParityTestsA.cs`, `MaterialCircularProgressIndicatorTests.cs`

### Runtime and Host

- Goal: frame scheduling, pipeline wiring, Avalonia host integration.
- Read First:
  - `src/Plumix.Avalonia/FlutterHost.cs` (engine embedder: reports metrics/brightness/focus to `PlatformDispatcher`, rasterizes
    the scene `FlutterView.Render` hands it; never lays out or paints), `src/Plumix/UI/FrameTimingsRecorder.cs`
    (engine-side `FrameTiming` recording and batching), `src/Plumix/HotReload.cs` (.NET deltas →
    `BindingBase.ReassembleApplication`)
  - `src/Plumix/AndroidLifecycleChannel.cs` and `src/Plumix/AndroidRestorationChannel.cs` (Activity lifecycle and
    restoration), driven by the native host's `src/Plumix.Android/PlumixActivity.cs`
  - `src/Plumix.Avalonia/WidgetHost.cs`
  - `src/Plumix/Widgets/AppLifecycleListener.cs`
  - `src/Plumix/UI/AppLifecycle.cs`
  - `src/Plumix/Widgets/StatusTransitionWidget.cs`
  - `src/Plumix/Widgets/DisposableBuildContext.cs`
  - `src/Plumix/Widgets/View.cs` (`View`/`RawView`/`ViewAnchor`/`ViewCollection` over `RenderTreeRootElement`)
  - `src/Plumix/Widgets/Framework.RenderTreeRootElement.cs`
  - `src/Plumix/Widgets/FlutterView.cs`
  - `src/Plumix/RendererBinding.cs` (root pipeline owner, `RenderView` registry, `DrawFrame`, first-frame deferral,
    rendering service extensions), `src/Plumix/Rendering/Semantics.Binding.cs` (`SemanticsBinding`),
    `src/Plumix/Foundation/Binding.cs` (service-extension registry, `reassembleApplication` chain, foundation
    extensions)
  - `src/Plumix/UI/PlatformDispatcher.cs` (launch route, frame slots, warm-up frame, timings), `src/Plumix/UI/ViewFocus.cs`
  - `src/Plumix/UI/SystemChrome.cs` (`SystemChrome` over `flutter/platform`, `SystemUiOverlayStyle`; sampled by
    `RenderView.UpdateSystemChrome`, answered by the host adapter)
  - `src/Plumix/SchedulerBinding.cs` (`SchedulerBinding`, library-level `Scheduler`), `src/Plumix/SchedulerDebug.cs`,
    `src/Plumix/UI/FrameTiming.cs`
  - `src/Plumix/EventLoop.cs` (microtask queue, framework thread), `src/Plumix/FrameClock.cs` (vsync stand-in)
  - `src/Plumix/Foundation/Timeline.cs` (`FlutterTimeline`), `src/Plumix/Developer/Timeline.cs` (`dart:developer`
    `Timeline`/`TimelineTask`/`Flow` over the `Plumix-Timeline` `EventSource`)
  - `src/Plumix/FrameworkSynchronizationContext.cs`
  - `src/Plumix/PipelineOwner.cs`
  - `src/Plumix/RenderView.cs`
  - `src/Plumix/Widgets/WidgetsBinding.ServiceExtensions.cs` (widgets service extensions, inspector notifiers,
    first-frame flag), `src/Plumix/Developer/DeveloperService.cs` (`dart:developer` `postEvent`/`inspect`)
  - `src/Plumix/Widgets/WidgetInspector.cs` (widget, selection, overlay layer, on-device buttons),
    `WidgetInspectorService.cs` (ids/groups, pub roots, tree JSON, layout explorer, `ext.flutter.inspector.*`),
    `WidgetInspector.Screenshot.cs` (screenshot painting context, multicast canvas),
    `WidgetInspector.Location.cs` (creation locations, `InspectorSerializationDelegate`, `WeakMap`)
- Framework `async` work runs on the framework thread: start every fire-and-forget body with
  `EventLoop.RunAsync(Body)` (never a bare `_ = BodyAsync()`) and do not write `ConfigureAwait(false)`
  on an await whose continuation touches framework state.
- Primary Tests:
  - `src/Plumix.Tests/SchedulerBindingTests.cs`
  - `src/Plumix.Tests/FramePipelineTests.cs`
  - `src/Plumix.Tests/FrameworkThreadAffinityTests.cs`
  - `src/Plumix.Tests/ViewTests.cs`
  - `src/Plumix.Tests/RendererBindingTests.cs`, `src/Plumix.Tests/RendererBindingDartParityTests.cs`
  - `src/Plumix.Tests/RenderingParityTests.cs`
  - `src/Plumix.Tests/AppLifecycleListenerTests.cs`
  - `src/Plumix.Tests/WidgetInspectorDartParityTests.cs`,
    `src/Plumix.Tests/WidgetInspectorServiceExtensionsDartParityTests.cs` (harness: `WidgetInspectorTestUtils.cs`)

### Animation and Ticking

- Goal: Flutter-shaped frame callbacks, ticker lifecycle and simulation-driven animation.
- Read First:
  - `src/Plumix/Ticker.cs` (`Ticker`, `TickerFuture`, `TickerCanceled`, `ITickerProvider`)
  - `src/Plumix/AnimationController.cs`
  - `src/Plumix/SchedulerBinding.cs`
  - `src/Plumix/Widgets/TickerProvider.cs`
  - `src/Plumix/Physics/Simulation.cs`
- A ticker callback receives the time elapsed since the ticker started, so the first frame after a start
  reports zero; anything needing a per-frame delta keeps its own previous elapsed value.
- Primary Tests:
  - `src/Plumix.Tests/AnimationControllerTickerTests.cs`
  - `src/Plumix.Tests/TickerProviderTickerModeTests.cs`

### Widget/Element Lifecycle

- Goal: reconciliation, state retention/disposal, dependency propagation.
- Read First:
  - `src/Plumix/Widgets/Framework.Widget.cs`
  - `src/Plumix/Widgets/Framework.Element.cs`
  - `src/Plumix/Widgets/Framework.BuildOwner.cs`
  - `src/Plumix/Widgets/Framework.RenderObject.cs`
  - `src/Plumix/Widgets/Framework.cs` (keys, `DebugAssertions`), `Framework.BuildScope.cs`,
    `Framework.InactiveElements.cs`
  - `src/Plumix/Widgets/Notifications.cs` (notification tree, `NotifiableElementMixin`)
  - `src/Plumix/Foundation/Listenable.cs` (`IListenable`, `ChangeNotifier`, `ValueNotifier`)
  - `src/Plumix/Foundation/MemoryAllocations.cs` (`FlutterMemoryAllocations`, dispatched from `Debug.cs`;
    `Picture.OnCreate`/`OnDispose` hooks)
  - `src/Plumix/Widgets/StatefulBuilder.cs`
  - `src/Plumix/Widgets/LookupBoundary.cs`
  - `src/Plumix/Widgets/InheritedTheme.cs`
  - `src/Plumix/Widgets/DefaultSelectionStyle.cs`
  - `src/Plumix/Widgets/Title.cs`
  - `src/Plumix/Foundation/Key.cs`
  - `src/Plumix/Foundation/Diagnosticable.cs` (diagnostics layer entry point; nodes/properties/text
    tree live in `Diagnostics.Node.cs`, `DiagnosticProperties.cs`, `Diagnostics.TextTree.cs`)
  - `src/Plumix/Foundation/Assertions.cs` (error reporting entry point: `FlutterError`,
    `FlutterErrorDetails`, `FlutterError.ReportError`/`OnError`; the console sink is `Print.cs` and
    stack parsing is `StackFrame.cs`; build-mode flags live in `Constants.cs`)
- Primary Tests:
  - `src/Plumix.Tests/ElementLifecycleTests.cs`
  - `src/Plumix.Tests/InheritedWidgetTests.cs`
  - `src/Plumix.Tests/InheritedModelTests.cs`
  - `src/Plumix.Tests/InheritedNotifierTests.cs`
  - `src/Plumix.Tests/ChangeNotifierTests.cs`
  - `src/Plumix.Tests/StatefulBuilderLookupBoundaryTests.cs`
  - `src/Plumix.Tests/TitleDefaultSelectionStyleTests.cs`
  - `src/Plumix.Tests/DiagnosticsTests.cs`
  - `src/Plumix.Tests/RenderObjectDiagnosticsTests.cs`
  - `src/Plumix.Tests/AssertionsTests.cs`
  - `src/Plumix.Tests/PrintTests.cs`
  - `src/Plumix.Tests/StackFrameTests.cs`

### Core Layout/Paint/Compositing

- Goal: box constraints, relayout boundaries, repaint boundaries, layers.
- Read First:
  - `src/Plumix/Rendering/Object.RenderObject.cs`
  - `src/Plumix/Rendering/Object.RenderObject.Diagnostics.cs` (render-tree dumps: `ToStringDeep`,
    `DebugFillProperties`, `DebugDescribeChildren`; `PipelineOwner.DebugDumpRenderTree` prints one)
  - `src/Plumix/Rendering/Box.RenderBox.cs`, `Box.cs` (`BoxConstraints`, `BaselineOffset`; strict
    `box.dart` port, tests in `src/Plumix.Tests/BoxTests.cs` and `BoxConstraintsTests.cs`)
  - `src/Plumix/Rendering/Proxy.RenderBox.cs`
  - `src/Plumix/Widgets/Basic.cs`
  - `src/Plumix/Widgets/ConstraintsTransformBox.cs`
  - `src/Plumix/Rendering/Debug.cs` (`RenderingDebug`: the debug paint/print/profile flags and the
    kill switches the layer and clip render objects read)
  - `src/Plumix/Rendering/DebugOverflowIndicator.cs`
  - `src/Plumix/Rendering/Baseline.cs`
  - `src/Plumix/Widgets/Baseline.cs`
  - `src/Plumix/Widgets/Intrinsic.cs`
  - `src/Plumix/Widgets/LayoutBuilder.cs`
  - `src/Plumix/Widgets/OrientationBuilder.cs`
  - `src/Plumix/Widgets/SliverLayoutBuilder.cs`
  - `src/Plumix/Widgets/SafeArea.cs`
  - `src/Plumix/Widgets/SliverFill.cs`
  - `src/Plumix/Rendering/SliverFill.cs`
  - `src/Plumix/Widgets/Placeholder.cs`
  - `src/Plumix/Widgets/GridPaper.cs`
  - `src/Plumix/Widgets/Clip.cs`
  - `src/Plumix/Widgets/PhysicalModel.cs`
  - `src/Plumix/Rendering/CustomClip.cs`
  - `src/Plumix/Rendering/PhysicalModel.cs`
  - `src/Plumix/Widgets/Flow.cs`
  - `src/Plumix/Widgets/RepaintBoundary.cs`
  - `src/Plumix/Rendering/Flow.cs`
  - `src/Plumix/Rendering/RepaintBoundary.cs`
  - `src/Plumix/Widgets/CompositedTransform.cs`
  - `src/Plumix/Rendering/CompositedTransform.cs`
  - `src/Plumix/Widgets/AnnotatedRegion.cs`
  - `src/Plumix/Rendering/AnnotatedRegion.cs`
  - `src/Plumix/Rendering/Layer.cs`
  - `src/Plumix/Widgets/CustomMultiChildLayout.cs`
  - `src/Plumix/Rendering/CustomMultiChildLayout.cs`
  - `src/Plumix/Widgets/Table.cs`
  - `src/Plumix/Rendering/Table.cs`
  - `src/Plumix/Widgets/NavigationToolbar.cs`
  - `src/Plumix/Widgets/Dismissible.cs`
  - `src/Plumix/Widgets/SizeChangedLayoutNotifier.cs`
  - `src/Plumix/Rendering/SizeChangedLayoutNotifier.cs`
  - `src/Plumix/UI/Path.cs`, `PathMetrics.cs` (native curves/boolean contours/perspective and snapshot measurements)
  - `src/Plumix/UI/Canvas.cs`
  - `src/Plumix/Painting/ClipContext.cs`
  - `src/Plumix/Rendering/Layer.cs`
  - `src/Plumix/Rendering/Object.PaintingContext.cs`
  - `src/Plumix/UI/Compositing.cs` (dart:ui `SceneBuilder`/`Scene`/`EngineLayer`)
  - `src/Plumix/UI/FlowLayers.cs` (engine-side retained layers, as data); `src/Plumix.Avalonia/SceneRasterizer.cs`,
    `FlowLayerPainter.cs` (what hosts draw)
  - `src/Plumix/UI/TextureRegistry.cs`, `src/Plumix.Avalonia/FrameStopwatch.cs` (texture and performance-overlay engine)
  - `src/Plumix/Rendering/Texture.cs`, `src/Plumix/Rendering/PerformanceOverlay.cs`
  - `src/Plumix/UI/PlatformViews.cs`, `src/Plumix/Rendering/PlatformView.cs`, `src/Plumix/Widgets/PlatformView.cs`
    (platform views: controllers/channel, render objects, `AndroidView`/`UiKitView`/`PlatformViewLink`)
- Primary Tests:
  - `src/Plumix.Tests/BasicWidgetProxyTests.cs`
  - `src/Plumix.Tests/PathDartParityTests.cs`
  - `src/Plumix.Tests/IntrinsicQueryParityTests.cs`
  - `src/Plumix.Tests/RenderingParityTests.cs`
  - `src/Plumix.Tests/UnconstrainedLimitedBoxTests.cs`
  - `src/Plumix.Tests/BaselineTests.cs`
  - `src/Plumix.Tests/IntrinsicWidgetsTests.cs`
  - `src/Plumix.Tests/LayoutBuilderTests.cs`
  - `src/Plumix.Tests/SliverFillTests.cs`
  - `src/Plumix.Tests/DebugPaintingWidgetsTests.cs`
  - `src/Plumix.Tests/ClipWidgetsTests.cs`
  - `src/Plumix.Tests/FlowRepaintBoundaryTests.cs`
  - `src/Plumix.Tests/CompositedTransformTests.cs`
  - `src/Plumix.Tests/AnnotatedRegionTests.cs`
  - `src/Plumix.Tests/CustomMultiChildLayoutTests.cs`
  - `src/Plumix.Tests/DirectionalPositionedTableCellTests.cs`
  - `src/Plumix.Tests/DismissibleSizeChangedLayoutTests.cs`
  - `src/Plumix.Tests/CompositingLayerTests.cs`
  - `src/Plumix.Tests/LayerV2Tests.cs`
  - `src/Plumix.Tests/LayerTreeTests.cs`
  - `src/Plumix.Tests/SceneBuilderTests.cs`
  - `src/Plumix.Tests/SceneRasterizerTests.cs` (pixel tests; `RasterBackend.cs` installs Skia for the test assembly)
  - `src/Plumix.Tests/TexturePerformanceOverlayTests.cs`
  - `src/Plumix.Tests/PlatformViews*Tests.cs`, `PlatformView*Tests.cs`, `RenderPlatformViewTests.cs`
    (fakes in `FakePlatformViews.cs`)

### Core Animation and Transitions

- Goal: Flutter-shaped animation values, controller status, transition widgets, and implicit replacement motion.
- Read First:
  - `src/Plumix/Animation.cs`
  - `src/Plumix/AnimationController.cs`
  - `src/Plumix/Curves.cs`, `src/Plumix/Tween.cs`, `src/Plumix/TweenSequence.cs`
  - `src/Plumix/Widgets/TickerProvider.cs`
  - `src/Plumix/Widgets/Transitions.cs`
  - `src/Plumix/Rendering/Decoration.cs`
  - `src/Plumix/Widgets/Basic.cs`
  - `src/Plumix/Widgets/AnimatedSwitcher.cs`
  - `src/Plumix/Widgets/AnimatedSize.cs`
  - `src/Plumix/Widgets/ImplicitAnimations.cs`
  - `src/Plumix/Widgets/ValueListenableBuilder.cs`
  - `src/Plumix/Widgets/TweenAnimationBuilder.cs`
  - `src/Plumix/Widgets/DualTransitionBuilder.cs`
  - `src/Plumix/Widgets/RepeatingAnimationBuilder.cs`
  - `src/Plumix/Widgets/Async.cs`
- Primary Tests:
  - `src/Plumix.Tests/BuilderWidgetsTests.cs`
  - `src/Plumix.Tests/AsyncBuilderTests.cs`
  - `src/Plumix.Tests/AnimatedSwitcherTests.cs`
  - `src/Plumix.Tests/ImplicitAnimationsTests.cs`
  - `src/Plumix.Tests/ImplicitAnimationsDartParityTests.cs`
  - `src/Plumix.Tests/ImplicitAnimationsWidgetsDartParityTests.cs`
  - `src/Plumix.Tests/TickerProviderTickerModeTests.cs`
  - `src/Plumix.Tests/TransitionsTests.cs`
  - `src/Plumix.Tests/SliverOpacityTests.cs`

### Images and Decoration Paint

- Goal: Flutter-like image resolution, caching, stream lifetime, and decoration paint geometry.
- Read First:
  - `src/Plumix/Rendering/Gradient.cs`, `src/Plumix/UI/GradientShader.cs`, `src/Plumix.Avalonia/ShaderDrawing.cs`
    (painting gradients, full shader matrices and native Skia gradient draws; covered by `GradientTests.cs`
    and `GradientShaderTests.cs`, including decoration, mask, blur, alpha and gallery rendering)
  - `src/Plumix/UI/RuntimeFragmentShader.cs`, `NativeShader.cs` (internal float scalar/vector SkSL
    adapter and per-draw uniform snapshots; `InkSparkle` uses the shared Skia drawing path;
    regenerate its shader and independent Flutter pixel oracle with `scripts/generate_ink_sparkle_shader.py`)
  - `src/Plumix/Rendering/ImageProvider.cs`
  - `src/Plumix/Rendering/ImageStream.cs`
  - `src/Plumix/Rendering/ImageCache.cs`
  - `src/Plumix/Rendering/DecorationImage.cs`
  - `src/Plumix/Rendering/Image.cs`
  - `src/Plumix/Widgets/Image.cs`
  - `src/Plumix/Widgets/FadeInImage.cs`
  - `src/Plumix/Widgets/ImageIcon.cs`
  - `src/Plumix/Widgets/ColorFiltered.cs`
  - `src/Plumix/Widgets/ImageFiltered.cs`
  - `src/Plumix/Widgets/ShaderMask.cs`
  - `src/Plumix/Widgets/BackdropFilter.cs`
  - `src/Plumix/Rendering/ImageFilter.cs`
  - `src/Plumix/Rendering/ImageFilterConfig.cs`
  - `src/Plumix/Rendering/Filter.RenderBox.cs`
  - `src/Plumix.Avalonia/FilterLayerRasterizer.cs`
  - `src/Plumix/Rendering/Proxy.DecoratedBox.cs`
- Primary Tests:
  - `src/Plumix.Tests/ImageProviderDecorationTests.cs`
  - `src/Plumix.Tests/ImageWidgetTests.cs`
  - `src/Plumix.Tests/FilterWidgetsTests.cs`

### Gestures and Input

- Goal: pointer dispatch, hit testing, arena resolution, recognizer callbacks, mouse tracking.
- Read First:
  - `src/Plumix/UI/PointerEvents.cs`
  - `src/Plumix/Gestures/GestureBinding.cs`
  - `src/Plumix/RendererBinding.cs` (view-aware mouse hit testing and post-frame rechecks)
  - `src/Plumix/Rendering/MouseTracker.cs` (enter/exit diffing and cursor selection)
  - `src/Plumix/UI/MouseCursor.cs`
  - `src/Plumix/Widgets/MouseRegion.cs`
  - `src/Plumix/Gestures/GestureArena.cs`
  - `src/Plumix/Widgets/GestureDetector.cs`, `Listener.cs`
  - `src/Plumix/Widgets/DragTarget.cs`
  - `src/Plumix/Widgets/DragBoundary.cs`
  - `src/Plumix/Widgets/Overlay.cs`
  - `src/Plumix/Rendering/Overlay.cs`
  - `src/Plumix/Widgets/TapRegion.cs`
  - `src/Plumix/Rendering/TapRegion.cs`
  - `src/Plumix/Widgets/MetaData.cs`
  - `src/Plumix/Rendering/Object.HitTest.cs`
  - `src/Plumix/Widgets/InteractiveViewer.cs` (pan/zoom over `GestureDetector`'s scale recognizer and
    pointer signals; boundary math on vector_math's `Quad` in `UI/Matrix4.cs`)
- Primary Tests:
  - `src/Plumix.Tests/GesturePipelineTests.cs`
  - `src/Plumix.Tests/InteractiveViewerDartParityTests.cs`
  - `src/Plumix.Tests/MouseTrackerTests.cs`
  - `src/Plumix.Tests/MouseRegionTests.cs`
  - `src/Plumix.Tests/DragTargetTests.cs`
  - `src/Plumix.Tests/TapRegionTests.cs`

### Platform Channels

- Read First: `src/Plumix/UI/BinaryMessenger.cs` (services binding and default messenger),
  `PlatformChannel.cs` (basic/method/event channels), `ChannelBuffers.cs` (engine inbound queues and
  control protocol), `PlatformChannelProfiling.cs` (traffic statistics and timeline), and
  `PlatformDispatcher.cs` (engine message ingress/egress).
- Primary Tests: `PlatformChannelTests.cs`, `ChannelBuffersDartParityTests.cs`,
  `PlatformChannelProfilingDartParityTests.cs`, `ServicesChannelsDartParityTests.cs`, `MessageCodecsTests.cs`.
- The default messenger buffers inbound messages; `HandlePlatformMessage` completes when queued,
  before any delayed handler reply. `PlatformBinaryMessenger` is the explicit synchronous custom
  messenger. A newly registered default listener drains through framework microtasks, even if empty.

### Focus, Keyboard, Actions, and Shortcuts

- Goal: focus ownership/traversal, host key dispatch, focused keyboard listeners, intent/action routing, shortcuts,
  and focus semantics.
- Read First:
  - `src/Plumix/Widgets/Focus.cs` (the `FocusNode` tree, `FocusAttachment`, `FocusManager`)
  - `src/Plumix/Widgets/Focus.HighlightModeManager.cs` (highlight mode, key-message routing)
  - `src/Plumix/Widgets/FocusScope.cs` (the `Focus`/`FocusScope` widget pair, `ExcludeFocus`)
  - `src/Plumix/Widgets/FocusTraversal.cs` (policies, `FocusOrder`, `FocusTraversalGroup`, traversal intents)
  - `src/Plumix/Widgets/KeyboardListener.cs`
  - `src/Plumix/Widgets/Actions.cs`
  - `src/Plumix/Widgets/Shortcuts.cs`
  - `src/Plumix/UI/KeyboardKey.cs` + `KeyboardKey.g.cs` (logical/physical key identities)
  - `src/Plumix/UI/HardwareKeyboard.cs`, `KeyEventManager.cs` (`flutter/keyevent` and key data → `KeyEvent`s)
  - `src/Plumix/UI/RawKeyboard.cs` + `RawKeyboard<Platform>.cs` (deprecated raw events, per-platform payloads),
    `KeyboardMaps.g.cs` (`scripts/generate_keyboard_maps.py`)
  - `src/Plumix.Avalonia/HostKeyEventMessage.cs` (host: Avalonia key event → the platform's raw key message)
- Primary Tests:
  - `src/Plumix.Tests/FocusTests.cs`
  - `src/Plumix.Tests/FocusScopeTests.cs`
  - `src/Plumix.Tests/FocusTraversalTests.cs`
  - `src/Plumix.Tests/KeyboardListenerTests.cs`
  - `src/Plumix.Tests/ActionsShortcutsTests.cs`
  - `src/Plumix.Tests/FocusableActionDetectorTests.cs`
  - `src/Plumix.Tests/FlutterHostInputTests.cs`

### Navigation

- Goal: route stack operations, named routes, declarative pages, observers, back handling, hero flights.
- Read First:
  - `src/Plumix/Widgets/Navigation.cs` (routes, `Navigator` widget, modal scope)
  - `src/Plumix/Widgets/Navigation.NavigatorState.cs` (history flush, imperative API, `_updatePages`)
  - `src/Plumix/Widgets/Navigation.RouteEntry.cs` (`RouteLifecycle`, `RouteEntry`, `Page`, `TransitionDelegate`)
  - `src/Plumix/Widgets/Navigation.Restoration.cs` (route restoration information and history property)
  - `src/Plumix/Widgets/Hero.cs`
  - `src/Sample/Plumix.Sample/Demos/General/NavigatorDemoPage.cs`
  - `src/Sample/Plumix.Sample/SampleGalleryScreen.cs`
- Primary Tests:
  - `src/Plumix.Tests/NavigationTests.cs`
  - `src/Plumix.Tests/NavigatorPagesTests.cs`
  - `src/Plumix.Tests/ModalRouteAspectTests.cs`
  - `src/Plumix.Tests/HeroNavigatorTests.cs`

### Scroll and Slivers

- Goal: scroll activities, viewport behavior, sliver child lifecycle, keep-alive.
- Read First:
  - `src/Plumix/Widgets/Scroll.cs`
  - `src/Plumix/Widgets/ScrollContext.cs` (`IScrollContext`: the contract `ScrollableState` gives its `ScrollPosition` — vsync, axis, DPR, notification/storage contexts, `SetIgnorePointer`/`SetCanDrag`/`SetSemanticsActions`/`SaveOffset`; `Rendering/Scroll.cs` holds `ScrollPosition`/activities)
  - `src/Plumix/Widgets/ListWheelScrollView.cs` (list wheel: delegates, `FixedExtentScrollController`/physics, `ListWheelElement`)
  - `src/Plumix/Rendering/ListWheelViewport.cs` (`RenderListWheelViewport`: cylindrical layout/paint/hit test)
  - `src/Plumix/Widgets/Notifications.cs`
  - `src/Plumix/Widgets/ScrollNotificationObserver.cs`
  - `src/Plumix/Widgets/ScrollConfiguration.cs`
  - `src/Plumix/Gestures/VelocityTracker.cs`
  - `src/Plumix/Gestures/LeastSquaresSolver.cs`
  - `src/Plumix/Widgets/OverscrollIndicator.cs`
  - `src/Plumix.Material/MaterialScrollBehavior.cs`
  - `src/Plumix/Widgets/PageStorage.cs`
  - `src/Plumix/Widgets/SharedAppData.cs`
  - `src/Plumix/Rendering/Scroll.cs`
  - `src/Plumix/Rendering/Viewport.RenderViewport.cs`
  - `src/Plumix/Rendering/Viewport.Reveal.cs`
  - `src/Plumix/Rendering/Sliver.cs`
  - `src/Plumix/Rendering/SliverList.cs`, `src/Plumix/Rendering/SliverGrid.cs`
  - `src/Plumix/Rendering/SliverPersistentHeader.cs`, `src/Plumix/Widgets/SliverPersistentHeader.cs` (persistent headers)
  - `src/Plumix/Widgets/SliverResizingHeader.cs`, `SliverFloatingHeader.cs`, `PinnedHeaderSliver.cs` (widget-layer headers)
  - `src/Plumix/Widgets/DecoratedSliver.cs`
  - `src/Plumix/Rendering/DecoratedSliver.cs`
  - `src/Plumix/Widgets/SliverGroup.cs`
  - `src/Plumix/Rendering/SliverGroup.cs`
  - `src/Plumix/Widgets/DraggableScrollableSheet.cs`
  - `src/Plumix/Rendering/TwoDimensionalViewport.cs` (`ChildVicinity`, `TwoDimensionalViewportParentData`, `ITwoDimensionalChildManager`, `RenderTwoDimensionalViewport`: the lazy 2D child lifecycle, paint offsets and reveal protocol)
  - `src/Plumix/Widgets/TwoDimensionalViewport.cs` (the widget and its element, which is the child manager)
  - `src/Plumix/Widgets/TwoDimensionalScrollable.cs` (`DiagonalDragBehavior` and the nested vertical-outer/horizontal-inner scrollable pair)
  - `src/Plumix/Widgets/TwoDimensionalScrollView.cs`
- Primary Tests:
  - `src/Plumix.Tests/ScrollPipelineTests.cs`
  - `src/Plumix.Tests/ListWheelScrollViewTests.cs`
  - `src/Plumix.Tests/ViewportRevealTests.cs`
  - `src/Plumix.Tests/ScrollInfrastructureTests.cs`
  - `src/Plumix.Tests/ScrollBehaviorParityTests.cs`
  - `src/Plumix.Tests/ScrollNotificationObserverTests.cs`
  - `src/Plumix.Tests/OverscrollIndicatorTests.cs`
  - `src/Plumix.Tests/StateStorageWidgetsTests.cs`
  - `src/Plumix.Tests/MaterialScrollbarTests.cs`
  - `src/Plumix.Tests/MaterialSliverAppBarTests.cs`
  - `src/Plumix.Tests/DraggableScrollableSheetTests.cs`
  - `src/Plumix.Tests/DecoratedPinnedSliverTests.cs`
  - `src/Plumix.Tests/TwoDimensionalViewportTests.cs`
  - `src/Plumix.Tests/TwoDimensionalScrollViewTests.cs`
  - `src/Plumix.Tests/SliverGroupTests.cs`
  - `src/Plumix.Tests/SliverHeaderTests.cs`
  - `src/Plumix.Tests/SliverProtocolTests.cs`
- Note:
  - `Scroll.cs` and `Sliver.cs` are large. Enter through tests first.

### Semantics

- Goal: semantics tree generation, action dispatch, merge/split behavior.
- Read First:
  - `src/Plumix/Rendering/Semantics.cs`
  - `src/Plumix/Rendering/Object.RenderObjectSemantics.cs`
  - `src/Plumix/Rendering/SemanticsConfigurationProvider.cs`
  - `src/Plumix/Widgets/Semantics.cs`
  - `src/Plumix/Widgets/MetaData.cs`
  - `src/Plumix/Rendering/Proxy.Semantics.cs`
  - `src/Plumix/Widgets/ModalBarrier.cs`
- Primary Tests:
  - `src/Plumix.Tests/SemanticsTreeTests.cs`
  - `src/Plumix.Tests/MetaDataIndexedSemanticsTests.cs`
  - `src/Plumix.Tests/ModalBarrierTests.cs`

### Platform Accessibility Bridges

- Goal: expose a host's semantics tree to the platform's assistive technologies (the engine's
  accessibility bridges).
- Read First:
  - `src/Plumix/Accessibility/AccessibilityBridge.cs` (tree mirror, events, actions, `flutter/accessibility`)
  - `src/Plumix/Accessibility/AccessibilityNode.cs` (desktop role ladder, states, bounds)
  - `src/Plumix.Avalonia/Accessibility/SemanticsAutomationPeers.cs` (Avalonia peers: Windows, macOS, Linux)
  - `src/Plumix/Accessibility/IOSAccessibility.cs` + `src/Plumix.iOS/IosAccessibilityBridge.cs`
  - `src/Plumix/Accessibility/WebSemantics.cs` + `src/Sample/Plumix.Browser/BrowserAccessibilityBridge.cs`,
    `wwwroot/plumix-semantics.js`
- Primary Tests:
  - `src/Plumix.Tests/AccessibilityBridgeTests.cs`
  - `src/Plumix.Tests/SemanticsAutomationPeerTests.cs`
  - `src/Plumix.Tests/IOSAccessibilityTests.cs`
  - `src/Plumix.Tests/WebSemanticsTests.cs`

### Sample and Dart Parity

- Goal: keep sample feature/route/module parity between C# and Dart samples.
- Read First:
  - `src/Sample/Plumix.Sample/SampleGalleryScreen.cs`
  - `dart_sample/lib/sample_gallery_screen.dart`
  - `docs/ai/PARITY_MATRIX.md`

## Large File Hotspots

Open these only when task scope explicitly requires them:

- `src/Plumix/Rendering/Sliver.cs`
- `src/Plumix/Widgets/Scroll.cs`
- `src/Plumix/Widgets/Navigation.cs`
- `src/Plumix/Widgets/Framework.Element.cs`
- `src/Plumix.Tests/SemanticsTreeTests.cs`
