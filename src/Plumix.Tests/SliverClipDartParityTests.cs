using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;

// Dart parity sources:
// flutter/packages/flutter/test/widgets/sliver_clip_rect_test.dart
// flutter/packages/flutter/test/widgets/sliver_clip_rrect_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverClipDartParityTests : UpstreamDartTestBase
{
    private static readonly Color Blue = new(0xFF2196F3);

    [Fact]
    public void SliverClipRRect_HitTestRespectsTheBorderRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(slivers:
        [
            new SliverClipRRect(
                borderRadius: BorderRadius.Circular(20.0),
                sliver: Box(100.0)),
        ])));

        RenderSliver sliver = tester.RenderObject<RenderSliver>(Find.ByType<SliverClipRRect>());
        Assert.True(Hit(sliver, 50.0, 400.0));
        Assert.False(Hit(sliver, 0.0, 0.0));
        Assert.True(Hit(sliver, 25.0, 25.0));
    }

    [Fact]
    public void SliverClipRRect_UpdatesItsRenderObject()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(slivers:
        [
            new SliverClipRRect(borderRadius: BorderRadius.Circular(10.0), sliver: Box(100.0)),
        ])));
        var clip = tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());
        Assert.Equal(ClipOverlapBehavior.FollowEdge, clip.ClipOverlap);
        Assert.Equal(Clip.AntiAlias, clip.ClipBehavior);
        Assert.Equal((BorderRadiusGeometry)BorderRadius.Circular(10.0), clip.BorderRadius);

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(slivers:
        [
            new SliverClipRRect(
                borderRadius: BorderRadius.Circular(20.0),
                clipOverlap: ClipOverlapBehavior.None,
                clipBehavior: Clip.HardEdge,
                sliver: Box(100.0)),
        ])));
        Assert.Same(clip, tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>()));
        Assert.Equal(ClipOverlapBehavior.None, clip.ClipOverlap);
        Assert.Equal(Clip.HardEdge, clip.ClipBehavior);
        Assert.Equal((BorderRadiusGeometry)BorderRadius.Circular(20.0), clip.BorderRadius);
    }

    [Fact]
    public void SliverClipRRect_BorderRadiusAndTextDirectionInvalidateTheCachedClip()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(slivers:
        [
            new SliverClipRRect(
                borderRadius: BorderRadiusDirectional.Only(topStart: Radius.Circular(10.0)),
                sliver: Box(100.0)),
        ])));
        var clip = tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());
        PaintsClip(clip, RRect.FromLTRBAndCorners(0.0, 0.0, 800.0, 100.0, topLeft: Radius.Circular(10.0)));

        clip.BorderRadius = BorderRadius.Only(topRight: Radius.Circular(20.0));
        PaintsClip(clip, RRect.FromLTRBAndCorners(0.0, 0.0, 800.0, 100.0, topRight: Radius.Circular(20.0)));

        clip.BorderRadius = BorderRadiusDirectional.Only(topStart: Radius.Circular(10.0));
        clip.TextDirection = TextDirection.Rtl;
        PaintsClip(clip, RRect.FromLTRBAndCorners(0.0, 0.0, 800.0, 100.0, topRight: Radius.Circular(10.0)));
    }

    [Fact]
    public void SliverClipRRect_ClipFollowsTheOverlapAndItsProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new HeaderDelegate(), pinned: true),
                Box(100.0),
                new SliverClipRRect(sliver: Box(100.0)),
                Box(1000.0),
            ])));
        var clip = tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());
        Assert.Equal(0.0, clip.Constraints.Overlap);
        PaintsClip(clip, Square(0.0, 0.0, 800.0, 100.0));

        // The sliver stays fully visible, so only the overlap tells it that the clip changed.
        controller.JumpTo(150.0);
        tester.Pump();
        Assert.Equal(50.0, clip.Constraints.Overlap);
        PaintsClip(clip, Square(0.0, 50.0, 800.0, 100.0));

        clip.ClipOverlap = ClipOverlapBehavior.None;
        PaintsClip(clip, Square(0.0, 0.0, 800.0, 100.0));

        clip.ClipBehavior = Clip.None;
        PaintAssert.DoesNotPaint(clip, PaintPattern.Paints.ClipRRect());

        clip.ClipBehavior = Clip.AntiAlias;
        PaintsClip(clip, Square(0.0, 0.0, 800.0, 100.0));
    }

    [Fact]
    public void SliverClipRRect_OverlapDoesNotExpandACustomClip()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new HeaderDelegate(), pinned: true),
                Box(50.0),
                new SliverClipRRect(clipper: new InsetTopClipper(), sliver: Box(200.0)),
                Box(1000.0),
            ])));
        var clip = tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());

        controller.JumpTo(60.0);
        tester.Pump();
        Assert.Equal(10.0, clip.Constraints.Overlap);
        PaintsClip(clip, Square(0.0, 30.0, 800.0, 200.0));

        controller.JumpTo(100.0);
        tester.Pump();
        Assert.Equal(50.0, clip.Constraints.Overlap);
        PaintsClip(clip, Square(0.0, 50.0, 800.0, 200.0));
    }

    [Theory]
    [InlineData(ClipOverlapBehavior.FollowEdge, Axis.Vertical, false, false)]
    [InlineData(ClipOverlapBehavior.None, Axis.Vertical, false, true)]
    [InlineData(ClipOverlapBehavior.PreserveShape, Axis.Vertical, false, false)]
    [InlineData(ClipOverlapBehavior.FollowEdge, Axis.Horizontal, false, false)]
    [InlineData(ClipOverlapBehavior.None, Axis.Horizontal, false, true)]
    [InlineData(ClipOverlapBehavior.None, Axis.Vertical, true, true)]
    [InlineData(ClipOverlapBehavior.FollowEdge, Axis.Horizontal, true, false)]
    public void SliverClipRRect_HitTestsTheOverlap(
        ClipOverlapBehavior clipOverlap,
        Axis axis,
        bool reverse,
        bool expectHitInOverlap)
    {
        using FrameworkDartTester tester = CreateTester();
        RenderSliverClipRRect clip = PumpOverlap(
            tester,
            scrollOffset: 50.0,
            clipOverlap: clipOverlap,
            scrollDirection: axis,
            reverse: reverse);
        Assert.Equal(50.0, clip.Constraints.Overlap);

        double crossAxis = axis == Axis.Horizontal ? 50.0 : 100.0;
        Assert.Equal(expectHitInOverlap, Hit(clip, 25.0, crossAxis));
        Assert.True(Hit(clip, 75.0, crossAxis));
    }

    [Fact]
    public void SliverClipRRect_ClipNoneAllowsOverlapHitsAndClearsTheLayer()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderSliverClipRRect clip = PumpOverlap(tester, scrollOffset: 50.0);
        clip.ClipBehavior = Clip.None;
        tester.Pump();

        Assert.True(Hit(clip, 25.0, 100.0));
        Assert.Null(clip.DebugLayer);
    }

    // The clip of a 100px sliver with 40px corners under a header that overlaps it by 50px.
    [Theory]
    [InlineData(ClipOverlapBehavior.FollowEdge, Axis.Vertical, false, 0.0, 50.0, 800.0, 100.0)]
    [InlineData(ClipOverlapBehavior.FollowEdge, Axis.Vertical, true, 0.0, 0.0, 800.0, 50.0)]
    [InlineData(ClipOverlapBehavior.PreserveShape, Axis.Vertical, false, 0.0, 20.0, 800.0, 100.0)]
    [InlineData(ClipOverlapBehavior.PreserveShape, Axis.Horizontal, false, 20.0, 0.0, 100.0, 600.0)]
    [InlineData(ClipOverlapBehavior.PreserveShape, Axis.Vertical, true, 0.0, 0.0, 800.0, 80.0)]
    public void SliverClipRRect_ClipGeometryUnderAnOverlap(
        ClipOverlapBehavior clipOverlap,
        Axis axis,
        bool reverse,
        double left,
        double top,
        double right,
        double bottom)
    {
        using FrameworkDartTester tester = CreateTester();
        RenderSliverClipRRect clip = PumpOverlap(
            tester,
            scrollOffset: 50.0,
            clipOverlap: clipOverlap,
            borderRadius: 40.0,
            scrollDirection: axis,
            reverse: reverse);
        PaintsClip(clip, RRect.FromLTRBR(left, top, right, bottom, Radius.Circular(40.0)));
    }

    [Fact]
    public void SliverClipRRect_LeadingClipStaysPinnedUntilItsExtentIsScrolled()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: controller,
            slivers: [new SliverClipRRect(clipper: new InsetTopClipper(), sliver: Box(400.0)), Box(1000.0)])));
        var clip = tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());
        PaintsClip(clip, Square(0.0, 30.0, 800.0, 400.0));

        controller.JumpTo(100.0);
        tester.Pump();
        PaintsClip(clip, Square(0.0, 0.0, 800.0, 300.0));

        // Past the 370px that can slide under the leading edge, the edge follows the content.
        controller.JumpTo(385.0);
        tester.Pump();
        PaintsClip(clip, Square(0.0, -15.0, 800.0, 15.0));
    }

    [Fact]
    public void SliverClipRect_ClipsToItsPaintRectAndTheOverlap()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new HeaderDelegate(), pinned: true),
                new SliverClipRect(sliver: Box(100.0)),
                Box(1000.0),
            ])));
        var clip = tester.RenderObject<RenderSliverClipRect>(Find.ByType<SliverClipRect>());
        Assert.Equal(Clip.HardEdge, clip.ClipBehavior);
        PaintAssert.Paints(clip, PaintPattern.Paints.ClipRect(Rect.FromLTRB(0.0, 0.0, 800.0, 100.0)));

        controller.JumpTo(50.0);
        tester.Pump();
        PaintAssert.Paints(clip, PaintPattern.Paints.ClipRect(Rect.FromLTRB(0.0, 50.0, 800.0, 100.0)));
        Assert.False(Hit(clip, 25.0, 100.0));
        Assert.True(Hit(clip, 75.0, 100.0));

        clip.ClipOverlap = ClipOverlapBehavior.None;
        PaintAssert.Paints(clip, PaintPattern.Paints.ClipRect(Rect.FromLTRB(0.0, 0.0, 800.0, 100.0)));
        Assert.True(Hit(clip, 25.0, 100.0));

        // Fully covered by the header, there is nothing left to paint.
        clip.ClipOverlap = ClipOverlapBehavior.FollowEdge;
        controller.JumpTo(100.0);
        tester.Pump();
        PaintAssert.DoesNotPaint(clip, PaintPattern.Paints.Rect(color: Blue));
    }

    private static RenderSliverClipRRect PumpOverlap(
        FrameworkDartTester tester,
        double scrollOffset,
        ClipOverlapBehavior clipOverlap = ClipOverlapBehavior.FollowEdge,
        double borderRadius = 20.0,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false)
    {
        bool isHorizontal = scrollDirection == Axis.Horizontal;
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: controller,
            scrollDirection: scrollDirection,
            reverse: reverse,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new HeaderDelegate(), pinned: true),
                new SliverClipRRect(
                    clipOverlap: clipOverlap,
                    borderRadius: BorderRadius.Circular(borderRadius),
                    sliver: Box(100.0, isHorizontal)),
                Box(1000.0, isHorizontal),
            ])));
        controller.JumpTo(scrollOffset);
        tester.Pump();
        return tester.RenderObject<RenderSliverClipRRect>(Find.ByType<SliverClipRRect>());
    }

    private static Widget Box(double extent, bool isHorizontal = false) => new SliverToBoxAdapter(
        child: new Container(
            height: isHorizontal ? null : extent,
            width: isHorizontal ? extent : null,
            color: Blue));

    private static bool Hit(RenderSliver sliver, double mainAxisPosition, double crossAxisPosition) =>
        sliver.HitTest(new SliverHitTestResult(), mainAxisPosition, crossAxisPosition);

    private static RRect Square(double left, double top, double right, double bottom) =>
        RRect.FromLTRBR(left, top, right, bottom, Radius.Zero);

    private static void PaintsClip(RenderObject renderObject, RRect expected) =>
        PaintAssert.Paints(renderObject, PaintPattern.Paints.ClipRRect(expected));

    private sealed class HeaderDelegate : SliverPersistentHeaderDelegate
    {
        public override double MaxExtent => 100.0;

        public override double MinExtent => 100.0;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent) =>
            new SizedBox(height: MaxExtent, width: MaxExtent, child: new Text("Header"));

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }

    private sealed class InsetTopClipper : CustomClipper<RRect>
    {
        public override RRect GetClip(Size size) => Square(0.0, 30.0, size.Width, size.Height);

        public override bool ShouldReclip(CustomClipper<RRect> oldClipper) => false;
    }
}
