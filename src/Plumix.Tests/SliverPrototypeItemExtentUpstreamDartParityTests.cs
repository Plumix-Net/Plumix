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

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_prototype_item_extent_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverPrototypeItemExtentUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SliverPrototypeExtentList.builder test")]
    public void SliverPrototypeExtentListBuilderTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                SliverPrototypeExtentList.Builder(
                    itemBuilder: (context, index) => new TestItem(item: index),
                    prototypeItem: new TestItem(item: -1, height: 100.0),
                    itemCount: 20),
            ])));

        // The viewport is 600 pixels high, lazily created items are 100 pixels high.
        for (int i = 0; i < 6; i += 1)
        {
            Finder item = Find.WidgetWithText(typeof(Container), $"Item {i}");
            Finds.OneWidget(item);
            Assert.Equal(i * 100.0, tester.GetTopLeft(item).Dy);
            Assert.Equal(100.0, tester.GetSize(item).Height);
        }
        for (int i = 7; i < 20; i += 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }
    }

    [Fact(DisplayName = "SliverPrototypeExtentList.builder test")]
    public void SliverPrototypeExtentListBuilderTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                SliverPrototypeExtentList.Builder(
                    prototypeItem: new TestItem(item: -1, height: 100.0),
                    itemBuilder: (context, index) => new TestItem(item: index),
                    itemCount: 8),
            ])));

        // The viewport is 600 pixels high, lazily created items are 100 pixels high.
        for (int i = 0; i < 6; i += 1)
        {
            Finder item = Find.WidgetWithText(typeof(Container), $"Item {i}");
            Finds.OneWidget(item);
            Assert.Equal(i * 100.0, tester.GetTopLeft(item).Dy);
            Assert.Equal(100.0, tester.GetSize(item).Height);
        }
        Finds.Nothing(Find.Text("Item 7"));
    }

    [Fact(DisplayName = "SliverPrototypeExtentList vertical scrolling basics")]
    public void SliverPrototypeExtentListVerticalScrollingBasics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(count: 20, height: 100.0));

        // The viewport is 600 pixels high, lazily created items are 100 pixels high.
        for (int i = 0; i < 6; i += 1)
        {
            Finder item = Find.WidgetWithText(typeof(Container), $"Item {i}");
            Finds.OneWidget(item);
            Assert.Equal(i * 100.0, tester.GetTopLeft(item).Dy);
            Assert.Equal(100.0, tester.GetSize(item).Height);
        }
        for (int i = 7; i < 20; i += 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }

        // Fling scroll to the end.
        tester.Fling(Find.Text("Item 2"), new Offset(0.0, -200.0), 5000.0);
        tester.PumpAndSettle();

        for (int i = 19; i >= 14; i -= 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
        for (int i = 13; i >= 0; i -= 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }
    }

    [Fact(DisplayName = "SliverPrototypeExtentList horizontal scrolling basics")]
    public void SliverPrototypeExtentListHorizontalScrollingBasics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(count: 20, width: 100.0, scrollDirection: Axis.Horizontal));

        // The viewport is 800 pixels wide, lazily created items are 100 pixels wide.
        for (int i = 0; i < 8; i += 1)
        {
            Finder item = Find.WidgetWithText(typeof(Container), $"Item {i}");
            Finds.OneWidget(item);
            Assert.Equal(i * 100.0, tester.GetTopLeft(item).Dx);
            Assert.Equal(100.0, tester.GetSize(item).Width);
        }
        for (int i = 9; i < 20; i += 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }

        // Fling scroll to the end.
        tester.Fling(Find.Text("Item 3"), new Offset(-200.0, 0.0), 5000.0);
        tester.PumpAndSettle();

        for (int i = 19; i >= 12; i -= 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
        for (int i = 11; i >= 0; i -= 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }
    }

    [Fact(DisplayName = "SliverPrototypeExtentList change the prototype item")]
    public void SliverPrototypeExtentListChangeThePrototypeItem()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(count: 10, height: 60.0));

        // The viewport is 600 pixels high, each of the 10 items is 60 pixels high
        for (int i = 0; i < 10; i += 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }

        tester.PumpWidget(BuildFrame(count: 10, height: 120.0));

        // Now the items are 120 pixels high, so only 5 fit.
        for (int i = 0; i < 5; i += 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
        for (int i = 5; i < 10; i += 1)
        {
            Finds.Nothing(Find.Text($"Item {i}"));
        }

        tester.PumpWidget(BuildFrame(count: 10, height: 60.0));

        // Now they all fit again
        for (int i = 0; i < 10; i += 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
    }

    [Fact(DisplayName = "SliverPrototypeExtentList first item is also the prototype")]
    public void SliverPrototypeExtentListFirstItemIsAlsoThePrototype()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> items = Enumerable.Range(0, 10).Select<int, Widget>(index => new TestItem(
            key: new ValueKey<int>(index),
            item: index,
            height: index == 0 ? 60.0 : null)).ToList().ToList();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverPrototypeExtentList(
                        prototypeItem: items[0],
                        @delegate: new SliverChildBuilderDelegate((context, index) => items[index], childCount: 10)),
                ])));

        // Item 0 exists in the list and as the prototype item.
        Assert.Equal(2, tester.WidgetList<Widget>(Find.Text("Item 0", skipOffstage: false)).Count());

        for (int i = 1; i < 10; i += 1)
        {
            Finds.OneWidget(Find.Text($"Item {i}"));
        }
    }

    [Fact(DisplayName = "SliverPrototypeExtentList prototypeItem paint transform is zero.")]
    public void SliverPrototypeExtentListPrototypeItemPaintTransformIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/67117
        // This test ensures that the SliverPrototypeExtentList does not cause an
        // assertion error when calculating the paint transform of its prototypeItem.
        // The paint transform of the prototypeItem should be zero, since it is not visible.
        var prototypeKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFrame(count: 20, height: 100.0, prototypeKey: prototypeKey));

        RenderObject scrollView = tester.RenderObject<RenderObject>(Find.ByType<CustomScrollView>());
        RenderObject prototype = prototypeKey.CurrentContext!.FindRenderObject()!;

        Assert.Equal(Matrix4.Zero(), prototype.GetTransformTo(scrollView));
    }

    private sealed class TestItem : StatelessWidget
    {
        public int Item { get; }

        public double? Width { get; }

        public double? Height { get; }

        public TestItem(int item, Key? key = null, double? width = null, double? height = null) : base(key: key)
        {
            Item = item;
            Width = width;
            Height = height;
        }

        public override Widget Build(BuildContext context)
        {
            return new Container(
                width: Width,
                height: Height,
                alignment: Alignment.Center,
                child: new Text($"Item {Item}", textDirection: TextDirection.Ltr));
        }
    }

    private static Widget BuildFrame(
        int? count = null,
        double? width = null,
        double? height = null,
        Axis? scrollDirection = null,
        Key? prototypeKey = null)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                scrollDirection: scrollDirection ?? Axis.Vertical,
                slivers:
                [
                    new SliverPrototypeExtentList(
                        prototypeItem: new TestItem(item: -1, width: width, height: height, key: prototypeKey),
                        @delegate: new SliverChildBuilderDelegate(
                            (context, index) => new TestItem(item: index),
                            childCount: count)),
                ]));
    }
}
