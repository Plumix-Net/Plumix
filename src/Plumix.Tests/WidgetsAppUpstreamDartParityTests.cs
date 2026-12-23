using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/app_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsAppUpstreamDartParityTests
{
    [Fact(DisplayName = "WidgetsApp with builder only")]
    public void WidgetsAppWithBuilderOnly()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new WidgetsApp(
            key: key,
            builder: (context, child) => new Placeholder(),
            color: new Color(0xFF123456)));
        Finds.OneWidget(Find.ByKey(key));
    }

    [Fact(DisplayName = "WidgetsApp default key bindings")]
    public void WidgetsAppDefaultKeyBindings()
    {
        using var tester = new FrameworkDartTester();
        bool? @checked = false;
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new WidgetsApp(
            key: key,
            builder: (context, child) => new Plumix.Material.Material(child: new Checkbox(
                value: @checked,
                autofocus: true,
                onChanged: value => @checked = value)),
            color: new Color(0xFF123456)));
        tester.Pump();
        // Wait for focus to take effect.
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        // Default key mapping worked.
        Assert.True(@checked);
    }

    [Fact(DisplayName = "WidgetsApp can override default key bindings")]
    public void WidgetsAppCanOverrideDefaultKeyBindings()
    {
        using var tester = new FrameworkDartTester();
        var action = new TestAction();
        bool? @checked = false;
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new WidgetsApp(
            key: key,
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action,
            },
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.Space)] = new TestIntent(),
            },
            builder: (context, child) => new Plumix.Material.Material(child: new Checkbox(
                value: @checked,
                autofocus: true,
                onChanged: value => @checked = value)),
            color: new Color(0xFF123456)));
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        // Default key mapping was not invoked.
        Assert.False(@checked);
        // Overridden mapping was invoked.
        Assert.Equal(1, action.Calls);
    }

    [Fact(DisplayName = "WidgetsApp default activation key mappings work")]
    public void WidgetsAppDefaultActivationKeyMappingsWork()
    {
        using var tester = new FrameworkDartTester();
        bool? @checked = false;

        tester.PumpWidget(new WidgetsApp(
            builder: (context, child) => new Plumix.Material.Material(child: new Checkbox(
                value: @checked,
                autofocus: true,
                onChanged: value => @checked = value)),
            color: new Color(0xFF123456)));
        tester.Pump();

        // Test three default buttons for the activation action.
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.True(@checked);

        // Only space is used as an activation key on web.
        if (false)
        {
            return;
        }

        @checked = false;
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.PumpAndSettle();
        Assert.True(@checked);

        @checked = false;
        tester.SendKeyEvent(LogicalKeyboardKey.NumpadEnter);
        tester.PumpAndSettle();
        Assert.True(@checked);

        @checked = false;
        tester.SendKeyEvent(LogicalKeyboardKey.GameButtonA);
        tester.PumpAndSettle();
        Assert.True(@checked);

        @checked = false;
        tester.SendKeyEvent(LogicalKeyboardKey.Select);
        tester.PumpAndSettle();
        Assert.True(@checked);
    }

    [Fact(DisplayName = "Title is not created if title is not passed and kIsWeb")]
    public void TitleIsNotCreatedIfTitleIsNotPassedAndKIsWeb()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(color: new Color(0xFF123456), builder: (context, child) => new Container()));

        Finds.NWidgets(Find.ByType<Title>(), false ? 0 : 1);
    }

    private static void ExpectFlutterError(
        GlobalKey<NavigatorState> key,
        Widget widget,
        FrameworkDartTester tester,
        string errorMessage)
    {
        tester.PumpWidget(widget);
        FlutterError error = null!;
        try
        {
            key.CurrentState!.PushNamed("/path");
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.IsAssignableFrom<FlutterError>(error);
            Assert.Equal(errorMessage, error.ToStringDeep());
        }
    }

    [DebugOnlyFact(DisplayName = "error control test push unknown route when onUnknownRoute is null")]
    public void PushUnknownRouteWhenOnUnknownRouteIsNull()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        ExpectFlutterError(
            key: key,
            tester: tester,
            widget: new MaterialApp(navigatorKey: key, home: new Container(), onGenerateRoute: _ => null),
            errorMessage: "FlutterError\n"
                + "   Could not find a generator for route RouteSettings(\"/path\", null)\n"
                + "   in the WidgetsAppState.\n"
                + "   Make sure your root app widget has provided a way to generate\n"
                + "   this route.\n"
                + "   Generators for routes are searched for in the following order:\n"
                + "    1. For the \"/\" route, the \"home\" property, if non-null, is used.\n"
                + "    2. Otherwise, the \"routes\" table is used, if it has an entry for\n"
                + "   the route.\n"
                + "    3. Otherwise, onGenerateRoute is called. It should return a\n"
                + "   non-null value for any valid route not handled by \"home\" and\n"
                + "   \"routes\".\n"
                + "    4. Finally if all else fails onUnknownRoute is called.\n"
                + "   Unfortunately, onUnknownRoute was not set.\n");
    }

    [DebugOnlyFact(DisplayName = "error control test push unknown route when onUnknownRoute returns null")]
    public void PushUnknownRouteWhenOnUnknownRouteReturnsNull()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        ExpectFlutterError(
            key: key,
            tester: tester,
            widget: new MaterialApp(
                navigatorKey: key,
                home: new Container(),
                onGenerateRoute: _ => null,
                onUnknownRoute: _ => null),
            errorMessage: "FlutterError\n"
                + "   The onUnknownRoute callback returned null.\n"
                + "   When the WidgetsAppState requested the route\n"
                + "   RouteSettings(\"/path\", null) from its onUnknownRoute callback,\n"
                + "   the callback returned null. Such callbacks must never return\n"
                + "   null.\n");
    }

    [Fact(DisplayName = "WidgetsApp can customize initial routes")]
    public void WidgetsAppCanCustomizeInitialRoutes()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new WidgetsApp(
            navigatorKey: navigatorKey,
            onGenerateInitialRoutes: initialRoute =>
            {
                Assert.Equal("/abc", initialRoute);
                return
                [
                    new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => new Text(
                        "non-regular page one")),
                    new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => new Text(
                        "non-regular page two")),
                ];
            },
            initialRoute: "/abc",
            onGenerateRoute: settings =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => new Text(
                "regular page")),
            color: new Color(0xFF123456)));
        Finds.OneWidget(Find.Text("non-regular page two"));
        Finds.Nothing(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page"));
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("non-regular page two"));
        Finds.OneWidget(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page"));
    }

    [Fact(DisplayName = "WidgetsApp.router works")]
    public void WidgetsAppRouterWorks()
    {
        using var tester = new FrameworkDartTester();
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        tester.PumpWidget(WidgetsApp.Router(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            color: new Color(0xFF123456)));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "WidgetsApp.router route information parser is optional")]
    public void WidgetsAppRouterRouteInformationParserIsOptional()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        tester.PumpWidget(WidgetsApp.Router(routerDelegate: @delegate, color: new Color(0xFF123456)));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [DebugOnlyFact(DisplayName =
        "WidgetsApp.router throw if route information provider is provided but no route information parser")]
    public void WidgetsAppRouterThrowIfRouteInformationProviderIsProvidedButNoRouteInformationPa()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(WidgetsApp.Router(
            routeInformationProvider: provider,
            routerDelegate: @delegate,
            color: new Color(0xFF123456))));
    }

    [DebugOnlyFact(DisplayName =
        "WidgetsApp.router throw if route configuration is provided along with other delegate")]
    public void WidgetsAppRouterThrowIfRouteConfigurationIsProvidedAlongWithOtherDelegate()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var routerConfig = new RouterConfig<RouteInformation>(routerDelegate: @delegate);
        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(WidgetsApp.Router(
            routerDelegate: @delegate,
            routerConfig: routerConfig,
            color: new Color(0xFF123456))));
    }

    [Fact(DisplayName = "WidgetsApp.router router config works")]
    public void WidgetsAppRouterRouterConfigWorks()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) =>
            {
                @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        var routerConfig = new RouterConfig<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            backButtonDispatcher: new RootBackButtonDispatcher());
        tester.PumpWidget(WidgetsApp.Router(routerConfig: routerConfig, color: new Color(0xFF123456)));
        Finds.OneWidget(Find.Text("initial"));

        // Simulate android back button intent.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "WidgetsApp.router has correct default")]
    public void WidgetsAppRouterHasCorrectDefault()
    {
        using var tester = new FrameworkDartTester();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(information.Uri.OriginalString),
            onPopPage: (route, result, @delegate) => true);
        tester.AddTearDown(() => @delegate.Dispose());
        tester.PumpWidget(WidgetsApp.Router(
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            color: new Color(0xFF123456)));
        Finds.OneWidget(Find.Text("/"));
    }

    [Fact(DisplayName = "WidgetsApp has correct default ScrollBehavior")]
    public void WidgetsAppHasCorrectDefaultScrollBehavior()
    {
        using var tester = new FrameworkDartTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new WidgetsApp(
            builder: (context, child) =>
            {
                capturedContext = context;
                return new Placeholder();
            },
            color: new Color(0xFF123456)));
        Assert.Equal(typeof(ScrollBehavior), ScrollConfiguration.Of(capturedContext).GetType());
    }

    [Fact(DisplayName = "basicLocaleListResolution")]
    public void BasicLocaleListResolution()
    {
        // Matches exactly for language code.
        Assert.Equal(
            new Locale("en"),
            Localizations.BasicLocaleListResolution(
                [new Locale("zh"), new Locale("un"), new Locale("en")], [new Locale("en")]));

        // Matches exactly for language code and country code.
        Assert.Equal(
            new Locale("en", "US"),
            Localizations.BasicLocaleListResolution(
                [new Locale("en"), new Locale("en", "US")], [new Locale("en", "US")]));

        // Matches language+script over language+country
        Assert.Equal(
            new Locale(languageCode: "zh", scriptCode: "Hant"),
            Localizations.BasicLocaleListResolution(
                [new Locale(languageCode: "zh", scriptCode: "Hant", countryCode: "HK")],
                [
                    new Locale(languageCode: "zh", countryCode: "HK"),
                    new Locale(languageCode: "zh", scriptCode: "Hant"),
                ]));

        // Matches exactly for language code, script code and country code.
        Assert.Equal(
            new Locale(languageCode: "zh", scriptCode: "Hant", countryCode: "TW"),
            Localizations.BasicLocaleListResolution(
                [
                    new Locale(languageCode: "zh"),
                    new Locale(languageCode: "zh", scriptCode: "Hant", countryCode: "TW"),
                ],
                [
                    new Locale(languageCode: "zh", scriptCode: "Hant", countryCode: "TW"),
                ]));

        // Selects for country code if the language code is not found in the
        // preferred locales list.
        Assert.Equal(
            new Locale(languageCode: "fr", countryCode: "tn"),
            Localizations.BasicLocaleListResolution(
                [
                    new Locale(languageCode: "en"),
                    new Locale(languageCode: "ar", countryCode: "tn"),
                ],
                [new Locale(languageCode: "fr", countryCode: "tn")]));

        // Selects first (default) locale when no match at all is found.
        Assert.Equal(
            new Locale("zh"),
            Localizations.BasicLocaleListResolution(
                [new Locale("tn")], [new Locale("zh"), new Locale("un"), new Locale("en")]));
    }

    [DebugOnlyFact(DisplayName = "WidgetsApp reports an exception if the selected locale isn't supported")]
    public void WidgetsAppReportsAnExceptionIfTheSelectedLocaleIsntSupported()
    {
        using var tester = new FrameworkDartTester();
        // flutter_tester reports these two.
        PlatformDispatcher.Instance.SetLocalesTestValue([new Locale("en", "US"), new Locale("zh", "CN")]);
        tester.AddTearDown(() => PlatformDispatcher.Instance.SetLocalesTestValue(null));
        IReadOnlyList<Locale>? localesArg = null!;
        IEnumerable<Locale> supportedLocalesArg = null!;
        tester.PumpWidget(new MaterialApp(
            localeListResolutionCallback: (locales, supportedLocales) =>
            {
                localesArg = locales;
                supportedLocalesArg = supportedLocales;
                return new Locale("C_UTF-8");
            },
            builder: (context, child) => new Placeholder(),
            color: new Color(0xFF000000)));
        // On web, `flutter test` does not guarantee a particular locale, but
        // when using `flutter_tester`, we guarantee that it's en-US, zh-CN.
        // https://github.com/flutter/flutter/issues/93290
        Assert.Equal((Locale[])[new Locale("en", "US"), new Locale("zh", "CN")], localesArg);
        Assert.Equal((Locale[])[new Locale("en", "US")], supportedLocalesArg);
        Assert.Equal(
            "Warning: This application's locale, C_UTF-8, is not supported by all of its localization delegates.",
            tester.TakeException());
    }

    [Fact(DisplayName = "WidgetsApp doesn't have dependency on MediaQuery")]
    public void WidgetsAppDoesntHaveDependencyOnMediaQuery()
    {
        using var tester = new FrameworkDartTester();
        int routeBuildCount = 0;

        Widget widget = new WidgetsApp(
            color: Color.FromARGB(255, 255, 255, 255),
            onGenerateRoute: _ => new PageRouteBuilder(pageBuilder: (_, _, _) =>
            {
                routeBuildCount++;
                return new Placeholder();
            }));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: TextScaler.Linear(10.0)),
            child: widget));

        Assert.Equal(1, routeBuildCount);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: TextScaler.Linear(20.0)),
            child: widget));

        Assert.Equal(1, routeBuildCount);
    }

    [Theory(DisplayName = "WidgetsApp provides meta based shortcuts for iOS and macOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void WidgetsAppProvidesMetaBasedShortcutsForIOSAndMacOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        var selectAllSpy = new SelectAllSpy();
        var copySpy = new CopySpy();
        var pasteSpy = new PasteSpy();
        Dictionary<Type, FlutterAction> actions = new Dictionary<Type, FlutterAction>
        {
            [typeof(SelectAllTextIntent)] = selectAllSpy,
            [typeof(CopySelectionTextIntent)] = copySpy,
            [typeof(PasteTextIntent)] = pasteSpy,
        };
        tester.PumpWidget(new WidgetsApp(
            builder: (context, child) => new Actions(
                actions: actions,
                child: new Focus(focusNode: focusNode, child: new Placeholder())),
            color: new Color(0xFF123456)));
        focusNode.RequestFocus();
        tester.Pump();
        Assert.False(selectAllSpy.Invoked);
        Assert.False(copySpy.Invoked);
        Assert.False(pasteSpy.Invoked);

        // Select all.
        tester.SendKeyDownEvent(LogicalKeyboardKey.MetaLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.MetaLeft);
        tester.Pump();

        Assert.True(selectAllSpy.Invoked);
        Assert.False(copySpy.Invoked);
        Assert.False(pasteSpy.Invoked);

        // Copy.
        tester.SendKeyDownEvent(LogicalKeyboardKey.MetaLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.MetaLeft);
        tester.Pump();

        Assert.True(selectAllSpy.Invoked);
        Assert.True(copySpy.Invoked);
        Assert.False(pasteSpy.Invoked);

        // Paste.
        tester.SendKeyDownEvent(LogicalKeyboardKey.MetaLeft);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyV);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyV);
        tester.SendKeyUpEvent(LogicalKeyboardKey.MetaLeft);
        tester.Pump();

        Assert.True(selectAllSpy.Invoked);
        Assert.True(copySpy.Invoked);
        Assert.True(pasteSpy.Invoked);
    }

    private static void SetAppLifeCycleState(AppLifecycleState state)
    {
        ByteData? message = new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
        WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, data => { });
    }

    private readonly List<bool> _frameworkHandlesBacks = [];

    private void AndroidPredictiveBackSetUp()
    {
        _frameworkHandlesBacks.Clear();
        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "SystemNavigator.setFrameworkHandlesBack")
            {
                Assert.IsAssignableFrom<bool>(methodCall.Arguments);
                _frameworkHandlesBacks.Add((bool)methodCall.Arguments!);
            }
            return Task.FromResult<object?>(null);
        });
    }

    private void AndroidPredictiveBackTearDown()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(null);
        SetAppLifeCycleState(AppLifecycleState.Resumed);
    }

    [Theory(DisplayName = "Android Predictive Back WidgetsApp calls setFrameworkHandlesBack only when app is ready")]
    [InlineData(TargetPlatform.Android)]
    public void WidgetsAppCallsSetFrameworkHandlesBackOnlyWhenAppIsReady(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        // Start in the `resumed` state, where setFrameworkHandlesBack should be
        // called like normal.
        SetAppLifeCycleState(AppLifecycleState.Resumed);

        BuildContext currentContext = null!;
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFF123456),
            builder: (context, child) =>
            {
                currentContext = context;
                return new Placeholder();
            }));

        Assert.Empty(_frameworkHandlesBacks);

        new NavigationNotification(canHandlePop: true).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.NotEmpty(_frameworkHandlesBacks);
        Assert.True(_frameworkHandlesBacks[^1]);

        new NavigationNotification(canHandlePop: false).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.False(_frameworkHandlesBacks[^1]);

        // Set the app state to inactive, where setFrameworkHandlesBack is still
        // called. This could happen when responding to a tap on a notification
        // when the app is not active and immediately navigating, for example.
        // See https://github.com/flutter/flutter/pull/154313.
        SetAppLifeCycleState(AppLifecycleState.Inactive);

        int inactiveStartCallsLength = _frameworkHandlesBacks.Count;
        new NavigationNotification(canHandlePop: true).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.Equal(inactiveStartCallsLength + 1, _frameworkHandlesBacks.Count);

        new NavigationNotification(canHandlePop: false).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.Equal(inactiveStartCallsLength + 2, _frameworkHandlesBacks.Count);

        // Set the app state to detached, where setFrameworkHandlesBack shouldn't
        // be called.
        SetAppLifeCycleState(AppLifecycleState.Detached);

        int finalCallsLength = _frameworkHandlesBacks.Count;
        new NavigationNotification(canHandlePop: true).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.Equal(finalCallsLength, _frameworkHandlesBacks.Count);

        new NavigationNotification(canHandlePop: false).Dispatch(currentContext);
        tester.PumpAndSettle();
        Assert.Equal(finalCallsLength, _frameworkHandlesBacks.Count);
    }

    [Fact(DisplayName = "WidgetsApp does not crash at zero area")]
    public void WidgetsAppDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new WidgetsApp(
            builder: (_, _) => new Text("X"),
            color: new Color(0xFFAABBCC)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<WidgetsApp>()));
    }

    private delegate Widget SimpleRouterDelegateBuilder(BuildContext context, RouteInformation information);

    private delegate bool SimpleNavigatorRouterDelegatePopPage<T>(Route route, T result,
        SimpleNavigatorRouterDelegate @delegate);

    private sealed class TestIntent : Intent
    {
        public TestIntent()
        {
        }
    }

    private sealed class TestAction : FlutterAction<Intent>
    {
        public int Calls { get; set; } = 0;

        public TestAction()
        {
        }

        public override object? Invoke(Intent intent)
        {
            Calls += 1;
            return null;
        }
    }

    private sealed class SelectAllSpy : FlutterAction<SelectAllTextIntent>
    {
        public bool Invoked { get; set; } = false;

        public override object? Invoke(SelectAllTextIntent intent)
        {
            Invoked = true;
            return null;
        }
    }

    private sealed class CopySpy : FlutterAction<CopySelectionTextIntent>
    {
        public bool Invoked { get; set; } = false;

        public override object? Invoke(CopySelectionTextIntent intent)
        {
            Invoked = true;
            return null;
        }
    }

    private sealed class PasteSpy : FlutterAction<PasteTextIntent>
    {
        public bool Invoked { get; set; } = false;

        public override object? Invoke(PasteTextIntent intent)
        {
            Invoked = true;
            return null;
        }
    }

    private sealed class SimpleRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public SimpleRouteInformationParser()
        {
        }

        public override Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            return Task.FromResult(information);
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class SimpleNavigatorRouterDelegate : PopNavigatorRouterDelegateMixin<RouteInformation>
    {
        public GlobalKey<NavigatorState> LocalNavigatorKey { get; set; } = new LabeledGlobalKey<NavigatorState>(null);

        public override GlobalKey<NavigatorState>? NavigatorKey => LocalNavigatorKey;

        private RouteInformation _routeInformation = null!;

        public SimpleRouterDelegateBuilder Builder { get; }

        public SimpleNavigatorRouterDelegatePopPage<object?> OnPopPage { get; }

        public SimpleNavigatorRouterDelegate(
            SimpleRouterDelegateBuilder builder,
            SimpleNavigatorRouterDelegatePopPage<object?> onPopPage)
        {
            Builder = builder;
            OnPopPage = onPopPage;
        }

        public RouteInformation RouteInformation => _routeInformation;

        // setter
        public void SetRouteInformation(RouteInformation newValue)
        {
            _routeInformation = newValue;
            NotifyListeners();
        }

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return Task.CompletedTask;
        }

        private bool HandlePopPage(Route route, object? data)
        {
            return OnPopPage(route, data, this);
        }

        public override Widget Build(BuildContext context)
        {
            return new Navigator(
                key: LocalNavigatorKey,
                onPopPage: HandlePopPage,
                pages:
                [
                    new MaterialPage<object?>(child: new Text("base")),
                    new MaterialPage<object?>(
                        key: new ValueKey<string>(RouteInformation.Uri.OriginalString),
                        child: Builder(context, RouteInformation)),
                ]);
        }
    }
}
