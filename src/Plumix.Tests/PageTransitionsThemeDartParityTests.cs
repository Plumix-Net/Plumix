using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.PageTransitionTestHelpers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/page_transitions_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PageTransitionsThemeDartParityTests
{
    public static TheoryData<TargetPlatform> AllPlatforms => new(Enum.GetValues<TargetPlatform>());

    private static Color LastColoredBox(FrameworkDartTester tester) =>
        tester.Widget<ColoredBox>(Find.ByType<ColoredBox>().Last).Color;

    [Fact]
    public void DefaultPageTransitionsThemePlatform()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Text("home")));
        PageTransitionsTheme theme = Theme.Of(tester.Element(Find.Text("home"))).PageTransitionsTheme;
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            Assert.Equal(platform != TargetPlatform.Fuchsia, theme.Builders.ContainsKey(platform));
        }
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DefaultPageTransitionsThemeBuildsACupertinoPageTransition(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(routes: PushRoutes()));

        Assert.Equal(platform, Theme.Of(tester.Element(Find.Text("push"))).Platform);
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());
    }

    [Fact]
    public void DefaultPageTransitionsThemeBuildsAFadeForwardsPageTransitionForAndroid()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(routes: PushRoutes()));

        Assert.Equal(TargetPlatform.Android, Theme.Of(tester.Element(Find.Text("push"))).Platform);
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BackgroundColorWhenFadeForwardsPageTransitionBuilderIsUsed(bool overrideColor)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData(
            pageTransitionsTheme: new PageTransitionsTheme(Everywhere(new FadeForwardsPageTransitionsBuilder(
                backgroundColor: overrideColor ? MaterialColors.LightGreen : null))),
            colorScheme: new ThemeData().ColorScheme with { Surface = MaterialColors.Pink });
        tester.PumpWidget(new MaterialApp(theme: theme, routes: PushRoutes()));
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.Pump(Ms(400));

        Color expected = overrideColor ? MaterialColors.LightGreen : MaterialColors.Pink;
        Assert.Equal(expected, LastColoredBox(tester));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());
    }

    [Theory]
    [InlineData(1.0, 0.0, 0.0, 1.0, 0.25, 0.0)] // Forward secondary animation: fades out between 0 and 0.25.
    [InlineData(0.0, 1.0, 0.75, 0.0, 1.0, 1.0)] // Reverse secondary animation: fades in between 0.75 and 1.0.
    public void FadeForwardsDelegatedTransitionOpacity(
        double begin,
        double end,
        double firstValue,
        double firstOpacity,
        double secondValue,
        double secondOpacity)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        using var controller = new AnimationController(duration: Ms(100), vsync: new TestVSync());
        Animation<double> animation = new Tween<double>(begin: begin, end: end).Animate(controller);
        Animation<double> secondaryAnimation = new Tween<double>(begin: end, end: begin).Animate(controller);

        tester.PumpWidget(new MediaQuery(
            new MediaQueryData(),
            new Builder(context => new FadeForwardsPageTransitionsBuilder().DelegatedTransition!(
                context,
                animation,
                secondaryAnimation,
                false,
                new SizedBox())!)));

        RenderAnimatedOpacity renderOpacity = tester
            .Element(Find.ByType<SizedBox>())
            .FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!;

        controller.SetValue(firstValue);
        tester.Pump();
        Assert.Equal(firstOpacity, renderOpacity.Opacity.Value);

        controller.SetValue(secondValue);
        tester.Pump();
        Assert.Equal(secondOpacity, renderOpacity.Opacity.Value);
    }

    [Fact]
    public void FadeForwardsPageTransitionBuilderDoesNotUseColoredBoxForNonOpaqueRoutes()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new FadeForwardsPageTransitionsBuilder(backgroundColor: MaterialColors.LightGreen)),
            home: new Builder(context => new Material.Material(child: new TextButton(
                onPressed: () => Navigator.Of(context).Push(new PageRouteBuilder(
                    opaque: false,
                    pageBuilder: (_, _, _) => new Material.Material(child: new TextButton(
                        onPressed: () => Navigator.Of(context).Push(
                            new MaterialPageRoute(builder: _ => new Text("page b"))),
                        child: new Text("push b"))))),
                child: new Text("push a"))))));

        tester.Tap(Find.Text("push a"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("push b"));
        tester.Pump(Ms(400));

        void ExpectNoColoredBox() => Finds.Nothing(Find.ByWidgetPredicate(
            widget => widget is ColoredBox box && box.Color == MaterialColors.LightGreen));

        ExpectNoColoredBox();
        tester.PumpAndSettle();

        Navigator.Of(tester.Element(Find.Text("page b"))).Pop();
        tester.PumpAndSettle(Ms(400));
        ExpectNoColoredBox();
    }

    [Fact]
    public void FadeForwardsPageTransitionBuilderPaintsItsBackgroundOnlyWhileAnimating()
    {
        // Upstream: 'FadeForwardsPageTransitionBuilder default duration is 800ms'.
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new FadeForwardsPageTransitionsBuilder()),
            routes: PushRoutes()));
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.Pump(Ms(799));
        Finds.Nothing(Find.Text("page b"));
        Assert.NotEqual(MaterialColors.Transparent, LastColoredBox(tester));

        tester.Pump(Ms(801));
        Finds.OneWidget(Find.Text("page b"));
        Assert.Equal(MaterialColors.Transparent, LastColoredBox(tester));
    }

    [Fact]
    public void CupertinoPageTransitionsBuilderDefaultDurationIs500Ms()
    {
        using var scope = new PlatformScope(TargetPlatform.IOS);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new CupertinoPageTransitionsBuilder()),
            routes: PushRoutes()));
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.Pump();
        tester.Pump(Ms(499));
        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);

        tester.Pump(Ms(10));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
    }

    [Fact]
    public void AnimationDurationChangesAccordinglyWhenPageTransitionBuilderChanges()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();

        static Widget BuildApp(PageTransitionsBuilder builder)
        {
            Dictionary<string, WidgetBuilder> routes = PushRoutes();
            routes["/b"] = context => new Material.Material(child: new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                children:
                [
                    new TextButton(child: new Text("pop"), onPressed: () => Navigator.Of(context).Pop()),
                    new Text("page b"),
                ]));
            return new MaterialApp(theme: ThemeWith(builder), routes: routes);
        }

        tester.PumpWidget(BuildApp(new FadeForwardsPageTransitionsBuilder()));
        Finds.OneWidget(Transition<FadeForwardsPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.Pump(Ms(799));
        Finds.Nothing(Find.Text("page b"));
        Assert.NotEqual(MaterialColors.Transparent, LastColoredBox(tester));

        tester.Pump(Ms(801));
        Finds.OneWidget(Find.Text("page b"));
        Assert.Equal(MaterialColors.Transparent, LastColoredBox(tester));

        tester.PumpWidget(BuildApp(new FadeUpwardsPageTransitionsBuilder()));
        tester.PumpAndSettle();
        Finds.OneWidget(Transition<FadeUpwardsPageTransition>());

        tester.Tap(Find.Text("pop"));
        tester.Pump(Ms(299));
        Finds.OneWidget(Find.Text("page b"));
        Finds.Nothing(Find.ByType<ColoredBox>());

        tester.Pump(Ms(301));
        Finds.Nothing(Find.Text("page b"));
        Finds.OneWidget(Find.Text("push"));
        Finds.Nothing(Find.ByType<ColoredBox>());
    }

    [Fact]
    public void CupertinoPageTransitionOnAndroidDoesNotBlockGesturesOnBackswipe()
    {
        // Also upstream's 'PageTransitionsTheme override builds a CupertinoPageTransition on android'.
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new CupertinoPageTransitionsBuilder()),
            routes: PushRoutes()));

        Assert.Equal(TargetPlatform.Android, Theme.Of(tester.Element(Find.Text("push"))).Platform);
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());

        tester.PumpAndSettle(TimeSpan.FromMinutes(1));
        TestGesture gesture = tester.StartGesture(new Offset(5.0, 100.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(400.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle(TimeSpan.FromMinutes(1));
        Finds.OneWidget(Find.Text("push"));

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
    }

    [Fact]
    public void PageTransitionsThemeOverrideBuildsAFadeUpwardsTransition()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new FadeUpwardsPageTransitionsBuilder()),
            routes: PushRoutes()));
        Finds.OneWidget(Transition<FadeUpwardsPageTransition>());

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Transition<FadeUpwardsPageTransition>());
    }

    private static Widget TwoPages(
        PageTransitionsBuilder builder,
        bool secondRouteAllowSnapshotting = true) => new MaterialApp(
        theme: ThemeWith(builder),
        onGenerateRoute: settings => settings.Name == "/"
            ? new MaterialPageRoute(builder: _ => new Material.Material(child: new Text("Page 1")))
            : new MaterialPageRoute(
                builder: _ => new Material.Material(child: new Text("Page 2")),
                allowSnapshotting: secondRouteAllowSnapshotting));

    // When snapshotting is on, the OpacityLayer and TransformLayer are not applied directly.
    private static bool IsTransitioningWithSnapshotting(FrameworkDartTester tester, string text)
    {
        List<Layer> layers = SnapshotLayers(tester, Find.Text(text));
        return !(layers.OfType<OpacityLayer>().Count() == 1 && layers.OfType<TransformLayer>().Count() == 1);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ZoomPageTransitionsBuilderRouteSnapshottingBehavior(bool allowSnapshotting)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(new ZoomPageTransitionsBuilder(allowSnapshotting: allowSnapshotting)));

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.Equal(allowSnapshotting, IsTransitioningWithSnapshotting(tester, "Page 1"));
        Assert.Equal(allowSnapshotting, IsTransitioningWithSnapshotting(tester, "Page 2"));
        tester.PumpAndSettle();

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.Equal(allowSnapshotting, IsTransitioningWithSnapshotting(tester, "Page 2"));
        Assert.Equal(allowSnapshotting, IsTransitioningWithSnapshotting(tester, "Page 1"));
    }

    [Fact]
    public void PageRouteAllowSnapshottingFalseOverridesZoomPageTransitionsBuilderAllowSnapshotting()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(new ZoomPageTransitionsBuilder(), secondRouteAllowSnapshotting: false));

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(IsTransitioningWithSnapshotting(tester, "Page 1"));
        Assert.False(IsTransitioningWithSnapshotting(tester, "Page 2"));
        tester.PumpAndSettle();
    }

    [Fact]
    public void ZoomPageTransitionOnlyCausesChildWidgetBuiltOnce()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        int builtCount = 0;
        Dictionary<string, WidgetBuilder> routes = PushRoutes();
        routes["/b"] = _ => new StatefulBuilder((context, _) =>
        {
            builtCount++;
            return new TextButton(child: new Text("pop"), onPressed: () => Navigator.Of(context).Pop());
        });
        tester.PumpWidget(new MaterialApp(theme: ThemeWith(new ZoomPageTransitionsBuilder()), routes: routes));

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Assert.Equal(1, builtCount);

        tester.Tap(Find.Text("pop"));
        tester.PumpAndSettle();
        Assert.Equal(1, builtCount);
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void PredictiveBackGesturesPopTheRouteOnAllPlatforms(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(routes: PushRoutes()));
        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));

        StartBackGesture();
        tester.Pump();
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));

        UpdateBackGesture();
        tester.PumpAndSettle();
        // Only Android's transition shows both pages while "peeking".
        Finds.NWidgets(Find.Text("push"), platform == TargetPlatform.Android ? 1 : 0);
        Finds.OneWidget(Find.Text("page b"));

        CommitBackGesture();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("push"));
        Finds.Nothing(Find.Text("page b"));
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void PredictiveBackIsTheDefaultOnAndroid(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(routes: PushRoutes()));
        PageTransitionsTheme theme = Theme.Of(tester.Element(Find.Text("push"))).PageTransitionsTheme;
        Assert.Equal(
            platform == TargetPlatform.Android,
            theme.Builders.GetValueOrDefault(platform) is PredictiveBackPageTransitionsBuilder);
    }

    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void PredictiveBackFallsBackToFadeForwardsPageTransition(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        bool android = platform == TargetPlatform.Android;

        void ExpectTransitions(int predictive, int fallback)
        {
            Finds.NWidgets(Transition<PredictiveBackSharedElementPageTransition>(), predictive);
            Finds.NWidgets(Transition<FadeForwardsPageTransition>(), fallback);
        }

        tester.PumpWidget(new MaterialApp(
            routes: PushRoutes(),
            theme: ThemeWith(new PredictiveBackPageTransitionsBuilder())));
        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));

        // Only Android sends system back gestures.
        if (android)
        {
            StartBackGesture();
            tester.Pump();
        }

        ExpectTransitions(android ? 1 : 0, android ? 0 : 1);
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));

        if (android)
        {
            UpdateBackGesture();
            tester.PumpAndSettle();
        }

        Finds.NWidgets(Find.Text("push"), android ? 1 : 0);
        Finds.OneWidget(Find.Text("page b"));
        ExpectTransitions(android ? 2 : 0, android ? 0 : 1);

        if (android)
        {
            CommitBackGesture();
        }
        else
        {
            SystemPop();
        }

        tester.Pump();
        Finds.OneWidget(Find.Text("push"));
        Finds.OneWidget(Find.Text("page b"));
        ExpectTransitions(android ? 2 : 0, android ? 0 : 2);

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("push"));
        Finds.Nothing(Find.Text("page b"));
        ExpectTransitions(0, 1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ZoomPageTransitionsBuilderScrimColor(bool developerProvided)
    {
        // Upstream runs both variants on every platform with an identical builder map.
        using var tester = new FrameworkDartTester();
        var surface = Color.FromARGB(255, 195, 255, 0);
        Color scrim = developerProvided ? MaterialColors.Red : surface;

        static Widget Back(BuildContext context) => new Center(child: new ElevatedButton(
            onPressed: () => Navigator.Of(context).Pop(),
            child: new Text("Back to home route...")));

        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = context => new Material.Material(child: new Scaffold(
                appBar: new AppBar(title: new Text("Home Page")),
                body: new Center(child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children:
                    [
                        new ElevatedButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/scaffolded"),
                            child: new Text("Route with scaffold!")),
                        new ElevatedButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/not-scaffolded"),
                            child: new Text("Route with NO scaffold!")),
                    ])))),
            ["/scaffolded"] = context => new Material.Material(child: new Scaffold(
                appBar: new AppBar(title: new Text("Scaffolded Page")),
                body: Back(context))),
            ["/not-scaffolded"] = context => new Material.Material(child: Back(context)),
        };
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.Blue, surface: surface),
                pageTransitionsTheme: new PageTransitionsTheme(Everywhere(new ZoomPageTransitionsBuilder(
                    backgroundColor: developerProvided ? scrim : null)))),
            routes: routes));

        tester.Tap(Find.Text("Route with scaffold!"));
        tester.Pump();
        tester.Pump(Ms(75));
        AssertPaintsColor(tester, scrim, 0.122);
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Back to home route..."));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Route with NO scaffold!"));
        tester.Pump();
        tester.Pump(Ms(125));
        AssertPaintsColor(tester, scrim, 0.596);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Back to home route..."));
    }

    // flutter_test compares recorded colours by their 8-bit channels.
    internal static void AssertPaintsColor(FrameworkDartTester tester, Color color, double opacity)
    {
        uint expected = color.WithOpacity(opacity).ToARGB32();
        Assert.Contains(
            tester.RecordPaint(Find.ByType<MaterialApp>()),
            call => call.Method == "drawRect" && call.Color?.ToARGB32() == expected);
    }

    [Fact]
    public void CanInteractWithIncomingRouteDuringFadeForwardsBackNavigation()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = PushRoutes();
        routes["/b"] = context => new Material.Material(child: new TextButton(
            child: new Text("go back"),
            onPressed: () => Navigator.Of(context).Pop()));
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new FadeForwardsPageTransitionsBuilder()),
            routes: routes));

        tester.Tap(Find.Text("push"));
        tester.Pump();
        tester.Pump(Ms(801));
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("go back"));

        tester.Tap(Find.Text("go back"));
        tester.Pump();
        tester.Pump(Ms(400));
        Finds.OneWidget(Find.Text("push"));
        Finds.OneWidget(Find.Text("go back"));

        // In the middle of the transition, tap to go back to the second route.
        tester.Tap(Find.Text("push"));
        tester.Pump();
        tester.Pump(Ms(401));
        Finds.OneWidget(Find.Text("push"));
        Finds.OneWidget(Find.Text("go back"));

        tester.Pump();
        tester.Pump(Ms(400));
        Finds.Nothing(Find.Text("push"));
        Finds.OneWidget(Find.Text("go back"));
    }

    // Partially transparent OpacityLayers. When the page under one is snapshotted, the layer contains only a
    // single picture (the image draw), which lets the engine apply the opacity without a saveLayer.
    private static List<OpacityLayer> FadingLayers(FrameworkDartTester tester) =>
        WalkLayers(tester.RenderView.DebugLayer!)
        .OfType<OpacityLayer>()
        .Where(layer => layer.Alpha is > 0 and < 255)
        .ToList();

    private static bool ContainsOnlyAPicture(OpacityLayer layer) =>
        layer.FirstChild is PictureLayer && ReferenceEquals(layer.FirstChild, layer.LastChild);

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void FadeForwardsSnapshotsRoutesOnlyWhileAnimating(bool builderAllows, bool secondRouteAllows)
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(
            new FadeForwardsPageTransitionsBuilder(allowSnapshotting: builderAllows),
            secondRouteAllows));
        Assert.False(IsSnapshotting(tester, "Page 1"));

        void ExpectMidTransition()
        {
            Assert.Equal(builderAllows, IsSnapshotting(tester, "Page 1"));
            Assert.Equal(builderAllows && secondRouteAllows, IsSnapshotting(tester, "Page 2"));
            List<OpacityLayer> layers = FadingLayers(tester);
            Assert.Equal(2, layers.Count);
            Assert.Equal(!builderAllows ? 0 : secondRouteAllows ? 2 : 1, layers.Count(ContainsOnlyAPicture));
        }

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(Ms(45));
        ExpectMidTransition();
        tester.PumpAndSettle();
        Assert.False(IsSnapshotting(tester, "Page 2"));

        if (!secondRouteAllows)
        {
            return;
        }

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(45));
        ExpectMidTransition();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Assert.False(IsSnapshotting(tester, "Page 1"));
    }

    [Fact]
    public void OpenUpwardsPageTransitionRevealsTheNewPageFromTheBottom()
    {
        // C#-only: upstream has no test for OpenUpwardsPageTransitionsBuilder; the numbers are its constants.
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(new OpenUpwardsPageTransitionsBuilder()));
        double restingTop = tester.GetTopLeft(Find.Text("Page 1")).Dy;

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(Ms(60));
        Assert.True(tester.GetTopLeft(Find.Text("Page 2")).Dy > restingTop);
        Assert.True(tester.GetTopLeft(Find.Text("Page 1")).Dy < restingTop);
        double revealed = tester.GetSize(Find.Ancestor(
            of: Find.Text("Page 2"),
            matching: Find.ByType<ClipRect>()).First).Height;
        Assert.InRange(revealed, 1.0, 599.0);

        tester.PumpAndSettle();
        Assert.Equal(restingTop, tester.GetTopLeft(Find.Text("Page 2")).Dy);
        Finds.Nothing(Find.Text("Page 1"));
    }
}
