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

// Dart parity source: material_ui/test/desktop_text_selection_toolbar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DesktopTextSelectionToolbarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DesktopTextSelectionToolbar renders at zero area")]
    public void DesktopTextSelectionToolbarRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new DesktopTextSelectionToolbar(
            anchor: new Offset(10, 10),
            children: [new Text("X")])))));
        Assert.True(tester.GetSize(Find.ByType<DesktopTextSelectionToolbar>()).IsEmpty);
    }
}
