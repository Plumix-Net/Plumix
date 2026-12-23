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

// Dart parity source: flutter/packages/flutter/test/gestures/transformed_monodrag_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedMonodragUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "Horizontal gets local coordinates")]
    public void GetsLocalCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: new GestureDetector(
            onHorizontalDragCancel: () => dragCancelCount++,
            onHorizontalDragDown: details => downDetails.Add(details),
            onHorizontalDragEnd: details => endDetails.Add(details),
            onHorizontalDragStart: details => startDetails.Add(details),
            onHorizontalDragUpdate: details => updateDetails.Add(details),
            child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed))));

        tester.Drag(Find.ByKey(redContainer), new Offset(100.0, 0.0));
        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0 + 100.0, 75.0), updateDetails[^1].LocalPosition);
        Assert.Equal(new Offset(400.0 + 100.0, 300.0), updateDetails[^1].GlobalPosition);
        Assert.Equal(
            new Offset(100.0, 0.0),
            updateDetails.Aggregate(Offset.Zero, (offset, details) => offset + details.Delta));
        Assert.Equal(100.0, updateDetails.Aggregate(0.0, (offset, details) => offset + (details.PrimaryDelta ?? 0.0)));
    }

    [Fact(DisplayName = "Horizontal kTouchSlop is evaluated in the global coordinate space when scaled up")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 2.0,
            child: new GestureDetector(
                onHorizontalDragCancel: () => dragCancelCount++,
                onHorizontalDragDown: details => downDetails.Add(details),
                onHorizontalDragEnd: details => endDetails.Add(details),
                onHorizontalDragStart: details => startDetails.Add(details),
                onHorizontalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just above kTouchSlop should recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(GestureConstants.TouchSlop + 1.0, 0.0));

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + (GestureConstants.TouchSlop + 1.0) / 2.0, 75.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + (GestureConstants.TouchSlop + 1.0), 300.0),
            startDetails.Single().GlobalPosition);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move just below kTouchSlop does not recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(GestureConstants.TouchSlop - 1.0, 0.0));
        Assert.Equal(1, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move in two separate movements
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(GestureConstants.TouchSlop + 1.0, 30.0));
        gesture.MoveBy(new Offset(100.0, 10.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + (GestureConstants.TouchSlop + 1.0) / 2.0, 75.0 + 30.0 / 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + (GestureConstants.TouchSlop + 1.0), 300.0 + 30.0),
            startDetails.Single().GlobalPosition);
        Assert.Equal(
            startDetails.Single().LocalPosition + new Offset(100.0 / 2.0, (double)10 / 2),
            updateDetails.Single().LocalPosition);
        Assert.Equal(
            startDetails.Single().GlobalPosition + new Offset(100.0, 10.0),
            updateDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(100.0 / 2.0, 0.0), updateDetails.Single().Delta);
        Assert.Equal(100.0 / 2.0, updateDetails.Single().PrimaryDelta);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();
    }

    [Fact(DisplayName = "Horizontal kTouchSlop is evaluated in the global coordinate space when scaled down")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 0.5,
            child: new GestureDetector(
                onHorizontalDragCancel: () => dragCancelCount++,
                onHorizontalDragDown: details => downDetails.Add(details),
                onHorizontalDragEnd: details => endDetails.Add(details),
                onHorizontalDragStart: details => startDetails.Add(details),
                onHorizontalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just above kTouchSlop should recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(GestureConstants.TouchSlop + 1.0, 0.0));

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + (GestureConstants.TouchSlop + 1.0) * 2.0, 75.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + (GestureConstants.TouchSlop + 1.0), 300.0),
            startDetails.Single().GlobalPosition);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move just below kTouchSlop does not recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(GestureConstants.TouchSlop - 1.0, 0.0));
        Assert.Equal(1, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move in two separate movements
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(GestureConstants.TouchSlop + 1.0, 30.0));
        gesture.MoveBy(new Offset(100.0, 10.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + (GestureConstants.TouchSlop + 1.0) * 2.0, 75.0 + 30.0 * 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + (GestureConstants.TouchSlop + 1.0), 300.0 + 30.0),
            startDetails.Single().GlobalPosition);
        Assert.Equal(
            startDetails.Single().LocalPosition + new Offset(100.0 * 2.0, 10.0 * 2.0),
            updateDetails.Single().LocalPosition);
        Assert.Equal(
            startDetails.Single().GlobalPosition + new Offset(100.0, 10.0),
            updateDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(100.0 * 2.0, 0.0), updateDetails.Single().Delta);
        Assert.Equal(100.0 * 2.0, updateDetails.Single().PrimaryDelta);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();
    }

    [Fact(DisplayName = "Horizontal kTouchSlop is evaluated in the global coordinate space when rotated 45 degrees")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenRotated45Degrees()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Rotate(
            angle: Math.PI / 4.0,
            child: new GestureDetector(
                onHorizontalDragCancel: () => dragCancelCount++,
                onHorizontalDragDown: details => downDetails.Add(details),
                onHorizontalDragEnd: details => endDetails.Add(details),
                onHorizontalDragStart: details => startDetails.Add(details),
                onHorizontalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just below kTouchSlop should not recognize drag.
        var moveBy1 = new Offset(GestureConstants.TouchSlop / 2.0, GestureConstants.TouchSlop / 2.0);
        Assert.True(moveBy1.Distance < GestureConstants.TouchSlop);
        tester.Drag(Find.ByKey(redContainer), moveBy1);
        Assert.Equal(1, dragCancelCount);
        Near(new Offset(50.0, 75.0), downDetails.Single().LocalPosition, 0.0001);
        Near(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition, 0.0001);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move above kTouchSlop recognizes drag.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(GestureConstants.TouchSlop, GestureConstants.TouchSlop));
        gesture.MoveBy(new Offset(3.0, 4.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Near(new Offset(50.0, 75.0), downDetails.Single().LocalPosition, 0.0001);
        Near(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition, 0.0001);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(1, startDetails.Count);
        Near(
            new Offset(400 + GestureConstants.TouchSlop + 3.0, 300 + GestureConstants.TouchSlop + 4.0),
            updateDetails.Single().GlobalPosition,
            0.0001);
        Near(new Offset(5.0, 0.0), updateDetails.Single().Delta, 0.1);
        // sqrt(3^2 + 4^2)
        Assert.Equal(5.0, updateDetails.Single().PrimaryDelta!.Value, 0.1);
    }

    [Fact(DisplayName = "Vertical gets local coordinates")]
    public void VerticalGetsLocalCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: new GestureDetector(
            onVerticalDragCancel: () => dragCancelCount++,
            onVerticalDragDown: details => downDetails.Add(details),
            onVerticalDragEnd: details => endDetails.Add(details),
            onVerticalDragStart: details => startDetails.Add(details),
            onVerticalDragUpdate: details => updateDetails.Add(details),
            child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed))));

        tester.Drag(Find.ByKey(redContainer), new Offset(0.0, 100.0));
        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 100.0), updateDetails[^1].LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 100.0), updateDetails[^1].GlobalPosition);
        Assert.Equal(
            new Offset(0.0, 100.0),
            updateDetails.Aggregate(Offset.Zero, (offset, details) => offset + details.Delta));
        Assert.Equal(100.0, updateDetails.Aggregate(0.0, (offset, details) => offset + (details.PrimaryDelta ?? 0.0)));
    }

    [Fact(DisplayName = "Vertical kTouchSlop is evaluated in the global coordinate space when scaled up")]
    public void VerticalKTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 2.0,
            child: new GestureDetector(
                onVerticalDragCancel: () => dragCancelCount++,
                onVerticalDragDown: details => downDetails.Add(details),
                onVerticalDragEnd: details => endDetails.Add(details),
                onVerticalDragStart: details => startDetails.Add(details),
                onVerticalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just above kTouchSlop should recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(0.0, GestureConstants.TouchSlop + 1.0));

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0, 75.0 + (GestureConstants.TouchSlop + 1.0) / 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0, 300.0 + (GestureConstants.TouchSlop + 1.0)),
            startDetails.Single().GlobalPosition);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move just below kTouchSlop does not recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(0.0, GestureConstants.TouchSlop - 1.0));
        Assert.Equal(1, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move in two separate movements
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(30.0, GestureConstants.TouchSlop + 1.0));
        gesture.MoveBy(new Offset(10.0, 100.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + 30.0 / 2.0, 75.0 + (GestureConstants.TouchSlop + 1.0) / 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + 30.0, 300.0 + (GestureConstants.TouchSlop + 1.0)),
            startDetails.Single().GlobalPosition);
        Assert.Equal(
            startDetails.Single().LocalPosition + new Offset(10.0 / 2.0, 100.0 / 2.0),
            updateDetails.Single().LocalPosition);
        Assert.Equal(
            startDetails.Single().GlobalPosition + new Offset(10.0, 100.0),
            updateDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(0.0, 100.0 / 2.0), updateDetails.Single().Delta);
        Assert.Equal(100.0 / 2.0, updateDetails.Single().PrimaryDelta);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();
    }

    [Fact(DisplayName = "Vertical kTouchSlop is evaluated in the global coordinate space when scaled down")]
    public void VerticalKTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 0.5,
            child: new GestureDetector(
                onVerticalDragCancel: () => dragCancelCount++,
                onVerticalDragDown: details => downDetails.Add(details),
                onVerticalDragEnd: details => endDetails.Add(details),
                onVerticalDragStart: details => startDetails.Add(details),
                onVerticalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just above kTouchSlop should recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(0.0, GestureConstants.TouchSlop + 1.0));

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0, 75.0 + (GestureConstants.TouchSlop + 1.0) * 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0, 300.0 + (GestureConstants.TouchSlop + 1.0)),
            startDetails.Single().GlobalPosition);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move just below kTouchSlop does not recognize drag.
        tester.Drag(Find.ByKey(redContainer), new Offset(0.0, GestureConstants.TouchSlop - 1.0));
        Assert.Equal(1, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move in two separate movements
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(30.0, GestureConstants.TouchSlop + 1.0));
        gesture.MoveBy(new Offset(10.0, 100.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(
            new Offset(50.0 + 30.0 * 2.0, 75.0 + (GestureConstants.TouchSlop + 1.0) * 2.0),
            startDetails.Single().LocalPosition);
        Assert.Equal(
            new Offset(400.0 + 30.0, 300.0 + (GestureConstants.TouchSlop + 1.0)),
            startDetails.Single().GlobalPosition);
        Assert.Equal(
            startDetails.Single().LocalPosition + new Offset(10.0 * 2.0, 100.0 * 2.0),
            updateDetails.Single().LocalPosition);
        Assert.Equal(
            startDetails.Single().GlobalPosition + new Offset(10.0, 100.0),
            updateDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(0.0, 100.0 * 2.0), updateDetails.Single().Delta);
        Assert.Equal(100.0 * 2.0, updateDetails.Single().PrimaryDelta);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();
    }

    [Fact(DisplayName = "Vertical kTouchSlop is evaluated in the global coordinate space when rotated 45 degrees")]
    public void VerticalKTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenRotated45Degrees()
    {
        using FrameworkDartTester tester = CreateTester();
        int dragCancelCount = 0;
        List<DragDownDetails> downDetails = [];
        List<DragEndDetails> endDetails = [];
        List<DragStartDetails> startDetails = [];
        List<DragUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Rotate(
            angle: Math.PI / 4.0,
            child: new GestureDetector(
                onVerticalDragCancel: () => dragCancelCount++,
                onVerticalDragDown: details => downDetails.Add(details),
                onVerticalDragEnd: details => endDetails.Add(details),
                onVerticalDragStart: details => startDetails.Add(details),
                onVerticalDragUpdate: details => updateDetails.Add(details),
                onTap: () => { },
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just below kTouchSlop should not recognize drag.
        var moveBy1 = new Offset(GestureConstants.TouchSlop / 2.0, GestureConstants.TouchSlop / 2.0);
        Assert.True(moveBy1.Distance < GestureConstants.TouchSlop);
        tester.Drag(Find.ByKey(redContainer), moveBy1);
        Assert.Equal(1, dragCancelCount);
        Near(new Offset(50.0, 75.0), downDetails.Single().LocalPosition, 0.0001);
        Near(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition, 0.0001);
        Assert.Empty(endDetails);
        Assert.Empty(startDetails);
        Assert.Empty(updateDetails);

        dragCancelCount = 0;
        downDetails.Clear();
        endDetails.Clear();
        startDetails.Clear();
        updateDetails.Clear();

        // Move above kTouchSlop recognizes drag.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(GestureConstants.TouchSlop, GestureConstants.TouchSlop));
        gesture.MoveBy(new Offset(-4.0, 3.0));
        gesture.Up();

        Assert.Equal(0, dragCancelCount);
        Near(new Offset(50.0, 75.0), downDetails.Single().LocalPosition, 0.0001);
        Near(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition, 0.0001);
        Assert.Equal(1, endDetails.Count);
        Assert.Equal(1, startDetails.Count);
        Near(
            new Offset(400.0 + GestureConstants.TouchSlop - 4.0, 300 + GestureConstants.TouchSlop + 3.0),
            updateDetails.Single().GlobalPosition,
            0.0001);
        Near(new Offset(0.0, 5.0), updateDetails.Single().Delta, 0.1);
        // sqrt(3^2 + 4^2)
        Assert.Equal(5.0, updateDetails.Single().PrimaryDelta!.Value, 0.1);
    }
}
