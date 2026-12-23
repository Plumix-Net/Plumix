using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/router_restoration_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RouterRestorationUpstreamDartParityTests
{
    [Fact(DisplayName = "Router state restoration without RouteInformationProvider")]
    public void RouterStateRestorationWithoutRouteInformationProvider()
    {
        using var tester = new FrameworkDartTester();
        var router = new UniqueKey();
        TestRouterDelegate Delegate() =>
            (TestRouterDelegate)tester.Widget<Router<string>>(Find.ByKey(router)).RouterDelegate;

        tester.PumpWidget(new TestWidget(routerKey: router));
        Finds.OneWidget(Find.Text("Current config: null"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Empty(Delegate().RestoredRoutePaths);

        Delegate().SetCurrentConfiguration("/foo");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Empty(Delegate().RestoredRoutePaths);

        tester.RestartAndRestore();
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo"], Delegate().RestoredRoutePaths);

        TestRestorationData restorationData = tester.GetRestorationData();

        Delegate().SetCurrentConfiguration("/bar");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Current config: /bar"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo"], Delegate().RestoredRoutePaths);

        tester.RestoreFrom(restorationData);
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo", "/foo"], Delegate().RestoredRoutePaths);
    }

    [Fact(DisplayName = "Router state restoration with RouteInformationProvider")]
    public void RouterStateRestorationWithRouteInformationProvider()
    {
        using var tester = new FrameworkDartTester();
        var router = new UniqueKey();
        TestRouterDelegate Delegate() =>
            (TestRouterDelegate)tester.Widget<Router<string>>(Find.ByKey(router)).RouterDelegate;
        TestRouteInformationProvider Provider() =>
            (TestRouteInformationProvider)tester.Widget<Router<string>>(Find.ByKey(
            router)).RouteInformationProvider!;

        tester.PumpWidget(new TestWidget(routerKey: router, withInformationProvider: true));
        Finds.OneWidget(Find.Text("Current config: /home"));
        Assert.Equal((string[])["/home"], Delegate().NewRoutePaths);
        Assert.Empty(Delegate().RestoredRoutePaths);

        Provider().SetValue(new RouteInformation(uri: WidgetsTestUtils.MakeUri(path: "/foo")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Equal((string[])["/home", "/foo"], Delegate().NewRoutePaths);
        Assert.Empty(Delegate().RestoredRoutePaths);

        tester.RestartAndRestore();
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Empty(Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo"], Delegate().RestoredRoutePaths);

        TestRestorationData restorationData = tester.GetRestorationData();

        Provider().SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("/bar")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Current config: /bar"));
        Assert.Equal((string[])["/bar"], Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo"], Delegate().RestoredRoutePaths);

        tester.RestoreFrom(restorationData);
        Finds.OneWidget(Find.Text("Current config: /foo"));
        Assert.Equal((string[])["/bar"], Delegate().NewRoutePaths);
        Assert.Equal((string[])["/foo", "/foo"], Delegate().RestoredRoutePaths);
    }

    private sealed class TestRouteInformationParser : RouteInformationParser<string>
    {
        public override Task<string> ParseRouteInformation(RouteInformation routeInformation)
        {
            return Task.FromResult(routeInformation.Uri.OriginalString);
        }

        public override RouteInformation? RestoreRouteInformation(string configuration)
        {
            return new RouteInformation(uri: WidgetsTestUtils.ParseUri(configuration));
        }
    }

    private sealed class TestRouterDelegate : RouterDelegate<string>
    {
        public List<string> NewRoutePaths { get; } = [];

        public List<string> RestoredRoutePaths { get; } = [];

        private string? _currentConfiguration;

        public TestRouterDelegate()
        {
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public override string? CurrentConfiguration => _currentConfiguration;

        // setter
        public void SetCurrentConfiguration(string? value)
        {
            if (value == _currentConfiguration)
            {
                return;
            }
            _currentConfiguration = value;
            NotifyListeners();
        }

        public override Task SetNewRoutePath(string configuration)
        {
            _currentConfiguration = configuration;
            NewRoutePaths.Add(configuration);
            return Task.CompletedTask;
        }

        public override Task SetRestoredRoutePath(string configuration)
        {
            _currentConfiguration = configuration;
            RestoredRoutePaths.Add(configuration);
            return Task.CompletedTask;
        }

        public override Widget Build(BuildContext context)
        {
            return new Text($"Current config: {CurrentConfiguration ?? "null"}", textDirection: TextDirection.Ltr);
        }

        public override async Task<bool> PopRoute() => throw new NotImplementedException();
    }

    private sealed class TestRouteInformationProvider : RouteInformationProvider
    {
        private RouteInformation _value = new RouteInformation(uri: WidgetsTestUtils.ParseUri("/home"));

        public TestRouteInformationProvider()
        {
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public override RouteInformation Value => _value;

        // setter
        public void SetValue(RouteInformation value)
        {
            if (value == _value)
            {
                return;
            }
            _value = value;
            NotifyListeners();
        }
    }

    private sealed class TestWidget : StatefulWidget
    {
        public bool WithInformationProvider { get; }

        public Key? RouterKey { get; }

        public TestWidget(bool withInformationProvider = false, Key? routerKey = null)
        {
            WithInformationProvider = withInformationProvider;
            RouterKey = routerKey;
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        private readonly TestRouterDelegate _delegate = new TestRouterDelegate();

        private readonly TestRouteInformationProvider _routeInformationProvider = new TestRouteInformationProvider();

        public override void Dispose()
        {
            _delegate.Dispose();
            _routeInformationProvider.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new RootRestorationScope(
                restorationId: "root",
                child: new Router<string>(
                    key: Widget.RouterKey,
                    restorationScopeId: "router",
                    routerDelegate: _delegate,
                    routeInformationParser: new TestRouteInformationParser(),
                    routeInformationProvider: Widget.WithInformationProvider ? _routeInformationProvider : null));
        }
    }
}
