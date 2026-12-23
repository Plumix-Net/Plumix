using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/routes_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RoutesUpstreamDartParityTests
{
    private static readonly Color Transparent = new Color(0x00000000);

    private static readonly Color Green = new Color(0xFF00FF00);

    private static readonly Color Black = new Color(0xFF000000);

    private static readonly Color White = new Color(0xFFFFFFFF);

    private static readonly List<string> Results = [];

    private static HashSet<TestRoute> Routes = new HashSet<TestRoute>();

    [Fact(DisplayName = "Route settings")]
    public void RouteSettings()
    {
        using var tester = new FrameworkDartTester();
        var settings = new RouteSettings(Name: "A");
        DartMatchers.HasOneLineDescription(settings.ToString());
    }

    [Fact(DisplayName = "Route settings arguments")]
    public void RouteSettingsArguments()
    {
        using var tester = new FrameworkDartTester();
        var settings = new RouteSettings(Name: "A");
        Assert.Null(settings.Arguments);

        object arguments = new object();
        var settings2 = new RouteSettings(Name: "A", Arguments: arguments);
        Assert.Same(arguments, settings2.Arguments);
    }

    [Fact(DisplayName = "Route management - push, replace, pop sequence")]
    public void RouteManagementPushReplacePopSequence()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: navigatorKey, onGenerateRoute: _ => new TestRoute("initial"))));
        NavigatorState host = navigatorKey.CurrentState!;
        RunNavigatorTest(
            tester,
            host,
            () => { },
            ["initial: install", "initial: didAdd", "initial: didChangeNext null"]);
        TestRoute second = null!;
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(second = new TestRoute("second")),
            ["second: install", "second: didPush", "second: didChangeNext null", "initial: didChangeNext second"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(new TestRoute("third")),
            ["third: install", "third: didPush", "third: didChangeNext null", "second: didChangeNext third"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Replace(oldRoute: second, newRoute: new TestRoute("two")),
            [
                "two: install",
                "two: didReplace second",
                "two: didChangeNext third",
                "initial: didChangeNext two",
                "second: dispose",
            ]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Pop("hello"),
            ["third: didPop hello", "two: didPopNext third"],
            ["third: dispose"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Pop("good bye"),
            ["two: didPop good bye", "initial: didPopNext two"],
            ["two: dispose"]);
        tester.PumpWidget(new Container());
        Assert.Equal((string[])["initial: dispose"], Results);
        Assert.True(Routes.Count == 0);
        Results.Clear();
    }

    [Fact(DisplayName = "Route management - push, remove, pop")]
    public void RouteManagementPushRemovePop()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: navigatorKey, onGenerateRoute: _ => new TestRoute("first"))));
        NavigatorState host = navigatorKey.CurrentState!;
        RunNavigatorTest(tester, host, () => { }, ["first: install", "first: didAdd", "first: didChangeNext null"]);
        TestRoute second = null!;
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(second = new TestRoute("second")),
            ["second: install", "second: didPush", "second: didChangeNext null", "first: didChangeNext second"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(new TestRoute("third")),
            ["third: install", "third: didPush", "third: didChangeNext null", "second: didChangeNext third"]);
        RunNavigatorTest(tester, host, () => host.RemoveRouteBelow(second), ["first: dispose"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Pop("good bye"),
            ["third: didPop good bye", "second: didPopNext third"],
            ["third: dispose"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(new TestRoute("three")),
            ["three: install", "three: didPush", "three: didChangeNext null", "second: didChangeNext three"]);
        TestRoute four = null!;
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(four = new TestRoute("four")),
            ["four: install", "four: didPush", "four: didChangeNext null", "three: didChangeNext four"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.RemoveRouteBelow(four),
            ["second: didChangeNext four", "three: dispose"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Pop("the end"),
            ["four: didPop the end", "second: didPopNext four"],
            ["four: dispose"]);
        tester.PumpWidget(new Container());
        Assert.Equal((string[])["second: dispose"], Results);
        Assert.True(Routes.Count == 0);
        Results.Clear();
    }

    [Fact(DisplayName = "Route management - push, replace, popUntil")]
    public void RouteManagementPushReplacePopUntil()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: navigatorKey, onGenerateRoute: _ => new TestRoute("A"))));
        NavigatorState host = navigatorKey.CurrentState!;
        RunNavigatorTest(tester, host, () => { }, ["A: install", "A: didAdd", "A: didChangeNext null"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(new TestRoute("B")),
            ["B: install", "B: didPush", "B: didChangeNext null", "A: didChangeNext B"]);
        TestRoute routeC = null!;
        RunNavigatorTest(
            tester,
            host,
            () => host.Push(routeC = new TestRoute("C")),
            ["C: install", "C: didPush", "C: didChangeNext null", "B: didChangeNext C"]);
        Assert.True(routeC.IsActive);
        TestRoute routeB = null!;
        RunNavigatorTest(
            tester,
            host,
            () => host.ReplaceRouteBelow(anchorRoute: routeC, newRoute: routeB = new TestRoute("b")),
            ["b: install", "b: didReplace B", "b: didChangeNext C", "A: didChangeNext b", "B: dispose"]);
        RunNavigatorTest(
            tester,
            host,
            () => host.PopUntil(route => route == routeB),
            ["C: didPop null", "b: didPopNext C"],
            ["C: dispose"]);
        tester.PumpWidget(new Container());
        Assert.Equal((string[])["b: dispose", "A: dispose"], Results);
        Assert.True(Routes.Count == 0);
        Results.Clear();
    }

    [Fact(DisplayName = "Route localHistory - popUntil")]
    public void RouteLocalHistoryPopUntil()
    {
        using var tester = new FrameworkDartTester();
        var routeA = new TestRoute("A");
        routeA.AddLocalHistoryEntry(new LocalHistoryEntry(onRemove: () => routeA.Log("onRemove 0")));
        routeA.AddLocalHistoryEntry(new LocalHistoryEntry(onRemove: () => routeA.Log("onRemove 1")));
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: navigatorKey, onGenerateRoute: _ => routeA)));
        NavigatorState host = navigatorKey.CurrentState!;
        RunNavigatorTest(
            tester,
            host,
            () => host.PopUntil(route => !route.WillHandlePopInternally),
            [
                "A: install",
                "A: didAdd",
                "A: didChangeNext null",
                "A: didPop null",
                "A: onRemove 1",
                "A: didPop null",
                "A: onRemove 0",
            ]);

        RunNavigatorTest(tester, host, () => host.PopUntil(route => !route.WillHandlePopInternally), []);
        tester.PumpWidget(new Container());
        Assert.True(Routes.Count == 0);
        Results.Clear();
    }

    [Fact(DisplayName = "PageRouteObserver calls correct listeners")]
    public void CallsCorrectListeners()
    {
        var observer = new RouteObserver<PageRoute>();
        var pageRouteAware1 = new MockRouteAware();
        var route1 = new MockPageRoute();
        observer.Subscribe(pageRouteAware1, route1);
        Assert.Equal(1, pageRouteAware1.DidPushCount);

        var pageRouteAware2 = new MockRouteAware();
        var route2 = new MockPageRoute();
        observer.DidPush(route2, route1);
        Assert.Equal(1, pageRouteAware1.DidPushNextCount);

        observer.Subscribe(pageRouteAware2, route2);
        Assert.Equal(1, pageRouteAware2.DidPushCount);

        observer.DidPop(route2, route1);
        Assert.Equal(1, pageRouteAware2.DidPopCount);
        Assert.Equal(1, pageRouteAware1.DidPopNextCount);
    }

    [Fact(DisplayName = "PageRouteObserver does not call listeners for non-PageRoute")]
    public void DoesNotCallListenersForNonPageRoute()
    {
        var observer = new RouteObserver<PageRoute>();
        var pageRouteAware = new MockRouteAware();
        var pageRoute = new MockPageRoute();
        var route = new MockRoute();
        observer.Subscribe(pageRouteAware, pageRoute);
        Assert.Equal(1, pageRouteAware.DidPushCount);

        observer.DidPush(route, pageRoute);
        observer.DidPop(route, pageRoute);

        Assert.Equal(1, pageRouteAware.DidPushCount);
        Assert.Equal(0, pageRouteAware.DidPopCount);
    }

    [Fact(DisplayName = "PageRouteObserver does not call listeners when already subscribed")]
    public void DoesNotCallListenersWhenAlreadySubscribed()
    {
        var observer = new RouteObserver<PageRoute>();
        var pageRouteAware = new MockRouteAware();
        var pageRoute = new MockPageRoute();
        observer.Subscribe(pageRouteAware, pageRoute);
        observer.Subscribe(pageRouteAware, pageRoute);
        Assert.Equal(1, pageRouteAware.DidPushCount);
    }

    [Fact(DisplayName = "PageRouteObserver does not call listeners when unsubscribed")]
    public void DoesNotCallListenersWhenUnsubscribed()
    {
        var observer = new RouteObserver<PageRoute>();
        var pageRouteAware = new MockRouteAware();
        var pageRoute = new MockPageRoute();
        var nextPageRoute = new MockPageRoute();
        observer.Subscribe(pageRouteAware, pageRoute);
        observer.Subscribe(pageRouteAware, nextPageRoute);
        Assert.Equal(2, pageRouteAware.DidPushCount);

        observer.Unsubscribe(pageRouteAware);

        observer.DidPush(nextPageRoute, pageRoute);
        observer.DidPop(nextPageRoute, pageRoute);

        Assert.Equal(2, pageRouteAware.DidPushCount);
        Assert.Equal(0, pageRouteAware.DidPopCount);
    }

    [DebugOnlyFact(DisplayName = "PageRouteObserver releases reference to route when unsubscribed")]
    public void ReleasesReferenceToRouteWhenUnsubscribed()
    {
        var observer = new RouteObserver<PageRoute>();
        var pageRouteAware = new MockRouteAware();
        var page2RouteAware = new MockRouteAware();
        var pageRoute = new MockPageRoute();
        var nextPageRoute = new MockPageRoute();
        observer.Subscribe(pageRouteAware, pageRoute);
        observer.Subscribe(pageRouteAware, nextPageRoute);
        observer.Subscribe(page2RouteAware, pageRoute);
        observer.Subscribe(page2RouteAware, nextPageRoute);
        Assert.Equal(2, pageRouteAware.DidPushCount);
        Assert.Equal(2, page2RouteAware.DidPushCount);

        Assert.True(observer.DebugObservingRoute(pageRoute));
        Assert.True(observer.DebugObservingRoute(nextPageRoute));

        observer.Unsubscribe(pageRouteAware);

        Assert.True(observer.DebugObservingRoute(pageRoute));
        Assert.True(observer.DebugObservingRoute(nextPageRoute));

        observer.Unsubscribe(page2RouteAware);

        Assert.False(observer.DebugObservingRoute(pageRoute));
        Assert.False(observer.DebugObservingRoute(nextPageRoute));
    }

    [Fact(DisplayName = "Can autofocus a TextField nested in a Focus in a route.")]
    public void CanAutofocusATextFieldNestedInAFocusInARoute()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        tester.AddTearDown(() => controller.Dispose());

        var focusNode = new FocusNode(debugLabel: "Test Node");
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, input, @out) => new Focus(child: new TestTextField(
                autofocus: true,
                focusNode: focusNode,
                controller: controller)))));
        tester.Pump();

        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "PageRouteBuilder reverseTransitionDuration defaults to 300ms")]
    public void ReverseTransitionDurationDefaultsTo300ms()
    {
        using var tester = new FrameworkDartTester();
        // Default PageRouteBuilder reverse transition duration should be 300ms.
        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (context, input, @out) => new Text("Page Two"))),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Open page"));
        Finds.OneWidget(Find.Text("Page Two"));

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') should be present halfway through the reverse transition.
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') should be present at the very end of the reverse transition.
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') have transitioned out after 300ms.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(Find.Text("Page Two"));
        Finds.OneWidget(Find.Text("Open page"));
    }

    [Fact(DisplayName = "PageRouteBuilder reverseTransitionDuration can be customized")]
    public void ReverseTransitionDurationCanBeCustomized()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (context, input, @out) => new Text("Page Two"),
                    reverseTransitionDuration: TimeSpan.FromMilliseconds(150))),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Open page"));
        Finds.OneWidget(Find.Text("Page Two"));

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') should be present halfway through the reverse transition.
        tester.Pump(TimeSpan.FromMilliseconds(75));
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') should be present at the very end of the reverse transition.
        tester.Pump(TimeSpan.FromMilliseconds(75));
        Finds.OneWidget(Find.Text("Page Two"));

        // Text('Page Two') have transitioned out after 500ms.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(Find.Text("Page Two"));
        Finds.OneWidget(Find.Text("Open page"));
    }

    [Fact(DisplayName = "TransitionRoute secondary animation is kDismissed when next route finishes pop")]
    public void SecondaryAnimationIsKDismissedWhenNextRouteFinishesPop()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Text("home")));

        // Push page one, its secondary animation is kAlwaysDismissedAnimation.
        ProxyAnimation secondaryAnimationProxyPageOne = null!;
        ProxyAnimation animationPageOne = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            secondaryAnimationProxyPageOne = (ProxyAnimation)secondaryAnimation;
            animationPageOne = (ProxyAnimation)animation;
            return new Text("Page One");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageOne = (ProxyAnimation)secondaryAnimationProxyPageOne.Parent!;
        Assert.Equal(1.0, animationPageOne.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);

        // Push page two, the secondary animation of page one is the primary
        // animation of page two.
        ProxyAnimation secondaryAnimationProxyPageTwo = null!;
        ProxyAnimation animationPageTwo = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            secondaryAnimationProxyPageTwo = (ProxyAnimation)secondaryAnimation;
            animationPageTwo = (ProxyAnimation)animation;
            return new Text("Page Two");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageTwo = (ProxyAnimation)secondaryAnimationProxyPageTwo.Parent!;
        Assert.Equal(1.0, animationPageTwo.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageTwo.Parent);
        Assert.Equal(animationPageTwo.Parent, secondaryAnimationPageOne.Parent);

        // Pop page two, the secondary animation of page one becomes
        // kAlwaysDismissedAnimation.
        navigator.CurrentState!.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(animationPageTwo.Parent, secondaryAnimationPageOne.Parent);
        tester.PumpAndSettle();
        Assert.Equal(0.0, animationPageTwo.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);
    }

    [Fact(DisplayName = "TransitionRoute secondary animation is kDismissed when next route is removed")]
    public void SecondaryAnimationIsKDismissedWhenNextRouteIsRemoved()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Text("home")));

        // Push page one, its secondary animation is kAlwaysDismissedAnimation.
        ProxyAnimation secondaryAnimationProxyPageOne = null!;
        ProxyAnimation animationPageOne = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            secondaryAnimationProxyPageOne = (ProxyAnimation)secondaryAnimation;
            animationPageOne = (ProxyAnimation)animation;
            return new Text("Page One");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageOne = (ProxyAnimation)secondaryAnimationProxyPageOne.Parent!;
        Assert.Equal(1.0, animationPageOne.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);

        // Push page two, the secondary animation of page one is the primary
        // animation of page two.
        ProxyAnimation secondaryAnimationProxyPageTwo = null!;
        ProxyAnimation animationPageTwo = null!;
        Route secondRoute = null!;
        navigator.CurrentState!.Push(secondRoute = new PageRouteBuilder(pageBuilder: (_, animation,
            secondaryAnimation) =>
        {
            secondaryAnimationProxyPageTwo = (ProxyAnimation)secondaryAnimation;
            animationPageTwo = (ProxyAnimation)animation;
            return new Text("Page Two");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageTwo = (ProxyAnimation)secondaryAnimationProxyPageTwo.Parent!;
        Assert.Equal(1.0, animationPageTwo.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageTwo.Parent);
        Assert.Equal(animationPageTwo.Parent, secondaryAnimationPageOne.Parent);

        // Remove the second route, the secondary animation of page one is
        // kAlwaysDismissedAnimation again.
        navigator.CurrentState!.RemoveRoute(secondRoute);
        tester.Pump();
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);
    }

    [Fact(DisplayName =
        "TransitionRoute delegated transitions are removed when secondary animation is dismissed and next "
        + "route is removed")]
    public void DelegatedTransitionsAreRemovedWhenSecondaryAnimationIsDismissedAndNextRouteIsRem()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Text("home")));

        // Push first page with custom transition builder.
        Route firstRoute = new CupertinoSheetRoute<object?>(builder: _ => new Text("Page One"));

        navigator.CurrentState!.Push(firstRoute);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page One"));
        Finder cupertinoSheetDelegatedTransitionFinder = Find.Ancestor(
            of: Find.Ancestor(of: Find.ByType<ClipRSuperellipse>(), matching: Find.ByType<AnimatedBuilder>()),
            matching: Find.ByType<ScaleTransition>());
        Finds.OneWidget(cupertinoSheetDelegatedTransitionFinder);

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();

        // Verify home is still visible without transitions.
        Finds.OneWidget(Find.Text("home"));

        // Verify the delegated transition is removed.
        Finds.Nothing(cupertinoSheetDelegatedTransitionFinder);
    }

    [Fact(DisplayName = "TransitionRoute secondary animation is kDismissed after train hopping finishes and pop")]
    public void SecondaryAnimationIsKDismissedAfterTrainHoppingFinishesAndPop()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Text("home")));

        // Push page one, its secondary animation is kAlwaysDismissedAnimation.
        ProxyAnimation secondaryAnimationProxyPageOne = null!;
        ProxyAnimation animationPageOne = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            secondaryAnimationProxyPageOne = (ProxyAnimation)secondaryAnimation;
            animationPageOne = (ProxyAnimation)animation;
            return new Text("Page One");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageOne = (ProxyAnimation)secondaryAnimationProxyPageOne.Parent!;
        Assert.Equal(1.0, animationPageOne.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);

        // Push page two, the secondary animation of page one is the primary
        // animation of page two.
        ProxyAnimation animationPageTwo = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            animationPageTwo = (ProxyAnimation)animation;
            return new Text("Page Two");
        }));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(animationPageTwo.Parent, secondaryAnimationPageOne.Parent);

        // Replace with a different route while push is ongoing to trigger
        // TrainHopping.
        ProxyAnimation animationPageThree = null!;
        navigator.CurrentState!.PushReplacement(new TestPageRouteBuilder(pageBuilder: (_, animation,
            secondaryAnimation) =>
        {
            animationPageThree = (ProxyAnimation)animation;
            return new Text("Page Three");
        }));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.IsAssignableFrom<TrainHoppingAnimation>(secondaryAnimationPageOne.Parent);
        var trainHopper = (TrainHoppingAnimation)secondaryAnimationPageOne.Parent!;
        Assert.Equal(animationPageTwo.Parent, trainHopper.CurrentTrain);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.IsNotAssignableFrom<TrainHoppingAnimation>(secondaryAnimationPageOne.Parent);
        Assert.Equal(animationPageThree.Parent, secondaryAnimationPageOne.Parent);
        Assert.Null(trainHopper.CurrentTrain);
        // Has been disposed.
        tester.PumpAndSettle();
        Assert.Equal(animationPageThree.Parent, secondaryAnimationPageOne.Parent);

        // Pop page three.
        navigator.CurrentState!.Pop();
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);
    }

    [Fact(DisplayName = "TransitionRoute secondary animation is kDismissed when train hopping is interrupted")]
    public void SecondaryAnimationIsKDismissedWhenTrainHoppingIsInterrupted()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Text("home")));

        // Push page one, its secondary animation is kAlwaysDismissedAnimation.
        ProxyAnimation secondaryAnimationProxyPageOne = null!;
        ProxyAnimation animationPageOne = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            secondaryAnimationProxyPageOne = (ProxyAnimation)secondaryAnimation;
            animationPageOne = (ProxyAnimation)animation;
            return new Text("Page One");
        }));
        tester.Pump();
        tester.PumpAndSettle();
        var secondaryAnimationPageOne = (ProxyAnimation)secondaryAnimationProxyPageOne.Parent!;
        Assert.Equal(1.0, animationPageOne.Value);
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);

        // Push page two, the secondary animation of page one is the primary
        // animation of page two.
        ProxyAnimation animationPageTwo = null!;
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (_, animation, secondaryAnimation) =>
        {
            animationPageTwo = (ProxyAnimation)animation;
            return new Text("Page Two");
        }));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(animationPageTwo.Parent, secondaryAnimationPageOne.Parent);

        // Replace with a different route while push is ongoing to trigger
        // TrainHopping.
        navigator.CurrentState!.PushReplacement(new TestPageRouteBuilder(pageBuilder: (_, animation,
            secondaryAnimation) => new Text(
            "Page Three")));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.IsAssignableFrom<TrainHoppingAnimation>(secondaryAnimationPageOne.Parent);
        var trainHopper = (TrainHoppingAnimation)secondaryAnimationPageOne.Parent!;
        Assert.Equal(animationPageTwo.Parent, trainHopper.CurrentTrain);

        // Pop page three while replacement push is ongoing.
        navigator.CurrentState!.Pop();
        tester.Pump();
        Assert.IsAssignableFrom<TrainHoppingAnimation>(secondaryAnimationPageOne.Parent);
        var trainHopper2 = (TrainHoppingAnimation)secondaryAnimationPageOne.Parent!;
        Assert.Equal(animationPageTwo.Parent, trainHopper2.CurrentTrain);
        Assert.Null(trainHopper.CurrentTrain);
        // Has been disposed.
        tester.PumpAndSettle();
        Assert.Equal(AnimationConstants.KAlwaysDismissedAnimation, secondaryAnimationPageOne.Parent);
        Assert.Null(trainHopper2.CurrentTrain);
    }

    [Fact(DisplayName = "TransitionRoute secondary animation is triggered when pop initial route")]
    public void SecondaryAnimationIsTriggeredWhenPopInitialRoute()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Animation<double> secondaryAnimationOfRouteOne = null!;
        Animation<double> primaryAnimationOfRouteTwo = null!;
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigator,
            onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    if (settings.Name == "/")
                    {
                        secondaryAnimationOfRouteOne = secondaryAnimation;
                    }
                    else
                    {
                        primaryAnimationOfRouteTwo = animation;
                    }
                    return new Text("Page");
                }),
            initialRoute: "/a"));
        // The secondary animation of the bottom route should be chained with the
        // primary animation of top most route.
        Assert.Equal(1.0, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteOne.Value);
        // Pops the top most route and verifies two routes are still chained.
        navigator.CurrentState!.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(30));
        Assert.Equal(0.9, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteOne.Value);
        tester.PumpAndSettle();
        Assert.Equal(0.0, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteOne.Value);
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog handles transparent barrier color")]
    public void ShowGeneralDialogHandlesTransparentBarrierColor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new TestButton(
            onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                context: context,
                barrierDismissible: true,
                barrierLabel: "barrier_label",
                barrierColor: Transparent,
                transitionDuration: TimeSpan.Zero,
                pageBuilder: (innerContext, _, _) => new SizedBox()),
            child: new Text("Show Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 2);

        // Close the dialog.
        tester.TapAt(Offset.Zero);
        tester.Pump();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 1);
    }

    [Fact(DisplayName =
        "TransitionRoute showGeneralDialog adds non-dismissible barrier when barrierDismissible is false")]
    public void ShowGeneralDialogAddsNonDismissibleBarrierWhenBarrierDismissibleIsFalse()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new TestButton(
            onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                context: context,
                transitionDuration: TimeSpan.Zero,
                pageBuilder: (innerContext, _, _) => new SizedBox()),
            child: new Text("Show Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 2);
        var barrier = (ModalBarrier)Find.ByType<ModalBarrier>().Evaluate().Last().Widget;
        Assert.False(barrier.Dismissible);

        // Close the dialog.
        var navigatorElement = (StatefulElement)Find.ByType<Navigator>().Evaluate().Last();
        var navigatorState = (NavigatorState)navigatorElement.State;
        navigatorState.Pop();
        tester.PumpAndSettle();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 1);
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog uses null as a barrierLabel by default")]
    public void ShowGeneralDialogUsesNullAsABarrierLabelByDefault()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new TestButton(
            onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                context: context,
                transitionDuration: TimeSpan.Zero,
                pageBuilder: (innerContext, _, _) => new SizedBox()),
            child: new Text("Show Dialog")))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 2);
        var barrier = (ModalBarrier)Find.ByType<ModalBarrier>().Evaluate().Last().Widget;
        Assert.Same(null, barrier.SemanticsLabel);

        // Close the dialog.
        var navigatorElement = (StatefulElement)Find.ByType<Navigator>().Evaluate().Last();
        var navigatorState = (NavigatorState)navigatorElement.State;
        navigatorState.Pop();
        tester.PumpAndSettle();
        Finds.NWidgets(Find.ByType<ModalBarrier>(), 1);
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog uses root navigator by default")]
    public void ShowGeneralDialogUsesRootNavigatorByDefault()
    {
        using var tester = new FrameworkDartTester();
        var rootObserver = new DialogObserver();
        var nestedObserver = new DialogObserver();

        tester.PumpWidget(new TestWidgetsApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: settings => new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (context, _, _) => new TestButton(
                        onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                            context: context,
                            transitionDuration: TimeSpan.Zero,
                            pageBuilder: (innerContext, _, _) => new SizedBox()),
                        child: new Text("Show Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());

        Assert.Equal(1, rootObserver.DialogCount);
        Assert.Equal(0, nestedObserver.DialogCount);
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog uses nested navigator if useRootNavigator is false")]
    public void ShowGeneralDialogUsesNestedNavigatorIfUseRootNavigatorIsFalse()
    {
        using var tester = new FrameworkDartTester();
        var rootObserver = new DialogObserver();
        var nestedObserver = new DialogObserver();

        tester.PumpWidget(new TestWidgetsApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: settings => new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (context, _, _) => new TestButton(
                        onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                            useRootNavigator: false,
                            context: context,
                            transitionDuration: TimeSpan.Zero,
                            pageBuilder: (innerContext, _, _) => new SizedBox()),
                        child: new Text("Show Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());

        Assert.Equal(0, rootObserver.DialogCount);
        Assert.Equal(1, nestedObserver.DialogCount);
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog default argument values")]
    public void ShowGeneralDialogDefaultArgumentValues()
    {
        using var tester = new FrameworkDartTester();
        var rootObserver = new DialogObserver();

        tester.PumpWidget(new TestWidgetsApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => new TestButton(
                    onPressed: () => GeneralDialogs.ShowGeneralDialog<object?>(
                        context: context,
                        pageBuilder: (innerContext, _, _) => new SizedBox()),
                    child: new Text("Show Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<TestButton>());
        Assert.Equal(1, rootObserver.DialogRoutes.Count);
        ModalRoute route = rootObserver.DialogRoutes[^1];
        Assert.NotNull(route.BarrierDismissible);
        Assert.NotNull(route.BarrierColor);
        Assert.NotNull(route.TransitionDuration);
    }

    [Fact(DisplayName =
        "TransitionRoute showGeneralDialog avoids overlapping display features positioning with anchorPoint")]
    public void PositioningWithAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            builder: (context, child) => new MediaQuery(
                data: new MediaQueryData(
                    Size: new Size(800.0, 600.0),
                    DisplayFeatures:
                    [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: child!),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        GeneralDialogs.ShowGeneralDialog<object?>(
            context: context,
            pageBuilder: (context, _, _) => new Placeholder(),
            anchorPoint: new Offset(1000.0, 0.0));
        tester.PumpAndSettle();

        // Should take the right side of the screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName =
        "TransitionRoute showGeneralDialog avoids overlapping display features positioning with Directionality")]
    public void PositioningWithDirectionality()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            builder: (context, child) => new MediaQuery(
                data: new MediaQueryData(
                    Size: new Size(800.0, 600.0),
                    DisplayFeatures:
                    [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: new Directionality(textDirection: TextDirection.Rtl, child: child!)),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        GeneralDialogs.ShowGeneralDialog<object?>(context: context, pageBuilder: (context, _, _) => new Placeholder());
        tester.PumpAndSettle();

        // Since this is RTL, it should place the dialog on the right screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "TransitionRoute showGeneralDialog avoids overlapping display features positioning by default")]
    public void PositioningByDefault()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            builder: (context, child) => new MediaQuery(
                data: new MediaQueryData(
                    Size: new Size(800.0, 600.0),
                    DisplayFeatures:
                    [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: child!),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        GeneralDialogs.ShowGeneralDialog<object?>(context: context, pageBuilder: (context, _, _) => new Placeholder());
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(390.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "TransitionRoute reverseTransitionDuration defaults to transitionDuration")]
    public void ReverseTransitionDurationDefaultsToTransitionDuration()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        var observer = new TransitionDurationObserver();

        // Default PageRouteBuilder transition duration should be 300ms.
        tester.PumpWidget(new TestWidgetsApp(
            navigatorObservers: [observer],
            onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => new TestButton(
                    onPressed: () => Navigator.Of(context)
                        .Push(new PageRouteBuilder(pageBuilder: (innerContext, _, _) => new Container(
                        key: containerKey,
                        color: Green))),
                    child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Open page"));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present halfway through the transition.
        tester.Pump(observer.TransitionDuration / 2);
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present at the very end of the transition.
        tester.Pump(observer.TransitionDuration / 2);
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container have transitioned out after 300ms.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(Find.ByKey(containerKey));
    }

    [Fact(DisplayName = "TransitionRoute reverseTransitionDuration can be customized")]
    public void TransitionRouteReverseTransitionDurationCanBeCustomized()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new PageRouteBuilder(
                    pageBuilder: (innerContext, _, _) => new Container(key: containerKey, color: Green),
                    reverseTransitionDuration: TimeSpan.FromMilliseconds(150))),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Open page"));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present halfway through the transition.
        tester.Pump(TimeSpan.FromMilliseconds(75));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present at the very end of the transition.
        tester.Pump(TimeSpan.FromMilliseconds(75));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container have transitioned out after 150ms.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(Find.ByKey(containerKey));
    }

    [Fact(DisplayName = "TransitionRoute custom reverseTransitionDuration does not result in interrupted animations")]
    public void CustomReverseTransitionDurationDoesNotResultInInterruptedAnimations()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new PageRouteBuilder(
                    pageBuilder: (innerContext, _, _) => new Container(key: containerKey, color: Green),
                    reverseTransitionDuration: TimeSpan.FromMilliseconds(150))),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        // jump partway through the forward transition
        Finds.OneWidget(Find.ByKey(containerKey));

        // Gets the opacity of the fade transition while animating forwards.
        double topFadeTransitionOpacity = GetOpacity(containerKey, tester);

        // Pop the new route mid-transition.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();

        // Transition should not jump. In other words, the fade transition
        // opacity before and after animation changes directions should remain
        // the same.
        Assert.Equal(topFadeTransitionOpacity, GetOpacity(containerKey, tester));

        // Reverse transition duration should be:
        // Forward transition elapsed time: 200ms / 300ms = 2 / 3
        // Reverse transition remaining time: 150ms * 2 / 3 = 100ms
        // Container should be present at the very end of the transition.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container have transitioned out after 100ms.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Finds.Nothing(Find.ByKey(containerKey));
    }

    [Fact(DisplayName = "TransitionRoute Routes can use simulation and ignore durations")]
    public void RoutesCanUseSimulationAndIgnoreDurations()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new SimulationRoute(
                    simulationBuilder: (current, forward) =>
                    {
                        // This simulation takes 1.0 second to transit.
                        return new GravitySimulation(0.0, 0.0, 1.0, 1.0);
                    },
                    transitionDuration: TimeSpan.FromDays(1),
                    reverseTransitionDuration: TimeSpan.FromDays(1),
                    pageBuilder: (_, animation, secondaryAnimation) => new Container(key: containerKey, color: Green),
                    transitionBuilder: (context, animation, child) => child)),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Open page"));
        Finds.OneWidget(Find.ByKey(containerKey));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));

        tester.PumpAndSettle();

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present halfway through the transition.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container should be present at the very end of the transition.
        tester.Pump(TimeSpan.FromMilliseconds(490));
        Finds.OneWidget(Find.ByKey(containerKey));

        // Container have transitioned out after 500ms.
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Finds.Nothing(Find.ByKey(containerKey));
    }

    [Fact(DisplayName = "TransitionRoute Routes can use simulation value")]
    public void RoutesCanUseSimulationValue()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new TestWidgetsApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () => Navigator.Of(context).Push(new SimulationRoute(
                    simulationBuilder: (current, forward) => new ConstantVelocitySimulation(
                        forward: forward,
                        speed: 1.0),
                    transitionDuration: TimeSpan.FromDays(1),
                    reverseTransitionDuration: TimeSpan.FromDays(1),
                    pageBuilder: (_, animation, secondaryAnimation) => new Container(key: containerKey, color: Green),
                    transitionBuilder: (context, animation, child) => new FractionalTranslation(
                        translation: new Tween<Offset>(begin: new Offset(0.0, 1.0), end: Offset.Zero).Evaluate(
                            animation),
                        child: child))),
                child: new Text("Open page")))));

        // Open the new route.
        tester.Tap(Find.ByType<TestButton>());
        // Must pump two frames for the animation to take effect. The first pump
        // starts the animation, the 2nd pump makes the wiget appear.
        tester.Pump();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(new Offset(0.0, 600.0), tester.GetTopLeft(Find.ByKey(containerKey)));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.ByKey(containerKey)));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(containerKey)));

        tester.PumpAndSettle();

        // Pop the new route.
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        tester.Pump();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(containerKey)));

        // Container should be present halfway through the transition.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(new Offset(0.0, 300.0), tester.GetTopLeft(Find.ByKey(containerKey)));

        // Container should be present at the very end of the transition.
        tester.Pump(TimeSpan.FromMilliseconds(490));
        Finds.OneWidget(Find.ByKey(containerKey));
        Assert.Equal(new Offset(0.0, 594.0), tester.GetTopLeft(Find.ByKey(containerKey)));

        // Container have transitioned out after 500ms.
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Finds.Nothing(Find.ByKey(containerKey));
    }

    [Fact(DisplayName = "ModalRoute default barrierCurve")]
    public void DefaultBarrierCurve()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new Center(child: new TestButton(
            child: new Text("X"),
            onPressed: () =>
                Navigator.Of(context).Push(new TestDialogRouteWithCustomBarrierCurve<object?>(child: new Text(
                "Hello World"))))))));

        var defaultBarrierTween = new CurveTween(curve: Curves.Ease);
        int GetExpectedBarrierTweenAlphaValue(double t)
        {
            return Color.GetAlphaFromOpacity(defaultBarrierTween.Transform(t));
        }

        tester.Tap(Find.Text("X"));
        tester.Pump();
        Finder animatedModalBarrier = Find.ByType<AnimatedModalBarrier>();
        Finds.OneWidget(animatedModalBarrier);

        Animation<Color?> modalBarrierAnimation = null!;
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(Transparent, modalBarrierAnimation.Value);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.25), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.50), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.75), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.PumpAndSettle();
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(Black, modalBarrierAnimation.Value);
    }

    [Fact(DisplayName = "ModalRoute custom barrierCurve")]
    public void CustomBarrierCurve()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new Center(child: new TestButton(
            child: new Text("X"),
            onPressed: () => Navigator.Of(context).Push(new TestDialogRouteWithCustomBarrierCurve<object?>(
                child: new Text("Hello World"),
                barrierCurve: Curves.Linear)))))));

        var customBarrierTween = new CurveTween(curve: Curves.Linear);
        int GetExpectedBarrierTweenAlphaValue(double t)
        {
            return Color.GetAlphaFromOpacity(customBarrierTween.Transform(t));
        }

        tester.Tap(Find.Text("X"));
        tester.Pump();
        Finder animatedModalBarrier = Find.ByType<AnimatedModalBarrier>();
        Finds.OneWidget(animatedModalBarrier);

        Animation<Color?> modalBarrierAnimation = null!;
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(Transparent, modalBarrierAnimation.Value);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.25), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.50), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.75), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.PumpAndSettle();
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(Black, modalBarrierAnimation.Value);
    }

    [Fact(DisplayName = "ModalRoute white barrierColor")]
    public void WhiteBarrierColor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new Center(child: new TestButton(
            child: new Text("X"),
            onPressed: () => Navigator.Of(context).Push(new TestDialogRouteWithCustomBarrierCurve<object?>(
                child: new Text("Hello World"),
                barrierColor: White)))))));

        var defaultBarrierTween = new CurveTween(curve: Curves.Ease);
        int GetExpectedBarrierTweenAlphaValue(double t)
        {
            return Color.GetAlphaFromOpacity(defaultBarrierTween.Transform(t));
        }

        tester.Tap(Find.Text("X"));
        tester.Pump();
        Finder animatedModalBarrier = Find.ByType<AnimatedModalBarrier>();
        Finds.OneWidget(animatedModalBarrier);

        Animation<Color?> modalBarrierAnimation = null!;
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(White.WithOpacity(0.0), modalBarrierAnimation.Value);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.25), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.50), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.Pump(TimeSpan.FromMilliseconds(25));
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(GetExpectedBarrierTweenAlphaValue(0.75), modalBarrierAnimation.Value!.Alpha, 1.0);

        tester.PumpAndSettle();
        modalBarrierAnimation = tester.Widget<AnimatedModalBarrier>(animatedModalBarrier).Color;
        Assert.Equal(White, modalBarrierAnimation.Value);
    }

    [Theory(DisplayName = "ModalRoute modal route semantics order")]
    [InlineData(TargetPlatform.IOS)]
    public void ModalRouteSemanticsOrder(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // flutter_test's view is 2400x1800 physical pixels at 3x.
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        // Regression test for https://github.com/flutter/flutter/issues/46625.
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new Center(child: new TestButton(
            child: new Text("X"),
            onPressed: () => Navigator.Of(context).Push(new TestDialogRouteWithCustomBarrierCurve<object?>(
                child: new Text("Hello World"),
                barrierLabel: "test label",
                barrierCurve: Curves.Linear)))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Hello World"));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    children:
                    [
                        new TestSemantics(
                            id: 6,
                            rect: TestSemantics.FullScreen,
                            children:
                            [
                                new TestSemantics(
                                    id: 7,
                                    rect: TestSemantics.FullScreen,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children:
                                    [
                                        new TestSemantics(
                                            id: 8,
                                            label: "Hello World",
                                            rect: TestSemantics.FullScreen,
                                            textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                        new TestSemantics(
                            id: 5,
                            rect: TestSemantics.FullScreen,
                            actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                            label: "test label",
                            textDirection: TextDirection.Ltr),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics);
        semantics.Dispose();
    }

    [Fact(DisplayName = "ModalRoute focus traversal is correct when popping multiple pages simultaneously")]
    public void FocusTraversalIsCorrectWhenPoppingMultiplePagesSimultaneously()
    {
        using var tester = new FrameworkDartTester();
        // Regression test: https://github.com/flutter/flutter/issues/48903
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("dummy1")));
        Element textOnPageOne = tester.Element(Find.Text("dummy1"));
        FocusScopeNode focusNodeOnPageOne = FocusScope.Of(textOnPageOne);
        Assert.True(focusNodeOnPageOne.HasFocus);

        // Pushes one page.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("dummy2")));
        tester.PumpAndSettle();

        Element textOnPageTwo = tester.Element(Find.Text("dummy2"));
        FocusScopeNode focusNodeOnPageTwo = FocusScope.Of(textOnPageTwo);
        // The focus should be on second page.
        Assert.False(focusNodeOnPageOne.HasFocus);
        Assert.True(focusNodeOnPageTwo.HasFocus);

        // Pushes another page.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("dummy3")));
        tester.PumpAndSettle();
        Element textOnPageThree = tester.Element(Find.Text("dummy3"));
        FocusScopeNode focusNodeOnPageThree = FocusScope.Of(textOnPageThree);
        // The focus should be on third page.
        Assert.False(focusNodeOnPageOne.HasFocus);
        Assert.False(focusNodeOnPageTwo.HasFocus);
        Assert.True(focusNodeOnPageThree.HasFocus);

        // Pops two pages simultaneously.
        navigatorKey.CurrentState!.PopUntil(route => route.IsFirst);
        tester.PumpAndSettle();
        // It should refocus page one after pops.
        Assert.True(focusNodeOnPageOne.HasFocus);
    }

    [Fact(DisplayName =
        "ModalRoute focus traversal is correct when popping multiple pages simultaneously - with focused children")]
    public void FocusTraversalIsCorrectWhenPoppingMultiplePagesSimultaneouslyWithFocusedChildren()
    {
        using var tester = new FrameworkDartTester();
        // Regression test: https://github.com/flutter/flutter/issues/48903
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("dummy1")));
        Element textOnPageOne = tester.Element(Find.Text("dummy1"));
        FocusScopeNode focusNodeOnPageOne = FocusScope.Of(textOnPageOne);
        Assert.True(focusNodeOnPageOne.HasFocus);

        // Pushes one page.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new TestTextField()));
        tester.PumpAndSettle();

        Element textOnPageTwo = tester.Element(Find.ByType<TestTextField>());
        FocusScopeNode focusNodeOnPageTwo = FocusScope.Of(textOnPageTwo);
        // The focus should be on second page.
        Assert.False(focusNodeOnPageOne.HasFocus);
        Assert.True(focusNodeOnPageTwo.HasFocus);

        // Move the focus to another node.
        focusNodeOnPageTwo.NextFocus();
        tester.PumpAndSettle();
        Assert.True(focusNodeOnPageTwo.HasFocus);
        Assert.False(focusNodeOnPageTwo.HasPrimaryFocus);

        // Pushes another page.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("dummy3")));
        tester.PumpAndSettle();
        Element textOnPageThree = tester.Element(Find.Text("dummy3"));
        FocusScopeNode focusNodeOnPageThree = FocusScope.Of(textOnPageThree);
        // The focus should be on third page.
        Assert.False(focusNodeOnPageOne.HasFocus);
        Assert.False(focusNodeOnPageTwo.HasFocus);
        Assert.True(focusNodeOnPageThree.HasFocus);

        // Pops two pages simultaneously.
        navigatorKey.CurrentState!.PopUntil(route => route.IsFirst);
        tester.PumpAndSettle();
        // It should refocus page one after pops.
        Assert.True(focusNodeOnPageOne.HasFocus);
    }

    [Fact(DisplayName = "ModalRoute child with local history can be disposed")]
    public void ChildWithLocalHistoryCanBeDisposed()
    {
        using var tester = new FrameworkDartTester();
        // Regression test: https://github.com/flutter/flutter/issues/52478
        tester.PumpWidget(new TestWidgetsApp(home: new WidgetWithLocalHistory()));

        WidgetWithLocalHistoryState state = tester.State<WidgetWithLocalHistoryState>(
            Find.ByType<WidgetWithLocalHistory>());
        state.AddLocalHistory();
        // Waits for modal route to update its internal state;
        tester.Pump();
        // Pumps a new widget to dispose WidgetWithLocalHistory. This should cause
        // it to remove the local history entry from modal route during
        // finalizeTree.
        tester.PumpWidget(new TestWidgetsApp(home: new Text("dummy")));
        // Waits for modal route to update its internal state;
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ModalRoute child with no local history can be disposed")]
    public void ChildWithNoLocalHistoryCanBeDisposed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new WidgetWithNoLocalHistory()));

        WidgetWithNoLocalHistoryState state = tester.State<WidgetWithNoLocalHistoryState>(
            Find.ByType<WidgetWithNoLocalHistory>());
        state.AddLocalHistory();
        // Waits for modal route to update its internal state;
        tester.Pump();
        // Pumps a new widget to dispose WidgetWithNoLocalHistory. This should cause
        // it to remove the local history entry from modal route during
        // finalizeTree.
        tester.PumpWidget(new TestWidgetsApp(home: new Text("dummy")));
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ModalRoute requestFocus can be updated")]
    public void RequestFocusCanBeUpdated()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("home")));
        Finds.Nothing(Find.Text("page2"));

        // Navigate to page 2.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("page2")));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page2"));

        // Check that the modal route is requesting focus.
        ModalRoute? modalRoute = ModalRoute.Of(tester.Element(Find.Text("page2")));
        Assert.NotNull(modalRoute);
        Assert.True(modalRoute!.RequestFocus);

        // Navigate back to the home page.
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("page2"));

        // Navigate to page 2 again with requestFocus set to false.
        navigatorKey.CurrentState!.Push(new PageRouteBuilder(
            requestFocus: false,
            pageBuilder: (context, _, _) => new Text("page2")));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page2"));

        // Check that the modal route is not requesting focus.
        modalRoute = ModalRoute.Of(tester.Element(Find.Text("page2")));
        Assert.NotNull(modalRoute);
        Assert.False(modalRoute!.RequestFocus);
    }

    [Fact(DisplayName = "ModalRoute outgoing route receives a delegated transition from the new route")]
    public void OutgoingRouteReceivesADelegatedTransitionFromTheNewRoute()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        var pageRoute = new PageRouteBuilder(pageBuilder: (context, _, _) => new TestButton(
            onPressed: () =>
            {
                var route = new CupertinoPageRoute<object?>(builder: context => new Text("Cupertino Transition"));
                Navigator.Of(context).Push(route);
            },
            child: new Text("Cupertino Transition")));

        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigatorKey,
            home: new TestButton(
                onPressed: () => navigatorKey.CurrentState!.Push(pageRoute),
                child: new Text("Page Route Transition"))));

        Assert.Null(pageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Page Route Transition"));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Cupertino Transition"));
        Finds.Nothing(Find.Text("Page Route Transition"));

        Assert.Null(pageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Cupertino Transition"));

        tester.PumpAndSettle();

        Assert.NotNull(pageRoute.ReceivedTransition);
        Assert.Equal(CupertinoPageTransition.DelegatedTransition, pageRoute.ReceivedTransition);
    }

    [Fact(DisplayName =
        "ModalRoute outgoing route does not receive a delegated transition from a route with the same transition")]
    public void OutgoingRouteDoesNotReceiveADelegatedTransitionFromARouteWithTheSameTransition()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        var firstPageRoute = new PageRouteBuilder(pageBuilder: (context, _, _) => new TestButton(
            onPressed: () =>
            {
                var route = new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("Page 3"));
                Navigator.Of(context).Push(route);
            },
            child: new Text("Second Page Transition")));

        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigatorKey,
            home: new TestButton(
                onPressed: () => navigatorKey.CurrentState!.Push(firstPageRoute),
                child: new Text("Page Route Transition"))));

        Assert.Null(firstPageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Page Route Transition"));

        tester.PumpAndSettle();

        Assert.Null(firstPageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Second Page Transition"));

        tester.PumpAndSettle();

        Assert.Null(firstPageRoute.ReceivedTransition);
    }

    [Fact(DisplayName =
        "ModalRoute outgoing route does not receive a delegated transition from a route with the same "
        + "un-snapshotted transition")]
    public void OutgoingRouteDoesNotReceiveADelegatedTransitionFromARouteWithTheSameUnSnapshotte()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        var firstPageRoute = new PageRouteBuilder(
            allowSnapshotting: false,
            pageBuilder: (context, _, _) => new TestButton(
                onPressed: () =>
                {
                    var route = new PageRouteBuilder(
                        allowSnapshotting: false,
                        pageBuilder: (context, _, _) => new Text("Page 3"));
                    Navigator.Of(context).Push(route);
                },
                child: new Text("Second Page Transition")));

        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigatorKey,
            home: new TestButton(
                onPressed: () => navigatorKey.CurrentState!.Push(firstPageRoute),
                child: new Text("Page Route Transition"))));

        Assert.Null(firstPageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Page Route Transition"));

        tester.PumpAndSettle();

        Assert.Null(firstPageRoute.ReceivedTransition);

        tester.Tap(Find.Text("Second Page Transition"));

        tester.PumpAndSettle();

        Assert.Null(firstPageRoute.ReceivedTransition);

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        Assert.Null(firstPageRoute.ReceivedTransition);
    }

    [Fact(DisplayName = "ModalRoute a received transition animates the same as a non-received transition")]
    public void AReceivedTransitionAnimatesTheSameAsANonReceivedTransition()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        var firstPlaceholderKey = new ValueKey<string>("First Placeholder");
        var secondPlaceholderKey = new ValueKey<string>("Second Placeholder");

        var cupertinoPageRoute = new CupertinoPageRoute<object?>(builder: context => new Column(
            children:
            [
                new Placeholder(key: secondPlaceholderKey),
                new TestButton(
                    onPressed: () =>
                    {
                        var route = new CupertinoPageRoute<object?>(builder: context => new Column(
                            children: [new TestButton(onPressed: () => { }, child: new Text("Page 3"))]));
                        Navigator.Of(context).Push(route);
                    },
                    child: new Text("Second Cupertino Transition")),
            ]));

        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigatorKey,
            home: new Column(
                children:
                [
                    new Placeholder(key: firstPlaceholderKey),
                    new TestButton(
                        onPressed: () => navigatorKey.CurrentState!.Push(cupertinoPageRoute),
                        child: new Text("First Cupertino Transition")),
                ])));

        // Start first page transition. This one will be playing the delegated transition
        // received from Cupertino page route.
        tester.Tap(Find.Text("First Cupertino Transition"));

        tester.Pump();

        // Save the position of element on the screen at certain intervals
        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalOne = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalTwo = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalThree = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalFour = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalFive = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalSix = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalSeven = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalEight = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalNine = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(40));
        double xLocationIntervalTen = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(50));
        double xLocationIntervalEleven = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        tester.Pump(TimeSpan.FromMilliseconds(50));
        double xLocationIntervalTwelve = tester.GetTopLeft(Find.ByKey(firstPlaceholderKey)).Dx;

        // Give time to the animation to finish
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(1));

        // Start the second page transition. This time it's the default secondary
        // transition of a Cupertino page, with no delegation.
        tester.Tap(Find.Text("Second Cupertino Transition"));

        tester.Pump();

        // Compare against the values from before.
        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalOne, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalTwo, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalThree, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalFour, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalFive, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalSix, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalSeven, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalEight, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalNine, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.Equal(xLocationIntervalTen, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(xLocationIntervalEleven, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(xLocationIntervalTwelve, tester.GetTopLeft(Find.ByKey(secondPlaceholderKey)).Dx, 0.1);
    }

    [Fact(DisplayName = "ModalRoute ModalRoute.isFirstOf only rebuilds when first route state changes")]
    public void ModalRouteIsFirstOfOnlyRebuildsWhenFirstRouteStateChanges()
    {
        using var tester = new FrameworkDartTester();
        int buildCount = 0;
        var navigator = new LabeledGlobalKey<NavigatorState>(null);

        Widget BuildCounter(BuildContext context)
        {
            buildCount++;
            bool isFirst = ModalRoute.IsFirstOf(context) ?? false;
            return new Text($"isFirst: {(isFirst ? "true" : "false")}");
        }

        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Builder(builder: BuildCounter)));

        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("isFirst: true"));

        // Push a new route - first route should remain first
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("New Route")));
        tester.PumpAndSettle();

        // Should not rebuild because isFirst hasn't changed
        Assert.Equal(1, buildCount);
    }

    [Fact(DisplayName = "ModalRoute ModalRoute.isActiveOf only rebuilds when route active state changes")]
    public void ModalRouteIsActiveOfOnlyRebuildsWhenRouteActiveStateChanges()
    {
        using var tester = new FrameworkDartTester();
        int buildCount = 0;
        var navigator = new LabeledGlobalKey<NavigatorState>(null);

        Widget BuildCounter(BuildContext context)
        {
            buildCount++;
            bool isActive = ModalRoute.IsActiveOf(context) ?? false;
            return new Text($"isActive: {(isActive ? "true" : "false")}");
        }

        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Builder(builder: BuildCounter)));

        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("isActive: true"));

        // Push a new route - first route should remain active
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("New Route")));
        tester.PumpAndSettle();

        // Should not rebuild because isActive hasn't changed
        Assert.Equal(1, buildCount);
    }

    [Fact(DisplayName = "ModalRoute ModalRoute.opaqueOf only rebuilds when route opaque state changes")]
    public void ModalRouteOpaqueOfOnlyRebuildsWhenRouteOpaqueStateChanges()
    {
        using var tester = new FrameworkDartTester();
        int buildCount = 0;
        var navigator = new LabeledGlobalKey<NavigatorState>(null);

        Widget BuildCounter(BuildContext context)
        {
            buildCount++;
            bool isOpaque = ModalRoute.OpaqueOf(context) ?? false;
            return new Text($"isOpaque: {(isOpaque ? "true" : "false")}");
        }

        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Builder(builder: BuildCounter)));

        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("isOpaque: true"));

        // Push a new route - first route should remain opaque
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("New Route")));
        tester.PumpAndSettle();

        // Should not rebuild because isOpaque hasn't changed
        Assert.Equal(1, buildCount);
    }

    [Fact(DisplayName = "ModalRoute ModalRoute.popDispositionOf rebuilds when PopEntry affects pop disposition")]
    public void ModalRoutePopDispositionOfRebuildsWhenPopEntryAffectsPopDisposition()
    {
        using var tester = new FrameworkDartTester();
        int buildCount = 0;
        var navigator = new LabeledGlobalKey<NavigatorState>(null);

        Widget BuildCounter(BuildContext context)
        {
            buildCount++;
            RoutePopDisposition? popDisposition = ModalRoute.PopDispositionOf(context);
            string? disposition = popDisposition == RoutePopDisposition.DoNotPop
                ? "doNotPop"
                : popDisposition?.ToString().ToLowerInvariant();
            return new Text($"popDisposition: {disposition}");
        }

        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigator, home: new Builder(builder: BuildCounter)));

        Assert.Equal(1, buildCount);
        Finds.OneWidget(Find.Text("popDisposition: bubble"));

        // Change PopScope's canPop to false
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigator,
            home: new PopScope<object?>(canPop: false, child: new Builder(builder: BuildCounter))));
        tester.PumpAndSettle();

        // Should rebuild because popDisposition changed to doNotPop
        Assert.Equal(2, buildCount);
        Finds.OneWidget(Find.Text("popDisposition: doNotPop"));

        // Push a new route - should change from bubble to pop
        navigator.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("New Route")));
        tester.PumpAndSettle();

        // Shouldn't rebuild because popDisposition hasn't changed
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "can be dismissed with escape keyboard shortcut")]
    public void CanBeDismissedWithEscapeKeyboardShortcut()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("dummy1")));
        Element textOnPageOne = tester.Element(Find.Text("dummy1"));

        // Show a simple dialog
        GeneralDialogs.ShowGeneralDialog<object?>(
            context: textOnPageOne,
            barrierDismissible: true,
            barrierLabel: "Dismiss",
            pageBuilder: (context, _, _) => new Text("dialog1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog1"));

        // Try to dismiss the dialog with the shortcut key
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("dialog1"));
    }

    [Fact(DisplayName = "can not be dismissed with escape keyboard shortcut if barrier not dismissible")]
    public void CanNotBeDismissedWithEscapeKeyboardShortcutIfBarrierNotDismissible()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("dummy1")));
        Element textOnPageOne = tester.Element(Find.Text("dummy1"));

        // Show a simple dialog
        GeneralDialogs.ShowGeneralDialog<object?>(
            context: textOnPageOne,
            barrierLabel: "Dismiss",
            pageBuilder: (context, _, _) => new Text("dialog1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog1"));

        // Try to dismiss the dialog with the shortcut key
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog1"));
    }

    [Fact(DisplayName = "ModalRoute.of works for void routes")]
    public void ModalRouteOfWorksForVoidRoutes()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(navigatorKey: navigatorKey, home: new Text("home")));
        Finds.Nothing(Find.Text("page2"));

        navigatorKey.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, _, _) => new Text("page2")));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page2"));

        ModalRoute? parentRoute = ModalRoute.Of(tester.Element(Find.Text("page2")));
        Assert.NotNull(parentRoute);
        Assert.IsAssignableFrom<PageRouteBuilder>(parentRoute);
    }

    [Fact(DisplayName = "RawDialogRoute is state restorable")]
    public void RawDialogRouteIsStateRestorable()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(restorationScopeId: "app", home: new RestorableDialogTestWidget()));

        Finds.Nothing(Find.ByType<TestDialog>());

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<TestDialog>());
        TestRestorationData restorationData = tester.GetRestorationData();

        tester.RestartAndRestore();

        Finds.OneWidget(Find.ByType<TestDialog>());

        // Tap on the barrier.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<TestDialog>());

        tester.RestoreFrom(restorationData);
        Finds.OneWidget(Find.ByType<TestDialog>());
    }

    [Fact(DisplayName = "NavigationNotifications with no WillPopScope")]
    public void WithNoWillPopScope()
    {
        using var tester = new FrameworkDartTester();
        List<NavigationNotification> notifications = [];
        tester.PumpWidget(new NotificationListener<NavigationNotification>(
            onNotification: notification =>
            {
                notifications.Add(notification);
                return true;
            },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(
                    initialRoute: "/",
                    onGenerateRoute: settings => new PageRouteBuilder(
                        pageBuilder: (context, _, _) => SizedBox.Shrink(),
                        settings: settings)))));

        // Only one notification, from the initial route, where a pop can't be
        // handled because there's no other route to pop.
        Assert.Equal(1, notifications.Count);
        Assert.False(notifications[0].CanHandlePop);
    }

    [Fact(DisplayName = "NavigationNotifications with WillPopScope")]
    public void WithWillPopScope()
    {
        using var tester = new FrameworkDartTester();
        List<NavigationNotification> notifications = [];
        tester.PumpWidget(new NotificationListener<NavigationNotification>(
            onNotification: notification =>
            {
                notifications.Add(notification);
                return true;
            },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(
                    initialRoute: "/",
                    onGenerateRoute: settings => new PageRouteBuilder(
                        pageBuilder: (context, _, _) => new WillPopScope(
                            onWillPop: () => Task.FromResult<bool>(false),
                            child: SizedBox.Shrink()),
                        settings: settings)))));

        // Two notifications. The first is from the initial route, where a pop
        // can't be handled because it's the only route. The second is from
        // registering the WillPopScope, where it will always want to receive
        // pops.
        Assert.Equal(2, notifications.Count);
        Assert.False(notifications[0].CanHandlePop);
        Assert.True(notifications[^1].CanHandlePop);
    }

    [Fact(DisplayName = "ModalRoute's default directionalTraversalEdgeBehavior is the same as Navigator's")]
    public void ModalRoutesDefaultDirectionalTraversalEdgeBehaviorIsTheSameAsNavigators()
    {
        using var tester = new FrameworkDartTester();
        void PumpWith(TraversalEdgeBehavior behavior)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(
                    key: new UniqueKey(),
                    routeDirectionalTraversalEdgeBehavior: behavior,
                    onGenerateRoute: settings => new PageRouteBuilder(
                        pageBuilder: (context, _, _) => new Center(child: new Text("page")),
                        settings: settings))));
        }

        foreach (TraversalEdgeBehavior element in Enum.GetValues<TraversalEdgeBehavior>())
        {
            PumpWith(element);
            tester.PumpAndSettle();
            FocusScopeNode focusScope = FocusScope.Of(tester.Element(Find.Text("page")));
            Assert.Equal(element, focusScope.DirectionalTraversalEdgeBehavior);
        }
    }

    [Fact(DisplayName = "requestFocus works correctly in showGeneralDialog.")]
    public void RequestFocusWorksCorrectlyInShowGeneralDialog()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: navigatorKey,
            home: new TestTextField(focusNode: focusNode)));
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);

        GeneralDialogs.ShowGeneralDialog<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: true,
            pageBuilder: (context, animation, secondaryAnimation) => new Text("dialog"));
        tester.PumpAndSettle();
        Assert.True(FocusScope.Of(tester.Element(Find.Text("dialog"))).HasFocus);
        Assert.False(focusNode.HasFocus);

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        GeneralDialogs.ShowGeneralDialog<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: false,
            pageBuilder: (context, animation, secondaryAnimation) => new Text("dialog"));
        tester.PumpAndSettle();
        Assert.False(FocusScope.Of(tester.Element(Find.Text("dialog"))).HasFocus);
        Assert.True(focusNode.HasFocus);
    }

    private delegate Simulation SimulationBuilder(double current, bool forward);

    private delegate Widget LocalTransitionBuilder(BuildContext context, Animation<double> animation, Widget child);

    // Dart mixins: LocalHistoryRoute
    private sealed class TestRoute : Route
    {
        public string Name { get; }

        private readonly List<OverlayEntry> _entries = [];

        public TestRoute(string name)
        {
            Name = name;
        }

        public override IReadOnlyList<OverlayEntry> OverlayEntries => _entries;

        public void Log(string s)
        {
            Results.Add($"{Name}: {s}");
        }

        protected override void Install()
        {
            Log("install");
            var entry = new OverlayEntry(builder: context => new Container(), opaque: true);
            _entries.Add(entry);
            Routes.Add(this);
            base.Install();
        }

        public override TickerFuture DidPush()
        {
            Log("didPush");
            return base.DidPush();
        }

        public override void DidAdd()
        {
            Log("didAdd");
            base.DidAdd();
        }

        public override void DidReplace(Route? oldRoute)
        {
            Assert.IsAssignableFrom<TestRoute>(oldRoute);
            var castRoute = (TestRoute)oldRoute!;
            Log($"didReplace {castRoute.Name}");
            base.DidReplace(castRoute);
        }

        public override bool DidPop(object? result)
        {
            Log($"didPop {(string?)result ?? "null"}");
            bool returnValue = default;
            if (returnValue = base.DidPop(((string?)result!)))
            {
                Navigator!.FinalizeRoute(this);
            }
            return returnValue;
        }

        public override void DidPopNext(Route nextRoute)
        {
            Assert.IsAssignableFrom<TestRoute>(nextRoute);
            var castRoute = (TestRoute)nextRoute;
            Log($"didPopNext {castRoute.Name}");
            base.DidPopNext(castRoute);
        }

        public override void DidChangeNext(Route? nextRoute)
        {
            Assert.True(nextRoute is null or TestRoute);
            var castRoute = (TestRoute?)nextRoute;
            Log($"didChangeNext {castRoute?.Name ?? "null"}");
            base.DidChangeNext(castRoute);
        }

        public override void Dispose()
        {
            Log("dispose");
            foreach (OverlayEntry e in _entries)
            {
                e.Dispose();
            }
            _entries.Clear();
            Routes.Remove(this);
            base.Dispose();
        }
    }

    private static void RunNavigatorTest(
        FrameworkDartTester tester,
        NavigatorState host,
        Action test,
        IReadOnlyList<string> expectations,
        IReadOnlyList<string>? expectationsAfterAnotherPump = null)
    {
        expectationsAfterAnotherPump ??= [];
        Assert.NotNull(host);
        test();
        Assert.Equal(expectations, Results);
        Results.Clear();
        tester.Pump();
        Assert.Equal(expectationsAfterAnotherPump, Results);
        Results.Clear();
    }

    private static double GetOpacity(GlobalKey<State> key, FrameworkDartTester tester)
    {
        Finder finder = Find.Ancestor(of: Find.ByKey(key), matching: Find.ByType<FadeTransition>());
        return tester.WidgetList<Widget>(finder).Aggregate<Widget, double>(
            1.0,
            (a, widget) =>
            {
                var transition = (FadeTransition)widget;
                return a * transition.Opacity.Value;
            });
    }

    private sealed class MockPageRoute : PageRoute
    {
        public override Widget BuildPage(BuildContext context) => throw new NotImplementedException();
    }

    private sealed class MockRoute : Route
    {
    }

    private sealed class MockRouteAware : RouteAware
    {
        public int DidPushCount { get; set; } = 0;

        public int DidPushNextCount { get; set; } = 0;

        public int DidPopCount { get; set; } = 0;

        public int DidPopNextCount { get; set; } = 0;

        public void DidPush()
        {
            DidPushCount += 1;
        }

        public void DidPushNext()
        {
            DidPushNextCount += 1;
        }

        public void DidPop()
        {
            DidPopCount += 1;
        }

        public void DidPopNext()
        {
            DidPopNextCount += 1;
        }
    }

    private sealed class TestPageRouteBuilder : PageRouteBuilder
    {
        public TestPageRouteBuilder(RoutePageBuilder pageBuilder) : base(pageBuilder: pageBuilder)
        {
        }

        protected override Animation<double> CreateAnimation()
        {
            return new CurvedAnimation(parent: base.CreateAnimation(), curve: Curves.EaseOutExpo);
        }
    }

    private sealed class DialogObserver : NavigatorObserver
    {
        public List<ModalRoute> DialogRoutes { get; } = [];

        public int DialogCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route is RawDialogRoute<object?> dialogRoute)
            {
                DialogRoutes.Add(dialogRoute);
                DialogCount++;
            }
            base.DidPush(route, previousRoute);
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            if (route is RawDialogRoute<object?>)
            {
                DialogRoutes.TakeAt(^1);
                DialogCount--;
            }
            base.DidPop(route, previousRoute);
        }
    }

    private sealed class TestDialogRouteWithCustomBarrierCurve<T> : PopupRoute
    {
        private readonly Widget _child;

        public override string? BarrierLabel { get; }

        public override Color? BarrierColor { get; }

        private readonly Curve? _barrierCurve;

        public TestDialogRouteWithCustomBarrierCurve(
            Widget child,
            string? barrierLabel = null,
            Color? barrierColor = null,
            Curve? barrierCurve = null)
        {
            barrierColor ??= Black;
            BarrierLabel = barrierLabel;
            BarrierColor = barrierColor;
            _barrierCurve = barrierCurve;
            _child = child;
        }

        public override bool BarrierDismissible => true;

        public override Curve BarrierCurve => _barrierCurve ?? base.BarrierCurve;

        public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(100);

        public override Widget BuildPage(BuildContext context)
        {
            return new Semantics(scopesRoute: true, explicitChildNodes: true, child: _child);
        }
    }

    private sealed class WidgetWithLocalHistory : StatefulWidget
    {
        public WidgetWithLocalHistory(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new WidgetWithLocalHistoryState();
    }

    private sealed class WidgetWithLocalHistoryState : State<WidgetWithLocalHistory>
    {
        private LocalHistoryEntry _localHistory = null!;

        public void AddLocalHistory()
        {
            ModalRoute route = ModalRoute.Of(Context)!;
            _localHistory = new LocalHistoryEntry();
            route.AddLocalHistoryEntry(_localHistory);
        }

        public override void Dispose()
        {
            base.Dispose();
            _localHistory.Remove();
        }

        public override Widget Build(BuildContext context)
        {
            return new Text("dummy");
        }
    }

    private sealed class WidgetWithNoLocalHistory : StatefulWidget
    {
        public WidgetWithNoLocalHistory(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new WidgetWithNoLocalHistoryState();
    }

    private sealed class WidgetWithNoLocalHistoryState : State<WidgetWithNoLocalHistory>
    {
        private LocalHistoryEntry _localHistory = null!;

        public void AddLocalHistory()
        {
            _localHistory = new LocalHistoryEntry();
        }

        public override void Dispose()
        {
            base.Dispose();
            _localHistory.Remove();
        }

        public override Widget Build(BuildContext context)
        {
            return new Text("dummy");
        }
    }

    private sealed class TestDialog : StatelessWidget
    {
        public Widget Title { get; }

        public TestDialog(Widget title)
        {
            Title = title;
        }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: Title);
        }
    }

    private sealed class RestorableDialogTestWidget : StatelessWidget
    {
        public RestorableDialogTestWidget()
        {
        }

        private static Route DialogBuilder(BuildContext context, object? arguments)
        {
            return new RawDialogRoute<object?>(pageBuilder: (context, animation,
                secondaryAnimation) => new TestDialog(title: new Text(
                "Alert!")));
        }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: new TestButton(
                onPressed: () => Navigator.Of(context).RestorablePush(DialogBuilder),
                child: new Text("X")));
        }
    }

    private sealed class SimulationRoute : PageRouteBuilder
    {
        public SimulationBuilder SimulationBuilder { get; }

        public LocalTransitionBuilder TransitionBuilder { get; }

        public SimulationRoute(
            SimulationBuilder simulationBuilder,
            LocalTransitionBuilder transitionBuilder,
            RoutePageBuilder pageBuilder,
            TimeSpan? transitionDuration = null,
            TimeSpan? reverseTransitionDuration = null) : base(pageBuilder: pageBuilder,
                transitionDuration: transitionDuration, reverseTransitionDuration: reverseTransitionDuration)
        {
            TimeSpan effectiveTransitionDuration = transitionDuration ?? TimeSpan.FromMilliseconds(300);
            TimeSpan effectiveReverseTransitionDuration = reverseTransitionDuration ?? TimeSpan.FromMilliseconds(300);
            SimulationBuilder = simulationBuilder;
            TransitionBuilder = transitionBuilder;
        }

        protected internal override Simulation? CreateSimulation(bool forward)
        {
            return SimulationBuilder(current: Controller!.Value, forward: forward);
        }

        public override Widget BuildTransitions(
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation,
            Widget child)
        {
            return TransitionBuilder(context, animation, child);
        }
    }

    private sealed class ConstantVelocitySimulation : Simulation
    {
        public bool Forward { get; }

        public double Speed { get; }

        private readonly double _start;

        public ConstantVelocitySimulation(bool forward, double speed)
        {
            Forward = forward;
            Speed = speed;
            _start = forward ? 0.0 : 1.0;
        }

        public override double X(double time)
        {
            return _start + time * DX(time);
        }

        public override double DX(double time) => Forward ? Speed : -Speed;

        public override bool IsDone(double time)
        {
            double nowX = X(time);
            return nowX > 1.0 || nowX < 0.0;
        }
    }
}
