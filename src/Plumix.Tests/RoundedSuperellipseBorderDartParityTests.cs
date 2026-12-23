using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

// Dart parity source: flutter/packages/flutter/test/painting/rounded_superellipse_border_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RoundedSuperellipseBorderDartParityTests
{
    [Fact(DisplayName = "RoundedSuperellipseBorder defaults")]
    public void RoundedSuperellipseBorderDefaults()
    {
        var border = new RoundedSuperellipseBorder();
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(BorderRadius.Zero, border.BorderRadius);
    }

    [Fact(DisplayName = "RoundedSuperellipseBorder copyWith, ==, hashCode")]
    public void RoundedSuperellipseBorderCopyWithHashCode()
    {
        Assert.Equal(new RoundedSuperellipseBorder().CopyWith(), new RoundedSuperellipseBorder());
        Assert.Equal(
            new RoundedSuperellipseBorder().CopyWith()!.GetHashCode(),
            new RoundedSuperellipseBorder()!.GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        var radius = BorderRadius.All(Radius.Circular(16.0));
        var directionalRadius = BorderRadiusDirectional.All(Radius.Circular(16.0));

        Assert.Equal(
            new RoundedSuperellipseBorder(side: side, borderRadius: radius),
            new RoundedSuperellipseBorder().CopyWith(side: side, borderRadius: radius));

        Assert.Equal(
            new RoundedSuperellipseBorder(side: side, borderRadius: directionalRadius),
            new RoundedSuperellipseBorder().CopyWith(side: side, borderRadius: directionalRadius));
    }

    [Fact(DisplayName = "RoundedSuperellipseBorder")]
    public void RoundedSuperellipseBorder()
    {
        var c10 = new RoundedSuperellipseBorder(
            side: new BorderSide(width: 10.0),
            borderRadius: BorderRadius.All(Radius.Circular(100.0)));
        var c15 = new RoundedSuperellipseBorder(
            side: new BorderSide(width: 15.0),
            borderRadius: BorderRadius.All(Radius.Circular(150.0)));
        var c20 = new RoundedSuperellipseBorder(
            side: new BorderSide(width: 20.0),
            borderRadius: BorderRadius.All(Radius.Circular(200.0)));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));

        var c1 = new RoundedSuperellipseBorder(
            side: new BorderSide(),
            borderRadius: BorderRadius.All(Radius.Circular(1.0)));
        var c2 = new RoundedSuperellipseBorder(
            side: new BorderSide(),
            borderRadius: BorderRadius.All(Radius.Circular(2.0)));
        PathMatchers.AssertUnitCircle(c2.GetInnerPath(Rect.FromCircle(center: Offset.Zero, radius: 2.0)));
        PathMatchers.AssertUnitCircle(c1.GetOuterPath(Rect.FromCircle(center: Offset.Zero, radius: 1.0)));
        var rect = Rect.FromLTRB(10.0, 20.0, 80.0, 190.0);
        PaintAssert.Paints(
            (Canvas canvas) => c10.Paint(canvas, rect),
            PaintPattern.Paints
                .RSuperellipse(
                    rsuperellipse: RSuperellipse.FromRectAndRadius(rect.Deflate(5.0), Radius.Circular(95.0)),
                    strokeWidth: 10.0));

        var directional =
            new RoundedSuperellipseBorder(borderRadius: BorderRadiusDirectional.Only(topStart: Radius.Circular(
            20.0)));
        Assert.Equal(ShapeBorder.Lerp(c10, directional, 0.0), ShapeBorder.Lerp(directional, c10, 1.0));
    }

    [DebugOnlyFact(DisplayName = "RoundedSuperellipseBorder and CircleBorder")]
    public void RoundedSuperellipseBorderAndCircleBorder()
    {
        var r = new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0)));
        var c = new CircleBorder();
        var rect = Rect.FromLTWH(0.0, 0.0, 100.0, 20.0);
        // center is x=40..60 y=10
        void AssertLooksLikeR(Path path) => PathMatchers.AssertPathThat(
            path,
            includes: [new Offset(30.0, 10.0), new Offset(50.0, 10.0)],
            excludes: [new Offset(1.0, 1.0), new Offset(99.0, 19.0)]);
        void AssertLooksLikeC(Path path) => PathMatchers.AssertPathThat(
            path,
            includes: [new Offset(50.0, 10.0)],
            excludes: [new Offset(1.0, 1.0), new Offset(30.0, 10.0), new Offset(99.0, 19.0)]);
        AssertLooksLikeR(r.GetOuterPath(rect));
        AssertLooksLikeC(c.GetOuterPath(rect));
        AssertLooksLikeR(ShapeBorder.Lerp(r, c, 0.1)!.GetOuterPath(rect));
        AssertLooksLikeC(ShapeBorder.Lerp(r, c, 0.9)!.GetOuterPath(rect));
        AssertLooksLikeC(ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), r, 0.1)!.GetOuterPath(rect));
        AssertLooksLikeR(ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), r, 0.9)!.GetOuterPath(rect));
        AssertLooksLikeR(ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), c, 0.1)!.GetOuterPath(rect));
        AssertLooksLikeC(ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), c, 0.9)!.GetOuterPath(rect));
        AssertLooksLikeR(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.1)!.GetOuterPath(rect));
        AssertLooksLikeC(
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.9)!.GetOuterPath(rect));
        AssertLooksLikeR(ShapeBorder.Lerp(r, ShapeBorder.Lerp(r, c, 0.9), 0.1)!.GetOuterPath(rect));
        AssertLooksLikeC(ShapeBorder.Lerp(r, ShapeBorder.Lerp(r, c, 0.9), 0.9)!.GetOuterPath(rect));
        AssertLooksLikeC(ShapeBorder.Lerp(c, ShapeBorder.Lerp(r, c, 0.1), 0.1)!.GetOuterPath(rect));
        AssertLooksLikeR(ShapeBorder.Lerp(c, ShapeBorder.Lerp(r, c, 0.1), 0.9)!.GetOuterPath(rect));

        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 10.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(r, c, 0.1)!.ToString());
        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 20.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(r, c, 0.2)!.ToString());
        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 82.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.9), 0.9)!.ToString());

        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 10.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(c, r, 0.9)!.ToString());
        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 20.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(c, r, 0.8)!.ToString());
        Assert.Equal(
            "RoundedSuperellipseBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(10.0), 82.0% of "
                + "the way to being a CircleBorder)",
            ShapeBorder.Lerp(ShapeBorder.Lerp(r, c, 0.9), ShapeBorder.Lerp(r, c, 0.1), 0.1)!.ToString());

        Assert.Equal(ShapeBorder.Lerp(r, c, 0.1), ShapeBorder.Lerp(r, c, 0.1));
        Assert.Equal(ShapeBorder.Lerp(r, c, 0.1)!.GetHashCode(), ShapeBorder.Lerp(r, c, 0.1)!.GetHashCode());

        ShapeBorder direct50 = ShapeBorder.Lerp(r, c, 0.5)!;
        ShapeBorder indirect50 = ShapeBorder.Lerp(ShapeBorder.Lerp(c, r, 0.1), ShapeBorder.Lerp(c, r, 0.9), 0.5)!;
        Assert.Equal(indirect50, direct50);
        Assert.Equal(indirect50.GetHashCode(), direct50.GetHashCode());
        Assert.Equal(indirect50.ToString(), direct50.ToString());
    }

    [Fact(DisplayName = "RoundedSuperellipseBorder.dimensions and CircleBorder.dimensions")]
    public void RoundedSuperellipseBorderDimensionsAndCircleBorderDimensions()
    {
        var insideRoundedSuperellipseBorder = new RoundedSuperellipseBorder(side: new BorderSide(width: 10.0));
        Assert.Equal(EdgeInsets.All(10.0), insideRoundedSuperellipseBorder.Dimensions);

        var centerRoundedSuperellipseBorder = new RoundedSuperellipseBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignCenter));
        Assert.Equal(EdgeInsets.All(5.0), centerRoundedSuperellipseBorder.Dimensions);

        var outsideRoundedSuperellipseBorder = new RoundedSuperellipseBorder(side: new BorderSide(
            width: 10.0,
            strokeAlign: BorderSide.StrokeAlignOutside));
        Assert.Equal(EdgeInsets.Zero, outsideRoundedSuperellipseBorder.Dimensions);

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

    [Fact(DisplayName = "RoundedSuperellipseBorder.lerp with different StrokeAlign")]
    public void RoundedSuperellipseBorderLerpWithDifferentStrokeAlign()
    {
        var rInside = new RoundedSuperellipseBorder(side: new BorderSide(width: 10.0));
        var rOutside = new RoundedSuperellipseBorder(side: new BorderSide(
            width: 20.0,
            strokeAlign: BorderSide.StrokeAlignOutside));
        var rCenter = new RoundedSuperellipseBorder(side: new BorderSide(
            width: 15.0,
            strokeAlign: BorderSide.StrokeAlignCenter));
        Assert.Equal(rCenter, ShapeBorder.Lerp(rInside, rOutside, 0.5));
    }
}
