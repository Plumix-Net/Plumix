using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using RefreshCallback = Plumix.Material.RefreshCallback;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/refresh_indicator.dart
// Mirrors material-ui-src/test/refresh_indicator_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class RefreshIndicatorDartParityTests : IDisposable
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);
    private static readonly Finder Progress = Find.ByType<RefreshProgressIndicator>();

    private readonly FrameworkDartTester _tester;
    private bool _refreshCalled;

    public RefreshIndicatorDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private Task Refresh()
    {
        _refreshCalled = true;
        return Task.CompletedTask;
    }

    private Task HoldRefresh()
    {
        _refreshCalled = true;
        return new TaskCompletionSource().Task;
    }

    private static Widget[] Letters() =>
        [.. "ABCDEF".Select(item => new SizedBox(height: 200.0, child: new Text(item.ToString())))];

    private static Widget[] SingleX() => [new SizedBox(height: 200.0, child: new Text("X"))];

    private static Widget[] Tall(double height) =>
    [
        new SizedBox(height: 200.0, child: new Text("X")),
        new SizedBox(height: height, child: new Text("Y")),
    ];

    private static ListView List(
        IReadOnlyList<Widget> children,
        bool reverse = false,
        ScrollController? controller = null) =>
        new(
            reverse: reverse,
            controller: controller,
            physics: new AlwaysScrollableScrollPhysics(),
            children: children);

    private void PumpHome(Widget home, ThemeData? theme = null) =>
        _tester.PumpWidget(new MaterialApp(theme: theme, home: home));

    private void PumpSeconds(int count)
    {
        for (int i = 0; i < count; i++)
        {
            _tester.Pump(Second);
        }
    }

    // Flings, then finishes the scroll, the indicator settle and the indicator hide animations.
    private void FlingAndFinish(string text, Offset offset, int seconds = 3)
    {
        _tester.Fling(Find.Text(text), offset, 1000.0);
        _tester.Pump();
        PumpSeconds(seconds);
    }

    private RefreshProgressIndicator Indicator() => _tester.Widget<RefreshProgressIndicator>(Progress);

    [Fact]
    public void FlingShowsTheLabelledIndicatorAndRefreshes()
    {
        PumpHome(new RefreshIndicator(Refresh, List(Letters())));
        _tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        _tester.Pump();
        Assert.Equal("Refresh", _tester.GetSemantics(Progress).GetSemanticsData().Label);

        PumpSeconds(3);
        Assert.True(_refreshCalled);
        Assert.False(_tester.Any(Progress));
    }

    [Fact]
    public void NestedScrollableUsesTheNotificationPredicate()
    {
        PumpHome(new RefreshIndicator(
            notificationPredicate: notification => notification.Depth == 1,
            onRefresh: Refresh,
            child: new SingleChildScrollView(
                scrollDirection: Axis.Horizontal,
                child: new SizedBox(width: 600.0, child: List(Letters())))));

        FlingAndFinish("A", new Offset(300.0, 0.0));
        Assert.False(_refreshCalled);

        FlingAndFinish("A", new Offset(0.0, 300.0));
        Assert.True(_refreshCalled);
    }

    [Theory]
    [InlineData(false, 0.0, 300.0, true)]
    [InlineData(true, 0.0, 600.0, true)] // reverse
    [InlineData(false, 1.0, 0.0, false)] // no movement: the fling is horizontal
    [InlineData(false, 0.0, 50.0, false)] // not enough
    [InlineData(false, 0.0, 200.0, true)] // just enough
    public void RefreshDependsOnTheDragDistance(bool reverse, double dx, double dy, bool refreshes)
    {
        PumpHome(new RefreshIndicator(Refresh, List(SingleX(), reverse)));
        FlingAndFinish("X", new Offset(dx, dy));
        Assert.Equal(refreshes, _refreshCalled);
    }

    [Theory]
    [InlineData(false, 300.0)]
    [InlineData(true, 600.0)]
    public void IndicatorIsAtTheTop(bool reverse, double dy)
    {
        PumpHome(new RefreshIndicator(HoldRefresh, List(SingleX(), reverse)));
        FlingAndFinish("X", new Offset(0.0, dy), seconds: 2);
        Assert.True(_tester.GetCenter(Progress).Dy < 300.0);
    }

    [Theory]
    [InlineData(150.0, true)] // drag back not far enough to cancel
    [InlineData(149.0, false)] // drag back far enough to cancel
    public void DraggingBackCancelsBelowTheArmedPosition(double end, bool refreshes)
    {
        PumpHome(new RefreshIndicator(Refresh, List(
        [
            new SizedBox(height: 200.0, child: new Text("X")),
            new SizedBox(height: 1000.0),
        ])));

        Offset start = _tester.GetCenter(Find.Text("X"));
        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(start);
        gesture.MoveTo(start + new Offset(0.0, 175.0));
        _tester.Pump();
        gesture.MoveTo(start + new Offset(0.0, end));
        _tester.Pump();
        gesture.Up();
        _tester.Pump();
        PumpSeconds(3);
        Assert.Equal(refreshes, _refreshCalled);
    }

    [Fact]
    public void ShowDoesNothingMoreWhileARefreshIsRunning()
    {
        PumpHome(new RefreshIndicator(HoldRefresh, List(SingleX())));
        RefreshIndicatorState state = _tester.State<RefreshIndicatorState>();

        Task first = state.Show();
        _tester.Pump();
        Assert.False(first.IsCompleted);
        PumpSeconds(3);
        Assert.True(_refreshCalled);
        Assert.False(first.IsCompleted);

        _refreshCalled = false;
        Task second = state.Show();
        Assert.Same(first, second);
        _tester.Pump();
        PumpSeconds(3);
        Assert.False(_refreshCalled);
        Assert.False(second.IsCompleted);
    }

    [Fact]
    public void ShowCompletesWithTheRefreshAndCanRunAgain()
    {
        PumpHome(new RefreshIndicator(Refresh, List(SingleX())));
        for (int i = 0; i < 2; i++)
        {
            _refreshCalled = false;
            Task shown = _tester.State<RefreshIndicatorState>().Show();
            _tester.Pump();
            Assert.False(shown.IsCompleted);
            PumpSeconds(3);
            Assert.True(_refreshCalled);
            Assert.True(shown.IsCompletedSuccessfully);
        }
    }

    [Fact]
    public void ShowTwiceCompletesBoth()
    {
        PumpHome(new RefreshIndicator(Refresh, List(SingleX())));
        RefreshIndicatorState state = _tester.State<RefreshIndicatorState>();
        Task first = state.Show();
        Task second = state.Show();
        _tester.Pump();
        Assert.False(first.IsCompleted);
        Assert.False(second.IsCompleted);
        PumpSeconds(3);
        Assert.True(_refreshCalled);
        Assert.True(first.IsCompletedSuccessfully);
        Assert.True(second.IsCompletedSuccessfully);
    }

    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void RefreshStartsWhileTheScrollViewMovesBackAfterOverscroll(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        using var controller = new ScrollController();
        PumpHome(new RefreshIndicator(Refresh, List(Letters(), controller: controller)));

        if (platform == TargetPlatform.MacOS)
        {
            _tester.Fling(Find.Text("A"), new Offset(0.0, 1500.0), 10000.0);
        }
        else
        {
            _tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        }

        _tester.Pump(TimeSpan.FromMilliseconds(100));
        double lastScrollOffset = controller.Offset;
        Assert.True(lastScrollOffset < 0.0);
        Assert.False(_refreshCalled);

        _tester.Pump(TimeSpan.FromMilliseconds(400));
        Assert.True(controller.Offset > lastScrollOffset);
        Assert.True(controller.Offset < 0.0);
        Assert.True(_refreshCalled);
    }

    [Fact]
    public void DoesNotForceTheChildToRelayout()
    {
        int layoutCount = 0;
        PumpHome(new RefreshIndicator(
            onRefresh: Refresh,
            child: new LayoutBuilder(builder: (_, _) =>
            {
                layoutCount++;
                return List(Letters());
            })));

        FlingAndFinish("A", new Offset(0.0, 300.0));
        Assert.Equal(1, layoutCount);
    }

    [Fact]
    public void StrokeWidthAndEdgeOffsetHaveDefaults()
    {
        var defaults = new RefreshIndicator(Refresh, new SizedBox());
        Assert.Equal(RefreshProgressIndicator.DefaultStrokeWidth, defaults.StrokeWidth);
        Assert.Equal(0.0, defaults.EdgeOffset);
        Assert.Equal(40.0, defaults.Displacement);
        Assert.Equal(RefreshIndicatorTriggerMode.OnEdge, defaults.TriggerMode);

        PumpHome(new RefreshIndicator(HoldRefresh, List(Letters()), strokeWidth: 4.0));
        FlingAndFinish("A", new Offset(0.0, 300.0), seconds: 1);
        Assert.Equal(4.0, Indicator().StrokeWidth);
    }

    [Fact]
    public void AppearsAtTheEdgeOffset()
    {
        PumpHome(new RefreshIndicator(
            edgeOffset: 56.0,
            displacement: 56.0,
            onRefresh: HoldRefresh,
            child: List(Letters())));
        _tester.Fling(Find.ByType<ListView>(), new Offset(0.0, 112.0), 1000.0);
        _tester.Pump(TimeSpan.FromSeconds(2));
        Assert.True(_tester.GetTopLeft(Progress).Dy >= 112.0);
    }

    [Theory]
    [InlineData(RefreshIndicatorTriggerMode.Anywhere, false, 50.0, 300.0, 800.0, true)]
    [InlineData(RefreshIndicatorTriggerMode.Anywhere, true, 50.0, 600.0, 800.0, true)]
    // Regression test for https://github.com/flutter/flutter/issues/71936: overscroll due to inertia.
    [InlineData(RefreshIndicatorTriggerMode.Anywhere, false, 100.0, 99.0, 2000.0, false)]
    [InlineData(RefreshIndicatorTriggerMode.OnEdge, false, 50.0, 300.0, 800.0, false)]
    [InlineData(RefreshIndicatorTriggerMode.OnEdge, true, 50.0, -300.0, 800.0, false)]
    public void TriggerModeDecidesWhereADragMayStart(
        RefreshIndicatorTriggerMode mode,
        bool reverse,
        double start,
        double dy,
        double height,
        bool shown)
    {
        using var controller = new ScrollController();
        PumpHome(new RefreshIndicator(
            triggerMode: mode,
            onRefresh: HoldRefresh,
            child: List(Tall(height), reverse, controller)));

        controller.JumpTo(start);
        FlingAndFinish("X", new Offset(0.0, dy), seconds: 2);
        Assert.Equal(shown, _tester.Any(Progress));
        if (shown)
        {
            Assert.True(_tester.GetCenter(Progress).Dy < 300.0);
        }
    }

    [Fact]
    public void JumpToDoesNotTriggerTheIndicator()
    {
        using var controller = new ScrollController(initialScrollOffset: 500.0);
        PumpHome(new RefreshIndicator(Refresh, List(
        [
            new SizedBox(height: 800.0, child: new Text("X")),
            new SizedBox(height: 800.0, child: new Text("Y")),
        ], controller: controller)));

        controller.JumpTo(0.0);
        PumpSeconds(2);
        Assert.False(_refreshCalled);
    }

    [Theory]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.Fuchsia, false)]
    [InlineData(TargetPlatform.Linux, false)]
    [InlineData(TargetPlatform.Windows, false)]
    public void AdaptiveUsesThePlatformIndicator(TargetPlatform platform, bool cupertino)
    {
        PumpHome(RefreshIndicator.Adaptive(Refresh, List(Letters())), new ThemeData(platform: platform));
        _tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        _tester.Pump();
        Assert.Equal(cupertino, _tester.Any(Find.ByType<CupertinoActivityIndicator>()));
        Assert.Equal(!cupertino, _tester.Any(Progress));
        if (!cupertino)
        {
            Assert.Equal("Refresh", _tester.GetSemantics(Progress).GetSemanticsData().Label);
        }
    }

    [Fact]
    public void ColorDefaultsToColorSchemePrimary()
    {
        var primary = new Color(0xFF4CAF50);
        PumpHome(
            new RefreshIndicator(
                triggerMode: RefreshIndicatorTriggerMode.Anywhere,
                onRefresh: HoldRefresh,
                child: List(Tall(800.0), reverse: true)),
            ThemeData.From(colorScheme: ColorScheme.Light().CopyWith(primary: primary)));
        _tester.Fling(Find.Text("X"), new Offset(0.0, 600.0), 1000.0);
        _tester.Pump();
        Assert.Equal(primary, Indicator().ValueColor!.Value);
    }

    [Fact]
    public void ColorCanBeUpdatedAtRuntime()
    {
        Color color = MaterialColors.Green;
        StateSetter setState = null!;
        PumpHome(new StatefulBuilder(builder: (_, setter) =>
        {
            setState = setter;
            return new RefreshIndicator(
                triggerMode: RefreshIndicatorTriggerMode.Anywhere,
                onRefresh: HoldRefresh,
                color: color,
                child: List(Tall(800.0), reverse: true));
        }));

        _tester.Fling(Find.Text("X"), new Offset(0.0, 600.0), 1000.0);
        _tester.Pump();
        Assert.Equal(MaterialColors.Green.Value, Indicator().ValueColor!.Value!.Value);

        setState(() => color = MaterialColors.Red);
        _tester.Pump();
        Assert.Equal(MaterialColors.Red.Value, Indicator().ValueColor!.Value!.Value);
    }

    [Fact]
    public void ReverseWithBouncingScrollPhysics()
    {
        PumpHome(new RefreshIndicator(Refresh, new ListView(
            reverse: true,
            physics: new BouncingScrollPhysics(),
            children: [.. Enumerable.Range(0, 4).Select(i =>
                new SizedBox(height: 200.0, child: new Text($"X - {i}")))])));

        // Scroll to top.
        _tester.Fling(Find.Text("X - 0"), new Offset(0.0, 800.0), 1000.0);
        _tester.PumpAndSettle();

        // Fling down to show refresh indicator.
        FlingAndFinish("X - 3", new Offset(0.0, 250.0));
        Assert.True(_refreshCalled);
    }

    [Theory]
    [InlineData(false)] // glow
    [InlineData(true)] // stretch
    public void DisallowsTheOverscrollIndicator(bool useMaterial3)
    {
        bool accepted = true;
        ScrollNotification? last = null;
        PumpHome(
            new RefreshIndicator(Refresh, new Builder(builder: context =>
                new NotificationListener<ScrollNotification>(
                    onNotification: notification =>
                    {
                        if (notification is OverscrollNotification && last is not OverscrollNotification)
                        {
                            var confirmation = new OverscrollIndicatorNotification(leading: true);
                            confirmation.Dispatch(context);
                            accepted = confirmation.Accepted;
                        }

                        last = notification;
                        return false;
                    },
                    child: List(Letters())))),
            new ThemeData(useMaterial3: useMaterial3));

        Assert.Equal(useMaterial3, _tester.Any(Find.ByType<StretchingOverscrollIndicator>()));
        Assert.Equal(!useMaterial3, _tester.Any(Find.ByType<GlowingOverscrollIndicator>()));

        FlingAndFinish("A", new Offset(0.0, 300.0));
        Assert.True(_refreshCalled);
        Assert.False(accepted);
    }

    [Fact]
    public void NoSpinnerReportsStatusChanges()
    {
        var statuses = new List<RefreshIndicatorStatus?>();
        PumpHome(RefreshIndicator.NoSpinner(
            onStatusChange: statuses.Add,
            onRefresh: Refresh,
            child: List(Letters())));

        FlingAndFinish("A", new Offset(0.0, 300.0));
        Assert.True(_refreshCalled);
        // Flutter reports neither `refresh` nor the return to null.
        Assert.Equal(
            [
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Snap,
                RefreshIndicatorStatus.Done,
            ],
            statuses);
        Assert.False(_tester.Any(Progress));
    }

    [Theory]
    [InlineData(0xFF000000)]
    [InlineData(0x8A000000)]
    [InlineData(0xFFFFFFFF)]
    [InlineData(0x8AFFFFFF)]
    [InlineData(0x00000000)]
    public void ValueColorFollowsTheAlphaOfTheColor(uint value)
    {
        var color = new Color(value);
        using var position = new AnimationController(vsync: new TestVSync());
        // Corresponds to SetupColorTween.
        Animation<Color?> expected = position.Drive(
            new ColorTween(begin: color.WithAlpha(0), end: color.WithAlpha(color.Alpha))
                .Chain(new CurveTween(curve: new Interval(0.0, 1.0 / 1.5))));
        PumpHome(new RefreshIndicator(Refresh, List([new Text("X")]), color: color));

        foreach (double dy in (double[])[50.0, 100.0, 150.0])
        {
            _tester.Fling(Find.Text("X"), new Offset(0.0, dy), 1.0);
            _tester.Pump();
            position.SetValue(dy / (600.0 * 0.25));
            Assert.Equal(expected.Value!.Alpha, Indicator().ValueColor!.Value!.Alpha);
            // Wait until the fling finishes before starting the next fling.
            _tester.PumpAndSettle();
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.0)]
    [InlineData(2.0)]
    public void PassesTheElevationThrough(double? elevation)
    {
        PumpHome(elevation is double value
            ? new RefreshIndicator(Refresh, List([new Text("X")]), elevation: value)
            : new RefreshIndicator(Refresh, List([new Text("X")])));
        _tester.Fling(Find.Text("X"), new Offset(0.0, 50.0), 1.0);
        _tester.Pump();
        Assert.Equal(elevation ?? 2.0, Indicator().Elevation);
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        PumpHome(new Center(child: SizedBox.Shrink(
            child: new RefreshIndicator(Refresh, List([new Text("X")])))));
        Assert.Equal(default, _tester.GetSize(Find.ByType<RefreshIndicator>()));
        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(_tester.GetCenter(Find.ByType<Center>()));
        gesture.MoveBy(new Offset(0.0, 20.0));
        _tester.Pump();
        gesture.Up();
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
    }

    // Not in upstream: `onRefresh().whenComplete` ends the indicator even when the refresh fails.
    [Fact]
    public void AFailedRefreshStillHidesTheIndicator()
    {
        PumpHome(new RefreshIndicator(
            () => Task.FromException(new InvalidOperationException("refresh failed")),
            List(SingleX())));
        Task shown = _tester.State<RefreshIndicatorState>().Show();
        _tester.Pump();
        PumpSeconds(3);
        Assert.True(shown.IsCompletedSuccessfully);
        Assert.False(_tester.Any(Progress));
    }
}
