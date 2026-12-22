// Dart parity source: cupertino_ui/test/app_test.dart and tab_test.dart (cupertino_ui 1.1.7).
// CupertinoAppTests and CupertinoTabViewTests cover the rest.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoAppDartParityTests : CupertinoDartTestBase
{
    private static void SendPopRoute() => ServicesBinding.Instance.DefaultBinaryMessenger.HandlePlatformMessage(
        SystemChannels.Navigation.Name,
        SystemChannels.Navigation.Codec.EncodeMethodCall(new MethodCall("popRoute")),
        _ => { });

    private static RouteInformation Info(string uri) => new(new Uri(uri, UriKind.Relative));

    [Fact(DisplayName = "Heroes work")]
    public void HeroesWork()
    {
        Tester.PumpWidget(new CupertinoApp(home: new ListView(children:
        [
            new Hero(tag: "a", child: new Text("foo")),
            new Builder(builder: context => new CupertinoButton(
                child: new Text("next"),
                onPressed: () => Navigator.Push(context, new CupertinoPageRoute<object?>(
                    builder: _ => new Hero(tag: "a", child: new Text("foo")))))),
        ])));
        TapText("next");
        Tester.Pump();
        Tester.Pump(Ms(100));
        // During the hero transition, the hero widget is lifted off of both page routes and exists as its own
        // overlay on top of both routes.
        Finds.OneWidget(Find.WidgetWithText<Navigator>("foo"));
    }

    [Fact(DisplayName = "Has default cupertino localizations")]
    public void HasDefaultCupertinoLocalizations()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Builder(builder: context => new Column(children:
        [
            new Text(CupertinoLocalizations.Of(context).SelectAllButtonLabel),
            new Text(CupertinoLocalizations.Of(context).DatePickerMediumDate(new DateTime(2018, 10, 4))),
        ]))));
        Finds.OneWidget(Find.Text("Select All"));
        Finds.OneWidget(Find.Text("Thu Oct 4 "));
    }

    [Fact(DisplayName = "Can customize initial routes")]
    public void CanCustomizeInitialRoutes()
    {
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new CupertinoApp(
            navigatorKey: navigatorKey,
            onGenerateInitialRoutes: initialRoute =>
            {
                Assert.Equal("/abc", initialRoute);
                return
                [
                    new PageRouteBuilder((_, _, _) => new Text("non-regular page one")),
                    new PageRouteBuilder((_, _, _) => new Text("non-regular page two")),
                ];
            },
            initialRoute: "/abc",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = _ => new Text("regular page one"),
                ["/abc"] = _ => new Text("regular page two"),
            }));
        Finds.OneWidget(Find.Text("non-regular page two"));
        Finds.Nothing(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page one"));
        Finds.Nothing(Find.Text("regular page two"));

        navigatorKey.CurrentState!.Pop();
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("non-regular page two"));
        Finds.OneWidget(Find.Text("non-regular page one"));
        Finds.Nothing(Find.Text("regular page one"));
        Finds.Nothing(Find.Text("regular page two"));
    }

    [Fact(DisplayName = "CupertinoApp.navigatorKey can be updated")]
    public void NavigatorKeyCanBeUpdated()
    {
        var key1 = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new CupertinoApp(navigatorKey: key1, home: new Placeholder()));
        Assert.NotNull(key1.CurrentState);
        var key2 = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new CupertinoApp(navigatorKey: key2, home: new Placeholder()));
        Assert.NotNull(key2.CurrentState);
        Assert.Null(key1.CurrentState);
    }

    private SimpleNavigatorRouterDelegate NewRouterDelegate() =>
        Track(new SimpleNavigatorRouterDelegate { RouteInformation = Info("initial") }, value => value.Dispose());

    private PlatformRouteInformationProvider NewRouteInformationProvider() =>
        Track(new PlatformRouteInformationProvider(Info("initial")), value => value.Dispose());

    [Theory(DisplayName = "CupertinoApp.router works, with onNavigationNotification, without a parser and with a config")]
    [InlineData("parser")]
    [InlineData("onNavigationNotification")]
    [InlineData("noParser")]
    [InlineData("config")]
    public void RouterWorks(string variant)
    {
        SimpleNavigatorRouterDelegate routerDelegate = NewRouterDelegate();
        var parser = new SimpleRouteInformationParser();
        int navigationCount = 0;
        Tester.PumpWidget(variant switch
        {
            "noParser" => CupertinoApp.Router(routerDelegate: routerDelegate),
            "config" => CupertinoApp.Router(routerConfig: new RouterConfig<RouteInformation>(
                routeInformationProvider: NewRouteInformationProvider(),
                routeInformationParser: parser,
                routerDelegate: routerDelegate,
                backButtonDispatcher: new RootBackButtonDispatcher())),
            _ => CupertinoApp.Router(
                routeInformationProvider: NewRouteInformationProvider(),
                routeInformationParser: parser,
                routerDelegate: routerDelegate,
                onNavigationNotification: variant == "parser"
                    ? null
                    : _ =>
                    {
                        navigationCount += 1;
                        return true;
                    }),
        });
        Finds.OneWidget(Find.Text("initial"));
        int navigationCountAfterBuild = navigationCount;

        // Simulate android back button intent.
        SendPopRoute();
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
        if (variant == "onNavigationNotification")
        {
            Assert.True(navigationCountAfterBuild > 0);
            Assert.True(navigationCount > navigationCountAfterBuild);
        }
    }

    [DebugOnlyFact(DisplayName = "CupertinoApp.router throw if route information provider is provided but no route "
        + "information parser, or route configuration is provided along with other delegate")]
    public void RouterThrowsOnConflictingConfiguration()
    {
        SimpleNavigatorRouterDelegate routerDelegate = NewRouterDelegate();
        BuildErrors.Throws<AssertionError>(() => Tester.PumpWidget(CupertinoApp.Router(
            routeInformationProvider: NewRouteInformationProvider(),
            routerDelegate: routerDelegate)));
        BuildErrors.Throws<AssertionError>(() => Tester.PumpWidget(CupertinoApp.Router(
            routerDelegate: routerDelegate,
            routerConfig: new RouterConfig<RouteInformation>(routerDelegate: routerDelegate))));
    }

    private BuildContext PumpAndCapture(Func<Widget, Widget> app)
    {
        BuildContext? captured = null;
        Tester.PumpWidget(app(new Builder(builder: context =>
        {
            captured = context;
            return new Placeholder();
        })));
        return captured!;
    }

    [Fact(DisplayName = "CupertinoApp has correct default ScrollBehavior, multitouchDragStrategy and "
        + "KeyboardDismissBehavior, and can override them")]
    public void ScrollBehaviorDefaultsAndOverrides()
    {
        BuildContext context = PumpAndCapture(home => new CupertinoApp(home: home));
        ScrollBehavior behavior = ScrollConfiguration.Of(context);
        Assert.IsType<CupertinoScrollBehavior>(behavior);
        Assert.Equal(MultitouchDragStrategy.AverageBoundaryPointers, behavior.GetMultitouchDragStrategy(context));
        Assert.Equal(ScrollViewKeyboardDismissBehavior.Manual, behavior.GetKeyboardDismissBehavior(context));

        context = PumpAndCapture(home => new CupertinoApp(
            scrollBehavior: new CupertinoScrollBehavior().CopyWith(
                keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.OnDrag),
            home: home));
        Assert.Equal(
            ScrollViewKeyboardDismissBehavior.OnDrag,
            ScrollConfiguration.Of(context).GetKeyboardDismissBehavior(context));

        context = PumpAndCapture(home => new CupertinoApp(scrollBehavior: new MockScrollBehavior(), home: home));
        behavior = ScrollConfiguration.Of(context);
        Assert.IsType<MockScrollBehavior>(behavior);
        Assert.IsType<NeverScrollableScrollPhysics>(behavior.GetScrollPhysics(context));
    }

    [Fact(DisplayName = "When `useInheritedMediaQuery` is true an existing MediaQuery is used if one is available")]
    public void UseInheritedMediaQuery()
    {
        BuildContext? captured = null;
        var uniqueKey = new UniqueKey();
        Tester.PumpWidget(new MediaQuery(
            key: uniqueKey,
            data: new MediaQueryData(),
            child: new CupertinoApp(
                useInheritedMediaQuery: true,
                builder: (context, _) =>
                {
                    captured = context;
                    return new Placeholder();
                },
                color: new Color(0xFF123456))));
        Assert.Equal(uniqueKey, captured!.DependOnInheritedWidgetOfExactType<MediaQuery>()?.Key);
    }

    [Theory(DisplayName = "CupertinoApp uses the dark/light SystemUIOverlayStyle when the background is light/dark")]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void SystemUiOverlayStyleFollowsTheBackground(Brightness brightness)
    {
        SystemUiOverlayStyle expected =
            brightness == Brightness.Light ? SystemUiOverlayStyle.Dark : SystemUiOverlayStyle.Light;
        Tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new CupertinoPageScaffold(child: new Text("Hello"))));
        Assert.Equal(expected, SystemChrome.LatestStyle);
    }

    [Theory(DisplayName = "CupertinoApp uses the dark/light SystemUIOverlayStyle when theme brightness is null and the "
        + "system is in light/dark mode")]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void SystemUiOverlayStyleFollowsThePlatform(Brightness brightness)
    {
        Tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: brightness),
            child: new CupertinoApp(builder: (_, _) => new Placeholder())));
        Assert.Equal(
            brightness == Brightness.Light ? SystemUiOverlayStyle.Dark : SystemUiOverlayStyle.Light,
            SystemChrome.LatestStyle);
    }

    private void OverrideBrightness(Brightness brightness)
    {
        Brightness? previous = FoundationDebug.DebugBrightnessOverride;
        FoundationDebug.DebugBrightnessOverride = brightness;
        AddTearDown(() => FoundationDebug.DebugBrightnessOverride = previous);
    }

    [DebugOnlyFact(DisplayName = "Text color is correctly resolved when CupertinoThemeData.brightness is null")]
    public void TextColorIsResolvedWhenBrightnessIsNull()
    {
        OverrideBrightness(Brightness.Dark);
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Text("Hello"))));
        var paragraph = (RenderParagraph)Tester.Element(Find.Text("Hello")).FindRenderObject()!;
        CupertinoDynamicColor textColor = Assert.IsType<CupertinoDynamicColor>(paragraph.Text.Style!.Color);

        BuildContext context = PumpAndCapture(home => new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: home));
        // The string representations of the colors do not have to be identical, but their effective colors do.
        Assert.Equal(CupertinoColors.Label.ResolveFrom(context).Value, textColor.Value);
    }

    [DebugOnlyFact(DisplayName = "Cursor color is resolved when CupertinoThemeData.brightness is null")]
    public void CursorColorIsResolvedWhenBrightnessIsNull()
    {
        OverrideBrightness(Brightness.Dark);
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = Track(new TextEditingController(), value => value.Dispose());
        Tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(primaryColor: CupertinoColors.ActiveOrange),
            home: new CupertinoPageScaffold(child: new Builder(builder: context => new EditableText(
                backgroundCursorColor: DefaultSelectionStyle.Of(context).SelectionColor!,
                cursorColor: DefaultSelectionStyle.Of(context).CursorColor!,
                controller: controller,
                focusNode: focusNode,
                style: new TextStyle())))));
        RenderEditable editable = Tester.AllElements()
            .Select(element => element.RenderObject)
            .OfType<RenderEditable>()
            .First();
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveOrange.DarkColor.WithAlpha(0), editable.CursorColor!);
    }

    [DebugOnlyTheory(DisplayName = "Assert in buildScrollbar that controller != null when using it")]
    [MemberData(nameof(AllPlatforms))]
    public void BuildScrollbarAssertsAController(TargetPlatform platform)
    {
        SetPlatform(platform);
        BuildContext context = PumpAndCapture(home => new ScrollConfiguration(
            behavior: new CupertinoScrollBehavior().CopyWith(scrollbars: false),
            child: new SingleChildScrollView(child: home)));
        var details = new ScrollableDetails(AxisDirection.Down);
        void Build() => new CupertinoScrollBehavior().BuildScrollbar(context, new Container(), details);
        if (platform is TargetPlatform.Android or TargetPlatform.Fuchsia or TargetPlatform.IOS)
        {
            // Does not throw if we aren't using it.
            Build();
        }
        else
        {
            Assert.Throws<AssertionError>(Build);
        }
    }

    [Fact(DisplayName = "CupertinoApp and CupertinoTabView do not crash at zero area")]
    public void DoesNotCrashAtZeroArea()
    {
        Tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new CupertinoApp(home: new Text("X")))));
        Assert.Equal(default, Tester.GetSize(Find.ByType<CupertinoApp>()));

        Tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(
            child: new CupertinoTabView(builder: _ => new Text("X"))))));
        Assert.Equal(default, Tester.GetSize(Find.ByType<CupertinoTabView>()));
    }

    // -------------------------------------------------------------------------------------------- tab_test.dart

    [DebugOnlyFact(DisplayName = "Use onUnknownRoute")]
    public void UseOnUnknownRoute()
    {
        string? unknownForRouteCalled = null;
        BuildErrors.Throws<FlutterError>(() => Tester.PumpWidget(new CupertinoApp(
            home: new CupertinoTabView(onUnknownRoute: settings =>
            {
                unknownForRouteCalled = settings.Name;
                return null;
            }))));
        Assert.Equal("/", unknownForRouteCalled);
    }

    private FlutterError PushUnknownRoute(RouteFactory? onUnknownRoute)
    {
        var key = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTabView(
            navigatorKey: key,
            builder: _ => new Text("first route"),
            onUnknownRoute: onUnknownRoute)));
        return BuildErrors.Throws<FlutterError>(() => _ = key.CurrentState!.PushNamed("/2"));
    }

    [DebugOnlyFact(DisplayName = "Throws FlutterError when onUnknownRoute is null")]
    public void ThrowsWhenOnUnknownRouteIsNull() => Assert.Equal(
        "FlutterError\n"
        + "   Could not find a generator for route RouteSettings(\"/2\", null) in\n"
        + "   the CupertinoTabViewState.\n"
        + "   Generators for routes are searched for in the following order:\n"
        + "    1. For the \"/\" route, the \"builder\" property, if non-null, is\n"
        + "   used.\n"
        + "    2. Otherwise, the \"routes\" table is used, if it has an entry for\n"
        + "   the route.\n"
        + "    3. Otherwise, onGenerateRoute is called. It should return a\n"
        + "   non-null value for any valid route not handled by \"builder\" and\n"
        + "   \"routes\".\n"
        + "    4. Finally if all else fails onUnknownRoute is called.\n"
        + "   Unfortunately, onUnknownRoute was not set.\n",
        FrameworkDartTester.IgnoringHashCodes(PushUnknownRoute(null).ToStringDeep()));

    [DebugOnlyFact(DisplayName = "Throws FlutterError when onUnknownRoute returns null")]
    public void ThrowsWhenOnUnknownRouteReturnsNull() => Assert.Equal(
        "FlutterError\n"
        + "   The onUnknownRoute callback returned null.\n"
        + "   When the CupertinoTabViewState requested the route\n"
        + "   RouteSettings(\"/2\", null) from its onUnknownRoute callback, the\n"
        + "   callback returned null. Such callbacks must never return null.\n",
        FrameworkDartTester.IgnoringHashCodes(PushUnknownRoute(_ => null).ToStringDeep()));

    [Fact(DisplayName = "Navigator of CupertinoTabView restores state")]
    public void NavigatorOfCupertinoTabViewRestoresState()
    {
        Tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "app",
            home: new CupertinoTabView(
                restorationScopeId: "tab",
                builder: context => new CupertinoButton(
                    child: new Text("home"),
                    onPressed: () => Navigator.Of(context).RestorablePushNamed("/2")),
                routes: new Dictionary<string, WidgetBuilder> { ["/2"] = _ => new Text("second route") })));
        void ExpectShown(string shown, string hidden)
        {
            Finds.OneWidget(Find.Text(shown));
            Finds.Nothing(Find.Text(hidden));
        }

        void PopSecond()
        {
            Navigator.Of(Tester.Element(Find.Text("second route"))).Pop();
            Tester.PumpAndSettle();
        }

        TapTextAndSettle("home");
        ExpectShown("second route", "home");
        TestRestorationData data = Tester.GetRestorationData();
        Tester.RestartAndRestore();
        ExpectShown("second route", "home");
        PopSecond();
        ExpectShown("home", "second route");
        Tester.RestoreFrom(data);
        ExpectShown("second route", "home");
        PopSecond();
        ExpectShown("home", "second route");
    }

    [Fact(DisplayName = "Handles Android back button")]
    public void HandlesAndroidBackButton()
    {
        var key = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items:
            [
                new BottomNavigationBarItem(label: "", icon: new Text("1")),
                new BottomNavigationBarItem(label: "", icon: new Text("2")),
            ]),
            tabBuilder: (_, _) => new PopScope<object?>(
                canPop: false,
                child: new CupertinoTabView(navigatorKey: key, builder: _ => new Text("first route"))))));
        Finds.OneWidget(Find.Text("first route"));
        // Simulate android back button intent.
        SendPopRoute();
        Tester.PumpAndSettle();
        // Navigator didn't pop, so first route is still visible.
        Finds.OneWidget(Find.Text("first route"));
    }

    private sealed class MockScrollBehavior : ScrollBehavior
    {
        public override ScrollPhysics GetScrollPhysics(BuildContext context) => new NeverScrollableScrollPhysics();
    }

    private sealed class SimpleRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public override Task<RouteInformation> ParseRouteInformation(RouteInformation routeInformation) =>
            Task.FromResult(routeInformation);

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration) => configuration;
    }

    private sealed class SimpleNavigatorRouterDelegate : PopNavigatorRouterDelegateMixin<RouteInformation>
    {
        private RouteInformation _routeInformation = null!;

        public override GlobalKey<NavigatorState> NavigatorKey { get; } = new LabeledGlobalKey<NavigatorState>(null);

        public RouteInformation RouteInformation
        {
            get => _routeInformation;
            set
            {
                _routeInformation = value;
                NotifyListeners();
            }
        }

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return Task.CompletedTask;
        }

        public override Widget Build(BuildContext context) => new Navigator(
            key: NavigatorKey,
            onPopPage: (route, result) =>
            {
                RouteInformation = Info("popped");
                return route.DidPop(result);
            },
            pages:
            [
                // We need at least two pages for the pop to propagate through. Otherwise, the navigator will bubble
                // the pop to the system navigator.
                new CupertinoPage<object?>(child: new Text("base")),
                new CupertinoPage<object?>(
                    key: new ValueKey<string>(RouteInformation.Uri.ToString()),
                    child: new Text(RouteInformation.Uri.ToString())),
            ]);
    }
}
