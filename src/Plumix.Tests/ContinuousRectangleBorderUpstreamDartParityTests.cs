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

// Dart parity source: flutter/packages/flutter/test/painting/continuous_rectangle_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ContinuousRectangleBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color BlueAccent400 = new Color(0xFF2979FF);

    private static readonly Color Green100 = new Color(0xFFC8E6C9);

    private static readonly Color Green200 = new Color(0xFFA5D6A7);

    private static readonly Color Green300 = new Color(0xFF81C784);

    private static readonly Color Green400 = new Color(0xFF66BB6A);

    private static readonly Color Green500 = new Color(0xFF4CAF50);

    private static readonly Color RedAccent400 = new Color(0xFFFF1744);

    [Fact(DisplayName = "ContinuousRectangleBorder defaults")]
    public void ContinuousRectangleBorderDefaults()
    {
        var border = new ContinuousRectangleBorder();
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(BorderRadius.Zero, border.BorderRadius);
    }

    [Fact(DisplayName = "ContinuousRectangleBorder copyWith, ==, hashCode")]
    public void ContinuousRectangleBorderCopyWithHashCode()
    {
        Assert.Equal(new ContinuousRectangleBorder().CopyWith(), new ContinuousRectangleBorder());
        Assert.Equal(
            new ContinuousRectangleBorder().CopyWith().GetHashCode(),
            new ContinuousRectangleBorder().GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        var radius = BorderRadius.All(Radius.Circular(16.0));
        var directionalRadius = BorderRadiusDirectional.All(Radius.Circular(16.0));

        Assert.Equal(
            new ContinuousRectangleBorder(side: side, borderRadius: radius),
            new ContinuousRectangleBorder().CopyWith(side: side, borderRadius: radius));

        Assert.Equal(
            new ContinuousRectangleBorder(side: side, borderRadius: directionalRadius),
            new ContinuousRectangleBorder().CopyWith(side: side, borderRadius: directionalRadius));
    }

    [Fact(DisplayName = "ContinuousRectangleBorder scale and lerp")]
    public void ContinuousRectangleBorderScaleAndLerp()
    {
        var c10 = new ContinuousRectangleBorder(
            side: new BorderSide(width: 10.0),
            borderRadius: BorderRadius.All(Radius.Circular(100.0)));
        var c15 = new ContinuousRectangleBorder(
            side: new BorderSide(width: 15.0),
            borderRadius: BorderRadius.All(Radius.Circular(150.0)));
        var c20 = new ContinuousRectangleBorder(
            side: new BorderSide(width: 20.0),
            borderRadius: BorderRadius.All(Radius.Circular(200.0)));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));
    }

    [Fact(DisplayName = "ContinuousRectangleBorder BorderRadius.zero")]
    public void ContinuousRectangleBorderBorderRadiusZero()
    {
        var rect1 = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);

        // Default border radius and border side are zero, i.e. just a rectangle.
        PaintAssert.PathThat(
            new ContinuousRectangleBorder().GetOuterPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);
        PaintAssert.PathThat(
            new ContinuousRectangleBorder().GetInnerPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);

        var side = new BorderSide(width: 4.0);
        PaintAssert.PathThat(
            new ContinuousRectangleBorder(side: side).GetOuterPath(rect1),
            includes: (Offset[])[new Offset(10.0, 20.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(9.0, 19.0), new Offset(31.0, 41.0)]);
        PaintAssert.PathThat(
            new ContinuousRectangleBorder(side: side).GetInnerPath(rect1),
            includes: (Offset[])[new Offset(14.0, 24.0), new Offset(16.0, 26.0)],
            excludes: (Offset[])[new Offset(9.0, 23.0), new Offset(27.0, 37.0)]);
    }

    [Fact(DisplayName = "ContinuousRectangleBorder non-zero BorderRadius")]
    public void ContinuousRectangleBorderNonZeroBorderRadius()
    {
        var rect = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        var border = new ContinuousRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5.0)));
        PaintAssert.PathThat(
            border.GetOuterPath(rect),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(30.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(30.0, 40.0)]);
    }

    [Fact(DisplayName = "ContinuousRectangleBorder non-zero BorderRadiusDirectional")]
    public void ContinuousRectangleBorderNonZeroBorderRadiusDirectional()
    {
        var rect = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        var border = new ContinuousRectangleBorder(borderRadius: BorderRadiusDirectional.Only(
            topStart: Radius.Circular(5.0),
            bottomStart: Radius.Circular(5.0)));

        PaintAssert.PathThat(
            border.GetOuterPath(rect, textDirection: TextDirection.Ltr),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(10.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect, textDirection: TextDirection.Ltr),
            includes: (Offset[])[new Offset(15.0, 25.0), new Offset(20.0, 30.0)],
            excludes: (Offset[])[new Offset(10.0, 20.0), new Offset(10.0, 40.0)]);

        PaintAssert.PathThat(
            border.GetOuterPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 35.0), new Offset(25.0, 25.0)],
            excludes: (Offset[])[new Offset(30.0, 20.0), new Offset(30.0, 40.0)]);
        PaintAssert.PathThat(
            border.GetInnerPath(rect, textDirection: TextDirection.Rtl),
            includes: (Offset[])[new Offset(25.0, 35.0), new Offset(25.0, 25.0)],
            excludes: (Offset[])[new Offset(30.0, 20.0), new Offset(30.0, 40.0)]);
    }

    private static Widget BuildGoldenTest(Color color, BorderRadiusGeometry borderRadius)
    {
        return new RepaintBoundary(child: new DecoratedBox(decoration: new ShapeDecoration(
            Color: color,
            Shape: new ContinuousRectangleBorder(borderRadius: borderRadius))));
    }
}
