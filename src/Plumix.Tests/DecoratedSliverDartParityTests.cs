using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/decorated_sliver_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DecoratedSliverDartParityTests
{
    [Fact(DisplayName = "DecoratedSliver creates, paints, and disposes BoxPainter")]
    public void DecoratedSliverCreatesPaintsAndDisposesBoxPainter()
    {
        using var tester = new FrameworkDartTester();
        var decoration = new TestDecoration();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new DecoratedSliver(
                    decoration: decoration,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, height: 100.0))),
            ])));

        Assert.Equal(1, decoration.Painters.Count);
        Assert.Equal(new Size(800.0, 100.0), decoration.Painters[^1].LastConfiguration!.Size);
        Assert.Equal(Offset.Zero, decoration.Painters[^1].LastOffset);
        Assert.False(decoration.Painters[^1].Disposed);

        tester.PumpWidget(new SizedBox());

        Assert.Equal(1, decoration.Painters.Count);
        Assert.True(decoration.Painters[^1].Disposed);
    }

    [Fact(DisplayName = "DecoratedSliver can update box painter")]
    public void DecoratedSliverCanUpdateBoxPainter()
    {
        using var tester = new FrameworkDartTester();
        var decorationA = new TestDecoration();
        var decorationB = new TestDecoration();

        Decoration activateDecoration = decorationA;
        StateSetter localSetState = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) =>
        {
            localSetState = setState;
            return new CustomScrollView(
                slivers:
                [
                    new DecoratedSliver(
                        decoration: activateDecoration,
                        sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, height: 100.0))),
                ]);
        })));

        Assert.Equal(1, decorationA.Painters.Count);
        Assert.Equal(1, decorationA.Painters[^1].PaintCount);
        Assert.Equal(0, decorationB.Painters.Count);

        localSetState(() => activateDecoration = decorationB);
        tester.Pump();

        Assert.Equal(1, decorationA.Painters.Count);
        Assert.Equal(1, decorationB.Painters.Count);
        Assert.Equal(1, decorationB.Painters[^1].PaintCount);
    }

    [Fact(DisplayName = "DecoratedSliver can update DecorationPosition")]
    public void DecoratedSliverCanUpdateDecorationPosition()
    {
        using var tester = new FrameworkDartTester();
        var decoration = new TestDecoration();

        DecorationPosition activePosition = DecorationPosition.Foreground;
        StateSetter localSetState = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) =>
        {
            localSetState = setState;
            return new CustomScrollView(
                slivers:
                [
                    new DecoratedSliver(
                        decoration: decoration,
                        position: activePosition,
                        sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, height: 100.0))),
                ]);
        })));

        Assert.Equal(1, decoration.Painters.Count);
        Assert.Equal(1, decoration.Painters[^1].PaintCount);

        localSetState(() => activePosition = DecorationPosition.Background);
        tester.Pump();

        Assert.Equal(1, decoration.Painters.Count);
        Assert.Equal(2, decoration.Painters[^1].PaintCount);
    }

    [Fact(DisplayName = "DecoratedSliver golden test")]
    public void DecoratedSliverGoldenTest()
    {
        using var tester = new FrameworkDartTester();
        var decoration = new BoxDecoration(Color: new Color(0xFF2196F3));
        var redColor = new Color(0xFFF44336);
        var yellowColor = new Color(0xFFFFEB3B);

        Key backgroundKey = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new RepaintBoundary(
            key: backgroundKey,
            child: new CustomScrollView(
                slivers:
                [
                    new DecoratedSliver(
                        decoration: decoration,
                        sliver: new SliverPadding(
                            padding: EdgeInsets.All(16.0),
                            sliver: new SliverList(@delegate: SliverChildListDelegate.Fixed(
                                [
                                    new Container(height: 100.0, color: redColor),
                                    new Container(height: 100.0, color: yellowColor),
                                    new Container(height: 100.0, color: redColor),
                                ])))),
                ]))));

        _ = 0 /* golden 'decorated_sliver.moon.background.png' */;

        Key foregroundKey = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new RepaintBoundary(
            key: foregroundKey,
            child: new CustomScrollView(
                slivers:
                [
                    new DecoratedSliver(
                        decoration: decoration,
                        position: DecorationPosition.Foreground,
                        sliver: new SliverPadding(
                            padding: EdgeInsets.All(16.0),
                            sliver: new SliverList(@delegate: SliverChildListDelegate.Fixed(
                                [
                                    new Container(height: 100.0, color: redColor),
                                    new Container(height: 100.0, color: yellowColor),
                                    new Container(height: 100.0, color: redColor),
                                ])))),
                ]))));

        _ = 0 /* golden 'decorated_sliver.moon.foreground.png' */;
    }

    [Fact(DisplayName = "DecoratedSliver paints its border correctly vertically")]
    public void DecoratedSliverPaintsItsBorderCorrectlyVertically()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 300.0,
                    width: 100.0,
                    child: new CustomScrollView(
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, height: 500.0))),
                        ])))));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, -199.5) & new Size(99.0, 499.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver paints its border correctly vertically reverse")]
    public void DecoratedSliverPaintsItsBorderCorrectlyVerticallyReverse()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 300.0,
                    width: 100.0,
                    child: new CustomScrollView(
                        controller: controller,
                        reverse: true,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, height: 500.0))),
                        ])))));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(99.0, 499.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver paints its border correctly horizontally")]
    public void DecoratedSliverPaintsItsBorderCorrectlyHorizontally()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        scrollDirection: Axis.Horizontal,
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverToBoxAdapter(child: new SizedBox(width: 500.0, height: 100.0))),
                        ])))));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(-199.5, 0.5) & new Size(499.0, 99.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver paints its border correctly horizontally reverse")]
    public void DecoratedSliverPaintsItsBorderCorrectlyHorizontallyReverse()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        scrollDirection: Axis.Horizontal,
                        reverse: true,
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverToBoxAdapter(child: new SizedBox(width: 500.0, height: 100.0))),
                        ])))));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(499.0, 99.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver works with SliverMainAxisGroup")]
    public void DecoratedSliverWorksWithSliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverMainAxisGroup(
                                    slivers:
                                    [
                                        new SliverToBoxAdapter(child: new SizedBox(height: 100.0)),
                                        new SliverToBoxAdapter(child: new SizedBox(height: 100.0)),
                                    ])),
                        ])))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(299.0, 199.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver works with SliverCrossAxisGroup")]
    public void DecoratedSliverWorksWithSliverCrossAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new SliverCrossAxisGroup(
                                    slivers:
                                    [
                                        new SliverToBoxAdapter(child: new SizedBox(height: 100.0)),
                                        new SliverToBoxAdapter(child: new SizedBox(height: 100.0)),
                                    ])),
                        ])))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(299.0, 99.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver draws only up to the bottom cache when sliver has infinite scroll extent")]
    public void DecoratedSliverDrawsOnlyUpToTheBottomCacheWhenSliverHasInfiniteScrollExtent()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: SliverList.Builder(itemBuilder: (context, index) => new SizedBox(
                                    height: 100.0))),
                        ])))));
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(299.0, 349.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        // Note that the bottom edge is of the rect is the same as above.
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, -199.5) & new Size(299.0, 549.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver works with PinnedHeaderSliver basic scroll")]
    public void DecoratedSliverWorksWithPinnedHeaderSliverBasicScroll()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");
        var black = new Color(0xFF000000);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    height: 100.0,
                    width: 300.0,
                    child: new CustomScrollView(
                        controller: controller,
                        slivers:
                        [
                            new DecoratedSliver(
                                key: key,
                                decoration: new BoxDecoration(Border: Border.All()),
                                sliver: new PinnedHeaderSliver(child: new SizedBox(height: 50.0, width: 300.0))),
                            new SliverToBoxAdapter(child: new SizedBox(height: 1000.0)),
                        ])))));

        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(299.0, 49.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Rect(
                    rect: new Offset(0.5, 0.5) & new Size(299.0, 49.0),
                    color: black,
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0));
    }

    [Fact(DisplayName = "DecoratedSliver works with PinnedHeaderSliver overscroll")]
    public void DecoratedSliverWorksWithPinnedHeaderSliverOverscroll()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("DecoratedSliver with border");

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                height: 500.0,
                width: 300.0,
                child: new CustomScrollView(
                    physics: new BouncingScrollPhysics(),
                    slivers:
                    [
                        new DecoratedSliver(
                            key: key,
                            decoration: new BoxDecoration(Border: Border.All(
                                strokeAlign: BorderSide.StrokeAlignCenter)),
                            sliver: new SliverPersistentHeader(
                                pinned: true,
                                @delegate: new TestDelegate(
                                    stretchConfiguration: new OverScrollHeaderStretchConfiguration()))),
                        new SliverToBoxAdapter(child: new SizedBox(height: 1000.0)),
                    ])))));

        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 45.0));
        tester.Pump();

        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "drawRect")
                    {
                        return false;
                    }

                    // 225.1 is the result of maxExtent (200) + the physics-diminished drag (the 45 pixels from the
                    // gesture)
                    DartMatchers.Near(Rect.FromLTRB(0.0, 0.0, 300.0, 225.1), call.Rect!.Value, 0.03);
                    return true;
                }));
    }

    private sealed record TestDecoration : Decoration
    {
        public List<TestBoxPainter> Painters { get; } = [];

        public override BoxPainter CreateBoxPainter(Action? onChanged = null)
        {
            var painter = new TestBoxPainter();
            Painters.Add(painter);
            return painter;
        }
    }

    private sealed class TestBoxPainter : BoxPainter
    {
        public Offset? LastOffset { get; set; }

        public ImageConfiguration? LastConfiguration { get; set; }

        public bool Disposed { get; set; } = false;

        public int PaintCount { get; set; } = 0;

        public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
        {
            LastOffset = offset;
            LastConfiguration = configuration;
            PaintCount += 1;
        }

        public override void Dispose()
        {
            Assert.True(!Disposed);
            Disposed = true;
            base.Dispose();
        }
    }

    private sealed class TestDelegate : SliverPersistentHeaderDelegate
    {
        public override OverScrollHeaderStretchConfiguration? StretchConfiguration { get; }

        public TestDelegate(OverScrollHeaderStretchConfiguration? stretchConfiguration = null)
        {
            StretchConfiguration = stretchConfiguration;
        }

        public override double MaxExtent => 200.0;

        public override double MinExtent => 0.0;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return new SizedBox(height: MaxExtent, width: 300.0);
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }
}
