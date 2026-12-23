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

// Dart parity source: flutter/packages/flutter/test/gestures/transformed_long_press_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedLongPressUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "gets local coordinates")]
    public void GetsLocalCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        int longPressCount = 0;
        int longPressUpCount = 0;
        List<LongPressEndDetails> endDetails = [];
        List<LongPressMoveUpdateDetails> moveDetails = [];
        List<LongPressStartDetails> startDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: new GestureDetector(
            onLongPress: () => longPressCount++,
            onLongPressEnd: details => endDetails.Add(details),
            onLongPressMoveUpdate: details => moveDetails.Add(details),
            onLongPressStart: details => startDetails.Add(details),
            onLongPressUp: () => longPressUpCount++,
            child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed))));

        tester.LongPressAt(tester.GetCenter(Find.ByKey(redContainer)));
        Assert.Equal(1, longPressCount);
        Assert.Equal(1, longPressUpCount);
        Assert.Empty(moveDetails);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0), endDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), endDetails.Single().GlobalPosition);
    }

    [Fact(DisplayName = "scaled up")]
    public void ScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        int longPressCount = 0;
        int longPressUpCount = 0;
        List<LongPressEndDetails> endDetails = [];
        List<LongPressMoveUpdateDetails> moveDetails = [];
        List<LongPressStartDetails> startDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 2.0,
            child: new GestureDetector(
                onLongPress: () => longPressCount++,
                onLongPressEnd: details => endDetails.Add(details),
                onLongPressMoveUpdate: details => moveDetails.Add(details),
                onLongPressStart: details => startDetails.Add(details),
                onLongPressUp: () => longPressUpCount++,
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.Up();

        Assert.Equal(1, longPressCount);
        Assert.Equal(1, longPressUpCount);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 10.0 / 2.0), endDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 10.0), endDetails.Single().GlobalPosition);
        Assert.Empty(moveDetails);
        // moved before long press was detected.
        startDetails.Clear();
        endDetails.Clear();
        longPressCount = 0;
        longPressUpCount = 0;

        // Move after recognized.
        gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(redContainer)), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.MoveBy(new Offset(0.0, 100.0));
        gesture.Up();

        Assert.Equal(1, longPressCount);
        Assert.Equal(1, longPressUpCount);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 100.0 / 2.0), endDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 100.0), endDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 100.0 / 2.0), moveDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 100.0), moveDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(0.0, 100.0), moveDetails.Single().OffsetFromOrigin);
        Assert.Equal(new Offset(0.0, 100.0 / 2.0), moveDetails.Single().LocalOffsetFromOrigin);
    }

    [Fact(DisplayName = "scaled down")]
    public void ScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        int longPressCount = 0;
        int longPressUpCount = 0;
        List<LongPressEndDetails> endDetails = [];
        List<LongPressMoveUpdateDetails> moveDetails = [];
        List<LongPressStartDetails> startDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: Transform.Scale(
            scale: 0.5,
            child: new GestureDetector(
                onLongPress: () => longPressCount++,
                onLongPressEnd: details => endDetails.Add(details),
                onLongPressMoveUpdate: details => moveDetails.Add(details),
                onLongPressStart: details => startDetails.Add(details),
                onLongPressUp: () => longPressUpCount++,
                child: new Container(key: redContainer, width: 100.0, height: 150.0, color: _kRed)))));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.Up();

        Assert.Equal(1, longPressCount);
        Assert.Equal(1, longPressUpCount);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 10.0 * 2.0), endDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 10.0), endDetails.Single().GlobalPosition);
        Assert.Empty(moveDetails);
        // moved before long press was detected.
        startDetails.Clear();
        endDetails.Clear();
        longPressCount = 0;
        longPressUpCount = 0;

        // Move after recognized.
        gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(redContainer)), kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.MoveBy(new Offset(0.0, 100.0));
        gesture.Up();

        Assert.Equal(1, longPressCount);
        Assert.Equal(1, longPressUpCount);
        Assert.Equal(new Offset(50.0, 75.0), startDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0), startDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 100.0 * 2.0), endDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 100.0), endDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(50.0, 75.0 + 100.0 * 2.0), moveDetails.Single().LocalPosition);
        Assert.Equal(new Offset(400.0, 300.0 + 100.0), moveDetails.Single().GlobalPosition);
        Assert.Equal(new Offset(0.0, 100.0), moveDetails.Single().OffsetFromOrigin);
        Assert.Equal(new Offset(0.0, 100.0 * 2.0), moveDetails.Single().LocalOffsetFromOrigin);
    }
}
