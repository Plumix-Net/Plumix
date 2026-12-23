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

// Dart parity source: flutter/packages/flutter/test/rendering/slivers_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingSliversUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderShrinkWrappingViewport shrinkwrap test - 1 child")]
    public void RenderShrinkWrappingViewportShrinkwrapTest1Child()
    {
        RenderBox child = null!;
        RenderBox root = new RenderPositionedBox(child: child = new RenderShrinkWrappingViewport(
            axisDirection: AxisDirection.Left,
            crossAxisDirection: AxisDirection.Down,
            offset: ViewportOffset.Fixed(200.0),
            children: [new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(400.0, 100.0)))]));
        Layout(root);

        Assert.Equal(800.0, root.Size.Width);
        Assert.Equal(600.0, root.Size.Height);
        Assert.Equal(400.0, child.Size.Width);
        Assert.Equal(600.0, child.Size.Height);
    }

    [Fact(DisplayName = "RenderShrinkWrappingViewport shrinkwrap test - 2 children")]
    public void RenderShrinkWrappingViewportShrinkwrapTest2Children()
    {
        RenderBox child = null!;
        RenderBox root = new RenderPositionedBox(child: child = new RenderShrinkWrappingViewport(
            axisDirection: AxisDirection.Right,
            crossAxisDirection: AxisDirection.Down,
            offset: ViewportOffset.Fixed(200.0),
            children:
            [
                new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(300.0, 100.0))),
                new RenderSliverToBoxAdapter(child: new RenderSizedBox(new Size(150.0, 100.0))),
            ]));
        Layout(root);

        Assert.Equal(800.0, root.Size.Width);
        Assert.Equal(600.0, root.Size.Height);
        Assert.Equal(450.0, child.Size.Width);
        Assert.Equal(600.0, child.Size.Height);
    }

    [Fact(DisplayName = "SliverLayoutDimensions has correct hashCode")]
    public void SliverLayoutDimensionsHasCorrectHashCode()
    {
        var dimensions = new SliverLayoutDimensions(
            ScrollOffset: 1.0,
            PrecedingScrollExtent: 2.0,
            ViewportMainAxisExtent: 3.0,
            CrossAxisExtent: 4.0);
        var same = new SliverLayoutDimensions(
            ScrollOffset: 1.0,
            PrecedingScrollExtent: 2.0,
            ViewportMainAxisExtent: 3.0,
            CrossAxisExtent: 4.0);
        Assert.Equal(same.GetHashCode(), dimensions.GetHashCode());
        Assert.NotEqual((same with { CrossAxisExtent = 5.0 }).GetHashCode(), dimensions.GetHashCode());
    }
}
