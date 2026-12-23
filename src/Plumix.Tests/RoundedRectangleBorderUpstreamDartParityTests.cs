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

// Dart parity source: flutter/packages/flutter/test/painting/rounded_rectangle_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RoundedRectangleBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RoundedRectangleBorder defaults")]
    public void RoundedRectangleBorderDefaults()
    {
        var border = new RoundedRectangleBorder();
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(BorderRadius.Zero, border.BorderRadius);
    }

    [Fact(DisplayName = "RoundedRectangleBorder copyWith, ==, hashCode")]
    public void RoundedRectangleBorderCopyWithHashCode()
    {
        Assert.Equal(new RoundedRectangleBorder().CopyWith(), new RoundedRectangleBorder());
        Assert.Equal(
            new RoundedRectangleBorder().CopyWith().GetHashCode(),
            new RoundedRectangleBorder().GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        var radius = BorderRadius.All(Radius.Circular(16.0));
        var directionalRadius = BorderRadiusDirectional.All(Radius.Circular(16.0));

        Assert.Equal(
            new RoundedRectangleBorder(side: side, borderRadius: radius),
            new RoundedRectangleBorder().CopyWith(side: side, borderRadius: radius));

        Assert.Equal(
            new RoundedRectangleBorder(side: side, borderRadius: directionalRadius),
            new RoundedRectangleBorder().CopyWith(side: side, borderRadius: directionalRadius));
    }

    [Fact(DisplayName = "RoundedRectangleBorder")]
    public void RoundedRectangleBorderTest()
    {
        var c10 = new RoundedRectangleBorder(
            side: new BorderSide(width: 10.0),
            borderRadius: BorderRadius.All(Radius.Circular(100.0)));
        var c15 = new RoundedRectangleBorder(
            side: new BorderSide(width: 15.0),
            borderRadius: BorderRadius.All(Radius.Circular(150.0)));
        var c20 = new RoundedRectangleBorder(
            side: new BorderSide(width: 20.0),
            borderRadius: BorderRadius.All(Radius.Circular(200.0)));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));

        var c1 = new RoundedRectangleBorder(
            side: new BorderSide(),
            borderRadius: BorderRadius.All(Radius.Circular(1.0)));
        var c2 = new RoundedRectangleBorder(
            side: new BorderSide(),
            borderRadius: BorderRadius.All(Radius.Circular(2.0)));
        PaintAssert.PathThat(
            c2.GetInnerPath(Rect.FromCircle(center: Offset.Zero, radius: 2.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        PaintAssert.PathThat(
            c1.GetOuterPath(Rect.FromCircle(center: Offset.Zero, radius: 1.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        var rect = Rect.FromLTRB(10.0, 20.0, 80.0, 190.0);
        PaintAssert.Paints(
            (Canvas canvas) => c10.Paint(canvas, rect),
            PaintPattern.Paints
                .DRRect(
                    outer: RRect.FromRectAndRadius(rect, Radius.Circular(100.0)),
                    inner: RRect.FromRectAndRadius(rect.Deflate(10.0), Radius.Circular(90.0)),
                    strokeWidth: 0.0));

        var directional =
            new RoundedRectangleBorder(borderRadius: BorderRadiusDirectional.Only(topStart: Radius.Circular(
            20.0)));
        Assert.Equal(ShapeBorder.Lerp(c10, directional, 0.0), ShapeBorder.Lerp(directional, c10, 1.0));
    }

    [DebugOnlyFact(DisplayName = "RoundedRectangleBorder and CircleBorder")]
    public void RoundedRectangleBorderAndCircleBorder()
    {
        var r = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0)));
        var c = new CircleBorder();
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 20.0);
        PaintAssert.PathThat(
            r.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            c.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(r, c, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(r, c, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), r, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), r, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), c, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), c, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(r, ShapeBorder.Lerp(r, c, 0.9), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(r, ShapeBorder.Lerp(r, c, 0.9), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(c, ShapeBorder.Lerp(r, c, 0.1), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(c, ShapeBorder.Lerp(r, c, 0.1), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);

        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 10.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(r, c, 0.1)!.ToString());
        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 20.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(r, c, 0.2)!.ToString());
        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 82.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.9)!.ToString());

        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 10.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(c, r, 0.9)!.ToString());
        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 20.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(c, r, 0.8)!.ToString());
        Assert.Equal(
            "RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 82.0% of the "
                + "way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), ShapeBorder.Lerp(r, c, 0.1), 0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.1));
        Assert.Equal(ShapeBorder.Lerp(r, c, 0.1)!.GetHashCode(), ShapeBorder.Lerp(r, c, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(r, c, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(ShapeBorder.Lerp(c, r, 0.1), ShapeBorder.Lerp(c, r, 0.9), 0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }

    [Fact(DisplayName = "RoundedRectangleBorder.dimensions and CircleBorder.dimensions")]
    public void RoundedRectangleBorderDimensionsAndCircleBorderDimensions()
    {
        var insideRoundedRectangleBorder = new RoundedRectangleBorder(side: new BorderSide(width: 10.0));
        Assert.Equal(EdgeInsets.All(10.0), insideRoundedRectangleBorder.Dimensions);

        var centerRoundedRectangleBorder = new RoundedRectangleBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignCenter));
        Assert.Equal(EdgeInsets.All(5.0), centerRoundedRectangleBorder.Dimensions);

        var outsideRoundedRectangleBorder = new RoundedRectangleBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignOutside));
        Assert.Equal(EdgeInsets.Zero, outsideRoundedRectangleBorder.Dimensions);

        var insideCircleBorder = new CircleBorder(side: new BorderSide(width: 10.0));
        Assert.Equal(EdgeInsets.All(10.0), insideCircleBorder.Dimensions);

        var centerCircleBorder = new CircleBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignCenter));
        Assert.Equal(EdgeInsets.All(5.0), centerCircleBorder.Dimensions);

        var outsideCircleBorder = new CircleBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignOutside));
        Assert.Equal(EdgeInsets.Zero, outsideCircleBorder.Dimensions);
    }

    [Fact(DisplayName = "RoundedRectangleBorder.lerp with different StrokeAlign")]
    public void RoundedRectangleBorderLerpWithDifferentStrokeAlign()
    {
        var rInside = new RoundedRectangleBorder(side: new BorderSide(width: 10.0));
        var rOutside = new RoundedRectangleBorder(side: new BorderSide(
            width: 20.0,
            strokeAlign: BorderSide.StrokeAlignOutside));
        var rCenter = new RoundedRectangleBorder(side: new BorderSide(
            width: 15.0,
            strokeAlign: BorderSide.StrokeAlignCenter));
        Assert.Equal(rCenter, ShapeBorder.Lerp(rInside, rOutside, 0.5));
    }
}
