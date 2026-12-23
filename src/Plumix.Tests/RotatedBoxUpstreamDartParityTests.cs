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

// Dart parity source: flutter/packages/flutter/test/widgets/rotated_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RotatedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Rotated box control test")]
    public void RotatedBoxControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        Key rotatedBoxKey = new UniqueKey();

        tester.PumpWidget(new Center(child: new RotatedBox(
            key: rotatedBoxKey,
            quarterTurns: 1,
            child: new Row(
                textDirection: TextDirection.Ltr,
                mainAxisSize: MainAxisSize.Min,
                children:
                [
                    new GestureDetector(
                        onTap: () => log.Add("left"),
                        child: new Container(width: 100.0, height: 40.0, color: new Color(0xFF0000FF))),
                    new GestureDetector(
                        onTap: () => log.Add("right"),
                        child: new Container(width: 75.0, height: 65.0, color: new Color(0xFF0000FF))),
                ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(rotatedBoxKey));
        Assert.Equal(65.0, box.Size.Width);
        Assert.Equal(175.0, box.Size.Height);

        tester.TapAt(new Offset(420.0, 280.0));
        Assert.Equal((string[])["left"], log);
        log.Clear();

        tester.TapAt(new Offset(380.0, 320.0));
        Assert.Equal((string[])["right"], log);
        log.Clear();
    }

    [Fact(DisplayName = "RotatedBox does not crash at zero area")]
    public void RotatedBoxDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new RotatedBox(quarterTurns: 1))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RotatedBox>()));
    }
}
