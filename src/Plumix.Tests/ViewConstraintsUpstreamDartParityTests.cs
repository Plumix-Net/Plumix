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

// Dart parity source: flutter/packages/flutter/test/rendering/view_constraints_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ViewConstraintsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Properly constraints the physical size")]
    public void ProperlyConstraintsThePhysicalSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new FlutterViewSpy(1.912500023841858, BoxConstraints.Tight(new Size(1008.0, 2198.0)));

        tester.PumpWidget(new View(view: view, child: new SizedBox()), wrapWithView: false);

        Assert.Equal(new Size(1008.0, 2198.0), view.Sizes.Single());
    }

    private sealed class FlutterViewSpy(double devicePixelRatio, BoxConstraints physicalConstraints)
        : FlutterView(new Size(2400.0, 1800.0), devicePixelRatio, physicalConstraints: physicalConstraints)
    {
        public List<Size?> Sizes { get; } = [];

        public override void Render(Scene scene, Size? size = null) => Sizes.Add(size);
    }
}
