using Plumix;
using Plumix.Physics;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/motion.dart
// (`Springs`: material_ui/lib/src/generated/motion_defaults_m3e.g.dart)

/// <summary>The set of durations in the Material specification.</summary>
public static class Durations
{
    public static readonly TimeSpan Short1 = TimeSpan.FromMilliseconds(50);
    public static readonly TimeSpan Short2 = TimeSpan.FromMilliseconds(100);
    public static readonly TimeSpan Short3 = TimeSpan.FromMilliseconds(150);
    public static readonly TimeSpan Short4 = TimeSpan.FromMilliseconds(200);
    public static readonly TimeSpan Medium1 = TimeSpan.FromMilliseconds(250);
    public static readonly TimeSpan Medium2 = TimeSpan.FromMilliseconds(300);
    public static readonly TimeSpan Medium3 = TimeSpan.FromMilliseconds(350);
    public static readonly TimeSpan Medium4 = TimeSpan.FromMilliseconds(400);
    public static readonly TimeSpan Long1 = TimeSpan.FromMilliseconds(450);
    public static readonly TimeSpan Long2 = TimeSpan.FromMilliseconds(500);
    public static readonly TimeSpan Long3 = TimeSpan.FromMilliseconds(550);
    public static readonly TimeSpan Long4 = TimeSpan.FromMilliseconds(600);
    public static readonly TimeSpan Extralong1 = TimeSpan.FromMilliseconds(700);
    public static readonly TimeSpan Extralong2 = TimeSpan.FromMilliseconds(800);
    public static readonly TimeSpan Extralong3 = TimeSpan.FromMilliseconds(900);
    public static readonly TimeSpan Extralong4 = TimeSpan.FromMilliseconds(1000);
}

/// <summary>The set of easing curves in the Material specification.</summary>
public static class Easing
{
    /// <summary>
    /// Flutter's deprecated top-level <c>standardEasing</c>: use <see cref="Legacy"/> (Material 2) or
    /// <see cref="Standard"/> (Material 3).
    /// </summary>
    public static readonly Curve StandardEasing = Curves.FastOutSlowIn;

    /// <summary>
    /// Flutter's deprecated top-level <c>accelerateEasing</c>: use <see cref="LegacyAccelerate"/> (Material 2) or
    /// <see cref="StandardAccelerate"/> (Material 3).
    /// </summary>
    public static readonly Curve AccelerateEasing = new Cubic(0.4, 0.0, 1.0, 1.0);

    /// <summary>
    /// Flutter's deprecated top-level <c>decelerateEasing</c>: use <see cref="LegacyDecelerate"/> (Material 2) or
    /// <see cref="StandardDecelerate"/> (Material 3).
    /// </summary>
    public static readonly Curve DecelerateEasing = new Cubic(0.0, 0.0, 0.2, 1.0);

    /// <summary>The emphasizedAccelerate easing curve in the Material specification.</summary>
    public static readonly Curve EmphasizedAccelerate = new Cubic(0.3, 0.0, 0.8, 0.15);

    /// <summary>The emphasizedDecelerate easing curve in the Material specification.</summary>
    public static readonly Curve EmphasizedDecelerate = new Cubic(0.05, 0.7, 0.1, 1.0);

    /// <summary>The linear easing curve in the Material specification.</summary>
    public static readonly Curve Linear = new Cubic(0.0, 0.0, 1.0, 1.0);

    /// <summary>The standard easing curve in the Material specification.</summary>
    public static readonly Curve Standard = new Cubic(0.2, 0.0, 0.0, 1.0);

    /// <summary>The standardAccelerate easing curve in the Material specification.</summary>
    public static readonly Curve StandardAccelerate = new Cubic(0.3, 0.0, 1.0, 1.0);

    /// <summary>The standardDecelerate easing curve in the Material specification.</summary>
    public static readonly Curve StandardDecelerate = new Cubic(0.0, 0.0, 0.0, 1.0);

    /// <summary>The legacyDecelerate easing curve in the Material specification.</summary>
    public static readonly Curve LegacyDecelerate = new Cubic(0.0, 0.0, 0.2, 1.0);

    /// <summary>The legacyAccelerate easing curve in the Material specification.</summary>
    public static readonly Curve LegacyAccelerate = new Cubic(0.4, 0.0, 1.0, 1.0);

    /// <summary>The legacy easing curve in the Material specification.</summary>
    public static readonly Curve Legacy = new Cubic(0.4, 0.0, 0.2, 1.0);
}

/// <summary>The set of springs in the Material specification.</summary>
/// <remarks>
/// <para>
/// Material 3 Expressive motion uses springs, grouped into two motion schemes. The standard scheme eases
/// into place with minimal bounce, and suits more utilitarian products. The expressive scheme overshoots
/// and bounces into place, and suits hero moments and key interactions.
/// </para>
/// <para>
/// Each scheme has springs for two types of motion, in three speeds: default, fast, and slow. Spatial
/// springs animate movement, such as position, size, rotation, and corner radius. Effects springs animate
/// properties that shouldn't overshoot, such as color and opacity.
/// </para>
/// <para>
/// Each value is the same as <see cref="SpringDescription.WithDampingRatio"/> with a mass of 1.0 and the
/// token's stiffness and damping ratio. The Material token named <c>damping</c> is the damping ratio, not
/// <see cref="SpringDescription.Damping"/>.
/// </para>
/// </remarks>
public static class Springs
{
    /// <summary>The standard default spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 700.0 and a damping ratio of 0.9.</remarks>
    public static readonly SpringDescription StandardDefaultSpatial = new(
        mass: 1.0,
        stiffness: 700.0,
        damping: 47.62352359916263);

    /// <summary>The standard fast spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 1400.0 and a damping ratio of 0.9.</remarks>
    public static readonly SpringDescription StandardFastSpatial = new(
        mass: 1.0,
        stiffness: 1400.0,
        damping: 67.34983296193096);

    /// <summary>The standard slow spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 300.0 and a damping ratio of 0.9.</remarks>
    public static readonly SpringDescription StandardSlowSpatial = new(
        mass: 1.0,
        stiffness: 300.0,
        damping: 31.176914536239796);

    /// <summary>The standard default effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 1600.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription StandardDefaultEffects = new(
        mass: 1.0,
        stiffness: 1600.0,
        damping: 80.0);

    /// <summary>The standard fast effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 3800.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription StandardFastEffects = new(
        mass: 1.0,
        stiffness: 3800.0,
        damping: 123.28828005937953);

    /// <summary>The standard slow effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 800.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription StandardSlowEffects = new(
        mass: 1.0,
        stiffness: 800.0,
        damping: 56.568542494923804);

    /// <summary>The expressive default spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 380.0 and a damping ratio of 0.8.</remarks>
    public static readonly SpringDescription ExpressiveDefaultSpatial = new(
        mass: 1.0,
        stiffness: 380.0,
        damping: 31.189741903388683);

    /// <summary>The expressive fast spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 800.0 and a damping ratio of 0.6.</remarks>
    public static readonly SpringDescription ExpressiveFastSpatial = new(
        mass: 1.0,
        stiffness: 800.0,
        damping: 33.94112549695428);

    /// <summary>The expressive slow spatial spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 200.0 and a damping ratio of 0.8.</remarks>
    public static readonly SpringDescription ExpressiveSlowSpatial = new(
        mass: 1.0,
        stiffness: 200.0,
        damping: 22.627416997969522);

    /// <summary>The expressive default effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 1600.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription ExpressiveDefaultEffects = new(
        mass: 1.0,
        stiffness: 1600.0,
        damping: 80.0);

    /// <summary>The expressive fast effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 3800.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription ExpressiveFastEffects = new(
        mass: 1.0,
        stiffness: 3800.0,
        damping: 123.28828005937953);

    /// <summary>The expressive slow effects spring in the Material specification.</summary>
    /// <remarks>It has a stiffness of 800.0 and a damping ratio of 1.0.</remarks>
    public static readonly SpringDescription ExpressiveSlowEffects = new(
        mass: 1.0,
        stiffness: 800.0,
        damping: 56.568542494923804);
}
