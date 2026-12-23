using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/expansion_tile_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoExpansionTileUpstreamDartParityTests : UpstreamDartTestBase
{

    [Fact(DisplayName = "CupertinoExpansionTile does not crash at zero area")]
    public void CupertinoExpansionTileDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new ExpansibleController();
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoExpansionTile(
            controller: controller,
            title: new Text("X"),
            child: new Text("Y")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoExpansionTile>()));
        controller.Expand();
        tester.PumpAndSettle();
    }
}
