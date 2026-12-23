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

// Dart parity source: flutter/packages/flutter/test/rendering/independent_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IndependentLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly ViewConfiguration _testConfiguration =
        new ViewConfiguration(logicalConstraints: BoxConstraints.Tight(new Size(
        800.0,
        600.0)));

    [Fact(DisplayName = "onscreen layout does not affect offscreen")]
    public void OnscreenLayoutDoesNotAffectOffscreen()
    {
        var onscreen = new TestLayout();
        var offscreen = new TestLayout();
        Assert.False(onscreen.Child.HasSize);
        Assert.False(onscreen.Painted);
        Assert.False(offscreen.Child.HasSize);
        Assert.False(offscreen.Painted);
        // Attach the offscreen to a custom render view and owner
        var renderView = new RenderView(
            configuration: _testConfiguration,
            view: TestRenderingFlutterBinding.Instance.View);
        var pipelineOwner = new PipelineOwner();
        renderView.Attach(pipelineOwner);
        renderView.Child = offscreen.Root;
        renderView.PrepareInitialFrame();
        pipelineOwner.RequestVisualUpdate();
        // Lay out the onscreen in the default binding
        Layout(onscreen.Root, phase: EnginePhase.Paint);
        Assert.True(onscreen.Child.HasSize);
        Assert.True(onscreen.Painted);
        Assert.Equal(new Size(800.0, 10.0), onscreen.Child.Size);
        // Make sure the offscreen didn't get laid out
        Assert.False(offscreen.Child.HasSize);
        Assert.False(offscreen.Painted);
        // Now lay out the offscreen
        pipelineOwner.FlushLayout();
        Assert.True(offscreen.Child.HasSize);
        Assert.False(offscreen.Painted);
        pipelineOwner.FlushCompositingBits();
        pipelineOwner.FlushPaint();
        Assert.True(offscreen.Painted);
    }

    [Fact(DisplayName = "offscreen layout does not affect onscreen")]
    public void OffscreenLayoutDoesNotAffectOnscreen()
    {
        var onscreen = new TestLayout();
        var offscreen = new TestLayout();
        Assert.False(onscreen.Child.HasSize);
        Assert.False(onscreen.Painted);
        Assert.False(offscreen.Child.HasSize);
        Assert.False(offscreen.Painted);
        // Attach the offscreen to a custom render view and owner
        var renderView = new RenderView(
            configuration: _testConfiguration,
            view: TestRenderingFlutterBinding.Instance.View);
        var pipelineOwner = new PipelineOwner();
        renderView.Attach(pipelineOwner);
        renderView.Child = offscreen.Root;
        renderView.PrepareInitialFrame();
        pipelineOwner.RequestVisualUpdate();
        // Lay out the offscreen
        pipelineOwner.FlushLayout();
        Assert.True(offscreen.Child.HasSize);
        Assert.False(offscreen.Painted);
        pipelineOwner.FlushCompositingBits();
        pipelineOwner.FlushPaint();
        Assert.True(offscreen.Painted);
        // Make sure the onscreen didn't get laid out
        Assert.False(onscreen.Child.HasSize);
        Assert.False(onscreen.Painted);
        // Now lay out the onscreen in the default binding
        Layout(onscreen.Root, phase: EnginePhase.Paint);
        Assert.True(onscreen.Child.HasSize);
        Assert.True(onscreen.Painted);
        Assert.Equal(new Size(800.0, 10.0), onscreen.Child.Size);
    }

    private sealed class TestLayout
    {
        public RenderBox Root { get; set; } = null!;

        public RenderBox Child { get; set; } = null!;

        public bool Painted { get; set; } = false;

        public TestLayout()
        {
            // incoming constraints are tight 800x600
            Root = new RenderPositionedBox(child: new RenderConstrainedBox(
                additionalConstraints: BoxConstraints.TightFor(width: 800.0),
                child: new RenderCustomPaint(
                    painter: new TestCallbackPainter(onPaint: () => Painted = true),
                    child: Child = new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
                        height: 10.0,
                        width: 10.0)))));
        }
    }
}
