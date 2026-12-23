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

// Dart parity source: flutter/packages/flutter/test/rendering/repaint_boundary_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RepaintBoundaryUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Framework allows a non-repaint boundary to create own layer")]
    public void FrameworkAllowsANonRepaintBoundaryToCreateOwnLayer()
    {
        var compositedBox = new TestCompositedBox();
        var opacity = new RenderOpacity(child: compositedBox);
        Layout(opacity, phase: EnginePhase.FlushSemantics);
        Assert.IsAssignableFrom<OpacityLayer>(compositedBox.DebugLayer);
    }

    private sealed class TestCompositedBox : RenderBox
    {
        public override bool IsRepaintBoundary => false;

        protected override void PerformLayout()
        {
            Size = Constraints.Smallest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            Layer = new OpacityLayer(alpha: 50);
        }
    }
}
