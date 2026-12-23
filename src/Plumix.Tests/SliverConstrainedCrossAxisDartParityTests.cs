using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_constrained_cross_axis_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverConstrainedCrossAxisDartParityTests
{
    private const double VIEWPORT_HEIGHT = 500.0;

    private const double VIEWPORT_WIDTH = 300.0;

    [Fact(DisplayName = "SliverConstrainedCrossAxis basic test")]
    public void SliverConstrainedCrossAxisBasicTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 50.0));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(100.0, box.Size.Height);
        Assert.Equal(50.0, box.Size.Width);

        RenderSliver sliver = tester.RenderObject<RenderSliver>(Find.ByType<SliverToBoxAdapter>());
        Assert.Equal(100.0, sliver.Geometry!.PaintExtent);
    }

    [Fact(DisplayName = "SliverConstrainedCrossAxis updates correctly")]
    public void SliverConstrainedCrossAxisUpdatesCorrectly()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 50.0));

        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(100.0, box1.Size.Height);
        Assert.Equal(50.0, box1.Size.Width);

        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 80.0));

        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(100.0, box2.Size.Height);
        Assert.Equal(80.0, box2.Size.Width);
    }

    [Fact(DisplayName = "SliverConstrainedCrossAxis uses parent extent if maxExtent is greater")]
    public void SliverConstrainedCrossAxisUsesParentExtentIfMaxExtentIsGreater()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 400.0));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(100.0, box.Size.Height);
        Assert.Equal(VIEWPORT_WIDTH, box.Size.Width);
    }

    [Fact(DisplayName = "SliverConstrainedCrossAxis constrains the height when direction is horizontal")]
    public void SliverConstrainedCrossAxisConstrainsTheHeightWhenDirectionIsHorizontal()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 50.0, scrollDirection: Axis.Horizontal));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(50.0, box.Size.Height);
    }

    [Fact(DisplayName = "SliverConstrainedCrossAxis sets its own flex to 0")]
    public void SliverConstrainedCrossAxisSetsItsOwnFlexTo0()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverConstrainedCrossAxis(maxExtent: 50.0));

        RenderSliver sliver = tester.RenderObject<RenderSliver>(Find.ByType<SliverConstrainedCrossAxis>());
        Assert.Equal(0, ((SliverPhysicalParentData)sliver.parentData!).CrossAxisFlex);
    }

    private static Widget BuildSliverConstrainedCrossAxis(double maxExtent, Axis scrollDirection = Axis.Vertical)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: VIEWPORT_WIDTH,
                height: VIEWPORT_HEIGHT,
                child: new CustomScrollView(
                    scrollDirection: scrollDirection,
                    slivers:
                    [
                        new SliverConstrainedCrossAxis(
                            maxExtent: maxExtent,
                            sliver: new SliverToBoxAdapter(
                                child: scrollDirection == Axis.Vertical
                                    ? new Container(height: 100.0)
                                    : new Container(width: 100.0))),
                    ]))));
    }
}
