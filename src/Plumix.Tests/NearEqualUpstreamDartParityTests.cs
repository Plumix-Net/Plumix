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

// Dart parity source: flutter/packages/flutter/test/physics/near_equal_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NearEqualUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "test_friction")]
    public void TestFriction()
    {
        Assert.True(PhysicsUtils.NearEqual(5.0, 6.0, 2.0));
        Assert.True(PhysicsUtils.NearEqual(6.0, 5.0, 2.0));
        Assert.False(PhysicsUtils.NearEqual(5.0, 6.0, 0.5));
        Assert.False(PhysicsUtils.NearEqual(6.0, 5.0, 0.5));
    }

    [Fact(DisplayName = "test_null")]
    public void TestNull()
    {
        Assert.False(PhysicsUtils.NearEqual(5.0, null, 2.0));
        Assert.False(PhysicsUtils.NearEqual(null, 5.0, 2.0));
        Assert.True(PhysicsUtils.NearEqual(null, null, 2.0));
    }
}
