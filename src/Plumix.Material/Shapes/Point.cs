using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/point.dart

/// Transforms the point (x, y) and returns the transformed coordinates.
///
/// This is used by [CubicBezier.Transformed], [PolygonFeature.Transformed] and [RoundedPolygon.Transformed] to
/// apply arbitrary transformations to a shape.
internal delegate (double X, double Y) ShapePointTransformer(double x, double y);

/// The geometry [Offset] does not provide. Dart's `Point` is a typedef of `Offset`.
internal static class PointGeometry
{
    /// Returns this point rotated a quarter turn around (0, 0), taking (x, y) to (-y, x).
    public static Offset Rotate90(this Offset point) => new(-point.Dy, point.Dx);

    /// Returns this point rotated by [degrees] around [center].
    public static Offset Rotate(this Offset point, double degrees, Offset center = default)
    {
        double radians = degrees * Math.PI / 180;
        Offset off = point - center;
        double cos = Math.Cos(radians);
        double sin = Math.Sin(radians);
        return new Offset(off.Dx * cos - off.Dy * sin, off.Dx * sin + off.Dy * cos) + center;
    }

    /// The dot product of this point and [other], both taken as vectors.
    public static double DotProduct(this Offset point, Offset other) => point.Dx * other.Dx + point.Dy * other.Dy;

    /// Whether turning from this point to [other], both taken as vectors, is a clockwise turn.
    ///
    /// This tests the sign of the Z coordinate of the cross product of the two, which is zero when they are
    /// collinear, so collinear vectors are not considered a clockwise turn.
    public static bool TurnsClockwiseTo(this Offset point, Offset other) =>
        point.Dx * other.Dy - point.Dy * other.Dx > 0;

    /// The unit vector pointing from (0, 0) towards this point.
    public static Offset UnitVector(this Offset point)
    {
        double d = point.Distance;
        if (!(d > 0))
        {
            throw new ArgumentException("Can't compute the unit vector of a zero-length vector", nameof(point));
        }

        return point / d;
    }

    /// Returns a copy of this point with [f] applied to it.
    public static Offset Transformed(this Offset point, ShapePointTransformer f)
    {
        (double x, double y) = f(point.Dx, point.Dy);
        return new Offset(x, y);
    }

    /// Returns a [ShapePointTransformer] that applies this matrix.
    ///
    /// This is the bridge between the transformation types Flutter already uses and the shape transformation
    /// methods, so that a matrix built with the usual [Matrix4] helpers can be passed straight to
    /// [RoundedPolygon.Transformed], [PolygonFeature.Transformed] or [CubicBezier.Transformed].
    ///
    /// Only the X and Y components of the result are used, so the Z translation and perspective rows of the
    /// matrix have no effect.
    public static ShapePointTransformer AsPointTransformer(this Matrix4 matrix)
    {
        double[] m = matrix.Storage;
        return (x, y) => (m[0] * x + m[4] * y + m[12], m[1] * x + m[5] * y + m[13]);
    }
}
