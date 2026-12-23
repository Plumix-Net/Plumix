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

// Dart parity source: flutter/packages/flutter/test/rendering/overflow_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverflowUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "overflow should not affect baseline")]
    public void OverflowShouldNotAffectBaseline()
    {
        RenderBox root = null!;
        RenderBox child = null!;
        RenderBox text = null!;
        double baseline1 = default;
        double baseline2 = default;
        double height1 = default;
        double height2 = default;

        root = new RenderPositionedBox(child: new RenderCustomPaint(
            child: child = text = new RenderParagraph(
                new TextSpan(text: "Hello World"),
                textDirection: TextDirection.Ltr),
            painter: new TestCallbackPainter(onPaint: () =>
            {
                baseline1 = child.GetDistanceToBaseline(TextBaseline.Alphabetic)!.Value;
                height1 = text.Size.Height;
            })));
        Layout(root, phase: EnginePhase.Paint);

        root = new RenderPositionedBox(child: new RenderCustomPaint(
            child: child = new RenderConstrainedOverflowBox(
                child: text = new RenderParagraph(new TextSpan(text: "Hello World"), textDirection: TextDirection.Ltr),
                maxHeight: height1 / 2.0,
                alignment: Alignment.TopLeft),
            painter: new TestCallbackPainter(onPaint: () =>
            {
                baseline2 = child.GetDistanceToBaseline(TextBaseline.Alphabetic)!.Value;
                height2 = text.Size.Height;
            })));
        Layout(root, phase: EnginePhase.Paint);

        Assert.True(baseline1 < height1);
        Assert.Equal(height1 / 2.0, height2);
        Assert.Equal(baseline1, baseline2);
        Assert.True(baseline2 > height2);
    }
}
