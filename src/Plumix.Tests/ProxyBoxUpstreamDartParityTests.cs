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

// Dart parity source: flutter/packages/flutter/test/rendering/proxy_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ProxyBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderRepaintBoundary can capture images of itself")]
    public void RenderRepaintBoundaryCanCaptureImagesOfItself()
    {
        var boundary = new RenderRepaintBoundary();
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(100.0, 200.0)));
        PumpFrame(phase: EnginePhase.Composite);
        RasterImage image = Await(boundary.ToImage());
        Assert.Equal(100, image.Width);
        Assert.Equal(200, image.Height);

        // Now with pixel ratio set to something other than 1.0.
        boundary = new RenderRepaintBoundary();
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(100.0, 200.0)));
        PumpFrame(phase: EnginePhase.Composite);
        image = Await(boundary.ToImage(pixelRatio: 2.0));
        Assert.Equal(200, image.Width);
        Assert.Equal(400, image.Height);

        // Try building one with two child layers and make sure it renders them both.
        boundary = new RenderRepaintBoundary();
        var stack = new RenderStack();
        stack.Alignment = Alignment.TopLeft;
        var blackBox = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xff000000)),
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(Size.Square(20.0))));
        stack.Add(new RenderOpacity() { Opacity = 0.5, Child = blackBox });
        var whiteBox = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xffffffff)),
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(Size.Square(10.0))));
        var positioned = new RenderPositionedBox(
            widthFactor: 2.0,
            heightFactor: 2.0,
            alignment: Alignment.TopRight,
            child: whiteBox);
        stack.Add(positioned);
        boundary.Child = stack;
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(20.0, 20.0)));
        PumpFrame(phase: EnginePhase.Composite);
        image = Await(boundary.ToImage());
        Assert.Equal(20, image.Width);
        Assert.Equal(20, image.Height);
        ByteData data = Await(image.ToByteData())!;

        uint GetPixel(int x, int y) => data.GetUint32((x + y * image.Width) * 4);

        Assert.Equal(20 * 20 * 4, data.LengthInBytes);
        Assert.Equal(0x00000080u, GetPixel(0, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 0));

        var layer = (OffsetLayer)boundary.DebugLayer!;

        image = Await(layer.ToImage(Offset.Zero & new Size(20.0, 20.0)));
        Assert.Equal(20, image.Width);
        Assert.Equal(20, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000080u, GetPixel(0, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 0));

        // non-zero offsets.
        image = Await(layer.ToImage(new Offset(-10.0, -10.0) & new Size(30.0, 30.0)));
        Assert.Equal(30, image.Width);
        Assert.Equal(30, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000000u, GetPixel(0, 0));
        Assert.Equal(0x00000080u, GetPixel(10, 10));
        Assert.Equal(0x00000000u, GetPixel(image.Width - 1, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 10));

        // offset combined with a custom pixel ratio.
        image = Await(layer.ToImage(new Offset(-10.0, -10.0) & new Size(30.0, 30.0), pixelRatio: 2.0));
        Assert.Equal(60, image.Width);
        Assert.Equal(60, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000000u, GetPixel(0, 0));
        Assert.Equal(0x00000080u, GetPixel(20, 20));
        Assert.Equal(0x00000000u, GetPixel(image.Width - 1, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 20));
    }

    [Fact(DisplayName = "RenderRepaintBoundary can capture images of itself synchronously")]
    public void RenderRepaintBoundaryCanCaptureImagesOfItselfSynchronously()
    {
        var boundary = new RenderRepaintBoundary();
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(100.0, 200.0)));
        PumpFrame(phase: EnginePhase.Composite);
        RasterImage image = boundary.ToImageSync();
        Assert.Equal(100, image.Width);
        Assert.Equal(200, image.Height);

        // Now with pixel ratio set to something other than 1.0.
        boundary = new RenderRepaintBoundary();
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(100.0, 200.0)));
        PumpFrame(phase: EnginePhase.Composite);
        image = boundary.ToImageSync(pixelRatio: 2.0);
        Assert.Equal(200, image.Width);
        Assert.Equal(400, image.Height);

        // Try building one with two child layers and make sure it renders them both.
        boundary = new RenderRepaintBoundary();
        var stack = new RenderStack();
        stack.Alignment = Alignment.TopLeft;
        var blackBox = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xff000000)),
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(Size.Square(20.0))));
        stack.Add(new RenderOpacity() { Opacity = 0.5, Child = blackBox });
        var whiteBox = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xffffffff)),
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(Size.Square(10.0))));
        var positioned = new RenderPositionedBox(
            widthFactor: 2.0,
            heightFactor: 2.0,
            alignment: Alignment.TopRight,
            child: whiteBox);
        stack.Add(positioned);
        boundary.Child = stack;
        Layout(boundary, constraints: BoxConstraints.Tight(new Size(20.0, 20.0)));
        PumpFrame(phase: EnginePhase.Composite);
        image = boundary.ToImageSync();
        Assert.Equal(20, image.Width);
        Assert.Equal(20, image.Height);
        ByteData data = Await(image.ToByteData())!;

        uint GetPixel(int x, int y) => data.GetUint32((x + y * image.Width) * 4);

        Assert.Equal(20 * 20 * 4, data.LengthInBytes);
        Assert.Equal(0x00000080u, GetPixel(0, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 0));

        var layer = (OffsetLayer)boundary.DebugLayer!;

        image = layer.ToImageSync(Offset.Zero & new Size(20.0, 20.0));
        Assert.Equal(20, image.Width);
        Assert.Equal(20, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000080u, GetPixel(0, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 0));

        // non-zero offsets.
        image = layer.ToImageSync(new Offset(-10.0, -10.0) & new Size(30.0, 30.0));
        Assert.Equal(30, image.Width);
        Assert.Equal(30, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000000u, GetPixel(0, 0));
        Assert.Equal(0x00000080u, GetPixel(10, 10));
        Assert.Equal(0x00000000u, GetPixel(image.Width - 1, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 10));

        // offset combined with a custom pixel ratio.
        image = layer.ToImageSync(new Offset(-10.0, -10.0) & new Size(30.0, 30.0), pixelRatio: 2.0);
        Assert.Equal(60, image.Width);
        Assert.Equal(60, image.Height);
        data = Await(image.ToByteData())!;
        Assert.Equal(0x00000000u, GetPixel(0, 0));
        Assert.Equal(0x00000080u, GetPixel(20, 20));
        Assert.Equal(0x00000000u, GetPixel(image.Width - 1, 0));
        Assert.Equal(0xffffffffu, GetPixel(image.Width - 1, 20));
    }

    [Fact(DisplayName = "RenderAnimatedOpacity does composite if it is partially opaque")]
    public void RenderAnimatedOpacityDoesCompositeIfItIsPartiallyOpaque()
    {
        AnimationController opacityAnimation = new AnimationController(vsync: new TestVSync());
        opacityAnimation.SetValue(0.5);

        var renderAnimatedOpacity = new RenderAnimatedOpacity(
            opacity: opacityAnimation,
            child: new RenderSizedBox(new Size(1.0, 1.0)));

        Layout(renderAnimatedOpacity, phase: EnginePhase.Composite);
        Assert.True(renderAnimatedOpacity.NeedsCompositing);
    }

    [DebugOnlyFact(DisplayName = "RenderObject can become a repaint boundary")]
    public void RenderObjectCanBecomeARepaintBoundary()
    {
        var childBox = new ConditionalRepaintBoundary();
        var renderBox = new ConditionalRepaintBoundary(child: childBox);

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);

        renderBox.RepaintBoundary = true;
        renderBox.MarkNeedsCompositingBitsUpdate();
        renderBox.MarkNeedsCompositedLayerUpdate();

        PumpFrame(phase: EnginePhase.Composite);

        // The first time the render object becomes a repaint boundary
        // we must repaint from the parent to allow the layer to be
        // created.
        Assert.Equal(2, childBox.PaintCount);
        Assert.Equal(2, renderBox.PaintCount);
        Assert.IsAssignableFrom<OffsetLayer>(renderBox.DebugLayer);

        renderBox.MarkNeedsCompositedLayerUpdate();
        Assert.False(renderBox.DebugNeedsPaint);
        Assert.True(renderBox.DebugNeedsCompositedLayerUpdate);

        PumpFrame(phase: EnginePhase.Composite);

        // The second time the layer exists and we can skip paint.
        Assert.Equal(2, childBox.PaintCount);
        Assert.Equal(2, renderBox.PaintCount);
        Assert.IsAssignableFrom<OffsetLayer>(renderBox.DebugLayer);

        renderBox.RepaintBoundary = false;
        renderBox.MarkNeedsCompositingBitsUpdate();

        PumpFrame(phase: EnginePhase.Composite);

        // Once it stops being a repaint boundary we must repaint to
        // remove the layer. its required that the render object
        // perform this action in paint.
        Assert.Equal(3, childBox.PaintCount);
        Assert.Equal(3, renderBox.PaintCount);
        Assert.Null(renderBox.DebugLayer);

        // When the render object is not a repaint boundary, calling
        // markNeedsLayerPropertyUpdate is the same as calling
        // markNeedsPaint.
        renderBox.MarkNeedsCompositedLayerUpdate();
        Assert.True(renderBox.DebugNeedsPaint);
        Assert.True(renderBox.DebugNeedsCompositedLayerUpdate);
    }

    [DebugOnlyFact(DisplayName =
        "RenderObject with repaint boundary asserts when a composited layer is replaced during layer property update")]
    public void RenderObjectWithRepaintBoundaryAssertsWhenACompositedLayerIsReplacedDuringLayerP()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);

        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => new TestOffsetLayerA();

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);

        renderBox.MarkNeedsCompositedLayerUpdate();

        PumpFrame(phase: EnginePhase.Composite, onErrors: ExpectAssertionError);
    }

    [DebugOnlyFact(DisplayName =
        "RenderObject with repaint boundary asserts when a composited layer is replaced during painting")]
    public void RenderObjectWithRepaintBoundaryAssertsWhenACompositedLayerIsReplacedDuringPainti()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);

        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => new TestOffsetLayerA();

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);
        renderBox.MarkNeedsPaint();

        PumpFrame(phase: EnginePhase.Composite, onErrors: ExpectAssertionError);
    }

    [DebugOnlyFact(DisplayName =
        "RenderObject with repaint boundary asserts when a composited layer tries to update its own offset")]
    public void RenderObjectWithRepaintBoundaryAssertsWhenACompositedLayerTriesToUpdateItsOwnOff()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);

        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => DartMatchers.Also(
            (oldLayer ?? new TestOffsetLayerA()),
            it =>
            {
                it.Offset = new Offset(2133.0, 4422.0);
            });

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);
        renderBox.MarkNeedsPaint();

        PumpFrame(phase: EnginePhase.Composite, onErrors: ExpectAssertionError);
    }

    [Fact(DisplayName =
        "RenderObject markNeedsPaint while repaint boundary, and then updated to no longer be a repaint "
        + "boundary with calling markNeedsCompositingBitsUpdate 1")]
    public void RenderObjectMarkNeedsPaintWhileRepaintBoundaryAndThenUpdatedToNoLongerBeARepaint()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);
        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => oldLayer ?? new TestOffsetLayerA();

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);

        childBox.MarkNeedsPaint();
        childBox.RepaintBoundary = false;
        childBox.MarkNeedsCompositingBitsUpdate();

        PumpFrame(phase: EnginePhase.Composite);
    }

    [Fact(DisplayName =
        "RenderObject markNeedsPaint while repaint boundary, and then updated to no longer be a repaint "
        + "boundary with calling markNeedsCompositingBitsUpdate 2")]
    public void RenderObjectMarkNeedsPaintWhileRepaintBoundaryAndThenUpdatedToNoLongerBeARepaint2()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);
        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => oldLayer ?? new TestOffsetLayerA();

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);

        childBox.RepaintBoundary = false;
        childBox.MarkNeedsCompositingBitsUpdate();
        childBox.MarkNeedsPaint();

        PumpFrame(phase: EnginePhase.Composite);
    }

    [Fact(DisplayName =
        "RenderObject markNeedsPaint while repaint boundary, and then updated to no longer be a repaint "
        + "boundary with calling markNeedsCompositingBitsUpdate 3")]
    public void RenderObjectMarkNeedsPaintWhileRepaintBoundaryAndThenUpdatedToNoLongerBeARepaint3()
    {
        var childBox = new ConditionalRepaintBoundary(isRepaintBoundary: true);
        var renderBox = new ConditionalRepaintBoundary(child: childBox);
        // Ignore old layer.
        childBox.OffsetLayerFactory = oldLayer => oldLayer ?? new TestOffsetLayerA();

        Layout(renderBox, phase: EnginePhase.Composite);

        Assert.Equal(1, childBox.PaintCount);
        Assert.Equal(1, renderBox.PaintCount);

        childBox.RepaintBoundary = false;
        childBox.MarkNeedsCompositedLayerUpdate();
        childBox.MarkNeedsCompositingBitsUpdate();

        PumpFrame(phase: EnginePhase.Composite);
    }

    [Fact(DisplayName = "AnimatedOpacity sets paint matrix to zero when alpha == 0")]
    public void AnimatedOpacitySetsPaintMatrixToZeroWhenAlpha0()
    {
        RenderBox box = new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(width: 20.0));
        var opacityAnimation = new AnimationController(value: 1.0, vsync: new TestVSync());
        var opacity = new RenderAnimatedOpacity(opacity: opacityAnimation, child: box);

        // Make it listen to the animation.
        opacity.Attach(new PipelineOwner());

        Assert.True(opacity.PaintsChild(box));

        opacityAnimation.SetValue(0.0);

        Assert.False(opacity.PaintsChild(box));
    }

    [Fact(DisplayName = "AnimatedOpacity sets paint matrix to zero when alpha == 0 (sliver)")]
    public void AnimatedOpacitySetsPaintMatrixToZeroWhenAlpha0Sliver()
    {
        RenderSliver sliver =
            new RenderSliverToBoxAdapter(child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
            width: 20.0)));
        var opacityAnimation = new AnimationController(value: 1.0, vsync: new TestVSync());
        var opacity = new RenderSliverAnimatedOpacity(opacity: opacityAnimation, sliver: sliver);

        // Make it listen to the animation.
        opacity.Attach(new PipelineOwner());

        Assert.True(opacity.PaintsChild(sliver));

        opacityAnimation.SetValue(0.0);

        Assert.False(opacity.PaintsChild(sliver));
    }

    private sealed class ConditionalRepaintBoundary : RenderProxyBox
    {
        public bool RepaintBoundary { get; set; }

        public override bool IsRepaintBoundary => RepaintBoundary;

        public Func<OffsetLayer?, OffsetLayer>? OffsetLayerFactory { get; set; }

        public int PaintCount { get; set; } = 0;

        public ConditionalRepaintBoundary(bool isRepaintBoundary = false, RenderBox? child = null) : base(child)
        {
            RepaintBoundary = isRepaintBoundary;
        }

        public override OffsetLayer UpdateCompositedLayer(OffsetLayer? oldLayer)
        {
            return OffsetLayerFactory?.Invoke(oldLayer) ?? base.UpdateCompositedLayer(oldLayer: oldLayer);
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            PaintCount += 1;
            base.Paint(context, offset);
        }
    }

    private sealed class TestOffsetLayerA : OffsetLayer
    {
    }

    // Dart mixins: RenderObjectWithChildMixin, RenderProxyBoxMixin
    private static void ExpectAssertionError()
    {
        FlutterErrorDetails errorDetails = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails()!;
        bool asserted = errorDetails.ToString().Contains("Failed assertion");
        if (!asserted)
        {
            FlutterError.ReportError(errorDetails);
        }
    }
}
