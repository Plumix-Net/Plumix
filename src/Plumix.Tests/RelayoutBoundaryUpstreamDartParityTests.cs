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

// Dart parity source: flutter/packages/flutter/test/rendering/relayout_boundary_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RelayoutBoundaryUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "relayout boundary change does not trigger relayout")]
    public void RelayoutBoundaryChangeDoesNotTriggerRelayout()
    {
        using FrameworkDartTester tester = CreateTester();
        var renderLayoutCount = new RenderLayoutCount();
        Widget layoutCounter = new Center(
            key: new LabeledGlobalKey<State>(null),
            child: new WidgetToRenderBoxAdapter(renderBox: renderLayoutCount));

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100.0,
            child: new Center(child: SizedBox.Square(dimension: 100.0, child: new Center(child: layoutCounter))))));

        Assert.Equal(1, renderLayoutCount.LayoutCount);

        tester.PumpWidget(new Center(child: new SizedBox(width: 100.0, height: 100.0, child: layoutCounter)));

        Assert.Equal(1, renderLayoutCount.LayoutCount);
    }

    private sealed class RenderLayoutCount : RenderBox
    {
        public int LayoutCount { get; set; } = 0;

        protected override void PerformLayout()
        {
            LayoutCount += 1;
            Size = Constraints.Biggest;
        }
    }
}
