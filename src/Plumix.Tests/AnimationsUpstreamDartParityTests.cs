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

// Dart parity source: flutter/packages/flutter/test/animation/animations_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimationsUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SchedulerBinding.ResetForTests();
        SchedulerBinding.Instance.ResetEpoch();
    }

    [Fact(DisplayName = "ProxyAnimation set parent generates value changed")]
    public void ProxyAnimationSetParentGeneratesValueChanged()
    {
        SetUp();
        var controller = new AnimationController(vsync: new TestVSync());
        controller.SetValue(0.5);
        bool didReceiveCallback = false;
        var animation = new ProxyAnimation();
        animation.AddListener(() => didReceiveCallback = true);
        Assert.False(didReceiveCallback);
        animation.Parent = controller;
        Assert.True(didReceiveCallback);
        didReceiveCallback = false;
        Assert.False(didReceiveCallback);
        controller.SetValue(0.6);
        Assert.True(didReceiveCallback);
    }

    [Fact(DisplayName = "ReverseAnimation calls listeners")]
    public void ReverseAnimationCallsListeners()
    {
        SetUp();
        var controller = new AnimationController(vsync: new TestVSync());
        controller.SetValue(0.5);
        bool didReceiveCallback = false;
        void Listener()
        {
            didReceiveCallback = true;
        }

        var animation = new ReverseAnimation(controller);
        animation.AddListener(Listener);
        Assert.False(didReceiveCallback);
        controller.SetValue(0.6);
        Assert.True(didReceiveCallback);
        didReceiveCallback = false;
        animation.RemoveListener(Listener);
        Assert.False(didReceiveCallback);
        controller.SetValue(0.7);
        Assert.False(didReceiveCallback);
        DartMatchers.HasOneLineDescription(animation.ToString());
    }

    [Fact(DisplayName = "TrainHoppingAnimation")]
    public void TrainHoppingAnimationTest()
    {
        SetUp();
        var currentTrain = new AnimationController(vsync: new TestVSync());
        var nextTrain = new AnimationController(vsync: new TestVSync());
        currentTrain.SetValue(0.5);
        nextTrain.SetValue(0.75);
        bool didSwitchTrains = false;
        var animation = new TrainHoppingAnimation(
            currentTrain,
            nextTrain,
            onSwitchedTrain: () => didSwitchTrains = true);
        Assert.False(didSwitchTrains);
        Assert.Equal(0.5, animation.Value);
        DartMatchers.HasOneLineDescription(animation.ToString());
        nextTrain.SetValue(0.25);
        Assert.True(didSwitchTrains);
        Assert.Equal(0.25, animation.Value);
        DartMatchers.HasOneLineDescription(animation.ToString());
        Assert.Contains("no next", animation.ToString());
    }

    [DebugOnlyFact(DisplayName = "TrainHoppingAnimation dispatches memory events")]
    public void TrainHoppingAnimationDispatchesMemoryEvents()
    {
        SetUp();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<TrainHoppingAnimation>(() => new TrainHoppingAnimation(
                new AlwaysStoppedAnimation<double>(1.0),
                new AlwaysStoppedAnimation<double>(1.0)).Dispose()));
    }

    [Fact(DisplayName = "TrainHoppingAnimation notifies status listeners")]
    public void TrainHoppingAnimationNotifiesStatusListeners()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());

        var animation = new TrainHoppingAnimation(
            new Tween<double>(begin: 1.0, end: -1.0).Animate(controller),
            new Tween<double>(begin: -1.0, end: 1.0).Animate(controller));

        List<AnimationStatus> statusLog = [];
        animation.AddStatusListener(statusLog.Add);
        Assert.Empty(statusLog);

        controller.Forward();
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statusLog);
        statusLog.Clear();

        controller.Reverse();
        Assert.Equal((AnimationStatus[])[AnimationStatus.Dismissed], statusLog);
    }

    [DebugOnlyFact(DisplayName = "X dispatches memory events")]
    public void XDispatchesMemoryEvents()
    {
        SetUp();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<CurvedAnimation>(() => new CurvedAnimation(
                parent: new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync()),
                curve: Curves.Linear).Dispose()));
    }
}
