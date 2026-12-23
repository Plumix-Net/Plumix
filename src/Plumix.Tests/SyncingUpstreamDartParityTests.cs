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

// Dart parity source: flutter/packages/flutter/test/widgets/syncing_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SyncingUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "no change")]
    public void NoChange()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new ColoredBox(
            color: new Color(0xFF0000FF),
            child: new ColoredBox(
                color: new Color(0xFF0000FF),
                child: new TestWidget(persistentState: 1, syncedState: 0, child: new Container()))));

        TestWidgetState state = tester.State<TestWidgetState>(Find.ByType<TestWidget>());

        Assert.Equal(1, state.PersistentState);
        Assert.Equal(0, state.Updates);

        tester.PumpWidget(new ColoredBox(
            color: new Color(0xFF0000FF),
            child: new ColoredBox(
                color: new Color(0xFF0000FF),
                child: new TestWidget(persistentState: 2, syncedState: 0, child: new Container()))));

        Assert.Equal(1, state.PersistentState);
        Assert.Equal(1, state.Updates);

        tester.PumpWidget(new Container());
    }

    [Fact(DisplayName = "remove one")]
    public void RemoveOne()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new ColoredBox(
            color: new Color(0xFF0000FF),
            child: new ColoredBox(
                color: new Color(0xFF0000FF),
                child: new TestWidget(persistentState: 10, syncedState: 0, child: new Container()))));

        TestWidgetState state = tester.State<TestWidgetState>(Find.ByType<TestWidget>());

        Assert.Equal(10, state.PersistentState);
        Assert.Equal(0, state.Updates);

        tester.PumpWidget(new ColoredBox(
            color: new Color(0xFF00FF00),
            child: new TestWidget(persistentState: 11, syncedState: 0, child: new Container())));

        state = tester.State<TestWidgetState>(Find.ByType<TestWidget>());

        Assert.Equal(11, state.PersistentState);
        Assert.Equal(0, state.Updates);

        tester.PumpWidget(new Container());
    }

    [Fact(DisplayName = "swap instances around")]
    public void SwapInstancesAround()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget a = new TestWidget(
            persistentState: 0x61,
            syncedState: 0x41,
            child: new Text("apple", textDirection: TextDirection.Ltr));
        Widget b = new TestWidget(
            persistentState: 0x62,
            syncedState: 0x42,
            child: new Text("banana", textDirection: TextDirection.Ltr));
        tester.PumpWidget(new Column());

        var keyA = new LabeledGlobalKey<State>(null);
        var keyB = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Column(
            children: [new Container(key: keyA, child: a), new Container(key: keyB, child: b)]));

        TestWidgetState first = null!;
        TestWidgetState second = null!;

        first = tester.State<TestWidgetState>(Find.ByWidget(a));
        second = tester.State<TestWidgetState>(Find.ByWidget(b));

        Assert.Equal(a, first.Widget);
        Assert.Equal(0x61, first.PersistentState);
        Assert.Equal(0x41, first.SyncedState);
        Assert.Equal(b, second.Widget);
        Assert.Equal(0x62, second.PersistentState);
        Assert.Equal(0x42, second.SyncedState);

        tester.PumpWidget(new Column(
            children: [new Container(key: keyA, child: a), new Container(key: keyB, child: b)]));

        first = tester.State<TestWidgetState>(Find.ByWidget(a));
        second = tester.State<TestWidgetState>(Find.ByWidget(b));

        // same as before
        Assert.Equal(a, first.Widget);
        Assert.Equal(0x61, first.PersistentState);
        Assert.Equal(0x41, first.SyncedState);
        Assert.Equal(b, second.Widget);
        Assert.Equal(0x62, second.PersistentState);
        Assert.Equal(0x42, second.SyncedState);

        // now we swap the nodes over
        // since they are both "old" nodes, they shouldn't sync with each other even though they look alike
        tester.PumpWidget(new Column(
            children: [new Container(key: keyA, child: b), new Container(key: keyB, child: a)]));

        first = tester.State<TestWidgetState>(Find.ByWidget(b));
        second = tester.State<TestWidgetState>(Find.ByWidget(a));

        Assert.Equal(b, first.Widget);
        Assert.Equal(0x61, first.PersistentState);
        Assert.Equal(0x42, first.SyncedState);
        Assert.Equal(a, second.Widget);
        Assert.Equal(0x62, second.PersistentState);
        Assert.Equal(0x41, second.SyncedState);
    }

    private sealed class TestWidget : StatefulWidget
    {
        public Widget Child { get; }

        public int PersistentState { get; }

        public int SyncedState { get; }

        public TestWidget(Widget child, int persistentState, int syncedState, Key? key = null) : base(key: key)
        {
            Child = child;
            PersistentState = persistentState;
            SyncedState = syncedState;
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public int PersistentState { get; set; }

        public int SyncedState { get; set; }

        public int Updates { get; set; } = 0;

        public override void InitState()
        {
            base.InitState();
            PersistentState = Widget.PersistentState;
            SyncedState = Widget.SyncedState;
        }

        public override void DidUpdateWidget(TestWidget oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            SyncedState = Widget.SyncedState;
            // we explicitly do NOT sync the persistentState from the new instance
            // because we're using that to track whether we got recreated
            Updates += 1;
        }

        public override Widget Build(BuildContext context) => Widget.Child;
    }
}
