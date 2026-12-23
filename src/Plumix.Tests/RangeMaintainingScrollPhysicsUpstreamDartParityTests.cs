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

// Dart parity source: flutter/packages/flutter/test/widgets/range_maintaining_scroll_physics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RangeMaintainingScrollPhysicsUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color Green = new Color(0xFF00FF00);

    private static readonly Color Red = new Color(0xFFFF0000);

    [Fact(DisplayName = "shrink listview")]
    public void ShrinkListview()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: ListView.Builder(
            itemBuilder: (context, index) => index == 0
                ? new ExpandingBox(collapsedSize: 400.0, expandedSize: 1200.0)
                : new Container(height: 300.0, color: Red),
            itemCount: 2)));

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        Assert.IsAssignableFrom<IdleScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();

        TestGesture drag1 = tester.StartGesture(new Offset(10.0, 500.0), kind: PointerDeviceKind.Touch);
        tester.Pump();
        drag1.MoveTo(new Offset(10.0, 0.0));
        tester.Pump();
        drag1.Up();
        tester.Pump();
        Assert.Equal(500.0, position.Pixels, 1e-10);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(900.0, position.MaxScrollExtent);

        TestGesture drag2 = tester.StartGesture(new Offset(10.0, 500.0), kind: PointerDeviceKind.Touch);
        tester.Pump();
        drag2.MoveTo(new Offset(10.0, 100.0));
        tester.Pump();
        drag2.Up();
        tester.Pump();
        Assert.Equal(900.0, position.MaxScrollExtent);
        Assert.Equal(900.0, position.Pixels, 1e-10);

        tester.Pump();
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(100.0, position.Pixels);
    }

    [Fact(DisplayName = "shrink listview while dragging")]
    public void ShrinkListviewWhileDragging()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: ListView.Builder(
            itemBuilder: (context, index) => index == 0
                ? new ExpandingBox(collapsedSize: 400.0, expandedSize: 1200.0)
                : new Container(height: 300.0, color: Red),
            itemCount: 2)));

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        Assert.IsAssignableFrom<IdleScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);
        tester.Tap(Find.ByType<TestButton>());
        tester.Pump();
        // start button animation
        tester.Pump(TimeSpan.FromSeconds(1));
        // finish button animation
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(1800.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);

        TestGesture drag1 = tester.StartGesture(new Offset(10.0, 500.0), kind: PointerDeviceKind.Touch);
        Assert.Equal(1, tester.PumpAndSettle());
        // Nothing to animate
        drag1.MoveTo(new Offset(10.0, 0.0));
        Assert.Equal(2, tester.PumpAndSettle());
        // Nothing to animate, only one semantics update
        drag1.Up();
        Assert.Equal(1, tester.PumpAndSettle());
        // Nothing to animate
        Assert.Equal(500.0, position.Pixels, 1e-10);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(900.0, position.MaxScrollExtent);

        TestGesture drag2 = tester.StartGesture(new Offset(10.0, 500.0), kind: PointerDeviceKind.Touch);
        Assert.Equal(1, tester.PumpAndSettle());
        // Nothing to animate
        drag2.MoveTo(new Offset(10.0, 100.0));
        Assert.Equal(2, tester.PumpAndSettle());
        // Nothing to animate, only one semantics update
        Assert.Equal(900.0, position.MaxScrollExtent);
        Assert.True(position.Pixels <= 900.0);
        Assert.IsAssignableFrom<DragScrollActivity>(position.Activity);

        ExpandingBoxState expandingBoxState = tester.State<ExpandingBoxState>(Find.ByType<ExpandingBox>());
        expandingBoxState.ToggleSize();
        Assert.Equal(2, tester.PumpAndSettle());
        // Nothing to animate, only one semantics update
        Assert.IsAssignableFrom<DragScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(100.0, position.Pixels);

        drag2.MoveTo(new Offset(10.0, 150.0));
        drag2.Up();
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(50.0, position.Pixels);
        Assert.Equal(2, tester.PumpAndSettle());
        // Nothing to animate, only one semantics update
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(50.0, position.Pixels);
    }

    [Fact(DisplayName = "shrink listview while ballistic")]
    public void ShrinkListviewWhileBallistic()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new GestureDetector(
            onTap: () =>
            {
                Assert.True(false);
            },
            child: ListView.Builder(
                physics: new RangeMaintainingScrollPhysics(parent: new BouncingScrollPhysics()),
                itemBuilder: (context, index) => index == 0
                    ? new ExpandingBox(collapsedSize: 400.0, expandedSize: 1200.0)
                    : new Container(height: 300.0, color: Red),
                itemCount: 2))));

        ExpandingBoxState expandingBoxState = tester.State<ExpandingBoxState>(Find.ByType<ExpandingBox>());
        expandingBoxState.ToggleSize();

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        Assert.IsAssignableFrom<IdleScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);
        tester.Pump();
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(1800.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);

        TestGesture drag1 = tester.StartGesture(new Offset(10.0, 10.0), kind: PointerDeviceKind.Touch);
        tester.Pump();
        Assert.IsAssignableFrom<HoldScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(1800.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);
        drag1.MoveTo(new Offset(10.0, 50.0));
        // to get past the slop and trigger the drag
        drag1.MoveTo(new Offset(10.0, 550.0));
        Assert.Equal(-500.0, position.Pixels);
        tester.Pump();
        Assert.IsAssignableFrom<DragScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(1800.0, position.MaxScrollExtent);
        Assert.Equal(-500.0, position.Pixels);
        drag1.Up();
        tester.Pump();
        Assert.IsAssignableFrom<BallisticScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(1800.0, position.MaxScrollExtent);
        Assert.Equal(-500.0, position.Pixels);

        expandingBoxState.ToggleSize();
        tester.Pump();
        // apply physics without moving clock forward
        Assert.IsAssignableFrom<BallisticScrollActivity>(position.Activity);
        // TODO(ianh): Determine why the maxScrollOffset is 200.0 here instead of 100.0 or double.infinity.
        // expect(position.minScrollExtent, 0.0);
        // expect(position.maxScrollExtent, 100.0);
        Assert.Equal(-500.0, position.Pixels);

        tester.PumpAndSettle();
        // ignoring the exact effects of the animation
        Assert.IsAssignableFrom<IdleScrollActivity>(position.Activity);
        Assert.Equal(0.0, position.MinScrollExtent);
        Assert.Equal(100.0, position.MaxScrollExtent);
        Assert.Equal(0.0, position.Pixels);
    }

    [Fact(DisplayName = "expanding page views")]
    public void ExpandingPageViews()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Padding(insets: EdgeInsets.Only(right: 200.0), child: new PageViewDemo()));
        tester.Tap(Find.Text("bike"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Rect bike1 = tester.GetRect(Find.Text("bike-icon"));
        tester.PumpWidget(new Padding(insets: EdgeInsets.Zero, child: new PageViewDemo()));
        Rect bike2 = tester.GetRect(Find.Text("bike-icon"));
        Assert.Equal(bike1.Shift(new Offset(100.0, 0.0)).Center, bike2.Center);
    }

    [Fact(DisplayName = "changing the size of the viewport when overscrolled")]
    public void ChangingTheSizeOfTheViewportWhenOverscrolled()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(double height)
        {
            return new Directionality(
                textDirection: TextDirection.Rtl,
                child: new ScrollConfiguration(
                    behavior: new RangeMaintainingTestScrollBehavior(),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new SizedBox(
                            height: height,
                            width: 100.0,
                            child: new ListView(children: [new SizedBox(height: 100.0, child: new Placeholder())])))));
        }

        tester.PumpWidget(Build(200.0));
        // to verify that changing the size of the viewport while you are overdragged does not change the
        // scroll position, we must ensure that:
        // - velocity is zero
        // - scroll extents have changed
        // - position does not change at the same time
        // - old position is out of old range AND new range
        tester.Drag(Find.ByType<Placeholder>(), new Offset(0.0, 100.0), touchSlopY: 0.0);
        // it'll hit the scrollable
        tester.Pump();
        Rect oldPosition = tester.GetRect(Find.ByType<Placeholder>());
        tester.PumpWidget(Build(220.0));
        Rect newPosition = tester.GetRect(Find.ByType<Placeholder>());
        Assert.Equal(newPosition, oldPosition);
    }

    [Fact(DisplayName = "inserting and removing an item when overscrolled")]
    public void InsertingAndRemovingAnItemWhenOverscrolled()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/62890
        const double itemExtent = 100.0;
        var key = new UniqueKey();
        Finder finder = Find.ByKey(key);
        Widget Build(bool twoItems)
        {
            return new Directionality(
                textDirection: TextDirection.Rtl,
                child: new ScrollConfiguration(
                    behavior: new RangeMaintainingTestScrollBehavior(),
                    child: new Align(child: SizedBox.Square(
                        dimension: 100.0,
                        child: new ListView(
                            children:
                            [
                                new SizedBox(height: itemExtent, child: new Placeholder(key: key)),
                                .. twoItems ? (SizedBox[])[new SizedBox(height: itemExtent,
                                    child: new Placeholder())] : [],
                            ])))));
        }

        tester.PumpWidget(Build(twoItems: false));
        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;

        // overscroll bottom
        TestGesture drag1 = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Touch);
        tester.Pump();
        drag1.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        double oldOverscroll1 = position.Pixels - position.MaxScrollExtent;
        Rect oldPosition1 = tester.GetRect(finder);
        tester.PumpWidget(Build(twoItems: true));
        // verify inserting new item didn't change the position of the first one
        Assert.Equal(tester.GetRect(finder), oldPosition1);
        // verify the overscroll changed by the size of the added item
        double newOverscroll1 = position.Pixels - position.MaxScrollExtent;
        Assert.True(oldOverscroll1 > 0);
        Assert.True(newOverscroll1 < 0);
        Assert.Equal(oldOverscroll1 - itemExtent, newOverscroll1);

        drag1.Up();

        // verify there's no ballistic animation, because we weren't overscrolled
        Assert.Equal(1, tester.PumpAndSettle());

        // overscroll bottom
        TestGesture drag2 = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Touch);
        tester.Pump();
        drag2.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();

        double oldOverscroll2 = position.Pixels - position.MaxScrollExtent;
        // should find nothing because item is not visible
        Finds.Nothing(finder);
        tester.PumpWidget(Build(twoItems: false));
        // verify removing an item changed the position of the first one, because prior it was not visible
        Assert.Equal(tester.GetRect(finder), oldPosition1);
        // verify the overscroll was maintained
        double newOverscroll2 = position.Pixels - position.MaxScrollExtent;
        Assert.True(oldOverscroll2 > 0);
        Assert.Equal(newOverscroll2, oldOverscroll2);

        drag2.Up();

        // verify there's a ballistic animation from overscroll
        Assert.Equal(9, tester.PumpAndSettle());
    }

    private sealed class ExpandingBox : StatefulWidget
    {
        public double CollapsedSize { get; }

        public double ExpandedSize { get; }

        public ExpandingBox(double collapsedSize, double expandedSize, Key? key = null) : base(key: key)
        {
            CollapsedSize = collapsedSize;
            ExpandedSize = expandedSize;
        }

        public override State CreateState() => new ExpandingBoxState();
    }

    private sealed class ExpandingBoxState : AutomaticKeepAliveClientMixin<ExpandingBox>
    {
        private double _height;

        public override void InitState()
        {
            base.InitState();
            _height = Widget.CollapsedSize;
        }

        public void ToggleSize()
        {
            SetState(() => _height = _height == Widget.CollapsedSize ? Widget.ExpandedSize : Widget.CollapsedSize);
        }

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new Container(
                height: _height,
                color: Green,
                child: new Align(
                    alignment: Alignment.BottomCenter,
                    child: new TestButton(onPressed: ToggleSize, child: new Text("Collapse"))));
        }

        protected override bool WantKeepAlive => true;
    }

    private sealed class PageViewDemo : StatefulWidget
    {
        public PageViewDemo()
        {
        }

        public override State CreateState() => new PageViewDemoState();
    }

    private sealed class PageViewDemoState : State<PageViewDemo>
    {
        private readonly PageController _controller = new PageController();

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        private void GoToPage(int page)
        {
            _controller.AnimateToPage(page, duration: TimeSpan.FromMilliseconds(300), curve: Curves.Ease);
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(
                    children:
                    [
                        new Row(
                            children:
                            [
                                new GestureDetector(onTap: () => GoToPage(0), child: new Text("car")),
                                new GestureDetector(onTap: () => GoToPage(1), child: new Text("transit")),
                                new GestureDetector(onTap: () => GoToPage(2), child: new Text("bike")),
                            ]),
                        new Expanded(child: new PageView(
                            controller: _controller,
                            children:
                            [
                                new Center(child: new Text("car-icon")),
                                new Center(child: new Text("transit-icon")),
                                new Center(child: new Text("bike-icon")),
                            ])),
                    ]));
        }
    }

    private sealed class RangeMaintainingTestScrollBehavior : ScrollBehavior
    {
        public RangeMaintainingTestScrollBehavior()
        {
        }

        public override TargetPlatform GetPlatform(BuildContext context) => PlatformDefaults.TargetPlatform;

        public override Widget BuildOverscrollIndicator(BuildContext context, Widget child, ScrollableDetails details)
        {
            return child;
        }

        public override Widget BuildScrollbar(BuildContext context, Widget child, ScrollableDetails details)
        {
            return child;
        }

        public override GestureVelocityTrackerBuilder VelocityTrackerBuilder(BuildContext context)
        {
            return (PointerEvent @event) => /* ctor VelocityTracker.withKind */ new VelocityTracker(@event.Kind);
        }

        public override ScrollPhysics GetScrollPhysics(BuildContext context)
        {
            return new BouncingScrollPhysics(parent: new RangeMaintainingScrollPhysics());
        }
    }
}
