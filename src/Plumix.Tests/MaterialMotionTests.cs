using Plumix.Material;
using Plumix.Physics;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/motion.dart
// Ports the Springs tests of material_ui/test/motion_test.dart.
public sealed class MaterialMotionTests
{
    [Fact]
    public void Springs_ExposesStandardSpringTokens()
    {
        AssertSpring(Springs.StandardDefaultSpatial, stiffness: 700.0, dampingRatio: 0.9);
        AssertSpring(Springs.StandardFastSpatial, stiffness: 1400.0, dampingRatio: 0.9);
        AssertSpring(Springs.StandardSlowSpatial, stiffness: 300.0, dampingRatio: 0.9);
        AssertSpring(Springs.StandardDefaultEffects, stiffness: 1600.0, dampingRatio: 1.0);
        AssertSpring(Springs.StandardFastEffects, stiffness: 3800.0, dampingRatio: 1.0);
        AssertSpring(Springs.StandardSlowEffects, stiffness: 800.0, dampingRatio: 1.0);
    }

    [Fact]
    public void Springs_ExposesExpressiveSpringTokens()
    {
        AssertSpring(Springs.ExpressiveDefaultSpatial, stiffness: 380.0, dampingRatio: 0.8);
        AssertSpring(Springs.ExpressiveFastSpatial, stiffness: 800.0, dampingRatio: 0.6);
        AssertSpring(Springs.ExpressiveSlowSpatial, stiffness: 200.0, dampingRatio: 0.8);
        AssertSpring(Springs.ExpressiveDefaultEffects, stiffness: 1600.0, dampingRatio: 1.0);
        AssertSpring(Springs.ExpressiveFastEffects, stiffness: 3800.0, dampingRatio: 1.0);
        AssertSpring(Springs.ExpressiveSlowEffects, stiffness: 800.0, dampingRatio: 1.0);
    }

    private static void AssertSpring(SpringDescription spring, double stiffness, double dampingRatio)
    {
        Assert.Equal(1.0, spring.Mass);
        Assert.Equal(stiffness, spring.Stiffness);
        Assert.Equal(2 * dampingRatio * Math.Sqrt(stiffness), spring.Damping, 1e-9);
    }
}
