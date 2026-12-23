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

// Dart parity source: flutter/packages/flutter/test/widgets/animated_image_filtered_repaint_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedImageFilteredRepaintUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _red = new Color(0xffff0000);

    [Fact(DisplayName = "ImageFiltered avoids repainting child as it animates")]
    public void ImageFilteredAvoidsRepaintingChildAsItAnimates()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderTestObject.PaintCount = 0;
        tester.PumpWidget(new ColoredBox(
            color: _red,
            child: new ImageFiltered(
                imageFilter: new ImageFilter.Blur(sigmaX: 5.0, sigmaY: 5.0),
                child: new TestWidget())));

        Assert.Equal(1, RenderTestObject.PaintCount);

        tester.PumpWidget(new ColoredBox(
            color: _red,
            child: new ImageFiltered(
                imageFilter: new ImageFilter.Blur(sigmaX: 6.0, sigmaY: 6.0),
                child: new TestWidget())));

        Assert.Equal(1, RenderTestObject.PaintCount);
    }

    private sealed class TestWidget : SingleChildRenderObjectWidget
    {
        public TestWidget(Key? key = null, Widget? child = null) : base(key: key, child: child)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderTestObject();
        }
    }

    private sealed class RenderTestObject : RenderProxyBox
    {
        public static int PaintCount { get; set; } = 0;

        public override void Paint(PaintingContext context, Offset offset)
        {
            PaintCount += 1;
            base.Paint(context, offset);
        }
    }
}
