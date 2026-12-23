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

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_evil_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversEvilUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Evil test of sliver features - 1")]
    public void EvilTestOfSliverFeatures1()
    {
        using FrameworkDartTester tester = CreateTester();
        var centerKey = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.PumpWidget(new TestWidgetsApp(home: new ScrollConfiguration(
            behavior: new TestBehavior(),
            child: new RawScrollbar(
                controller: controller,
                child: new Scrollable(
                    controller: controller,
                    physics: new TestScrollPhysics(),
                    viewportBuilder: (context, offset) => new Viewport(
                        anchor: 0.25,
                        offset: offset,
                        center: centerKey,
                        slivers:
                        [
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(150.0),
                                pinned: true),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPadding(
                                padding: EdgeInsets.All(50.0),
                                sliver: new SliverToBoxAdapter(child: new Container(height: 520.0))),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(150.0),
                                floating: true),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(key: centerKey, child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(150.0),
                                pinned: true),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPadding(
                                padding: EdgeInsets.All(50.0),
                                sliver: new SliverPersistentHeader(
                                    @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                    pinned: true)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                pinned: true),
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                pinned: true),
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                pinned: true),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                pinned: true),
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(250.0),
                                pinned: true),
                            new SliverPersistentHeader(@delegate: new TestSliverPersistentHeaderDelegate(250.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(150.0),
                                floating: true),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverPersistentHeader(
                                @delegate: new TestSliverPersistentHeaderDelegate(150.0),
                                floating: true),
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                            SliverList.FromChildren(
                                children:
                                [
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                    new Container(height: 50.0),
                                ]),
                            new SliverPersistentHeader(@delegate: new TestSliverPersistentHeaderDelegate(250.0)),
                            new SliverPersistentHeader(@delegate: new TestSliverPersistentHeaderDelegate(250.0)),
                            new SliverPersistentHeader(@delegate: new TestSliverPersistentHeaderDelegate(250.0)),
                            new SliverPadding(
                                padding: EdgeInsets.Symmetric(horizontal: 50.0),
                                sliver: new SliverToBoxAdapter(child: new Container(height: 520.0))),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 520.0)),
                            new SliverToBoxAdapter(child: new Container(height: 5.0)),
                        ]))))));
        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;

        position.AnimateTo(10000.0, curve: Curves.Linear, duration: TimeSpan.FromMinutes(1));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(122));

        position.AnimateTo(-10000.0, curve: Curves.Linear, duration: TimeSpan.FromMinutes(1));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(122));

        position.AnimateTo(10000.0, curve: Curves.Linear, duration: TimeSpan.FromMinutes(1));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(122));

        position.AnimateTo(-10000.0, curve: Curves.Linear, duration: TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(122));

        position.AnimateTo(10000.0, curve: Curves.Linear, duration: TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(122));
    }

    [Fact(DisplayName = "Removing offscreen items above and rescrolling does not crash")]
    public void RemovingOffscreenItemsAboveAndRescrollingDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            cacheExtent: 0.0,
            slivers:
            [
                new SliverFixedExtentList(
                    itemExtent: 100.0,
                    @delegate: new SliverChildBuilderDelegate(
                        (context, index) => new ColoredBox(
                            color: new Color(0xFF0000FF),
                            child: new Text(index.ToString())),
                        childCount: 30)),
            ])));

        tester.Drag(Find.Text("5"), new Offset(0.0, -500.0));
        tester.Pump();

        Finder FindItem(string text)
        {
            return Find.Descendant(
                of: Find.ByType<SliverFixedExtentList>(),
                matching: Find.WidgetWithText(typeof(ColoredBox), text));
        }

        // Screen is 600px high. Moved bottom item 500px up. It's now at the top.
        Finds.OneWidget(FindItem("5"));
        Assert.Equal(0.0, tester.GetTopLeft(FindItem("5")).Dy);
        Assert.Equal(600.0, tester.GetBottomLeft(FindItem("10")).Dy);

        // Stop returning the first 3 items.
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            cacheExtent: 0.0,
            slivers:
            [
                new SliverFixedExtentList(
                    itemExtent: 100.0,
                    @delegate: new SliverChildBuilderDelegate(
                        (context, index) =>
                        {
                            if (index > 3)
                            {
                                return new ColoredBox(color: new Color(0xFF0000FF), child: new Text(index.ToString()));
                            }
                            return null;
                        },
                        childCount: 30)),
            ])));

        tester.Drag(Find.Text("5"), new Offset(0.0, 400.0));
        tester.Pump();

        // Move up by 4 items, meaning item 1 would have been at the top but
        // 0 through 3 no longer exist, so item 4, 3 items down, is the first one.
        // Item 4 is also shifted to the top.
        Assert.Equal(0.0, tester.GetTopLeft(FindItem("4")).Dy);

        // Because the screen is still 600px, item 9 is now visible at the bottom instead
        // of what's supposed to be item 6 had we not re-shifted.
        Assert.Equal(600.0, tester.GetBottomLeft(FindItem("9")).Dy);
    }

    private sealed class TestSliverPersistentHeaderDelegate : SliverPersistentHeaderDelegate
    {
        private readonly double _maxExtent;

        public TestSliverPersistentHeaderDelegate(double maxExtent)
        {
            _maxExtent = maxExtent;
        }

        public override double MaxExtent => _maxExtent;

        public override double MinExtent => 16.0;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return new Column(children: [new Container(height: MinExtent), new Expanded(child: new Container())]);
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }

    private sealed class TestBehavior : ScrollBehavior
    {
        public TestBehavior()
        {
        }

        public override Widget BuildOverscrollIndicator(BuildContext context, Widget child, ScrollableDetails details)
        {
            return new GlowingOverscrollIndicator(
                axisDirection: details.Direction,
                color: new Color(0xFFFFFFFF),
                child: child);
        }
    }

    private sealed class TestScrollPhysics : ClampingScrollPhysics
    {
        public TestScrollPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override TestScrollPhysics ApplyTo(ScrollPhysics? ancestor)
        {
            return new TestScrollPhysics(parent: Parent?.ApplyTo(ancestor) ?? ancestor);
        }

        public override Tolerance ToleranceFor(IScrollMetrics metrics) => new Tolerance(velocity: 20.0, distance: 1.0);
    }
}
