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

// Dart parity source: flutter/packages/flutter/test/widgets/single_child_scroll_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SingleChildScrollViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SingleChildScrollView overflow and clipRect test")]
    public void SingleChildScrollViewOverflowAndClipRectTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // the test widowSize is Size(800.0, 600.0)
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(child: new Container(height: 600.0))));

        // 1st, check that the render object has received the default clip behavior.
        RenderSingleChildViewport renderObject = tester.AllRenderObjects.OfType<RenderSingleChildViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);
        // ignore: avoid_dynamic_calls
        // 2nd, height == widow.height test: check that the painting context does not call pushClipRect .
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.None, context.ClipBehavior);

        // 3rd, height overflow test: check that the painting context call pushClipRect.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(child: new Container(height: 600.1))));
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        // 4th, width == widow.width test: check that the painting context do not call pushClipRect.
        context = new TestClipPaintingContext();
        Assert.Equal(Clip.None, context.ClipBehavior);
        // initial value
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(scrollDirection: Axis.Horizontal, child: new Container(width: 800.0))));
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.None, context.ClipBehavior);

        // 5th, width overflow test: check that the painting context call pushClipRect.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(scrollDirection: Axis.Horizontal, child: new Container(width: 800.1))));
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);
    }

    [Fact(DisplayName = "SingleChildScrollView respects clipBehavior")]
    public void SingleChildScrollViewRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new SingleChildScrollView(child: new Container(height: 2000.0)));

        // 1st, check that the render object has received the default clip behavior.
        RenderSingleChildViewport renderObject = tester.AllRenderObjects.OfType<RenderSingleChildViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);
        // ignore: avoid_dynamic_calls
        // 2nd, check that the painting context has received the default clip behavior.
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        // 3rd, check that the underlying Scrollable has the same clipBehavior
        // Regression test for https://github.com/flutter/flutter/issues/133330
        Finder scrollable = Find.ByWidgetPredicate(widget => widget is Scrollable);
        Assert.Equal(Clip.HardEdge, ((Scrollable)tester.Widget<Widget>(scrollable)).ClipBehavior);

        // 4th, pump a new widget to check that the render object can update its clip behavior.
        tester.PumpWidget(new SingleChildScrollView(
            clipBehavior: Clip.AntiAlias,
            child: new Container(height: 2000.0)));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
        // ignore: avoid_dynamic_calls
        // 5th, check that a non-default clip behavior can be sent to the painting context.
        renderObject.Paint(context, Offset.Zero);
        // ignore: avoid_dynamic_calls
        Assert.Equal(Clip.AntiAlias, context.ClipBehavior);

        // 6th, check that the underlying Scrollable has the same clipBehavior
        // Regression test for https://github.com/flutter/flutter/issues/133330
        scrollable = Find.ByWidgetPredicate(widget => widget is Scrollable);
        Assert.Equal(Clip.AntiAlias, ((Scrollable)tester.Widget<Widget>(scrollable)).ClipBehavior);
    }

    [Fact(DisplayName = "SingleChildScrollView control test")]
    public void SingleChildScrollViewControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new SingleChildScrollView(child: new Container(
            height: 2000.0,
            color: new Color(0xFF00FF00))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.Equal(Offset.Zero, box.LocalToGlobal(Offset.Zero));

        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(-200.0, -200.0));

        Assert.Equal(new Offset(0.0, -200.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Changing controllers changes scroll position")]
    public void ChangingControllersChangesScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TestScrollController();

        tester.PumpWidget(new SingleChildScrollView(child: new Container(
            height: 2000.0,
            color: new Color(0xFF00FF00))));

        tester.PumpWidget(new SingleChildScrollView(
            controller: controller,
            child: new Container(height: 2000.0, color: new Color(0xFF00FF00))));

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        Assert.IsAssignableFrom<TestScrollPosition>(scrollable.Position);
    }

    [Fact(DisplayName = "Sets PrimaryScrollController when primary")]
    public void SetsPrimaryScrollControllerWhenPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryScrollController = new ScrollController();
        tester.PumpWidget(new PrimaryScrollController(
            controller: primaryScrollController,
            child: new SingleChildScrollView(
                primary: true,
                child: new Container(height: 2000.0, color: new Color(0xFF00FF00)))));

        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        Assert.Equal(primaryScrollController, scrollable.Controller);
    }

    [Fact(DisplayName = "Vertical SingleChildScrollViews are not primary by default")]
    public void VerticalSingleChildScrollViewsAreNotPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new SingleChildScrollView();
        Assert.Null(view.Primary);
    }

    [Fact(DisplayName = "Horizontal SingleChildScrollViews are not primary by default")]
    public void HorizontalSingleChildScrollViewsAreNotPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var view = new SingleChildScrollView(scrollDirection: Axis.Horizontal);
        Assert.Null(view.Primary);
    }

    [Fact(DisplayName = "SingleChildScrollViews with controllers are not primary by default")]
    public void SingleChildScrollViewsWithControllersAreNotPrimaryByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        var view = new SingleChildScrollView(controller: controller);
        Assert.Null(view.Primary);
    }

    [Theory(DisplayName = "Vertical SingleChildScrollViews use PrimaryScrollController by default on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalSingleChildScrollViewsUsePrimaryScrollControllerByDefaultOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new SingleChildScrollView(),
            controller: controller));
        Assert.True(controller.HasClients);
    }

    [Theory(DisplayName = "Vertical SingleChildScrollViews don't use PrimaryScrollController by default on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void VerticalSingleChildScrollViewsDontUsePrimaryScrollControllerByDefaultOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(PrimaryScrollControllerBoilerplate(
            child: new SingleChildScrollView(),
            controller: controller));
        Assert.False(controller.HasClients);
    }

    [Fact(DisplayName = "Nested scrollables have a null PrimaryScrollController")]
    public void NestedScrollablesHaveANullPrimaryScrollController()
    {
        using FrameworkDartTester tester = CreateTester();
        var innerKey = new ValueKey<string>("inner");
        var primaryScrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PrimaryScrollController(
                controller: primaryScrollController,
                child: new SingleChildScrollView(
                    primary: true,
                    child: new Container(
                        constraints: new BoxConstraints(MaxHeight: 200.0),
                        child: new ListView(key: innerKey, primary: true))))));

        Scrollable innerScrollable = tester.Widget<Scrollable>(Find.Descendant(
            of: Find.ByKey(innerKey),
            matching: Find.ByType<Scrollable>()));
        Assert.Null(innerScrollable.Controller);
    }

    [Fact(DisplayName = "SingleChildScrollView semantics")]
    public void SingleChildScrollViewSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                controller: controller,
                child: new Column(
                    children: Enumerable.Range(0, 30).Select<int, Widget>(i => new SizedBox(
                        height: 200.0,
                        child: new Text($"Tile {i}"))).ToList()))));

        List<TestSemantics> GenerateSemanticsChildren(int startHidden = -1, int endHidden = 30)
        {
            List<TestSemantics> children = [];
            for (int index = 0; index < 30; index += 1)
            {
                bool isHidden = index <= startHidden || index >= endHidden;
                children.Add(new TestSemantics(
                    label: $"Tile {index}",
                    textDirection: TextDirection.Ltr,
                    flags: isHidden ? SemanticsFlags.IsHidden : 0));
            }
            return children;
        }

        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(
                        flags: SemanticsFlags.HasImplicitScrolling,
                        actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                        children: GenerateSemanticsChildren(endHidden: 3)),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        controller.JumpTo(3000.0);
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(
                        flags: SemanticsFlags.HasImplicitScrolling,
                        actions: SemanticsActions.ScrollUp
                            | SemanticsActions.ScrollDown
                            | SemanticsActions.ScrollToOffset,
                        children: GenerateSemanticsChildren(startHidden: 14, endHidden: 18)),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        controller.JumpTo(6000.0);
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(
                        flags: SemanticsFlags.HasImplicitScrolling,
                        actions: SemanticsActions.ScrollDown | SemanticsActions.ScrollToOffset,
                        children: GenerateSemanticsChildren(startHidden: 26)),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SingleChildScrollView semantics clips cover entire child vertical")]
    public void SingleChildScrollViewSemanticsClipsCoverEntireChildVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        var scrollView = new UniqueKey();
        var childBox = new UniqueKey();
        const double length = 10000.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                key: scrollView,
                controller: controller,
                child: new SizedBox(key: childBox, height: length))));
        RenderObject scrollRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(scrollView));
        IRenderAbstractViewport? viewport = null;
        void FindsRenderViewPort(RenderObject child)
        {
            if (viewport != null)
            {
                return;
            }
            if (child is IRenderAbstractViewport)
            {
                viewport = (IRenderAbstractViewport)child;
                return;
            }
            child.VisitChildren(FindsRenderViewPort);
        }

        scrollRenderObject.VisitChildren(FindsRenderViewPort);
        Assert.NotNull(viewport);
        RenderObject childRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(childBox));
        Rect semanticsClip = ((RenderObject)viewport!).InvokeDescribeSemanticsClip(childRenderObject)!.Value;
        Assert.Equal(length, semanticsClip.Size.Height);

        controller.JumpTo(2000.0);
        tester.Pump();
        semanticsClip = ((RenderObject)viewport!).InvokeDescribeSemanticsClip(childRenderObject)!.Value;
        Assert.Equal(length, semanticsClip.Size.Height);
    }

    [Fact(DisplayName = "SingleChildScrollView semantics clips cover entire child")]
    public void SingleChildScrollViewSemanticsClipsCoverEntireChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        var scrollView = new UniqueKey();
        var childBox = new UniqueKey();
        const double length = 10000.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                key: scrollView,
                scrollDirection: Axis.Horizontal,
                controller: controller,
                child: new SizedBox(key: childBox, width: length))));
        RenderObject scrollRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(scrollView));
        IRenderAbstractViewport? viewport = null;
        void FindsRenderViewPort(RenderObject child)
        {
            if (viewport != null)
            {
                return;
            }
            if (child is IRenderAbstractViewport)
            {
                viewport = (IRenderAbstractViewport)child;
                return;
            }
            child.VisitChildren(FindsRenderViewPort);
        }

        scrollRenderObject.VisitChildren(FindsRenderViewPort);
        Assert.NotNull(viewport);
        RenderObject childRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(childBox));
        Rect semanticsClip = ((RenderObject)viewport!).InvokeDescribeSemanticsClip(childRenderObject)!.Value;
        Assert.Equal(length, semanticsClip.Size.Width);

        controller.JumpTo(2000.0);
        tester.Pump();
        semanticsClip = ((RenderObject)viewport!).InvokeDescribeSemanticsClip(childRenderObject)!.Value;
        Assert.Equal(length, semanticsClip.Size.Width);
    }

    [Fact(DisplayName = "SingleChildScrollView getOffsetToReveal - will not assert on axis mismatch")]
    public void SingleChildScrollViewGetOffsetToRevealWillNotAssertOnAxisMismatch()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        List<Widget> children = null!;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new SingleChildScrollView(
                    controller: controller,
                    child: new Column(
                        children: children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
                            height: 100.0,
                            width: 300.0,
                            child: new Text($"Tile {i}"))).ToList()))))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5]));
        viewport.GetOffsetToReveal(target, 0.0, axis: Axis.Horizontal);
    }

    [Fact(DisplayName = "SingleChildScrollView getOffsetToReveal - down")]
    public void SingleChildScrollViewGetOffsetToRevealDown()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        List<Widget> children = null!;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new SingleChildScrollView(
                    controller: controller,
                    child: new Column(
                        children: children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
                            height: 100.0,
                            width: 300.0,
                            child: new Text($"Tile {i}"))).ToList()))))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5]));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(500.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 300.0, 100.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(400.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 100.0, 300.0, 100.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(540.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(40.0, 0.0, 10.0, 10.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(350.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(40.0, 190.0, 10.0, 10.0), revealed.Rect);
    }

    [Fact(DisplayName = "SingleChildScrollView getOffsetToReveal - up")]
    public void SingleChildScrollViewGetOffsetToRevealUp()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        var children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
            height: 100.0,
            width: 300.0,
            child: new Text($"Tile {i}"))).ToList();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new SingleChildScrollView(
                    controller: controller,
                    reverse: true,
                    child: new Column(children: children.AsEnumerable().Reverse().ToList()))))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5]));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(500.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 100.0, 300.0, 100.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(400.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 300.0, 100.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(550.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(40.0, 190.0, 10.0, 10.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(360.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(40.0, 0.0, 10.0, 10.0), revealed.Rect);
    }

    [Fact(DisplayName = "SingleChildScrollView getOffsetToReveal - right")]
    public void SingleChildScrollViewGetOffsetToRevealRight()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        List<Widget> children = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 300.0,
                width: 200.0,
                child: new SingleChildScrollView(
                    scrollDirection: Axis.Horizontal,
                    controller: controller,
                    child: new Row(
                        children: children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
                            height: 300.0,
                            width: 100.0,
                            child: new Text($"Tile {i}"))).ToList()))))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5]));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(500.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 300.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(400.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(100.0, 0.0, 100.0, 300.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(540.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 40.0, 10.0, 10.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(350.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(190.0, 40.0, 10.0, 10.0), revealed.Rect);
    }

    [Fact(DisplayName = "SingleChildScrollView getOffsetToReveal - left")]
    public void SingleChildScrollViewGetOffsetToRevealLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);
        var children = Enumerable.Range(0, 20).Select<int, Widget>(i => new SizedBox(
            height: 300.0,
            width: 100.0,
            child: new Text($"Tile {i}"))).ToList();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 300.0,
                width: 200.0,
                child: new SingleChildScrollView(
                    scrollDirection: Axis.Horizontal,
                    reverse: true,
                    controller: controller,
                    child: new Row(children: children.AsEnumerable().Reverse().ToList()))))));

        IRenderAbstractViewport viewport = tester.AllRenderObjects.OfType<IRenderAbstractViewport>().First();

        RenderObject target = tester.RenderObject<RenderObject>(Find.ByWidget(children[5]));
        RevealedOffset revealed = viewport.GetOffsetToReveal(target, 0.0);
        Assert.Equal(500.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(100.0, 0.0, 100.0, 300.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0);
        Assert.Equal(400.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 300.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 0.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(550.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(190.0, 40.0, 10.0, 10.0), revealed.Rect);

        revealed = viewport.GetOffsetToReveal(target, 1.0, rect: Rect.FromLTWH(40.0, 40.0, 10.0, 10.0));
        Assert.Equal(360.0, revealed.Offset);
        Assert.Equal(Rect.FromLTWH(0.0, 40.0, 10.0, 10.0), revealed.Rect);
    }

    [Fact(DisplayName = "Nested SingleChildScrollView showOnScreen")]
    public void NestedSingleChildScrollViewShowOnScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        var children = Enumerable.Range(0, 10).Select<int, List<Widget>>(
            x => Enumerable.Range(0, 10).Select<int, Widget>(y => new SizedBox(
                key: new UniqueKey(),
                height: 100.0,
                width: 100.0)).ToList()).ToList();
        ScrollController controllerX = null!;
        AddTearDown(() => controllerX.Dispose());
        ScrollController controllerY = null!;
        AddTearDown(() => controllerY.Dispose());

        /// Builds a gird:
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
                child: new SingleChildScrollView(
                    controller: controllerY = new ScrollController(initialScrollOffset: 400.0),
                    child: new SingleChildScrollView(
                        controller: controllerX = new ScrollController(initialScrollOffset: 400.0),
                        scrollDirection: Axis.Horizontal,
                        child: new Column(
                            children: children.Select(widgets => new Row(children: widgets)).ToList())))))));

        Assert.Equal(400.0, controllerX.Offset);
        Assert.Equal(400.0, controllerY.Offset);

        // Already in viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][4])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllerX.Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][4])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllerX.Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][4])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, controllerX.Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][3])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllerX.Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[4][6])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllerX.Offset);
        Assert.Equal(400.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above and left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][3])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllerX.Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and left of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][3])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(300.0, controllerX.Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Above and right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[3][6])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllerX.Offset);
        Assert.Equal(300.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and right of viewport
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][6])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllerX.Offset);
        Assert.Equal(500.0, controllerY.Offset);

        controllerX.JumpTo(400.0);
        controllerY.JumpTo(400.0);
        tester.PumpAndSettle();

        // Below and right of viewport with animations
        tester.RenderObject<RenderObject>(Find.ByWidget(children[6][6])).ShowOnScreen(
            duration: TimeSpan.FromSeconds(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(tester.HasRunningAnimations);
        Assert.True(controllerX.Offset > 400.0);
        Assert.True(controllerX.Offset < 500.0);
        Assert.True(controllerY.Offset > 400.0);
        Assert.True(controllerY.Offset < 500.0);
        tester.PumpAndSettle();
        Assert.Equal(500.0, controllerX.Offset);
        Assert.Equal(500.0, controllerY.Offset);
    }

    private List<Widget> _children = null!;

    private void BuildNestedScroller(
        FrameworkDartTester tester,
        ScrollController? inner = null,
        ScrollController? outer = null)
    {
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                width: 300.0,
                child: new SingleChildScrollView(
                    controller: outer,
                    child: new Column(
                        children:
                        [
                            new SizedBox(height: 200.0),
                            new SizedBox(
                                height: 200.0,
                                width: 300.0,
                                child: new SingleChildScrollView(
                                    controller: inner,
                                    child: new Column(
                                        children: _children =
                                            Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
                                            height: 100.0,
                                            width: 300.0,
                                            child: new Text($"{i}"))).ToList()))),
                            new SizedBox(height: 200.0),
                        ]))))));
    }

    [Fact(DisplayName =
        "Nested SingleChildScrollView (same orientation) showOnScreen in view in inner, but not in outer")]
    public void InViewInInnerButNotInOuter()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController();
        var outer = new ScrollController();
        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[0])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(0.0, inner.Offset);
        Assert.Equal(100.0, outer.Offset);
    }

    [Fact(DisplayName =
        "Nested SingleChildScrollView (same orientation) showOnScreen not in view of neither inner nor outer")]
    public void NotInViewOfNeitherInnerNorOuter()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController();
        var outer = new ScrollController();
        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[5])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(400.0, inner.Offset);
        Assert.Equal(200.0, outer.Offset);
    }

    [Fact(DisplayName = "Nested SingleChildScrollView (same orientation) showOnScreen in view in inner and outer")]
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

    [Fact(DisplayName =
        "Nested SingleChildScrollView (same orientation) showOnScreen inner shown in outer, but item not visible")]
    public void InnerShownInOuterButItemNotVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new ScrollController(initialScrollOffset: 200.0);
        var outer = new ScrollController(initialScrollOffset: 200.0);
        BuildNestedScroller(tester: tester, inner: inner, outer: outer);
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(200.0, inner.Offset);

        tester.RenderObject<RenderObject>(Find.ByWidget(_children[5])).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(200.0, outer.Offset);
        Assert.Equal(400.0, inner.Offset);
    }

    [Fact(DisplayName =
        "Nested SingleChildScrollView (same orientation) showOnScreen inner half shown in outer, item only "
        + "visible in inner")]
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

    [Fact(DisplayName = "keyboardDismissBehavior tests")]
    public void KeyboardDismissBehaviorTests()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNodes = Enumerable.Range(0, 50).Select<int, FocusNode>(i => new FocusNode()).ToList();
        AddTearDown(() =>
        {
            foreach (var node in focusNodes)
            {
                node.Dispose();
            }
        });

        void Boilerplate(ScrollViewKeyboardDismissBehavior behavior)
        {
            tester.PumpWidget(new TestWidgetsApp(home: new SingleChildScrollView(
                padding: EdgeInsets.Zero,
                keyboardDismissBehavior: behavior,
                child: new Column(
                    children: focusNodes.Select(focusNode => new SizedBox(
                        height: 50.0,
                        child: new TestTextField(focusNode: focusNode))).ToList()))));
        }

        // ScrollViewKeyboardDismissBehavior.onDrag dismiss keyboard on drag
        Boilerplate(ScrollViewKeyboardDismissBehavior.OnDrag);

        Finder finder = Find.ByType<EditableText>().First;
        EditableText textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.False(textField.FocusNode.HasFocus);

        // ScrollViewKeyboardDismissBehavior.manual does no dismiss the keyboard
        Boilerplate(ScrollViewKeyboardDismissBehavior.Manual);

        finder = Find.ByType<EditableText>().First;
        textField = tester.Widget<EditableText>(finder);
        tester.ShowKeyboard(finder);
        Assert.True(textField.FocusNode.HasFocus);

        tester.Drag(finder, new Offset(0.0, -40.0));
        tester.PumpAndSettle();
        Assert.True(textField.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "SingleChildScrollView does not crash at zero area")]
    public void SingleChildScrollViewDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SingleChildScrollView(
            child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SingleChildScrollView>()));
    }

    private sealed class TestScrollPosition : ScrollPositionWithSingleContext
    {
        public TestScrollPosition(
            ScrollPhysics physics,
            IScrollContext state,
            double initialPixels = default,
            ScrollPosition? oldPosition =
                null) : base(context: state, physics: physics, initialPixels: initialPixels, oldPosition: oldPosition)
        {
        }
    }

    private sealed class TestScrollController : ScrollController
    {
        public override ScrollPosition CreateScrollPosition(
            ScrollPhysics physics,
            IScrollContext context,
            ScrollPosition? oldPosition)
        {
            return new TestScrollPosition(
                physics: physics,
                state: context,
                initialPixels: InitialScrollOffset,
                oldPosition: oldPosition);
        }
    }

    private static Widget PrimaryScrollControllerBoilerplate(Widget child, ScrollController controller)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(controller: controller, child: child)));
    }
}
