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

// Dart parity source: flutter/packages/flutter/test/rendering/proxy_sliver_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ProxySliverUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderSliverOpacity does not composite if it is transparent")]
    public void RenderSliverOpacityDoesNotCompositeIfItIsTransparent()
    {
        var renderSliverOpacity = new RenderSliverOpacity(
            opacity: 0.0,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverOpacity]);

        Layout(root, phase: EnginePhase.Composite);
        Assert.False(renderSliverOpacity.NeedsCompositing);
    }

    [Fact(DisplayName = "RenderSliverOpacity does composite if it is opaque")]
    public void RenderSliverOpacityDoesCompositeIfItIsOpaque()
    {
        var renderSliverOpacity =
            new RenderSliverOpacity(sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(
            1.0,
            1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverOpacity]);

        Layout(root, phase: EnginePhase.Composite);
        Assert.True(renderSliverOpacity.NeedsCompositing);
    }

    [DebugOnlyFact(DisplayName = "RenderSliverOpacity reuses its layer")]
    public void RenderSliverOpacityReusesItsLayer()
    {
        var renderSliverOpacity = new RenderSliverOpacity(
            opacity: 0.5,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverOpacity]);

        Assert.Null(renderSliverOpacity.DebugLayer);
        Layout(root, phase: EnginePhase.Paint, constraints: BoxConstraints.Tight(new Size(10.0, 10.0)));
        ContainerLayer layer = (ContainerLayer)renderSliverOpacity.DebugLayer!;
        Assert.NotNull(layer);

        // Mark for repaint otherwise pumpFrame is a noop.
        renderSliverOpacity.MarkNeedsPaint();
        Assert.True(renderSliverOpacity.DebugNeedsPaint);
        PumpFrame(phase: EnginePhase.Paint);
        Assert.False(renderSliverOpacity.DebugNeedsPaint);
        Assert.Same(layer, renderSliverOpacity.DebugLayer);
    }

    [Fact(DisplayName = "RenderSliverAnimatedOpacity does not composite if it is transparent")]
    public void RenderSliverAnimatedOpacityDoesNotCompositeIfItIsTransparent()
    {
        AnimationController opacityAnimation = new AnimationController(vsync: new TestVSync());
        opacityAnimation.SetValue(0.0);

        var renderSliverAnimatedOpacity = new RenderSliverAnimatedOpacity(
            opacity: opacityAnimation,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverAnimatedOpacity]);

        Layout(root, phase: EnginePhase.Composite);
        Assert.False(renderSliverAnimatedOpacity.NeedsCompositing);
    }

    [Fact(DisplayName = "RenderSliverAnimatedOpacity does composite if it is partially opaque")]
    public void RenderSliverAnimatedOpacityDoesCompositeIfItIsPartiallyOpaque()
    {
        AnimationController opacityAnimation = new AnimationController(vsync: new TestVSync());
        opacityAnimation.SetValue(0.5);

        var renderSliverAnimatedOpacity = new RenderSliverAnimatedOpacity(
            opacity: opacityAnimation,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverAnimatedOpacity]);

        Layout(root, phase: EnginePhase.Composite);
        Assert.True(renderSliverAnimatedOpacity.NeedsCompositing);
    }

    [Fact(DisplayName = "RenderSliverAnimatedOpacity does composite if it is opaque")]
    public void RenderSliverAnimatedOpacityDoesCompositeIfItIsOpaque()
    {
        AnimationController opacityAnimation = new AnimationController(vsync: new TestVSync());
        opacityAnimation.SetValue(1.0);

        var renderSliverAnimatedOpacity = new RenderSliverAnimatedOpacity(
            opacity: opacityAnimation,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverAnimatedOpacity]);

        Layout(root, phase: EnginePhase.Composite);
        Assert.True(renderSliverAnimatedOpacity.NeedsCompositing);
    }

    [DebugOnlyFact(DisplayName = "RenderSliverAnimatedOpacity reuses its layer")]
    public void RenderSliverAnimatedOpacityReusesItsLayer()
    {
        AnimationController opacityAnimation = new AnimationController(vsync: new TestVSync());
        opacityAnimation.SetValue(0.5);
        // must not be 0 or 1.0. Otherwise, it won't create a layer
        var renderSliverAnimatedOpacity = new RenderSliverAnimatedOpacity(
            opacity: opacityAnimation,
            sliver: new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(1.0, 1.0))));

        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            scrollCacheExtent: ScrollCacheExtent.Pixels(250.0),
            children: [renderSliverAnimatedOpacity]);

        Assert.Null(renderSliverAnimatedOpacity.DebugLayer);
        Layout(root, phase: EnginePhase.Paint, constraints: BoxConstraints.Tight(new Size(10.0, 10.0)));
        ContainerLayer layer = (ContainerLayer)renderSliverAnimatedOpacity.DebugLayer!;
        Assert.NotNull(layer);

        // Mark for repaint otherwise pumpFrame is a noop.
        renderSliverAnimatedOpacity.MarkNeedsPaint();
        Assert.True(renderSliverAnimatedOpacity.DebugNeedsPaint);
        PumpFrame(phase: EnginePhase.Paint);
        Assert.False(renderSliverAnimatedOpacity.DebugNeedsPaint);
        Assert.Same(layer, renderSliverAnimatedOpacity.DebugLayer);
    }
}
