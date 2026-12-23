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

// Dart parity source: material_ui/test/page_test.dart (material_ui 1.11.1). The two golden tests of the zoom
// transition's re-rasterization are not ported: goldens depend on Flutter's rasterizer.

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialPageDartParityTests
{
    private static Widget TwoPages(Func<string, Widget> content) => new MaterialApp(
        home: content("Page 1"),
        routes: new Dictionary<string, WidgetBuilder> { ["/next"] = _ => content("Page 2") });

    private static Widget MaterialText(string text) => new Material.Material(child: new Text(text));

    private static Widget ScaffoldText(string text) => new Scaffold(body: new Text(text));

    private static Offset TopLeft(FrameworkDartTester tester, string text) => tester.GetTopLeft(Find.Text(text));

    private static Offset ScaffoldTopLeft(FrameworkDartTester tester, string text) => tester.GetTopLeft(
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Scaffold>()));

    private static TestGesture Touch(FrameworkDartTester tester, double x, double y) =>
        tester.StartGesture(new Offset(x, y), PointerDeviceKind.Touch);

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestPageTransitionCupertinoPageTransition(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(MaterialText));
        Offset initial = TopLeft(tester, "Page 1");

        void ExpectHorizontalSlide()
        {
            Offset page1 = TopLeft(tester, "Page 1");
            Offset page2 = TopLeft(tester, "Page 2");
            Assert.True(page1.Dx < initial.Dx);
            Assert.Equal(initial.Dy, page1.Dy);
            Assert.Equal(initial.Dy, page2.Dy);
            Assert.True(page2.Dx > initial.Dx);
        }

        _ = NavigatorOf(tester).PushNamed("/next");
        tester.Pump();
        tester.Pump(Ms(150));
        ExpectHorizontalSlide();

        // The edge shadow is a run of 1px rects covering 5% of the page width to the left of page 2.
        RenderDecoratedBox box = tester.Element(Find.Text("Page 2"))
            .FindAncestorRenderObjectOfType<RenderDecoratedBox>()!;
        PaintPattern shadow = PaintPattern.Paints;
        for (int i = 0; i < 0.05 * 800; i++)
        {
            shadow = shadow.Rect(rect: Rect.FromLTWH(-i - 1.0, 0.0, 1.0, 600));
        }

        PaintAssert.Paints(box, shadow);

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(100));
        ExpectHorizontalSlide();

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        Assert.Equal(initial, TopLeft(tester, "Page 1"));
    }

    [Fact]
    public void TestPageTransitionZoomPageTransitionWithoutRasterization()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new ZoomPageTransitionsBuilder()),
            onGenerateRoute: settings => new MaterialPageRoute(
                allowSnapshotting: false,
                builder: _ => MaterialText(settings.Name == "/" ? "Page 1" : "Page 2"))));

        double Scale(string text) => SnapshotLayers(tester, Find.Text(text))
            .OfType<TransformLayer>().First().Transform.Storage[0];
        int Alpha(string text) => SnapshotLayers(tester, Find.Text(text)).OfType<OpacityLayer>().First().Alpha!.Value;

        _ = NavigatorOf(tester).PushNamed("/next");
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(Scale("Page 1") > 1.0);
        Assert.True(Scale("Page 2") < 1.0);
        Assert.True(Alpha("Page 2") < 255);

        tester.Pump(Ms(250));
        tester.Pump(Ms(1));
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(Scale("Page 1") > 1.0);
        Assert.True(Scale("Page 2") < 1.0);
        Assert.True(Alpha("Page 2") < 255);

        tester.Pump(Ms(200));
        tester.Pump(Ms(1));
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Fact]
    public void ZoomPageTransitionWithRasterizationDisablesSnapshottingForEnterRoute()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();

        bool IsTransitioningWithoutSnapshotting(string text)
        {
            List<Layer> layers = SnapshotLayers(tester, Find.Text(text));
            return layers.OfType<OpacityLayer>().Count() == 1 && layers.OfType<TransformLayer>().Count() == 1;
        }

        // The scrim and the snapshot image are the only two layers.
        bool IsSnapshotted(string text)
        {
            List<Layer> layers = SnapshotLayers(tester, Find.Text(text));
            return layers.Count == 2
                   && layers.OfType<OffsetLayer>().Count() == 1
                   && layers.OfType<PictureLayer>().Count() == 1;
        }

        tester.PumpWidget(new MaterialApp(
            theme: ThemeWith(new ZoomPageTransitionsBuilder(allowEnterRouteSnapshotting: false)),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/1"] = _ => MaterialText("Page 1"),
                ["/2"] = _ => MaterialText("Page 2"),
            },
            initialRoute: "/1"));
        Assert.False(IsSnapshotted("Page 1"));

        _ = NavigatorOf(tester).PushNamed("/2");
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(IsSnapshotted("Page 1"));
        Assert.True(IsTransitioningWithoutSnapshotting("Page 2"));

        tester.PumpAndSettle();
        Assert.False(IsSnapshotted("Page 2"));

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(IsTransitioningWithoutSnapshotting("Page 1"));
        Assert.True(IsSnapshotted("Page 2"));

        tester.PumpAndSettle();
        Assert.False(IsSnapshotted("Page 1"));
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestFullscreenDialogTransition(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: MaterialText("Page 1")));
        Offset initial = TopLeft(tester, "Page 1");

        void ExpectVerticalSlide()
        {
            Assert.Equal(initial, TopLeft(tester, "Page 1"));
            Assert.Equal(initial.Dx, TopLeft(tester, "Page 2").Dx);
            Assert.True(TopLeft(tester, "Page 2").Dy > initial.Dy);
        }

        _ = NavigatorOf(tester).Push(new MaterialPageRoute(_ => MaterialText("Page 2"), fullscreenDialog: true));
        tester.Pump();
        tester.Pump(Ms(100));
        ExpectVerticalSlide();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(100));
        ExpectVerticalSlide();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Assert.Equal(initial, TopLeft(tester, "Page 1"));
    }

    [Theory]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void TestNoBackGestureOnAndroidOrFullscreenDialogs(TargetPlatform platform, bool fullscreenDialog)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(ScaffoldText));
        _ = NavigatorOf(tester).Push(new MaterialPageRoute(
            _ => ScaffoldText("Page 2"),
            fullscreenDialog: fullscreenDialog));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));

        TestGesture gesture = Touch(tester, 5.0, 100.0);
        gesture.MoveBy(new Offset(400.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(Offset.Zero, TopLeft(tester, "Page 2"));
        gesture.Up();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestBackGesture(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TwoPages(ScaffoldText));
        _ = NavigatorOf(tester).PushNamed("/next");
        tester.PumpAndSettle();

        // The route widget position needs to track the finger position very exactly.
        TestGesture gesture = Touch(tester, 5.0, 100.0);
        gesture.MoveBy(new Offset(400.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 1"));
        Assert.Equal(new Offset(400.0, 0.0), TopLeft(tester, "Page 2"));

        gesture.MoveBy(new Offset(-200.0, 0.0));
        tester.Pump();
        Assert.Equal(new Offset(200.0, 0.0), TopLeft(tester, "Page 2"));

        gesture.MoveBy(new Offset(-100.0, 200.0));
        tester.Pump();
        Assert.Equal(new Offset(100.0, 0.0), TopLeft(tester, "Page 2"));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void BackGestureWhileOsChanges()
    {
        using var tester = new FrameworkDartTester();
        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = context => new Material.Material(child: new TextButton(
                child: new Text("PUSH"),
                onPressed: () => Navigator.Of(context).PushNamed("/b"))),
            ["/b"] = _ => new Text("HELLO"),
        };
        Widget App(TargetPlatform platform) =>
            new MaterialApp(theme: new ThemeData(platform: platform), routes: routes);
        Offset Hello() => tester.GetCenter(Find.Text("HELLO"));
        TargetPlatform Platform() => Theme.Of(tester.Element(Find.Text("HELLO"))).Platform;

        tester.PumpWidget(App(TargetPlatform.IOS));
        tester.Tap(Find.Text("PUSH"));
        Assert.Equal(2, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        Finds.Nothing(Find.Text("PUSH"));
        Offset position1 = Hello();
        TestGesture gesture = Touch(tester, 2.5, 300.0);
        tester.Pump(Ms(20));
        gesture.MoveBy(new Offset(100.0, 0.0));
        Finds.Nothing(Find.Text("PUSH"));
        tester.Pump(Ms(20));
        Finds.OneWidget(Find.Text("PUSH"));
        Offset position2 = Hello();
        Assert.True(position1.Dx < position2.Dx);
        Assert.Equal(position1.Dy, position2.Dy);
        Assert.Equal(TargetPlatform.IOS, Platform());

        // The theme animation takes three frames; the transition keeps the one the gesture began with.
        tester.PumpWidget(App(TargetPlatform.Android));
        Assert.Equal(2, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        Assert.Equal(TargetPlatform.Android, Platform());
        Assert.Equal(position2, Hello());
        gesture.MoveBy(new Offset(100.0, 0.0));
        tester.Pump(Ms(20));
        Finds.OneWidget(Find.Text("PUSH"));
        Assert.True(position2.Dx < Hello().Dx);
        Assert.Equal(position2.Dy, Hello().Dy);
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        Assert.Equal(3, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        Finds.OneWidget(Find.Text("PUSH"));
        Finds.Nothing(Find.Text("HELLO"));

        tester.PumpWidget(App(TargetPlatform.MacOS));
        tester.Tap(Find.Text("PUSH"));
        Assert.Equal(2, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        Finds.Nothing(Find.Text("PUSH"));
        Offset position5 = Hello();
        gesture = Touch(tester, 2.5, 300.0);
        tester.Pump(Ms(20));
        gesture.MoveBy(new Offset(100.0, 0.0));
        tester.Pump(Ms(20));
        Finds.OneWidget(Find.Text("PUSH"));
        Assert.True(position5.Dx < Hello().Dx);
        Assert.Equal(position5.Dy, Hello().Dy);
        Assert.Equal(TargetPlatform.MacOS, Platform());
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestFullscreenRoutesDoNotTransitionPreviousRoute(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        static Widget Page(string title) => new Scaffold(
            appBar: new AppBar(title: new Text(title)),
            body: new Container());
        tester.PumpWidget(new MaterialApp(
            initialRoute: "/",
            onGenerateRoute: settings => settings.Name == "/"
                ? new PageRouteBuilder(pageBuilder: (_, _, _) => Page("Page 1"))
                : new MaterialPageRoute(_ => Page("Page 2"), fullscreenDialog: true)));
        double titleDx = TopLeft(tester, "Page 1").Dx;

        _ = NavigatorOf(tester).PushNamed("/next");
        tester.Pump();
        tester.Pump(Ms(100));
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(titleDx, TopLeft(tester, "Page 1").Dx);
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestAdaptableTransitionsSwitchDuringExecution(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        var routes = new Dictionary<string, WidgetBuilder> { ["/next"] = _ => MaterialText("Page 2") };
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                platform: TargetPlatform.Android,
                pageTransitionsTheme: new PageTransitionsTheme(new Dictionary<TargetPlatform, PageTransitionsBuilder>
                {
                    [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
                })),
            home: MaterialText("Page 1"),
            routes: routes));
        Offset initial = TopLeft(tester, "Page 1");

        _ = NavigatorOf(tester).PushNamed("/next");
        tester.Pump();
        tester.Pump(Ms(100));
        Offset page2 = TopLeft(tester, "Page 2");
        Assert.Equal(initial.Dx, page2.Dx);
        Assert.True(initial.Dy < page2.Dy);
        Assert.True(page2.Dy < tester.GetSize(Find.Text("Page 2")).Height);
        tester.Pump(Ms(300));
        Finds.Nothing(Find.Text("Page 1"));

        // Re-pump the same app but with iOS instead of Android.
        tester.PumpWidget(new MaterialApp(home: MaterialText("Page 1"), routes: routes));
        NavigatorOf(tester).Pop();
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(TopLeft(tester, "Page 1").Dx < initial.Dx);
        Assert.Equal(initial.Dy, TopLeft(tester, "Page 1").Dy);
        Assert.Equal(initial.Dy, TopLeft(tester, "Page 2").Dy);
        Assert.True(TopLeft(tester, "Page 2").Dx > initial.Dx);

        tester.Pump(Ms(300));
        Finds.Nothing(Find.Text("Page 2"));
        Assert.Equal(initial, TopLeft(tester, "Page 1"));
    }

    [Theory]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void TestEdgeSwipeThenDropBackAtStartingOrEndingPointWorks(TargetPlatform platform, bool ending)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new MaterialPageRoute(
            settings: settings,
            builder: _ => new Center(child: new Text(settings.Name == "/" ? "Page 1" : "Page 2")))));
        _ = NavigatorOf(tester).PushNamed("/next");
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Page 1"));

        TestGesture gesture = Touch(tester, 5, 200);
        if (ending)
        {
            gesture.MoveBy(new Offset(800, 0));
        }
        else
        {
            gesture.MoveBy(new Offset(300, 0));
            tester.Pump();
            // Bring it exactly back such that there's nothing to animate when releasing.
            gesture.MoveBy(new Offset(-300, 0));
        }

        gesture.Up();
        tester.Pump();
        Finds.NWidgets(Find.Text("Page 1"), ending ? 1 : 0);
        Finds.NWidgets(Find.Text("Page 2"), ending ? 0 : 1);
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void BackSwipeDismissInterruptedByRoutePush(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        static Route PageRoute() => new MaterialPageRoute(
            _ => new Scaffold(body: new Center(child: new Text("route"))));
        tester.PumpWidget(new MaterialApp(home: new Builder(context => new Scaffold(
            body: new Center(child: new ElevatedButton(
                onPressed: () => Navigator.Of(context).Push(PageRoute()),
                child: new Text("push")))))));

        void DragHalfway()
        {
            tester.Tap(Find.Text("push"));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.Text("route"));
            Finds.Nothing(Find.Text("push"));
            TestGesture gesture = Touch(tester, 5, 300);
            gesture.MoveBy(new Offset(400, 0));
            gesture.Up();
            tester.Pump();
            Assert.Equal(new Offset(400, 0), ScaffoldTopLeft(tester, "route"));
        }

        DragHalfway();
        Assert.True(ScaffoldTopLeft(tester, "push").Dx < 0);
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, ScaffoldTopLeft(tester, "push"));
        Finds.Nothing(Find.Text("route"));

        // Run the dismiss animation 60%, which exposes the first route, and then push again.
        DragHalfway();
        tester.Pump(Ms(240));
        Assert.InRange(ScaffoldTopLeft(tester, "route").Dx, 793, 795);
        _ = NavigatorOf(tester).Push(PageRoute());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("route"));
        Finds.Nothing(Find.Text("push"));
    }

    [Theory]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void BackSwipeAndInput(TargetPlatform platform, bool complete)
    {
        // Upstream: 'During back swipe the route ignores input' and 'After a pop caused by a back-swipe, input
        // reaches the exposed route'.
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        var homeKey = new LabeledGlobalKey<State>("home");
        var pageKey = new LabeledGlobalKey<State>("page");
        int homeTapCount = 0;
        int pageTapCount = 0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: homeKey,
            body: new GestureDetector(onTap: () => homeTapCount++))));
        tester.Tap(Find.ByKey(homeKey));
        Assert.Equal((1, 0), (homeTapCount, pageTapCount));
        ValueNotifier<bool> notifier = NavigatorOf(tester).UserGestureInProgressNotifier;
        Assert.False(notifier.Value);

        _ = NavigatorOf(tester).Push(new MaterialPageRoute(_ => new Scaffold(
            key: pageKey,
            appBar: new AppBar(title: new Text("Page")),
            body: new Padding(EdgeInsets.All(16), new GestureDetector(onTap: () => pageTapCount++)))));
        tester.PumpAndSettle();
        tester.Tap(Find.ByKey(pageKey));
        Assert.Equal((1, 1), (homeTapCount, pageTapCount));

        double distance = complete ? 500 : 400;
        TestGesture gesture = Touch(tester, 5, 300);
        gesture.MoveBy(new Offset(distance, 0));
        tester.Pump();
        Assert.Equal(new Offset(distance, 0), tester.GetTopLeft(Find.ByKey(pageKey)));
        Assert.True(tester.GetTopLeft(Find.ByKey(homeKey)).Dx < 0);
        Assert.True(notifier.Value);

        if (complete)
        {
            gesture.Up();
            tester.PumpAndSettle();
            Assert.False(notifier.Value);
            Finds.Nothing(Find.ByKey(pageKey));
            tester.Tap(Find.ByKey(homeKey));
            Assert.Equal((2, 1), (homeTapCount, pageTapCount));
            return;
        }

        // Neither the "page" route nor its back button reacts while it's being dragged.
        tester.TapAt(tester.GetCenter(Find.ByKey(pageKey)));
        Assert.Equal((1, 1), (homeTapCount, pageTapCount));
        tester.TapAt(tester.GetCenter(Find.ByTooltip("Back")));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(400, 0), tester.GetTopLeft(Find.ByKey(pageKey)));
        Assert.True(tester.GetTopLeft(Find.ByKey(homeKey)).Dx < 0);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AMaterialPageRouteShouldSlideOutWhenACompatiblePageRouteIsPushedOnTopOfIt(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title")))));
        Offset initial = TopLeft(tester, "Title");

        _ = NavigatorOf(tester).Push(new CupertinoPageRoute<object?>(_ => new Placeholder()));
        tester.Pump();
        tester.Pump(Ms(150));
        Assert.Equal(initial.Dy, TopLeft(tester, "Title").Dy);
        Assert.True(initial.Dx > TopLeft(tester, "Title").Dx);
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CanOptOutOfRouteSemantics(bool usePage, bool includeRouteSemantics)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(usePage
            ? BuildNavigator(
                tester,
                [new MaterialPage<object?>(includeRouteSemantics: includeRouteSemantics, child: new Text("Page"))])
            : new MaterialApp(onGenerateRoute: _ => new MaterialPageRoute(
                includeRouteSemantics: includeRouteSemantics,
                builder: _ => new Text("Page"))));

        // Upstream only checks the opt-out; the default is asserted here so the search is known to find it.
        Assert.Equal(includeRouteSemantics, AnyScopesRoute(tester.SemanticsRootNode!));
        handle.Dispose();
    }

    private static bool AnyScopesRoute(SemanticsNode node)
    {
        bool found = node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.ScopesRoute);
        node.VisitChildren(child =>
        {
            found |= AnyScopesRoute(child);
            return true;
        });
        return found;
    }

    private static Widget BuildNavigator(
        FrameworkDartTester tester,
        IReadOnlyList<Plumix.Widgets.Page> pages,
        TransitionDelegate? transitionDelegate = null) => new MediaQuery(
        MediaQueryData.FromView(tester.View),
        new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(TextDirection.Ltr, new Navigator(
                pages: pages,
                onPopPage: (_, _) => throw new InvalidOperationException("The test should never execute this."),
                transitionDelegate: transitionDelegate))));

    [Fact]
    public void MaterialPageWorks()
    {
        using var tester = new FrameworkDartTester();
        var pageKey = new UniqueKey();
        var detector = new TransitionDetector();
        tester.PumpWidget(BuildNavigator(
            tester, [new MaterialPage<object?>(key: pageKey, child: new Text("first"))], detector));
        Assert.False(detector.HasTransition);
        Finds.OneWidget(Find.Text("first"));

        // There should be no transition because the page has the same key; the content does update.
        tester.PumpWidget(BuildNavigator(
            tester, [new MaterialPage<object?>(key: pageKey, child: new Text("second"))], detector));
        Assert.False(detector.HasTransition);
        Finds.Nothing(Find.Text("first"));
        Finds.OneWidget(Find.Text("second"));
    }

    [Fact]
    public void MaterialPageCanToggleMaintainState()
    {
        using var tester = new FrameworkDartTester();
        var keyOne = new UniqueKey();
        var keyTwo = new UniqueKey();
        var detector = new TransitionDetector();
        Widget App(bool maintainState) => BuildNavigator(
            tester,
            [
                new MaterialPage<object?>(key: keyOne, maintainState: maintainState, child: new Text("first")),
                new MaterialPage<object?>(key: keyTwo, child: new Text("second")),
            ],
            detector);

        tester.PumpWidget(App(maintainState: false));
        Assert.False(detector.HasTransition);
        Finds.Nothing(Find.Text("first", skipOffstage: false));
        Finds.OneWidget(Find.Text("second"));

        tester.PumpWidget(App(maintainState: true));
        Assert.False(detector.HasTransition);
        Finds.OneWidget(Find.Text("first", skipOffstage: false));
        Finds.OneWidget(Find.Text("second"));
    }

    [Fact]
    public void MaterialPageDoesNotLoseItsStateWhenTransitioningOut()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>("navigator");
        string? subpage = "subpage";
        tester.PumpWidget(new StatefulBuilder((_, setState) => new MaterialApp(home: new Navigator(
            key: navigatorKey,
            pages: subpage is null
                ? [new MaterialPage<object?>(child: new Text("home"))]
                :
                [
                    new MaterialPage<object?>(child: new Text("home")),
                    new MaterialPage<object?>(child: new Text(subpage)),
                ],
            onPopPage: (route, result) =>
            {
                if (!route.DidPop(result))
                {
                    return false;
                }

                setState(() => subpage = null);
                return true;
            }))));
        Finds.OneWidget(Find.Text("subpage"));
        Finds.Nothing(Find.Text("home"));

        navigatorKey.CurrentState!.Pop();
        tester.Pump();
        Finds.OneWidget(Find.Text("subpage"));
        Finds.OneWidget(Find.Text("home"));
        tester.PumpAndSettle();
    }

    [Fact]
    public void MaterialPageRestoresItsState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root",
            child: new Directionality(TextDirection.Ltr, new MediaQuery(
                MediaQueryData.FromView(tester.View),
                new Navigator(
                    onPopPage: (_, _) => false,
                    pages: [new MaterialPage<object?>(restorationId: "p1", child: new RestorableCounter("p1"))],
                    restorationScopeId: "nav",
                    onGenerateRoute: settings => new MaterialPageRoute(
                        settings: settings,
                        builder: _ => new RestorableCounter(settings.Name!)))))));

        void Increment()
        {
            tester.Tap(Find.Text("increment"));
            tester.Pump();
        }

        Finds.OneWidget(Find.Text("count: 0"));
        Increment();
        Finds.OneWidget(Find.Text("count: 1"));

        NavigatorOf(tester).RestorablePushNamed("p2");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("p1"));
        Finds.OneWidget(Find.Text("p2"));
        Increment();
        Increment();
        Finds.OneWidget(Find.Text("count: 2"));

        tester.RestartAndRestore();
        Finds.OneWidget(Find.Text("p2"));
        Finds.OneWidget(Find.Text("count: 2"));

        NavigatorOf(tester).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("p1"));
        Finds.OneWidget(Find.Text("count: 1"));
    }

    [Fact]
    public void MaterialPageRouteCanBeDismissedWithEscapeKeyboardShortcut()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: ScaffoldText("push")));
        _ = NavigatorOf(tester).Push(new MaterialPageRoute(_ => ScaffoldText("route"), barrierDismissible: true));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("route"));
        Finds.Nothing(Find.Text("push"));

        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("route"));
    }

    [Fact]
    public void SettingMaterialPageRouteRequestFocusToFalseDoesNotRequestFocusOnThePage()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Container()));
        tester.Pump();
        NavigatorState navigator = NavigatorOf(tester);

        bool PushedPageHasFocus(bool? requestFocus)
        {
            _ = navigator.Push(new MaterialPageRoute(_ => new Text("Page Two"), requestFocus: requestFocus));
            tester.Pump();
            tester.Pump(Ms(100));
            return FocusScope.Of(tester.Element(Find.Text("Page Two"))).HasFocus;
        }

        Assert.True(PushedPageHasFocus(null));
        navigator.Pop();
        tester.Pump();
        tester.Pump(Ms(1000));
        Assert.False(PushedPageHasFocus(false));
        tester.PumpAndSettle();
    }

    [Fact]
    public async Task MaterialPageRouteDeliversTypedResults()
    {
        // C#-only: the typed `Popped` stands in for Dart's `Route<T>.popped`.
        var route = new MaterialPageRoute<int>(_ => new Text("pick"));
        using (var tester = new FrameworkDartTester())
        {
            tester.PumpWidget(new MaterialApp(home: new Text("home")));
            _ = NavigatorOf(tester).Push(route);
            tester.PumpAndSettle();
            NavigatorOf(tester).Pop(42);
            tester.PumpAndSettle();
        }

        Assert.Equal(42, await route.Popped);
    }

    private sealed class TransitionDetector : DefaultTransitionDelegate
    {
        public bool HasTransition { get; private set; }

        public override IEnumerable<RouteTransitionRecord> Resolve(
            IReadOnlyList<RouteTransitionRecord> newPageRouteHistory,
            IReadOnlyDictionary<RouteTransitionRecord?, RouteTransitionRecord> locationToExitingPageRoute,
            IReadOnlyDictionary<RouteTransitionRecord?, IReadOnlyList<RouteTransitionRecord>>
                pageRouteToPagelessRoutes)
        {
            HasTransition = true;
            return base.Resolve(newPageRouteHistory, locationToExitingPageRoute, pageRouteToPagelessRoutes);
        }
    }

    // page_test.dart: TestRestorableWidget.
    private sealed class RestorableCounter(string restorationId) : StatefulWidget
    {
        public string RestorationId { get; } = restorationId;

        public override State CreateState() => new RestorableCounterState();
    }

    private sealed class RestorableCounterState : RestorationState<RestorableCounter>
    {
        private readonly RestorableInt _counter = new(0);

        protected override string? RestorationId => Widget.RestorationId;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore) =>
            RegisterForRestoration(_counter, "counter");

        public override void Dispose()
        {
            base.Dispose();
            _counter.Dispose();
        }

        public override Widget Build(BuildContext context) => new Column(children:
        [
            new Text(Widget.RestorationId),
            new Text($"count: {_counter.Value}"),
            new ElevatedButton(onPressed: () => SetState(() => _counter.Value++), child: new Text("increment")),
        ]);
    }
}
