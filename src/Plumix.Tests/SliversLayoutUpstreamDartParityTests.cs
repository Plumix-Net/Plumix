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

// Dart parity source: flutter/packages/flutter/test/rendering/slivers_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    private static int Layouts = 0;

    [Fact(DisplayName = "RenderViewport basic test - impact of layout")]
    public void RenderViewportBasicTestImpactOfLayout()
    {
        RenderSliverToBoxAdapter sliver = null!;
        RenderViewport viewport = null!;
        RenderBox box = null!;
        var root = new RenderLayoutWatcher(viewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            children:
            [
                sliver = new RenderSliverToBoxAdapter(child: box = new RenderSizedBox(new Size(100.0, 400.0))),
            ]));
        Assert.Equal(0, Layouts);
        Layout(root);
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 200.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));

        sliver.Child = box = new RenderSizedBox(new Size(100.0, 300.0));
        Assert.Equal(1, Layouts);
        PumpFrame();
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 150.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));

        viewport.Offset = ViewportOffset.Fixed(20.0);
        Assert.Equal(1, Layouts);
        PumpFrame();
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 130.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));

        viewport.Offset = ViewportOffset.Fixed(-20.0);
        Assert.Equal(1, Layouts);
        PumpFrame();
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 170.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));

        viewport.Anchor = 20.0 / 600.0;
        Assert.Equal(1, Layouts);
        PumpFrame();
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 190.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));

        viewport.AxisDirection = AxisDirection.Up;
        Assert.Equal(1, Layouts);
        PumpFrame();
        Assert.Equal(1, Layouts);
        Assert.Equal(new Offset(400.0, 600.0 - 190.0), box.LocalToGlobal(box.Size.Center(Offset.Zero)));
    }

    private sealed class RenderLayoutWatcher : RenderProxyBox
    {
        public RenderLayoutWatcher(RenderBox child) : base(child: child)
        {
        }

        protected override void PerformLayout()
        {
            Layouts += 1;
            base.PerformLayout();
        }
    }
}
