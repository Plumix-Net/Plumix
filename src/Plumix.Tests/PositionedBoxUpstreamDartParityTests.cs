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

// Dart parity source: flutter/packages/flutter/test/rendering/positioned_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PositionedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderPositionedBox expands")]
    public void RenderPositionedBoxExpands()
    {
        var sizer = new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.Tight(new Size(100.0, 100.0)),
            child: new RenderDecoratedBox(decoration: new BoxDecoration()));
        var positioner = new RenderPositionedBox(child: sizer);
        Layout(positioner, constraints: BoxConstraints.Loose(new Size(200.0, 200.0)));

        Assert.Equal(200.0, positioner.Size.Width);
        Assert.Equal(200.0, positioner.Size.Height);
    }

    [Fact(DisplayName = "RenderPositionedBox shrink wraps")]
    public void RenderPositionedBoxShrinkWraps()
    {
        var sizer = new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.Tight(new Size(100.0, 100.0)),
            child: new RenderDecoratedBox(decoration: new BoxDecoration()));
        var positioner = new RenderPositionedBox(child: sizer, widthFactor: 1.0);
        Layout(positioner, constraints: BoxConstraints.Loose(new Size(200.0, 200.0)));

        Assert.Equal(100.0, positioner.Size.Width);
        Assert.Equal(200.0, positioner.Size.Height);

        positioner.WidthFactor = null;
        positioner.HeightFactor = 1.0;
        PumpFrame();

        Assert.Equal(200.0, positioner.Size.Width);
        Assert.Equal(100.0, positioner.Size.Height);

        positioner.WidthFactor = 1.0;
        PumpFrame();

        Assert.Equal(100.0, positioner.Size.Width);
        Assert.Equal(100.0, positioner.Size.Height);
    }

    [Fact(DisplayName = "RenderPositionedBox width and height factors")]
    public void RenderPositionedBoxWidthAndHeightFactors()
    {
        var sizer = new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.Tight(new Size(100.0, 100.0)),
            child: new RenderDecoratedBox(decoration: new BoxDecoration()));
        var positioner = new RenderPositionedBox(child: sizer, widthFactor: 1.0, heightFactor: 0.0);
        Layout(positioner, constraints: BoxConstraints.Loose(new Size(200.0, 200.0)));

        Assert.Equal(100.0, positioner.GetMinIntrinsicWidth(200.0));
        Assert.Equal(100.0, positioner.GetMaxIntrinsicWidth(200.0));
        Assert.Equal(0.0, positioner.GetMinIntrinsicHeight(200.0));
        Assert.Equal(0.0, positioner.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(100.0, positioner.Size.Width);
        Assert.Equal(0.0, positioner.Size.Height);

        positioner.WidthFactor = 0.5;
        positioner.HeightFactor = 0.5;
        PumpFrame();

        Assert.Equal(50.0, positioner.GetMinIntrinsicWidth(200.0));
        Assert.Equal(50.0, positioner.GetMaxIntrinsicWidth(200.0));
        Assert.Equal(50.0, positioner.GetMinIntrinsicHeight(200.0));
        Assert.Equal(50.0, positioner.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(50.0, positioner.Size.Width);
        Assert.Equal(50.0, positioner.Size.Height);

        positioner.WidthFactor = null;
        positioner.HeightFactor = null;
        PumpFrame();

        Assert.Equal(100.0, positioner.GetMinIntrinsicWidth(200.0));
        Assert.Equal(100.0, positioner.GetMaxIntrinsicWidth(200.0));
        Assert.Equal(100.0, positioner.GetMinIntrinsicHeight(200.0));
        Assert.Equal(100.0, positioner.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(200.0, positioner.Size.Width);
        Assert.Equal(200.0, positioner.Size.Height);
    }
}
