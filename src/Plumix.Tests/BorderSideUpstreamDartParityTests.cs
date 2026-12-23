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

// Dart parity source: flutter/packages/flutter/test/painting/border_side_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BorderSideUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "BorderSide - asserts when constructed incorrectly")]
    public void BorderSideAssertsWhenConstructedIncorrectly()
    {
        Assert.Equal(new BorderSide(), new BorderSide());
        Assert.ThrowsAny<AssertionError>(() => new BorderSide(width: -1.0));
        Assert.Equal(new BorderSide(width: 0.0), new BorderSide(width: -0.0));
    }

    [DebugOnlyFact(DisplayName = "BorderSide - merging")]
    public void BorderSideMerging()
    {
        var blue = new BorderSide(color: new Color(0xFF0000FF));
        var blue2 = new BorderSide(color: new Color(0xFF0000FF), width: 2.0);
        var green = new BorderSide(color: new Color(0xFF00FF00));
        var green2 = new BorderSide(color: new Color(0xFF00FF00), width: 2.0);
        var green3 = new BorderSide(color: new Color(0xFF00FF00), width: 3.0);
        var green5 = new BorderSide(color: new Color(0xFF00FF00), width: 5.0);
        var none = new BorderSide(style: BorderStyle.None);
        var none2 = new BorderSide(color: new Color(0xFF0000FF), width: 2.0, style: BorderStyle.None);
        var none3 = new BorderSide(style: BorderStyle.None, width: 3.0);
        var side2 = new BorderSide(width: 2.0);
        var side3 = new BorderSide(width: 3.0);
        var side5 = new BorderSide(width: 5.0);
        var solid = new BorderSide();
        var yellowNone = new BorderSide(style: BorderStyle.None, color: new Color(0xFFFFFF00), width: 0.0);
        // canMerge
        Assert.True(BorderSide.CanMerge(BorderSide.None, BorderSide.None));
        Assert.True(BorderSide.CanMerge(BorderSide.None, side2));
        Assert.True(BorderSide.CanMerge(BorderSide.None, yellowNone));
        Assert.False(BorderSide.CanMerge(green, blue));
        Assert.False(BorderSide.CanMerge(green2, blue2));
        Assert.True(BorderSide.CanMerge(green2, green3));
        Assert.False(BorderSide.CanMerge(green2, none2));
        Assert.True(BorderSide.CanMerge(none3, BorderSide.None));
        Assert.False(BorderSide.CanMerge(none3, side2));
        Assert.True(BorderSide.CanMerge(none3, yellowNone));
        Assert.True(BorderSide.CanMerge(side2, BorderSide.None));
        Assert.False(BorderSide.CanMerge(side2, none3));
        Assert.True(BorderSide.CanMerge(side2, side3));
        Assert.True(BorderSide.CanMerge(side2, yellowNone));
        Assert.True(BorderSide.CanMerge(side3, side2));
        Assert.False(BorderSide.CanMerge(solid, none));
        Assert.True(BorderSide.CanMerge(yellowNone, side2));
        Assert.True(BorderSide.CanMerge(yellowNone, yellowNone));
        // merge, for the same combinations
        Assert.Equal(BorderSide.None, BorderSide.Merge(BorderSide.None, BorderSide.None));
        Assert.Equal(side2, BorderSide.Merge(BorderSide.None, side2));
        Assert.Equal(BorderSide.None, BorderSide.Merge(BorderSide.None, yellowNone));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(green, blue));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(green2, blue2));
        Assert.Equal(green5, BorderSide.Merge(green2, green3));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(green2, none2));
        Assert.Equal(none3, BorderSide.Merge(none3, BorderSide.None));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(none3, side2));
        Assert.Equal(none3, BorderSide.Merge(none3, yellowNone));
        Assert.Equal(side2, BorderSide.Merge(side2, BorderSide.None));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(side2, none3));
        Assert.Equal(side5, BorderSide.Merge(side2, side3));
        Assert.Equal(side2, BorderSide.Merge(side2, yellowNone));
        Assert.Equal(side5, BorderSide.Merge(side3, side2));
        Assert.ThrowsAny<AssertionError>(() => BorderSide.Merge(solid, none));
        Assert.Equal(side2, BorderSide.Merge(yellowNone, side2));
        Assert.Equal(BorderSide.None, BorderSide.Merge(yellowNone, yellowNone));
    }

    [Fact(DisplayName = "BorderSide - asserts when copied incorrectly")]
    public void BorderSideAssertsWhenCopiedIncorrectly()
    {
        var green2 = new BorderSide(color: new Color(0xFF00FF00), width: 2.0);
        var blue3 = new BorderSide(color: new Color(0xFF0000FF), width: 3.0);
        var blue2 = new BorderSide(color: new Color(0xFF0000FF), width: 2.0);
        var green3 = new BorderSide(color: new Color(0xFF00FF00), width: 3.0);
        var none2 = new BorderSide(color: new Color(0xFF00FF00), width: 2.0, style: BorderStyle.None);
        Assert.Equal(blue3, green2.CopyWith(color: new Color(0xFF0000FF), width: 3.0));
        Assert.Equal(green3, green2.CopyWith(width: 3.0));
        Assert.Equal(blue2, green2.CopyWith(color: new Color(0xFF0000FF)));
        Assert.Equal(none2, green2.CopyWith(style: BorderStyle.None));
    }

    [Fact(DisplayName = "BorderSide - scale")]
    public void BorderSideScale()
    {
        var side3 = new BorderSide(width: 3.0, color: new Color(0xFF0000FF));
        var side6 = new BorderSide(width: 6.0, color: new Color(0xFF0000FF));
        var none = new BorderSide(style: BorderStyle.None, width: 0.0, color: new Color(0xFF0000FF));
        Assert.Equal(side6, side3.Scale(2.0));
        Assert.Equal(side3, side6.Scale(0.5));
        Assert.Equal(none, side6.Scale(0.0));
        Assert.Equal(none, side6.Scale(-1.0));
        Assert.Equal(none, none.Scale(2.0));
    }

    [Fact(DisplayName = "BorderSide - toPaint")]
    public void BorderSideToPaint()
    {
        Paint paint1 = new BorderSide(width: 2.5, color: new Color(0xFFFFFF00)).ToPaint();
        Assert.Equal(2.5, paint1.StrokeWidth);
        Assert.Equal(PaintingStyle.Stroke, paint1.Style);
        Assert.Equal(new Color(0xFFFFFF00), paint1.Color);
        Assert.Equal(BlendMode.SrcOver, paint1.BlendMode);
        Paint paint2 = new BorderSide(width: 2.5, color: new Color(0xFFFFFF00), style: BorderStyle.None).ToPaint();
        Assert.Equal(0.0, paint2.StrokeWidth);
        Assert.Equal(PaintingStyle.Stroke, paint2.Style);
        Assert.Equal(new Color(0x00000000), paint2.Color);
        Assert.Equal(BlendMode.SrcOver, paint2.BlendMode);
    }

    [Fact(DisplayName = "BorderSide - lerp identical a,b")]
    public void BorderSideLerpIdenticalAB()
    {
        var border = new BorderSide();
        Assert.Equal(border, BorderSide.Lerp(border, border, 0.5));
    }

    [Fact(DisplayName = "BorderSide - won't lerp into negative widths")]
    public void BorderSideWontLerpIntoNegativeWidths()
    {
        var side0 = new BorderSide(width: 0.0);
        var side1 = new BorderSide();
        var side2 = new BorderSide(width: 2.0);
        Assert.Equal(BorderSide.None, BorderSide.Lerp(side2, side1, 10.0));
        Assert.Equal(BorderSide.None, BorderSide.Lerp(side1, side2, -10.0));
        Assert.Equal(side2, BorderSide.Lerp(side0, side1, 2.0));
        Assert.Equal(BorderSide.None, BorderSide.Lerp(side1, side0, 2.0));
        Assert.Equal(side0, BorderSide.Lerp(side2, side1, 2.0));
    }

    [DebugOnlyFact(DisplayName = "BorderSide - toString")]
    public void BorderSideToString()
    {
        Assert.Equal(
            $"BorderSide(color: {new Color(0xffaabbcc)}, width: 1.2)",
            new BorderSide(color: new Color(0xFFAABBCC), width: 1.2345).ToString());
    }

    [Fact(DisplayName = "BorderSide - lerp with strokeAlign")]
    public void BorderSideLerpWithStrokeAlign()
    {
        var side0 = new BorderSide(width: 2.0);
        var side1 = new BorderSide(width: 2.0, strokeAlign: BorderSide.StrokeAlignOutside);
        Assert.Equal(new BorderSide(width: 2.0), BorderSide.Lerp(side0, side1, 0.0));
        Assert.Equal(
            new BorderSide(width: 2.0, strokeAlign: BorderSide.StrokeAlignCenter),
            BorderSide.Lerp(side0, side1, 0.5));
        Assert.Equal(
            new BorderSide(width: 2.0, strokeAlign: BorderSide.StrokeAlignOutside),
            BorderSide.Lerp(side0, side1, 1.0));

        var side2 = new BorderSide(width: 2.0);
        var side3 = new BorderSide(width: 2.0, strokeAlign: BorderSide.StrokeAlignCenter);
        Assert.Equal(new BorderSide(width: 2.0), BorderSide.Lerp(side2, side3, 0.0));
        Assert.Equal(new BorderSide(width: 2.0, strokeAlign: -0.5), BorderSide.Lerp(side2, side3, 0.5));
        Assert.Equal(
            new BorderSide(width: 2.0, strokeAlign: BorderSide.StrokeAlignCenter),
            BorderSide.Lerp(side2, side3, 1.0));
    }
}
