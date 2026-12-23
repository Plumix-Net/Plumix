using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/viewport_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ViewportUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Scrollable widget scrollDirection update test")]
    public void ScrollableWidgetScrollDirectionUpdateTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget BuildFrame(Axis axis)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.Square(
                    dimension: 100.0,
                    child: new SingleChildScrollView(
                        controller: controller,
                        scrollDirection: axis,
                        child: new SizedBox(width: 200.0, height: 200.0, child: SizedBox.Shrink())))));
        }

        tester.PumpWidget(BuildFrame(Axis.Vertical));
        Assert.Equal(0.0, controller.Position.Pixels);

        // Change the SingleChildScrollView.scrollDirection to horizontal.
        tester.PumpWidget(BuildFrame(Axis.Horizontal));
        Assert.Equal(0.0, controller.Position.Pixels);

        TestGesture gesture = tester.StartGesture(new Offset(400.0, 300.0), kind: PointerDeviceKind.Touch);
        // Drag in the vertical direction should not cause scrolling.
        gesture.MoveBy(new Offset(0.0, 10.0));
        Assert.Equal(0.0, controller.Position.Pixels);
        gesture.MoveBy(new Offset(0.0, -10.0));
        Assert.Equal(0.0, controller.Position.Pixels);

        // Drag in the horizontal direction should cause scrolling.
        gesture.MoveBy(new Offset(-10.0, 0.0));
        Assert.Equal(10.0, controller.Position.Pixels);
        gesture.MoveBy(new Offset(10.0, 0.0));
        Assert.Equal(0.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "Viewport getOffsetToReveal Sliver - up")]
    public void ViewportGetOffsetToRevealSliverUp()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        List<Widget> children = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new CustomScrollView(
                    controller: controller,
                    reverse: true,
                    slivers: Enumerable.Range(0, 20).Select<int, Widget>(i =>
                    {
                        Widget sliver = new SliverToBoxAdapter(child: new SizedBox(
                            height: 100.0,
                            child: new Text($"Tile {i}")));
                        children.Add(sliver);
                        return new SliverPadding(padding: EdgeInsets.Only(top: 22.0, bottom: 23.0), sliver: sliver);
                    }).ToList())))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5], skipOffstage: false));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        // Does not include the bottom padding of children[5] thus + 23 instead of + 22.
        Assert.Equal(5 * (100 + 22 + 23) + 23, revealed.Offset);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(5 * (100 + 22 + 23) + 23 - 100, revealed.Offset);

        // With rect specified.
        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(5 * (100 + 22 + 23) + 23 + (100 - 4), revealed.Offset);
        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-200 + 6 * (100 + 22 + 23) - 22 - 2, revealed.Offset);
    }

    [Fact(DisplayName = "Viewport getOffsetToReveal Sliver - up - reverse growth")]
    public void ViewportGetOffsetToRevealSliverUpReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        Key centerKey = new ValueKey<string>("center");
        var padding = EdgeInsets.Only(top: 22.0, bottom: 23.0);
        Widget centerSliver = new SliverPadding(
            key: centerKey,
            padding: padding,
            sliver: new SliverToBoxAdapter(child: new SizedBox(height: 100.0, child: new Text("Tile center"))));
        Widget lowerItem = new SizedBox(height: 100.0, child: new Text("Tile lower"));
        Widget lowerSliver = new SliverPadding(padding: padding, sliver: new SliverToBoxAdapter(child: lowerItem));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new CustomScrollView(
                    center: centerKey,
                    reverse: true,
                    slivers: [lowerSliver, centerSliver])))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(lowerItem, skipOffstage: false));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(-100 - 22, revealed.Offset);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(-100 - 22 - 100, revealed.Offset);

        // With rect specified.
        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-22 - 4, revealed.Offset);
        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-200 - 22 - 2, revealed.Offset);
    }

    [Fact(DisplayName = "Viewport getOffsetToReveal Sliver - left - reverse growth")]
    public void ViewportGetOffsetToRevealSliverLeftReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        Key centerKey = new ValueKey<string>("center");
        var padding = EdgeInsets.Only(left: 22.0, right: 23.0);
        Widget centerSliver = new SliverPadding(
            key: centerKey,
            padding: padding,
            sliver: new SliverToBoxAdapter(child: new SizedBox(width: 100.0, child: new Text("Tile center"))));
        Widget lowerItem = new SizedBox(width: 100.0, child: new Text("Tile lower"));
        Widget lowerSliver = new SliverPadding(padding: padding, sliver: new SliverToBoxAdapter(child: lowerItem));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new CustomScrollView(
                    scrollDirection: Axis.Horizontal,
                    center: centerKey,
                    reverse: true,
                    slivers: [lowerSliver, centerSliver])))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(lowerItem, skipOffstage: false));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(-100 - 22, revealed.Offset);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(-100 - 22 - 200, revealed.Offset);

        // With rect specified.
        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-22 - 3, revealed.Offset);
        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-300 - 22 - 1, revealed.Offset);
    }

    [Fact(DisplayName = "Viewport getOffsetToReveal Sliver - left")]
    public void ViewportGetOffsetToRevealSliverLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        List<Widget> children = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 300.0,
                width: 200.0,
                child: new CustomScrollView(
                    scrollDirection: Axis.Horizontal,
                    reverse: true,
                    controller: controller,
                    slivers: Enumerable.Range(0, 20).Select<int, Widget>(i =>
                    {
                        Widget sliver = new SliverToBoxAdapter(child: new SizedBox(
                            width: 100.0,
                            child: new Text($"Tile {i}")));
                        children.Add(sliver);
                        return new SliverPadding(padding: EdgeInsets.Only(left: 22.0, right: 23.0), sliver: sliver);
                    }).ToList())))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5], skipOffstage: false));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(5 * (100 + 22 + 23) + 23, revealed.Offset);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(5 * (100 + 22 + 23) + 23 - 100, revealed.Offset);

        // With rect specified.
        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(6 * (100 + 22 + 23) - 22 - 3, revealed.Offset);
        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTRB(1.0, 2.0, 3.0, 4.0));
        Assert.Equal(-200 + 6 * (100 + 22 + 23) - 22 - 1, revealed.Offset);
    }

    [Fact(DisplayName = "Nested Viewports showOnScreen")]
    public void NestedViewportsShowOnScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        var controllersX = Enumerable.Range(0, 10).Select<int, ScrollController>(i => new ScrollController(
            initialScrollOffset: 400.0)).ToList();
        var controllerY = new ScrollController(initialScrollOffset: 400.0);

        AddTearDown(() =>
        {
            controllerY.Dispose();
            foreach (var controller in controllersX)
            {
                controller.Dispose();
            }
        });

        var children = Enumerable.Range(0, 10).Select<int, List<Widget>>(
            y => Enumerable.Range(0, 10).Select<int, Widget>(x => new SizedBox(
                height: 100.0,
                width: 100.0,
                child: new Text($"{x},{y}"))).ToList()).ToList();

        /// Builds a grid:
        ///
        ///       <- x ->
        ///   0 1 2 3 4 5 6 7 8 9
        /// 0 c c c c c c c c c c
        /// 1 c c c c c c c c c c
        /// 2 c c c c c c c c c c
        /// 3 c c c c c c c c c c  y
        /// 4 c c c c v v c c c c
        /// 5 c c c c v v c c c c
        /// 6 c c c c c c c c c c
        /// 7 c c c c c c c c c c
        /// 8 c c c c c c c c c c
        /// 9 c c c c c c c c c c
        ///
        /// Each c is a 100x100 container, v are containers visible in initial
        /// viewport.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 200.0,
                child: new ListView(
                    controller: controllerY,
                    children: Enumerable.Range(0, 10).Select<int, Widget>(y => new SizedBox(
                        height: 100.0,
                        child: new ListView(
                            scrollDirection: Axis.Horizontal,
                            controller: controllersX[y],
                            children: children[y]))).ToList())))));

        // Already in viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][4], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllersX[4].Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllersX[4].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][4], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllersX[3].Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllersX[3].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][4], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllersX[6].Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllersX[6].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][3], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllersX[4].Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllersX[4].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][6], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllersX[4].Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllersX[4].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above and left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][3], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllersX[3].Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllersX[3].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][3], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllersX[6].Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllersX[6].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above and right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][6], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllersX[3].Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllersX[3].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][6], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllersX[6].Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllersX[6].JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and right of viewport with animations
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][6], skipOffstage: false)).ShowOnScreen(
            duration: TimeSpan.FromSeconds(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(tester.HasRunningAnimations);
        Assert.True(controllersX[6].Offset > 400.0);
        Assert.True(controllersX[6].Offset < 500.0);
        Assert.True(controllerY.Offset > 400.0);
        Assert.True(controllerY.Offset < 500.0);
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllersX[6].Offset);
        Assert.Equal(500.0, controllerY.Offset);
    }

    private readonly List<Widget> _children = Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
        height: 100.0,
        width: 300.0,
        child: new Text($"{i}"))).ToList();

    private void BuildNestedScroller(FrameworkDartTester tester, ScrollController inner, ScrollController outer)
    {
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new ListView(
                    controller: outer,
                    children:
                    [
                        new SizedBox(height: 200.0),
                        new SizedBox(
                            height: 200.0,
                            width: 300.0,
                            child: new ListView(controller: inner, children: _children)),
                        new SizedBox(height: 200.0),
                    ])))));
    }

    [Fact(DisplayName = "Nested viewports (same orientation) showOnScreen Reverse List showOnScreen")]
    public void ReverseListShowOnScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        const double screenHeight = 400.0;
        const double screenWidth = 400.0;
        const double itemHeight = screenHeight / 10.0;
        var centerKey = new ValueKey<string>("center");

        tester.View.DevicePixelRatio = 1.0;
        tester.View.PhysicalSize = new Size(screenWidth, screenHeight);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                center: centerKey,
                reverse: true,
                slivers:
                [
                    SliverList.Builder(
                        itemCount: 10,
                        itemBuilder: (context, index) => new SizedBox(
                            height: itemHeight,
                            child: new Text($"Item {-index - 1}"))),
                    SliverList.FromChildren(
                        key: centerKey,
                        children: [new SizedBox(height: itemHeight, child: new Text("Item 0"))]),
                    SliverList.Builder(
                        itemCount: 10,
                        itemBuilder: (context, index) => new SizedBox(
                            height: itemHeight,
                            child: new Text($"Item {index + 1}"))),
                ])));

        Finds.Nothing(Find.Text("Item -1"));

        RenderBox itemNeg1 = tester.RenderObject<RenderBox>(Find.Text("Item -1", skipOffstage: false));

        itemNeg1.ShowOnScreen(duration: TimeSpan.FromSeconds(1));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item -1"));
    }

    [Fact(DisplayName = "Nested viewports (same orientation) showOnScreen in view in inner, but not in outer")]
    public void InViewInInnerButNotInOuter()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController();
        var outer = new ScrollController();

        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[0], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(0.0, inner.Offset);
        Assert.Equal(100.0, outer.Offset);
    }

    [Fact(DisplayName = "Nested viewports (same orientation) showOnScreen not in view of neither inner nor outer")]
    public void NotInViewOfNeitherInnerNorOuter()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController();
        var outer = new ScrollController();

        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[4], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, inner.Offset);
        Assert.Equal(200.0, outer.Offset);
    }

    [Fact(DisplayName = "Nested viewports (same orientation) showOnScreen in view in inner and outer")]
    public void InViewInInnerAndOuter()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController(initialScrollOffset: 200.0);
        var outer = new ScrollController(initialScrollOffset: 200.0);

        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(200.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[2])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(200.0, inner.Offset);
    }

    [Fact(DisplayName = "Nested viewports (same orientation) showOnScreen inner shown in outer, but item not visible")]
    public void InnerShownInOuterButItemNotVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController(initialScrollOffset: 200.0);
        var outer = new ScrollController(initialScrollOffset: 200.0);

        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(200.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[5], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(400.0, inner.Offset);
    }

    [Fact(DisplayName =
        "Nested viewports (same orientation) showOnScreen inner half shown in outer, item only visible in inner")]
    public void InnerHalfShownInOuterItemOnlyVisibleInInner()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController();
        var outer = new ScrollController(initialScrollOffset: 100.0);

        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(100.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[1])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);
    }

    [Fact(DisplayName = "Nested Viewports showOnScreen with allowImplicitScrolling=false for inner viewport")]
    public void NestedViewportsShowOnScreenWithAllowImplicitScrollingFalseForInnerViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/20893.
        List<Widget> slivers = null!;
        var controllerX = new ScrollController();
        var controllerY = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 200.0,
                child: new ListView(
                    controller: controllerY,
                    children:
                    [
                        new SizedBox(height: 150.0),
                        new SizedBox(
                            height: 100.0,
                            child: new ListView(
                                physics: new PageScrollPhysics(),
                                scrollDirection: Axis.Horizontal,
                                controller: controllerX,
                                children: slivers = [new Container(width: 150.0), new Container(width: 150.0)])),
                        new SizedBox(height: 150.0),
                    ])))));

        tester.RenderObject<RenderObject>(Find.ByWidget(slivers[1])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controllerX.Offset);
        Assert.Equal(50.0, controllerY.Offset);
    }

    [Fact(DisplayName = "Nested Viewports showOnScreen on Sliver with allowImplicitScrolling=false for inner viewport")]
    public void NestedViewportsShowOnScreenOnSliverWithAllowImplicitScrollingFalseForInnerViewpo()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget sliver = null!;
        var controllerX = new ScrollController();
        var controllerY = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 200.0,
                child: new ListView(
                    controller: controllerY,
                    children:
                    [
                        new SizedBox(height: 150.0),
                        new SizedBox(
                            height: 100.0,
                            child: new CustomScrollView(
                                physics: new PageScrollPhysics(),
                                scrollDirection: Axis.Horizontal,
                                controller: controllerX,
                                slivers:
                                [
                                    new SliverPadding(
                                        padding: EdgeInsets.All(25.0),
                                        sliver: new SliverToBoxAdapter(child: new Container(width: 100.0))),
                                    new SliverPadding(
                                        padding: EdgeInsets.All(25.0),
                                        sliver: sliver = new SliverToBoxAdapter(child: new Container(width: 100.0))),
                                ])),
                        new SizedBox(height: 150.0),
                    ])))));

        tester.RenderObject<RenderObject>(Find.ByWidget(sliver)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controllerX.Offset);
        Assert.Equal(25.0, controllerY.Offset);
    }

    [Fact(DisplayName = "Viewport showOnScreen with objects larger than viewport")]
    public void ViewportShowOnScreenWithObjectsLargerThanViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> children = null!;
        var controller = new ScrollController(initialScrollOffset: 300.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    controller: controller,
                    children: children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
                        height: 300.0,
                        child: new Text($"Tile {i}"))).ToList())))));

        Assert.Equal(300.0, controller.Offset);

        // Already aligned with leading edge, nothing happens.
        tester.RenderObject<RenderObject>(Find.ByWidget(children[1], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controller.Offset);

        // Above leading edge aligns trailing edges
        tester.RenderObject<RenderObject>(Find.ByWidget(children[0], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(100.0, controller.Offset);

        // Below trailing edge aligns leading edges
        tester.RenderObject<RenderObject>(Find.ByWidget(children[1], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controller.Offset);

        controller.JumpTo(250.0);
        tester.PumpAndSettle();
        Assert.Equal(250.0, controller.Offset);

        // Partly visible across leading edge aligns trailing edges
        tester.RenderObject<RenderObject>(Find.ByWidget(children[0], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(100.0, controller.Offset);

        controller.JumpTo(150.0);
        tester.PumpAndSettle();
        Assert.Equal(150.0, controller.Offset);

        // Partly visible across trailing edge aligns leading edges
        tester.RenderObject<RenderObject>(Find.ByWidget(children[1], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controller.Offset);
    }

    // Dart's `testFloatingHeaderShowOnScreen`, which main() calls for both axes with `animated: true`.
    private static readonly Key HeaderKey = new ValueKey<string>("header");
    private readonly ScrollController _floatingController = new(initialScrollOffset: 300.0);
    private List<Widget> _floatingChildren = [];

    private Finder PumpFloatingHeader(
        FrameworkDartTester tester,
        Axis axis,
        Key? sliverKey = null,
        bool delegateKey = true,
        bool reversed = false,
        PersistentHeaderShowOnScreenConfiguration? configuration = null)
    {
        var floatingHeader = new SliverPersistentHeader(
            key: sliverKey,
            pinned: true,
            floating: true,
            @delegate: new TestSliverPersistentHeaderDelegate(
                minExtent: 100,
                maxExtent: 300,
                key: delegateKey ? HeaderKey : null,
                vsync: new TestVSync(),
                showOnScreenConfiguration: configuration ?? new PersistentHeaderShowOnScreenConfiguration()));
        _floatingChildren = Enumerable.Range(0, 20)
            .Select(i => i == 10
                ? (Widget)floatingHeader
                : new SliverToBoxAdapter(
                    key: i == 19 ? new ValueKey<string>("19") : null,
                    child: new SizedBox(height: 300.0, width: 300, child: new Text($"Tile {i}"))))
            .ToList();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(
                child: SizedBox.Square(
                    dimension: 400.0,
                    child: new CustomScrollView(
                        scrollDirection: axis,
                        center: reversed ? new ValueKey<string>("19") : null,
                        controller: _floatingController,
                        slivers: _floatingChildren)))));
        return Find.ByKey(HeaderKey, skipOffstage: false);
    }

    private static double MainAxisExtent(FrameworkDartTester tester, Finder finder, Axis axis)
    {
        RenderObject renderObject = tester.RenderObject<RenderObject>(finder);
        if (renderObject is RenderSliver sliver)
        {
            return sliver.Geometry!.PaintExtent;
        }

        Size size = ((RenderBox)renderObject).Size;
        return axis == Axis.Horizontal ? size.Width : size.Height;
    }

    private void JumpFloating(FrameworkDartTester tester, double offset)
    {
        _floatingController.JumpTo(offset);
        tester.PumpAndSettle();
    }

    private static void ShowHeader(
        FrameworkDartTester tester,
        Finder finder,
        Rect rect,
        bool withDescendant = true,
        TimeSpan duration = default)
    {
        RenderObject renderObject = tester.RenderObject<RenderObject>(finder);
        renderObject.ShowOnScreen(
            descendant: withDescendant ? renderObject : null,
            rect: rect,
            duration: duration);
    }

    private void ExpectFloating(FrameworkDartTester tester, Finder finder, Axis axis, double offset, double extent)
    {
        Assert.Equal(offset, _floatingController.Offset);
        Assert.Equal(extent, MainAxisExtent(tester, finder, axis));
    }

    [Theory(DisplayName = "Floating header showOnScreen RenderViewportBase.showOnScreen")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreen(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(tester, axis);
        JumpFloating(tester, 300.0 * 15);
        Assert.True(MainAxisExtent(tester, header, axis) < 300);

        // The persistent header is pinned to the leading edge thus still visible, the viewport should not scroll.
        ShowHeader(tester, header, Offset.Zero & new Size(300, 300));
        tester.PumpAndSettle();
        // The header expands but doesn't move.
        ExpectFloating(tester, header, axis, 300.0 * 15, 300);

        // The rect specifies that the persistent header needs to be 1 pixel away from the leading edge of the
        // viewport. Ignore the 1 pixel, the viewport should not scroll.
        ShowHeader(tester, header, new Offset(-1, -1) & new Size(300, 300));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 300);
    }

    [Theory(DisplayName = "Floating header showOnScreen RenderViewportBase.showOnScreen twice almost instantly")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreenTwiceAlmostInstantly(Axis axis)
    {
        // Regression test for https://github.com/flutter/flutter/issues/137901
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(tester, axis);
        JumpFloating(tester, 300.0 * 15);
        Assert.True(MainAxisExtent(tester, header, axis) < 300);

        // When the animation has forward status and the second showOnScreen is called, the new animation won't start.
        ShowHeader(tester, header, Offset.Zero & new Size(150, 150), duration: TimeSpan.FromSeconds(3));
        tester.Pump(TimeSpan.FromSeconds(1));

        ShowHeader(tester, header, Offset.Zero & new Size(300, 300));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 150);
    }

    [Theory(DisplayName = "Floating header showOnScreen RenderViewportBase.showOnScreen but no child")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreenButNoChild(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(tester, axis, sliverKey: HeaderKey, delegateKey: false);
        JumpFloating(tester, 300.0 * 15);
        Assert.True(MainAxisExtent(tester, header, axis) < 300);

        ShowHeader(tester, header, Offset.Zero & new Size(300, 300), withDescendant: false);
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 300);

        ShowHeader(tester, header, new Offset(-1, -1) & new Size(300, 300), withDescendant: false);
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 300);
    }

    [Theory(DisplayName = "Floating header showOnScreen RenderViewportBase.showOnScreen with maxShowOnScreenExtent")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreenWithMaxShowOnScreenExtent(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(
            tester,
            axis,
            configuration: new PersistentHeaderShowOnScreenConfiguration(maxShowOnScreenExtent: 200));
        JumpFloating(tester, 300.0 * 15);
        // childExtent was initially 100.
        Assert.Equal(100, MainAxisExtent(tester, header, axis));

        ShowHeader(tester, header, Offset.Zero & new Size(300, 300));
        tester.PumpAndSettle();
        // It would have expanded to 300 but maxShowOnScreenExtent is 200, preventing it from doing so.
        ExpectFloating(tester, header, axis, 300.0 * 15, 200);

        // ignoreLeading still works.
        ShowHeader(tester, header, new Offset(-1, -1) & new Size(300, 300));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 200);

        // Move the viewport so that its childExtent reaches 250.
        JumpFloating(tester, 300.0 * 10 + 50.0);
        Assert.Equal(250, MainAxisExtent(tester, header, axis));

        // Doesn't move, doesn't expand or shrink, leading still ignored.
        ShowHeader(tester, header, new Offset(-1, -1) & new Size(300, 300));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 10 + 50.0, 250);
    }

    [Theory(DisplayName = "Floating header showOnScreen RenderViewportBase.showOnScreen with minShowOnScreenExtent")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreenWithMinShowOnScreenExtent(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(
            tester,
            axis,
            configuration: new PersistentHeaderShowOnScreenConfiguration(minShowOnScreenExtent: 200));
        JumpFloating(tester, 300.0 * 15);
        // childExtent was initially 100.
        Assert.Equal(100, MainAxisExtent(tester, header, axis));

        ShowHeader(tester, header, Offset.Zero & new Size(110, 110));
        tester.PumpAndSettle();
        // It would have expanded to 110 but minShowOnScreenExtent is 200, preventing it from doing so.
        ExpectFloating(tester, header, axis, 300.0 * 15, 200);

        // ignoreLeading still works.
        ShowHeader(tester, header, new Offset(-1, -1) & new Size(110, 110));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 15, 200);

        // Move the viewport so that its childExtent reaches 250.
        JumpFloating(tester, 300.0 * 10 + 50.0);
        Assert.Equal(250, MainAxisExtent(tester, header, axis));

        // Doesn't move, doesn't expand or shrink, leading still ignored.
        ShowHeader(tester, header, new Offset(-1, -1) & new Size(110, 110));
        tester.PumpAndSettle();
        ExpectFloating(tester, header, axis, 300.0 * 10 + 50.0, 250);
    }

    [Theory(DisplayName =
        "Floating header showOnScreen RenderViewportBase.showOnScreen should not scroll if the rect is already "
        + "visible, even if it does not scroll linearly (reversed order version)")]
    [InlineData(Axis.Vertical)]
    [InlineData(Axis.Horizontal)]
    public void FloatingHeaderShowOnScreenShouldNotScrollIfTheRectIsAlreadyVisibleReversed(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        Finder header = PumpFloatingHeader(tester, axis, reversed: true);
        JumpFloating(tester, -300.0 * 15);

        // The persistent header is pinned to the leading edge thus still visible, the viewport should not scroll.
        tester.RenderObject<RenderObject>(header).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(-300.0 * 15, _floatingController.Offset);

        // children[9] will be partially obstructed by the persistent header, the viewport should scroll to reveal
        // it: 8 preceding headers, the viewport's height, the shrunk pinned header and 100 obstructed pixels.
        JumpFloating(tester, -8 * 300.0 - 400.0 - 200.0 - 100.0);

        tester.RenderObject<RenderObject>(Find.ByWidget(_floatingChildren[9], skipOffstage: false)).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(-8 * 300.0 - 400.0 - 200.0, _floatingController.Offset);
    }

    private sealed class TestSliverPersistentHeaderDelegate(
        double minExtent,
        double maxExtent,
        Key? key,
        ITickerProvider? vsync,
        PersistentHeaderShowOnScreenConfiguration showOnScreenConfiguration) : SliverPersistentHeaderDelegate
    {
        public override double MaxExtent => maxExtent;

        public override double MinExtent => minExtent;

        public override ITickerProvider? Vsync => vsync;

        public override PersistentHeaderShowOnScreenConfiguration? ShowOnScreenConfiguration =>
            showOnScreenConfiguration;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent) =>
            SizedBox.Expand(key: key);

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => true;
    }

    private EdgeInsets _padding = EdgeInsets.FromLTRB(22.0, 22.0, 34.0, 34.0);

    private Key _centerKey = new ValueKey<string>("5");

    private Widget BuildList(Axis axis, bool reverse = false, bool reverseGrowth = false)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 400.0,
                child: new CustomScrollView(
                    scrollDirection: axis,
                    reverse: reverse,
                    center: reverseGrowth ? _centerKey : null,
                    slivers: Enumerable.Range(0, 6).Select<int, Widget>(i => new SliverPadding(
                        key: i == 5 ? _centerKey : null,
                        padding: _padding,
                        sliver: new SliverToBoxAdapter(child: new Container(
                            padding: _padding,
                            height: 300.0,
                            width: 300.0,
                            child: new Text($"Tile {i}"))))).ToList()))));
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion up, forward growth")]
    public void UpForwardGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Vertical, reverse: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 5", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal((300.0 + _padding.Horizontal) * 5.0 + 34.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion up, reverse growth")]
    public void UpReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Vertical, reverse: true, reverseGrowth: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 0", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal(-(300.0 + _padding.Horizontal) * 5.0 + 34.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion right, forward growth")]
    public void RightForwardGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Horizontal));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 5", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal((300.0 + _padding.Horizontal) * 5.0 + 22.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion right, reverse growth")]
    public void RightReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Horizontal, reverseGrowth: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 0", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal(-(300.0 + _padding.Horizontal) * 5.0 + 22.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion down, forward growth")]
    public void DownForwardGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Vertical));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 5", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal((300.0 + _padding.Horizontal) * 5.0 + 22.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion down, reverse growth")]
    public void DownReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Vertical, reverseGrowth: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 0", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal(-(300.0 + _padding.Horizontal) * 5.0 + 22.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion left, forward growth")]
    public void LeftForwardGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Horizontal, reverse: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 5", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal((300.0 + _padding.Horizontal) * 5.0 + 34.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName =
        "RenderViewport getOffsetToReveal renderBox to sliver coordinates conversion left, reverse growth")]
    public void LeftReverseGrowth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildList(axis: Axis.Horizontal, reverse: true, reverseGrowth: true));
        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.Text("Tile 0", skipOffstage: false));
        double revealOffset = viewport.GetOffsetToReveal(target, 0.0).Offset;
        Assert.Equal(-(300.0 + _padding.Horizontal) * 5.0 + 34.0 * 2.0, revealOffset);
    }

    [Fact(DisplayName = "RenderViewportBase.showOnScreen reports the correct targetRect")]
    public void RenderViewportBaseShowOnScreenReportsTheCorrectTargetRect()
    {
        using FrameworkDartTester tester = CreateTester();
        var innerController = new ScrollController();
        var outerController = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 300.0,
                child: new CustomScrollView(
                    cacheExtent: 0.0,
                    controller: outerController,
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(
                            height: 300.0,
                            child: new CustomScrollView(
                                controller: innerController,
                                slivers: Enumerable.Range(0, 5)
                                    .Select<int, Widget>(i => new SliverToBoxAdapter(child: new SizedBox(
                                    height: 300.0,
                                    child: new Text($"Tile {i}")))).ToList()))),
                        new SliverToBoxAdapter(child: new SizedBox(height: 300.0, child: new Text("hidden"))),
                    ])))));

        tester.RenderObject<RenderObject>(Find.WidgetWithText(typeof(SizedBox), "Tile 1", skipOffstage: false).First)
            .ShowOnScreen();
        tester.PumpAndSettle();
        // The inner viewport scrolls to reveal the 2nd tile.
        Assert.Equal(300.0, innerController.Offset);
        Assert.Equal(0.0, outerController.Offset);
    }

    private static Widget BuildNestedWidget(Axis a1 = Axis.Vertical, Axis a2 = Axis.Horizontal)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ListView(
                scrollDirection: a1,
                children: Enumerable.Range(0, 10).Select<int, Widget>(y => new ListView(scrollDirection: a2))
                    .ToList())));
    }

    private static void ExpectFlutterError(Widget widget, FrameworkDartTester tester, string message)
    {
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = error => errors.Add(error);
        try
        {
            tester.PumpWidget(widget);
        }
        finally
        {
            FlutterError.OnError = oldHandler;
        }
        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        Assert.Equal(message, ((FlutterError)errors[0].Exception).ToStringDeep());
    }

    [DebugOnlyFact(DisplayName = "unbounded constraints control test Horizontal viewport was given unbounded height")]
    public void HorizontalViewportWasGivenUnboundedHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterError(
            widget: BuildNestedWidget(),
            tester: tester,
            message: "FlutterError\n"
                + "   Horizontal viewport was given unbounded height.\n"
                + "   Viewports expand in the cross axis to fill their container and\n"
                + "   constrain their children to match their extent in the cross axis.\n"
                + "   In this case, a horizontal viewport was given an unlimited amount\n"
                + "   of vertical space in which to expand.\n");
    }

    [DebugOnlyFact(DisplayName = "unbounded constraints control test Horizontal viewport was given unbounded width")]
    public void HorizontalViewportWasGivenUnboundedWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterError(
            widget: BuildNestedWidget(Axis.Horizontal),
            tester: tester,
            message: "FlutterError\n"
                + "   Horizontal viewport was given unbounded width.\n"
                + "   Viewports expand in the scrolling direction to fill their\n"
                + "   container. In this case, a horizontal viewport was given an\n"
                + "   unlimited amount of horizontal space in which to expand. This\n"
                + "   situation typically happens when a scrollable widget is nested\n"
                + "   inside another scrollable widget.\n"
                + "   If this widget is always nested in a scrollable widget there is\n"
                + "   no need to use a viewport because there will always be enough\n"
                + "   horizontal space for the children. In this case, consider using a\n"
                + "   Row or Wrap instead. Otherwise, consider using a CustomScrollView\n"
                + "   to concatenate arbitrary slivers into a single scrollable.\n");
    }

    [DebugOnlyFact(DisplayName = "unbounded constraints control test Vertical viewport was given unbounded width")]
    public void VerticalViewportWasGivenUnboundedWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterError(
            widget: BuildNestedWidget(Axis.Horizontal, Axis.Vertical),
            tester: tester,
            message: "FlutterError\n"
                + "   Vertical viewport was given unbounded width.\n"
                + "   Viewports expand in the cross axis to fill their container and\n"
                + "   constrain their children to match their extent in the cross axis.\n"
                + "   In this case, a vertical viewport was given an unlimited amount\n"
                + "   of horizontal space in which to expand.\n");
    }

    [DebugOnlyFact(DisplayName = "unbounded constraints control test Vertical viewport was given unbounded height")]
    public void VerticalViewportWasGivenUnboundedHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        ExpectFlutterError(
            widget: BuildNestedWidget(Axis.Vertical, Axis.Vertical),
            tester: tester,
            message: "FlutterError\n"
                + "   Vertical viewport was given unbounded height.\n"
                + "   Viewports expand in the scrolling direction to fill their\n"
                + "   container. In this case, a vertical viewport was given an\n"
                + "   unlimited amount of vertical space in which to expand. This\n"
                + "   situation typically happens when a scrollable widget is nested\n"
                + "   inside another scrollable widget.\n"
                + "   If this widget is always nested in a scrollable widget there is\n"
                + "   no need to use a viewport because there will always be enough\n"
                + "   vertical space for the children. In this case, consider using a\n"
                + "   Column or Wrap instead. Otherwise, consider using a\n"
                + "   CustomScrollView to concatenate arbitrary slivers into a single\n"
                + "   scrollable.\n");
    }

    [DebugOnlyFact(DisplayName = "Viewport debugThrowIfNotCheckingIntrinsics() control test")]
    public void ViewportDebugThrowIfNotCheckingIntrinsicsControlTest()
    {
        var renderViewport = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero());
        FlutterError error = null!;
        try
        {
            renderViewport.GetMinIntrinsicHeight(0.0);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.Equal(
            "FlutterError\n"
                + "   RenderViewport does not support returning intrinsic dimensions.\n"
                + "   Calculating the intrinsic dimensions would require instantiating\n"
                + "   every child of the viewport, which defeats the point of viewports\n"
                + "   being lazy.\n"
                + "   If you are merely trying to shrink-wrap the viewport in the main\n"
                + "   axis direction, consider a RenderShrinkWrappingViewport render\n"
                + "   object (ShrinkWrappingViewport widget), which achieves that\n"
                + "   effect without implementing the intrinsic dimension API.\n",
            error.ToStringDeep());

        var renderShrinkWrappingViewport = new RenderShrinkWrappingViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero());
        try
        {
            renderShrinkWrappingViewport.GetMinIntrinsicHeight(0.0);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.Equal(
            "FlutterError\n"
                + "   RenderShrinkWrappingViewport does not support returning intrinsic\n"
                + "   dimensions.\n"
                + "   Calculating the intrinsic dimensions would require instantiating\n"
                + "   every child of the viewport, which defeats the point of viewports\n"
                + "   being lazy.\n"
                + "   If you are merely trying to shrink-wrap the viewport in the main\n"
                + "   axis direction, you should be able to achieve that effect by just\n"
                + "   giving the viewport loose constraints, without needing to measure\n"
                + "   its intrinsic dimensions.\n",
            error.ToStringDeep());
    }

    private readonly List<int> _paintLog = [];

    private Widget MakeSliver(int i)
    {
        return new SliverToBoxAdapter(
            key: new ValueKey<int>(i),
            child: new CustomPaint(
                painter: new TestCustomPainter() { OnPaint = (_, _) => _paintLog.Add(i) },
                child: new Text($"Item {i}")));
    }

    [Fact(DisplayName = "Viewport paint order default (firstIsTop)")]
    public void DefaultFirstIsTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                center: new ValueKey<int>(2),
                anchor: 0.5,
                slivers: Enumerable.Range(0, 5).Select<int, Widget>(MakeSliver).ToList())));

        // First sliver paints last, over other slivers; last sliver paints first.
        Assert.Equal((int[])[4, 3, 2, 1, 0], _paintLog);
    }

    [Fact(DisplayName = "Viewport paint order lastIsTop")]
    public void LastIsTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                paintOrder: SliverPaintOrder.LastIsTop,
                center: new ValueKey<int>(2),
                anchor: 0.5,
                slivers: Enumerable.Range(0, 5).Select<int, Widget>(MakeSliver).ToList())));

        // Last sliver paints last, over other slivers; first sliver paints first.
        Assert.Equal((int[])[0, 1, 2, 3, 4], _paintLog);
    }

    private static Widget ViewportHitTestOrderMakeSliver(int i)
    {
        return new AllOverlapSliver(key: new ValueKey<int>(i), id: i);
    }

    [Fact(DisplayName = "Viewport hit-test order default (firstIsTop)")]
    public void ViewportHitTestOrderDefaultFirstIsTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                center: new ValueKey<int>(2),
                anchor: 0.5,
                slivers: Enumerable.Range(0, 5).Select<int, Widget>(ViewportHitTestOrderMakeSliver).ToList())));

        HitTestResult result = tester.HitTestOnBinding(new Offset(400.0, 300.0));
        Assert.Equal(
            (int[])[0, 1, 2, 3, 4],
            result.Path.Select(e => e.Target).Select(
                t => (t as RenderAllOverlapSliver)?.Id).OfType<int>());
    }

    [Fact(DisplayName = "Viewport hit-test order lastIsTop")]
    public void ViewportHitTestOrderLastIsTop()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                paintOrder: SliverPaintOrder.LastIsTop,
                center: new ValueKey<int>(2),
                anchor: 0.5,
                slivers: Enumerable.Range(0, 5).Select<int, Widget>(ViewportHitTestOrderMakeSliver).ToList())));

        HitTestResult result = tester.HitTestOnBinding(new Offset(400.0, 300.0));
        Assert.Equal(
            (int[])[4, 3, 2, 1, 0],
            result.Path.Select(e => e.Target).Select(
                t => (t as RenderAllOverlapSliver)?.Id).OfType<int>());
    }

    private static Widget BuildSimpleShrinkWrap(
        ScrollController? controller = null,
        Axis scrollDirection = Axis.Vertical,
        ScrollPhysics? physics = null)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: ListView.Builder(
                    controller: controller,
                    physics: physics,
                    scrollDirection: scrollDirection,
                    shrinkWrap: true,
                    itemBuilder: (context, index) => new SizedBox(
                        height: 50.0,
                        width: 50.0,
                        child: new Text($"Item {index}")),
                    itemCount: 20,
                    itemExtent: 50.0)));
    }

    private static Widget BuildClippingShrinkWrap(ScrollController controller, bool constrain = false)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ColoredBox(
                    color: new Color(0xFF000000),
                    child: new Column(
                        children:
                        [
                            new Opacity(
                                opacity: 0.5,
                                child: new Container(height: 100.0, color: new Color(0xFF00B0FF))),
                            new Container(
                                height: constrain ? 150.0 : null,
                                color: new Color(0xFFF44336),
                                child: ListView.Builder(
                                    controller: controller,
                                    shrinkWrap: true,
                                    physics: new BouncingScrollPhysics(parent: new AlwaysScrollableScrollPhysics()),
                                    itemBuilder: (context, index) => new Text($"Item {index}"),
                                    itemCount: 10)),
                            new Opacity(
                                opacity: 0.5,
                                child: new Container(height: 100.0, color: new Color(0xFF00B0FF))),
                        ]))));
    }

    [Fact(DisplayName = "Overscrolling RenderShrinkWrappingViewport constrained viewport correctly clips overflow")]
    public void ConstrainedViewportCorrectlyClipsOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/89717
        var controller = new ScrollController();

        tester.PumpWidget(BuildClippingShrinkWrap(controller, constrain: true));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        Assert.Equal(226.0, tester.GetTopLeft(Find.Text("Item 9")).Dy);

        // Overscroll
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Item 0")),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(-100.0, controller.Offset);
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        Assert.Equal(226.0, tester.GetTopLeft(Find.Text("Item 9")).Dy);
    }

    [Fact(DisplayName = "Overscrolling RenderShrinkWrappingViewport correctly clips overflow without constraints")]
    public void CorrectlyClipsOverflowWithoutConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/89717
        var controller = new ScrollController();

        tester.PumpWidget(BuildClippingShrinkWrap(controller));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        Assert.Equal(226.0, tester.GetTopLeft(Find.Text("Item 9")).Dy);

        // Overscroll
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Item 0")),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(-100.0, controller.Offset);
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        Assert.Equal(226.0, tester.GetTopLeft(Find.Text("Item 9")).Dy);
    }

    [Theory(DisplayName =
        "Overscrolling RenderShrinkWrappingViewport allows overscrolling on default platforms - vertical")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AllowsOverscrollingOnDefaultPlatformsVertical(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10949
        // Scrollables should overscroll by default on iOS and macOS
        var controller = new ScrollController();

        tester.PumpWidget(BuildSimpleShrinkWrap(controller: controller));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        // Check overscroll at both ends
        // Start
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, 25.0));
        tester.Pump();
        Assert.Equal(-25.0, controller.Offset);
        Assert.Equal(25.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);

        // End
        double maxExtent = controller.Position.MaxScrollExtent;
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(600.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);

        overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, -25.0));
        tester.Pump();
        Assert.True(controller.Offset > maxExtent);
        Assert.Equal(575.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(600.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);
    }

    [Theory(DisplayName =
        "Overscrolling RenderShrinkWrappingViewport allows overscrolling on default platforms - horizontal")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AllowsOverscrollingOnDefaultPlatformsHorizontal(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10949
        // Scrollables should overscroll by default on iOS and macOS
        var controller = new ScrollController();

        tester.PumpWidget(BuildSimpleShrinkWrap(controller: controller, scrollDirection: Axis.Horizontal));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);
        // Check overscroll at both ends
        // Start
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(25.0, 0.0));
        tester.Pump();
        Assert.Equal(-25.0, controller.Offset);
        Assert.Equal(25.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);

        // End
        double maxExtent = controller.Position.MaxScrollExtent;
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(800.0, tester.GetTopRight(Find.Text("Item 19")).Dx);

        overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(-25.0, 0.0));
        tester.Pump();
        Assert.True(controller.Offset > maxExtent);
        Assert.Equal(775.0, tester.GetTopRight(Find.Text("Item 19")).Dx);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(800.0, tester.GetTopRight(Find.Text("Item 19")).Dx);
    }

    [Fact(DisplayName = "Overscrolling RenderShrinkWrappingViewport allows overscrolling per physics - vertical")]
    public void AllowsOverscrollingPerPhysicsVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10949
        // Scrollables should overscroll when the scroll physics allow
        var controller = new ScrollController();

        tester.PumpWidget(BuildSimpleShrinkWrap(controller: controller, physics: new BouncingScrollPhysics()));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        // Check overscroll at both ends
        // Start
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, 25.0));
        tester.Pump();
        Assert.Equal(-25.0, controller.Offset);
        Assert.Equal(25.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dy);

        // End
        double maxExtent = controller.Position.MaxScrollExtent;
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(600.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);

        overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(0.0, -25.0));
        tester.Pump();
        Assert.True(controller.Offset > maxExtent);
        Assert.Equal(575.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(600.0, tester.GetBottomLeft(Find.Text("Item 19")).Dy);
    }

    [Fact(DisplayName = "Overscrolling RenderShrinkWrappingViewport allows overscrolling per physics - horizontal")]
    public void AllowsOverscrollingPerPhysicsHorizontal()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10949
        // Scrollables should overscroll when the scroll physics allow
        var controller = new ScrollController();

        tester.PumpWidget(BuildSimpleShrinkWrap(
            controller: controller,
            scrollDirection: Axis.Horizontal,
            physics: new BouncingScrollPhysics()));
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);
        // Check overscroll at both ends
        // Start
        TestGesture overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(25.0, 0.0));
        tester.Pump();
        Assert.Equal(-25.0, controller.Offset);
        Assert.Equal(25.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text("Item 0")).Dx);

        // End
        double maxExtent = controller.Position.MaxScrollExtent;
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(800.0, tester.GetTopRight(Find.Text("Item 19")).Dx);

        overscrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        overscrollGesture.MoveBy(new Offset(-25.0, 0.0));
        tester.Pump();
        Assert.True(controller.Offset > maxExtent);
        Assert.Equal(775.0, tester.GetTopRight(Find.Text("Item 19")).Dx);
        overscrollGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(maxExtent, controller.Offset);
        Assert.Equal(800.0, tester.GetTopRight(Find.Text("Item 19")).Dx);
    }

    [Theory(DisplayName = "Handles infinite constraints when TargetPlatform is iOS or macOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void HandlesInfiniteConstraintsWhenTargetPlatformIsIOSOrMacOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/45866
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Column(
                    crossAxisAlignment: CrossAxisAlignment.Start,
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children:
                    [
                        new GridView(
                            shrinkWrap: true,
                            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(
                                crossAxisCount: 3,
                                childAspectRatio: 3.0,
                                mainAxisSpacing: 3.0,
                                crossAxisSpacing: 3.0),
                            children: [new Text("a"), new Text("b"), new Text("c")]),
                    ]))));

        Finds.OneWidget(Find.Text("b"));
        tester.Drag(Find.Text("b"), new Offset(0.0, 200.0));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Viewport describeApproximateClip respects clipBehavior")]
    public void ViewportDescribeApproximateClipRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                clipBehavior: Clip.None,
                slivers: [new SliverToBoxAdapter(child: new SizedBox(width: 20.0, height: 20.0))])));
        RenderViewport viewport = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.None, viewport.ClipBehavior);
        bool visited = false;
        viewport.VisitChildren(child =>
        {
            visited = true;
            Assert.Null(viewport.InvokeDescribeApproximatePaintClip((RenderSliver)child));
        });
        Assert.True(visited);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers: [new SliverToBoxAdapter(child: new SizedBox(width: 20.0, height: 20.0))])));
        viewport = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.HardEdge, viewport.ClipBehavior);
        visited = false;
        viewport.VisitChildren(child =>
        {
            visited = true;
            Assert.Equal(
                Offset.Zero & viewport.Size,
                viewport.InvokeDescribeApproximatePaintClip((RenderSliver)child));
        });
        Assert.True(visited);
    }

    [DebugOnlyFact(DisplayName = "Shrinkwrapping viewport asserts bounded cross axis")]
    public void ShrinkwrappingViewportAssertsBoundedCrossAxis()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errors = [];
        FlutterError.OnError = error => errors.Add(error);
        // Vertical
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                scrollDirection: Axis.Horizontal,
                children: [new ListView(shrinkWrap: true, children: [SizedBox.Square(dimension: 500.0)])])));

        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        var error = (FlutterError)errors[0].Exception;
        Assert.Contains("Viewports expand in the cross axis to fill their container", error.ToString());
        errors.Clear();

        // Horizontal
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new ListView(
                        scrollDirection: Axis.Horizontal,
                        shrinkWrap: true,
                        children: [SizedBox.Square(dimension: 500.0)]),
                ])));

        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        error = (FlutterError)errors[0].Exception;
        Assert.Contains("Viewports expand in the cross axis to fill their container", error.ToString());
        errors.Clear();

        // No children
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(scrollDirection: Axis.Horizontal, children: [new ListView(shrinkWrap: true)])));

        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        error = (FlutterError)errors[0].Exception;
        Assert.Contains("Viewports expand in the cross axis to fill their container", error.ToString());
        errors.Clear();
    }

    [DebugOnlyFact(DisplayName = "RenderViewport maxLayoutCycles depends on the number of children")]
    public void RenderViewportMaxLayoutCyclesDependsOnTheNumberOfChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        void ExpectFlutterError(Widget widget, FrameworkDartTester tester)
        {
            List<FlutterErrorDetails> errors = [];
            FlutterExceptionHandler? oldHandler = FlutterError.OnError;
            FlutterError.OnError = error => errors.Add(error);
            try
            {
                tester.PumpWidget(widget);
            }
            finally
            {
                FlutterError.OnError = oldHandler;
            }
            Assert.NotEmpty(errors);
            Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        }

        Widget BuildWidget(int sliverCount, int correctionsCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(
                    slivers: Enumerable.Range(0, sliverCount).Select<int, Widget>(_ => new ScrollOffsetCorrectionSliver(
                        correctionsCount: correctionsCount)).ToList()));
        }

        // 5 correction per child will pass.
        tester.PumpWidget(BuildWidget(sliverCount: 30, correctionsCount: 5));

        // 15 correction per child will throw exception.
        ExpectFlutterError(widget: BuildWidget(sliverCount: 1, correctionsCount: 15), tester: tester);
    }

    private sealed class TestCustomPainter : CustomPainter
    {
        public Action<Canvas, Size>? OnPaint { get; set; }

        public override void Paint(Canvas canvas, Size size)
        {
            if (OnPaint != null)
            {
                OnPaint!(canvas, size);
            }
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate)
        {
            return true;
        }
    }

    private sealed class AllOverlapSliver : LeafRenderObjectWidget
    {
        public int Id { get; }

        public AllOverlapSliver(int id, Key? key = null) : base(key: key)
        {
            Id = id;
        }

        public override RenderObject CreateRenderObject(BuildContext context) => new RenderAllOverlapSliver(Id);
    }

    private sealed class RenderAllOverlapSliver : RenderSliver
    {
        public int Id { get; }

        public RenderAllOverlapSliver(int id)
        {
            Id = id;
        }

        protected override void PerformLayout()
        {
            Geometry = new SliverGeometry(
                PaintExtent: Constraints.RemainingPaintExtent,
                MaxPaintExtent: Constraints.RemainingPaintExtent,
                LayoutExtent: 0.0);
        }

        public override bool HitTest(SliverHitTestResult result, double mainAxisPosition, double crossAxisPosition)
        {
            if (mainAxisPosition >= 0.0
                && mainAxisPosition < Geometry!.HitTestExtent
                && crossAxisPosition >= 0.0
                && crossAxisPosition < Constraints.CrossAxisExtent)
            {
                result.Add(new SliverHitTestEntry(
                    this,
                    mainAxisPosition: mainAxisPosition,
                    crossAxisPosition: crossAxisPosition));
            }
            return false;
        }
    }

    private sealed class RenderScrollOffsetCorrectionSliver : RenderSliver
    {
        internal int _correctionCount = 0;

        protected override void PerformLayout()
        {
            if (_correctionCount > 0)
            {
                --_correctionCount;
                Geometry = new SliverGeometry(ScrollOffsetCorrection: 1.0);
                return;
            }
            const double extent = 5.0;
            double paintedChildSize = CalculatePaintOffset(Constraints, from: 0.0, to: extent);
            double cacheExtent = CalculateCacheOffset(Constraints, from: 0.0, to: extent);

            Geometry = new SliverGeometry(
                ScrollExtent: extent,
                PaintExtent: paintedChildSize,
                MaxPaintExtent: extent,
                CacheExtent: cacheExtent);
        }
    }

    private sealed class ScrollOffsetCorrectionSliver : SingleChildRenderObjectWidget
    {
        public int CorrectionsCount { get; }

        public ScrollOffsetCorrectionSliver(int correctionsCount)
        {
            CorrectionsCount = correctionsCount;
        }

        public override RenderScrollOffsetCorrectionSliver CreateRenderObject(BuildContext context)
        {
            var sliver = new RenderScrollOffsetCorrectionSliver();
            sliver._correctionCount = CorrectionsCount;
            return sliver;
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            base.UpdateRenderObject(context, ((RenderScrollOffsetCorrectionSliver)renderObject));
            ((RenderScrollOffsetCorrectionSliver)renderObject).MarkNeedsLayout();
            ((RenderScrollOffsetCorrectionSliver)renderObject)._correctionCount = CorrectionsCount;
        }
    }
}
