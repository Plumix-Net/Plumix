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

// Dart parity source: flutter/packages/flutter/test/gestures/transformed_tap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedTapUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "gets local coordinates")]
    public void GetsLocalCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        int tapCancelCount = 0;
        List<TapDownDetails> downDetails = [];
        List<TapUpDetails> upDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: new GestureDetector(
            onTap: () => tapCount++,
            onTapCancel: () => tapCancelCount++,
            onTapDown: details => downDetails.Add(details),
            onTapUp: details => upDetails.Add(details),
            child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed))));

        tester.TapAt(tester.GetCenter(Find.ByKey(redContainer)));
        Assert.Equal(1, tapCount);
        Assert.Equal(0, tapCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0), upDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), upDetails.Single().GlobalPosition);
    }

    [Fact(DisplayName = "kTouchSlop is evaluated in the global coordinate space when scaled up")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        int tapCancelCount = 0;
        List<TapDownDetails> downDetails = [];
        List<TapUpDetails> upDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 2.0,
            child: new GestureDetector(
                onTap: () => tapCount++,
                onTapCancel: () => tapCancelCount++,
                onTapDown: details => downDetails.Add(details),
                onTapUp: details => upDetails.Add(details),
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just below kTouchSlop should recognize tap.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, GestureConstants.TouchSlop - 1.0));
        gesture.Up();

        Assert.Equal(1, tapCount);
        Assert.Equal(0, tapCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(
            new Offset(50.0, 75.0 + (GestureConstants.TouchSlop - 1.0) / 2.0),
            upDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + (GestureConstants.TouchSlop - 1.0)), upDetails.Single().GlobalPosition);

        downDetails.Clear();
        upDetails.Clear();
        tapCount = 0;
        tapCancelCount = 0;

        // Move more then kTouchSlop should cancel.
        gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(redContainer)), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, GestureConstants.TouchSlop + 1.0));
        gesture.Up();
        Assert.Equal(0, tapCount);
        Assert.Equal(1, tapCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(upDetails);
    }

    [Fact(DisplayName = "kTouchSlop is evaluated in the global coordinate space when scaled down")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        int tapCancelCount = 0;
        List<TapDownDetails> downDetails = [];
        List<TapUpDetails> upDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 0.5,
            child: new GestureDetector(
                onTap: () => tapCount++,
                onTapCancel: () => tapCancelCount++,
                onTapDown: details => downDetails.Add(details),
                onTapUp: details => upDetails.Add(details),
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just below kTouchSlop should recognize tap.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, GestureConstants.TouchSlop - 1.0));
        gesture.Up();

        Assert.Equal(1, tapCount);
        Assert.Equal(0, tapCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Equal(
            new Offset(50.0, 75.0 + (GestureConstants.TouchSlop - 1.0) * 2.0),
            upDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + (GestureConstants.TouchSlop - 1.0)), upDetails.Single().GlobalPosition);

        downDetails.Clear();
        upDetails.Clear();
        tapCount = 0;
        tapCancelCount = 0;

        // Move more then kTouchSlop should cancel.
        gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(redContainer)), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, GestureConstants.TouchSlop + 1.0));
        gesture.Up();
        Assert.Equal(0, tapCount);
        Assert.Equal(1, tapCancelCount);
        Assert.Equal(new Offset(50.0, 75.0), downDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), downDetails.Single().GlobalPosition);
        Assert.Empty(upDetails);
    }
}
