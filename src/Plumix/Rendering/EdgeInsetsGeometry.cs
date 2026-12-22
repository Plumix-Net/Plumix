using Plumix.Painting;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/painting/edge_insets.dart

public readonly record struct EdgeInsetsGeometry
{
    private EdgeInsetsGeometry(
        double left,
        double top,
        double right,
        double bottom,
        double start,
        double end)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
        Start = start;
        End = end;
    }

    public double Left { get; }

    public double Top { get; }

    public double Right { get; }

    public double Bottom { get; }

    public double Start { get; }

    public double End { get; }

    public double Horizontal => Left + Right + Start + End;

    public double Vertical => Top + Bottom;

    public static EdgeInsetsGeometry Zero => default;

    public static EdgeInsetsGeometry All(double value)
    {
        return FromLTRB(value, value, value, value);
    }

    public static EdgeInsetsGeometry Symmetric(double horizontal = 0.0, double vertical = 0.0)
    {
        return FromLTRB(horizontal, vertical, horizontal, vertical);
    }

    public static EdgeInsetsGeometry Only(
        double left = 0.0,
        double top = 0.0,
        double right = 0.0,
        double bottom = 0.0)
    {
        return FromLTRB(left, top, right, bottom);
    }

    public static EdgeInsetsGeometry FromLTRB(double left, double top, double right, double bottom)
    {
        return new EdgeInsetsGeometry(left, top, right, bottom, 0.0, 0.0);
    }

    /// <summary>
    /// Creates insets that match the given view padding, converted from physical to logical pixels.
    /// </summary>
    public static EdgeInsetsGeometry FromViewPadding(ViewPadding padding, double devicePixelRatio) =>
        EdgeInsets.FromViewPadding(padding, devicePixelRatio);

    /// <summary>Creates directional insets from offsets from the start, top, end and bottom.</summary>
    public static EdgeInsetsGeometry FromSTEB(double start, double top, double end, double bottom) =>
        new(0.0, top, 0.0, bottom, start, end);

    /// <remarks>Dart's <c>EdgeInsetsGeometry.directional</c>.</remarks>
    public static EdgeInsetsGeometry DirectionalOnly(
        double start = 0.0,
        double top = 0.0,
        double end = 0.0,
        double bottom = 0.0)
    {
        return new EdgeInsetsGeometry(0.0, top, 0.0, bottom, start, end);
    }

    /// <summary>Dart's `EdgeInsetsDirectional.symmetric`.</summary>
    public static EdgeInsetsGeometry DirectionalSymmetric(
        double horizontal = 0.0,
        double vertical = 0.0)
    {
        return new EdgeInsetsGeometry(0.0, vertical, 0.0, vertical, horizontal, horizontal);
    }

    public EdgeInsets Resolve(TextDirection direction)
    {
        return direction == TextDirection.Ltr
            ? new EdgeInsets(Left + Start, Top, Right + End, Bottom)
            : new EdgeInsets(Left + End, Top, Right + Start, Bottom);
    }

    /// <summary>
    /// Whether resolving these insets needs a text direction, mirroring the assert Dart's
    /// `EdgeInsetsDirectional.resolve` and `_MixedEdgeInsets.resolve` share.
    /// </summary>
    public bool RequiresTextDirection => Start != 0.0 || End != 0.0;

    /// <summary>Whether every dimension is non-negative. Dart's `EdgeInsetsGeometry.isNonNegative`.</summary>
    public bool IsNonNegative =>
        Left >= 0.0 && Top >= 0.0 && Right >= 0.0 && Bottom >= 0.0 && Start >= 0.0 && End >= 0.0;

    /// <summary>
    /// Resolves against an optional direction: purely physical insets ignore it, while directional
    /// (or mixed) ones require it. Dart's `EdgeInsetsGeometry.resolve(TextDirection?)`.
    /// </summary>
    public EdgeInsets Resolve(TextDirection? direction)
    {
        if (direction is { } value)
        {
            return Resolve(value);
        }

        if (RequiresTextDirection)
        {
            PaintingDebug.DebugCheckCanResolveTextDirection(direction, nameof(EdgeInsetsDirectional));
            throw new ArgumentNullException(
                nameof(direction),
                "Directional insets cannot be resolved without a text direction.");
        }

        return new EdgeInsets(Left, Top, Right, Bottom);
    }

    /// <summary>The total offset in the given direction.</summary>
    public double Along(Axis axis) => axis == Axis.Horizontal ? Horizontal : Vertical;

    /// <summary>The size that these insets would occupy with an empty interior.</summary>
    public Size CollapsedSize => new(Horizontal, Vertical);

    /// <summary>Insets with top and bottom, left and right, and start and end flipped.</summary>
    public EdgeInsetsGeometry Flipped => new(Right, Bottom, Left, Top, End, Start);

    /// <summary>Returns a new size that is bigger than the given size by the amount of inset.</summary>
    /// <remarks>
    /// Together with <see cref="DeflateSize"/> it is not idempotent: a size may become negative.
    /// </remarks>
    public Size InflateSize(Size size) => new(size.Width + Horizontal, size.Height + Vertical);

    /// <summary>Returns a new size that is smaller than the given size by the amount of inset.</summary>
    public Size DeflateSize(Size size) => new(size.Width - Horizontal, size.Height - Vertical);

    public EdgeInsetsGeometry Add(EdgeInsetsGeometry other)
    {
        return new EdgeInsetsGeometry(
            left: Left + other.Left,
            top: Top + other.Top,
            right: Right + other.Right,
            bottom: Bottom + other.Bottom,
            start: Start + other.Start,
            end: End + other.End);
    }

    /// <summary>Returns the difference between two insets. Dart's <c>EdgeInsetsGeometry.subtract</c>.</summary>
    public EdgeInsetsGeometry Subtract(EdgeInsetsGeometry other)
    {
        return new EdgeInsetsGeometry(
            left: Left - other.Left,
            top: Top - other.Top,
            right: Right - other.Right,
            bottom: Bottom - other.Bottom,
            start: Start - other.Start,
            end: End - other.End);
    }

    public static EdgeInsetsGeometry operator +(EdgeInsetsGeometry a, EdgeInsetsGeometry b)
    {
        return a.Add(b);
    }

    public static EdgeInsetsGeometry operator -(EdgeInsetsGeometry a, EdgeInsetsGeometry b) => a.Subtract(b);

    public static EdgeInsetsGeometry operator -(EdgeInsetsGeometry value) =>
        new(-value.Left, -value.Top, -value.Right, -value.Bottom, -value.Start, -value.End);

    public static EdgeInsetsGeometry operator *(EdgeInsetsGeometry value, double factor) =>
        new(
            left: value.Left * factor,
            top: value.Top * factor,
            right: value.Right * factor,
            bottom: value.Bottom * factor,
            start: value.Start * factor,
            end: value.End * factor);

    public static EdgeInsetsGeometry operator /(EdgeInsetsGeometry value, double divisor) =>
        new(
            left: value.Left / divisor,
            top: value.Top / divisor,
            right: value.Right / divisor,
            bottom: value.Bottom / divisor,
            start: value.Start / divisor,
            end: value.End / divisor);

    public static EdgeInsetsGeometry operator %(EdgeInsetsGeometry value, double divisor) =>
        new(
            left: GeometryMath.Modulo(value.Left, divisor),
            top: GeometryMath.Modulo(value.Top, divisor),
            right: GeometryMath.Modulo(value.Right, divisor),
            bottom: GeometryMath.Modulo(value.Bottom, divisor),
            start: GeometryMath.Modulo(value.Start, divisor),
            end: GeometryMath.Modulo(value.End, divisor));

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public EdgeInsetsGeometry TruncatingDivide(double divisor) =>
        new(
            left: GeometryMath.TruncateQuotient(Left, divisor),
            top: GeometryMath.TruncateQuotient(Top, divisor),
            right: GeometryMath.TruncateQuotient(Right, divisor),
            bottom: GeometryMath.TruncateQuotient(Bottom, divisor),
            start: GeometryMath.TruncateQuotient(Start, divisor),
            end: GeometryMath.TruncateQuotient(End, divisor));

    /// <summary>Insets with every edge set to positive infinity.</summary>
    public static EdgeInsetsGeometry Infinity => new(
        double.PositiveInfinity,
        double.PositiveInfinity,
        double.PositiveInfinity,
        double.PositiveInfinity,
        double.PositiveInfinity,
        double.PositiveInfinity);

    /// <summary>Clamps every edge of these insets between the matching edges of the bounds.</summary>
    public EdgeInsetsGeometry Clamp(EdgeInsetsGeometry min, EdgeInsetsGeometry max)
    {
        return new EdgeInsetsGeometry(
            left: Math.Clamp(Left, min.Left, max.Left),
            top: Math.Clamp(Top, min.Top, max.Top),
            right: Math.Clamp(Right, min.Right, max.Right),
            bottom: Math.Clamp(Bottom, min.Bottom, max.Bottom),
            start: Math.Clamp(Start, min.Start, max.Start),
            end: Math.Clamp(End, min.End, max.End));
    }

    public static EdgeInsetsGeometry? Lerp(
        EdgeInsetsGeometry? a,
        EdgeInsetsGeometry? b,
        double t)
    {
        if (a == b)
        {
            return a;
        }

        EdgeInsetsGeometry from = a ?? default;
        EdgeInsetsGeometry to = b ?? default;
        return new EdgeInsetsGeometry(
            left: LerpDouble(from.Left, to.Left, t),
            top: LerpDouble(from.Top, to.Top, t),
            right: LerpDouble(from.Right, to.Right, t),
            bottom: LerpDouble(from.Bottom, to.Bottom, t),
            start: LerpDouble(from.Start, to.Start, t),
            end: LerpDouble(from.End, to.End, t));
    }

    public static implicit operator EdgeInsetsGeometry(EdgeInsets value)
    {
        return FromLTRB(value.Left, value.Top, value.Right, value.Bottom);
    }

    public static implicit operator EdgeInsetsGeometry(EdgeInsetsDirectional value)
    {
        return DirectionalOnly(value.Start, value.Top, value.End, value.Bottom);
    }

    /// <summary>Dart's <c>EdgeInsetsGeometry.toString</c>.</summary>
    public override string ToString()
    {
        if (Start == 0.0 && End == 0.0)
        {
            if (Left == 0.0 && Right == 0.0 && Top == 0.0 && Bottom == 0.0)
            {
                return "EdgeInsets.zero";
            }

            if (Left == Right && Right == Top && Top == Bottom)
            {
                return $"EdgeInsets.all({Fixed1(Left)})";
            }

            return $"EdgeInsets({Fixed1(Left)}, {Fixed1(Top)}, {Fixed1(Right)}, {Fixed1(Bottom)})";
        }

        if (Left == 0.0 && Right == 0.0)
        {
            return $"EdgeInsetsDirectional({Fixed1(Start)}, {Fixed1(Top)}, {Fixed1(End)}, {Fixed1(Bottom)})";
        }

        return $"EdgeInsets({Fixed1(Left)}, {Fixed1(Top)}, {Fixed1(Right)}, {Fixed1(Bottom)})"
               + $" + EdgeInsetsDirectional({Fixed1(Start)}, 0.0, {Fixed1(End)}, 0.0)";
    }

    private static string Fixed1(double value) =>
        value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);

    private static double LerpDouble(double a, double b, double t)
    {
        return a + ((b - a) * t);
    }
}

/// <summary>
/// An immutable set of offsets in each of the four cardinal directions.
/// </summary>
/// <remarks>
/// Dart's <c>EdgeInsets</c>. Dart's <c>operator ~/</c> is <see cref="TruncatingDivide"/>, since C#
/// cannot declare it.
/// </remarks>
public readonly record struct EdgeInsets(double Left, double Top, double Right, double Bottom)
{
    /// <summary>An <see cref="EdgeInsets"/> with zero offsets in each direction.</summary>
    public static EdgeInsets Zero => default;

    /// <summary>Creates insets from offsets from the left, top, right, and bottom.</summary>
    public static EdgeInsets FromLTRB(double left, double top, double right, double bottom)
    {
        return new EdgeInsets(left, top, right, bottom);
    }

    /// <summary>Creates insets where all the offsets are <paramref name="value"/>.</summary>
    public static EdgeInsets All(double value)
    {
        return new EdgeInsets(value, value, value, value);
    }

    /// <summary>Creates insets with symmetrical vertical and horizontal offsets.</summary>
    public static EdgeInsets Symmetric(double horizontal = 0.0, double vertical = 0.0)
    {
        return new EdgeInsets(horizontal, vertical, horizontal, vertical);
    }

    /// <summary>Creates insets with only the given values non-zero.</summary>
    public static EdgeInsets Only(
        double left = 0.0,
        double top = 0.0,
        double right = 0.0,
        double bottom = 0.0)
    {
        return new EdgeInsets(left, top, right, bottom);
    }

    /// <summary>
    /// Creates insets that match the given view padding, converted from physical to logical pixels.
    /// </summary>
    public static EdgeInsets FromViewPadding(ViewPadding padding, double devicePixelRatio)
    {
        return new EdgeInsets(
            padding.Left / devicePixelRatio,
            padding.Top / devicePixelRatio,
            padding.Right / devicePixelRatio,
            padding.Bottom / devicePixelRatio);
    }

    /// <summary>The total offset in the horizontal direction (Dart's <c>EdgeInsetsGeometry.horizontal</c>).</summary>
    public double Horizontal => Left + Right;

    /// <summary>The total offset in the vertical direction (Dart's <c>EdgeInsetsGeometry.vertical</c>).</summary>
    public double Vertical => Top + Bottom;

    /// <summary>Whether every dimension is non-negative.</summary>
    public bool IsNonNegative => Left >= 0.0 && Right >= 0.0 && Top >= 0.0 && Bottom >= 0.0;

    /// <summary>The total offset in the given direction.</summary>
    public double Along(Axis axis)
    {
        return axis switch
        {
            Axis.Horizontal => Horizontal,
            _ => Vertical,
        };
    }

    /// <summary>The size that these insets would occupy with an empty interior.</summary>
    public Size CollapsedSize => new(Horizontal, Vertical);

    /// <summary>An offset describing the vector from the top left of a rectangle to its inset top left.</summary>
    public Offset TopLeft => new(Left, Top);

    /// <summary>An offset describing the vector from the top right of a rectangle to its inset top right.</summary>
    public Offset TopRight => new(-Right, Top);

    /// <summary>An offset describing the vector from the bottom left of a rectangle to its inset bottom left.</summary>
    public Offset BottomLeft => new(Left, -Bottom);

    /// <summary>
    /// An offset describing the vector from the bottom right of a rectangle to its inset bottom right.
    /// </summary>
    public Offset BottomRight => new(-Right, -Bottom);

    /// <summary>Insets with top and bottom as well as left and right flipped.</summary>
    public EdgeInsets Flipped => new(Right, Bottom, Left, Top);

    /// <summary>
    /// Returns a new rect that is bigger than the given rect in each direction by the amount of
    /// inset in each direction.
    /// </summary>
    public Rect InflateRect(Rect rect)
    {
        return Rect.FromLTRB(
            rect.Left - Left,
            rect.Top - Top,
            rect.Right + Right,
            rect.Bottom + Bottom);
    }

    /// <summary>
    /// Returns a new rect that is smaller than the given rect in each direction by the amount of
    /// inset in each direction. If the rect is smaller than the insets, the result has a negative size.
    /// </summary>
    public Rect DeflateRect(Rect rect)
    {
        return Rect.FromLTRB(
            rect.Left + Left,
            rect.Top + Top,
            rect.Right - Right,
            rect.Bottom - Bottom);
    }

    /// <summary>
    /// Returns a new size that is bigger than the given size by the amount of inset in the
    /// horizontal and vertical directions.
    /// </summary>
    public Size InflateSize(Size size)
    {
        return new Size(size.Width + Horizontal, size.Height + Vertical);
    }

    /// <summary>
    /// Returns a new size that is smaller than the given size by the amount of inset in the
    /// horizontal and vertical directions; it has negative dimensions when the size is smaller than
    /// <see cref="CollapsedSize"/>.
    /// </summary>
    public Size DeflateSize(Size size)
    {
        return new Size(size.Width - Horizontal, size.Height - Vertical);
    }

    /// <summary>
    /// Returns a new <see cref="RRect"/> that is bigger than the given one in each direction by the
    /// amount of inset in each direction; each corner radius grows by the adjacent insets.
    /// </summary>
    public RRect InflateRRect(RRect rect)
    {
        return RRect.FromLTRBAndCorners(
            rect.Left - Left,
            rect.Top - Top,
            rect.Right + Right,
            rect.Bottom + Bottom,
            (rect.TopLeft + new Radius(Left, Top)).Clamp(minimum: Radius.Zero),
            (rect.TopRight + new Radius(Right, Top)).Clamp(minimum: Radius.Zero),
            (rect.BottomRight + new Radius(Right, Bottom)).Clamp(minimum: Radius.Zero),
            (rect.BottomLeft + new Radius(Left, Bottom)).Clamp(minimum: Radius.Zero));
    }

    /// <summary>
    /// Returns a new <see cref="RRect"/> that is smaller than the given one in each direction by the
    /// amount of inset in each direction; each corner radius shrinks by the adjacent insets, never
    /// below zero.
    /// </summary>
    public RRect DeflateRRect(RRect rect)
    {
        return RRect.FromLTRBAndCorners(
            rect.Left + Left,
            rect.Top + Top,
            rect.Right - Right,
            rect.Bottom - Bottom,
            (rect.TopLeft - new Radius(Left, Top)).Clamp(minimum: Radius.Zero),
            (rect.TopRight - new Radius(Right, Top)).Clamp(minimum: Radius.Zero),
            (rect.BottomRight - new Radius(Right, Bottom)).Clamp(minimum: Radius.Zero),
            (rect.BottomLeft - new Radius(Left, Bottom)).Clamp(minimum: Radius.Zero));
    }

    /// <summary>Returns the difference between these insets and <paramref name="other"/>.</summary>
    public EdgeInsetsGeometry Subtract(EdgeInsetsGeometry other)
    {
        return ((EdgeInsetsGeometry)this).Subtract(other);
    }

    /// <summary>Returns the sum of these insets and <paramref name="other"/>.</summary>
    public EdgeInsetsGeometry Add(EdgeInsetsGeometry other)
    {
        return ((EdgeInsetsGeometry)this).Add(other);
    }

    /// <summary>
    /// Returns new insets whose every edge is clamped between the matching edges of
    /// <paramref name="min"/> and <paramref name="max"/>.
    /// </summary>
    public EdgeInsetsGeometry Clamp(EdgeInsetsGeometry min, EdgeInsetsGeometry max)
    {
        return FromLTRB(
            Math.Clamp(Left, min.Left, max.Left),
            Math.Clamp(Top, min.Top, max.Top),
            Math.Clamp(Right, min.Right, max.Right),
            Math.Clamp(Bottom, min.Bottom, max.Bottom));
    }

    /// <summary>Returns the difference between two <see cref="EdgeInsets"/>.</summary>
    public static EdgeInsets operator -(EdgeInsets a, EdgeInsets b)
    {
        return new EdgeInsets(a.Left - b.Left, a.Top - b.Top, a.Right - b.Right, a.Bottom - b.Bottom);
    }

    /// <summary>Returns the sum of two <see cref="EdgeInsets"/>.</summary>
    public static EdgeInsets operator +(EdgeInsets a, EdgeInsets b)
    {
        return new EdgeInsets(a.Left + b.Left, a.Top + b.Top, a.Right + b.Right, a.Bottom + b.Bottom);
    }

    /// <summary>Returns the insets negated: each edge is the negation of the original.</summary>
    public static EdgeInsets operator -(EdgeInsets value)
    {
        return new EdgeInsets(-value.Left, -value.Top, -value.Right, -value.Bottom);
    }

    /// <summary>Scales the insets in each dimension by the given factor.</summary>
    public static EdgeInsets operator *(EdgeInsets value, double factor)
    {
        return new EdgeInsets(
            value.Left * factor,
            value.Top * factor,
            value.Right * factor,
            value.Bottom * factor);
    }

    /// <summary>Divides the insets in each dimension by the given factor.</summary>
    public static EdgeInsets operator /(EdgeInsets value, double factor)
    {
        return new EdgeInsets(
            value.Left / factor,
            value.Top / factor,
            value.Right / factor,
            value.Bottom / factor);
    }

    /// <summary>Computes the remainder of each dimension of the insets by the given value.</summary>
    /// <remarks>Dart's <c>%</c> is Euclidean: the result is never negative.</remarks>
    public static EdgeInsets operator %(EdgeInsets value, double divisor)
    {
        return new EdgeInsets(
            GeometryMath.Modulo(value.Left, divisor),
            GeometryMath.Modulo(value.Top, divisor),
            GeometryMath.Modulo(value.Right, divisor),
            GeometryMath.Modulo(value.Bottom, divisor));
    }

    /// <summary>
    /// Integer-divides the insets in each dimension by the given factor, truncating toward zero.
    /// </summary>
    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public EdgeInsets TruncatingDivide(double factor)
    {
        return new EdgeInsets(
            GeometryMath.TruncateQuotient(Left, factor),
            GeometryMath.TruncateQuotient(Top, factor),
            GeometryMath.TruncateQuotient(Right, factor),
            GeometryMath.TruncateQuotient(Bottom, factor));
    }

    /// <summary>Linearly interpolate between two <see cref="EdgeInsets"/>. Dart's <c>EdgeInsets.lerp</c>.</summary>
    /// <remarks>If either is null, this function interpolates from <see cref="Zero"/>.</remarks>
    public static EdgeInsets? Lerp(EdgeInsets? a, EdgeInsets? b, double t)
    {
        if (a == b)
        {
            return a;
        }

        if (a is not { } from)
        {
            return b!.Value * t;
        }

        if (b is not { } target)
        {
            return from * (1.0 - t);
        }

        return new EdgeInsets(
            LerpDouble(from.Left, target.Left, t),
            LerpDouble(from.Top, target.Top, t),
            LerpDouble(from.Right, target.Right, t),
            LerpDouble(from.Bottom, target.Bottom, t));
    }

    /// <summary>
    /// Convert these insets to physical insets: <see cref="EdgeInsets"/> are already physical, so this
    /// returns them unchanged.
    /// </summary>
    public EdgeInsets Resolve(TextDirection? direction) => this;

    /// <summary>Creates a copy of these insets but with the given fields replaced with the new values.</summary>
    public EdgeInsets CopyWith(
        double? left = null,
        double? top = null,
        double? right = null,
        double? bottom = null)
    {
        return new EdgeInsets(left ?? Left, top ?? Top, right ?? Right, bottom ?? Bottom);
    }

    /// <summary>Dart's <c>EdgeInsetsGeometry.toString</c>.</summary>
    public override string ToString() => ((EdgeInsetsGeometry)this).ToString();

    // dart:ui `lerpDouble`.
    private static double LerpDouble(double a, double b, double t) => (a * (1.0 - t)) + (b * t);
}

public readonly record struct EdgeInsetsDirectional(double Start, double Top, double End, double Bottom)
{
    public static EdgeInsetsDirectional Zero => default;

    public static EdgeInsetsDirectional All(double value)
    {
        return new EdgeInsetsDirectional(value, value, value, value);
    }

    public static EdgeInsetsDirectional Only(
        double start = 0.0,
        double top = 0.0,
        double end = 0.0,
        double bottom = 0.0)
    {
        return new EdgeInsetsDirectional(start, top, end, bottom);
    }

    /// <summary>Creates insets from offsets from the start, top, end and bottom.</summary>
    public static EdgeInsetsDirectional FromSTEB(double start, double top, double end, double bottom) =>
        new(start, top, end, bottom);

    /// <summary>Creates insets with symmetrical vertical and horizontal offsets.</summary>
    public static EdgeInsetsDirectional Symmetric(double horizontal = 0.0, double vertical = 0.0) =>
        new(horizontal, vertical, horizontal, vertical);

    /// <summary>The total offset in the horizontal direction.</summary>
    public double Horizontal => Start + End;

    /// <summary>The total offset in the vertical direction.</summary>
    public double Vertical => Top + Bottom;

    /// <summary>Whether every dimension is non-negative.</summary>
    public bool IsNonNegative => Start >= 0.0 && Top >= 0.0 && End >= 0.0 && Bottom >= 0.0;

    /// <summary>Insets with top and bottom as well as start and end flipped.</summary>
    public EdgeInsetsDirectional Flipped => new(End, Bottom, Start, Top);

    public EdgeInsetsGeometry Subtract(EdgeInsetsGeometry other) => (EdgeInsetsGeometry)this - other;

    public EdgeInsetsGeometry Add(EdgeInsetsGeometry other) => (EdgeInsetsGeometry)this + other;

    public static EdgeInsetsDirectional operator -(EdgeInsetsDirectional a, EdgeInsetsDirectional b) =>
        new(a.Start - b.Start, a.Top - b.Top, a.End - b.End, a.Bottom - b.Bottom);

    public static EdgeInsetsDirectional operator +(EdgeInsetsDirectional a, EdgeInsetsDirectional b) =>
        new(a.Start + b.Start, a.Top + b.Top, a.End + b.End, a.Bottom + b.Bottom);

    public static EdgeInsetsDirectional operator -(EdgeInsetsDirectional value) =>
        new(-value.Start, -value.Top, -value.End, -value.Bottom);

    public static EdgeInsetsDirectional operator *(EdgeInsetsDirectional value, double factor) =>
        new(value.Start * factor, value.Top * factor, value.End * factor, value.Bottom * factor);

    public static EdgeInsetsDirectional operator /(EdgeInsetsDirectional value, double divisor) =>
        new(value.Start / divisor, value.Top / divisor, value.End / divisor, value.Bottom / divisor);

    public static EdgeInsetsDirectional operator %(EdgeInsetsDirectional value, double divisor) =>
        new(
            GeometryMath.Modulo(value.Start, divisor),
            GeometryMath.Modulo(value.Top, divisor),
            GeometryMath.Modulo(value.End, divisor),
            GeometryMath.Modulo(value.Bottom, divisor));

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public EdgeInsetsDirectional TruncatingDivide(double divisor) =>
        new(
            GeometryMath.TruncateQuotient(Start, divisor),
            GeometryMath.TruncateQuotient(Top, divisor),
            GeometryMath.TruncateQuotient(End, divisor),
            GeometryMath.TruncateQuotient(Bottom, divisor));

    /// <summary>
    /// Linearly interpolates between two insets; a null side scales the other one, and two nulls give null.
    /// </summary>
    public static EdgeInsetsDirectional? Lerp(EdgeInsetsDirectional? a, EdgeInsetsDirectional? b, double t)
    {
        if (a is not { } from)
        {
            return b * t;
        }

        if (b is not { } to)
        {
            return from * (1.0 - t);
        }

        return new EdgeInsetsDirectional(
            GeometryMath.LerpDouble(from.Start, to.Start, t),
            GeometryMath.LerpDouble(from.Top, to.Top, t),
            GeometryMath.LerpDouble(from.End, to.End, t),
            GeometryMath.LerpDouble(from.Bottom, to.Bottom, t));
    }

    /// <summary>Creates a copy of these insets with the given fields replaced.</summary>
    public EdgeInsetsDirectional CopyWith(
        double? start = null,
        double? top = null,
        double? end = null,
        double? bottom = null) => new(start ?? Start, top ?? Top, end ?? End, bottom ?? Bottom);

    public override string ToString() => ((EdgeInsetsGeometry)this).ToString();

    /// <summary>Converts this instance into an <see cref="EdgeInsets"/>, which uses literal coordinates.</summary>
    public EdgeInsets Resolve(TextDirection? direction)
    {
        PaintingDebug.DebugCheckCanResolveTextDirection(direction, nameof(EdgeInsetsDirectional));
        return Resolve(direction ?? TextDirection.Ltr);
    }

    public EdgeInsets Resolve(TextDirection direction)
    {
        return direction == TextDirection.Ltr
            ? new EdgeInsets(Start, Top, End, Bottom)
            : new EdgeInsets(End, Top, Start, Bottom);
    }
}
