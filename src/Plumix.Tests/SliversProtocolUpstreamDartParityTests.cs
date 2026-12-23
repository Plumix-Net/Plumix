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

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_protocol_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversProtocolUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Sliver protocol")]
    public void SliverProtocol()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = null!;
        GlobalKey key2 = null!;
        GlobalKey key3 = null!;
        GlobalKey key4 = null!;
        GlobalKey key5 = null!;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new BigSliver(key: key1 = new LabeledGlobalKey<State>(null)),
                    new OverlappingSliver(key: key2 = new LabeledGlobalKey<State>(null)),
                    new OverlappingSliver(key: key3 = new LabeledGlobalKey<State>(null)),
                    new BigSliver(key: key4 = new LabeledGlobalKey<State>(null)),
                    new BigSliver(key: key5 = new LabeledGlobalKey<State>(null)),
                ])));
        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        double max = RenderBigSliver.Height * 3.0 + RenderOverlappingSliver.TotalHeight * 2.0 - 600.0;
        // 600 is the height of the test viewport
        Assert.True(max < 10000.0);
        Assert.Equal(1450.0, max);
        Assert.Equal(0.0, position.Pixels);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(max, position.MaxScrollExtent);
        position.AnimateTo(10000.0, curve: Curves.Linear, duration: TimeSpan.FromMinutes(1));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(10));
        Assert.Equal(max, position.Pixels);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(max, position.MaxScrollExtent);
        VerifyPaintPosition(key1, Offset.Zero);
        VerifyPaintPosition(key2, Offset.Zero);
        VerifyPaintPosition(key3, Offset.Zero);
        VerifyPaintPosition(key4, Offset.Zero);
        VerifyPaintPosition(key5, new Offset(0.0, 50.0));
    }

    private static void VerifyPaintPosition(GlobalKey key, Offset ideal)
    {
        RenderObject target = key.CurrentContext!.FindRenderObject()!;
        Assert.IsAssignableFrom<RenderViewport>(target.Parent);
        var parentData = (SliverPhysicalParentData)target.parentData!;
        Offset actual = parentData.PaintOffset;
        Assert.Equal(ideal, actual);
    }

    private sealed class RenderBigSliver : RenderSliver
    {
        public static double Height { get; set; } = 550.0;

        public double PaintExtent => Math.Clamp(
            (Height - Constraints.ScrollOffset),
            0.0,
            Constraints.RemainingPaintExtent);

        protected override void PerformLayout()
        {
            Geometry = new SliverGeometry(ScrollExtent: Height, PaintExtent: PaintExtent, MaxPaintExtent: Height);
        }
    }

    private sealed class BigSliver : LeafRenderObjectWidget
    {
        public BigSliver(Key? key = null) : base(key: key)
        {
        }

        public override RenderBigSliver CreateRenderObject(BuildContext context)
        {
            return new RenderBigSliver();
        }
    }

    private sealed class RenderOverlappingSliver : RenderSliver
    {
        public static double TotalHeight { get; set; } = 200.0;

        public static double FixedHeight { get; set; } = 100.0;

        public double PaintExtent => Math.Min(
            Math.Max(FixedHeight, TotalHeight - Constraints.ScrollOffset),
            Constraints.RemainingPaintExtent);

        public double LayoutExtent => Math.Clamp(
            (TotalHeight - Constraints.ScrollOffset),
            0.0,
            Constraints.RemainingPaintExtent);

        protected override void PerformLayout()
        {
            Geometry = new SliverGeometry(
                ScrollExtent: TotalHeight,
                PaintExtent: PaintExtent,
                LayoutExtent: LayoutExtent,
                MaxPaintExtent: TotalHeight);
        }
    }

    private sealed class OverlappingSliver : LeafRenderObjectWidget
    {
        public OverlappingSliver(Key? key = null) : base(key: key)
        {
        }

        public override RenderOverlappingSliver CreateRenderObject(BuildContext context)
        {
            return new RenderOverlappingSliver();
        }
    }
}
