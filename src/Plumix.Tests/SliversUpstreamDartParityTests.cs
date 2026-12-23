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

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color DebugEvenColor = new Color(0xFF00FF00);

    private static readonly Color DebugOddColor = new Color(0xFFFF0000);

    [Fact(DisplayName = "Viewport anchor test")]
    public void ViewportAnchorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, 0.0, anchor: 100.0);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 100.0),
                new Offset(0.0, 500.0),
                new Offset(0.0, 900.0),
                new Offset(0.0, 1300.0),
                new Offset(0.0, 1700.0),
            ],
            [true, true, false, false, false]);

        Test(tester, 200.0, anchor: 100.0);
        Verify(
            tester,
            [
                new Offset(0.0, -100.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 700.0),
                new Offset(0.0, 1100.0),
                new Offset(0.0, 1500.0),
            ],
            [true, true, false, false, false]);

        Test(tester, 600.0, anchor: 100.0);
        Verify(
            tester,
            [
                new Offset(0.0, -500.0),
                new Offset(0.0, -100.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 700.0),
                new Offset(0.0, 1100.0),
            ],
            [false, true, true, false, false]);

        Test(tester, 900.0, anchor: 100.0);
        Verify(
            tester,
            [
                new Offset(0.0, -800.0),
                new Offset(0.0, -400.0),
                Offset.Zero,
                new Offset(0.0, 400.0),
                new Offset(0.0, 800.0),
            ],
            [false, false, true, true, false]);
    }

    [Fact(DisplayName = "Multiple grids and lists")]
    public void MultipleGridsAndLists()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: new SizedBox(
            width: 44.4,
            height: 60.0,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(
                    slivers:
                    [
                        SliverList.FromChildren(
                            children:
                            [
                                new SizedBox(height: 22.2, child: new Text("TOP")),
                                new SizedBox(height: 22.2),
                                new SizedBox(height: 22.2),
                            ]),
                        SliverFixedExtentList.FromChildren(
                            itemExtent: 22.2,
                            children: [new SizedBox(), new Text("A"), new SizedBox()]),
                        new SliverGrid(
                            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                            @delegate: new SliverChildListDelegate([new SizedBox(), new Text("B"), new SizedBox()])),
                        SliverList.FromChildren(
                            children:
                            [
                                new SizedBox(height: 22.2),
                                new SizedBox(height: 22.2),
                                new SizedBox(height: 22.2, child: new Text("BOTTOM")),
                            ]),
                    ])))));
        TestGesture gesture = tester.StartGesture(new Offset(400.0, 300.0), kind: PointerDeviceKind.Touch);
        Finds.OneWidget(Find.Text("TOP"));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.Nothing(Find.Text("BOTTOM"));
        gesture.MoveBy(new Offset(0.0, -70.0));
        tester.Pump();
        Finds.Nothing(Find.Text("TOP"));
        Finds.OneWidget(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.Nothing(Find.Text("BOTTOM"));
        gesture.MoveBy(new Offset(0.0, -70.0));
        tester.Pump();
        Finds.Nothing(Find.Text("TOP"));
        Finds.Nothing(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.Nothing(Find.Text("BOTTOM"));
        gesture.MoveBy(new Offset(0.0, -70.0));
        tester.Pump();
        Finds.Nothing(Find.Text("TOP"));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));
        Finds.OneWidget(Find.Text("BOTTOM"));
    }

    [Fact(DisplayName = "Sliver grid can replace intermediate items")]
    public void SliverGridCanReplaceIntermediateItems()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/138749.
        // The bug happens when items in between first and last item changed while
        // the sliver layout only display a item in the middle of the list.
        List<int> items = [0, 1, 2, 3, 4, 5];
        List<int> replacedItems = [0, 2, 9, 10, 11, 12, 5];
        void PumpSliverGrid(bool replace)
        {
            tester.PumpWidget(new Center(child: SizedBox.Square(
                dimension: 200.0,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new CustomScrollView(
                        slivers:
                        [
                            SliverGrid.Builder(
                                gridDelegate: new TestGridDelegate(replace),
                                itemCount: replace ? 7 : 6,
                                itemBuilder: (context, index) =>
                                {
                                    int item = replace ? replacedItems[index] : items[index];
                                    return new Container(
                                        key: new ValueKey<int>(item),
                                        alignment: Alignment.Center,
                                        child: new Text($"item {item}"));
                                },
                                findChildIndexCallback: key =>
                                {
                                    int item = ((ValueKey<int>)key).Value;
                                    int index = replace ? replacedItems.IndexOf(item) : items.IndexOf(item);
                                    return index >= 0 ? index : null;
                                }),
                        ])))));
        }

        PumpSliverGrid(false);
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Finds.OneWidget(Find.Text("item 3"));
        Finds.OneWidget(Find.Text("item 4"));

        PumpSliverGrid(true);
        // The TestGridDelegate only show child at index 1 when not expand.
        Finds.Nothing(Find.Text("item 0"));
        Finds.Nothing(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Finds.Nothing(Find.Text("item 3"));
        Finds.Nothing(Find.Text("item 4"));
    }

    [Fact(DisplayName = "SliverFixedExtentList correctly clears garbage")]
    public void SliverFixedExtentListCorrectlyClearsGarbage()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["1", "2", "3", "4", "5", "6"];
        NewTestSliverFixedExtentList(tester, items);
        // Keep alive widgets require 1 frame to notify their parents. Pumps in between
        // drags to ensure widgets are kept alive.
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -1200.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -1200.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -800.0));
        tester.Pump();
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        // Indexes [0, 1, 2] are kept alive and [3, 4] are in viewport, thus the sliver
        // will need to keep updating the elements at these indexes whenever a rebuild is
        // triggered. The current child list in RenderSliverFixedExtentList is
        // '4' -> '5' -> null.
        //
        // With the insertion below, all items will get shifted back 1 position. The sliver
        // will have to update indexes [0, 1, 2, 3, 4, 5]. Since this is the first time
        // item '0' gets initialized, mounting the element will cause it to attach to
        // child list in RenderSliverFixedExtentList. This will create a gap.
        // '0' -> '4' -> '5' -> null.
        items.Insert(0, "0");
        NewTestSliverFixedExtentList(tester, items);
        // Sliver should collect leading and trailing garbage correctly.
        //
        // The child list update should occur in following order.
        // '0' -> '4' -> '5' -> null Started with Original list.
        // '4' -> null               Removed 1 leading garbage and 1 trailing garbage.
        // '3' -> '4' -> null        Prepended '3' because viewport is still at [3, 4].
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
    }

    [Fact(DisplayName = "SliverGrid Correctly layout children after rearranging")]
    public void SliverGridCorrectlyLayoutChildrenAfterRearranging()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestSliverGrid(
            [new Text("item0", key: new ValueKey<string>("0")), new Text("item1", key: new ValueKey<string>("1"))]));
        tester.PumpWidget(new TestSliverGrid(
            [
                new Text("item0", key: new ValueKey<string>("0")),
                new Text("item3", key: new ValueKey<string>("3")),
                new Text("item4", key: new ValueKey<string>("4")),
                new Text("item1", key: new ValueKey<string>("1")),
            ]));
        Finds.OneWidget(Find.Text("item0"));
        Finds.OneWidget(Find.Text("item3"));
        Finds.OneWidget(Find.Text("item4"));
        Finds.OneWidget(Find.Text("item1"));

        Offset item0Location = tester.GetCenter(Find.Text("item0"));
        Offset item3Location = tester.GetCenter(Find.Text("item3"));
        Offset item4Location = tester.GetCenter(Find.Text("item4"));
        Offset item1Location = tester.GetCenter(Find.Text("item1"));

        Assert.True(IsRight(item0Location, item3Location) && SameHorizontal(item0Location, item3Location));
        Assert.True(IsBelow(item0Location, item4Location) && SameVertical(item0Location, item4Location));
        Assert.True(IsBelow(item0Location, item1Location) && IsRight(item0Location, item1Location));
    }

    [Fact(DisplayName = "SliverGrid negative usableCrossAxisExtent")]
    public void SliverGridNegativeUsableCrossAxisExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 4.0,
                child: new CustomScrollView(
                    slivers:
                    [
                        new SliverGrid(
                            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(
                                crossAxisCount: 2,
                                crossAxisSpacing: 8.0,
                                mainAxisSpacing: 8.0),
                            @delegate: new SliverChildListDelegate(
                                [
                                    new Center(child: new Text("A")),
                                    new Center(child: new Text("B")),
                                    new Center(child: new Text("C")),
                                    new Center(child: new Text("D")),
                                ])),
                    ])))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SliverList can handle inaccurate scroll offset due to changes in children list")]
    public void SliverListCanHandleInaccurateScrollOffsetDueToChangesInChildrenList()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/59888.
        bool skip = true;
        Widget BuildItem(BuildContext context, int index)
        {
            return !skip || index % 2 == 0
                ? new SizedBox(
                    height: 96.0,
                    child: new Align(
                        alignment: Alignment.CenterLeft,
                        child: new Text($"item{index}", style: new TextStyle(FontSize: 72.0))))
                : SizedBox.Shrink();
        }

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers: [SliverList.Builder(itemCount: 30, itemBuilder: BuildItem)])));
        // Only even items 0~12 are on the screen.
        Finds.OneWidget(Find.Text("item0"));
        Finds.OneWidget(Find.Text("item12"));
        Finds.Nothing(Find.Text("item14"));

        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -750.0));
        tester.Pump();
        // Only even items 16~28 are on the screen.
        Finds.Nothing(Find.Text("item15"));
        Finds.OneWidget(Find.Text("item16"));
        Finds.OneWidget(Find.Text("item28"));

        skip = false;
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers: [SliverList.Builder(itemCount: 30, itemBuilder: BuildItem)])));

        // Only items 12~19 are on the screen.
        Finds.Nothing(Find.Text("item11"));
        Finds.OneWidget(Find.Text("item12"));
        Finds.OneWidget(Find.Text("item19"));
        Finds.Nothing(Find.Text("item20"));

        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 10~16 are on the screen.
        Finds.Nothing(Find.Text("item9"));
        Finds.OneWidget(Find.Text("item10"));
        Finds.OneWidget(Find.Text("item16"));
        Finds.Nothing(Find.Text("item17"));

        // The inaccurate scroll offset should reach zero at this point
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 7~13 are on the screen.
        Finds.Nothing(Find.Text("item6"));
        Finds.OneWidget(Find.Text("item7"));
        Finds.OneWidget(Find.Text("item13"));
        Finds.Nothing(Find.Text("item14"));

        // It will be corrected as we scroll, so we have to drag multiple times.
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 0~6 are on the screen.
        Finds.OneWidget(Find.Text("item0"));
        Finds.OneWidget(Find.Text("item6"));
        Finds.Nothing(Find.Text("item7"));
    }

    [Fact(DisplayName = "SliverFixedExtentList Correctly layout children after rearranging")]
    public void SliverFixedExtentListCorrectlyLayoutChildrenAfterRearranging()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestSliverFixedExtentList(
            [
                new Text("item0", key: new ValueKey<string>("0")),
                new Text("item2", key: new ValueKey<string>("2")),
                new Text("item1", key: new ValueKey<string>("1")),
            ]));
        tester.PumpWidget(new TestSliverFixedExtentList(
            [
                new Text("item0", key: new ValueKey<string>("0")),
                new Text("item3", key: new ValueKey<string>("3")),
                new Text("item1", key: new ValueKey<string>("1")),
                new Text("item4", key: new ValueKey<string>("4")),
                new Text("item2", key: new ValueKey<string>("2")),
            ]));
        Finds.OneWidget(Find.Text("item0"));
        Finds.OneWidget(Find.Text("item3"));
        Finds.OneWidget(Find.Text("item1"));
        Finds.OneWidget(Find.Text("item4"));
        Finds.OneWidget(Find.Text("item2"));

        Offset item0Location = tester.GetCenter(Find.Text("item0"));
        Offset item3Location = tester.GetCenter(Find.Text("item3"));
        Offset item1Location = tester.GetCenter(Find.Text("item1"));
        Offset item4Location = tester.GetCenter(Find.Text("item4"));
        Offset item2Location = tester.GetCenter(Find.Text("item2"));

        Assert.True(IsBelow(item0Location, item3Location) && SameVertical(item0Location, item3Location));
        Assert.True(IsBelow(item3Location, item1Location) && SameVertical(item3Location, item1Location));
        Assert.True(IsBelow(item1Location, item4Location) && SameVertical(item1Location, item4Location));
        Assert.True(IsBelow(item4Location, item2Location) && SameVertical(item4Location, item2Location));
    }

    [Fact(DisplayName =
        "SliverFixedExtentList with SliverChildBuilderDelegate auto-correct scroll offset - super fast")]
    public void SliverFixedExtentListWithSliverChildBuilderDelegateAutoCorrectScrollOffsetSuperF()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 600.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                cacheExtent: 0.0,
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 200.0,
                        itemBuilder: (context, index) =>
                        {
                            if (index <= 6)
                            {
                                return new Center(child: new Text($"Page {index}"));
                            }
                            return null;
                        }),
                ])));
        Finds.Nothing(Find.Text("Page 0"));
        Finds.Nothing(Find.Text("Page 6"));

        tester.Drag(Find.Text("Page 5"), new Offset(0.0, -1000.0));
        // Controller will be temporarily over-scrolled (before the frame triggered by the drag) because
        // SliverFixedExtentList doesn't report its size until it has built its last child, so the
        // maxScrollExtent is infinite, so when we move by 1000 pixels in one go, we go all the way.
        //
        // This never actually gets rendered, it's just the controller state before we lay out.
        Assert.Equal(1600.0, controller.Offset);

        // However, once we pump, the scroll offset gets clamped to the newly discovered maximum, which
        // is the itemExtent (200) times the number of items (7) minus the height of the viewport (600).
        // This adds up to 800.0.
        tester.Pump();
        Finds.Nothing(Find.Text("Page 0"));
        Finds.OneWidget(Find.Text("Page 6"));
        Assert.Equal(800.0, controller.Offset);

        Assert.Equal(1, tester.PumpAndSettle());
        // there should be no animation here
        Assert.Equal(800.0, controller.Offset);
    }

    [Fact(DisplayName =
        "SliverFixedExtentList with SliverChildBuilderDelegate auto-correct scroll offset - reasonable")]
    public void SliverFixedExtentListWithSliverChildBuilderDelegateAutoCorrectScrollOffsetReason()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 600.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                cacheExtent: 0.0,
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 200.0,
                        itemBuilder: (context, index) =>
                        {
                            if (index <= 6)
                            {
                                return new Center(child: new Text($"Page {index}"));
                            }
                            return null;
                        }),
                ])));
        tester.Drag(Find.Text("Page 5"), new Offset(0.0, -210.0));
        // Controller will be temporarily over-scrolled.
        Assert.Equal(810.0, controller.Offset);
        tester.PumpAndSettle();
        // It will be corrected after a auto scroll animation.
        Assert.Equal(800.0, controller.Offset);
    }

    [Fact(DisplayName = "SliverOffstage -  offstage true")]
    public void OffstageTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers: [new SliverOffstage(sliver: new SliverToBoxAdapter(child: new Text("a")))])));

        Assert.Equal(0, semantics.NodesWith(label: "a").Count);
        Finds.Nothing(Find.ByType<Text>());
        RenderViewport renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        RenderSliver renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Finds.Nothing(Find.ByType<SliverOffstage>());
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverOffstage -  offstage false")]
    public void OffstageFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers: [new SliverOffstage(offstage: false, sliver: new SliverToBoxAdapter(child: new Text("a")))])));

        Assert.Equal(1, semantics.NodesWith(label: "a").Count);
        Finds.OneWidget(Find.ByType<Text>());
        RenderViewport renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        RenderSliver renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        PaintAssert.Paints(Find.ByType<SliverOffstage>(), PaintPattern.Paints.Paragraph());
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverIgnorePointer -  ignores pointer events")]
    public void IgnoresPointerEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> events = [];
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverIgnorePointer(
                    ignoringSemantics: false,
                    sliver: new SliverToBoxAdapter(child: new GestureDetector(
                        child: new Text("a"),
                        onTap: () => events.Add("tap")))),
            ])));
        Assert.Equal(1, semantics.NodesWith(label: "a").Count);
        tester.Tap(Find.ByType<GestureDetector>());
        Assert.Equal((string[])[], events);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverIgnorePointer -  ignores semantics")]
    public void IgnoresSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> events = [];
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverIgnorePointer(
                    ignoring: false,
                    ignoringSemantics: true,
                    sliver: new SliverToBoxAdapter(child: new GestureDetector(
                        child: new Text("a"),
                        onTap: () => events.Add("tap")))),
            ])));
        Assert.Equal(0, semantics.NodesWith(label: "a").Count);
        tester.Tap(Find.ByType<GestureDetector>());
        Assert.Equal((string[])["tap"], events);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverIgnorePointer -  ignoring only block semantics actions")]
    public void IgnoringOnlyBlockSemanticsActions()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverIgnorePointer(sliver: new SliverToBoxAdapter(child: new GestureDetector(
                    child: new Text("a"),
                    onTap: () => { }))),
            ])));
        semantics.ExpectIncludesNodeWith(label: "a", actions: SemanticsActions.None);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverIgnorePointer -  ignores pointer events & semantics")]
    public void IgnoresPointerEventsSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> events = [];
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverIgnorePointer(
                    ignoringSemantics: true,
                    sliver: new SliverToBoxAdapter(child: new GestureDetector(
                        child: new Text("a"),
                        onTap: () => events.Add("tap")))),
            ])));
        Assert.Equal(0, semantics.NodesWith(label: "a").Count);
        tester.Tap(Find.ByType<GestureDetector>());
        Assert.Equal((string[])[], events);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverIgnorePointer -  ignores nothing")]
    public void IgnoresNothing()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> events = [];
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverIgnorePointer(
                    ignoring: false,
                    ignoringSemantics: false,
                    sliver: new SliverToBoxAdapter(child: new GestureDetector(
                        child: new Text("a"),
                        onTap: () => events.Add("tap")))),
            ])));
        Assert.Equal(1, semantics.NodesWith(label: "a").Count);
        tester.Tap(Find.ByType<GestureDetector>());
        Assert.Equal((string[])["tap"], events);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverEnsureSemantics -  ensure semantics")]
    public void EnsureSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverEnsureSemantics(sliver: new SliverToBoxAdapter(child: new Text("a"))),
                new SliverList(@delegate: new SliverChildBuilderDelegate(
                    (context, index) => new Padding(
                        insets: EdgeInsets.All(8.0),
                        child: new Text($"Lorem Ipsum {index}")),
                    childCount: 50,
                    semanticIndexOffset: 1)),
                new SliverEnsureSemantics(sliver: new SliverToBoxAdapter(child: new Text("b"))),
            ])));

        // Even though 'b' is outside of the Viewport and cacheExtent, since it is
        // wrapped with a `SliverEnsureSemantics` it will still be included in the
        // semantics tree.
        Assert.Equal(1, semantics.NodesWith(label: "b").Count);
        Finds.Nothing(Find.Text("b"));
        Finds.NWidgets(Find.ByType<SliverEnsureSemantics>(skipOffstage: false), 2);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverList handles 0 scrollOffsetCorrection")]
    public void SliverListHandles0ScrollOffsetCorrection()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/62198
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            physics: new BouncingScrollPhysics(parent: new AlwaysScrollableScrollPhysics()),
            slivers:
            [
                SliverList.FromChildren(children: [SizedBox.Shrink(), new Text("index 1"), new Text("index 2")]),
            ]))));
        tester.Fling(Find.ByType<Scrollable>(), new Offset(0.0, -500.0), 10000.0);
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SliverGrid children can be arbitrarily placed")]
    public void SliverGridChildrenCanBeArbitrarilyPlaced()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/64006
        int firstTapped = 0;
        int secondTapped = 0;
        Key key = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(
            key: key,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverGrid(
                        @delegate: new SliverChildBuilderDelegate(
                            (context, index) => BuildIndexedTapTarget(
                                index: index,
                                onTap: () => _ = index % 2 == 0 ? firstTapped++ : secondTapped++),
                            childCount: 2),
                        gridDelegate: new TestArbitrarySliverGridDelegate()),
                ]))));
        // Assertion not triggered by arbitrary placement
        Assert.Null(tester.TakeException());

        // Verify correct hit testing
        tester.Tap(Find.Text("Index 0"));
        Assert.Equal(1, firstTapped);
        Assert.Equal(0, secondTapped);
        tester.Tap(Find.Text("Index 1"));
        Assert.Equal(1, firstTapped);
        Assert.Equal(1, secondTapped);
        // Check other places too
        Offset bottomLeft = tester.GetBottomLeft(Find.ByKey(key));
        tester.TapAt(bottomLeft);
        Assert.Equal(1, firstTapped);
        Assert.Equal(1, secondTapped);
        Offset topRight = tester.GetTopRight(Find.ByKey(key));
        tester.TapAt(topRight);
        Assert.Equal(1, firstTapped);
        Assert.Equal(1, secondTapped);
        tester.TapAt(new Offset(100.0, 100.0));
        Assert.Equal(1, firstTapped);
        Assert.Equal(1, secondTapped);
        tester.TapAt(new Offset(700.0, 500.0));
        Assert.Equal(1, firstTapped);
        Assert.Equal(1, secondTapped);
    }

    [Fact(DisplayName = "SliverFixedExtentList.builder should respect semanticIndexOffset")]
    public void SliverFixedExtentListBuilderShouldRespectSemanticIndexOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new SizedBox(
            height: 200.0,
            child: new CustomScrollView(
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemCount: 3,
                        semanticIndexOffset: 10,
                        itemBuilder: (context, index) => new SizedBox(height: 50.0, child: new Text($"Item {index}"))),
                ]))));

        IndexedSemantics SemanticsFor(string text)
        {
            return tester.Widget<IndexedSemantics>(
                Find.Ancestor(of: Find.Text(text), matching: Find.ByType<IndexedSemantics>()).First);
        }

        IndexedSemantics SemanticsForItem(int index) => SemanticsFor($"Item {index}");

        IndexedSemantics s0 = SemanticsForItem(0);
        IndexedSemantics s1 = SemanticsForItem(1);
        IndexedSemantics s2 = SemanticsForItem(2);

        Assert.Equal(10, s0.Index);
        Assert.Equal(11, s1.Index);
        Assert.Equal(12, s2.Index);
    }

    [Fact(DisplayName = "SliverList.separated has correct number of children")]
    public void SliverListSeparatedHasCorrectNumberOfChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            slivers:
            [
                SliverList.Separated(
                    itemCount: 2,
                    itemBuilder: (context, index) => new Text("item"),
                    separatorBuilder: (context, index) => new Text("separator")),
            ]))));
        Finds.NWidgets(Find.Text("item"), 2);
        Finds.NWidgets(Find.Text("separator"), 1);
    }

    [Fact(DisplayName = "SliverFixedExtentList.builder can build children")]
    public void SliverFixedExtentListBuilderCanBuildChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        int firstTapped = 0;
        int secondTapped = 0;
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            slivers:
            [
                SliverFixedExtentList.Builder(
                    itemCount: 2,
                    itemExtent: 100.0,
                    itemBuilder: (context, index) => BuildIndexedTapTarget(
                        index: index,
                        onTap: () => _ = index % 2 == 0 ? firstTapped++ : secondTapped++)),
            ]))));
        // Verify correct hit testing
        tester.Tap(Find.Text("Index 0"));
        Assert.Equal(1, firstTapped);
        Assert.Equal(0, secondTapped);
        firstTapped = 0;
        tester.Tap(Find.Text("Index 1"));
        Assert.Equal(0, firstTapped);
        Assert.Equal(1, secondTapped);
    }

    [Fact(DisplayName = "SliverGrid.builder can build children")]
    public void SliverGridBuilderCanBuildChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        int firstTapped = 0;
        int secondTapped = 0;
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            slivers:
            [
                SliverGrid.Builder(
                    itemCount: 2,
                    itemBuilder: (context, index) => BuildIndexedTapTarget(
                        index: index,
                        onTap: () => _ = index % 2 == 0 ? firstTapped++ : secondTapped++),
                    gridDelegate: new TestArbitrarySliverGridDelegate()),
            ]))));

        // Verify correct hit testing
        tester.Tap(Find.Text("Index 0"));
        Assert.Equal(1, firstTapped);
        Assert.Equal(0, secondTapped);
        firstTapped = 0;
        tester.Tap(Find.Text("Index 1"));
        Assert.Equal(0, firstTapped);
        Assert.Equal(1, secondTapped);
    }

    [Fact(DisplayName = "SliverGrid.builder respects semanticIndexOffset")]
    public void SliverGridBuilderRespectsSemanticIndexOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            slivers:
            [
                SliverGrid.Builder(
                    itemCount: 3,
                    gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                    semanticIndexOffset: 7,
                    itemBuilder: (context, index) => new Center(child: new Text($"G {index}"))),
            ]))));

        IndexedSemantics SemanticsFor(string text)
        {
            return tester.Widget<IndexedSemantics>(
                Find.Ancestor(of: Find.Text(text), matching: Find.ByType<IndexedSemantics>()).First);
        }

        IndexedSemantics SemanticsForGridItem(int index) => SemanticsFor($"G {index}");

        IndexedSemantics s0 = SemanticsForGridItem(0);
        IndexedSemantics s1 = SemanticsForGridItem(1);
        IndexedSemantics s2 = SemanticsForGridItem(2);

        Assert.Equal(7, s0.Index);
        Assert.Equal(8, s1.Index);
        Assert.Equal(9, s2.Index);
    }

    [Fact(DisplayName = "SliverGridRegularTileLayout.computeMaxScrollOffset handles 0 children")]
    public void SliverGridRegularTileLayoutComputeMaxScrollOffsetHandles0Children()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/59663
        var controller = new ScrollController();

        // SliverGridDelegateWithFixedCrossAxisCount
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            controller: controller,
            slivers:
            [
                SliverGrid.Builder(
                    itemCount: 0,
                    itemBuilder: (_, _) => new Container(),
                    gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(
                        crossAxisCount: 1,
                        mainAxisSpacing: 10.0,
                        childAspectRatio: 2.1)),
            ]))));

        // Verify correct scroll extent
        Assert.Equal(0.0, controller.Position.MaxScrollExtent);

        // SliverGridDelegateWithMaxCrossAxisExtent
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new CustomScrollView(
            controller: controller,
            slivers:
            [
                SliverGrid.Builder(
                    itemCount: 0,
                    itemBuilder: (_, _) => new Container(),
                    gridDelegate: new SliverGridDelegateWithMaxCrossAxisExtent(maxCrossAxisExtent: 30.0)),
            ]))));

        // Verify correct scroll extent
        Assert.Equal(0.0, controller.Position.MaxScrollExtent);
    }

    [Fact(DisplayName = "RenderSliverFixedExtentBoxAdaptor.layoutDimensions reflects the current constraints")]
    public void RenderSliverFixedExtentBoxAdaptorLayoutDimensionsReflectsTheCurrentConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverFixedExtentList(
                        itemExtent: 100.0,
                        @delegate: new SliverChildBuilderDelegate(
                            (context, index) => new SizedBox(height: 100.0, child: new Text($"Item {index}")),
                            childCount: 20)),
                ])));

        RenderSliverFixedExtentBoxAdaptor renderSliver = tester.RenderObject<RenderSliverFixedExtentBoxAdaptor>(
            Find.ByType<SliverFixedExtentList>());
        Assert.Equal(0.0, renderSliver.LayoutDimensions.ScrollOffset);
        Assert.Equal(0.0, renderSliver.LayoutDimensions.PrecedingScrollExtent);
        Assert.Equal(600.0, renderSliver.LayoutDimensions.ViewportMainAxisExtent);
        Assert.Equal(800.0, renderSliver.LayoutDimensions.CrossAxisExtent);

        controller.JumpTo(150.0);
        tester.Pump();

        Assert.Equal(150.0, renderSliver.LayoutDimensions.ScrollOffset);
        Assert.Equal(0.0, renderSliver.LayoutDimensions.PrecedingScrollExtent);
        Assert.Equal(600.0, renderSliver.LayoutDimensions.ViewportMainAxisExtent);
        Assert.Equal(800.0, renderSliver.LayoutDimensions.CrossAxisExtent);
    }

    private static void Test(FrameworkDartTester tester, double offset, double anchor = 0.0)
    {
        var viewportOffset = ViewportOffset.Fixed(offset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                anchor: anchor / 600.0,
                offset: viewportOffset,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
                    new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
                    new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
                    new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
                    new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
                ])));
    }

    private static void NewTestSliverFixedExtentList(FrameworkDartTester tester, List<string> items)
    {
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 900.0,
                        itemCount: items.Count,
                        itemBuilder: (context, index) => new Center(
                            key: new ValueKey<string>(items[index]),
                            child: new KeepAlive(items[index])),
                        findChildIndexCallback: key =>
                        {
                            var valueKey = (ValueKey<string>)key;
                            return items.IndexOf(valueKey.Value);
                        }),
                ])));
    }

    private static void Verify(FrameworkDartTester tester, List<Offset> idealPositions, List<bool> idealVisibles)
    {
        List<Offset> actualPositions = tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>(skipOffstage: false))
            .Select(target => target.LocalToGlobal(
            Offset.Zero)).ToList();
        List<bool> actualVisibles = tester.RenderObjectList<RenderSliverToBoxAdapter>(Find.ByType<SliverToBoxAdapter>(
            skipOffstage: false)).Select(target => target.Geometry!.Visible).ToList();
        Assert.Equal(idealPositions, actualPositions);
        Assert.Equal(idealVisibles, actualVisibles);
    }

    private static Widget BuildIndexedTapTarget(int index, Action onTap)
    {
        return new GestureDetector(
            behavior: HitTestBehavior.Opaque,
            onTap: onTap,
            child: new ColoredBox(
                color: index % 2 == 0 ? DebugEvenColor : DebugOddColor,
                child: new Text($"Index {index}")));
    }

    private static bool IsRight(Offset a, Offset b) => b.Dx > a.Dx;

    private static bool IsBelow(Offset a, Offset b) => b.Dy > a.Dy;

    private static bool SameHorizontal(Offset a, Offset b) => b.Dy == a.Dy;

    private static bool SameVertical(Offset a, Offset b) => b.Dx == a.Dx;

    private sealed class TestSliverGrid : StatelessWidget
    {
        public List<Widget> Children { get; }

        public TestSliverGrid(List<Widget> children, Key? key = null) : base(key: key)
        {
            Children = children;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(
                    slivers:
                    [
                        new SliverGrid(
                            @delegate: new SliverChildListDelegate(Children),
                            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2)),
                    ]));
        }
    }

    private sealed class TestArbitrarySliverGridDelegate : SliverGridDelegate
    {
        public override SliverGridLayout GetLayout(SliverConstraints constraints)
        {
            return new TestArbitrarySliverGridLayout();
        }

        public override bool ShouldRelayout(SliverGridDelegate oldDelegate)
        {
            return false;
        }
    }

    private sealed class TestArbitrarySliverGridLayout : SliverGridLayout
    {
        public override double ComputeMaxScrollOffset(int childCount) => 1000.0;

        public override int GetMinChildIndexForScrollOffset(double scrollOffset) => 0;

        public override int GetMaxChildIndexForScrollOffset(double scrollOffset) => 2;

        public override SliverGridGeometry GetGeometryForChildIndex(int index)
        {
            return new SliverGridGeometry(
                scrollOffset: index * 100.0 + 300.0,
                crossAxisOffset: 200.0,
                mainAxisExtent: 100.0,
                crossAxisExtent: 100.0);
        }
    }

    private sealed class TestSliverFixedExtentList : StatelessWidget
    {
        public List<Widget> Children { get; }

        public TestSliverFixedExtentList(List<Widget> children, Key? key = null) : base(key: key)
        {
            Children = children;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(
                    slivers: [SliverFixedExtentList.FromChildren(itemExtent: 10.0, children: Children)]));
        }
    }

    private sealed class KeepAlive : StatefulWidget
    {
        public string Data { get; }

        public KeepAlive(string data, Key? key = null) : base(key: key)
        {
            Data = data;
        }

        public override State CreateState() => new KeepAliveState();
    }

    private sealed class KeepAliveState : AutomaticKeepAliveClientMixin<KeepAlive>
    {
        protected override bool WantKeepAlive => true;

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new Text(Widget.Data);
        }
    }

    private sealed class TestGridDelegate : SliverGridDelegate
    {
        public bool Replace { get; }

        public TestGridDelegate(bool replace)
        {
            Replace = replace;
        }

        public override SliverGridLayout GetLayout(SliverConstraints constraints)
        {
            return new TestGridLayout(Replace);
        }

        public override bool ShouldRelayout(SliverGridDelegate oldDelegate)
        {
            return true;
        }
    }

    private sealed class TestGridLayout : SliverGridLayout
    {
        public bool Replace { get; }

        public TestGridLayout(bool replace)
        {
            Replace = replace;
        }

        public override double ComputeMaxScrollOffset(int childCount)
        {
            return 200.0;
        }

        public override SliverGridGeometry GetGeometryForChildIndex(int index)
        {
            return new SliverGridGeometry(
                crossAxisOffset: 20.0 + 20 * index,
                crossAxisExtent: 20.0,
                mainAxisExtent: 20.0,
                scrollOffset: 0.0);
        }

        public override int GetMaxChildIndexForScrollOffset(double scrollOffset)
        {
            if (Replace)
            {
                return 1;
            }
            return 5;
        }

        public override int GetMinChildIndexForScrollOffset(double scrollOffset)
        {
            if (Replace)
            {
                return 1;
            }
            return 0;
        }
    }
}
