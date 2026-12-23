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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_physics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollPhysicsUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kBlueColor = new Color(0xFF0000FF);

    private BouncingScrollPhysics _physicsUnderTest = null!;

    private void BouncingScrollPhysicsTestSetUp()
    {
        _physicsUnderTest = new BouncingScrollPhysics();
    }

    [Fact(DisplayName = "BouncingScrollPhysics test overscroll a small list and a big list works the same way")]
    public void OverscrollASmallListAndABigListWorksTheSameWay()
    {
        BouncingScrollPhysicsTestSetUp();
        IScrollMetrics smallListOverscrolledPosition = new FixedScrollMetrics(
            minScrollExtent: 0.0,
            maxScrollExtent: 10.0,
            pixels: -20.0,
            viewportDimension: 100.0,
            axisDirection: AxisDirection.Down,
            devicePixelRatio: 3.0);

        IScrollMetrics bigListOverscrolledPosition = new FixedScrollMetrics(
            minScrollExtent: 0.0,
            maxScrollExtent: 1000.0,
            pixels: -20.0,
            viewportDimension: 100.0,
            axisDirection: AxisDirection.Down,
            devicePixelRatio: 3.0);

        double smallListOverscrollApplied = _physicsUnderTest.ApplyPhysicsToUserOffset(
            smallListOverscrolledPosition,
            10.0);

        double bigListOverscrollApplied = _physicsUnderTest.ApplyPhysicsToUserOffset(
            bigListOverscrolledPosition,
            10.0);

        Assert.Equal(bigListOverscrollApplied, smallListOverscrollApplied);

        Assert.True(smallListOverscrollApplied > 1.0);
        Assert.True(smallListOverscrollApplied < 20.0);
    }

    [Fact(DisplayName = "PageScrollPhysics work with NestedScrollView")]
    public void PageScrollPhysicsWorkWithNestedScrollView()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for: https://github.com/flutter/flutter/issues/47850
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NestedScrollView(
                physics: new PageScrollPhysics(),
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverToBoxAdapter(child: new Container(height: 300.0, color: _kBlueColor)),
                ],
                body: ListView.Builder(itemBuilder: (context, index) => new Text($"Index {index}"), itemCount: 100))));
        tester.Fling(Find.Text("Index 2"), new Offset(0.0, -300.0), 10000.0);
    }
}
