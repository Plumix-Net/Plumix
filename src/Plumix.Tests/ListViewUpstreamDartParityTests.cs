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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ListView.builder respects findChildIndexCallback")]
    public void ListViewBuilderRespectsFindChildIndexCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        bool finderCalled = false;
        int itemCount = 7;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setState) =>
            {
                stateSetter = setState;
                return ListView.Builder(
                    itemCount: itemCount,
                    itemBuilder: (_, index) => new Container(key: new ValueKey<string>($"{index}"), height: 2000.0),
                    findChildIndexCallback: key =>
                    {
                        finderCalled = true;
                        return null;
                    });
            })));
        Assert.False(finderCalled);

        // Trigger update.
        stateSetter(() => itemCount = 77);
        tester.Pump();

        Assert.True(finderCalled);
    }

    [Fact(DisplayName = "ListView.separated respects findChildIndexCallback")]
    public void ListViewSeparatedRespectsFindChildIndexCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        bool finderCalled = false;
        int itemCount = 7;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setState) =>
            {
                stateSetter = setState;
                return ListView.Separated(
                    itemCount: itemCount,
                    itemBuilder: (_, index) => new Container(key: new ValueKey<string>($"{index}"), height: 2000.0),
                    findChildIndexCallback: key =>
                    {
                        finderCalled = true;
                        return null;
                    },
                    separatorBuilder: (_, _) => new SizedBox());
            })));
        Assert.False(finderCalled);

        // Trigger update.
        stateSetter(() => itemCount = 77);
        tester.Pump();

        Assert.True(finderCalled);
    }

    [Fact(DisplayName = "ListView default control")]
    public void ListViewDefaultControl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ListView(itemExtent: 100.0))));
    }

    [Fact(DisplayName = "ListView large scroll jump")]
    public void ListViewLargeScrollJump()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> log = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 200.0,
                children: Enumerable.Range(0, 20).Select<int, Widget>(i => new Builder(builder: context =>
                {
                    log.Add(i);
                    return new Text($"{i}");
                })).ToList())));

        Assert.Equal((int[])[0, 1, 2, 3, 4], log);
        log.Clear();

        ScrollableState state = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        ScrollPosition position = state.Position;
        position.JumpTo(2025.0);

        Assert.Empty(log);
        tester.Pump();

        Assert.Equal((int[])[8, 9, 10, 11, 12, 13, 14], log);
        log.Clear();

        position.JumpTo(975.0);

        Assert.Empty(log);
        tester.Pump();

        Assert.Equal((int[])[7, 6, 5, 4, 3], log);
        log.Clear();
    }

    [Fact(DisplayName = "ListView large scroll jump and keepAlive first child not keepAlive")]
    public void ListViewLargeScrollJumpAndKeepAliveFirstChildNotKeepAlive()
    {
        using FrameworkDartTester tester = CreateTester();
        void CheckAndScroll(string zero = "0:false")
        {
            Finds.OneWidget(Find.Text(zero));
            Finds.OneWidget(Find.Text("1:false"));
            Finds.OneWidget(Find.Text("2:false"));
            Finds.OneWidget(Find.Text("3:true"));
            Finds.Nothing(Find.Text("116:false"));
            ScrollableState state = tester.State<ScrollableState>(Find.ByType<Scrollable>());
            ScrollPosition position = state.Position;
            position.JumpTo(1025.0);

            tester.Pump();

            Finds.Nothing(Find.Text(zero));
            Finds.Nothing(Find.Text("1:false"));
            Finds.Nothing(Find.Text("2:false"));
            Finds.OneWidget(Find.Text("3:true", skipOffstage: false));
            Finds.OneWidget(Find.Text("116:false"));

            tester.TapAt(new Offset(100.0, 100.0));
            position.JumpTo(0.0);
            tester.Pump();
            tester.Pump();

            Finds.OneWidget(Find.Text(zero));
            Finds.OneWidget(Find.Text("1:false"));
            Finds.OneWidget(Find.Text("2:false"));
            Finds.OneWidget(Find.Text("3:true"));
        }

        tester.PumpWidget(new StatefulListView(i => i > 2 && i % 3 == 0));
        CheckAndScroll();

        tester.PumpWidget(new StatefulListView(i => i % 3 == 0));
        CheckAndScroll("0:true");
    }

    [Fact(DisplayName = "ListView can build out of underflow")]
    public void ListViewCanBuildOutOfUnderflow()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(itemExtent: 100.0)));

        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 100.0,
                children: Enumerable.Range(0, 2).Select<int, Widget>(i => new Text($"{i}")).ToList())));

        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 100.0,
                children: Enumerable.Range(0, 5).Select<int, Widget>(i => new Text($"{i}")).ToList())));

        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    [Fact(DisplayName = "ListView can build out of overflow padding")]
    public void ListViewCanBuildOutOfOverflowPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new ListView(
                padding: EdgeInsets.All(8.0),
                children: [new Text("padded", textDirection: TextDirection.Ltr)])))));
        Finds.OneWidget(Find.Text("padded", skipOffstage: false));
    }

    [Fact(DisplayName = "ListView with itemExtent in unbounded context")]
    public void ListViewWithItemExtentInUnboundedContext()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(child: new ListView(
                itemExtent: 100.0,
                shrinkWrap: true,
                children: Enumerable.Range(0, 20).Select<int, Widget>(i => new Text($"{i}")).ToList()))));

        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("19"));
    }

    [Fact(DisplayName = "ListView with shrink wrap in bounded context correctly uses cache extent")]
    public void ListViewWithShrinkWrapInBoundedContextCorrectlyUsesCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(
                height: 400.0,
                child: new ListView(
                    itemExtent: 100.0,
                    shrinkWrap: true,
                    children: Enumerable.Range(0, 20).Select<int, Widget>(i => new Text($"Text {i}")).ToList()))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 5")),
            SemanticsMatchers.MatchesSemantics());
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 6", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 7", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 8", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "ListView hidden items should stay hidden if their semantics are updated")]
    public void ListViewHiddenItemsShouldStayHiddenIfTheirSemanticsAreUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(
                height: 400.0,
                child: new ListView(
                    itemExtent: 100.0,
                    shrinkWrap: true,
                    children: Enumerable.Range(0, 20).Select<int, Widget>(i => new Text($"Text {i}")).ToList()))));
        // Scrollable maybe be marked dirty after layout.
        tester.PumpAndSettle();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 5")),
            SemanticsMatchers.MatchesSemantics());
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 6", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 7", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 8", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));

        // Marks Text 6 semantics as dirty.
        RenderObject text6 = tester.RenderObject<RenderObject>(Find.Text("Text 6", skipOffstage: false));
        text6.MarkNeedsSemanticsUpdate();

        // Verify the semantics is still hidden.
        tester.Pump();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Text 6", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(isHidden: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "ListView automatically pad MediaQuery on axis")]
    public void ListViewAutomaticallyPadMediaQueryOnAxis()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsets? innerMediaQueryPadding = null;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(30.0)),
                child: new ListView(
                    children:
                    [
                        new Text("top", textDirection: TextDirection.Ltr),
                        new Builder(builder: context =>
                        {
                            innerMediaQueryPadding = MediaQuery.PaddingOf(context);
                            return new Container();
                        }),
                    ]))));
        // Automatically apply the top/bottom padding into sliver.
        Assert.Equal(30.0, tester.GetTopLeft(Find.Text("top")).Dy);
        // Leave left/right padding as is for children.
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 30.0), innerMediaQueryPadding);
    }

    [Fact(DisplayName = "ListView clips if overflow is smaller than cacheExtent")]
    public void ListViewClipsIfOverflowIsSmallerThanCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/17426.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    cacheExtent: 500.0,
                    children:
                    [
                        new Container(height: 90.0),
                        new Container(height: 110.0),
                        new Container(height: 80.0),
                    ])))));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "ListView allows touch on children when reaching an edge and over-scrolling / settling")]
    public void ListViewAllowsTouchOnChildrenWhenReachingAnEdgeAndOverScrollingSettling()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;
        var controller = new ScrollController();

        var frame = TimeSpan.FromMilliseconds(16);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                controller: controller,
                physics: new BouncingScrollPhysics(),
                itemCount: 15,
                itemBuilder: (context, index) => new GestureDetector(
                    onTap: () => tapped = true,
                    child: new SizedBox(height: 100.0, child: new Text($"Item {index}"))))));

        // Tapping on an item in an idle scrollable should register the tap
        tester.Tap(Find.Text("Item 0"));
        Assert.True(tapped);
        tapped = false;

        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, 80.0), 1000.0);
        // Pump a few frames to ensure the scrollable is in an over-scrolled state
        for (int i = 0; i < 5; i++)
        {
            tester.Pump(frame);
        }

        Assert.True(controller.Offset < 0.0);

        // Tapping on an item in an over-scrolled state should register the tap
        tester.Tap(Find.Text("Item 1"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);

        // Tapping on an item in an idle scrollable should register the tap
        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;

        // Jump somewhere in the middle of the list
        controller.JumpTo(101.0);
        Assert.Equal(101.0, controller.Offset);

        tester.Tap(Find.Text("Item 3"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();

        // Strong fling down, to over-scroll the list at the top
        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, 500.0), 5000.0);

        for (int i = 0; i < 5; i++)
        {
            tester.Pump(frame);
        }

        // Ensure the scrollable is over-scrolled
        Assert.True(controller.Offset < 0.0);

        // Now we are settling, all taps should be registered
        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;

        tester.Pump(frame);

        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();

        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;
    }

    [Fact(DisplayName = "ListView absorbs touch to stop scrolling when not at the edge")]
    public void ListViewAbsorbsTouchToStopScrollingWhenNotAtTheEdge()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;
        var controller = new ScrollController();

        var frame = TimeSpan.FromMilliseconds(16);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                controller: controller,
                physics: new BouncingScrollPhysics(),
                itemCount: 15,
                itemBuilder: (context, index) => new GestureDetector(
                    onTap: () => tapped = true,
                    child: new SizedBox(height: 100.0, child: new Text($"Item {index}"))))));

        // Jump somewhere in the middle of the list
        controller.JumpTo(101.0);
        Assert.Equal(101.0, controller.Offset);

        // Tap on an item, it should register the tap
        tester.Tap(Find.Text("Item 3"));
        Assert.True(tapped);
        tapped = false;

        // Fling the list, it should start scrolling. Bot not to the edge
        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, 100.0), 1000.0);

        tester.Pump(frame);

        double offset = controller.Offset;

        // Ensure we are somewhere between 0 and the starting offset
        Assert.True(controller.Offset < 101.0);
        Assert.True(controller.Offset > 0.0);

        tester.Tap(Find.Text("Item 2"));
        // The tap should be absorbed by the ListView. Therefore warnIfMissed is set to false
        Assert.False(tapped);

        // Ensure the scrollable stops in place and doesn't scroll further
        tester.Pump(frame);
        Assert.Equal(controller.Offset, offset);
        tester.PumpAndSettle();
        Assert.Equal(controller.Offset, offset);

        // Tapping on an item should register the tap normally, as the scrollable is idle
        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;
    }

    [Fact(DisplayName = "Horizontal ListView, when over-scrolled at the end allows touches on children")]
    public void HorizontalListViewWhenOverScrolledAtTheEndAllowsTouchesOnChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;
        var controller = new ScrollController();

        var frame = TimeSpan.FromMilliseconds(16);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                itemExtent: 100.0,
                controller: controller,
                physics: new BouncingScrollPhysics(),
                scrollDirection: Axis.Horizontal,
                itemCount: 15,
                itemBuilder: (context, index) => new GestureDetector(
                    onTap: () => tapped = true,
                    child: new SizedBox(width: 100.0, child: new Text($"Item {index}"))))));

        // Tap on an item, it should register the tap
        tester.Tap(Find.Text("Item 3"));
        Assert.True(tapped);
        tapped = false;

        // Fling the list, it should start scrolling
        tester.Fling(Find.ByType<ListView>(), new Offset(-500.0, 0.0), 10000.0);

        for (int i = 0; i < 5; i++)
        {
            tester.Pump(frame);
        }

        // Ensure the scrollable is over-scrolled at the end
        Assert.True(controller.Offset > controller.Position.MaxScrollExtent);

        // Tap on an item, it should register the tap
        tester.Tap(Find.Text("Item 14"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();

        // Tap on an item, it should register the tap
        tester.Tap(Find.Text("Item 14"));
        Assert.True(tapped);
    }

    [Fact(DisplayName = "ListView does not clips if no overflow")]
    public void ListViewDoesNotClipsIfNoOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(cacheExtent: 500.0, children: [new SizedBox(height: 100.0)])))));

        PaintAssert.DoesNotPaint(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "ListView (fixed extent) clips if overflow is smaller than cacheExtent")]
    public void ListViewFixedExtentClipsIfOverflowIsSmallerThanCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/17426.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    itemExtent: 100.0,
                    cacheExtent: 500.0,
                    children:
                    [
                        new SizedBox(height: 100.0),
                        new SizedBox(height: 100.0),
                        new SizedBox(height: 100.0),
                    ])))));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "ListView (fixed extent) does not clips if no overflow")]
    public void ListViewFixedExtentDoesNotClipsIfNoOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    itemExtent: 100.0,
                    cacheExtent: 500.0,
                    children: [new SizedBox(height: 100.0)])))));

        PaintAssert.DoesNotPaint(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "ListView.horizontal has implicit scrolling by default")]
    public void ListViewHorizontalHasImplicitScrollingByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    scrollDirection: Axis.Horizontal,
                    itemExtent: 100.0,
                    children: [new SizedBox(height: 100.0)])))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<Scrollable>()),
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.MatchesSemantics(
                        children: [SemanticsMatchers.MatchesSemantics(hasImplicitScrolling: true)]),
                ]));
        handle.Dispose();
    }

    [Fact(DisplayName = "Updates viewport dimensions when scroll direction changes")]
    public void UpdatesViewportDimensionsWhenScrollDirectionChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/43380.
        var controller = new ScrollController();

        Widget BuildListView(Axis scrollDirection)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new SizedBox(
                    height: 200.0,
                    width: 100.0,
                    child: new ListView(
                        controller: controller,
                        scrollDirection: scrollDirection,
                        itemExtent: 50.0,
                        children: [new SizedBox(height: 50.0, width: 50.0)]))));
        }

        tester.PumpWidget(BuildListView(scrollDirection: Axis.Horizontal));
        Assert.Equal(100.0, controller.Position.ViewportDimension);

        tester.PumpWidget(BuildListView(scrollDirection: Axis.Vertical));
        Assert.Equal(200.0, controller.Position.ViewportDimension);

        tester.PumpWidget(BuildListView(scrollDirection: Axis.Horizontal));
        Assert.Equal(100.0, controller.Position.ViewportDimension);
    }

    [Fact(DisplayName = "ListView respects clipBehavior")]
    public void ListViewRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(children: [new Container(height: 2000.0)])));

        // 1st, check that the render object has received the default clip behavior.
        RenderViewport renderObject = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        // 2nd, check that the painting context has received the default clip behavior.
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        // 3rd, pump a new widget to check that the render object can update its clip behavior.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(clipBehavior: Clip.AntiAlias, children: [new Container(height: 2000.0)])));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);

        // 4th, check that a non-default clip behavior can be sent to the painting context.
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.AntiAlias, context.ClipBehavior);
        context.Dispose();
    }

    [Fact(DisplayName = "ListView.builder respects clipBehavior")]
    public void ListViewBuilderRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                itemCount: 10,
                itemBuilder: (_, _) => new Container(height: 2000.0),
                clipBehavior: Clip.AntiAlias)));
        RenderViewport renderObject = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [Fact(DisplayName = "ListView.custom respects clipBehavior")]
    public void ListViewCustomRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Custom(
                childrenDelegate: new SliverChildBuilderDelegate(
                    (context, index) => new Container(height: 2000.0),
                    childCount: 1),
                clipBehavior: Clip.AntiAlias)));
        RenderViewport renderObject = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [Fact(DisplayName = "ListView.separated respects clipBehavior")]
    public void ListViewSeparatedRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Separated(
                itemCount: 10,
                itemBuilder: (_, _) => new Container(height: 2000.0),
                separatorBuilder: (_, _) => new SizedBox(),
                clipBehavior: Clip.AntiAlias)));
        RenderViewport renderObject = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [DebugOnlyFact(DisplayName = "itemExtent, prototypeItem and itemExtentBuilder conflicts test")]
    public void ItemExtentPrototypeItemAndItemExtentBuilderConflictsTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(ListView.Builder(
            itemExtentBuilder: (index, dimensions) => 100.0,
            itemExtent: 100.0,
            itemBuilder: (context, index) => new Text($"Item {index}"))));

        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(ListView.Builder(
            itemExtentBuilder: (index, dimensions) => 100.0,
            prototypeItem: new Container(),
            itemBuilder: (context, index) => new Text($"Item {index}"))));

        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(ListView.Builder(
            itemExtent: 100.0,
            prototypeItem: new Container(),
            itemBuilder: (context, index) => new Text($"Item {index}"))));
    }

    private sealed class Alive : StatefulWidget
    {
        public bool IsAlive { get; }

        public int Index { get; }

        public Alive(bool alive, int index, Key? key = null) : base(key: key)
        {
            IsAlive = alive;
            Index = index;
        }

        public override State CreateState() => new AliveState();

        public override string ToString(DiagnosticLevel minLevel = DiagnosticLevel.Info) =>
            $"{Index} {(IsAlive ? "true" : "false")}";
    }

    private sealed class AliveState : AutomaticKeepAliveClientMixin<Alive>
    {
        protected override bool WantKeepAlive => Widget.IsAlive;

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new Text($"{Widget.Index}:{(WantKeepAlive ? "true" : "false")}");
        }
    }

    private sealed class StatefulListView : StatefulWidget
    {
        public Func<int, bool> AliveCallback { get; }

        public StatefulListView(Func<int, bool> aliveCallback)
        {
            AliveCallback = aliveCallback;
        }

        public override State CreateState() => new StatefulListViewState();
    }

    private sealed class StatefulListViewState : State<StatefulListView>
    {
        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: () => { },
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new ListView(
                        children: Enumerable.Range(0, 200)
                            .Select<int, Widget>(i => new Builder(builder: context => new Alive(
                            Widget.AliveCallback(i),
                            i))).ToList())));
        }
    }
}
