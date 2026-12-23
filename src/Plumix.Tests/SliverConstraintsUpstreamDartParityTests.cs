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

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_constraints_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverConstraintsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "precedingScrollExtent is reported as infinity for Sliver of unknown size")]
    public void PrecedingScrollExtentIsReportedAsInfinityForSliverOfUnknownSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(width: double.PositiveInfinity, height: 150.0)),
                    new SliverToBoxAdapter(child: new SizedBox(width: double.PositiveInfinity, height: 150.0)),
                    SliverList.Builder(itemBuilder: (context, index) =>
                    {
                        if (index < 100)
                        {
                            return new SizedBox(width: double.PositiveInfinity, height: 150.0);
                        }
                        else
                        {
                            return null;
                        }
                    }),
                    new SliverToBoxAdapter(
                        key: new ValueKey<string>("final_sliver"),
                        child: new SizedBox(width: double.PositiveInfinity, height: 150.0)),
                ])));

        // The last Sliver comes after a SliverList that has many more items than
        // can fit in the viewport, and the SliverList doesn't report a child count,
        // so the SliverList leads to an infinite precedingScrollExtent.
        RenderViewport renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        RenderSliver lastRenderSliver = renderViewport.LastChild!;
        Assert.Equal(double.PositiveInfinity, lastRenderSliver.Constraints.PrecedingScrollExtent);
    }
}
