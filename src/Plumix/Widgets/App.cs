using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using RouterStatics = Plumix.Widgets.Router;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/app.dart

public delegate PageRoute PageRouteFactory(RouteSettings settings, WidgetBuilder builder);
public delegate IReadOnlyList<Route> AppInitialRouteListFactory(string initialRoute);
public delegate string GenerateAppTitle(BuildContext context);

public class WidgetsApp : StatefulWidget
{
    private static readonly IReadOnlyList<Locale> DefaultSupportedLocalesValue =
        [new Locale("en", "US")];

    /// <remarks>Dart parity source: <c>WidgetsApp._defaultShortcuts</c>.</remarks>
    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> DefaultShortcutsValue =
        new Dictionary<ShortcutActivator, Intent>
        {
            // Activation
            [new SingleActivator(LogicalKeyboardKey.Enter)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.NumpadEnter)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.Space)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.GameButtonA)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.Select)] = new ActivateIntent(),

            // Dismissal
            [new SingleActivator(LogicalKeyboardKey.Escape)] = new DismissIntent(),

            // Keyboard traversal.
            [new SingleActivator(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.Tab, shift: true)] = new PreviousFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] =
                new DirectionalFocusIntent(TraversalDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] =
                new DirectionalFocusIntent(TraversalDirection.Right),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] =
                new DirectionalFocusIntent(TraversalDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] =
                new DirectionalFocusIntent(TraversalDirection.Up),

            // Scrolling
            [new SingleActivator(LogicalKeyboardKey.ArrowUp, control: true)] =
                new ScrollIntent(AxisDirection.Up),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown, control: true)] =
                new ScrollIntent(AxisDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft, control: true)] =
                new ScrollIntent(AxisDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight, control: true)] =
                new ScrollIntent(AxisDirection.Right),
            [new SingleActivator(LogicalKeyboardKey.PageUp)] =
                new ScrollIntent(AxisDirection.Up, ScrollIncrementType.Page),
            [new SingleActivator(LogicalKeyboardKey.PageDown)] =
                new ScrollIntent(AxisDirection.Down, ScrollIncrementType.Page),
        };

    /// <remarks>Dart parity source: <c>WidgetsApp._defaultWebShortcuts</c>.</remarks>
    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> DefaultWebShortcutsValue =
        new Dictionary<ShortcutActivator, Intent>
        {
            // Activation
            [new SingleActivator(LogicalKeyboardKey.Space)] = new PrioritizedIntents(
            [
                new ActivateIntent(),
                new ScrollIntent(AxisDirection.Down, ScrollIncrementType.Page),
            ]),

            // On the web, enter activates buttons, but not other controls.
            [new SingleActivator(LogicalKeyboardKey.Enter)] = new ButtonActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.NumpadEnter)] = new ButtonActivateIntent(),

            // Dismissal
            [new SingleActivator(LogicalKeyboardKey.Escape)] = new DismissIntent(),

            // Keyboard traversal.
            [new SingleActivator(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.Tab, shift: true)] = new PreviousFocusIntent(),

            // Scrolling
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new ScrollIntent(AxisDirection.Up),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new ScrollIntent(AxisDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new ScrollIntent(AxisDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new ScrollIntent(AxisDirection.Right),
            [new SingleActivator(LogicalKeyboardKey.PageUp)] =
                new ScrollIntent(AxisDirection.Up, ScrollIncrementType.Page),
            [new SingleActivator(LogicalKeyboardKey.PageDown)] =
                new ScrollIntent(AxisDirection.Down, ScrollIncrementType.Page),
        };

    /// <remarks>Dart parity source: <c>WidgetsApp._defaultAppleOsShortcuts</c>.</remarks>
    private static readonly IReadOnlyDictionary<ShortcutActivator, Intent> DefaultAppleOsShortcutsValue =
        new Dictionary<ShortcutActivator, Intent>
        {
            // Activation
            [new SingleActivator(LogicalKeyboardKey.Enter)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.NumpadEnter)] = new ActivateIntent(),
            [new SingleActivator(LogicalKeyboardKey.Space)] = new ActivateIntent(),

            // Dismissal
            [new SingleActivator(LogicalKeyboardKey.Escape)] = new DismissIntent(),

            // Keyboard traversal
            [new SingleActivator(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.Tab, shift: true)] = new PreviousFocusIntent(),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] =
                new DirectionalFocusIntent(TraversalDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] =
                new DirectionalFocusIntent(TraversalDirection.Right),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] =
                new DirectionalFocusIntent(TraversalDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] =
                new DirectionalFocusIntent(TraversalDirection.Up),

            // Scrolling
            [new SingleActivator(LogicalKeyboardKey.ArrowUp, meta: true)] =
                new ScrollIntent(AxisDirection.Up),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown, meta: true)] =
                new ScrollIntent(AxisDirection.Down),
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true)] =
                new ScrollIntent(AxisDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true)] =
                new ScrollIntent(AxisDirection.Right),
            [new SingleActivator(LogicalKeyboardKey.PageUp)] =
                new ScrollIntent(AxisDirection.Up, ScrollIncrementType.Page),
            [new SingleActivator(LogicalKeyboardKey.PageDown)] =
                new ScrollIntent(AxisDirection.Down, ScrollIncrementType.Page),
        };

    private static readonly IReadOnlyDictionary<Type, FlutterAction> DefaultActionsValue =
        new Dictionary<Type, FlutterAction>
        {
            [typeof(DoNothingIntent)] = new DoNothingAction(),
            [typeof(DoNothingAndStopPropagationIntent)] = new DoNothingAction(consumesKey: false),
            [typeof(RequestFocusIntent)] = new RequestFocusAction(),
            [typeof(NextFocusIntent)] = new NextFocusAction(),
            [typeof(PreviousFocusIntent)] = new PreviousFocusAction(),
            [typeof(DirectionalFocusIntent)] = new DirectionalFocusAction(),
            [typeof(ScrollIntent)] = new ScrollAction(),
            [typeof(PrioritizedIntents)] = new PrioritizedAction(),
            [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
        };

    public WidgetsApp(
        Color color,
        GlobalKey<NavigatorState>? navigatorKey = null,
        RouteFactory? onGenerateRoute = null,
        AppInitialRouteListFactory? onGenerateInitialRoutes = null,
        RouteFactory? onUnknownRoute = null,
        Func<NavigationNotification, bool>? onNavigationNotification = null,
        IReadOnlyList<NavigatorObserver>? navigatorObservers = null,
        string? initialRoute = null,
        PageRouteFactory? pageRouteBuilder = null,
        Widget? home = null,
        IReadOnlyDictionary<string, WidgetBuilder>? routes = null,
        TransitionBuilder? builder = null,
        string? title = null,
        GenerateAppTitle? onGenerateTitle = null,
        TextStyle? textStyle = null,
        Locale? locale = null,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates = null,
        LocaleListResolutionCallback? localeListResolutionCallback = null,
        LocaleResolutionCallback? localeResolutionCallback = null,
        IReadOnlyList<Locale>? supportedLocales = null,
        bool showPerformanceOverlay = false,
        bool showSemanticsDebugger = false,
        bool debugShowWidgetInspector = false,
        bool debugShowCheckedModeBanner = true,
        ExitWidgetSelectionButtonBuilder? exitWidgetSelectionButtonBuilder = null,
        MoveExitWidgetSelectionButtonBuilder? moveExitWidgetSelectionButtonBuilder = null,
        TapBehaviorButtonBuilder? tapBehaviorButtonBuilder = null,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts = null,
        IReadOnlyDictionary<Type, FlutterAction>? actions = null,
        string? restorationScopeId = null,
        bool useInheritedMediaQuery = false,
        Key? key = null) : base(key)
    {
        Routes = routes ?? new Dictionary<string, WidgetBuilder>();
        NavigatorObservers = navigatorObservers ?? [];
        SupportedLocales = supportedLocales ?? DefaultSupportedLocalesValue;
        DebugAssertions.Assert(SupportedLocales.Count != 0, "'supportedLocales.isNotEmpty': is not true.");

        DebugAssertions.Assert(
            home is null || onGenerateInitialRoutes is null,
            "If onGenerateInitialRoutes is specified, the home argument will be redundant.");
        DebugAssertions.Assert(
            home is null || !Routes.ContainsKey(Navigator.DefaultRouteName),
            "If the home property is specified, the routes table cannot include an entry for \"/\", since it would be "
            + "redundant.");

        bool hasRoutes = home != null
                         || Routes.Count > 0
                         || onGenerateRoute != null
                         || onUnknownRoute != null;
        DebugAssertions.Assert(
            hasRoutes || builder is not null,
            "Either the home property must be specified, or the routes table must include an entry for \"/\", or there "
            + "must be on onGenerateRoute callback specified, or there must be an onUnknownRoute callback specified, "
            + "or the builder property must be specified, because otherwise there is nothing to fall back on if the "
            + "app is started with an intent that specifies an unknown route.");
        DebugAssertions.Assert(
            hasRoutes || (navigatorKey is null && initialRoute is null && NavigatorObservers.Count == 0),
            "If no route is provided using home, routes, onGenerateRoute, or onUnknownRoute, a non-null callback for "
            + "the builder property must be provided, and the other navigator-related properties, navigatorKey, "
            + "initialRoute, and navigatorObservers, must have their initial values (null, null, and the empty list, "
            + "respectively).");
        DebugAssertions.Assert(
            builder is not null || onGenerateRoute is not null || pageRouteBuilder is not null,
            "If neither builder nor onGenerateRoute are provided, the pageRouteBuilder must be specified so that the "
            + "default handler will know what kind of PageRoute transition to build.");

        Color = color;
        NavigatorKey = navigatorKey;
        OnGenerateRoute = onGenerateRoute;
        OnGenerateInitialRoutes = onGenerateInitialRoutes;
        OnUnknownRoute = onUnknownRoute;
        OnNavigationNotification = onNavigationNotification;
        InitialRoute = initialRoute;
        PageRouteBuilder = pageRouteBuilder;
        Home = home;
        Builder = builder;
        Title = title;
        OnGenerateTitle = onGenerateTitle;
        TextStyle = textStyle;
        Locale = locale;
        LocalizationsDelegates = localizationsDelegates ?? [];
        LocaleListResolutionCallback = localeListResolutionCallback;
        LocaleResolutionCallback = localeResolutionCallback;
        ShowPerformanceOverlay = showPerformanceOverlay;
        ShowSemanticsDebugger = showSemanticsDebugger;
        DebugShowWidgetInspector = debugShowWidgetInspector;
        DebugShowCheckedModeBanner = debugShowCheckedModeBanner;
        ExitWidgetSelectionButtonBuilder = exitWidgetSelectionButtonBuilder;
        MoveExitWidgetSelectionButtonBuilder = moveExitWidgetSelectionButtonBuilder;
        TapBehaviorButtonBuilder = tapBehaviorButtonBuilder;
        Shortcuts = shortcuts;
        Actions = actions;
        RestorationScopeId = restorationScopeId;
        UseInheritedMediaQuery = useInheritedMediaQuery;
    }

    /// <summary>
    /// Dart's <c>WidgetsApp.router</c> named constructor. C# has no named constructors, and generics are
    /// invariant, so the router delegates are captured by a generic factory instead of being stored as
    /// <c>RouterDelegate&lt;object&gt;</c> fields.
    /// </summary>
    public static WidgetsApp Router<T>(
        Color color,
        RouterDelegate<T>? routerDelegate = null,
        RouteInformationParser<T>? routeInformationParser = null,
        RouteInformationProvider? routeInformationProvider = null,
        RouterConfig<T>? routerConfig = null,
        BackButtonDispatcher? backButtonDispatcher = null,
        TransitionBuilder? builder = null,
        string? title = null,
        GenerateAppTitle? onGenerateTitle = null,
        Func<NavigationNotification, bool>? onNavigationNotification = null,
        TextStyle? textStyle = null,
        Locale? locale = null,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates = null,
        LocaleListResolutionCallback? localeListResolutionCallback = null,
        LocaleResolutionCallback? localeResolutionCallback = null,
        IReadOnlyList<Locale>? supportedLocales = null,
        bool showPerformanceOverlay = false,
        bool showSemanticsDebugger = false,
        bool debugShowWidgetInspector = false,
        bool debugShowCheckedModeBanner = true,
        ExitWidgetSelectionButtonBuilder? exitWidgetSelectionButtonBuilder = null,
        MoveExitWidgetSelectionButtonBuilder? moveExitWidgetSelectionButtonBuilder = null,
        TapBehaviorButtonBuilder? tapBehaviorButtonBuilder = null,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts = null,
        IReadOnlyDictionary<Type, FlutterAction>? actions = null,
        string? restorationScopeId = null,
        bool useInheritedMediaQuery = false,
        Key? key = null)
    {
        RouterHost host = CreateRouterHost(
            routerDelegate,
            routeInformationParser,
            routeInformationProvider,
            routerConfig,
            backButtonDispatcher);

        return new WidgetsApp(
            color: color,
            routerHost: host,
            routeInformationProvider: routeInformationProvider,
            backButtonDispatcher: backButtonDispatcher,
            builder: builder,
            title: title,
            onGenerateTitle: onGenerateTitle,
            onNavigationNotification: onNavigationNotification,
            textStyle: textStyle,
            locale: locale,
            localizationsDelegates: localizationsDelegates,
            localeListResolutionCallback: localeListResolutionCallback,
            localeResolutionCallback: localeResolutionCallback,
            supportedLocales: supportedLocales,
            showPerformanceOverlay: showPerformanceOverlay,
            showSemanticsDebugger: showSemanticsDebugger,
            debugShowWidgetInspector: debugShowWidgetInspector,
            debugShowCheckedModeBanner: debugShowCheckedModeBanner,
            exitWidgetSelectionButtonBuilder: exitWidgetSelectionButtonBuilder,
            moveExitWidgetSelectionButtonBuilder: moveExitWidgetSelectionButtonBuilder,
            tapBehaviorButtonBuilder: tapBehaviorButtonBuilder,
            shortcuts: shortcuts,
            actions: actions,
            restorationScopeId: restorationScopeId,
            useInheritedMediaQuery: useInheritedMediaQuery,
            key: key);
    }

    /// <summary>
    /// Validates Flutter's <c>WidgetsApp.router</c> assertions and captures the typed router pieces so the
    /// non-generic widget can carry them.
    /// </summary>
    internal static RouterHost CreateRouterHost<T>(
        RouterDelegate<T>? routerDelegate,
        RouteInformationParser<T>? routeInformationParser,
        RouteInformationProvider? routeInformationProvider,
        RouterConfig<T>? routerConfig,
        BackButtonDispatcher? backButtonDispatcher)
    {
        if (routerConfig is not null)
        {
            DebugAssertions.Assert(
                routeInformationProvider is null
                && routeInformationParser is null
                && routerDelegate is null
                && backButtonDispatcher is null,
                "If the routerConfig is provided, all the other router delegates must not be provided");

            return new RouterHost(
                usesRouterWithDelegates: false,
                hasRouteInformationParser: routerConfig.RouteInformationParser is not null,
                routerDelegate: routerConfig.RouterDelegate,
                routeInformationParser: routerConfig.RouteInformationParser,
                routerConfig: routerConfig,
                build: (_, _) => RouterStatics.WithConfig(routerConfig, restorationScopeId: "router"));
        }

        DebugAssertions.Assert(
            routerDelegate is not null,
            "Either one of routerDelegate or routerConfig must be provided");
        DebugAssertions.Assert(
            routeInformationProvider is null || routeInformationParser is not null,
            "If routeInformationProvider is provided, routeInformationParser must also be provided");

        return new RouterHost(
            usesRouterWithDelegates: true,
            hasRouteInformationParser: routeInformationParser is not null,
            routerDelegate: routerDelegate,
            routeInformationParser: routeInformationParser,
            routerConfig: null,
            build: (provider, dispatcher) => new Plumix.Widgets.Router<T>(
                routerDelegate: routerDelegate!,
                routeInformationProvider: provider,
                routeInformationParser: routeInformationParser,
                backButtonDispatcher: dispatcher,
                restorationScopeId: "router"));
    }

    internal WidgetsApp(
        Color color,
        RouterHost routerHost,
        RouteInformationProvider? routeInformationProvider,
        BackButtonDispatcher? backButtonDispatcher,
        TransitionBuilder? builder,
        string? title,
        GenerateAppTitle? onGenerateTitle,
        Func<NavigationNotification, bool>? onNavigationNotification,
        TextStyle? textStyle,
        Locale? locale,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates,
        LocaleListResolutionCallback? localeListResolutionCallback,
        LocaleResolutionCallback? localeResolutionCallback,
        IReadOnlyList<Locale>? supportedLocales,
        bool showPerformanceOverlay,
        bool showSemanticsDebugger,
        bool debugShowWidgetInspector,
        bool debugShowCheckedModeBanner,
        ExitWidgetSelectionButtonBuilder? exitWidgetSelectionButtonBuilder,
        MoveExitWidgetSelectionButtonBuilder? moveExitWidgetSelectionButtonBuilder,
        TapBehaviorButtonBuilder? tapBehaviorButtonBuilder,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts,
        IReadOnlyDictionary<Type, FlutterAction>? actions,
        string? restorationScopeId,
        bool useInheritedMediaQuery,
        Key? key) : base(key)
    {
        Routes = new Dictionary<string, WidgetBuilder>();
        NavigatorObservers = [];
        SupportedLocales = supportedLocales ?? DefaultSupportedLocalesValue;
        DebugAssertions.Assert(SupportedLocales.Count != 0, "'supportedLocales.isNotEmpty': is not true.");

        Color = color;
        RouterHostConfiguration = routerHost;
        RouteInformationProvider = routeInformationProvider;
        BackButtonDispatcher = backButtonDispatcher;
        Builder = builder;
        Title = title;
        OnGenerateTitle = onGenerateTitle;
        OnNavigationNotification = onNavigationNotification;
        TextStyle = textStyle;
        Locale = locale;
        LocalizationsDelegates = localizationsDelegates ?? [];
        LocaleListResolutionCallback = localeListResolutionCallback;
        LocaleResolutionCallback = localeResolutionCallback;
        ShowPerformanceOverlay = showPerformanceOverlay;
        ShowSemanticsDebugger = showSemanticsDebugger;
        DebugShowWidgetInspector = debugShowWidgetInspector;
        DebugShowCheckedModeBanner = debugShowCheckedModeBanner;
        ExitWidgetSelectionButtonBuilder = exitWidgetSelectionButtonBuilder;
        MoveExitWidgetSelectionButtonBuilder = moveExitWidgetSelectionButtonBuilder;
        TapBehaviorButtonBuilder = tapBehaviorButtonBuilder;
        Shortcuts = shortcuts;
        Actions = actions;
        RestorationScopeId = restorationScopeId;
        UseInheritedMediaQuery = useInheritedMediaQuery;
    }

    public Color Color { get; }

    /// <summary>The route-information provider forwarded to the <c>Router</c>, or null outside router mode.</summary>
    public RouteInformationProvider? RouteInformationProvider { get; }

    /// <summary>The back-button dispatcher forwarded to the <c>Router</c>, or null outside router mode.</summary>
    public BackButtonDispatcher? BackButtonDispatcher { get; }

    /// <summary>The router delegate this app was configured with, or null outside router mode.</summary>
    public object? RouterDelegate => RouterHostConfiguration?.RouterDelegate;

    /// <summary>The route-information parser this app was configured with, or null when there is none.</summary>
    public object? RouteInformationParser => RouterHostConfiguration?.RouteInformationParser;

    /// <summary>The router config this app was configured with, or null when delegates were passed directly.</summary>
    public object? RouterConfig => RouterHostConfiguration?.RouterConfig;

    internal RouterHost? RouterHostConfiguration { get; }

    public GlobalKey<NavigatorState>? NavigatorKey { get; }

    public RouteFactory? OnGenerateRoute { get; }

    public AppInitialRouteListFactory? OnGenerateInitialRoutes { get; }

    public RouteFactory? OnUnknownRoute { get; }

    public Func<NavigationNotification, bool>? OnNavigationNotification { get; }

    public IReadOnlyList<NavigatorObserver> NavigatorObservers { get; }

    public string? InitialRoute { get; }

    public PageRouteFactory? PageRouteBuilder { get; }

    public Widget? Home { get; }

    public IReadOnlyDictionary<string, WidgetBuilder> Routes { get; }

    public TransitionBuilder? Builder { get; }

    public string? Title { get; }

    public GenerateAppTitle? OnGenerateTitle { get; }

    public TextStyle? TextStyle { get; }

    public Locale? Locale { get; }

    public IReadOnlyList<LocalizationsDelegate> LocalizationsDelegates { get; }

    public LocaleListResolutionCallback? LocaleListResolutionCallback { get; }

    public LocaleResolutionCallback? LocaleResolutionCallback { get; }

    public IReadOnlyList<Locale> SupportedLocales { get; }

    /// <summary>Turns on a performance overlay.</summary>
    /// <remarks>Flutter's <c>WidgetsApp.showPerformanceOverlay</c>.</remarks>
    public bool ShowPerformanceOverlay { get; }

    /// <summary>
    /// If true, forces the performance overlay to be visible in all instances.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>WidgetsApp.showPerformanceOverlayOverride</c>, used by the
    /// <c>showPerformanceOverlay</c> service extension.
    /// </remarks>
    public static bool ShowPerformanceOverlayOverride { get; set; }

    public bool ShowSemanticsDebugger { get; }

    /// <summary>Turns on an overlay that enables inspecting the widget tree.</summary>
    /// <remarks>
    /// Flutter's <c>WidgetsApp.debugShowWidgetInspector</c>: the inspector is only available in debug
    /// mode.
    /// </remarks>
    public bool DebugShowWidgetInspector { get; }

    /// <summary>Builds the widget the <see cref="WidgetInspector"/> uses to exit selection mode.</summary>
    public ExitWidgetSelectionButtonBuilder? ExitWidgetSelectionButtonBuilder { get; }

    /// <summary>Builds the widget the <see cref="WidgetInspector"/> uses to move the exit selection mode
    /// button.</summary>
    public MoveExitWidgetSelectionButtonBuilder? MoveExitWidgetSelectionButtonBuilder { get; }

    /// <summary>Builds the widget the <see cref="WidgetInspector"/> uses to change the default
    /// behavior when tapping on widgets in the app.</summary>
    public TapBehaviorButtonBuilder? TapBehaviorButtonBuilder { get; }

    /// <summary>Overrides the <see cref="DebugShowWidgetInspector"/> value set in
    /// <see cref="WidgetsApp"/>.</summary>
    /// <remarks>Used by the <c>debugShowWidgetInspector</c> debugging extension.</remarks>
    [Obsolete(
        "Use WidgetsBinding.Instance.DebugShowWidgetInspectorOverrideNotifier.Value instead. "
        + "This feature was deprecated after v3.20.0-14.0.pre.")]
    public static bool DebugShowWidgetInspectorOverride
    {
        get => WidgetsBinding.Instance.DebugShowWidgetInspectorOverrideNotifier.Value;
        set => WidgetsBinding.Instance.DebugShowWidgetInspectorOverrideNotifier.Value = value;
    }

    public bool DebugShowCheckedModeBanner { get; }

    /// <summary>
    /// False by default; setting it to true hides every <see cref="CheckedModeBanner"/> an app shows.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>WidgetsApp.debugAllowBannerOverride</c>: how <c>flutter run</c> turns off the banner
    /// when you take a screen shot with "s". The <c>debugAllowBanner</c> service extension sets it.
    /// </remarks>
    public static bool DebugAllowBannerOverride { get; set; } = true;

    public IReadOnlyDictionary<ShortcutActivator, Intent>? Shortcuts { get; }

    public IReadOnlyDictionary<Type, FlutterAction>? Actions { get; }

    public string? RestorationScopeId { get; }

    public bool UseInheritedMediaQuery { get; }

    /// <summary>
    /// The default shortcut key bindings for <see cref="PlatformDefaults.TargetPlatform"/>.
    /// </summary>
    /// <remarks>Dart parity source: <c>WidgetsApp.defaultShortcuts</c>.</remarks>
    public static IReadOnlyDictionary<ShortcutActivator, Intent> DefaultShortcuts
    {
        get
        {
            if (PlatformDefaults.IsWeb)
            {
                return DefaultWebShortcutsValue;
            }

            return PlatformDefaults.TargetPlatform switch
            {
                TargetPlatform.IOS or TargetPlatform.MacOS => DefaultAppleOsShortcutsValue,
                _ => DefaultShortcutsValue
            };
        }
    }

    public static IReadOnlyDictionary<Type, FlutterAction> DefaultActions => DefaultActionsValue;

    public override State CreateState() => new WidgetsAppState();

    private sealed class WidgetsAppState : State<WidgetsApp>, WidgetsBindingObserver
    {
        private readonly GlobalKey<NavigatorState> _navigatorKey =
            new LabeledGlobalKey<NavigatorState>("WidgetsApp navigator");

        private PlatformRouteInformationProvider? _defaultRouteInformationProvider;
        private RootBackButtonDispatcher? _defaultBackButtonDispatcher;
        private AppLifecycleState? _appLifecycleState;
        private LocalizationsResolver? _localizationsResolverValue;

        private WidgetsApp CurrentWidget => (WidgetsApp)StateWidget;

        private RouterHost? RouterHost => CurrentWidget.RouterHostConfiguration;

        private bool UsesRouterWithDelegates => RouterHost?.UsesRouterWithDelegates ?? false;

        private RouteInformationProvider? EffectiveRouteInformationProvider =>
            CurrentWidget.RouteInformationProvider ?? _defaultRouteInformationProvider;

        private BackButtonDispatcher? EffectiveBackButtonDispatcher =>
            CurrentWidget.BackButtonDispatcher ?? _defaultBackButtonDispatcher;

        private string InitialRouteName =>
            !string.Equals(
                PlatformDispatcher.Instance.DefaultRouteName,
                Navigator.DefaultRouteName,
                StringComparison.Ordinal)
                ? PlatformDispatcher.Instance.DefaultRouteName
                : CurrentWidget.InitialRoute ?? PlatformDispatcher.Instance.DefaultRouteName;

        public override void InitState()
        {
            base.InitState();
            _appLifecycleState = WidgetsBinding.Instance.LifecycleState;
            WidgetsBinding.Instance.AddObserver(this);
            UpdateRouting();
        }

        public override void DidUpdateWidget(WidgetsApp oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            UpdateRouting();
            UpdateLocalizations(oldWidget);
        }

        public override void Dispose()
        {
            _ = WidgetsBinding.Instance.RemoveObserver(this);
            _defaultRouteInformationProvider?.Dispose();
            _defaultRouteInformationProvider = null;
            LocalizationsResolverInstance.Dispose();
            base.Dispose();
        }

        // Dart's `late final _localizationsResolver`: created, and registered as an observer, on first use.
        private LocalizationsResolver LocalizationsResolverInstance =>
            _localizationsResolverValue ??= new LocalizationsResolver(
                locale: CurrentWidget.Locale,
                localeListResolutionCallback: CurrentWidget.LocaleListResolutionCallback,
                localeResolutionCallback: CurrentWidget.LocaleResolutionCallback,
                localizationsDelegates: CurrentWidget.LocalizationsDelegates,
                supportedLocales: CurrentWidget.SupportedLocales);

        private bool ShouldUpdateLocalizations(WidgetsApp oldWidget)
        {
            return !Equals(CurrentWidget.Locale, oldWidget.Locale)
                   || CurrentWidget.LocaleListResolutionCallback != oldWidget.LocaleListResolutionCallback
                   || CurrentWidget.LocaleResolutionCallback != oldWidget.LocaleResolutionCallback
                   || !ReferenceEquals(CurrentWidget.SupportedLocales, oldWidget.SupportedLocales)
                   || !ReferenceEquals(CurrentWidget.LocalizationsDelegates, oldWidget.LocalizationsDelegates);
        }

        private void UpdateLocalizations(WidgetsApp oldWidget)
        {
            if (ShouldUpdateLocalizations(oldWidget))
            {
                LocalizationsResolverInstance.Update(
                    locale: CurrentWidget.Locale,
                    localeListResolutionCallback: CurrentWidget.LocaleListResolutionCallback,
                    localeResolutionCallback: CurrentWidget.LocaleResolutionCallback,
                    localizationsDelegates: CurrentWidget.LocalizationsDelegates,
                    supportedLocales: CurrentWidget.SupportedLocales);
            }
        }

        public Task<bool> DidPopRoute()
        {
            // The back button dispatcher should handle the pop route if we use a router.
            if (UsesRouterWithDelegates || !UsesNavigator)
            {
                return Task.FromResult(false);
            }

            NavigatorState? navigator = (CurrentWidget.NavigatorKey ?? _navigatorKey).CurrentState;
            if (navigator is null)
            {
                return Task.FromResult(false);
            }

            return navigator.MaybePop();
        }

        public Task<bool> DidPushRouteInformation(RouteInformation routeInformation)
        {
            ArgumentNullException.ThrowIfNull(routeInformation);
            if (UsesRouterWithDelegates || !UsesNavigator)
            {
                return Task.FromResult(false);
            }

            NavigatorState? navigator = (CurrentWidget.NavigatorKey ?? _navigatorKey).CurrentState;
            if (navigator is null)
            {
                return Task.FromResult(false);
            }

            navigator.PushNamed(LocationOf(routeInformation.Uri));
            return Task.FromResult(true);
        }

        public override Widget Build(BuildContext context)
        {
            Widget? routing = BuildRouting();
            Widget result;
            if (CurrentWidget.Builder != null)
            {
                result = new Builder(
                    builder: builderContext => CurrentWidget.Builder(builderContext, routing));
            }
            else
            {
                result = routing
                         ?? throw new InvalidOperationException(
                             "WidgetsApp requires routing when builder is not specified.");
            }

            if (Features.IsWindowingEnabled)
            {
                result = new WindowManager(child: result);
            }

            if (CurrentWidget.TextStyle != null)
            {
                result = new DefaultTextStyle(CurrentWidget.TextStyle, result);
            }

            if (CurrentWidget.ShowPerformanceOverlay || ShowPerformanceOverlayOverride)
            {
                result = new Stack(
                    children:
                    [
                        result,
                        new Positioned(top: 0.0, left: 0.0, right: 0.0, child: PerformanceOverlay.AllEnabled()),
                    ]);
            }

            if (CurrentWidget.ShowSemanticsDebugger)
            {
                result = new SemanticsDebugger(child: result);
            }

            if (Constants.KDebugMode && !WidgetsBinding.Instance.DebugExcludeRootWidgetInspector)
            {
                result = new ValueListenableBuilder<bool>(
                    valueListenable: WidgetsBinding.Instance.DebugShowWidgetInspectorOverrideNotifier,
                    builder: (_, debugShowWidgetInspectorOverride, child) =>
                    {
                        if (CurrentWidget.DebugShowWidgetInspector || debugShowWidgetInspectorOverride)
                        {
                            WidgetsApp app = CurrentWidget;
                            return new WidgetInspector(
                                exitWidgetSelectionButtonBuilder: app.ExitWidgetSelectionButtonBuilder,
                                moveExitWidgetSelectionButtonBuilder: app.MoveExitWidgetSelectionButtonBuilder,
                                tapBehaviorButtonBuilder: app.TapBehaviorButtonBuilder,
                                child: child!);
                        }

                        return child!;
                    },
                    child: result);
            }

            if (CurrentWidget.DebugShowCheckedModeBanner && WidgetsApp.DebugAllowBannerOverride)
            {
                result = new CheckedModeBanner(result);
            }

            result = new Focus(
                canRequestFocus: false,
                onKeyEvent: HandleRootKeyEvent,
                child: result);

            Widget titledResult = CurrentWidget.OnGenerateTitle != null
                ? new Builder(titleContext => new Title(
                    title: CurrentWidget.OnGenerateTitle(titleContext),
                    color: Opaque(CurrentWidget.Color),
                    child: result))
                : new Title(
                    title: CurrentWidget.Title ?? string.Empty,
                    color: Opaque(CurrentWidget.Color),
                    child: result);

            LocalizationsResolver localizationsResolver = LocalizationsResolverInstance;
            Widget child = new ListenableBuilder(
                listenable: localizationsResolver,
                builder: (_, _) => new Localizations(
                    locale: localizationsResolver.Locale,
                    delegates: [.. localizationsResolver.LocalizationsDelegates],
                    isApplicationLevel: true,
                    child: titledResult));
            child = new ShortcutRegistrar(child);
            child = new TapRegionSurface(child);
            child = new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: child);
            child = new Actions(
                actions: CurrentWidget.Actions ?? DefaultActions,
                child: child);
            // Nested inside the app shortcuts so an unmatched key falls through to them.
            child = new DefaultTextEditingShortcuts(child);
            child = new Shortcuts(
                shortcuts: CurrentWidget.Shortcuts ?? DefaultShortcuts,
                debugLabel: "<Default WidgetsApp Shortcuts>",
                child: child);
            child = new NotificationListener<NavigationNotification>(
                onNotification: CurrentWidget.OnNavigationNotification ?? DefaultNavigationNotification,
                child: child);
            child = new SharedAppData(child);
            return new RootRestorationScope(
                restorationId: CurrentWidget.RestorationScopeId,
                child: child);
        }

        private void UpdateRouting()
        {
            if (UsesRouterWithDelegates)
            {
                if (CurrentWidget.RouteInformationProvider is null && RouterHost!.HasRouteInformationParser)
                {
                    _defaultRouteInformationProvider ??= new PlatformRouteInformationProvider(
                        new RouteInformation(new Uri(InitialRouteName, UriKind.RelativeOrAbsolute)));
                }
                else
                {
                    _defaultRouteInformationProvider?.Dispose();
                    _defaultRouteInformationProvider = null;
                }

                if (CurrentWidget.BackButtonDispatcher is null)
                {
                    _defaultBackButtonDispatcher ??= new RootBackButtonDispatcher();
                }

                return;
            }

            _defaultRouteInformationProvider?.Dispose();
            _defaultRouteInformationProvider = null;
            _defaultBackButtonDispatcher = null;
        }

        /// <summary>Flutter's <c>RouteInformation.location</c>: path (or "/"), query and fragment only.</summary>
        private static string LocationOf(Uri uri)
        {
            string path = uri.IsAbsoluteUri ? uri.AbsolutePath : uri.OriginalString;
            string query = string.Empty;
            string fragment = string.Empty;
            if (uri.IsAbsoluteUri)
            {
                query = uri.Query;
                fragment = uri.Fragment;
            }
            else
            {
                int hashIndex = path.IndexOf('#', StringComparison.Ordinal);
                if (hashIndex >= 0)
                {
                    fragment = path[hashIndex..];
                    path = path[..hashIndex];
                }

                int questionIndex = path.IndexOf('?', StringComparison.Ordinal);
                if (questionIndex >= 0)
                {
                    query = path[questionIndex..];
                    path = path[..questionIndex];
                }
            }

            if (path.Length == 0)
            {
                path = Navigator.DefaultRouteName;
            }

            return Uri.UnescapeDataString(path + query + fragment);
        }

        private Widget? BuildRouting()
        {
            if (RouterHost is not null)
            {
                return RouterHost.Build(EffectiveRouteInformationProvider, EffectiveBackButtonDispatcher);
            }

            if (!UsesNavigator)
            {
                return null;
            }

            NavigatorInitialRouteListFactory? initialRouteFactory =
                CurrentWidget.OnGenerateInitialRoutes == null
                    ? null
                    : (_, routeName) => CurrentWidget.OnGenerateInitialRoutes(routeName);
            return new FocusScope(
                debugLabel: "Navigator Scope",
                autofocus: true,
                child: new Navigator(
                    clipBehavior: Clip.None,
                    restorationScopeId: "nav",
                    key: CurrentWidget.NavigatorKey ?? _navigatorKey,
                    initialRouteName: InitialRouteName,
                    onGenerateRoute: GenerateRoute,
                    onGenerateInitialRoutes: initialRouteFactory,
                    onUnknownRoute: UnknownRoute,
                    observers: CurrentWidget.NavigatorObservers,
                    routeTraversalEdgeBehavior: Constants.KIsWeb
                        ? TraversalEdgeBehavior.LeaveFlutterView
                        : TraversalEdgeBehavior.ParentScope,
                    reportsRouteUpdateToEngine: true));
        }

        private bool UsesNavigator =>
            CurrentWidget.Home != null
            || CurrentWidget.Routes.Count > 0
            || CurrentWidget.OnGenerateRoute != null
            || CurrentWidget.OnUnknownRoute != null;

        private Route? GenerateRoute(RouteSettings settings)
        {
            string? routeName = settings.Name;
            WidgetBuilder? builder = null;
            if (string.Equals(routeName, "/", StringComparison.Ordinal) && CurrentWidget.Home != null)
            {
                builder = _ => CurrentWidget.Home;
            }
            else if (routeName != null)
            {
                CurrentWidget.Routes.TryGetValue(routeName, out builder);
            }

            if (builder != null)
            {
                PageRouteFactory pageRouteBuilder = CurrentWidget.PageRouteBuilder
                                                    ?? throw new InvalidOperationException(
                                                        "WidgetsApp requires pageRouteBuilder for home/routes.");
                return pageRouteBuilder(settings, builder);
            }

            return CurrentWidget.OnGenerateRoute?.Invoke(settings);
        }

        /// <summary>Dart's <c>_WidgetsAppState._onUnknownRoute</c>.</summary>
        private Route UnknownRoute(RouteSettings settings)
        {
            if (CurrentWidget.OnUnknownRoute is null)
            {
                throw new FlutterError(
                    $"Could not find a generator for route {settings} in the {GetType().Name}.\n"
                    + "Make sure your root app widget has provided a way to generate \n"
                    + "this route.\n"
                    + "Generators for routes are searched for in the following order:\n"
                    + " 1. For the \"/\" route, the \"home\" property, if non-null, is used.\n"
                    + " 2. Otherwise, the \"routes\" table is used, if it has an entry for the route.\n"
                    + " 3. Otherwise, onGenerateRoute is called. It should return a "
                    + "non-null value for any valid route not handled by \"home\" and \"routes\".\n"
                    + " 4. Finally if all else fails onUnknownRoute is called.\n"
                    + "Unfortunately, onUnknownRoute was not set.");
            }

            return CurrentWidget.OnUnknownRoute(settings)
                   ?? throw new FlutterError(
                       "The onUnknownRoute callback returned null.\n"
                       + $"When the {GetType().Name} requested the route {settings} from its "
                       + "onUnknownRoute callback, the callback returned null. Such callbacks "
                       + "must never return null.");
        }

        private static KeyEventResult HandleRootKeyEvent(FocusNode node, UI.KeyEvent @event)
        {
            if (@event is not UI.KeyDownEvent
                || !@event.LogicalKey.Equals(UI.LogicalKeyboardKey.Escape))
            {
                return KeyEventResult.Ignored;
            }

            return RawTooltip.DismissAllToolTips()
                ? KeyEventResult.Handled
                : KeyEventResult.Ignored;
        }

        public void DidChangeAppLifecycleState(AppLifecycleState state)
        {
            _appLifecycleState = state;
        }

        /// <summary>
        /// Dart's <c>_WidgetsAppState._defaultOnNavigationNotification</c>: the terminal consumer of
        /// a <see cref="NavigationNotification"/>, which tells the platform whether the framework
        /// will handle the next back gesture. It always absorbs the notification.
        /// </summary>
        private bool DefaultNavigationNotification(NavigationNotification notification)
        {
            if (_appLifecycleState is null or AppLifecycleState.Detached)
            {
                // Avoid updating the engine when the app isn't ready.
                return true;
            }

            _ = SystemNavigator.SetFrameworkHandlesBack(notification.CanHandlePop);
            return true;
        }

        private static Color Opaque(Color color)
        {
            return Color.FromARGB(byte.MaxValue, color.Red, color.Green, color.Blue);
        }
    }
}

/// <summary>
/// The router configuration a <see cref="WidgetsApp"/> was created with. Dart stores the delegates as
/// <c>Object</c>-typed fields on the widget; C# generics are invariant, so the typed pieces are captured
/// in <see cref="Build"/> and only identity-level references are kept for inspection.
/// </summary>
internal sealed class RouterHost
{
    public RouterHost(
        bool usesRouterWithDelegates,
        bool hasRouteInformationParser,
        object? routerDelegate,
        object? routeInformationParser,
        object? routerConfig,
        Func<RouteInformationProvider?, BackButtonDispatcher?, Widget> build)
    {
        UsesRouterWithDelegates = usesRouterWithDelegates;
        HasRouteInformationParser = hasRouteInformationParser;
        RouterDelegate = routerDelegate;
        RouteInformationParser = routeInformationParser;
        RouterConfig = routerConfig;
        Build = build;
    }

    public bool UsesRouterWithDelegates { get; }

    public bool HasRouteInformationParser { get; }

    public object? RouterDelegate { get; }

    public object? RouteInformationParser { get; }

    public object? RouterConfig { get; }

    public Func<RouteInformationProvider?, BackButtonDispatcher?, Widget> Build { get; }
}
