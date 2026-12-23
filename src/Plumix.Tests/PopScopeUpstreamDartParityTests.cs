using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/pop_scope_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PopScopeUpstreamDartParityTests
{
    private bool? _lastFrameworkHandlesBack;

    private void SetUp()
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

    private void TearDown()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(null);
    }

    [Theory(DisplayName = "toggling canPop on root route allows/prevents backs")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TogglingCanPopOnRootRouteAllowsPreventsBacks(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool canPop = false;
        StateSetter setState = null!;
        BuildContext context = null!;
        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext buildContext) => new StatefulBuilder(builder: (buildContext, stateSetter) =>
                {
                    context = buildContext;
                    setState = stateSetter;
                    return new PopScope<object?>(
                        canPop: canPop,
                        child: new Center(child: new Column(
                            mainAxisAlignment: MainAxisAlignment.Center,
                            children: [new Text("Home/PopScope Page")])));
                }),
            }));

        Assert.Equal(RoutePopDisposition.DoNotPop, ModalRoute.Of(context)!.PopDisposition);

        setState(() => canPop = true);
        tester.Pump();
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(context)!.PopDisposition);
    }

    [Theory(DisplayName = "pop scope can receive result")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void PopScopeCanReceiveResult(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        object? receivedResult = null;
        object poppedResult = new object();
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/",
            navigatorKey: nav,
            home: new PopScope<object?>(
                canPop: false,
                onPopInvokedWithResult: (didPop, result) => receivedResult = result,
                child: new Center(child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children: [new Text("Home/PopScope Page")])))));

        nav.CurrentState!.MaybePop(poppedResult);
        tester.PumpAndSettle();
        Assert.Equal(poppedResult, receivedResult);
    }

    [Theory(DisplayName = "pop scope can have Object? generic type while route has stricter generic type")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void PopScopeCanHaveObjectGenericTypeWhileRouteHasStricterGenericType(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        object? receivedResult = null;
        const int poppedResult = 13;
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/",
            navigatorKey: nav,
            home: new PopScope<object?>(
                canPop: false,
                onPopInvokedWithResult: (didPop, result) => receivedResult = result,
                child: new Center(child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children: [new Text("Home/PopScope Page")])))));

        nav.CurrentState!.Push(new PageRouteBuilder(pageBuilder: (context, animation,
            secondaryAnimation) => new PopScope<object?>(
            canPop: false,
            onPopInvokedWithResult: (didPop, result) => receivedResult = result,
            child: new Center(child: new Text("new page")))));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("new page"));

        nav.CurrentState!.MaybePop(poppedResult);
        tester.PumpAndSettle();
        Assert.Equal(poppedResult, receivedResult);
    }

    [Theory(DisplayName = "toggling canPop on secondary route allows/prevents backs")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TogglingCanPopOnSecondaryRouteAllowsPreventsBacks(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var nav = new LabeledGlobalKey<NavigatorState>(null);
        bool canPop = true;
        StateSetter setState = null!;
        BuildContext homeContext = null!;
        BuildContext oneContext = null!;
        bool lastPopSuccess = default;
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: nav,
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) =>
                {
                    homeContext = context;
                    return new Center(child: new Column(
                        mainAxisAlignment: MainAxisAlignment.Center,
                        children:
                        [
                            new Text("Home Page"),
                            new GestureDetector(
                                onTap: () => Navigator.Of(context).PushNamed("/one"),
                                behavior: HitTestBehavior.Opaque,
                                child: new Text("Next")),
                        ]));
                },
                ["/one"] = (BuildContext context) => new StatefulBuilder(builder: (context, stateSetter) =>
                {
                    oneContext = context;
                    setState = stateSetter;
                    return new PopScope<object?>(
                        canPop: canPop,
                        onPopInvokedWithResult: (didPop, result) => lastPopSuccess = didPop,
                        child: new Center(child: new Column(
                            mainAxisAlignment: MainAxisAlignment.Center,
                            children: [new Text("PopScope Page")])));
                }),
            }));

        Finds.OneWidget(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(homeContext)!.PopDisposition);

        tester.Tap(Find.Text("Next"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.Pop, ModalRoute.Of(oneContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }

        // When canPop is true, can use pop to go back.
        nav.CurrentState!.MaybePop();
        tester.PumpAndSettle();
        Assert.True(lastPopSuccess);
        Finds.OneWidget(Find.Text("Home Page"));
        Finds.Nothing(Find.Text("PopScope Page"));
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(homeContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }

        tester.Tap(Find.Text("Next"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.Pop, ModalRoute.Of(oneContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }

        // When canPop is true, can use system back to go back.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();
        Assert.True(lastPopSuccess);
        Finds.OneWidget(Find.Text("Home Page"));
        Finds.Nothing(Find.Text("PopScope Page"));
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(homeContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }

        tester.Tap(Find.Text("Next"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.Pop, ModalRoute.Of(oneContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }

        setState(() => canPop = false);
        tester.Pump();

        // When canPop is false, can't use pop to go back.
        nav.CurrentState!.MaybePop();
        tester.PumpAndSettle();
        Assert.False(lastPopSuccess);
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.DoNotPop, ModalRoute.Of(oneContext)!.PopDisposition);

        // When canPop is false, can't use system back to go back.
        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();
        Assert.False(lastPopSuccess);
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.DoNotPop, ModalRoute.Of(oneContext)!.PopDisposition);

        // Toggle canPop back to true and back works again.
        setState(() => canPop = true);
        tester.Pump();

        nav.CurrentState!.MaybePop();
        tester.PumpAndSettle();
        Assert.True(lastPopSuccess);
        Finds.OneWidget(Find.Text("Home Page"));
        Finds.Nothing(Find.Text("PopScope Page"));
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(homeContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }

        tester.Tap(Find.Text("Next"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("PopScope Page"));
        Finds.Nothing(Find.Text("Home Page"));
        Assert.Equal(RoutePopDisposition.Pop, ModalRoute.Of(oneContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }

        WidgetsTestUtils.SimulateSystemBack();
        tester.PumpAndSettle();
        Assert.True(lastPopSuccess);
        Finds.OneWidget(Find.Text("Home Page"));
        Finds.Nothing(Find.Text("PopScope Page"));
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(homeContext)!.PopDisposition);
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }
    }

    [Theory(DisplayName = "identical PopScopes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void IdenticalPopScopes(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool usePopScope1 = true;
        bool usePopScope2 = true;
        StateSetter setState = null!;
        BuildContext context = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (buildContext, stateSetter) =>
        {
            context = buildContext;
            setState = stateSetter;
            return new Column(
                children:
                [
                    .. usePopScope1 ? (PopScope<object?>[])[new PopScope<object?>(
                        canPop: false,
                        child: new Text("hello"))] : [],
                    .. usePopScope2 ? (PopScope<object?>[])[new PopScope<object?>(
                        canPop: false,
                        child: new Text("hello"))] : [],
                ]);
        })));

        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }
        Assert.Equal(RoutePopDisposition.DoNotPop, ModalRoute.Of(context)!.PopDisposition);

        // Despite being in the widget tree twice, the ModalRoute has only ever
        // registered one PopScopeInterface for it. Removing one makes it think that
        // both have been removed.
        setState(() => usePopScope1 = false);
        tester.Pump();
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }
        Assert.Equal(RoutePopDisposition.DoNotPop, ModalRoute.Of(context)!.PopDisposition);

        setState(() => usePopScope2 = false);
        tester.Pump();
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.False(_lastFrameworkHandlesBack);
        }
        Assert.Equal(RoutePopDisposition.Bubble, ModalRoute.Of(context)!.PopDisposition);
    }

    [Fact(DisplayName = "nested navigators with PopScope(canPop: false) in between keeps setFrameworkHandlesBack true")]
    public void NestedNavigatorsWithPopScopeCanPopFalseInBetweenKeepsSetFrameworkHandlesBackTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var rootNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var nestedNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: rootNavigatorKey,
            initialRoute: "/",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = (BuildContext context) => new Center(child: new PopScope<object?>(
                    canPop: false,
                    child: new Navigator(
                        key: nestedNavigatorKey,
                        onGenerateRoute: settings => new PageRouteBuilder(pageBuilder: (context, animation,
                            secondaryAnimation) => new Center(child: new Text(
                            "Nested Page")))))),
            }));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Nested Page"));
        if (!false && PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            Assert.True(_lastFrameworkHandlesBack);
        }
    }
}
