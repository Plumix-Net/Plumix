using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/physics/newton_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NewtonDartParityTests
{
    [Fact(DisplayName = "test_friction")]
    public void TestFriction()
    {
        var friction = new FrictionSimulation(0.3, 100.0, 400.0);

        friction.Tolerance = new Tolerance(velocity: 1.0);

        Assert.False(friction.IsDone(0.0));
        Assert.Equal(100.0, friction.X(0.0));
        Assert.Equal(400.0, friction.DX(0.0));

        Assert.True(friction.X(1.0) > 330.0 && friction.X(1.0) < 335.0);

        Assert.Equal(120.0, friction.DX(1.0));
        Assert.Equal(36.0, friction.DX(2.0));
        Assert.Equal(10.8, friction.DX(3.0), 1e-10);
        Assert.True(friction.DX(4.0) < 3.5);

        Assert.True(friction.IsDone(5.0));
        Assert.True(friction.X(5.0) > 431.0 && friction.X(5.0) < 432.0);
    }

    [Fact(DisplayName = "test_friction_through")]
    public void TestFrictionThrough()
    {
        // Use a normal FrictionSimulation to generate start and end
        // velocity and positions with drag = 0.025.
        double startPosition = 10.0;
        double startVelocity = 600.0;
        var f = new FrictionSimulation(0.025, startPosition, startVelocity);
        double endPosition = f.X(1.0);
        double endVelocity = f.DX(1.0);
        Assert.True(endPosition > startPosition);
        Assert.True(endVelocity < startVelocity);

        // Verify that the "through" FrictionSimulation ends up at
        // endPosition and endVelocity; implies that it computed the right
        // value for _drag.
        var friction = FrictionSimulation.Through(startPosition, endPosition, startVelocity, endVelocity);
        Assert.False(friction.IsDone(0.0));
        Assert.Equal(10.0, friction.X(0.0));
        Assert.Equal(600.0, friction.DX(0.0));

        Assert.True(friction.IsDone(1.0 + Constants.PrecisionErrorTolerance));
        Assert.Equal(endPosition, friction.X(1.0), 1e-10);
        Assert.Equal(endVelocity, friction.DX(1.0), 1e-10);

        // Same scenario as above except that the velocities are
        // negative.
        startPosition = 1000.0;
        startVelocity = -500.0;
        f = new FrictionSimulation(0.025, 1000.0, -500.0);
        endPosition = f.X(1.0);
        endVelocity = f.DX(1.0);
        Assert.True(endPosition < startPosition);
        Assert.True(endVelocity > startVelocity);

        friction = FrictionSimulation.Through(startPosition, endPosition, startVelocity, endVelocity);
        Assert.True(friction.IsDone(1.0 + Constants.PrecisionErrorTolerance));
        Assert.Equal(endPosition, friction.X(1.0), 1e-10);
        Assert.Equal(endVelocity, friction.DX(1.0), 1e-10);
    }

    [Fact(DisplayName = "BoundedFrictionSimulation control test")]
    public void BoundedFrictionSimulationControlTest()
    {
        var friction = new BoundedFrictionSimulation(0.3, 100.0, 400.0, 50.0, 150.0);

        friction.Tolerance = new Tolerance(velocity: 1.0);

        Assert.False(friction.IsDone(0.0));
        Assert.Equal(100.0, friction.X(0.0));
        Assert.Equal(400.0, friction.DX(0.0));

        Assert.Equal(150.0, friction.X(1.0));

        Assert.True(friction.IsDone(1.0));
    }

    [Fact(DisplayName = "test_gravity")]
    public void TestGravity()
    {
        var gravity = new GravitySimulation(200.0, 100.0, 600.0, 0.0);

        Assert.False(gravity.IsDone(0.0));
        Assert.Equal(100.0, gravity.X(0.0));
        Assert.Equal(0.0, gravity.DX(0.0));

        // Starts at 100
        Assert.Equal(106.25, gravity.X(0.25));
        Assert.Equal(125.0, gravity.X(0.50));
        Assert.Equal(156.25, gravity.X(0.75));
        Assert.Equal(200.0, gravity.X(1.00));
        Assert.Equal(256.25, gravity.X(1.25));
        Assert.Equal(325.0, gravity.X(1.50));
        Assert.Equal(406.25, gravity.X(1.75));

        // Starts at 0.0
        Assert.Equal(50.0, gravity.DX(0.25));
        Assert.Equal(100.0, gravity.DX(0.50));
        Assert.Equal(150.00, gravity.DX(0.75));
        Assert.Equal(200.0, gravity.DX(1.00));
        Assert.Equal(250.0, gravity.DX(1.25));
        Assert.Equal(300.0, gravity.DX(1.50));
        Assert.Equal(350.0, gravity.DX(1.75));

        Assert.True(gravity.IsDone(2.5));
        Assert.Equal(725.0, gravity.X(2.5));
        Assert.Equal(500.0, gravity.DX(2.5));
    }

    [Fact(DisplayName = "spring_types")]
    public void SpringTypes()
    {
        var crit = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0),
            0.0,
            300.0,
            0.0);
        Assert.Equal(SpringType.CriticallyDamped, crit.Type);

        crit = new SpringSimulation(SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0), 0.0, 300.0, 0.0);
        Assert.Equal(SpringType.CriticallyDamped, crit.Type);

        var under = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0, ratio: 0.75),
            0.0,
            300.0,
            0.0);
        Assert.Equal(SpringType.UnderDamped, under.Type);

        var over = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0, ratio: 1.25),
            0.0,
            300.0,
            0.0);
        Assert.Equal(SpringType.OverDamped, over.Type);

        // Just so we don't forget how to create a desc without the ratio.
        var other = new SpringSimulation(
            new SpringDescription(mass: 1.0, stiffness: 100.0, damping: 20.0),
            0.0,
            20.0,
            20.0);
        Assert.Equal(SpringType.CriticallyDamped, other.Type);
    }

    [Fact(DisplayName = "crit_spring")]
    public void CritSpring()
    {
        var crit = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0),
            0.0,
            500.0,
            0.0);

        crit.Tolerance = new Tolerance(distance: 0.01, velocity: 0.01);

        Assert.Equal(SpringType.CriticallyDamped, crit.Type);

        Assert.False(crit.IsDone(0.0));
        Assert.Equal(0.0, crit.X(0.0));
        Assert.Equal(0.0, crit.DX(0.0));

        Assert.Equal(356, (int)Math.Floor(crit.X(0.25)));
        Assert.Equal(479, (int)Math.Floor(crit.X(0.50)));
        Assert.Equal(497, (int)Math.Floor(crit.X(0.75)));

        Assert.Equal(1026, (int)Math.Floor(crit.DX(0.25)));
        Assert.Equal(168, (int)Math.Floor(crit.DX(0.50)));
        Assert.Equal(20, (int)Math.Floor(crit.DX(0.75)));

        Assert.True(crit.X(1.5) > 499.0 && crit.X(1.5) < 501.0);
        Assert.True(crit.DX(1.5) < 0.1);
        Assert.True(crit.IsDone(1.60));
    }

    [Fact(DisplayName = "overdamped_spring")]
    public void OverdampedSpring()
    {
        var over = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0, ratio: 1.25),
            0.0,
            500.0,
            0.0);

        over.Tolerance = new Tolerance(distance: 0.01, velocity: 0.01);

        Assert.Equal(SpringType.OverDamped, over.Type);

        Assert.False(over.IsDone(0.0));
        Assert.Equal(0.0, over.X(0.0));
        Assert.Equal(0.0, over.DX(0.0), 1e-10);

        Assert.Equal(445.0, (int)Math.Floor(over.X(0.5)));
        Assert.Equal(495.0, (int)Math.Floor(over.X(1.0)));
        Assert.Equal(499.0, (int)Math.Floor(over.X(1.5)));

        Assert.Equal(273.0, (int)Math.Floor(over.DX(0.5)));
        Assert.Equal(22.0, (int)Math.Floor(over.DX(1.0)));
        Assert.Equal(1.0, (int)Math.Floor(over.DX(1.5)));

        Assert.True(over.IsDone(3.0));
    }

    [Fact(DisplayName = "underdamped_spring")]
    public void UnderdampedSpring()
    {
        var under = new SpringSimulation(
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 100.0, ratio: 0.25),
            0.0,
            300.0,
            0.0);
        Assert.Equal(SpringType.UnderDamped, under.Type);

        Assert.False(under.IsDone(0.0));
        Assert.Equal(0.0, under.X(0.0), 1e-10);
        Assert.Equal(0.0, under.DX(0.0), 1e-10);

        // Overshot with negative velocity
        Assert.Equal(325, (int)Math.Floor(under.X(1.0)));
        Assert.Equal(-65, (int)Math.Floor(under.DX(1.0)));

        Assert.Equal(0.0, (int)Math.Floor(under.DX(6.0)));
        Assert.Equal(299, (int)Math.Floor(under.X(6.0)));

        Assert.True(under.IsDone(6.0));
    }

    [Fact(DisplayName = "test_kinetic_scroll")]
    public void TestKineticScroll()
    {
        var spring = SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 50.0, ratio: 0.5);

        var scroll = new BouncingScrollSimulation(
            position: 100.0,
            velocity: 800.0,
            leadingExtent: 0.0,
            trailingExtent: 300.0,
            spring: spring);
        scroll.Tolerance = new Tolerance(velocity: 0.5, distance: 0.1);
        Assert.False(scroll.IsDone(0.0));
        Assert.False(scroll.IsDone(0.5));
        // switch from friction to spring
        Assert.True(scroll.IsDone(3.5));

        var scroll2 = new BouncingScrollSimulation(
            position: 100.0,
            velocity: -800.0,
            leadingExtent: 0.0,
            trailingExtent: 300.0,
            spring: spring);
        scroll2.Tolerance = new Tolerance(velocity: 0.5, distance: 0.1);
        Assert.False(scroll2.IsDone(0.0));
        Assert.False(scroll2.IsDone(0.5));
        // switch from friction to spring
        Assert.True(scroll2.IsDone(3.5));
    }

    [Fact(DisplayName = "scroll_with_inf_edge_ends")]
    public void ScrollWithInfEdgeEnds()
    {
        var spring = SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 50.0, ratio: 0.5);

        var scroll = new BouncingScrollSimulation(
            position: 100.0,
            velocity: 400.0,
            leadingExtent: 0.0,
            trailingExtent: double.PositiveInfinity,
            spring: spring);
        scroll.Tolerance = new Tolerance(velocity: 1.0);

        Assert.False(scroll.IsDone(0.0));
        Assert.Equal(100.0, scroll.X(0.0));
        Assert.Equal(400.0, scroll.DX(0.0));

        Assert.Equal(272.0, scroll.X(1.0), 1.0);

        Assert.Equal(54.0, scroll.DX(1.0), 1.0);
        Assert.Equal(7.0, scroll.DX(2.0), 1.0);
        Assert.True(scroll.DX(3.0) < 1.0);

        Assert.True(scroll.IsDone(5.0));
        Assert.Equal(300.0, scroll.X(5.0), 1.0);
    }

    [Fact(DisplayName = "over/under scroll spring")]
    public void OverUnderScrollSpring()
    {
        var spring = SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 170.0, ratio: 1.1);
        var scroll = new BouncingScrollSimulation(
            position: 500.0,
            velocity: -7500.0,
            leadingExtent: 0.0,
            trailingExtent: 1000.0,
            spring: spring);
        scroll.Tolerance = new Tolerance(velocity: 45.0, distance: 1.5);

        Assert.False(scroll.IsDone(0.0));
        Assert.Equal(500.0, scroll.X(0.0), 1e-10);
        Assert.Equal(-7500.0, scroll.DX(0.0), 1e-10);

        // Expect to reach 0.0 at about t=.07 at which point the simulation will
        // switch from friction to the spring
        Assert.False(scroll.IsDone(0.065));
        Assert.Equal(42.0, scroll.X(0.065), 1.0);
        Assert.Equal(-6584.0, scroll.DX(0.065), 1.0);

        // We've overscrolled (0.1 > 0.07). Trigger the underscroll
        // simulation, and reverse direction
        Assert.False(scroll.IsDone(0.1));
        Assert.Equal(-123.0, scroll.X(0.1), 1.0);
        Assert.Equal(-2613.0, scroll.DX(0.1), 1.0);

        // Headed back towards 0.0 and slowing down.
        Assert.False(scroll.IsDone(0.5));
        Assert.Equal(-15.0, scroll.X(0.5), 1.0);
        Assert.Equal(124.0, scroll.DX(0.5), 1.0);

        // Now jump back to the beginning, because we can.
        Assert.False(scroll.IsDone(0.0));
        Assert.Equal(500.0, scroll.X(0.0), 1e-10);
        Assert.Equal(-7500.0, scroll.DX(0.0), 1e-10);

        Assert.True(scroll.IsDone(2.0));
        Assert.Equal(0.0, scroll.X(2.0));
        Assert.Equal(0.0, scroll.DX(2.0), 1.0);
    }
}
