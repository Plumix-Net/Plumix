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

// Dart parity source: flutter/packages/flutter/test/rendering/sliver_cache_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverCacheUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderSliverFillRemaining calculates correct geometry when initially in view")]
    public void WhenInitiallyInView()
    {
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double viewportWidth = 800.0;
        const double cacheExtent = 250.0;
        const double beginningViewportCacheExtent = viewportHeight + cacheExtent;
        const double firstSliverHeight = 400.0;
        const double sliverFillRemainingChildHeight = 100.0;

        List<RenderSliver> slivers =
        [
            new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(400.0, firstSliverHeight))),
            new RenderSliverFillRemaining(child: new RenderSizedBox(new Size(100.0, sliverFillRemainingChildHeight))),
        ];

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(cacheExtent),
            children: slivers);
        Layout(root);

        RenderSliver firstVisibleSliver = slivers[0];
        ExpectSliverConstraints(
            sliver: firstVisibleSliver,
            cacheOrigin: 0.0,
            remainingPaintExtent: viewportHeight,
            remainingCacheExtent: beginningViewportCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverGeometry(
            sliver: firstVisibleSliver,
            paintExtent: firstSliverHeight,
            cacheExtent: firstSliverHeight,
            visible: true);

        // With RenderSliverFillRemaining:
        // * The child has a minExtent and maxExtent of the remaining space of the
        // viewportMainAxisExtent or the height of the child - whichever is larger.
        // * The sliver has a paintExtent of the child's minExtent/maxExtent or the
        // remainingPaintExtent - whichever is smaller.
        // * The sliver has a cacheExtent of the child's minExtent/maxExtent or the
        // remainingCacheExtent - whichever is smaller.
        var sliverFillRemaining = (RenderSliverSingleBoxAdapter)slivers[1];
        const double extentOfChild = viewportHeight - firstSliverHeight;
        double remainingPaintExtent = viewportHeight - firstSliverHeight;
        double remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight;
        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: extentOfChild,
            minHeight: extentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: extentOfChild,
            cacheExtent: extentOfChild,
            visible: true);

        // Overscroll
        const double scrollOffset = 50.0;
        root.Offset = ViewportOffset.Fixed(scrollOffset);
        PumpFrame();
        remainingPaintExtent = viewportHeight - firstSliverHeight + scrollOffset;
        remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight + scrollOffset;

        // With RenderSliverFillRemaining, when you overscroll, the extent of the
        // child does not change and therefore neither does paintExtent or cacheExtent.
        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: extentOfChild,
            minHeight: extentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: extentOfChild,
            cacheExtent: extentOfChild,
            visible: true);
    }

    [Fact(DisplayName = "RenderSliverFillRemainingAndOverscroll calculates correct geometry when initially in view")]
    public void RenderSliverFillRemainingAndOverscrollCalculatesCorrectGeometryWhenInitiallyInVi()
    {
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double viewportWidth = 800.0;
        const double cacheExtent = 250.0;
        const double beginningViewportCacheExtent = viewportHeight + cacheExtent;
        const double firstSliverHeight = 400.0;
        const double sliverFillRemainingChildHeight = 100.0;

        List<RenderSliver> slivers =
        [
            new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(400.0, firstSliverHeight))),
            new RenderSliverFillRemainingAndOverscroll(child: new RenderSizedBox(new Size(
                100.0,
                sliverFillRemainingChildHeight))),
        ];

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(cacheExtent),
            children: slivers);
        Layout(root);

        RenderSliver firstVisibleSliver = slivers[0];
        ExpectSliverConstraints(
            sliver: firstVisibleSliver,
            cacheOrigin: 0.0,
            remainingPaintExtent: viewportHeight,
            remainingCacheExtent: beginningViewportCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverGeometry(
            sliver: firstVisibleSliver,
            paintExtent: firstSliverHeight,
            cacheExtent: firstSliverHeight,
            visible: true);

        // With RenderSliverFillRemainingAndOverscroll:
        // * The child has a minExtent of the remaining space of the viewportMainAxisExtent
        // or the height of the child - whichever is larger.
        // * The child has a maxExtent of the remaining space of the viewportMainAxisExtent,
        // the height of the child, or the remainingPaintExtent - whichever is larger.
        // * The sliver has a paintExtent of the child's maxExtent or the
        // remainingPaintExtent - whichever is smaller.
        // * The sliver has a cacheExtent of the child's minExtent or the
        // remainingCacheExtent - whichever is smaller.
        var sliverFillRemaining = (RenderSliverSingleBoxAdapter)slivers[1];
        const double minExtentOfChild = viewportHeight - firstSliverHeight;
        double maxExtentOfChild = viewportHeight - firstSliverHeight;
        double remainingPaintExtent = viewportHeight - firstSliverHeight;
        double remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight;
        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: maxExtentOfChild,
            minHeight: minExtentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: maxExtentOfChild,
            cacheExtent: minExtentOfChild,
            visible: true);

        // Overscroll
        const double scrollOffset = 50.0;
        root.Offset = ViewportOffset.Fixed(scrollOffset);
        PumpFrame();
        remainingPaintExtent = viewportHeight - firstSliverHeight + scrollOffset;
        remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight + scrollOffset;

        // When you overscroll, the child's maxExtent is the
        // remainingPaintExtent, since it's the higher value.
        maxExtentOfChild = remainingPaintExtent;
        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: maxExtentOfChild,
            minHeight: minExtentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: maxExtentOfChild,
            cacheExtent: minExtentOfChild,
            visible: true);
    }

    [Fact(DisplayName = "RenderSliverFillRemainingWithScrollable calculates correct geometry when initially in view")]
    public void RenderSliverFillRemainingWithScrollableCalculatesCorrectGeometryWhenInitiallyInV()
    {
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double viewportWidth = 800.0;
        const double cacheExtent = 250.0;
        const double beginningViewportCacheExtent = viewportHeight + cacheExtent;
        const double firstSliverHeight = 400.0;
        const double sliverFillRemainingChildHeight = 100.0;

        List<RenderSliver> slivers =
        [
            new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(400.0, firstSliverHeight))),
            new RenderSliverFillRemainingWithScrollable(child: new RenderSizedBox(new Size(
                100.0,
                sliverFillRemainingChildHeight))),
        ];

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(cacheExtent),
            children: slivers);
        Layout(root);

        RenderSliver firstVisibleSliver = slivers[0];
        ExpectSliverConstraints(
            sliver: firstVisibleSliver,
            cacheOrigin: 0.0,
            remainingPaintExtent: viewportHeight,
            remainingCacheExtent: beginningViewportCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverGeometry(
            sliver: firstVisibleSliver,
            paintExtent: firstSliverHeight,
            cacheExtent: firstSliverHeight,
            visible: true);

        // With RenderSliverFillRemainingWithScrollable:
        // * The child has a minExtent of the remainingPaintExtent.
        // * If not within the viewport but within the cacheExtent, the child has
        // a maxExtent of the sliver's cacheExtent. Otherwise, the child has a
        // maxExtent of the remainingPaintExtent
        // * The sliver has a paintExtent of the child's minExtent or the
        // remainingPaintExtent - whichever is smaller.
        // * The sliver has a cacheExtent of either the viewportMainAxisExtent or
        // the remainingCacheExtent - whichever is smaller.
        var sliverFillRemaining = (RenderSliverSingleBoxAdapter)slivers[1];
        double remainingPaintExtent = viewportHeight - firstSliverHeight;
        double remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight;
        double minExtentOfChild = remainingPaintExtent;
        double maxExtentOfChild = remainingPaintExtent;

        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: maxExtentOfChild,
            minHeight: minExtentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: minExtentOfChild,
            cacheExtent: remainingCacheExtent,
            visible: true);

        // Overscroll so first sliver is partially out of view.
        root.Offset = ViewportOffset.Fixed(50.0);
        PumpFrame();
        remainingPaintExtent = viewportHeight - firstSliverHeight + 50.0;
        remainingCacheExtent = beginningViewportCacheExtent - firstSliverHeight + 50.0;
        minExtentOfChild = remainingPaintExtent;
        maxExtentOfChild = remainingPaintExtent;

        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: maxExtentOfChild,
            minHeight: minExtentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: minExtentOfChild,
            cacheExtent: remainingCacheExtent,
            visible: true);

        // Overscroll so only RenderSliverFillRemainingWithScrollable is visible.
        root.Offset = ViewportOffset.Fixed(firstSliverHeight);
        PumpFrame();
        remainingPaintExtent = viewportHeight;
        remainingCacheExtent = beginningViewportCacheExtent;
        minExtentOfChild = remainingPaintExtent;
        maxExtentOfChild = remainingPaintExtent;

        ExpectSliverConstraints(
            sliver: sliverFillRemaining,
            cacheOrigin: 0.0,
            remainingPaintExtent: remainingPaintExtent,
            remainingCacheExtent: remainingCacheExtent,
            scrollOffset: 0.0);
        ExpectSliverChildConstraints(
            sliver: sliverFillRemaining,
            maxHeight: maxExtentOfChild,
            minHeight: minExtentOfChild,
            maxWidth: viewportWidth,
            minWidth: viewportWidth);
        ExpectSliverGeometry(
            sliver: sliverFillRemaining,
            paintExtent: minExtentOfChild,
            cacheExtent: viewportHeight,
            visible: true);
    }

    private static void ExpectSliverConstraints(
        RenderSliver sliver,
        double cacheOrigin,
        double remainingPaintExtent,
        double remainingCacheExtent,
        double scrollOffset)
    {
        Assert.Equal(cacheOrigin, sliver.Constraints.CacheOrigin);
        Assert.Equal(remainingPaintExtent, sliver.Constraints.RemainingPaintExtent);
        Assert.Equal(remainingCacheExtent, sliver.Constraints.RemainingCacheExtent);
        Assert.Equal(scrollOffset, sliver.Constraints.ScrollOffset);
    }

    private static void ExpectSliverGeometry(
        RenderSliver sliver,
        double paintExtent,
        double cacheExtent,
        bool visible)
    {
        Assert.Equal(paintExtent, sliver.Geometry!.PaintExtent);
        Assert.Equal(cacheExtent, sliver.Geometry!.CacheExtent);
        Assert.Equal(visible, sliver.Geometry!.Visible);
    }

    private static void ExpectSliverChildConstraints(
        RenderSliverSingleBoxAdapter sliver,
        double maxWidth,
        double maxHeight,
        double minWidth,
        double minHeight)
    {
        Assert.Equal(maxWidth, sliver.Child!.Constraints.MaxWidth);
        Assert.Equal(maxHeight, sliver.Child!.Constraints.MaxHeight);
        Assert.Equal(minWidth, sliver.Child!.Constraints.MinWidth);
        Assert.Equal(minHeight, sliver.Child!.Constraints.MinHeight);
    }
}
