using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/draggable_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DraggableDartParityTests
{
    [Theory(DisplayName = "Drag and drop - overlapping targets: a rejecting upper one does not hide a lower one")]
    [InlineData(false)]
    [InlineData(true)]
    public void OverlappingTargets_TheUpperOneWinsOnlyWhenItAccepts(bool upperAccepts)
    {
        using var tester = new FrameworkDartTester();
        List<int> upperAccepted = [];
        List<int> lowerAccepted = [];
        var topKey = new ValueKey<string>("upper");
        var bottomKey = new ValueKey<string>("lower");

        Widget Target(Key key, double left, double width, bool accepts, List<int> accepted) => new Positioned(
            left: left,
            top: 0.0,
            width: width,
            height: 400.0,
            child: new DragTarget<int>(
                key: key,
                onWillAcceptWithDetails: _ => accepts,
                onAcceptWithDetails: details => accepted.Add(details.Data),
                builder: (_, _, _) => SizedBox.Expand()));

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new Expanded(child: new Stack(
                    children:
                    [
                        Target(bottomKey, 200.0, 200.0, accepts: true, lowerAccepted),
                        Target(topKey, 0.0, 300.0, accepts: upperAccepts, upperAccepted),
                    ])),
            ])));

        Rect topRect = tester.GetRect(Find.ByKey(topKey));
        Rect bottomRect = tester.GetRect(Find.ByKey(bottomKey));
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Source")), PointerDeviceKind.Touch);
        tester.Pump();

        // Enter the upper target alone first, then the overlap.
        gesture.MoveTo(new Offset(topRect.Left + 20.0, topRect.Center.Dy));
        tester.Pump();
        gesture.MoveTo(new Offset(bottomRect.Left + 20.0, bottomRect.Center.Dy));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(upperAccepts ? [1] : [], upperAccepted);
        Assert.Equal(upperAccepts ? [] : [1], lowerAccepted);
    }

    [Fact(DisplayName = "Drag and drop - control test")]
    public void DragAndDropControlTest()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        int dragStartedCount = 0;
        int moveCount = 0;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragStarted: () => ++dragStartedCount,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onMove: _ => moveCount++,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(0, dragStartedCount);
        Assert.Equal(0, moveCount);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(1, dragStartedCount);
        Assert.Equal(0, moveCount);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(1, dragStartedCount);
        Assert.Equal(1, moveCount);

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(1, dragStartedCount);
        Assert.Equal(1, moveCount);
    }

    [Fact(DisplayName = "Drag and drop - onLeave callback fires correctly with generic parameter")]
    public void DragAndDropOnLeaveCallbackFiresCorrectlyWithGenericParameter()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, int> leftBehind = new Dictionary<string, int>
        {
            ["Target 1"] = 0,
            ["Target 2"] = 0,
        };

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 1")),
                    onLeave: data =>
                    {
                        if (data != null)
                        {
                            leftBehind["Target 1"] = leftBehind["Target 1"]! + data;
                        }
                    }),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 2")),
                    onLeave: data =>
                    {
                        if (data != null)
                        {
                            leftBehind["Target 2"] = leftBehind["Target 2"]! + data;
                        }
                    }),
            ])));

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset thirdLocation = tester.GetCenter(Find.Text("Target 2"));
        gesture.MoveTo(thirdLocation);
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(1, leftBehind["Target 2"]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(1, leftBehind["Target 2"]);
    }

    [Fact(DisplayName = "Drag and drop - onLeave callback fires correctly")]
    public void DragAndDropOnLeaveCallbackFiresCorrectly()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, int> leftBehind = new Dictionary<string, int>
        {
            ["Target 1"] = 0,
            ["Target 2"] = 0,
        };

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 1")),
                    onLeave: data =>
                    {
                        if (data is int)
                        {
                            leftBehind["Target 1"] = leftBehind["Target 1"]! + data;
                        }
                    }),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 2")),
                    onLeave: data =>
                    {
                        if (data is int)
                        {
                            leftBehind["Target 2"] = leftBehind["Target 2"]! + data;
                        }
                    }),
            ])));

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(0, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        Offset thirdLocation = tester.GetCenter(Find.Text("Target 2"));
        gesture.MoveTo(thirdLocation);
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(0, leftBehind["Target 2"]);

        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(1, leftBehind["Target 2"]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, leftBehind["Target 1"]);
        Assert.Equal(1, leftBehind["Target 2"]);
    }

    [Fact(DisplayName = "Drag and drop - onMove callback fires correctly with generic parameter")]
    public void DragAndDropOnMoveCallbackFiresCorrectlyWithGenericParameter()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, int> targetMoveCount = new Dictionary<string, int>
        {
            ["Target 1"] = 0,
            ["Target 2"] = 0,
        };

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 1")),
                    onMove: details => targetMoveCount["Target 1"] = targetMoveCount["Target 1"]! + details.Data),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 2")),
                    onMove: details => targetMoveCount["Target 2"] = targetMoveCount["Target 2"]! + details.Data),
            ])));

        Assert.Equal(0, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(1, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset thirdLocation = tester.GetCenter(Find.Text("Target 2"));
        gesture.MoveTo(thirdLocation);
        tester.Pump();

        Assert.Equal(1, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);

        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(2, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(2, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);
    }

    [Fact(DisplayName = "Drag and drop - onMove callback fires correctly")]
    public void DragAndDropOnMoveCallbackFiresCorrectly()
    {
        using var tester = new FrameworkDartTester();
        Dictionary<string, int> targetMoveCount = new Dictionary<string, int>
        {
            ["Target 1"] = 0,
            ["Target 2"] = 0,
        };

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 1")),
                    onMove: details =>
                    {
                        if (details.Data is int)
                        {
                            targetMoveCount["Target 1"] = targetMoveCount["Target 1"]! + ((int)details.Data);
                        }
                    }),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target 2")),
                    onMove: details =>
                    {
                        if (details.Data is int)
                        {
                            targetMoveCount["Target 2"] = targetMoveCount["Target 2"]! + ((int)details.Data);
                        }
                    }),
            ])));

        Assert.Equal(0, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(1, targetMoveCount["Target 1"]);
        Assert.Equal(0, targetMoveCount["Target 2"]);

        Offset thirdLocation = tester.GetCenter(Find.Text("Target 2"));
        gesture.MoveTo(thirdLocation);
        tester.Pump();

        Assert.Equal(1, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);

        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Equal(2, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);

        gesture.Up();
        tester.Pump();

        Assert.Equal(2, targetMoveCount["Target 1"]);
        Assert.Equal(1, targetMoveCount["Target 2"]);
    }

    [Fact(DisplayName = "Drag and drop - onMove is not called if moved with null data")]
    public void DragAndDropOnMoveIsNotCalledIfMovedWithNullData()
    {
        using var tester = new FrameworkDartTester();
        bool onMoveCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int?>(feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int?>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onMove: details => onMoveCalled = true),
            ])));

        Assert.False(onMoveCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.False(onMoveCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.False(onMoveCalled);
        gesture.Up();
        tester.Pump();

        Assert.False(onMoveCalled);
    }

    [Fact(DisplayName = "Drag and drop - dragging over button")]
    public void DragAndDropDraggingOverButton()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new Stack(
                    children:
                    [
                        new GestureDetector(
                            behavior: HitTestBehavior.Opaque,
                            onTap: () => events.Add("tap"),
                            child: new Text("Button")),
                        new DragTarget<int>(
                            builder: (context, data, rejects) => new IgnorePointer(child: new Text("Target")),
                            onAccept: data => events.Add("drop"),
                            onAcceptWithDetails: _ => events.Add("details")),
                    ]),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.OneWidget(Find.Text("Button"));

        // taps (we check both to make sure the test is consistent)
        Assert.Empty(events);
        tester.Tap(Find.Text("Button"));
        Assert.Equal((string[])["tap"], events);
        events.Clear();

        Assert.Empty(events);
        tester.Tap(Find.Text("Target"));
        // (inside IgnorePointer)
        Assert.Equal((string[])["tap"], events);
        events.Clear();

        // drag and drop
        firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(events);
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop", "details"], events);
        events.Clear();

        // drag and tap and drop
        firstLocation = tester.GetCenter(Find.Text("Source"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(events);
        tester.Tap(Find.Text("Button"));
        tester.Tap(Find.Text("Target"));
        // (inside IgnorePointer)
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["tap", "tap", "drop", "details"], events);
        events.Clear();
    }

    [Fact(DisplayName = "Drag and drop - tapping button")]
    public void DragAndDropTappingButton()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    child: new GestureDetector(
                        behavior: HitTestBehavior.Opaque,
                        onTap: () => events.Add("tap"),
                        child: new Text("Button"))),
                new DragTarget<int>(
                    builder: (context, data, rejects) =>
                    {
                        // Ensure the drag target is big enough with the default text font size provided by WidgetsApp.
                        return new SizedBox(height: 100.0, child: new Text("Target"));
                    },
                    onAccept: data => events.Add("drop"),
                    onAcceptWithDetails: _ => events.Add("details")),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Button"));
        Finds.OneWidget(Find.Text("Target"));

        Assert.Empty(events);
        tester.Tap(Find.Text("Button"));
        Assert.Equal((string[])["tap"], events);
        events.Clear();

        firstLocation = tester.GetCenter(Find.Text("Button"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(events);
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop", "details"], events);
        events.Clear();
    }

    [Fact(DisplayName = "Drag and drop - long press draggable, short press")]
    public void DragAndDropLongPressDraggableShortPress()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new LongPressDraggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add("drop"),
                    onAcceptWithDetails: _ => events.Add("details")),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Target"));

        Assert.Empty(events);
        tester.Tap(Find.Text("Source"));
        Assert.Empty(events);

        firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(events);
        gesture.Up();
        tester.Pump();
        Assert.Empty(events);
    }

    [Fact(DisplayName = "Drag and drop - long press draggable, long press")]
    public void DragAndDropLongPressDraggableLongPress()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add("drop"),
                    onAcceptWithDetails: _ => events.Add("details")),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Target"));

        Assert.Empty(events);
        tester.Tap(Find.Text("Source"));
        Assert.Empty(events);

        firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        tester.Pump(TimeSpan.FromSeconds(20));

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(events);
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop", "details"], events);
    }

    [Fact(DisplayName = "Drag and drop - horizontal and vertical draggables in vertical block")]
    public void DragAndDropHorizontalAndVerticalDraggablesInVerticalBlock()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;
        Offset thirdLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new ListView(
            dragStartBehavior: DragStartBehavior.Down,
            children:
            [
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add($"drop {data}"),
                    onAcceptWithDetails: _ => events.Add("details")),
                new Container(height: 400.0),
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    affinity: Axis.Horizontal,
                    child: new Text("H")),
                new Draggable<int>(
                    data: 2,
                    feedback: new Text("Dragging"),
                    affinity: Axis.Vertical,
                    child: new Text("V")),
                new Container(height: 500.0),
                new Container(height: 500.0),
                new Container(height: 500.0),
                new Container(height: 500.0),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Target"));
        Finds.OneWidget(Find.Text("H"));
        Finds.OneWidget(Find.Text("V"));

        // vertical draggable drags vertically
        Assert.Empty(events);
        firstLocation = tester.GetCenter(Find.Text("V"));
        secondLocation = tester.GetCenter(Find.Text("Target"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 2", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dy > 0.0);
        events.Clear();

        // horizontal draggable drags horizontally
        Assert.Empty(events);
        firstLocation = tester.GetTopLeft(Find.Text("H"));
        secondLocation = tester.GetTopRight(Find.Text("H"));
        thirdLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 1", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dy > 0.0);
        events.Clear();

        // vertical draggable drags horizontally when there's no competition
        // from other gesture detectors
        Assert.Empty(events);
        firstLocation = tester.GetTopLeft(Find.Text("V"));
        secondLocation = tester.GetTopRight(Find.Text("V"));
        thirdLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 2", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dy > 0.0);
        events.Clear();

        // horizontal draggable doesn't drag vertically when there is competition
        // for vertical gestures
        Assert.Empty(events);
        firstLocation = tester.GetCenter(Find.Text("H"));
        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        // scrolls off screen!
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])[], events);
        Finds.Nothing(Find.Text("Target"));
        events.Clear();
    }

    [Fact(DisplayName = "Drag and drop - horizontal and vertical draggables in horizontal block")]
    public void DragAndDropHorizontalAndVerticalDraggablesInHorizontalBlock()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;
        Offset thirdLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new ListView(
            dragStartBehavior: DragStartBehavior.Down,
            scrollDirection: Axis.Horizontal,
            children:
            [
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add($"drop {data}"),
                    onAcceptWithDetails: _ => events.Add("details")),
                new Container(width: 400.0),
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    affinity: Axis.Horizontal,
                    child: new Text("H")),
                new Draggable<int>(
                    data: 2,
                    feedback: new Text("Dragging"),
                    affinity: Axis.Vertical,
                    child: new Text("V")),
                new Container(width: 500.0),
                new Container(width: 500.0),
                new Container(width: 500.0),
                new Container(width: 500.0),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Target"));
        Finds.OneWidget(Find.Text("H"));
        Finds.OneWidget(Find.Text("V"));

        // horizontal draggable drags horizontally
        Assert.Empty(events);
        firstLocation = tester.GetCenter(Find.Text("H"));
        secondLocation = tester.GetCenter(Find.Text("Target"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 1", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dx > 0.0);
        events.Clear();

        // vertical draggable drags vertically
        Assert.Empty(events);
        firstLocation = tester.GetTopLeft(Find.Text("V"));
        secondLocation = tester.GetBottomLeft(Find.Text("V"));
        thirdLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 2", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dx > 0.0);
        events.Clear();

        // horizontal draggable drags vertically when there's no competition
        // from other gesture detectors
        Assert.Empty(events);
        firstLocation = tester.GetTopLeft(Find.Text("H"));
        secondLocation = tester.GetBottomLeft(Find.Text("H"));
        thirdLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])["drop 1", "details"], events);
        Assert.True(tester.GetCenter(Find.Text("Target")).Dx > 0.0);
        events.Clear();

        // vertical draggable doesn't drag horizontally when there is competition
        // for horizontal gestures
        Assert.Empty(events);
        firstLocation = tester.GetCenter(Find.Text("V"));
        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        // scrolls off screen!
        gesture.Up();
        tester.Pump();
        Assert.Equal((string[])[], events);
        Finds.Nothing(Find.Text("Target"));
        events.Clear();
    }

    private readonly List<string> _events = [];

    private Widget Build()
    {
        return new TestWidgetsApp(home: new ListView(
            scrollDirection: Axis.Horizontal,
            children:
            [
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => _events.Add($"drop {data}"),
                    onAcceptWithDetails: _ => _events.Add("details")),
                new Container(width: 400.0),
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("H"),
                    childWhenDragging: new SizedBox(),
                    axis: Axis.Horizontal,
                    child: new Text("H")),
                new Draggable<int>(
                    data: 2,
                    feedback: new Text("V"),
                    childWhenDragging: new SizedBox(),
                    axis: Axis.Vertical,
                    child: new Text("V")),
                new Draggable<int>(
                    data: 3,
                    feedback: new Text("N"),
                    childWhenDragging: new SizedBox(),
                    child: new Text("N")),
                new Container(width: 500.0),
                new Container(width: 500.0),
                new Container(width: 500.0),
                new Container(width: 500.0),
            ]));
    }

    [Fact(DisplayName =
        "Drag and drop - Draggables with a set axis only move along that axis Null axis draggable moves "
        + "along all axes")]
    public void NullAxisDraggableMovesAlongAllAxes()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Build());
        Offset firstLocation = tester.GetTopLeft(Find.Text("N"));
        Offset secondLocation = firstLocation + new Offset(300.0, 300.0);
        Offset thirdLocation = firstLocation + new Offset(-300.0, -300.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Assert.Equal(secondLocation, tester.GetTopLeft(Find.Text("N")));
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        Assert.Equal(thirdLocation, tester.GetTopLeft(Find.Text("N")));
    }

    [Fact(DisplayName =
        "Drag and drop - Draggables with a set axis only move along that axis Horizontal axis draggable "
        + "moves horizontally")]
    public void HorizontalAxisDraggableMovesHorizontally()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Build());
        Offset firstLocation = tester.GetTopLeft(Find.Text("H"));
        Offset secondLocation = firstLocation + new Offset(300.0, 0.0);
        Offset thirdLocation = firstLocation + new Offset(-300.0, 0.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Assert.Equal(secondLocation, tester.GetTopLeft(Find.Text("H")));
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        Assert.Equal(thirdLocation, tester.GetTopLeft(Find.Text("H")));
    }

    [Fact(DisplayName =
        "Drag and drop - Draggables with a set axis only move along that axis Horizontal axis draggable "
        + "does not move vertically")]
    public void HorizontalAxisDraggableDoesNotMoveVertically()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Build());
        Offset firstLocation = tester.GetTopLeft(Find.Text("H"));
        Offset secondDragLocation = firstLocation + new Offset(300.0, 200.0);
        // The horizontal drag widget won't scroll vertically.
        Offset secondWidgetLocation = firstLocation + new Offset(300.0, 0.0);
        Offset thirdDragLocation = firstLocation + new Offset(-300.0, -200.0);
        Offset thirdWidgetLocation = firstLocation + new Offset(-300.0, 0.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondDragLocation);
        tester.Pump();
        Assert.Equal(secondWidgetLocation, tester.GetTopLeft(Find.Text("H")));
        gesture.MoveTo(thirdDragLocation);
        tester.Pump();
        Assert.Equal(thirdWidgetLocation, tester.GetTopLeft(Find.Text("H")));
    }

    [Fact(DisplayName =
        "Drag and drop - Draggables with a set axis only move along that axis Vertical axis draggable moves "
        + "vertically")]
    public void VerticalAxisDraggableMovesVertically()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Build());
        Offset firstLocation = tester.GetTopLeft(Find.Text("V"));
        Offset secondLocation = firstLocation + new Offset(0.0, 300.0);
        Offset thirdLocation = firstLocation + new Offset(0.0, -300.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Assert.Equal(secondLocation, tester.GetTopLeft(Find.Text("V")));
        gesture.MoveTo(thirdLocation);
        tester.Pump();
        Assert.Equal(thirdLocation, tester.GetTopLeft(Find.Text("V")));
    }

    [Fact(DisplayName =
        "Drag and drop - Draggables with a set axis only move along that axis Vertical axis draggable does "
        + "not move horizontally")]
    public void VerticalAxisDraggableDoesNotMoveHorizontally()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Build());
        Offset firstLocation = tester.GetTopLeft(Find.Text("V"));
        Offset secondDragLocation = firstLocation + new Offset(200.0, 300.0);
        // The vertical drag widget won't scroll horizontally.
        Offset secondWidgetLocation = firstLocation + new Offset(0.0, 300.0);
        Offset thirdDragLocation = firstLocation + new Offset(-200.0, -300.0);
        Offset thirdWidgetLocation = firstLocation + new Offset(0.0, -300.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondDragLocation);
        tester.Pump();
        Assert.Equal(secondWidgetLocation, tester.GetTopLeft(Find.Text("V")));
        gesture.MoveTo(thirdDragLocation);
        tester.Pump();
        Assert.Equal(thirdWidgetLocation, tester.GetTopLeft(Find.Text("V")));
    }

    private int _updated = 0;

    private Offset _dragDelta = Offset.Zero;

    private void DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisSetUp()
    {
        _updated = 0;
        _dragDelta = Offset.Zero;
    }

    private Widget DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisBuild()
    {
        return new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragUpdate: details =>
                    {
                        _dragDelta += details.Delta;
                        _updated++;
                    },
                    child: new Text("Source")),
                new Draggable<int>(
                    data: 2,
                    feedback: new Text("Vertical Dragging"),
                    onDragUpdate: details =>
                    {
                        _dragDelta += details.Delta;
                        _updated++;
                    },
                    axis: Axis.Vertical,
                    child: new Text("Vertical Source")),
                new Draggable<int>(
                    data: 3,
                    feedback: new Text("Horizontal Dragging"),
                    onDragUpdate: details =>
                    {
                        _dragDelta += details.Delta;
                        _updated++;
                    },
                    axis: Axis.Horizontal,
                    child: new Text("Horizontal Source")),
            ]));
    }

    [Fact(DisplayName =
        "Drag and drop - onDragUpdate called if draggable moves along a set axis Null axis onDragUpdate "
        + "called only if draggable moves in any direction")]
    public void NullAxisOnDragUpdateCalledOnlyIfDraggableMovesInAnyDirection()
    {
        using var tester = new FrameworkDartTester();
        DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisSetUp();
        tester.PumpWidget(DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisBuild());

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));

        gesture.MoveBy(new Offset(10.0, 10.0));
        tester.Pump();

        Assert.Equal(1, _updated);

        gesture.MoveBy(Offset.Zero);
        tester.Pump();

        Assert.Equal(1, _updated);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, _updated);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.Equal(10.0, _dragDelta.Dx);
        Assert.Equal(10.0, _dragDelta.Dy);
    }

    [Fact(DisplayName =
        "Drag and drop - onDragUpdate called if draggable moves along a set axis Vertical axis onDragUpdate "
        + "only called if draggable moves vertical")]
    public void VerticalAxisOnDragUpdateOnlyCalledIfDraggableMovesVertical()
    {
        using var tester = new FrameworkDartTester();
        DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisSetUp();
        tester.PumpWidget(DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisBuild());

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Vertical Source"));
        Finds.Nothing(Find.Text("Vertical Dragging"));

        Offset firstLocation = tester.GetCenter(Find.Text("Vertical Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Vertical Source"));
        Finds.OneWidget(Find.Text("Vertical Dragging"));

        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        Assert.Equal(1, _updated);

        gesture.MoveBy(new Offset(10.0, 0.0));
        tester.Pump();

        Assert.Equal(1, _updated);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, _updated);
        Finds.OneWidget(Find.Text("Vertical Source"));
        Finds.Nothing(Find.Text("Vertical Dragging"));
        Assert.Equal(0.0, _dragDelta.Dx);
        Assert.Equal(10.0, _dragDelta.Dy);
    }

    [Fact(DisplayName =
        "Drag and drop - onDragUpdate called if draggable moves along a set axis Horizontal axis "
        + "onDragUpdate only called if draggable moves horizontal")]
    public void HorizontalAxisOnDragUpdateOnlyCalledIfDraggableMovesHorizontal()
    {
        using var tester = new FrameworkDartTester();
        DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisSetUp();
        tester.PumpWidget(DragAndDropOnDragUpdateCalledIfDraggableMovesAlongASetAxisBuild());

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Horizontal Source"));
        Finds.Nothing(Find.Text("Horizontal Dragging"));

        Offset firstLocation = tester.GetCenter(Find.Text("Horizontal Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(0, _updated);
        Finds.OneWidget(Find.Text("Horizontal Source"));
        Finds.OneWidget(Find.Text("Horizontal Dragging"));

        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        Assert.Equal(0, _updated);

        gesture.MoveBy(new Offset(10.0, 0.0));
        tester.Pump();

        Assert.Equal(1, _updated);

        gesture.Up();
        tester.Pump();

        Assert.Equal(1, _updated);
        Finds.OneWidget(Find.Text("Horizontal Source"));
        Finds.Nothing(Find.Text("Horizontal Dragging"));
        Assert.Equal(10.0, _dragDelta.Dx);
        Assert.Equal(0.0, _dragDelta.Dy);
    }

    [Fact(DisplayName = "Drag and drop - onDraggableCanceled not called if dropped on accepting target")]
    public void DragAndDropOnDraggableCanceledNotCalledIfDroppedOnAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDraggableCanceledCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDraggableCanceled: (velocity, offset) => onDraggableCanceledCalled = true,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);
    }

    [Fact(DisplayName = "Drag and drop - onDraggableCanceled called if dropped on non-accepting target")]
    public void DragAndDropOnDraggableCanceledCalledIfDroppedOnNonAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDraggableCanceledCalled = false;
        Velocity onDraggableCanceledVelocity = default;
        Offset onDraggableCanceledOffset = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDraggableCanceled: (velocity, offset) =>
                    {
                        onDraggableCanceledCalled = true;
                        onDraggableCanceledVelocity = velocity;
                        onDraggableCanceledOffset = offset;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAccept: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDraggableCanceledCalled);
        Assert.Equal(Velocity.Zero, onDraggableCanceledVelocity);
        Assert.Equal(new Offset(secondLocation.Dx, secondLocation.Dy), onDraggableCanceledOffset);
    }

    [Fact(DisplayName = "Drag and drop - onDraggableCanceled called if dropped on non-accepting target with details")]
    public void DragAndDropOnDraggableCanceledCalledIfDroppedOnNonAcceptingTargetWithDetails()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDraggableCanceledCalled = false;
        Velocity onDraggableCanceledVelocity = default;
        Offset onDraggableCanceledOffset = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDraggableCanceled: (velocity, offset) =>
                    {
                        onDraggableCanceledCalled = true;
                        onDraggableCanceledVelocity = velocity;
                        onDraggableCanceledOffset = offset;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAcceptWithDetails: details => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDraggableCanceledCalled);
        Assert.Equal(Velocity.Zero, onDraggableCanceledVelocity);
        Assert.Equal(new Offset(secondLocation.Dx, secondLocation.Dy), onDraggableCanceledOffset);
    }

    [Fact(DisplayName =
        "Drag and drop - onDraggableCanceled called if dropped on non-accepting target with correct velocity")]
    public void DragAndDropOnDraggableCanceledCalledIfDroppedOnNonAcceptingTargetWithCorrectVelo()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDraggableCanceledCalled = false;
        Velocity onDraggableCanceledVelocity = default;
        Offset onDraggableCanceledOffset = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Source"),
                    onDraggableCanceled: (velocity, offset) =>
                    {
                        onDraggableCanceledCalled = true;
                        onDraggableCanceledVelocity = velocity;
                        onDraggableCanceledOffset = offset;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAccept: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDraggableCanceledCalled);

        Offset flingStart = tester.GetTopLeft(Find.Text("Source"));
        tester.FlingFrom(flingStart, new Offset(0.0, 100.0), 1000.0);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDraggableCanceledCalled);
        Assert.True(Math.Abs(onDraggableCanceledVelocity.PixelsPerSecond.Dx) < 0.0000001);
        Assert.True(Math.Abs((onDraggableCanceledVelocity.PixelsPerSecond.Dy - 1000.0)) < 0.0000001);
        Assert.Equal(new Offset(flingStart.Dx, flingStart.Dy) + new Offset(0.0, 100.0), onDraggableCanceledOffset);
    }

    [Fact(DisplayName = "Drag and drop - onDragEnd not called if dropped on non-accepting target")]
    public void DragAndDropOnDragEndNotCalledIfDroppedOnNonAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragEndCalled = false;
        DraggableDetails onDragEndDraggableDetails = default;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragEnd: details =>
                    {
                        onDragEndCalled = true;
                        onDragEndDraggableDetails = details;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAccept: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragEndCalled);
        Assert.NotNull(onDragEndDraggableDetails);
        Assert.False(onDragEndDraggableDetails.WasAccepted);
        Assert.Equal(Velocity.Zero, onDragEndDraggableDetails.Velocity);
        Assert.Equal(
            new Offset(secondLocation.Dx, secondLocation.Dy - firstLocation.Dy),
            onDragEndDraggableDetails.Offset);
    }

    [Fact(DisplayName = "Drag and drop - onDragEnd not called if dropped on non-accepting target with details")]
    public void DragAndDropOnDragEndNotCalledIfDroppedOnNonAcceptingTargetWithDetails()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragEndCalled = false;
        DraggableDetails onDragEndDraggableDetails = default;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragEnd: details =>
                    {
                        onDragEndCalled = true;
                        onDragEndDraggableDetails = details;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAcceptWithDetails: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragEndCalled);
        Assert.NotNull(onDragEndDraggableDetails);
        Assert.False(onDragEndDraggableDetails.WasAccepted);
        Assert.Equal(Velocity.Zero, onDragEndDraggableDetails.Velocity);
        Assert.Equal(
            new Offset(secondLocation.Dx, secondLocation.Dy - firstLocation.Dy),
            onDragEndDraggableDetails.Offset);
    }

    [Fact(DisplayName =
        "Drag and drop - DragTarget rebuilds with and without rejected data when a rejected draggable "
        + "enters and leaves")]
    public void DragAndDropDragTargetRebuildsWithAndWithoutRejectedDataWhenARejectedDraggableEnt()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(
                        height: 100.0,
                        child: rejects.Count > 0 ? new Text("Rejected") : new Text("Target")),
                    onWillAccept: data => false),
            ])));

        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.Nothing(Find.Text("Target"));
        Finds.OneWidget(Find.Text("Rejected"));

        gesture.MoveTo(firstLocation);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));
    }

    [Fact(DisplayName = "Drag and drop - Can drag and drop over a non-accepting target multiple times")]
    public void DragAndDropCanDragAndDropOverANonAcceptingTargetMultipleTimes()
    {
        using var tester = new FrameworkDartTester();
        int numberOfTimesOnDraggableCanceledCalled = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDraggableCanceled: (velocity, offset) => numberOfTimesOnDraggableCanceledCalled++,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(
                        height: 100.0,
                        child: rejects.Count > 0 ? new Text("Rejected") : new Text("Target")),
                    onWillAccept: data => false),
            ])));

        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.Nothing(Find.Text("Target"));
        Finds.OneWidget(Find.Text("Rejected"));

        gesture.Up();
        tester.Pump();

        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));
        Assert.Equal(1, numberOfTimesOnDraggableCanceledCalled);

        // Drag and drop the Draggable onto the Target a second time.
        TestGesture secondGesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));

        secondGesture.MoveTo(secondLocation);
        tester.Pump();

        Finds.OneWidget(Find.Text("Dragging"));
        Finds.Nothing(Find.Text("Target"));
        Finds.OneWidget(Find.Text("Rejected"));

        secondGesture.Up();
        tester.Pump();

        Assert.Equal(2, numberOfTimesOnDraggableCanceledCalled);
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Finds.Nothing(Find.Text("Rejected"));
    }

    [Fact(DisplayName = "Drag and drop - onDragCompleted not called if dropped on non-accepting target")]
    public void DragAndDropOnDragCompletedNotCalledIfDroppedOnNonAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragCompletedCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragCompleted: () => onDragCompletedCalled = true,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAccept: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);
    }

    [Fact(DisplayName = "Drag and drop - onDragCompleted not called if dropped on non-accepting target with details")]
    public void DragAndDropOnDragCompletedNotCalledIfDroppedOnNonAcceptingTargetWithDetails()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragCompletedCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragCompleted: () => onDragCompletedCalled = true,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onWillAcceptWithDetails: data => false,
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset firstLocation = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);
    }

    [Fact(DisplayName = "Drag and drop - onDragEnd called if dropped on accepting target")]
    public void DragAndDropOnDragEndCalledIfDroppedOnAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragEndCalled = false;
        DraggableDetails onDragEndDraggableDetails = default;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragEnd: details =>
                    {
                        onDragEndCalled = true;
                        onDragEndDraggableDetails = details;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        gesture.Up();
        tester.Pump();

        Offset droppedLocation = tester.GetTopLeft(Find.Text("Target"));
        var expectedDropOffset = new Offset(droppedLocation.Dx, secondLocation.Dy - firstLocation.Dy);

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragEndCalled);
        Assert.NotNull(onDragEndDraggableDetails);
        Assert.True(onDragEndDraggableDetails.WasAccepted);
        Assert.Equal(Velocity.Zero, onDragEndDraggableDetails.Velocity);
        Assert.Equal(expectedDropOffset, onDragEndDraggableDetails.Offset);
    }

    [Fact(DisplayName = "DragTarget does not call onDragEnd when remove from the tree")]
    public void DragTargetDoesNotCallOnDragEndWhenRemoveFromTheTree()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;
        int timesOnDragEndCalled = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragEnd: details => timesOnDragEndCalled++,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add("drop"),
                    onAcceptWithDetails: _ => events.Add("details")),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Target"));

        Assert.Empty(events);
        tester.Tap(Find.Text("Source"));
        Assert.Empty(events);

        firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        tester.Pump(TimeSpan.FromSeconds(20));

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children: [new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source"))])));

        Assert.Empty(events);
        Assert.Equal(1, timesOnDragEndCalled);
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Drag and drop - onDragCompleted called if dropped on accepting target")]
    public void DragAndDropOnDragCompletedCalledIfDroppedOnAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragCompletedCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragCompleted: () => onDragCompletedCalled = true,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragCompletedCalled);
    }

    [Fact(DisplayName = "Drag and drop - allow pass through of unaccepted data test")]
    public void DragAndDropAllowPassThroughOfUnacceptedDataTest()
    {
        using var tester = new FrameworkDartTester();
        List<int> acceptedInts = [];
        List<DragTargetDetails<int>> acceptedIntsDetails = [];
        List<double> acceptedDoubles = [];
        List<DragTargetDetails<double>> acceptedDoublesDetails = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("IntDragging"), child: new Text("IntSource")),
                new Draggable<double>(data: 1.0, feedback: new Text("DoubleDragging"), child: new Text("DoubleSource")),
                new Stack(
                    children:
                    [
                        new DragTarget<int>(
                            builder: (context, data, rejects) => new IgnorePointer(child: new SizedBox(
                                height: 100.0,
                                child: new Text("Target1"))),
                            onAccept: acceptedInts.Add,
                            onAcceptWithDetails: acceptedIntsDetails.Add),
                        new DragTarget<double>(
                            builder: (context, data, rejects) => new IgnorePointer(child: new SizedBox(
                                height: 100.0,
                                child: new Text("Target2"))),
                            onAccept: acceptedDoubles.Add,
                            onAcceptWithDetails: acceptedDoublesDetails.Add),
                    ]),
            ])));

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.OneWidget(Find.Text("IntSource"));
        Finds.Nothing(Find.Text("IntDragging"));
        Finds.OneWidget(Find.Text("DoubleSource"));
        Finds.Nothing(Find.Text("DoubleDragging"));
        Finds.OneWidget(Find.Text("Target1"));
        Finds.OneWidget(Find.Text("Target2"));

        Offset intLocation = tester.GetCenter(Find.Text("IntSource"));
        Offset doubleLocation = tester.GetCenter(Find.Text("DoubleSource"));
        Offset targetLocation = tester.GetCenter(Find.Text("Target1"));

        // Drag the double draggable.
        TestGesture doubleGesture = tester.StartGesture(doubleLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.Nothing(Find.Text("IntDragging"));
        Finds.OneWidget(Find.Text("DoubleDragging"));

        doubleGesture.MoveTo(targetLocation);
        tester.Pump();

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.Nothing(Find.Text("IntDragging"));
        Finds.OneWidget(Find.Text("DoubleDragging"));

        doubleGesture.Up();
        tester.Pump();

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Equal((double[])[1.0], acceptedDoubles);
        Assert.Equal(1, acceptedDoublesDetails.Count);
        Assert.Equal(new Offset(316.0, 71.0), acceptedDoublesDetails[0].Offset);
        Finds.Nothing(Find.Text("IntDragging"));
        Finds.Nothing(Find.Text("DoubleDragging"));

        acceptedDoubles.Clear();
        acceptedDoublesDetails.Clear();

        // Drag the int draggable.
        TestGesture intGesture = tester.StartGesture(intLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.OneWidget(Find.Text("IntDragging"));
        Finds.Nothing(Find.Text("DoubleDragging"));

        intGesture.MoveTo(targetLocation);
        tester.Pump();

        Assert.Empty(acceptedInts);
        Assert.Empty(acceptedIntsDetails);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.OneWidget(Find.Text("IntDragging"));
        Finds.Nothing(Find.Text("DoubleDragging"));

        intGesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], acceptedInts);
        Assert.Equal(1, acceptedIntsDetails.Count);
        Assert.Equal(new Offset(337.0, 71.0), acceptedIntsDetails[0].Offset);
        Assert.Empty(acceptedDoubles);
        Assert.Empty(acceptedDoublesDetails);
        Finds.Nothing(Find.Text("IntDragging"));
        Finds.Nothing(Find.Text("DoubleDragging"));
    }

    [Fact(DisplayName = "Drag and drop - allow pass through of unaccepted data twice test")]
    public void DragAndDropAllowPassThroughOfUnacceptedDataTwiceTest()
    {
        using var tester = new FrameworkDartTester();
        List<DragTargetData> acceptedDragTargetDatas = [];
        List<DragTargetDetails<DragTargetData>> acceptedDragTargetDataDetails = [];
        List<ExtendedDragTargetData> acceptedExtendedDragTargetDatas = [];
        List<DragTargetDetails<ExtendedDragTargetData>> acceptedExtendedDragTargetDataDetails = [];
        var dragTargetData = new DragTargetData();
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<DragTargetData>(
                    data: dragTargetData,
                    feedback: new Text("Dragging"),
                    child: new Text("Source")),
                new Stack(
                    children:
                    [
                        new DragTarget<DragTargetData>(
                            builder: (context, data, rejects) => new IgnorePointer(child: new SizedBox(
                                height: 100.0,
                                child: new Text("Target1"))),
                            onAccept: acceptedDragTargetDatas.Add,
                            onAcceptWithDetails: acceptedDragTargetDataDetails.Add),
                        new DragTarget<ExtendedDragTargetData>(
                            builder: (context, data, rejects) => new IgnorePointer(child: new SizedBox(
                                height: 100.0,
                                child: new Text("Target2"))),
                            onAccept: acceptedExtendedDragTargetDatas.Add,
                            onAcceptWithDetails: acceptedExtendedDragTargetDataDetails.Add),
                    ]),
            ])));

        Offset dragTargetLocation = tester.GetCenter(Find.Text("Source"));
        Offset targetLocation = tester.GetCenter(Find.Text("Target1"));

        for (int i = 0; i < 2; i += 1)
        {
            TestGesture gesture = tester.StartGesture(dragTargetLocation, kind: PointerDeviceKind.Touch);
            tester.Pump();
            gesture.MoveTo(targetLocation);
            tester.Pump();
            gesture.Up();
            tester.Pump();

            Assert.Equal((DragTargetData[])[dragTargetData], acceptedDragTargetDatas);
            Assert.Equal(1, acceptedDragTargetDataDetails.Count);
            Assert.Equal(new Offset(358.0, 57.0), acceptedDragTargetDataDetails[0].Offset);
            Assert.Empty(acceptedExtendedDragTargetDatas);
            Assert.Empty(acceptedExtendedDragTargetDataDetails);

            acceptedDragTargetDatas.Clear();
            acceptedDragTargetDataDetails.Clear();
            tester.Pump();
        }
    }

    [Fact(DisplayName = "Drag and drop - maxSimultaneousDrags")]
    public void DragAndDropMaxSimultaneousDrags()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];

        Widget Build(int maxSimultaneousDrags)
        {
            return new TestWidgetsApp(home: new Column(
                children:
                [
                    new Draggable<int>(
                        data: 1,
                        maxSimultaneousDrags: maxSimultaneousDrags,
                        feedback: new Text("Dragging"),
                        child: new Text("Source")),
                    new DragTarget<int>(
                        builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                        onAccept: accepted.Add,
                        onAcceptWithDetails: acceptedDetails.Add),
                ]));
        }

        tester.PumpWidget(Build(0));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        Offset secondLocation = tester.GetCenter(Find.Text("Target"));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        gesture.Up();

        tester.PumpWidget(Build(2));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        TestGesture gesture1 = tester.StartGesture(firstLocation, pointer: 8, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        TestGesture gesture2 = tester.StartGesture(firstLocation, pointer: 9, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.NWidgets(Find.Text("Dragging"), 2);
        Finds.OneWidget(Find.Text("Target"));

        TestGesture gesture3 = tester.StartGesture(firstLocation, pointer: 10, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.NWidgets(Find.Text("Dragging"), 2);
        Finds.OneWidget(Find.Text("Target"));

        gesture1.MoveTo(secondLocation);
        gesture2.MoveTo(secondLocation);
        gesture3.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.NWidgets(Find.Text("Dragging"), 2);
        Finds.OneWidget(Find.Text("Target"));

        gesture1.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        gesture2.Up();
        tester.Pump();

        Assert.Equal((int[])[1, 1], accepted);
        Assert.Equal(2, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[1].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        gesture3.Up();
        tester.Pump();

        Assert.Equal((int[])[1, 1], accepted);
        Assert.Equal(2, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[1].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
    }

    [Fact(DisplayName = "Drag and drop - onAccept is not called if dropped with null data")]
    public void DragAndDropOnAcceptIsNotCalledIfDroppedWithNullData()
    {
        using var tester = new FrameworkDartTester();
        bool onAcceptCalled = false;
        bool onAcceptWithDetailsCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int?>(feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int?>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: data => onAcceptCalled = true,
                    onAcceptWithDetails: details => onAcceptWithDetailsCalled = true),
            ])));

        Assert.False(onAcceptCalled);
        Assert.False(onAcceptWithDetailsCalled);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.False(onAcceptCalled);
        Assert.False(onAcceptWithDetailsCalled);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.False(onAcceptCalled);
        Assert.False(onAcceptWithDetailsCalled);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        gesture.Up();
        tester.Pump();

        Assert.False(onAcceptCalled, "onAccept should not be called when data is null");
        Assert.False(onAcceptWithDetailsCalled, "onAcceptWithDetails should not be called when data is null");
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
    }

    [Fact(DisplayName = "Draggable disposes recognizer")]
    public void DraggableDisposesRecognizer()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        bool didTap = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new GestureDetector(
                        onTap: () => didTap = true,
                        child: new Draggable<object>(
                            feedback: new Container(width: 100.0, height: 100.0, color: new Color(0xFFFF0000)),
                            child: new Container(color: new Color(0xFFFFFF00))))),
                ])));

        TestGesture gesture = tester.StartGesture(new Offset(10.0, 10.0), kind: PointerDeviceKind.Touch);
        Assert.False(didTap);

        // This tears down the draggable without terminating the gesture sequence,
        // which used to trigger asserts in the multi-drag gesture recognizer.
        tester.PumpWidget(new Container(key: new UniqueKey()));
        Assert.False(didTap);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Draggable plays nice with onTap")]
    public void DraggablePlaysNiceWithOnTap()
    {
        using var tester = new FrameworkDartTester();
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new GestureDetector(
                        onTap: () => { },
                        child: new Draggable<object>(
                            feedback: new Container(width: 100.0, height: 100.0, color: new Color(0xFFFF0000)),
                            child: new Container(color: new Color(0xFFFFFF00))))),
                ])));

        TestGesture firstGesture = tester.StartGesture(
            new Offset(10.0, 10.0),
            pointer: 24,
            kind: PointerDeviceKind.Touch);
        TestGesture secondGesture = tester.StartGesture(
            new Offset(10.0, 20.0),
            pointer: 25,
            kind: PointerDeviceKind.Touch);

        firstGesture.MoveBy(new Offset(100.0, 0.0));
        secondGesture.Up();
        firstGesture.Up();
    }

    [Fact(DisplayName = "DragTarget does not set state when remove from the tree")]
    public void DragTargetDoesNotSetStateWhenRemoveFromTheTree()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];
        Offset firstLocation = default;
        Offset secondLocation = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new Text("Target"),
                    onAccept: data => events.Add("drop"),
                    onAcceptWithDetails: _ => events.Add("details")),
            ])));

        Assert.Empty(events);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Target"));

        Assert.Empty(events);
        tester.Tap(Find.Text("Source"));
        Assert.Empty(events);

        firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        tester.Pump(TimeSpan.FromSeconds(20));

        secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children: [new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source"))])));

        Assert.Empty(events);
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Drag and drop - remove draggable")]
    public void DragAndDropRemoveDraggable()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.Nothing(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.Nothing(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(new Offset(358.0, 43.0), acceptedDetails[0].Offset);
        Finds.Nothing(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
    }

    [Fact(DisplayName = "Tap above long-press draggable works")]
    public void TapAboveLongPressDraggableWorks()
    {
        using var tester = new FrameworkDartTester();
        List<string> events = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new GestureDetector(
            onTap: () => events.Add("tap"),
            child: new LongPressDraggable<int>(feedback: new Text("Feedback"), child: new Text("X"))))));

        Assert.Empty(events);
        tester.Tap(Find.Text("X"));
        Assert.Equal((string[])["tap"], events);
    }

    [Fact(DisplayName = "long-press draggable calls onDragEnd called if dropped on accepting target")]
    public void LongPressDraggableCallsOnDragEndCalledIfDroppedOnAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragEndCalled = false;
        DraggableDetails onDragEndDraggableDetails = default;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new LongPressDraggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragEnd: details =>
                    {
                        onDragEndCalled = true;
                        onDragEndDraggableDetails = details;
                    },
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        tester.Pump(GestureConstants.LongPressTimeout);

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragEndCalled);

        gesture.Up();
        tester.Pump();

        Offset droppedLocation = tester.GetTopLeft(Find.Text("Target"));
        var expectedDropOffset = new Offset(droppedLocation.Dx, secondLocation.Dy - firstLocation.Dy);

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(1, acceptedDetails.Count);
        Assert.Equal(expectedDropOffset, acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragEndCalled);
        Assert.NotNull(onDragEndDraggableDetails);
        Assert.True(onDragEndDraggableDetails.WasAccepted);
        Assert.Equal(Velocity.Zero, onDragEndDraggableDetails.Velocity);
        Assert.Equal(expectedDropOffset, onDragEndDraggableDetails.Offset);
    }

    [Fact(DisplayName = "long-press draggable calls onDragCompleted called if dropped on accepting target")]
    public void LongPressDraggableCallsOnDragCompletedCalledIfDroppedOnAcceptingTarget()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        bool onDragCompletedCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new LongPressDraggable<int>(
                    data: 1,
                    feedback: new Text("Dragging"),
                    onDragCompleted: () => onDragCompletedCalled = true,
                    child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onAcceptWithDetails: acceptedDetails.Add),
            ])));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        tester.Pump(GestureConstants.LongPressTimeout);

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.False(onDragCompletedCalled);

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
        Assert.Equal(new Offset(358.0, 57.0), acceptedDetails[0].Offset);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.True(onDragCompletedCalled);
    }

    [Fact(DisplayName = "long-press draggable calls onDragStartedCalled after long press")]
    public void LongPressDraggableCallsOnDragStartedCalledAfterLongPress()
    {
        using var tester = new FrameworkDartTester();
        bool onDragStartedCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new LongPressDraggable<int>(
            data: 1,
            feedback: new Text("Dragging"),
            onDragStarted: () => onDragStartedCalled = true,
            child: new Text("Source"))));

        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);

        tester.Pump(GestureConstants.LongPressTimeout);

        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Assert.True(onDragStartedCalled);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Custom long press delay for LongPressDraggable")]
    public void CustomLongPressDelayForLongPressDraggable()
    {
        using var tester = new FrameworkDartTester();
        bool onDragStartedCalled = false;
        tester.PumpWidget(new TestWidgetsApp(home: new LongPressDraggable<int>(
            data: 1,
            delay: TimeSpan.FromSeconds(2),
            feedback: new Text("Dragging"),
            onDragStarted: () => onDragStartedCalled = true,
            child: new Text("Source"))));
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        // Halfway into the long press duration.
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        // Long press draggable should be showing.
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Assert.True(onDragStartedCalled);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Default long press delay for LongPressDraggable")]
    public void DefaultLongPressDelayForLongPressDraggable()
    {
        using var tester = new FrameworkDartTester();
        bool onDragStartedCalled = false;
        tester.PumpWidget(new TestWidgetsApp(home: new LongPressDraggable<int>(
            data: 1,
            feedback: new Text("Dragging"),
            onDragStarted: () => onDragStartedCalled = true,
            child: new Text("Source"))));
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        // Halfway into the long press duration.
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);
        // Long press draggable should be showing.
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Assert.True(onDragStartedCalled);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "long-press draggable calls Haptic Feedback onStart")]
    public void LongPressDraggableCallsHapticFeedbackOnStart()
    {
        using var tester = new FrameworkDartTester();
        TestLongPressDraggableHapticFeedback(
            tester: tester,
            hapticFeedbackOnStart: true,
            expectedHapticFeedbackCount: 1);
    }

    [Fact(DisplayName = "long-press draggable can disable Haptic Feedback")]
    public void LongPressDraggableCanDisableHapticFeedback()
    {
        using var tester = new FrameworkDartTester();
        TestLongPressDraggableHapticFeedback(
            tester: tester,
            hapticFeedbackOnStart: false,
            expectedHapticFeedbackCount: 0);
    }

    [Fact(DisplayName = "Drag feedback with child anchor positions correctly")]
    public void DragFeedbackWithChildAnchorPositionsCorrectly()
    {
        using var tester = new FrameworkDartTester();
        TestChildAnchorFeedbackPosition(tester: tester);
    }

    [Fact(DisplayName = "Drag feedback with child anchor within a non-global Overlay positions correctly")]
    public void DragFeedbackWithChildAnchorWithinANonGlobalOverlayPositionsCorrectly()
    {
        using var tester = new FrameworkDartTester();
        TestChildAnchorFeedbackPosition(tester: tester, left: 100.0, top: 100.0);
    }

    [Fact(DisplayName = "Drag feedback is put on root overlay with [rootOverlay] flag")]
    public void DragFeedbackIsPutOnRootOverlayWithRootOverlayFlag()
    {
        using var tester = new FrameworkDartTester();
        var rootNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var childNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        // Create a [WidgetsApp], with a nested [Navigator], which has the
        // [Draggable].
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: rootNavigatorKey,
            home: new Column(
                children:
                [
                    new SizedBox(
                        height: 200.0,
                        child: new Navigator(
                            key: childNavigatorKey,
                            onGenerateRoute: settings =>
                            {
                                if (settings.Name == "/")
                                {
                                    return new TestRoute(
                                        settings: settings,
                                        child: new Draggable<int>(
                                            data: 1,
                                            feedback: new Text("Dragging"),
                                            rootOverlay: true,
                                            child: new Text("Source")));
                                }
                                throw new NotSupportedException($"Unsupported route: {settings}");
                            })),
                    new DragTarget<int>(builder: (context, data, rejects) => new SizedBox(
                        height: 300.0,
                        child: new Center(child: new Text("Target 1")))),
                ])));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        // Expect that the feedback widget is a descendant of the root overlay,
        // but not a descendant of the child overlay.
        Finds.OneWidget(Find.Descendant(of: Find.ByType<Overlay>().First, matching: Find.Text("Dragging")));
        Finds.Nothing(Find.Descendant(of: Find.ByType<Overlay>().Last, matching: Find.Text("Dragging")));
    }

    [Fact(DisplayName = "Drag feedback is put on root overlay with [rootOverlay] flag")]
    public void DragFeedbackIsPutOnRootOverlayWithRootOverlayFlag2()
    {
        using var tester = new FrameworkDartTester();
        var rootNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var childNavigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        // Create a [WidgetsApp], with a nested [Navigator], which has the
        // [Draggable].
        tester.PumpWidget(new TestWidgetsApp(
            navigatorKey: rootNavigatorKey,
            home: new Column(
                children:
                [
                    new SizedBox(
                        height: 200.0,
                        child: new Navigator(
                            key: childNavigatorKey,
                            onGenerateRoute: settings =>
                            {
                                if (settings.Name == "/")
                                {
                                    return new TestRoute(
                                        settings: settings,
                                        child: new LongPressDraggable<int>(
                                            data: 1,
                                            feedback: new Text("Dragging"),
                                            rootOverlay: true,
                                            child: new Text("Source")));
                                }
                                throw new NotSupportedException($"Unsupported route: {settings}");
                            })),
                    new DragTarget<int>(builder: (context, data, rejects) => new SizedBox(
                        height: 300.0,
                        child: new Center(child: new Text("Target 1")))),
                ])));

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        Offset secondLocation = tester.GetCenter(Find.Text("Target 1"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        // Expect that the feedback widget is a descendant of the root overlay,
        // but not a descendant of the child overlay.
        Finds.OneWidget(Find.Descendant(of: Find.ByType<Overlay>().First, matching: Find.Text("Dragging")));
        Finds.Nothing(Find.Descendant(of: Find.ByType<Overlay>().Last, matching: Find.Text("Dragging")));
    }

    [Fact(DisplayName = "configurable DragTarget hit test behavior")]
    public void ConfigurableDragTargetHitTestBehavior()
    {
        using var tester = new FrameworkDartTester();
        HitTestBehavior hitTestBehavior = HitTestBehavior.Opaque;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new LongPressDraggable<int>(
                    hitTestBehavior: hitTestBehavior,
                    feedback: new SizedBox(),
                    child: new SizedBox()),
            ])));
        Assert.Equal(
            hitTestBehavior,
            tester.Widget<Listener>(Find.Descendant(of: Find.ByType<Column>(), matching: Find.ByType<Listener>()))
                .Behavior);
    }

    [Fact(DisplayName = "Drag and drop - DragTarget<Object> can accept Draggable<int> data")]
    public void DragAndDropDragTargetObjectCanAcceptDraggableIntData()
    {
        using var tester = new FrameworkDartTester();
        List<object> accepted = [];
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<object>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add),
            ])));

        Assert.Empty(accepted);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        gesture.Up();
        tester.Pump();

        Assert.Equal((object[])[1], accepted);
    }

    [Fact(DisplayName = "Drag and drop - DragTarget<int> can accept Draggable<Object> data when runtime type is int")]
    public void DragAndDropDragTargetIntCanAcceptDraggableObjectDataWhenRuntimeTypeIsInt()
    {
        using var tester = new FrameworkDartTester();
        List<int> accepted = [];
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<object>(data: 1, feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add),
            ])));

        Assert.Empty(accepted);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        gesture.Up();
        tester.Pump();

        Assert.Equal((int[])[1], accepted);
    }

    [Fact(DisplayName =
        "Drag and drop - DragTarget<int> should not accept Draggable<Object> data when runtime type null")]
    public void DragAndDropDragTargetIntShouldNotAcceptDraggableObjectDataWhenRuntimeTypeNull()
    {
        using var tester = new FrameworkDartTester();
        List<int?> accepted = [];
        bool isReceiveNullDataForCheck = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<object>(feedback: new Text("Dragging"), child: new Text("Source")),
                new DragTarget<int?>(
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
                    onAccept: accepted.Add,
                    onWillAccept: data =>
                    {
                        if (data == null)
                        {
                            isReceiveNullDataForCheck = true;
                        }
                        return data != null;
                    }),
            ])));

        Assert.Empty(accepted);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Offset secondLocation = tester.GetCenter(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        gesture.Up();
        tester.Pump();

        Assert.Empty(accepted);
        Assert.True(isReceiveNullDataForCheck);
    }

    [Fact(DisplayName = "Drag and drop can contribute semantics")]
    public void DragAndDropCanContributeSemantics()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new ListView(
            scrollDirection: Axis.Horizontal,
            addSemanticIndexes: false,
            children:
            [
                new DragTarget<int>(builder: (context, data, rejects) => new Text("Target")),
                new SizedBox(width: 680.0),
                new Draggable<int>(
                    data: 1,
                    feedback: new Text("H"),
                    childWhenDragging: new SizedBox(),
                    axis: Axis.Horizontal,
                    ignoringFeedbackSemantics: false,
                    child: new Text("H")),
                new Draggable<int>(
                    data: 2,
                    feedback: new Text("V"),
                    childWhenDragging: new SizedBox(),
                    axis: Axis.Vertical,
                    ignoringFeedbackSemantics: false,
                    child: new Text("V")),
                new Draggable<int>(
                    data: 3,
                    feedback: new Text("N"),
                    childWhenDragging: new SizedBox(),
                    child: new Text("N")),
            ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                children:
                                [
                                    new TestSemantics(
                                        id: 3,
                                        children:
                                        [
                                            new TestSemantics(
                                                id: 8,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        id: 4,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "Target",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 5,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "H",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 6,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "V",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 7,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "N",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true);

        Offset firstLocation = tester.GetTopLeft(Find.Text("N"));
        Offset secondLocation = firstLocation + new Offset(300.0, 300.0);
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(secondLocation);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                children:
                                [
                                    new TestSemantics(
                                        id: 3,
                                        children:
                                        [
                                            new TestSemantics(
                                                id: 8,
                                                actions: SemanticsActions.ScrollToOffset,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        id: 4,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "Target",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 5,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "H",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 6,
                                                        tags: [RenderViewport.UseTwoPaneSemantics],
                                                        label: "V",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Drag and drop - when a dragAnchorStrategy is provided it gets called")]
    public void DragAndDropWhenADragAnchorStrategyIsProvidedItGetsCalled()
    {
        using var tester = new FrameworkDartTester();
        bool dragAnchorStrategyCalled = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    feedback: new Text("Feedback"),
                    dragAnchorStrategy: (widget, context, position) =>
                    {
                        dragAnchorStrategyCalled = true;
                        return Offset.Zero;
                    },
                    child: new Text("Source")),
            ])));

        Offset location = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(location, pointer: 7, kind: PointerDeviceKind.Touch);

        Assert.True(dragAnchorStrategyCalled);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Drag and drop - feedback matches pointer in scaled WidgetsApp")]
    public void DragAndDropFeedbackMatchesPointerInScaledWidgetsApp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Transform.Scale(
            scale: 0.5,
            child: new TestWidgetsApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: new Draggable<int>(data: 42, feedback: new Text("Feedback"), child: new Text("Source"))))));

        Offset location = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(location, kind: PointerDeviceKind.Touch);
        Offset secondLocation = location + new Offset(100.0, 100.0);
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Offset appTopLeft = tester.GetTopLeft(Find.ByType<TestWidgetsApp>());
        Assert.Equal(appTopLeft, tester.GetTopLeft(Find.Text("Source")));
        Assert.Equal(secondLocation, tester.GetTopLeft(Find.Text("Feedback")));

        // Finish gesture to release resources.
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Drag and drop - childDragAnchorStrategy works in scaled WidgetsApp")]
    public void DragAndDropChildDragAnchorStrategyWorksInScaledWidgetsApp()
    {
        using var tester = new FrameworkDartTester();
        Key sourceKey = new UniqueKey();
        Key feedbackKey = new UniqueKey();
        tester.PumpWidget(Transform.Scale(
            scale: 0.5,
            child: new TestWidgetsApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: new Draggable<int>(
                    data: 42,
                    feedback: new Text("Text", key: feedbackKey),
                    child: new Text("Text", key: sourceKey))))));
        Finder source = Find.ByKey(sourceKey);
        Finder feedback = Find.ByKey(feedbackKey);

        TestGesture gesture = tester.StartGesture(tester.GetCenter(source), kind: PointerDeviceKind.Touch);
        tester.Pump();
        Assert.Equal(tester.GetTopLeft(feedback), tester.GetTopLeft(source));

        // Finish gesture to release resources.
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Drag and drop - feedback matches pointer in rotated WidgetsApp")]
    public void DragAndDropFeedbackMatchesPointerInRotatedWidgetsApp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Transform.Rotate(
            angle: 1.0,
            child: new TestWidgetsApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: new Draggable<int>(data: 42, feedback: new Text("Feedback"), child: new Text("Source"))))));

        Offset location = tester.GetTopLeft(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(location, kind: PointerDeviceKind.Touch);
        Offset secondLocation = location + new Offset(100.0, 100.0);
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Offset appTopLeft = tester.GetTopLeft(Find.ByType<TestWidgetsApp>());
        Assert.Equal(appTopLeft, tester.GetTopLeft(Find.Text("Source")));
        Offset feedbackTopLeft = tester.GetTopLeft(Find.Text("Feedback"));

        // Different rotations can incur rounding errors, this makes it more robust
        Assert.Equal(secondLocation.Dx, feedbackTopLeft.Dx, 1e-10);
        Assert.Equal(secondLocation.Dy, feedbackTopLeft.Dy, 1e-10);

        // Finish gesture to release resources.
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Drag and drop - unmounting overlay ends drag gracefully")]
    public void DragAndDropUnmountingOverlayEndsDragGracefully()
    {
        using var tester = new FrameworkDartTester();
        var mountedNotifier = new ValueNotifier<bool>(true);
        tester.AddTearDown(mountedNotifier.Dispose);

        tester.PumpWidget(new ValueListenableBuilder<bool>(
            valueListenable: mountedNotifier,
            builder: (_, value, _) => value
                ? new TestWidgetsApp(home: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Draggable<int>(data: 42, feedback: new Text("Feedback"), child: new Text("Source"))))
                : new Container()));

        Offset location = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(location, kind: PointerDeviceKind.Touch);
        Offset secondLocation = location + new Offset(100.0, 100.0);
        gesture.MoveTo(secondLocation);
        tester.Pump();
        Finds.OneWidget(Find.Text("Feedback"));

        // Unmount overlay
        mountedNotifier.Value = false;
        tester.Pump();

        // This should not throw
        gesture.MoveTo(location);

        Finds.OneWidget(Find.ByType<Container>());
        Finds.Nothing(Find.Text("Feedback"));

        // Finish gesture to release resources.
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "configurable Draggable hit test behavior")]
    public void ConfigurableDraggableHitTestBehavior()
    {
        using var tester = new FrameworkDartTester();
        HitTestBehavior hitTestBehavior = HitTestBehavior.DeferToChild;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    feedback: new SizedBox(height: 50.0, child: new Text("Draggable")),
                    child: new SizedBox(height: 50.0, child: new Text("Target"))),
            ])));

        Assert.Equal(hitTestBehavior, tester.Widget<Listener>(Find.ByType<Listener>().First).Behavior);
    }

    [DebugOnlyFact(DisplayName = "feedback respect the MouseRegion cursor configure")]
    public void FeedbackRespectTheMouseRegionCursorConfigure()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    ignoringFeedbackPointer: false,
                    feedback: new MouseRegion(
                        cursor: SystemMouseCursors.Grabbing,
                        child: new SizedBox(height: 50.0, child: new Text("Draggable"))),
                    child: new SizedBox(height: 50.0, child: new Text("Target"))),
            ])));

        Offset location = tester.GetCenter(Find.Text("Target"));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: location);

        gesture.Down(location);
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Grabbing,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        gesture.Up();
    }

    [Fact(DisplayName = "configurable feedback ignore pointer behavior")]
    public void ConfigurableFeedbackIgnorePointerBehavior()
    {
        using var tester = new FrameworkDartTester();
        bool onTap = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Draggable<int>(
                    ignoringFeedbackPointer: false,
                    feedback: new GestureDetector(
                        onTap: () => onTap = true,
                        child: new SizedBox(height: 50.0, child: new Text("Draggable"))),
                    child: new SizedBox(height: 50.0, child: new Text("Target"))),
            ])));

        Offset location = tester.GetCenter(Find.Text("Target"));
        TestGesture gesture = tester.StartGesture(location, pointer: 7, kind: PointerDeviceKind.Touch);
        Offset secondLocation = location + new Offset(7.0, 7.0);
        gesture.MoveTo(secondLocation);
        tester.Pump();

        tester.Tap(Find.Text("Draggable"));
        Assert.True(onTap);
    }

    [Fact(DisplayName = "configurable feedback ignore pointer behavior - LongPressDraggable")]
    public void ConfigurableFeedbackIgnorePointerBehaviorLongPressDraggable()
    {
        using var tester = new FrameworkDartTester();
        bool onTap = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new LongPressDraggable<int>(
                    ignoringFeedbackPointer: false,
                    feedback: new GestureDetector(
                        onTap: () => onTap = true,
                        child: new SizedBox(height: 50.0, child: new Text("Draggable"))),
                    child: new SizedBox(height: 50.0, child: new Text("Target"))),
            ])));

        Offset location = tester.GetCenter(Find.Text("Target"));
        TestGesture gesture = tester.StartGesture(location, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        Offset secondLocation = location + new Offset(7.0, 7.0);
        gesture.MoveTo(secondLocation);
        tester.Pump();

        tester.Tap(Find.Text("Draggable"));
        Assert.True(onTap);
    }

    [Fact(DisplayName = "configurable DragTarget hit test behavior")]
    public void ConfigurableDragTargetHitTestBehavior2()
    {
        using var tester = new FrameworkDartTester();
        HitTestBehavior hitTestBehavior = HitTestBehavior.DeferToChild;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new DragTarget<int>(
                    hitTestBehavior: hitTestBehavior,
                    builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target"))),
            ])));

        Assert.Equal(hitTestBehavior, tester.Widget<MetaData>(Find.ByType<MetaData>()).Behavior);
    }

    [Fact(DisplayName = "LongPressDraggable.dragAnchorStrategy")]
    public void LongPressDraggableDragAnchorStrategy()
    {
        using var tester = new FrameworkDartTester();
        Widget widget1 = new Placeholder(key: new ValueKey<int>(1));
        Widget widget2 = new Placeholder(key: new ValueKey<int>(2));
        Offset DummyStrategy(Draggable<int> draggable, BuildContext context, Offset position) => Offset.Zero;
        Assert.IsAssignableFrom<Draggable<int>>(new LongPressDraggable<int>(feedback: widget2, child: widget1));
        Assert.Equal(widget1, new LongPressDraggable<int>(feedback: widget2, child: widget1).Child);
        Assert.Equal(widget2, new LongPressDraggable<int>(feedback: widget2, child: widget1).Feedback);
        Assert.Equal(
            (DragAnchorStrategy<int>)DummyStrategy,
            new LongPressDraggable<int>(feedback: widget2, dragAnchorStrategy: DummyStrategy, child: widget1)
                .DragAnchorStrategy);
    }

    [Fact(DisplayName = "Test allowedButtonsFilter")]
    public void TestAllowedButtonsFilter()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(AllowedButtonsFilter? allowedButtonsFilter)
        {
            return new TestWidgetsApp(home: new Draggable<int>(
                key: new UniqueKey(),
                allowedButtonsFilter: allowedButtonsFilter,
                feedback: new Text("Dragging"),
                child: new Text("Source")));
        }

        tester.PumpWidget(Build(null));
        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.OneWidget(Find.Text("Dragging"));
        gesture.Up();

        tester.PumpWidget(Build(buttons => buttons == PointerButtons.Secondary));
        Finds.Nothing(Find.Text("Dragging"));
        TestGesture gesture1 = tester.StartGesture(firstLocation, pointer: 8, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.Nothing(Find.Text("Dragging"));
        gesture1.Up();

        tester.PumpWidget(Build(
            buttons => (buttons & (PointerButtons.Tertiary | PointerButtons.Primary)) != 0));
        Finds.Nothing(Find.Text("Dragging"));
        TestGesture gesture2 = tester.StartGesture(firstLocation, pointer: 8, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.OneWidget(Find.Text("Dragging"));
        gesture2.Up();

        tester.PumpWidget(Build(buttons => false));
        Finds.Nothing(Find.Text("Dragging"));
        TestGesture gesture3 = tester.StartGesture(firstLocation, pointer: 8, kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.Nothing(Find.Text("Dragging"));
        gesture3.Up();
    }

    [DebugOnlyFact(DisplayName = "throws error when both onWillAccept and onWillAcceptWithDetails are provided")]
    public void ThrowsErrorWhenBothOnWillAcceptAndOnWillAcceptWithDetailsAreProvided()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new DragTarget<int>(
            builder: (context, data, rejects) => new SizedBox(height: 100.0, child: new Text("Target")),
            onWillAccept: data => true,
            onWillAcceptWithDetails: details => false));
    }

    private static void TestLongPressDraggableHapticFeedback(
        FrameworkDartTester tester,
        bool hapticFeedbackOnStart,
        int expectedHapticFeedbackCount)
    {
        bool onDragStartedCalled = false;

        int hapticFeedbackCalls = 0;
        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "HapticFeedback.vibrate")
            {
                hapticFeedbackCalls++;
            }
            return Task.FromResult<object?>(null);
        });

        tester.PumpWidget(new TestWidgetsApp(home: new LongPressDraggable<int>(
            data: 1,
            feedback: new Text("Dragging"),
            hapticFeedbackOnStart: hapticFeedbackOnStart,
            onDragStarted: () => onDragStartedCalled = true,
            child: new Text("Source"))));

        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Assert.False(onDragStartedCalled);

        tester.Pump(GestureConstants.LongPressTimeout);

        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Assert.True(onDragStartedCalled);
        Assert.Equal(expectedHapticFeedbackCount, hapticFeedbackCalls);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    private static void TestChildAnchorFeedbackPosition(
        FrameworkDartTester tester,
        double top = 0.0,
        double left = 0.0)
    {
        List<int> accepted = [];
        List<DragTargetDetails<int>> acceptedDetails = [];
        int dragStartedCount = 0;

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(
                    left: left,
                    top: top,
                    right: 0.0,
                    bottom: 0.0,
                    child: new TestWidgetsApp(home: new Column(
                        children:
                        [
                            new Draggable<int>(
                                data: 1,
                                feedback: new Text("Dragging"),
                                onDragStarted: () => ++dragStartedCount,
                                child: new Text("Source")),
                            new DragTarget<int>(
                                builder: (context, data, rejects) => new SizedBox(
                                    height: 100.0,
                                    child: new Text("Target")),
                                onAccept: accepted.Add,
                                onAcceptWithDetails: acceptedDetails.Add),
                        ]))),
            ]));

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.Nothing(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(0, dragStartedCount);

        Offset firstLocation = tester.GetCenter(Find.Text("Source"));
        TestGesture gesture = tester.StartGesture(firstLocation, pointer: 7, kind: PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(1, dragStartedCount);

        Offset secondLocation = tester.GetBottomRight(Find.Text("Target"));
        gesture.MoveTo(secondLocation);
        tester.Pump();

        Assert.Empty(accepted);
        Assert.Empty(acceptedDetails);
        Finds.OneWidget(Find.Text("Source"));
        Finds.OneWidget(Find.Text("Dragging"));
        Finds.OneWidget(Find.Text("Target"));
        Assert.Equal(1, dragStartedCount);

        Offset feedbackTopLeft = tester.GetTopLeft(Find.Text("Dragging"));
        Offset sourceTopLeft = tester.GetTopLeft(Find.Text("Source"));
        Offset dragOffset = secondLocation - firstLocation;
        Assert.Equal(sourceTopLeft + dragOffset, feedbackTopLeft);
    }

    private class DragTargetData
    {
    }

    private sealed class ExtendedDragTargetData : DragTargetData
    {
    }
}
