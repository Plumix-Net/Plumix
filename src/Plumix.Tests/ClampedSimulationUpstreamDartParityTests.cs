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

// Dart parity source: flutter/packages/flutter/test/physics/clamped_simulation_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ClampedSimulationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Clamped simulation 1")]
    public void ClampedSimulation1()
    {
        var gravity = new GravitySimulation(9.81, 10.0, 0.0, 0.0);
        var clamped = new ClampedSimulation(gravity, xMin: 20.0, xMax: 100.0, dxMin: 7.0, dxMax: 11.0);

        Assert.Equal(20.0, clamped.X(0.0));
        Assert.Equal(7.0, clamped.DX(0.0));

        Assert.Equal(100.0, clamped.X(100.0));
        Assert.Equal(11.0, clamped.DX(100.0));
    }

    [Fact(DisplayName = "Clamped simulation 2")]
    public void ClampedSimulation2()
    {
        var gravity = new GravitySimulation(-10.0, 0.0, 6.0, 10.0);
        var clamped = new ClampedSimulation(gravity, xMin: 0.0, xMax: 2.5, dxMin: -1.0, dxMax: 1.0);

        Assert.Equal(0.0, clamped.X(0.0));
        Assert.Equal(1.0, clamped.DX(0.0));
        Assert.False(clamped.IsDone(0.0));

        Assert.Equal(2.5, clamped.X(1.0));
        Assert.Equal(0.0, clamped.DX(1.0));
        Assert.False(clamped.IsDone(0.2));

        Assert.Equal(0.0, clamped.X(2.0));
        Assert.Equal(-1.0, clamped.DX(2.0));
        Assert.False(clamped.IsDone(2.0));

        Assert.Equal(0.0, clamped.X(3.0));
        Assert.Equal(-1.0, clamped.DX(3.0));
        Assert.True(clamped.IsDone(3.0));
    }
}
