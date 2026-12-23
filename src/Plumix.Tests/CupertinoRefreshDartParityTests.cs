using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/refresh_test.dart (cupertino_ui 1.1.7). Every case runs on iOS and macOS over
// the long (10 items) and the short (2 items) list, like the upstream groups.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoRefreshDartParityTests : CupertinoDartTestBase
{
    private readonly List<Invocation> _invocations = [];
    private readonly TaskCompletionSource _refreshCompleter = new();
    private Widget _refreshIndicator = new Container();
    private int _testListLength = 10;

    public static TheoryData<TargetPlatform, int> Variants => new()
    {
        { TargetPlatform.IOS, 10 },
        { TargetPlatform.IOS, 2 },
        { TargetPlatform.MacOS, 10 },
        { TargetPlatform.MacOS, 2 },
    };

    private static bool IsMacOS => PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;

    private RefreshIndicatorMode State => CupertinoSliverRefreshControl.State(
        Tester.Element(Find.ByType<LayoutBuilder>(skipOffstage: false)));

    private SliverList BuildAListOfStuff() => SliverList.Builder(
        itemCount: _testListLength,
        itemBuilder: (_, index) => new SizedBox(
            height: 200,
            child: new Center(child: new Text(index.ToString(System.Globalization.CultureInfo.InvariantCulture)))));

    private Widget Builder(
        BuildContext context,
        RefreshIndicatorMode refreshState,
        double pulledExtent,
        double refreshTriggerPullDistance,
        double refreshIndicatorExtent)
    {
        Assert.True(pulledExtent >= 0, "The pulledExtent should never be less than 0.0");
        _invocations.Add(new Invocation(
            refreshState,
            pulledExtent,
            refreshTriggerPullDistance,
            refreshIndicatorExtent));
        return _refreshIndicator;
    }

    private Task RefreshTask()
    {
        _invocations.Add(Invocation.RefreshTask);
        return _refreshCompleter.Task;
    }

    private void PumpControl(
        TargetPlatform platform,
        int listLength,
        bool withRefresh = true,
        bool withIndicator = false,
        double refreshTriggerPullDistance = 100,
        double refreshIndicatorExtent = 60)
    {
        SetPlatform(platform);
        _testListLength = listLength;
        if (withIndicator)
        {
            _refreshIndicator = new Center(child: new Text("-1"));
        }

        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            new CupertinoSliverRefreshControl(
                builder: Builder,
                onRefresh: withRefresh ? RefreshTask : null,
                refreshTriggerPullDistance: refreshTriggerPullDistance,
                refreshIndicatorExtent: refreshIndicatorExtent),
            BuildAListOfStuff(),
        ])));
    }

    private void Drag(string item, double dy, double touchSlopY = 0) =>
        Tester.Drag(Find.Text(item), new Offset(0, dy), touchSlopY: touchSlopY);

    /// <summary>Completes the refresh task and lets the framework's continuation run, like a sync completer.</summary>
    private void CompleteRefresh(Exception? error = null)
    {
        if (error is null)
        {
            _refreshCompleter.SetResult();
        }
        else
        {
            _refreshCompleter.SetException(error);
        }

        EventLoopPump.SpinUntil(() => State is RefreshIndicatorMode.Done or RefreshIndicatorMode.Inactive);
    }

    private double CellTop(string text = "0") => Tester.GetTopLeft(Find.WidgetWithText<SizedBox>(text)).Dy;

    private Rect CenterRect(string text) => Tester.GetRect(Find.WidgetWithText<Center>(text, skipOffstage: false));

    private void ExpectCenter(string text, double top, double height) =>
        Assert.Equal(Rect.FromLTRB(0, top, 800, top + height), CenterRect(text));

    private void Contains(
        RefreshIndicatorMode state,
        double pulledExtent,
        double distance = 100,
        double extent = 60) =>
        Assert.Contains(_invocations, invocation => Matches(invocation, state, pulledExtent, distance, extent));

    private static void Expect(Invocation invocation, RefreshIndicatorMode state, double pulledExtent) =>
        Assert.True(
            Matches(invocation, state, pulledExtent, 100, 60),
            $"{invocation} is not {state} at {pulledExtent}.");

    private static void ExpectRange(Invocation invocation, RefreshIndicatorMode state, double low, double high)
    {
        Assert.Equal(state, invocation.State);
        Assert.InRange(invocation.PulledExtent, low + 1e-9, high - 1e-9);
        Assert.Equal((100.0, 60.0), (invocation.TriggerPullDistance, invocation.IndicatorExtent));
    }

    private static bool Matches(
        Invocation invocation,
        RefreshIndicatorMode state,
        double pulledExtent,
        double distance,
        double extent) =>
        invocation.State == state
        && Math.Abs(invocation.PulledExtent - pulledExtent) < 1e-5
        && invocation.TriggerPullDistance == distance
        && invocation.IndicatorExtent == extent;

    [Theory(DisplayName = "doesn't invoke anything without user interaction / starts in inactive state")]
    [MemberData(nameof(Variants))]
    public void NothingWithoutInteraction(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false);
        // The function is referenced once while passing into CupertinoSliverRefreshControl and is never called.
        Assert.Empty(_invocations);
        Assert.Equal(0, CellTop());
        Assert.Equal(RefreshIndicatorMode.Inactive, State);
    }

    [Theory(DisplayName = "calls the indicator builder when starting to overscroll")]
    [MemberData(nameof(Variants))]
    public void CallsBuilderOnOverscroll(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false);
        // Drag down but not enough to trigger the refresh.
        Drag("0", 50);
        Tester.Pump();
        Expect(Assert.Single(_invocations), RefreshIndicatorMode.Drag, 50);
        Assert.Equal(50, CellTop());
    }

    [Theory(DisplayName = "don't call the builder if overscroll doesn't move slivers like on Android")]
    [InlineData(10)]
    [InlineData(2)]
    public void AndroidDoesNotOverscroll(int listLength)
    {
        SetPlatform(TargetPlatform.Android);
        _testListLength = listLength;
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new MediaQuery(
            data: new MediaQueryData(),
            child: new CustomScrollView(slivers:
            [
                new CupertinoSliverRefreshControl(builder: Builder),
                BuildAListOfStuff(),
            ]))));
        Drag("0", 50, touchSlopY: 20);
        Tester.Pump();
        Assert.Empty(_invocations);
        Assert.Equal(0, CellTop());
    }

    [Theory(DisplayName = "let the builder update as canceled drag scrolls away")]
    [MemberData(nameof(Variants))]
    public void CanceledDragScrollsAway(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false);
        Drag("0", 50);
        Tester.Pump();
        Tester.Pump(Ms(20));
        Tester.Pump(Ms(20));
        Tester.Pump(Seconds(3));
        Assert.Equal(3, _invocations.Count);
        Expect(_invocations[0], RefreshIndicatorMode.Drag, 50);
        ExpectRange(_invocations[1], RefreshIndicatorMode.Drag, 0, 50);
        ExpectRange(_invocations[2], RefreshIndicatorMode.Drag, 0, _invocations[1].PulledExtent);
        Assert.Equal(0, CellTop());
    }

    [Theory(DisplayName = "drag past threshold triggers refresh task")]
    [MemberData(nameof(Variants))]
    public void DragPastThresholdTriggersRefresh(TargetPlatform platform, int listLength)
    {
        using var platformChannel = new MockMethodCallHandler(SystemChannels.Platform);
        PumpControl(platform, listLength);
        TestGesture gesture = StartGesture(Offset.Zero);
        gesture.MoveBy(new Offset(0, 99));
        Tester.Pump();
        gesture.MoveBy(new Offset(0, IsMacOS ? -3 : -30));
        Tester.Pump();
        gesture.MoveBy(new Offset(0, IsMacOS ? 90 : 50));
        Tester.Pump();

        Assert.Equal(4, _invocations.Count);
        Expect(_invocations[0], RefreshIndicatorMode.Drag, 99);
        Expect(_invocations[1], RefreshIndicatorMode.Drag, IsMacOS ? 96 : 86.78169);
        Expect(_invocations[2], RefreshIndicatorMode.Armed, IsMacOS ? 112.51104 : 105.80452021305739);
        // The refresh callback is triggered after the frame.
        Assert.Equal(Invocation.RefreshTask, _invocations[3]);
        MethodCall haptic = platformChannel.Log[^1];
        Assert.Equal("HapticFeedback.vibrate", haptic.Method);
        Assert.Equal("HapticFeedbackType.mediumImpact", haptic.Arguments);
        gesture.Up();
    }

    [Theory(DisplayName = "refreshing task keeps the sliver expanded forever until done / completes with error")]
    [InlineData(TargetPlatform.IOS, 10, false)]
    [InlineData(TargetPlatform.MacOS, 2, false)]
    [InlineData(TargetPlatform.IOS, 2, true)]
    [InlineData(TargetPlatform.MacOS, 10, true)]
    public void StaysExpandedUntilDone(TargetPlatform platform, int listLength, bool error)
    {
        PumpControl(platform, listLength);
        Drag("0", 150);
        Tester.Pump();
        // Let it start snapping back.
        Tester.Pump(Ms(50));
        Expect(_invocations[0], RefreshIndicatorMode.Armed, 150);
        Assert.Equal(Invocation.RefreshTask, _invocations[1]);
        ExpectRange(_invocations[2], RefreshIndicatorMode.Armed, 60, 150);

        // Reaches refresh state and sliver's at 60.0 in height after a while.
        Tester.Pump(Seconds(1));
        Contains(RefreshIndicatorMode.Refresh, 60);
        // Stays in that state forever until future completes.
        Tester.Pump(Seconds(1000));
        Assert.Equal(60, CellTop());

        CompleteRefresh(error ? new FlutterError("Oops") : null);
        Tester.Pump();
        Contains(RefreshIndicatorMode.Done, 60);
        Assert.Equal(5, _invocations.Count);
    }

    [Theory(DisplayName = "expanded refreshing sliver scrolls normally")]
    [MemberData(nameof(Variants))]
    public void ExpandedSliverScrollsNormally(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withIndicator: true);
        Drag("0", 150);
        Tester.Pump();
        Contains(RefreshIndicatorMode.Armed, 150);
        ExpectCenter("-1", top: 0, height: 150);

        // Drag back up, the refreshing sliver will still be in refresh mode but it's scrolled away with the list.
        Drag("0", -300);
        Tester.Pump();
        Contains(RefreshIndicatorMode.Refresh, 60);
        double cell = IsMacOS ? -150 : -115.38461538461536;
        Close(cell - 60, CenterRect("-1").Top, 1e-9);
        Close(cell, CenterRect("-1").Bottom, 1e-9);
        Close(cell, CenterRect("0").Top, 1e-9);

        // Scroll the top of the list back to overscroll, it's still at refresh mode.
        Drag("1", 200, touchSlopY: 20);
        Tester.Pump();
        Tester.Pump(Seconds(2));
        // Upstream's "long list" group also runs with 2 items, so its expectations hold for the short list only: with
        // 10 items the macOS drag, which has no overscroll friction, does not reach the edge and nothing snaps
        // (checked against Flutter 3.47.0).
        double top = IsMacOS && listLength == 10 ? -28.833333333333343 : 0;
        Close(top, CenterRect("-1").Top, 1e-9);
        Close(top + 60, CenterRect("0").Top, 1e-9);
        Close(60, CenterRect("-1").Height, 1e-9);
    }

    [Theory(DisplayName = "expanded refreshing sliver goes away when done")]
    [MemberData(nameof(Variants))]
    public void ExpandedSliverGoesAwayWhenDone(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withIndicator: true);
        ExpandAndComplete();
        Tester.Pump(Seconds(5));
        Finds.Nothing(Find.Text("-1"));
        ExpectCenter("0", top: 0, height: 200);
    }

    [Theory(DisplayName = "builder still called when sliver snapped back more than 90%")]
    [MemberData(nameof(Variants))]
    public void BuilderCalledWhenSnappedBack(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withIndicator: true);
        ExpandAndComplete();
        // Waiting for refresh control to reach approximately 5% of height.
        Tester.Pump(Ms(400));
        double top = CenterRect("0").Top;
        Assert.InRange(top, 1e-9, 6 - 1e-9);
        Close(top, CenterRect("-1").Height, 1e-9);
        Contains(RefreshIndicatorMode.Inactive, top);
        Finds.OneWidget(Find.Text("-1"));
    }

    private void ExpandAndComplete()
    {
        Drag("0", 150);
        Tester.Pump();
        Contains(RefreshIndicatorMode.Armed, 150);
        ExpectCenter("-1", top: 0, height: 150);
        Assert.Contains(Invocation.RefreshTask, _invocations);
        Tester.Pump();
        Tester.Pump(Seconds(2));
        Contains(RefreshIndicatorMode.Refresh, 60);
        ExpectCenter("-1", top: 0, height: 60);
        ExpectCenter("0", top: 60, height: 200);
        CompleteRefresh();
        Tester.Pump();
        Contains(RefreshIndicatorMode.Done, 60);
    }

    [Theory(DisplayName = "retracting sliver during done cannot be pulled to refresh again until fully retracted")]
    [MemberData(nameof(Variants))]
    public void RetractingSliverCannotRefreshAgain(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withIndicator: true);
        Drag("0", 150);
        Tester.Pump();
        Assert.Contains(Invocation.RefreshTask, _invocations);
        CompleteRefresh();
        Tester.Pump();
        Contains(RefreshIndicatorMode.Done, 150);

        // Let it start going away but not fully.
        Tester.Pump(Ms(100));
        double retractingDy = CenterRect("-1").Bottom;
        Assert.InRange(retractingDy, 1e-9, 150 - 1e-9);
        Contains(RefreshIndicatorMode.Done, retractingDy);

        // Start another drag. It's an amount that would have been enough to trigger another refresh if it were in the
        // right state. But it's not a new drag since the refresh indicator is still retracting.
        Drag("0", 150);
        Tester.Pump();
        double draggedDy = CenterRect("-1").Bottom;
        Assert.InRange(draggedDy, retractingDy + 1e-9, 150 + retractingDy - 1e-9);
        Contains(RefreshIndicatorMode.Done, draggedDy);

        // Now let it fully go away.
        Tester.Pump(Seconds(5));
        Finds.Nothing(Find.Text("-1"));
        ExpectCenter("0", top: 0, height: 200);

        // Start another drag. It's now in drag mode.
        Drag("0", 40);
        Tester.Pump();
        Contains(RefreshIndicatorMode.Drag, 40);
    }

    [Theory(DisplayName = "sliver held in overscroll when task finishes completes normally")]
    [MemberData(nameof(Variants))]
    public void HeldInOverscroll(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withIndicator: true);
        TestGesture gesture = StartGesture(Offset.Zero);
        // Start a refresh.
        gesture.MoveBy(new Offset(0, 150));
        Tester.Pump();
        Assert.Contains(Invocation.RefreshTask, _invocations);

        // Complete the task while held down.
        CompleteRefresh();
        Tester.Pump();
        Contains(RefreshIndicatorMode.Done, 150);
        ExpectCenter("0", top: 150, height: 200);

        gesture.Up();
        Tester.Pump();
        Tester.Pump(Seconds(5));
        Finds.Nothing(Find.Text("-1"));
        ExpectCenter("0", top: 0, height: 200);
    }

    [Theory(DisplayName = "don't do anything unless it can be overscrolled at the start of the list")]
    [MemberData(nameof(Variants))]
    public void OnlyAtTheStartOfTheList(TargetPlatform platform, int listLength)
    {
        SetPlatform(platform);
        _testListLength = listLength;
        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            BuildAListOfStuff(),
            new CupertinoSliverRefreshControl(builder: Builder, onRefresh: RefreshTask),
            BuildAListOfStuff(),
        ])));
        Element FirstCell() => Tester.ElementList(Find.ByType<SizedBox>()).First();
        Tester.Fling(FirstCell(), new Offset(0, 200), 2000);
        Tester.Fling(FirstCell(), new Offset(0, -200), 3000);
        Assert.Empty(_invocations);
    }

    [Theory(DisplayName = "without an onRefresh, builder is called with arm for one frame then sliver goes away")]
    [MemberData(nameof(Variants))]
    public void WithoutOnRefresh(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false, withIndicator: true);
        Drag("0", 150);
        Tester.Pump();
        Expect(_invocations[0], RefreshIndicatorMode.Armed, 150);
        Tester.Pump(Ms(10));
        ExpectRange(_invocations[^1], RefreshIndicatorMode.Done, 0, 150);
        Tester.Pump(Seconds(5));
        Finds.Nothing(Find.Text("-1"));
        ExpectCenter("0", top: 0, height: 200);
    }

    [Theory(DisplayName = "Should not crash when dragged")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoesNotCrashWhenDragged(TargetPlatform platform)
    {
        SetPlatform(platform);
        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [new CupertinoSliverRefreshControl(onRefresh: () => _refreshCompleter.Task)])));
        Tester.DragFrom(new Offset(100, 10), new Offset(0, 50), touchSlopY: 0);
        Tester.Pump();
        Tester.DragFrom(new Offset(100, 10), new Offset(0, 500), touchSlopY: 0);
        Tester.Pump();
        Assert.Null(Tester.TakeException());
    }

    [Theory(DisplayName = "properly displays when the refresh sliver is behind the large title nav bar sliver")]
    [MemberData(nameof(Variants))]
    public void BehindTheLargeTitle(TargetPlatform platform, int listLength)
    {
        SetPlatform(platform);
        _testListLength = listLength;
        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            new CupertinoSliverNavigationBar(largeTitle: new Text("Title")),
            new CupertinoSliverRefreshControl(builder: Builder),
            BuildAListOfStuff(),
        ])));
        double initialFirstCellY = CellTop();
        // Drag down but not enough to trigger the refresh.
        Drag("0", 50);
        Tester.Pump();
        Expect(Assert.Single(_invocations), RefreshIndicatorMode.Drag, 50);
        Close(initialFirstCellY + 50, CellTop());
    }

    [Theory(DisplayName = "goes to drag and returns to inactive in a small drag")]
    [MemberData(nameof(Variants))]
    public void SmallDragReturnsToInactive(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false);
        Drag("0", 20, touchSlopY: 20);
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Drag, State);
        Tester.Pump(Seconds(2));
        Assert.Equal(RefreshIndicatorMode.Inactive, State);
    }

    [Theory(DisplayName = "goes to armed the frame it passes the threshold")]
    [MemberData(nameof(Variants))]
    public void ArmedAtTheThreshold(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, withRefresh: false, refreshTriggerPullDistance: 80);
        TestGesture gesture = StartGesture(Offset.Zero);
        gesture.MoveBy(new Offset(0, 79));
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Drag, State);
        // Overscrolling, need to move more than 1px.
        gesture.MoveBy(new Offset(0, IsMacOS ? 20 : 3));
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        gesture.Up();
    }

    [Theory(DisplayName = "goes to refresh the frame it crossed back the refresh threshold")]
    [MemberData(nameof(Variants))]
    public void RefreshWhenCrossingBack(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength, refreshTriggerPullDistance: 90, refreshIndicatorExtent: 50);
        TestGesture gesture = StartGesture(Offset.Zero);
        gesture.MoveBy(new Offset(0, 90));
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        // Overscrolling, need to move more than -40.
        gesture.MoveBy(new Offset(0, -80));
        Tester.Pump();
        // Below 50 now.
        Close(IsMacOS ? 10 : 49.775111111111116, CellTop(), 1e-9);
        Assert.Equal(RefreshIndicatorMode.Refresh, State);
        gesture.Up();
    }

    [Theory(DisplayName = "goes to done internally as soon as the task finishes")]
    [MemberData(nameof(Variants))]
    public void DoneAsSoonAsTheTaskFinishes(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength);
        Drag("0", 100);
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        // The sliver scroll offset correction is applied on the next frame.
        Tester.Pump();
        Tester.Pump(Seconds(2));
        Assert.Equal(RefreshIndicatorMode.Refresh, State);
        Assert.Equal(Rect.FromLTRB(0, 60, 800, 260), Tester.GetRect(Find.WidgetWithText<SizedBox>("0")));

        // The task completes between frames.
        CompleteRefresh();
        Assert.Equal(RefreshIndicatorMode.Done, State);
    }

    [Theory(DisplayName = "goes back to inactive when retracting back past 10% of arming distance")]
    [MemberData(nameof(Variants))]
    public void InactivePastTenPercent(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength);
        TestGesture gesture = StartGesture(Offset.Zero);
        gesture.MoveBy(new Offset(0, 150));
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        CompleteRefresh();
        Assert.Equal(RefreshIndicatorMode.Done, State);
        Tester.Pump();

        // Now back in overscroll mode.
        gesture.MoveBy(new Offset(0, IsMacOS ? -125 : -200));
        Tester.Pump();
        Close(IsMacOS ? 25 : 27.944444444444457, CellTop(), 1e-9);
        // Need to bring it to 100 * 0.1 to reset to inactive.
        Assert.Equal(RefreshIndicatorMode.Done, State);

        gesture.MoveBy(new Offset(0, IsMacOS ? -16 : -35));
        Tester.Pump();
        Close(IsMacOS ? 9 : 9.313890708161875, CellTop(), 1e-9);
        Assert.Equal(RefreshIndicatorMode.Inactive, State);
        gesture.Up();
    }

    [Theory(DisplayName = "goes back to inactive if already scrolled away when task completes")]
    [MemberData(nameof(Variants))]
    public void InactiveWhenScrolledAway(TargetPlatform platform, int listLength)
    {
        PumpControl(platform, listLength);
        TestGesture gesture = StartGesture(Offset.Zero);
        gesture.MoveBy(new Offset(0, 150));
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        // The sliver scroll offset correction is applied on the next frame.
        Tester.Pump();

        // Now back in overscroll mode.
        gesture.MoveBy(new Offset(0, -300));
        double destination = IsMacOS ? -150 : -145.0332383665717;
        Tester.Pump();
        Close(destination, CellTop(), 1e-9);
        Assert.Equal(RefreshIndicatorMode.Refresh, State);

        CompleteRefresh();
        // The sliver layout extent is removed on next frame.
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Inactive, State);
        // Nothing moved.
        Close(destination, CellTop(), 1e-9);
        Tester.Pump(Seconds(2));
        // Everything stayed as is.
        Close(destination, CellTop(), 1e-9);
        gesture.Up();
    }

    [Theory(DisplayName = "don't have to build any indicators or occupy space during refresh")]
    [MemberData(nameof(Variants))]
    public void NoIndicator(TargetPlatform platform, int listLength)
    {
        SetPlatform(platform);
        _testListLength = listLength;
        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            new CupertinoSliverRefreshControl(builder: null, onRefresh: RefreshTask, refreshIndicatorExtent: 0),
            BuildAListOfStuff(),
        ])));
        Drag("0", 150, touchSlopY: 20);
        Tester.Pump();
        Assert.Equal(RefreshIndicatorMode.Armed, State);
        Tester.Pump();
        Tester.Pump(Seconds(5));
        // In refresh mode but has no UI.
        Assert.Equal(RefreshIndicatorMode.Refresh, State);
        ExpectCenter("0", top: 0, height: 200);

        CompleteRefresh();
        Tester.Pump();
        // Goes to inactive right away since the sliver is already collapsed.
        Assert.Equal(RefreshIndicatorMode.Inactive, State);
    }

    [Fact(DisplayName = "buildRefreshIndicator progress / indicator should not become larger when overscrolled")]
    public void IndicatorProgressAndRadius()
    {
        CupertinoActivityIndicator Pump(RefreshIndicatorMode mode, double pulledExtent)
        {
            Tester.PumpWidget(new CupertinoApp(home: new Builder(context =>
                CupertinoSliverRefreshControl.BuildRefreshIndicator(context, mode, pulledExtent, 100, 10))));
            return Tester.Widget<CupertinoActivityIndicator>(Find.ByType<CupertinoActivityIndicator>());
        }

        foreach (double extent in (double[])[10, 26, 100])
        {
            Assert.Equal(extent / 100, Pump(RefreshIndicatorMode.Drag, extent).Progress);
        }

        Assert.Equal(14, Pump(RefreshIndicatorMode.Done, 120).Radius);
    }

    [Fact(DisplayName = "Does not crash when paintExtent > remainingPaintExtent")]
    public void PaintExtentBeyondRemaining()
    {
        // Regression test for https://github.com/flutter/flutter/issues/46871.
        Tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers:
            [
                new CupertinoSliverRefreshControl(),
                SliverList.Builder(itemCount: 20, itemBuilder: (_, _) => new SizedBox(height: 100)),
            ])));
        // Drag the content down far enough so that
        // geometry.paintExtent > constraints.maxPaintExtent
        Tester.DragFrom(new Offset(10, 10), new Offset(0, 500));
        Tester.Pump();
        Assert.Null(Tester.TakeException());
    }

    private readonly record struct Invocation(
        RefreshIndicatorMode? State,
        double PulledExtent,
        double TriggerPullDistance,
        double IndicatorExtent)
    {
        /// <summary>The call of <c>onRefresh</c>.</summary>
        public static Invocation RefreshTask { get; } = new(null, 0, 0, 0);
    }
}
