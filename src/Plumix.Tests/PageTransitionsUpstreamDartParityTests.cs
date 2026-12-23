using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/page_transitions_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageTransitionsUpstreamDartParityTests
{
    [Fact(DisplayName = "Check onstage/offstage handling around transitions")]
    public void CheckOnstageOffstageHandlingAroundTransitions()
    {
        using var tester = new FrameworkDartTester();
        var containerKey1 = new LabeledGlobalKey<State>(null);
        var containerKey2 = new LabeledGlobalKey<State>(null);
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Container(key: containerKey1, child: new Text("Home")),
            ["/settings"] = _ => new Container(key: containerKey2, child: new Text("Settings")),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        Finds.Nothing(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        Assert.False(Navigator.CanPop(containerKey1.CurrentContext!));
        Navigator.PushNamed(containerKey1.CurrentContext!, "/settings");
        Assert.True(Navigator.CanPop(containerKey1.CurrentContext!));

        tester.Pump();

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOffstage(Find.Text("Settings", skipOffstage: false));
        Finds.Nothing(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromMilliseconds(16));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        Navigator.Push(containerKey2.CurrentContext!, new TestOverlayRoute());

        tester.Pump();

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Overlay"));

        Assert.True(Navigator.CanPop(containerKey2.CurrentContext!));
        Navigator.Pop(containerKey2.CurrentContext!);
        tester.Pump();

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        Assert.True(Navigator.CanPop(containerKey2.CurrentContext!));
        Navigator.Pop(containerKey2.CurrentContext!);
        tester.Pump();
        tester.Pump();

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromSeconds(1));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        Finds.Nothing(Find.Text("Settings"));
        Finds.Nothing(Find.Text("Overlay"));

        Assert.False(Navigator.CanPop(containerKey1.CurrentContext!));
    }

    [Theory(DisplayName = "Check back gesture disables Heroes")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CheckBackGestureDisablesHeroes(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var containerKey1 = new LabeledGlobalKey<State>(null);
        var containerKey2 = new LabeledGlobalKey<State>(null);
        const string kHeroTag = "hero";
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new SizedBox(
                key: containerKey1,
                child: new ColoredBox(
                    color: new Color(0xff00ffff),
                    child: new Hero(tag: kHeroTag, child: new Text("Home")))),
            ["/settings"] = _ => new SizedBox(
                key: containerKey2,
                child: new Container(
                    padding: EdgeInsets.All(100.0),
                    color: new Color(0xffff00ff),
                    child: new Hero(tag: kHeroTag, child: new Text("Settings")))),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        Navigator.PushNamed(containerKey1.CurrentContext!, "/settings");

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));

        // Settings text is heroing to its new location
        Offset settingsOffset = tester.GetTopLeft(Find.Text("Settings"));
        Assert.True(settingsOffset.Dx > 0.0);
        Assert.True(settingsOffset.Dx < 100.0);
        Assert.True(settingsOffset.Dy > 0.0);
        Assert.True(settingsOffset.Dy < 100.0);

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));

        // Drag from left edge to invoke the gesture.
        TestGesture gesture = tester.StartGesture(new Offset(5.0, 100.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(50.0, 0.0));
        tester.Pump();

        // Home is now visible.
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));

        // Home page is sliding in from the left, no heroes.
        Offset homeOffset = tester.GetTopLeft(Find.Text("Home"));
        Assert.True(homeOffset.Dx < 0.0);
        Assert.Equal(0.0, homeOffset.Dy);

        // Settings page is sliding off to the right, no heroes.
        settingsOffset = tester.GetTopLeft(Find.Text("Settings"));
        Assert.True(settingsOffset.Dx > 100.0);
        Assert.Equal(100.0, settingsOffset.Dy);
    }

    [Theory(DisplayName = "Check back gesture doesn't start during transitions")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CheckBackGestureDoesntStartDuringTransitions(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var containerKey1 = new LabeledGlobalKey<State>(null);
        var containerKey2 = new LabeledGlobalKey<State>(null);
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new SizedBox(key: containerKey1, child: new Text("Home")),
            ["/settings"] = _ => new SizedBox(key: containerKey2, child: new Text("Settings")),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        Navigator.PushNamed(containerKey1.CurrentContext!, "/settings");

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // We are mid-transition, both pages are on stage.
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));

        // Drag from left edge to invoke the gesture. (near bottom so we grab
        // the Settings page as it comes up).
        TestGesture gesture = tester.StartGesture(new Offset(5.0, 550.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1000));

        // The original forward navigation should have completed, instead of the
        // back gesture, since we were mid transition.
        Finds.Nothing(Find.Text("Home"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("Settings"));

        // Try again now that we're settled.
        gesture = tester.StartGesture(new Offset(5.0, 550.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1000));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("Home"));
        Finds.Nothing(Find.Text("Settings"));
    }

    [Fact(DisplayName = "Test completed future")]
    public void TestCompletedFuture()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Center(child: new Text("home")),
            ["/next"] = _ => new Center(child: new Text("next")),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        PageRoute route = new PageRouteBuilder(
            settings: new RouteSettings(Name: "/page"),
            pageBuilder: (context, animation, secondaryAnimation) => new Center(child: new Text("page")));

        int popCount = 0;
        route.Popped.Then(_ => popCount += 1);

        int completeCount = 0;
        route.Completed.Then(_ => completeCount += 1);

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        Navigator.Push(tester.Element(Find.Text("home")), route);

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump();

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        Navigator.Pop(tester.Element(Find.Text("page")));

        Assert.Equal(0, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump();

        Assert.Equal(1, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, popCount);
        Assert.Equal(0, completeCount);

        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(1, popCount);
        Assert.Equal(1, completeCount);
    }

    private sealed class TestOverlayRoute : OverlayRoute
    {
        public TestOverlayRoute(RouteSettings? settings = null) : base(settings: settings)
        {
        }

        protected override IEnumerable<OverlayEntry> CreateOverlayEntries() => [new OverlayEntry(builder: Build)];

        private Widget Build(BuildContext context) => new Text("Overlay");
    }
}
