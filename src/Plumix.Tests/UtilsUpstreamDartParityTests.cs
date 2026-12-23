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

// Dart parity source: flutter/packages/flutter/test/physics/utils_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class UtilsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "nearEquals")]
    public void NearEquals()
    {
        Assert.True(PhysicsUtils.NearEqual(double.PositiveInfinity, double.PositiveInfinity, 0.1));
        Assert.True(PhysicsUtils.NearEqual(double.NegativeInfinity, double.NegativeInfinity, 0.1));

        Assert.False(PhysicsUtils.NearEqual(double.PositiveInfinity, double.NegativeInfinity, 0.1));

        Assert.False(PhysicsUtils.NearEqual(0.1, 0.11, 0.001));
        Assert.True(PhysicsUtils.NearEqual(0.1, 0.11, 0.1));
        Assert.True(PhysicsUtils.NearEqual(0.1, 0.1, 0.0000001));
    }
}
