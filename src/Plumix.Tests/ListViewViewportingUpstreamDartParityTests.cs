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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_viewporting_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewViewportingUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _debugBlue = new Color(0xFF0000FF);

    private Color _debugGreen = new Color(0xFF00FF00);

    private Color _debugBlack = new Color(0xFF000000);

    private Color _debugRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "ListView mount/dismount smoke test")]
    public void ListViewMountDismountSmokeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];

        // the root view is 800x600 in the test environment
        // so if our widget is 100 pixels tall, it should fit exactly 6 times.
        Widget Builder()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FlipWidget(
                    left: ListView.Builder(itemBuilder: (context, index) =>
                    {
                        callbackTracker.Add(index);
                        return new SizedBox(key: new ValueKey<int>(index), height: 100.0, child: new Text($"{index}"));
                    }),
                    right: new Text("Not Today")));
        }

        tester.PumpWidget(Builder());

        FlipWidgetState testWidget = tester.State<FlipWidgetState>(Find.ByType<FlipWidget>());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);

        callbackTracker.Clear();
        testWidget.Flip();
        tester.Pump();

        Assert.Equal((int[])[], callbackTracker);

        callbackTracker.Clear();
        testWidget.Flip();
        tester.Pump();

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);
    }

    [Fact(DisplayName = "ListView vertical")]
    public void ListViewVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];

        // the root view is 800x600 in the test environment
        // so if our widget is 200 pixels tall, it should fit exactly 3 times.
        // but if we are offset by 300 pixels, there will be 4, numbered 1-4.
        Widget ItemBuilder(BuildContext context, int index)
        {
            callbackTracker.Add(index);
            return new SizedBox(
                key: new ValueKey<int>(index),
                width: 500.0,
                height: 200.0,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        Widget Builder()
        {
            var controller = new ScrollController(initialScrollOffset: 300.0);

            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FlipWidget(
                    left: ListView.Builder(controller: controller, itemBuilder: ItemBuilder),
                    right: new Text("Not Today")));
        }

        tester.PumpWidget(Builder());

        // 0 is built to find its height
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5], callbackTracker);
        callbackTracker.Clear();

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(600.0);
        // now only 3 should fit, numbered 3-5.
        tester.PumpWidget(Builder());

        // We build the visible children to find their new size.
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], callbackTracker);
        callbackTracker.Clear();

        tester.PumpWidget(Builder());

        // 0 isn't built because they're not visible.
        Assert.Equal((int[])[1, 2, 3, 4, 5, 6, 7], callbackTracker);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView horizontal")]
    public void ListViewHorizontal()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];

        // the root view is 800x600 in the test environment
        // so if our widget is 200 pixels wide, it should fit exactly 4 times.
        // but if we are offset by 300 pixels, there will be 5, numbered 1-5.
        Widget ItemBuilder(BuildContext context, int index)
        {
            callbackTracker.Add(index);
            return new SizedBox(
                key: new ValueKey<int>(index),
                height: 500.0,
                width: 200.0,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        Widget Builder()
        {
            var controller = new ScrollController(initialScrollOffset: 500.0);

            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FlipWidget(
                    left: ListView.Builder(
                        scrollDirection: Axis.Horizontal,
                        controller: controller,
                        itemBuilder: ItemBuilder),
                    right: new Text("Not Today")));
        }

        tester.PumpWidget(Builder());

        // 0 is built to find its width
        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], callbackTracker);

        callbackTracker.Clear();

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(600.0);
        // now only 4 should fit, numbered 2-5.
        tester.PumpWidget(Builder());

        // We build the visible children to find their new size.
        Assert.Equal((int[])[1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);
        callbackTracker.Clear();

        tester.PumpWidget(Builder());

        // 0 isn't built because they're not visible.
        Assert.Equal((int[])[1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView reinvoke builders")]
    public void ListViewReinvokeBuilders()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];
        List<string?> text = [];

        Widget ItemBuilder(BuildContext context, int index)
        {
            callbackTracker.Add(index);
            return new SizedBox(
                key: new ValueKey<int>(index),
                width: 500.0,
                height: 220.0,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        void CollectText(Widget widget)
        {
            if (widget is Text)
            {
                text.Add(((Text)widget).Data);
            }
        }

        Widget Builder()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: ListView.Builder(itemBuilder: ItemBuilder));
        }

        tester.PumpWidget(Builder());

        Assert.Equal((int[])[0, 1, 2, 3], callbackTracker);
        callbackTracker.Clear();
        tester.AllWidgets.ToList().ForEach(CollectText);
        Assert.Equal((string[])["0", "1", "2", "3"], text);
        text.Clear();

        tester.PumpWidget(Builder());

        Assert.Equal((int[])[0, 1, 2, 3], callbackTracker);
        callbackTracker.Clear();
        tester.AllWidgets.ToList().ForEach(CollectText);
        Assert.Equal((string[])["0", "1", "2", "3"], text);
        text.Clear();
    }

    [Fact(DisplayName = "ListView reinvoke builders")]
    public void ListViewReinvokeBuilders2()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter setState = null!;
        var itemColor = _debugBlue;

        Widget ItemBuilder(BuildContext context, int index)
        {
            return new Container(
                key: new ValueKey<int>(index),
                width: 500.0,
                height: 220.0,
                color: itemColor,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setter) =>
            {
                setState = setter;
                return ListView.Builder(itemBuilder: ItemBuilder);
            })));

        Container widget = tester.FirstWidget<Container>(Find.ByType<Container>());
        Assert.Equal(_debugBlue, widget.Color);

        setState(() => itemColor = _debugGreen);

        tester.Pump();

        widget = tester.FirstWidget<Container>(Find.ByType<Container>());
        Assert.Equal(_debugGreen, widget.Color);
    }

    [Fact(DisplayName = "ListView padding")]
    public void ListViewPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget ItemBuilder(BuildContext context, int index)
        {
            return new Container(
                key: new ValueKey<int>(index),
                width: 500.0,
                height: 220.0,
                color: _debugGreen,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(padding: EdgeInsets.FromLTRB(7.0, 3.0, 5.0, 11.0), itemBuilder: ItemBuilder)));

        RenderBox firstBox = tester.RenderObject<RenderBox>(Find.Text("0"));
        Offset upperLeft = firstBox.LocalToGlobal(Offset.Zero);
        Assert.Equal(new Offset(7.0, 3.0), upperLeft);
        Assert.Equal(800.0 - 12.0, firstBox.Size.Width);
    }

    [DebugOnlyFact(DisplayName = "ListView underflow extents")]
    public void ListViewUnderflowExtents()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addSemanticIndexes: false,
                children:
                [
                    new Container(height: 100.0),
                    new Container(height: 100.0),
                    new Container(height: 100.0),
                ])));

        RenderSliverList list = tester.RenderObject<RenderSliverList>(Find.ByType<SliverList>());

        Assert.Equal(0, list.IndexOf(list.FirstChild!));
        Assert.Equal(2, list.IndexOf(list.LastChild!));
        Assert.Equal(0.0, list.ChildScrollOffset(list.FirstChild!));
        Assert.Equal(300.0, list.Geometry!.ScrollExtent);
        Assert.Equal(
            "RenderSliverList#00000 relayoutBoundary=up2\n"
                + " │ needs compositing\n"
                + " │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: SliverConstraints(AxisDirection.down,\n"
                + " │   GrowthDirection.forward, ScrollDirection.idle, scrollOffset:\n"
                + " │   0.0, precedingScrollExtent: 0.0, remainingPaintExtent: 600.0,\n"
                + " │   crossAxisExtent: 800.0, crossAxisDirection:\n"
                + " │   AxisDirection.right, viewportMainAxisExtent: 600.0,\n"
                + " │   remainingCacheExtent: 850.0, cacheOrigin: 0.0)\n"
                + " │ geometry: SliverGeometry(scrollExtent: 300.0, paintExtent: 300.0,\n"
                + " │   maxPaintExtent: 300.0, cacheExtent: 300.0)\n"
                + " │ currently live children: 0 to 2\n"
                + " │\n"
                + " ├─child with index 0: RenderRepaintBoundary#00000 relayoutBoundary=up3\n"
                + " │ │ needs compositing\n"
                + " │ │ parentData: index=0; layoutOffset=0.0 (can use size)\n"
                + " │ │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + " │ │ layer: OffsetLayer#00000\n"
                + " │ │ size: Size(800.0, 100.0)\n"
                + " │ │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + " │ │ diagnosis: insufficient data to draw conclusion (less than five\n"
                + " │ │   repaints)\n"
                + " │ │\n"
                + " │ └─child: RenderConstrainedBox#00000 relayoutBoundary=up4\n"
                + " │   │ parentData: <none> (can use size)\n"
                + " │   │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + " │   │ size: Size(800.0, 100.0)\n"
                + " │   │ additionalConstraints: BoxConstraints(0.0<=w<=Infinity, h=100.0)\n"
                + " │   │\n"
                + " │   └─child: RenderLimitedBox#00000\n"
                + " │     │ parentData: <none> (can use size)\n"
                + " │     │ constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + " │     │ size: Size(800.0, 100.0)\n"
                + " │     │ maxWidth: 0.0\n"
                + " │     │ maxHeight: 0.0\n"
                + " │     │\n"
                + " │     └─child: RenderConstrainedBox#00000\n"
                + " │         parentData: <none> (can use size)\n"
                + " │         constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + " │         size: Size(800.0, 100.0)\n"
                + " │         additionalConstraints: BoxConstraints(biggest)\n"
                + " │\n"
                + " ├─child with index 1: RenderRepaintBoundary#00000 relayoutBoundary=up3\n"
                + " │ │ needs compositing\n"
                + " │ │ parentData: index=1; layoutOffset=100.0 (can use size)\n"
                + " │ │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + " │ │ layer: OffsetLayer#00000\n"
                + " │ │ size: Size(800.0, 100.0)\n"
                + " │ │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + " │ │ diagnosis: insufficient data to draw conclusion (less than five\n"
                + " │ │   repaints)\n"
                + " │ │\n"
                + " │ └─child: RenderConstrainedBox#00000 relayoutBoundary=up4\n"
                + " │   │ parentData: <none> (can use size)\n"
                + " │   │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + " │   │ size: Size(800.0, 100.0)\n"
                + " │   │ additionalConstraints: BoxConstraints(0.0<=w<=Infinity, h=100.0)\n"
                + " │   │\n"
                + " │   └─child: RenderLimitedBox#00000\n"
                + " │     │ parentData: <none> (can use size)\n"
                + " │     │ constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + " │     │ size: Size(800.0, 100.0)\n"
                + " │     │ maxWidth: 0.0\n"
                + " │     │ maxHeight: 0.0\n"
                + " │     │\n"
                + " │     └─child: RenderConstrainedBox#00000\n"
                + " │         parentData: <none> (can use size)\n"
                + " │         constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + " │         size: Size(800.0, 100.0)\n"
                + " │         additionalConstraints: BoxConstraints(biggest)\n"
                + " │\n"
                + " └─child with index 2: RenderRepaintBoundary#00000 relayoutBoundary=up3\n"
                + "   │ needs compositing\n"
                + "   │ parentData: index=2; layoutOffset=200.0 (can use size)\n"
                + "   │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + "   │ layer: OffsetLayer#00000\n"
                + "   │ size: Size(800.0, 100.0)\n"
                + "   │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "   │ diagnosis: insufficient data to draw conclusion (less than five\n"
                + "   │   repaints)\n"
                + "   │\n"
                + "   └─child: RenderConstrainedBox#00000 relayoutBoundary=up4\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=800.0, 0.0<=h<=Infinity)\n"
                + "     │ size: Size(800.0, 100.0)\n"
                + "     │ additionalConstraints: BoxConstraints(0.0<=w<=Infinity, h=100.0)\n"
                + "     │\n"
                + "     └─child: RenderLimitedBox#00000\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + "       │ size: Size(800.0, 100.0)\n"
                + "       │ maxWidth: 0.0\n"
                + "       │ maxHeight: 0.0\n"
                + "       │\n"
                + "       └─child: RenderConstrainedBox#00000\n"
                + "           parentData: <none> (can use size)\n"
                + "           constraints: BoxConstraints(w=800.0, h=100.0)\n"
                + "           size: Size(800.0, 100.0)\n"
                + "           additionalConstraints: BoxConstraints(biggest)\n",
            FrameworkDartTester.IgnoringHashCodes(list.ToStringDeep(minLevel: DiagnosticLevel.Info)));

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;

        Assert.Equal(600.0, position.ViewportDimension);
        Assert.Equal(0.0, position.MinScrollExtent);
    }

    [Fact(DisplayName = "ListView should not paint hidden children")]
    public void ListViewShouldNotPaintHiddenChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        var text = new Text("test");
        var controller = new ScrollController(initialScrollOffset: 300.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 200.0,
                child: new ListView(
                    cacheExtent: 500.0,
                    controller: controller,
                    children:
                    [
                        new SizedBox(height: 140.0, child: text),
                        new SizedBox(height: 160.0, child: text),
                        new SizedBox(height: 90.0, child: text),
                        new SizedBox(height: 110.0, child: text),
                        new SizedBox(height: 80.0, child: text),
                        new SizedBox(height: 70.0, child: text),
                    ])))));

        RenderSliverList list = tester.RenderObject<RenderSliverList>(Find.ByType<SliverList>());
        Assert.Equal(2, PaintRecording.Record(list).CountCalls("drawParagraph"));
    }

    [Fact(DisplayName = "ListView should paint with offset")]
    public void ListViewShouldPaintWithOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 120.0);

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 500.0,
            child: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(height: 250.0)),
                    new SliverList(
                        @delegate: ListView.Builder(
                            itemExtent: 100.0,
                            itemCount: 100,
                            itemBuilder: (_, _) =>
                                new SizedBox(height: 40.0, child: new Text("hey"))).ChildrenDelegate),
                ])))));

        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.ByType<Scrollable>());
        Assert.Equal(10, PaintRecording.Record(renderObject).CountCalls("drawParagraph"));
    }

    [Fact(DisplayName = "ListView should paint with rtl")]
    public void ListViewShouldPaintWithRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new SizedBox(
                height: 200.0,
                child: ListView.Builder(
                    padding: EdgeInsets.Zero,
                    scrollDirection: Axis.Horizontal,
                    itemExtent: 200.0,
                    itemCount: 10,
                    itemBuilder: (_, i) => new Container(
                        height: 200.0,
                        width: 200.0,
                        color: i % 2 == 0 ? _debugBlack : _debugRed)))));

        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.ByType<Scrollable>());
        Assert.Equal(4, PaintRecording.Record(renderObject).CountCalls("drawRect"));
    }
}
