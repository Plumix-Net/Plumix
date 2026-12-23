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

// Dart parity source: flutter/packages/flutter/test/widgets/grid_paper_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GridPaperUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "GridPaper control test")]
    public void GridPaperControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new GridPaper());
        List<Layer> layers1 = tester.Layers;
        tester.PumpWidget(new GridPaper());
        List<Layer> layers2 = tester.Layers;
        Assert.Equal(layers2, layers1);
    }

    [Fact(DisplayName = "GridPaper does not crash at zero area")]
    public void GridPaperDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new GridPaper()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<GridPaper>()));
    }
}
