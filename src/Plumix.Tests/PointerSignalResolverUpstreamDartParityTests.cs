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

// Dart parity source: flutter/packages/flutter/test/gestures/pointer_signal_resolver_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PointerSignalResolverUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Resolving with no entries should be a no-op")]
    public void ResolvingWithNoEntriesShouldBeANoOp()
    {
        var tester = new PointerSignalTester();
        tester.Resolver.Resolve(tester.Event);
    }

    [Fact(DisplayName = "Resolving with no entries should notify engine of no-op")]
    public void ResolvingWithNoEntriesShouldNotifyEngineOfNoOp()
    {
        bool allowedPlatformDefault = false;
        var tester = new PointerSignalTester();
        tester.Event = new PointerScrollEvent(
            onRespond: allowPlatformDefault => allowedPlatformDefault = allowPlatformDefault);
        tester.Resolver.Resolve(tester.Event);
        Assert.True(allowedPlatformDefault, "Should have called respond with allowPlatformDefault: true");
    }

    [Fact(DisplayName = "First entry should always win")]
    public void FirstEntryShouldAlwaysWin()
    {
        var tester = new PointerSignalTester();
        TestPointerSignalListener first = tester.AddListener();
        TestPointerSignalListener second = tester.AddListener();
        tester.Resolve();
        Assert.True(first.CallbackRan);
        Assert.False(second.CallbackRan);
    }

    [Fact(DisplayName = "Re-use after resolve should work")]
    public void ReUseAfterResolveShouldWork()
    {
        var tester = new PointerSignalTester();
        TestPointerSignalListener first = tester.AddListener();
        TestPointerSignalListener second = tester.AddListener();
        tester.Resolve();
        Assert.True(first.CallbackRan);
        Assert.False(second.CallbackRan);

        TestPointerSignalListener newEventListener = tester.AddListener();
        tester.Resolve();
        Assert.True(newEventListener.CallbackRan);
        // Nothing should have changed for the previous event's listeners.
        Assert.True(first.CallbackRan);
        Assert.False(second.CallbackRan);
    }

    private sealed class TestPointerSignalListener
    {
        public PointerSignalEvent Event { get; }

        public bool CallbackRan { get; set; } = false;

        public TestPointerSignalListener(PointerSignalEvent @event)
        {
            Event = @event;
        }

        public void Callback(PointerSignalEvent @event)
        {
            Assert.Equal(this.Event, @event);
            Assert.False(CallbackRan);
            CallbackRan = true;
        }
    }

    private sealed class PointerSignalTester
    {
        public PointerSignalResolver Resolver { get; } = new PointerSignalResolver();

        public PointerSignalEvent Event { get; set; } = new PointerScrollEvent();

        public TestPointerSignalListener AddListener()
        {
            var listener = new TestPointerSignalListener(Event);
            Resolver.Register(Event, listener.Callback);
            return listener;
        }

        public void Resolve()
        {
            Resolver.Resolve(Event);
            Event = new PointerScrollEvent();
        }
    }
}
