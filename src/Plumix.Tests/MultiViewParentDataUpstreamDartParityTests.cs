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

// Dart parity source: flutter/packages/flutter/test/widgets/multi_view_parent_data_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultiViewParentDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "Hot reload does not crash if ViewAnchor is used between ParentDataWidget and the render object it "
        + "is applied to")]
    public void HotReloadDoesNotCrashIfViewAnchorIsUsedBetweenParentDataWidgetAndTheRenderObject()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/142480.
        Widget BuildTest(string @string)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Stack(
                    children:
                    [
                        new Positioned(
                            right: 0.0,
                            bottom: 0.0,
                            child: new ViewAnchor(
                                view: new View(view: new FakeView(tester.View), child: new Text("Side-view")),
                                child: new Text(@string))),
                    ]));
        }

        tester.PumpWidget(BuildTest("bottom-right"));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.Text("bottom-right")));
        // Rebuild with a slightly different string to simulate a hot reload.
        tester.PumpWidget(BuildTest("bottom-right-again"));
        Finds.Nothing(Find.Text("bottom-right"));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.Text("bottom-right-again")));
    }
}
