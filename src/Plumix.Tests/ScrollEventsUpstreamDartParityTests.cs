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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_events_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollEventsUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TaskCompletionSource<object?> AnimateTo(
        FrameworkDartTester tester,
        double newScrollOffset,
        TimeSpan duration)
    {
        var completer = new TaskCompletionSource<object?>();
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.AnimateTo(newScrollOffset, duration: duration, curve: Curves.Linear)
            .WhenComplete(() => completer.SetResult(null));
        return completer;
    }

    private static void JumpTo(FrameworkDartTester tester, double newScrollOffset)
    {
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(newScrollOffset);
    }

    [Fact(DisplayName = "Scroll event drag")]
    public void ScrollEventDrag()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        TestGesture gesture = tester.StartGesture(new Offset(100.0, 100.0), kind: PointerDeviceKind.Touch);
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal((string[])["scroll-start"], log);
        gesture.MoveBy(new Offset(-10.0, -10.0));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        gesture.Up();
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-end"], log);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-end"], log);
    }

    [Fact(DisplayName = "Scroll animateTo")]
    public void ScrollAnimateTo()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        TaskCompletionSource<object?> completer = AnimateTo(tester, 100.0, duration: TimeSpan.FromSeconds(1));
        Assert.False(completer.Task.IsCompleted);
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        tester.Pump(TimeSpan.FromMilliseconds(1500));
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-update", "scroll-end"], log);
        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Scroll jumpTo")]
    public void ScrollJumpTo()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        JumpTo(tester, 100.0);
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-end"], log);
        tester.Pump();
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-end"], log);
    }

    [Fact(DisplayName = "Scroll jumpTo during animation")]
    public void ScrollJumpToDuringAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        TaskCompletionSource<object?> completer = AnimateTo(tester, 100.0, duration: TimeSpan.FromSeconds(1));
        Assert.False(completer.Task.IsCompleted);
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        Assert.False(completer.Task.IsCompleted);

        JumpTo(tester, 100.0);
        Assert.False(completer.Task.IsCompleted);
        Assert.Equal(
            (string[])["scroll-start", "scroll-update", "scroll-end", "scroll-start", "scroll-update", "scroll-end"],
            log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(
            (string[])["scroll-start", "scroll-update", "scroll-end", "scroll-start", "scroll-update", "scroll-end"],
            log);
        Assert.True(completer.Task.IsCompleted);
        tester.Pump(TimeSpan.FromMilliseconds(1500));
        Assert.Equal(
            (string[])["scroll-start", "scroll-update", "scroll-end", "scroll-start", "scroll-update", "scroll-end"],
            log);
        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "Scroll scrollTo during animation")]
    public void ScrollScrollToDuringAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        TaskCompletionSource<object?> completer = AnimateTo(tester, 100.0, duration: TimeSpan.FromSeconds(1));
        Assert.False(completer.Task.IsCompleted);
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        Assert.False(completer.Task.IsCompleted);

        completer = AnimateTo(tester, 100.0, duration: TimeSpan.FromSeconds(1));
        Assert.False(completer.Task.IsCompleted);
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal((string[])["scroll-start", "scroll-update"], log);
        tester.Pump(TimeSpan.FromMilliseconds(1500));
        Assert.Equal((string[])["scroll-start", "scroll-update", "scroll-update", "scroll-end"], log);
        Assert.True(completer.Task.IsCompleted);
    }

    [Fact(DisplayName = "fling, fling generates two start/end pairs")]
    public void FlingFlingGeneratesTwoStartEndPairs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        // The ideal behavior here would be a single start/end pair, but for
        // simplicity of implementation we compromise here and accept two. Should
        // you find a way to make this work with just one without complicating the
        // API, feel free to change the expectation here.
        Assert.Equal((string[])[], log);
        tester.FlingFrom(new Offset(100.0, 100.0), new Offset(-50.0, -50.0), 500.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start"], log);
        tester.FlingFrom(new Offset(100.0, 100.0), new Offset(-50.0, -50.0), 500.0);
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start", "scroll-end", "scroll-start"], log);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start", "scroll-end", "scroll-start", "scroll-end"], log);
    }

    [Fact(DisplayName = "fling, pause, fling generates two start/end pairs")]
    public void FlingPauseFlingGeneratesTwoStartEndPairs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        tester.FlingFrom(new Offset(100.0, 100.0), new Offset(-50.0, -50.0), 500.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start"], log);
        tester.Pump(TimeSpan.FromMinutes(1));
        tester.FlingFrom(new Offset(100.0, 100.0), new Offset(-50.0, -50.0), 500.0);
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start", "scroll-end", "scroll-start"], log);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal((string[])["scroll-start", "scroll-end", "scroll-start", "scroll-end"], log);
    }

    [Fact(DisplayName = "fling up ends")]
    public void FlingUpEnds()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(BuildScroller(log: log));

        Assert.Equal((string[])[], log);
        tester.FlingFrom(new Offset(100.0, 100.0), new Offset(50.0, 50.0), 500.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal("scroll-start", log[0]);
        Assert.Equal("scroll-end", log[^1]);
        log.RemoveAll(value => value == "scroll-update");
        Assert.Equal(2, log.Count);
        Assert.Equal(0.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);
    }

    private static Widget BuildScroller(List<string> log)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    log.Add("scroll-start");
                }
                else if (notification is ScrollUpdateNotification)
                {
                    log.Add("scroll-update");
                }
                else if (notification is ScrollEndNotification)
                {
                    log.Add("scroll-end");
                }
                return false;
            },
            child: new SingleChildScrollView(child: new SizedBox(width: 1000.0, height: 1000.0)));
    }
}
