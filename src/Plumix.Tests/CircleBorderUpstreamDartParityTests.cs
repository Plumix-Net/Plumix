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

// Dart parity source: flutter/packages/flutter/test/painting/circle_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CircleBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CircleBorder defaults")]
    public void CircleBorderDefaults()
    {
        var border = new CircleBorder();
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(0.0, border.Eccentricity);
    }

    [Fact(DisplayName = "CircleBorder getInnerPath and getOuterPath")]
    public void CircleBorderGetInnerPathAndGetOuterPath()
    {
        var circleRect = Rect.FromLTWH(50.0, 0.0, 100.0, 100.0);
        var rect = Rect.FromLTWH(0.0, 0.0, 200.0, 100.0);

        Assert.Equal(circleRect, new CircleBorder().GetInnerPath(rect).GetBounds());
        Assert.Equal(circleRect, new CircleBorder().GetOuterPath(rect).GetBounds());

        var oval = new CircleBorder(eccentricity: 1.0);
        Assert.Equal(rect, oval.GetOuterPath(rect).GetBounds());
        Assert.Equal(rect, oval.GetInnerPath(rect).GetBounds());

        var o10 = new CircleBorder(side: new BorderSide(width: 10.0), eccentricity: 1.0);
        Assert.Equal(Offset.Zero & new Size(200.0, 100.0), o10.GetOuterPath(rect).GetBounds());
        Assert.Equal(new Offset(10.0, 10.0) & new Size(180.0, 80.0), o10.GetInnerPath(rect).GetBounds());
    }

    [Fact(DisplayName = "CircleBorder copyWith, ==, hashCode")]
    public void CircleBorderCopyWithHashCode()
    {
        Assert.Equal(new CircleBorder().CopyWith(), new CircleBorder());
        Assert.Equal(new CircleBorder().CopyWith().GetHashCode(), new CircleBorder().GetHashCode());
        Assert.Equal(
            new CircleBorder().CopyWith(side: null, eccentricity: 0.5).GetHashCode(),
            new CircleBorder(eccentricity: 0.5).GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        Assert.Equal(new CircleBorder(side: side), new CircleBorder().CopyWith(side: side));
    }

    [Fact(DisplayName = "CircleBorder")]
    public void CircleBorderTest()
    {
        var c10 = new CircleBorder(side: new BorderSide(width: 10.0));
        var c15 = new CircleBorder(side: new BorderSide(width: 15.0));
        var c20 = new CircleBorder(side: new BorderSide(width: 20.0));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));
        PaintAssert.PathThat(
            c10.GetInnerPath(Rect.FromCircle(center: Offset.Zero, radius: 1.0).Inflate(10.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        PaintAssert.PathThat(
            c10.GetOuterPath(Rect.FromCircle(center: Offset.Zero, radius: 1.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        PaintAssert.Paints(
            (Canvas canvas) => c10.Paint(canvas, Rect.FromLTWH(10.0, 20.0, 30.0, 40.0)),
            PaintPattern.Paints.Circle(x: 25.0, y: 40.0, radius: 10.0, strokeWidth: 10.0));
    }
}
