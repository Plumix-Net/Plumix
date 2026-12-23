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

// Dart parity source: flutter/packages/flutter/test/widgets/shrink_wrapping_viewport_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShrinkWrappingViewportUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ShrinkWrappingViewport respects clipBehavior")]
    public void ShrinkWrappingViewportRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(ShrinkWrappingViewport child)
        {
            return new Directionality(textDirection: TextDirection.Ltr, child: child);
        }

        var offset1 = ViewportOffset.Zero();

        tester.PumpWidget(Build(new ShrinkWrappingViewport(
            offset: offset1,
            slivers: [new SliverToBoxAdapter(child: new Container(height: 2000.0))])));

        // 1st, check that the render object has received the default clip behavior.
        RenderShrinkWrappingViewport renderObject =
            tester.AllRenderObjects.OfType<RenderShrinkWrappingViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        // 2nd, check that the painting context has received the default clip behavior.
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        var offset2 = ViewportOffset.Zero();

        // 3rd, pump a new widget to check that the render object can update its clip behavior.
        tester.PumpWidget(Build(new ShrinkWrappingViewport(
            offset: offset2,
            slivers: [new SliverToBoxAdapter(child: new Container(height: 2000.0))],
            clipBehavior: Clip.AntiAlias)));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);

        // 4th, check that a non-default clip behavior can be sent to the painting context.
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.AntiAlias, context.ClipBehavior);
    }

    [Fact(DisplayName = "ShrinkWrappingViewport does not crash at zero area")]
    public void ShrinkWrappingViewportDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var offset = ViewportOffset.Fixed(5.0);
        tester.PumpWidget(
            new TestWidgetsApp(home: new Center(child: new ShrinkWrappingViewport(offset: offset, slivers: []))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ShrinkWrappingViewport>()));
    }
}
