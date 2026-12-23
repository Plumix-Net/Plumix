using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/page_transitions_builder_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageTransitionsBuilderUpstreamDartParityTests
{
    [Fact(DisplayName = "PageTransitionsBuilder buildTransitions method is called correctly")]
    public void PageTransitionsBuilderBuildTransitionsMethodIsCalledCorrectly()
    {
        using var tester = new FrameworkDartTester();
        bool buildTransitionsCalled = false;
        PageRoute? capturedRoute = null;
        BuildContext? capturedContext = null;
        Animation<double>? capturedAnimation = null;
        Animation<double>? capturedSecondaryAnimation = null;
        Widget? capturedChild = null;

        var builderWithCapture =
            new TestPageTransitionsBuilder(onBuildTransitions: (route, context, animation, secondaryAnimation, child) =>
        {
            buildTransitionsCalled = true;
            capturedRoute = route;
            capturedContext = context;
            capturedAnimation = animation;
            capturedSecondaryAnimation = secondaryAnimation;
            capturedChild = child;

            return new SlideTransition(
                position: new Tween<Offset>(begin: new Offset(1.0, 0.0), end: Offset.Zero).Animate(animation),
                child: child);
        });

        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new TextButton(
                child: new Text("push"),
                onPressed: () => Navigator.Of(context).PushNamed("/test"))),
            ["/test"] = (BuildContext context) => new Plumix.Material.Material(child: new Text("test page")),
        };

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = builderWithCapture,
            })),
            routes: routes));

        // Trigger navigation
        tester.Tap(Find.Text("push"));
        tester.Pump();

        // Verify buildTransitions was called with correct parameters
        Assert.True(buildTransitionsCalled);
        Assert.NotNull(capturedRoute);
        Assert.NotNull(capturedContext);
        Assert.NotNull(capturedAnimation);
        Assert.NotNull(capturedSecondaryAnimation);
        Assert.NotNull(capturedChild);
        Assert.Equal("/", capturedRoute!.Settings.Name);
    }

    [Fact(DisplayName = "PageTransitionsBuilder works with custom Navigator and PageRoute")]
    public void PageTransitionsBuilderWorksWithCustomNavigatorAndPageRoute()
    {
        using var tester = new FrameworkDartTester();
        var customTransitionsBuilder = new TestPageTransitionsBuilder(onBuildTransitions: (route, context, animation,
            secondaryAnimation, child) => new FadeTransition(
            opacity: animation,
            child: new ScaleTransition(
                scale: animation.Drive(new Tween<double>(begin: 0.5, end: 1.0).Chain(new CurveTween(
                    curve: Curves.EaseInOut))),
                child: child)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(onGenerateRoute: settings => new CustomPageRoute<object?>(
                settings: settings,
                transitionsBuilder: customTransitionsBuilder,
                builder: context =>
                {
                    if (settings.Name == "/")
                    {
                        return new Center(child: new GestureDetector(
                            onTap: () => Navigator.Of(context).PushNamed("/second"),
                            child: new Container(
                                width: 200.0,
                                height: 50.0,
                                color: new Color(0xFF2196F3),
                                child: new Center(child: new Text(
                                    "Navigate",
                                    style: new TextStyle(Color: new Color(0xFFFFFFFF)))))));
                    }
                    return new ColoredBox(
                        color: new Color(0xFF4CAF50),
                        child: new Center(child: new Text(
                            "Second Page",
                            style: new TextStyle(Color: new Color(0xFFFFFFFF), FontSize: 24.0))));
                }))));

        Finds.OneWidget(Find.Text("Navigate"));
        Finds.Nothing(Find.Text("Second Page"));

        tester.Tap(Find.Text("Navigate"));
        tester.Pump();

        Finds.OneWidget(Find.Text("Navigate"));
        Finds.OneWidget(Find.Text("Second Page"));

        tester.Pump(TimeSpan.FromMilliseconds(50));

        FadeTransition fadeTransition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().First);
        Assert.True(fadeTransition.Opacity.Value > 0.0);
        Assert.True(fadeTransition.Opacity.Value <= 1.0);

        ScaleTransition scaleTransition = tester.Widget<ScaleTransition>(Find.ByType<ScaleTransition>().First);
        Assert.True(scaleTransition.Scale.Value >= 0.5);
        Assert.True(scaleTransition.Scale.Value <= 1.0);

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Navigate"));
        Finds.OneWidget(Find.Text("Second Page"));
    }

    [Fact(DisplayName = "FadeUpwardsPageTransitionsBuilder test")]
    public void FadeUpwardsPageTransitionsBuilderTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(onGenerateRoute: settings => new CustomPageRoute<object?>(
                settings: settings,
                transitionsBuilder: new FadeUpwardsPageTransitionsBuilder(),
                builder: context =>
                {
                    if (settings.Name == "/")
                    {
                        return new ColoredBox(
                            color: new Color(0xFF2196F3),
                            child: new Center(child: new GestureDetector(
                                onTap: () => Navigator.Of(context).PushNamed("/second"),
                                child: new Text(
                                    "Page 1",
                                    style: new TextStyle(Color: new Color(0xFFFFFFFF), FontSize: 24.0)))));
                    }
                    return new ColoredBox(
                        color: new Color(0xFF4CAF50),
                        child: new Center(child: new Text(
                            "Page 2",
                            style: new TextStyle(Color: new Color(0xFFFFFFFF), FontSize: 24.0))));
                }))));

        Offset widget1TopLeft = tester.GetTopLeft(Find.Text("Page 1"));

        tester.Tap(Find.Text("Page 1"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        FadeTransition widget2Opacity =
            tester.Element(Find.Text("Page 2")).FindAncestorWidgetOfExactType<FadeTransition>()!;
        Offset widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));

        Assert.True(widget1TopLeft.Dx == widget2TopLeft.Dx);
        Assert.True(widget1TopLeft.Dy < widget2TopLeft.Dy);
        Assert.True(widget2Opacity.Opacity.Value < 0.01);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        Finds.Nothing(Find.Text("Page 1"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 2"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        widget2Opacity = tester.Element(Find.Text("Page 2")).FindAncestorWidgetOfExactType<FadeTransition>()!;
        widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));

        Assert.True(widget1TopLeft.Dy < widget2TopLeft.Dy);
        Assert.True(widget2Opacity.Opacity.Value < 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Theory(DisplayName = "FadeUpwardsPageTransitionsBuilder test with Material PageTransitionTheme")]
    [InlineData(TargetPlatform.Android)]
    public void FadeUpwardsPageTransitionsBuilderTestWithMaterialPageTransitionTheme(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            home: new Plumix.Material.Material(child: new Text("Page 1")),
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
            })),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = (BuildContext context) => new Plumix.Material.Material(child: new Text("Page 2")),
            }));

        Offset widget1TopLeft = tester.GetTopLeft(Find.Text("Page 1"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        FadeTransition widget2Opacity =
            tester.Element(Find.Text("Page 2")).FindAncestorWidgetOfExactType<FadeTransition>()!;
        Offset widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));
        Size widget2Size = tester.GetSize(Find.Text("Page 2"));

        // Android transition is vertical only.
        Assert.True(widget1TopLeft.Dx == widget2TopLeft.Dx);
        // Page 1 is above page 2 mid-transition.
        Assert.True(widget1TopLeft.Dy < widget2TopLeft.Dy);
        // Animation begins 3/4 of the way up the page.
        Assert.True(widget2TopLeft.Dy < widget2Size.Height / 4.0);
        // Animation starts with page 2 being near transparent.
        Assert.True(widget2Opacity.Opacity.Value < 0.01);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Page 2 covers page 1.
        Finds.Nothing(Find.Text("Page 1"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 2"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        widget2Opacity = tester.Element(Find.Text("Page 2")).FindAncestorWidgetOfExactType<FadeTransition>()!;
        widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));

        // Page 2 starts to move down.
        Assert.True(widget1TopLeft.Dy < widget2TopLeft.Dy);
        // Page 2 starts to lose opacity.
        Assert.True(widget2Opacity.Opacity.Value < 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Theory(DisplayName = "PageTransitionsTheme override builds a _OpenUpwardsPageTransition")]
    [InlineData(TargetPlatform.Android)]
    public void PageTransitionsThemeOverrideBuildsAOpenUpwardsPageTransition(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Plumix.Material.Material(child: new TextButton(
                child: new Text("push"),
                onPressed: () => Navigator.Of(context).PushNamed("/b"))),
            ["/b"] = (BuildContext context) => new Text("page b"),
        };

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new OpenUpwardsPageTransitionsBuilder(),
            })),
            routes: routes));

        Finder FindOpenUpwardsPageTransition()
        {
            return Find.Descendant(
                of: Find.ByType<MaterialApp>(),
                matching: Find.ByWidgetPredicate(w => w.GetType().Name == "OpenUpwardsPageTransition"));
        }

        Assert.Equal(
            PlatformDefaults.DebugDefaultTargetPlatform,
            Theme.Of(tester.Element(Find.Text("push"))).Platform);
        Finds.OneWidget(FindOpenUpwardsPageTransition());

        tester.Tap(Find.Text("push"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(FindOpenUpwardsPageTransition());
    }

    [Fact(DisplayName = "OpenUpwardsPageTransitionsBuilder test")]
    public void OpenUpwardsPageTransitionsBuilderTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(onGenerateRoute: settings => new CustomPageRoute<object?>(
                settings: settings,
                transitionsBuilder: new OpenUpwardsPageTransitionsBuilder(),
                builder: context =>
                {
                    if (settings.Name == "/")
                    {
                        return new ColoredBox(
                            color: new Color(0xFF2196F3),
                            child: new Center(child: new GestureDetector(
                                onTap: () => Navigator.Of(context).PushNamed("/second"),
                                child: new Text(
                                    "Page 1",
                                    style: new TextStyle(Color: new Color(0xFFFFFFFF), FontSize: 24.0)))));
                    }
                    return new ColoredBox(
                        color: new Color(0xFF4CAF50),
                        child: new Center(child: new Text(
                            "Page 2",
                            style: new TextStyle(Color: new Color(0xFFFFFFFF), FontSize: 24.0))));
                }))));

        Offset widget1TopLeft = tester.GetTopLeft(Find.Text("Page 1"));

        tester.Tap(Find.Text("Page 1"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        Offset widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));

        Assert.Equal(widget2TopLeft.Dx, widget1TopLeft.Dx);
        Assert.True(widget1TopLeft.Dy <= widget2TopLeft.Dy);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        // After animation, only Page 2 should be visible.
        Finds.Nothing(Find.Text("Page 1"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 2"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        tester.Pump(TimeSpan.FromMilliseconds(300));

        // After reverse animation, only Page 1 should be visible.
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Theory(DisplayName = "OpenUpwardsPageTransitionsBuilder test with Material PageTransitionTheme")]
    [InlineData(TargetPlatform.Android)]
    public void OpenUpwardsPageTransitionsBuilderTestWithMaterialPageTransitionTheme(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            home: new Plumix.Material.Material(child: new Text("Page 1")),
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new OpenUpwardsPageTransitionsBuilder(),
            })),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = (BuildContext context) => new Plumix.Material.Material(child: new Text("Page 2")),
            }));

        Offset widget1TopLeft = tester.GetTopLeft(Find.Text("Page 1"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        Offset widget2TopLeft = tester.GetTopLeft(Find.Text("Page 2"));

        Assert.Equal(widget2TopLeft.Dx, widget1TopLeft.Dx);
        Assert.True(widget1TopLeft.Dy < widget2TopLeft.Dy);

        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Page 2 covers page 1.
        Finds.Nothing(Find.Text("Page 1"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 2"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Back to page 1.
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    private sealed class CustomPageRoute<T> : PageRoute
    {
        public WidgetBuilder Builder { get; }

        public PageTransitionsBuilder TransitionsBuilder { get; }

        public CustomPageRoute(
            WidgetBuilder builder,
            PageTransitionsBuilder transitionsBuilder,
            RouteSettings? settings = null) : base(settings: settings)
        {
            Builder = builder;
            TransitionsBuilder = transitionsBuilder;
        }

        public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(300);

        public override bool MaintainState => true;

        public override Color? BarrierColor => null;

        public override string? BarrierLabel => null;

        public override Widget BuildPage(BuildContext context)
        {
            return Builder(context);
        }

        public override Widget BuildTransitions(
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation,
            Widget child)
        {
            return TransitionsBuilder.BuildTransitions(this, context, animation, secondaryAnimation, child);
        }
    }

    private sealed class TestPageTransitionsBuilder : PageTransitionsBuilder
    {
        public Func<PageRoute, BuildContext, Animation<double>, Animation<double>, Widget,
            Widget> OnBuildTransitions { get; }

        public TestPageTransitionsBuilder(
            Func<PageRoute, BuildContext, Animation<double>, Animation<double>, Widget, Widget> onBuildTransitions)
        {
            OnBuildTransitions = onBuildTransitions;
        }

        public override Widget BuildTransitions(
            PageRoute route,
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation,
            Widget child)
        {
            return OnBuildTransitions(route, context, animation, secondaryAnimation, child);
        }
    }
}
