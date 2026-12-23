using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/route_notification_messages_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RouteNotificationMessagesUpstreamDartParityTests
{
    private Color _kWhiteColor = new Color(0xFFFFFFFF);

    [Fact(DisplayName = "Push and Pop should send platform messages")]
    public void PushAndPopShouldSendPlatformMessages()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(id: "A", onTap: () => Navigator.Pop(context)),
        };

        List<MethodCall> log = [];

        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectSingleEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "/",
                    ["state"] = null,
                    ["replace"] = false,
                },
                item));
        log.Clear();

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "routeInformationUpdated",
            new Dictionary<string, object?>
            {
                ["uri"] = "/A",
                ["state"] = null,
                ["replace"] = false,
            },
            log[^1]);
        log.Clear();

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "routeInformationUpdated",
            new Dictionary<string, object?>
            {
                ["uri"] = "/",
                ["state"] = null,
                ["replace"] = false,
            },
            log[^1]);
    }

    [Fact(DisplayName = "Navigator does not report route name by default")]
    public void NavigatorDoesNotReportRouteNameByDefault()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];
        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(pages: [new TestPage(name: "/")], onPopPage: (route, result) => false)));

        Assert.Equal(0, log.Count);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(
                pages: [new TestPage(name: "/"), new TestPage(name: "/abc")],
                onPopPage: (route, result) => false)));

        tester.PumpAndSettle();
        Assert.Equal(0, log.Count);
    }

    [Fact(DisplayName = "Replace should send platform messages")]
    public void ReplaceShouldSendPlatformMessages()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new OnTapPage(id: "/", onTap: () => Navigator.PushNamed(context, "/A")),
            ["/A"] = (BuildContext context) => new OnTapPage(
                id: "A",
                onTap: () => Navigator.PushReplacementNamed(context, "/B")),
            ["/B"] = (BuildContext context) => new OnTapPage(id: "B", onTap: () => { }),
        };

        List<MethodCall> log = [];

        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectSingleEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "/",
                    ["state"] = null,
                    ["replace"] = false,
                },
                item));
        log.Clear();

        tester.Tap(Find.Text("/"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "routeInformationUpdated",
            new Dictionary<string, object?>
            {
                ["uri"] = "/A",
                ["state"] = null,
                ["replace"] = false,
            },
            log[^1]);
        log.Clear();

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "routeInformationUpdated",
            new Dictionary<string, object?>
            {
                ["uri"] = "/B",
                ["state"] = null,
                ["replace"] = false,
            },
            log[^1]);
    }

    [Fact(DisplayName = "Nameless routes should send platform messages")]
    public void NamelessRoutesShouldSendPlatformMessages()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];
        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.PumpWidget(new TestWidgetsApp(
            initialRoute: "/home",
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/"] = _ => SizedBox.Shrink(),
                ["/home"] = (BuildContext context) => new OnTapPage(
                    id: "Home",
                    onTap: () =>
                    {
                        // Create a route with no name.
                        Route route =
                            new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => new Text(
                            "Nameless Route"));
                        Navigator.Push(context, route);
                    }),
            }));

        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectSingleEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "/home",
                    ["state"] = null,
                    ["replace"] = false,
                },
                item));
        log.Clear();

        tester.Tap(Find.Text("Home"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Empty(log);
    }

    [Fact(DisplayName = "PlatformRouteInformationProvider reports URL")]
    public void PlatformRouteInformationProviderReportsURL()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];
        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleRouterDelegate(
            reportConfiguration: true,
            builder: (context, information) => new Text(information.Uri.OriginalString));
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(WidgetsApp.Router(
            color: _kWhiteColor,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "initial",
                    ["state"] = null,
                    ["replace"] = false,
                },
                item));
        log.Clear();

        // Triggers a router rebuild and verify the route information is reported
        // to the web engine.
        @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update"), state: "state"));
        tester.Pump();
        Finds.OneWidget(Find.Text("update"));

        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "update",
                    ["state"] = "state",
                    ["replace"] = false,
                },
                item));
    }

    private delegate Widget SimpleRouterDelegateBuilder(BuildContext context, RouteInformation information);

    private delegate Task<bool> SimpleRouterDelegatePopRoute();

    private sealed class OnTapPage : StatelessWidget
    {
        public string Id { get; }

        public Action OnTap { get; }

        public OnTapPage(string id, Action onTap, Key? key = null) : base(key: key)
        {
            Id = id;
            OnTap = onTap;
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: OnTap,
                behavior: HitTestBehavior.Opaque,
                child: new Center(child: new Text(Id)));
        }
    }

    private sealed class SimpleRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public SimpleRouteInformationParser()
        {
        }

        public override Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            return Task.FromResult(information);
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class SimpleRouterDelegate : RouterDelegate<RouteInformation>
    {
        private RouteInformation _routeInformation = null!;

        public SimpleRouterDelegateBuilder Builder { get; set; }

        public SimpleRouterDelegatePopRoute? OnPopRoute { get; set; }

        public bool ReportConfiguration { get; }

        public SimpleRouterDelegate(
            SimpleRouterDelegateBuilder builder,
            SimpleRouterDelegatePopRoute? onPopRoute = null,
            bool reportConfiguration = false)
        {
            Builder = builder;
            OnPopRoute = onPopRoute;
            ReportConfiguration = reportConfiguration;
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public RouteInformation RouteInformation => _routeInformation;

        // setter
        public void SetRouteInformation(RouteInformation newValue)
        {
            _routeInformation = newValue;
            NotifyListeners();
        }

        public override RouteInformation? CurrentConfiguration
        {
            get
            {
                if (ReportConfiguration)
                {
                    return RouteInformation;
                }
                return null;
            }
        }

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return Task.CompletedTask;
        }

        public override Task<bool> PopRoute() => OnPopRoute?.Invoke() ?? Task.FromResult(true);

        public override Widget Build(BuildContext context) => Builder(context, RouteInformation);
    }

    private sealed record TestPage : Page
    {
        public TestPage(LocalKey? key = null, string? name = null) : base(key: key, name: name)
        {
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new PageRouteBuilder(
                settings: this,
                pageBuilder: (context, animation, secondaryAnimation) => new Placeholder());
        }
    }
}
