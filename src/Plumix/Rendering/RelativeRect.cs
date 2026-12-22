using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/stack.dart

/// <summary>
/// An immutable 2D, axis-aligned, floating-point rectangle whose coordinates are given relative to another
/// rectangle's edges, known as the container.
/// </summary>
/// <remarks>
/// Since the dimensions of the rectangle are relative to those of the container, this class has no width and height
/// members. To determine them, convert it to a <see cref="Rect"/> using <see cref="ToRect"/> and the container's
/// own rectangle.
/// </remarks>
public readonly record struct RelativeRect(double Left, double Top, double Right, double Bottom)
{
    /// <summary>A rect that covers the entire container.</summary>
    public static RelativeRect Fill => default;

    /// <summary>Creates a relative rectangle from its left, top, right and bottom insets.</summary>
    public static RelativeRect FromLTRB(double left, double top, double right, double bottom) =>
        new(left, top, right, bottom);

    /// <summary>
    /// Creates a relative rectangle from a <see cref="Rect"/> and the size of its container, both with the same
    /// origin.
    /// </summary>
    public static RelativeRect FromSize(Rect rect, Size container) =>
        new(rect.Left, rect.Top, container.Width - rect.Right, container.Height - rect.Bottom);

    /// <summary>Creates a relative rectangle from two rectangles in the same coordinate system.</summary>
    public static RelativeRect FromRect(Rect rect, Rect container) =>
        new(
            rect.Left - container.Left,
            rect.Top - container.Top,
            container.Right - rect.Right,
            container.Bottom - rect.Bottom);

    /// <summary>Creates a relative rectangle from horizontal insets that depend on the text direction.</summary>
    public static RelativeRect FromDirectional(
        TextDirection textDirection,
        double start,
        double top,
        double end,
        double bottom) =>
        textDirection == TextDirection.Rtl
            ? new RelativeRect(end, top, start, bottom)
            : new RelativeRect(start, top, end, bottom);

    /// <summary>Whether any of the values are greater than zero.</summary>
    public bool HasInsets => Left > 0.0 || Top > 0.0 || Right > 0.0 || Bottom > 0.0;

    /// <summary>Returns a new rectangle object translated by the given offset.</summary>
    public RelativeRect Shift(Offset offset) =>
        new(Left + offset.Dx, Top + offset.Dy, Right - offset.Dx, Bottom - offset.Dy);

    /// <summary>Returns a new rectangle with edges moved outwards by the given delta.</summary>
    public RelativeRect Inflate(double delta) => new(Left - delta, Top - delta, Right - delta, Bottom - delta);

    /// <summary>Returns a new rectangle with edges moved inwards by the given delta.</summary>
    public RelativeRect Deflate(double delta) => Inflate(-delta);

    /// <summary>Returns a new rectangle that is the intersection of the given rectangle and this one.</summary>
    public RelativeRect Intersect(RelativeRect other) =>
        new(
            Math.Max(Left, other.Left),
            Math.Max(Top, other.Top),
            Math.Max(Right, other.Right),
            Math.Max(Bottom, other.Bottom));

    /// <summary>
    /// Converts this rectangle to a <see cref="Rect"/> with coordinates in the coordinate system of the given
    /// container, whose own top left corner is taken as the origin.
    /// </summary>
    public Rect ToRect(Rect container) =>
        Rect.FromLTRB(Left, Top, container.Width - Right, container.Height - Bottom);

    /// <summary>
    /// Converts this rectangle to a <see cref="Size"/>, assuming a container with the given size.
    /// </summary>
    public Size ToSize(Size container) => new(container.Width - Left - Right, container.Height - Top - Bottom);

    /// <summary>Linearly interpolates between two relative rectangles; a null side means all zeros.</summary>
    public static RelativeRect? Lerp(RelativeRect? a, RelativeRect? b, double t)
    {
        if (a == b)
        {
            return a;
        }

        RelativeRect from = a ?? Fill;
        RelativeRect to = b ?? Fill;
        return new RelativeRect(
            GeometryMath.LerpDouble(from.Left, to.Left, t),
            GeometryMath.LerpDouble(from.Top, to.Top, t),
            GeometryMath.LerpDouble(from.Right, to.Right, t),
            GeometryMath.LerpDouble(from.Bottom, to.Bottom, t));
    }

    public override string ToString() =>
        $"RelativeRect.fromLTRB({GeometryMath.Fixed(Left)}, {GeometryMath.Fixed(Top)}, "
        + $"{GeometryMath.Fixed(Right)}, {GeometryMath.Fixed(Bottom)})";
}
