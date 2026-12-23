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

// Dart parity source: flutter/packages/flutter/test/gestures/drag_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DragUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Should recognize pan")]
    public void ShouldRecognizePan()
    {
        using var tester = new GestureTester();
        var pan = new PanGestureRecognizer();
        var tap = new TapGestureRecognizer();
        tap.OnTap = () => { };

        bool didStartPan = false;
        pan.OnStart = _ => didStartPan = true;

        Offset? updatedScrollDelta = null;
        pan.OnUpdate = details => updatedScrollDelta = details.Delta;

        bool didEndPan = false;
        pan.OnEnd = details => didEndPan = true;

        bool didTap = false;
        tap.OnTap = () => didTap = true;

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        pan.AddPointer(down);
        tap.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.False(didEndPan);
        Assert.False(didTap);

        tester.Route(down);
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.False(didEndPan);
        Assert.False(didTap);

        // touch should give up when it hits kTouchSlop, which was 18.0 when this test was last updated.
        tester.Route(pointer.Move(new Offset(20.0, 20.0)));
        // moved 10 horizontally and 10 vertically which is 14 total
        Assert.False(didStartPan);
        // 14 < 18
        tester.Route(pointer.Move(new Offset(20.0, 30.0)));
        // moved 10 horizontally and 20 vertically which is 22 total
        Assert.True(didStartPan);
        // 22 > 18
        didStartPan = false;
        Assert.False(didEndPan);
        Assert.False(didTap);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartPan);
        Assert.Equal(new Offset(0.0, -5.0), updatedScrollDelta);
        updatedScrollDelta = null;
        Assert.False(didEndPan);
        Assert.False(didTap);

        tester.Route(pointer.Up());
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.True(didEndPan);
        didEndPan = false;
        Assert.False(didTap);
    }

    [Fact(DisplayName = "Should report most recent point to onStart by default")]
    public void ShouldReportMostRecentPointToOnStartByDefault()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        var competingDrag = new VerticalDragGestureRecognizer();
        competingDrag.OnStart = _ => { };

        Offset positionAtOnStart = default;
        drag.OnStart = details => positionAtOnStart = details.GlobalPosition;

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        competingDrag.AddPointer(down);
        tester.CloseArena(5);
        tester.Route(down);

        tester.Route(pointer.Move(new Offset(30.0, 0.0)));
        Assert.Equal(new Offset(30.0, 00.0), positionAtOnStart);
    }

    [Fact(DisplayName = "Should report most recent point to onStart with a start configuration")]
    public void ShouldReportMostRecentPointToOnStartWithAStartConfiguration()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        var competingDrag = new VerticalDragGestureRecognizer();
        competingDrag.OnStart = _ => { };

        Offset? positionAtOnStart = null;
        drag.OnStart = details => positionAtOnStart = details.GlobalPosition;
        Offset? updateOffset = null;
        drag.OnUpdate = details => updateOffset = details.GlobalPosition;

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        competingDrag.AddPointer(down);
        tester.CloseArena(5);
        tester.Route(down);

        tester.Route(pointer.Move(new Offset(30.0, 0.0)));

        Assert.Equal(new Offset(30.0, 0.0), positionAtOnStart);
        Assert.Null(updateOffset);
    }

    [Fact(DisplayName = "Should recognize drag")]
    public void ShouldRecognizeDrag()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;

        bool didStartDrag = false;
        drag.OnStart = _ => didStartDrag = true;

        double? updatedDelta = null;
        drag.OnUpdate = details => updatedDelta = details.PrimaryDelta;

        bool didEndDrag = false;
        drag.OnEnd = details => didEndDrag = true;

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(down);
        Assert.True(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.True(didStartDrag);
        didStartDrag = false;
        Assert.Equal(10.0, updatedDelta);
        updatedDelta = null;
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartDrag);
        Assert.Equal(0.0, updatedDelta);
        updatedDelta = null;
        Assert.False(didEndDrag);

        tester.Route(pointer.Up());
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.True(didEndDrag);
        didEndDrag = false;
    }

    [Fact(DisplayName = "Should reject mouse drag when configured to ignore mouse pointers - Horizontal")]
    public void ShouldRejectMouseDragWhenConfiguredToIgnoreMousePointersHorizontal()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Touch]) };
        drag.DragStartBehavior = DragStartBehavior.Down;

        bool didStartDrag = false;
        drag.OnStart = _ => didStartDrag = true;

        double? updatedDelta = null;
        drag.OnUpdate = details => updatedDelta = details.PrimaryDelta;

        bool didEndDrag = false;
        drag.OnEnd = details => didEndDrag = true;

        var pointer = new TestPointer(5, PointerDeviceKind.Mouse);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(down);
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Up());
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);
    }

    [Fact(DisplayName = "Should reject mouse drag when configured to ignore mouse pointers - Vertical")]
    public void ShouldRejectMouseDragWhenConfiguredToIgnoreMousePointersVertical()
    {
        using var tester = new GestureTester();
        var drag = new VerticalDragGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Touch]) };
        drag.DragStartBehavior = DragStartBehavior.Down;

        bool didStartDrag = false;
        drag.OnStart = _ => didStartDrag = true;

        double? updatedDelta = null;
        drag.OnUpdate = details => updatedDelta = details.PrimaryDelta;

        bool didEndDrag = false;
        drag.OnEnd = details => didEndDrag = true;

        var pointer = new TestPointer(5, PointerDeviceKind.Mouse);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(down);
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(25.0, 20.0)));
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Move(new Offset(25.0, 20.0)));
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);

        tester.Route(pointer.Up());
        Assert.False(didStartDrag);
        Assert.Null(updatedDelta);
        Assert.False(didEndDrag);
    }

    [Fact(DisplayName = "Should report original timestamps")]
    public void ShouldReportOriginalTimestamps()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;

        TimeSpan? startTimestamp = null;
        drag.OnStart = details => startTimestamp = details.SourceTimeStampUtc - default(DateTime);

        TimeSpan? updatedTimestamp = null;
        drag.OnUpdate = details => updatedTimestamp = details.SourceTimeStampUtc - default(DateTime);

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0), timeStamp: TimeSpan.FromMilliseconds(100));
        drag.AddPointer(down);
        tester.CloseArena(5);
        Assert.Null(startTimestamp);

        tester.Route(down);
        Assert.Equal(TimeSpan.FromMilliseconds(100), startTimestamp);

        tester.Route(pointer.Move(new Offset(20.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(200)));
        Assert.Equal(TimeSpan.FromMilliseconds(200), updatedTimestamp);

        tester.Route(pointer.Move(new Offset(20.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(300)));
        Assert.Equal(TimeSpan.FromMilliseconds(300), updatedTimestamp);
    }

    [Fact(DisplayName = "Should report initial down point to onStart with a down configuration")]
    public void ShouldReportInitialDownPointToOnStartWithADownConfiguration()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;
        var competingDrag = new VerticalDragGestureRecognizer();
        competingDrag.DragStartBehavior = DragStartBehavior.Down;
        competingDrag.OnStart = _ => { };

        Offset? positionAtOnStart = null;
        drag.OnStart = details => positionAtOnStart = details.GlobalPosition;
        Offset? updateOffset = null;
        Offset? updateDelta = null;
        drag.OnUpdate = details =>
        {
            updateOffset = details.GlobalPosition;
            updateDelta = details.Delta;
        };

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        competingDrag.AddPointer(down);
        tester.CloseArena(5);
        tester.Route(down);

        tester.Route(pointer.Move(new Offset(30.0, 0.0)));
        Assert.Equal(new Offset(10.0, 10.0), positionAtOnStart);

        // The drag is horizontal so we're going to ignore the vertical delta position
        // when calculating the new global position.
        Assert.Equal(new Offset(30.0, 10.0), updateOffset);
        Assert.Equal(new Offset(20.0, 0.0), updateDelta);
    }

    [Fact(DisplayName = "Drag with multiple pointers in down behavior - sumAllPointers")]
    public void DragWithMultiplePointersInDownBehaviorSumAllPointers()
    {
        using var tester = new GestureTester();
        var drag1 = new HorizontalDragGestureRecognizer();
        drag1.DragStartBehavior = DragStartBehavior.Down;
        drag1.MultitouchDragStrategy = MultitouchDragStrategy.SumAllPointers;
        var drag2 = new VerticalDragGestureRecognizer();
        drag2.DragStartBehavior = DragStartBehavior.Down;
        drag2.MultitouchDragStrategy = MultitouchDragStrategy.SumAllPointers;

        List<string> log = [];
        drag1.OnDown = _ => log.Add("drag1-down");
        drag1.OnStart = _ => log.Add("drag1-start");
        drag1.OnUpdate = _ => log.Add("drag1-update");
        drag1.OnEnd = _ => log.Add("drag1-end");
        drag1.OnCancel = () => log.Add("drag1-cancel");
        drag2.OnDown = _ => log.Add("drag2-down");
        drag2.OnStart = _ => log.Add("drag2-start");
        drag2.OnUpdate = _ => log.Add("drag2-update");
        drag2.OnEnd = _ => log.Add("drag2-end");
        drag2.OnCancel = () => log.Add("drag2-cancel");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(new Offset(10.0, 10.0));
        drag1.AddPointer(down5);
        drag2.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);
        log.Add("-a");

        tester.Route(pointer5.Move(new Offset(100.0, 0.0)));
        log.Add("-b");
        tester.Route(pointer5.Move(new Offset(50.0, 50.0)));
        log.Add("-c");

        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(new Offset(20.0, 20.0));
        drag1.AddPointer(down6);
        drag2.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);
        log.Add("-d");

        // Check all active pointers can trigger 'drag1-update'.
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));
        log.Add("-e");
        tester.Route(pointer5.Move(new Offset(70.0, 70.0)));
        log.Add("-f");

        tester.Route(pointer6.Move(new Offset(0.0, 100.0)));
        log.Add("-g");
        tester.Route(pointer6.Move(new Offset(70.0, 70.0)));
        log.Add("-h");

        tester.Route(pointer5.Up());
        tester.Route(pointer6.Up());

        Assert.Equal(
            (string[])
            [
                "drag1-down",
                "drag2-down",
                "-a",
                "drag2-cancel",
                "drag1-start",
                "drag1-update",
                "-b",
                "drag1-update",
                "-c",
                "drag2-down",
                "drag2-cancel",
                "-d",
                "drag1-update",
                "-e",
                "drag1-update",
                "-f",
                "drag1-update",
                "-g",
                "drag1-update",
                "-h",
                "drag1-end",
            ],
            log);
    }

    [Fact(DisplayName = "Drag with multiple pointers in down behavior - default")]
    public void DragWithMultiplePointersInDownBehaviorDefault()
    {
        using var tester = new GestureTester();
        var drag1 = new HorizontalDragGestureRecognizer();
        drag1.DragStartBehavior = DragStartBehavior.Down;
        var drag2 = new VerticalDragGestureRecognizer();
        drag2.DragStartBehavior = DragStartBehavior.Down;

        List<string> log = [];
        drag1.OnDown = _ => log.Add("drag1-down");
        drag1.OnStart = _ => log.Add("drag1-start");
        drag1.OnUpdate = _ => log.Add("drag1-update");
        drag1.OnEnd = _ => log.Add("drag1-end");
        drag1.OnCancel = () => log.Add("drag1-cancel");
        drag2.OnDown = _ => log.Add("drag2-down");
        drag2.OnStart = _ => log.Add("drag2-start");
        drag2.OnUpdate = _ => log.Add("drag2-update");
        drag2.OnEnd = _ => log.Add("drag2-end");
        drag2.OnCancel = () => log.Add("drag2-cancel");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(new Offset(10.0, 10.0));
        drag1.AddPointer(down5);
        drag2.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);
        log.Add("-a");

        tester.Route(pointer5.Move(new Offset(100.0, 0.0)));
        log.Add("-b");
        tester.Route(pointer5.Move(new Offset(50.0, 50.0)));
        log.Add("-c");

        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(new Offset(20.0, 20.0));
        drag1.AddPointer(down6);
        drag2.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);
        log.Add("-d");

        // Current active pointer is pointer6.
        // Should not trigger the drag1-update.
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));
        log.Add("-e");
        tester.Route(pointer5.Move(new Offset(70.0, 70.0)));
        log.Add("-f");

        // The active pointer can trigger the drag1-update.
        tester.Route(pointer6.Move(new Offset(0.0, 100.0)));
        log.Add("-g");
        tester.Route(pointer6.Move(new Offset(70.0, 70.0)));
        log.Add("-h");

        // Release the active pointer.
        tester.Route(pointer6.Up());
        log.Add("-i");

        // Current active pointer should be pointer5.
        // The active pointer can trigger the drag1-update.
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));
        log.Add("-j");
        tester.Route(pointer5.Move(new Offset(70.0, 70.0)));
        log.Add("-k");

        tester.Route(pointer5.Up());

        Assert.Equal(
            (string[])
            [
                "drag1-down",
                "drag2-down",
                "-a",
                "drag2-cancel",
                "drag1-start",
                "drag1-update",
                "-b",
                "drag1-update",
                "-c",
                "drag2-down",
                "drag2-cancel",
                "-d",
                "-e",
                "-f",
                "drag1-update",
                "-g",
                "drag1-update",
                "-h",
                "-i",
                "drag1-update",
                "-j",
                "drag1-update",
                "-k",
                "drag1-end",
            ],
            log);
    }

    [Fact(DisplayName = "Drag with multiple pointers in down behavior - latestPointer")]
    public void DragWithMultiplePointersInDownBehaviorLatestPointer()
    {
        using var tester = new GestureTester();
        var drag1 = new HorizontalDragGestureRecognizer();
        drag1.MultitouchDragStrategy = MultitouchDragStrategy.LatestPointer;
        drag1.DragStartBehavior = DragStartBehavior.Down;
        var drag2 = new VerticalDragGestureRecognizer();
        drag2.MultitouchDragStrategy = MultitouchDragStrategy.LatestPointer;
        drag2.DragStartBehavior = DragStartBehavior.Down;

        List<string> log = [];
        drag1.OnDown = _ => log.Add("drag1-down");
        drag1.OnStart = _ => log.Add("drag1-start");
        drag1.OnUpdate = _ => log.Add("drag1-update");
        drag1.OnEnd = _ => log.Add("drag1-end");
        drag1.OnCancel = () => log.Add("drag1-cancel");
        drag2.OnDown = _ => log.Add("drag2-down");
        drag2.OnStart = _ => log.Add("drag2-start");
        drag2.OnUpdate = _ => log.Add("drag2-update");
        drag2.OnEnd = _ => log.Add("drag2-end");
        drag2.OnCancel = () => log.Add("drag2-cancel");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(new Offset(10.0, 10.0));
        drag1.AddPointer(down5);
        drag2.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);
        log.Add("-a");

        tester.Route(pointer5.Move(new Offset(100.0, 0.0)));
        log.Add("-b");
        tester.Route(pointer5.Move(new Offset(50.0, 50.0)));
        log.Add("-c");

        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(new Offset(20.0, 20.0));
        drag1.AddPointer(down6);
        drag2.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);
        log.Add("-d");

        // Current active pointer is pointer6.
        // Should not trigger the drag1-update.
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));
        log.Add("-e");
        tester.Route(pointer5.Move(new Offset(70.0, 70.0)));
        log.Add("-f");

        // The active pointer can trigger the drag1-update.
        tester.Route(pointer6.Move(new Offset(0.0, 100.0)));
        log.Add("-g");
        tester.Route(pointer6.Move(new Offset(70.0, 70.0)));
        log.Add("-h");

        var pointer7 = new TestPointer(7);
        PointerDownEvent down7 = pointer7.Down(new Offset(20.0, 20.0));
        drag1.AddPointer(down7);
        drag2.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);
        log.Add("-i");

        // Current active pointer is pointer7.
        // Release the active pointer.
        tester.Route(pointer7.Up());
        log.Add("-j");

        // Current active pointer should be pointer5 (the first accepted pointer).
        // The active pointer can trigger the drag1-update.
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));
        log.Add("-k");
        tester.Route(pointer5.Move(new Offset(70.0, 70.0)));
        log.Add("-l");

        tester.Route(pointer5.Up());
        tester.Route(pointer6.Up());

        Assert.Equal(
            (string[])
            [
                "drag1-down",
                "drag2-down",
                "-a",
                "drag2-cancel",
                "drag1-start",
                "drag1-update",
                "-b",
                "drag1-update",
                "-c",
                "drag2-down",
                "drag2-cancel",
                "-d",
                "-e",
                "-f",
                "drag1-update",
                "-g",
                "drag1-update",
                "-h",
                "drag2-down",
                "drag2-cancel",
                "-i",
                "-j",
                "drag1-update",
                "-k",
                "drag1-update",
                "-l",
                "drag1-end",
            ],
            log);
    }

    [Fact(DisplayName = "Horizontal drag with multiple pointers - averageBoundaryPointers")]
    public void HorizontalDragWithMultiplePointersAverageBoundaryPointers()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.MultitouchDragStrategy = MultitouchDragStrategy.AverageBoundaryPointers;

        List<string> log = [];
        drag.OnUpdate = details => log.Add($"drag-update ({details.Delta})");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(Offset.Zero);
        drag.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);

        log.Add("-a");
        // #5 pointer move to right 100.0, received delta should be (100.0, 0.0).
        tester.Route(pointer5.Move(new Offset(100.0, 0.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(100, 0), }
        // Put down the second pointer 6.
        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(Offset.Zero);
        drag.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);

        log.Add("-b");
        // #6 pointer move to right 110.0, received delta should be (10, 0.0).
        tester.Route(pointer6.Move(new Offset(110.0, 0.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(100, 0), 6: Offset(110, 0),}
        // Put down the second pointer 7.
        var pointer7 = new TestPointer(7);
        PointerDownEvent down7 = pointer7.Down(Offset.Zero);
        drag.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);

        log.Add("-c");
        // #7 pointer move to left 100, received delta should be (-100.0, 0.0).
        tester.Route(pointer7.Move(new Offset(-100.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(100, 0),
        //   6: Offset(110, 0),
        //   7: Offset(-100, 0),
        // }
        // Put down the second pointer 8.
        var pointer8 = new TestPointer(8);
        PointerDownEvent down8 = pointer8.Down(Offset.Zero);
        drag.AddPointer(down8);
        tester.CloseArena(8);
        tester.Route(down8);

        log.Add("-d");
        // #8 pointer move to left 110, received delta should be (-10, 0.0).
        tester.Route(pointer8.Move(new Offset(-110.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(100, 0),
        //   6: Offset(110, 0),
        //   7: Offset(-100, 0),
        //   8: Offset(-110, 0),
        // }
        log.Add("-e");
        // #5 pointer move to right 20.0, received delta should be (10.0, 0.0).
        tester.Route(pointer5.Move(new Offset(120.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(120, 0),
        //   6: Offset(110, 0),
        //   7: Offset(-100, 0),
        //   8: Offset(-110, 0),
        // }
        log.Add("-f");
        // #7 pointer move to left 20, received delta should be (-10.0, 0.0).
        tester.Route(pointer7.Move(new Offset(-120.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(120, 0),
        //   6: Offset(110, 0),
        //   7: Offset(-120, 0),
        //   8: Offset(-110, 0),
        // }
        // Trigger a new frame.
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.FromMilliseconds(100));
        SchedulerBinding.Instance.HandleDrawFrame();

        // _moveDeltaBeforeFrame = { }
        log.Add("-g");
        // #6 pointer move to right 10.0, received delta should be (10, 0.0).
        tester.Route(pointer6.Move(new Offset(120.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(10, 0),
        // }
        log.Add("-h");
        // #8 pointer move to left 10, received delta should be (-10, 0.0).
        tester.Route(pointer8.Move(new Offset(-120.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(10, 0),
        //   8: Offset(-10, 0),
        // }
        log.Add("-i");
        // #5 pointer move to right 10.0, received delta should be (0.0, 0.0).
        tester.Route(pointer5.Move(new Offset(130.0, 0.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(10, 0),
        //   6: Offset(10, 0),
        //   8: Offset(-10, 0),
        // }
        log.Add("-j");
        // #7 pointer move to left 10, received delta should be (0.0, 0.0).
        tester.Route(pointer7.Move(new Offset(-130.0, 0.0)));

        tester.Route(pointer5.Up());
        tester.Route(pointer6.Up());
        tester.Route(pointer7.Up());
        tester.Route(pointer8.Up());

        // Tear down 'currentSystemFrameTimeStamp'
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.Zero);
        SchedulerBinding.Instance.HandleDrawFrame();
        // Dispose gesture
        drag.Dispose();

        Assert.Equal(
            (string[])
            [
                "-a",
                "drag-update (Offset(100.0, 0.0))",
                "-b",
                "drag-update (Offset(10.0, 0.0))",
                "-c",
                "drag-update (Offset(-100.0, 0.0))",
                "-d",
                "drag-update (Offset(-10.0, 0.0))",
                "-e",
                "drag-update (Offset(10.0, 0.0))",
                "-f",
                "drag-update (Offset(-10.0, 0.0))",
                "-g",
                "drag-update (Offset(10.0, 0.0))",
                "-h",
                "drag-update (Offset(-10.0, 0.0))",
                "-i",
                "drag-update (Offset(0.0, 0.0))",
                "-j",
                "drag-update (Offset(0.0, 0.0))",
            ],
            log);
    }

    [Fact(DisplayName = "Vertical drag with multiple pointers - averageBoundaryPointers")]
    public void VerticalDragWithMultiplePointersAverageBoundaryPointers()
    {
        using var tester = new GestureTester();
        var drag = new VerticalDragGestureRecognizer();
        drag.MultitouchDragStrategy = MultitouchDragStrategy.AverageBoundaryPointers;

        List<string> log = [];
        drag.OnUpdate = details => log.Add($"drag-update ({details.Delta})");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(Offset.Zero);
        drag.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);

        log.Add("-a");
        // #5 pointer move to down 100.0, received delta should be (0.0, 100.0).
        tester.Route(pointer5.Move(new Offset(0.0, 100.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(0, 100), }
        // Put down the second pointer 6.
        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(Offset.Zero);
        drag.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);

        log.Add("-b");
        // #6 pointer move to down 110.0, received delta should be (0, 10.0).
        tester.Route(pointer6.Move(new Offset(0.0, 110.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(0, 100), 6: Offset(0, 110),}
        // Put down the second pointer 7.
        var pointer7 = new TestPointer(7);
        PointerDownEvent down7 = pointer7.Down(Offset.Zero);
        drag.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);

        log.Add("-c");
        // #7 pointer move to up 100, received delta should be (0.0, -100.0).
        tester.Route(pointer7.Move(new Offset(0.0, -100.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(0, 100),
        //   6: Offset(0, 110),
        //   7: Offset(0, -100),
        // }
        // Put down the second pointer 8.
        var pointer8 = new TestPointer(8);
        PointerDownEvent down8 = pointer8.Down(Offset.Zero);
        drag.AddPointer(down8);
        tester.CloseArena(8);
        tester.Route(down8);

        log.Add("-d");
        // #8 pointer move to up 110, received delta should be (0, -10.0).
        tester.Route(pointer8.Move(new Offset(0.0, -110.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(0, 100),
        //   6: Offset(0, 110),
        //   7: Offset(0, -100),
        //   8: Offset(0, -110),
        // }
        log.Add("-e");
        // #5 pointer move to down 20.0, received delta should be (0.0, 10.0).
        tester.Route(pointer5.Move(new Offset(0.0, 120.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(0, 120),
        //   6: Offset(0, 110),
        //   7: Offset(0, -100),
        //   8: Offset(0, -110),
        // }
        log.Add("-f");
        // #7 pointer move to up 20, received delta should be (0.0, -10.0).
        tester.Route(pointer7.Move(new Offset(0.0, -120.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(0, 120),
        //   6: Offset(0, 110),
        //   7: Offset(0, -120),
        //   8: Offset(0, -110),
        // }
        // Trigger a new frame.
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.FromMilliseconds(100));
        SchedulerBinding.Instance.HandleDrawFrame();

        // _moveDeltaBeforeFrame = { }
        log.Add("-g");
        // #6 pointer move to down 10.0, received delta should be (0, 10.0).
        tester.Route(pointer6.Move(new Offset(0.0, 120.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(0, 10),
        // }
        log.Add("-h");
        // #8 pointer move to up 10, received delta should be (0, -10.0).
        tester.Route(pointer8.Move(new Offset(0.0, -120.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(0, 10),
        //   8: Offset(0, -10),
        // }
        log.Add("-i");
        // #5 pointer move to down 10.0, received delta should be (0.0, 0.0).
        tester.Route(pointer5.Move(new Offset(0.0, 130.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(0, 10),
        //   6: Offset(0, 10),
        //   8: Offset(0, -10),
        // }
        log.Add("-j");
        // #7 pointer move to up 10, received delta should be (0.0, 0.0).
        tester.Route(pointer7.Move(new Offset(0.0, -130.0)));

        tester.Route(pointer5.Up());
        tester.Route(pointer6.Up());
        tester.Route(pointer7.Up());
        tester.Route(pointer8.Up());

        // Tear down 'currentSystemFrameTimeStamp'
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.Zero);
        SchedulerBinding.Instance.HandleDrawFrame();
        // Dispose gesture
        drag.Dispose();

        Assert.Equal(
            (string[])
            [
                "-a",
                "drag-update (Offset(0.0, 100.0))",
                "-b",
                "drag-update (Offset(0.0, 10.0))",
                "-c",
                "drag-update (Offset(0.0, -100.0))",
                "-d",
                "drag-update (Offset(0.0, -10.0))",
                "-e",
                "drag-update (Offset(0.0, 10.0))",
                "-f",
                "drag-update (Offset(0.0, -10.0))",
                "-g",
                "drag-update (Offset(0.0, 10.0))",
                "-h",
                "drag-update (Offset(0.0, -10.0))",
                "-i",
                "drag-update (Offset(0.0, 0.0))",
                "-j",
                "drag-update (Offset(0.0, 0.0))",
            ],
            log);
    }

    [Fact(DisplayName = "Pan drag with multiple pointers - averageBoundaryPointers")]
    public void PanDragWithMultiplePointersAverageBoundaryPointers()
    {
        using var tester = new GestureTester();
        var drag = new PanGestureRecognizer();
        drag.MultitouchDragStrategy = MultitouchDragStrategy.AverageBoundaryPointers;

        List<string> log = [];
        drag.OnUpdate = details => log.Add($"drag-update ({details.Delta})");

        var pointer5 = new TestPointer(5);
        PointerDownEvent down5 = pointer5.Down(Offset.Zero);
        drag.AddPointer(down5);
        tester.CloseArena(5);
        tester.Route(down5);

        log.Add("-a");
        // #5 pointer move (100.0, 100.0), received delta should be (100.0, 100.0).
        // offset = 100 / 1
        // delta = offset - 0 (last offset)
        tester.Route(pointer5.Move(new Offset(100.0, 100.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(100, 100), }
        // Put down the second pointer 6.
        var pointer6 = new TestPointer(6);
        PointerDownEvent down6 = pointer6.Down(Offset.Zero);
        drag.AddPointer(down6);
        tester.CloseArena(6);
        tester.Route(down6);

        log.Add("-b");
        // #6 pointer move (110.0, 110.0), received delta should be (5, 5).
        // offset = (100 + 110) / 2
        // delta = offset - 100 (last offset)
        tester.Route(pointer6.Move(new Offset(110.0, 110.0)));

        // _moveDeltaBeforeFrame = { 5: Offset(100, 100), 6: Offset(110, 110),}
        // Put down the second pointer 7.
        var pointer7 = new TestPointer(7);
        PointerDownEvent down7 = pointer7.Down(Offset.Zero);
        drag.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);

        log.Add("-c");
        // #7 pointer move (-100.0, -100.0), received delta should be (-68.3, -68.3).
        // offset = (100 + 110 -100) / 3
        // delta = offset - 105(last offset)
        tester.Route(pointer7.Move(new Offset(-100.0, -100.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(100, 100),
        //   6: Offset(110, 110),
        //   7: Offset(-100, -100),
        // }
        // Put down the second pointer 8.
        var pointer8 = new TestPointer(8);
        PointerDownEvent down8 = pointer8.Down(Offset.Zero);
        drag.AddPointer(down8);
        tester.CloseArena(8);
        tester.Route(down8);

        log.Add("-d");
        // #8 pointer (-110.0, -110.0), received delta should be (-36.7, -36.7).
        // offset = (100 + 110 -100 - 110) / 4
        // delta = offset - 36.7(last offset)
        tester.Route(pointer8.Move(new Offset(-110.0, -110.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(100, 100),
        //   6: Offset(110, 110),
        //   7: Offset(-100, -100),
        //   8: Offset(-110, -110),
        // }
        log.Add("-e");
        // #5 pointer move (20.0, 20.0), received delta should be (5.0, 5.0).
        // offset = (100 + 110 -100 - 110 + 20) / 4
        // delta = offset - 0 (last offset)
        tester.Route(pointer5.Move(new Offset(120.0, 120.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(120, 120),
        //   6: Offset(110, 110),
        //   7: Offset(-100, -100),
        //   8: Offset(-110, -110),
        // }
        log.Add("-f");
        // #7 pointer move (-20.0, -20.0), received delta should be (-5.0, -5.0).
        // offset = (120 + 110 -100 - 110 - 20) / 4
        // delta = offset - 5 (last offset)
        tester.Route(pointer7.Move(new Offset(-120.0, -120.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(120, 120),
        //   6: Offset(110, 110),
        //   7: Offset(-120, -120),
        //   8: Offset(-110, -110),
        // }
        // Trigger a new frame.
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.FromMilliseconds(100));
        SchedulerBinding.Instance.HandleDrawFrame();

        // _moveDeltaBeforeFrame = { }
        log.Add("-g");
        // #6 pointer move (10.0, 10.0), received delta should be (2.5, 2.5).
        // offset = 10 / 4
        // delta = offset - 0 (last offset)
        tester.Route(pointer6.Move(new Offset(120.0, 120.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(10, 10),
        // }
        log.Add("-h");
        // #8 pointer move (-10.0, -10.0), received delta should be (-2.5, -2.5).
        // offset = (10 - 10) / 4
        // delta = offset - 2.5 (last offset)
        tester.Route(pointer8.Move(new Offset(-120.0, -120.0)));

        // _moveDeltaBeforeFrame = {
        //   6: Offset(10, 10),
        //   8: Offset(-10, -10),
        // }
        log.Add("-i");
        // #5 pointer move (10.0, 10.0), received delta should be (2.5, 2.5).
        // offset = (10 - 10 + 10) / 4
        // delta = offset - 0 (last offset)
        tester.Route(pointer5.Move(new Offset(130.0, 130.0)));

        // _moveDeltaBeforeFrame = {
        //   5: Offset(10, 10),
        //   6: Offset(10, 10),
        //   8: Offset(-10, -10),
        // }
        log.Add("-j");
        // #7 pointer move (-10.0, -10.0), received delta should be (-2.5, -2.5).
        // offset = (10 + 10 - 10 - 10) / 4
        // delta = offset - 2.5 (last offset)
        tester.Route(pointer7.Move(new Offset(-130.0, -130.0)));

        tester.Route(pointer5.Up());
        tester.Route(pointer6.Up());
        tester.Route(pointer7.Up());
        tester.Route(pointer8.Up());

        // Tear down 'currentSystemFrameTimeStamp'
        SchedulerBinding.Instance.HandleBeginFrame(TimeSpan.Zero);
        SchedulerBinding.Instance.HandleDrawFrame();

        // Dispose gesture
        drag.Dispose();

        Assert.Equal(
            (string[])
            [
                "-a",
                "drag-update (Offset(100.0, 100.0))",
                "-b",
                "drag-update (Offset(5.0, 5.0))",
                "-c",
                "drag-update (Offset(-68.3, -68.3))",
                "-d",
                "drag-update (Offset(-36.7, -36.7))",
                "-e",
                "drag-update (Offset(5.0, 5.0))",
                "-f",
                "drag-update (Offset(-5.0, -5.0))",
                "-g",
                "drag-update (Offset(2.5, 2.5))",
                "-h",
                "drag-update (Offset(-2.5, -2.5))",
                "-i",
                "drag-update (Offset(2.5, 2.5))",
                "-j",
                "drag-update (Offset(-2.5, -2.5))",
            ],
            log);
    }

    private static DragEndDetails PerformDragToEnd(
        GestureTester tester,
        DragGestureRecognizer recognizer,
        Offset pointerVelocity)
    {
        DragEndDetails actual = default;
        recognizer.OnEnd = details => actual = details;
        var pointer = new TestPointer();
        PointerDownEvent down = pointer.Down(Offset.Zero);
        recognizer.AddPointer(down);
        tester.CloseArena(pointer.Pointer);
        tester.Route(down);
        tester.Route(pointer.Move(pointerVelocity * 0.025, timeStamp: TimeSpan.FromMilliseconds(25)));
        tester.Route(pointer.Move(pointerVelocity * 0.050, timeStamp: TimeSpan.FromMilliseconds(50)));
        tester.Route(pointer.Up(timeStamp: TimeSpan.FromMilliseconds(50)));
        return actual;
    }

    [Fact(DisplayName = "Clamp max pan velocity in 2D, isotropically")]
    public void ClampMaxPanVelocityIn2DIsotropically()
    {
        using var tester = new GestureTester();
        var recognizer = new PanGestureRecognizer();

        void CheckDrag(Offset pointerVelocity, Offset expectedVelocity)
        {
            DragEndDetails actual = PerformDragToEnd(tester, recognizer, pointerVelocity);
            DartMatchers.Near(expectedVelocity, actual.Velocity.PixelsPerSecond, 0.1);
            Assert.Null(actual.PrimaryVelocity);
        }

        CheckDrag(new Offset(400.0, 400.0), new Offset(400.0, 400.0));
        CheckDrag(new Offset(2000.0, -2000.0), new Offset(2000.0, -2000.0));
        CheckDrag(new Offset(-8000.0, -8000.0), new Offset(-5656.9, -5656.9));
        CheckDrag(new Offset(-8000.0, 6000.0), new Offset(-6400.0, 4800.0));
        CheckDrag(new Offset(-9000.0, 0.0), new Offset(-8000.0, 0.0));
        CheckDrag(new Offset(-9000.0, -1000.0), new Offset(-7951.1, -883.5));
        CheckDrag(new Offset(-1000.0, 9000.0), new Offset(-883.5, 7951.1));
        CheckDrag(new Offset(0.0, 9000.0), new Offset(0.0, 8000.0));
    }

    [Fact(DisplayName = "Clamp max vertical-drag velocity vertically")]
    public void ClampMaxVerticalDragVelocityVertically()
    {
        using var tester = new GestureTester();
        var recognizer = new VerticalDragGestureRecognizer();

        void CheckDrag(Offset pointerVelocity, double expectedVelocity)
        {
            DragEndDetails actual = PerformDragToEnd(tester, recognizer, pointerVelocity);
            Assert.Equal(expectedVelocity, actual.PrimaryVelocity!.Value, 0.1);
            Assert.Equal(0.0, actual.Velocity.PixelsPerSecond.Dx);
            Assert.Equal(actual.PrimaryVelocity, actual.Velocity.PixelsPerSecond.Dy);
        }

        CheckDrag(new Offset(500.0, 400.0), 400.0);
        CheckDrag(new Offset(3000.0, -2000.0), -2000.0);
        CheckDrag(new Offset(-9000.0, -9000.0), -8000.0);
        CheckDrag(new Offset(-9000.0, 0.0), 0.0);
        CheckDrag(new Offset(-9000.0, 1000.0), 1000.0);
        CheckDrag(new Offset(-1000.0, -9000.0), -8000.0);
        CheckDrag(new Offset(0.0, -9000.0), -8000.0);
    }

    [Fact(DisplayName = "Clamp max horizontal-drag velocity horizontally")]
    public void ClampMaxHorizontalDragVelocityHorizontally()
    {
        using var tester = new GestureTester();
        var recognizer = new HorizontalDragGestureRecognizer();

        void CheckDrag(Offset pointerVelocity, double expectedVelocity)
        {
            DragEndDetails actual = PerformDragToEnd(tester, recognizer, pointerVelocity);
            Assert.Equal(expectedVelocity, actual.PrimaryVelocity!.Value, 0.1);
            Assert.Equal(actual.PrimaryVelocity, actual.Velocity.PixelsPerSecond.Dx);
            Assert.Equal(0.0, actual.Velocity.PixelsPerSecond.Dy);
        }

        CheckDrag(new Offset(500.0, 400.0), 500.0);
        CheckDrag(new Offset(3000.0, -2000.0), 3000.0);
        CheckDrag(new Offset(-9000.0, -9000.0), -8000.0);
        CheckDrag(new Offset(-9000.0, 0.0), -8000.0);
        CheckDrag(new Offset(-9000.0, 1000.0), -8000.0);
        CheckDrag(new Offset(-1000.0, -9000.0), -1000.0);
        CheckDrag(new Offset(0.0, -9000.0), 0.0);
    }

    [Fact(DisplayName = "Synthesized pointer events are ignored for velocity tracking")]
    public void SynthesizedPointerEventsAreIgnoredForVelocityTracking()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;

        Velocity velocity = default;
        drag.OnEnd = details => velocity = details.Velocity;

        var pointer = new TestPointer();
        PointerDownEvent down = pointer.Down(new Offset(10.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(10));
        drag.AddPointer(down);
        tester.CloseArena(1);
        tester.Route(down);
        tester.Route(pointer.Move(new Offset(20.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(20)));
        tester.Route(pointer.Move(new Offset(30.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(30)));
        tester.Route(pointer.Move(new Offset(40.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(40)));
        tester.Route(pointer.Move(new Offset(50.0, 25.0), timeStamp: TimeSpan.FromMilliseconds(50)));
        tester.Route(new PointerMoveEvent(
            pointer: 1,
            position: new Offset(51.0, 26.0),
            timestampUtc: default(DateTime) + TimeSpan.FromMilliseconds(60),
            synthesized: true));
        tester.Route(pointer.Up(timeStamp: TimeSpan.FromMilliseconds(70)));
        Assert.Equal(1000.0, velocity.PixelsPerSecond.Dx, 1e-10);
        Assert.Equal(0.0, velocity.PixelsPerSecond.Dy, 1e-10);
    }

    [Fact(DisplayName = "Should recognize drag")]
    public void ShouldRecognizeDrag2()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;

        bool didStartDrag = false;
        drag.OnStart = _ => didStartDrag = true;

        Offset? updateDelta = null;
        double? updatePrimaryDelta = null;
        drag.OnUpdate = details =>
        {
            updateDelta = details.Delta;
            updatePrimaryDelta = details.PrimaryDelta;
        };

        bool didEndDrag = false;
        drag.OnEnd = details => didEndDrag = true;

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);

        Assert.False(didStartDrag);
        Assert.Null(updateDelta);
        Assert.Null(updatePrimaryDelta);
        Assert.False(didEndDrag);

        tester.Route(down);
        Assert.True(didStartDrag);
        Assert.Null(updateDelta);
        Assert.Null(updatePrimaryDelta);
        Assert.False(didEndDrag);
        didStartDrag = false;

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartDrag);
        Assert.Equal(new Offset(10.0, 0.0), updateDelta);
        Assert.Equal(10.0, updatePrimaryDelta);
        Assert.False(didEndDrag);
        updateDelta = null;
        updatePrimaryDelta = null;

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.False(didStartDrag);
        Assert.Equal(Offset.Zero, updateDelta);
        Assert.Equal(0.0, updatePrimaryDelta);
        Assert.False(didEndDrag);
        updateDelta = null;
        updatePrimaryDelta = null;

        tester.Route(pointer.Up());
        Assert.False(didStartDrag);
        Assert.Null(updateDelta);
        Assert.Null(updatePrimaryDelta);
        Assert.True(didEndDrag);
        didEndDrag = false;
    }

    [Fact(DisplayName = "Should recognize drag")]
    public void ShouldRecognizeDrag3()
    {
        using var tester = new GestureTester();
        var drag = new HorizontalDragGestureRecognizer();
        drag.DragStartBehavior = DragStartBehavior.Down;

        Offset? latestGlobalPosition = null;
        drag.OnStart = details => latestGlobalPosition = details.GlobalPosition;
        Offset? latestDelta = null;
        drag.OnUpdate = details =>
        {
            latestGlobalPosition = details.GlobalPosition;
            latestDelta = details.Delta;
        };

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down);
        tester.CloseArena(5);

        tester.Route(down);
        Assert.Equal(new Offset(10.0, 10.0), latestGlobalPosition);
        Assert.Null(latestDelta);

        tester.Route(pointer.Move(new Offset(20.0, 25.0)));
        Assert.Equal(new Offset(20.0, 25.0), latestGlobalPosition);
        Assert.Equal(new Offset(10.0, 0.0), latestDelta);

        tester.Route(pointer.Move(new Offset(0.0, 45.0)));
        Assert.Equal(new Offset(0.0, 45.0), latestGlobalPosition);
        Assert.Equal(new Offset(-20.0, 0.0), latestDelta);

        tester.Route(pointer.Up());
    }

    private readonly List<string> _recognized = [];

    private TapGestureRecognizer _tapPrimary = null!;

    private TapGestureRecognizer _tapSecondary = null!;

    private PanGestureRecognizer _recognizersListeningOnDifferentButtonsDoNotFormCompetitionPan = null!;

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp()
    {
        _tapPrimary = new TapGestureRecognizer() { OnTapDown = (TapDownDetails details) => _recognized.Add(
            "tapPrimary") };
        _tapSecondary = new TapGestureRecognizer() { OnSecondaryTapDown = (TapDownDetails details) => _recognized.Add(
            "tapSecondary") };
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionPan =
            new PanGestureRecognizer() { OnStart = _ => _recognized.Add(
            "drag") };
    }

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown()
    {
        _recognized.Clear();
        _tapPrimary.Dispose();
        _tapSecondary.Dispose();
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionPan.Dispose();
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary pan recognizer does "
        + "not form competition with a secondary tap recognizer")]
    public void APrimaryPanRecognizerDoesNotFormCompetitionWithASecondaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        var pointer = new TestPointer(1, PointerDeviceKind.Touch, 0, PointerButtons.Secondary);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionPan.AddPointer(down);
        _tapSecondary.AddPointer(down);
        tester.CloseArena(down.Pointer);

        tester.Route(down);
        Assert.Equal((string[])["tapSecondary"], _recognized);
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary pan recognizer forms "
        + "competition with a primary tap recognizer")]
    public void APrimaryPanRecognizerFormsCompetitionWithAPrimaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        var pointer = new TestPointer(1, PointerDeviceKind.Touch, buttons: PointerButtons.Primary);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionPan.AddPointer(down);
        _tapPrimary.AddPointer(down);
        tester.CloseArena(down.Pointer);

        tester.Route(down);
        Assert.Equal((string[])[], _recognized);

        tester.Route(pointer.Up());
        Assert.Equal((string[])["tapPrimary"], _recognized);
    }

    [Fact(DisplayName =
        "On multiple pointers, DragGestureRecognizer is canceled when all pointers are canceled (FIFO)")]
    public void OnMultiplePointersDragGestureRecognizerIsCanceledWhenAllPointersAreCanceledFIFO()
    {
        using var tester = new GestureTester();
        // This test simulates the following scenario:
        // P1 down, P2 down, P1 up, P2 up
        List<string> logs = [];
        var hori = new HorizontalDragGestureRecognizer();
        hori.OnDown = details => logs.Add("downH");
        hori.OnStart = details => logs.Add("startH");
        hori.OnUpdate = details => logs.Add("updateH");
        hori.OnEnd = details => logs.Add("endH");
        hori.OnCancel = () => logs.Add("cancelH");
        // Competitor
        var vert = new TapGestureRecognizer();
        vert.OnTapDown = details => logs.Add("downT");
        vert.OnTapUp = details => logs.Add("upT");
        vert.OnTapCancel = () => { };

        var pointer1 = new TestPointer(4);
        var pointer2 = new TestPointer(5);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 10.0));

        hori.AddPointer(down1);
        vert.AddPointer(down1);
        tester.Route(down1);
        tester.CloseArena(pointer1.Pointer);
        Assert.Equal((string[])["downH"], logs);
        logs.Clear();

        hori.AddPointer(down2);
        vert.AddPointer(down2);
        tester.Route(down2);
        tester.CloseArena(pointer2.Pointer);
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer1.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer1.Pointer);
        Assert.Equal((string[])["downT", "upT"], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        Assert.Equal((string[])["cancelH"], logs);
        logs.Clear();
    }

    [Fact(DisplayName =
        "On multiple pointers, DragGestureRecognizer is canceled when all pointers are canceled (FILO)")]
    public void OnMultiplePointersDragGestureRecognizerIsCanceledWhenAllPointersAreCanceledFILO()
    {
        using var tester = new GestureTester();
        // This test simulates the following scenario:
        // P1 down, P2 down, P1 up, P2 up
        List<string> logs = [];
        var hori = new HorizontalDragGestureRecognizer();
        hori.OnDown = details => logs.Add("downH");
        hori.OnStart = details => logs.Add("startH");
        hori.OnUpdate = details => logs.Add("updateH");
        hori.OnEnd = details => logs.Add("endH");
        hori.OnCancel = () => logs.Add("cancelH");
        // Competitor
        var vert = new TapGestureRecognizer();
        vert.OnTapDown = details => logs.Add("downT");
        vert.OnTapUp = details => logs.Add("upT");
        vert.OnTapCancel = () => { };

        var pointer1 = new TestPointer(4);
        var pointer2 = new TestPointer(5);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 10.0));

        hori.AddPointer(down1);
        vert.AddPointer(down1);
        tester.Route(down1);
        tester.CloseArena(pointer1.Pointer);
        Assert.Equal((string[])["downH"], logs);
        logs.Clear();

        hori.AddPointer(down2);
        vert.AddPointer(down2);
        tester.Route(down2);
        tester.CloseArena(pointer2.Pointer);
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        // Tap is not triggered because pointer2 is not its primary pointer
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer1.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer1.Pointer);
        Assert.Equal((string[])["cancelH", "downT", "upT"], logs);
        logs.Clear();
    }

    [Fact(DisplayName = "On multiple pointers, DragGestureRecognizer is accepted when the first pointer is accepted")]
    public void OnMultiplePointersDragGestureRecognizerIsAcceptedWhenTheFirstPointerIsAccepted()
    {
        using var tester = new GestureTester();
        // This test simulates the following scenario:
        // P1 down, P2 down, P1 moves away, P2 up
        List<string> logs = [];
        var hori = new HorizontalDragGestureRecognizer();
        hori.OnDown = details => logs.Add("downH");
        hori.OnStart = details => logs.Add("startH");
        hori.OnUpdate = details => logs.Add("updateH");
        hori.OnEnd = details => logs.Add("endH");
        hori.OnCancel = () => logs.Add("cancelH");
        // Competitor
        var vert = new TapGestureRecognizer();
        vert.OnTapDown = details => logs.Add("downT");
        vert.OnTapUp = details => logs.Add("upT");
        vert.OnTapCancel = () => { };

        var pointer1 = new TestPointer(4);
        var pointer2 = new TestPointer(5);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 10.0));

        hori.AddPointer(down1);
        vert.AddPointer(down1);
        tester.Route(down1);
        tester.CloseArena(pointer1.Pointer);
        Assert.Equal((string[])["downH"], logs);
        logs.Clear();

        hori.AddPointer(down2);
        vert.AddPointer(down2);
        tester.Route(down2);
        tester.CloseArena(pointer2.Pointer);
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer1.Move(new Offset(100.0, 100.0)));
        Assert.Equal((string[])["startH"], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer1.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer1.Pointer);
        Assert.Equal((string[])["endH"], logs);
        logs.Clear();
    }

    [Fact(DisplayName =
        "On multiple pointers, canceled pointers (due to up) do not prevent later pointers getting accepted")]
    public void OnMultiplePointersCanceledPointersDueToUpDoNotPreventLaterPointersGettingAccepte()
    {
        using var tester = new GestureTester();
        // This test simulates the following scenario:
        // P1 down, P2 down, P1 Up, P2 moves away
        List<string> logs = [];
        var hori = new HorizontalDragGestureRecognizer();
        hori.OnDown = details => logs.Add("downH");
        hori.OnStart = details => logs.Add("startH");
        hori.OnUpdate = details => logs.Add("updateH");
        hori.OnEnd = details => logs.Add("endH");
        hori.OnCancel = () => logs.Add("cancelH");
        // Competitor
        var vert = new TapGestureRecognizer();
        vert.OnTapDown = details => logs.Add("downT");
        vert.OnTapUp = details => logs.Add("upT");
        vert.OnTapCancel = () => { };

        var pointer1 = new TestPointer(4);
        var pointer2 = new TestPointer(5);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 10.0));

        hori.AddPointer(down1);
        vert.AddPointer(down1);
        tester.Route(down1);
        tester.CloseArena(pointer1.Pointer);
        Assert.Equal((string[])["downH"], logs);
        logs.Clear();

        hori.AddPointer(down2);
        vert.AddPointer(down2);
        tester.Route(down2);
        tester.CloseArena(pointer2.Pointer);
        Assert.Equal((string[])[], logs);
        logs.Clear();

        tester.Route(pointer1.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer1.Pointer);
        Assert.Equal((string[])["downT", "upT"], logs);
        logs.Clear();

        tester.Route(pointer2.Move(new Offset(100.0, 100.0)));
        Assert.Equal((string[])["startH"], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        Assert.Equal((string[])["endH"], logs);
        logs.Clear();
    }

    [Fact(DisplayName =
        "On multiple pointers, canceled pointers (due to buttons) do not prevent later pointers getting accepted")]
    public void OnMultiplePointersCanceledPointersDueToButtonsDoNotPreventLaterPointersGettingAc()
    {
        using var tester = new GestureTester();
        // This test simulates the following scenario:
        // P1 down, P2 down, P1 change buttons, P2 moves away
        List<string> logs = [];
        var hori = new HorizontalDragGestureRecognizer();
        hori.OnDown = details => logs.Add("downH");
        hori.OnStart = details => logs.Add("startH");
        hori.OnUpdate = details => logs.Add("updateH");
        hori.OnEnd = details => logs.Add("endH");
        hori.OnCancel = () => logs.Add("cancelH");
        // Competitor
        var vert = new TapGestureRecognizer();
        vert.OnTapDown = details => logs.Add("downT");
        vert.OnTapUp = details => logs.Add("upT");
        vert.OnTapCancel = () => { };

        var pointer1 = new TestPointer();
        var pointer2 = new TestPointer(2);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 10.0));

        hori.AddPointer(down1);
        vert.AddPointer(down1);
        tester.Route(down1);
        tester.CloseArena(pointer1.Pointer);

        hori.AddPointer(down2);
        vert.AddPointer(down2);
        tester.Route(down2);
        tester.CloseArena(pointer2.Pointer);
        Assert.Equal((string[])["downH"], logs);
        logs.Clear();

        // Pointer 1 changes buttons, which cancel tap, leaving drag the only
        // remaining member of arena 1, therefore drag is accepted.
        tester.Route(pointer1.Move(new Offset(9.9, 9.9), buttons: PointerButtons.Secondary));
        Assert.Equal((string[])["startH"], logs);
        logs.Clear();

        tester.Route(pointer2.Move(new Offset(100.0, 100.0)));
        Assert.Equal((string[])["updateH"], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        Assert.Equal((string[])["endH"], logs);
        logs.Clear();
    }

    [Fact(DisplayName =
        "On multiple pointers, the last tracking pointer can be rejected by [resolvePointer] when the other "
        + "pointer already accepted the VerticalDragGestureRecognizer")]
    public void OnMultiplePointersTheLastTrackingPointerCanBeRejectedByResolvePointerWhenTheOthe()
    {
        using var tester = new GestureTester();
        // Regressing test for https://github.com/flutter/flutter/issues/68373
        List<string> logs = [];
        var drag = new VerticalDragGestureRecognizer();
        drag.OnDown = details => logs.Add("downD");
        drag.OnStart = details => logs.Add("startD");
        drag.OnUpdate = details => logs.Add("updateD");
        drag.OnEnd = details => logs.Add("endD");
        drag.OnCancel = () => logs.Add("cancelD");
        // Competitor
        var tap = new TapGestureRecognizer();
        tap.OnTapDown = details => logs.Add("downT");
        tap.OnTapUp = details => logs.Add("upT");
        tap.OnTapCancel = () => { };

        var pointer1 = new TestPointer();
        var pointer2 = new TestPointer(2);
        var pointer3 = new TestPointer(3);
        var pointer4 = new TestPointer(4);

        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        PointerDownEvent down2 = pointer2.Down(new Offset(11.0, 11.0));
        PointerDownEvent down3 = pointer3.Down(new Offset(12.0, 12.0));
        PointerDownEvent down4 = pointer4.Down(new Offset(13.0, 13.0));

        tap.AddPointer(down1);
        drag.AddPointer(down1);
        tester.CloseArena(pointer1.Pointer);
        tester.Route(down1);
        Assert.Equal((string[])["downD"], logs);
        logs.Clear();

        tap.AddPointer(down2);
        drag.AddPointer(down2);
        tester.CloseArena(pointer2.Pointer);
        tester.Route(down2);
        Assert.Equal((string[])[], logs);

        tap.AddPointer(down3);
        drag.AddPointer(down3);
        tester.CloseArena(pointer3.Pointer);
        tester.Route(down3);
        Assert.Equal((string[])[], logs);

        drag.AddPointer(down4);
        tester.CloseArena(pointer4.Pointer);
        tester.Route(down4);
        Assert.Equal((string[])["startD"], logs);
        logs.Clear();

        tester.Route(pointer2.Up());
        GestureBinding.Instance.GestureArena.Sweep(pointer2.Pointer);
        Assert.Equal((string[])[], logs);

        tester.Route(pointer4.Cancel());
        Assert.Equal((string[])[], logs);

        tester.Route(pointer3.Cancel());
        Assert.Equal((string[])[], logs);

        tester.Route(pointer1.Cancel());
        Assert.Equal((string[])["endD"], logs);
        logs.Clear();
    }

    [Fact(DisplayName = "Does not crash when one of the 2 pointers wins by default and is then released")]
    public void DoesNotCrashWhenOneOfThe2PointersWinsByDefaultAndIsThenReleased()
    {
        using var tester = new GestureTester();
        // Regression test for https://github.com/flutter/flutter/issues/82784
        bool didStartDrag = false;
        var drag = new HorizontalDragGestureRecognizer();
        drag.OnStart = _ => didStartDrag = true;
        drag.OnEnd = details => { };
        drag.DragStartBehavior = DragStartBehavior.Down;
        var tap = new TapGestureRecognizer();
        tap.OnTap = () => { };
        var tap2 = new TapGestureRecognizer();
        tap2.OnTap = () => { };

        // The pointer1 is caught by drag and tap.
        var pointer1 = new TestPointer(5);
        PointerDownEvent down1 = pointer1.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down1);
        tap.AddPointer(down1);
        tester.CloseArena(pointer1.Pointer);
        tester.Route(down1);

        // The pointer2 is caught by drag and tap2.
        var pointer2 = new TestPointer(6);
        PointerDownEvent down2 = pointer2.Down(new Offset(10.0, 10.0));
        drag.AddPointer(down2);
        tap2.AddPointer(down2);
        tester.CloseArena(pointer2.Pointer);
        tester.Route(down2);

        // The tap is disposed, leaving drag the default winner.
        tap.Dispose();

        // Wait for microtasks to finish, during which drag claims victory.
        tester.Async.FlushMicrotasks();
        Assert.True(didStartDrag);

        // The pointer1 is released, leaving pointer2 drag's only pointer.
        tester.Route(pointer1.Up());

        drag.Dispose();

        // Passes if no crashes here.
        tap2.Dispose();
    }

    [Fact(DisplayName = "Should recognize pan gestures from platform")]
    public void ShouldRecognizePanGesturesFromPlatform()
    {
        using var tester = new GestureTester();
        var pan = new PanGestureRecognizer();
        // We need a competing gesture recognizer so that the gesture is not immediately claimed.
        var competingPan = new PanGestureRecognizer();

        bool didStartPan = false;
        pan.OnStart = _ => didStartPan = true;

        Offset? updatedScrollDelta = null;
        pan.OnUpdate = details => updatedScrollDelta = details.Delta;

        bool didEndPan = false;
        pan.OnEnd = details => didEndPan = true;

        var pointer = new TestPointer(2, PointerDeviceKind.Trackpad);
        PointerPanZoomStartEvent start = pointer.PanZoomStart(new Offset(10.0, 10.0));
        pan.AddPointerPanZoom(start);
        competingPan.AddPointerPanZoom(start);
        tester.CloseArena(2);
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.False(didEndPan);

        tester.Route(start);
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.False(didEndPan);

        // Gesture will be claimed when distance reaches kPanSlop, which was 36.0 when this test was last updated.
        tester.Route(pointer.PanZoomUpdate(new Offset(10.0, 10.0), pan: new Offset(20.0, 20.0)));
        // moved 20 horizontally and 20 vertically which is 28 total
        Assert.False(didStartPan);
        // 28 < 36
        tester.Route(pointer.PanZoomUpdate(new Offset(10.0, 10.0), pan: new Offset(30.0, 30.0)));
        // moved 30 horizontally and 30 vertically which is 42 total
        Assert.True(didStartPan);
        // 42 > 36
        didStartPan = false;
        Assert.False(didEndPan);

        tester.Route(pointer.PanZoomUpdate(new Offset(10.0, 10.0), pan: new Offset(30.0, 25.0)));
        Assert.False(didStartPan);
        Assert.Equal(new Offset(0.0, -5.0), updatedScrollDelta);
        updatedScrollDelta = null;
        Assert.False(didEndPan);

        tester.Route(pointer.PanZoomEnd());
        Assert.False(didStartPan);
        Assert.Null(updatedScrollDelta);
        Assert.True(didEndPan);
        didEndPan = false;
    }
}
