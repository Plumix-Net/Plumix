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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_builder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ListView.builder mount/dismount smoke test")]
    public void ListViewBuilderMountDismountSmokeTest()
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
                    left: ListView.Builder(
                        itemExtent: 100.0,
                        itemBuilder: (context, index) =>
                        {
                            callbackTracker.Add(index);
                            return new SizedBox(
                                key: new ValueKey<int>(index),
                                height: 100.0,
                                child: new Text($"{index}"));
                        }),
                    right: new Text("Not Today")));
        }

        tester.PumpWidget(Builder());

        FlipWidgetState testWidget = tester.State<FlipWidgetState>(Find.ByType<FlipWidget>());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7, 8]);

        callbackTracker.Clear();
        testWidget.Flip();
        tester.Pump();

        Assert.Equal((int[])[], callbackTracker);

        callbackTracker.Clear();
        testWidget.Flip();
        tester.Pump();

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7, 8], callbackTracker);
        Check(visible: [0, 1, 2, 3, 4, 5], hidden: [6, 7, 8]);
    }

    [Fact(DisplayName = "ListView.builder vertical")]
    public void ListViewBuilderVertical()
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
                height: 400.0,
                child: new Text($"{index}", textDirection: TextDirection.Ltr));
        }

        Widget BuildWidget()
        {
            var controller = new ScrollController(initialScrollOffset: 300.0);

            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FlipWidget(
                    left: ListView.Builder(controller: controller, itemExtent: 200.0, itemBuilder: ItemBuilder),
                    right: new Text("Not Today")));
        }

        void JumpTo(double newScrollOffset)
        {
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
            scrollable.Position.JumpTo(newScrollOffset);
        }

        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5], callbackTracker);
        Check(visible: [1, 2, 3, 4], hidden: [0, 5]);
        callbackTracker.Clear();

        JumpTo(400.0);
        // now only 3 should fit, numbered 2-4.
        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6], callbackTracker);
        Check(visible: [2, 3, 4], hidden: [0, 1, 5, 6]);
        callbackTracker.Clear();

        JumpTo(500.0);
        // now 4 should fit, numbered 2-5.
        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6], callbackTracker);
        Check(visible: [2, 3, 4, 5], hidden: [0, 1, 6]);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView.builder horizontal")]
    public void ListViewBuilderHorizontal()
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
                width: 400.0,
                height: 500.0,
                child: new Text($"{index}"));
        }

        Widget BuildWidget()
        {
            var controller = new ScrollController(initialScrollOffset: 300.0);

            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FlipWidget(
                    left: ListView.Builder(
                        controller: controller,
                        itemBuilder: ItemBuilder,
                        itemExtent: 200.0,
                        scrollDirection: Axis.Horizontal),
                    right: new Text("Not Today")));
        }

        void JumpTo(double newScrollOffset)
        {
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
            scrollable.Position.JumpTo(newScrollOffset);
        }

        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6], callbackTracker);
        Check(visible: [1, 2, 3, 4, 5], hidden: [0, 6]);
        callbackTracker.Clear();

        JumpTo(400.0);
        // now only 4 should fit, numbered 2-5.
        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], callbackTracker);
        Check(visible: [2, 3, 4, 5], hidden: [0, 1, 6, 7]);
        callbackTracker.Clear();

        JumpTo(500.0);
        // now only 5 should fit, numbered 2-6.
        tester.PumpWidget(BuildWidget());

        Assert.Equal((int[])[0, 1, 2, 3, 4, 5, 6, 7], callbackTracker);
        Check(visible: [2, 3, 4, 5, 6], hidden: [0, 1, 7]);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView.builder 10 items, 2-3 items visible")]
    public void ListViewBuilder10Items23ItemsVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];

        // The root view is 800x600 in the test environment and our list
        // items are 300 tall. Scrolling should cause two or three items
        // to be built.
        Widget ItemBuilder(BuildContext context, int index)
        {
            callbackTracker.Add(index);
            return new Text($"{index}", key: new ValueKey<int>(index), textDirection: TextDirection.Ltr);
        }

        Widget testWidget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(itemBuilder: ItemBuilder, itemExtent: 300.0, itemCount: 10));

        void JumpTo(double newScrollOffset)
        {
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
            scrollable.Position.JumpTo(newScrollOffset);
        }

        tester.PumpWidget(testWidget);
        Assert.Equal((int[])[0, 1, 2], callbackTracker);
        Check(visible: [0, 1], hidden: [2]);
        callbackTracker.Clear();

        JumpTo(150.0);
        tester.Pump();

        Assert.Equal((int[])[3], callbackTracker);
        Check(visible: [0, 1, 2], hidden: [3]);
        callbackTracker.Clear();

        JumpTo(600.0);
        tester.Pump();

        Assert.Equal((int[])[4], callbackTracker);
        Check(visible: [2, 3], hidden: [0, 1, 4]);
        callbackTracker.Clear();

        JumpTo(750.0);
        tester.Pump();

        Assert.Equal((int[])[5], callbackTracker);
        Check(visible: [2, 3, 4], hidden: [0, 1, 5]);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView.builder 30 items with big jump, using prototypeItem")]
    public void ListViewBuilder30ItemsWithBigJumpUsingPrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> callbackTracker = [];

        // The root view is 800x600 in the test environment and our list
        // items are 300 tall. Scrolling should cause two or three items
        // to be built.
        Widget ItemBuilder(BuildContext context, int index)
        {
            callbackTracker.Add(index);
            return new Text($"{index}", key: new ValueKey<int>(index), textDirection: TextDirection.Ltr);
        }

        Widget testWidget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                itemBuilder: ItemBuilder,
                prototypeItem: new SizedBox(width: 800.0, height: 300.0),
                itemCount: 30));

        void JumpTo(double newScrollOffset)
        {
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
            scrollable.Position.JumpTo(newScrollOffset);
        }

        tester.PumpWidget(testWidget);

        // 2 is in the cache area, but not visible.
        Assert.Equal((int[])[0, 1, 2], callbackTracker);
        var initialExpectedHidden = Enumerable.Range(0, 28).Select<int, int>(i => i + 2).ToList();
        Check(visible: [0, 1], hidden: initialExpectedHidden);
        callbackTracker.Clear();

        // Jump to the end of the ListView.
        JumpTo(8400.0);
        tester.Pump();

        // 27 is in the cache area, but not visible.
        Assert.Equal((int[])[27, 28, 29], callbackTracker);
        var finalExpectedHidden = Enumerable.Range(0, 28).Select<int, int>(i => i).ToList();
        Check(visible: [28, 29], hidden: finalExpectedHidden);
        callbackTracker.Clear();
    }

    [Fact(DisplayName = "ListView.separated")]
    public void ListViewSeparated()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int itemCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: ListView.Separated(
                    itemCount: itemCount,
                    itemBuilder: (context, index) => new SizedBox(height: 100.0, child: new Text($"i{index}")),
                    separatorBuilder: (context, index) => new SizedBox(height: 10.0, child: new Text($"s{index}"))));
        }

        tester.PumpWidget(BuildFrame(itemCount: 0));
        Finds.Nothing(Find.Text("i0"));
        Finds.Nothing(Find.Text("s0"));

        tester.PumpWidget(BuildFrame(itemCount: 1));
        Finds.OneWidget(Find.Text("i0"));
        Finds.Nothing(Find.Text("s0"));

        tester.PumpWidget(BuildFrame(itemCount: 2));
        Finds.OneWidget(Find.Text("i0"));
        Finds.OneWidget(Find.Text("s0"));
        Finds.OneWidget(Find.Text("i1"));
        Finds.Nothing(Find.Text("s1"));

        // ListView's height is 600, so items i0-i5 and s0-s4 fit.
        tester.PumpWidget(BuildFrame(itemCount: 25));
        foreach (string s in (string[])["i0", "s0", "i1", "s1", "i2", "s2", "i3", "s3", "i4", "s4", "i5"])
        {
            Finds.OneWidget(Find.Text(s));
        }
        Finds.Nothing(Find.Text("s5"));
        Finds.Nothing(Find.Text("i6"));
    }

    [Fact(DisplayName = "ListView.separated uses correct semanticChildCount")]
    public void ListViewSeparatedUsesCorrectSemanticChildCount()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int itemCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: ListView.Separated(
                    itemCount: itemCount,
                    itemBuilder: (context, index) => new SizedBox(height: 100.0, child: new Text($"i{index}")),
                    separatorBuilder: (context, index) => new SizedBox(height: 10.0, child: new Text($"s{index}"))));
        }

        Scrollable Scrollable()
        {
            return tester.Widget<Scrollable>(Find.Descendant(
                of: Find.ByType<ListView>(),
                matching: Find.ByType<Scrollable>()));
        }

        tester.PumpWidget(BuildFrame(itemCount: 0));
        Assert.Equal(0, Scrollable().SemanticChildCount);

        tester.PumpWidget(BuildFrame(itemCount: 1));
        Assert.Equal(1, Scrollable().SemanticChildCount);

        tester.PumpWidget(BuildFrame(itemCount: 2));
        Assert.Equal(2, Scrollable().SemanticChildCount);

        tester.PumpWidget(BuildFrame(itemCount: 3));
        Assert.Equal(3, Scrollable().SemanticChildCount);

        tester.PumpWidget(BuildFrame(itemCount: 4));
        Assert.Equal(4, Scrollable().SemanticChildCount);
    }

    [Fact(DisplayName = "ListView.builder and SingleChildScrollView can work well together")]
    public void ListViewBuilderAndSingleChildScrollViewCanWorkWellTogether()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Builder(int itemCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new SingleChildScrollView(child: ListView.Builder(
                    shrinkWrap: true,
                    itemExtent: 35.0,
                    itemCount: itemCount,
                    itemBuilder: (context, index) => new Text("I love Flutter."))));
        }

        tester.PumpWidget(Builder(1));
        // Trigger relayout and garbage collect.
        tester.PumpWidget(Builder(2));
    }

    private static void Check(List<int>? visible = null, List<int>? hidden = null)
    {
        visible ??= [];
        hidden ??= [];
        foreach (int i in visible)
        {
            Finds.OneWidget(Find.Text($"{i}"));
        }
        foreach (int i in hidden)
        {
            Finds.Nothing(Find.Text($"{i}"));
        }
    }
}
