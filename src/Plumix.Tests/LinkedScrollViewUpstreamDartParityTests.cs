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

// Dart parity source: flutter/packages/flutter/test/widgets/linked_scroll_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LinkedScrollViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "LinkedScrollController - 1")]
    public void LinkedScrollController1()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Test());
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Fling(Find.Text("Hello A"), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello D"), new Offset(0.0, -10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello D"), new Offset(0.0, -10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello 4"), new Offset(0.0, -10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello D"), new Offset(0.0, 10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello A"), new Offset(0.0, 10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello A"), new Offset(0.0, -10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello 4"), new Offset(0.0, 10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello 1"), new Offset(0.0, 10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.Drag(Find.Text("Hello 1"), new Offset(0.0, -10000.0));
        tester.Pump(TimeSpan.FromSeconds(2));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 4"));
    }

    [Fact(DisplayName = "LinkedScrollController - 2")]
    public void LinkedScrollController2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Test());
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.Nothing(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        TestGesture gestureTop = tester.StartGesture(new Offset(200.0, 150.0), kind: PointerDeviceKind.Touch);
        TestGesture gestureBottom = tester.StartGesture(new Offset(600.0, 450.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gestureTop.MoveBy(new Offset(0.0, -270.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.OneWidget(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureBottom.MoveBy(new Offset(0.0, -270.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.OneWidget(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.OneWidget(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureTop.MoveBy(new Offset(0.0, -270.0));
        gestureBottom.MoveBy(new Offset(0.0, -270.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.Nothing(Find.Text("Hello B"));
        Finds.OneWidget(Find.Text("Hello C"));
        Finds.OneWidget(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.Nothing(Find.Text("Hello 2"));
        Finds.OneWidget(Find.Text("Hello 3"));
        Finds.OneWidget(Find.Text("Hello 4"));
        gestureTop.MoveBy(new Offset(0.0, 270.0));
        gestureBottom.MoveBy(new Offset(0.0, 270.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.OneWidget(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.Nothing(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.OneWidget(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureBottom.MoveBy(new Offset(0.0, 270.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.OneWidget(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureBottom.MoveBy(new Offset(0.0, 50.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.Nothing(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureBottom.MoveBy(new Offset(0.0, 50.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.Nothing(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureBottom.MoveBy(new Offset(0.0, 50.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.Nothing(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        gestureTop.MoveBy(new Offset(0.0, -270.0));
        Finds.OneWidget(Find.Text("Hello A"));
        Finds.OneWidget(Find.Text("Hello B"));
        Finds.Nothing(Find.Text("Hello C"));
        Finds.Nothing(Find.Text("Hello D"));
        Finds.OneWidget(Find.Text("Hello 1"));
        Finds.OneWidget(Find.Text("Hello 2"));
        Finds.Nothing(Find.Text("Hello 3"));
        Finds.Nothing(Find.Text("Hello 4"));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(60));
    }

    private sealed class LinkedScrollController : ScrollController
    {
        public LinkedScrollController? Before { get; set; }

        public LinkedScrollController? After { get; set; }

        private ScrollController? _parent;

        public LinkedScrollController(LinkedScrollController? before = null, LinkedScrollController? after = null)
        {
            Before = before;
            After = after;
        }

        public void SetParent(ScrollController? newParent)
        {
            if (_parent != null)
            {
                Positions.ToList().ForEach(_parent!.Detach);
            }
            _parent = newParent;
            if (_parent != null)
            {
                Positions.ToList().ForEach(_parent!.Attach);
            }
        }

        public override void Attach(ScrollPosition position)
        {
            Assert.True(position is LinkedScrollPosition);
            var linkedPosition = (LinkedScrollPosition)position;
            Assert.True(linkedPosition.Owner == this);
            base.Attach(((LinkedScrollPosition)position));
            _parent?.Attach(((LinkedScrollPosition)position));
        }

        public override void Detach(ScrollPosition position)
        {
            base.Detach(position);
            _parent?.Detach(position);
        }

        public override void Dispose()
        {
            if (_parent != null)
            {
                Positions.ToList().ForEach(_parent!.Detach);
            }
            base.Dispose();
        }

        public override LinkedScrollPosition CreateScrollPosition(
            ScrollPhysics physics,
            IScrollContext context,
            ScrollPosition? oldPosition)
        {
            return new LinkedScrollPosition(
                this,
                physics: physics,
                context: context,
                initialPixels: InitialScrollOffset,
                oldPosition: oldPosition);
        }

        public bool CanLinkWithBefore => Before != null && Before!.HasClients;

        public bool CanLinkWithAfter => After != null && After!.HasClients;

        public IEnumerable<LinkedScrollActivity> LinkWithBefore(LinkedScrollPosition driver)
        {
            Assert.True(CanLinkWithBefore);
            return Before!.Link(driver);
        }

        public IEnumerable<LinkedScrollActivity> LinkWithAfter(LinkedScrollPosition driver)
        {
            Assert.True(CanLinkWithAfter);
            return After!.Link(driver);
        }

        public IEnumerable<LinkedScrollActivity> Link(LinkedScrollPosition driver)
        {
            Assert.True(HasClients);
            foreach (LinkedScrollPosition position in Positions.Cast<LinkedScrollPosition>())
            {
                yield return position.Link(driver);
            }
        }

        protected override void DebugFillDescription(List<string> description)
        {
            base.DebugFillDescription(description);
            string linkSymbol = (Before, After) switch
            {
                (null, null) => "none",
                (null, _) => "➡",
                (_, null) => "⬅",
                (_, _) => "⬌",
            };
            description.Add($"links: {linkSymbol}");
        }
    }

    private sealed class LinkedScrollPosition : ScrollPositionWithSingleContext
    {
        public LinkedScrollController Owner { get; }

        private HashSet<LinkedScrollActivity>? _beforeActivities;

        private HashSet<LinkedScrollActivity>? _afterActivities;

        public LinkedScrollPosition(
            LinkedScrollController owner,
            ScrollPhysics physics,
            IScrollContext context,
            double initialPixels,
            ScrollPosition? oldPosition =
                null) : base(physics: physics, context: context, initialPixels: initialPixels, oldPosition: oldPosition)
        {
            Owner = owner;
        }

        public override void BeginActivity(ScrollActivity? newActivity)
        {
            if (newActivity == null)
            {
                return;
            }
            if (_beforeActivities != null)
            {
                foreach (LinkedScrollActivity activity in _beforeActivities!)
                {
                    activity.Unlink(this);
                }
                _beforeActivities!.Clear();
            }
            if (_afterActivities != null)
            {
                foreach (LinkedScrollActivity activity in _afterActivities!)
                {
                    activity.Unlink(this);
                }
                _afterActivities!.Clear();
            }
            base.BeginActivity(newActivity);
        }

        public override void ApplyUserOffset(double delta)
        {
            UpdateUserScrollDirection(delta > 0.0 ? ScrollDirection.Forward : ScrollDirection.Reverse);
            double value = Pixels - Physics.ApplyPhysicsToUserOffset(this, delta);

            if (value == Pixels)
            {
                return;
            }

            double beforeOverscroll = 0.0;
            if (Owner.CanLinkWithBefore && (value < MinScrollExtent))
            {
                double beforeDelta = value - MinScrollExtent;
                _beforeActivities ??= new HashSet<LinkedScrollActivity>();
                _beforeActivities!.UnionWith(Owner.LinkWithBefore(this));
                foreach (LinkedScrollActivity activity in _beforeActivities!)
                {
                    beforeOverscroll = Math.Min(activity.MoveBy(beforeDelta), beforeOverscroll);
                }
                Assert.True(beforeOverscroll <= 0.0);
            }

            double afterOverscroll = 0.0;
            if (Owner.CanLinkWithAfter && (value > MaxScrollExtent))
            {
                double afterDelta = value - MaxScrollExtent;
                _afterActivities ??= new HashSet<LinkedScrollActivity>();
                _afterActivities!.UnionWith(Owner.LinkWithAfter(this));
                foreach (LinkedScrollActivity activity in _afterActivities!)
                {
                    afterOverscroll = Math.Max(activity.MoveBy(afterDelta), afterOverscroll);
                }
                Assert.True(afterOverscroll >= 0.0);
            }

            Assert.True(beforeOverscroll == 0.0 || afterOverscroll == 0.0);

            double localOverscroll = SetPixels(Math.Clamp(
                value,
                Owner.CanLinkWithBefore ? MinScrollExtent : -double.PositiveInfinity,
                Owner.CanLinkWithAfter ? MaxScrollExtent : double.PositiveInfinity));

            Assert.True(localOverscroll == 0.0 || (beforeOverscroll == 0.0 && afterOverscroll == 0.0));
        }

        internal void UserMoved(ScrollDirection direction)
        {
            UpdateUserScrollDirection(direction);
        }

        public LinkedScrollActivity Link(LinkedScrollPosition driver)
        {
            if (this.Activity is not LinkedScrollActivity)
            {
                BeginActivity(new LinkedScrollActivity(this));
            }
            var activity = (LinkedScrollActivity?)this.Activity;
            activity!.Link(driver);
            return activity;
        }

        public void Unlink(LinkedScrollActivity activity)
        {
            _beforeActivities?.Remove(activity);
            _afterActivities?.Remove(activity);
        }

        protected override void DebugFillDescription(List<string> description)
        {
            base.DebugFillDescription(description);
            description.Add($"owner: {Owner}");
        }
    }

    private sealed class LinkedScrollActivity : ScrollActivity
    {
        public HashSet<LinkedScrollPosition> Drivers { get; } = new HashSet<LinkedScrollPosition>();

        public LinkedScrollActivity(LinkedScrollPosition @delegate) : base(@delegate: @delegate)
        {
        }

        public new LinkedScrollPosition Delegate => (LinkedScrollPosition)base.Delegate;

        public void Link(LinkedScrollPosition driver)
        {
            Drivers.Add(driver);
        }

        public void Unlink(LinkedScrollPosition driver)
        {
            Drivers.Remove(driver);
            if (Drivers.Count == 0)
            {
                Delegate.GoIdle();
            }
        }

        public override bool ShouldIgnorePointer => true;

        public override bool IsScrolling => true;

        public override double Velocity => 0.0;

        public double MoveBy(double delta)
        {
            Assert.True(Drivers.Count > 0);
            ScrollDirection? commonDirection = null;
            foreach (LinkedScrollPosition driver in Drivers)
            {
                commonDirection ??= driver.UserScrollDirection;
                if (driver.UserScrollDirection != commonDirection)
                {
                    commonDirection = ScrollDirection.Idle;
                }
            }

            if (commonDirection != null)
            {
                Delegate.UserMoved(commonDirection.Value);
            }
            return Delegate.SetPixels(Delegate.Pixels + delta);
        }

        public override void Dispose()
        {
            foreach (LinkedScrollPosition driver in Drivers)
            {
                driver.Unlink(this);
            }
            base.Dispose();
        }
    }

    private sealed class Test : StatefulWidget
    {
        public Test(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestState();
    }

    private sealed class TestState : State<Test>
    {
        private LinkedScrollController _beforeController = null!;

        private LinkedScrollController _afterController = null!;

        public override void InitState()
        {
            base.InitState();
            _beforeController = new LinkedScrollController();
            _afterController = new LinkedScrollController(before: _beforeController);
            _beforeController.After = _afterController;
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _beforeController.SetParent(PrimaryScrollController.MaybeOf(Context));
            _afterController.SetParent(PrimaryScrollController.MaybeOf(Context));
        }

        public override void Dispose()
        {
            _beforeController.Dispose();
            _afterController.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(
                    children:
                    [
                        new Expanded(child: new ListView(
                            controller: _beforeController,
                            children:
                            [
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF90F090),
                                    child: new Center(child: new Text("Hello A"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF90F090),
                                    child: new Center(child: new Text("Hello B"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF90F090),
                                    child: new Center(child: new Text("Hello C"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF90F090),
                                    child: new Center(child: new Text("Hello D"))),
                            ])),
                        new Expanded(child: new ListView(
                            controller: _afterController,
                            children:
                            [
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF9090F0),
                                    child: new Center(child: new Text("Hello 1"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF9090F0),
                                    child: new Center(child: new Text("Hello 2"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF9090F0),
                                    child: new Center(child: new Text("Hello 3"))),
                                new Container(
                                    margin: EdgeInsets.All(8.0),
                                    padding: EdgeInsets.All(8.0),
                                    height: 250.0,
                                    color: new Color(0xFF9090F0),
                                    child: new Center(child: new Text("Hello 4"))),
                            ])),
                    ]));
        }
    }
}
