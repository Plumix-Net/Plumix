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

// Dart parity source: flutter/packages/flutter/test/scheduler/animation_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SchedulerAnimationUpstreamDartParityTests : UpstreamDartTestBase
{
    private static SchedulerBinding _scheduler => SchedulerBinding.Instance;

    // Dart starts the file with a binding of its own.
    public SchedulerAnimationUpstreamDartParityTests() => SchedulerBinding.ResetForTests();

    [Fact(DisplayName = "Check for a time dilation being in effect")]
    public void CheckForATimeDilationBeingInEffect()
    {
        Assert.Equal(1.0, Scheduler.TimeDilation);
    }

    [Fact(DisplayName = "Can cancel queued callback")]
    public void CanCancelQueuedCallback()
    {
        int secondId = default;

        bool firstCallbackRan = false;
        bool secondCallbackRan = false;

        void FirstCallback(TimeSpan timeStamp)
        {
            Assert.False(firstCallbackRan);
            Assert.False(secondCallbackRan);
            Assert.Equal(0, timeStamp.TotalMilliseconds);
            firstCallbackRan = true;
            _scheduler.CancelFrameCallbackWithId(secondId);
        }

        void SecondCallback(TimeSpan timeStamp)
        {
            Assert.True(firstCallbackRan);
            Assert.False(secondCallbackRan);
            Assert.Equal(0, timeStamp.TotalMilliseconds);
            secondCallbackRan = true;
        }

        _scheduler.ScheduleFrameCallback(FirstCallback);
        secondId = _scheduler.ScheduleFrameCallback(SecondCallback);

        Tick(TimeSpan.FromMilliseconds(16));

        Assert.True(firstCallbackRan);
        Assert.False(secondCallbackRan);

        firstCallbackRan = false;
        secondCallbackRan = false;

        Tick(TimeSpan.FromMilliseconds(32));

        Assert.False(firstCallbackRan);
        Assert.False(secondCallbackRan);
    }
}
