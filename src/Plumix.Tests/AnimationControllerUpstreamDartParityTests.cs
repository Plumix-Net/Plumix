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

// Dart parity source: flutter/packages/flutter/test/animation/animation_controller_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimationControllerUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SchedulerBinding.ResetForTests();
        SchedulerBinding.Instance.ResetEpoch();
    }

    [DebugOnlyFact(DisplayName = "AnimationController dispatches memory events")]
    public void AnimationControllerDispatchesMemoryEvents()
    {
        SetUp();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<AnimationController>(() => new AnimationController(
                duration: TimeSpan.FromMilliseconds(100),
                vsync: new TestVSync()).Dispose()));
    }

    [Fact(DisplayName = "Can start the animation when resync() is called")]
    public void CanStartTheAnimationWhenResyncIsCalled()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());

        object? error = null;

        try
        {
            controller.Forward();
            controller.Resync(new TestVSync());
            // ignore: prefer_const_constructors, we want a unique object
            Tick(TimeSpan.FromSeconds(1));
        }
        catch (Exception e)
        {
            error = e;
        }

        Assert.Null(error);
        controller.Dispose();
    }

    [Fact(DisplayName = "Receives status callbacks for forward and reverse")]
    public void ReceivesStatusCallbacksForForwardAndReverse()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<double> valueLog = [];
        List<AnimationStatus> log = [];
        controller.AddStatusListener(log.Add);
        controller.AddListener(() => valueLog.Add(controller.Value));

        Assert.Equal((AnimationStatus[])[], log);
        Assert.Empty(valueLog);

        controller.Forward();

        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], log);
        Assert.Empty(valueLog);

        controller.Reverse();

        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Dismissed], log);
        Assert.Empty(valueLog);

        controller.Reverse();

        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Dismissed], log);
        Assert.Empty(valueLog);

        log.Clear();
        controller.Forward();

        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], log);
        Assert.Empty(valueLog);

        controller.Forward();

        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], log);
        Assert.Empty(valueLog);

        controller.Reverse();
        log.Clear();

        Tick(TimeSpan.FromSeconds(10));
        Assert.Equal((AnimationStatus[])[], log);
        Assert.Empty(valueLog);
        Tick(TimeSpan.FromSeconds(20));
        Assert.Equal((AnimationStatus[])[], log);
        Assert.Empty(valueLog);
        Tick(TimeSpan.FromSeconds(30));
        Assert.Equal((AnimationStatus[])[], log);
        Assert.Empty(valueLog);
        Tick(TimeSpan.FromSeconds(40));
        Assert.Equal((AnimationStatus[])[], log);
        Assert.Empty(valueLog);

        controller.Stop();
        controller.Dispose();
    }

    [Fact(DisplayName = "toggle() acts correctly based on the animation state")]
    public void ToggleActsCorrectlyBasedOnTheAnimationState()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            reverseDuration: TimeSpan.FromMilliseconds(100),
            vsync: new TestVSync());

        controller.Forward();
        Assert.Equal(AnimationStatus.Forward, controller.Status);
        Assert.True(controller.IsForwardOrCompleted);
        Tick(TimeSpan.FromMilliseconds(10));
        Tick(TimeSpan.FromMilliseconds(60));
        Assert.Equal(0.5, controller.Value, 1e-10);
        Assert.True(controller.IsForwardOrCompleted);
        controller.Toggle();
        Tick(TimeSpan.FromMilliseconds(10));
        Assert.Equal(AnimationStatus.Reverse, controller.Status);
        Assert.False(controller.IsForwardOrCompleted);
        Tick(TimeSpan.FromMilliseconds(110));
        Assert.Equal(0.0, controller.Value, 1e-10);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);
        Assert.False(controller.IsForwardOrCompleted);

        controller.Dispose();
    }

    [Fact(DisplayName = "Forward only from value")]
    public void ForwardOnlyFromValue()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<double> valueLog = [];
        List<AnimationStatus> statusLog = [];
        controller.AddStatusListener(statusLog.Add);
        controller.AddListener(() => valueLog.Add(controller.Value));

        controller.Forward(from: 0.2);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statusLog);
        Assert.Equal((double[])[0.2], valueLog);
        Assert.Equal(0.2, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "Can fling to upper and lower bounds")]
    public void CanFlingToUpperAndLowerBounds()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());

        controller.Fling();
        Tick(TimeSpan.FromSeconds(1));
        Tick(TimeSpan.FromSeconds(2));
        Assert.Equal(1.0, controller.Value);
        controller.Stop();

        var largeRangeController = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            lowerBound: -30.0,
            upperBound: 45.0,
            vsync: new TestVSync());

        largeRangeController.Fling();
        Tick(TimeSpan.FromSeconds(3));
        Tick(TimeSpan.FromSeconds(4));
        Assert.Equal(45.0, largeRangeController.Value);
        largeRangeController.Fling(velocity: -1.0);
        Tick(TimeSpan.FromSeconds(5));
        Tick(TimeSpan.FromSeconds(6));
        Assert.Equal(-30.0, largeRangeController.Value);
        largeRangeController.Stop();
        controller.Dispose();
        largeRangeController.Dispose();
    }

    [Fact(DisplayName = "Custom springDescription can be applied")]
    public void CustomSpringDescriptionCanBeApplied()
    {
        SetUp();
        var controller = new AnimationController(vsync: new TestVSync());
        var customSpringController = new AnimationController(vsync: new TestVSync());

        controller.Fling();
        // Will produce longer and smoother animation than the default.
        customSpringController.Fling(springDescription: SpringDescription.WithDampingRatio(
            mass: 0.01,
            stiffness: 10.0,
            ratio: 2.0));
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));

        Assert.True(customSpringController.Value < controller.Value);
        controller.Dispose();
        customSpringController.Dispose();
    }

    [Fact(DisplayName = "velocity test - linear")]
    public void VelocityTestLinear()
    {
        SetUp();
        var controller = new AnimationController(duration: TimeSpan.FromMilliseconds(1000), vsync: new TestVSync());

        // mid-flight
        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(500));
        Assert.InRange(controller.Velocity, 0.9, 1.1);

        // edges
        controller.Forward();
        Assert.InRange(controller.Velocity, 0.4, 0.6);
        Tick(TimeSpan.Zero);
        Assert.InRange(controller.Velocity, 0.4, 0.6);
        Tick(TimeSpan.FromMilliseconds(5));
        Assert.InRange(controller.Velocity, 0.9, 1.1);

        controller.Forward(from: 0.5);
        Assert.InRange(controller.Velocity, 0.4, 0.6);
        Tick(TimeSpan.Zero);
        Assert.InRange(controller.Velocity, 0.4, 0.6);
        Tick(TimeSpan.FromMilliseconds(5));
        Assert.InRange(controller.Velocity, 0.9, 1.1);

        // stopped
        controller.Forward(from: 1.0);
        Assert.Equal(0.0, controller.Velocity);
        Tick(TimeSpan.Zero);
        Assert.Equal(0.0, controller.Velocity);
        Tick(TimeSpan.FromMilliseconds(500));
        Assert.Equal(0.0, controller.Velocity);

        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(1000));
        Assert.Equal(0.0, controller.Velocity);

        controller.Stop();
        controller.Dispose();
    }

    [Fact(DisplayName = "Do not animate if already at target")]
    public void DoNotAnimateIfAlreadyAtTarget()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];

        var controller = new AnimationController(value: 0.5, vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.5, controller.Value);
        controller.AnimateTo(0.5, duration: TimeSpan.FromMilliseconds(100));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Completed], statusLog);
        Assert.Equal(0.5, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "Do not animate to upperBound if already at upperBound")]
    public void DoNotAnimateToUpperBoundIfAlreadyAtUpperBound()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];

        var controller = new AnimationController(value: 1.0, vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(1.0, controller.Value);
        controller.AnimateTo(1.0, duration: TimeSpan.FromMilliseconds(100));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Completed], statusLog);
        Assert.Equal(1.0, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "Do not animate to lowerBound if already at lowerBound")]
    public void DoNotAnimateToLowerBoundIfAlreadyAtLowerBound()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];

        var controller = new AnimationController(value: 0.0, vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.0, controller.Value);
        controller.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(100));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Completed], statusLog);
        Assert.Equal(0.0, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "Do not animate if already at target mid-flight (forward)")]
    public void DoNotAnimateIfAlreadyAtTargetMidFlightForward()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            value: 0.0,
            duration: TimeSpan.FromMilliseconds(1000),
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.0, controller.Value);

        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(500));
        Assert.InRange(controller.Value, 0.4, 0.6);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statusLog);

        double currentValue = controller.Value;
        controller.AnimateTo(currentValue, duration: TimeSpan.FromMilliseconds(100));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        Assert.Equal(currentValue, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "Do not animate if already at target mid-flight (reverse)")]
    public void DoNotAnimateIfAlreadyAtTargetMidFlightReverse()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            value: 1.0,
            duration: TimeSpan.FromMilliseconds(1000),
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(1.0, controller.Value);

        controller.Reverse();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(500));
        Assert.InRange(controller.Value, 0.4, 0.6);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse], statusLog);

        double currentValue = controller.Value;
        controller.AnimateTo(currentValue, duration: TimeSpan.FromMilliseconds(100));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse, AnimationStatus.Completed], statusLog);
        Assert.Equal(currentValue, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName = "resetting animation works at all phases")]
    public void ResettingAnimationWorksAtAllPhases()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);

        controller.Reset();

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);

        statusLog.Clear();
        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(AnimationStatus.Forward, controller.Status);
        controller.Reset();

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Dismissed], statusLog);

        controller.SetValue(1.0);
        statusLog.Clear();
        controller.Reverse();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(AnimationStatus.Reverse, controller.Status);
        controller.Reset();

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse, AnimationStatus.Dismissed], statusLog);

        statusLog.Clear();
        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(AnimationStatus.Completed, controller.Status);
        controller.Reset();

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);
        Assert.Equal(
            (AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed, AnimationStatus.Dismissed],
            statusLog);
        controller.Dispose();
    }

    [Fact(DisplayName = "animateTo sets correct status")]
    public void AnimateToSetsCorrectStatus()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);

        // Animate from 0.0 to 0.5
        controller.AnimateTo(0.5);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();

        // Animate from 0.5 to 1.0
        controller.AnimateTo(1.0);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();

        // Animate from 1.0 to 0.5
        controller.AnimateTo(0.5);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();

        // Animate from 0.5 to 1.0
        controller.AnimateTo(0.0);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.0, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();
        controller.Dispose();
    }

    [Fact(DisplayName = "after a reverse call animateTo sets correct status")]
    public void AfterAReverseCallAnimateToSetsCorrectStatus()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 1.0,
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(1.0, controller.Value);
        Assert.Equal(AnimationStatus.Completed, controller.Status);

        controller.Reverse();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.0, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse, AnimationStatus.Dismissed], statusLog);
        statusLog.Clear();

        controller.AnimateTo(0.5);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();
        controller.Dispose();
    }

    [Fact(DisplayName = "after a forward call animateTo sets correct status")]
    public void AfterAForwardCallAnimateToSetsCorrectStatus()
    {
        SetUp();
        List<AnimationStatus> statusLog = [];
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());
        controller.AddStatusListener(statusLog.Add);

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);

        controller.Forward();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();

        controller.AnimateTo(0.5);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, controller.Value);
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward, AnimationStatus.Completed], statusLog);
        statusLog.Clear();
        controller.Dispose();
    }

    [Fact(DisplayName =
        "calling repeat with reverse set to true makes the animation alternate between lowerBound and "
        + "upperBound values on each repeat")]
    public void CallingRepeatWithReverseSetToTrueMakesTheAnimationAlternateBetweenLowerBoundAndU()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);

        controller.Repeat(reverse: true);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(0.25, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(125));
        Assert.Equal(0.75, controller.Value);

        controller.Reset();
        controller.SetValue(1.0);
        Assert.Equal(1.0, controller.Value);

        controller.Repeat(reverse: true);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(0.75, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(125));
        Assert.Equal(0.25, controller.Value);

        controller.Reset();
        controller.SetValue(0.5);
        Assert.Equal(0.5, controller.Value);

        controller.Repeat(reverse: true);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(1.0, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.0, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName =
        "calling repeat with specified min and max values between 0 and 1 makes the animation alternate "
        + "between min and max values on each repeat")]
    public void CallingRepeatWithSpecifiedMinAndMaxValuesBetween0And1MakesTheAnimationAlternateB()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);

        controller.Repeat(reverse: true, min: 0.5, max: 1.0);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.75, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(100));
        Assert.Equal(1.00, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(200));
        Assert.Equal(0.5, controller.Value);

        controller.Reset();
        controller.SetValue(0.0);
        Assert.Equal(0.0, controller.Value);

        controller.Repeat(reverse: true, min: 1.0, max: 1.0);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(1.0, controller.Value);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(125));
        Assert.Equal(1.0, controller.Value);

        controller.Reset();
        controller.SetValue(0.2);
        Assert.Equal(0.2, controller.Value);

        controller.Repeat(reverse: true, min: 0.2, max: 0.6);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.4, controller.Value);
        controller.Dispose();
    }

    [Fact(DisplayName =
        "calling repeat with negative min value and positive max value makes the animation alternate "
        + "between min and max values on each repeat")]
    public void CallingRepeatWithNegativeMinValueAndPositiveMaxValueMakesTheAnimationAlternateBe()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 1.0,
            lowerBound: -1.0,
            upperBound: 3.0,
            vsync: new TestVSync());

        Assert.Equal(1.0, controller.Value);

        controller.Repeat(min: 1.0, max: 3.0);
        Tick(TimeSpan.Zero);
        Assert.Equal(1.0, controller.Value);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(2.0, controller.Value);

        controller.Reset();
        controller.SetValue(0.0);

        controller.Repeat(min: -1.0, max: 3.0);
        Tick(TimeSpan.Zero);
        Assert.Equal(0.0, controller.Value);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(1.0, controller.Value);
        controller.Dispose();
    }

    [DebugOnlyFact(DisplayName = "AnimationBehavior AnimationBehavior.normal runs at 20x speed when animatingTo")]
    public void AnimationBehaviorNormalRunsAt20xSpeedWhenAnimatingTo()
    {
        SetUp();
        SemanticsDebug.DebugSemanticsDisableAnimations = true;
        var controller = new AnimationController(vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);
        Assert.Equal(AnimationStatus.Dismissed, controller.Status);

        controller.AnimateTo(1.0, duration: TimeSpan.FromMilliseconds(100));
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMicroseconds(2500));

        Assert.Equal(0.5, controller.Value);
        Assert.Equal(AnimationStatus.Forward, controller.Status);

        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(5) + TimeSpan.FromMicroseconds(1000));

        Assert.Equal(1.0, controller.Value);
        Assert.Equal(AnimationStatus.Completed, controller.Status);
        SemanticsDebug.DebugSemanticsDisableAnimations = null;
        controller.Dispose();
    }

    [DebugOnlyFact(DisplayName = "AnimationController methods assert _ticker is not null")]
    public void AnimationControllerMethodsAssertTickerIsNotNull()
    {
        SetUp();
        var controller = new AnimationController(vsync: new TestVSync());

        controller.Dispose();

        Assert.ThrowsAny<AssertionError>(() => controller.AnimateBack(0.0));
        Assert.ThrowsAny<AssertionError>(() => controller.AnimateTo(0.0));
        Assert.ThrowsAny<AssertionError>(() => controller.AnimateWith(new GravitySimulation(0.0, 0.0, 0.0, 0.0)));
        Assert.ThrowsAny<AssertionError>(() => controller.Stop());
        Assert.ThrowsAny<AssertionError>(() => controller.Forward());
        Assert.ThrowsAny<AssertionError>(() => controller.Reverse());
    }

    [Fact(DisplayName = "Simulations run forward")]
    public void SimulationsRunForward()
    {
        SetUp();
        List<AnimationStatus> statuses = [];
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromSeconds(1));
        controller.AddStatusListener(status => statuses.Add(status));

        controller.AnimateWith(new TestSimulation());
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromSeconds(2));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statuses);
        controller.Dispose();
    }

    [Fact(DisplayName = "Simulations run forward even after a reverse run")]
    public void SimulationsRunForwardEvenAfterAReverseRun()
    {
        SetUp();
        List<AnimationStatus> statuses = [];
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromSeconds(1));
        controller.AddStatusListener(status => statuses.Add(status));
        controller.Reverse(from: 1.0);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromSeconds(2));
        Assert.Equal(
            (AnimationStatus[])[AnimationStatus.Completed, AnimationStatus.Reverse, AnimationStatus.Dismissed],
            statuses);
        statuses.Clear();

        controller.AnimateWith(new TestSimulation());
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromSeconds(2));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statuses);
        controller.Dispose();
    }

    [Fact(DisplayName = "Repeating animation with reverse: true report as forward and reverse")]
    public void RepeatingAnimationWithReverseTrueReportAsForwardAndReverse()
    {
        SetUp();
        List<AnimationStatus> statuses = [];
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromSeconds(1));
        controller.AddStatusListener(status => statuses.Add(status));

        controller.Repeat(reverse: true);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(999));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Forward], statuses);
        statuses.Clear();
        Tick(TimeSpan.FromSeconds(1));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse], statuses);
        controller.Dispose();
    }

    [Fact(DisplayName = "AnimateBack can runs successfully with just \"reverseDuration\" property set")]
    public void AnimateBackCanRunsSuccessfullyWithJustReverseDurationPropertySet()
    {
        SetUp();
        List<AnimationStatus> statuses = [];
        var controller = new AnimationController(reverseDuration: TimeSpan.FromSeconds(2), vsync: new TestVSync());
        controller.AddStatusListener(status => statuses.Add(status));

        controller.AnimateBack(0.8);

        Assert.Equal((AnimationStatus[])[AnimationStatus.Reverse], statuses);
        statuses.Clear();
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromSeconds(2));
        Assert.Equal((AnimationStatus[])[AnimationStatus.Dismissed], statuses);

        controller.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "count tests for repeated animation calling repeat by setting count as zero shall throw Assertion")]
    public void CallingRepeatBySettingCountAsZeroShallThrowAssertion()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);
        Assert.ThrowsAny<AssertionError>(() => controller.Repeat(reverse: true, count: 0));
    }

    [DebugOnlyFact(DisplayName =
        "count tests for repeated animation calling repeat by setting count as negative shall throw Assertion")]
    public void CallingRepeatBySettingCountAsNegativeShallThrowAssertion()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);
        Assert.ThrowsAny<AssertionError>(() => controller.Repeat(reverse: true, count: -1));
    }

    [Fact(DisplayName =
        "count tests for repeated animation calling repeat by setting count as valid with reverse as false, "
        + "shall run animation accordingly")]
    public void CallingRepeatBySettingCountAsValidWithReverseAsFalseShallRunAnimationAccordingly()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);
        controller.Repeat(count: 1);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(0.25, controller.Value);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, controller.Value);
        Tick(TimeSpan.FromMilliseconds(99));
        Assert.Equal(0.99, controller.Value);
        Tick(TimeSpan.FromMilliseconds(100));
        Assert.Equal(0.0, controller.Value);

        controller.Reset();

        Assert.Equal(0.0, controller.Value);
        controller.Repeat(count: 2);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(0.25, controller.Value);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, controller.Value);
        Tick(TimeSpan.FromMilliseconds(200));
        Assert.Equal(0.0, controller.Value);

        controller.Reset();
        controller.Dispose();
    }

    [Fact(DisplayName =
        "count tests for repeated animation calling repeat by setting count as valid with reverse as true, "
        + "shall run animation accordingly")]
    public void CallingRepeatBySettingCountAsValidWithReverseAsTrueShallRunAnimationAccordingly()
    {
        SetUp();
        var controller = new AnimationController(
            duration: TimeSpan.FromMilliseconds(100),
            value: 0.0,
            vsync: new TestVSync());

        Assert.Equal(0.0, controller.Value);
        controller.Repeat(reverse: true, count: 4);
        Tick(TimeSpan.Zero);
        Tick(TimeSpan.FromMilliseconds(25));
        Assert.Equal(0.25, controller.Value);
        Tick(TimeSpan.FromMilliseconds(50));
        Assert.Equal(0.5, controller.Value);
        Tick(TimeSpan.FromMilliseconds(99));
        Assert.Equal(0.99, controller.Value);
        Tick(TimeSpan.FromMilliseconds(100));
        Assert.Equal(1.0, controller.Value);
        Tick(TimeSpan.FromMilliseconds(60));
        Assert.Equal(0.6, controller.Value, 1);

        controller.Reset();
        controller.Dispose();
    }

    private sealed class TestSimulation : Simulation
    {
        public override double DX(double time) => time;

        public override bool IsDone(double time) => false;

        public override double X(double time) => time;
    }
}
