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

// Dart parity source: flutter/packages/flutter/test/painting/beveled_rectangle_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BeveledRectangleBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BeveledRectangleBorder defaults")]
    public void BeveledRectangleBorderDefaults()
    {
        var border = new BeveledRectangleBorder();
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(BorderRadius.Zero, border.BorderRadius);
    }

    [Fact(DisplayName = "BeveledRectangleBorder copyWith, ==, hashCode")]
    public void BeveledRectangleBorderCopyWithHashCode()
    {
        Assert.Equal(new BeveledRectangleBorder().CopyWith(), new BeveledRectangleBorder());
        Assert.Equal(
            new BeveledRectangleBorder().CopyWith().GetHashCode(),
            new BeveledRectangleBorder().GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        var radius = BorderRadius.All(Radius.Circular(16.0));
        var directionalRadius = BorderRadiusDirectional.All(Radius.Circular(16.0));
        Assert.Equal(
            new BeveledRectangleBorder(side: side, borderRadius: radius),
            new BeveledRectangleBorder().CopyWith(side: side, borderRadius: radius));

        Assert.Equal(
            new BeveledRectangleBorder(side: side, borderRadius: directionalRadius),
            new BeveledRectangleBorder().CopyWith(side: side, borderRadius: directionalRadius));
    }

    [Fact(DisplayName = "BeveledRectangleBorder scale and lerp")]
    public void BeveledRectangleBorderScaleAndLerp()
    {
        var c10 = new BeveledRectangleBorder(
            side: new BorderSide(width: 10.0),
            borderRadius: BorderRadius.All(Radius.Circular(100.0)));
        var c15 = new BeveledRectangleBorder(
            side: new BorderSide(width: 15.0),
            borderRadius: BorderRadius.All(Radius.Circular(150.0)));
        var c20 = new BeveledRectangleBorder(
            side: new BorderSide(width: 20.0),
            borderRadius: BorderRadius.All(Radius.Circular(200.0)));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));
    }

    [Fact(DisplayName = "BeveledRectangleBorder BorderRadius.zero")]
    public void BeveledRectangleBorderBorderRadiusZero()
    {
        var rect1 = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);

        // Default border radius and border side are zero, i.e. just a rectangle.
        PaintAssert.PathThat(
            new BeveledRectangleBorder().GetOuterPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);
        PaintAssert.PathThat(
            new BeveledRectangleBorder().GetInnerPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);

        var side = new BorderSide(width: 4.0);
        PaintAssert.PathThat(
            new BeveledRectangleBorder(side: side).GetOuterPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);
        PaintAssert.PathThat(
            new BeveledRectangleBorder(side: side).GetInnerPath(rect1),
            includes: (Offset[])[new Offset(14.0, 24.0), new Offset(16.0, 26.0)],
            excludes: (Offset[])[new Offset(9.0, 23.0), new Offset(27.0, 37.0)]);
    }

    [Fact(DisplayName = "BeveledRectangleBorder non-zero BorderRadius")]
    public void BeveledRectangleBorderNonZeroBorderRadius()
    {
        var rect = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        var border = new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5.0)));
        PaintAssert.PathThat(
            border.GetOuterPath(rect),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(30.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(30.0, 40.0)]);
    }

    [Fact(DisplayName = "BeveledRectangleBorder non-zero BorderRadiusDirectional")]
    public void BeveledRectangleBorderNonZeroBorderRadiusDirectional()
    {
        var rect = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        var border = new BeveledRectangleBorder(borderRadius: BorderRadiusDirectional.Only(
            topStart: Radius.Circular(5.0),
            bottomStart: Radius.Circular(5.0)));

        // Test ltr situation
        PaintAssert.PathThat(
            border.GetOuterPath(rect, textDirection: TextDirection.Ltr),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(10.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect, textDirection: TextDirection.Ltr),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(10.0, 40.0)]);

        // Test Rtl situation
        PaintAssert.PathThat(
            border.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 35.0), new Offset(25.0, 25.0)],
            excludes: (Offset[])[new Offset(30.0, 20.0), new Offset(30.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 35.0), new Offset(25.0, 25.0)],
            excludes: (Offset[])[new Offset(30.0, 20.0), new Offset(30.0, 40.0)]);
    }

    [Fact(DisplayName = "BeveledRectangleBorder with StrokeAlign")]
    public void BeveledRectangleBorderWithStrokeAlign()
    {
        var borderRadius = BorderRadius.All(Radius.Circular(10.0));
        var inside = new BeveledRectangleBorder(side: new BorderSide(width: 10.0), borderRadius: borderRadius);
        var center = new BeveledRectangleBorder(
            side: new BorderSide(width: 10.0, strokeAlign: BorderSide.StrokeAlignCenter),
            borderRadius: borderRadius);
        var outside = new BeveledRectangleBorder(
            side: new BorderSide(width: 10.0, strokeAlign: BorderSide.StrokeAlignOutside),
            borderRadius: borderRadius);
        Assert.Equal(EdgeInsets.All(10.0), inside.Dimensions);
        Assert.Equal(EdgeInsets.All(5.0), center.Dimensions);
        Assert.Equal(EdgeInsets.Zero, outside.Dimensions);

        var rect = Rect.FromLTWH(0.0, 0.0, 120.0, 40.0);

        PaintAssert.PathThat(
            inside.GetInnerPath(rect),
            includes: (Offset[])
            [
                new Offset(10.0, 20.0),
                new Offset(100.0, 10.0),
                new Offset(50.0, 30.0),
                new Offset(50.0, 20.0),
            ],
            excludes: (Offset[])
            [
                new Offset(9.0, 9.0),
                new Offset(100.0, 0.0),
                new Offset(110.0, 31.0),
                new Offset(9.0, 31.0),
            ]);
        PaintAssert.PathThat(
            center.GetInnerPath(rect),
            includes: (Offset[])
            [
                new Offset(9.0, 9.0),
                new Offset(100.0, 10.0),
                new Offset(110.0, 31.0),
                new Offset(9.0, 31.0),
            ],
            excludes: (Offset[])
            [
                new Offset(4.0, 4.0),
                new Offset(100.0, 0.0),
                new Offset(116.0, 31.0),
                new Offset(4.0, 31.0),
            ]);
        PaintAssert.PathThat(
            outside.GetInnerPath(rect),
            includes: (Offset[])
            [
                new Offset(5.0, 5.0),
                new Offset(110.0, 0.0),
                new Offset(116.0, 31.0),
                new Offset(4.0, 31.0),
            ],
            excludes: (Offset[])[Offset.Zero, new Offset(120.0, 0.0), new Offset(120.0, 31.0), new Offset(0.0, 31.0)]);
    }
}
