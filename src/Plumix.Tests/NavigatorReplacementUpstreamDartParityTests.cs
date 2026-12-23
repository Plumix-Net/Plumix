using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/navigator_replacement_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigatorReplacementUpstreamDartParityTests
{
    [Fact(DisplayName = "Back during pushReplacement")]
    public void BackDuringPushReplacement()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(
            home: new Text("home"),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/a"] = (BuildContext context) => new Text("a"),
                ["/b"] = (BuildContext context) => new Text("b"),
            }));

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.PushNamed("/a");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("a"));
        Finds.Nothing(Find.Text("home"));

        navigator.PushReplacementNamed("/b");
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Finds.OneWidget(Find.Text("a"));
        Finds.OneWidget(Find.Text("b"));
        Finds.Nothing(Find.Text("home"));

        navigator.Pop();

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("a"));
        Finds.Nothing(Find.Text("b"));
        Finds.OneWidget(Find.Text("home"));
    }

    [Fact(DisplayName = "pushAndRemoveUntil notifies appropriately")]
    public void NotifiesAppropriately()
    {
        using var tester = new FrameworkDartTester();
        var observer = new TestObserver();
        Widget myApp = BuildApp(
            home: new Text("home"),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/a"] = (BuildContext context) => new Text("a"),
                ["/b"] = (BuildContext context) => new Text("b"),
            },
            navigatorObservers: [observer]);

        tester.PumpWidget(myApp);

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        List<string> log = [];
        observer.OnPushed = (route, previousRoute) => log.Add(
            $"{route!.Settings.Name} pushed, previous route: {previousRoute!.Settings.Name}");
        observer.OnRemoved = (route, previousRoute) => log.Add(
            $"{route!.Settings.Name} removed, previous route: {previousRoute?.Settings.Name ?? "null"}");

        navigator.PushNamed("/a");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("home", skipOffstage: false));
        Finds.OneWidget(Find.Text("a", skipOffstage: false));
        Finds.Nothing(Find.Text("b", skipOffstage: false));

        // Remove all routes below
        navigator.PushNamedAndRemoveUntil("/b", route => false);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("home", skipOffstage: false));
        Finds.Nothing(Find.Text("a", skipOffstage: false));
        Finds.OneWidget(Find.Text("b", skipOffstage: false));
        Assert.Equal(
            (string[])
            [
                "/a pushed, previous route: /",
                "/b pushed, previous route: /a",
                "/a removed, previous route: null",
                "/ removed, previous route: null",
            ],
            log);

        log.Clear();

        navigator.PushNamed("/");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("home", skipOffstage: false));
        Finds.Nothing(Find.Text("a", skipOffstage: false));
        Finds.OneWidget(Find.Text("b", skipOffstage: false));

        // Remove only some routes below
        navigator.PushNamedAndRemoveUntil("/a", ModalRoute.WithName("/b"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("home", skipOffstage: false));
        Finds.OneWidget(Find.Text("a", skipOffstage: false));
        Finds.OneWidget(Find.Text("b", skipOffstage: false));
        Assert.Equal(
            (string[])["/ pushed, previous route: /b", "/a pushed, previous route: /", "/ removed, previous route: /b"],
            log);
    }

    [Fact(DisplayName = "pushAndRemoveUntil triggers page transition animation for pushed route")]
    public void TriggersPageTransitionAnimationForPushedRoute()
    {
        using var tester = new FrameworkDartTester();
        Widget myApp = BuildApp(
            home: new Text("home"),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/a"] = (BuildContext context) => new Text("a"),
                ["/b"] = (BuildContext context) => new Text("b"),
            });

        tester.PumpWidget(myApp);
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.PushNamed("/a");
        tester.PumpAndSettle();

        navigator.PushNamedAndRemoveUntil("/b", route => false);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // We are mid-transition, both pages are onstage
        Finds.OneWidget(Find.Text("a"));
        Finds.OneWidget(Find.Text("b"));

        // Complete transition
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("a"));
        Finds.OneWidget(Find.Text("b"));
    }

    [Fact(DisplayName =
        "pushAndRemoveUntil Hero transition triggers when preceding route contains hero, and predicate route does not")]
    public void HeroTransitionTriggersWhenPrecedingRouteContainsHeroAndPredicateRouteDoesNot()
    {
        using var tester = new FrameworkDartTester();
        const string kHeroTag = "hero";
        Widget myApp = BuildApp(
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Text("home"),
                ["/a"] = (BuildContext context) => new Hero(tag: kHeroTag, child: new Text("a")),
                ["/b"] = (BuildContext context) => new Padding(
                    insets: EdgeInsets.All(100.0),
                    child: new Hero(tag: kHeroTag, child: new Text("b"))),
            });

        tester.PumpWidget(myApp);
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.PushNamed("/a");
        tester.PumpAndSettle();

        navigator.PushNamedAndRemoveUntil("/b", ModalRoute.WithName("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("b"));

        // 'b' text is heroing to its new location
        Offset bOffset = tester.GetTopLeft(Find.Text("b"));
        Assert.True(bOffset.Dx > 0.0);
        Assert.True(bOffset.Dx < 100.0);
        Assert.True(bOffset.Dy > 0.0);
        Assert.True(bOffset.Dy < 100.0);

        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.Nothing(Find.Text("a"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("b"));
    }

    [Fact(DisplayName =
        "pushAndRemoveUntil Hero transition does not trigger when preceding route does not contain hero, "
        + "but predicate route does")]
    public void HeroTransitionDoesNotTriggerWhenPrecedingRouteDoesNotContainHeroButPredicateRout()
    {
        using var tester = new FrameworkDartTester();
        const string kHeroTag = "hero";
        Widget myApp = BuildApp(
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Hero(tag: kHeroTag, child: new Text("home")),
                ["/a"] = (BuildContext context) => new Text("a"),
                ["/b"] = (BuildContext context) => new Padding(
                    insets: EdgeInsets.All(100.0),
                    child: new Hero(tag: kHeroTag, child: new Text("b"))),
            });

        tester.PumpWidget(myApp);
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.PushNamed("/a");
        tester.PumpAndSettle();

        navigator.PushNamedAndRemoveUntil("/b", ModalRoute.WithName("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));

        WidgetsTestUtils.AssertIsOnstage(Find.Text("b"));

        // 'b' text is sliding in from the right, no hero transition
        Offset bOffset = tester.GetTopLeft(Find.Text("b"));
        Assert.Equal(100.0, bOffset.Dx);
        Assert.True(bOffset.Dy > 100.0);
    }

    private static Widget BuildApp(
        Widget? home = null,
        string? initialRoute = null,
        Dictionary<string, WidgetBuilder>? routes = null,
        IReadOnlyList<NavigatorObserver>? navigatorObservers = null)
    {
        routes ??= new Dictionary<string, WidgetBuilder>();
        navigatorObservers ??= [];
        return new TestWidgetsApp(
            home: home,
            initialRoute: initialRoute,
            routes: routes,
            pageRouteBuilder: BuildPageRouteBuilder,
            navigatorObservers: [new HeroController(), .. navigatorObservers],
            textStyle: new TextStyle(Color: new Color(0xFF000000), FontSize: 14.0));
    }

    private static PageRoute BuildPageRouteBuilder(RouteSettings settings, WidgetBuilder builder)
    {
        return new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, animation, secondaryAnimation) => builder(context),
            transitionsBuilder: (context, animation, secondaryAnimation, child) => new SlideTransition(
                position: animation.Drive(new Tween<Offset>(begin: new Offset(0.0, 0.25), end: Offset.Zero)),
                child: child));
    }
}
