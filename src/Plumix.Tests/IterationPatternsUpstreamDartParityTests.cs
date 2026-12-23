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

// Dart parity source: flutter/packages/flutter/test/animation/iteration_patterns_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IterationPatternsUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SchedulerBinding.ResetForTests();
        SchedulerBinding.Instance.ResetEpoch();
    }

    [Fact(DisplayName = "AnimationController with mutating listener")]
    public void AnimationControllerWithMutatingListener()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<string> log = [];

        void Listener1()
        {
            log.Add("listener1");
        }

        void Listener3()
        {
            log.Add("listener3");
        }

        void Listener4()
        {
            log.Add("listener4");
        }

        void Listener2()
        {
            log.Add("listener2");
            controller.RemoveListener(Listener1);
            controller.RemoveListener(Listener3);
            controller.AddListener(Listener4);
        }

        controller.AddListener(Listener1);
        controller.AddListener(Listener2);
        controller.AddListener(Listener3);
        controller.SetValue(0.2);
        Assert.Equal((string[])["listener1", "listener2"], log);
        log.Clear();

        controller.SetValue(0.3);
        Assert.Equal((string[])["listener2", "listener4"], log);
        log.Clear();

        controller.SetValue(0.4);
        Assert.Equal((string[])["listener2", "listener4"], log);
        log.Clear();
    }

    [Fact(DisplayName = "AnimationController with mutating status listener")]
    public void AnimationControllerWithMutatingStatusListener()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<string> log = [];

        void Listener1(AnimationStatus status)
        {
            log.Add("listener1");
        }

        void Listener3(AnimationStatus status)
        {
            log.Add("listener3");
        }

        void Listener4(AnimationStatus status)
        {
            log.Add("listener4");
        }

        void Listener2(AnimationStatus status)
        {
            log.Add("listener2");
            controller.RemoveStatusListener(Listener1);
            controller.RemoveStatusListener(Listener3);
            controller.AddStatusListener(Listener4);
        }

        controller.AddStatusListener(Listener1);
        controller.AddStatusListener(Listener2);
        controller.AddStatusListener(Listener3);
        controller.Forward();
        Assert.Equal((string[])["listener1", "listener2"], log);
        log.Clear();

        controller.Reverse();
        Assert.Equal((string[])["listener2", "listener4"], log);
        log.Clear();

        controller.Forward();
        Assert.Equal((string[])["listener2", "listener4", "listener4"], log);
        log.Clear();

        controller.Dispose();
    }

    [DebugOnlyFact(DisplayName = "AnimationController with throwing listener")]
    public void AnimationControllerWithThrowingListener()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<string> log = [];

        void Listener1()
        {
            log.Add("listener1");
        }

        void BadListener()
        {
            log.Add("badListener");
            throw new ArgumentException();
        }

        void Listener2()
        {
            log.Add("listener2");
        }

        controller.AddListener(Listener1);
        controller.AddListener(BadListener);
        controller.AddListener(Listener2);
        controller.SetValue(0.2);
        Assert.Equal((string[])["listener1", "badListener", "listener2"], log);
        Assert.IsAssignableFrom<ArgumentException>(tester.TakeException());
        log.Clear();
    }

    [DebugOnlyFact(DisplayName = "AnimationController with throwing status listener")]
    public void AnimationControllerWithThrowingStatusListener()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<string> log = [];

        void Listener1(AnimationStatus status)
        {
            log.Add("listener1");
        }

        void BadListener(AnimationStatus status)
        {
            log.Add("badListener");
            throw new ArgumentException();
        }

        void Listener2(AnimationStatus status)
        {
            log.Add("listener2");
        }

        controller.AddStatusListener(Listener1);
        controller.AddStatusListener(BadListener);
        controller.AddStatusListener(Listener2);
        controller.Forward();
        Assert.Equal((string[])["listener1", "badListener", "listener2"], log);
        Assert.IsAssignableFrom<ArgumentException>(tester.TakeException());
        log.Clear();
        controller.Dispose();
    }
}
