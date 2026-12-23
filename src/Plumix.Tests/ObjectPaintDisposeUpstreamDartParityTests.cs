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

// Dart parity source: flutter/packages/flutter/test/rendering/object_paint_dispose_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ObjectPaintDisposeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Tracks picture layers accurately when painting is interleaved with a pushLayer")]
    public void TracksPictureLayersAccuratelyWhenPaintingIsInterleavedWithAPushLayer()
    {
        using FrameworkDartTester tester = CreateTester();
        // Creates a RenderObject that will paint into multiple picture layers.
        // Asserts that both layers get a handle, and that all layers get correctly
        // released.
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new RepaintBoundary(child: new CustomPaint(
            key: key,
            painter: new SimplePainter(),
            foregroundPainter: new SimplePainter(),
            child: new RepaintBoundary(child: new Placeholder()))));

        List<Layer> layers = ((ContainerLayer)tester.RenderView.DebugLayer!).DepthFirstIterateChildren();

        RenderObject renderObject = key.CurrentContext!.FindRenderObject()!;

        foreach (var layer in layers)
        {
            Assert.False(layer.DebugDisposed);
        }

        tester.PumpWidget(new SizedBox());

        foreach (var layer in layers)
        {
            Assert.True(layer.DebugDisposed);
        }
        Assert.True(renderObject.DebugDisposed);
    }

    private sealed class SimplePainter : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
            canvas.DrawPaint(new Paint());
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
