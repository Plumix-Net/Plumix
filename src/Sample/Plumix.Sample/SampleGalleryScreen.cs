using System;
using System.Collections.Generic;
using System.Linq;
using Plumix.Cupertino;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.Widgets;

// Dart parity source (reference): dart_sample/lib/sample_gallery_screen.dart; dart_sample/lib/sample_routes.dart (exact sample parity)

namespace Plumix;

internal static class SampleNavigationObservers
{
    public static RouteObserver<PageRoute> PageRoutes { get; } = new();
}

internal static class SampleRoutes
{
    public const string Menu = "/";
    public const string Counter = "/counter";
    public const string BlocCounter = "/bloc-counter";
    public const string Navigator = "/navigator";
    public const string Hero = "/hero";
    public const string NavigatorPages = "/navigator-pages";
    public const string Router = "/router";
    public const string PlatformMenuBar = "/platform-menu-bar";
    public const string Windowing = "/windowing";
    public const string Restoration = "/restoration";
    public const string NavigatorDetails = "/navigator/details";
    public const string ListViewSeparated = "/list-separated";
    public const string ListViewFixedExtent = "/list-fixed-extent";
    public const string ScrollPhysics = "/scroll-physics";
    public const string EnsureVisible = "/ensure-visible";
    public const string ListViewReverse = "/list-reverse";
    public const string CenterViewport = "/center-viewport";
    public const string TwoDimensionalScrollView = "/two-dimensional-scroll-view";
    public const string CustomElement = "/custom-element";
    public const string PageView = "/page-view";
    public const string ListWheelScrollView = "/list-wheel-scroll-view";
    public const string GridView = "/grid-view";
    public const string CustomSlivers = "/custom-slivers";
    public const string NestedScrollView = "/nested-scroll-view";
    public const string Scrollbar = "/scrollbar";
    public const string DraggableScrollableSheet = "/draggable-scrollable-sheet";
    public const string EditableText = "/editable-text";
    public const string AutofillGroup = "/autofill-group";
    public const string MaterialButtons = "/material-buttons";
    public const string AnimatedIcon = "/animated-icon";
    public const string Tabs = "/tabs";
    public const string InkResponse = "/ink-response";
    public const string DatePicker = "/date-picker";
    public const string ActionButtons = "/action-buttons";
    public const string Drawer = "/drawer";
    public const string ScaffoldSlots = "/scaffold-slots";
    public const string DrawerHeaders = "/drawer-headers";
    public const string Divider = "/divider";
    public const string MaterialSwitch = "/material-switch";
    public const string BadgeTooltip = "/badge-tooltip";
    public const string Magnifier = "/magnifier";
    public const string SelectionHandles = "/selection-handles";
    public const string CircleAvatar = "/circle-avatar";
    public const string NavigationSurfaces = "/navigation-surfaces";
    public const string NavigationDrawer = "/navigation-drawer";
    public const string SegmentedButtons = "/segmented-buttons";
    public const string Banner = "/banner";
    public const string SnackBar = "/snack-bar";
    public const string BottomSheet = "/bottom-sheet";
    public const string BottomNavigationBar = "/bottom-navigation-bar";
    public const string SliverAppBar = "/sliver-app-bar";
    public const string TextField = "/text-field";
    public const string Dialog = "/dialog";
    public const string PopupMenu = "/popup-menu";
    public const string Dropdown = "/dropdown";
    public const string Search = "/search";
    public const string Autocomplete = "/autocomplete";
    public const string Selection = "/selection";
    public const string DesktopTextSelectionToolbar = "/desktop-text-selection-toolbar";
    public const string Chips = "/chips";
    public const string LinearProgressIndicator = "/linear-progress-indicator";
    public const string CircularProgressIndicator = "/circular-progress-indicator";
    public const string LoadingIndicator = "/loading-indicator";
    public const string RefreshIndicator = "/refresh-indicator";
    public const string BarControls = "/bar-controls";
    public const string DataTable = "/data-table";
    public const string Slider = "/slider";
    public const string RangeSlider = "/range-slider";
    public const string Card = "/card";
    public const string Carousel = "/carousel";
    public const string ReorderableList = "/reorderable-list";
    public const string AnimatedList = "/animated-list";
    public const string AnimatedGrid = "/animated-grid";
    public const string GridTile = "/grid-tile";
    public const string ListTile = "/list-tile";
    public const string CheckboxListTile = "/checkbox-list-tile";
    public const string RadioListTile = "/radio-list-tile";
    public const string SwitchListTile = "/switch-list-tile";
    public const string RadioExpansionTile = "/radio-expansion-tile";
    public const string ExpansionPanel = "/expansion-panel";
    public const string Stepper = "/stepper";
    public const string About = "/about";
    public const string FloatingActionButton = "/floating-action-button";
    public const string Checkbox = "/checkbox";
    public const string Switch = "/switch";
    public const string Radio = "/radio";
    public const string AppBarLeadingWidth = "/appbar-leading-width";
    public const string AppBarActionsPadding = "/appbar-actions-padding";
    public const string AppBarIconTheme = "/appbar-icon-theme";
    public const string AppBarTextStyles = "/appbar-text-styles";
    public const string ColorPalette = "/color-palette";
    public const string VisualDensity = "/visual-density";
    public const string MaterialIcons = "/material-icons";
    public const string MaterialLocalizations = "/material-localizations";
    public const string CupertinoApp = "/cupertino-app";
    public const string CupertinoIcons = "/cupertino-icons";
    public const string CupertinoFocusHalo = "/cupertino-focus-halo";
    public const string CupertinoLocalizations = "/cupertino-localizations";
    public const string CupertinoTabBar = "/cupertino-tab-bar";
    public const string CupertinoListSection = "/cupertino-list-section";
    public const string CupertinoExpansionTile = "/cupertino-expansion-tile";
    public const string CupertinoTextSelectionControls = "/cupertino-text-selection-controls";
    public const string CupertinoTextField = "/cupertino-text-field";
    public const string CupertinoSearchTextField = "/cupertino-search-text-field";
    public const string CupertinoSegmentedControl = "/cupertino-segmented-control";
    public const string CupertinoContextMenu = "/cupertino-context-menu";
    public const string CupertinoMenuAnchor = "/cupertino-menu-anchor";
    public const string CupertinoTheme = "/cupertino-theme";
    public const string CupertinoPageScaffold = "/cupertino-page-scaffold";
    public const string CupertinoNavBar = "/cupertino-nav-bar";
    public const string CupertinoPicker = "/cupertino-picker";
    public const string CupertinoActivityIndicator = "/cupertino-activity-indicator";
    public const string CupertinoButton = "/cupertino-button";
    public const string CupertinoRadio = "/cupertino-radio";
    public const string CupertinoSlider = "/cupertino-slider";
    public const string CupertinoScrollbar = "/cupertino-scrollbar";
    public const string CupertinoRefresh = "/cupertino-refresh";
    public const string CupertinoRoute = "/cupertino-route";
    public const string CupertinoActionSheet = "/cupertino-action-sheet";
    public const string CupertinoMagnifier = "/cupertino-magnifier";
    public const string ProxyWidgets = "/proxy-widgets";
    public const string Align = "/align";
    public const string Stack = "/stack";
    public const string DecoratedBox = "/decorated-box";
    public const string Gradients = "/gradients";
    public const string ShapeBorders = "/shape-borders";
    public const string Container = "/container";
    public const string AspectRatio = "/aspect-ratio";
    public const string Flex = "/flex";
    public const string FractionallySizedBox = "/fractionally-sized-box";
    public const string FittedBox = "/fitted-box";
    public const string UnconstrainedLimitedBox = "/unconstrained-limited-box";
    public const string OverflowBox = "/overflow-box";
    public const string OverflowIndicator = "/overflow-indicator";
    public const string Offstage = "/offstage";
    public const string Baseline = "/baseline";
    public const string SafeArea = "/safe-area";
    public const string RichText = "/rich-text";
    public const string IntrinsicWidgets = "/intrinsic-widgets";
    public const string LayoutBuilder = "/layout-builder";
    public const string KeyboardListener = "/keyboard-listener";
    public const string FocusTraversal = "/focus-traversal";

    public const string TrackpadPanZoom = "/trackpad-pan-zoom";
    public const string MouseRegion = "/mouse-region";
    public const string DebugPainting = "/debug-painting";
    public const string RenderingDebugFlags = "/rendering-debug-flags";
    public const string WidgetInspector = "/widget-inspector";
    public const string SceneCompositing = "/scene-compositing";
    public const string PlatformViewLink = "/platform-view-link";
    public const string Flow = "/flow";
    public const string Transform = "/transform";
    public const string InteractiveViewer = "/interactive-viewer";
    public const string TreeSliver = "/tree-sliver";
    public const string CompositedTransform = "/composited-transform";
    public const string SystemChrome = "/system-chrome";
    public const string Image = "/image";
    public const string CustomMultiChildLayout = "/custom-multi-child-layout";
    public const string DismissibleSizeChangedLayout = "/dismissible-size-changed-layout";
    public const string StateStorage = "/state-storage";
    public const string NavigationPop = "/navigation-pop";
    public const string AsyncBuilders = "/async-builders";
    public const string StatefulBuilderLookupBoundary = "/stateful-builder-lookup-boundary";
    public const string DragTarget = "/drag-target";

    public const string GestureRecognizers = "/gesture-recognizers";
    public const string LifecycleUtilities = "/lifecycle-utilities";
}

internal readonly record struct SampleRouteDefinition(
    string RouteName,
    string Title,
    string Subtitle,
    Func<Widget> Builder);

internal readonly record struct SampleMenuTabDefinition(
    string Label,
    string Description,
    IconData Icon,
    IconData ActiveIcon,
    IReadOnlyList<SampleRouteDefinition> Pages);

internal sealed class SampleGalleryScreen : StatelessWidget
{
    private static readonly IReadOnlyList<SampleRouteDefinition> MaterialDemoPages =
    [
        new(
            SampleRoutes.AnimatedIcon,
            "AnimatedIcon + AnimatedIcons",
            "complete generated vector catalog + progress/RTL/theme probes",
            () => new AnimatedIconDemoPage()),
        new(
            SampleRoutes.ActionButtons,
            "Material action buttons",
            "back/close/drawer/end-drawer + ActionIconTheme",
            () => new ActionButtonsDemoPage()),
        new(SampleRoutes.MaterialButtons, "Material buttons", "TextButton + ElevatedButton + OutlinedButton + FilledButton", () => new MaterialButtonsDemoPage()),
        new(SampleRoutes.Tabs, "TabBar + TabBarView", "controller + indicator + scrollable tabs + swipe pages", () => new TabsDemoPage()),
        new(SampleRoutes.InkResponse, "InkResponse + InkWell", "circle/rectangle ink + gestures + overlay states", () => new InkResponseDemoPage()),
        new(SampleRoutes.DatePicker, "Date/time picker family", "day/year/time/range selection + input modes + M2/M3 themes", () => new DatePickerDemoPage()),
        new(SampleRoutes.Drawer, "Drawer", "scaffold drawer/endDrawer + theme/widget precedence probes", () => new DrawerDemoPage()),
        new(
            SampleRoutes.ScaffoldSlots,
            "Scaffold slots",
            "persistent footer + extendBody padding + drawer paint order",
            () => new ScaffoldSlotsDemoPage()),
        new(SampleRoutes.DrawerHeaders, "Drawer headers", "DrawerHeader + UserAccountsDrawerHeader", () => new DrawerHeadersDemoPage()),
        new(SampleRoutes.Divider, "Divider", "horizontal/vertical divider + theme/widget precedence probes", () => new DividerDemoPage()),
        new(
            SampleRoutes.MaterialSwitch,
            "Switch",
            "M2/M3 tokens + thumb icons + track outline + Switch.adaptive",
            () => new MaterialSwitchDemoPage()),
        new(SampleRoutes.BadgeTooltip, "Badge + Tooltip", "count/small badges + hover/long-press tooltip theming", () => new BadgeTooltipDemoPage()),
        new(
            SampleRoutes.Magnifier,
            "RawMagnifier + Magnifier",
            "backdrop zoom + focal offsets + Material lens styling",
            () => new MagnifierDemoPage()),
        new(
            SampleRoutes.SelectionHandles,
            "Selection handles",
            "SelectionOverlay handles + drag endpoints + collapsed handle",
            () => new SelectionHandlesDemoPage()),
        new(SampleRoutes.CircleAvatar, "CircleAvatar", "initials + image layers + animated radius + fallback", () => new CircleAvatarDemoPage()),
        new(SampleRoutes.NavigationSurfaces, "NavigationBar + NavigationRail", "horizontal/vertical Material navigation + labels/themes", () => new NavigationSurfacesDemoPage()),
        new(SampleRoutes.NavigationDrawer, "NavigationDrawer", "destinations + custom children + selection/theme probes", () => new NavigationDrawerDemoPage()),
        new(SampleRoutes.SegmentedButtons, "ToggleButtons + SegmentedButton", "legacy/M3 segmented selection + themes/states", () => new SegmentedButtonsDemoPage()),
        new(SampleRoutes.Banner, "Banner + MaterialBanner", "diagonal ribbon + persistent actions/theme/overflow probes", () => new BannerDemoPage()),
        new(SampleRoutes.SnackBar, "SnackBar + SnackBarAction", "messenger queue + action/close/overflow probes", () => new SnackBarDemoPage()),
        new(SampleRoutes.BottomSheet, "BottomSheet + ModalBottomSheet", "persistent controller + modal route/drag/theme probes", () => new BottomSheetDemoPage()),
        new(
            SampleRoutes.BottomNavigationBar,
            "BottomNavigationBar",
            "fixed/shifting + landscape layouts + label/color/theme probes",
            () => new BottomNavigationBarDemoPage()),
        new(SampleRoutes.SliverAppBar, "SliverAppBar + FlexibleSpaceBar", "collapse/parallax + pinned/floating/snap + M3 variants", () => new SliverAppBarDemoPage()),
        new(SampleRoutes.TextField, "InputDecorator + TextField", "labels/borders/supporting text + editable states", () => new TextFieldDemoPage()),
        new(SampleRoutes.Dialog, "Dialog family", "modal route + alert/simple/result/scrollable/theme probes", () => new DialogDemoPage()),
        new(SampleRoutes.PopupMenu, "PopupMenuButton + PopupMenuItem", "anchor + selection/cancel/keyboard/theme probes", () => new PopupMenuDemoPage()),
        new(SampleRoutes.Dropdown, "Dropdown controls", "button/menu + form/filter/search/keyboard/route probes", () => new DropdownDemoPage()),
        new(SampleRoutes.Search, "SearchBar + SearchAnchor", "controller-backed search view + suggestions + theme probes", () => new SearchDemoPage()),
        new(SampleRoutes.Autocomplete, "Autocomplete + RawAutocomplete", "Material defaults + custom options + keyboard/open-direction probes", () => new AutocompleteDemoPage()),
        new(
            SampleRoutes.Selection,
            "SelectableText + SelectionArea",
            "single/subtree selection + keyboard/copy/theme probes",
            () => new SelectionDemoPage()),
        new(
            SampleRoutes.DesktopTextSelectionToolbar,
            "Text selection toolbars",
            "Android overflow paging + anchored desktop action styling",
            () => new DesktopTextSelectionToolbarDemoPage()),
        new(SampleRoutes.Chips, "Material chips", "action/choice/filter/input + selection/deletion/theme probes", () => new ChipsDemoPage()),
        new(SampleRoutes.LinearProgressIndicator, "LinearProgressIndicator", "determinate/indeterminate + M2/M3 + theme/widget/RTL probes", () => new LinearProgressIndicatorDemoPage()),
        new(SampleRoutes.CircularProgressIndicator, "CircularProgressIndicator", "determinate/indeterminate + M2/M3 + theme/widget probes", () => new CircularProgressIndicatorDemoPage()),
        new(
            SampleRoutes.LoadingIndicator,
            "LoadingIndicator",
            "default/contained + determinate/indeterminate + polygons + pull-to-refresh",
            () => new LoadingIndicatorDemoPage()),
        new(SampleRoutes.RefreshIndicator, "RefreshIndicator + RefreshProgressIndicator", "pull-to-refresh lifecycle + adaptive/no-spinner/theme probes", () => new RefreshIndicatorDemoPage()),
        new(SampleRoutes.BarControls, "BottomAppBar + ButtonBar", "FAB notch + M2/M3 surface + legacy action overflow", () => new BarControlsDemoPage()),
        new(SampleRoutes.DataTable, "DataTable + PaginatedDataTable", "sorting + selection + themes + source-backed paging", () => new DataTableDemoPage()),
        new(SampleRoutes.Slider, "Slider", "continuous/discrete + drag/tap/keyboard + theme/widget colors", () => new SliderDemoPage()),
        new(SampleRoutes.RangeSlider, "RangeSlider", "two-thumb range + continuous/discrete + theme/widget colors", () => new RangeSliderDemoPage()),
        new(SampleRoutes.Card, "Card", "elevated/filled/outlined variants + theme/clip probes", () => new CardDemoPage()),
        new(SampleRoutes.Carousel, "CarouselView", "fixed/weighted item extents + snapping + theme", () => new CarouselDemoPage()),
        new(
            SampleRoutes.ReorderableList,
            "ReorderableListView",
            "desktop handles + custom handles + keyed reorder callbacks",
            () => new ReorderableListDemoPage()),
        new(SampleRoutes.GridTile, "GridTile + GridTileBar", "header/footer overlays + one/two-line bars + RTL", () => new GridTileDemoPage()),
        new(SampleRoutes.ListTile, "ListTile", "leading/title/subtitle/trailing + selected/dense/theme probes", () => new ListTileDemoPage()),
        new(
            SampleRoutes.CheckboxListTile,
            "CheckboxListTile",
            "whole-row toggle + tristate + affinity + scale + adaptive probes",
            () => new CheckboxListTileDemoPage()),
        new(
            SampleRoutes.RadioListTile,
            "RadioListTile",
            "RadioGroup + toggleable + platform affinity + scale probes",
            () => new RadioListTileDemoPage()),
        new(
            SampleRoutes.SwitchListTile,
            "SwitchListTile",
            "whole-row toggle + affinity + density + adaptive probes",
            () => new SwitchListTileDemoPage()),
        new(SampleRoutes.RadioExpansionTile, "RadioListTile + ExpansionTile", "RadioGroup + toggleable/adaptive + animated controller expansion", () => new RadioExpansionTileDemoPage()),
        new(SampleRoutes.ExpansionPanel, "ExpansionPanel + ExpansionPanelList", "controlled panels + radio accordion + animated material gaps", () => new ExpansionPanelDemoPage()),
        new(SampleRoutes.Stepper, "ExpandIcon + Stepper", "disclosure animation + vertical/horizontal step progress", () => new StepperDemoPage()),
        new(SampleRoutes.About, "AboutDialog + LicensePage", "metadata dialog + registry/package license navigation", () => new AboutDemoPage()),
        new(SampleRoutes.FloatingActionButton, "FloatingActionButton", "regular/small/large/extended + theme defaults", () => new FloatingActionButtonDemoPage()),
        new(SampleRoutes.AppBarLeadingWidth, "AppBar leadingWidth theme", "theme fallback + widget override runtime probe", () => new AppBarLeadingWidthDemoPage()),
        new(SampleRoutes.AppBarActionsPadding, "AppBar actionsPadding theme", "theme fallback + widget override runtime probe", () => new AppBarActionsPaddingDemoPage()),
        new(SampleRoutes.AppBarIconTheme, "AppBar icon themes", "iconTheme/actionsIconTheme precedence runtime probe", () => new AppBarIconThemeDemoPage()),
        new(SampleRoutes.AppBarTextStyles, "AppBar text styles", "title/toolbar text style precedence runtime probe", () => new AppBarTextStylesDemoPage()),
        new(
            SampleRoutes.MaterialIcons,
            "Icons",
            "full catalog: base/outlined/rounded/sharp variants + adaptive + directional glyphs",
            () => new MaterialIconsDemoPage()),
        new(
            SampleRoutes.ColorPalette,
            "Colors + primarySwatch",
            "MaterialColor shades + fromSwatch M2 scheme + swatch-derived theme colors",
            () => new ColorPaletteDemoPage()),
        new(
            SampleRoutes.VisualDensity,
            "VisualDensity",
            "density profiles + per-platform ThemeData defaults + constraint arithmetic",
            () => new VisualDensityDemoPage()),
        new(
            SampleRoutes.MaterialLocalizations,
            "Localizations",
            "global delegates: translated strings + locale date/time/number formats",
            () => new MaterialLocalizationsDemoPage()),
    ];

    private static readonly IReadOnlyList<SampleRouteDefinition> CupertinoDemoPages =
    [
        new(
            SampleRoutes.CupertinoApp,
            "Application shell",
            "theme + localization + selection + scroll + CupertinoPageRoute defaults",
            () => new CupertinoAppDemoPage()),
        new(
            SampleRoutes.CupertinoIcons,
            "Icons",
            "legacy + SF Symbols catalog, aliases, and directional glyphs",
            () => new CupertinoIconsDemoPage()),
        new(
            SampleRoutes.CupertinoFocusHalo,
            "Focus halo",
            "rectangular, rounded-rectangle, and rounded-superellipse descendant focus outlines",
            () => new CupertinoFocusHaloDemoPage()),
        new(
            SampleRoutes.CupertinoLocalizations,
            "Localizations",
            "global delegates: translated strings + locale date formats + text direction",
            () => new CupertinoLocalizationsDemoPage()),
        new(
            SampleRoutes.CupertinoTabBar,
            "Tab scaffold + bar",
            "lazy tab bodies + retained state + active icons + safe-area blur",
            () => new CupertinoTabBarDemoPage()),
        new(
            SampleRoutes.CupertinoListSection,
            "List + form sections",
            "edge-to-edge/inset groups + split rows + helper/error content",
            () => new CupertinoListSectionDemoPage()),
        new(
            SampleRoutes.CupertinoExpansionTile,
            "List + expansion tiles",
            "base/notched rows + async activation + fade/scroll expansion",
            () => new CupertinoExpansionTileDemoPage()),
        new(
            SampleRoutes.CupertinoTextSelectionControls,
            "Text selection controls",
            "line-height handles + macOS handle-free defaults",
            () => new CupertinoTextSelectionControlsDemoPage()),
        new(
            SampleRoutes.CupertinoTextField,
            "Text field",
            "rounded/borderless + validated form row + clear and disabled states",
            () => new CupertinoTextFieldDemoPage()),
        new(
            SampleRoutes.CupertinoSearchTextField,
            "Search text field",
            "localized placeholder + clear action + custom icons + disabled state",
            () => new CupertinoSearchTextFieldDemoPage()),
        new(
            SampleRoutes.CupertinoSegmentedControl,
            "Segmented control",
            "controlled selection + press animation + disabled/custom states",
            () => new CupertinoSegmentedControlDemoPage()),
        new(
            SampleRoutes.CupertinoContextMenu,
            "Context menu",
            "hold preview + action sheet + drag/fling dismissal",
            () => new CupertinoContextMenuDemoPage()),
        new(
            SampleRoutes.CupertinoMenuAnchor,
            "Menu anchor",
            "anchored overlay + leading/subtitle/trailing + swipe and long-press opening",
            () => new CupertinoMenuAnchorDemoPage()),
        new(SampleRoutes.Checkbox, "Checkbox", "bool/bool? values + tristate + tap-target policy", () => new CheckboxDemoPage()),
        new(SampleRoutes.Switch, "Switch", "on/off value + track/thumb theming + drag", () => new SwitchDemoPage()),
        new(SampleRoutes.Radio, "Radio", "group selection + toggleable + tap-target policy", () => new RadioDemoPage()),
        new(
            SampleRoutes.CupertinoRadio,
            "Radio (Cupertino)",
            "RadioGroup selection + toggleable + checkmark style + dark-mode painting",
            () => new CupertinoRadioDemoPage()),
        new(
            SampleRoutes.CupertinoSlider,
            "Slider (Cupertino)",
            "continuous/discrete values + min-max ranges + active/thumb colors + LTR/RTL drag",
            () => new CupertinoSliderDemoPage()),
        new(
            SampleRoutes.CupertinoScrollbar,
            "Scrollbar (Cupertino)",
            "fading thumb + press-and-hold resize + left rail orientation + dynamic thumb color",
            () => new CupertinoScrollbarDemoPage()),
        new(
            SampleRoutes.CupertinoTheme,
            "Theme + dynamic colors",
            "brightness/contrast/elevation resolution + CupertinoTextThemeData styles",
            () => new CupertinoThemeDemoPage()),
        new(
            SampleRoutes.CupertinoPageScaffold,
            "Page scaffold",
            "opaque/translucent bars + keyboard inset consumption",
            () => new CupertinoPageScaffoldDemoPage()),
        new(
            SampleRoutes.CupertinoNavBar,
            "Navigation bars",
            "large-title sliver + search + auto back labels + hero transitions",
            () => new CupertinoNavigationBarDemoPage()),
        new(
            SampleRoutes.CupertinoPicker,
            "Picker family",
            "wheel + bounded date/time + duration columns and overlays",
            () => new CupertinoPickerDemoPage()),
        new(
            SampleRoutes.CupertinoActivityIndicator,
            "Activity indicators",
            "spinning + partially revealed ticks + linear progress bar",
            () => new CupertinoActivityIndicatorDemoPage()),
        new(
            SampleRoutes.CupertinoButton,
            "Buttons",
            "plain/tinted/filled styles + size styles + long press",
            () => new CupertinoButtonDemoPage()),
        new(
            SampleRoutes.CupertinoRefresh,
            "Sliver refresh",
            "pull threshold + held refresh extent + native progress states",
            () => new CupertinoRefreshDemoPage()),
        new(
            SampleRoutes.CupertinoRoute,
            "Routes + tab view",
            "page transitions + independent tab history + popup",
            () => new CupertinoRouteDemoPage()),
        new(
            SampleRoutes.CupertinoActionSheet,
            "Action sheet",
            "title/message + hairline actions + detached cancel + slide-to-select",
            () => new CupertinoActionSheetDemoPage()),
        new(
            SampleRoutes.CupertinoMagnifier,
            "Magnifier",
            "elliptical rim + theme border color + drag-following text magnifier",
            () => new CupertinoMagnifierDemoPage()),
    ];

    private static readonly IReadOnlyList<SampleRouteDefinition> GeneralDemoPages =
    [
        new(
            SampleRoutes.Restoration,
            "State restoration",
            "native saved state + restorable counter, note, scroll and route",
            () => new RestorationDemoPage()),
        new(SampleRoutes.Counter, "Counter", "existing sample", () => new CounterScreen()),
        new(SampleRoutes.BlocCounter, "Bloc counter", "BlocProvider + BlocBuilder + BlocListener + BlocSelector", () => new BlocCounterDemoPage()),
        new(SampleRoutes.Navigator, "Navigator", "named routes + RouteData + stack APIs", () => new NavigatorDemoPage()),
        new(
            SampleRoutes.Hero,
            "Hero",
            "shared-element flight + shuttle/placeholder builders + HeroMode",
            () => new HeroDemoPage()),
        new(
            SampleRoutes.NavigatorPages,
            "Navigator.pages",
            "declarative pages + transition delegate",
            () => new NavigatorPagesDemoPage()),
        new(
            SampleRoutes.Router,
            "Router",
            "delegate + parser + provider + back-button dispatcher",
            () => new RouterDemoPage()),
        new(
            SampleRoutes.PlatformMenuBar,
            "PlatformMenuBar",
            "native menu hierarchy + groups + shortcuts + callbacks",
            () => new PlatformMenuBarDemoPage()),
        new(
            SampleRoutes.Windowing,
            "Windowing",
            "native windows through WindowController + ViewAnchor",
            () => new WindowingDemoPage()),
        new(SampleRoutes.ListViewSeparated, "ListView.Separated", "item + separator builder", () => new ListViewSeparatedDemoPage()),
        new(SampleRoutes.ListViewFixedExtent, "ListView fixed extent", "itemExtent + padding", () => new ListViewFixedExtentDemoPage()),
        new(SampleRoutes.ListViewReverse, "ListView reverse", "reverse=true behavior", () => new ListViewReverseDemoPage()),
        new(
            SampleRoutes.CenterViewport,
            "CustomScrollView center",
            "center key + negative scroll offsets",
            () => new CenterViewportDemoPage()),
        new(
            SampleRoutes.TwoDimensionalScrollView,
            "TwoDimensionalScrollView",
            "2D viewport + diagonal drag behavior",
            () => new TwoDimensionalScrollViewDemoPage()),
        new(
            SampleRoutes.CustomElement,
            "Custom element",
            "hand-written Widget + Element pair",
            () => new CustomElementDemoPage()),
        new(
            SampleRoutes.EnsureVisible,
            "Ensure visible",
            "nested reveal + alignment policies",
            () => new EnsureVisibleDemoPage()),
        new(SampleRoutes.PageView, "PageView.builder", "lazy pages + viewportFraction", () => new PageViewDemoPage()),
        new(
            SampleRoutes.ListWheelScrollView,
            "ListWheelScrollView",
            "cylindrical wheel + FixedExtentScrollController",
            () => new ListWheelScrollViewDemoPage()),
        new(
            SampleRoutes.ScrollPhysics,
            "Scroll physics",
            "bouncing overscroll + spring back vs clamping",
            () => new ScrollPhysicsDemoPage()),
        new(
            SampleRoutes.AnimatedList,
            "AnimatedList + SliverAnimatedList",
            "insert/remove animations + separated and sliver variants",
            () => new AnimatedListDemoPage()),
        new(
            SampleRoutes.AnimatedGrid,
            "AnimatedGrid + SliverAnimatedGrid",
            "insert/remove animations + grid delegate and keyed sliver variants",
            () => new AnimatedGridDemoPage()),
        new(SampleRoutes.GridView, "GridView + SliverGrid", "delegate-based 2D layout", () => new GridViewDemoPage()),
        new(
            SampleRoutes.CustomSlivers,
            "Custom slivers",
            "resizing/floating/fill/group/prototype/varied sliver adapters",
            () => new CustomSliversDemoPage()),
        new(
            SampleRoutes.NestedScrollView,
            "NestedScrollView",
            "header/body coordination + overlap absorber and injector",
            () => new NestedScrollViewDemoPage()),
        new(SampleRoutes.Scrollbar, "Scrollbar", "controller + thumb", () => new ScrollbarDemoPage()),
        new(
            SampleRoutes.DraggableScrollableSheet,
            "DraggableScrollableSheet",
            "drag-to-resize + snap + controller + actuator reset",
            () => new DraggableScrollableSheetDemoPage()),
        new(SampleRoutes.EditableText, "EditableText", "focus + IME + multiline caret", () => new EditableTextDemoPage()),
        new(
            SampleRoutes.AutofillGroup,
            "AutofillGroup",
            "autofill scope + hints + finishAutofillContext",
            () => new AutofillGroupDemoPage()),
        new(
            SampleRoutes.ProxyWidgets,
            "Proxy widgets",
            "Opacity + transforms + clips + ColoredBox edge modes",
            () => new ProxyWidgetsDemoPage()),
        new(
            SampleRoutes.Align,
            "Animations + transitions",
            "implicit motion + explicit scale/rotation controllers + sliver fade",
            () => new AlignDemoPage()),
        new(SampleRoutes.Stack, "Stack + Positioned", "multi-child overlay layout", () => new StackDemoPage()),
        new(SampleRoutes.DecoratedBox, "DecoratedBox", "border + radius + fill decoration", () => new DecoratedBoxDemoPage()),
        new(
            SampleRoutes.Gradients,
            "Gradients",
            "linear/radial/sweep gradients + shadow lerp",
            () => new GradientsDemoPage()),
        new(
            SampleRoutes.ShapeBorders,
            "ShapeBorders",
            "outlined border shapes + lerp",
            () => new ShapeBordersDemoPage()),
        new(SampleRoutes.Container, "Container", "alignment + margin + constraints + transform", () => new ContainerDemoPage()),
        new(SampleRoutes.AspectRatio, "AspectRatio + Spacer", "tight ratio layout + flex gap", () => new AspectRatioDemoPage()),
        new(
            SampleRoutes.Flex,
            "Flex / Row / Column",
            "main+cross alignment, spacing, RTL, overflow clip",
            () => new FlexDemoPage()),
        new(SampleRoutes.FractionallySizedBox, "FractionallySizedBox", "fractional constraints + alignment", () => new FractionallySizedBoxDemoPage()),
        new(SampleRoutes.FittedBox, "FittedBox", "box-fit scaling + alignment", () => new FittedBoxDemoPage()),
        new(
            SampleRoutes.UnconstrainedLimitedBox,
            "ConstraintsTransformBox + UnconstrainedBox",
            "arbitrary/axis constraint transforms + overflow clipping",
            () => new UnconstrainedLimitedBoxDemoPage()),
        new(SampleRoutes.OverflowBox, "OverflowBox + SizedOverflowBox", "constraint override + fixed-size overflow", () => new OverflowBoxDemoPage()),
        new(SampleRoutes.OverflowIndicator, "Overflow indicator", "RenderFlex debug stripes + overflow label", () => new OverflowIndicatorDemoPage()),
        new(
            SampleRoutes.Offstage,
            "Visibility + SliverVisibility + Offstage",
            "replacement + maintained size + sliver and offstage behavior",
            () => new OffstageDemoPage()),
        new(
            SampleRoutes.Baseline,
            "Baseline + IgnoreBaseline",
            "real text baselines + bottom fallback + Row exclusion",
            () => new BaselineDemoPage()),
        new(
            SampleRoutes.SafeArea,
            "SafeArea + SliverSafeArea",
            "system insets + minimums + maintained bottom view padding",
            () => new SafeAreaDemoPage()),
        new(
            SampleRoutes.RichText,
            "RichText + TextSpan + WidgetSpan",
            "styled runs + span recognizers + inline widget alignment",
            () => new RichTextDemoPage()),
        new(
            SampleRoutes.IntrinsicWidgets,
            "IntrinsicWidth + IntrinsicHeight",
            "step-snapped width + tallest-child stretch height",
            () => new IntrinsicWidgetsDemoPage()),
        new(
            SampleRoutes.LayoutBuilder,
            "LayoutBuilder + OrientationBuilder",
            "layout-time constraints + landscape/portrait composition",
            () => new LayoutBuilderDemoPage()),
        new(
            SampleRoutes.KeyboardListener,
            "Keyboard listeners + actions",
            "focused key events + Actions/Shortcuts intent dispatch",
            () => new KeyboardListenerDemoPage()),
        new(
            SampleRoutes.FocusTraversal,
            "Focus traversal policies",
            "FocusTraversalGroup + reading/widget/numeric order + directional keys",
            () => new FocusTraversalDemoPage()),
        new(
            SampleRoutes.TrackpadPanZoom,
            "Trackpad pan/zoom",
            "PointerPanZoom start/update/end through Listener",
            () => new TrackpadPanZoomDemoPage()),
        new(
            SampleRoutes.MouseRegion,
            "MouseRegion + MouseTracker",
            "per-device enter/exit diffing, hit-test cursor precedence, opaque stacking",
            () => new MouseRegionDemoPage()),
        new(
            SampleRoutes.DebugPainting,
            "Placeholder + GridPaper + ErrorWidget",
            "fallback sizing + foreground grid + error paragraph padding",
            () => new DebugPaintingDemoPage()),
        new(
            SampleRoutes.WidgetInspector,
            "WidgetInspector",
            "on-device select mode + overlay + selection readout + disabled scope",
            () => new WidgetInspectorDemoPage()),
        new(
            SampleRoutes.RenderingDebugFlags,
            "Rendering debug flags",
            "debugPaintSize/baselines/pointers/layer borders + clip, opacity, shadow kill switches",
            () => new RenderingDebugFlagsDemoPage()),
        new(
            SampleRoutes.SceneCompositing,
            "Scene compositing",
            "SceneBuilder retained layers + RepaintBoundary.toImage + PerformanceOverlay",
            () => new SceneCompositingDemoPage()),
        new(
            SampleRoutes.PlatformViewLink,
            "PlatformViewLink",
            "placeholder layout -> controller.create(size, position) -> surface + two-way focus",
            () => new PlatformViewLinkDemoPage()),
        new(
            SampleRoutes.Flow,
            "Flow + RepaintBoundary",
            "paint-time transforms + isolated child display lists",
            () => new FlowDemoPage()),
        new(
            SampleRoutes.Transform,
            "Transform + Matrix4",
            "rotate/scale/flip/translate + perspective 3D rotation",
            () => new TransformDemoPage()),
        new(
            SampleRoutes.InteractiveViewer,
            "InteractiveViewer",
            "pan/zoom + inertia + boundary sliding + PanAxis + builder viewport",
            () => new InteractiveViewerDemoPage()),
        new(
            SampleRoutes.TreeSliver,
            "TreeSliver",
            "expand/collapse animation + controller + indentation + row toggles",
            () => new TreeSliverDemoPage()),
        new(
            SampleRoutes.CompositedTransform,
            "Composited transforms",
            "linked target/follower anchors + unlinked visibility",
            () => new CompositedTransformDemoPage()),
        new(
            SampleRoutes.SystemChrome,
            "SystemChrome",
            "Title description + AnnotatedRegion style + orientations + system UI modes",
            () => new SystemChromeDemoPage()),
        new(
            SampleRoutes.Image,
            "Image controls",
            "streams + decoded handles + fade + image icons",
            () => new ImageDemoPage()),
        new(
            SampleRoutes.CustomMultiChildLayout,
            "CustomMultiChildLayout + NavigationToolbar",
            "delegate slots + dependent sizing + centered/start LTR/RTL toolbar",
            () => new CustomMultiChildLayoutDemoPage()),
        new(
            SampleRoutes.DismissibleSizeChangedLayout,
            "Dismissible + size notifications",
            "directional swipe thresholds + collapse + layout-change notifications",
            () => new DismissibleSizeChangedLayoutDemoPage()),
        new(
            SampleRoutes.StateStorage,
            "PageStorage + SharedAppData",
            "scroll restoration + keyed inherited-model rebuilds",
            () => new StateStorageDemoPage()),
        new(
            SampleRoutes.NavigationPop,
            "PopScope + NavigatorPopHandler",
            "route veto/results + nested navigator Back handling",
            () => new NavigationPopDemoPage()),
        new(
            SampleRoutes.AsyncBuilders,
            "FutureBuilder + StreamBuilder",
            "waiting/data/error/done snapshots + source replacement",
            () => new AsyncBuilderDemoPage()),
        new(
            SampleRoutes.StatefulBuilderLookupBoundary,
            "StatefulBuilder + LookupBoundary",
            "local state rebuilds + bounded ancestor lookup",
            () => new StatefulBuilderLookupBoundaryDemoPage()),
        new(
            SampleRoutes.DragTarget,
            "Draggable + DragTarget",
            "overlay feedback + accepted/rejected target lifecycle",
            () => new DragTargetDemoPage()),
        new(
            SampleRoutes.GestureRecognizers,
            "Drag + long press recognizers",
            "hit slop, DragStartBehavior, per-button long press callbacks",
            () => new GestureRecognizerDemoPage()),
        new(
            SampleRoutes.LifecycleUtilities,
            "Lifecycle listener controls",
            "AppLifecycleListener + StatusTransitionWidget + safe BuildContext",
            () => new LifecycleUtilitiesDemoPage()),
    ];

    private static readonly IReadOnlyList<SampleMenuTabDefinition> DemoTabs =
    [
        new(
            Label: "Material",
            Description: "Material controls and theming demos.",
            Icon: Icons.StarOutline,
            ActiveIcon: Icons.Star,
            Pages: MaterialDemoPages),
        new(
            Label: "Cupertino",
            Description: "Adaptive Cupertino behavior probes for controls.",
            Icon: Icons.Check,
            ActiveIcon: Icons.Check,
            Pages: CupertinoDemoPages),
        new(
            Label: "General",
            Description: "Core widgets, layouts, navigation, and rendering demos.",
            Icon: Icons.Menu,
            ActiveIcon: Icons.InfoOutline,
            Pages: GeneralDemoPages),
    ];

    private static readonly IReadOnlyDictionary<string, SampleRouteDefinition> DemoPageByRoute =
        DemoTabs
            .SelectMany(tab => tab.Pages)
            .ToDictionary(page => page.RouteName, page => page);

    public override Widget Build(BuildContext context)
    {
        // The system back pops the root navigator only; NavigatorPopHandler hands it to this nested one.
        return new Scaffold(
            body: new NavigatorPopHandler<object?>(
                onPopWithResult: result => _ = SampleNavigationObservers.PageRoutes.Navigator?.MaybePop(result),
                child: new Navigator(
                    restorationScopeId: "gallery",
                    onGenerateRoute: BuildRoute,
                    observers: [SampleNavigationObservers.PageRoutes],
                    initialRoute: SampleRoutes.Menu)));
    }

    private static Route BuildRoute(RouteSettings settings)
    {
        RouteData routeData = RouteDataFromSettings(settings);

        if (routeData.Name == SampleRoutes.Menu)
        {
            return new MaterialPageRoute(
                builder: _ => new SampleMenuPage(DemoTabs),
                settings: settings);
        }

        if (routeData.Name == SampleRoutes.NavigatorDetails)
        {
            return new MaterialPageRoute(
                builder: _ => new SampleDemoPage(
                    title: "Navigator details",
                    subtitle: "RouteData query/arguments + push/pop operations",
                    child: new NavigatorDetailsPage(routeData)),
                settings: settings);
        }

        if (DemoPageByRoute.TryGetValue(routeData.Name, out var page))
        {
            return new MaterialPageRoute(
                builder: _ => new SampleDemoPage(page, page.Builder()),
                settings: settings);
        }

        return new MaterialPageRoute(
            builder: _ => new SampleUnknownRoutePage(settings.Name ?? "(null)"),
            settings: settings);
    }

    private static RouteData RouteDataFromSettings(RouteSettings settings)
    {
        if (settings.Arguments is RouteData routeData)
        {
            return RouteData.FromLocation(settings.Name ?? routeData.Location, arguments: routeData.Arguments);
        }

        return RouteData.FromLocation(settings.Name ?? SampleRoutes.Menu, arguments: settings.Arguments);
    }
}

internal sealed class SampleMenuPage : StatefulWidget
{
    private readonly IReadOnlyList<SampleMenuTabDefinition> _tabs;

    public SampleMenuPage(IReadOnlyList<SampleMenuTabDefinition> tabs)
    {
        _tabs = tabs;
    }

    public override State CreateState() => new SampleMenuPageState();

    private sealed class SampleMenuPageState : State
    {
        private int _selectedTabIndex;

        private SampleMenuPage CurrentWidget => (SampleMenuPage)StateWidget;

        public override Widget Build(BuildContext context)
        {
            var tabs = CurrentWidget._tabs;
            var selectedTab = tabs[_selectedTabIndex];
            var pages = selectedTab.Pages;

            return new Scaffold(
                appBar: new AppBar(title: new Text("Plumix.Sample widget pages")),
                body: new Container(
                    padding: EdgeInsets.All(16),
                    child: new Column(
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        spacing: 10,
                        children:
                        [
                            new Text(
                                "Route-based sample menu. Open page and return via Back button or Esc.",
                                style: new TextStyle(FontSize: 14, Color: new Color(0x8A000000))),
                            new Text(
                                selectedTab.Description,
                                style: new TextStyle(FontSize: 12, Color: new Color(0x73000000))),
                            new Expanded(
                                child: ListView.Builder(
                                    itemCount: pages.Count,
                                    padding: EdgeInsets.FromLTRB(0, 8, 0, 8),
                                    itemExtent: 56,
                                    itemBuilder: (_, index) => BuildPageButton(context, pages[index]),
                                    addAutomaticKeepAlives: false)),
                        ])),
                bottomNavigationBar: new BottomNavigationBar(
                    currentIndex: _selectedTabIndex,
                    onTap: HandleTabSelected,
                    items: BuildBottomNavigationItems(tabs)));
        }

        private void HandleTabSelected(int index)
        {
            if (index == _selectedTabIndex)
            {
                return;
            }

            SetState(() => _selectedTabIndex = index);
        }

        private static IReadOnlyList<BottomNavigationBarItem> BuildBottomNavigationItems(IReadOnlyList<SampleMenuTabDefinition> tabs)
        {
            var items = new List<BottomNavigationBarItem>(tabs.Count);
            foreach (var tab in tabs)
            {
                items.Add(new BottomNavigationBarItem(
                    icon: new Icon(tab.Icon),
                    activeIcon: new Icon(tab.ActiveIcon),
                    label: tab.Label));
            }

            return items;
        }

        private static Widget BuildPageButton(BuildContext context, SampleRouteDefinition page)
        {
            return new OutlinedButton(
                onPressed: () => Navigator.Of(context).RestorablePushNamed(page.RouteName),
                child: new Text($"{page.Title}  |  {page.Subtitle}", style: new TextStyle(FontSize: 12)),
                style: OutlinedButton.StyleFrom(
                    foregroundColor: Colors.Black,
                    backgroundColor: new Color(0xFFDCE3ED),
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8),
                    minimumSize: new Size(64, 44),
                    side: new BorderSide(new Color(0xFFB8C4D4))));
        }
    }
}

internal sealed class SampleDemoPage : StatelessWidget
{
    private readonly string _title;
    private readonly string _subtitle;
    private readonly Widget _child;

    public SampleDemoPage(SampleRouteDefinition page, Widget child)
        : this(page.Title, page.Subtitle, child)
    {
    }

    public SampleDemoPage(string title, string subtitle, Widget child)
    {
        _title = title;
        _subtitle = subtitle;
        _child = child;
    }

    public override Widget Build(BuildContext context)
    {
        return new Scaffold(
            appBar: new AppBar(title: new Text(_title)),
            body: new Container(
                padding: EdgeInsets.All(16),
                child: new Column(
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    spacing: 10,
                    children:
                    [
                        new Text(_subtitle, style: new TextStyle(FontSize: 14, Color: new Color(0x8A000000))),
                        new Expanded(
                            child: new Container(
                                color: new Color(0xFFF7F9FC),
                                padding: EdgeInsets.All(12),
                                child: _child)),
                    ])));
    }
}

internal sealed class SampleUnknownRoutePage : StatelessWidget
{
    private readonly string _routeName;

    public SampleUnknownRoutePage(string routeName)
    {
        _routeName = routeName;
    }

    public override Widget Build(BuildContext context)
    {
        return new Container(
            color: Colors.White,
            alignment: Alignment.Center,
            child: new Text(
                $"Unknown route: {_routeName}",
                style: new TextStyle(FontSize: 16, Color: Colors.Black)));
    }
}
