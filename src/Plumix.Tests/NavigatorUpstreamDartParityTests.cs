using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/navigator_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigatorUpstreamDartParityTests
{
    private delegate void ExceptionCallback(object? exception);

    [Fact(DisplayName = "Can navigator navigate to and from a stateful widget")]
    public void CanNavigatorNavigateToAndFromAStatefulWidget()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/second"] = (BuildContext context) => new SecondWidget(),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));
        Finds.OneWidget(Find.Text("X"));
        Finds.Nothing(Find.Text("Y", skipOffstage: false));

        tester.Tap(Find.Text("X"));
        tester.Pump();
        Finds.OneWidget(Find.Text("X"));
        WidgetsTestUtils.AssertIsOffstage(Find.Text("Y", skipOffstage: false));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("X"));
        Finds.OneWidget(Find.Text("X", skipOffstage: false));
        Finds.OneWidget(Find.Text("Y"));

        tester.Tap(Find.Text("Y"));
        Finds.Nothing(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump();
        tester.Pump();
        Finds.OneWidget(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text("X"));
        Finds.OneWidget(Find.Text("Y"));

        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("X"));
        Finds.Nothing(Find.Text("Y", skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "Navigator.of fails gracefully when not found in context")]
    public void NavigatorOfFailsGracefullyWhenNotFoundInContext()
    {
        using var tester = new FrameworkDartTester();
        var targetKey = new ValueKey<string>("foo");
        object? exception = null!;
        Widget widget = new ThirdWidget(targetKey: targetKey, onException: e => exception = e);
        tester.PumpWidget(widget);
        tester.Tap(Find.ByKey(targetKey));
        Assert.IsAssignableFrom<FlutterError>(exception);
        Assert.StartsWith("Navigator operation requested with a context", $"{exception}");
    }

    [Fact(DisplayName = "Navigator can push Route created through page class as Pageless route")]
    public void NavigatorCanPushRouteCreatedThroughPageClassAsPagelessRoute()
    {
        using var tester = new FrameworkDartTester();
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: nav, home: new Scaffold(body: new Text("home"))));
        var page = new MaterialPage<object?>(child: new Text("page"));
        nav.CurrentState!.Push(page.CreateRoute(nav.CurrentContext!));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page"));

        nav.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("home"));
    }

    [Fact(DisplayName = "Navigator can set clip behavior")]
    public void NavigatorCanSetClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        var page = new MaterialPage<object?>(child: new Text("page"));
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(pages: [page], onPopPage: (_, _) => false))));
        // Default to hard edge.
        Assert.Equal(Clip.HardEdge, tester.Widget<Overlay>(Find.ByType<Overlay>()).ClipBehavior);

        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(pages: [page], clipBehavior: Clip.None, onPopPage: (_, _) => false))));
        Assert.Equal(Clip.None, tester.Widget<Overlay>(Find.ByType<Overlay>()).ClipBehavior);
    }

    [Fact(DisplayName = "Navigator can set clip behavior")]
    public void NavigatorCanSetClipBehavior2()
    {
        using var tester = new FrameworkDartTester();
        var page = new MaterialPage<object?>(child: new Text("page"));
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(pages: [page], onPopPage: (_, _) => false))));
        // Default to hard edge.
        Assert.Equal(Clip.HardEdge, tester.Widget<Overlay>(Find.ByType<Overlay>()).ClipBehavior);

        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(pages: [page], clipBehavior: Clip.None, onPopPage: (_, _) => false))));
        Assert.Equal(Clip.None, tester.Widget<Overlay>(Find.ByType<Overlay>()).ClipBehavior);
    }

    [Fact(DisplayName = "Can remove page before they are added")]
    public void CanRemovePageBeforeTheyAreAdded()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        void BuildPages(IReadOnlyList<Page> pages)
        {
            tester.PumpWidget(new MediaQuery(
                data: MediaQueryData.FromView(tester.View),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Navigator(key: key, pages: pages, onDidRemovePage: _ => { }))));
        }

        var page = new MaterialPage<object?>(key: new ValueKey<string>("page"), child: new Text("page"));
        var page1 = new MaterialPage<object?>(key: new ValueKey<string>("page1"), child: new Text("page1"));
        var page2 = new MaterialPage<object?>(key: new ValueKey<string>("page2"), child: new Text("page2"));
        var page3 = new MaterialPage<object?>(key: new ValueKey<string>("page3"), child: new Text("page3"));
        var page4 = new MaterialPage<object?>(key: new ValueKey<string>("page4"), child: new Text("page4"));
        var page5 = new MaterialPage<object?>(key: new ValueKey<string>("page5"), child: new Text("page5"));
        var page6 = new MaterialPage<object?>(key: new ValueKey<string>("page6"), child: new Text("page6"));
        BuildPages([page]);

        Finds.OneWidget(Find.Text("page"));

        BuildPages([page, page1, page2, page3]);

        // In mid transition;
        tester.Pump(TimeSpan.FromMicroseconds(150));
        // Cause page1 and page2 to be removed before they are added.
        BuildPages([page, page4, page5, page6]);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page6"));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Can remove page before they are added - case 2")]
    public void CanRemovePageBeforeTheyAreAddedCase2()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        void BuildPages(IReadOnlyList<Page> pages)
        {
            tester.PumpWidget(new MediaQuery(
                data: MediaQueryData.FromView(tester.View),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Navigator(key: key, pages: pages, onDidRemovePage: _ => { }))));
        }

        var page = new MaterialPage<object?>(key: new ValueKey<string>("page"), child: new Text("page"));
        var page1 = new MaterialPage<object?>(key: new ValueKey<string>("page1"), child: new Text("page1"));
        var page2 = new MaterialPage<object?>(key: new ValueKey<string>("page2"), child: new Text("page2"));
        var page3 = new MaterialPage<object?>(key: new ValueKey<string>("page3"), child: new Text("page3"));
        BuildPages([page]);

        Finds.OneWidget(Find.Text("page"));

        BuildPages([page, page1, page2, page3]);

        // In mid transition;
        tester.Pump(TimeSpan.FromMicroseconds(150));
        // Cause page1 and page2 to be removed before they are added.
        BuildPages([page]);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page"));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Zero transition page-based route correctly notifies observers when it is popped")]
    public void ZeroTransitionPageBasedRouteCorrectlyNotifiesObserversWhenItIsPopped()
    {
        using var tester = new FrameworkDartTester();
        List<Page> pages =
        [
            new ZeroTransitionPage(name: "Page 1", child: new Text("Page 1")),
            new ZeroTransitionPage(name: "Page 2", child: new Text("Page 2")),
        ];
        List<NavigatorObservation> observations = [];

        var observer = new TestObserver();
        observer.OnPopped = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "pop"));
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: navigator,
            pages: pages,
            observers: [observer],
            onPopPage: (route, result) =>
            {
                pages.TakeAt(^1);
                return route.DidPop(result);
            })));

        navigator.CurrentState!.Pop();
        tester.Pump();

        Assert.Equal(1, observations.Count);
        Assert.Equal("Page 2", observations[0].Current);
        Assert.Equal("Page 1", observations[0].Previous);
    }

    [Fact(DisplayName = "Can push, pop, and replace in sequence")]
    public void CanPushPopAndReplaceInSequence()
    {
        using var tester = new FrameworkDartTester();
        var initial = new MaterialPage<object?>(key: new ValueKey<string>("initial"), child: new Text("initial"));
        var push = new MaterialPage<object?>(key: new ValueKey<string>("push"), child: new Text("push"));
        var replace = new MaterialPage<object?>(key: new ValueKey<string>("replace"), child: new Text("replace"));
        List<Page> pages = [initial];
        bool BuildPopPageCallback(Route route, object? result)
        {
            pages.TakeAt(^1);
            return route.DidPop(result);
        }

        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: navigator,
            pages: pages,
            onPopPage: BuildPopPageCallback)));
        Finds.OneWidget(Find.Text("initial"));

        // Push a new page
        pages = [initial, push];
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: navigator,
            pages: pages,
            onPopPage: BuildPopPageCallback)));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Finds.OneWidget(Find.Text("push"));

        // Pop before push finishes.
        navigator.CurrentState!.Pop();

        // Replace the entire pages
        // Push a new page
        pages = [replace];
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: navigator,
            pages: pages,
            onPopPage: BuildPopPageCallback)));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("replace"));
    }

    [Fact(DisplayName = "Navigator.of rootNavigator finds root Navigator")]
    public void NavigatorOfRootNavigatorFindsRootNavigator()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new Column(
            children:
            [
                new SizedBox(height: 300.0, child: new Text("Root page")),
                new SizedBox(
                    height: 300.0,
                    child: new Navigator(onGenerateRoute: settings =>
                    {
                        if (settings.Name == "/")
                        {
                            return new MaterialPageRoute<object?>(builder: context => new ElevatedButton(
                                child: new Text("Next"),
                                onPressed: () => Navigator.Of(context)
                                    .Push(new MaterialPageRoute<object?>(builder: context => new ElevatedButton(
                                    child: new Text("Inner page"),
                                    onPressed: () => Navigator.Of(context, rootNavigator: true)
                                        .Push(new MaterialPageRoute<object?>(builder: context => new Text(
                                        "Dialog"))))))));
                        }
                        return null;
                    })),
            ]))));

        tester.Tap(Find.Text("Next"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Both elements are on screen.
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Root page")).Dy);
        Assert.True(tester.GetTopLeft(Find.Text("Inner page")).Dy > 300.0);

        tester.Tap(Find.Text("Inner page"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Dialog is pushed to the whole page and is at the top of the screen, not
        // inside the inner page.
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Dialog")).Dy);
    }

    [Fact(DisplayName = "pushnamed can handle Object as type")]
    public void PushnamedCanHandleObjectAsType()
    {
        using var tester = new FrameworkDartTester();
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Text("/"),
            ["/second"] = (BuildContext context) => new Text("/second"),
        };
        tester.PumpWidget(new MaterialApp(navigatorKey: nav, routes: routes));
        Finds.OneWidget(Find.Text("/"));
        nav.CurrentState!.PushNamed("/second");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("/second"));
    }

    [Fact(DisplayName = "popAndPushNamed")]
    public void PopAndPushNamed()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PopAndPushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B", onTap: () => Navigator.Pop(context)),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A", skipOffstage: false));
        Finds.Nothing(Find.Text("B", skipOffstage: false));

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
    }

    [Fact(DisplayName = "popAndPushNamed with explicit void type parameter")]
    public void PopAndPushNamedWithExplicitVoidTypeParameter()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PopAndPushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B", onTap: () => Navigator.Pop(context)),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A", skipOffstage: false));
        Finds.Nothing(Find.Text("B", skipOffstage: false));

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
    }

    [Fact(DisplayName = "Push and pop should trigger the observers")]
    public void PushAndPopShouldTriggerTheObservers()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context)),
        };
        bool isPushed = false;
        bool isPopped = false;
        var observer = new TestObserver();
        observer.OnPushed = (route, previousRoute) =>
        {
            // Pushes the initial route.
            Assert.True(route is PageRoute && route.Settings.Name == "/");
            Assert.Null(previousRoute);
            isPushed = true;
        };
        observer.OnPopped = (route, previousRoute) => isPopped = true;

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer]));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Assert.True(isPushed);
        Assert.False(isPopped);

        isPushed = false;
        isPopped = false;
        observer.OnPushed = (route, previousRoute) =>
        {
            Assert.True(route is PageRoute && route.Settings.Name == "/A");
            Assert.True(previousRoute is PageRoute && previousRoute.Settings.Name == "/");
            isPushed = true;
        };

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Assert.True(isPushed);
        Assert.False(isPopped);

        isPushed = false;
        isPopped = false;
        observer.OnPopped = (route, previousRoute) =>
        {
            Assert.True(route is PageRoute && route.Settings.Name == "/A");
            Assert.True(previousRoute is PageRoute && previousRoute.Settings.Name == "/");
            isPopped = true;
        };

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Assert.False(isPushed);
        Assert.True(isPopped);
    }

    [Fact(DisplayName = "Add and remove an observer should work")]
    public void AddAndRemoveAnObserverShouldWork()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context)),
        };
        bool isPushed = false;
        bool isPopped = false;
        var observer1 = new TestObserver();
        var observer2 = new TestObserver();
        observer2.OnPushed = (route, previousRoute) => isPushed = true;
        observer2.OnPopped = (route, previousRoute) => isPopped = true;

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer1]));
        Assert.False(isPushed);
        Assert.False(isPopped);

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer1, observer2]));
        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(isPushed);
        Assert.False(isPopped);

        isPushed = false;
        isPopped = false;

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer1]));
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(isPushed);
        Assert.False(isPopped);
    }

    [Fact(DisplayName = "initial route trigger observer in the right order")]
    public void InitialRouteTriggerObserverInTheRightOrder()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Text("/"),
            ["/A"] = (BuildContext context) => new Text("A"),
            ["/A/B"] = (BuildContext context) => new Text("B"),
        };
        List<NavigatorObservation> observations = [];
        var observer = new TestObserver();
        observer.OnPushed = (route, previousRoute) =>
        {
            // Pushes the initial route.
            observations.Add(new NavigatorObservation(
                current: route?.Settings.Name,
                previous: previousRoute?.Settings.Name,
                operation: "push"));
        };

        tester.PumpWidget(new MaterialApp(routes: routes, initialRoute: "/A/B", navigatorObservers: [observer]));

        Assert.Equal(3, observations.Count);
        Assert.Equal("push", observations[0].Operation);
        Assert.Equal("/", observations[0].Current);
        Assert.Null(observations[0].Previous);

        Assert.Equal("push", observations[1].Operation);
        Assert.Equal("/A", observations[1].Current);
        Assert.Equal("/", observations[1].Previous);

        Assert.Equal("push", observations[2].Operation);
        Assert.Equal("/A/B", observations[2].Current);
        Assert.Equal("/A", observations[2].Previous);
    }

    [DebugOnlyFact(DisplayName = "X  dispatches memory events")]
    public void XDispatchesMemoryEvents()
    {
        using var tester = new FrameworkDartTester();
        void CreateAndDisposeRoute()
        {
            var nav = new LabeledGlobalKey<NavigatorState>(null);
            tester.PumpWidget(new MaterialApp(navigatorKey: nav, home: new Scaffold(body: new Text("home"))));

            nav.CurrentState!.Push(new MaterialPageRoute<object?>(builder: _ => new Placeholder()));
            // This should create a route
            tester.PumpAndSettle();

            nav.CurrentState!.Pop();
            tester.PumpAndSettle();
        }

        List<ObjectEvent> events = [];
        void BuildListener(ObjectEvent @event)
        {
            if (@event.Object.GetType() == typeof(MaterialPageRoute<object?>))
            {
                events.Add(@event);
            }
        }

        FlutterMemoryAllocations.Instance.AddListener(BuildListener);

        CreateAndDisposeRoute();
        Assert.Equal(2, events.Count);
        Assert.IsAssignableFrom<ObjectCreated>(events[0]);
        Assert.IsAssignableFrom<ObjectDisposed>(events[^1]);

        FlutterMemoryAllocations.Instance.RemoveListener(BuildListener);
    }

    [Fact(DisplayName = "Should not call pop invoked if onPopPage veto")]
    public void ShouldNotCallPopInvokedIfOnPopPageVeto()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        bool called = false;
        List<Page> pages =
        [
            new MaterialPage<object?>(child: new Text("Page 1")),
            new MaterialPage<object?>(child: new PopScope<object>(
                onPopInvokedWithResult: (didPop, _) => called = true,
                child: new Text("Page 2"))),
        ];
        tester.PumpWidget(new MaterialApp(home: new Navigator(
            key: key,
            pages: pages,
            onPopPage: (route, result) => false)));

        key.CurrentState!.Pop();
        tester.PumpAndSettle();

        Assert.False(called);
    }

    [Fact(DisplayName = "Route didAdd and dispose in same frame work")]
    public void RouteDidAddAndDisposeInSameFrameWork()
    {
        using var tester = new FrameworkDartTester();
        // Regression Test for https://github.com/flutter/flutter/issues/61346.
        Widget BuildNavigator()
        {
            return new Navigator(
                pages: [new MaterialPage<object?>(child: new Placeholder())],
                onPopPage: (route, result) => false);
        }

        var controller = new TabController(length: 3, vsync: new TestVSync());
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestDependencies(child: new TabBarView(
            controller: controller,
            children: [BuildNavigator(), BuildNavigator(), BuildNavigator()])));

        // This test should finish without crashing.
        controller.Index = 2;
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Pages update does update overlay correctly")]
    public void PagesUpdateDoesUpdateOverlayCorrectly()
    {
        using var tester = new FrameworkDartTester();
        // Regression Test for https://github.com/flutter/flutter/issues/64941.
        List<Page> pages =
        [
            new MaterialPage<object?>(key: new ValueKey<int>(0), child: new Text("page 0")),
            new MaterialPage<object?>(key: new ValueKey<int>(1), child: new Text("page 1")),
        ];
        Widget BuildNavigator()
        {
            return new Navigator(pages: pages, onPopPage: (route, result) => false);
        }

        tester.PumpWidget(new TestDependencies(child: BuildNavigator()));

        Finds.OneWidget(Find.Text("page 1"));
        Finds.Nothing(Find.Text("page 0"));

        // Removes the first page.
        pages = [new MaterialPage<object?>(key: new ValueKey<int>(1), child: new Text("page 1"))];

        tester.PumpWidget(new TestDependencies(child: BuildNavigator()));
        // Overlay updates correctly.
        Finds.OneWidget(Find.Text("page 1"));
        Finds.Nothing(Find.Text("page 0"));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page 1"));
        Finds.Nothing(Find.Text("page 0"));
    }

    [Fact(DisplayName = "replaceNamed replaces")]
    public void ReplaceNamedReplaces()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => Navigator.PushReplacementNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PushReplacementNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B"),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));
        tester.Tap(Find.Text("/"));
        // replaceNamed('/A')
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));

        tester.Tap(Find.Text("A"));
        // replaceNamed('/B')
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
    }

    [Fact(DisplayName =
        "pushReplacement sets secondaryAnimation after transition, with history change during transition")]
    public void PushReplacementSetsSecondaryAnimationAfterTransitionWithHistoryChangeDuringTrans()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, SlideInOutPageRoute<object?>> routes =
            new Dictionary<string, SlideInOutPageRoute<object?>>();
        Dictionary<string, WidgetBuilder> builders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(
                id: "B",
                onTap: () => Navigator.PushReplacementNamed(context, "/C")),
            ["/C"] = (BuildContext context) => new OnTapPage(
                id: "C",
                onTap: () => Navigator.RemoveRoute(context, routes["/"]!)),
        };
        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            var ret = new SlideInOutPageRoute<object?>(bodyBuilder: builders[settings.Name!]!, settings: settings);
            routes[settings.Name!] = ret;
            return ret;
        }));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/"));
        tester.PumpAndSettle();
        double a2 = routes["/A"]!.SecondaryAnimation!.Value;
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        Assert.True(routes["/A"]!.SecondaryAnimation!.Value > a2);
        tester.PumpAndSettle();
        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(1.0, routes["/A"]!.SecondaryAnimation!.Value);
        tester.Tap(Find.Text("C"));
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("C"));
        Assert.Equal(routes["/C"]!.Animation!.Value, routes["/A"]!.SecondaryAnimation!.Value);
        AnimationController controller = routes["/C"]!.Controller!;
        controller.SetValue(1.0 - controller.Value);
        Assert.Equal(routes["/C"]!.Animation!.Value, routes["/A"]!.SecondaryAnimation!.Value);
    }

    [Fact(DisplayName = "new route removed from navigator history during pushReplacement transition")]
    public void NewRouteRemovedFromNavigatorHistoryDuringPushReplacementTransition()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, SlideInOutPageRoute<object?>> routes =
            new Dictionary<string, SlideInOutPageRoute<object?>>();
        Dictionary<string, WidgetBuilder> builders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PushReplacementNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(
                id: "B",
                onTap: () => Navigator.RemoveRoute(context, routes["/B"]!)),
        };
        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            var ret = new SlideInOutPageRoute<object?>(bodyBuilder: builders[settings.Name!]!, settings: settings);
            routes[settings.Name!] = ret;
            return ret;
        }));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("A"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("B"));
        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("/"));
        Finds.Nothing(Find.Text("B"));
        Finds.Nothing(Find.Text("A"));
        Assert.Equal(0.0, routes["/"]!.SecondaryAnimation!.Value);
        Assert.Equal(1.0, routes["/"]!.Animation!.Value);
    }

    [Fact(DisplayName = "pushReplacement triggers secondaryAnimation")]
    public void PushReplacementTriggersSecondaryAnimation()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => Navigator.PushReplacementNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PushReplacementNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B"),
        };

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new SlideInOutPageRoute<object?>(
            bodyBuilder: routes[settings.Name!]!)));
        tester.PumpAndSettle();
        Offset rootOffsetOriginal = tester.GetTopLeft(Find.Text("/"));
        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("/"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Offset rootOffset = tester.GetTopLeft(Find.Text("/"));
        Assert.True(rootOffset.Dx < rootOffsetOriginal.Dx);

        Offset aOffsetOriginal = tester.GetTopLeft(Find.Text("A"));
        tester.PumpAndSettle();
        Offset aOffset = tester.GetTopLeft(Find.Text("A"));
        Assert.True(aOffset.Dx < aOffsetOriginal.Dx);

        aOffsetOriginal = aOffset;
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        Finds.Nothing(Find.Text("/"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("A"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("B"));
        aOffset = tester.GetTopLeft(Find.Text("A"));
        Assert.True(aOffset.Dx < aOffsetOriginal.Dx);
    }

    [Fact(DisplayName = "pushReplacement correctly reports didReplace to the observer")]
    public void PushReplacementCorrectlyReportsDidReplaceToTheObserver()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/56892.
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/"),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A"),
            ["/A/B"] = (BuildContext context) => new OnTapPage(
                id: "B",
                onTap: () =>
                {
                    Navigator.Of(context).PopUntil(route => route.IsFirst);
                    Navigator.Of(context).PushReplacementNamed("/C");
                }),
            ["/C"] = (BuildContext context) => new OnTapPage(id: "C"),
        };
        List<NavigatorObservation> observations = [];
        var observer = new TestObserver();
        observer.OnPopped = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didPop"));
        observer.OnReplaced = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didReplace"));
        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer], initialRoute: "/A/B"));
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("B"));

        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        Assert.Equal(3, observations.Count);
        Assert.Equal("/A/B", observations[0].Current);
        Assert.Equal("/A", observations[0].Previous);
        Assert.Equal("didPop", observations[0].Operation);
        Assert.Equal("/A", observations[1].Current);
        Assert.Equal("/", observations[1].Previous);
        Assert.Equal("didPop", observations[1].Operation);

        Assert.Equal("/C", observations[2].Current);
        Assert.Equal("/", observations[2].Previous);
        Assert.Equal("didReplace", observations[2].Operation);

        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("C"));
    }

    [Fact(DisplayName = "Able to pop all routes")]
    public void AbleToPopAllRoutes()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/"),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A"),
            ["/A/B"] = (BuildContext context) => new OnTapPage(
                id: "B",
                onTap: () =>
                {
                    // Pops all routes with bad predicate.
                    Navigator.Of(context).PopUntil(route => false);
                }),
        };
        tester.PumpWidget(new MaterialApp(routes: routes, initialRoute: "/A/B"));
        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "popUntilWithResult return value to the last popped route")]
    public void PopUntilWithResultReturnValueToTheLastPoppedRoute()
    {
        using var tester = new FrameworkDartTester();
        bool? firstReturnValue = null;
        bool? secondReturnValue = null;

        tester.PumpWidget(new MaterialApp(
            initialRoute: "/",
            onGenerateRoute: settings =>
            {
                string? routeName = settings.Name;

                switch (routeName)
                {
                    case "/":
                    {
                        return new MaterialPageRoute<bool>(
                            builder: context => new OnTapPage(
                                id: "/",
                                onTap: () => EventLoop.RunAsync(async () =>
                                    firstReturnValue = (bool?)await Navigator.PushNamed(context, "/A"))),
                            settings: settings);
                    }
                    case "/A":
                    {
                        return new MaterialPageRoute<bool>(
                            builder: context => new OnTapPage(
                                id: "A",
                                onTap: () => EventLoop.RunAsync(async () =>
                                    secondReturnValue = (bool?)await Navigator.PushNamed(context, "/B"))),
                            settings: settings);
                    }
                    case "/B":
                    {
                        return new MaterialPageRoute<bool>(
                            builder: context => new OnTapPage(
                                id: "B",
                                onTap: () => Navigator.PopUntilWithResult(context, route => route.IsFirst, true)),
                            settings: settings);
                    }
                    default:
                    {
                        return null;
                    }
                }
            }));
        Finds.OneWidget(Find.Text("/"));

        tester.Tap(Find.Text("/"));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("A"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("B"));

        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("/"));

        // Only the first return value should be set.
        Assert.True(firstReturnValue);
        Assert.Null(secondReturnValue);
    }

    [Fact(DisplayName = "pushAndRemoveUntil triggers secondaryAnimation")]
    public void PushAndRemoveUntilTriggersSecondaryAnimation()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PushNamedAndRemoveUntil(context, "/B", route => false)),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B"),
        };

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new SlideInOutPageRoute<object?>(
            bodyBuilder: routes[settings.Name!]!)));
        tester.PumpAndSettle();
        Offset rootOffsetOriginal = tester.GetTopLeft(Find.Text("/"));
        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("/"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Offset rootOffset = tester.GetTopLeft(Find.Text("/"));
        Assert.True(rootOffset.Dx < rootOffsetOriginal.Dx);

        Offset aOffsetOriginal = tester.GetTopLeft(Find.Text("A"));
        tester.PumpAndSettle();
        Offset aOffset = tester.GetTopLeft(Find.Text("A"));
        Assert.True(aOffset.Dx < aOffsetOriginal.Dx);

        aOffsetOriginal = aOffset;
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        Finds.Nothing(Find.Text("/"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("A"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("B"));
        aOffset = tester.GetTopLeft(Find.Text("A"));
        Assert.True(aOffset.Dx < aOffsetOriginal.Dx);

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        WidgetsTestUtils.AssertIsOnstage(Find.Text("B"));
    }

    [Fact(DisplayName = "pushAndRemoveUntil does not remove routes below the first route that pass the predicate")]
    public void PushAndRemoveUntilDoesNotRemoveRoutesBelowTheFirstRouteThatPassThePredicate()
    {
        using var tester = new FrameworkDartTester();
        // Regression https://github.com/flutter/flutter/issues/56688
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Text("home"),
            ["/A"] = (BuildContext context) => new Text("page A"),
            ["/A/B"] = (BuildContext context) => new OnTapPage(
                id: "B",
                onTap: () => Navigator.Of(context).PushNamedAndRemoveUntil("/D", ModalRoute.WithName("/A"))),
            ["/D"] = (BuildContext context) => new Text("page D"),
        };

        tester.PumpWidget(new MaterialApp(navigatorKey: navigator, routes: routes, initialRoute: "/A/B"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("page D"));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("page A"));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        WidgetsTestUtils.AssertIsOnstage(Find.Text("home"));
    }

    [Fact(DisplayName = "replaceNamed returned value")]
    public void ReplaceNamedReturnedValue()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> value = null!;

        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => value = Navigator.PushReplacementNamed(context, "/B", result: "B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B", onTap: () => Navigator.Pop(context, "B")),
        };

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) => routes[settings.Name!]!(context))));

        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A", skipOffstage: false));
        Finds.Nothing(Find.Text("B", skipOffstage: false));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.Tap(Find.Text("A"));
        // replaceNamed('/B'), stack becomes /, /B
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));

        tester.Tap(Find.Text("B"));
        // pop, stack becomes /
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        string? replaceNamedValue = (string?)value.Await();
        // replaceNamed result was 'B'
        Assert.Equal("B", replaceNamedValue);
    }

    [Fact(DisplayName = "removeRoute")]
    public void RemoveRoute()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        Route removedRoute = null!;
        Route previousRoute = null!;

        var observer = new TestObserver();
        observer.OnRemoved = (route, previous) =>
        {
            removedRoute = (Route)route!;
            previousRoute = (Route)previous!;
        };

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            onGenerateRoute: settings =>
            {
                routes[settings.Name!] = new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
                return routes.GetValueOrDefault(settings.Name!);
            }));

        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.Tap(Find.Text("A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));

        // Verify that the navigator's stack is ordered as expected.
        Assert.True(routes["/"]!.IsActive);
        Assert.True(routes["/A"]!.IsActive);
        Assert.True(routes["/B"]!.IsActive);
        Assert.True(routes["/"]!.IsFirst);
        Assert.True(routes["/B"]!.IsCurrent);

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.RemoveRoute(routes["/B"]!);
        // stack becomes /, /A
        tester.Pump();
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        // Verify that the navigator's stack no longer includes /B
        Assert.True(routes["/"]!.IsActive);
        Assert.True(routes["/A"]!.IsActive);
        Assert.False(routes["/B"]!.IsActive);
        Assert.True(routes["/"]!.IsFirst);
        Assert.True(routes["/A"]!.IsCurrent);

        Assert.Equal(routes.GetValueOrDefault("/B"), removedRoute);
        Assert.Equal(routes.GetValueOrDefault("/A"), previousRoute);

        navigator.RemoveRoute(routes["/A"]!);
        // stack becomes just /
        tester.Pump();
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        // Verify that the navigator's stack no longer includes /A
        Assert.True(routes["/"]!.IsActive);
        Assert.False(routes["/A"]!.IsActive);
        Assert.False(routes["/B"]!.IsActive);
        Assert.True(routes["/"]!.IsFirst);
        Assert.True(routes["/"]!.IsCurrent);
        Assert.Equal(routes.GetValueOrDefault("/A"), removedRoute);
        Assert.Equal(routes.GetValueOrDefault("/"), previousRoute);
    }

    [Fact(DisplayName = "remove a route whose value is awaited")]
    public void RemoveARouteWhoseValueIsAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context, "A")),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.RemoveRoute(routes["/A"]!, "B");
        // stack becomes /, pageValue will complete and return 'B'
        Assert.Equal("B", pageValue.Await());
    }

    [Fact(DisplayName = "remove route below an other one whose value is awaited")]
    public void RemoveRouteBelowAnOtherOneWhoseValueIsAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "/A",
                onTap: () => Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B", onTap: () => Navigator.Pop(context, "B")),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.RemoveRouteBelow(routes["/B"]!, "A");
        // stack becomes /, /B, pageValue will complete and return 'A'
        Assert.Equal("A", pageValue.Await());
    }

    [Fact(DisplayName = "replace route by an other whose value is awaited")]
    public void ReplaceRouteByAnOtherWhoseValueIsAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "/A"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        var routeB = new MaterialPageRoute<object?>(builder: context => new OnTapPage(id: "/B"));
        navigator.Replace(oldRoute: routes["/A"]!, newRoute: routeB);
        // stack becomes /, /B, pageValue will complete and return 'A'
        Assert.Null(pageValue.Await());
    }

    [Fact(DisplayName = "replace route by an other whose value is awaited")]
    public void ReplaceRouteByAnOtherWhoseValueIsAwaited2()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "/A"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        var routeB = new MaterialPageRoute<object?>(builder: context => new OnTapPage(id: "/B"));
        navigator.Replace(oldRoute: routes["/A"]!, newRoute: routeB);
        // stack becomes /, /B, pageValue will complete and return 'A'
        Assert.Null(pageValue.Await());
    }

    [Fact(DisplayName = "restorable replace route by an other whose value is awaited")]
    public void RestorableReplaceRouteByAnOtherWhoseValueIsAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageAValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageAValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "/A"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();

        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.RestorableReplace(oldRoute: routes["/A"]!, newRouteBuilder: RouteBuilder);
        // stack becomes /, /route, pageValue will complete and return 'A'
        Assert.Null(pageAValue.Await());
    }

    [Fact(DisplayName = "push named route and remove until where routes values are awaited")]
    public void PushNamedRouteAndRemoveUntilWhereRoutesValuesAreAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageAValue = null!;
        Task<object?> pageBValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageAValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "/A",
                onTap: () => pageBValue = Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "/B"),
            ["/C"] = (BuildContext context) => new OnTapPage(id: "/C"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.PushNamedAndRemoveUntil("/C", ModalRoute.WithName("/"));
        // stack becomes /, /C, pageAValue & pageBValue will complete and return null
        Assert.Null(pageAValue.Await());
        Assert.Null(pageBValue.Await());
    }

    [Fact(DisplayName = "push route and remove until where routes values are awaited")]
    public void PushRouteAndRemoveUntilWhereRoutesValuesAreAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageAValue = null!;
        Task<object?> pageBValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageAValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "/A",
                onTap: () => pageBValue = Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "/B"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        var routeC = new MaterialPageRoute<object?>(builder: context => new OnTapPage(id: "/C"));
        navigator.PushAndRemoveUntil(routeC, ModalRoute.WithName("/"));
        // stack becomes /, /C, pageAValue & pageBValue will complete and return null
        Assert.Null(pageAValue.Await());
        Assert.Null(pageBValue.Await());
    }

    [Fact(DisplayName = "restorable push named and remove until where routes values are awaited")]
    public void RestorablePushNamedAndRemoveUntilWhereRoutesValuesAreAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageAValue = null!;
        Task<object?> pageBValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageAValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "/A",
                onTap: () => pageBValue = Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "/B"),
            ["/C"] = (BuildContext context) => new OnTapPage(id: "/C"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.RestorablePushNamedAndRemoveUntil("/C", ModalRoute.WithName("/"));
        // stack becomes /, /C, pageAValue & pageBValue will complete and return null
        Assert.Null(pageAValue.Await());
        Assert.Null(pageBValue.Await());
    }

    [Fact(DisplayName = "restorable push and remove until where routes values are awaited")]
    public void RestorablePushAndRemoveUntilWhereRoutesValuesAreAwaited()
    {
        using var tester = new FrameworkDartTester();
        Task<object?> pageAValue = null!;
        Task<object?> pageBValue = null!;
        Dictionary<string, WidgetBuilder> pageBuilders = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () => pageAValue = Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "/A",
                onTap: () => pageBValue = Navigator.PushNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "/B"),
        };
        Dictionary<string, Route> routes = new Dictionary<string, Route>();

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            routes[settings.Name!] = new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => pageBuilders[settings.Name!]!(context));
            return routes.GetValueOrDefault(settings.Name!);
        }));

        tester.Tap(Find.Text("/"));
        // pushNamed('/A'), stack becomes /, /A
        tester.PumpAndSettle();
        tester.Tap(Find.Text("/A"));
        // pushNamed('/B'), stack becomes /, /A, /B
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());

        navigator.RestorablePushAndRemoveUntil(RouteBuilder, ModalRoute.WithName("/"));
        // stack becomes /, /route, pageAValue & pageBValue will complete and return null
        Assert.Null(pageAValue.Await());
        Assert.Null(pageBValue.Await());
    }

    [Fact(DisplayName = "replacing route can be observed")]
    public void ReplacingRouteCanBeObserved()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        List<string> log = [];
        var observer = new TestObserver();
        observer.OnPushed = (route, previousRoute) => log.Add(
            $"pushed {route!.Settings.Name} (previous is "
                + $"{(previousRoute == null ? "<none>" : previousRoute.Settings.Name)})");
        observer.OnPopped = (route, previousRoute) => log.Add(
            $"popped {route!.Settings.Name} (previous is "
                + $"{(previousRoute == null ? "<none>" : previousRoute.Settings.Name)})");
        observer.OnRemoved = (route, previousRoute) => log.Add(
            $"removed {route!.Settings.Name} (previous is "
                + $"{(previousRoute == null ? "<none>" : previousRoute.Settings.Name)})");
        observer.OnReplaced = (newRoute, oldRoute) => log.Add(
            $"replaced {oldRoute!.Settings.Name} with {newRoute!.Settings.Name}");
        Route routeB = null!;
        tester.PumpWidget(new MaterialApp(
            navigatorKey: key,
            navigatorObservers: [observer],
            home: new TextButton(
                child: new Text("A"),
                onPressed: () => key.CurrentState!.Push(routeB = new MaterialPageRoute<object?>(
                    settings: new RouteSettings(Name: "B"),
                    builder: context => new TextButton(
                        child: new Text("B"),
                        onPressed: () => key.CurrentState!.Push(new MaterialPageRoute<int>(
                            settings: new RouteSettings(Name: "C"),
                            builder: context => new TextButton(
                                child: new Text("C"),
                                onPressed: () => key.CurrentState!.Replace(
                                    oldRoute: routeB,
                                    newRoute: new MaterialPageRoute<int>(
                                        settings: new RouteSettings(Name: "D"),
                                        builder: context => new Text("D"))))))))))));
        Assert.Equal((string[])["pushed / (previous is <none>)"], log);
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal((string[])["pushed / (previous is <none>)", "pushed B (previous is /)"], log);
        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(
            (string[])["pushed / (previous is <none>)", "pushed B (previous is /)", "pushed C (previous is B)"],
            log);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(
            (string[])
            [
                "pushed / (previous is <none>)",
                "pushed B (previous is /)",
                "pushed C (previous is B)",
                "replaced B with D",
            ],
            log);
    }

    [Fact(DisplayName = "didStartUserGesture observable")]
    public void DidStartUserGestureObservable()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context)),
        };

        Route observedRoute = null!;
        Route observedPreviousRoute = null!;
        var observer = new TestObserver();
        observer.OnStartUserGesture = (route, previousRoute) =>
        {
            observedRoute = route!;
            observedPreviousRoute = previousRoute!;
        };

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer]));

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("A"));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).DidStartUserGesture();

        Assert.Equal("/A", observedRoute.Settings.Name);
        Assert.Equal("/", observedPreviousRoute.Settings.Name);
    }

    [Fact(DisplayName = "ModalRoute.of sets up a route to rebuild if its state changes")]
    public void ModalRouteOfSetsUpARouteToRebuildIfItsStateChanges()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        List<string> log = [];
        Route routeB = null!;
        tester.PumpWidget(new MaterialApp(
            navigatorKey: key,
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
            })),
            home: new TextButton(
                child: new Text("A"),
                onPressed: () => key.CurrentState!.Push(routeB = new MaterialPageRoute<object?>(
                    settings: new RouteSettings(Name: "B"),
                    builder: context =>
                    {
                        log.Add("building B");
                        return new TextButton(
                            child: new Text("B"),
                            onPressed: () => key.CurrentState!.Push(new MaterialPageRoute<int>(
                                settings: new RouteSettings(Name: "C"),
                                builder: context =>
                                {
                                    log.Add("building C");
                                    log.Add($"found {ModalRoute.SettingsOf(context)!.Name}");
                                    return new TextButton(
                                        child: new Text("C"),
                                        onPressed: () => key.CurrentState!.Replace(
                                            oldRoute: routeB,
                                            newRoute: new MaterialPageRoute<int>(
                                                settings: new RouteSettings(Name: "D"),
                                                builder: context =>
                                                {
                                                    log.Add("building D");
                                                    return new Text("D");
                                                })));
                                })));
                    })))));
        Assert.Equal((string[])[], log);
        tester.Tap(Find.Text("A"));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(10));
        Assert.Equal((string[])["building B"], log);
        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(10));
        Assert.Equal((string[])["building B", "building C", "found C"], log);
        tester.Tap(Find.Text("C"));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(10));
        Assert.Equal((string[])["building B", "building C", "found C", "building D"], log);
        key.CurrentState!.Pop();
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(10));
        Assert.Equal((string[])["building B", "building C", "found C", "building D"], log);
    }

    [Fact(DisplayName = "ModelRoute can be partially depended-on")]
    public void ModelRouteCanBePartiallyDependedOn()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        List<string> log = [];
        Route? nextRoute = new PageRouteBuilder(
            settings: new RouteSettings(Name: "page 1"),
            pageBuilder: (context, animation, secondaryAnimation) =>
            {
                log.Add(
                    $"building {ModalRoute.SettingsOf(context)!.Name} - canPop: "
                        + $"{(ModalRoute.CanPopOf(context)!.Value ? "true" : "false")}");
                return new Placeholder();
            });
        tester.PumpWidget(new MaterialApp(
            navigatorKey: key,
            onGenerateRoute: settings =>
            {
                Assert.True(nextRoute != null);
                Route result = nextRoute!;
                nextRoute = null;
                return result;
            }));
        List<string> expected = ["building page 1 - canPop: false"];
        Assert.Equal(expected, log);
        key.CurrentState!.Push(new PageRouteBuilder(
            settings: new RouteSettings(Name: "page 2"),
            pageBuilder: (context, animation, secondaryAnimation) =>
            {
                log.Add(
                    $"building {ModalRoute.SettingsOf(context)!.Name} - isCurrent: "
                        + $"{(ModalRoute.IsCurrentOf(context)!.Value ? "true" : "false")}");
                return new Placeholder();
            }));
        Assert.Equal(expected, log);
        tester.Pump();
        expected.Add("building page 2 - isCurrent: true");
        Assert.Equal(expected, log);
        key.CurrentState!.Push(new PageRouteBuilder(
            settings: new RouteSettings(Name: "page 3"),
            pageBuilder: (context, animation, secondaryAnimation) =>
            {
                log.Add(
                    $"building {ModalRoute.SettingsOf(context)!.Name} - canPop: "
                        + $"{(ModalRoute.CanPopOf(context)!.Value ? "true" : "false")}");
                return new Placeholder();
            }));
        Assert.Equal(expected, log);
        tester.Pump();
        expected.Add("building page 3 - canPop: true");
        expected.Add("building page 2 - isCurrent: false");
        Assert.Equal(expected, log);
        key.CurrentState!.Pop();
        tester.Pump();
        expected.Add("building page 2 - isCurrent: true");
        Assert.Equal(expected, log);
        key.CurrentState!.Pop();
        tester.Pump();
        Assert.Equal(expected, log);
    }

    [Fact(DisplayName = "route semantics")]
    public void RouteSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "1", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "2",
                onTap: () => Navigator.PushNamed(context, "/B/C")),
            ["/B/C"] = (BuildContext context) => new OnTapPage(id: "3"),
        };

        tester.PumpWidget(new MaterialApp(routes: routes));

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.ScopesRoute);
        semantics.ExpectIncludesNodeWith(label: "Page 1", flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader);

        tester.Tap(Find.Text("1"));
        // pushNamed('/A')
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.ScopesRoute);
        semantics.ExpectIncludesNodeWith(label: "Page 2", flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader);

        tester.Tap(Find.Text("2"));
        // pushNamed('/B/C')
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.ScopesRoute);
        semantics.ExpectIncludesNodeWith(label: "Page 3", flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader);

        semantics.Dispose();
    }

    [Fact(DisplayName = "arguments for named routes on Navigator")]
    public void ArgumentsForNamedRoutesOnNavigator()
    {
        using var tester = new FrameworkDartTester();
        GlobalKey<State> currentRouteKey = null!;
        List<object?> arguments = [];

        tester.PumpWidget(new MaterialApp(onGenerateRoute: settings =>
        {
            arguments.Add(settings.Arguments);
            return new MaterialPageRoute<object?>(
                settings: settings,
                builder: context => new Center(
                    key: currentRouteKey = new LabeledGlobalKey<State>(null),
                    child: new Text(settings.Name!)));
        }));

        Finds.OneWidget(Find.Text("/"));
        Assert.Null(arguments.Single());
        arguments.Clear();

        Navigator.PushNamed(currentRouteKey.CurrentContext!, "/A", arguments: "pushNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("/A"));
        Assert.Equal("pushNamed", arguments.Single());
        arguments.Clear();

        Navigator.PopAndPushNamed(currentRouteKey.CurrentContext!, "/B", arguments: "popAndPushNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.OneWidget(Find.Text("/B"));
        Assert.Equal("popAndPushNamed", arguments.Single());
        arguments.Clear();

        Navigator.PushNamedAndRemoveUntil(
            currentRouteKey.CurrentContext!,
            "/C",
            route => route.IsFirst,
            arguments: "pushNamedAndRemoveUntil");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.Nothing(Find.Text("/B"));
        Finds.OneWidget(Find.Text("/C"));
        Assert.Equal("pushNamedAndRemoveUntil", arguments.Single());
        arguments.Clear();

        Navigator.PushReplacementNamed(currentRouteKey.CurrentContext!, "/D", arguments: "pushReplacementNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.Nothing(Find.Text("/B"));
        Finds.Nothing(Find.Text("/C"));
        Finds.OneWidget(Find.Text("/D"));
        Assert.Equal("pushReplacementNamed", arguments.Single());
        arguments.Clear();
    }

    [Fact(DisplayName = "arguments for named routes on NavigatorState")]
    public void ArgumentsForNamedRoutesOnNavigatorState()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        List<object?> arguments = [];

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            onGenerateRoute: settings =>
            {
                arguments.Add(settings.Arguments);
                return new MaterialPageRoute<object?>(
                    settings: settings,
                    builder: context => new Center(child: new Text(settings.Name!)));
            }));

        Finds.OneWidget(Find.Text("/"));
        Assert.Null(arguments.Single());
        arguments.Clear();

        navigatorKey.CurrentState!.PushNamed("/A", arguments: "pushNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.OneWidget(Find.Text("/A"));
        Assert.Equal("pushNamed", arguments.Single());
        arguments.Clear();

        navigatorKey.CurrentState!.PopAndPushNamed("/B", arguments: "popAndPushNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.OneWidget(Find.Text("/B"));
        Assert.Equal("popAndPushNamed", arguments.Single());
        arguments.Clear();

        navigatorKey.CurrentState!.PushNamedAndRemoveUntil(
            "/C",
            route => route.IsFirst,
            arguments: "pushNamedAndRemoveUntil");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.Nothing(Find.Text("/B"));
        Finds.OneWidget(Find.Text("/C"));
        Assert.Equal("pushNamedAndRemoveUntil", arguments.Single());
        arguments.Clear();

        navigatorKey.CurrentState!.PushReplacementNamed("/D", arguments: "pushReplacementNamed");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("/"));
        Finds.Nothing(Find.Text("/A"));
        Finds.Nothing(Find.Text("/B"));
        Finds.Nothing(Find.Text("/C"));
        Finds.OneWidget(Find.Text("/D"));
        Assert.Equal("pushReplacementNamed", arguments.Single());
        arguments.Clear();
    }

    [Fact(DisplayName = "Initial route can have gaps")]
    public void InitialRouteCanHaveGaps()
    {
        using var tester = new FrameworkDartTester();
        var keyNav = new LabeledGlobalKey<NavigatorState>(null);
        var keyRoot = new ValueKey<string>("Root");
        var keyA = new ValueKey<string>("A");
        var keyABC = new ValueKey<string>("ABC");

        tester.PumpWidget(new MaterialApp(
            navigatorKey: keyNav,
            initialRoute: "/A/B/C",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Container(key: keyRoot),
                ["/A"] = (BuildContext context) => new Container(key: keyA),
                ["/A/B/C"] = (BuildContext context) => new Container(key: keyABC),
            }));

        // The initial route /A/B/C should've been pushed successfully.
        Finds.OneWidget(Find.ByKey(keyRoot, skipOffstage: false));
        Finds.OneWidget(Find.ByKey(keyA, skipOffstage: false));
        Finds.OneWidget(Find.ByKey(keyABC));

        keyNav.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(keyRoot, skipOffstage: false));
        Finds.OneWidget(Find.ByKey(keyA));
        Finds.Nothing(Find.ByKey(keyABC, skipOffstage: false));
    }

    [DebugOnlyFact(DisplayName = "The full initial route has to be matched")]
    public void TheFullInitialRouteHasToBeMatched()
    {
        using var tester = new FrameworkDartTester();
        var keyNav = new LabeledGlobalKey<NavigatorState>(null);
        var keyRoot = new ValueKey<string>("Root");
        var keyA = new ValueKey<string>("A");
        var keyAB = new ValueKey<string>("AB");

        tester.PumpWidget(new MaterialApp(
            navigatorKey: keyNav,
            initialRoute: "/A/B/C",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Container(key: keyRoot),
                ["/A"] = (BuildContext context) => new Container(key: keyA),
                ["/A/B"] = (BuildContext context) => new Container(key: keyAB),
            }));

        object? exception = tester.TakeException();
        string message = Assert.IsAssignableFrom<string>(exception);
        Assert.True(message.StartsWith("Could not navigate to initial route."));

        // Only the root route should've been pushed.
        Finds.OneWidget(Find.ByKey(keyRoot));
        Finds.Nothing(Find.ByKey(keyA));
        Finds.Nothing(Find.ByKey(keyAB));
    }

    [Fact(DisplayName = "Popping immediately after pushing doesn't crash")]
    public void PoppingImmediatelyAfterPushingDoesntCrash()
    {
        using var tester = new FrameworkDartTester();
        // Added this test to protect against regression of https://github.com/flutter/flutter/issues/45539
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(
                id: "/",
                onTap: () =>
                {
                    Navigator.PushNamed(context, "/A");
                    Navigator.Of(context).Pop();
                }),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context)),
        };
        bool isPushed = false;
        bool isPopped = false;
        var observer = new TestObserver();
        observer.OnPushed = (route, previousRoute) =>
        {
            // Pushes the initial route.
            Assert.True(route is PageRoute && route.Settings.Name == "/");
            Assert.Null(previousRoute);
            isPushed = true;
        };
        observer.OnPopped = (route, previousRoute) => isPopped = true;

        tester.PumpWidget(new MaterialApp(routes: routes, navigatorObservers: [observer]));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Assert.True(isPushed);
        Assert.False(isPopped);

        isPushed = false;
        isPopped = false;
        observer.OnPushed = (route, previousRoute) =>
        {
            Assert.True(route is PageRoute && route.Settings.Name == "/A");
            Assert.True(previousRoute is PageRoute && previousRoute.Settings.Name == "/");
            isPushed = true;
        };

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("A"));
        Assert.True(isPushed);
        Assert.True(isPopped);
    }

    [DebugOnlyFact(DisplayName = "error control test onGenerateRoute returns null")]
    public void OnGenerateRouteReturnsNull()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Navigator(key: navigatorKey, onGenerateRoute: _ => null));
        object? exception = tester.TakeException();
        var error = (FlutterError)exception!;
        Assert.NotNull(error);
        Assert.IsAssignableFrom<DiagnosticsProperty<NavigatorState>>(error.Diagnostics[^1]);
        Assert.Equal(
            "FlutterError\n"
                + "   Navigator.onGenerateRoute returned null when requested to build\n"
                + "   route \"/\".\n"
                + "   The onGenerateRoute callback must never return null, unless an\n"
                + "   onUnknownRoute callback is provided as well.\n"
                + "   The Navigator was:\n"
                + "     NavigatorState#00000(lifecycle state: initialized)\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "error control test onUnknownRoute null and onGenerateRoute returns null")]
    public void OnUnknownRouteNullAndOnGenerateRouteReturnsNull()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Navigator(key: navigatorKey, onGenerateRoute: _ => null, onUnknownRoute: _ => null));
        object? exception = tester.TakeException();
        var error = (FlutterError)exception!;
        Assert.NotNull(error);
        Assert.IsAssignableFrom<DiagnosticsProperty<NavigatorState>>(error.Diagnostics[^1]);
        Assert.Equal(
            "FlutterError\n"
                + "   Navigator.onUnknownRoute returned null when requested to build\n"
                + "   route \"/\".\n"
                + "   The onUnknownRoute callback must never return null.\n"
                + "   The Navigator was:\n"
                + "     NavigatorState#00000(lifecycle state: initialized)\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "OverlayEntry of topmost initial route is marked as opaque")]
    public void OverlayEntryOfTopmostInitialRouteIsMarkedAsOpaque()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/38038.
        Key root = new UniqueKey();
        Key intermediate = new UniqueKey();
        var topmost = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(
            initialRoute: "/A/B",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Container(key: root),
                ["/A"] = (BuildContext context) => new Container(key: intermediate),
                ["/A/B"] = (BuildContext context) => new Container(key: topmost),
            }));

        Assert.True(ModalRoute.Of(topmost.CurrentContext!)!.OverlayEntries[0].Opaque);

        Finds.Nothing(Find.ByKey(root));
        // hidden by opaque Route
        Finds.Nothing(Find.ByKey(intermediate));
        // hidden by opaque Route
        Finds.OneWidget(Find.ByKey(topmost));
    }

    [Fact(DisplayName = "OverlayEntry of topmost route is set to opaque after Push")]
    public void OverlayEntryOfTopmostRouteIsSetToOpaqueAfterPush()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/38038.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            initialRoute: "/",
            onGenerateRoute: settings =>
                new NoAnimationPageRoute(pageBuilder: _ => new Container(key: new ValueKey<string>(
                settings.Name!)))));
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("/")));

        navigator.CurrentState!.PushNamed("/A");
        tester.Pump();

        BuildContext topMostContext = tester.Element(Find.ByKey(new ValueKey<string>("/A")));
        Assert.True(ModalRoute.Of(topMostContext)!.OverlayEntries[0].Opaque);

        Finds.Nothing(Find.ByKey(new ValueKey<string>("/")));
        // hidden by /A
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("/A")));
    }

    [Fact(DisplayName = "OverlayEntry of topmost route is set to opaque after Replace")]
    public void OverlayEntryOfTopmostRouteIsSetToOpaqueAfterReplace()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/38038.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            initialRoute: "/A/B",
            onGenerateRoute: settings =>
                new NoAnimationPageRoute(pageBuilder: _ => new Container(key: new ValueKey<string>(
                settings.Name!)))));
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/")));
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/A")));
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("/A/B")));

        Route oldRoute = ModalRoute.Of(tester.Element(Find.ByKey(new ValueKey<string>("/A"), skipOffstage: false)))!;
        Route newRoute = new NoAnimationPageRoute(pageBuilder: _ => new Container(key: new ValueKey<string>("/C")));

        navigator.CurrentState!.Replace(oldRoute: oldRoute, newRoute: newRoute);
        tester.Pump();

        Assert.True(newRoute.OverlayEntries[0].Opaque);

        Finds.Nothing(Find.ByKey(new ValueKey<string>("/")));
        // hidden by /A/B
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/A")));
        // replaced
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/C")));
        // hidden by /A/B
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("/A/B")));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(new ValueKey<string>("/")));
        // hidden by /C
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/A")));
        // replaced
        Finds.Nothing(Find.ByKey(new ValueKey<string>("/A/B")));
        // popped
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("/C")));
    }

    [Fact(DisplayName = "Pushing opaque Route does not rebuild routes below")]
    public void PushingOpaqueRouteDoesNotRebuildRoutesBelow()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/45797.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Key bottomRoute = new UniqueKey();
        Key topRoute = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                pageTransitionsTheme: new PageTransitionsTheme(builders: new Dictionary<TargetPlatform,
                    PageTransitionsBuilder>
            {
                [TargetPlatform.Android] = new FadeUpwardsPageTransitionsBuilder(),
            })),
            navigatorKey: navigator,
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new StatefulTestWidget(key: bottomRoute),
                ["/a"] = (BuildContext context) => new StatefulTestWidget(key: topRoute),
            }));
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottomRoute)).RebuildCount);

        navigator.CurrentState!.PushNamed("/a");
        tester.PumpAndSettle();

        // Bottom route is offstage and did not rebuild.
        Finds.Nothing(Find.ByKey(bottomRoute));
        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(bottomRoute, skipOffstage: false)).RebuildCount);

        Assert.Equal(1, tester.State<StatefulTestState>(Find.ByKey(topRoute)).RebuildCount);
    }

    [Fact(DisplayName = "initial routes below opaque route are offstage")]
    public void InitialRoutesBelowOpaqueRouteAreOffstage()
    {
        using var tester = new FrameworkDartTester();
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: testKey,
            initialRoute: "/a/b",
            onGenerateRoute: s => new MaterialPageRoute<object?>(
                builder: c => new Text($"+{s.Name}+"),
                settings: s))));

        Finds.Nothing(Find.Text("+/+"));
        Finds.OneWidget(Find.Text("+/+", skipOffstage: false));
        Finds.Nothing(Find.Text("+/a+"));
        Finds.OneWidget(Find.Text("+/a+", skipOffstage: false));
        Finds.OneWidget(Find.Text("+/a/b+"));

        testKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("+/+"));
        Finds.OneWidget(Find.Text("+/+", skipOffstage: false));
        Finds.OneWidget(Find.Text("+/a+"));
        Finds.Nothing(Find.Text("+/a/b+"));

        testKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("+/+"));
        Finds.Nothing(Find.Text("+/a+"));
        Finds.Nothing(Find.Text("+/a/b+"));
    }

    [Fact(DisplayName = "Can provide custom onGenerateInitialRoutes")]
    public void CanProvideCustomOnGenerateInitialRoutes()
    {
        using var tester = new FrameworkDartTester();
        bool onGenerateInitialRoutesCalled = false;
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: testKey,
            initialRoute: "Hello World",
            onGenerateInitialRoutes: (navigator, initialRoute) =>
            {
                onGenerateInitialRoutesCalled = true;
                List<Route> result = [];
                foreach (string route in initialRoute.Split(" "))
                {
                    result.Add(new MaterialPageRoute<object?>(builder: context => new Text(route)));
                }
                return result;
            })));

        Assert.True(onGenerateInitialRoutesCalled);
        Finds.Nothing(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("World"));

        testKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Hello"));
        Finds.Nothing(Find.Text("World"));
    }

    [Fact(DisplayName = "Navigator.of able to handle input context is a navigator context")]
    public void NavigatorOfAbleToHandleInputContextIsANavigatorContext()
    {
        using var tester = new FrameworkDartTester();
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: testKey, home: new Text("home")));

        NavigatorState state = Navigator.Of(testKey.CurrentContext!);
        Assert.Equal(testKey.CurrentState, state);
    }

    [Fact(DisplayName = "Navigator.of able to handle input context is a navigator context - root navigator")]
    public void NavigatorOfAbleToHandleInputContextIsANavigatorContextRootNavigator()
    {
        using var tester = new FrameworkDartTester();
        var root = new LabeledGlobalKey<NavigatorState>(null);
        var sub = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: root,
            home: new Navigator(
                key: sub,
                onGenerateRoute: settings => new MaterialPageRoute<object?>(
                    settings: settings,
                    builder: context => new Text("dummy")))));

        NavigatorState state = Navigator.Of(sub.CurrentContext!, rootNavigator: true);
        Assert.Equal(root.CurrentState, state);
    }

    [DebugOnlyFact(DisplayName = "Navigator.maybeOf throws when there is no navigator")]
    public void NavigatorMaybeOfThrowsWhenThereIsNoNavigator()
    {
        using var tester = new FrameworkDartTester();
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new SizedBox(key: testKey));

        Assert.ThrowsAny<FlutterError>(() => Navigator.Of(testKey.CurrentContext!));
    }

    [Fact(DisplayName = "Navigator.maybeOf works when there is no navigator")]
    public void NavigatorMaybeOfWorksWhenThereIsNoNavigator()
    {
        using var tester = new FrameworkDartTester();
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new SizedBox(key: testKey));

        NavigatorState? state = Navigator.MaybeOf(testKey.CurrentContext!);
        Assert.Null(state);
    }

    [Fact(DisplayName = "Navigator.maybeOf able to handle input context is a navigator context")]
    public void NavigatorMaybeOfAbleToHandleInputContextIsANavigatorContext()
    {
        using var tester = new FrameworkDartTester();
        var testKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: testKey, home: new Text("home")));

        NavigatorState? state = Navigator.MaybeOf(testKey.CurrentContext!);
        Assert.NotNull(state);
        Assert.Equal(testKey.CurrentState, state);
    }

    [Fact(DisplayName = "Navigator.maybeOf able to handle input context is a navigator context - root navigator")]
    public void NavigatorMaybeOfAbleToHandleInputContextIsANavigatorContextRootNavigator()
    {
        using var tester = new FrameworkDartTester();
        var root = new LabeledGlobalKey<NavigatorState>(null);
        var sub = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: root,
            home: new Navigator(
                key: sub,
                onGenerateRoute: settings => new MaterialPageRoute<object?>(
                    settings: settings,
                    builder: context => new Text("dummy")))));

        NavigatorState? state = Navigator.MaybeOf(sub.CurrentContext!, rootNavigator: true);
        Assert.NotNull(state);
        Assert.Equal(root.CurrentState, state);
    }

    [Fact(DisplayName = "pushAndRemove until animates the push")]
    public void PushAndRemoveUntilAnimatesThePush()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/25080.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        var observer = new TransitionDurationObserver();
        Dictionary<string, MaterialPageRoute<object?>> routeNameToContext =
            new Dictionary<string, MaterialPageRoute<object?>>();

        tester.PumpWidget(new TestDependencies(child: new Navigator(
            key: navigator,
            observers: [observer],
            initialRoute: "root",
            onGenerateRoute: settings => new MaterialPageRoute<object?>(
                settings: settings,
                builder: context =>
                {
                    routeNameToContext[settings.Name!] = (MaterialPageRoute<object?>)ModalRoute.Of(context)!;
                    return new Text($"Route: {settings.Name}");
                }))));

        Finds.OneWidget(Find.Text("Route: root"));

        navigator.CurrentState!.PushNamed("1");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Route: 1"));

        navigator.CurrentState!.PushNamed("2");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Route: 2"));

        navigator.CurrentState!.PushNamed("3");
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Route: 3"));
        Finds.OneWidget(Find.Text("Route: 2", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: root", skipOffstage: false));

        navigator.CurrentState!.PushNamedAndRemoveUntil("4", route => route.IsFirst);
        tester.Pump();

        Finds.OneWidget(Find.Text("Route: 3"));
        Finds.OneWidget(Find.Text("Route: 4"));
        Animation<double> route4Entry = routeNameToContext["4"]!.Animation!;
        Assert.Equal(0.0, route4Entry.Value);
        // Entry animation has not started.
        TimeSpan kFourTenthsOfTheTransitionDuration = (observer.TransitionDuration * 2) / 5;
        tester.Pump(kFourTenthsOfTheTransitionDuration);
        Finds.OneWidget(Find.Text("Route: 3"));
        Finds.OneWidget(Find.Text("Route: 4"));
        Assert.Equal(0.4, route4Entry.Value, 1e-10);

        tester.Pump(kFourTenthsOfTheTransitionDuration);
        Finds.OneWidget(Find.Text("Route: 3"));
        Finds.OneWidget(Find.Text("Route: 4"));
        Assert.Equal(0.8, route4Entry.Value, 1e-10);
        Finds.OneWidget(Find.Text("Route: 2", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: root", skipOffstage: false));

        // When we hit 1.0 all but root and current have been removed.
        tester.Pump(kFourTenthsOfTheTransitionDuration);
        Finds.Nothing(Find.Text("Route: 3", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: 4"));
        Assert.Equal(1.0, route4Entry.Value);
        Finds.Nothing(Find.Text("Route: 2", skipOffstage: false));
        Finds.Nothing(Find.Text("Route: 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Route: root", skipOffstage: false));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Route: root"));
        Finds.Nothing(Find.Text("Route: 4", skipOffstage: false));
    }

    [Fact(DisplayName = "Wrapping TickerMode can turn off ticking in routes")]
    public void WrappingTickerModeCanTurnOffTickingInRoutes()
    {
        using var tester = new FrameworkDartTester();
        int tickCount = 0;
        Widget WidgetUnderTest(bool enabled)
        {
            return new TickerMode(
                enabled: enabled,
                child: new TestDependencies(child: new Navigator(
                    initialRoute: "root",
                    onGenerateRoute: settings => new MaterialPageRoute<object?>(
                        settings: settings,
                        builder: context => new TickingWidget(onTick: () => tickCount++)))));
        }

        tester.PumpWidget(WidgetUnderTest(enabled: false));
        Assert.Equal(0, tickCount);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, tickCount);

        tester.PumpWidget(WidgetUnderTest(enabled: true));
        Assert.Equal(0, tickCount);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(4, tickCount);
    }

    [Fact(DisplayName = "Route announce correctly for first route and last route")]
    public void RouteAnnounceCorrectlyForFirstRouteAndLastRoute()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/57133.
        Route? previousOfFirst = new NotAnnounced();
        Route? nextOfFirst = new NotAnnounced();
        Route? popNextOfFirst = new NotAnnounced();
        Route? firstRoute = null;

        Route? previousOfSecond = new NotAnnounced();
        Route? nextOfSecond = new NotAnnounced();
        Route? popNextOfSecond = new NotAnnounced();
        Route? secondRoute = null;

        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            initialRoute: "/second",
            onGenerateRoute: settings =>
            {
                if (settings.Name == "/")
                {
                    firstRoute = new RouteAnnouncementSpy(
                        onDidChangeNext: next => nextOfFirst = next,
                        onDidChangePrevious: previous => previousOfFirst = previous,
                        onDidPopNext: next => popNextOfFirst = next,
                        settings: settings);
                    return firstRoute;
                }
                secondRoute = new RouteAnnouncementSpy(
                    onDidChangeNext: next => nextOfSecond = next,
                    onDidChangePrevious: previous => previousOfSecond = previous,
                    onDidPopNext: next => popNextOfSecond = next,
                    settings: settings);
                return secondRoute;
            }));
        tester.PumpAndSettle();

        Assert.Null(previousOfFirst);
        Assert.Equal(secondRoute, nextOfFirst);
        Assert.IsAssignableFrom<NotAnnounced>(popNextOfFirst);

        Assert.Equal(firstRoute, previousOfSecond);
        Assert.Null(nextOfSecond);
        Assert.IsAssignableFrom<NotAnnounced>(popNextOfSecond);

        navigator.CurrentState!.Pop();
        Assert.Equal(secondRoute, popNextOfFirst);
    }

    [Fact(DisplayName = "hero controller scope works")]
    public void HeroControllerScopeWorks()
    {
        using var tester = new FrameworkDartTester();
        var top = new LabeledGlobalKey<NavigatorState>(null);
        var sub = new LabeledGlobalKey<NavigatorState>(null);

        List<NavigatorObservation> observations = [];
        var spy = new HeroControllerSpy();
        spy.OnPushed = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didPush"));
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(new HeroControllerScope(
            controller: spy,
            child: new TestDependencies(child: new Navigator(
                key: top,
                initialRoute: "top1",
                onGenerateRoute: s => new MaterialPageRoute<object?>(
                    builder: c => new Navigator(
                        key: sub,
                        initialRoute: "sub1",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s)),
                    settings: s)))));
        // It should only observe the top navigator.
        Assert.Equal(1, observations.Count);
        Assert.Equal("top1", observations[0].Current);
        Assert.Null(observations[0].Previous);

        sub.CurrentState!.Push(new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "sub2"),
            builder: context => new Text("sub2")));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("sub2"));
        // It should not record sub navigator.
        Assert.Equal(1, observations.Count);

        top.CurrentState!.Push(new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "top2"),
            builder: context => new Text("top2")));
        tester.PumpAndSettle();
        Assert.Equal(2, observations.Count);
        Assert.Equal("top2", observations[1].Current);
        Assert.Equal("top1", observations[1].Previous);
    }

    [Fact(DisplayName = "hero controller can correctly transfer subscription - replacing navigator")]
    public void HeroControllerCanCorrectlyTransferSubscriptionReplacingNavigator()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<NavigatorState>(null);
        var key2 = new LabeledGlobalKey<NavigatorState>(null);

        List<NavigatorObservation> observations = [];
        var spy = new HeroControllerSpy();
        spy.OnPushed = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didPush"));
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(new HeroControllerScope(
            controller: spy,
            child: new TestDependencies(child: new Navigator(
                key: key1,
                initialRoute: "navigator1",
                onGenerateRoute: s => new MaterialPageRoute<object?>(builder: c => new Placeholder(), settings: s)))));
        // Transfer the subscription to another navigator
        tester.PumpWidget(new HeroControllerScope(
            controller: spy,
            child: new TestDependencies(child: new Navigator(
                key: key2,
                initialRoute: "navigator2",
                onGenerateRoute: s => new MaterialPageRoute<object?>(builder: c => new Placeholder(), settings: s)))));
        observations.Clear();

        key2.CurrentState!.Push(new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "new route"),
            builder: context => new Text("new route")));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("new route"));
        // It should record from the new navigator.
        Assert.Equal(1, observations.Count);
        Assert.Equal("new route", observations[0].Current);
        Assert.Equal("navigator2", observations[0].Previous);
    }

    [Fact(DisplayName = "hero controller can correctly transfer subscription - swapping navigator")]
    public void HeroControllerCanCorrectlyTransferSubscriptionSwappingNavigator()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<NavigatorState>(null);
        var key2 = new LabeledGlobalKey<NavigatorState>(null);

        List<NavigatorObservation> observations1 = [];
        var spy1 = new HeroControllerSpy();
        spy1.OnPushed = (route, previousRoute) => observations1.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didPush"));
        tester.AddTearDown(() => spy1.Dispose());
        List<NavigatorObservation> observations2 = [];
        var spy2 = new HeroControllerSpy();
        spy2.OnPushed = (route, previousRoute) => observations2.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "didPush"));
        tester.AddTearDown(() => spy2.Dispose());

        tester.PumpWidget(new TestDependencies(child: new Stack(
            children:
            [
                new HeroControllerScope(
                    controller: spy1,
                    child: new Navigator(
                        key: key1,
                        initialRoute: "navigator1",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s))),
                new HeroControllerScope(
                    controller: spy2,
                    child: new Navigator(
                        key: key2,
                        initialRoute: "navigator2",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s))),
            ])));
        Assert.Equal(1, observations1.Count);
        Assert.Equal("navigator1", observations1[0].Current);
        Assert.Null(observations1[0].Previous);
        Assert.Equal(1, observations2.Count);
        Assert.Equal("navigator2", observations2[0].Current);
        Assert.Null(observations2[0].Previous);

        // Swaps the spies.
        tester.PumpWidget(new TestDependencies(child: new Stack(
            children:
            [
                new HeroControllerScope(
                    controller: spy2,
                    child: new Navigator(
                        key: key1,
                        initialRoute: "navigator1",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s))),
                new HeroControllerScope(
                    controller: spy1,
                    child: new Navigator(
                        key: key2,
                        initialRoute: "navigator2",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s))),
            ])));

        // Pushes a route to navigator2.
        key2.CurrentState!.Push(new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "new route2"),
            builder: context => new Text("new route2")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("new route2"));
        // The spy1 should record the push in navigator2.
        Assert.Equal(2, observations1.Count);
        Assert.Equal("new route2", observations1[1].Current);
        Assert.Equal("navigator2", observations1[1].Previous);
        // The spy2 should not record anything.
        Assert.Equal(1, observations2.Count);

        // Pushes a route to navigator1
        key1.CurrentState!.Push(new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "new route1"),
            builder: context => new Text("new route1")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("new route1"));
        // The spy1 should not record anything.
        Assert.Equal(2, observations1.Count);
        // The spy2 should record the push in navigator1.
        Assert.Equal(2, observations2.Count);
        Assert.Equal("new route1", observations2[1].Current);
        Assert.Equal("navigator1", observations2[1].Previous);
    }

    [DebugOnlyFact(DisplayName = "hero controller subscribes to multiple navigators does throw")]
    public void HeroControllerSubscribesToMultipleNavigatorsDoesThrow()
    {
        using var tester = new FrameworkDartTester();
        var spy = new HeroControllerSpy();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(new HeroControllerScope(
            controller: spy,
            child: new TestDependencies(child: new Stack(
                children:
                [
                    new Navigator(
                        initialRoute: "navigator1",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s)),
                    new Navigator(
                        initialRoute: "navigator2",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s)),
                ]))));
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "hero controller throws has correct error message")]
    public void HeroControllerThrowsHasCorrectErrorMessage()
    {
        using var tester = new FrameworkDartTester();
        var spy = new HeroControllerSpy();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(new HeroControllerScope(
            controller: spy,
            child: new TestDependencies(child: new Stack(
                children:
                [
                    new Navigator(
                        initialRoute: "navigator1",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s)),
                    new Navigator(
                        initialRoute: "navigator2",
                        onGenerateRoute: s => new MaterialPageRoute<object?>(
                            builder: c => new Placeholder(),
                            settings: s)),
                ]))));

        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "FlutterError\n"
                + "   A HeroController can not be shared by multiple Navigators. The\n"
                + "   Navigators that share the same HeroController are:\n"
                + "   - NavigatorState#00000(tickers: tracking 1 ticker)\n"
                + "   - NavigatorState#00000(tickers: tracking 1 ticker)\n"
                + "   Please create a HeroControllerScope for each Navigator or use a\n"
                + "   HeroControllerScope.none to prevent subtree from receiving a\n"
                + "   HeroController.\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    private static Widget BuildNavigator(
        FlutterView view,
        IReadOnlyList<Page> pages,
        PopPageCallback onPopPage,
        GlobalKey<NavigatorState>? key = null,
        TransitionDelegate? transitionDelegate = null,
        IReadOnlyList<NavigatorObserver>? observers = null)
    {
        observers ??= [];
        return new MediaQuery(
            data: MediaQueryData.FromView(view),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new TestDependencies(child: new Navigator(
                    key: key,
                    pages: pages,
                    onPopPage: onPopPage,
                    observers: observers,
                    transitionDelegate: transitionDelegate ?? new DefaultTransitionDelegate()))));
    }

    [Fact(DisplayName = "Page api can initialize with pages list")]
    public void CanInitializeWithPagesList()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];

        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Finds.OneWidget(Find.Text("third"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("third"));
        Finds.OneWidget(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));

        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("third"));
        Finds.Nothing(Find.Text("second"));
        Finds.OneWidget(Find.Text("initial"));
    }

    [Fact(DisplayName = "Page api can handle duplicate page key if update before transition finishes")]
    public void CanHandleDuplicatePageKeyIfUpdateBeforeTransitionFinishes()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/97363.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages1 = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        List<TestPage> myPages2 = [new TestPage(key: new ValueKey<string>("2"), name: "second")];

        bool OnPopPage(Route route, object? result) => false;

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages1, onPopPage: OnPopPage, key: navigator));
        tester.Pump();
        Finds.OneWidget(Find.Text("initial"));
        // Update multiple times without waiting for pop to finish to leave
        // multiple popping route entries in route stack with the same page key.
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages2, onPopPage: OnPopPage, key: navigator));
        tester.Pump();
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages1, onPopPage: OnPopPage, key: navigator));
        tester.Pump();
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages2, onPopPage: OnPopPage, key: navigator));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("second"));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Page api throw if onPopPage callback is not provided")]
    public void ThrowIfOnPopPageCallbackIsNotProvided()
    {
        using var tester = new FrameworkDartTester();
        List<TestPage> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];

        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new TestDependencies(child: new Navigator(pages: myPages)))));

        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "FlutterError\n"
                + "   Either onDidRemovePage or onPopPage must be provided to use the\n"
                + "   Navigator.pages API but not both.\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "Page api throw if page list is empty")]
    public void ThrowIfPageListIsEmpty()
    {
        using var tester = new FrameworkDartTester();
        List<TestPage> myPages = [];
        FlutterExceptionHandler? originalOnError = FlutterError.OnError;
        FlutterErrorDetails? firstError = null;
        FlutterError.OnError = detail =>
        {
            // We only care about the first error;
            firstError ??= detail;
        };
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new TestDependencies(child: new Navigator(pages: myPages)))));
        FlutterError.OnError = originalOnError;
        Assert.Equal(
            "The Navigator.pages must not be empty to use the Navigator.pages API",
            firstError!.Exception.ToString()!);
    }

    [Fact(DisplayName = "Page api Can pop route with local history entries using page api")]
    public void CanPopRouteWithLocalHistoryEntriesUsingPageApi()
    {
        using var tester = new FrameworkDartTester();
        List<Page> myPages =
        [
            new MaterialPage<object?>(child: new Text("page1")),
            new MaterialPage<object?>(child: new Text("page2")),
        ];
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Navigator(pages: myPages, onPopPage: (_, _) => false))));
        Finds.OneWidget(Find.Text("page2"));
        ModalRoute route = ModalRoute.Of(tester.Element(Find.Text("page2")))!;
        bool entryRemoved = false;
        route.AddLocalHistoryEntry(new LocalHistoryEntry(onRemove: () => entryRemoved = true));
        Assert.True(route.WillHandlePopInternally);

        myPages = [new MaterialPage<object?>(child: new Text("page1"))];

        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Navigator(pages: myPages, onPopPage: (_, _) => false))));
        Finds.OneWidget(Find.Text("page1"));
        Assert.True(entryRemoved);
    }

    [Fact(DisplayName = "Page api ModalRoute must comply with willHandlePopInternally when there is a PopScope")]
    public void ModalRouteMustComplyWithWillHandlePopInternallyWhenThereIsAPopScope()
    {
        using var tester = new FrameworkDartTester();
        List<Page> myPages =
        [
            new MaterialPage<object?>(child: new Text("page1")),
            new MaterialPage<object?>(child: new PopScope<object?>(canPop: false, child: new Text("page2"))),
        ];
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Navigator(pages: myPages, onPopPage: (_, _) => false))));
        ModalRoute route = ModalRoute.Of(tester.Element(Find.Text("page2")))!;
        // PopScope only prevents user trigger action, e.g. Navigator.maybePop.
        // The page can still be popped by the system if it needs to.
        Assert.False(route.WillHandlePopInternally);
        Assert.True(route.DidPop(null));
    }

    [Fact(DisplayName = "Page api can push and pop pages using page api")]
    public void CanPushAndPopPagesUsingPageApi()
    {
        using var tester = new FrameworkDartTester();
        Animation<double> secondaryAnimationOfRouteOne = null!;
        Animation<double> primaryAnimationOfRouteOne = null!;
        Animation<double>? secondaryAnimationOfRouteTwo = null;
        Animation<double>? primaryAnimationOfRouteTwo = null;
        Animation<double> secondaryAnimationOfRouteThree = null!;
        Animation<double> primaryAnimationOfRouteThree = null!;
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> myPages =
        [
            new BuilderPage(
                key: new ValueKey<string>("1"),
                name: "initial",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteOne = secondaryAnimation;
                    primaryAnimationOfRouteOne = animation;
                    return new Text("initial");
                }),
        ];

        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Finds.OneWidget(Find.Text("initial"));

        myPages =
        [
            new BuilderPage(
                key: new ValueKey<string>("1"),
                name: "initial",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteOne = secondaryAnimation;
                    primaryAnimationOfRouteOne = animation;
                    return new Text("initial");
                }),
            new BuilderPage(
                key: new ValueKey<string>("2"),
                name: "second",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteTwo = secondaryAnimation;
                    primaryAnimationOfRouteTwo = animation;
                    return new Text("second");
                }),
            new BuilderPage(
                key: new ValueKey<string>("3"),
                name: "third",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteThree = secondaryAnimation;
                    primaryAnimationOfRouteThree = animation;
                    return new Text("third");
                }),
        ];

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // The third page is transitioning, and the secondary animation of first
        // page should chain with the third page. The animation of second page
        // won't start until the third page finishes transition.
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Null(secondaryAnimationOfRouteTwo);
        Assert.Null(primaryAnimationOfRouteTwo);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(AnimationStatus.Forward, primaryAnimationOfRouteThree.Status);

        tester.Pump(TimeSpan.FromMilliseconds(30));
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Null(secondaryAnimationOfRouteTwo);
        Assert.Null(primaryAnimationOfRouteTwo);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(0.1, primaryAnimationOfRouteThree.Value);
        tester.PumpAndSettle();
        // After transition finishes, the routes' animations are correctly chained.
        Assert.Equal(primaryAnimationOfRouteTwo!.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteTwo!.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo!.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Finds.OneWidget(Find.Text("third"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));
        // Starts pops the pages using page api and verify the animations chain
        // correctly.
        myPages =
        [
            new BuilderPage(
                key: new ValueKey<string>("1"),
                name: "initial",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteOne = secondaryAnimation;
                    primaryAnimationOfRouteOne = animation;
                    return new Text("initial");
                }),
            new BuilderPage(
                key: new ValueKey<string>("2"),
                name: "second",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteTwo = secondaryAnimation;
                    primaryAnimationOfRouteTwo = animation;
                    return new Text("second");
                }),
        ];

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.Pump(TimeSpan.FromMilliseconds(30));
        Assert.Equal(primaryAnimationOfRouteTwo!.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteTwo!.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo!.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(0.9, primaryAnimationOfRouteThree.Value);
        tester.PumpAndSettle();
        Assert.Equal(primaryAnimationOfRouteTwo!.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteTwo!.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo!.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(AnimationStatus.Dismissed, primaryAnimationOfRouteThree.Status);
    }

    [Fact(DisplayName = "Page api can modify routes history and secondary animation still works")]
    public void CanModifyRoutesHistoryAndSecondaryAnimationStillWorks()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Animation<double> secondaryAnimationOfRouteOne = null!;
        Animation<double> primaryAnimationOfRouteOne = null!;
        Animation<double> secondaryAnimationOfRouteTwo = null!;
        Animation<double> primaryAnimationOfRouteTwo = null!;
        Animation<double> secondaryAnimationOfRouteThree = null!;
        Animation<double> primaryAnimationOfRouteThree = null!;
        List<Page> myPages =
        [
            new BuilderPage(
                key: new ValueKey<string>("1"),
                name: "initial",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteOne = secondaryAnimation;
                    primaryAnimationOfRouteOne = animation;
                    return new Text("initial");
                }),
            new BuilderPage(
                key: new ValueKey<string>("2"),
                name: "second",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteTwo = secondaryAnimation;
                    primaryAnimationOfRouteTwo = animation;
                    return new Text("second");
                }),
            new BuilderPage(
                key: new ValueKey<string>("3"),
                name: "third",
                pageBuilder: (_, animation, secondaryAnimation) =>
                {
                    secondaryAnimationOfRouteThree = secondaryAnimation;
                    primaryAnimationOfRouteThree = animation;
                    return new Text("third");
                }),
        ];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Finds.OneWidget(Find.Text("third"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteOne.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);
        Assert.Equal(primaryAnimationOfRouteThree.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteThree.Status);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);

        myPages = myPages.AsEnumerable().Reverse().ToList();
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // Reversed routes are still chained up correctly.
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteThree.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Assert.Equal(primaryAnimationOfRouteOne.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteOne.Status);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteOne.Status);

        navigator.CurrentState!.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(30));
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteThree.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Assert.Equal(primaryAnimationOfRouteOne.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteOne.Status);
        Assert.Equal(0.9, primaryAnimationOfRouteOne.Value);
        tester.PumpAndSettle();
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteThree.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Assert.Equal(primaryAnimationOfRouteOne.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteTwo.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteOne.Status);
        Assert.Equal(AnimationStatus.Dismissed, primaryAnimationOfRouteOne.Status);

        navigator.CurrentState!.Pop();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(30));
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteThree.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Assert.Equal(primaryAnimationOfRouteOne.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(0.9, primaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteOne.Status);
        Assert.Equal(AnimationStatus.Dismissed, primaryAnimationOfRouteOne.Status);
        tester.PumpAndSettle();
        Assert.Equal(primaryAnimationOfRouteTwo.Value, secondaryAnimationOfRouteThree.Value);
        Assert.Equal(AnimationStatus.Completed, primaryAnimationOfRouteThree.Status);
        Assert.Equal(primaryAnimationOfRouteOne.Value, secondaryAnimationOfRouteTwo.Value);
        Assert.Equal(AnimationStatus.Dismissed, primaryAnimationOfRouteTwo.Status);
        Assert.Equal(AnimationStatus.Dismissed, secondaryAnimationOfRouteOne.Status);
        Assert.Equal(AnimationStatus.Dismissed, primaryAnimationOfRouteOne.Status);
    }

    [Fact(DisplayName = "Page api Pop no animation page does not crash")]
    public void PopNoAnimationPageDoesNotCrash()
    {
        using var tester = new FrameworkDartTester();
        // Regression Test for https://github.com/flutter/flutter/issues/86604.
        Widget BuildNavigator(bool secondPage)
        {
            return new TestDependencies(child: new Navigator(
                pages:
                [
                    new ZeroTransitionPage(allowSnapshotting: false, child: new Text("page1")),
                    .. secondPage ? (ZeroTransitionPage[])[new ZeroTransitionPage(
                        allowSnapshotting: false,
                        child: new Text("page2"))] : [],
                ],
                onPopPage: (route, result) => false));
        }

        tester.PumpWidget(BuildNavigator(true));
        Finds.OneWidget(Find.Text("page2"));

        tester.PumpWidget(BuildNavigator(false));
        Finds.OneWidget(Find.Text("page1"));
    }

    [Fact(DisplayName = "Page api Adds multiple pages won't suddenly jump before top most page finishes pushing")]
    public void AddsMultiplePagesWontSuddenlyJumpBeforeTopMostPageFinishesPushing()
    {
        using var tester = new FrameworkDartTester();
        // Regression Test for https://github.com/flutter/flutter/issues/156033.
        List<Page> pages = [new MaterialPage<object?>(key: new UniqueKey(), child: new Text("home"))];
        var key = new LabeledGlobalKey<NavigatorState>(null);
        Widget BuildNavigator()
        {
            return new TestDependencies(child: new Navigator(key: key, pages: pages, onDidRemovePage: page => { }));
        }

        tester.PumpWidget(BuildNavigator());
        Finds.OneWidget(Find.Text("home"));

        pages =
        [
            .. pages,
            new MaterialPage<object?>(key: new UniqueKey(), child: new Text("child1")),
            new MaterialPage<object?>(key: new UniqueKey(), child: new Text("child2")),
        ];

        tester.PumpWidget(BuildNavigator());
        Finds.OneWidget(Find.Text("home"));
        // child 1 should not be created yet because the top-most route is
        // still in transition.
        Finds.Nothing(Find.Text("child1"));
        Finds.OneWidget(Find.Text("child2"));

        tester.Pump(TimeSpan.FromMilliseconds(150));
        Finds.OneWidget(Find.Text("home"));
        Finds.Nothing(Find.Text("child1"));
        Finds.OneWidget(Find.Text("child2"));

        tester.PumpAndSettle();

        // Ensure child1 is indeed in the navigator.
        key.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("home"));
        Finds.OneWidget(Find.Text("child1"));
        Finds.Nothing(Find.Text("child2"));

        key.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("home"));
        Finds.Nothing(Find.Text("child1"));
    }

    [Fact(DisplayName = "Page api can work with pageless route")]
    public void CanWorkWithPagelessRoute()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];

        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Finds.OneWidget(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));
        // Pushes two pageless routes to second page route
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless1")));
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless2")));
        tester.PumpAndSettle();
        // Now the history should look like
        // [initial, second, second-pageless1, second-pageless2].
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.OneWidget(Find.Text("second-pageless2"));

        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Finds.OneWidget(Find.Text("third"));

        // Pushes one pageless routes to third page route
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("third-pageless1")));
        tester.PumpAndSettle();
        // Now the history should look like
        // [initial, second, second-pageless1, second-pageless2, third, third-pageless1].
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Finds.Nothing(Find.Text("third"));
        Finds.OneWidget(Find.Text("third-pageless1"));

        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // Swaps the order without any adding or removing should not trigger any
        // transition. The routes should update without a pumpAndSettle
        // Now the history should look like
        // [initial, third, third-pageless1, second, second-pageless1, second-pageless2].
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("third"));
        Finds.Nothing(Find.Text("third-pageless1"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.OneWidget(Find.Text("second-pageless2"));
        // Pops the route one by one to make sure the order is correct.
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("third"));
        Finds.Nothing(Find.Text("third-pageless1"));
        Finds.Nothing(Find.Text("second"));
        Finds.OneWidget(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Assert.Equal(3, myPages.Count);
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("third"));
        Finds.Nothing(Find.Text("third-pageless1"));
        Finds.OneWidget(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Assert.Equal(3, myPages.Count);
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("third"));
        Finds.OneWidget(Find.Text("third-pageless1"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Assert.Equal(2, myPages.Count);
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("third"));
        Finds.Nothing(Find.Text("third-pageless1"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Assert.Equal(2, myPages.Count);
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("initial"));
        Finds.Nothing(Find.Text("third"));
        Finds.Nothing(Find.Text("third-pageless1"));
        Finds.Nothing(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
        Finds.Nothing(Find.Text("second-pageless2"));
        Assert.Equal(1, myPages.Count);
    }

    [Fact(DisplayName = "Page api complex case 1")]
    public void ComplexCase1()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        // Add initial page route with one pageless route.
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        bool initialPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text(
            "initial-pageless1"))).Then(_ => initialPageless1Completed = true);
        tester.PumpAndSettle();

        // Pushes second page route with two pageless routes.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.PumpAndSettle();
        bool secondPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless1")))
            .Then(
            _ => secondPageless1Completed = true);
        tester.PumpAndSettle();
        bool secondPageless2Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless2")))
            .Then(
            _ => secondPageless2Completed = true);
        tester.PumpAndSettle();

        // Pushes third page route with one pageless route.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.PumpAndSettle();
        bool thirdPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("third-pageless1")))
            .Then(
            _ => thirdPageless1Completed = true);
        tester.PumpAndSettle();

        // Nothing has been popped.
        Assert.False(initialPageless1Completed);
        Assert.False(secondPageless1Completed);
        Assert.False(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        // Switches order and removes the initial page route.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // The pageless route of initial page route should be completed.
        Assert.True(initialPageless1Completed);
        Assert.False(secondPageless1Completed);
        Assert.False(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        myPages = [new TestPage(key: new ValueKey<string>("3"), name: "third")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.PumpAndSettle();
        Assert.True(secondPageless1Completed);
        Assert.True(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        myPages = [new TestPage(key: new ValueKey<string>("4"), name: "forth")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Assert.True(thirdPageless1Completed);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("forth"));
    }

    [Fact(DisplayName = "Page api Complex case 2")]
    public void ComplexCase2()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];

        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        Finds.OneWidget(Find.Text("second"));
        Finds.Nothing(Find.Text("initial"));
        // Push pageless route to second page route
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless1")));

        tester.PumpAndSettle();
        // Now the history should look like [initial, second, second-pageless1].
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("second"));
        Finds.OneWidget(Find.Text("second-pageless1"));
        Assert.Equal(2, myPages.Count);

        myPages = [new TestPage(key: new ValueKey<string>("2"), name: "second")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        tester.PumpAndSettle();

        // Now the history should look like [second, second-pageless1].
        Finds.Nothing(Find.Text("initial"));
        Finds.Nothing(Find.Text("second"));
        Finds.OneWidget(Find.Text("second-pageless1"));
        Assert.Equal(1, myPages.Count);

        // Pop the pageless route.
        navigator.CurrentState!.Pop();
        tester.PumpAndSettle();
        Assert.Equal(1, myPages.Count);
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("second"));
        Finds.Nothing(Find.Text("second-pageless1"));
    }

    [Fact(DisplayName = "Page api complex case 1 - with always remove transition delegate")]
    public void ComplexCase1WithAlwaysRemoveTransitionDelegate()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        var transitionDelegate = new AlwaysRemoveTransitionDelegate();
        List<TestPage> myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        // Add initial page route with one pageless route.
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        bool initialPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text(
            "initial-pageless1"))).Then(_ => initialPageless1Completed = true);
        tester.PumpAndSettle();

        // Pushes second page route with two pageless routes.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        bool secondPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless1")))
            .Then(
            _ => secondPageless1Completed = true);
        tester.PumpAndSettle();
        bool secondPageless2Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("second-pageless2")))
            .Then(
            _ => secondPageless2Completed = true);
        tester.PumpAndSettle();

        // Pushes third page route with one pageless route.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        bool thirdPageless1Completed = false;
        navigator.CurrentState!.Push(new MaterialPageRoute<object?>(builder: context => new Text("third-pageless1")))
            .Then(
            _ => thirdPageless1Completed = true);
        tester.PumpAndSettle();

        // Nothing has been popped.
        Assert.False(initialPageless1Completed);
        Assert.False(secondPageless1Completed);
        Assert.False(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        // Switches order and removes the initial page route.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        // The pageless route of initial page route should be removed and completed.
        Assert.True(initialPageless1Completed);
        Assert.False(secondPageless1Completed);
        Assert.False(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        myPages = [new TestPage(key: new ValueKey<string>("3"), name: "third")];
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        tester.PumpAndSettle();
        Assert.True(initialPageless1Completed);
        Assert.True(secondPageless1Completed);
        Assert.True(secondPageless2Completed);
        Assert.False(thirdPageless1Completed);

        myPages = [new TestPage(key: new ValueKey<string>("4"), name: "forth")];
        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            transitionDelegate: transitionDelegate));
        tester.Pump();
        Assert.True(initialPageless1Completed);
        Assert.True(secondPageless1Completed);
        Assert.True(secondPageless2Completed);
        Assert.True(thirdPageless1Completed);
        Finds.OneWidget(Find.Text("forth"));
    }

    [Fact(DisplayName = "Page api can repush a page that was previously popped before it has finished popping")]
    public void CanRepushAPageThatWasPreviouslyPoppedBeforeItHasFinishedPopping()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // Pops the second page route.
        myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // Re-push the second page again before it finishes popping.
        myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // It should not crash the app.
        Assert.Null(tester.TakeException());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("second"));
    }

    [Fact(DisplayName = "Page api can update pages before a route has finished popping")]
    public void CanUpdatePagesBeforeARouteHasFinishedPopping()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // Pops the second page route.
        myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // Updates the pages again before second page finishes popping.
        myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));

        // It should not crash the app.
        Assert.Null(tester.TakeException());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("initial"));
    }

    [Fact(DisplayName = "Page api can update pages before a pageless route has finished popping")]
    public void CanUpdatePagesBeforeAPagelessRouteHasFinishedPopping()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/68162.
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "initial"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
        ];
        bool OnPopPage(Route route, object? result)
        {
            myPages.RemoveAll(page => route.Settings == page);
            return route.DidPop(result);
        }

        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // Pushes a pageless route.
        MaterialDialogs.ShowDialog<object?>(
            useRootNavigator: false,
            context: navigator.CurrentContext!,
            builder: context => new Text("dialog"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog"));
        // Pops the pageless route.
        navigator.CurrentState!.Pop();
        // Before the pop finishes, updates the page list.
        myPages = [new TestPage(key: new ValueKey<string>("1"), name: "initial")];
        tester.PumpWidget(BuildNavigator(view: tester.View, pages: myPages, onPopPage: OnPopPage, key: navigator));
        // It should not crash the app.
        Assert.Null(tester.TakeException());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("initial"));
    }

    [Fact(DisplayName = "Page api pages remove and add trigger observer in the right order")]
    public void PagesRemoveAndAddTriggerObserverInTheRightOrder()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        List<TestPage> myPages =
        [
            new TestPage(key: new ValueKey<string>("1"), name: "first"),
            new TestPage(key: new ValueKey<string>("2"), name: "second"),
            new TestPage(key: new ValueKey<string>("3"), name: "third"),
        ];
        List<NavigatorObservation> observations = [];
        var observer = new TestObserver();
        observer.OnPushed = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "push"));
        observer.OnRemoved = (route, previousRoute) => observations.Add(new NavigatorObservation(
            current: route?.Settings.Name,
            previous: previousRoute?.Settings.Name,
            operation: "remove"));
        bool OnPopPage(Route route, object? result) => false;

        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            observers: [observer]));
        myPages =
        [
            new TestPage(key: new ValueKey<string>("4"), name: "forth"),
            new TestPage(key: new ValueKey<string>("5"), name: "fifth"),
        ];

        tester.PumpWidget(BuildNavigator(
            view: tester.View,
            pages: myPages,
            onPopPage: OnPopPage,
            key: navigator,
            observers: [observer]));

        tester.PumpAndSettle();
        Assert.Equal(8, observations.Count);
        // Initial routes are pushed.
        Assert.Equal("push", observations[0].Operation);
        Assert.Equal("first", observations[0].Current);
        Assert.Null(observations[0].Previous);

        Assert.Equal("push", observations[1].Operation);
        Assert.Equal("second", observations[1].Current);
        Assert.Equal("first", observations[1].Previous);

        Assert.Equal("push", observations[2].Operation);
        Assert.Equal("third", observations[2].Current);
        Assert.Equal("second", observations[2].Previous);

        // Pages are updated.
        // New routes are pushed before removing the initial routes.
        Assert.Equal("push", observations[3].Operation);
        Assert.Equal("forth", observations[3].Current);
        Assert.Equal("third", observations[3].Previous);

        Assert.Equal("push", observations[4].Operation);
        Assert.Equal("fifth", observations[4].Current);
        Assert.Equal("forth", observations[4].Previous);

        // Initial routes are removed.
        Assert.Equal("remove", observations[5].Operation);
        Assert.Equal("third", observations[5].Current);
        Assert.Null(observations[5].Previous);

        Assert.Equal("remove", observations[6].Operation);
        Assert.Equal("second", observations[6].Current);
        Assert.Null(observations[6].Previous);

        Assert.Equal("remove", observations[7].Operation);
        Assert.Equal("first", observations[7].Current);
        Assert.Null(observations[7].Previous);
    }

    [Fact(DisplayName = "Can reuse NavigatorObserver in rebuilt tree")]
    public void CanReuseNavigatorObserverInRebuiltTree()
    {
        using var tester = new FrameworkDartTester();
        var observer = new NavigatorObserver();
        Widget Build(Key? key = null)
        {
            return new TestDependencies(child: new Navigator(
                key: key,
                observers: [observer],
                onGenerateRoute: settings => new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (_, _, _) => new Container())));
        }

        // Test without reinsertion
        tester.PumpWidget(Build());
        tester.PumpWidget(new Container(child: Build()));
        Assert.Equal(tester.State<NavigatorState>(Find.ByType<Navigator>()), observer.Navigator);

        // Clear the tree
        tester.PumpWidget(new Container());
        Assert.Null(observer.Navigator);

        // Test with reinsertion
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(Build(key));
        tester.PumpWidget(new Container(child: Build(key)));
        Assert.Equal(tester.State<NavigatorState>(Find.ByType<Navigator>()), observer.Navigator);
    }

    [Fact(DisplayName = "Navigator requests focus if requestFocus is true")]
    public void NavigatorRequestsFocusIfRequestFocusIsTrue()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<State>(null);
        var innerKey = new LabeledGlobalKey<State>(null);
        Dictionary<string, Widget> routes = new Dictionary<string, Widget>
        {
            ["/"] = new Text("A"),
            ["/second"] = new Text("B", key: innerKey),
        };
        NavigatorState NavigatorOf() => (NavigatorState)navigatorKey.CurrentState!;
        var focusNode = new FocusScopeNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(focusScopeNode: focusNode, child: new Container()),
                new Expanded(child: new MaterialApp(home: new Navigator(
                    key: navigatorKey,
                    onGenerateRoute: settings => new PageRouteBuilder(
                        settings: settings,
                        pageBuilder: (_, _, _) => routes[settings.Name!]!)))),
            ]));
        Assert.True(NavigatorOf().Widget.RequestFocus);
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B", skipOffstage: false));
        Assert.False(focusNode.HasFocus);

        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        NavigatorOf().PushNamed("/second");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("A", skipOffstage: false));
        Finds.OneWidget(Find.Text("B"));
        Assert.False(focusNode.HasFocus);

        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        NavigatorOf().Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B", skipOffstage: false));
        // Pop does not take focus.
        Assert.True(focusNode.HasFocus);

        NavigatorOf().PushReplacementNamed("/second");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("A", skipOffstage: false));
        Finds.OneWidget(Find.Text("B"));
        Assert.False(focusNode.HasFocus);

        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        ModalRoute.Of(innerKey.CurrentContext!)!.AddLocalHistoryEntry(new LocalHistoryEntry());
        tester.PumpAndSettle();
        // addLocalHistoryEntry does not take focus.
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "Navigator does not request focus if requestFocus is false")]
    public void NavigatorDoesNotRequestFocusIfRequestFocusIsFalse()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<State>(null);
        var innerKey = new LabeledGlobalKey<State>(null);
        Dictionary<string, Widget> routes = new Dictionary<string, Widget>
        {
            ["/"] = new Text("A"),
            ["/second"] = new Text("B", key: innerKey),
        };
        NavigatorState NavigatorOf() => (NavigatorState)navigatorKey.CurrentState!;
        var focusNode = new FocusScopeNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(focusScopeNode: focusNode, child: new Container()),
                new Expanded(child: new MaterialApp(home: new Navigator(
                    key: navigatorKey,
                    onGenerateRoute: settings => new PageRouteBuilder(
                        settings: settings,
                        pageBuilder: (_, _, _) => routes[settings.Name!]!),
                    requestFocus: false))),
            ]));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B", skipOffstage: false));
        Assert.False(focusNode.HasFocus);

        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        NavigatorOf().PushNamed("/second");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("A", skipOffstage: false));
        Finds.OneWidget(Find.Text("B"));
        Assert.True(focusNode.HasFocus);

        NavigatorOf().Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B", skipOffstage: false));
        Assert.True(focusNode.HasFocus);

        NavigatorOf().PushReplacementNamed("/second");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("A", skipOffstage: false));
        Finds.OneWidget(Find.Text("B"));
        Assert.True(focusNode.HasFocus);

        ModalRoute.Of(innerKey.CurrentContext!)!.AddLocalHistoryEntry(new LocalHistoryEntry());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "class implementing NavigatorObserver can be used without problems")]
    public void ClassImplementingNavigatorObserverCanBeUsedWithoutProblems()
    {
        using var tester = new FrameworkDartTester();
        var observer = new MockNavigatorObserver();
        Widget Build(Key? key = null)
        {
            return new TestDependencies(child: new Navigator(
                key: key,
                observers: [observer],
                onGenerateRoute: settings => new PageRouteBuilder(
                    settings: settings,
                    pageBuilder: (_, _, _) => new Container())));
        }

        tester.PumpWidget(Build());
        observer.CheckInvocations(["DidPush", "DidChangeTop"]);
        tester.PumpWidget(new Container(child: Build()));
        observer.CheckInvocations(["DidPush", "DidChangeTop"]);
        tester.PumpWidget(new Container());
        observer.CheckInvocations([]);
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(Build(key));
        observer.CheckInvocations(["DidPush", "DidChangeTop"]);
        tester.PumpWidget(new Container(child: Build(key)));
        observer.CheckInvocations([]);
    }

    [Fact(DisplayName = "Navigator doesn't override FocusTraversalPolicy of ancestors")]
    public void NavigatorDoesntOverrideFocusTraversalPolicyOfAncestors()
    {
        using var tester = new FrameworkDartTester();
        FocusTraversalPolicy? policy = null;
        tester.PumpWidget(new TestDependencies(child: new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new Navigator(onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) =>
                {
                    policy = FocusTraversalGroup.Of(context);
                    return new SizedBox();
                })))));
        Assert.IsAssignableFrom<WidgetOrderTraversalPolicy>(policy);
    }

    [Fact(DisplayName = "Navigator inserts ReadingOrderTraversalPolicy if no ancestor has a policy")]
    public void NavigatorInsertsReadingOrderTraversalPolicyIfNoAncestorHasAPolicy()
    {
        using var tester = new FrameworkDartTester();
        FocusTraversalPolicy? policy = null;
        tester.PumpWidget(new TestDependencies(child: new Navigator(onGenerateRoute: settings => new PageRouteBuilder(
            settings: settings,
            pageBuilder: (context, _, _) =>
            {
                policy = FocusTraversalGroup.Of(context);
                return new SizedBox();
            }))));
        Assert.IsAssignableFrom<ReadingOrderTraversalPolicy>(policy);
    }

    [Fact(DisplayName = "RouteSettings.toString when name is not null, should have double quote")]
    public void WhenNameIsNotNullShouldHaveDoubleQuote()
    {
        Assert.Equal("RouteSettings(\"/home\", null)", new RouteSettings(Name: "/home").ToString()!);
    }

    [Fact(DisplayName = "RouteSettings.toString when name is null, should not have double quote")]
    public void WhenNameIsNullShouldNotHaveDoubleQuote()
    {
        Assert.Equal("RouteSettings(none, null)", new RouteSettings().ToString()!);
    }

    private bool? _lastFrameworkHandlesBack;

    private void AndroidPredictiveBackSetUp()
    {
        _lastFrameworkHandlesBack = null;
        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "SystemNavigator.setFrameworkHandlesBack")
            {
                Assert.IsAssignableFrom<bool>(methodCall.Arguments);
                _lastFrameworkHandlesBack = (bool)methodCall.Arguments!;
            }
            return Task.FromResult<object?>(null);
        });
        WidgetsTestUtils.HandlePlatformMessage(
            "flutter/lifecycle",
            new StringCodec().EncodeMessage("AppLifecycleState.resumed"),
            data => { });
    }

    private void AndroidPredictiveBackTearDown()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(null);
    }

    [Theory(DisplayName = "Android Predictive Back a single route is already defaulted to false")]
    [InlineData(TargetPlatform.Android)]
    public void ASingleRouteIsAlreadyDefaultedToFalse(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Text("home"))));

        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back navigating around a single Navigator with .pop")]
    [InlineData(TargetPlatform.Android)]
    public void NavigatingAroundASingleNavigatorWithPop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        tester.PumpWidget(new MaterialApp(
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new LinksPage(
                    title: "Home page",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one"),
                            child: new Text("Go to one")),
                    ]),
                ["/one"] = (BuildContext context) => new LinksPage(
                    title: "Page one",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one/one"),
                            child: new Text("Go to one/one")),
                    ]),
                ["/one/one"] = (BuildContext context) => new LinksPage(title: "Page one - one"),
            }));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one/one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one - one"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back navigating around a single Navigator with system back")]
    [InlineData(TargetPlatform.Android)]
    public void NavigatingAroundASingleNavigatorWithSystemBack(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        tester.PumpWidget(new MaterialApp(
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new LinksPage(
                    title: "Home page",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one"),
                            child: new Text("Go to one")),
                    ]),
                ["/one"] = (BuildContext context) => new LinksPage(
                    title: "Page one",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one/one"),
                            child: new Text("Go to one/one")),
                    ]),
                ["/one/one"] = (BuildContext context) => new LinksPage(title: "Page one - one"),
            }));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one/one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one - one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back a single Navigator with a PopScope that defaults to enabled")]
    [InlineData(TargetPlatform.Android)]
    public void ASingleNavigatorWithAPopScopeThatDefaultsToEnabled(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        bool canPop = true;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new MaterialApp(
                initialRoute: "/",
                routes: new Dictionary<string, WidgetBuilder>
                {
                    ["/"] = (BuildContext context) => new LinksPage(title: "Home page", canPop: canPop),
                });
        }));

        Assert.False(_lastFrameworkHandlesBack);

        setState(() => canPop = false);
        tester.Pump();

        Assert.True(_lastFrameworkHandlesBack);

        setState(() => canPop = true);
        tester.Pump();

        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back a single Navigator with a PopScope that defaults to disabled")]
    [InlineData(TargetPlatform.Android)]
    public void ASingleNavigatorWithAPopScopeThatDefaultsToDisabled(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        bool canPop = false;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new MaterialApp(
                initialRoute: "/",
                routes: new Dictionary<string, WidgetBuilder>
                {
                    ["/"] = (BuildContext context) => new LinksPage(title: "Home page", canPop: canPop),
                });
        }));

        Assert.True(_lastFrameworkHandlesBack);

        setState(() => canPop = true);
        tester.Pump();

        Assert.False(_lastFrameworkHandlesBack);

        setState(() => canPop = false);
        tester.Pump();

        Assert.True(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back navigating around nested Navigators")]
    [InlineData(TargetPlatform.Android, BackType.SystemBack)]
    [InlineData(TargetPlatform.Android, BackType.NavigatorPop)]
    public void NavigatingAroundNestedNavigators(TargetPlatform platform, BackType backType)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        var nestedNav = new LabeledGlobalKey<NavigatorState>(null);
        void GoBack()
        {
            switch (backType)
            {
                case BackType.SystemBack:
                {
                    WidgetsTestUtils.SimulateSystemBack();
                    return;
                }
                case BackType.NavigatorPop:
                {
                    if (nestedNav.CurrentState != null)
                    {
                        if (nestedNav.CurrentState!.Mounted && nestedNav.CurrentState!.CanPop)
                        {
                            nestedNav.CurrentState?.Pop();
                            return;
                        }
                    }
                    nav.CurrentState?.Pop();
                    return;
                }
            }
        }

        tester.PumpWidget(new MaterialApp(
            navigatorKey: nav,
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new LinksPage(
                    title: "Home page",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one"),
                            child: new Text("Go to one")),
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/nested"),
                            child: new Text("Go to nested")),
                    ]),
                ["/one"] = (BuildContext context) => new LinksPage(
                    title: "Page one",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one/one"),
                            child: new Text("Go to one/one")),
                    ]),
                ["/nested"] = (BuildContext context) => new NestedNavigatorsPage(navigatorKey: nestedNav),
            }));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        GoBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to nested"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to nested/one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - page one"));
        Assert.True(_lastFrameworkHandlesBack);

        GoBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.True(_lastFrameworkHandlesBack);

        GoBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back nested Navigators with a nested PopScope")]
    [InlineData(TargetPlatform.Android)]
    public void NestedNavigatorsWithANestedPopScope(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        bool canPop = true;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new MaterialApp(
                initialRoute: "/",
                routes: new Dictionary<string, WidgetBuilder>
                {
                    ["/"] = (BuildContext context) => new LinksPage(
                        title: "Home page",
                        buttons:
                        [
                            new TextButton(
                                onPressed: () => Navigator.Of(context).PushNamed("/one"),
                                child: new Text("Go to one")),
                            new TextButton(
                                onPressed: () => Navigator.Of(context).PushNamed("/nested"),
                                child: new Text("Go to nested")),
                        ]),
                    ["/one"] = (BuildContext context) => new LinksPage(
                        title: "Page one",
                        buttons:
                        [
                            new TextButton(
                                onPressed: () => Navigator.Of(context).PushNamed("/one/one"),
                                child: new Text("Go to one/one")),
                        ]),
                    ["/nested"] = (BuildContext context) => new NestedNavigatorsPage(popScopePageEnabled: canPop),
                });
        }));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to nested"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to nested/popscope"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - PopScope"));
        Assert.True(_lastFrameworkHandlesBack);

        // Going back works because canPop is true.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to nested/popscope"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - PopScope"));
        Assert.True(_lastFrameworkHandlesBack);

        setState(() => canPop = false);
        tester.PumpAndSettle();

        Assert.True(_lastFrameworkHandlesBack);

        // Now going back doesn't work because canPop is false, but it still
        // has no effect on the system navigator due to all of the other routes.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - PopScope"));
        Assert.True(_lastFrameworkHandlesBack);

        setState(() => canPop = true);
        tester.Pump();

        Assert.True(_lastFrameworkHandlesBack);

        // And going back works again after switching canPop back to true.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back Navigator page API starting with one route as usual")]
    [InlineData(TargetPlatform.Android)]
    public void StartingWithOneRouteAsUsual(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        StateSetter builderSetState = null!;
        List<LocalPage> pages = [LocalPage.Home];
        bool CanPop() => pages.Count <= 1;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, setState) =>
        {
            builderSetState = setState;
            return new PopScope<object?>(
                canPop: CanPop(),
                onPopInvokedWithResult: (success, result) =>
                {
                    if (success || pages[^1] == LocalPage.NoPop)
                    {
                        return;
                    }
                    setState(() => pages.TakeAt(^1));
                },
                child: new Navigator(
                    onPopPage: (route, result) =>
                    {
                        if (!route.DidPop(null))
                        {
                            return false;
                        }
                        setState(() => pages.TakeAt(^1));
                        return true;
                    },
                    pages: pages.Select(page =>
                    {
                        switch (page)
                        {
                            case LocalPage.Home:
                            {
                                return new MaterialPage<object?>(child: new LinksPage(
                                    title: "Home page",
                                    buttons:
                                    [
                                        new TextButton(
                                            onPressed: () => setState(() => pages.Add(LocalPage.One)),
                                            child: new Text("Go to _Page.one")),
                                        new TextButton(
                                            onPressed: () => setState(() => pages.Add(LocalPage.NoPop)),
                                            child: new Text("Go to _Page.noPop")),
                                    ]));
                            }
                            case LocalPage.One:
                            {
                                return new MaterialPage<object?>(child: new LinksPage(title: "Page one"));
                            }
                            case LocalPage.NoPop:
                            {
                                return new MaterialPage<object?>(child: new LinksPage(
                                    title: "Cannot pop page",
                                    canPop: false));
                            }
                            default:
                                throw new ArgumentOutOfRangeException(nameof(page));
                        }
                    }).ToList()));
        })));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to _Page.one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Go to _Page.noPop"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Cannot pop page"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Cannot pop page"));
        Assert.True(_lastFrameworkHandlesBack);

        // Circumvent "Cannot pop page" by directly modifying pages.
        builderSetState(() => pages.TakeAt(^1));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName = "Android Predictive Back Navigator page API starting with existing route history")]
    [InlineData(TargetPlatform.Android)]
    public void StartingWithExistingRouteHistory(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        List<LocalPage> pages = [LocalPage.Home, LocalPage.One];
        bool CanPop() => pages.Count <= 1;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context,
            setState) => new PopScope<object?>(
            canPop: CanPop(),
            onPopInvokedWithResult: (success, result) =>
            {
                if (success || pages[^1] == LocalPage.NoPop)
                {
                    return;
                }
                setState(() => pages.TakeAt(^1));
            },
            child: new Navigator(
                onPopPage: (route, result) =>
                {
                    if (!route.DidPop(null))
                    {
                        return false;
                    }
                    setState(() => pages.TakeAt(^1));
                    return true;
                },
                pages: pages.Select(page =>
                {
                    switch (page)
                    {
                        case LocalPage.Home:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(
                                title: "Home page",
                                buttons:
                                [
                                    new TextButton(
                                        onPressed: () => setState(() => pages.Add(LocalPage.One)),
                                        child: new Text("Go to _Page.one")),
                                    new TextButton(
                                        onPressed: () => setState(() => pages.Add(LocalPage.NoPop)),
                                        child: new Text("Go to _Page.noPop")),
                                ]));
                        }
                        case LocalPage.One:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(title: "Page one"));
                        }
                        case LocalPage.NoPop:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(
                                title: "Cannot pop page",
                                canPop: false));
                        }
                        default:
                            throw new ArgumentOutOfRangeException(nameof(page));
                    }
                }).ToList())))));

        Finds.Nothing(Find.Text("Home page"));
        Finds.OneWidget(Find.Text("Page one"));
        Assert.True(_lastFrameworkHandlesBack);

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Finds.Nothing(Find.Text("Page one"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Theory(DisplayName =
        "Android Predictive Back Navigator page API popping a page with canPop true still calls onPopInvoked")]
    [InlineData(TargetPlatform.Android)]
    public void PoppingAPageWithCanPopTrueStillCallsOnPopInvoked(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        // Regression test for https://github.com/flutter/flutter/issues/141189.
        List<PageWithYesPop> pages = [PageWithYesPop.Home];
        bool CanPop() => pages.Count <= 1;
        int onPopInvokedCallCount = 0;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context,
            setState) => new PopScope<object?>(
            canPop: CanPop(),
            onPopInvokedWithResult: (success, result) =>
            {
                if (success || pages[^1] == PageWithYesPop.NoPop)
                {
                    return;
                }
                setState(() => pages.TakeAt(^1));
            },
            child: new Navigator(
                onPopPage: (route, result) =>
                {
                    if (!route.DidPop(null))
                    {
                        return false;
                    }
                    setState(() => pages.TakeAt(^1));
                    return true;
                },
                pages: pages.Select(page =>
                {
                    switch (page)
                    {
                        case PageWithYesPop.Home:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(
                                title: "Home page",
                                buttons:
                                [
                                    new TextButton(
                                        onPressed: () => setState(() => pages.Add(PageWithYesPop.One)),
                                        child: new Text("Go to _PageWithYesPop.one")),
                                    new TextButton(
                                        onPressed: () => setState(() => pages.Add(PageWithYesPop.NoPop)),
                                        child: new Text("Go to _PageWithYesPop.noPop")),
                                    new TextButton(
                                        onPressed: () => setState(() => pages.Add(PageWithYesPop.YesPop)),
                                        child: new Text("Go to _PageWithYesPop.yesPop")),
                                ]));
                        }
                        case PageWithYesPop.One:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(title: "Page one"));
                        }
                        case PageWithYesPop.NoPop:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(
                                title: "Cannot pop page",
                                canPop: false));
                        }
                        case PageWithYesPop.YesPop:
                        {
                            return new MaterialPage<object?>(child: new LinksPage(
                                title: "Can pop page",
                                canPop: true,
                                onPopInvoked: (didPop, result) => onPopInvokedCallCount += 1));
                        }
                        default:
                            throw new ArgumentOutOfRangeException(nameof(page));
                    }
                }).ToList())))));

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
        Assert.Equal(0, onPopInvokedCallCount);

        tester.Tap(Find.Text("Go to _PageWithYesPop.yesPop"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Can pop page"));
        Assert.True(_lastFrameworkHandlesBack);
        Assert.Equal(0, onPopInvokedCallCount);

        // A system back calls onPopInvoked.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
        Assert.Equal(1, onPopInvokedCallCount);

        tester.Tap(Find.Text("Go to _PageWithYesPop.yesPop"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Can pop page"));
        Assert.True(_lastFrameworkHandlesBack);
        Assert.Equal(1, onPopInvokedCallCount);

        // Tapping a back button also calls onPopInvoked.
        tester.Tap(Find.Text("Go back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home page"));
        Assert.False(_lastFrameworkHandlesBack);
        Assert.Equal(2, onPopInvokedCallCount);
    }

    [Fact(DisplayName = "Android Predictive Back Navigator page API canPop and onPopInvoked")]
    public void CanPopAndOnPopInvoked()
    {
        using var tester = new FrameworkDartTester();
        AndroidPredictiveBackSetUp();
        tester.AddTearDown(AndroidPredictiveBackTearDown);
        bool page2CanPop = false;
        bool page3CanPop = false;
        var page1 = new CanPopPage<int>(name: "page1", pageCanPop: () => false);
        var page2 = new CanPopPage<string>(name: "page2", pageCanPop: () => page2CanPop);
        var page3 = new CanPopPage<bool>(name: "page3", pageCanPop: () => page3CanPop);
        List<Page> pages = [page1, page2, page3];
        var key = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(home: new Navigator(
            key: key,
            pages: pages,
            onDidRemovePage: page => pages.Remove(page))));

        Finds.OneWidget(Find.Text("page3"));

        key.CurrentState!.MaybePop(true);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page3"));
        Assert.Equal(((bool, object?)[])[(false, true)], page3.PopInvoked);

        page3CanPop = true;
        key.CurrentState!.MaybePop(false);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("page3"));
        Finds.OneWidget(Find.Text("page2"));
        Assert.Equal(((bool, object?)[])[(false, true), (true, false)], page3.PopInvoked);

        key.CurrentState!.MaybePop("some string");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page2"));
        Assert.Equal(((bool, object?)[])[(false, "some string")], page2.PopInvoked);

        page2CanPop = true;
        key.CurrentState!.MaybePop("another string");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("page2"));
        Finds.OneWidget(Find.Text("page1"));
        Assert.Equal(((bool, object?)[])[(false, "some string"), (true, "another string")], page2.PopInvoked);

        key.CurrentState!.MaybePop(1);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page1"));
        Assert.Equal(((bool, object?)[])[(false, 1)], page1.PopInvoked);
    }

    [Fact(DisplayName = "NavigatorPopHandler.onPopWithResult")]
    public void NavigatorPopHandlerOnPopWithResult()
    {
        using var tester = new FrameworkDartTester();
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        var nestedNav = new LabeledGlobalKey<NavigatorState>(null);
        const string result = "i am a result";
        List<string?> results = [];
        tester.PumpWidget(new MaterialApp(
            navigatorKey: nav,
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new LinksPage(
                    title: "Home page",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one"),
                            child: new Text("Go to one")),
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/nested"),
                            child: new Text("Go to nested")),
                    ]),
                ["/one"] = (BuildContext context) => new LinksPage(
                    title: "Page one",
                    buttons:
                    [
                        new TextButton(
                            onPressed: () => Navigator.Of(context).PushNamed("/one/one"),
                            child: new Text("Go to one/one")),
                    ]),
                ["/nested"] = (BuildContext context) => new NestedNavigatorsPage(
                    navigatorKey: nestedNav,
                    onPopWithResult: result => results.Add(result)),
            }));

        Finds.OneWidget(Find.Text("Home page"));

        tester.Tap(Find.Text("Go to nested"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));

        tester.Tap(Find.Text("Go to nested/one"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - page one"));
        Assert.Empty(results);

        // Pop the root Navigator, despite being on a route in the nested
        // Navigator. This is to trigger NavigatorPopHandler.onPopWithResult with
        // a the given result.
        nav.CurrentState?.MaybePop(result).Await();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Nested - home"));
        Assert.Equal(1, results.Count);
        Assert.Equal(result, results[0]);
    }

    [Fact(DisplayName = "Directional focus traversal behavior with nested Navigators.")]
    public void DirectionalFocusTraversalBehaviorWithNestedNavigators()
    {
        using var tester = new FrameworkDartTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var focus = Enumerable.Range(0, 4).Select<int, bool?>((int _) => null).ToList();
        var nodes = Enumerable.Range(0, 6).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });
        Focus MakeFocus(int index)
        {
            return new Focus(
                debugLabel: $"[{index}]",
                focusNode: nodes[index],
                onFocusChange: isFocused => focus[index] = isFocused,
                child: new SizedBox(width: 100.0, height: 100.0));
        }

        void PumpApp()
        {
            Widget home = new Column(
                children:
                [
                    MakeFocus(0),
                    new Navigator(
                        key: navigatorKey,
                        onGenerateRoute: settings =>
                            new MaterialPageRoute<object?>(builder: context => new Center(child: new Text(
                            "home")))),
                    MakeFocus(3),
                ]);
            // Prevent the arrow keys from scrolling on the web.
            if (false)
            {
                home = new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new DirectionalFocusIntent(
                            TraversalDirection.Up),
                        [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new DirectionalFocusIntent(
                            TraversalDirection.Down),
                    },
                    child: home);
            }
            tester.PumpWidget(new MaterialApp(home: home));
        }

        /// Layout is:
        /// ---------MaterialApp---------
        ///          [0]
        /// ---------Nested Navigator---------
        ///          [1]
        ///          [2]
        /// ---------Nested Navigator End---------
        ///          [3]
        /// ---------MaterialApp End---------
        void PushWith(TraversalEdgeBehavior behavior)
        {
            navigatorKey.CurrentState!.Push(new MaterialPageRoute<object?>(
                directionalTraversalEdgeBehavior: behavior,
                builder: context => new Column(children: [MakeFocus(1), MakeFocus(2)])));
        }

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        PumpApp();
        void ResetTo(int index)
        {
            nodes[index].RequestFocus();
            tester.Pump();
            Clear();
        }

        PushWith(TraversalEdgeBehavior.Stop);
        tester.PumpAndSettle();
        ResetTo(2);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null], focus);
        Clear();
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        PushWith(TraversalEdgeBehavior.ClosedLoop);
        tester.PumpAndSettle();
        ResetTo(2);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, true, false, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, false, true, null], focus);
        Clear();
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        PushWith(TraversalEdgeBehavior.ParentScope);
        tester.PumpAndSettle();
        ResetTo(2);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, false, true], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[true, false, null, null], focus);
        Clear();
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();

        PushWith(TraversalEdgeBehavior.LeaveFlutterView);
        tester.PumpAndSettle();
        ResetTo(2);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, false, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, false, null, null], focus);
        Clear();
    }

    [DebugOnlyFact(DisplayName = "Navigator.pop throws FlutterError when popped with mismatched type")]
    public void NavigatorPopThrowsFlutterErrorWhenPoppedWithMismatchedType()
    {
        using var tester = new FrameworkDartTester();
        object? popException = null;

        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new TestButton(
            onPressed: () => Navigator.Push(
                context,
                new RawDialogRoute<bool>(pageBuilder: (context, _, _) => new TestButton(
                    onPressed: () =>
                    {
                        try
                        {
                            Navigator.Pop(context, "NO");
                        }
                        catch (Exception e)
                        {
                            popException = e;
                        }
                    },
                    child: new Text("NO")))),
            child: new Text("Open Route")))));

        tester.Tap(Find.Text("Open Route"));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("NO"));

        Assert.IsAssignableFrom<FlutterError>(popException);
        var popError = (FlutterError)popException!;

        Assert.Equal(
            "FlutterError\n"
                + "   A request was made to pop a route with a result of type String,\n"
                + "   but the route expected a value of type bool.\n"
                + "   This usually happens when the type provided to Navigator.pop() is\n"
                + "   not a subtype of the type expected by the Route (e.g.\n"
                + "   DialogRoute<Null>), or when a generic type is explicitly provided\n"
                + "   to a route creation method (such as showRawDialog<T>()) but the\n"
                + "   popped value does not match this type.\n"
                + "   The route was: RawDialogRoute<bool>(RouteSettings(none, null),\n"
                + "     animation: AnimationController#00000(⏭ 1.000; paused; for\n"
                + "     RawDialogRoute<bool>))\n"
                + "   The provided result was: NO\n"
                + "",
            FrameworkDartTester.IgnoringHashCodes(popError.ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "Navigator.maybePop throws FlutterError when popped with mismatched type")]
    public void NavigatorMaybePopThrowsFlutterErrorWhenPoppedWithMismatchedType()
    {
        using var tester = new FrameworkDartTester();
        object? maybePopException = null;

        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: context => new TestButton(
            onPressed: () => Navigator.Push(
                context,
                new RawDialogRoute<bool>(pageBuilder: (context, _, _) => new TestButton(
                    onPressed: () => EventLoop.RunAsync(async () =>
                    {
                        try
                        {
                            await Navigator.MaybePop(context, "YES");
                        }
                        catch (Exception exception)
                        {
                            maybePopException = exception;
                        }
                    }),
                    child: new Text("YES")))),
            child: new Text("Open Route")))));

        tester.Tap(Find.Text("Open Route"));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("YES"));
        tester.PumpAndSettle();

        Assert.IsAssignableFrom<FlutterError>(maybePopException);
        var maybePopError = (FlutterError)maybePopException!;

        Assert.Equal(
            "FlutterError\n"
                + "   A request was made to pop a route with a result of type String,\n"
                + "   but the route expected a value of type bool.\n"
                + "   This usually happens when the type provided to\n"
                + "   Navigator.maybePop() is not a subtype of the type expected by the\n"
                + "   Route (e.g. DialogRoute<Null>), or when a generic type is\n"
                + "   explicitly provided to a route creation method (such as\n"
                + "   showRawDialog<T>()) but the popped value does not match this\n"
                + "   type.\n"
                + "   The route was: RawDialogRoute<bool>(RouteSettings(none, null),\n"
                + "     animation: AnimationController#00000(⏭ 1.000; paused; for\n"
                + "     RawDialogRoute<bool>))\n"
                + "   The provided result was: YES\n"
                + "",
            FrameworkDartTester.IgnoringHashCodes(maybePopError.ToStringDeep()));
    }

    private delegate void AnnouncementCallBack(Route? p0);

    private static Route RouteBuilder(BuildContext context, object? arguments)
    {
        return new MaterialPageRoute<object?>(
            settings: new RouteSettings(Name: "route"),
            builder: context => new Container());
    }

    private sealed class FirstWidget : StatelessWidget
    {
        public FirstWidget(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: () => Navigator.PushNamed(context, "/second"),
                child: new ColoredBox(color: new Color(0xFFFFFF00), child: new Text("X")));
        }
    }

    private sealed class SecondWidget : StatefulWidget
    {
        public SecondWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new SecondWidgetState();
    }

    private sealed class SecondWidgetState : State<SecondWidget>
    {
        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: () => Navigator.Pop(context),
                child: new ColoredBox(color: new Color(0xFFFF00FF), child: new Text("Y")));
        }
    }

    private sealed class ThirdWidget : StatelessWidget
    {
        public Key TargetKey { get; }

        public ExceptionCallback OnException { get; }

        public ThirdWidget(Key targetKey, ExceptionCallback onException, Key? key = null) : base(key: key)
        {
            TargetKey = targetKey;
            OnException = onException;
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                key: TargetKey,
                onTap: () =>
                {
                    try
                    {
                        Navigator.Of(context);
                    }
                    catch (Exception e)
                    {
                        OnException(e);
                    }
                },
                behavior: HitTestBehavior.Opaque);
        }
    }

    private sealed class OnTapPage : StatelessWidget
    {
        public string Id { get; }

        public Action? OnTap { get; }

        public OnTapPage(string id, Key? key = null, Action? onTap = null) : base(key: key)
        {
            Id = id;
            OnTap = onTap;
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(
                appBar: new AppBar(title: new Text($"Page {Id}")),
                body: new GestureDetector(
                    onTap: OnTap,
                    behavior: HitTestBehavior.Opaque,
                    child: new Center(child: new Text(Id, style: Theme.Of(context).TextTheme.DisplaySmall))));
        }
    }

    private sealed class SlideInOutPageRoute<T> : PageRouteBuilder
    {
        public SlideInOutPageRoute(WidgetBuilder bodyBuilder,
            RouteSettings? settings = null) : base(pageBuilder: (context, animation,
                secondaryAnimation) => bodyBuilder(context), transitionsBuilder: (context, animation,
                    secondaryAnimation, child) => new SlideTransition(
                        position: new Tween<Offset>(begin: new Offset(1.0, 0.0), end: Offset.Zero).Animate(animation),
                        child: new SlideTransition(
                            position: new Tween<Offset>(begin: Offset.Zero, end: new Offset(-1.0, 0.0))
                                .Animate(secondaryAnimation),
                            child: child)),
                settings: settings)
        {
        }

        public new AnimationController Controller => base.Controller;
    }

    private sealed class NotAnnounced : Route
    {
    }

    private sealed class RouteAnnouncementSpy : Route
    {
        public AnnouncementCallBack? OnDidChangePrevious { get; }

        public AnnouncementCallBack? OnDidChangeNext { get; }

        public AnnouncementCallBack? OnDidPopNext { get; }

        public override IReadOnlyList<OverlayEntry> OverlayEntries { get; } =
        [
            new OverlayEntry(builder: context => new Placeholder()),
        ];

        public RouteAnnouncementSpy(
            AnnouncementCallBack? onDidChangePrevious = null,
            AnnouncementCallBack? onDidChangeNext = null,
            AnnouncementCallBack? onDidPopNext = null,
            RouteSettings? settings = null) : base(settings: settings)
        {
            OnDidChangePrevious = onDidChangePrevious;
            OnDidChangeNext = onDidChangeNext;
            OnDidPopNext = onDidPopNext;
        }

        public override void DidChangeNext(Route? nextRoute)
        {
            base.DidChangeNext(nextRoute);
            OnDidChangeNext?.Invoke(nextRoute);
        }

        public override void DidChangePrevious(Route? previousRoute)
        {
            base.DidChangePrevious(previousRoute);
            OnDidChangePrevious?.Invoke(previousRoute);
        }

        public override void DidPopNext(Route nextRoute)
        {
            base.DidPopNext(nextRoute);
            OnDidPopNext?.Invoke(nextRoute);
        }
    }

    private sealed class TickingWidget : StatefulWidget
    {
        public Action OnTick { get; }

        public TickingWidget(Action onTick)
        {
            OnTick = onTick;
        }

        public override State CreateState() => new TickingWidgetState();
    }

    private sealed class TickingWidgetState : State<TickingWidget>
    {
        private Ticker _ticker = null!;

        public override void InitState()
        {
            base.InitState();
            _ticker = DartMatchers.Also(
                CreateTicker(_ => Widget.OnTick()),
                it =>
                {
                    it.Start();
                });
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }

        public override void Dispose()
        {
            _ticker.Dispose();
            base.Dispose();
        }
    }

    private sealed class AlwaysRemoveTransitionDelegate : TransitionDelegate
    {
        public override IEnumerable<RouteTransitionRecord> Resolve(
            IReadOnlyList<RouteTransitionRecord> newPageRouteHistory,
            IReadOnlyDictionary<RouteTransitionRecord?, RouteTransitionRecord> locationToExitingPageRoute,
            IReadOnlyDictionary<RouteTransitionRecord?, IReadOnlyList<RouteTransitionRecord>> pageRouteToPagelessRoutes)
        {
            List<RouteTransitionRecord> results = [];
            void HandleExitingRoute(RouteTransitionRecord? location)
            {
                if (!locationToExitingPageRoute.ContainsKey(location))
                {
                    return;
                }

                RouteTransitionRecord exitingPageRoute = locationToExitingPageRoute[location!]!;
                if (exitingPageRoute.IsWaitingForExitingDecision)
                {
                    bool hasPagelessRoute = pageRouteToPagelessRoutes.ContainsKey(exitingPageRoute);
                    exitingPageRoute.MarkForComplete();
                    if (hasPagelessRoute)
                    {
                        IReadOnlyList<RouteTransitionRecord> pagelessRoutes =
                            pageRouteToPagelessRoutes[exitingPageRoute]!;
                        foreach (var pagelessRoute in pagelessRoutes)
                        {
                            pagelessRoute.MarkForComplete();
                        }
                    }
                }
                results.Add(exitingPageRoute);

                HandleExitingRoute(exitingPageRoute);
            }

            HandleExitingRoute(null);

            foreach (var pageRoute in newPageRouteHistory)
            {
                if (pageRoute.IsWaitingForEnteringDecision)
                {
                    pageRoute.MarkForAdd();
                }
                results.Add(pageRoute);
                HandleExitingRoute(pageRoute);
            }
            return results;
        }
    }

    private sealed record CanPopPage<T> : Page
    {
        public List<(bool, object?)> PopInvoked { get; } = [];

        public Func<bool> PageCanPop { get; }

        public CanPopPage(Func<bool> pageCanPop, LocalKey? key = null, string? name = null,
            object? arguments = null) : base(key: key, name: name, arguments: arguments)
        {
            PageCanPop = pageCanPop;
        }

        public override bool CanPop => PageCanPop();

        public override PopInvokedWithResultCallback<object>? OnPopInvoked => (didPop, result) => PopInvoked.Add((
            didPop,
            result));

        public override Route CreateRoute(BuildContext context)
        {
            return new MaterialPageRoute<T>(builder: context => new Text(Name!), settings: this);
        }
    }

    private sealed record TestPage : Page
    {
        public TestPage(string name, LocalKey? key = null, object? arguments = null) : base(key: key, name: name,
            arguments: arguments)
        {
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new MaterialPageRoute<object?>(builder: context => new Text(Name!), settings: this);
        }
    }

    private sealed class NoAnimationPageRoute : PageRouteBuilder
    {
        public NoAnimationPageRoute(WidgetBuilder pageBuilder,
            RouteSettings? settings = null) : base(transitionDuration: TimeSpan.Zero,
                reverseTransitionDuration: TimeSpan.Zero, pageBuilder: (context, _, _) =>
                pageBuilder(context), settings: settings)
        {
        }
    }

    private sealed class StatefulTestWidget : StatefulWidget
    {
        public StatefulTestWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new StatefulTestState();
    }

    private sealed class StatefulTestState : State<StatefulTestWidget>
    {
        public int RebuildCount { get; set; } = 0;

        public override Widget Build(BuildContext context)
        {
            RebuildCount += 1;
            return new Container();
        }
    }

    private sealed class HeroControllerSpy : HeroController
    {
        public Action<Route?, Route?>? OnPushed { get; set; }

        public override void DidPush(Route route, Route? previousRoute)
        {
            OnPushed?.Invoke(((Route?)route), previousRoute);
        }
    }

    private sealed class NavigatorObservation
    {
        public string? Previous { get; }

        public string? Current { get; }

        public string Operation { get; }

        public NavigatorObservation(string operation, string? previous = null, string? current = null)
        {
            Previous = previous;
            Current = current;
            Operation = operation;
        }

        public override string ToString() => $"NavigatorObservation({Operation}, {Current}, {Previous})";
    }

    private sealed record BuilderPage : Page
    {
        public RoutePageBuilder PageBuilder { get; }

        public BuilderPage(RoutePageBuilder pageBuilder, LocalKey? key = null, string? name = null) : base(key: key,
            name: name)
        {
            PageBuilder = pageBuilder;
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new PageRouteBuilder(settings: this, pageBuilder: PageBuilder);
        }
    }

    // Dart's mock implements `NavigatorObserver` through `noSuchMethod` and so also sees the `_navigator` setter;
    // here only the callbacks are recorded.
    private sealed class MockNavigatorObserver : NavigatorObserver
    {
        private readonly List<string> _invocations = [];

        public override void DidPush(Route route, Route? previousRoute) => _invocations.Add(nameof(DidPush));

        public override void DidPop(Route route, Route? previousRoute) => _invocations.Add(nameof(DidPop));

        public override void DidRemove(Route route, Route? previousRoute) => _invocations.Add(nameof(DidRemove));

        public override void DidReplace(Route newRoute, Route? oldRoute) =>
            _invocations.Add(nameof(DidReplace));

        public override void DidChangeTop(Route topRoute, Route? previousTopRoute) =>
            _invocations.Add(nameof(DidChangeTop));

        public void CheckInvocations(List<string> expected)
        {
            Assert.Equal(expected, _invocations);
            _invocations.Clear();
        }
    }

    private sealed class TestDependencies : StatelessWidget
    {
        public Widget Child { get; }

        public TestDependencies(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            return new MediaQuery(
                data: MediaQueryData.FromView(View.Of(context)),
                child: new Directionality(textDirection: TextDirection.Ltr, child: Child));
        }
    }

    public enum BackType
    {
        SystemBack,
        NavigatorPop,
    }

    public enum LocalPage
    {
        Home,
        One,
        NoPop,
    }

    public enum PageWithYesPop
    {
        Home,
        One,
        NoPop,
        YesPop,
    }

    private sealed class LinksPage : StatelessWidget
    {
        public List<Widget> Buttons { get; }

        public bool? CanPop { get; }

        public Action? OnBack { get; }

        public string Title { get; }

        public PopInvokedWithResultCallback<object?>? OnPopInvoked { get; }

        public LinksPage(
            string title,
            List<Widget>? buttons = null,
            bool? canPop = null,
            Action? onBack = null,
            PopInvokedWithResultCallback<object?>? onPopInvoked = null)
        {
            buttons ??= [];
            Buttons = buttons;
            CanPop = canPop;
            Title = title;
            OnBack = onBack;
            OnPopInvoked = onPopInvoked;
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(body: new Center(child: new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                children:
                [
                    new Text(Title),
                    .. Buttons,
                    .. Navigator.Of(context).CanPop ? (TextButton[])[new TextButton(
                        onPressed: OnBack ?? (() => Navigator.Of(context).Pop()),
                        child: new Text("Go back"))] : [],
                    .. CanPop != null ? (PopScope<object?>[])[new PopScope<object?>(
                        canPop: CanPop.Value,
                        onPopInvokedWithResult: OnPopInvoked,
                        child: SizedBox.Shrink())] : [],
                ])));
        }
    }

    private sealed class NestedNavigatorsPage : StatefulWidget
    {
        public bool? PopScopePageEnabled { get; }

        public GlobalKey<NavigatorState>? NavigatorKey { get; }

        public PopResultCallback<string>? OnPopWithResult { get; }

        public NestedNavigatorsPage(
            bool? popScopePageEnabled = null,
            GlobalKey<NavigatorState>? navigatorKey = null,
            PopResultCallback<string>? onPopWithResult = null)
        {
            PopScopePageEnabled = popScopePageEnabled;
            NavigatorKey = navigatorKey;
            OnPopWithResult = onPopWithResult;
        }

        public override State CreateState() => new NestedNavigatorsPageState();
    }

    private sealed class NestedNavigatorsPageState : State<NestedNavigatorsPage>
    {
        private GlobalKey<NavigatorState> _navigatorKey = null!;

        public override void InitState()
        {
            base.InitState();
            _navigatorKey = Widget.NavigatorKey ?? new LabeledGlobalKey<NavigatorState>(null);
        }

        public override Widget Build(BuildContext context)
        {
            var rootContext = context;
            return new NavigatorPopHandler<string>(
                onPopWithResult: result =>
                {
                    Widget.OnPopWithResult?.Invoke(result);
                    if (Widget.PopScopePageEnabled == false)
                    {
                        return;
                    }
                    _navigatorKey.CurrentState!.Pop(result);
                },
                child: new Navigator(
                    key: _navigatorKey,
                    initialRoute: "/",
                    onGenerateRoute: settings =>
                    {
                        switch (settings.Name)
                        {
                            case "/":
                            {
                                return new MaterialPageRoute<object?>(builder: context => new LinksPage(
                                    title: "Nested - home",
                                    onBack: () => Navigator.Of(rootContext).Pop(),
                                    buttons:
                                    [
                                        new TextButton(
                                            onPressed: () => Navigator.Of(context).PushNamed("/one"),
                                            child: new Text("Go to nested/one")),
                                        new TextButton(
                                            onPressed: () => Navigator.Of(context).PushNamed("/popscope"),
                                            child: new Text("Go to nested/popscope")),
                                        new TextButton(
                                            onPressed: () => Navigator.Of(rootContext).Pop(),
                                            child: new Text("Go back out of nested nav")),
                                    ]));
                            }
                            case "/one":
                            {
                                return new MaterialPageRoute<object?>(builder: context => new LinksPage(
                                    title: "Nested - page one"));
                            }
                            case "/popscope":
                            {
                                return new MaterialPageRoute<object?>(builder: context => new LinksPage(
                                    canPop: Widget.PopScopePageEnabled,
                                    title: "Nested - PopScope"));
                            }
                            default:
                            {
                                throw new Exception($"Invalid route: {settings.Name}");
                                break;
                            }
                        }
                    }));
        }
    }
}
