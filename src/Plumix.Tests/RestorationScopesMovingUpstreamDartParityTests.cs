using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/restoration_scopes_moving_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RestorationScopesMovingUpstreamDartParityTests
{
    [Fact(DisplayName = "widget moves scopes during restore")]
    public void WidgetMovesScopesDuringRestore()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root",
            child: new Directionality(textDirection: TextDirection.Ltr, child: new TestWidgetWithCounterChild())));

        Assert.True(
            tester.State<TestWidgetWithCounterChildState>(Find.ByType<TestWidgetWithCounterChild>()).RestoreChild);
        Finds.OneWidget(Find.Text("Counter: 0"));
        tester.Tap(Find.Text("Counter: 0"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Counter: 1"));

        TestRestorationData dataWithChild = tester.GetRestorationData();

        tester.State<TestWidgetWithCounterChildState>(Find.ByType<TestWidgetWithCounterChild>()).SetRestoreChild(false);
        tester.Pump();
        Assert.False(
            tester.State<TestWidgetWithCounterChildState>(Find.ByType<TestWidgetWithCounterChild>()).RestoreChild);

        tester.Tap(Find.Text("Counter: 1"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Counter: 2"));

        TestRestorationData dataWithoutChild = tester.GetRestorationData();

        // Child moves from outside to inside scope.
        tester.RestoreFrom(dataWithChild);
        Finds.OneWidget(Find.Text("Counter: 1"));

        tester.Tap(Find.Text("Counter: 1"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Counter: 2"));

        // Child stays inside scope.
        tester.RestoreFrom(dataWithChild);
        Finds.OneWidget(Find.Text("Counter: 1"));

        tester.Tap(Find.Text("Counter: 1"));
        tester.Tap(Find.Text("Counter: 1"));
        tester.Tap(Find.Text("Counter: 1"));
        tester.Tap(Find.Text("Counter: 1"));
        tester.Tap(Find.Text("Counter: 1"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Counter: 6"));

        // Child moves from inside to outside scope.
        tester.RestoreFrom(dataWithoutChild);
        Finds.OneWidget(Find.Text("Counter: 6"));

        tester.Tap(Find.Text("Counter: 6"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Counter: 7"));

        // Child stays outside scope.
        tester.RestoreFrom(dataWithoutChild);
        Finds.OneWidget(Find.Text("Counter: 7"));

        Assert.Equal(
            0,
            tester.State<TestWidgetWithCounterChildState>(Find.ByType<TestWidgetWithCounterChild>()).ToggleCount);
    }

    [Fact(DisplayName = "restoration is turned on later")]
    public void RestorationIsTurnedOnLater()
    {
        using var tester = new FrameworkDartTester();
        tester.RestorationManager.DisableRestoration();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new Directionality(textDirection: TextDirection.Ltr, child: new TestWidget(restorationId: "foo"))));

        TestWidgetState state = tester.State<TestWidgetState>(Find.ByType<TestWidget>());
        Finds.OneWidget(Find.Text("hello"));
        Assert.Null(state.Buckets.Single());
        Assert.True(state.Flags.Single());
        Assert.Null(state.Bucket);

        state.Buckets.Clear();
        state.Flags.Clear();

        tester.RestoreFrom(TestRestorationData.Empty);

        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new Directionality(textDirection: TextDirection.Ltr, child: new TestWidget(restorationId: "foo"))));

        Finds.OneWidget(Find.Text("hello"));
        Assert.Null(state.Buckets.Single());
        Assert.False(state.Flags.Single());
        Assert.NotNull(state.Bucket);

        Assert.Equal(0, state.ToggleCount);
    }

    private sealed class TestWidgetWithCounterChild : StatefulWidget
    {
        public TestWidgetWithCounterChild(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestWidgetWithCounterChildState();
    }

    private sealed class TestWidgetWithCounterChildState : RestorationState
    {
        public RestorableBool ChildRestorationEnabled { get; } = new RestorableBool(true);

        public int ToggleCount { get; set; } = 0;

        private TestWidgetWithCounterChild Widget => (TestWidgetWithCounterChild)StateWidget;

        protected override void DidToggleBucket(RestorationBucket? oldBucket)
        {
            base.DidToggleBucket(oldBucket);
            ToggleCount++;
        }

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(ChildRestorationEnabled, "childRestorationEnabled");
        }

        public bool RestoreChild => ChildRestorationEnabled.Value;

        // setter
        public void SetRestoreChild(bool value)
        {
            if (value == ChildRestorationEnabled.Value)
            {
                return;
            }
            SetState(() => ChildRestorationEnabled.Value = value);
        }

        public override void Dispose()
        {
            ChildRestorationEnabled.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Counter(restorationId: RestoreChild ? "counter" : null);
        }

        protected override string? RestorationId => "foo";
    }

    private sealed class Counter : StatefulWidget
    {
        public string? RestorationId { get; }

        public Counter(Key? key = null, string? restorationId = null) : base(key: key)
        {
            RestorationId = restorationId;
        }

        public override State CreateState() => new CounterState();
    }

    private sealed class CounterState : RestorationState
    {
        public RestorableInt Count { get; } = new RestorableInt(0);

        private Counter Widget => (Counter)StateWidget;

        protected override string? RestorationId => Widget.RestorationId;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(Count, "counter");
        }

        public override void Dispose()
        {
            Count.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: () => SetState(() => Count.Value++),
                child: new Text($"Counter: {Count.Value}"));
        }
    }

    private sealed class TestWidget : StatefulWidget
    {
        public string? RestorationId { get; }

        public TestWidget(string? restorationId, Key? key = null) : base(key: key)
        {
            RestorationId = restorationId;
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : RestorationState
    {
        public List<RestorationBucket?> Buckets { get; set; } = [];

        public List<bool> Flags { get; set; } = [];

        public int ToggleCount { get; set; } = 0;

        private TestWidget Widget => (TestWidget)StateWidget;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            Buckets.Add(oldBucket);
            Flags.Add(initialRestore);
        }

        protected override void DidToggleBucket(RestorationBucket? oldBucket)
        {
            base.DidToggleBucket(oldBucket);
            ToggleCount++;
        }

        protected override string? RestorationId => Widget.RestorationId;

        public override Widget Build(BuildContext context)
        {
            return new Text("hello");
        }
    }
}
