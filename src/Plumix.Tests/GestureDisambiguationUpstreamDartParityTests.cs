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

// Dart parity source: flutter/packages/flutter/test/widgets/gesture_disambiguation_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GestureDisambiguationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "onTap detection with canceled pointer and a drag listener")]
    public void OnTapDetectionWithCanceledPointerAndADragListener()
    {
        using FrameworkDartTester tester = CreateTester();
        int detector1TapCount = 0;
        int detector2TapCount = 0;

        Widget widget = new GestureDetector(child: new Column(
            children:
            [
                new GestureDetector(
                    onTap: () => detector1TapCount += 1,
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(width: 200.0, height: 200.0)),
                new GestureDetector(
                    onTap: () => detector2TapCount += 1,
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(width: 200.0, height: 200.0)),
            ]));

        tester.PumpWidget(widget);

        // The following pointer event sequence was causing the issue described
        // in https://github.com/flutter/flutter/issues/12470 by triggering 2 tap
        // events on the second detector.
        TestGesture gesture1 = tester.StartGesture(new Offset(400.0, 10.0), kind: PointerDeviceKind.Touch);
        TestGesture gesture2 = tester.StartGesture(new Offset(400.0, 210.0), kind: PointerDeviceKind.Touch);
        gesture1.Up();
        gesture2.Cancel();
        TestGesture gesture3 = tester.StartGesture(new Offset(400.0, 250.0), kind: PointerDeviceKind.Touch);
        gesture3.Up();

        Assert.Equal(1, detector1TapCount);
        Assert.Equal(1, detector2TapCount);
    }
}
