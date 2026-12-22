using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// C#-only test infrastructure shared by the ports of navigation_bar_test.dart, navigation_rail_test.dart and
// navigation_drawer_test.dart.
internal static class NavigationTestHelpers
{
    /// <summary>The first <c>_RenderInkFeatures</c> of the tree.</summary>
    public static RenderObject InkFeatures(FrameworkDartTester tester) =>
        tester.AllRenderObjects.First(renderObject => renderObject is RenderInkFeatures);

    /// <summary>The decoration of the first navigation indicator.</summary>
    public static ShapeDecoration? IndicatorDecoration(FrameworkDartTester tester) =>
        (ShapeDecoration?)tester.FirstWidget<Ink>(Find.Descendant(
            of: Find.ByType<FadeTransition>(),
            matching: Find.ByType<Ink>())).Decoration;

    /// <summary>
    /// The pattern of an ink ripple clipped to the indicator: the clip holds the edge midpoints of a 64x32 (or
    /// <paramref name="included"/>) box around the center and none of a 74x40 (or <paramref name="excluded"/>) one.
    /// </summary>
    public static PaintPattern ClipsTo(
        this PaintPattern pattern,
        Offset center,
        Size? included = null,
        Size? excluded = null) =>
        pattern.ClipPath(
            includes: EdgeCenters(center, included ?? new Size(64, 32)),
            excludes: EdgeCenters(center, excluded ?? new Size(74, 40)));

    private static Offset[] EdgeCenters(Offset center, Size size) =>
    [
        new Offset(center.Dx - (size.Width / 2), center.Dy),
        new Offset(center.Dx, center.Dy - (size.Height / 2)),
        new Offset(center.Dx + (size.Width / 2), center.Dy),
        new Offset(center.Dx, center.Dy + (size.Height / 2)),
    ];

    /// <summary>The style <c>find.text(text)</c>'s <see cref="RichText"/> paints with.</summary>
    public static TextStyle LabelStyle(FrameworkDartTester tester, string text) =>
        ((TextSpan)tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(text),
            matching: Find.ByType<RichText>())).Text).Style!;

    public static void AssertSize(Size expected, Size actual, double tolerance = 0.05)
    {
        Assert.Equal(expected.Width, actual.Width, tolerance);
        Assert.Equal(expected.Height, actual.Height, tolerance);
    }
}
