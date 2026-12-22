using Plumix.Foundation;
using Plumix.UI;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/cubic.dart

/// A single cubic Bezier curve.
///
/// The curve runs from [Anchor0] to [Anchor1], and the control points [Control0] and [Control1] determine its
/// slope at either end.
internal sealed class CubicBezier : IEquatable<CubicBezier>
{
    /// Creates a cubic Bezier curve running from [anchor0] to [anchor1], with [control0] and [control1]
    /// determining its slope at either end.
    public CubicBezier(Offset anchor0, Offset control0, Offset control1, Offset anchor1)
        : this(
            anchor0.Dx,
            anchor0.Dy,
            control0.Dx,
            control0.Dy,
            control1.Dx,
            control1.Dy,
            anchor1.Dx,
            anchor1.Dy)
    {
    }

    /// Creates a [CubicBezier] directly from its eight anchor and control point coordinates (Dart's
    /// `CubicBezier.raw`).
    public CubicBezier(
        double anchor0X,
        double anchor0Y,
        double control0X,
        double control0Y,
        double control1X,
        double control1Y,
        double anchor1X,
        double anchor1Y)
    {
        Anchor0X = anchor0X;
        Anchor0Y = anchor0Y;
        Control0X = control0X;
        Control0Y = control0Y;
        Control1X = control1X;
        Control1Y = control1Y;
        Anchor1X = anchor1X;
        Anchor1Y = anchor1Y;
    }

    /// Generates a bezier curve that is a straight line between the given anchor points [p0] and [p1]. The control
    /// points lie 1/3 of the distance from their respective anchor points.
    public static CubicBezier StraightLine(Offset p0, Offset p1) => new(
        p0.Dx,
        p0.Dy,
        ShapeUtils.Lerp(p0.Dx, p1.Dx, 1.0 / 3),
        ShapeUtils.Lerp(p0.Dy, p1.Dy, 1.0 / 3),
        ShapeUtils.Lerp(p0.Dx, p1.Dx, 2.0 / 3),
        ShapeUtils.Lerp(p0.Dy, p1.Dy, 2.0 / 3),
        p1.Dx,
        p1.Dy);

    /// Generates a bezier curve that approximates a circular arc around [center], with [p0] and [p1] as the
    /// starting and ending anchor points. The curve generated is the smallest of the two possible arcs around the
    /// entire 360-degree circle. Arcs of greater than 180 degrees should use more than one arc together. Note that
    /// [p0] and [p1] should be equidistant from [center].
    public static CubicBezier CircularArc(Offset center, Offset p0, Offset p1)
    {
        Offset p0FromCenter = p0 - center;
        Offset p1FromCenter = p1 - center;
        Offset p0d = p0FromCenter.UnitVector();
        Offset p1d = p1FromCenter.UnitVector();
        Offset rotatedP0 = p0d.Rotate90();
        Offset rotatedP1 = p1d.Rotate90();
        bool clockwise = rotatedP0.DotProduct(p1FromCenter) >= 0;
        double cosa = p0d.DotProduct(p1d);

        // p0 ~= p1
        if (cosa > 0.999)
        {
            return StraightLine(p0, p1);
        }

        double k = p0FromCenter.Distance
                   * 4
                   / 3
                   * (Math.Sqrt(2 * (1 - cosa)) - Math.Sqrt(1 - cosa * cosa))
                   / (1 - cosa)
                   * (clockwise ? 1 : -1);

        return new CubicBezier(
            p0.Dx,
            p0.Dy,
            p0.Dx + rotatedP0.Dx * k,
            p0.Dy + rotatedP0.Dy * k,
            p1.Dx - rotatedP1.Dx * k,
            p1.Dy - rotatedP1.Dy * k,
            p1.Dx,
            p1.Dy);
    }

    /// Generates a zero-length [CubicBezier] at [point].
    ///
    /// Both anchor points and both control points coincide, so the curve has zero length. See [IsZeroLength].
    public static CubicBezier Point(Offset point) => new(point, point, point, point);

    /// The anchor point at the start of the curve.
    public Offset Anchor0 => new(Anchor0X, Anchor0Y);

    /// The control point closest to [Anchor0].
    public Offset Control0 => new(Control0X, Control0Y);

    /// The control point closest to [Anchor1].
    public Offset Control1 => new(Control1X, Control1Y);

    /// The anchor point at the end of the curve.
    public Offset Anchor1 => new(Anchor1X, Anchor1Y);

    /// The X coordinate of the anchor point at the start of the curve.
    public double Anchor0X { get; }

    /// The Y coordinate of the anchor point at the start of the curve.
    public double Anchor0Y { get; }

    /// The X coordinate of the control point closest to [Anchor0].
    public double Control0X { get; }

    /// The Y coordinate of the control point closest to [Anchor0].
    public double Control0Y { get; }

    /// The X coordinate of the control point closest to [Anchor1].
    public double Control1X { get; }

    /// The Y coordinate of the control point closest to [Anchor1].
    public double Control1Y { get; }

    /// The X coordinate of the anchor point at the end of the curve.
    public double Anchor1X { get; }

    /// The Y coordinate of the anchor point at the end of the curve.
    public double Anchor1Y { get; }

    /// Returns the point on this curve at [t], the proportional distance along the curve from [Anchor0] at 0 to
    /// [Anchor1] at 1.
    public Offset PointAt(double t) => new(PointAtX(t), PointAtY(t));

    /// The X coordinate of the point on this curve at [t]. See [PointAt].
    public double PointAtX(double t)
    {
        double u = 1 - t;
        return Anchor0X * (u * u * u)
               + Control0X * (3 * t * u * u)
               + Control1X * (3 * t * t * u)
               + Anchor1X * (t * t * t);
    }

    /// The Y coordinate of the point on this curve at [t]. See [PointAt].
    public double PointAtY(double t)
    {
        double u = 1 - t;
        return Anchor0Y * (u * u * u)
               + Control0Y * (3 * t * u * u)
               + Control1Y * (3 * t * t * u)
               + Anchor1Y * (t * t * t);
    }

    /// Whether this curve's two anchor points coincide, and so the curve contributes nothing to an outline.
    ///
    /// Coincidence is measured with a small tolerance rather than exactly, so a curve whose anchors differ only by
    /// rounding error still counts as zero length. Note that the control points are not considered.
    public bool IsZeroLength =>
        Math.Abs(Anchor0X - Anchor1X) < ShapeUtils.DistanceEpsilon
        && Math.Abs(Anchor0Y - Anchor1Y) < ShapeUtils.DistanceEpsilon;

    /// Whether the corner formed by this curve and [next] turns convexly.
    public bool ConvexTo(CubicBezier next) => ShapeUtils.Convex(Anchor0, Anchor1, next.Anchor1);

    private static bool ZeroIsh(double value) => Math.Abs(value) < ShapeUtils.DistanceEpsilon;

    /// Calculates the axis-aligned bounding box of this curve.
    ///
    /// This solves for the curve's actual extrema. See [CalculateApproximateBounds] for a cheaper result that is
    /// never smaller than this one.
    public Rect CalculateBounds() => ComputeBounds(approximate: false);

    /// A cheaper alternative to [CalculateBounds], which bounds the two anchor points and the two control points
    /// rather than solving for the curve's actual extrema.
    ///
    /// The result is never smaller than [CalculateBounds], but can be larger.
    public Rect CalculateApproximateBounds() => ComputeBounds(approximate: true);

    private Rect ComputeBounds(bool approximate)
    {
        // A curve might be of zero-length, with both anchors co-located. Just return the point itself.
        if (IsZeroLength)
        {
            return Rect.FromLTRB(Anchor0X, Anchor0Y, Anchor0X, Anchor0Y);
        }

        double minX = Math.Min(Anchor0X, Anchor1X);
        double minY = Math.Min(Anchor0Y, Anchor1Y);
        double maxX = Math.Max(Anchor0X, Anchor1X);
        double maxY = Math.Max(Anchor0Y, Anchor1Y);

        if (approximate)
        {
            // Approximate bounds use the bounding box of all anchors and controls.
            return Rect.FromLTRB(
                Math.Min(minX, Math.Min(Control0X, Control1X)),
                Math.Min(minY, Math.Min(Control0Y, Control1Y)),
                Math.Max(maxX, Math.Max(Control0X, Control1X)),
                Math.Max(maxY, Math.Max(Control0Y, Control1Y)));
        }

        // Find the derivative, which is a quadratic Bezier. Then we can solve for t using the quadratic formula.
        double xa = -Anchor0X + 3 * Control0X - 3 * Control1X + Anchor1X;
        double xb = 2 * Anchor0X - 4 * Control0X + 2 * Control1X;
        double xc = -Anchor0X + Control0X;

        if (ZeroIsh(xa))
        {
            // Try Muller's method instead; it can find a single root when a is 0.
            if (xb != 0)
            {
                IncludeX(2 * xc / (-2 * xb));
            }
        }
        else
        {
            double xs = xb * xb - 4 * xa * xc;
            if (xs >= 0)
            {
                double sqrtXs = Math.Sqrt(xs);
                IncludeX((-xb + sqrtXs) / (2 * xa));
                IncludeX((-xb - sqrtXs) / (2 * xa));
            }
        }

        // Repeat the above for y coordinate
        double ya = -Anchor0Y + 3 * Control0Y - 3 * Control1Y + Anchor1Y;
        double yb = 2 * Anchor0Y - 4 * Control0Y + 2 * Control1Y;
        double yc = -Anchor0Y + Control0Y;

        if (ZeroIsh(ya))
        {
            if (yb != 0)
            {
                IncludeY(2 * yc / (-2 * yb));
            }
        }
        else
        {
            double ys = yb * yb - 4 * ya * yc;
            if (ys >= 0)
            {
                double sqrtYs = Math.Sqrt(ys);
                IncludeY((-yb + sqrtYs) / (2 * ya));
                IncludeY((-yb - sqrtYs) / (2 * ya));
            }
        }

        return Rect.FromLTRB(minX, minY, maxX, maxY);

        void IncludeX(double t)
        {
            if (t >= 0 && t <= 1)
            {
                double x = PointAtX(t);
                if (x < minX)
                {
                    minX = x;
                }

                if (x > maxX)
                {
                    maxX = x;
                }
            }
        }

        void IncludeY(double t)
        {
            if (t >= 0 && t <= 1)
            {
                double y = PointAtY(t);
                if (y < minY)
                {
                    minY = y;
                }

                if (y > maxY)
                {
                    maxY = y;
                }
            }
        }
    }

    /// Returns two [CubicBezier]s, created by splitting this curve at the given distance of [t] between the
    /// original starting and ending anchor points.
    public (CubicBezier First, CubicBezier Second) Split(double t)
    {
        double u = 1 - t;
        Offset point = PointAt(t);

        return (
            new CubicBezier(
                Anchor0X,
                Anchor0Y,
                Anchor0X * u + Control0X * t,
                Anchor0Y * u + Control0Y * t,
                Anchor0X * (u * u) + Control0X * (2 * u * t) + Control1X * (t * t),
                Anchor0Y * (u * u) + Control0Y * (2 * u * t) + Control1Y * (t * t),
                point.Dx,
                point.Dy),
            new CubicBezier(
                point.Dx,
                point.Dy,
                Control0X * (u * u) + Control1X * (2 * u * t) + Anchor1X * (t * t),
                Control0Y * (u * u) + Control1Y * (2 * u * t) + Anchor1Y * (t * t),
                Control1X * u + Anchor1X * t,
                Control1Y * u + Anchor1Y * t,
                Anchor1X,
                Anchor1Y));
    }

    /// This curve with its control and anchor points in reverse order, so it runs from [Anchor1] to [Anchor0].
    public CubicBezier Reversed =>
        new(Anchor1X, Anchor1Y, Control1X, Control1Y, Control0X, Control0Y, Anchor0X, Anchor0Y);

    /// Returns a copy of this curve with [transformer] applied to each of its anchor and control points.
    public CubicBezier Transformed(ShapePointTransformer transformer)
    {
        (double a0X, double a0Y) = transformer(Anchor0X, Anchor0Y);
        (double c0X, double c0Y) = transformer(Control0X, Control0Y);
        (double c1X, double c1Y) = transformer(Control1X, Control1Y);
        (double a1X, double a1Y) = transformer(Anchor1X, Anchor1Y);
        return new CubicBezier(a0X, a0Y, c0X, c0Y, c1X, c1Y, a1X, a1Y);
    }

    /// Returns a [Path] built from the given [cubics] (Dart's top-level `pathFromCubics`).
    ///
    /// This is the building block behind [RoundedPolygon.ToPath] and [Morph.ToPath], and is useful when working
    /// with a list of curves obtained from [Morph.ToCubics] directly.
    ///
    /// [startAngle] places the start point of the first curve at that angle, in radians, around [rotationPivot],
    /// rotating the whole path to get it there. Zero is to the right of the pivot and `pi / 2` below it, since y
    /// grows downwards. The default of zero is special: it skips the rotation entirely and leaves the curves as
    /// given.
    ///
    /// If [repeatPath] is true, the curves are added twice before the [Path] is closed. This is useful when the
    /// caller would like to draw parts of the path while offsetting the start and stop positions, for example when
    /// phasing and rotating a path to simulate motion as a star-shaped circular progress indicator advances.
    ///
    /// If [closePath] is false, the returned [Path] is left open.
    ///
    /// [rotationPivot] is the point [startAngle] rotates the path around, and the point its angle is measured
    /// from. It defaults to the origin, which suits curves laid out around [Offset.Zero].
    public static Path PathFromCubics(
        IReadOnlyList<CubicBezier> cubics,
        double startAngle = 0,
        bool repeatPath = false,
        bool closePath = true,
        Offset rotationPivot = default)
    {
        var path = new Path();

        for (int i = 0; i < cubics.Count; i++)
        {
            CubicBezier cubic = cubics[i];
            if (i == 0)
            {
                path.MoveTo(cubic.Anchor0X, cubic.Anchor0Y);
            }

            path.CubicTo(
                cubic.Control0X,
                cubic.Control0Y,
                cubic.Control1X,
                cubic.Control1Y,
                cubic.Anchor1X,
                cubic.Anchor1Y);
        }

        if (repeatPath)
        {
            for (int i = 0; i < cubics.Count; i++)
            {
                CubicBezier cubic = cubics[i];
                if (i == 0)
                {
                    path.LineTo(cubic.Anchor0X, cubic.Anchor0Y);
                }

                path.CubicTo(
                    cubic.Control0X,
                    cubic.Control0Y,
                    cubic.Control1X,
                    cubic.Control1Y,
                    cubic.Anchor1X,
                    cubic.Anchor1Y);
            }
        }

        if (closePath)
        {
            path.Close();
        }

        if (startAngle != 0 && cubics.Count > 0)
        {
            double angleToFirstCubic = Math.Atan2(
                cubics[0].Anchor0Y - rotationPivot.Dy,
                cubics[0].Anchor0X - rotationPivot.Dx);
            // Rotate the path around the pivot so that it starts from the given angle.
            Matrix4 matrix = Matrix4.Identity();
            matrix.TranslateByDouble(rotationPivot.Dx, rotationPivot.Dy, 0, 1);
            matrix.RotateZ(-angleToFirstCubic + startAngle);
            matrix.TranslateByDouble(-rotationPivot.Dx, -rotationPivot.Dy, 0, 1);
            path = path.Transform(matrix.Storage);
        }

        return path;
    }

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "CubicBezier")}"
        + $"(anchor0: ({Fixed(Anchor0X)}, {Fixed(Anchor0Y)}), "
        + $"control0: ({Fixed(Control0X)}, {Fixed(Control0Y)}), "
        + $"control1: ({Fixed(Control1X)}, {Fixed(Control1Y)}), "
        + $"anchor1: ({Fixed(Anchor1X)}, {Fixed(Anchor1Y)}))";

    private static string Fixed(double value) => Diagnostics.ToStringAsFixed(value, 2);

    public bool Equals(CubicBezier? other)
    {
        if (ReferenceEquals(other, this))
        {
            return true;
        }

        return other is not null
               && other.Anchor0X == Anchor0X
               && other.Anchor0Y == Anchor0Y
               && other.Control0X == Control0X
               && other.Control0Y == Control0Y
               && other.Control1X == Control1X
               && other.Control1Y == Control1Y
               && other.Anchor1X == Anchor1X
               && other.Anchor1Y == Anchor1Y;
    }

    public override bool Equals(object? obj) => Equals(obj as CubicBezier);

    public override int GetHashCode() => HashCode.Combine(
        Anchor0X,
        Anchor0Y,
        Control0X,
        Control0Y,
        Control1X,
        Control1Y,
        Anchor1X,
        Anchor1Y);
}
