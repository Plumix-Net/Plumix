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

// Dart parity source: flutter/packages/flutter/test/widgets/color_filter_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ColorFilterUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _debugRed = new Color(0xFFFF0000);

    private Color _debugGreen = new Color(0xFF00FF00);

    private Color _debugBlue = new Color(0xFF0000FF);

    private Color _debugWhite = new Color(0xFFFFFFFF);

    [Fact(DisplayName = "Color filter - reuses its layer")]
    public void ColorFilterReusesItsLayer()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpWithColor(Color color)
        {
            tester.PumpWidget(new RepaintBoundary(child: new ColorFiltered(
                colorFilter: new ColorFilter.Mode(color, BlendMode.Color),
                child: new Placeholder())));
        }

        PumpWithColor(_debugRed);
        RenderObject renderObject = tester.FirstRenderObject<RenderObject>(Find.ByType<ColorFiltered>());
        var originalLayer = (ColorFilterLayer)renderObject.DebugLayer!;
        Assert.NotNull(originalLayer);

        // Change color to force a repaint.
        PumpWithColor(_debugGreen);
        Assert.Same(originalLayer, renderObject.DebugLayer);
    }

    [Fact(DisplayName = "ColorFiltered does not crash at zero area")]
    public void ColorFilteredDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new ColorFiltered(colorFilter: new ColorFilter.Mode(
                _debugBlue,
                BlendMode.Color))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ColorFiltered>()));
    }
}
