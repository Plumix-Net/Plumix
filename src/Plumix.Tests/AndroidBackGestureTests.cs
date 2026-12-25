using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

public sealed class AndroidBackGestureTests : IDisposable
{
    private const double Density = 2.625;
    private static readonly PredictiveBackEvent Event = new(0.1, SwipeEdge.Left, new Offset(40.0, 200.0));

    private readonly List<string> _log = [];
    private readonly Observer _observer;
    private readonly AndroidBackGesture _gesture = new();

    public AndroidBackGestureTests()
    {
        _observer = new Observer(_log);
        WidgetsBinding.Instance.AddObserver(_observer);
    }

    public void Dispose() => WidgetsBinding.Instance.RemoveObserver(_observer);

    [Fact]
    public void ASwipeTheSystemTookOverReachesTheFramework()
    {
        _gesture.TouchDown(10, 200, inGestureArea: true);
        _gesture.TouchCancelled();
        _gesture.Started(Event, time: 1000);
        _gesture.Progressed(Event);
        _gesture.Invoked(time: 1100);

        Assert.Equal(["start", "update", "commit"], _log);
    }

    [Fact]
    public void ABackWithoutAStartPopsTheRoute_NotTheLastGesturesObserver()
    {
        _gesture.Started(Event, time: 1000);
        _gesture.Progressed(Event);
        _gesture.Cancelled();
        _log.Clear();

        _gesture.Invoked(time: 2000);

        Assert.Equal(["pop"], _log);
    }

    [Fact]
    public void ABackFromATouchTheAppTookAsATapIsDropped()
    {
        Tap(fromX: 40, toX: 64, time: 1000);

        _gesture.Started(Event, time: 1010);
        _gesture.Progressed(Event);
        _gesture.Invoked(time: 1020);

        Assert.Empty(_log);
    }

    // Android 14 starts the gesture when the finger lands on the edge, tap or swipe.
    [Fact]
    public void AGestureStartedUnderATapNeverReachesTheFramework()
    {
        _gesture.TouchDown(40, 200, inGestureArea: true);
        _gesture.Started(Event, time: 990);
        _gesture.Progressed(Event);
        _gesture.TouchUp(40, 200, Density, time: 1000);
        _gesture.Progressed(Event);
        _gesture.Cancelled();
        _gesture.Cancelled();

        Assert.Empty(_log);
    }

    [Fact]
    public void AGestureStartedUnderATapIsNotCommittedEither()
    {
        _gesture.TouchDown(40, 200, inGestureArea: true);
        _gesture.Started(Event, time: 990);
        _gesture.TouchUp(64, 200, Density, time: 1000);
        _gesture.Invoked(time: 1010);

        Assert.Empty(_log);
    }

    [Fact]
    public void AGestureStartedUnderATouchReachesTheFrameworkOnceTheSystemTakesTheTouch()
    {
        _gesture.TouchDown(40, 200, inGestureArea: true);
        _gesture.Started(Event, time: 990);
        _gesture.Progressed(Event);
        Assert.Empty(_log);

        _gesture.TouchCancelled();
        _gesture.Progressed(Event);
        _gesture.Invoked(time: 1100);

        Assert.Equal(["start", "update", "commit"], _log);
    }

    [Fact]
    public void ASwipeTheAppSawToItsEndStillPops()
    {
        _gesture.TouchDown(40, 200, inGestureArea: true);
        _gesture.Started(Event, time: 990);
        _gesture.TouchUp(200, 200, Density, time: 1000);
        _gesture.Invoked(time: 1010);

        Assert.Equal(["pop"], _log);
    }

    [Fact]
    public void AndroidsSecondCancelAndLateProgressAreIgnored()
    {
        _gesture.Started(Event, time: 1000);
        _gesture.Progressed(Event);
        _gesture.Cancelled();
        _gesture.Progressed(Event);
        _gesture.Cancelled();

        Assert.Equal(["start", "update", "cancel"], _log);
    }

    [Theory]
    [InlineData(40, 200, true, 1010)] // Too far for a tap: the system claimed a real swipe late.
    [InlineData(40, 64, true, 2000)] // A later back.
    [InlineData(400, 410, false, 1010)] // A tap away from the edge, then the back key.
    public void OtherTouchesDoNotSwallowABack(double fromX, double toX, bool inGestureArea, long backTime)
    {
        Tap(fromX, toX, time: 1000, inGestureArea);

        _gesture.Invoked(backTime);

        Assert.Equal(["pop"], _log);
    }

    private void Tap(double fromX, double toX, long time, bool inGestureArea = true)
    {
        _gesture.TouchDown(fromX, 200, inGestureArea);
        _gesture.TouchUp(toX, 200, Density, time);
    }

    private sealed class Observer(List<string> log) : WidgetsBindingObserver
    {
        public Task<bool> DidPopRoute()
        {
            log.Add("pop");
            return Task.FromResult(true);
        }

        public bool HandleStartBackGesture(PredictiveBackEvent backEvent)
        {
            log.Add("start");
            return true;
        }

        public void HandleUpdateBackGestureProgress(PredictiveBackEvent backEvent) => log.Add("update");

        public void HandleCommitBackGesture() => log.Add("commit");

        public void HandleCancelBackGesture() => log.Add("cancel");
    }
}
