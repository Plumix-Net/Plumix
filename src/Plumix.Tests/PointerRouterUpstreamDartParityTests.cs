using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/gestures/pointer_router_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PointerRouterUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Supports re-entrant cancellation")]
    public void SupportsReEntrantCancellation()
    {
        bool callbackRan = false;
        void Callback(PointerEvent @event)
        {
            callbackRan = true;
        }

        var router = new PointerRouter();
        router.AddRoute(2, @event => router.RemoveRoute(2, Callback));
        router.AddRoute(2, Callback);
        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.False(callbackRan);
    }

    [Fact(DisplayName = "Supports global callbacks")]
    public void SupportsGlobalCallbacks()
    {
        bool secondCallbackRan = false;
        void SecondCallback(PointerEvent @event)
        {
            secondCallbackRan = true;
        }

        bool firstCallbackRan = false;
        var router = new PointerRouter();
        router.AddGlobalRoute(@event =>
        {
            firstCallbackRan = true;
            router.AddGlobalRoute(SecondCallback);
        });

        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.True(firstCallbackRan);
        Assert.False(secondCallbackRan);
    }

    [Fact(DisplayName = "Supports re-entrant global cancellation")]
    public void SupportsReEntrantGlobalCancellation()
    {
        bool callbackRan = false;
        void Callback(PointerEvent @event)
        {
            callbackRan = true;
        }

        var router = new PointerRouter();
        router.AddGlobalRoute(@event => router.RemoveGlobalRoute(Callback));
        router.AddGlobalRoute(Callback);
        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.False(callbackRan);
    }

    [Fact(DisplayName = "Per-pointer callbacks cannot re-entrantly add global routes")]
    public void PerPointerCallbacksCannotReEntrantlyAddGlobalRoutes()
    {
        bool callbackRan = false;
        void Callback(PointerEvent @event)
        {
            callbackRan = true;
        }

        var router = new PointerRouter();
        bool perPointerCallbackRan = false;
        router.AddRoute(
            2,
            @event =>
            {
                perPointerCallbackRan = true;
                router.AddGlobalRoute(Callback);
            });
        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.True(perPointerCallbackRan);
        Assert.False(callbackRan);
    }

    [Fact(DisplayName = "Per-pointer callbacks happen before global callbacks")]
    public void PerPointerCallbacksHappenBeforeGlobalCallbacks()
    {
        List<string> log = [];
        var router = new PointerRouter();
        router.AddGlobalRoute(@event => log.Add("global 1"));
        router.AddRoute(2, @event => log.Add("per-pointer 1"));
        router.AddGlobalRoute(@event => log.Add("global 2"));
        router.AddRoute(2, @event => log.Add("per-pointer 2"));
        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.Equal((string[])["per-pointer 1", "per-pointer 2", "global 1", "global 2"], log);
    }

    [DebugOnlyFact(DisplayName = "Exceptions do not stop pointer routing")]
    public void ExceptionsDoNotStopPointerRouting()
    {
        List<string> log = [];
        var router = new PointerRouter();
        router.AddRoute(2, @event => log.Add("per-pointer 1"));
        router.AddRoute(
            2,
            @event =>
            {
                log.Add("per-pointer 2");
                throw new Exception("Having a bad day!");
            });
        router.AddRoute(2, @event => log.Add("per-pointer 3"));

        FlutterExceptionHandler? previousErrorHandler = FlutterError.OnError;
        FlutterError.OnError = details => log.Add("error report");

        var pointer2 = new TestPointer(2);
        router.Route(pointer2.Down(Offset.Zero));
        Assert.Equal((string[])["per-pointer 1", "per-pointer 2", "error report", "per-pointer 3"], log);

        FlutterError.OnError = previousErrorHandler;
    }

    [DebugOnlyFact(DisplayName = "Exceptions include router, route & event")]
    public void ExceptionsIncludeRouterRouteEvent()
    {
        // Dart's test adds the route and never routes an event, so none of its expectations run; this routes one.
        FlutterErrorDetails? details = null;
        FlutterExceptionHandler? previousErrorHandler = FlutterError.OnError;
        AddTearDown(() => FlutterError.OnError = previousErrorHandler);
        FlutterError.OnError = reported => details = reported;
        var router = new PointerRouter();
        router.AddRoute(2, @event => throw new Exception("Pointer exception"));
        router.Route(new PointerDownEvent(pointer: 2));
        FlutterError.OnError = previousErrorHandler;

        List<string> information = details!.InformationCollector!().Select(node => node.ToString()).ToList();
        Assert.StartsWith("router: ", information[0]);
        Assert.StartsWith("route: ", information[1]);
        Assert.Matches("^event: PointerDownEvent#[a-zA-Z0-9]{5}\\(position: Offset\\(0.0, 0.0\\)\\)$", information[2]);
    }
}
