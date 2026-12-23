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

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_list_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverListUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SliverList.builder respects semanticIndexOffset")]
    public void SliverListBuilderRespectsSemanticIndexOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverListBuilder(semanticIndexOffset: 5));

        IndexedSemantics SemanticsForTile(int i)
        {
            return tester.Widget<IndexedSemantics>(
                Find.Ancestor(of: Find.Text($"Tile {i}"), matching: Find.ByType<IndexedSemantics>()).First);
        }

        IndexedSemantics s0 = SemanticsForTile(0);
        IndexedSemantics s1 = SemanticsForTile(1);
        IndexedSemantics s2 = SemanticsForTile(2);

        Assert.Equal(5, s0.Index);
        Assert.Equal(6, s1.Index);
        Assert.Equal(7, s2.Index);
    }

    private static Widget BuildSliverListBuilder(
        ScrollController? controller = null,
        int itemCount = 3,
        int semanticIndexOffset = 0,
        double itemHeight = 50.0,
        double viewportHeight = 200.0)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: viewportHeight,
                child: new CustomScrollView(
                    controller: controller,
                    slivers:
                    [
                        SliverList.Builder(
                            itemCount: itemCount,
                            semanticIndexOffset: semanticIndexOffset,
                            itemBuilder: (context, index) => new SizedBox(
                                height: itemHeight,
                                child: new Text($"Tile {index}"))),
                    ]))));
    }
}
