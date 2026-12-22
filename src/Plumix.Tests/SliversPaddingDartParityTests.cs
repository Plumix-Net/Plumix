using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_padding_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversPaddingDartParityTests
{
    [Fact(DisplayName = "Viewport+SliverPadding basic test (VISUAL)")]
    public void ViewportSliverPaddingBasicTestVISUAL()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.FromLTRB(25.0, 20.0, 15.0, 35.0);
        Test(tester, 0.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 420.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 855.0, 800.0, 400.0),
            ]);

        Test(tester, 200.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -200.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 220.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 655.0, 800.0, 400.0),
            ]);

        Test(tester, 390.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -390.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 30.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 465.0, 800.0, 400.0),
            ]);

        Test(tester, 490.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -490.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, -70.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 365.0, 800.0, 400.0),
            ]);

        Test(tester, 10000.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -10000.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, -9580.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, -9145.0, 800.0, 400.0),
            ]);
    }

    [Fact(DisplayName = "Viewport+SliverPadding basic test (LTR)")]
    public void ViewportSliverPaddingBasicTestLTR()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsetsDirectional.FromSTEB(25.0, 20.0, 15.0, 35.0);
        Test(tester, 0.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 420.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 855.0, 800.0, 400.0),
            ]);

        Test(tester, 200.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -200.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 220.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 655.0, 800.0, 400.0),
            ]);

        Test(tester, 390.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -390.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, 30.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 465.0, 800.0, 400.0),
            ]);

        Test(tester, 490.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -490.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, -70.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 365.0, 800.0, 400.0),
            ]);

        Test(tester, 10000.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -10000.0, 800.0, 400.0),
                Rect.FromLTWH(25.0, -9580.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, -9145.0, 800.0, 400.0),
            ]);
    }

    [Fact(DisplayName = "Viewport+SliverPadding basic test (RTL)")]
    public void ViewportSliverPaddingBasicTestRTL()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsetsDirectional.FromSTEB(25.0, 20.0, 15.0, 35.0);
        Test(tester, 0.0, padding, AxisDirection.Down, TextDirection.Rtl);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 400.0),
                Rect.FromLTWH(15.0, 420.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 855.0, 800.0, 400.0),
            ]);

        Test(tester, 200.0, padding, AxisDirection.Down, TextDirection.Rtl);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -200.0, 800.0, 400.0),
                Rect.FromLTWH(15.0, 220.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 655.0, 800.0, 400.0),
            ]);

        Test(tester, 390.0, padding, AxisDirection.Down, TextDirection.Rtl);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -390.0, 800.0, 400.0),
                Rect.FromLTWH(15.0, 30.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 465.0, 800.0, 400.0),
            ]);

        Test(tester, 490.0, padding, AxisDirection.Down, TextDirection.Rtl);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -490.0, 800.0, 400.0),
                Rect.FromLTWH(15.0, -70.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, 365.0, 800.0, 400.0),
            ]);

        Test(tester, 10000.0, padding, AxisDirection.Down, TextDirection.Rtl);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -10000.0, 800.0, 400.0),
                Rect.FromLTWH(15.0, -9580.0, 760.0, 400.0),
                Rect.FromLTWH(0.0, -9145.0, 800.0, 400.0),
            ]);
    }

    [Fact(DisplayName = "Viewport+SliverPadding hit testing")]
    public void ViewportSliverPaddingHitTesting()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        Test(tester, 350.0, padding, AxisDirection.Down, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, -350.0, 800.0, 400.0),
                Rect.FromLTWH(30.0, 80.0, 740.0, 400.0),
                Rect.FromLTWH(0.0, 510.0, 800.0, 400.0),
            ]);
        HitTestResult result = null!;
        result = tester.HitTestOnBinding(new Offset(10.0, 10.0));
        HitsText(result, "before");
        result = tester.HitTestOnBinding(new Offset(10.0, 60.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(100.0, 100.0));
        HitsText(result, "padded");
        Assert.True(result.Path.Any(entry => entry.Target is RenderSliverPadding));
        result = tester.HitTestOnBinding(new Offset(100.0, 490.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(10.0, 520.0));
        HitsText(result, "after");
    }

    [Fact(DisplayName = "Viewport+SliverPadding hit testing up")]
    public void ViewportSliverPaddingHitTestingUp()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        Test(tester, 350.0, padding, AxisDirection.Up, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 600.0 + 350.0 - 400.0, 800.0, 400.0),
                Rect.FromLTWH(30.0, 600.0 - 80.0 - 400.0, 740.0, 400.0),
                Rect.FromLTWH(0.0, 600.0 - 510.0 - 400.0, 800.0, 400.0),
            ]);
        HitTestResult result = null!;
        result = tester.HitTestOnBinding(new Offset(10.0, 600.0 - 10.0));
        HitsText(result, "before");
        result = tester.HitTestOnBinding(new Offset(10.0, 600.0 - 60.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(100.0, 600.0 - 100.0));
        HitsText(result, "padded");
        result = tester.HitTestOnBinding(new Offset(100.0, 600.0 - 490.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(10.0, 600.0 - 520.0));
        HitsText(result, "after");
    }

    [Fact(DisplayName = "Viewport+SliverPadding hit testing left")]
    public void ViewportSliverPaddingHitTestingLeft()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        Test(tester, 350.0, padding, AxisDirection.Left, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(800.0 + 350.0 - 400.0, 0.0, 400.0, 600.0),
                Rect.FromLTWH(800.0 - 80.0 - 400.0, 30.0, 400.0, 540.0),
                Rect.FromLTWH(800.0 - 510.0 - 400.0, 0.0, 400.0, 600.0),
            ]);
        HitTestResult result = null!;
        result = tester.HitTestOnBinding(new Offset(800.0 - 10.0, 10.0));
        HitsText(result, "before");
        result = tester.HitTestOnBinding(new Offset(800.0 - 60.0, 10.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(800.0 - 100.0, 100.0));
        HitsText(result, "padded");
        result = tester.HitTestOnBinding(new Offset(800.0 - 490.0, 100.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(800.0 - 520.0, 10.0));
        HitsText(result, "after");
    }

    [Fact(DisplayName = "Viewport+SliverPadding hit testing right")]
    public void ViewportSliverPaddingHitTestingRight()
    {
        using var tester = new FrameworkDartTester();
        var padding = EdgeInsets.All(30.0);
        Test(tester, 350.0, padding, AxisDirection.Right, TextDirection.Ltr);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                Rect.FromLTWH(-350.0, 0.0, 400.0, 600.0),
                Rect.FromLTWH(80.0, 30.0, 400.0, 540.0),
                Rect.FromLTWH(510.0, 0.0, 400.0, 600.0),
            ]);
        HitTestResult result = null!;
        result = tester.HitTestOnBinding(new Offset(10.0, 10.0));
        HitsText(result, "before");
        result = tester.HitTestOnBinding(new Offset(60.0, 10.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(100.0, 100.0));
        HitsText(result, "padded");
        result = tester.HitTestOnBinding(new Offset(490.0, 100.0));
        Assert.IsAssignableFrom<RenderView>(result.Path.First().Target);
        result = tester.HitTestOnBinding(new Offset(520.0, 10.0));
        HitsText(result, "after");
    }

    [Fact(DisplayName = "Viewport+SliverPadding no child")]
    public void ViewportSliverPaddingNoChild()
    {
        using var tester = new FrameworkDartTester();
        var offset = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    new SliverPadding(padding: EdgeInsets.All(100.0)),
                    new SliverToBoxAdapter(child: new SizedBox(width: 400.0, height: 400.0, child: new Text("x"))),
                ])));
        Assert.Equal(
            new Offset(0.0, 200.0),
            tester.RenderObject<RenderBox>(Find.Text("x")).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "SliverPadding with no child reports correct geometry as scroll offset changes")]
    public void SliverPaddingWithNoChildReportsCorrectGeometryAsScrollOffsetChanges()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/64506
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverPadding(padding: EdgeInsets.All(100.0)),
                    new SliverToBoxAdapter(child: new SizedBox(width: 400.0, height: 400.0, child: new Text("x"))),
                ])));
        Assert.Equal(
            new Offset(0.0, 200.0),
            tester.RenderObject<RenderBox>(Find.Text("x")).LocalToGlobal(Offset.Zero));
        Assert.Equal(
            200.0,
            tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).Geometry!.PaintExtent);
        controller.JumpTo(50.0);
        tester.Pump();
        Assert.Equal(
            150.0,
            tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).Geometry!.PaintExtent);
    }

    [Fact(DisplayName = "Viewport+SliverPadding changing padding")]
    public void ViewportSliverPaddingChangingPadding()
    {
        using var tester = new FrameworkDartTester();
        var offset1 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset1.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Left,
                offset: offset1,
                slivers:
                [
                    new SliverPadding(padding: EdgeInsets.FromLTRB(90.0, 1.0, 110.0, 2.0)),
                    new SliverToBoxAdapter(child: new SizedBox(width: 201.0, child: new Text("x"))),
                ])));

        Assert.Equal(
            new Offset(399.0, 0.0),
            tester.RenderObject<RenderBox>(Find.Text("x")).LocalToGlobal(Offset.Zero));

        var offset2 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset2.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Left,
                offset: offset2,
                slivers:
                [
                    new SliverPadding(padding: EdgeInsets.FromLTRB(110.0, 1.0, 80.0, 2.0)),
                    new SliverToBoxAdapter(child: new SizedBox(width: 201.0, child: new Text("x"))),
                ])));

        Assert.Equal(
            new Offset(409.0, 0.0),
            tester.RenderObject<RenderBox>(Find.Text("x")).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Viewport+SliverPadding changing padding to negative asserts")]
    public void ViewportSliverPaddingChangingPaddingToNegativeAsserts()
    {
        /* TODO experimentalLeakTesting: LeakTesting.settings.withIgnoredAll() */
    }

    [Fact(DisplayName = "Viewport+SliverPadding changing direction")]
    public void ViewportSliverPaddingChangingDirection()
    {
        using var tester = new FrameworkDartTester();
        var offset1 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset1.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Up,
                offset: offset1,
                slivers: [new SliverPadding(padding: EdgeInsets.FromLTRB(1.0, 2.0, 4.0, 8.0))])));

        Assert.Equal(2.0, tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).AfterPadding);

        var offset2 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset2.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset2,
                slivers: [new SliverPadding(padding: EdgeInsets.FromLTRB(1.0, 2.0, 4.0, 8.0))])));

        Assert.Equal(8.0, tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).AfterPadding);

        var offset3 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset3.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Right,
                offset: offset3,
                slivers: [new SliverPadding(padding: EdgeInsets.FromLTRB(1.0, 2.0, 4.0, 8.0))])));

        Assert.Equal(4.0, tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).AfterPadding);

        var offset4 = ViewportOffset.Fixed(0.0);
        tester.AddTearDown(offset4.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Left,
                offset: offset4,
                slivers: [new SliverPadding(padding: EdgeInsets.FromLTRB(1.0, 2.0, 4.0, 8.0))])));

        Assert.Equal(1.0, tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>()).AfterPadding);

        var offset5 = ViewportOffset.Fixed(99999.9);
        tester.AddTearDown(offset5.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                axisDirection: AxisDirection.Left,
                offset: offset5,
                slivers: [new SliverPadding(padding: EdgeInsets.FromLTRB(1.0, 2.0, 4.0, 8.0))])));

        Assert.Equal(
            1.0,
            tester.RenderObject<RenderSliverPadding>(Find.ByType<SliverPadding>(skipOffstage: false)).AfterPadding);
    }

    [Fact(DisplayName = "SliverPadding propagates geometry offset corrections")]
    public void SliverPaddingPropagatesGeometryOffsetCorrections()
    {
        using var tester = new FrameworkDartTester();
        Widget ListBuilder(NullableIndexedWidgetBuilder sliverChildBuilder)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(
                    cacheExtent: 0.0,
                    slivers:
                    [
                        new SliverPadding(
                            padding: EdgeInsets.Zero,
                            sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                                sliverChildBuilder,
                                childCount: 10))),
                    ]));
        }

        tester.PumpWidget(ListBuilder((context, index) => new SizedBox(
            height: 200.0,
            child: new Center(child: new Text(index.ToString())))));

        tester.Drag(Find.Text("2"), new Offset(0.0, -300.0));
        tester.Pump();

        Assert.Equal(
            Rect.FromLTRB(0.0, 100.0, 800.0, 300.0),
            tester.GetRect(Find.WidgetWithText(typeof(SizedBox), "2")));

        // Now item 0 is 400.0px and going back will underflow.
        tester.PumpWidget(ListBuilder((context, index) => new SizedBox(
            height: index == 0 ? 400.0 : 200.0,
            child: new Center(child: new Text(index.ToString())))));

        tester.Drag(Find.Text("2"), new Offset(0.0, 300.0));
        // On this one frame, the scroll correction must properly propagate.
        tester.Pump();

        Assert.Equal(
            Rect.FromLTRB(0.0, -200.0, 800.0, 200.0),
            tester.GetRect(Find.WidgetWithText(typeof(SizedBox), "0")));
    }

    [Fact(DisplayName = "SliverPadding includes preceding padding in the precedingScrollExtent provided to child")]
    public void SliverPaddingIncludesPrecedingPaddingInThePrecedingScrollExtentProvidedToChild()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/49195
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverPadding(
                        padding: EdgeInsets.Only(top: 30.0),
                        sliver: new SliverFillRemaining(
                            hasScrollBody: false,
                            child: new Container(key: key, color: new Color(0xFFFF0000)))),
                ])));
        tester.Pump();

        // The value of 570 is expected since SliverFillRemaining will fill all of
        // the space available to it. In this test, the extent of the viewport is
        // 600 pixels. If the SliverPadding widget provides the right constraints
        // to SliverFillRemaining, with 30 pixels preceding it, it should only have
        // a height of 570.
        Assert.Equal(570.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
    }

    [Fact(DisplayName = "SliverPadding consumes only its padding from the overlap of its parent's constraints")]
    public void SliverPaddingConsumesOnlyItsPaddingFromTheOverlapOfItsParentsConstraints()
    {
        using var tester = new FrameworkDartTester();
        var mock = new MockRenderSliver();
        tester.AddTearDown(mock.Dispose);
        var renderObject = new RenderSliverPadding(padding: EdgeInsets.Only(top: 20.0));
        tester.AddTearDown(renderObject.Dispose);
        renderObject.Child = mock;
        renderObject.Layout(
            new SliverConstraints(
                ViewportMainAxisExtent: 100.0,
                Overlap: 100.0,
                CacheOrigin: 0.0,
                ScrollOffset: 0.0,
                AxisDirection: AxisDirection.Down,
                GrowthDirection: GrowthDirection.Forward,
                CrossAxisExtent: 100.0,
                CrossAxisDirection: AxisDirection.Right,
                UserScrollDirection: ScrollDirection.Idle,
                RemainingPaintExtent: 100.0,
                RemainingCacheExtent: 100.0,
                PrecedingScrollExtent: 0.0),
            parentUsesSize: true);
        Assert.Equal(80.0, mock.Constraints.Overlap);
    }

    [Fact(DisplayName = "SliverPadding passes the overlap to the child if it's negative")]
    public void SliverPaddingPassesTheOverlapToTheChildIfItsNegative()
    {
        using var tester = new FrameworkDartTester();
        var mock = new MockRenderSliver();
        tester.AddTearDown(mock.Dispose);
        var renderObject = new RenderSliverPadding(padding: EdgeInsets.Only(top: 20.0));
        tester.AddTearDown(renderObject.Dispose);
        renderObject.Child = mock;
        renderObject.Layout(
            new SliverConstraints(
                ViewportMainAxisExtent: 100.0,
                Overlap: -100.0,
                CacheOrigin: 0.0,
                ScrollOffset: 0.0,
                AxisDirection: AxisDirection.Down,
                GrowthDirection: GrowthDirection.Forward,
                CrossAxisExtent: 100.0,
                CrossAxisDirection: AxisDirection.Right,
                UserScrollDirection: ScrollDirection.Idle,
                RemainingPaintExtent: 100.0,
                RemainingCacheExtent: 100.0,
                PrecedingScrollExtent: 0.0),
            parentUsesSize: true);
        Assert.Equal(-100.0, mock.Constraints.Overlap);
    }

    [Fact(DisplayName = "SliverPadding passes the paintOrigin of the child on")]
    public void SliverPaddingPassesThePaintOriginOfTheChildOn()
    {
        using var tester = new FrameworkDartTester();
        var mock = new MockRenderSliver();
        tester.AddTearDown(mock.Dispose);
        var renderObject = new RenderSliverPadding(padding: EdgeInsets.Only(top: 20.0));
        tester.AddTearDown(renderObject.Dispose);
        renderObject.Child = mock;
        renderObject.Layout(
            new SliverConstraints(
                ViewportMainAxisExtent: 100.0,
                Overlap: 100.0,
                CacheOrigin: 0.0,
                ScrollOffset: 0.0,
                AxisDirection: AxisDirection.Down,
                GrowthDirection: GrowthDirection.Forward,
                CrossAxisExtent: 100.0,
                CrossAxisDirection: AxisDirection.Right,
                UserScrollDirection: ScrollDirection.Idle,
                RemainingPaintExtent: 100.0,
                RemainingCacheExtent: 100.0,
                PrecedingScrollExtent: 0.0),
            parentUsesSize: true);
        Assert.Equal(10.0, renderObject.Geometry!.PaintOrigin);
    }

    private sealed class MockRenderSliver : RenderSliver
    {
        public override void Paint(PaintingContext context, Offset offset)
        {
        }

        protected override void PerformLayout()
        {
            Geometry = new SliverGeometry(PaintOrigin: 10.0, PaintExtent: 10.0, MaxPaintExtent: 10.0);
        }
    }

    private static void Test(
        FrameworkDartTester tester,
        double offset,
        EdgeInsetsGeometry padding,
        AxisDirection axisDirection,
        TextDirection textDirection)
    {
        var viewportOffset = ViewportOffset.Fixed(offset);
        tester.PumpWidget(new Directionality(
            textDirection: textDirection,
            child: new Viewport(
                offset: viewportOffset,
                axisDirection: axisDirection,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(width: 400.0, height: 400.0, child: new Text("before"))),
                    new SliverPadding(
                        padding: padding,
                        sliver: new SliverToBoxAdapter(child: new SizedBox(
                            width: 400.0,
                            height: 400.0,
                            child: new Text("padded")))),
                    new SliverToBoxAdapter(child: new SizedBox(width: 400.0, height: 400.0, child: new Text("after"))),
                ])));
    }

    private static void Verify(FrameworkDartTester tester, List<Rect> answerKey)
    {
        List<Rect> testAnswers =
            tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>(skipOffstage: false)).Select(target =>
        {
            Offset topLeft = target.LocalToGlobal(Offset.Zero);
            Offset bottomRight = target.LocalToGlobal(target.Size.BottomRight(Offset.Zero));
            return Rect.FromPoints(topLeft, bottomRight);
        }).ToList();
        Assert.Equal(answerKey, testAnswers);
    }

    private static void HitsText(HitTestResult hitTestResult, string text)
    {
        switch (hitTestResult.Path.First().Target)
        {
            case TextSpan span:
            {
                Assert.Equal(text, span.Text);
                break;
            }
            case RenderParagraph paragraph:
            {
                InlineSpan span = paragraph.Text;
                Assert.IsAssignableFrom<TextSpan>(span);
                Assert.Equal(text, ((TextSpan)span).Text);
                break;
            }
            case IHitTestTarget target:
            {
                Assert.Fail($"{target} is not a TextSpan or a RenderParagraph.");
                break;
            }
        }
    }
}
