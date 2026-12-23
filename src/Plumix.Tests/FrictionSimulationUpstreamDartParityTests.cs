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

// Dart parity source: flutter/packages/flutter/test/physics/friction_simulation_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FrictionSimulationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Friction simulation positive velocity")]
    public void FrictionSimulationPositiveVelocity()
    {
        var friction = new FrictionSimulation(0.135, 100.0, 100.0);

        Assert.Equal(100.0, friction.X(0.0), 1e-10);
        Assert.Equal(100.0, friction.DX(0.0), 1e-10);

        Assert.Equal(110.0, friction.X(0.1), 1.0);
        Assert.Equal(131.0, friction.X(0.5), 1.0);
        Assert.Equal(149.0, friction.X(2.0), 1.0);

        Assert.Equal(149.0, friction.FinalX, 1.0);

        Assert.Equal(0.0, friction.TimeAtX(100.0));
        Assert.Equal(0.1, friction.TimeAtX(friction.X(0.1)), 1e-10);
        Assert.Equal(0.5, friction.TimeAtX(friction.X(0.5)), 1e-10);
        Assert.Equal(2.0, friction.TimeAtX(friction.X(2.0)), 1e-10);

        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(-1.0));
        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(200.0));
    }

    [Fact(DisplayName = "Friction simulation negative velocity")]
    public void FrictionSimulationNegativeVelocity()
    {
        var friction = new FrictionSimulation(0.135, 100.0, -100.0);

        Assert.Equal(100.0, friction.X(0.0), 1e-10);
        Assert.Equal(-100.0, friction.DX(0.0), 1e-10);

        Assert.Equal(91.0, friction.X(0.1), 1.0);
        Assert.Equal(68.0, friction.X(0.5), 1.0);
        Assert.Equal(51.0, friction.X(2.0), 1.0);

        Assert.Equal(50.0, friction.FinalX, 1.0);

        Assert.Equal(0.0, friction.TimeAtX(100.0));
        Assert.Equal(0.1, friction.TimeAtX(friction.X(0.1)), 1e-10);
        Assert.Equal(0.5, friction.TimeAtX(friction.X(0.5)), 1e-10);
        Assert.Equal(2.0, friction.TimeAtX(friction.X(2.0)), 1e-10);

        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(101.0));
        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(40.0));
    }

    [Fact(DisplayName = "Friction simulation constant deceleration")]
    public void FrictionSimulationConstantDeceleration()
    {
        var friction = new FrictionSimulation(0.135, 100.0, -100.0, constantDeceleration: 100.0);

        Assert.Equal(100.0, friction.X(0.0), 1e-10);
        Assert.Equal(-100.0, friction.DX(0.0), 1e-10);

        Assert.Equal(91.0, friction.X(0.1), 1.0);
        Assert.Equal(80.0, friction.X(0.5), 1.0);
        Assert.Equal(80.0, friction.X(2.0), 1.0);

        Assert.Equal(80.0, friction.FinalX, 1.0);

        Assert.Equal(0.0, friction.TimeAtX(100.0));
        Assert.Equal(0.1, friction.TimeAtX(friction.X(0.1)), 1e-10);
        Assert.Equal(0.2, friction.TimeAtX(friction.X(0.2)), 1e-10);
        Assert.Equal(0.3, friction.TimeAtX(friction.X(0.3)), 1e-10);

        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(101.0));
        Assert.Equal(double.PositiveInfinity, friction.TimeAtX(40.0));
    }
}
