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

// Dart parity source: cupertino_ui/test/desktop_text_selection_toolbar_button_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDesktopTextSelectionToolbarButtonUpstreamDartParityTests : UpstreamDartTestBase
{

    [Fact(DisplayName = "CupertinoDesktopTextSelectionToolbarButton does not crash at zero area")]
    public void CupertinoDesktopTextSelectionToolbarButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(
            child: new CupertinoDesktopTextSelectionToolbarButton(
            onPressed: null,
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>()));
    }
}
