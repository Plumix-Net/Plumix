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

// Dart parity source: flutter/packages/flutter/test/widgets/ticker_mode_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TickerModeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Nested TickerMode cannot turn tickers back on")]
    public void NestedTickerModeCannotTurnTickersBackOn()
    {
        using FrameworkDartTester tester = CreateTester();
        int outerTickCount = 0;
        int innerTickCount = 0;

        Widget NestedTickerModes(bool innerEnabled, bool outerEnabled)
        {
            return new Directionality(
                textDirection: TextDirection.Rtl,
                child: new TickerMode(
                    enabled: outerEnabled,
                    child: new Row(
                        children:
                        [
                            new TickingWidget(onTick: () => outerTickCount++),
                            new TickerMode(
                                enabled: innerEnabled,
                                child: new TickingWidget(onTick: () => innerTickCount++)),
                        ])));
        }

        tester.PumpWidget(NestedTickerModes(outerEnabled: false, innerEnabled: true));

        Assert.Equal(0, outerTickCount);
        Assert.Equal(0, innerTickCount);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, outerTickCount);
        Assert.Equal(0, innerTickCount);

        tester.PumpWidget(NestedTickerModes(outerEnabled: true, innerEnabled: false));
        outerTickCount = 0;
        innerTickCount = 0;
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(4, outerTickCount);
        Assert.Equal(0, innerTickCount);

        tester.PumpWidget(NestedTickerModes(outerEnabled: true, innerEnabled: true));
        outerTickCount = 0;
        innerTickCount = 0;
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(4, outerTickCount);
        Assert.Equal(4, innerTickCount);

        tester.PumpWidget(NestedTickerModes(outerEnabled: false, innerEnabled: false));
        outerTickCount = 0;
        innerTickCount = 0;
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, outerTickCount);
        Assert.Equal(0, innerTickCount);
    }

    [Fact(DisplayName = "Changing TickerMode does not rebuild widgets with SingleTickerProviderStateMixin")]
    public void ChangingTickerModeDoesNotRebuildWidgetsWithSingleTickerProviderStateMixin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget WidgetUnderTest(bool tickerEnabled)
        {
            return new TickerMode(enabled: tickerEnabled, child: TickingWidget.Const);
        }

        TickingWidgetState State() => tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: true));
        Assert.True(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: false));
        Assert.False(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: true));
        Assert.True(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);
    }

    [Fact(DisplayName = "Changing TickerMode does not rebuild widgets with TickerProviderStateMixin")]
    public void ChangingTickerModeDoesNotRebuildWidgetsWithTickerProviderStateMixin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget WidgetUnderTest(bool tickerEnabled)
        {
            return new TickerMode(enabled: tickerEnabled, child: MultiTickingWidget.Const);
        }

        MultiTickingWidgetState State() => tester.State<MultiTickingWidgetState>(Find.ByType<MultiTickingWidget>());

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: true));
        Assert.True(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: false));
        Assert.False(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: true));
        Assert.True(State().Ticker.IsTicking);
        Assert.Equal(1, State().BuildCount);
    }

    [Fact(DisplayName = "Moving widgets with SingleTickerProviderStateMixin to a new TickerMode ancestor works")]
    public void MovingWidgetsWithSingleTickerProviderStateMixinToANewTickerModeAncestorWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        var tickingWidgetKey = new LabeledGlobalKey<State>(null);
        Widget WidgetUnderTest(LocalKey tickerModeKey, bool tickerEnabled)
        {
            return new TickerMode(
                key: tickerModeKey,
                enabled: tickerEnabled,
                child: new TickingWidget(key: tickingWidgetKey));
        }

        // Using different local keys to simulate changing TickerMode ancestors.
        tester.PumpWidget(WidgetUnderTest(tickerEnabled: true, tickerModeKey: new UniqueKey()));
        State tickerModeState = tester.State<State>(Find.ByType<TickerMode>());
        TickingWidgetState tickingState = tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());
        Assert.True(tickingState.Ticker.IsTicking);

        tester.PumpWidget(WidgetUnderTest(tickerEnabled: false, tickerModeKey: new UniqueKey()));
        Assert.NotSame(tickerModeState, tester.State<State>(Find.ByType<TickerMode>()));
        Assert.Same(tester.State<TickingWidgetState>(Find.ByType<TickingWidget>()), tickingState);
        Assert.False(tickingState.Ticker.IsTicking);
    }

    [Fact(DisplayName = "Ticking widgets in old route do not rebuild when new route is pushed")]
    public void TickingWidgetsInOldRouteDoNotRebuildWhenNewRouteIsPushed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(
            home: new Row(children: [new TickingWidget(), new MultiTickingWidget(), new Text("Old route")]),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/foo"] = (BuildContext context) => new Text("New route"),
            }));

        MultiTickingWidgetState MultiTickingState() =>
            tester.State<MultiTickingWidgetState>(Find.ByType<MultiTickingWidget>(
            skipOffstage: false));
        TickingWidgetState TickingState() => tester.State<TickingWidgetState>(Find.ByType<TickingWidget>(
            skipOffstage: false));

        Finds.OneWidget(Find.Text("Old route"));
        Finds.Nothing(Find.Text("New route"));

        Assert.True(MultiTickingState().Ticker.IsTicking);
        Assert.Equal(1, MultiTickingState().BuildCount);
        Assert.True(TickingState().Ticker.IsTicking);
        Assert.Equal(1, TickingState().BuildCount);

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/foo");
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Old route"));
        Finds.OneWidget(Find.Text("New route"));

        Assert.False(MultiTickingState().Ticker.IsTicking);
        Assert.Equal(1, MultiTickingState().BuildCount);
        Assert.False(TickingState().Ticker.IsTicking);
        Assert.Equal(1, TickingState().BuildCount);
    }

    [Fact(DisplayName = "TickerMode.forceFrames propagates to SingleTickerProviderStateMixin")]
    public void TickerModeForceFramesPropagatesToSingleTickerProviderStateMixin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget WidgetUnderTest(bool forceFrames)
        {
            return new TickerMode(enabled: true, forceFrames: forceFrames, child: TickingWidget.Const);
        }

        TickingWidgetState State() => tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());

        tester.PumpWidget(WidgetUnderTest(forceFrames: false));
        Assert.False(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(forceFrames: true));
        Assert.True(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(forceFrames: false));
        Assert.False(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);
    }

    [Fact(DisplayName = "TickerMode.forceFrames propagates to TickerProviderStateMixin")]
    public void TickerModeForceFramesPropagatesToTickerProviderStateMixin()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget WidgetUnderTest(bool forceFrames)
        {
            return new TickerMode(enabled: true, forceFrames: forceFrames, child: MultiTickingWidget.Const);
        }

        MultiTickingWidgetState State() => tester.State<MultiTickingWidgetState>(Find.ByType<MultiTickingWidget>());

        tester.PumpWidget(WidgetUnderTest(forceFrames: false));
        Assert.False(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(forceFrames: true));
        Assert.True(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);

        tester.PumpWidget(WidgetUnderTest(forceFrames: false));
        Assert.False(State().Ticker.ForceFrames);
        Assert.Equal(1, State().BuildCount);
    }

    [Fact(DisplayName = "TickerMode.merge preserves ambient enabled and overrides forceFrames")]
    public void TickerModeMergePreservesAmbientEnabledAndOverridesForceFrames()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TickerMode(
            enabled: false,
            child: TickerMode.Merge(forceFrames: true, child: TickingWidget.Const)));

        TickingWidgetState state = tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());
        // enabled should be false (inherited from ancestor)
        Assert.True(state.Ticker.Muted);
        // forceFrames should be true (merged override)
        Assert.True(state.Ticker.ForceFrames);
    }

    [Fact(DisplayName = "TickerMode.merge can disable when parent is enabled")]
    public void TickerModeMergeCanDisableWhenParentIsEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test that merge can set enabled=false when parent is enabled=true
        tester.PumpWidget(new TickerMode(
            enabled: true,
            child: TickerMode.Merge(enabled: false, child: TickingWidget.Const)));

        TickingWidgetState state = tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());
        // enabled=false overrides parent's enabled=true (AND: true && false = false)
        Assert.True(state.Ticker.Muted);
        // forceFrames should be false (inherited)
        Assert.False(state.Ticker.ForceFrames);
    }

    [Fact(DisplayName = "TickerMode.merge with no ancestor uses fallback values")]
    public void TickerModeMergeWithNoAncestorUsesFallbackValues()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(TickerMode.Merge(forceFrames: true, child: TickingWidget.Const));

        TickingWidgetState state = tester.State<TickingWidgetState>(Find.ByType<TickingWidget>());
        // enabled should be true (fallback)
        Assert.False(state.Ticker.Muted);
        // forceFrames should be true (merged override)
        Assert.True(state.Ticker.ForceFrames);
    }

    [Fact(DisplayName = "TickerMode.valuesOf returns fallback when no ancestor")]
    public void TickerModeValuesOfReturnsFallbackWhenNoAncestor()
    {
        using FrameworkDartTester tester = CreateTester();
        TickerModeData capturedValues = default;

        tester.PumpWidget(new Builder(builder: context =>
        {
            capturedValues = TickerMode.ValuesOf(context);
            return new Container();
        }));

        Assert.True(capturedValues.Enabled);
        Assert.False(capturedValues.ForceFrames);
        Assert.Equal(TickerModeData.Fallback, capturedValues);
    }

    [Fact(DisplayName = "TickerModeData equality works correctly")]
    public void TickerModeDataEqualityWorksCorrectly()
    {
        TickerModeData data1 = TickerModeData.Fallback;
        TickerModeData data2 = TickerModeData.Fallback;
        var data3 = new TickerModeData(Enabled: false, ForceFrames: false);
        var data4 = new TickerModeData(Enabled: true, ForceFrames: true);

        Assert.Equal(data2, data1);
        Assert.NotEqual(data3, data1);
        Assert.NotEqual(data4, data1);
        Assert.Equal(data2.GetHashCode(), data1.GetHashCode());
        Assert.Equal(TickerModeData.Fallback, data1);
    }

    [Fact(DisplayName = "Deprecated TickerMode.getNotifier still works")]
    public void DeprecatedTickerModeGetNotifierStillWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        IValueListenable<bool> notifier = null!;

        tester.PumpWidget(new TickerMode(
            enabled: false,
            forceFrames: true,
            child: new Builder(builder: context =>
            {
                // ignore: deprecated_member_use
                notifier = TickerMode.GetNotifier(context);
                return new Container();
            })));

        Assert.False(notifier.Value);
    }

    private sealed class TickingWidget : StatefulWidget
    {
        public static readonly TickingWidget Const = new();

        public Action? OnTick { get; }

        public TickingWidget(Key? key = null, Action? onTick = null) : base(key: key)
        {
            OnTick = onTick;
        }

        public override State CreateState() => new TickingWidgetState();
    }

    private sealed class TickingWidgetState : State<TickingWidget>
    {
        public Ticker Ticker { get; set; } = null!;

        public int BuildCount { get; set; } = 0;

        public override void InitState()
        {
            base.InitState();
            Ticker = DartMatchers.Also(
                CreateTicker(_ => Widget.OnTick?.Invoke()),
                it =>
                {
                    it.Start();
                });
        }

        public override Widget Build(BuildContext context)
        {
            BuildCount += 1;
            return new Container();
        }

        public override void Dispose()
        {
            Ticker.Dispose();
            base.Dispose();
        }
    }

    private sealed class MultiTickingWidget : StatefulWidget
    {
        public static readonly MultiTickingWidget Const = new();

        public MultiTickingWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new MultiTickingWidgetState();
    }

    private sealed class MultiTickingWidgetState : State<MultiTickingWidget>
    {
        public Ticker Ticker { get; set; } = null!;

        public int BuildCount { get; set; } = 0;

        public override void InitState()
        {
            base.InitState();
            Ticker = DartMatchers.Also(
                CreateTicker(_ => { }),
                it =>
                {
                    it.Start();
                });
        }

        public override Widget Build(BuildContext context)
        {
            BuildCount += 1;
            return new Container();
        }

        public override void Dispose()
        {
            Ticker.Dispose();
            base.Dispose();
        }
    }
}
