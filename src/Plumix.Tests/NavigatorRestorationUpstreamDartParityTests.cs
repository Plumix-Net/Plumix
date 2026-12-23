using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/navigator_restoration_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigatorRestorationUpstreamDartParityTests
{
    [Fact(DisplayName = "Restoration Smoke Test")]
    public void RestorationSmokeTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());

        Finds.OneWidget(FindRoute("home", count: 0));
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.RestartAndRestore();
        Finds.OneWidget(FindRoute("home", count: 1));

        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 2));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 3));

        tester.RestoreFrom(data);
        Finds.OneWidget(FindRoute("home", count: 2));
    }

    [Fact(DisplayName = "restorablePushNamed")]
    public void RestorablePushNamed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo", arguments: 3);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, arguments: 3));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2, arguments: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar", arguments: 4);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar", arguments: 4));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePushReplacementNamed")]
    public void RestorablePushReplacementNamed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacementNamed("Foo", arguments: 3);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, arguments: 3));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2, arguments: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar", arguments: 4);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar", arguments: 4));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePopAndPushNamed")]
    public void RestorablePopAndPushNamed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePopAndPushNamed("Foo", arguments: 3);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, arguments: 3));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2, arguments: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar", arguments: 4);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar", arguments: 4));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePushNamedAndRemoveUntil")]
    public void RestorablePushNamedAndRemoveUntil()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamedAndRemoveUntil(
            "Foo",
            _ => false,
            arguments: 3);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, arguments: 3));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2, arguments: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar", arguments: 4);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar", arguments: 4));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1, arguments: 3));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePush")]
    public void RestorablePush()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePush(RouteBuilder, arguments: "Foo");
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePush adds route on all platforms")]
    public void RestorablePushAddsRouteOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePush(RouteBuilder, arguments: "Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
    }

    [Fact(DisplayName = "restorablePushReplacement")]
    public void RestorablePushReplacement()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacement(
            RouteBuilder,
            arguments: "Foo");
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePushReplacement adds route on all platforms")]
    public void RestorablePushReplacementAddsRouteOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacement(
            RouteBuilder,
            arguments: "Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
    }

    [Fact(DisplayName = "restorablePushAndRemoveUntil")]
    public void RestorablePushAndRemoveUntil()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushAndRemoveUntil(
            RouteBuilder,
            _ => false,
            arguments: "Foo");
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorablePushAndRemoveUntil adds route on all platforms")]
    public void RestorablePushAndRemoveUntilAddsRouteOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushAndRemoveUntil(
            RouteBuilder,
            _ => false,
            arguments: "Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
    }

    [Fact(DisplayName = "restorableReplace")]
    public void RestorableReplace()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        Route oldRoute = ModalRoute.Of(tester.Element(Find.Text("Route: home")))!;
        Assert.Equal("home", oldRoute.Settings.Name);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplace(
            newRouteBuilder: RouteBuilder,
            arguments: "Foo",
            oldRoute: oldRoute);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0));

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 1));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 1));
        Finds.Nothing(FindRoute("Bar"));
    }

    [Fact(DisplayName = "restorableReplace adds route on all platforms")]
    public void RestorableReplaceAddsRouteOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        Route oldRoute = ModalRoute.Of(tester.Element(Find.Text("Route: home")))!;
        Assert.Equal("home", oldRoute.Settings.Name);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplace(
            newRouteBuilder: RouteBuilder,
            arguments: "Foo",
            oldRoute: oldRoute);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
    }

    [Fact(DisplayName = "restorableReplaceRouteBelow")]
    public void RestorableReplaceRouteBelow()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Anchor");
        tester.PumpAndSettle();

        TapRouteCounter("Anchor", tester);
        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 0, skipOffstage: false));
        Finds.OneWidget(FindRoute("Anchor", count: 1));

        Route anchor = ModalRoute.Of(tester.Element(Find.Text("Route: Anchor")))!;
        Assert.Equal("Anchor", anchor.Settings.Name);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplaceRouteBelow(
            newRouteBuilder: RouteBuilder,
            arguments: "Foo",
            anchorRoute: anchor);
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, skipOffstage: false));
        Finds.OneWidget(FindRoute("Anchor", count: 1));

        TapRouteCounter("Anchor", tester);
        Finds.OneWidget(FindRoute("Anchor", count: 2));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, skipOffstage: false));
        Finds.OneWidget(FindRoute("Anchor", count: 2));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Anchor", tester);
        Finds.OneWidget(FindRoute("Anchor", count: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("home", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 0, skipOffstage: false));
        Finds.OneWidget(FindRoute("Anchor", count: 2));
    }

    [Fact(DisplayName = "restorableReplaceRouteBelow adds route on all platforms")]
    public void RestorableReplaceRouteBelowAddsRouteOnAllPlatforms()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Anchor");
        tester.PumpAndSettle();

        TapRouteCounter("Anchor", tester);
        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 0, skipOffstage: false));
        Finds.OneWidget(FindRoute("Anchor", count: 1));

        Route anchor = ModalRoute.Of(tester.Element(Find.Text("Route: Anchor")))!;
        Assert.Equal("Anchor", anchor.Settings.Name);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplaceRouteBelow(
            newRouteBuilder: RouteBuilder,
            arguments: "Foo",
            anchorRoute: anchor);
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo", skipOffstage: false));
    }

    [Fact(DisplayName = "restoring a popped route")]
    public void RestoringAPoppedRoute()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();

        TapRouteCounter("Foo", tester);
        TapRouteCounter("Foo", tester);
        Finds.Nothing(FindRoute("home"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 2));

        TestRestorationData data = tester.GetRestorationData();

        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 3));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.Nothing(FindRoute("Foo"));

        tester.RestoreFrom(data);

        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 2));
    }

    [Fact(DisplayName = "popped routes are not restored")]
    public void PoppedRoutesAreNotRestored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Bar"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();

        Finds.Nothing(FindRoute("Bar"));
        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("Bar"));
        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));
    }

    [Fact(DisplayName = "routes that are in the process of push are restored")]
    public void RoutesThatAreInTheProcessOfPushAreRestored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.Pump();
        tester.Pump();
        Finds.OneWidget(FindRoute("Foo"));

        // Push is in progress.
        ModalRoute route1 = ModalRoute.Of(tester.Element(Find.Text("Route: Foo")))!;
        string route1id = route1.RestorationScopeId.Value!;
        Assert.NotNull(route1id);
        Assert.Equal("Foo", route1.Settings.Name);
        Assert.False(route1.Animation!.IsCompleted);
        Assert.False(route1.Animation!.IsDismissed);
        Assert.True(route1.IsActive);

        tester.RestartAndRestore();

        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));
        ModalRoute route2 = ModalRoute.Of(tester.Element(Find.Text("Route: Foo")))!;
        Assert.NotSame(route1, route2);
        Assert.Equal(route1id, route1.RestorationScopeId.Value);
        Assert.True(route2.Animation!.IsCompleted);
        Assert.True(route2.IsActive);
    }

    [Fact(DisplayName = "routes that are in the process of pop are not restored")]
    public void RoutesThatAreInTheProcessOfPopAreNotRestored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();

        ModalRoute route1 = ModalRoute.Of(tester.Element(Find.Text("Route: Foo")))!;
        int notifyCount = 0;
        route1.RestorationScopeId.AddListener(() => notifyCount++);
        Assert.True(route1.IsActive);
        Assert.NotNull(route1.RestorationScopeId.Value);
        Assert.True(route1.Animation!.IsCompleted);
        Assert.Equal(0, notifyCount);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        Assert.Equal(1, notifyCount);
        tester.Pump();
        tester.Pump();

        // Pop is in progress.
        Assert.Null(route1.RestorationScopeId.Value);
        Assert.Equal("Foo", route1.Settings.Name);
        Assert.False(route1.Animation!.IsCompleted);
        Assert.False(route1.Animation!.IsDismissed);
        Assert.False(route1.IsActive);

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("Foo", skipOffstage: false));
        Finds.OneWidget(FindRoute("home", count: 1));
        Assert.Equal(1, notifyCount);
    }

    [Fact(DisplayName = "routes are restored in the right order")]
    public void RoutesAreRestoredInTheRightOrder()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route1");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route1"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route2");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route2"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route3");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route3"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route4");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route4"));

        tester.RestartAndRestore();

        Finds.OneWidget(FindRoute("route4"));
        Finds.OneWidget(FindRoute("route3", skipOffstage: false));
        Finds.OneWidget(FindRoute("route2", skipOffstage: false));
        Finds.OneWidget(FindRoute("route1", skipOffstage: false));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route3"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route2"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route1"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("home"));
    }

    [Fact(DisplayName = "all routes up to first unrestorable are restored")]
    public void AllRoutesUpToFirstUnrestorableAreRestored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route1");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route1"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route2");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route2"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("route3");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route3"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route4");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route4"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePush(RouteBuilder, arguments: "route5");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route5"));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("route5", skipOffstage: false));
        Finds.Nothing(FindRoute("route4", skipOffstage: false));
        Finds.Nothing(FindRoute("route3", skipOffstage: false));

        Finds.OneWidget(FindRoute("route2"));
        Finds.OneWidget(FindRoute("route1", skipOffstage: false));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));
    }

    [Fact(DisplayName = "removing unrestorable routes restores all of them")]
    public void RemovingUnrestorableRoutesRestoresAllOfThem()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        Finds.OneWidget(FindRoute("home"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route1");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route1"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route2");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route2"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("route3");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route3"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route4");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route4"));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("route5");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("route5"));

        Route route = ModalRoute.Of(tester.Element(Find.Text("Route: route3", skipOffstage: false)))!;
        Assert.Equal("route3", route.Settings.Name);
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RemoveRoute(route);
        tester.PumpAndSettle();

        tester.RestartAndRestore();

        Finds.OneWidget(FindRoute("route5"));
        Finds.OneWidget(FindRoute("route4", skipOffstage: false));
        Finds.Nothing(FindRoute("route3", skipOffstage: false));
        Finds.OneWidget(FindRoute("route2", skipOffstage: false));
        Finds.OneWidget(FindRoute("route1", skipOffstage: false));
        Finds.OneWidget(FindRoute("home", skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "Illegal arguments throw")]
    public void IllegalArgumentsThrow()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidget());
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Bar");
        tester.PumpAndSettle();

        Route oldRoute = ModalRoute.Of(tester.Element(Find.Text("Route: Bar")))!;
        Assert.Equal("Bar", oldRoute.Settings.Name);

        void ThrowsAssertion(string message, Action action) =>
            Assert.Contains(message, Assert.ThrowsAny<Exception>(action).Message);

        const string arguments = "The arguments object must be serializable via the StandardMessageCodec.";
        const string builder = "The provided routeBuilder must be a static function.";

        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed(
                "Foo",
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacementNamed(
                "Foo",
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePopAndPushNamed(
                "Foo",
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamedAndRemoveUntil(
                "Foo",
                _ => false,
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePush(
                RouteBuilder,
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacement(
                RouteBuilder,
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushAndRemoveUntil(
                RouteBuilder,
                _ => false,
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplace(
                newRouteBuilder: RouteBuilder,
                oldRoute: oldRoute,
                arguments: new object()));
        ThrowsAssertion(
            arguments,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplaceRouteBelow(
                newRouteBuilder: RouteBuilder,
                anchorRoute: oldRoute,
                arguments: new object()));

        ThrowsAssertion(
            builder,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePush((_, _) => new FakeRoute()));
        ThrowsAssertion(
            builder,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushReplacement(
                (_, _) => new FakeRoute()));
        ThrowsAssertion(
            builder,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushAndRemoveUntil(
                (_, _) => new FakeRoute(),
                _ => false));
        ThrowsAssertion(
            builder,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplace(
                newRouteBuilder: (_, _) => new FakeRoute(),
                oldRoute: oldRoute));
        ThrowsAssertion(
            builder,
            () => tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorableReplaceRouteBelow(
                newRouteBuilder: (_, _) => new FakeRoute(),
                anchorRoute: oldRoute));
    }

    [Fact(DisplayName = "Moving scopes")]
    public void MovingScopes()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root", child: new TestWidget(restorationId: null)));
        TapRouteCounter("home", tester);
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));

        // Nothing is restored.
        tester.RestartAndRestore();
        Finds.Nothing(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 0));

        TapRouteCounter("home", tester);
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();

        // Move navigator into restoration scope.
        tester.PumpWidget(new RootRestorationScope(restorationId: "root", child: new TestWidget()));

        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));

        // Everything is restored.
        tester.RestartAndRestore();
        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));

        // Move navigator out of restoration scope.
        tester.PumpWidget(new RootRestorationScope(restorationId: "root", child: new TestWidget(restorationId: null)));

        Finds.OneWidget(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));

        // Nothing is restored.
        tester.RestartAndRestore();
        Finds.Nothing(FindRoute("Foo"));
        Finds.OneWidget(FindRoute("home", count: 0));
    }

    [Fact(DisplayName = "Restoring pages")]
    public void RestoringPages()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new PagedTestWidget());
        Finds.OneWidget(FindRoute("home", count: 0));
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();
        TapRouteCounter("Foo", tester);
        TapRouteCounter("Foo", tester);
        Finds.OneWidget(FindRoute("Foo", count: 2));

        TestRestorationData data = tester.GetRestorationData();
        tester.RestartAndRestore();

        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("bar");
        tester.PumpAndSettle();
        TapRouteCounter("bar", tester);
        Finds.OneWidget(FindRoute("bar", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("Foo");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("Foo", count: 0));

        tester.RestoreFrom(data);

        Finds.Nothing(FindRoute("bar", skipOffstage: false));
        Finds.OneWidget(FindRoute("Foo", count: 2));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("bar");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("bar", count: 0));
    }

    [Fact(DisplayName = "Unrestorable pages")]
    public void UnrestorablePages()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new PagedTestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));
        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p1");
        tester.PumpAndSettle();
        TapRouteCounter("p1", tester);
        Finds.OneWidget(FindRoute("p1", count: 1));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("r1");
        tester.PumpAndSettle();
        TapRouteCounter("r1", tester);
        Finds.OneWidget(FindRoute("r1", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p2", restoreState: false);
        tester.PumpAndSettle();
        TapRouteCounter("p2", tester);
        Finds.OneWidget(FindRoute("p2", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("r2");
        tester.PumpAndSettle();
        TapRouteCounter("r2", tester);
        Finds.OneWidget(FindRoute("r2", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p3");
        tester.PumpAndSettle();
        TapRouteCounter("p3", tester);
        Finds.OneWidget(FindRoute("p3", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("r3");
        tester.PumpAndSettle();
        TapRouteCounter("r3", tester);
        Finds.OneWidget(FindRoute("r3", count: 1));

        tester.RestartAndRestore();

        Finds.Nothing(FindRoute("r2", skipOffstage: false));
        Finds.OneWidget(FindRoute("r3", count: 1));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("p3", count: 1));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("p2", count: 0));
        // Page did not restore its state!
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("r1", count: 1));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("p1", count: 1));
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("home", count: 1));
    }

    [Fact(DisplayName = "removed page is not restored")]
    public void RemovedPageIsNotRestored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new PagedTestWidget());
        TapRouteCounter("home", tester);
        Finds.OneWidget(FindRoute("home", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p1");
        tester.PumpAndSettle();
        TapRouteCounter("p1", tester);
        Finds.OneWidget(FindRoute("p1", count: 1));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).RestorablePushNamed("r1");
        tester.PumpAndSettle();
        TapRouteCounter("r1", tester);
        Finds.OneWidget(FindRoute("r1", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p2");
        tester.PumpAndSettle();
        TapRouteCounter("p2", tester);
        Finds.OneWidget(FindRoute("p2", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).RemovePage("p1");
        tester.PumpAndSettle();

        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.Nothing(FindRoute("p1", count: 1, skipOffstage: false));
        Finds.Nothing(FindRoute("r1", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("p2", count: 1));

        tester.RestartAndRestore();

        Finds.OneWidget(FindRoute("home", count: 1, skipOffstage: false));
        Finds.Nothing(FindRoute("p1", count: 1, skipOffstage: false));
        Finds.Nothing(FindRoute("r1", count: 1, skipOffstage: false));
        Finds.OneWidget(FindRoute("p2", count: 1));

        tester.State<PagedTestNavigatorState>(Find.ByType<PagedTestNavigator>()).AddPage("p1");
        tester.PumpAndSettle();
        Finds.OneWidget(FindRoute("p1", count: 0));
    }

    [DebugOnlyFact(DisplayName = "Helpful assert thrown all routes in onGenerateInitialRoutes are not restorable")]
    public void HelpfulAssertThrownAllRoutesInOnGenerateInitialRoutesAreNotRestorable()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "material_app",
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Container(),
            },
            onGenerateInitialRoutes: initialRoute =>
            [
                new MaterialPageRoute<object?>(builder: context => new Container()),
            ]));
        tester.RestartAndRestore();
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains(
            "All routes returned by onGenerateInitialRoutes are not restorable.",
            ((AssertionError)exception!).Message);
    }

    private static Route RouteBuilder(BuildContext context, object? arguments)
    {
        return new MaterialPageRoute<object?>(builder: context => new RouteWidget(name: (string)arguments!));
    }

    private static Route RouteFutureBuilder(BuildContext context, object? arguments)
    {
        return new MaterialPageRoute<object?>(builder: context => new RouteFutureWidget());
    }

    private sealed class PagedTestWidget : StatelessWidget
    {
        public string RestorationId { get; }

        public PagedTestWidget(Key? key = null, string restorationId = "app") : base(key: key)
        {
            RestorationId = restorationId;
        }

        public override Widget Build(BuildContext context)
        {
            return new RootRestorationScope(
                restorationId: RestorationId,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: MediaQueryData.FromView(View.Of(context)),
                        child: new PagedTestNavigator())));
        }
    }

    private sealed class PagedTestNavigator : StatefulWidget
    {
        public PagedTestNavigator(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new PagedTestNavigatorState();
    }

    private sealed class PagedTestNavigatorState : RestorationState
    {
        private readonly RestorableString _routes = new RestorableString("r-home");

        private PagedTestNavigator Widget => (PagedTestNavigator)StateWidget;

        public void AddPage(string name, bool restoreState = true, int? index = null)
        {
            Assert.True(!name.Contains(","));
            Assert.True(!name.StartsWith("r-"));
            List<string> routes = _routes.Value.Split(",").ToList();
            name = restoreState ? $"r-{name}" : name;
            if (index != null)
            {
                routes.Insert(index!.Value, name);
            }
            else
            {
                routes.Add(name);
            }
            SetState(() => _routes.Value = string.Join(",", routes));
        }

        public bool RemovePage(string name)
        {
            List<string> routes = _routes.Value.Split(",").ToList();
            if (routes.Remove(name) || routes.Remove($"r-{name}"))
            {
                SetState(() => _routes.Value = string.Join(",", routes));
                return true;
            }
            return false;
        }

        public override Widget Build(BuildContext context)
        {
            return new Navigator(
                restorationScopeId: "nav",
                onPopPage: (route, result) =>
                {
                    if (route.DidPop(result))
                    {
                        RemovePage(route.Settings.Name!);
                        return true;
                    }
                    return false;
                },
                pages: _routes.Value.Length == 0
                    ? []
                    : _routes.Value.Split(",").Select(name =>
                    {
                        if (name.StartsWith("r-"))
                        {
                            name = name[2..];
                            return new TestPage(name: name, restorationId: name, key: new ValueKey<string>(name));
                        }
                        return new TestPage(name: name, key: new ValueKey<string>(name));
                    }).ToList(),
                onGenerateRoute: settings => new MaterialPageRoute<int>(
                    settings: settings,
                    builder: context => new RouteWidget(name: settings.Name!, arguments: settings.Arguments)));
        }

        protected override string? RestorationId => "router";

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(_routes, "routes");
        }

        public override void Dispose()
        {
            base.Dispose();
            _routes.Dispose();
        }
    }

    private sealed record TestPage : Page
    {
        public TestPage(string name, LocalKey? key = null, string? restorationId = null) : base(key: key, name: name,
            restorationId: restorationId)
        {
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new MaterialPageRoute<object?>(settings: this, builder: context => new RouteWidget(name: Name!));
        }
    }

    private sealed class TestWidget : StatelessWidget
    {
        public string? RestorationId { get; }

        public TestWidget(Key? key = null, string? restorationId = "app") : base(key: key)
        {
            RestorationId = restorationId;
        }

        public override Widget Build(BuildContext context)
        {
            return new RootRestorationScope(
                restorationId: RestorationId,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: MediaQueryData.FromView(View.Of(context)),
                        child: new Navigator(
                            initialRoute: "home",
                            restorationScopeId: "app",
                            onGenerateRoute: settings => new MaterialPageRoute<int>(
                                settings: settings,
                                builder: context => new RouteWidget(
                                    name: settings.Name!,
                                    arguments: settings.Arguments))))));
        }
    }

    private sealed class RouteWidget : StatefulWidget
    {
        public string Name { get; }

        public object? Arguments { get; }

        public RouteWidget(string name, Key? key = null, object? arguments = null) : base(key: key)
        {
            Name = name;
            Arguments = arguments;
        }

        public override State CreateState() => new RouteWidgetState();
    }

    private sealed class RouteWidgetState : RestorationState
    {
        public RestorableInt Counter { get; } = new RestorableInt(0);

        private RouteWidget Widget => (RouteWidget)StateWidget;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(Counter, "counter");
        }

        protected override string? RestorationId => "stateful";

        public override void Dispose()
        {
            base.Dispose();
            Counter.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: new Column(
                children:
                [
                    new GestureDetector(
                        child: new Text($"Route: {Widget.Name}"),
                        onTap: () => SetState(() => Counter.Value++)),
                    .. Widget.Arguments != null ? (Text[])[new Text($"Arguments(home): {Widget.Arguments}")] : [],
                    new Text($"Counter({Widget.Name}): {Counter.Value}"),
                ]));
        }
    }

    private sealed class RouteFutureWidget : StatefulWidget
    {
        public RouteFutureWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new RouteFutureWidgetState();
    }

    private sealed class RouteFutureWidgetState : RestorationState
    {
        public RestorableRouteFuture<int> RouteFuture { get; set; } = null!;

        public int? Value { get; set; }

        private RouteFutureWidget Widget => (RouteFutureWidget)StateWidget;

        public override void InitState()
        {
            base.InitState();
            RouteFuture = new RestorableRouteFuture<int>(
                onPresent: (navigatorState, arguments) => navigatorState.RestorablePushNamed((string)arguments!),
                onComplete: i => SetState(() => Value = i));
        }

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(RouteFuture, "routeFuture");
        }

        protected override string? RestorationId => "routefuturewidget";

        public override void Dispose()
        {
            base.Dispose();
            RouteFuture.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: new Text($"Return value: {Value}"));
        }
    }

    private static Finder FindRoute(
        string name,
        object? arguments = null,
        int? count = null,
        bool skipOffstage = true) => Find.ByElementPredicate(
        candidate => candidate.Widget is RouteWidget widget
                     && widget.Name == name
                     && (arguments == null || Equals(widget.Arguments, arguments))
                     && (count == null
                         || ((RouteWidgetState)((StatefulElement)candidate).State).Counter.Value == count),
        description: $"Route(name: {name}, arguments: {arguments}, count: {count})",
        skipOffstage: skipOffstage);

    private static void TapRouteCounter(string name, FrameworkDartTester tester)
    {
        tester.Tap(Find.Text($"Route: {name}"));
        tester.Pump();
    }

    private sealed class FakeRoute : Route
    {
    }
}
