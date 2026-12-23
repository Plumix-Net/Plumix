using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/router_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RouterUpstreamDartParityTests
{
    private Color _kWhite = new Color(0xFFFFFFFF);

    [Fact(DisplayName = "Simple router basic functionality - synchronized")]
    public void SimpleRouterBasicFunctionalitySynchronized()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(builder: (context, information) => new Text(Uri.UnescapeDataString(
            information!.Uri.OriginalString)));
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));

        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update")));
        tester.Pump();
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("update"));
    }

    [Fact(DisplayName = "Router respects update order")]
    public void RouterRespectsUpdateOrder()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));

        var @delegate = new MutableRouterDelegate();
        tester.AddTearDown(() => @delegate.Dispose());

        var notifier = new ValueNotifier<int>(0);
        tester.AddTearDown(() => notifier.Dispose());
        tester.PumpWidget(BuildBoilerPlate(new IntInheritedNotifier(
            notifier: notifier,
            child: new Router<RouteInformation>(
                routeInformationProvider: provider,
                routeInformationParser: new CustomRouteInformationParser((information, context) =>
                {
                    IntInheritedNotifier.Of(context);
                    // create dependency
                    return information;
                }),
                routerDelegate: @delegate))));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Equal("initial", @delegate.CurrentConfiguration!.Uri.OriginalString);

        @delegate.UpdateConfiguration(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update")));
        notifier.Value = 1;

        // The delegate should still retain the update.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("update"));
        Assert.Equal("update", @delegate.CurrentConfiguration!.Uri.OriginalString);
    }

    [Fact(DisplayName = "Simple router basic functionality - asynchronized")]
    public void SimpleRouterBasicFunctionalityAsynchronized()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var parser = new SimpleAsyncRouteInformationParser();
        var @delegate = new SimpleAsyncRouterDelegate(builder: (context, information) => new Text(
            information?.Uri.OriginalString ?? "waiting"));
        tester.AddTearDown(() => @delegate.Dispose());

        {
            tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
                routeInformationProvider: provider,
                routeInformationParser: parser,
                routerDelegate: @delegate)));
            // Future has not yet completed.
            Finds.OneWidget(Find.Text("waiting"));

            parser.ParsingFuture.Await();
            Assert.True(EventLoopPump.SpinUntil(() => @delegate.SetNewRouteFuture?.IsCompleted ?? false));
            tester.Pump();
            Finds.OneWidget(Find.Text("initial"));

            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update")));
            tester.Pump();
            // Future has not yet completed.
            Finds.OneWidget(Find.Text("initial"));

            parser.ParsingFuture.Await();
            Assert.True(EventLoopPump.SpinUntil(() => @delegate.SetNewRouteFuture?.IsCompleted ?? false));
            tester.Pump();
            Finds.OneWidget(Find.Text("update"));
        }
    }

    [Fact(DisplayName = "Interrupts route parsing should not crash")]
    public void InterruptsRouteParsingShouldNotCrash()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var parser = new CompleterRouteInformationParser();
        var @delegate = new SimpleAsyncRouterDelegate(builder: (context, information) => new Text(
            information?.Uri.OriginalString ?? "waiting"));
        tester.AddTearDown(() => @delegate.Dispose());

        {
            tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
                routeInformationProvider: provider,
                routeInformationParser: parser,
                routerDelegate: @delegate)));
            // Future has not yet completed.
            Finds.OneWidget(Find.Text("waiting"));

            TaskCompletionSource<object?> firstTransactionCompleter = parser.Completer;

            // Start a new parsing transaction before the previous one complete.
            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update")));
            tester.Pump();
            Finds.OneWidget(Find.Text("waiting"));
            // Completing the previous transaction does not cause an update.
            firstTransactionCompleter.SetResult(null);
            firstTransactionCompleter.Task.Await();
            tester.Pump();
            Finds.OneWidget(Find.Text("waiting"));
            Assert.Null(tester.TakeException());

            // Make sure the new transaction can complete and update correctly.
            parser.Completer.SetResult(null);
            parser.Completer.Task.Await();
            EventLoop.RunPendingTasks();
            Assert.True(@delegate.SetNewRouteFuture.IsCompletedSuccessfully);
            tester.Pump();
            Finds.OneWidget(Find.Text("update"));
        }
    }

    [DebugOnlyFact(DisplayName = "Router.maybeOf can be null")]
    public void RouterMaybeOfCanBeNull()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildBoilerPlate(new Text("dummy", key: key)));
        BuildContext textContext = key.CurrentContext!;

        // This should not throw error.
        Router<object?>? router = Router.MaybeOf<object?>(textContext);
        Assert.Null(router);

        Assert.ThrowsAny<FlutterError>(() => Router.Of<object?>(textContext));
    }

    [Fact(DisplayName = "Simple router can handle pop route")]
    public void SimpleRouterCanHandlePopRoute()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher dispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            backButtonDispatcher: dispatcher)));
        Finds.OneWidget(Find.Text("initial"));

        bool result = false;
        // SynchronousFuture should complete immediately.
        dispatcher.InvokeCallback(Task.FromResult(false)).Then(data => result = data);
        Assert.True(result);

        tester.Pump();
        Finds.OneWidget(Find.Text("popped"));
    }

    [DebugOnlyFact(DisplayName = "Router throw when passing routeInformationProvider without routeInformationParser")]
    public void RouterThrowWhenPassingRouteInformationProviderWithoutRouteInformationParser()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(builder: (context, information) => new Text(Uri.UnescapeDataString(
            information!.Uri.OriginalString)));
        tester.AddTearDown(() => @delegate.Dispose());

        Assert.ThrowsAny<AssertionError>(() => new Router<RouteInformation>(
            routeInformationProvider: provider,
            routerDelegate: @delegate));
    }

    [Fact(DisplayName = "PopNavigatorRouterDelegateMixin works")]
    public void PopNavigatorRouterDelegateMixinWorks()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher dispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleNavigatorRouterDelegate(
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPopPage: (route, result) =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return route.DidPop(result);
            });
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            backButtonDispatcher: dispatcher)));
        Finds.OneWidget(Find.Text("initial"));

        // Pushes a nameless route.
        Navigator.Of(@delegate.NavigatorKey!.CurrentContext!)
            .Push(new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => new Text(
            "dialog")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("dialog"));

        // Pops the nameless route and makes sure the initial page is shown.
        bool result = false;
        result = dispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("initial"));
        Finds.Nothing(Find.Text("dialog"));

        // Pops one more time.
        result = false;
        result = dispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "Nested routers back button dispatcher works")]
    public void NestedRoutersBackButtonDispatcherWorks()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        var outerDelegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                BackButtonDispatcher innerDispatcher = new ChildBackButtonDispatcher(outerDispatcher);
                innerDispatcher.TakePriority();
                var innerDelegate = new SimpleRouterDelegate(
                    builder: (context, innerInformation) => new Text(Uri.UnescapeDataString(
                        information!.Uri.OriginalString)),
                    onPopRoute: () =>
                    {
                        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped inner")));
                        return Task.FromResult(true);
                    });
                tester.AddTearDown(() => innerDelegate.Dispose());
                // Creates the sub-router.
                return new Router<RouteInformation>(
                    backButtonDispatcher: innerDispatcher,
                    routerDelegate: innerDelegate);
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => outerDelegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: outerDelegate)));
        Finds.OneWidget(Find.Text("initial"));

        // The outer dispatcher should trigger the pop on the inner router.
        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner"));
    }

    [Fact(DisplayName = "Nested router back button dispatcher works for multiple children")]
    public void NestedRouterBackButtonDispatcherWorksForMultipleChildren()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        BackButtonDispatcher innerDispatcher1 = new ChildBackButtonDispatcher(outerDispatcher);
        BackButtonDispatcher innerDispatcher2 = new ChildBackButtonDispatcher(outerDispatcher);
        var outerDelegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                SimpleRouterDelegate innerDelegate1 = null!;
                tester.AddTearDown(() => innerDelegate1.Dispose());
                SimpleRouterDelegate innerDelegate2 = null!;
                tester.AddTearDown(() => innerDelegate2.Dispose());

                // Creates the sub-router.
                return new Column(
                    children:
                    [
                        new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                        new Router<RouteInformation>(
                            backButtonDispatcher: innerDispatcher1,
                            routerDelegate: innerDelegate1 = new SimpleRouterDelegate(
                                builder: (context, innerInformation) => new Container(),
                                onPopRoute: () =>
                                {
                                    provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                        "popped inner1")));
                                    return Task.FromResult(true);
                                })),
                        new Router<RouteInformation>(
                            backButtonDispatcher: innerDispatcher2,
                            routerDelegate: innerDelegate2 = new SimpleRouterDelegate(
                                builder: (context, innerInformation) => new Container(),
                                onPopRoute: () =>
                                {
                                    provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                        "popped inner2")));
                                    return Task.FromResult(true);
                                })),
                    ]);
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => outerDelegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: outerDelegate)));
        Finds.OneWidget(Find.Text("initial"));

        // If none of the children have taken the priority, the root router handles
        // the pop.
        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped outer"));

        innerDispatcher1.TakePriority();
        result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner1"));

        // The last child dispatcher that took priority handles the pop.
        innerDispatcher2.TakePriority();
        result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner2"));
    }

    [Fact(DisplayName = "ChildBackButtonDispatcher can be replaced without calling the takePriority")]
    public void ChildBackButtonDispatcherCanBeReplacedWithoutCallingTheTakePriority()
    {
        using var tester = new FrameworkDartTester();
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        BackButtonDispatcher innerDispatcher = new ChildBackButtonDispatcher(outerDispatcher);
        var outerDelegate1 = new SimpleRouterDelegate(builder: (context, information) =>
        {
            var innerDelegate1 = new SimpleRouterDelegate(builder: (context, innerInformation) => new Container());
            tester.AddTearDown(() => innerDelegate1.Dispose());

            // Creates the sub-router.
            return new Column(
                children:
                [
                    new Text("initial"),
                    new Router<RouteInformation>(backButtonDispatcher: innerDispatcher, routerDelegate: innerDelegate1),
                ]);
        });
        tester.AddTearDown(() => outerDelegate1.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routerDelegate: outerDelegate1)));

        // Creates a new child back button dispatcher and rebuild, this will cause
        // the old one to be replaced and discarded.
        innerDispatcher = new ChildBackButtonDispatcher(outerDispatcher);
        var outerDelegate2 = new SimpleRouterDelegate(builder: (context, information) =>
        {
            var innerDelegate2 = new SimpleRouterDelegate(builder: (context, innerInformation) => new Container());
            tester.AddTearDown(() => innerDelegate2.Dispose());

            // Creates the sub-router.
            return new Column(
                children:
                [
                    new Text("initial"),
                    new Router<RouteInformation>(backButtonDispatcher: innerDispatcher, routerDelegate: innerDelegate2),
                ]);
        });
        tester.AddTearDown(() => outerDelegate2.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routerDelegate: outerDelegate2)));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "router does report URL change correctly")]
    public void RouterDoesReportURLChangeCorrectly()
    {
        using var tester = new FrameworkDartTester();
        RouteInformation? reportedRouteInformation = null;
        RouteInformationReportingType? reportedType = null;
        var provider = new SimpleRouteInformationProvider(onRouterReport: (information, type) =>
        {
            // Makes sure we only report once after manually cleaning up.
            Assert.Null(reportedRouteInformation);
            Assert.Null(reportedType);
            reportedRouteInformation = information;
            reportedType = type;
        });
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleRouterDelegate(
            reportConfiguration: true,
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)));
        @delegate.OnPopRoute = () =>
        {
            @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
            return Task.FromResult(true);
        };
        tester.AddTearDown(() => @delegate.Dispose());
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Equal("initial", reportedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportedType);
        reportedRouteInformation = null;
        reportedType = null;
        @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("update")));
        tester.Pump();
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("update"));
        Assert.Equal("update", reportedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportedType);

        // The router should report as non navigation event if only state changes.
        reportedRouteInformation = null;
        reportedType = null;
        @delegate.SetRouteInformation(new RouteInformation(
            uri: WidgetsTestUtils.ParseUri("update"),
            state: "another state"));
        tester.Pump();
        Finds.OneWidget(Find.Text("update"));
        Assert.Equal("update", reportedRouteInformation!.Uri.OriginalString);
        Assert.Equal("another state", reportedRouteInformation!.State);
        Assert.Equal(RouteInformationReportingType.None, reportedType);

        reportedRouteInformation = null;
        reportedType = null;
        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped"));
        Assert.Equal("popped", reportedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportedType);
    }

    [Fact(DisplayName = "router can be forced to recognize or ignore navigating events")]
    public void RouterCanBeForcedToRecognizeOrIgnoreNavigatingEvents()
    {
        using var tester = new FrameworkDartTester();
        RouteInformation? reportedRouteInformation = null;
        RouteInformationReportingType? reportedType = null;
        bool isNavigating = false;
        RouteInformation nextRouteInformation = null!;
        var provider = new SimpleRouteInformationProvider(onRouterReport: (information, type) =>
        {
            // Makes sure we only report once after manually cleaning up.
            Assert.Null(reportedRouteInformation);
            Assert.Null(reportedType);
            reportedRouteInformation = information;
            reportedType = type;
        });
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(reportConfiguration: true);
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.Builder = (context, information) =>
        {
            // Uses _StatefulTestButton instead of TestButton because this test
            // requires that tapping the button triggers a rebuild even when the
            // route information doesn't change. _StatefulTestButton calls setState
            // on tap (similar to ElevatedButton's ink effects), which causes the
            // Router to re-evaluate and report route information.
            return new StatefulTestButton(
                child: new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                onPressed: () =>
                {
                    if (isNavigating)
                    {
                        Router.Navigate(
                            context,
                            () =>
                            {
                                if (@delegate.RouteInformation != nextRouteInformation)
                                {
                                    @delegate.SetRouteInformation(nextRouteInformation);
                                }
                            });
                    }
                    else
                    {
                        Router.Neglect(
                            context,
                            () =>
                            {
                                if (@delegate.RouteInformation != nextRouteInformation)
                                {
                                    @delegate.SetRouteInformation(nextRouteInformation);
                                }
                            });
                    }
                });
        };
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Equal("initial", reportedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportedType);
        reportedType = null;
        reportedRouteInformation = null;

        nextRouteInformation = new RouteInformation(uri: WidgetsTestUtils.ParseUri("update"));
        tester.Tap(Find.ByType<StatefulTestButton>());
        tester.Pump();
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("update"));
        Assert.Equal(RouteInformationReportingType.Neglect, reportedType);
        Assert.Equal("update", reportedRouteInformation!.Uri.OriginalString);
        reportedType = null;
        reportedRouteInformation = null;

        isNavigating = true;
        // This should not trigger any real navigating event because the
        // nextRouteInformation does not change. However, the router should still
        // report a route information because isNavigating = true.
        tester.Tap(Find.ByType<StatefulTestButton>());
        tester.Pump();
        Assert.Equal(RouteInformationReportingType.Navigate, reportedType);
        Assert.Equal("update", reportedRouteInformation!.Uri.OriginalString);
        reportedType = null;
        reportedRouteInformation = null;
    }

    [Fact(DisplayName = "router ignore navigating events updates RouteInformationProvider")]
    public void RouterIgnoreNavigatingEventsUpdatesRouteInformationProvider()
    {
        using var tester = new FrameworkDartTester();
        RouteInformation? updatedRouteInformation = null;
        RouteInformation nextRouteInformation = null!;
        RouteInformationReportingType? reportingType = null;
        var provider = new SimpleRouteInformationProvider(onRouterReport: (information, type) =>
        {
            Assert.Null(reportingType);
            Assert.Null(updatedRouteInformation);
            updatedRouteInformation = information;
            reportingType = type;
        });
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(reportConfiguration: true);
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.Builder = (context, information) => new TestButton(
            child: new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPressed: () => Router.Neglect(
                context,
                () =>
                {
                    if (@delegate.RouteInformation != nextRouteInformation)
                    {
                        @delegate.SetRouteInformation(nextRouteInformation);
                    }
                }));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Equal("initial", updatedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportingType);
        updatedRouteInformation = null;
        reportingType = null;

        nextRouteInformation = new RouteInformation(uri: WidgetsTestUtils.ParseUri("update"));
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Finds.Nothing(Find.Text("initial"));
        Finds.OneWidget(Find.Text("update"));
        Assert.Equal("update", updatedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.Neglect, reportingType);
    }

    [Fact(DisplayName = "state change without location changes updates RouteInformationProvider")]
    public void StateChangeWithoutLocationChangesUpdatesRouteInformationProvider()
    {
        using var tester = new FrameworkDartTester();
        RouteInformation? updatedRouteInformation = null;
        RouteInformation nextRouteInformation = null!;
        RouteInformationReportingType? reportingType = null;
        var provider = new SimpleRouteInformationProvider(onRouterReport: (information, type) =>
        {
            // This should never be a navigation event.
            Assert.Null(reportingType);
            Assert.Null(updatedRouteInformation);
            updatedRouteInformation = information;
            reportingType = type;
        });
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial"), state: "state1"));
        var @delegate = new SimpleRouterDelegate(reportConfiguration: true);
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.Builder = (context, information) => new TestButton(
            child: new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPressed: () => @delegate.SetRouteInformation(nextRouteInformation));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));
        Assert.Equal("initial", updatedRouteInformation!.Uri.OriginalString);
        Assert.Equal(RouteInformationReportingType.None, reportingType);
        updatedRouteInformation = null;
        reportingType = null;

        nextRouteInformation = new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial"), state: "state2");
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Assert.Equal("initial", updatedRouteInformation!.Uri.OriginalString);
        Assert.Equal("state2", updatedRouteInformation!.State);
        Assert.Equal(RouteInformationReportingType.None, reportingType);
    }

    [Fact(DisplayName = "PlatformRouteInformationProvider works")]
    public void PlatformRouteInformationProviderWorks()
    {
        using var tester = new FrameworkDartTester();
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleRouterDelegate(builder: (context, information) =>
        {
            List<Widget> children = [];
            if (information!.Uri.OriginalString.Length > 0)
            {
                children.Add(new Text(information.Uri.OriginalString));
            }
            if (information.State != null)
            {
                children.Add(new Text(information.State!.ToString()!));
            }
            return new Column(children: children);
        });
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(WidgetsApp.Router(
            color: _kWhite,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate));
        Finds.OneWidget(Find.Text("initial"));

        // Pushes through the `pushRouteInformation` in the navigation method channel.
        Dictionary<string, object?> testRouteInformation = new Dictionary<string, object?>
        {
            ["location"] = "testRouteName",
            ["state"] = "state",
        };
        ByteData routerMessage = new JsonMethodCodec().EncodeMethodCall(new MethodCall(
            "pushRouteInformation",
            testRouteInformation));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", routerMessage, _ => { });
        tester.Pump();
        Finds.OneWidget(Find.Text("testRouteName"));
        Finds.OneWidget(Find.Text("state"));

        // Pushes through the `pushRoute` in the navigation method channel.
        const string testRouteName = "newTestRouteName";
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("pushRoute", testRouteName));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.Pump();
        Finds.OneWidget(Find.Text("newTestRouteName"));
    }

    [Fact(DisplayName = "PlatformRouteInformationProvider updates route information")]
    public void PlatformRouteInformationProviderUpdatesRouteInformation()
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

        log.Clear();
        provider.RouterReportsNewRouteInformation(new RouteInformation(
            uri: WidgetsTestUtils.ParseUri("a"),
            state: true));
        // Implicit reporting pushes new history entry if the location changes.
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "a",
                    ["state"] = true,
                    ["replace"] = false,
                },
                item));
        log.Clear();
        provider.RouterReportsNewRouteInformation(new RouteInformation(
            uri: WidgetsTestUtils.ParseUri("a"),
            state: false));
        // Since the location is the same, the provider sends replaces message.
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "a",
                    ["state"] = false,
                    ["replace"] = true,
                },
                item));

        log.Clear();
        provider.RouterReportsNewRouteInformation(
            new RouteInformation(uri: WidgetsTestUtils.ParseUri("b"), state: false),
            type: RouteInformationReportingType.Neglect);
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "b",
                    ["state"] = false,
                    ["replace"] = true,
                },
                item));

        log.Clear();
        provider.RouterReportsNewRouteInformation(
            new RouteInformation(uri: WidgetsTestUtils.ParseUri("b"), state: false),
            type: RouteInformationReportingType.Navigate);
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "b",
                    ["state"] = false,
                    ["replace"] = false,
                },
                item));
    }

    [Fact(DisplayName =
        "PlatformRouteInformationProvider does not push new entry if query parameters are semantically the same")]
    public void PlatformRouteInformationProviderDoesNotPushNewEntryIfQueryParametersAreSemantica()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];
        SystemChannels.Navigation.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });
        var initial = new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial?a=ws/abcd"));
        var provider = new PlatformRouteInformationProvider(initialRouteInformation: initial);
        tester.AddTearDown(() => provider.Dispose());
        // Make sure engine is updated with initial route
        provider.RouterReportsNewRouteInformation(initial);
        log.Clear();

        provider.RouterReportsNewRouteInformation(new RouteInformation(uri: WidgetsTestUtils.MakeUri(
            path: "initial",
            queryParameters: new Dictionary<string, object?>
            {
                ["a"] = "ws/abcd",
            })));
        Assert.Equal("initial?a=ws%2Fabcd", provider.Value.Uri.OriginalString);
        // should use `replace: true`
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "initial?a=ws%2Fabcd",
                    ["state"] = null,
                    ["replace"] = true,
                },
                item));
        log.Clear();

        provider.RouterReportsNewRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial?a=1&b=2")));
        log.Clear();

        // Change query parameters order
        provider.RouterReportsNewRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial?b=2&a=1")));
        // should use `replace: true`
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "initial?b=2&a=1",
                    ["state"] = null,
                    ["replace"] = true,
                },
                item));
        log.Clear();

        provider.RouterReportsNewRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial?a=1&a=2")));
        log.Clear();

        // Change query parameters order for same key
        provider.RouterReportsNewRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial?a=2&a=1")));
        // should use `replace: true`
        Assert.Collection(
            log,
            item => WidgetsTestUtils.AssertMethodCall("selectMultiEntryHistory", null, item),
            item => WidgetsTestUtils.AssertMethodCall(
                "routeInformationUpdated",
                new Dictionary<string, object?>
                {
                    ["uri"] = "initial?a=2&a=1",
                    ["state"] = null,
                    ["replace"] = true,
                },
                item));
        log.Clear();
    }

    [Fact(DisplayName = "RootBackButtonDispatcher works")]
    public void RootBackButtonDispatcherWorks()
    {
        using var tester = new FrameworkDartTester();
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        var provider = new PlatformRouteInformationProvider(
            initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "initial")));
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleRouterDelegate(
            reportConfiguration: true,
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)));
        tester.AddTearDown(() => @delegate.Dispose());
        @delegate.OnPopRoute = () =>
        {
            @delegate.SetRouteInformation(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
            return Task.FromResult(true);
        };

        tester.PumpWidget(WidgetsApp.Router(
            color: _kWhite,
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate));
        Finds.OneWidget(Find.Text("initial"));

        // Pop route through the message channel.
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        WidgetsTestUtils.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.Pump();
        Finds.OneWidget(Find.Text("popped"));
    }

    [Fact(DisplayName = "BackButtonListener takes priority over root back dispatcher")]
    public void BackButtonListenerTakesPriorityOverRootBackDispatcher()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                // Creates the sub-router.
                return new Column(
                    children:
                    [
                        new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                        new BackButtonListener(
                            child: new Container(),
                            onBackButtonPressed: () =>
                            {
                                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                    "popped inner1")));
                                return Task.FromResult(true);
                            }),
                    ]);
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));

        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner1"));
    }

    [Fact(DisplayName = "BackButtonListener updates callback if it has been changed")]
    public void BackButtonListenerUpdatesCallbackIfItHasBeenChanged()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        var routerDelegate = new SimpleRouterDelegate();
        routerDelegate.Builder = (context, information) =>
        {
            // Creates the sub-router.
            return new Column(
                children:
                [
                    new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                    new BackButtonListener(
                        child: new Container(),
                        onBackButtonPressed: () =>
                        {
                            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("first callback")));
                            return Task.FromResult(true);
                        }),
                ]);
        };
        routerDelegate.OnPopRoute = () =>
        {
            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
            return Task.FromResult(true);
        };
        tester.AddTearDown(() => routerDelegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: routerDelegate)));

        routerDelegate.Builder = (context, information) =>
        {
            // Creates the sub-router.
            return new Column(
                children:
                [
                    new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                    new BackButtonListener(
                        child: new Container(),
                        onBackButtonPressed: () =>
                        {
                            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("second callback")));
                            return Task.FromResult(true);
                        }),
                ]);
        };
        routerDelegate.OnPopRoute = () =>
        {
            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
            return Task.FromResult(true);
        };

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: routerDelegate)));
        tester.Pump();
        outerDispatcher.InvokeCallback(Task.FromResult(false));
        tester.Pump();
        Finds.OneWidget(Find.Text("second callback"));
    }

    [Fact(DisplayName = "Nested backButtonListener should take priority")]
    public void NestedBackButtonListenerShouldTakePriority()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                // Creates the sub-router.
                return new Column(
                    children:
                    [
                        new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                        new BackButtonListener(
                            child: new BackButtonListener(
                                child: new Container(),
                                onBackButtonPressed: () =>
                                {
                                    provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                        "popped inner2")));
                                    return Task.FromResult(true);
                                }),
                            onBackButtonPressed: () =>
                            {
                                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                    "popped inner1")));
                                return Task.FromResult(true);
                            }),
                    ]);
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));

        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner2"));
    }

    [Fact(DisplayName = "Nested backButtonListener that returns false should call next on the line")]
    public void NestedBackButtonListenerThatReturnsFalseShouldCallNextOnTheLine()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                // Creates the sub-router.
                return new Column(
                    children:
                    [
                        new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                        new BackButtonListener(
                            child: new BackButtonListener(
                                child: new Container(),
                                onBackButtonPressed: () =>
                                {
                                    provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                        "popped inner2")));
                                    return Task.FromResult(false);
                                }),
                            onBackButtonPressed: () =>
                            {
                                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                                    "popped inner1")));
                                return Task.FromResult(true);
                            }),
                    ]);
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate)));
        Finds.OneWidget(Find.Text("initial"));

        bool result = false;
        result = outerDispatcher.InvokeCallback(Task.FromResult(false)).Await();
        Assert.True(result);
        tester.Pump();
        Finds.OneWidget(Find.Text("popped inner1"));
    }

    [Fact(DisplayName = "`didUpdateWidget` test")]
    public void DidUpdateWidgetTest()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher outerDispatcher = new RootBackButtonDispatcher();
        StateSetter setState = null!;
        string location = "first callback";
        var routerDelegate = new SimpleRouterDelegate();
        routerDelegate.Builder = (context, information) =>
        {
            // Creates the sub-router.
            return new Column(
                children:
                [
                    new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
                    new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new BackButtonListener(
                            child: new Container(),
                            onBackButtonPressed: () =>
                            {
                                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri(location)));
                                return Task.FromResult(true);
                            });
                    }),
                ]);
        };
        routerDelegate.OnPopRoute = () =>
        {
            provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped outer")));
            return Task.FromResult(true);
        };
        tester.AddTearDown(() => routerDelegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            backButtonDispatcher: outerDispatcher,
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: routerDelegate)));

        // Only update BackButtonListener widget.
        setState(() => location = "second callback");

        tester.Pump();
        outerDispatcher.InvokeCallback(Task.FromResult(false));
        tester.Pump();
        Finds.OneWidget(Find.Text("second callback"));
    }

    [Fact(DisplayName = "Router reports location if it is different from location given by OS")]
    public void RouterReportsLocationIfItIsDifferentFromLocationGivenByOS()
    {
        using var tester = new FrameworkDartTester();
        List<RouteInformation> reportedRouteInformation = [];
        var provider = new SimpleRouteInformationProvider(onRouterReport: (info, type) => reportedRouteInformation.Add(
            info));
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("/home")));
        tester.AddTearDown(() => provider.Dispose());
        var @delegate = new SimpleRouterDelegate(
            builder: (_, info) => new Text($"Current route: {info?.Uri}"),
            reportConfiguration: true);
        tester.AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(BuildBoilerPlate(new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new RedirectingInformationParser(new Dictionary<string, RouteInformation>
            {
                ["/doesNotExist"] = new RouteInformation(uri: WidgetsTestUtils.ParseUri("/404")),
            }),
            routerDelegate: @delegate)));

        Finds.OneWidget(Find.Text("Current route: /home"));
        Assert.Equal("/home", reportedRouteInformation.Single().Uri.OriginalString);

        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("/doesNotExist")));
        tester.Pump();

        Finds.OneWidget(Find.Text("Current route: /404"));
        Assert.Equal("/404", reportedRouteInformation[1].Uri.OriginalString);
    }

    [Fact(DisplayName = "RouterInformationParser can look up dependencies and reparse")]
    public void RouterInformationParserCanLookUpDependenciesAndReparse()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher dispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        int expectedMaxLines = 1;
        bool parserCalled = false;
        Widget router = new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new CustomRouteInformationParser((information, context) =>
            {
                parserCalled = true;
                DefaultTextStyle style = DefaultTextStyle.Of(context);
                return new RouteInformation(uri: WidgetsTestUtils.ParseUri($"{style.MaxLines}"));
            }),
            routerDelegate: @delegate,
            backButtonDispatcher: dispatcher);
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: expectedMaxLines,
            child: router)));

        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        Assert.True(parserCalled);

        parserCalled = false;
        expectedMaxLines = 2;
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: expectedMaxLines,
            child: router)));
        tester.Pump();
        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        Assert.True(parserCalled);
    }

    [Fact(DisplayName = "RouterInformationParser can look up dependencies without reparsing")]
    public void RouterInformationParserCanLookUpDependenciesWithoutReparsing()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher dispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) => new Text(Uri.UnescapeDataString(information!.Uri.OriginalString)),
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        const int expectedMaxLines = 1;
        bool parserCalled = false;
        Widget router = new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new CustomRouteInformationParser((information, context) =>
            {
                parserCalled = true;
                DefaultTextStyle style = context.GetInheritedWidgetOfExactType<DefaultTextStyle>()!;
                return new RouteInformation(uri: WidgetsTestUtils.ParseUri($"{style.MaxLines}"));
            }),
            routerDelegate: @delegate,
            backButtonDispatcher: dispatcher);
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: expectedMaxLines,
            child: router)));

        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        Assert.True(parserCalled);

        parserCalled = false;
        const int newMaxLines = 2;
        // This rebuild should not trigger re-parsing.
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: newMaxLines,
            child: router)));
        tester.Pump();
        Finds.Nothing(Find.Text($"{newMaxLines}"));
        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        Assert.False(parserCalled);
    }

    [Fact(DisplayName = "Looks up dependencies in RouterDelegate does not trigger re-parsing")]
    public void LooksUpDependenciesInRouterDelegateDoesNotTriggerReParsing()
    {
        using var tester = new FrameworkDartTester();
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("initial")));
        BackButtonDispatcher dispatcher = new RootBackButtonDispatcher();
        var @delegate = new SimpleRouterDelegate(
            builder: (context, information) =>
            {
                DefaultTextStyle style = DefaultTextStyle.Of(context);
                return new Text($"{style.MaxLines}");
            },
            onPopRoute: () =>
            {
                provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("popped")));
                return Task.FromResult(true);
            });
        tester.AddTearDown(() => @delegate.Dispose());
        int expectedMaxLines = 1;
        bool parserCalled = false;
        Widget router = new Router<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new CustomRouteInformationParser((information, context) =>
            {
                parserCalled = true;
                return information;
            }),
            routerDelegate: @delegate,
            backButtonDispatcher: dispatcher);
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: expectedMaxLines,
            child: router)));

        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        // Initial route will be parsed regardless.
        Assert.True(parserCalled);

        parserCalled = false;
        expectedMaxLines = 2;
        tester.PumpWidget(BuildBoilerPlate(new DefaultTextStyle(
            style: new TextStyle(),
            maxLines: expectedMaxLines,
            child: router)));
        tester.Pump();
        Finds.OneWidget(Find.Text($"{expectedMaxLines}"));
        Assert.False(parserCalled);
    }

    [Fact(DisplayName = "Router can initialize with RouterConfig")]
    public void RouterCanInitializeWithRouterConfig()
    {
        using var tester = new FrameworkDartTester();
        const string expected = "text";
        var provider = new SimpleRouteInformationProvider();
        tester.AddTearDown(() => provider.Dispose());
        provider.SetValue(new RouteInformation(uri: WidgetsTestUtils.ParseUri("/")));
        var @delegate = new SimpleRouterDelegate(builder: (_, _) => new Text(expected));
        tester.AddTearDown(() => @delegate.Dispose());
        var config = new RouterConfig<RouteInformation>(
            routeInformationProvider: provider,
            routeInformationParser: new SimpleRouteInformationParser(),
            routerDelegate: @delegate,
            backButtonDispatcher: new RootBackButtonDispatcher());
        var router = Router.WithConfig(config: config);
        Assert.Equal(config.RouterDelegate, router.RouterDelegate);
        Assert.Equal(config.RouteInformationParser, router.RouteInformationParser);
        Assert.Equal(config.RouteInformationProvider, router.RouteInformationProvider);
        Assert.Equal(config.BackButtonDispatcher, router.BackButtonDispatcher);

        tester.PumpWidget(BuildBoilerPlate(router));

        Finds.OneWidget(Find.Text(expected));
    }

    [Fact(DisplayName = "RouteInformation uri api can produce correct uri from location")]
    public void CanProduceCorrectUriFromLocation()
    {
        var info1 = new RouteInformation(uri: WidgetsTestUtils.ParseUri("/a?abc=def&abc=jkl#mno"));
        Uri uri1 = info1.Uri;
        Assert.False(uri1.IsAbsoluteUri); // No scheme and no host.
        Assert.Equal("/a", uri1.DartPath());
        Assert.Equal("mno", uri1.DartFragment());
        Assert.Equal(1, uri1.DartQueryParametersAll().Count);
        Assert.Equal(2, uri1.DartQueryParametersAll()["abc"]!.Count);
        Assert.Equal("def", uri1.DartQueryParametersAll()["abc"]![0]);
        Assert.Equal("jkl", uri1.DartQueryParametersAll()["abc"]![1]);

        var info2 = new RouteInformation(uri: WidgetsTestUtils.ParseUri("1"));
        Uri uri2 = info2.Uri;
        Assert.False(uri2.IsAbsoluteUri);
        Assert.Equal("1", uri2.DartPath());
        Assert.Equal("", uri2.DartFragment());
        Assert.Equal(0, uri2.DartQueryParametersAll().Count);
    }

    [Fact(DisplayName = "RouteInformation uri api keeps the uri it was given")]
    public void KeepsTheUriItWasGiven()
    {
        var info1 = new RouteInformation(uri: WidgetsTestUtils.ParseUri("http://mydomain.com"));
        Assert.Equal("http://mydomain.com", info1.Uri.OriginalString);

        var info2 = new RouteInformation(uri: WidgetsTestUtils.ParseUri(
            "http://mydomain.com/abc?def=ghi&def=jkl#mno"));
        Assert.Equal("http://mydomain.com/abc?def=ghi&def=jkl#mno", info2.Uri.OriginalString);
    }

    [DebugOnlyFact(DisplayName = "X dispatches object creation in constructor")]
    public void XDispatchesObjectCreationInConstructor()
    {
        void CreateAndDispose()
        {
            new PlatformRouteInformationProvider(
                initialRouteInformation: new RouteInformation(uri: WidgetsTestUtils.ParseUri(
                "http://google.com"))).Dispose();
        }

        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<PlatformRouteInformationProvider>(CreateAndDispose));
    }

    private delegate Widget SimpleRouterDelegateBuilder(BuildContext context, RouteInformation? information);

    private delegate Task<bool> SimpleRouterDelegatePopRoute();

    private delegate bool SimpleNavigatorRouterDelegatePopPage<T>(Route route, T result);

    private delegate void RouterReportRouterInformation(RouteInformation information,
        RouteInformationReportingType type);

    private delegate RouteInformation CustomRouteInformationParserCallback(RouteInformation information,
        BuildContext context);

    private static Widget BuildBoilerPlate(Widget child)
    {
        return new TestWidgetsApp(home: child);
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

    private sealed class CustomRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public CustomRouteInformationParserCallback Callback { get; }

        public CustomRouteInformationParser(CustomRouteInformationParserCallback callback)
        {
            Callback = callback;
        }

        public override Task<RouteInformation> ParseRouteInformationWithDependencies(
            RouteInformation information,
            BuildContext context)
        {
            return Task.FromResult(Callback(information, context));
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class SimpleRouterDelegate : RouterDelegate<RouteInformation>
    {
        private RouteInformation? _routeInformation;

        public SimpleRouterDelegateBuilder? Builder { get; set; }

        public SimpleRouterDelegatePopRoute? OnPopRoute { get; set; }

        public bool ReportConfiguration { get; }

        public SimpleRouterDelegate(
            SimpleRouterDelegateBuilder? builder = null,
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

        public RouteInformation? RouteInformation => _routeInformation;

        // setter
        public void SetRouteInformation(RouteInformation? newValue)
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

        public override Task<bool> PopRoute()
        {
            return OnPopRoute?.Invoke() ?? Task.FromResult(true);
        }

        public override Widget Build(BuildContext context) => Builder!(context, RouteInformation);
    }

    private sealed class SimpleNavigatorRouterDelegate : PopNavigatorRouterDelegateMixin<RouteInformation>
    {
        public GlobalKey<NavigatorState> LocalNavigatorKey { get; set; } = new LabeledGlobalKey<NavigatorState>(null);

        public override GlobalKey<NavigatorState>? NavigatorKey => LocalNavigatorKey;

        private RouteInformation _routeInformation = null!;

        public SimpleRouterDelegateBuilder Builder { get; set; }

        public SimpleNavigatorRouterDelegatePopPage<object?> OnPopPage { get; set; }

        public SimpleNavigatorRouterDelegate(
            SimpleRouterDelegateBuilder builder,
            SimpleNavigatorRouterDelegatePopPage<object?> onPopPage)
        {
            Builder = builder;
            OnPopPage = onPopPage;
        }

        public RouteInformation RouteInformation => _routeInformation;

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return Task.CompletedTask;
        }

        private bool HandlePopPage(Route route, object? data)
        {
            return OnPopPage(route, data);
        }

        public override Widget Build(BuildContext context)
        {
            return new Navigator(
                key: LocalNavigatorKey,
                onPopPage: HandlePopPage,
                pages:
                [
                    new TestPage(child: new Text("base")),
                    new TestPage(
                        key: new ValueKey<string>(RouteInformation.Uri.OriginalString),
                        child: Builder(context, RouteInformation)),
                ]);
        }
    }

    private sealed class SimpleRouteInformationProvider : RouteInformationProvider
    {
        public RouterReportRouterInformation? OnRouterReport { get; set; }

        private RouteInformation _value = null!;

        public SimpleRouteInformationProvider(RouterReportRouterInformation? onRouterReport = null)
        {
            OnRouterReport = onRouterReport;
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public override RouteInformation Value => _value;

        // setter
        public void SetValue(RouteInformation newValue)
        {
            _value = newValue;
            NotifyListeners();
        }

        public override void RouterReportsNewRouteInformation(
            RouteInformation routeInformation,
            RouteInformationReportingType type = RouteInformationReportingType.None)
        {
            _value = routeInformation;
            OnRouterReport?.Invoke(routeInformation, type);
        }
    }

    private sealed class SimpleAsyncRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public Task<RouteInformation> ParsingFuture { get; set; } = null!;

        public SimpleAsyncRouteInformationParser()
        {
        }

        // Dart's Future.value, whose listeners run in a later microtask.
        private static Task<RouteInformation> Later(RouteInformation information)
        {
            var completer = new TaskCompletionSource<RouteInformation>();
            EventLoop.ScheduleMicrotask(() => completer.SetResult(information));
            return completer.Task;
        }

        public override Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            return ParsingFuture = Later(information);
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class CompleterRouteInformationParser : RouteInformationParser<RouteInformation>
    {
        public TaskCompletionSource<object?> Completer { get; set; } = null!;

        public CompleterRouteInformationParser()
        {
        }

        public override async Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            Completer = new TaskCompletionSource<object?>();
            await Completer.Task;
            return information;
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class SimpleAsyncRouterDelegate : RouterDelegate<RouteInformation>
    {
        private RouteInformation? _routeInformation;

        public SimpleRouterDelegateBuilder Builder { get; set; }

        public Task SetNewRouteFuture { get; set; } = null!;

        public SimpleAsyncRouterDelegate(SimpleRouterDelegateBuilder builder)
        {
            Builder = builder;
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public RouteInformation? RouteInformation => _routeInformation;

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            _routeInformation = configuration;
            return SetNewRouteFuture = Task.CompletedTask;
        }

        public override Task<bool> PopRoute()
        {
            return Task.FromResult<bool>(true);
        }

        public override Widget Build(BuildContext context) => Builder(context, RouteInformation);
    }

    private sealed class RedirectingInformationParser : RouteInformationParser<RouteInformation>
    {
        public Dictionary<string, RouteInformation> Redirects { get; }

        public RedirectingInformationParser(Dictionary<string, RouteInformation> redirects)
        {
            Redirects = redirects;
        }

        public override Task<RouteInformation> ParseRouteInformation(RouteInformation information)
        {
            return Task.FromResult(Redirects.GetValueOrDefault(information.Uri.OriginalString) ?? information);
        }

        public override RouteInformation? RestoreRouteInformation(RouteInformation configuration)
        {
            return configuration;
        }
    }

    private sealed class MutableRouterDelegate : RouterDelegate<RouteInformation>
    {
        public RouteInformation? LocalCurrentConfiguration { get; set; }

        public override RouteInformation? CurrentConfiguration => LocalCurrentConfiguration;

        public MutableRouterDelegate()
        {
            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                ChangeNotifier.MaybeDispatchObjectCreation(this);
            }
        }

        public override Task SetNewRoutePath(RouteInformation configuration)
        {
            LocalCurrentConfiguration = configuration;
            return Task.CompletedTask;
        }

        public void UpdateConfiguration(RouteInformation newConfig)
        {
            LocalCurrentConfiguration = newConfig;
            NotifyListeners();
        }

        public override Task<bool> PopRoute()
        {
            throw new NotImplementedException();
        }

        public override Widget Build(BuildContext context)
        {
            return new Text(LocalCurrentConfiguration?.Uri.OriginalString ?? "");
        }
    }

    private sealed class IntInheritedNotifier : InheritedNotifier<IValueListenable<int>>
    {
        public IntInheritedNotifier(IValueListenable<int>? notifier, Widget child, Key? key = null) : base(key: key,
            notifier: notifier, child: child)
        {
        }

        public static int Of(BuildContext context)
        {
            return context.DependOnInheritedWidgetOfExactType<IntInheritedNotifier>()!.Notifier!.Value;
        }
    }

    private sealed class StatefulTestButton : StatefulWidget
    {
        public Widget Child { get; }

        public Action? OnPressed { get; }

        public StatefulTestButton(Widget child, Action? onPressed = null)
        {
            Child = child;
            OnPressed = onPressed;
        }

        public override State CreateState() => new StatefulTestButtonState();
    }

    private sealed class StatefulTestButtonState : State<StatefulTestButton>
    {
        private bool _pressed = false;

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: () =>
                {
                    SetState(() => _pressed = !_pressed);
                    Widget.OnPressed?.Invoke();
                },
                child: Widget.Child);
        }
    }
}
