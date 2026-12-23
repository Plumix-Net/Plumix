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

// Dart parity source: flutter/packages/flutter/test/rendering/sliver_max_paint_rect_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverMaxPaintRectUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.down")]
    public void RenderSliverGetMaxPaintRectAxisDirectionDown()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Down,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.down and GrowthDirection.reverse")]
    public void RenderSliverGetMaxPaintRectAxisDirectionDownAndGrowthDirectionReverse()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Down,
            GrowthDirection: GrowthDirection.Reverse,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.down scrolled")]
    public void RenderSliverGetMaxPaintRectAxisDirectionDownScrolled()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 50.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Down,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 50.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 50.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        // Rect should be shifted up by scrollOffset.
        // Rect.fromLTWH(0.0, -50.0, 100.0, 100.0)
        Assert.Equal(Rect.FromLTWH(0.0, -50.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.up")]
    public void RenderSliverGetMaxPaintRectAxisDirectionUp()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Up,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.up scrolled")]
    public void RenderSliverGetMaxPaintRectAxisDirectionUpScrolled()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 50.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Up,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 50.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 50.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        // For Up:
        // rect = (0, -50, 100, 100)
        // paintExtent = 50
        // Result L: 0
        // Result T: 50 - 100 = -50? No.
        // Code: paintExtent - rect.bottom
        // rect.bottom = 50. paintExtent = 50. Result T = 0.
        // Result R: 100
        // Result B: paintExtent - rect.top
        // rect.top = -50. Result B = 50 - (-50) = 100.
        // Rect(0, 0, 100, 100)
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.right")]
    public void RenderSliverGetMaxPaintRectAxisDirectionRight()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Right,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Down,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.right scrolled")]
    public void RenderSliverGetMaxPaintRectAxisDirectionRightScrolled()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 50.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Right,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 50.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 50.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Down,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        // Horizontal axis.
        // rect = (-50, 0, 100, 100)
        // Right: returns rect.
        Assert.Equal(Rect.FromLTWH(-50.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.left")]
    public void RenderSliverGetMaxPaintRectAxisDirectionLeft()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Left,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Down,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect AxisDirection.left scrolled")]
    public void RenderSliverGetMaxPaintRectAxisDirectionLeftScrolled()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 50.0,
            MaxPaintExtent: 100.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Left,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 50.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 50.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Down,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        // Horizontal axis.
        // rect = (-50, 0, 100, 100). Left: -50, Right: 50.
        // Left direction:
        // L: paintExtent - rect.right = 50 - 50 = 0.
        // T: rect.top = 0.
        // R: paintExtent - rect.left = 50 - (-50) = 100.
        // B: rect.bottom = 100.
        // Rect(0, 0, 100, 100)
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    [Fact(DisplayName = "RenderSliver.getMaxPaintRect with crossAxisExtent set (e.g. SliverCrossAxisGroup)")]
    public void RenderSliverGetMaxPaintRectWithCrossAxisExtentSetEGSliverCrossAxisGroup()
    {
        var sliver = new TestRenderSliver(new SliverGeometry(
            ScrollExtent: 100.0,
            PaintExtent: 100.0,
            MaxPaintExtent: 100.0,
            CrossAxisExtent: 50.0));

        sliver.Layout(new SliverConstraints(
            AxisDirection: AxisDirection.Down,
            GrowthDirection: GrowthDirection.Forward,
            UserScrollDirection: ScrollDirection.Idle,
            ScrollOffset: 0.0,
            PrecedingScrollExtent: 0.0,
            Overlap: 0.0,
            RemainingPaintExtent: 300.0,
            CrossAxisExtent: 100.0,
            CrossAxisDirection: AxisDirection.Right,
            ViewportMainAxisExtent: 100.0,
            RemainingCacheExtent: 100.0,
            CacheOrigin: 0.0));

        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 50.0, 100.0), InvokeProtected(sliver, "GetMaxPaintRect"));
    }

    private sealed class TestRenderSliver : RenderSliver
    {
        private readonly SliverGeometry _geometry;

        public TestRenderSliver(SliverGeometry geometry)
        {
            _geometry = geometry;
        }

        protected override void PerformLayout()
        {
            Geometry = _geometry;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
        }

        protected override Rect GetMaxPaintRect() => base.GetMaxPaintRect();
    }
}
