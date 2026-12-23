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

// Dart parity source: flutter/packages/flutter/test/scheduler/ticker_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TickerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void SetAppLifeCycleState(AppLifecycleState state) =>
        SchedulerBinding.Instance.HandleAppLifecycleStateChanged(state);

    [DebugOnlyFact(DisplayName = "Ticker mute control test")]
    public void TickerMuteControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int tickCount = 0;
        void HandleTick(TimeSpan duration)
        {
            tickCount += 1;
        }

        var ticker = new Ticker(HandleTick);

        Assert.False(ticker.IsTicking);
        Assert.False(ticker.IsActive);

        ticker.Start();

        Assert.True(ticker.IsTicking);
        Assert.True(ticker.IsActive);
        Assert.Equal(0, tickCount);

        FlutterError? error = null;
        try
        {
            ticker.Start();
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.Equal(3, error!.Diagnostics.Count);
        Assert.IsAssignableFrom<DiagnosticsProperty<Ticker>>(error.Diagnostics[^1]);
        Assert.StartsWith(
            "FlutterError\n"
                + "   A ticker was started twice.\n"
                + "   A ticker that is already active cannot be started again without\n"
                + "   first stopping it.\n"
                + "   The affected ticker was:\n"
                + "     Ticker()\n",
            error.ToStringDeep());

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(1, tickCount);

        ticker.Muted = true;
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(1, tickCount);
        Assert.False(ticker.IsTicking);
        Assert.True(ticker.IsActive);

        ticker.Muted = false;
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(2, tickCount);
        Assert.True(ticker.IsTicking);
        Assert.True(ticker.IsActive);

        ticker.Muted = true;
        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(2, tickCount);
        Assert.False(ticker.IsTicking);
        Assert.True(ticker.IsActive);

        ticker.Stop();

        Assert.Equal(2, tickCount);
        Assert.False(ticker.IsTicking);
        Assert.False(ticker.IsActive);

        ticker.Muted = false;

        Assert.Equal(2, tickCount);
        Assert.False(ticker.IsTicking);
        Assert.False(ticker.IsActive);

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(2, tickCount);
        Assert.False(ticker.IsTicking);
        Assert.False(ticker.IsActive);
    }

    [DebugOnlyFact(DisplayName = "Ticker control test")]
    public void TickerControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Ticker ticker = null!;
        AddTearDown(() => ticker.Dispose());

        void TestFunction()
        {
            ticker = new Ticker(_ => { });
        }

        TestFunction();

        DartMatchers.HasOneLineDescription(ticker.ToString());
        Assert.Contains("TestFunction", ticker.ToString(debugIncludeStack: true));
    }

    [Fact(DisplayName = "Ticker can be sped up with time dilation")]
    public void TickerCanBeSpedUpWithTimeDilation()
    {
        using FrameworkDartTester tester = CreateTester();
        Scheduler.TimeDilation = 0.5;
        // Move twice as fast.
        TimeSpan lastDuration = default;
        void HandleTick(TimeSpan duration)
        {
            lastDuration = duration;
        }

        var ticker = new Ticker(HandleTick);
        ticker.Start();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(TimeSpan.FromMilliseconds(20), lastDuration);

        ticker.Dispose();

        Scheduler.TimeDilation = 1.0;
    }

    [Fact(DisplayName = "Ticker can be slowed down with time dilation")]
    public void TickerCanBeSlowedDownWithTimeDilation()
    {
        using FrameworkDartTester tester = CreateTester();
        Scheduler.TimeDilation = 2.0;
        // Move half as fast.
        TimeSpan lastDuration = default;
        void HandleTick(TimeSpan duration)
        {
            lastDuration = duration;
        }

        var ticker = new Ticker(HandleTick);
        ticker.Start();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(TimeSpan.FromMilliseconds(5), lastDuration);

        ticker.Dispose();

        Scheduler.TimeDilation = 1.0;
    }

    [Fact(DisplayName = "Ticker can be created before application unpauses")]
    public void TickerCanBeCreatedBeforeApplicationUnpauses()
    {
        using FrameworkDartTester tester = CreateTester();
        SetAppLifeCycleState(AppLifecycleState.Paused);

        int tickCount = 0;
        void HandleTick(TimeSpan duration)
        {
            tickCount += 1;
        }

        var ticker = new Ticker(HandleTick);
        ticker.Start();

        Assert.Equal(0, tickCount);
        Assert.False(ticker.IsTicking);

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(0, tickCount);
        Assert.False(ticker.IsTicking);

        SetAppLifeCycleState(AppLifecycleState.Resumed);

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(1, tickCount);
        Assert.True(ticker.IsTicking);

        ticker.Stop();
    }
}
