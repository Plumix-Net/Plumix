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

// Dart parity source: flutter/packages/flutter/test/widgets/fitted_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FittedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can contain child")]
    public void CanContainChild()
    {
        using FrameworkDartTester tester = CreateTester();
        Key outside = new UniqueKey();
        Key inside = new UniqueKey();

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 200.0,
            child: new FittedBox(key: outside, child: new SizedBox(key: inside, width: 100.0, height: 50.0)))));

        RenderBox outsideBox = tester.FirstRenderObject<RenderBox>(Find.ByKey(outside));
        Assert.Equal(200.0, outsideBox.Size.Width);
        Assert.Equal(200.0, outsideBox.Size.Height);

        RenderBox insideBox = tester.FirstRenderObject<RenderBox>(Find.ByKey(inside));
        Assert.Equal(100.0, insideBox.Size.Width);
        Assert.Equal(50.0, insideBox.Size.Height);

        Offset insidePoint = insideBox.LocalToGlobal(new Offset(100.0, 0.0));
        Offset outsidePoint = outsideBox.LocalToGlobal(new Offset(200.0, 50.0));

        Assert.Equal(outsidePoint, insidePoint);
    }

    [Fact(DisplayName = "Switching to and from BoxFit.scaleDown causes relayout")]
    public void SwitchingToAndFromBoxFitScaleDownCausesRelayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key outside = new UniqueKey();

        Widget scaleDownWidget = new Center(child: new SizedBox(
            width: 200.0,
            child: new FittedBox(
                key: outside,
                fit: BoxFit.ScaleDown,
                child: new SizedBox(width: 100.0, height: 50.0))));

        Widget coverWidget = new Center(child: new SizedBox(
            width: 200.0,
            child: new FittedBox(key: outside, child: new SizedBox(width: 100.0, height: 50.0))));

        tester.PumpWidget(scaleDownWidget);

        RenderBox outsideBox = tester.FirstRenderObject<RenderBox>(Find.ByKey(outside));
        Assert.Equal(50.0, outsideBox.Size.Height);

        tester.PumpWidget(coverWidget);

        Assert.Equal(100.0, outsideBox.Size.Height);

        tester.PumpWidget(scaleDownWidget);

        Assert.Equal(50.0, outsideBox.Size.Height);
    }
}
