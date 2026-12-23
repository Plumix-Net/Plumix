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

// Dart parity source: flutter/packages/flutter/test/animation/animation_controller_listener_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimationControllerListenerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Disposing controller removes listeners to avoid memory leaks")]
    public void DisposingControllerRemovesListenersToAvoidMemoryLeaks()
    {
        var controller = new TestAnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        int statusListener = 0;
        int listener = 0;
        controller.AddListener(() => listener++);
        controller.AddStatusListener(_ => statusListener++);
        Assert.Equal(0, statusListener);
        Assert.Equal(0, listener);

        controller.PublicNotifyListeners();
        controller.PublicNotifyStatusListeners(AnimationStatus.Completed);
        Assert.Equal(1, statusListener);
        Assert.Equal(1, listener);

        controller.Dispose();
        controller.PublicNotifyListeners();
        controller.PublicNotifyStatusListeners(AnimationStatus.Completed);
        Assert.Equal(1, statusListener);
        Assert.Equal(1, listener);
    }

    private sealed class TestAnimationController : AnimationController
    {
        public TestAnimationController(ITickerProvider vsync, TimeSpan? duration = null) : base(duration: duration,
            vsync: vsync)
        {
        }

        public void PublicNotifyListeners()
        {
            base.NotifyListeners();
        }

        public void PublicNotifyStatusListeners(AnimationStatus status)
        {
            base.NotifyStatusListeners(status);
        }
    }
}
