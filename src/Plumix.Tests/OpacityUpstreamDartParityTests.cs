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

// Dart parity source: flutter/packages/flutter/test/widgets/opacity_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OpacityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "empty opacity does not crash")]
    public void EmptyOpacityDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RepaintBoundary(child: new Opacity(opacity: 0.5, child: new Container())));
        Element element = Find.ByType<RepaintBoundary>().First.Evaluate().Single();
        // The following line will send the layer to engine and cause crash if an
        // empty opacity layer is sent.
        var offsetLayer = (OffsetLayer)element.RenderObject!.DebugLayer!;
        RasterImage image = Await(offsetLayer.ToImage(Rect.FromLTRB(0.0, 0.0, 1.0, 1.0)));
        image.Dispose();
    }
}
