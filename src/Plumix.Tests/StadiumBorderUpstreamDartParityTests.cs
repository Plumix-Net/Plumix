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

// Dart parity source: flutter/packages/flutter/test/painting/stadium_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StadiumBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "StadiumBorder defaults")]
    public void StadiumBorderDefaults()
    {
        var border = new StadiumBorder();
        Assert.Equal(BorderSide.None, border.Side);
    }

    [Fact(DisplayName = "StadiumBorder copyWith, ==, hashCode")]
    public void StadiumBorderCopyWithHashCode()
    {
        Assert.Equal(new StadiumBorder().CopyWith(), new StadiumBorder());
        Assert.Equal(new StadiumBorder().CopyWith().GetHashCode(), new StadiumBorder().GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        Assert.Equal(new StadiumBorder(side: side), new StadiumBorder().CopyWith(side: side));
    }

    [Fact(DisplayName = "StadiumBorder")]
    public void StadiumBorderTest()
    {
        var c10 = new StadiumBorder(side: new BorderSide(width: 10.0));
        var c15 = new StadiumBorder(side: new BorderSide(width: 15.0));
        var c20 = new StadiumBorder(side: new BorderSide(width: 20.0));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));

        var c1 = new StadiumBorder(side: new BorderSide());
        PaintAssert.PathThat(
            c1.GetOuterPath(Rect.FromCircle(center: Offset.Zero, radius: 1.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        var c2 = new StadiumBorder(side: new BorderSide());
        PaintAssert.PathThat(
            c2.GetInnerPath(Rect.FromCircle(center: Offset.Zero, radius: 2.0)),
            includes: UnitCircleIncludes,
            excludes: UnitCircleExcludes);
        var rect = Rect.FromLTRB(10.0, 20.0, 100.0, 200.0);
        PaintAssert.Paints(
            (Canvas canvas) => c10.Paint(canvas, rect),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(rect.Deflate(5.0), Radius.Circular(rect.ShortestSide / 2.0 - 5.0)),
                    strokeWidth: 10.0));
    }

    [Fact(DisplayName = "StadiumBorder with StrokeAlign")]
    public void StadiumBorderWithStrokeAlign()
    {
        var center = new StadiumBorder(side: new BorderSide(width: 10.0, strokeAlign: BorderSide.StrokeAlignCenter));
        var outside = new StadiumBorder(side: new BorderSide(width: 10.0, strokeAlign: BorderSide.StrokeAlignOutside));
        Assert.Equal(EdgeInsets.All(5.0), center.Dimensions);
        Assert.Equal(EdgeInsets.Zero, outside.Dimensions);

        var rect = Rect.FromLTRB(10.0, 20.0, 100.0, 200.0);

        PaintAssert.Paints(
            (Canvas canvas) => center.Paint(canvas, rect),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(rect, Radius.Circular(rect.ShortestSide / 2.0)),
                    strokeWidth: 10.0));

        PaintAssert.Paints(
            (Canvas canvas) => outside.Paint(canvas, rect),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(rect, Radius.Circular(rect.ShortestSide / 2.0)).Inflate(5.0),
                    strokeWidth: 10.0));
    }

    [DebugOnlyFact(DisplayName = "StadiumBorder and CircleBorder")]
    public void StadiumBorderAndCircleBorder()
    {
        var stadium = new StadiumBorder();
        var circle = new CircleBorder();
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 20.0);
        PaintAssert.PathThat(
            stadium.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            circle.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, circle, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, circle, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.9), stadium, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.9), stadium, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.1), circle, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.1), circle, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.1), ShapeBorder.Lerp(stadium, circle, 0.9),
                0.1)!.GetOuterPath(
                rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.1), ShapeBorder.Lerp(stadium, circle, 0.9),
                0.9)!.GetOuterPath(
                rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, circle, 0.9), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, circle, 0.9), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(circle, ShapeBorder.Lerp(stadium, circle, 0.1), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(circle, ShapeBorder.Lerp(stadium, circle, 0.1), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: (Offset[])[new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 10.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(stadium, circle, 0.1)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 20.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(stadium, circle, 0.2)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 82.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.1), ShapeBorder.Lerp(stadium, circle, 0.9),
                0.9)!.ToString());

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 10.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(circle, stadium, 0.9)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 20.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(circle, stadium, 0.8)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), 82.0% of the way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, circle, 0.9), ShapeBorder.Lerp(stadium, circle, 0.1),
                0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(stadium, circle, 0.1), ShapeBorder.Lerp(stadium, circle, 0.1));
        Assert.Equal(
            ShapeBorder.Lerp(stadium, circle, 0.1)!.GetHashCode(),
            ShapeBorder.Lerp(stadium, circle, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(stadium, circle, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(
            ShapeBorder.Lerp(circle, stadium, 0.1),
            ShapeBorder.Lerp(circle, stadium, 0.9),
            0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }

    [DebugOnlyFact(DisplayName = "StadiumBorder and RoundedRectBorder with BorderRadius.zero")]
    public void StadiumBorderAndRoundedRectBorderWithBorderRadiusZero()
    {
        var stadium = new StadiumBorder();
        var rrect = new RoundedRectangleBorder();
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 50.0);
        PaintAssert.PathThat(
            stadium.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            rrect.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.1)!.GetOuterPath(
                rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.GetOuterPath(
                rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.2)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.ToString());

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.9)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.8)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.zero, 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), ShapeBorder.Lerp(stadium, rrect, 0.1),
                0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.1));
        Assert.Equal(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode(),
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(stadium, rrect, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(
            ShapeBorder.Lerp(rrect, stadium, 0.1),
            ShapeBorder.Lerp(rrect, stadium, 0.9),
            0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }

    [DebugOnlyFact(DisplayName = "StadiumBorder and RoundedRectBorder with circular BorderRadius")]
    public void StadiumBorderAndRoundedRectBorderWithCircularBorderRadius()
    {
        var stadium = new StadiumBorder();
        var rrect = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0)));
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 50.0);
        PaintAssert.PathThat(
            stadium.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            rrect.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.1)!.GetOuterPath(
                rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.GetOuterPath(
                rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.1)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.9)!.GetOuterPath(rect),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.2)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.ToString());

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.9)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.8)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadius.circular(10.0), 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), ShapeBorder.Lerp(stadium, rrect, 0.1),
                0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.1));
        Assert.Equal(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode(),
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(stadium, rrect, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(
            ShapeBorder.Lerp(rrect, stadium, 0.1),
            ShapeBorder.Lerp(rrect, stadium, 0.9),
            0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }

    [DebugOnlyFact(DisplayName = "StadiumBorder and RoundedRectBorder with BorderRadiusDirectional")]
    public void StadiumBorderAndRoundedRectBorderWithBorderRadiusDirectional()
    {
        var stadium = new StadiumBorder();
        var rrect = new RoundedRectangleBorder(borderRadius: BorderRadiusDirectional.Only(
            topStart: Radius.Circular(10.0),
            bottomEnd: Radius.Circular(10.0)));
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 50.0);
        PaintAssert.PathThat(
            stadium.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            rrect.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, rrect, 0.9)!.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.1)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), stadium, 0.9)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.1)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), rrect, 0.9)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.1)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.1)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(stadium, ShapeBorder.Lerp(stadium, rrect, 0.9), 0.9)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])
            [
                new Offset(25.0, 25.0),
                new Offset(50.0, 25.0),
                new Offset(7.33, 7.33),
                new Offset(4.0, 4.0),
                new Offset(96.0, 4.0),
                new Offset(96.0, 46.0),
                new Offset(4.0, 46.0),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.1)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);
        PaintAssert.PathThat(
            ShapeBorder.Lerp(rrect, ShapeBorder.Lerp(stadium, rrect, 0.1), 0.9)!.GetOuterPath(
                rect,
                textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 25.0), new Offset(50.0, 25.0), new Offset(7.33, 7.33)],
            excludes: (Offset[])
            [
                new Offset(0.001, 0.001),
                new Offset(99.999, 0.001),
                new Offset(99.999, 49.999),
                new Offset(0.001, 49.999),
            ]);

        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(stadium, rrect, 0.2)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.9),
                0.9)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 10.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.9)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 20.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(rrect, stadium, 0.8)!.ToString());
        Assert.Equal(
            "StadiumBorder(BorderSide(width: 0.0, style: none), "
                + "BorderRadiusDirectional.only(topStart: Radius.circular(10.0), "
                + "bottomEnd: Radius.circular(10.0)), 82.0% of the way to being a RoundedRectangleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(stadium, rrect, 0.9), ShapeBorder.Lerp(stadium, rrect, 0.1),
                0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(stadium, rrect, 0.1), ShapeBorder.Lerp(stadium, rrect, 0.1));
        Assert.Equal(
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode(),
            ShapeBorder.Lerp(stadium, rrect, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(stadium, rrect, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(
            ShapeBorder.Lerp(rrect, stadium, 0.1),
            ShapeBorder.Lerp(rrect, stadium, 0.9),
            0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }
}
