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

// Dart parity source: flutter/packages/flutter/test/rendering/viewport_caching_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ViewportCachingUpstreamDartParityTests : UpstreamDartTestBase
{
    private const double Width = 800.0;

    private const double Height = 600.0;

    private static Rect RectExpandedOnAxis(double value) => Rect.FromLTRB(0.0, 0.0 - value, Width, Height + value);

    private List<RenderSliver> _children = null!;

    private void SetUp()
    {
        _children = [new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(800.0, 400.0)))];
    }

    [Fact(DisplayName = "Cache extent - null, pixels")]
    public void CacheExtentNullPixels()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            children: _children);
        Layout(renderViewport, phase: EnginePhase.FlushSemantics);
        Assert.Equal(
            RectExpandedOnAxis(RenderAbstractViewport.DefaultCacheExtent),
            InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - 0, pixels")]
    public void CacheExtent0Pixels()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(0.0),
            children: _children);
        Layout(renderViewport, phase: EnginePhase.FlushSemantics);
        Assert.Equal(
            RectExpandedOnAxis(0.0), InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - 500, pixels")]
    public void CacheExtent500Pixels()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(500.0),
            children: _children);
        Layout(renderViewport, phase: EnginePhase.FlushSemantics);
        Assert.Equal(
            RectExpandedOnAxis(500.0), InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - 0x viewport")]
    public void CacheExtent0xViewport()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Viewport(0.0),
            children: _children);

        Layout(renderViewport);
        Assert.Equal(
            RectExpandedOnAxis(0.0), InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - .5x viewport")]
    public void CacheExtent5xViewport()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Viewport(.5),
            children: _children);

        Layout(renderViewport);
        Assert.Equal(RectExpandedOnAxis(Height / 2.0),
            InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - 1x viewport")]
    public void CacheExtent1xViewport()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
            children: _children);

        Layout(renderViewport);
        Assert.Equal(
            RectExpandedOnAxis(Height), InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName = "Cache extent - 2.5x viewport")]
    public void CacheExtent25xViewport()
    {
        SetUp();
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Viewport(2.5),
            children: _children);

        Layout(renderViewport);
        Assert.Equal(RectExpandedOnAxis(Height * 2.5),
            InvokeProtected(renderViewport, "DescribeSemanticsClip", (RenderObject?)null));
    }

    [Fact(DisplayName =
        "RenderShrinkWrappingViewport describeApproximatePaintClip with infinite viewportMainAxisExtent "
        + "returns finite rect")]
    public void RenderShrinkWrappingViewportDescribeApproximatePaintClipWithInfiniteViewportMain()
    {
        SetUp();
        RenderSliver child = new CustomConstraintsRenderSliver(new SliverConstraints(
            AxisDirection: AxisDirection.Down,
            CacheOrigin: 0.0,
            CrossAxisDirection: AxisDirection.Left,
            CrossAxisExtent: 400.0,
            GrowthDirection: GrowthDirection.Forward,
            Overlap: 1.0,
            PrecedingScrollExtent: 0.0,
            RemainingPaintExtent: double.PositiveInfinity,
            RemainingCacheExtent: 0.0,
            ScrollOffset: 0.0,
            UserScrollDirection: ScrollDirection.Idle,
            ViewportMainAxisExtent: double.PositiveInfinity));

        var viewport = new RenderShrinkWrappingViewport(
            crossAxisDirection: AxisDirection.Left,
            offset: ViewportOffset.Zero(),
            children: [child]);

        Layout(viewport);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 600.0), viewport.InvokeDescribeApproximatePaintClip(child));
    }

    private sealed class CustomConstraintsRenderSliver : RenderSliver
    {
        public override SliverConstraints Constraints { get; }

        public CustomConstraintsRenderSliver(SliverConstraints constraints)
        {
            Constraints = constraints;
        }

        public override SliverGeometry? Geometry => SliverGeometry.Zero;

        protected override void PerformLayout()
        {
        }
    }
}
