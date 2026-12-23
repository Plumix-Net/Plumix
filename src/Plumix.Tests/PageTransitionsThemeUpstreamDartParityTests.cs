using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/page_transitions_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PageTransitionsThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "opacity fades out during forward secondary animation")]
    public void OpacityFadesOutDuringForwardSecondaryAnimation()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new AnimationController(duration: Ms(100), vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());
        Animation<double> animation = new Tween<double>(begin: 1, end: 0).Animate(controller);
        Animation<double> secondaryAnimation = new Tween<double>(begin: 0, end: 1).Animate(controller);

        tester.PumpWidget(new Builder(builder: context =>
        {
            return new FadeForwardsPageTransitionsBuilder().DelegatedTransition!(
                context,
                animation,
                secondaryAnimation,
                false,
                new SizedBox())!;
        }));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.ByType<SizedBox>()).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();

        // Since secondary animation is forward, transition will be reverse between duration 0 to 0.25.
        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(1.0, renderOpacity?.Opacity.Value);

        controller.SetValue(0.25);
        tester.Pump();
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
    }

    [Fact(DisplayName = "opacity fades in during reverse secondary animaation")]
    public void OpacityFadesInDuringReverseSecondaryAnimaation()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new AnimationController(duration: Ms(100), vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());
        Animation<double> animation = new Tween<double>(begin: 0, end: 1).Animate(controller);
        Animation<double> secondaryAnimation = new Tween<double>(begin: 1, end: 0).Animate(controller);

        tester.PumpWidget(new Builder(builder: context =>
        {
            return new FadeForwardsPageTransitionsBuilder().DelegatedTransition!(
                context,
                animation,
                secondaryAnimation,
                false,
                new SizedBox())!;
        }));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.ByType<SizedBox>()).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();

        // Since secondary animation is reverse, transition will be forward between duration 0.75 to
        // 1.0.
        controller.SetValue(0.75);
        tester.Pump();
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, renderOpacity?.Opacity.Value);
    }

    [Theory(DisplayName =
        "ZoomPageTransitionsBuilder uses developer-provided color during transition effects if provided")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ZoomPageTransitionsBuilderUsesDeveloperProvidedColorDuringTransitionEffectsIfProvided(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Color that is being tested for presence.
        Color testSurfaceColor = MaterialColors.Red;

        var routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = context => new Material.Material(child: new Scaffold(
                appBar: new AppBar(title: new Text("Home Page")),
                body: new Center(child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children: [
                        new ElevatedButton(
                            onPressed: () =>
                            {
                                Navigator.PushNamed(context, "/scaffolded");
                            },
                            child: new Text("Route with scaffold!")),
                        new ElevatedButton(
                            onPressed: () =>
                            {
                                Navigator.PushNamed(context, "/not-scaffolded");
                            },
                            child: new Text("Route with NO scaffold!"))
                    ])))),
            ["/scaffolded"] = context => new Material.Material(child: new Scaffold(
                appBar: new AppBar(title: new Text("Scaffolded Page")),
                body: new Center(child: new ElevatedButton(
                    onPressed: () =>
                    {
                        Navigator.Pop(context);
                    },
                    child: new Text("Back to home route..."))))),
            ["/not-scaffolded"] = context => new Material.Material(child: new Center(child: new ElevatedButton(
                onPressed: () =>
                {
                    Navigator.Pop(context);
                },
                child: new Text("Back to home route..."))))
        };

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.Blue, surface: MaterialColors.Blue),
                pageTransitionsTheme: new PageTransitionsTheme(
                    builders: Enum.GetValues<TargetPlatform>().ToDictionary(
                        platform => platform,
                        PageTransitionsBuilder (_) => new ZoomPageTransitionsBuilder(
                            backgroundColor: testSurfaceColor)))),
            routes: routes));

        // Go to scaffolded page.
        tester.Tap(Find.Text("Route with scaffold!"));

        // Pump till animation is half-way through.
        tester.Pump();
        tester.Pump(Ms(75));

        // Verify that the render box is painting the right color for scaffolded pages.
        RenderBox scaffoldedRenderBox = tester.FirstRenderObject<RenderBox>(Find.ByType<MaterialApp>());
        // Expect the color to be at exactly 12.2% opacity at this time.
        PaintAssert.Paints(scaffoldedRenderBox, PaintPattern.Paints.Rect(color: testSurfaceColor.WithOpacity(0.122)));

        tester.PumpAndSettle();

        // Go back home and then go to non-scaffolded page.
        tester.Tap(Find.Text("Back to home route..."));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Route with NO scaffold!"));

        // Pump till animation is half-way through.
        tester.Pump();
        tester.Pump(Ms(125));

        // Verify that the render box is painting the right color for non-scaffolded pages.
        RenderBox nonScaffoldedRenderBox = tester.FirstRenderObject<RenderBox>(Find.ByType<MaterialApp>());
        // Expect the color to be at exactly 59.6% opacity at this time.
        PaintAssert.Paints(
            nonScaffoldedRenderBox,
            PaintPattern.Paints
                .Rect(color: testSurfaceColor.WithOpacity(0.596)));

        tester.PumpAndSettle();

        // Verify that the transition successfully completed.
        Finds.OneWidget(Find.Text("Back to home route..."));
    }

    private static Widget FadeForwardsApp(
        bool builderAllowSnapshotting = true,
        bool secondRouteAllowSnapshotting = true,
        NavigatorObserver? observer = null)
    {
        return new MaterialApp(
            navigatorObservers: [..(observer is not null ? (IEnumerable<NavigatorObserver>)[observer] : [])],
            theme: new ThemeData(pageTransitionsTheme: new PageTransitionsTheme(
                builders: new Dictionary<TargetPlatform, PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeForwardsPageTransitionsBuilder(
                    allowSnapshotting: builderAllowSnapshotting)
            })),
            onGenerateRoute: settings =>
            {
                if (settings.Name == "/")
                {
                    return new MaterialPageRoute<object?>(
                        builder: _ => new Material.Material(child: new Text("Page 1")));
                }
                return new MaterialPageRoute<object?>(
                    builder: _ => new Material.Material(child: new Text("Page 2")),
                    allowSnapshotting: secondRouteAllowSnapshotting);
            });
    }

    private static bool IsSnapshotting(FrameworkDartTester tester, string text)
    {
        return tester.WidgetList<SnapshotWidget>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<SnapshotWidget>())).Any(widget => widget.Controller.AllowSnapshotting);
    }

    private static IEnumerable<OpacityLayer> FadingLayers(FrameworkDartTester tester)
    {
        return tester.Layers.OfType<OpacityLayer>().Where(layer => layer.Alpha!.Value > 0
            && layer.Alpha!.Value < 255);
    }

    private static bool ContainsOnlyAPicture(OpacityLayer layer)
    {
        return layer.FirstChild is PictureLayer && Equals(layer.FirstChild, layer.LastChild);
    }

    // skip: kIsWeb
    [Fact(DisplayName =
        "FadeForwardsPageTransitionsBuilder.allowSnapshotting = false disables snapshotting for all routes")]
    public void FadeForwardsPageTransitionsBuilderAllowSnapshottingFalseDisablesSnapshottingForAllRoutes()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var observer = new TransitionDurationObserver();
        tester.PumpWidget(FadeForwardsApp(observer: observer, builderAllowSnapshotting: false));

        // Push.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/2");
        tester.Pump();
        tester.Pump(observer.TransitionDuration * 0.1);
        Assert.False(IsSnapshotting(tester, "Page 1"));
        Assert.False(IsSnapshotting(tester, "Page 2"));
        Assert.Equal(2, FadingLayers(tester).Count());
        Assert.DoesNotContain(FadingLayers(tester), ContainsOnlyAPicture);

        tester.PumpAndSettle();

        // Pop.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump(observer.TransitionDuration * 0.1);
        Assert.False(IsSnapshotting(tester, "Page 1"));
        Assert.False(IsSnapshotting(tester, "Page 2"));
        Assert.Equal(2, FadingLayers(tester).Count());
        Assert.DoesNotContain(FadingLayers(tester), ContainsOnlyAPicture);

        tester.PumpAndSettle();
    }
}
