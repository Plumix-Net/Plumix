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

// Dart parity source: flutter/packages/flutter/test/physics/to_string_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ToStringUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Simulation.toString")]
    public void SimulationToString()
    {
        Assert.Equal(
            "ClampedSimulation(simulation: TestSimulation, x: -1.0..2.0, dx: -3.0..4.0)",
            new ClampedSimulation(new TestSimulation(), xMin: -1.0, xMax: 2.0, dxMin: -3.0, dxMax: 4.0).ToString());
        Assert.Equal("TestSimulation", new TestSimulation().ToString());
        Assert.Equal(
            "GravitySimulation(g: 1.0, x₀: -2.0, dx₀: -4.0, xₘₐₓ: ±3.0)",
            new GravitySimulation(1.0, -2.0, 3.0, -4.0).ToString());
        Assert.Equal(
            "FrictionSimulation(cₓ: 1.0, x₀: -2.0, dx₀: 3.0)",
            new FrictionSimulation(1.0, -2.0, 3.0).ToString());
        Assert.Equal(
            "BoundedFrictionSimulation(cₓ: 1.0, x₀: -2.0, dx₀: 3.0, x: -4.0..5.0)",
            new BoundedFrictionSimulation(1.0, -2.0, 3.0, -4.0, 5.0).ToString());
        Assert.Equal(
            "SpringDescription(mass: 1.0, stiffness: -2.0, damping: 3.0)",
            new SpringDescription(mass: 1.0, stiffness: -2.0, damping: 3.0).ToString());
        Assert.Equal(
            "SpringDescription(mass: 1.0, stiffness: 9.0, damping: 6.0)",
            SpringDescription.WithDampingRatio(mass: 1.0, stiffness: 9.0).ToString());
        Assert.Equal(
            "SpringSimulation(end: 1.0, SpringType.overDamped)",
            new SpringSimulation(new SpringDescription(mass: 1.0, stiffness: 2.0, damping: 3.0), 0.0, 1.0, 2.0)
                .ToString());
    }

    private sealed class TestSimulation : Simulation
    {
        public override double X(double t) => 0.0;

        public override double DX(double t) => 0.0;

        public override bool IsDone(double t) => true;
    }
}
