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

// Dart parity source: flutter/packages/flutter/test/gestures/multitap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultitapUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Should recognize pan")]
    public void ShouldRecognizePan()
    {
        using var tester = new GestureTester();
        var tap = new MultiTapGestureRecognizer(longTapDelay: GestureConstants.LongPressTimeout);

        List<string> log = [];

        tap.OnTapDown = (pointer, details) => log.Add($"tap-down {pointer}");
        tap.OnTapUp = (pointer, details) => log.Add($"tap-up {pointer}");
        tap.OnTap = pointer => log.Add($"tap {pointer}");
        tap.OnLongTapDown = (pointer, details) => log.Add($"long-tap-down {pointer}");
        tap.OnTapCancel = pointer => log.Add($"tap-cancel {pointer}");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(new Offset(10.0, 10.0));
        tap.AddPointer(down5);
        tester.CloseArena(5);
        Assert.Equal((string[])["tap-down 5"], log);
        log.Clear();
        tester.Route(down5);
        Assert.Empty(log);

        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(new Offset(15.0, 15.0));
        tap.AddPointer(down6);
        tester.CloseArena(6);
        Assert.Equal((string[])["tap-down 6"], log);
        log.Clear();
        tester.Route(down6);
        Assert.Empty(log);

        tester.Route(pointer5.Move(new Offset(11.0, 12.0)));
        Assert.Empty(log);

        tester.Route(pointer6.Move(new Offset(14.0, 13.0)));
        Assert.Empty(log);

        tester.Route(pointer5.Up());
        Assert.Equal((string[])["tap-up 5", "tap 5"], log);
        log.Clear();

        tester.Async.Elapse(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        Assert.Equal((string[])["long-tap-down 6"], log);
        log.Clear();

        tester.Route(pointer6.Move(new Offset(40.0, 30.0)));
        // move more than kTouchSlop from 15.0,15.0
        Assert.Equal((string[])["tap-cancel 6"], log);
        log.Clear();

        tester.Route(pointer6.Up());
        Assert.Empty(log);

        tap.Dispose();
    }

    [Fact(DisplayName = "Can filter based on device kind")]
    public void CanFilterBasedOnDeviceKind()
    {
        using var tester = new GestureTester();
        var tap = new MultiTapGestureRecognizer(
            longTapDelay: GestureConstants.LongPressTimeout) { SupportedDevices =
                new HashSet<PointerDeviceKind>((PointerDeviceKind[])[PointerDeviceKind.Touch]) };

        List<string> log = [];

        tap.OnTapDown = (pointer, details) => log.Add($"tap-down {pointer}");
        tap.OnTapUp = (pointer, details) => log.Add($"tap-up {pointer}");
        tap.OnTap = pointer => log.Add($"tap {pointer}");
        tap.OnLongTapDown = (pointer, details) => log.Add($"long-tap-down {pointer}");
        tap.OnTapCancel = pointer => log.Add($"tap-cancel {pointer}");

        var touchPointer5 = new TestPointer(5);
        PointerDownEvent down5 = touchPointer5.Down(new Offset(10.0, 10.0));
        tap.AddPointer(down5);
        tester.CloseArena(5);
        Assert.Equal((string[])["tap-down 5"], log);
        log.Clear();
        tester.Route(down5);
        Assert.Empty(log);

        var mousePointer6 = new TestPointer(6, PointerDeviceKind.Mouse);
        PointerDownEvent down6 = mousePointer6.Down(new Offset(20.0, 20.0));
        tap.AddPointer(down6);
        tester.CloseArena(6);
        // Mouse down should be ignored by the recognizer.
        Assert.Empty(log);

        var touchPointer7 = new TestPointer(7);
        PointerDownEvent down7 = touchPointer7.Down(new Offset(15.0, 15.0));
        tap.AddPointer(down7);
        tester.CloseArena(7);
        Assert.Equal((string[])["tap-down 7"], log);
        log.Clear();
        tester.Route(down7);
        Assert.Empty(log);

        tester.Route(touchPointer5.Move(new Offset(11.0, 12.0)));
        Assert.Empty(log);

        // Move within the [kTouchSlop] range.
        tester.Route(mousePointer6.Move(new Offset(21.0, 18.0)));
        // Move beyond the slop range.
        tester.Route(mousePointer6.Move(new Offset(50.0, 40.0)));
        // Neither triggers any event because they originate from a mouse.
        Assert.Empty(log);

        tester.Route(touchPointer7.Move(new Offset(14.0, 13.0)));
        Assert.Empty(log);

        tester.Route(touchPointer5.Up());
        Assert.Equal((string[])["tap-up 5", "tap 5"], log);
        log.Clear();

        // Mouse up should be ignored.
        tester.Route(mousePointer6.Up());
        Assert.Empty(log);

        tester.Async.Elapse(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        // Only the touch pointer (7) triggers a long-tap, not the mouse pointer (6).
        Assert.Equal((string[])["long-tap-down 7"], log);
        log.Clear();

        tester.Route(touchPointer7.Move(new Offset(40.0, 30.0)));
        // move more than kTouchSlop from 15.0,15.0
        Assert.Equal((string[])["tap-cancel 7"], log);
        log.Clear();

        tap.Dispose();
    }
}
