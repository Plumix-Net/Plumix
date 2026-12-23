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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_simulation_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollSimulationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ClampingScrollSimulation reaches a smooth stop: velocity is continuous and goes to zero")]
    public void ClampingScrollSimulationReachesASmoothStopVelocityIsContinuousAndGoesToZero()
    {
        // Regression test for https://github.com/flutter/flutter/issues/113424
        const double initialVelocity = 8000.0;
        const double maxDeceleration = 5130.0;
        // -acceleration(initialVelocity), from formula below
        var simulation = new ClampingScrollSimulation(position: 0.0, velocity: initialVelocity);

        double time = 0.0;
        double velocity = simulation.DX(time);
        const double delta = (double)1 / 60;
        do
        {
            Assert.True(time < 3.0);
            time += delta;
            double nextVelocity = simulation.DX(time);
            Assert.True(Math.Abs((nextVelocity - velocity)) < delta * maxDeceleration);
            velocity = nextVelocity;
        }
        while (!simulation.IsDone(time));
        Assert.Equal(0.0, velocity, 1e-10);
    }

    [Fact(DisplayName = "ClampingScrollSimulation satisfies a physical acceleration formula")]
    public void ClampingScrollSimulationSatisfiesAPhysicalAccelerationFormula()
    {
        // Different regression test for https://github.com/flutter/flutter/issues/120338
        //
        // This one provides a formula for the particle's acceleration as a function
        // of its velocity, and checks that it behaves according to that formula.
        // The point isn't that it's this specific formula, but just that there's
        // some formula which depends only on velocity, not time, so that the
        // physical metaphor makes sense.
        // Copied from the implementation.
        double kDecelerationRate = Math.Log(0.78) / Math.Log(0.9);

        // Same as the referenceVelocity in _flingDuration.
        const double referenceVelocity = .015 * 9.80665 * 39.37 * 160.0 * 0.84 / 0.35;

        // The value of _duration when velocity == referenceVelocity.
        double referenceDuration = kDecelerationRate * 0.35;

        // The rate of deceleration when dx(time) == referenceVelocity.
        double referenceDeceleration = (kDecelerationRate - 1.0) * referenceVelocity / referenceDuration;

        double Acceleration(double velocity)
        {
            return -Math.Sign(velocity) * referenceDeceleration * Math.Pow(
                Math.Abs(velocity) / referenceVelocity,
                (kDecelerationRate - 2.0) / (kDecelerationRate - 1.0));
        }

        double Jerk(double velocity)
        {
            return referenceVelocity / referenceDuration / referenceDuration * (
                kDecelerationRate - 1.0) * (kDecelerationRate - 2.0) * Math.Pow(
                Math.Abs(velocity) / referenceVelocity,
                (kDecelerationRate - 3.0) / (kDecelerationRate - 1.0));
        }

        void CheckAcceleration(double position, double velocity)
        {
            var simulation = new ClampingScrollSimulation(position: position, velocity: velocity);
            double time = 0.0;
            const double delta = (double)1 / 60;
            for (; time < 2.0; time += delta)
            {
                double difference = simulation.DX(time + delta) - simulation.DX(time);
                double predictedDifference = delta * Acceleration(simulation.DX(time + delta / 2.0));
                double maxThirdDerivative = Jerk(simulation.DX(time + delta));
                Assert.True(
                    Math.Abs((difference - predictedDifference)) < maxThirdDerivative * Math.Pow(delta, 2) / 2.0);
            }
        }

        CheckAcceleration(51.0, 2866.91537);
        CheckAcceleration(584.0, 2617.294734);
        CheckAcceleration(345.0, 1982.785934);
        CheckAcceleration(0.0, 1831.366634);
        CheckAcceleration(-156.2, 1541.57665);
        CheckAcceleration(4.0, 1139.250439);
        CheckAcceleration(4534.0, 1073.553798);
        CheckAcceleration(75.0, 614.2093);
        CheckAcceleration(5469.0, 182.114534);
    }
}
