using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/app.dart

public enum ThemeMode
{
    System,
    Light,
    Dark,
}

/// <summary>The getters of Dart's <c>ThemeMode</c>.</summary>
internal static class ThemeModeExtensions
{
    extension(ThemeMode mode)
    {
        /// <summary>Whether this is <see cref="ThemeMode.System"/>.</summary>
        public bool IsSystem => mode == ThemeMode.System;

        /// <summary>Whether this is <see cref="ThemeMode.Light"/>.</summary>
        public bool IsLight => mode == ThemeMode.Light;

        /// <summary>Whether this is <see cref="ThemeMode.Dark"/>.</summary>
        public bool IsDark => mode == ThemeMode.Dark;
    }
}

public sealed class MaterialApp : StatefulWidget
{
    private static readonly IReadOnlyList<Locale> DefaultSupportedLocalesValue =
        [new Locale("en", "US")];

    private static TextStyle ErrorTextStyle { get; } = new(
        FontFamily: "monospace",
        FontSize: 48.0,
        Color: Color.FromARGB(0xD0, 0xFF, 0x00, 0x00),
        FontWeight: FontWeight.W900);

    public MaterialApp(
        GlobalKey<NavigatorState>? navigatorKey = null,
        GlobalKey<ScaffoldMessengerState>? scaffoldMessengerKey = null,
        Widget? home = null,
        IReadOnlyDictionary<string, WidgetBuilder>? routes = null,
        string? initialRoute = null,
        RouteFactory? onGenerateRoute = null,
        AppInitialRouteListFactory? onGenerateInitialRoutes = null,
        RouteFactory? onUnknownRoute = null,
        Func<NavigationNotification, bool>? onNavigationNotification = null,
        IReadOnlyList<NavigatorObserver>? navigatorObservers = null,
        TransitionBuilder? builder = null,
        string title = "",
        GenerateAppTitle? onGenerateTitle = null,
        Color? color = null,
        ThemeData? theme = null,
        ThemeData? darkTheme = null,
        ThemeData? highContrastTheme = null,
        ThemeData? highContrastDarkTheme = null,
        ThemeMode themeMode = ThemeMode.System,
        TimeSpan? themeAnimationDuration = null,
        Curve? themeAnimationCurve = null,
        Locale? locale = null,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates = null,
        LocaleListResolutionCallback? localeListResolutionCallback = null,
        LocaleResolutionCallback? localeResolutionCallback = null,
        IReadOnlyList<Locale>? supportedLocales = null,
        bool debugShowMaterialGrid = false,
        bool showPerformanceOverlay = false,
        bool showSemanticsDebugger = false,
        bool debugShowCheckedModeBanner = true,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts = null,
        IReadOnlyDictionary<Type, FlutterAction>? actions = null,
        string? restorationScopeId = null,
        ScrollBehavior? scrollBehavior = null,
        bool useInheritedMediaQuery = false,
        AnimationStyle? themeAnimationStyle = null,
        Key? key = null) : base(key)
    {
        TimeSpan effectiveThemeAnimationDuration =
            themeAnimationDuration ?? AnimatedTheme.DefaultDuration;
        if (effectiveThemeAnimationDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(themeAnimationDuration));
        }

        IReadOnlyDictionary<string, WidgetBuilder> effectiveRoutes =
            routes ?? new Dictionary<string, WidgetBuilder>();
        IReadOnlyList<NavigatorObserver> effectiveObservers = navigatorObservers ?? [];
        if (home != null && onGenerateInitialRoutes != null)
        {
            throw new ArgumentException(
                "Home and onGenerateInitialRoutes cannot both be specified.",
                nameof(onGenerateInitialRoutes));
        }

        if (home != null && effectiveRoutes.ContainsKey("/"))
        {
            throw new ArgumentException("Home and a '/' route cannot both be specified.", nameof(routes));
        }

        bool hasRoutes = home != null
                         || effectiveRoutes.Count > 0
                         || onGenerateRoute != null
                         || onUnknownRoute != null;
        // Dart's WidgetsApp content assert is always met by MaterialApp, which hands WidgetsApp its
        // own non-null `_materialBuilder`, so a MaterialApp with neither routes nor a builder is valid.
        if (!hasRoutes
            && (navigatorKey != null || initialRoute != null || effectiveObservers.Count > 0))
        {
            throw new ArgumentException(
                "Navigator properties cannot be used when builder is the only application content.");
        }

        NavigatorKey = navigatorKey;
        ScaffoldMessengerKey = scaffoldMessengerKey;
        Home = home;
        Routes = effectiveRoutes;
        InitialRoute = initialRoute;
        OnGenerateRoute = onGenerateRoute;
        OnGenerateInitialRoutes = onGenerateInitialRoutes;
        OnUnknownRoute = onUnknownRoute;
        OnNavigationNotification = onNavigationNotification;
        NavigatorObservers = effectiveObservers;
        Builder = builder;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        OnGenerateTitle = onGenerateTitle;
        Color = color;
        Theme = theme;
        DarkTheme = darkTheme;
        HighContrastTheme = highContrastTheme;
        HighContrastDarkTheme = highContrastDarkTheme;
        ThemeMode = themeMode;
        ThemeAnimationDuration = effectiveThemeAnimationDuration;
        ThemeAnimationCurve = themeAnimationCurve ?? Curves.Linear;
        Locale = locale;
        LocalizationsDelegates = localizationsDelegates ?? [];
        LocaleListResolutionCallback = localeListResolutionCallback;
        LocaleResolutionCallback = localeResolutionCallback;
        SupportedLocales = supportedLocales ?? DefaultSupportedLocalesValue;
        if (SupportedLocales.Count == 0)
        {
            throw new ArgumentException("Supported locales cannot be empty.", nameof(supportedLocales));
        }

        DebugShowMaterialGrid = debugShowMaterialGrid;
        ShowPerformanceOverlay = showPerformanceOverlay;
        ShowSemanticsDebugger = showSemanticsDebugger;
        DebugShowCheckedModeBanner = debugShowCheckedModeBanner;
        Shortcuts = shortcuts;
        Actions = actions;
        RestorationScopeId = restorationScopeId;
        ScrollBehavior = scrollBehavior;
        UseInheritedMediaQuery = useInheritedMediaQuery;
        ThemeAnimationStyle = themeAnimationStyle;
    }

    /// <summary>
    /// Dart's <c>MaterialApp.router</c> named constructor. C# has no named constructors, and generics are
    /// invariant, so the router delegates are captured by a generic factory (see
    /// <see cref="WidgetsApp.Router{T}"/>).
    /// </summary>
    public static MaterialApp Router<T>(
        RouterDelegate<T>? routerDelegate = null,
        RouteInformationParser<T>? routeInformationParser = null,
        RouteInformationProvider? routeInformationProvider = null,
        RouterConfig<T>? routerConfig = null,
        BackButtonDispatcher? backButtonDispatcher = null,
        GlobalKey<ScaffoldMessengerState>? scaffoldMessengerKey = null,
        TransitionBuilder? builder = null,
        string title = "",
        GenerateAppTitle? onGenerateTitle = null,
        Func<NavigationNotification, bool>? onNavigationNotification = null,
        Color? color = null,
        ThemeData? theme = null,
        ThemeData? darkTheme = null,
        ThemeData? highContrastTheme = null,
        ThemeData? highContrastDarkTheme = null,
        ThemeMode themeMode = ThemeMode.System,
        TimeSpan? themeAnimationDuration = null,
        Curve? themeAnimationCurve = null,
        Locale? locale = null,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates = null,
        LocaleListResolutionCallback? localeListResolutionCallback = null,
        LocaleResolutionCallback? localeResolutionCallback = null,
        IReadOnlyList<Locale>? supportedLocales = null,
        bool debugShowMaterialGrid = false,
        bool showPerformanceOverlay = false,
        bool showSemanticsDebugger = false,
        bool debugShowCheckedModeBanner = true,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts = null,
        IReadOnlyDictionary<Type, FlutterAction>? actions = null,
        string? restorationScopeId = null,
        ScrollBehavior? scrollBehavior = null,
        bool useInheritedMediaQuery = false,
        AnimationStyle? themeAnimationStyle = null,
        Key? key = null)
    {
        if (routerDelegate is null && routerConfig is null)
        {
            throw new ArgumentException(
                "Either one of routerDelegate or routerConfig must be provided.",
                nameof(routerDelegate));
        }

        RouterHost host = WidgetsApp.CreateRouterHost(
            routerDelegate,
            routeInformationParser,
            routeInformationProvider,
            routerConfig,
            backButtonDispatcher);

        return new MaterialApp(
            routerHost: host,
            routeInformationProvider: routeInformationProvider,
            backButtonDispatcher: backButtonDispatcher,
            scaffoldMessengerKey: scaffoldMessengerKey,
            builder: builder,
            title: title,
            onGenerateTitle: onGenerateTitle,
            onNavigationNotification: onNavigationNotification,
            color: color,
            theme: theme,
            darkTheme: darkTheme,
            highContrastTheme: highContrastTheme,
            highContrastDarkTheme: highContrastDarkTheme,
            themeMode: themeMode,
            themeAnimationDuration: themeAnimationDuration,
            themeAnimationCurve: themeAnimationCurve,
            locale: locale,
            localizationsDelegates: localizationsDelegates,
            localeListResolutionCallback: localeListResolutionCallback,
            localeResolutionCallback: localeResolutionCallback,
            supportedLocales: supportedLocales,
            debugShowMaterialGrid: debugShowMaterialGrid,
            showPerformanceOverlay: showPerformanceOverlay,
            showSemanticsDebugger: showSemanticsDebugger,
            debugShowCheckedModeBanner: debugShowCheckedModeBanner,
            shortcuts: shortcuts,
            actions: actions,
            restorationScopeId: restorationScopeId,
            scrollBehavior: scrollBehavior,
            useInheritedMediaQuery: useInheritedMediaQuery,
            themeAnimationStyle: themeAnimationStyle,
            key: key);
    }

    private MaterialApp(
        RouterHost routerHost,
        RouteInformationProvider? routeInformationProvider,
        BackButtonDispatcher? backButtonDispatcher,
        GlobalKey<ScaffoldMessengerState>? scaffoldMessengerKey,
        TransitionBuilder? builder,
        string title,
        GenerateAppTitle? onGenerateTitle,
        Func<NavigationNotification, bool>? onNavigationNotification,
        Color? color,
        ThemeData? theme,
        ThemeData? darkTheme,
        ThemeData? highContrastTheme,
        ThemeData? highContrastDarkTheme,
        ThemeMode themeMode,
        TimeSpan? themeAnimationDuration,
        Curve? themeAnimationCurve,
        Locale? locale,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates,
        LocaleListResolutionCallback? localeListResolutionCallback,
        LocaleResolutionCallback? localeResolutionCallback,
        IReadOnlyList<Locale>? supportedLocales,
        bool debugShowMaterialGrid,
        bool showPerformanceOverlay,
        bool showSemanticsDebugger,
        bool debugShowCheckedModeBanner,
        IReadOnlyDictionary<ShortcutActivator, Intent>? shortcuts,
        IReadOnlyDictionary<Type, FlutterAction>? actions,
        string? restorationScopeId,
        ScrollBehavior? scrollBehavior,
        bool useInheritedMediaQuery,
        AnimationStyle? themeAnimationStyle,
        Key? key) : base(key)
    {
        TimeSpan effectiveThemeAnimationDuration =
            themeAnimationDuration ?? AnimatedTheme.DefaultDuration;
        if (effectiveThemeAnimationDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(themeAnimationDuration));
        }

        RouterHostConfiguration = routerHost;
        RouteInformationProvider = routeInformationProvider;
        BackButtonDispatcher = backButtonDispatcher;
        Routes = new Dictionary<string, WidgetBuilder>();
        NavigatorObservers = [];
        ScaffoldMessengerKey = scaffoldMessengerKey;
        Builder = builder;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        OnGenerateTitle = onGenerateTitle;
        OnNavigationNotification = onNavigationNotification;
        Color = color;
        Theme = theme;
        DarkTheme = darkTheme;
        HighContrastTheme = highContrastTheme;
        HighContrastDarkTheme = highContrastDarkTheme;
        ThemeMode = themeMode;
        ThemeAnimationDuration = effectiveThemeAnimationDuration;
        ThemeAnimationCurve = themeAnimationCurve ?? Curves.Linear;
        Locale = locale;
        LocalizationsDelegates = localizationsDelegates ?? [];
        LocaleListResolutionCallback = localeListResolutionCallback;
        LocaleResolutionCallback = localeResolutionCallback;
        SupportedLocales = supportedLocales ?? DefaultSupportedLocalesValue;
        if (SupportedLocales.Count == 0)
        {
            throw new ArgumentException("Supported locales cannot be empty.", nameof(supportedLocales));
        }

        DebugShowMaterialGrid = debugShowMaterialGrid;
        ShowPerformanceOverlay = showPerformanceOverlay;
        ShowSemanticsDebugger = showSemanticsDebugger;
        DebugShowCheckedModeBanner = debugShowCheckedModeBanner;
        Shortcuts = shortcuts;
        Actions = actions;
        RestorationScopeId = restorationScopeId;
        ScrollBehavior = scrollBehavior;
        UseInheritedMediaQuery = useInheritedMediaQuery;
        ThemeAnimationStyle = themeAnimationStyle;
    }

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

    public GlobalKey<ScaffoldMessengerState>? ScaffoldMessengerKey { get; }

    public Widget? Home { get; }

    public IReadOnlyDictionary<string, WidgetBuilder> Routes { get; }

    public string? InitialRoute { get; }

    public RouteFactory? OnGenerateRoute { get; }

    public AppInitialRouteListFactory? OnGenerateInitialRoutes { get; }

    public RouteFactory? OnUnknownRoute { get; }

    public Func<NavigationNotification, bool>? OnNavigationNotification { get; }

    public IReadOnlyList<NavigatorObserver> NavigatorObservers { get; }

    public TransitionBuilder? Builder { get; }

    public string Title { get; }

    public GenerateAppTitle? OnGenerateTitle { get; }

    public Color? Color { get; }

    public ThemeData? Theme { get; }

    public ThemeData? DarkTheme { get; }

    public ThemeData? HighContrastTheme { get; }

    public ThemeData? HighContrastDarkTheme { get; }

    public ThemeMode ThemeMode { get; }

    public TimeSpan ThemeAnimationDuration { get; }

    public Curve ThemeAnimationCurve { get; }

    public Locale? Locale { get; }

    public IReadOnlyList<LocalizationsDelegate> LocalizationsDelegates { get; }

    public LocaleListResolutionCallback? LocaleListResolutionCallback { get; }

    public LocaleResolutionCallback? LocaleResolutionCallback { get; }

    public IReadOnlyList<Locale> SupportedLocales { get; }

    public bool DebugShowMaterialGrid { get; }

    public bool ShowPerformanceOverlay { get; }

    public bool ShowSemanticsDebugger { get; }

    public bool DebugShowCheckedModeBanner { get; }

    public IReadOnlyDictionary<ShortcutActivator, Intent>? Shortcuts { get; }

    public IReadOnlyDictionary<Type, FlutterAction>? Actions { get; }

    public string? RestorationScopeId { get; }

    public ScrollBehavior? ScrollBehavior { get; }

    public bool UseInheritedMediaQuery { get; }

    public AnimationStyle? ThemeAnimationStyle { get; }

    /// <summary>Dart's `MaterialApp.createMaterialHeroController`.</summary>
    public static HeroController CreateMaterialHeroController()
    {
        return new HeroController(
            createRectTween: (Rect? begin, Rect? end) => new MaterialRectArcTween(begin: begin, end: end));
    }

    public override State CreateState() => new MaterialAppState();

    private sealed class MaterialAppState : State<MaterialApp>
    {
        private HeroController _heroController = null!;

        private MaterialApp CurrentWidget => (MaterialApp)StateWidget;

        public override void InitState()
        {
            base.InitState();
            _heroController = CreateMaterialHeroController();
        }

        public override void Dispose()
        {
            _heroController.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            Color materialColor = CurrentWidget.Color
                                  ?? CurrentWidget.Theme?.PrimaryColor
                                  ?? Colors.Blue;
            var delegates = new List<LocalizationsDelegate>(CurrentWidget.LocalizationsDelegates)
            {
                DefaultMaterialLocalizations.Delegate,
                DefaultCupertinoLocalizations.Delegate,
            };

            Widget result = CurrentWidget.RouterHostConfiguration is not null
                ? new WidgetsApp(
                    color: materialColor,
                    routerHost: CurrentWidget.RouterHostConfiguration,
                    routeInformationProvider: CurrentWidget.RouteInformationProvider,
                    backButtonDispatcher: CurrentWidget.BackButtonDispatcher,
                    builder: BuildMaterialShell,
                    title: CurrentWidget.Title,
                    onGenerateTitle: CurrentWidget.OnGenerateTitle,
                    onNavigationNotification: CurrentWidget.OnNavigationNotification,
                    textStyle: ErrorTextStyle,
                    locale: CurrentWidget.Locale,
                    localizationsDelegates: delegates,
                    localeListResolutionCallback: CurrentWidget.LocaleListResolutionCallback,
                    localeResolutionCallback: CurrentWidget.LocaleResolutionCallback,
                    supportedLocales: CurrentWidget.SupportedLocales,
                    showPerformanceOverlay: CurrentWidget.ShowPerformanceOverlay,
                    showSemanticsDebugger: CurrentWidget.ShowSemanticsDebugger,
                    debugShowWidgetInspector: false,
                    debugShowCheckedModeBanner: CurrentWidget.DebugShowCheckedModeBanner,
                    exitWidgetSelectionButtonBuilder: ExitWidgetSelectionButtonBuilder,
                    moveExitWidgetSelectionButtonBuilder: MoveExitWidgetSelectionButtonBuilder,
                    tapBehaviorButtonBuilder: TapBehaviorButtonBuilder,
                    shortcuts: CurrentWidget.Shortcuts,
                    actions: CurrentWidget.Actions,
                    restorationScopeId: CurrentWidget.RestorationScopeId,
                    useInheritedMediaQuery: CurrentWidget.UseInheritedMediaQuery,
                    key: null)
                : new WidgetsApp(
                    navigatorKey: CurrentWidget.NavigatorKey,
                    navigatorObservers: CurrentWidget.NavigatorObservers,
                    pageRouteBuilder: (settings, builder) => new MaterialPageRoute(
                        builder: builder,
                        settings: settings),
                    home: CurrentWidget.Home,
                    routes: CurrentWidget.Routes,
                    initialRoute: CurrentWidget.InitialRoute,
                    onGenerateRoute: CurrentWidget.OnGenerateRoute,
                    onGenerateInitialRoutes: CurrentWidget.OnGenerateInitialRoutes,
                    onUnknownRoute: CurrentWidget.OnUnknownRoute,
                    onNavigationNotification: CurrentWidget.OnNavigationNotification,
                    builder: BuildMaterialShell,
                    title: CurrentWidget.Title,
                    onGenerateTitle: CurrentWidget.OnGenerateTitle,
                    textStyle: ErrorTextStyle,
                    color: materialColor,
                    locale: CurrentWidget.Locale,
                    localizationsDelegates: delegates,
                    localeListResolutionCallback: CurrentWidget.LocaleListResolutionCallback,
                    localeResolutionCallback: CurrentWidget.LocaleResolutionCallback,
                    supportedLocales: CurrentWidget.SupportedLocales,
                    showPerformanceOverlay: CurrentWidget.ShowPerformanceOverlay,
                    showSemanticsDebugger: CurrentWidget.ShowSemanticsDebugger,
                    debugShowCheckedModeBanner: CurrentWidget.DebugShowCheckedModeBanner,
                    exitWidgetSelectionButtonBuilder: ExitWidgetSelectionButtonBuilder,
                    moveExitWidgetSelectionButtonBuilder: MoveExitWidgetSelectionButtonBuilder,
                    tapBehaviorButtonBuilder: TapBehaviorButtonBuilder,
                    shortcuts: CurrentWidget.Shortcuts,
                    actions: CurrentWidget.Actions,
                    restorationScopeId: CurrentWidget.RestorationScopeId,
                    useInheritedMediaQuery: CurrentWidget.UseInheritedMediaQuery);

            if (CurrentWidget.DebugShowMaterialGrid)
            {
                result = new GridPaper(
                    color: Color.FromARGB(0xE0, 0xF9, 0xBB, 0xE0),
                    interval: 8.0,
                    subdivisions: 1,
                    child: result);
            }

            return new ScrollConfiguration(
                behavior: CurrentWidget.ScrollBehavior ?? new MaterialScrollBehavior(),
                child: new HeroControllerScope(controller: _heroController, child: result));
        }

        private Widget ExitWidgetSelectionButtonBuilder(
            BuildContext context,
            Action onPressed,
            string semanticsLabel,
            GlobalKey key)
        {
            return MaterialInspectorButton.Filled(
                onPressed: onPressed,
                semanticsLabel: semanticsLabel,
                icon: Icons.Close,
                isDarkTheme: IsDarkTheme(context),
                buttonKey: key);
        }

        private Widget MoveExitWidgetSelectionButtonBuilder(
            BuildContext context,
            Action onPressed,
            string semanticsLabel,
            bool usesDefaultAlignment = true)
        {
            return MaterialInspectorButton.IconOnly(
                onPressed: onPressed,
                semanticsLabel: semanticsLabel,
                icon: usesDefaultAlignment ? Icons.ArrowRight : Icons.ArrowLeft,
                isDarkTheme: IsDarkTheme(context));
        }

        private Widget TapBehaviorButtonBuilder(
            BuildContext context,
            Action onPressed,
            string semanticsLabel,
            bool selectionOnTapEnabled)
        {
            return MaterialInspectorButton.Toggle(
                onPressed: onPressed,
                semanticsLabel: semanticsLabel,
                // This unicode icon is also used for the Cupertino-styled button and for
                // DevTools. It should be updated in all 3 places if changed.
                icon: new IconData(0x1F74A),
                isDarkTheme: IsDarkTheme(context),
                toggledOn: selectionOnTapEnabled);
        }

        private bool IsDarkTheme(BuildContext context)
        {
            return CurrentWidget.ThemeMode == ThemeMode.Dark
                || (CurrentWidget.ThemeMode == ThemeMode.System
                    && MediaQuery.PlatformBrightnessOf(context) == Brightness.Dark);
        }

        private Widget BuildMaterialShell(BuildContext context, Widget? child)
        {
            ThemeData theme = ResolveTheme(context);
            TextSelectionThemeData selectionTheme = theme.TextSelectionTheme;
            Color effectiveSelectionColor = selectionTheme.SelectionColor
                                            ?? WithOpacity(theme.ColorScheme.Primary, 0.40);
            Color effectiveCursorColor = selectionTheme.CursorColor ?? theme.ColorScheme.Primary;

            Widget childWidget = child ?? new SizedBox();
            if (CurrentWidget.Builder != null)
            {
                childWidget = new Builder(
                    builder: builderContext => CurrentWidget.Builder(builderContext, child));
            }

            childWidget = new ScaffoldMessenger(
                key: CurrentWidget.ScaffoldMessengerKey,
                child: new DefaultSelectionStyle(
                    selectionColor: effectiveSelectionColor,
                    cursorColor: effectiveCursorColor,
                    child: childWidget));

            if (!Equals(CurrentWidget.ThemeAnimationStyle, AnimationStyle.NoAnimation))
            {
                childWidget = new AnimatedTheme(
                    data: theme,
                    duration: CurrentWidget.ThemeAnimationStyle?.Duration
                              ?? CurrentWidget.ThemeAnimationDuration,
                    curve: CurrentWidget.ThemeAnimationStyle?.Curve
                           ?? CurrentWidget.ThemeAnimationCurve,
                    child: childWidget);
            }
            else
            {
                childWidget = new Theme(theme, childWidget);
            }

            return childWidget;
        }

        private ThemeData ResolveTheme(BuildContext context)
        {
            MediaQueryData? mediaQuery = MediaQuery.MaybeOf(context);
            bool useDarkTheme = CurrentWidget.ThemeMode == ThemeMode.Dark
                                || (CurrentWidget.ThemeMode == ThemeMode.System
                                    && mediaQuery?.PlatformBrightness == Brightness.Dark);
            bool highContrast = mediaQuery?.HighContrast ?? false;
            ThemeData? theme = null;
            if (useDarkTheme && highContrast)
            {
                theme = CurrentWidget.HighContrastDarkTheme;
            }

            if (useDarkTheme)
            {
                theme ??= CurrentWidget.DarkTheme;
            }
            else if (highContrast)
            {
                theme = CurrentWidget.HighContrastTheme;
            }

            theme ??= CurrentWidget.Theme ?? new ThemeData();
            SystemChrome.SetSystemUIOverlayStyle(
                theme.Brightness == Brightness.Dark ? SystemUiOverlayStyle.Light : SystemUiOverlayStyle.Dark);
            return theme;
        }

private static Color WithOpacity(Color color, double opacity) => color.WithOpacity(opacity);
    }
}

/// <summary>The Material-styled button of the widget inspector's on-device selection mode.</summary>
/// <remarks>Flutter's private <c>_MaterialInspectorButton</c> (material_ui app.dart).</remarks>
internal sealed class MaterialInspectorButton : InspectorButton
{
    private static readonly EdgeInsets ButtonPadding = EdgeInsets.Zero;

    private static readonly BoxConstraints ButtonConstraints = BoxConstraints.TightFor(
        width: ButtonSize,
        height: ButtonSize);

    private MaterialInspectorButton(
        Action onPressed,
        string semanticsLabel,
        IconData icon,
        bool isDarkTheme,
        InspectorButtonVariant variant,
        GlobalKey? buttonKey = null,
        bool? toggledOn = null)
        : base(onPressed, semanticsLabel, icon, variant, buttonKey, toggledOn)
    {
        IsDarkTheme = isDarkTheme;
    }

    public bool IsDarkTheme { get; }

    /// <summary>Flutter's <c>_MaterialInspectorButton.filled</c>.</summary>
    public static MaterialInspectorButton Filled(
        Action onPressed,
        string semanticsLabel,
        IconData icon,
        bool isDarkTheme,
        GlobalKey? buttonKey = null) =>
        new(onPressed, semanticsLabel, icon, isDarkTheme, InspectorButtonVariant.Filled, buttonKey: buttonKey);

    /// <summary>Flutter's <c>_MaterialInspectorButton.toggle</c>.</summary>
    public static MaterialInspectorButton Toggle(
        Action onPressed,
        string semanticsLabel,
        IconData icon,
        bool isDarkTheme,
        bool toggledOn = true) =>
        new(onPressed, semanticsLabel, icon, isDarkTheme, InspectorButtonVariant.Toggle, toggledOn: toggledOn);

    /// <summary>Flutter's <c>_MaterialInspectorButton.iconOnly</c>.</summary>
    public static MaterialInspectorButton IconOnly(
        Action onPressed,
        string semanticsLabel,
        IconData icon,
        bool isDarkTheme) =>
        new(onPressed, semanticsLabel, icon, isDarkTheme, InspectorButtonVariant.IconOnly);

    public override Widget Build(BuildContext context)
    {
        return new IconButton(
            key: ButtonKey,
            onPressed: OnPressed,
            iconSize: IconSizeForVariant,
            padding: ButtonPadding,
            constraints: ButtonConstraints,
            style: SelectionButtonsIconStyle(context),
            icon: new Icon(Icon, semanticLabel: SemanticsLabel));
    }

    private ButtonStyle SelectionButtonsIconStyle(BuildContext context)
    {
        Color foreground = ForegroundColor(context);
        Color background = BackgroundColor(context);

        return IconButton.StyleFrom(
            foregroundColor: foreground,
            backgroundColor: background,
            side: BorderSideFor(foreground),
            tapTargetSize: MaterialTapTargetSize.Padded);
    }

    private BorderSide? BorderSideFor(Color color)
    {
        return Variant switch
        {
            InspectorButtonVariant.Filled or InspectorButtonVariant.IconOnly => null,
            _ => ToggledOn == false ? new BorderSide(color: color) : null,
        };
    }

    protected override Color ForegroundColor(BuildContext context)
    {
        Color primaryColor = PrimaryColor(context);
        Color secondaryColor = SecondaryColor(context);
        return Variant switch
        {
            InspectorButtonVariant.Filled => primaryColor,
            InspectorButtonVariant.IconOnly => secondaryColor,
            _ => !ToggledOn!.Value ? secondaryColor : primaryColor,
        };
    }

    protected override Color BackgroundColor(BuildContext context)
    {
        Color secondaryColor = SecondaryColor(context);
        return Variant switch
        {
            InspectorButtonVariant.Filled => secondaryColor,
            InspectorButtonVariant.IconOnly => Colors.Transparent,
            _ => !ToggledOn!.Value ? Colors.Transparent : secondaryColor,
        };
    }

    private Color PrimaryColor(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        return IsDarkTheme ? theme.ColorScheme.OnPrimaryContainer : theme.ColorScheme.PrimaryContainer;
    }

    private Color SecondaryColor(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        return IsDarkTheme ? theme.ColorScheme.PrimaryContainer : theme.ColorScheme.OnPrimaryContainer;
    }
}
