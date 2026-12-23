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

// Dart parity source: flutter/packages/flutter/test/gestures/velocity_tracker_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class VelocityTrackerUpstreamDartParityTests : UpstreamDartTestBase
{
    private List<Offset> _expected =
    [
        new Offset(219.59280094228163, 1304.701682306001),
        new Offset(355.71046950050845, 967.2112857054104),
        new Offset(12.657970884022308, -36.90447839251946),
        new Offset(714.1399654786744, -2561.534447931869),
        new Offset(-19.668121066218564, -2910.105747052462),
        new Offset(646.8690114934209, 2976.977762577527),
        new Offset(396.6988447819592, 2106.225572911095),
        new Offset(298.31594440044495, -3660.8315955215294),
        new Offset(-1.7334232785165882, -3288.13174127454),
        new Offset(384.6361280392334, -2645.6612524779835),
        new Offset(176.37900397918557, 2711.2542876273264),
        new Offset(396.9328560260098, 4280.651578291764),
        new Offset(-71.51939428321249, 3716.7385187526947),
    ];

    [Fact(DisplayName = "Velocity tracker gives expected results")]
    public void VelocityTrackerGivesExpectedResults()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = /* ctor VelocityTracker.withKind */ new VelocityTracker(PointerDeviceKind.Touch);
        int i = 0;
        foreach (PointerEvent @event in VelocityTrackerData.VelocityEventData)
        {
            if (@event is PointerDownEvent || @event is PointerMoveEvent)
            {
                tracker.AddPosition(@event.TimeStamp, @event.Position);
            }
            if (@event is PointerUpEvent)
            {
                Assert.True(CheckVelocity(tracker.GetVelocity(), _expected[i]));
                i += 1;
            }
        }
    }

    [Fact(DisplayName = "Velocity control test")]
    public void VelocityControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var velocity1 = new Velocity(PixelsPerSecond: new Offset(7.0, 0.0));
        var velocity2 = new Velocity(PixelsPerSecond: new Offset(12.0, 0.0));
        Assert.Equal(new Velocity(PixelsPerSecond: new Offset(7.0, 0.0)), velocity1);
        Assert.NotEqual(velocity2, velocity1);
        Assert.Equal(new Velocity(PixelsPerSecond: new Offset(5.0, 0.0)), velocity2 - velocity1);
        Assert.Equal(new Offset(-7.0, 0.0), (-velocity1).PixelsPerSecond);
        Assert.Equal(new Velocity(PixelsPerSecond: new Offset(19.0, 0.0)), velocity1 + velocity2);
        Assert.NotEqual(velocity2.GetHashCode(), velocity1.GetHashCode());
        DartMatchers.HasOneLineDescription(velocity1.ToString());
    }

    [Fact(DisplayName = "Interrupted velocity estimation")]
    public void InterruptedVelocityEstimation()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/7510
        var tracker = /* ctor VelocityTracker.withKind */ new VelocityTracker(PointerDeviceKind.Touch);
        foreach (PointerEvent @event in VelocityTrackerData.InterruptedVelocityEventData)
        {
            if (@event is PointerDownEvent || @event is PointerMoveEvent)
            {
                tracker.AddPosition(@event.TimeStamp, @event.Position);
            }
            if (@event is PointerUpEvent)
            {
                Assert.True(CheckVelocity(tracker.GetVelocity(), new Offset(649.5, 3890.3)));
            }
        }
    }

    [Fact(DisplayName = "No data velocity estimation")]
    public void NoDataVelocityEstimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = /* ctor VelocityTracker.withKind */ new VelocityTracker(PointerDeviceKind.Touch);
        Assert.Equal(Velocity.Zero, tracker.GetVelocity());
    }

    [DebugOnlyFact(DisplayName = "FreeScrollStartVelocityTracker.getVelocity throws when no points")]
    public void FreeScrollStartVelocityTrackerGetVelocityThrowsWhenNoPoints()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new IOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        AssertionError? exception = null;
        try
        {
            tracker.GetVelocity();
        }
        catch (AssertionError e)
        {
            exception = e;
        }

        Assert.Contains("at least 1 point", exception?.ToString());
    }

    [DebugOnlyFact(DisplayName =
        "FreeScrollStartVelocityTracker.getVelocity throws when the new point precedes the previous point")]
    public void FreeScrollStartVelocityTrackerGetVelocityThrowsWhenTheNewPointPrecedesThePreviou()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new IOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        AssertionError? exception = null;

        tracker.AddPosition(TimeSpan.FromHours(1), Offset.Zero);
        try
        {
            tracker.GetVelocity();
            tracker.AddPosition(TimeSpan.FromSeconds(1), Offset.Zero);
        }
        catch (AssertionError e)
        {
            exception = e;
        }

        Assert.Contains("has a smaller timestamp", exception?.ToString());
    }

    [DebugOnlyFact(DisplayName = "Estimate does not throw when there are more than 1 point")]
    public void EstimateDoesNotThrowWhenThereAreMoreThan1Point()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new IOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        Offset position = Offset.Zero;
        TimeSpan time = TimeSpan.Zero;
        var positionDelta = new Offset(0.0, -1.0);
        var durationDelta = TimeSpan.FromSeconds(1);
        AssertionError? exception = null;

        for (int i = 0; i < 5; i += 1)
        {
            position += positionDelta;
            time += durationDelta;
            tracker.AddPosition(time, position);

            try
            {
                tracker.GetVelocity();
            }
            catch (AssertionError e)
            {
                exception = e;
            }
            Assert.Null(exception);
        }
    }

    [Fact(DisplayName = "Makes consistent velocity estimates with consistent velocity")]
    public void MakesConsistentVelocityEstimatesWithConsistentVelocity()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new IOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        Offset position = Offset.Zero;
        TimeSpan time = TimeSpan.Zero;
        var positionDelta = new Offset(0.0, -1.0);
        var durationDelta = TimeSpan.FromSeconds(1);

        for (int i = 0; i < 10; i += 1)
        {
            position += positionDelta;
            time += durationDelta;
            tracker.AddPosition(time, position);

            if (i >= 3)
            {
                Assert.Equal(positionDelta, tracker.GetVelocity().PixelsPerSecond);
            }
        }
    }

    [Fact(DisplayName = "Assume zero velocity when there are no recent samples - base VelocityTracker")]
    public void AssumeZeroVelocityWhenThereAreNoRecentSamplesBaseVelocityTracker()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = /* ctor VelocityTracker.withKind */ new VelocityTracker(PointerDeviceKind.Touch);
        Offset position = Offset.Zero;
        TimeSpan time = TimeSpan.Zero;
        var positionDelta = new Offset(0.0, -1.0);
        var durationDelta = TimeSpan.FromSeconds(1);

        for (int i = 0; i < 10; i += 1)
        {
            position += positionDelta;
            time += durationDelta;
            tracker.AddPosition(time, position);
        }
        tester.PumpAndSettle();

        Assert.Equal(Offset.Zero, tracker.GetVelocity().PixelsPerSecond);
    }

    [Fact(DisplayName = "Assume zero velocity when there are no recent samples - IOS")]
    public void AssumeZeroVelocityWhenThereAreNoRecentSamplesIOS()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new IOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        Offset position = Offset.Zero;
        TimeSpan time = TimeSpan.Zero;
        var positionDelta = new Offset(0.0, -1.0);
        var durationDelta = TimeSpan.FromSeconds(1);

        for (int i = 0; i < 10; i += 1)
        {
            position += positionDelta;
            time += durationDelta;
            tracker.AddPosition(time, position);
        }
        tester.PumpAndSettle();

        Assert.Equal(Offset.Zero, tracker.GetVelocity().PixelsPerSecond);
    }

    [Fact(DisplayName = "Assume zero velocity when there are no recent samples - MacOS")]
    public void AssumeZeroVelocityWhenThereAreNoRecentSamplesMacOS()
    {
        using FrameworkDartTester tester = CreateTester();
        var tracker = new MacOSScrollViewFlingVelocityTracker(PointerDeviceKind.Touch);
        Offset position = Offset.Zero;
        TimeSpan time = TimeSpan.Zero;
        var positionDelta = new Offset(0.0, -1.0);
        var durationDelta = TimeSpan.FromSeconds(1);

        for (int i = 0; i < 10; i += 1)
        {
            position += positionDelta;
            time += durationDelta;
            tracker.AddPosition(time, position);
        }
        tester.PumpAndSettle();

        Assert.Equal(Offset.Zero, tracker.GetVelocity().PixelsPerSecond);
    }

    private static bool WithinTolerance(double actual, double expected)
    {
        const double kTolerance = 0.001;
        // Within .1% of expected value
        double diff = (actual - expected) / expected;
        return Math.Abs(diff) < kTolerance;
    }

    private static bool CheckVelocity(Velocity actual, Offset expected)
    {
        return WithinTolerance(actual.PixelsPerSecond.Dx, expected.Dx)
            && WithinTolerance(actual.PixelsPerSecond.Dy, expected.Dy);
    }
}
