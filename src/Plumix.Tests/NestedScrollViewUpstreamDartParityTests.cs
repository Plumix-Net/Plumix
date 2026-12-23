using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/nested_scroll_view_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NestedScrollViewUpstreamDartParityTests
{
    [Fact(DisplayName = "ScrollDirection test")]
    public void ScrollDirectionTest()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/107101
        List<ScrollDirection> receivedResult = [];
        List<ScrollDirection> expectedReverseResult = [ScrollDirection.Reverse, ScrollDirection.Idle];
        List<ScrollDirection> expectedForwardResult = [ScrollDirection.Forward, ScrollDirection.Idle];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NotificationListener<UserScrollNotification>(
            onNotification: notification =>
            {
                if (notification.Depth != 1)
                {
                    return true;
                }
                receivedResult.Add(notification.Direction);
                return true;
            },
            child: new NestedScrollView(
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverAppBar(expandedHeight: 250.0, pinned: true),
                ],
                body: ListView.Builder(
                    padding: EdgeInsets.All(8.0),
                    itemCount: 30,
                    itemBuilder: (context, index) => new SizedBox(
                        height: 50.0,
                        child: new Center(child: new Text($"Item {index}")))))))));

        // Fling down to trigger ballistic activity
        tester.Fling(Find.Text("Item 3"), new Offset(0.0, -250.0), 10000.0);
        tester.PumpAndSettle();

        Assert.Equal(expectedReverseResult, receivedResult);

        receivedResult.Clear();

        // Drag forward, without ballistic activity
        tester.Drag(Find.Text("Item 29"), new Offset(0.0, 20.0));
        tester.Pump();

        Assert.Equal(expectedForwardResult, receivedResult);
    }

    [Fact(DisplayName = "NestedScrollView respects clipBehavior")]
    public void NestedScrollViewRespectsClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(NestedScrollView nestedScrollView)
        {
            return new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(data: new MediaQueryData(), child: nestedScrollView)));
        }

        tester.PumpWidget(Build(new NestedScrollView(
            headerSliverBuilder: (context, innerBoxIsScrolled) => [new SliverAppBar()],
            body: new Container(height: 2000.0))));

        // 1st, check that the render object has received the default clip behavior.
        RenderNestedScrollViewViewport renderObject =
            tester.AllRenderObjects.OfType<RenderNestedScrollViewViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        // 2nd, check that the painting context has received the default clip behavior.
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        // 3rd, pump a new widget to check that the render object can update its clip behavior.
        tester.PumpWidget(Build(new NestedScrollView(
            headerSliverBuilder: (context, innerBoxIsScrolled) => [new SliverAppBar()],
            body: new Container(height: 2000.0),
            clipBehavior: Clip.AntiAlias)));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);

        // 4th, check that a non-default clip behavior can be sent to the painting context.
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.AntiAlias, context.ClipBehavior);
    }

    [Fact(DisplayName = "NestedScrollView always scrolls outer scrollable first")]
    public void NestedScrollViewAlwaysScrollsOuterScrollableFirst()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/136199
        Key innerKey = new UniqueKey();
        var outerKey = new LabeledGlobalKey<NestedScrollViewState>(null);

        var outerController = new ScrollController();
        tester.AddTearDown(() => outerController.Dispose());

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Scaffold(body: new NestedScrollView(
                    key: outerKey,
                    controller: outerController,
                    physics: new BouncingScrollPhysics(),
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        new SliverToBoxAdapter(child: new Container(color: Colors.Green, height: 300.0)),
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: new SliverToBoxAdapter(child: new Container(color: Colors.Blue, height: 64.0))),
                    ],
                    body: new SingleChildScrollView(
                        key: innerKey,
                        physics: new BouncingScrollPhysics(),
                        child: new Container(
                            decoration: new BoxDecoration(Gradient: new LinearGradient(
                                begin: Alignment.TopCenter,
                                end: Alignment.BottomCenter,
                                colors: [Colors.Black, Colors.Blue],
                                stops: [0.0, 1.0])),
                            height: 800.0)))));
        }

        tester.PumpWidget(Build());

        ScrollController outer = outerKey.CurrentState!.OuterController;
        ScrollController inner = outerKey.CurrentState!.InnerController;

        // Assert the initial positions
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        outerController.AddListener(() =>
        {
            Assert.Fail("Outer controller should not be scrolling");
        });

        tester.Drag(Find.ByKey(innerKey), new Offset(0.0, 2000.0));
        // Over-scroll the inner Scrollable to the bottom
        // Using a precise value to make addition/subtraction possible later in the test
        // Which better conveys the intent of the test
        // The value is not equal to 2000 due to BouncingScrollPhysics of the inner Scrollable
        const double endPosition = -1974.0862087158384;
        var nextFrame = TimeSpan.FromMicroseconds(16666);

        // Assert positions after over-scrolling
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(endPosition, inner.Offset);

        tester.Fling(Find.ByKey(innerKey), new Offset(0.0, -600.0), 2000.0);
        // Fling the inner Scrollable to the top
        // Assert positions after fling
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(endPosition + 600.0, inner.Offset);

        tester.Pump(nextFrame);

        // Assert positions after pump
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(endPosition + 600.0, inner.Offset);

        double currentOffset = inner.Offset;
        int maxNumberOfSteps = 100;

        while (inner.Offset < 0.0)
        {
            maxNumberOfSteps--;
            if (maxNumberOfSteps <= 0)
            {
                Assert.Fail("Scrolling did not settle in an expected number of steps.");
            }
            tester.Pump(nextFrame);
            Assert.True(inner.Offset >= currentOffset);
            Assert.Equal(0.0, outer.Offset);

            currentOffset = inner.Offset;
        }

        // Assert positions returned to/stayed at 0.0
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        tester.PumpAndSettle();

        // Assert values settle at 0.0
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);
    }

    [Fact(DisplayName = "NestedScrollView allows taps on children while over-scrolled to the top")]
    public void NestedScrollViewAllowsTapsOnChildrenWhileOverScrolledToTheTop()
    {
        using var tester = new FrameworkDartTester();
        Key innerKey = new UniqueKey();
        var outerKey = new LabeledGlobalKey<NestedScrollViewState>(null);

        var outerController = new ScrollController();
        tester.AddTearDown(() => outerController.Dispose());

        var frame = TimeSpan.FromMilliseconds(16);
        bool tapped = false;

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Scaffold(body: new NestedScrollView(
                    key: outerKey,
                    controller: outerController,
                    physics: new BouncingScrollPhysics(),
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        new SliverToBoxAdapter(child: new Container(color: Colors.Green, height: 300.0)),
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: new SliverToBoxAdapter(child: new Container(color: Colors.Blue, height: 64.0))),
                    ],
                    body: ListView.Builder(
                        key: innerKey,
                        physics: new BouncingScrollPhysics(),
                        itemCount: 15,
                        itemBuilder: (context, index) => new TestListTile(
                            title: new Text($"Item {index}"),
                            onTap: () => tapped = true)))));
        }

        tester.PumpWidget(Build());

        ScrollController outer = outerKey.CurrentState!.OuterController;
        ScrollController inner = outerKey.CurrentState!.InnerController;

        // Assert the initial positions
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        // Over-scroll the inner Scrollable to the top
        tester.Fling(Find.ByKey(innerKey), new Offset(0.0, 200.0), 2000.0);

        for (int i = 0; i < 5; i++)
        {
            tester.Pump(frame);
        }

        // Ensure the inner Scrollable is over-scrolled
        Assert.True(inner.Offset < 0.0);

        // Tap on the first item in the ListView
        tester.Tap(Find.Text("Item 0"));
        Assert.True(tapped);
        tapped = false;

        tester.Pump(frame);

        tester.Tap(Find.Text("Item 1"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();

        tester.Tap(Find.Text("Item 0"));
        Assert.True(tapped);
        tapped = false;
    }

    [Fact(DisplayName = "NestedScrollView absorbs touch to stop scrolling when not at the edge")]
    public void NestedScrollViewAbsorbsTouchToStopScrollingWhenNotAtTheEdge()
    {
        using var tester = new FrameworkDartTester();
        Key innerKey = new UniqueKey();
        var outerKey = new LabeledGlobalKey<NestedScrollViewState>(null);

        var outerController = new ScrollController();
        tester.AddTearDown(() => outerController.Dispose());

        var frame = TimeSpan.FromMilliseconds(16);
        bool tapped = false;

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Scaffold(body: new NestedScrollView(
                    key: outerKey,
                    controller: outerController,
                    physics: new BouncingScrollPhysics(),
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        new SliverToBoxAdapter(child: new Container(color: Colors.Green, height: 300.0)),
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: new SliverToBoxAdapter(child: new Container(color: Colors.Blue, height: 64.0))),
                    ],
                    body: ListView.Builder(
                        key: innerKey,
                        physics: new BouncingScrollPhysics(),
                        itemExtent: 56.0,
                        itemCount: 15,
                        itemBuilder: (context, index) => new TestListTile(
                            title: new Text($"Item {index}"),
                            onTap: () => tapped = true)))));
        }

        tester.PumpWidget(Build());

        ScrollController outer = outerKey.CurrentState!.OuterController;
        ScrollController inner = outerKey.CurrentState!.InnerController;

        // Assert the initial positions
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        // Fling to somewhere in the middle of the outer Scrollable
        tester.Fling(Find.ByKey(innerKey), new Offset(0.0, -200.0), 2000.0);

        for (int i = 0; i < 3; i++)
        {
            tester.Pump(frame);
        }

        // Ensure we are not at the edge
        Assert.True(outer.Offset > 0.0);
        Assert.True(outer.Offset < outer.Position.MaxScrollExtent);
        double offset = outer.Offset;

        // Tap on the first item in the ListView
        tester.Tap(Find.Text("Item 2"));
        Assert.False(tapped);

        tester.Pump(frame);

        // Ensure the outer Scrollable is not moving
        Assert.Equal(outer.Offset, offset);

        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;

        tester.PumpAndSettle();

        tester.Tap(Find.Text("Item 2"));
        Assert.True(tapped);
        tapped = false;

        // Fling the scrollable further
        tester.Fling(Find.ByKey(innerKey), new Offset(0.0, -200.0), 2000.0);

        for (int i = 0; i < 3; i++)
        {
            tester.Pump(frame);
        }

        // Ensure the outer Scrollable is at edge
        Assert.Equal(outer.Position.MaxScrollExtent, outer.Offset);
        // Ensure the inner Scrollable is not over-scrolled yet
        Assert.True(inner.Offset < inner.Position.MaxScrollExtent);

        double innerOffset = inner.Offset;

        // Tap on an item near the end of the ListView
        tester.Tap(Find.Text("Item 10"));
        Assert.False(tapped);

        tester.Pump(frame);

        // Ensure the inner Scrollable is not moving
        Assert.Equal(inner.Offset, innerOffset);

        // Tapping on an item should register the tap normally, as the scrollable is idle
        tester.Tap(Find.Text("Item 10"));
        Assert.True(tapped);
    }

    [Fact(DisplayName = "NestedScrollView when over-scrolled at the end allows touches on children")]
    public void NestedScrollViewWhenOverScrolledAtTheEndAllowsTouchesOnChildren()
    {
        using var tester = new FrameworkDartTester();
        Key innerKey = new UniqueKey();
        var outerKey = new LabeledGlobalKey<NestedScrollViewState>(null);

        var outerController = new ScrollController();
        tester.AddTearDown(() => outerController.Dispose());

        var frame = TimeSpan.FromMilliseconds(16);
        bool tapped = false;

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Scaffold(body: new NestedScrollView(
                    key: outerKey,
                    controller: outerController,
                    physics: new BouncingScrollPhysics(),
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        new SliverToBoxAdapter(child: new Container(color: Colors.Green, height: 300.0)),
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: new SliverToBoxAdapter(child: new Container(color: Colors.Blue, height: 64.0))),
                    ],
                    body: ListView.Builder(
                        key: innerKey,
                        physics: new BouncingScrollPhysics(),
                        itemExtent: 56.0,
                        itemCount: 15,
                        itemBuilder: (context, index) => new TestListTile(
                            title: new Text($"Item {index}"),
                            onTap: () => tapped = true)))));
        }

        tester.PumpWidget(Build());

        ScrollController outer = outerKey.CurrentState!.OuterController;
        ScrollController inner = outerKey.CurrentState!.InnerController;

        // Assert the initial positions
        Assert.Equal(0.0, outer.Offset);
        Assert.Equal(0.0, inner.Offset);

        // Fling to somewhere in the middle of the outer Scrollable
        tester.Fling(Find.ByKey(innerKey), new Offset(0.0, -2000.0), 2000.0);

        for (int i = 0; i < 10; i++)
        {
            tester.Pump(frame);
        }

        // Ensure the outer Scrollable is at edge
        Assert.Equal(outer.Position.MaxScrollExtent, outer.Offset);
        // Ensure the inner Scrollable is over-scrolled
        Assert.True(inner.Offset > inner.Position.MaxScrollExtent);

        // Tap on an item near the end of the ListView
        tester.Tap(Find.Text("Item 14"));
        Assert.True(tapped);
        tapped = false;

        double settleOffset = inner.Offset;

        for (int i = 0; i < 5; i++)
        {
            tester.Pump(frame);
            tester.Pump(frame);
            // Pump a second frame to ensure the Scrollable has a chance to move
            tester.Tap(Find.Text("Item 14"));
            Assert.True(tapped);
            tapped = false;
            // Ensure the inner Scrollable is settling
            Assert.True(settleOffset > inner.Offset);
            settleOffset = inner.Offset;
        }

        tester.PumpAndSettle();

        tester.Tap(Find.Text("Item 14"));
        Assert.True(tapped);
    }

    [Theory(DisplayName = "NestedScrollView overscroll and release and hold")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void NestedScrollViewOverscrollAndReleaseAndHold(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildTest());
        Finds.OneWidget(Find.Text("aaa2"));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Offset point1 = tester.GetCenter(Find.Text("aaa1"));
        if (PlatformDefaults.TargetPlatform == TargetPlatform.MacOS)
        {
            tester.DragFrom(point1, new Offset(0.0, 400.0));
        }
        else
        {
            tester.DragFrom(point1, new Offset(0.0, 200.0));
        }
        tester.Pump();
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        tester.FlingFrom(point1, new Offset(0.0, -80.0), 50000.0);
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Offset point2 = tester.GetCenter(Find.Text("aaa1"));
        Assert.True(point2.Dy > point1.Dy);
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
    }

    [Theory(DisplayName = "NestedScrollView overscroll and release and hold")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void NestedScrollViewOverscrollAndReleaseAndHold2(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildTest());
        Finds.OneWidget(Find.Text("aaa2"));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Offset point = tester.GetCenter(Find.Text("aaa1"));
        if (PlatformDefaults.TargetPlatform == TargetPlatform.MacOS)
        {
            tester.FlingFrom(point, new Offset(0.0, 200.0), 15000.0);
        }
        else
        {
            tester.FlingFrom(point, new Offset(0.0, 200.0), 5000.0);
        }
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text("aaa2"));
        TestGesture gesture1 = tester.StartGesture(point, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(5000));
        Finds.Nothing(Find.Text("aaa2"));
        gesture1.MoveBy(new Offset(0.0, 50.0));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text("aaa2"));
        tester.Pump(TimeSpan.FromMilliseconds(1000));
    }

    [Theory(DisplayName = "NestedScrollView overscroll and release")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void NestedScrollViewOverscrollAndRelease(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildTest());
        Finds.OneWidget(Find.Text("aaa2"));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        TestGesture gesture1 = tester.StartGesture(tester.GetCenter(Find.Text("aaa1")), kind: PointerDeviceKind.Touch);
        gesture1.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("aaa2"));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture1.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("aaa2"));
    }

    [Fact(DisplayName = "NestedScrollView")]
    public void NestedScrollViewControlTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildTest());
        Finds.OneWidget(Find.Text("aaa2"));
        Finds.Nothing(Find.Text("aaa3"));
        Finds.Nothing(Find.Text("bbb1"));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        tester.Drag(Find.Text("AA"), new Offset(0.0, -20.0));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(180.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        tester.Drag(Find.Text("AA"), new Offset(0.0, -20.0));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(160.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        tester.Drag(Find.Text("AA"), new Offset(0.0, -20.0));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(140.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        Finds.Nothing(Find.Text("aaa4"));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        tester.Fling(Find.Text("AA"), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(250));
        Finds.OneWidget(Find.Text("aaa4"));

        double minHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.True(minHeight < 140.0);

        tester.Pump(TimeSpan.FromMilliseconds(250));
        tester.Tap(Find.Text("BB"));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(250));
        Finds.Nothing(Find.Text("aaa4"));
        Finds.OneWidget(Find.Text("bbb1"));

        tester.Pump(TimeSpan.FromMilliseconds(250));
        tester.Tap(Find.Text("CC"));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(250));
        Finds.Nothing(Find.Text("bbb1"));
        Finds.OneWidget(Find.Text("ccc1"));
        Assert.Equal(minHeight, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        tester.Pump(TimeSpan.FromMilliseconds(250));
        tester.Fling(Find.Text("AA"), new Offset(0.0, 50.0), 10000.0);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(250));
        Finds.OneWidget(Find.Text("ccc1"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
    }

    [Fact(DisplayName = "NestedScrollView with a ScrollController")]
    public void NestedScrollViewWithAScrollController()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController(initialScrollOffset: 50.0);
        tester.AddTearDown(() => controller.Dispose());

        double scrollOffset = default;
        controller.AddListener(() => scrollOffset = controller.Offset);

        tester.PumpWidget(BuildTest(controller: controller));
        Assert.Equal(0.0, controller.Position.MinScrollExtent);
        Assert.Equal(50.0, controller.Position.Pixels);
        Assert.Equal(200.0, controller.Position.MaxScrollExtent);

        // The appbar's expandedHeight - initialScrollOffset = 150.
        Assert.Equal(150.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Fully expand the appbar by scrolling (no animation) to 0.0.
        controller.JumpTo(0.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollOffset);
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Scroll back to 50.0 animating over 100ms.
        controller.AnimateTo(50.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.Pump();
        tester.Pump();
        Assert.Equal(0.0, scrollOffset);
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // 50ms - halfway to scroll offset = 50.0.
        Assert.Equal(25.0, scrollOffset);
        Assert.Equal(175.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // 100ms - all the way to scroll offset = 50.0.
        Assert.Equal(50.0, scrollOffset);
        Assert.Equal(150.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Scroll to the end, (we're not scrolling to the end of the list that contains aaa1,
        // just to the end of the outer scrollview). Verify that the first item in each tab
        // is still visible.
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(200.0, scrollOffset);
        Finds.OneWidget(Find.Text("aaa1"));

        tester.Tap(Find.Text("BB"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("bbb1"));

        tester.Tap(Find.Text("CC"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("ccc1"));

        tester.Tap(Find.Text("DD"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("ddd1"));
    }

    [Fact(DisplayName = "Three NestedScrollViews with one ScrollController")]
    public void ThreeNestedScrollViewsWithOneScrollController()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TrackingScrollController();
        tester.AddTearDown(() => controller.Dispose());
        Assert.Null(controller.MostRecentlyUpdatedPosition);
        Assert.Equal(0.0, controller.InitialScrollOffset);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                children:
                [
                    BuildTest(controller: controller, title: "Page0"),
                    BuildTest(controller: controller, title: "Page1"),
                    BuildTest(controller: controller, title: "Page2"),
                ])));

        // Initially Page0 is visible and Page0's appbar is fully expanded (height = 200.0).
        Finds.OneWidget(Find.Text("Page0"));
        Finds.Nothing(Find.Text("Page1"));
        Finds.Nothing(Find.Text("Page2"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // A scroll collapses Page0's appbar to 150.0.
        controller.JumpTo(50.0);
        tester.PumpAndSettle();
        Assert.Equal(150.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Fling to Page1. Page1's appbar height is the same as the appbar for Page0.
        tester.Fling(Find.Text("Page0"), new Offset(-100.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page0"));
        Finds.OneWidget(Find.Text("Page1"));
        Finds.Nothing(Find.Text("Page2"));
        Assert.Equal(150.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Expand Page1's appbar and then fling to Page2. Page2's appbar appears
        // fully expanded.
        controller.JumpTo(0.0);
        tester.PumpAndSettle();
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        tester.Fling(Find.Text("Page1"), new Offset(-100.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page0"));
        Finds.Nothing(Find.Text("Page1"));
        Finds.OneWidget(Find.Text("Page2"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
    }

    [Fact(DisplayName = "NestedScrollViews with custom physics")]
    public void NestedScrollViewsWithCustomPhysics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new NestedScrollView(
                        physics: new CustomPhysics(),
                        headerSliverBuilder: (context, innerBoxIsScrolled) =>
                        [
                            new SliverAppBar(floating: true, title: new Text("AA")),
                        ],
                        body: new Container())))));
        Finds.OneWidget(Find.Text("AA"));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Offset point1 = tester.GetCenter(Find.Text("AA"));
        tester.DragFrom(point1, new Offset(0.0, 200.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Offset point2 = tester.GetCenter(Find.Text("AA", skipOffstage: false));
        Assert.True(point1.Dy > point2.Dy);
    }

    [Fact(DisplayName = "NestedScrollViews respect NeverScrollableScrollPhysics")]
    public void NestedScrollViewsRespectNeverScrollableScrollPhysics()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/113753
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new NestedScrollView(
                        physics: new NeverScrollableScrollPhysics(),
                        headerSliverBuilder: (context, innerBoxIsScrolled) =>
                        [
                            new SliverAppBar(floating: true, title: new Text("AA")),
                        ],
                        body: new Container())))));

        Finds.OneWidget(Find.Text("AA"));
        Offset point1 = tester.GetCenter(Find.Text("AA"));

        tester.DragFrom(point1, new Offset(0.0, -200.0));
        tester.Pump();

        Offset point2 = tester.GetCenter(Find.Text("AA", skipOffstage: false));
        Assert.Equal(point2, point1);
    }

    [Fact(DisplayName = "NestedScrollView and internal scrolling")]
    public void NestedScrollViewAndInternalScrolling()
    {
        using var tester = new FrameworkDartTester();
        RenderingDebug.DisableShadows = false;
        List<string> tabs = ["Hello", "World"];
        int buildCount = 0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Plumix.Material.Material(child: new DefaultTabController(
                length: tabs.Count,
                child: new NestedScrollView(
                    dragStartBehavior: DragStartBehavior.Down,
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    {
                        buildCount += 1;
                        // THIS LINE IS NOT IN THE ORIGINAL -- ADDED FOR TEST
                        // These are the slivers that show up in the "outer" scroll view.
                        return
                        [
                            new SliverOverlapAbsorber(
                                handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                                sliver: new SliverAppBar(
                                    title: new Text("Books"),
                                    pinned: true,
                                    expandedHeight: 150.0,
                                    forceElevated: innerBoxIsScrolled,
                                    bottom: new TabBar(
                                        tabs: tabs.Select(name => new Tab(text: name)).ToList(),
                                        dragStartBehavior: DragStartBehavior.Down))),
                        ];
                    },
                    body: new TabBarView(
                        dragStartBehavior: DragStartBehavior.Down,
                        children: tabs.Select(name => new SafeArea(
                            top: false,
                            bottom: false,
                            child: new Builder(builder: context => new CustomScrollView(
                                key: new PageStorageKey<string>(name),
                                dragStartBehavior: DragStartBehavior.Down,
                                slivers:
                                [
                                    new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(
                                        context)),
                                    new SliverPadding(
                                        padding: EdgeInsets.All(8.0),
                                        sliver: SliverFixedExtentList.Builder(
                                            itemExtent: 48.0,
                                            itemCount: 30,
                                            itemBuilder: (context, index) =>
                                            {
                                                // This builder is called for each child.
                                                // In this example, we just number each list
                                                // item.
                                                return new TestListTile(title: new Text($"Item {index}"));
                                            })),
                                ])))).ToList()))))));

        RenderObject? DfsFindPhysicalLayer(RenderObject @object)
        {
            Assert.NotNull(@object);
            if (@object is RenderPhysicalModel || @object is RenderPhysicalShape)
            {
                return @object;
            }
            List<RenderObject> children = [];
            @object.VisitChildren(children.Add);
            foreach (var child in children)
            {
                RenderObject? result = DfsFindPhysicalLayer(child);
                if (result != null)
                {
                    return result;
                }
            }
            return null;
        }

        RenderObject nestedScrollViewLayer = Find.ByType<NestedScrollView>().Evaluate().First().RenderObject!;
        void CheckPhysicalLayer(double elevation)
        {
            RenderObject? physicalModel = DfsFindPhysicalLayer(nestedScrollViewLayer);
            Assert.NotNull(physicalModel);
            // ignore: avoid_dynamic_calls
            Assert.Equal(
                elevation,
                physicalModel is RenderPhysicalModel model
                    ? model.Elevation
                    : ((RenderPhysicalShape)physicalModel!).Elevation);
        }

        int expectedBuildCount = 0;
        expectedBuildCount += 1;
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 18"));
        CheckPhysicalLayer(elevation: 0.0);
        // scroll down
        TestGesture gesture0 = tester.StartGesture(
            tester.GetCenter(Find.Text("Item 2")),
            kind: PointerDeviceKind.Touch);
        gesture0.MoveBy(new Offset(0.0, -120.0));
        // tiny bit more than the pinned app bar height (56px * 2)
        tester.Pump();
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 18"));
        gesture0.Up();
        tester.Pump(TimeSpan.FromMilliseconds(1));
        // start shadow animation
        expectedBuildCount += 1;
        Assert.Equal(expectedBuildCount, buildCount);
        tester.Pump(TimeSpan.FromMilliseconds(1));
        // during shadow animation
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 0.00018262863159179688);
        tester.Pump(TimeSpan.FromSeconds(1));
        // end shadow animation
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 4.0);
        // scroll down
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.Text("Item 2")),
            kind: PointerDeviceKind.Touch);
        gesture1.MoveBy(new Offset(0.0, -800.0));
        tester.Pump();
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 4.0);
        Finds.Nothing(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 18"));
        gesture1.Up();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 4.0);
        // swipe left to bring in tap on the right
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<NestedScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture2.MoveBy(new Offset(-400.0, 0.0));
        tester.Pump();
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.OneWidget(Find.Text("Item 18"));
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.OneWidget(Find.Text("Item 0"));
        Assert.Equal(
            tester.GetBottomLeft(Find.ByType<AppBar>()).Dy + 8.0,
            tester.GetTopLeft(Find.Ancestor(of: Find.Text("Item 0"), matching: Find.ByType<TestListTile>())).Dy);
        CheckPhysicalLayer(elevation: 4.0);
        gesture2.Up();
        tester.Pump();
        // start sideways scroll
        tester.Pump(TimeSpan.FromSeconds(1));
        // end sideways scroll, triggers shadow going away
        Assert.Equal(expectedBuildCount, buildCount);
        tester.Pump(TimeSpan.FromSeconds(1));
        // start shadow going away
        expectedBuildCount += 1;
        Assert.Equal(expectedBuildCount, buildCount);
        tester.Pump(TimeSpan.FromSeconds(1));
        // end shadow going away
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.Nothing(Find.Text("Item 18"));
        Finds.OneWidget(Find.Text("Item 2"));
        CheckPhysicalLayer(elevation: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // just checking we don't rebuild...
        Assert.Equal(expectedBuildCount, buildCount);
        // peek left to see it's still in the right place
        TestGesture gesture3 = tester.StartGesture(
            tester.GetCenter(Find.ByType<NestedScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture3.MoveBy(new Offset(400.0, 0.0));
        tester.Pump();
        // bring the left page into view
        Assert.Equal(expectedBuildCount, buildCount);
        tester.Pump();
        // shadow comes back starting here
        expectedBuildCount += 1;
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.OneWidget(Find.Text("Item 18"));
        Finds.OneWidget(Find.Text("Item 2"));
        CheckPhysicalLayer(elevation: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // shadow finishes coming back
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 4.0);
        gesture3.MoveBy(new Offset(-400.0, 0.0));
        gesture3.Up();
        tester.Pump();
        // left tab view goes away
        Assert.Equal(expectedBuildCount, buildCount);
        tester.Pump();
        // shadow goes away starting here
        expectedBuildCount += 1;
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 4.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // shadow finishes going away
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 0.0);
        // scroll back up
        TestGesture gesture4 = tester.StartGesture(
            tester.GetCenter(Find.ByType<NestedScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture4.MoveBy(new Offset(0.0, 200.0));
        // expands the appbar again
        tester.Pump();
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.OneWidget(Find.Text("Item 2"));
        Finds.Nothing(Find.Text("Item 18"));
        CheckPhysicalLayer(elevation: 0.0);
        gesture4.Up();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 0.0);
        // peek left to see it's now back at zero
        TestGesture gesture5 = tester.StartGesture(
            tester.GetCenter(Find.ByType<NestedScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture5.MoveBy(new Offset(400.0, 0.0));
        tester.Pump();
        // bring the left page into view
        tester.Pump();
        // shadow would come back starting here, but there's no shadow to show
        Assert.Equal(expectedBuildCount, buildCount);
        Finds.Nothing(Find.Text("Item 18"));
        Finds.NWidgets(Find.Text("Item 2"), 2);
        CheckPhysicalLayer(elevation: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // shadow would be finished coming back
        CheckPhysicalLayer(elevation: 0.0);
        gesture5.Up();
        tester.Pump();
        // right tab view goes away
        tester.PumpAndSettle();
        Assert.Equal(expectedBuildCount, buildCount);
        CheckPhysicalLayer(elevation: 0.0);
        RenderingDebug.DisableShadows = true;
    }

    [Theory(DisplayName = "NestedScrollView and bouncing")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void NestedScrollViewAndBouncing(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // This verifies that overscroll bouncing works correctly on iOS. For
        // example, this checks that if you pull to overscroll, friction is applied;
        // it also makes sure that if you scroll back the other way, the scroll
        // positions of the inner and outer list don't have a discontinuity.
        Key key1 = new ValueKey<int>(1);
        Key key2 = new ValueKey<int>(2);
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new DefaultTabController(
            length: 1,
            child: new NestedScrollView(
                dragStartBehavior: DragStartBehavior.Down,
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverPersistentHeader(@delegate: new TestHeader(
                        key: key1,
                        minExtent: 100.0,
                        maxExtent: 100.0)),
                ],
                body: new SingleChildScrollView(
                    dragStartBehavior: DragStartBehavior.Down,
                    child: new SizedBox(height: 1000.0, child: new Placeholder(key: key2))))))));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        Assert.Equal(Rect.FromLTWH(0.0, 100.0, 800.0, 1000.0), tester.GetRect(Find.ByKey(key2)));
        TestGesture gesture = tester.StartGesture(new Offset(10.0, 10.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -10.0));
        // scroll up
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, -10.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        Assert.Equal(Rect.FromLTWH(0.0, 90.0, 800.0, 1000.0), tester.GetRect(Find.ByKey(key2)));
        gesture.MoveBy(new Offset(0.0, 10.0));
        // scroll back to origin
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        Assert.Equal(Rect.FromLTWH(0.0, 100.0, 800.0, 1000.0), tester.GetRect(Find.ByKey(key2)));
        gesture.MoveBy(new Offset(0.0, 10.0));
        // overscroll
        gesture.MoveBy(new Offset(0.0, 10.0));
        // overscroll
        gesture.MoveBy(new Offset(0.0, 10.0));
        // overscroll
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        Assert.True(tester.GetRect(Find.ByKey(key2)).Top > 100.0);
        Assert.True(tester.GetRect(Find.ByKey(key2)).Top < 130.0);
        gesture.MoveBy(new Offset(0.0, -1.0));
        // scroll back a little
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        Assert.True(tester.GetRect(Find.ByKey(key2)).Top > 100.0);
        Assert.True(tester.GetRect(Find.ByKey(key2)).Top < 129.0);
        gesture.MoveBy(new Offset(0.0, -10.0));
        // scroll back a lot
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        gesture.MoveBy(new Offset(0.0, 20.0));
        // overscroll again
        tester.Pump();
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 800.0, 100.0), tester.GetRect(Find.ByKey(key1)));
        gesture.Up();
        PlatformDefaults.DebugTargetPlatformOverride = null;
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers Scrolling by less than the outer extent "
        + "does not scroll the inner body")]
    public void ScrollingByLessThanTheOuterExtentDoesNotScrollTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey, expanded: false));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(104.0, appBarHeight);
        double scrollExtent = appBarHeight - 50.0;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is not an expanded AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(54.0, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should not have scrolled.
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers Scrolling by exactly the outer extent "
        + "does not scroll the inner body")]
    public void ScrollingByExactlyTheOuterExtentDoesNotScrollTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey, expanded: false));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(104.0, appBarHeight);
        double scrollExtent = appBarHeight;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is not an expanded AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(104.0, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should not have scrolled.
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers Scrolling by greater than the outer "
        + "extent scrolls the inner body")]
    public void ScrollingByGreaterThanTheOuterExtentScrollsTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey, expanded: false));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(104.0, appBarHeight);
        double scrollExtent = appBarHeight + 50.0;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is not an expanded AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(appBarHeight, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should have scrolled equivalent to the
        // difference between the applied scrollExtent and the outer extent.
        Assert.Equal(scrollExtent - appBarHeight, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers Inertia-cancel event does not modify "
        + "either position.")]
    public void InertiaCancelEventDoesNotModifyEitherPosition()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey, expanded: false));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(104.0, appBarHeight);
        double scrollExtent = appBarHeight + 50.0;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is not an expanded AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(appBarHeight, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should have scrolled equivalent to the
        // difference between the applied scrollExtent and the outer extent.
        Assert.Equal(scrollExtent - appBarHeight, globalKey.CurrentState!.InnerController.Offset);

        var testPointer = new TestPointer(tester, 3, PointerDeviceKind.Trackpad);
        tester.SendEventToBinding(testPointer.AddPointer(location: new Offset(0.0, appBarHeight + 1.0)));
        tester.SendEventToBinding(testPointer.ScrollInertiaCancel());
        // ensure no change.
        Assert.Equal(appBarHeight, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(scrollExtent - appBarHeight, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers scrolling by less than the expanded "
        + "outer extent does not scroll the inner body")]
    public void ScrollingByLessThanTheExpandedOuterExtentDoesNotScrollTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(200.0, appBarHeight);
        double scrollExtent = appBarHeight - 50.0;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is an expanding AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(150.0, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should not have scrolled.
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers scrolling by exactly the expanded outer "
        + "extent does not scroll the inner body")]
    public void ScrollingByExactlyTheExpandedOuterExtentDoesNotScrollTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(200.0, appBarHeight);
        double scrollExtent = appBarHeight;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is an expanding AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(200.0, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should not have scrolled.
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers scrolling by greater than the expanded "
        + "outer extent scrolls the inner body")]
    public void ScrollingByGreaterThanTheExpandedOuterExtentScrollsTheInnerBody()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey));

        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        Assert.Equal(200.0, appBarHeight);
        double scrollExtent = appBarHeight + 50.0;
        Assert.Equal(0.0, globalKey.CurrentState!.OuterController.Offset);
        Assert.Equal(0.0, globalKey.CurrentState!.InnerController.Offset);

        // The scroll gesture should occur in the inner body, so the whole
        // scroll view is scrolled.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, appBarHeight + 1.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -scrollExtent));
        tester.Pump();

        appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;
        // This is an expanding AppBar.
        Assert.Equal(104.0, appBarHeight);
        // The outer scroll controller should show an offset of the applied
        // scrollExtent.
        Assert.Equal(200.0, globalKey.CurrentState!.OuterController.Offset);
        // the inner scroll controller should have scrolled equivalent to the
        // difference between the applied scrollExtent and the outer extent.
        Assert.Equal(50.0, globalKey.CurrentState!.InnerController.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers NestedScrollViewState.outerController "
        + "should correspond to NestedScrollView.controller")]
    public void NestedScrollViewStateOuterControllerShouldCorrespondToNestedScrollViewController()
    {
        using var tester = new FrameworkDartTester();
        var globalKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(BuildTest(controller: scrollController, key: globalKey));

        // Scroll to compare offsets between controllers.
        TestGesture gesture = tester.StartGesture(new Offset(0.0, 100.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();

        Assert.Equal(globalKey.CurrentState!.OuterController.Offset, scrollController.Offset);
        Assert.Equal(
            globalKey.CurrentState!.OuterController.Offset,
            tester.Widget<NestedScrollView>(Find.ByType<NestedScrollView>()).Controller!.Offset);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers manipulating controllers when outer: not "
        + "scrolled, inner: not scrolled")]
    public void OuterNotScrolledInnerNotScrolled()
    {
        using var tester = new FrameworkDartTester();
        var globalKey1 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey1, expanded: false));
        Assert.Equal(0.0, globalKey1.CurrentState!.OuterController.Position.Pixels);
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;

        // Manipulating Inner
        globalKey1.CurrentState!.InnerController.JumpTo(100.0);
        Assert.Equal(100.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);
        globalKey1.CurrentState!.InnerController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);

        // Reset
        var globalKey2 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey2, expanded: false));
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);

        // Manipulating Outer
        globalKey2.CurrentState!.OuterController.JumpTo(100.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(100.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers manipulating controllers when outer: not "
        + "scrolled, inner: scrolled")]
    public void OuterNotScrolledInnerScrolled()
    {
        using var tester = new FrameworkDartTester();
        var globalKey1 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey1, expanded: false));
        Assert.Equal(0.0, globalKey1.CurrentState!.OuterController.Position.Pixels);
        globalKey1.CurrentState!.InnerController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;

        // Manipulating Inner
        globalKey1.CurrentState!.InnerController.JumpTo(100.0);
        Assert.Equal(100.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);
        globalKey1.CurrentState!.InnerController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);

        // Reset
        var globalKey2 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey2, expanded: false));
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        globalKey2.CurrentState!.InnerController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey2.CurrentState!.InnerController.Position.Pixels);

        // Manipulating Outer
        globalKey2.CurrentState!.OuterController.JumpTo(100.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(100.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers manipulating controllers when outer: "
        + "scrolled, inner: not scrolled")]
    public void OuterScrolledInnerNotScrolled()
    {
        using var tester = new FrameworkDartTester();
        var globalKey1 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey1, expanded: false));
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        globalKey1.CurrentState!.OuterController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey1.CurrentState!.OuterController.Position.Pixels);
        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;

        // Manipulating Inner
        globalKey1.CurrentState!.InnerController.JumpTo(100.0);
        Assert.Equal(100.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);
        globalKey1.CurrentState!.InnerController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);

        // Reset
        var globalKey2 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey2, expanded: false));
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey2.CurrentState!.OuterController.Position.Pixels);

        // Manipulating Outer
        globalKey2.CurrentState!.OuterController.JumpTo(100.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(100.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
    }

    [Fact(DisplayName =
        "NestedScrollViewState exposes inner and outer controllers manipulating controllers when outer: "
        + "scrolled, inner: scrolled")]
    public void OuterScrolledInnerScrolled()
    {
        using var tester = new FrameworkDartTester();
        var globalKey1 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey1, expanded: false));
        globalKey1.CurrentState!.InnerController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        globalKey1.CurrentState!.OuterController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey1.CurrentState!.OuterController.Position.Pixels);
        double appBarHeight = tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height;

        // Manipulating Inner
        globalKey1.CurrentState!.InnerController.JumpTo(100.0);
        Assert.Equal(100.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);
        globalKey1.CurrentState!.InnerController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey1.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(appBarHeight, globalKey1.CurrentState!.OuterController.Position.Pixels);

        // Reset
        var globalKey2 = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildTest(key: globalKey2, expanded: false));
        globalKey2.CurrentState!.InnerController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.Position.SetPixels(10.0);
        Assert.Equal(10.0, globalKey2.CurrentState!.OuterController.Position.Pixels);

        // Manipulating Outer
        globalKey2.CurrentState!.OuterController.JumpTo(100.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(100.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
        globalKey2.CurrentState!.OuterController.JumpTo(0.0);
        Assert.Equal(0.0, globalKey2.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(0.0, globalKey2.CurrentState!.OuterController.Position.Pixels);
    }

    [Fact(DisplayName = "NestedScrollView with SliverOverlapAbsorber in or out of the first screen")]
    public void NestedScrollViewWithSliverOverlapAbsorberInOrOutOfTheFirstScreen()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestLayoutExtentIsNegative(1));
        tester.PumpWidget(new TestLayoutExtentIsNegative(10));
    }

    private static Widget BuildFloatTest(
        GlobalKey<State>? appBarKey = null,
        GlobalKey<NestedScrollViewState>? nestedKey = null,
        ScrollController? controller = null,
        bool floating = false,
        bool pinned = false,
        bool snap = false,
        bool nestedFloat = false,
        bool expanded = false)
    {
        return new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            key: nestedKey,
            controller: controller,
            floatHeaderSlivers: nestedFloat,
            headerSliverBuilder: (context, innerBoxIsScrolled) =>
            [
                new SliverOverlapAbsorber(
                    handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                    sliver: new SliverAppBar(
                        key: appBarKey,
                        title: new Text("Test Title"),
                        floating: floating,
                        pinned: pinned,
                        snap: snap,
                        expandedHeight: expanded ? 200.0 : 0.0)),
            ],
            body: new Builder(builder: context => new CustomScrollView(
                slivers:
                [
                    new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemCount: 30,
                        itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}"))),
                ])))));
    }

    private static double VerifyGeometry(
        GlobalKey<State> key,
        double paintExtent,
        bool visible,
        bool extentGreaterThan = false,
        bool extentLessThan = false)
    {
        var target = (RenderSliver)key.CurrentContext!.FindRenderObject()!;
        SliverGeometry geometry = target.Geometry!;
        Assert.IsAssignableFrom<RenderSliverOverlapAbsorber>(target.Parent);
        Assert.Equal(visible, geometry.Visible);
        if (extentGreaterThan)
        {
            Assert.True(geometry.PaintExtent > paintExtent);
        }
        else if (extentLessThan)
        {
            Assert.True(geometry.PaintExtent < paintExtent);
        }
        else
        {
            Assert.Equal(paintExtent, geometry.PaintExtent);
        }
        return geometry.PaintExtent;
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: float")]
    public void NestedScrollViewCanFloatOuterSliverWithInnerScrollViewFloat()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, nestedFloat: true, appBarKey: appBarKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // We will not scroll back the same amount to indicate that we are
        // floating in before reaching the top of the inner scrollable.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -300.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // The outer scrollable should float back in, inner should not change
        tester.DragFrom(point1, new Offset(0.0, 50.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 50.0, visible: true);

        // Float the rest of the way in.
        tester.DragFrom(point1, new Offset(0.0, 150.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: float expanded")]
    public void FloatExpanded()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, nestedFloat: true, expanded: true, appBarKey: appBarKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // We will not scroll back the same amount to indicate that we are
        // floating in before reaching the top of the inner scrollable.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -300.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // The outer scrollable should float back in, inner should not change
        // On initial float in, the app bar is collapsed.
        tester.DragFrom(point1, new Offset(0.0, 50.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 50.0, visible: true);

        // The inner scrollable should receive leftover delta after the outer has
        // been scrolled back in fully.
        tester.DragFrom(point1, new Offset(0.0, 200.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: float with pointer signal")]
    public void FloatWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, nestedFloat: true, appBarKey: appBarKey));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // We will not scroll back the same amount to indicate that we are
        // floating in before reaching the top of the inner scrollable.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // The outer scrollable should float back in, inner should not change
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 50.0, visible: true);

        // Float the rest of the way in.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -150.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: snap with pointer signal")]
    public void SnapWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, snap: true, appBarKey: appBarKey));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // We will not scroll back the same amount to indicate that we are
        // snapping in before reaching the top of the inner scrollable.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // The snap animation should be triggered to expand the app bar
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -30.0)));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away a bit more to trigger the snap close animation.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 30.0)));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Finds.Nothing(Find.ByType<AppBar>());
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
    }

    [Fact(DisplayName =
        "NestedScrollView can float outer sliver with inner scroll view: float expanded with pointer signal")]
    public void FloatExpandedWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, nestedFloat: true, expanded: true, appBarKey: appBarKey));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // We will not scroll back the same amount to indicate that we are
        // floating in before reaching the top of the inner scrollable.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // The outer scrollable should float back in, inner should not change
        // On initial float in, the app bar is collapsed.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 50.0, visible: true);

        // The inner scrollable should receive leftover delta after the outer has
        // been scrolled back in fully.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -200.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: only snap")]
    public void OnlySnap()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        var nestedKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, snap: true, appBarKey: appBarKey, nestedKey: nestedKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll down the list, the app bar should scroll away and no longer be
        // visible.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -300.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        // The outer scroll view should be at its full extent, here the size of
        // the app bar.
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        // Animate In
        // Drag the scrollable up and down. The app bar should not snap open, nor
        // should it float in.
        TestGesture animateInGesture = tester.StartGesture(point1, kind: PointerDeviceKind.Touch);
        animateInGesture.MoveBy(new Offset(0.0, 100.0));
        // Should not float in
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        animateInGesture.MoveBy(new Offset(0.0, -50.0));
        // No float out
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        // Trigger the snap open animation: drag down and release
        animateInGesture.MoveBy(new Offset(0.0, 10.0));
        animateInGesture.Up();

        // Now verify that the appbar is animating open
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        double lastExtent = VerifyGeometry(key: appBarKey, paintExtent: 10.0, extentGreaterThan: true, visible: true);
        // The outer scroll offset should remain unchanged.
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: lastExtent, extentGreaterThan: true, visible: true);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        // The animation finishes when the appbar is full height.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        // Animate Out
        // Trigger the snap close animation: drag up and release
        TestGesture animateOutGesture = tester.StartGesture(point1, kind: PointerDeviceKind.Touch);
        animateOutGesture.MoveBy(new Offset(0.0, -10.0));
        animateOutGesture.Up();

        // Now verify that the appbar is animating closed
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        lastExtent = VerifyGeometry(key: appBarKey, paintExtent: 46.0, extentLessThan: true, visible: true);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: lastExtent, extentLessThan: true, visible: true);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);

        // The animation finishes when the appbar is no longer in view.
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(56.0, nestedKey.CurrentState!.OuterController.Offset);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: only snap expanded")]
    public void OnlySnapExpanded()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new LabeledGlobalKey<State>(null);
        var nestedKey = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(BuildFloatTest(
            floating: true,
            snap: true,
            expanded: true,
            appBarKey: appBarKey,
            nestedKey: nestedKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);

        // Scroll down the list, the app bar should scroll away and no longer be
        // visible.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -400.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        // The outer scroll view should be at its full extent, here the size of
        // the app bar.
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        // Animate In
        // Drag the scrollable up and down. The app bar should not snap open, nor
        // should it float in.
        TestGesture animateInGesture = tester.StartGesture(point1, kind: PointerDeviceKind.Touch);
        animateInGesture.MoveBy(new Offset(0.0, 100.0));
        // Should not float in
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        animateInGesture.MoveBy(new Offset(0.0, -50.0));
        // No float out
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        // Trigger the snap open animation: drag down and release
        animateInGesture.MoveBy(new Offset(0.0, 10.0));
        animateInGesture.Up();

        // Now verify that the appbar is animating open
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        double lastExtent = VerifyGeometry(key: appBarKey, paintExtent: 10.0, extentGreaterThan: true, visible: true);
        // The outer scroll offset should remain unchanged.
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: lastExtent, extentGreaterThan: true, visible: true);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        // The animation finishes when the appbar is full height.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        // Animate Out
        // Trigger the snap close animation: drag up and release
        TestGesture animateOutGesture = tester.StartGesture(point1, kind: PointerDeviceKind.Touch);
        animateOutGesture.MoveBy(new Offset(0.0, -10.0));
        animateOutGesture.Up();

        // Now verify that the appbar is animating closed
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        lastExtent = VerifyGeometry(key: appBarKey, paintExtent: 190.0, extentLessThan: true, visible: true);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: lastExtent, extentLessThan: true, visible: true);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);

        // The animation finishes when the appbar is no longer in view.
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifyGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
        Assert.Equal(200.0, nestedKey.CurrentState!.OuterController.Offset);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: float pinned")]
    public void FloatPinned()
    {
        using var tester = new FrameworkDartTester();
        // This configuration should have the same behavior of a pinned app bar.
        // No floating should happen, and the app bar should persist.
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, pinned: true, nestedFloat: true, appBarKey: appBarKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -300.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        tester.DragFrom(point1, new Offset(0.0, 50.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        tester.DragFrom(point1, new Offset(0.0, 150.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
    }

    [Fact(DisplayName = "NestedScrollView can float outer sliver with inner scroll view: float pinned expanded")]
    public void FloatPinnedExpanded()
    {
        using var tester = new FrameworkDartTester();
        // Only the expanded portion (flexible space) of the app bar should float
        // in and out.
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(
            floating: true,
            pinned: true,
            expanded: true,
            nestedFloat: true,
            appBarKey: appBarKey));
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // The expanded portion of the app bar should collapse.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -300.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll back some, the app bar should expand.
        tester.DragFrom(point1, new Offset(0.0, 50.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(106.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 106.0, visible: true);

        // Finish scrolling the rest of the way in.
        tester.DragFrom(point1, new Offset(0.0, 150.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);
    }

    [Fact(DisplayName =
        "NestedScrollView can float outer sliver with inner scroll view: float pinned with pointer signal")]
    public void FloatPinnedWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        // This configuration should have the same behavior of a pinned app bar.
        // No floating should happen, and the app bar should persist.
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(floating: true, pinned: true, nestedFloat: true, appBarKey: appBarKey));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -150.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
    }

    [Fact(DisplayName =
        "NestedScrollView can float outer sliver with inner scroll view: float pinned expanded with pointer signal")]
    public void FloatPinnedExpandedWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        // Only the expanded portion (flexible space) of the app bar should float
        // in and out.
        var appBarKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildFloatTest(
            floating: true,
            pinned: true,
            expanded: true,
            nestedFloat: true,
            appBarKey: appBarKey));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);

        // Scroll away the outer scroll view and some of the inner scroll view.
        // The expanded portion of the app bar should collapse.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Scroll back some, the app bar should expand.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(106.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 106.0, visible: true);

        // Finish scrolling the rest of the way in.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -150.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifyGeometry(key: appBarKey, paintExtent: 200.0, visible: true);
    }

    private static Widget BuildBallisticTest(ScrollController controller)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new NestedScrollView(
                controller: controller,
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverAppBar(pinned: true, expandedHeight: 200.0),
                ],
                body: ListView.Builder(
                    itemCount: 50,
                    itemBuilder: (context, index) => new Padding(
                        insets: EdgeInsets.All(8.0),
                        child: new Text($"Item {index}"))))));
    }

    [Theory(DisplayName =
        "Correctly handles 0 velocity inner ballistic scroll activity: overscroll, hold for 0 velocity, and release")]
    [InlineData(TargetPlatform.IOS)]
    public void OverscrollHoldFor0VelocityAndRelease(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Dragging into an overscroll and holding so that when released, the
        // ballistic scroll activity has a 0 velocity.
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(BuildBallisticTest(controller));
        // Last item of the inner scroll view.
        Finds.Nothing(Find.Text("Item 49"));

        // Scroll to bottom
        tester.Fling(Find.Text("Item 3"), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle();

        // End of list
        Finds.OneWidget(Find.Text("Item 49"));
        Assert.Equal(585.0, tester.GetCenter(Find.Text("Item 49")).Dy);

        // Overscroll, dragging like this will release with 0 velocity.
        tester.Drag(Find.Text("Item 49"), new Offset(0.0, -50.0));
        tester.Pump();
        // If handled correctly, the last item should still be visible and
        // progressing back down to the bottom edge, instead of jumping further
        // up the list and out of view.
        Finds.OneWidget(Find.Text("Item 49"));
        tester.PumpAndSettle();
        Assert.Equal(585.0, tester.GetCenter(Find.Text("Item 49")).Dy);
    }

    [Theory(DisplayName = "Correctly handles 0 velocity inner ballistic scroll activity: overscroll, release, and tap")]
    [InlineData(TargetPlatform.IOS)]
    public void OverscrollReleaseAndTap(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Tapping while an inner ballistic scroll activity is in progress will
        // trigger a secondary ballistic scroll activity with a 0 velocity.
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(BuildBallisticTest(controller));
        // Last item of the inner scroll view.
        Finds.Nothing(Find.Text("Item 49"));

        // Scroll to bottom
        tester.Fling(Find.Text("Item 3"), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle();

        // End of list
        Finds.OneWidget(Find.Text("Item 49"));
        Assert.Equal(585.0, tester.GetCenter(Find.Text("Item 49")).Dy);

        // Fling again to trigger first ballistic activity.
        tester.Fling(Find.Text("Item 48"), new Offset(0.0, -50.0), 10000.0);
        tester.Pump();

        // Tap after releasing the overscroll to trigger secondary inner ballistic
        // scroll activity with 0 velocity.
        tester.Tap(Find.Text("Item 49"));
        tester.PumpAndSettle();

        // If handled correctly, the ballistic scroll activity should finish
        // closing out the overscrolled area, with the last item visible at the
        // bottom.
        Finds.OneWidget(Find.Text("Item 49"));
        Assert.Equal(585.0, tester.GetCenter(Find.Text("Item 49")).Dy);
    }

    [Theory(DisplayName =
        "Inner _NestedScrollPosition.applyClampedDragUpdate correctly calculates range when in overscroll")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void InnerNestedScrollPositionApplyClampedDragUpdateCorrectlyCalculatesRangeWhenInOve(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var nestedScrollView = new LabeledGlobalKey<NestedScrollViewState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            key: nestedScrollView,
            headerSliverBuilder: (context, boxIsScrolled) =>
            [
                new SliverAppBar(expandedHeight: 200.0, title: new Text("Test")),
            ],
            body: ListView.Builder(
                itemExtent: 100.0,
                itemBuilder: (context, index) => new Container(
                    padding: EdgeInsets.All(10.0),
                    child: new Plumix.Material.Material(
                        color: index % 2 == 0 ? Colors.Cyan : Plumix.Material.Colors.DeepOrange,
                        child: new Center(child: new Text(index.ToString()!)))))))));

        Assert.Equal(0.0, nestedScrollView.CurrentState!.OuterController.Position.Pixels);
        Assert.Equal(0.0, nestedScrollView.CurrentState!.InnerController.Position.Pixels);
        Assert.Equal(200.0, nestedScrollView.CurrentState!.OuterController.Position.MaxScrollExtent);
        Offset point = tester.GetCenter(Find.Text("1"));
        // Drag slightly into overscroll in the inner position.
        TestGesture gesture = tester.StartGesture(point, kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 5.0));
        tester.Pump();
        Assert.Equal(0.0, nestedScrollView.CurrentState!.OuterController.Position.Pixels);
        Assert.Equal(-5.0, nestedScrollView.CurrentState!.InnerController.Position.Pixels);
        // Move by a much larger delta than the amount of over scroll, in a very
        // short period of time.
        gesture.MoveBy(new Offset(0.0, -500.0));
        tester.Pump();
        // The overscrolled inner position should have closed, then passed the
        // correct remaining delta to the outer position, and finally any remainder
        // back to the inner position.
        Assert.Equal(
            nestedScrollView.CurrentState!.OuterController.Position.MaxScrollExtent,
            nestedScrollView.CurrentState!.OuterController.Position.Pixels);
        Assert.Equal(295.0, nestedScrollView.CurrentState!.InnerController.Position.Pixels);
    }

    [Fact(DisplayName = "Scroll pointer signal should not cause overscroll.")]
    public void ScrollPointerSignalShouldNotCauseOverscroll()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(BuildTest(controller: controller));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 20.0)));
        Assert.Equal(20.0, controller.Offset);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -40.0)));
        Assert.Equal(0.0, controller.Offset);

        tester.Tap(Find.Text("DD"));
        tester.PumpAndSettle();

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 1000000.0)));
        Finds.OneWidget(Find.Text("ddd1"));
    }

    [Fact(DisplayName = "NestedScrollView basic scroll with pointer signal")]
    public void NestedScrollViewBasicScrollWithPointerSignal()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildTest());
        Finds.OneWidget(Find.Text("aaa2"));
        Finds.Nothing(Find.Text("aaa3"));
        Finds.Nothing(Find.Text("bbb1"));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(200.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        // Regression test for https://github.com/flutter/flutter/issues/55362
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // The offset is the responsibility of innerPosition.
        testPointer.Hover(new Offset(0.0, 201.0));

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 20.0)));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(180.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        testPointer.Hover(new Offset(0.0, 179.0));
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 20.0)));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(160.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 20.0)));
        tester.Pump(TimeSpan.FromMilliseconds(250));
        Assert.Equal(140.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
    }

    [Fact(DisplayName =
        "Holding scroll and Scroll pointer signal will update ScrollDirection.forward / ScrollDirection.reverse")]
    public void HoldingScrollAndScrollPointerSignalWillUpdateScrollDirectionForwardScrollDirecti()
    {
        using var tester = new FrameworkDartTester();
        ScrollDirection? lastUserScrollingDirection = null;

        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(BuildTest(controller: controller));

        controller.AddListener(() =>
        {
            if (controller.Position.UserScrollDirection != ScrollDirection.Idle)
            {
                lastUserScrollingDirection = controller.Position.UserScrollDirection;
            }
        });

        tester.Drag(Find.ByType<NestedScrollView>(), new Offset(0.0, -20.0), touchSlopY: 0.0);

        Assert.Equal(ScrollDirection.Reverse, lastUserScrollingDirection);

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 20.0)));

        Assert.Equal(ScrollDirection.Reverse, lastUserScrollingDirection);

        tester.Drag(Find.ByType<NestedScrollView>(), new Offset(0.0, 20.0), touchSlopY: 0.0);

        Assert.Equal(ScrollDirection.Forward, lastUserScrollingDirection);

        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -20.0)));

        Assert.Equal(ScrollDirection.Forward, lastUserScrollingDirection);
    }

    [Fact(DisplayName = "NestedScrollView works well when rebuilding during scheduleWarmUpFrame")]
    public void NestedScrollViewWorksWellWhenRebuildingDuringScheduleWarmUpFrame()
    {
        using var tester = new FrameworkDartTester();
        bool? isScrolled = null;
        Widget myApp =
            new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (context, setState) => new Focus(
            onFocusChange: _ => setState(() => { }),
            child: new NestedScrollView(
                headerSliverBuilder: (context, boxIsScrolled) =>
                {
                    isScrolled = boxIsScrolled;
                    return [new SliverAppBar(expandedHeight: 200.0, title: new Text("Test"))];
                },
                body: new CustomScrollView(
                    slivers: [SliverList.Builder(itemCount: 10, itemBuilder: (context, index) => new Text(""))]))))));

        tester.PumpWidget(myApp, duration: TimeSpan.Zero, phase: EnginePhase.Build);
        Assert.False(isScrolled);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ScrollPosition can be accessed during `_updatePosition()`")]
    public void ScrollPositionCanBeAccessedDuringUpdatePosition()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        ScrollPosition position = null!;

        Widget BuildFrame(ScrollPhysics? physics = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Localizations(
                    locale: new Locale("en", "US"),
                    delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new NestedScrollView(
                            controller: controller,
                            physics: physics,
                            headerSliverBuilder: (context, innerBoxIsScrolled) =>
                            [
                                new Builder(builder: context =>
                                {
                                    position = controller.Position;
                                    return new SliverAppBar(floating: true, title: new Text("AA"));
                                }),
                            ],
                            body: new Container()))));
        }

        tester.PumpWidget(BuildFrame());
        Assert.Equal(0.0, position.Pixels);

        //Trigger `_updatePosition()`.
        tester.PumpWidget(BuildFrame(physics: new CustomPhysics()));
        Assert.Equal(0.0, position.Pixels);
    }

    [Fact(DisplayName = "NestedScrollView doesn't crash due to precision error")]
    public void NestedScrollViewDoesntCrashDueToPrecisionError()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/63825
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            floatHeaderSlivers: true,
            headerSliverBuilder: (context, innerBoxIsScrolled) => [new SliverAppBar(expandedHeight: 250.0)],
            body: new CustomScrollView(
                physics: new BouncingScrollPhysics(),
                slivers:
                [
                    new SliverPadding(
                        padding: EdgeInsets.All(8.0),
                        sliver: SliverFixedExtentList.Builder(
                            itemExtent: 48.0,
                            itemCount: 30,
                            itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}")))),
                ])))));

        // Scroll to bottom
        tester.Fling(Find.Text("Item 3"), new Offset(0.0, -250.0), 10000.0);
        tester.PumpAndSettle();

        // Fling down for AppBar to show
        tester.Drag(Find.Text("Item 29"), new Offset(0.0, 250.0 - 133.7981622869321));

        // Fling up to trigger ballistic activity
        tester.Fling(Find.Text("Item 25"), new Offset(0.0, -50.0), 4000.0);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "NestedScrollViewCoordinator.pointerScroll dispatches correct scroll notifications")]
    public void NestedScrollViewCoordinatorPointerScrollDispatchesCorrectScrollNotifications()
    {
        using var tester = new FrameworkDartTester();
        int scrollEnded = 0;
        int scrollStarted = 0;
        bool isScrolled = false;

        tester.PumpWidget(new MaterialApp(home: new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    scrollStarted += 1;
                }
                else if (notification is ScrollEndNotification)
                {
                    scrollEnded += 1;
                }
                return false;
            },
            child: new Scaffold(body: new NestedScrollView(
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                {
                    isScrolled = innerBoxIsScrolled;
                    return [new SliverAppBar(expandedHeight: 250.0)];
                },
                body: new CustomScrollView(
                    physics: new BouncingScrollPhysics(),
                    slivers:
                    [
                        new SliverPadding(
                            padding: EdgeInsets.All(8.0),
                            sliver: SliverFixedExtentList.Builder(
                                itemExtent: 48.0,
                                itemCount: 30,
                                itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}")))),
                    ]))))));

        Offset scrollEventLocation = tester.GetCenter(Find.ByType<NestedScrollView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.PumpAndSettle();

        Assert.True(isScrolled);
        // There should have been a notification for each nested position (2).
        Assert.Equal(2, scrollStarted);
        Assert.Equal(2, scrollEnded);
    }

    [Fact(DisplayName = "SliverAppBar.medium collapses in NestedScrollView")]
    public void SliverAppBarMediumCollapsesInNestedScrollView()
    {
        using var tester = new FrameworkDartTester();
        var nestedScrollView = new LabeledGlobalKey<NestedScrollViewState>(null);
        const double collapsedAppBarHeight = 64.0;
        const double expandedAppBarHeight = 112.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            key: nestedScrollView,
            headerSliverBuilder: (context, innerBoxIsScrolled) =>
            [
                new SliverOverlapAbsorber(
                    handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                    sliver: SliverAppBar.Medium(title: new Text("AppBar Title"))),
            ],
            body: new Builder(builder: context => new CustomScrollView(
                slivers:
                [
                    new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemCount: 30,
                        itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}"))),
                ]))))));

        // There are two widgets for the title.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>()).First;

        // Default, fully expanded app bar.
        Assert.Equal(0.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Scroll the expanded app bar partially out of view.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -45.0));
        tester.Pump();
        Assert.Equal(45.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45.0, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        tester.DragFrom(point1, new Offset(0.0, -555.0));
        tester.Pump();
        Assert.Equal(48.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(552.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        tester.DragFrom(point1, new Offset(0.0, 600.0));
        tester.Pump();
        Assert.Equal(0.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    [Fact(DisplayName = "SliverAppBar.large collapses in NestedScrollView")]
    public void SliverAppBarLargeCollapsesInNestedScrollView()
    {
        using var tester = new FrameworkDartTester();
        var nestedScrollView = new LabeledGlobalKey<NestedScrollViewState>(null);
        const double collapsedAppBarHeight = 64.0;
        const double expandedAppBarHeight = 152.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            key: nestedScrollView,
            headerSliverBuilder: (context, innerBoxIsScrolled) =>
            [
                new SliverOverlapAbsorber(
                    handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                    sliver: SliverAppBar.Large(title: new Text("AppBar Title"), forceElevated: innerBoxIsScrolled)),
            ],
            body: new Builder(builder: context => new CustomScrollView(
                slivers:
                [
                    new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemCount: 30,
                        itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}"))),
                ]))))));

        // There are two widgets for the title.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>()).First;

        // Default, fully expanded app bar.
        Assert.Equal(0.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Scroll the expanded app bar partially out of view.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -45.0));
        tester.Pump();
        Assert.Equal(45.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45.0, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        tester.DragFrom(point1, new Offset(0.0, -555.0));
        tester.Pump();
        Assert.Equal(88.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(512.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        tester.DragFrom(point1, new Offset(0.0, 600.0));
        tester.Pump();
        Assert.Equal(0.0, nestedScrollView.CurrentState?.OuterController.Offset);
        Assert.Equal(0.0, nestedScrollView.CurrentState?.InnerController.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarHeight(tester));
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    [Fact(DisplayName = "NestedScrollView does not crash when inner scrollable changes while scrolling")]
    public void NestedScrollViewDoesNotCrashWhenInnerScrollableChangesWhileScrolling()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/126454.
        Widget BuildApp(bool nested)
        {
            Widget innerScrollable = new ListView(children: [new SizedBox(height: 1000.0)]);
            return new MaterialApp(home: new Scaffold(body: new NestedScrollView(
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverAppBar(
                        title: new Text("Books"),
                        pinned: true,
                        expandedHeight: 150.0,
                        forceElevated: innerBoxIsScrolled),
                ],
                body: nested ? new Container(child: innerScrollable) : innerScrollable)));
        }

        tester.PumpWidget(BuildApp(nested: false));

        // Start a scroll.
        TestGesture scrollDrag = tester.StartGesture(
            tester.GetCenter(Find.ByType<ListView>()),
            kind: PointerDeviceKind.Touch);
        tester.Pump();
        scrollDrag.MoveBy(new Offset(0.0, 50.0));
        tester.Pump();

        // Restructuring inner scrollable while scroll is in progress shouldn't crash.
        tester.PumpWidget(BuildApp(nested: true));
    }

    [DebugOnlyFact(DisplayName = "SliverOverlapInjector asserts when there is no SliverOverlapAbsorber")]
    public void SliverOverlapInjectorAssertsWhenThereIsNoSliverOverlapAbsorber()
    {
        using var tester = new FrameworkDartTester();
        Widget BuildApp()
        {
            return new MaterialApp(home: new Scaffold(body: new NestedScrollView(
                headerSliverBuilder: (context, innerBoxIsScrolled) => [new SliverAppBar()],
                body: new Builder(builder: context => new CustomScrollView(
                    slivers:
                    [
                        new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                    ])))));
        }

        List<object> exceptions = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => exceptions.Add(details.Exception);
        tester.PumpWidget(BuildApp());
        FlutterError.OnError = oldHandler;
        Assert.Equal(4, exceptions.Count);
        Assert.IsAssignableFrom<AssertionError>(exceptions[0]);
        Assert.Contains(
            "SliverOverlapInjector has found no absorbed extent to inject.",
            ((AssertionError)exceptions[0]).Message);
    }

    [Fact(DisplayName = "Pinned header in body of NestedScrollView")]
    public void PinnedHeaderInBodyOfNestedScrollView()
    {
        using var tester = new FrameworkDartTester();
        var pinnedHeaderSliverKey = new LabeledGlobalKey<State>(null);
        Finder pinnedHeader = Find.Text("Pinned Header");
        SliverGeometry GetPinnedHeaderGeometry() =>
            ((RenderSliver)pinnedHeaderSliverKey.CurrentContext!.FindRenderObject()!).Geometry!;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            headerSliverBuilder: (context, innerBoxIsScrolled) =>
            [
                new SliverOverlapAbsorber(
                    handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                    sliver: new SliverAppBar(pinned: true, title: new Text("AppBar Title"))),
            ],
            body: new Builder(builder: context => new CustomScrollView(
                slivers:
                [
                    new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                    new PinnedHeaderSliver(
                        key: pinnedHeaderSliverKey,
                        child: new TestListTile(title: new Text("Pinned Header"))),
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemCount: 30,
                        itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}"))),
                ]))))));

        // There is one pinned header.
        Finds.OneWidget(pinnedHeader);
        Assert.Equal(0.0, GetPinnedHeaderGeometry().PaintOrigin);

        // Scroll down, the pinned header keeps visible.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        tester.DragFrom(point1, new Offset(0.0, -400.0));
        tester.Pump();
        Finds.OneWidget(pinnedHeader);
        Assert.Equal(56.0, GetPinnedHeaderGeometry().PaintExtent);
        Assert.Equal(56.0, GetPinnedHeaderGeometry().PaintOrigin);

        // Scroll back.
        tester.DragFrom(point1, new Offset(0.0, 400.0));
        tester.Pump();
        Finds.OneWidget(pinnedHeader);
        Assert.Equal(56.0, GetPinnedHeaderGeometry().PaintExtent);
        Assert.Equal(0.0, GetPinnedHeaderGeometry().PaintOrigin);
    }

    private static bool CanDrag(FrameworkDartTester tester)
    {
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -20.0));
        tester.PumpAndSettle();
        NestedScrollViewState nestedScrollView = tester.State<NestedScrollViewState>(Find.ByType<NestedScrollView>());
        return nestedScrollView.OuterController.Position.Pixels > 0.0
            || nestedScrollView.InnerController.Position.Pixels > 0.0;
    }

    private static Widget BuildTest(BodyLength bodyLength, Widget? header = null, bool applyOverlap = false)
    {
        return new MaterialApp(home: new Scaffold(body: new NestedScrollView(
            headerSliverBuilder: (context, _) =>
            {
                if (applyOverlap)
                {
                    return
                    [
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: header),
                    ];
                }
                return header != null ? [header] : [];
            },
            body: new Builder(builder: context => new CustomScrollView(
                slivers:
                [
                    SliverList.Builder(
                        itemCount: bodyLength switch
                        {
                            BodyLength.Short => 10,
                            BodyLength.Long => 100,
                        },
                        itemBuilder: (_, index) => new Text($"Item {index}")),
                ])))));
    }

    [Theory(DisplayName = "NestedScrollView properly sets drag when headerSliverBuilder is empty")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenHeaderSliverBuilderIsEmpty(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/117316
        // Regression test for https://github.com/flutter/flutter/issues/46089
        // Short body / long body
        foreach (BodyLength bodyLength in Enum.GetValues<BodyLength>())
        {
            tester.PumpWidget(BuildTest(bodyLength: bodyLength));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }
        }
    }

    [Theory(DisplayName = "NestedScrollView properly sets drag when headerSliverBuilder extent is 0")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenHeaderSliverBuilderExtentIs0(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/79077
        // Short body / long body
        foreach (BodyLength bodyLength in Enum.GetValues<BodyLength>())
        {
            // SliverPersistentHeader
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                header: new SliverPersistentHeader(@delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader pinned
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                header: new SliverPersistentHeader(
                    pinned: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader floating
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                header: new SliverPersistentHeader(
                    floating: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader pinned+floating
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                header: new SliverPersistentHeader(
                    pinned: true,
                    floating: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader w/ overlap
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                applyOverlap: true,
                header: new SliverPersistentHeader(@delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader pinned w/ overlap
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                applyOverlap: true,
                header: new SliverPersistentHeader(
                    pinned: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader floating w/ overlap
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                applyOverlap: true,
                header: new SliverPersistentHeader(
                    floating: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }

            // SliverPersistentHeader pinned+floating w/ overlap
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                applyOverlap: true,
                header: new SliverPersistentHeader(
                    floating: true,
                    pinned: true,
                    @delegate: new TestHeader(minExtent: 0.0, maxExtent: 0.0))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }
        }
    }

    [Fact(DisplayName = "NestedScrollView properly sets drag With a pinned SliverAppBar")]
    public void WithAPinnedSliverAppBar()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/110956
        // Regression test for https://github.com/flutter/flutter/issues/127282
        // Regression test for https://github.com/flutter/flutter/issues/32563
        // Regression test for https://github.com/flutter/flutter/issues/79077
        // Short / long body
        foreach (BodyLength bodyLength in Enum.GetValues<BodyLength>())
        {
            tester.PumpWidget(BuildTest(
                bodyLength: bodyLength,
                applyOverlap: true,
                header: new SliverAppBar(
                    title: new Text("Test"),
                    pinned: true,
                    bottom: new PreferredSize(preferredSize: Size.Square(25.0), child: new SizedBox()))));
            tester.PumpAndSettle();
            switch (bodyLength)
            {
                case BodyLength.Short:
                {
                    Assert.False(CanDrag(tester));
                    break;
                }
                case BodyLength.Long:
                {
                    Assert.True(CanDrag(tester));
                    break;
                }
            }
        }
    }

    [Fact(DisplayName = "Maintains scroll position of inactive tab")]
    public void MaintainsScrollPositionOfInactiveTab()
    {
        using var tester = new FrameworkDartTester();
        List<string> tabs = ["Featured", "Popular", "Latest"];
        List<Widget> tabViews =
        [
            .. tabs.Select(name => new SafeArea(
                top: false,
                bottom: false,
                child: new Builder(builder: context => new CustomScrollView(
                    key: new PageStorageKey<string>(name),
                    slivers:
                    [
                        new SliverOverlapInjector(handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context)),
                        new SliverPadding(
                            padding: EdgeInsets.All(8.0),
                            sliver: SliverList.Builder(
                                itemCount: 30,
                                itemBuilder: (context, index) => new TestListTile(title: new Text($"Item {index}")))),
                    ])))),
        ];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DefaultTabController(
            length: tabs.Count,
            child: new NestedScrollView(
                headerSliverBuilder: (context, innerBoxIsScrolled) =>
                [
                    new SliverOverlapAbsorber(
                        handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                        sliver: new SliverSafeArea(
                            top: false,
                            sliver: new SliverAppBar(
                                title: new Text("Tab Demo"),
                                floating: true,
                                pinned: true,
                                snap: true,
                                forceElevated: innerBoxIsScrolled,
                                bottom: new TabBar(tabs: tabs.Select(name => new Tab(text: name)).ToList())))),
                ],
                body: new TabBarView(children: tabViews))))));

        Finder finder = Find.Text("Item 14", skipOffstage: false);
        Finder findAny = Find.Descendant(of: Find.ByType<SliverList>(), matching: Find.ByType<TestListTile>()).First;

        void Scroll(VerticalDirection direction)
        {
            switch (direction)
            {
                case VerticalDirection.Down:
                {
                    while (!tester.Any(finder))
                    {
                        tester.Fling(Find.ByType<Scaffold>(), new Offset(0.0, -50.0), 20.0);
                        tester.PumpAndSettle();
                    }
                    tester.EnsureVisible(finder);
                    break;
                }
                case VerticalDirection.Up:
                {
                    tester.Fling(Find.ByType<Scaffold>(), new Offset(0.0, 20.0), 20.0);
                    tester.PumpAndSettle();
                    break;
                }
            }
        }

        double GetScrollPosition()
        {
            return Scrollable.Of(tester.Element(findAny)).Position.Pixels;
        }

        Assert.Equal(0.0, GetScrollPosition());

        // Scroll toward the bottom of Tab 1.
        Scroll(VerticalDirection.Down);
        double tab1Position = GetScrollPosition();

        // Switch to second tab.
        tester.Tap(Find.Text("Popular"));
        tester.PumpAndSettle();

        // Scroll toward the bottom of the second tab.
        Scroll(VerticalDirection.Down);
        double tab2Position = GetScrollPosition();

        // Scroll up a bit in the second tab.
        Scroll(VerticalDirection.Up);
        Assert.True(GetScrollPosition() < tab2Position);

        // Switch back to the first tab.
        tester.Tap(Find.Text("Featured"));
        tester.PumpAndSettle();
        Assert.Equal(tab1Position, GetScrollPosition());
    }

    [DebugOnlyFact(DisplayName = "X dispatches creation in constructor")]
    public void XDispatchesCreationInConstructor()
    {
        using var widgetTester = new FrameworkDartTester();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<SliverOverlapAbsorberHandle>(
                () => new SliverOverlapAbsorberHandle().Dispose()));
    }

    [Fact(DisplayName = "NestedScrollView does not crash at zero area")]
    public void NestedScrollViewDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new NestedScrollView(
                headerSliverBuilder: (_, _) => [new SliverToBoxAdapter(child: new Text("Y"))],
                body: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<NestedScrollView>()));
    }

    private sealed class CustomPhysics : ClampingScrollPhysics
    {
        public CustomPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor)
        {
            return new CustomPhysics(parent: BuildParent(ancestor));
        }

        public override Simulation? CreateBallisticSimulation(IScrollMetrics position, double dragVelocity)
        {
            return new ScrollSpringSimulation(Spring, 1000.0, 1000.0, 1000.0);
        }
    }

    private static Widget BuildTest(
        ScrollController? controller = null,
        string title = "TTTTTTTT",
        Key? key = null,
        bool expanded = true)
    {
        return new MaterialApp(home: new Scaffold(
            drawerDragStartBehavior: DragStartBehavior.Down,
            body: new DefaultTabController(
                length: 4,
                child: new NestedScrollView(
                    key: key,
                    dragStartBehavior: DragStartBehavior.Down,
                    controller: controller,
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        new SliverAppBar(
                            title: new Text(title),
                            pinned: true,
                            expandedHeight: expanded ? 200.0 : 0.0,
                            forceElevated: innerBoxIsScrolled,
                            bottom: new TabBar(
                                tabs:
                                [
                                    new Tab(text: "AA"),
                                    new Tab(text: "BB"),
                                    new Tab(text: "CC"),
                                    new Tab(text: "DD"),
                                ])),
                    ],
                    body: new TabBarView(
                        children:
                        [
                            new ListView(
                                children:
                                [
                                    new SizedBox(height: 300.0, child: new Text("aaa1")),
                                    new SizedBox(height: 200.0, child: new Text("aaa2")),
                                    new SizedBox(height: 100.0, child: new Text("aaa3")),
                                    new SizedBox(height: 50.0, child: new Text("aaa4")),
                                ]),
                            new ListView(
                                dragStartBehavior: DragStartBehavior.Down,
                                children: [new SizedBox(height: 100.0, child: new Text("bbb1"))]),
                            new Center(child: new Text("ccc1")),
                            new ListView(
                                dragStartBehavior: DragStartBehavior.Down,
                                children: [new SizedBox(height: 10000.0, child: new Text("ddd1"))]),
                        ])))));
    }

    private static double AppBarHeight(FrameworkDartTester tester) => tester.GetSize(Find.ByType<AppBar>(
        skipOffstage: false)).Height;

    public enum BodyLength
    {
        Short,
        Long,
    }

    private sealed class TestHeader : SliverPersistentHeaderDelegate
    {
        public Key? Key { get; }

        public override double MinExtent { get; }

        public override double MaxExtent { get; }

        public TestHeader(double minExtent, double maxExtent, Key? key = null)
        {
            Key = key;
            MinExtent = minExtent;
            MaxExtent = maxExtent;
        }

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return new Placeholder(key: Key);
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }

    private sealed class TestLayoutExtentIsNegative : StatelessWidget
    {
        public int WidgetCountBeforeSliverOverlapAbsorber { get; }

        public TestLayoutExtentIsNegative(int widgetCountBeforeSliverOverlapAbsorber)
        {
            WidgetCountBeforeSliverOverlapAbsorber = widgetCountBeforeSliverOverlapAbsorber;
        }

        public override Widget Build(BuildContext context)
        {
            return new MaterialApp(home: new Scaffold(
                appBar: new AppBar(title: new Text("Test")),
                body: new NestedScrollView(
                    headerSliverBuilder: (context, innerBoxIsScrolled) =>
                    [
                        .. Enumerable.Range(0, WidgetCountBeforeSliverOverlapAbsorber)
                            .Select(_ => new SliverToBoxAdapter(child: new Container(
                            color: Colors.Red,
                            height: 200.0,
                            margin: EdgeInsets.All(20.0)))).ToList(),
                        new SliverOverlapAbsorber(
                            handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                            sliver: new SliverAppBar(
                                pinned: true,
                                forceElevated: innerBoxIsScrolled,
                                backgroundColor: Plumix.Material.Colors.Blue[300],
                                title: new SizedBox(
                                    height: 50.0,
                                    child: new Center(child: new Text("Sticky Header"))))),
                    ],
                    body: new Container(
                        height: 2000.0,
                        margin: EdgeInsets.Only(top: 50.0),
                        child: new ListView(
                            children: Enumerable.Range(0, 3).Select(_ => new Container(
                                color: Plumix.Material.Colors.Green[200],
                                height: 200.0,
                                margin: EdgeInsets.All(20.0))).ToList())))));
        }
    }
}
