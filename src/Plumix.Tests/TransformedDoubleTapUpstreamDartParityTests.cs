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

// Dart parity source: flutter/packages/flutter/test/gestures/transformed_double_tap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedDoubleTapUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "kTouchSlop is evaluated in the global coordinate space when scaled up")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        int doubleTapCount = 0;

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 2.0,
            child: new GestureDetector(
                onDoubleTap: () => doubleTapCount++,
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        // Move just below kTouchSlop should recognize tap.
        Offset center = tester.GetCenter(Find.ByKey(redContainer));
        TestGesture gesture = tester.StartGesture(center, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.Pump(GestureConstants.DoubleTapMinTime);
        gesture = tester.StartGesture(
            center + new Offset(GestureConstants.DoubleTapSlop - 1.0, 0.0),
            kind: PointerDeviceKind.Touch);
        gesture.Up();

        Assert.Equal(1, doubleTapCount);

        doubleTapCount = 0;

        gesture = tester.StartGesture(center, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.Pump(GestureConstants.DoubleTapMinTime);
        gesture = tester.StartGesture(
            center + new Offset(GestureConstants.DoubleTapSlop + 1.0, 0.0),
            kind: PointerDeviceKind.Touch);
        gesture.Up();

        Assert.Equal(0, doubleTapCount);
    }

    [Fact(DisplayName = "kTouchSlop is evaluated in the global coordinate space when scaled down")]
    public void KTouchSlopIsEvaluatedInTheGlobalCoordinateSpaceWhenScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        int doubleTapCount = 0;

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 0.5,
            child: new GestureDetector(
                onDoubleTap: () => doubleTapCount++,
                child: new Container(key: redContainer, width: 500.0, height: 500.0, color: _kRed)))));

        // Move just below kTouchSlop should recognize tap.
        Offset center = tester.GetCenter(Find.ByKey(redContainer));
        TestGesture gesture = tester.StartGesture(center, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.Pump(GestureConstants.DoubleTapMinTime);
        gesture = tester.StartGesture(
            center + new Offset(GestureConstants.DoubleTapSlop - 1.0, 0.0),
            kind: PointerDeviceKind.Touch);
        gesture.Up();

        Assert.Equal(1, doubleTapCount);

        doubleTapCount = 0;

        gesture = tester.StartGesture(center, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.Pump(GestureConstants.DoubleTapMinTime);
        gesture = tester.StartGesture(
            center + new Offset(GestureConstants.DoubleTapSlop + 1.0, 0.0),
            kind: PointerDeviceKind.Touch);
        gesture.Up();

        Assert.Equal(0, doubleTapCount);
    }
}
