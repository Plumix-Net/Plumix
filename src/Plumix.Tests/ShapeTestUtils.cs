// Dart parity source: material_ui/test/shapes/test_utils.dart

using Plumix.Material;
using Plumix.UI;
using Xunit;
using Path = Plumix.UI.Path;

namespace Plumix.Tests;

internal static class ShapeTestUtils
{
    private const double Epsilon = 1e-4;

    private static bool Equalish(double f0, double f1) => Math.Abs(f0 - f1) < Epsilon;

    private static bool PointsEqualish(Offset p0, Offset p1) => Equalish(p0.Dx, p1.Dx) && Equalish(p0.Dy, p1.Dy);

    public static bool CubicsEqualish(CubicBezier c0, CubicBezier c1) =>
        PointsEqualish(c0.Anchor0, c1.Anchor0)
        && PointsEqualish(c0.Anchor1, c1.Anchor1)
        && PointsEqualish(c0.Control0, c1.Control0)
        && PointsEqualish(c0.Control1, c1.Control1);

    // Test points equality within epsilon.
    public static void ExpectPointsEqualish(Offset expected, Offset actual)
    {
        ExpectEqualish(expected.Dx, actual.Dx, $"{expected} vs. {actual}");
        ExpectEqualish(expected.Dy, actual.Dy, $"{expected} vs. {actual}");
    }

    public static void ExpectCubicsEqualish(CubicBezier expected, CubicBezier actual)
    {
        ExpectPointsEqualish(expected.Anchor0, actual.Anchor0);
        ExpectPointsEqualish(expected.Control0, actual.Control0);
        ExpectPointsEqualish(expected.Control1, actual.Control1);
        ExpectPointsEqualish(expected.Anchor1, actual.Anchor1);
    }

    public static void ExpectCubicListsEqualish(
        IReadOnlyList<CubicBezier> expected,
        IReadOnlyList<CubicBezier> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            ExpectCubicsEqualish(expected[i], actual[i]);
        }
    }

    public static void ExpectFeaturesEqualish(PolygonFeature expected, PolygonFeature actual)
    {
        ExpectCubicListsEqualish(expected.Cubics, actual.Cubics);
        Assert.Equal(expected.GetType(), actual.GetType());

        if (expected is CornerFeature expectedCorner && actual is CornerFeature actualCorner)
        {
            Assert.Equal(expectedCorner.Convex, actualCorner.Convex);
        }
    }

    public static void ExpectPolygonsEqualish(RoundedPolygon expected, RoundedPolygon actual)
    {
        ExpectCubicListsEqualish(expected.Cubics, actual.Cubics);

        Assert.Equal(expected.Features.Count, actual.Features.Count);
        for (int i = 0; i < expected.Features.Count; i++)
        {
            ExpectFeaturesEqualish(expected.Features[i], actual.Features[i]);
        }
    }

    public static void ExpectEqualish(double expected, double actual, string? message = null) =>
        Assert.True(Math.Abs(expected - actual) <= Epsilon, message ?? $"expected {expected}, got {actual}");

    public static void ExpectInBounds(IReadOnlyList<CubicBezier> shape, Offset minPoint, Offset maxPoint)
    {
        foreach (CubicBezier cubic in shape)
        {
            foreach (Offset point in new[] { cubic.Anchor0, cubic.Control0, cubic.Control1, cubic.Anchor1 })
            {
                Assert.InRange(point.Dx, minPoint.Dx - Epsilon, maxPoint.Dx + Epsilon);
                Assert.InRange(point.Dy, minPoint.Dy - Epsilon, maxPoint.Dy + Epsilon);
            }
        }
    }

    public static double[] Coordinates(CubicBezier cubic) =>
    [
        cubic.Anchor0X,
        cubic.Anchor0Y,
        cubic.Control0X,
        cubic.Control0Y,
        cubic.Control1X,
        cubic.Control1Y,
        cubic.Anchor1X,
        cubic.Anchor1Y,
    ];

    // The point a path starts drawing from.
    public static Offset PathStartPoint(Path path) => path.ComputeMetrics().First().GetTangentForOffset(0)!.Position;

    public static ShapePointTransformer IdentityTransform() => static (x, y) => (x, y);

    public static ShapePointTransformer PointRotator(double angleDegrees)
    {
        double angleRadians = angleDegrees * Math.PI / 180;
        Matrix4 matrix = Matrix4.Identity();
        matrix.RotateZ(angleRadians);
        return matrix.AsPointTransformer();
    }

    public static ShapePointTransformer ScaleTransform(double sx, double sy) => (x, y) => (x * sx, y * sy);

    public static ShapePointTransformer TranslateTransform(double dx, double dy) => (x, y) => (x + dx, y + dy);
}
