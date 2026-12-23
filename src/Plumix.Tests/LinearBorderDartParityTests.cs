using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/linear_border_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LinearBorderDartParityTests
{
    private static readonly Rect CanvasRect = Rect.FromLTWH(0.0, 0.0, 100.0, 100.0);

    private static readonly BorderSide BorderSide = new BorderSide(width: 4.0, color: new Color(0x0f00ff00));

    private static readonly List<Offset> LeftRectIncludes = RectIncludes(Rect.FromLTWH(0.0, 0.0, 4.0, 100.0));

    private static readonly List<Offset> RightRectIncludes = RectIncludes(Rect.FromLTWH(96.0, 0.0, 4.0, 100.0));

    private static readonly List<Offset> TopRectIncludes = RectIncludes(Rect.FromLTWH(0.0, 0.0, 100.0, 4.0));

    private static readonly List<Offset> BottomRectIncludes = RectIncludes(Rect.FromLTWH(0.0, 96.0, 100.0, 4.0));

    [Fact(DisplayName = "LinearBorderEdge defaults")]
    public void LinearBorderEdgeDefaults()
    {
        Assert.Equal(1.0, new LinearBorderEdge().Size);
        Assert.Equal(0.0, new LinearBorderEdge().Alignment);
    }

    [Fact(DisplayName = "LinearBorder defaults")]
    public void LinearBorderDefaults()
    {
        void ExpectEmptyBorder(LinearBorder border)
        {
            Assert.Equal(BorderSide.None, border.Side);
            Assert.Equal(EdgeInsets.Zero, border.Dimensions);
            Assert.False(border.PreferPaintInterior);
            Assert.Null(border.Start);
            Assert.Null(border.End);
            Assert.Null(border.Top);
            Assert.Null(border.Bottom);
        }

        ExpectEmptyBorder(LinearBorder.None);

        Assert.Equal(BorderSide.None, LinearBorder.StartEdge().Side);
        Assert.Equal(new LinearBorderEdge(), LinearBorder.StartEdge().Start);
        Assert.Null(LinearBorder.StartEdge().End);
        Assert.Null(LinearBorder.StartEdge().Top);
        Assert.Null(LinearBorder.StartEdge().Bottom);

        Assert.Equal(BorderSide.None, LinearBorder.EndEdge().Side);
        Assert.Null(LinearBorder.EndEdge().Start);
        Assert.Equal(new LinearBorderEdge(), LinearBorder.EndEdge().End);
        Assert.Null(LinearBorder.EndEdge().Top);
        Assert.Null(LinearBorder.EndEdge().Bottom);

        Assert.Equal(BorderSide.None, LinearBorder.TopEdge().Side);
        Assert.Null(LinearBorder.TopEdge().Start);
        Assert.Null(LinearBorder.TopEdge().End);
        Assert.Equal(new LinearBorderEdge(), LinearBorder.TopEdge().Top);
        Assert.Null(LinearBorder.TopEdge().Bottom);

        Assert.Equal(BorderSide.None, LinearBorder.BottomEdge().Side);
        Assert.Null(LinearBorder.BottomEdge().Start);
        Assert.Null(LinearBorder.BottomEdge().End);
        Assert.Null(LinearBorder.BottomEdge().Top);
        Assert.Equal(new LinearBorderEdge(), LinearBorder.BottomEdge().Bottom);
    }

    [Fact(DisplayName = "LinearBorder copyWith, ==, hashCode")]
    public void LinearBorderCopyWithHashCode()
    {
        Assert.Equal(LinearBorder.None.CopyWith(), LinearBorder.None);
        Assert.Equal(LinearBorder.None.CopyWith().GetHashCode(), LinearBorder.None.GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        Assert.Equal(new LinearBorder(side: side), LinearBorder.None.CopyWith(side: side));
    }

    [Fact(DisplayName = "LinearBorder lerp identical a,b")]
    public void LinearBorderLerpIdenticalAB()
    {
        Assert.Null(OutlinedBorder.Lerp(null, null, 0.0));
        LinearBorder border = LinearBorder.None;
        Assert.True(ReferenceEquals(OutlinedBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "LinearBorderEdge.lerp identical a,b")]
    public void LinearBorderEdgeLerpIdenticalAB()
    {
        Assert.Null(LinearBorderEdge.Lerp(null, null, 0.0));
        var edge = new LinearBorderEdge();
        Assert.True(ReferenceEquals(LinearBorderEdge.Lerp(edge, edge, 0.5), edge));
    }

    [DebugOnlyFact(DisplayName = "LinearBorderEdge, LinearBorder toString()")]
    public void LinearBorderEdgeLinearBorderToString()
    {
        Assert.Equal(
            "LinearBorderEdge(size: 0.5, alignment: -0.5)",
            new LinearBorderEdge(size: 0.5, alignment: -0.5).ToString());
        Assert.Equal("LinearBorder.none", LinearBorder.None.ToString());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        Assert.Equal(
            $"LinearBorder(side: BorderSide(color: {new Color(0xff123456)}, width: 10.0))",
            new LinearBorder(side: side).ToString());
        Assert.Equal(
            "LinearBorder("
                + $"side: BorderSide(color: {new Color(0xff123456)}, width: 10.0), "
                + "start: LinearBorderEdge(size: 0.0, alignment: -0.75), "
                + "end: LinearBorderEdge(size: 0.25, alignment: -0.5), "
                + "top: LinearBorderEdge(size: 0.5, alignment: 0.5), "
                + "bottom: LinearBorderEdge(size: 0.75, alignment: 0.75))",
            new LinearBorder(
                side: side,
                start: new LinearBorderEdge(size: 0.0, alignment: -0.75),
                end: new LinearBorderEdge(size: 0.25, alignment: -0.5),
                top: new LinearBorderEdge(size: 0.5, alignment: 0.5),
                bottom: new LinearBorderEdge(size: 0.75, alignment: 0.75)).ToString());
    }

    [Fact(DisplayName = "LinearBorder.start()")]
    public void LinearBorderStart()
    {
        var border = LinearBorder.StartEdge(side: BorderSide);
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Ltr),
            PaintPattern.Paints
                .Path(includes: LeftRectIncludes, excludes: RightRectIncludes, color: BorderSide.Color));
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Rtl),
            PaintPattern.Paints
                .Path(includes: RightRectIncludes, excludes: LeftRectIncludes, color: BorderSide.Color));
    }

    [Fact(DisplayName = "LinearBorder.end()")]
    public void LinearBorderEnd()
    {
        var border = LinearBorder.EndEdge(side: BorderSide);
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Ltr),
            PaintPattern.Paints
                .Path(includes: RightRectIncludes, excludes: LeftRectIncludes, color: BorderSide.Color));
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Rtl),
            PaintPattern.Paints
                .Path(includes: LeftRectIncludes, excludes: RightRectIncludes, color: BorderSide.Color));
    }

    [Fact(DisplayName = "LinearBorder.top()")]
    public void LinearBorderTop()
    {
        var border = LinearBorder.TopEdge(side: BorderSide);
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Ltr),
            PaintPattern.Paints
                .Path(includes: TopRectIncludes, excludes: BottomRectIncludes, color: BorderSide.Color));
    }

    [Fact(DisplayName = "LinearBorder.bottom()")]
    public void LinearBorderBottom()
    {
        var border = LinearBorder.BottomEdge(side: BorderSide);
        PaintAssert.Paints(
            (Canvas canvas) => border.Paint(canvas, CanvasRect, textDirection: TextDirection.Ltr),
            PaintPattern.Paints
                .Path(includes: BottomRectIncludes, excludes: TopRectIncludes, color: BorderSide.Color));
    }

    private static List<Offset> RectIncludes(Rect r)
    {
        return [r.TopLeft, r.TopRight, r.BottomLeft, r.BottomRight, r.Center];
    }
}
