using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/physics/spring_simulation_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SpringSimulationDartParityTests
{
    [Fact(DisplayName = "When snapToEnd is set, value is exactly `end` after completion")]
    public void WhenSnapToEndIsSetValueIsExactlyEndAfterCompletion()
    {
        var description = SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 400.0);
        const double time = 0.4;

        var regularSimulation = new SpringSimulation(
            description,
            0.0,
            1.0,
            0.0,
            tolerance: new Tolerance(distance: 0.1, velocity: 0.1));
        Assert.True(regularSimulation.X(time) < 1);
        Assert.True(regularSimulation.DX(time) > 0);

        var snappingSimulation = new SpringSimulation(
            description,
            0.0,
            1.0,
            0.0,
            snapToEnd: true,
            tolerance: new Tolerance(distance: 0.1, velocity: 0.1));
        // Must be exactly equal
        Assert.Equal(1.0, snappingSimulation.X(time));
        Assert.Equal(0.0, snappingSimulation.DX(time));
    }

    [Fact(DisplayName = "SpringSimulation results are continuous near critical damping")]
    public void SpringSimulationResultsAreContinuousNearCriticalDamping()
    {
        // Regression test for https://github.com/flutter/flutter/issues/163858
        const double time = 0.4;
        const double stiffness = 0.4;
        const double mass = 0.4;
        var critical = new SpringSimulation(
            SpringDescription.WithDampingRatio(stiffness: stiffness, mass: mass),
            0.0,
            1.0,
            0.0);
        Assert.Equal(0.06155, critical.X(time), 0.01);
        Assert.Equal(0.2681, critical.DX(time), 0.01);

        var slightlyOver = new SpringSimulation(
            SpringDescription.WithDampingRatio(stiffness: stiffness, mass: mass, ratio: 1.0 + 1e-3),
            0.0,
            1.0,
            0.0);
        Assert.Equal(0.06155, slightlyOver.X(time), 0.01);
        Assert.Equal(0.2681, slightlyOver.DX(time), 0.01);

        var slightlyUnder = new SpringSimulation(
            SpringDescription.WithDampingRatio(stiffness: stiffness, mass: mass, ratio: 1.0 - 1e-3),
            0.0,
            1.0,
            0.0);
        Assert.Equal(0.06155, slightlyUnder.X(time), 0.01);
        Assert.Equal(0.2681, slightlyUnder.DX(time), 0.01);
    }

    [Fact(DisplayName = "SpringDescription.withDurationAndBounce creates spring with expected results")]
    public void CreatesSpringWithExpectedResults()
    {
        var spring = SpringDescription.WithDurationAndBounce(bounce: 0.3);

        Assert.Equal(1.0, spring.Mass);
        Assert.Equal(157.91, spring.Stiffness, 0.01);
        Assert.Equal(17.59, spring.Damping, 0.01);

        // Verify that getters recalculate correctly
        Assert.Equal(0.3, spring.Bounce, 0.0001);
        Assert.Equal(500, spring.Duration.TotalMilliseconds);
    }

    [Fact(DisplayName = "SpringDescription.withDurationAndBounce creates spring with negative bounce")]
    public void CreatesSpringWithNegativeBounce()
    {
        var spring = SpringDescription.WithDurationAndBounce(bounce: -0.3);

        Assert.Equal(1.0, spring.Mass);
        Assert.Equal(157.91, spring.Stiffness, 0.01);
        Assert.Equal(35.90, spring.Damping, 0.01);

        // Verify that getters recalculate correctly
        Assert.Equal(-0.3, spring.Bounce, 0.0001);
        Assert.Equal(500, spring.Duration.TotalMilliseconds);
    }

    [Fact(DisplayName = "SpringDescription.withDurationAndBounce get duration and bounce based on mass and stiffness")]
    public void GetDurationAndBounceBasedOnMassAndStiffness()
    {
        var spring = new SpringDescription(mass: 1.0, stiffness: 157.91, damping: 17.59);

        Assert.Equal(0.3, spring.Bounce, 0.001);
        Assert.Equal(500, spring.Duration.TotalMilliseconds);
    }

    [Fact(DisplayName = "SpringDescription.withDurationAndBounce custom duration")]
    public void CustomDuration()
    {
        var spring = SpringDescription.WithDurationAndBounce(duration: TimeSpan.FromMilliseconds(100));

        Assert.Equal(1.0, spring.Mass);
        Assert.Equal(3947.84, spring.Stiffness, 0.01);
        Assert.Equal(125.66, spring.Damping, 0.01);

        Assert.Equal(0.0, spring.Bounce, 0.001);
        Assert.Equal(100, spring.Duration.TotalMilliseconds);
    }

    [DebugOnlyFact(DisplayName = "SpringDescription.withDurationAndBounce duration <= 0 should fail")]
    public void Duration0ShouldFail()
    {
        Assert.ThrowsAny<AssertionError>(() => SpringDescription.WithDurationAndBounce(
            duration: TimeSpan.FromSeconds(-1),
            bounce: 0.3));

        Assert.ThrowsAny<AssertionError>(() => SpringDescription.WithDurationAndBounce(
            duration: TimeSpan.Zero,
            bounce: 0.3));
    }
}
