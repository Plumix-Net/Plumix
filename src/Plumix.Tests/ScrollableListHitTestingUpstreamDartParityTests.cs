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

// Dart parity source: flutter/packages/flutter/test/widgets/scrollable_list_hit_testing_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollableListHitTestingUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<int> Items = [0, 1, 2, 3, 4, 5];

    [Fact(DisplayName = "Tap item after scroll - horizontal")]
    public void TapItemAfterScrollHorizontal()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> tapped = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 50.0,
                child: new ListView(
                    dragStartBehavior: DragStartBehavior.Down,
                    itemExtent: 290.0,
                    scrollDirection: Axis.Horizontal,
                    children: Items.Select<int, Widget>(item => new GestureDetector(
                        onTap: () => tapped.Add(item),
                        dragStartBehavior: DragStartBehavior.Down,
                        child: new Text($"{item}"))).ToList())))));
        tester.Drag(Find.Text("2"), new Offset(-280.0, 0.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //  -280..10  = 0
        //    10..300 = 1
        //   300..590 = 2
        //   590..880 = 3
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
        Assert.Equal((int[])[], tapped);
        tester.Tap(Find.Text("2"));
        Assert.Equal((int[])[2], tapped);
    }

    [Fact(DisplayName = "Tap item after scroll - vertical")]
    public void TapItemAfterScrollVertical()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> tapped = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 50.0,
                child: new ListView(
                    dragStartBehavior: DragStartBehavior.Down,
                    itemExtent: 290.0,
                    children: Items.Select<int, Widget>(item => new GestureDetector(
                        onTap: () => tapped.Add(item),
                        dragStartBehavior: DragStartBehavior.Down,
                        child: new Text($"{item}"))).ToList())))));
        tester.Drag(Find.Text("1"), new Offset(0.0, -280.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 600px tall, and has the following items:
        //  -280..10  = 0
        //    10..300 = 1
        //   300..590 = 2
        //   590..880 = 3
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
        Assert.Equal((int[])[], tapped);
        tester.Tap(Find.Text("1"));
        Assert.Equal((int[])[1], tapped);
        tester.Tap(Find.Text("3"));
        Assert.Equal((int[])[1], tapped);
    }

    [Fact(DisplayName = "Padding scroll anchor start")]
    public void PaddingScrollAnchorStart()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> tapped = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 290.0,
                padding: EdgeInsets.FromLTRB(5.0, 20.0, 15.0, 10.0),
                children: Items.Select<int, Widget>(item => new GestureDetector(
                    onTap: () => tapped.Add(item),
                    child: new Text($"{item}"))).ToList())));
        tester.TapAt(new Offset(200.0, 19.0));
        Assert.Equal((int[])[], tapped);
        tester.TapAt(new Offset(200.0, 21.0));
        Assert.Equal((int[])[0], tapped);
        tester.TapAt(new Offset(4.0, 400.0));
        Assert.Equal((int[])[0], tapped);
        tester.TapAt(new Offset(6.0, 400.0));
        Assert.Equal((int[])[0, 1], tapped);
        tester.TapAt(new Offset(800.0 - 14.0, 400.0));
        Assert.Equal((int[])[0, 1], tapped);
        tester.TapAt(new Offset(800.0 - 16.0, 400.0));
        Assert.Equal((int[])[0, 1, 1], tapped);
    }

    [Fact(DisplayName = "Padding scroll anchor end")]
    public void PaddingScrollAnchorEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> tapped = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 290.0,
                reverse: true,
                padding: EdgeInsets.FromLTRB(5.0, 20.0, 15.0, 10.0),
                children: Items.Select<int, Widget>(item => new GestureDetector(
                    onTap: () => tapped.Add(item),
                    child: new Text($"{item}"))).ToList())));
        tester.TapAt(new Offset(200.0, 600.0 - 9.0));
        Assert.Equal((int[])[], tapped);
        tester.TapAt(new Offset(200.0, 600.0 - 11.0));
        Assert.Equal((int[])[0], tapped);
        tester.TapAt(new Offset(4.0, 200.0));
        Assert.Equal((int[])[0], tapped);
        tester.TapAt(new Offset(6.0, 200.0));
        Assert.Equal((int[])[0, 1], tapped);
        tester.TapAt(new Offset(800.0 - 14.0, 200.0));
        Assert.Equal((int[])[0, 1], tapped);
        tester.TapAt(new Offset(800.0 - 16.0, 200.0));
        Assert.Equal((int[])[0, 1, 1], tapped);
    }

    [Fact(DisplayName = "Tap immediately following clamped overscroll")]
    public void TapImmediatelyFollowingClampedOverscroll()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/5709
        List<int> tapped = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 200.0,
                children: Items.Select<int, Widget>(item => new GestureDetector(
                    onTap: () => tapped.Add(item),
                    child: new Text($"{item}"))).ToList())));

        tester.Fling(Find.Text("0"), new Offset(0.0, 400.0), 1000.0);
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(0.0, scrollable.Position.Pixels);

        tester.TapAt(new Offset(200.0, 100.0));
        Assert.Equal((int[])[0], tapped);
    }
}
