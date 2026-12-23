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

// Dart parity source: flutter/packages/flutter/test/gestures/monodrag_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MonodragUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "acceptGesture tolerates a null lastPendingEventTimestamp")]
    public void AcceptGestureToleratesANullLastPendingEventTimestamp()
    {
        // Regression test for https://github.com/flutter/flutter/issues/112403
        // and b/249091367
        DragGestureRecognizer recognizer = new VerticalDragGestureRecognizer();
        var @event = new PointerDownEvent(timestampUtc: default(DateTime) + TimeSpan.FromDays(10));

        Assert.Null(recognizer.DebugLastPendingEventTimestamp);

        InvokeProtected(recognizer, "AddAllowedPointer", @event);
        Assert.Equal(@event.TimestampUtc, recognizer.DebugLastPendingEventTimestamp);

        // Normal case: acceptGesture called and we have a last timestamp set.
        recognizer.AcceptGesture(@event.Pointer);
        Assert.Null(recognizer.DebugLastPendingEventTimestamp);

        // Reject the gesture to reset state and allow accepting it again.
        recognizer.RejectGesture(@event.Pointer);
        Assert.Null(recognizer.DebugLastPendingEventTimestamp);

        // Not entirely clear how this can happen, but the bugs mentioned above show
        // we can end up in this state empirically.
        recognizer.AcceptGesture(@event.Pointer);
        Assert.Null(recognizer.DebugLastPendingEventTimestamp);
    }

    [Fact(DisplayName =
        "DragGestureRecognizer should not dispatch drag callbacks when it wins the arena if "
        + "onlyAcceptDragOnThreshold is true and the threshold has not been met")]
    public void DragGestureRecognizerShouldNotDispatchDragCallbacksWhenItWinsTheArenaIfOnlyAccep()
    {
        using var tester = new GestureTester();
        var verticalDrag = new VerticalDragGestureRecognizer();
        List<string> dragCallbacks = [];
        verticalDrag.OnlyAcceptDragOnThreshold = true;
        verticalDrag.OnStart = details => dragCallbacks.Add("onStart");
        verticalDrag.OnUpdate = details => dragCallbacks.Add("onUpdate");
        verticalDrag.OnEnd = details => dragCallbacks.Add("onEnd");

        var down1 = new PointerDownEvent(pointer: 6, position: new Offset(10.0, 10.0));

        var up1 = new PointerUpEvent(pointer: 6, position: new Offset(10.0, 10.0));

        verticalDrag.AddPointer(down1);
        tester.CloseArena(down1.Pointer);
        tester.Route(down1);
        tester.Route(up1);
        Assert.True(dragCallbacks.Count == 0);
        verticalDrag.Dispose();
        dragCallbacks.Clear();
    }

    [Fact(DisplayName =
        "DragGestureRecognizer should dispatch drag callbacks when it wins the arena if "
        + "onlyAcceptDragOnThreshold is false and the threshold has not been met")]
    public void DragGestureRecognizerShouldDispatchDragCallbacksWhenItWinsTheArenaIfOnlyAcceptDr()
    {
        using var tester = new GestureTester();
        var verticalDrag = new VerticalDragGestureRecognizer();
        List<string> dragCallbacks = [];
        verticalDrag.OnlyAcceptDragOnThreshold = false;
        verticalDrag.OnStart = details => dragCallbacks.Add("onStart");
        verticalDrag.OnUpdate = details => dragCallbacks.Add("onUpdate");
        verticalDrag.OnEnd = details => dragCallbacks.Add("onEnd");

        var down1 = new PointerDownEvent(pointer: 6, position: new Offset(10.0, 10.0));

        var up1 = new PointerUpEvent(pointer: 6, position: new Offset(10.0, 10.0));

        verticalDrag.AddPointer(down1);
        tester.CloseArena(down1.Pointer);
        tester.Route(down1);
        tester.Route(up1);
        Assert.False(dragCallbacks.Count == 0);
        Assert.Equal((string[])["onStart", "onEnd"], dragCallbacks);
        verticalDrag.Dispose();
        dragCallbacks.Clear();
    }

    [Fact(DisplayName = "DragGestureRecognizer can be subclassed to beat a CustomScrollView in the arena")]
    public void DragGestureRecognizerCanBeSubclassedToBeatACustomScrollViewInTheArena()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTargetKey = new LabeledGlobalKey<State>(null);
        bool wasPanStartCalled = false;

        // Pump a tree with panable widget inside a CustomScrollView. The CustomScrollView
        // has a more aggressive drag recognizer that will typically beat other drag
        // recognizers in the arena. This pan recognizer uses a smaller threshold to
        // accept the gesture, that should make it win the arena.
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverToBoxAdapter(child: new RawGestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    gestures: new Dictionary<Type, IGestureRecognizerFactory>
                    {
                        [typeof(EagerPanGestureRecognizer)] =
                            new GestureRecognizerFactoryWithHandlers<EagerPanGestureRecognizer>(
                            () => new EagerPanGestureRecognizer(),
                            recognizer => recognizer.OnStart = details => wasPanStartCalled = true),
                    },
                    child: new SizedBox(key: tapTargetKey, width: 100.0, height: 100.0))),
            ])));

        // Tap down on the tap target inside the gesture recognizer.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(tapTargetKey)),
            kind: PointerDeviceKind.Touch);
        tester.Pump();

        // Move the pointer predominantly on the x-axis, with a y-axis movement that
        // is sufficient bigger so that both the CustomScrollScrollView and the
        // pan gesture recognizer want to accept the gesture.
        gesture.MoveBy(new Offset(30.0, GestureConstants.TouchSlop + 1.0));
        tester.Pump();

        // Ensure our gesture recognizer won the arena.
        Assert.True(wasPanStartCalled);
    }

    private sealed class EagerPanGestureRecognizer : PanGestureRecognizer
    {
        public override bool HasSufficientGlobalDistanceToAccept(
            PointerDeviceKind pointerDeviceKind,
            double? deviceTouchSlop)
        {
            return Math.Abs(GlobalDistanceMoved) > PointerEventUtils.ComputeHitSlop(
                pointerDeviceKind,
                GestureSettings);
        }

        public override bool IsFlingGesture(VelocityEstimate estimate, PointerDeviceKind kind)
        {
            double minVelocity = MinFlingVelocity ?? GestureConstants.MinFlingVelocity;
            double minDistance = MinFlingDistance ?? PointerEventUtils.ComputeHitSlop(kind, GestureSettings);
            return estimate.PixelsPerSecond.DistanceSquared > minVelocity * minVelocity
                && estimate.Offset.DistanceSquared > minDistance * minDistance;
        }

        public override DragEndDetails? ConsiderFling(VelocityEstimate estimate, PointerDeviceKind kind)
        {
            if (!IsFlingGesture(estimate, kind))
            {
                return null;
            }
            double maxVelocity = MaxFlingVelocity ?? GestureConstants.MaxFlingVelocity;
            double dy = CurveFormat.ClampDouble(estimate.PixelsPerSecond.Dy, -maxVelocity, maxVelocity);
            return new DragEndDetails(
                velocity: new Velocity(PixelsPerSecond: new Offset(0.0, dy)),
                primaryVelocity: dy,
                globalPosition: LastPosition.Global,
                localPosition: LastPosition.Local);
        }
    }
}
