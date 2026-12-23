using Plumix.Foundation;
using Plumix.Material;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.Widgets;
using Xunit;
using Xunit.Sdk;

namespace Plumix.Tests;

// C#-only: checks that a ticker one test leaves running cannot fail another one (IsolatedTestFramework and
// the end-of-test invariant of FrameworkDartTester).
public sealed class TestIsolationTests
{
    /// <summary>Every case leaks an activity, so whichever runs later sees what an earlier one left.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void ALeakedScrollActivityDoesNotReachTheNextTest(int run)
    {
        Assert.True(run > 0);
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        LeakBallisticCarouselPosition();
        Assert.Equal(1, SchedulerBinding.Instance.TransientCallbackCount);
    }

    [DebugOnlyFact]
    public void ATesterFailsTheTestThatLeavesAnAnimationRunning()
    {
        FrameworkDartTester tester = new();
        LeakBallisticCarouselPosition();

        XunitException failure = Assert.ThrowsAny<XunitException>(tester.Dispose);
        Assert.Contains("An animation is still running even after", failure.Message);
    }

    /// <summary>
    /// The clock of a leaked spring used to run minutes backwards when the next test pumped real time: the
    /// spring evaluated to NaN and the scroll position blamed the physics for an invalid overscroll.
    /// </summary>
    [DebugOnlyFact]
    public void ATickerWhoseClockRunsBackwardsIsReportedByItsController()
    {
        SchedulerBinding binding = SchedulerBinding.Instance;
        List<object> errors = [];
        FlutterExceptionHandler? previousOnError = FlutterError.OnError;
        FlutterError.OnError = details => errors.Add(details.Exception);
        CarouselScrollPosition position = LeakBallisticCarouselPosition();
        try
        {
            TimeSpan now = binding.CurrentSystemFrameTimeStamp;
            binding.HandleFrame(now + TimeSpan.FromMinutes(10));
            Assert.Empty(errors);

            binding.HandleFrame(now);
            AssertionError error = Assert.IsType<AssertionError>(Assert.Single(errors));
            Assert.DoesNotContain("overscroll", error.ToString());
            Assert.Equal(100.0, position.Pixels);
        }
        finally
        {
            position.Dispose();
            FlutterError.OnError = previousOnError;
        }
    }

    /// <summary>
    /// The raw stamp comes from a clock with 100 ns ticks. Repeating it through seconds used to round it to
    /// a microsecond below the one already delivered, so a priming pump moved a running ticker backwards.
    /// </summary>
    [Fact]
    public void RepeatingAFrameTimeStampNeverMovesTimeBackwards()
    {
        SchedulerBinding binding = SchedulerBinding.Instance;
        TimeSpan first = TimeSpan.FromMicroseconds(Math.Ceiling(binding.CurrentSystemFrameTimeStamp.TotalMicroseconds));
        binding.ResetEpoch();
        List<TimeSpan> elapsed = [];
        using Ticker ticker = new(elapsed.Add);
        ticker.Start();
        binding.HandleFrame(first + TimeSpan.FromTicks(4));
        binding.HandleFrame(first + TimeSpan.FromTicks(1_000_004));

        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(AnimationPump.CurrentSeconds));

        Assert.Equal(3, elapsed.Count);
        Assert.Equal(TimeSpan.Zero, elapsed[0]);
        Assert.Equal(TimeSpan.FromMilliseconds(100), elapsed[1]);
        Assert.Equal(elapsed[1], elapsed[2]);
    }

    private static CarouselScrollPosition LeakBallisticCarouselPosition()
    {
        CarouselScrollPosition position = new(
            context: new TestScrollContext(),
            initialItem: 0,
            itemExtent: 300,
            physics: new CarouselScrollPhysics());
        position.ApplyViewportDimension(800);
        position.ApplyContentDimensions(0, 1200);
        position.JumpTo(100);
        return position;
    }
}
