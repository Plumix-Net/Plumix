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

// Dart parity source: flutter/packages/flutter/test/gestures/multidrag_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultidragUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MultiDrag: moving before delay rejects")]
    public void MultiDragMovingBeforeDelayRejects()
    {
        using var tester = new GestureTester();
        var drag = new DelayedMultiDragGestureRecognizer();

        bool didStartDrag = false;
        drag.OnStart = position =>
        {
            didStartDrag = true;
            return new TestDrag();
        };

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        tester.Async.FlushMicrotasks();
        Assert.False(didStartDrag);
        tester.Route(pointer.Move(new Offset(20.0, 60.0)));
        // move more than touch slop before delay expires
        Assert.False(didStartDrag);
        tester.Async.Elapse(GestureConstants.LongPressTimeout * 2);
        // expire delay
        Assert.False(didStartDrag);
        tester.Route(pointer.Move(new Offset(30.0, 120.0)));
        // move some more after delay expires
        Assert.False(didStartDrag);
        drag.Dispose();
    }

    [Fact(DisplayName = "MultiDrag: delay triggers")]
    public void MultiDragDelayTriggers()
    {
        using var tester = new GestureTester();
        var drag = new DelayedMultiDragGestureRecognizer();

        bool didStartDrag = false;
        drag.OnStart = position =>
        {
            didStartDrag = true;
            return new TestDrag();
        };

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        tester.Async.FlushMicrotasks();
        Assert.False(didStartDrag);
        tester.Route(pointer.Move(new Offset(20.0, 20.0)));
        // move less than touch slop before delay expires
        Assert.False(didStartDrag);
        tester.Async.Elapse(GestureConstants.LongPressTimeout * 2);
        // expire delay
        Assert.True(didStartDrag);
        tester.Route(pointer.Move(new Offset(30.0, 70.0)));
        // move more than touch slop after delay expires
        Assert.True(didStartDrag);
        drag.Dispose();
    }

    [Fact(DisplayName = "MultiDrag: can filter based on device kind")]
    public void MultiDragCanFilterBasedOnDeviceKind()
    {
        using var tester = new GestureTester();
        var drag = new DelayedMultiDragGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Touch]) };

        bool didStartDrag = false;
        drag.OnStart = position =>
        {
            didStartDrag = true;
            return new TestDrag();
        };

        var mousePointer = new TestPointer(5, PointerDeviceKind.Mouse);
        PointerDownEvent down = mousePointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        tester.Async.FlushMicrotasks();
        Assert.False(didStartDrag);
        tester.Route(mousePointer.Move(new Offset(20.0, 20.0)));
        // move less than touch slop before delay expires
        Assert.False(didStartDrag);
        tester.Async.Elapse(GestureConstants.LongPressTimeout * 2);
        // expire delay
        // Still false because it shouldn't recognize mouse events.
        Assert.False(didStartDrag);
        tester.Route(mousePointer.Move(new Offset(30.0, 70.0)));
        // move more than touch slop after delay expires
        // And still false.
        Assert.False(didStartDrag);
        drag.Dispose();
    }

    [Fact(DisplayName = "allowedButtonsFilter should work the same when null or not specified")]
    public void AllowedButtonsFilterShouldWorkTheSameWhenNullOrNotSpecified()
    {
        // Regression test for https://github.com/flutter/flutter/pull/122227
        var recognizer1 = new ImmediateMultiDragGestureRecognizer();
        var recognizer2 = new ImmediateMultiDragGestureRecognizer(allowedButtonsFilter: null);

        // We want to test _allowedButtonsFilter, which is called in this method.
        var allowedPointer = new PointerDownEvent(timestampUtc: default(DateTime) + TimeSpan.FromDays(10));
        // ignore: invalid_use_of_protected_member
        Assert.True((bool)InvokeProtected(recognizer1, "IsPointerAllowed", allowedPointer)!);
        // ignore: invalid_use_of_protected_member
        Assert.True((bool)InvokeProtected(recognizer2, "IsPointerAllowed", allowedPointer)!);

        var rejectedPointer = new PointerDownEvent(timestampUtc: default(DateTime)
            + TimeSpan.FromDays(10), buttons: PointerButtons.Tertiary);
        // ignore: invalid_use_of_protected_member
        Assert.False((bool)InvokeProtected(recognizer1, "IsPointerAllowed", rejectedPointer)!);
        // ignore: invalid_use_of_protected_member
        Assert.False((bool)InvokeProtected(recognizer2, "IsPointerAllowed", rejectedPointer)!);
    }

    private sealed class TestDrag : Drag
    {
    }
}
