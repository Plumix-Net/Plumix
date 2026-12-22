using System.Text;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/painting/border_radius.dart
//
// Dart's class hierarchy is three value types with implicit conversions to BorderRadiusGeometry, which
// keeps a physical and a directional part (Dart's private `_MixedBorderRadius`).

/// <summary>An immutable set of radii for each corner of a rectangle, in physical (left/right) terms.</summary>
public readonly record struct BorderRadius(Radius TopLeft, Radius TopRight, Radius BottomRight, Radius BottomLeft)
{
    /// <summary>Creates a border radius where all radii are <paramref name="radius"/>.</summary>
    public BorderRadius(Radius radius) : this(radius, radius, radius, radius)
    {
    }

    /// <summary>A border radius with all zero radii.</summary>
    public static BorderRadius Zero => default;

    /// <summary>Creates a border radius where all radii are <paramref name="radius"/>.</summary>
    public static BorderRadius All(Radius radius) => new(radius);

    /// <summary>Creates a border radius where all radii are <c>Radius.Circular(radius)</c>.</summary>
    public static BorderRadius Circular(double radius) => new(Radius.Circular(radius));

    /// <summary>
    /// Creates a vertically symmetric border radius: one radius for both top corners, another for both bottom.
    /// </summary>
    public static BorderRadius Vertical(Radius top = default, Radius bottom = default) =>
        new(top, top, bottom, bottom);

    /// <summary>
    /// Creates a horizontally symmetrical border radius: one radius for both left corners, another for both right.
    /// </summary>
    public static BorderRadius Horizontal(Radius left = default, Radius right = default) =>
        new(left, right, right, left);

    /// <summary>Creates a border radius with only the given non-zero values.</summary>
    public static BorderRadius Only(
        Radius topLeft = default,
        Radius topRight = default,
        Radius bottomRight = default,
        Radius bottomLeft = default) => new(topLeft, topRight, bottomRight, bottomLeft);

    /// <summary>Returns a copy of this border radius with the given corners replaced.</summary>
    public BorderRadius CopyWith(
        Radius? topLeft = null,
        Radius? topRight = null,
        Radius? bottomRight = null,
        Radius? bottomLeft = null) =>
        new(topLeft ?? TopLeft, topRight ?? TopRight, bottomRight ?? BottomRight, bottomLeft ?? BottomLeft);

    /// <summary>Creates an <see cref="RRect"/> from the current border radius and a <see cref="Rect"/>.</summary>
    public RRect ToRRect(Rect rect) => RRect.FromRectAndCorners(rect, this);

    /// <summary>
    /// Creates an <see cref="RSuperellipse"/> from the current border radius and a <see cref="Rect"/>.
    /// </summary>
    public RSuperellipse ToRSuperellipse(Rect rect) =>
        RSuperellipse.FromRectAndCorners(
            rect,
            TopLeft.Clamp(minimum: Radius.Zero),
            TopRight.Clamp(minimum: Radius.Zero),
            BottomRight.Clamp(minimum: Radius.Zero),
            BottomLeft.Clamp(minimum: Radius.Zero));

    public BorderRadiusGeometry Subtract(BorderRadiusGeometry other) => (BorderRadiusGeometry)this - other;

    public BorderRadiusGeometry Add(BorderRadiusGeometry other) => (BorderRadiusGeometry)this + other;

    public BorderRadius Resolve(TextDirection? direction) => this;

    public static BorderRadius operator -(BorderRadius a, BorderRadius b) =>
        new(
            a.TopLeft - b.TopLeft,
            a.TopRight - b.TopRight,
            a.BottomRight - b.BottomRight,
            a.BottomLeft - b.BottomLeft);

    public static BorderRadius operator +(BorderRadius a, BorderRadius b) =>
        new(
            a.TopLeft + b.TopLeft,
            a.TopRight + b.TopRight,
            a.BottomRight + b.BottomRight,
            a.BottomLeft + b.BottomLeft);

    public static BorderRadius operator -(BorderRadius value) =>
        new(-value.TopLeft, -value.TopRight, -value.BottomRight, -value.BottomLeft);

    public static BorderRadius operator *(BorderRadius value, double factor) =>
        new(
            value.TopLeft * factor,
            value.TopRight * factor,
            value.BottomRight * factor,
            value.BottomLeft * factor);

    public static BorderRadius operator /(BorderRadius value, double divisor) =>
        new(
            value.TopLeft / divisor,
            value.TopRight / divisor,
            value.BottomRight / divisor,
            value.BottomLeft / divisor);

    public static BorderRadius operator %(BorderRadius value, double divisor) =>
        new(
            value.TopLeft % divisor,
            value.TopRight % divisor,
            value.BottomRight % divisor,
            value.BottomLeft % divisor);

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public BorderRadius TruncateDivide(double divisor) =>
        new(
            TopLeft.TruncateDivide(divisor),
            TopRight.TruncateDivide(divisor),
            BottomRight.TruncateDivide(divisor),
            BottomLeft.TruncateDivide(divisor));

    /// <summary>
    /// Linearly interpolates between two radii; a null side scales the other one, and two nulls give null.
    /// </summary>
    public static BorderRadius? Lerp(BorderRadius? a, BorderRadius? b, double t)
    {
        if (a is not { } from)
        {
            return b * t;
        }

        if (b is not { } to)
        {
            return from * (1.0 - t);
        }

        return new BorderRadius(
            Radius.Lerp(from.TopLeft, to.TopLeft, t),
            Radius.Lerp(from.TopRight, to.TopRight, t),
            Radius.Lerp(from.BottomRight, to.BottomRight, t),
            Radius.Lerp(from.BottomLeft, to.BottomLeft, t));
    }

    public override string ToString() => ((BorderRadiusGeometry)this).ToString();
}

/// <summary>
/// An immutable set of radii for each corner of a rectangle, with the corners specified in a manner dependent
/// on the writing direction.
/// </summary>
public readonly record struct BorderRadiusDirectional(
    Radius TopStart,
    Radius TopEnd,
    Radius BottomEnd,
    Radius BottomStart)
{
    /// <summary>Creates a border radius where all radii are <paramref name="radius"/>.</summary>
    public BorderRadiusDirectional(Radius radius) : this(radius, radius, radius, radius)
    {
    }

    /// <summary>A border radius with all zero radii. Consider <see cref="BorderRadius.Zero"/> instead.</summary>
    public static BorderRadiusDirectional Zero => default;

    /// <summary>Creates a border radius where all radii are <paramref name="radius"/>.</summary>
    public static BorderRadiusDirectional All(Radius radius) => new(radius);

    /// <summary>Creates a border radius where all radii are <c>Radius.Circular(radius)</c>.</summary>
    public static BorderRadiusDirectional Circular(double radius) => new(Radius.Circular(radius));

    /// <summary>
    /// Creates a vertically symmetric border radius: one radius for both top corners, another for both bottom.
    /// </summary>
    public static BorderRadiusDirectional Vertical(Radius top = default, Radius bottom = default) =>
        new(top, top, bottom, bottom);

    /// <summary>
    /// Creates a horizontally symmetrical border radius: one radius for both start corners, another for both end.
    /// </summary>
    public static BorderRadiusDirectional Horizontal(Radius start = default, Radius end = default) =>
        new(start, end, end, start);

    /// <summary>Creates a border radius with only the given non-zero values.</summary>
    public static BorderRadiusDirectional Only(
        Radius topStart = default,
        Radius topEnd = default,
        Radius bottomEnd = default,
        Radius bottomStart = default) => new(topStart, topEnd, bottomEnd, bottomStart);

    public BorderRadiusGeometry Subtract(BorderRadiusGeometry other) => (BorderRadiusGeometry)this - other;

    public BorderRadiusGeometry Add(BorderRadiusGeometry other) => (BorderRadiusGeometry)this + other;

    /// <summary>
    /// Converts this instance into a <see cref="BorderRadius"/>, which uses literal coordinates.
    /// </summary>
    public BorderRadius Resolve(TextDirection? direction)
    {
        PaintingDebug.DebugCheckCanResolveTextDirection(direction, nameof(BorderRadiusDirectional));
        return direction == TextDirection.Rtl
            ? new BorderRadius(TopEnd, TopStart, BottomStart, BottomEnd)
            : new BorderRadius(TopStart, TopEnd, BottomEnd, BottomStart);
    }

    public static BorderRadiusDirectional operator -(BorderRadiusDirectional a, BorderRadiusDirectional b) =>
        new(
            a.TopStart - b.TopStart,
            a.TopEnd - b.TopEnd,
            a.BottomEnd - b.BottomEnd,
            a.BottomStart - b.BottomStart);

    public static BorderRadiusDirectional operator +(BorderRadiusDirectional a, BorderRadiusDirectional b) =>
        new(
            a.TopStart + b.TopStart,
            a.TopEnd + b.TopEnd,
            a.BottomEnd + b.BottomEnd,
            a.BottomStart + b.BottomStart);

    public static BorderRadiusDirectional operator -(BorderRadiusDirectional value) =>
        new(-value.TopStart, -value.TopEnd, -value.BottomEnd, -value.BottomStart);

    public static BorderRadiusDirectional operator *(BorderRadiusDirectional value, double factor) =>
        new(
            value.TopStart * factor,
            value.TopEnd * factor,
            value.BottomEnd * factor,
            value.BottomStart * factor);

    public static BorderRadiusDirectional operator /(BorderRadiusDirectional value, double divisor) =>
        new(
            value.TopStart / divisor,
            value.TopEnd / divisor,
            value.BottomEnd / divisor,
            value.BottomStart / divisor);

    public static BorderRadiusDirectional operator %(BorderRadiusDirectional value, double divisor) =>
        new(
            value.TopStart % divisor,
            value.TopEnd % divisor,
            value.BottomEnd % divisor,
            value.BottomStart % divisor);

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public BorderRadiusDirectional TruncateDivide(double divisor) =>
        new(
            TopStart.TruncateDivide(divisor),
            TopEnd.TruncateDivide(divisor),
            BottomEnd.TruncateDivide(divisor),
            BottomStart.TruncateDivide(divisor));

    /// <summary>
    /// Linearly interpolates between two radii; a null side scales the other one, and two nulls give null.
    /// </summary>
    public static BorderRadiusDirectional? Lerp(BorderRadiusDirectional? a, BorderRadiusDirectional? b, double t)
    {
        if (a is not { } from)
        {
            return b * t;
        }

        if (b is not { } to)
        {
            return from * (1.0 - t);
        }

        return new BorderRadiusDirectional(
            Radius.Lerp(from.TopStart, to.TopStart, t),
            Radius.Lerp(from.TopEnd, to.TopEnd, t),
            Radius.Lerp(from.BottomEnd, to.BottomEnd, t),
            Radius.Lerp(from.BottomStart, to.BottomStart, t));
    }

    public override string ToString() => ((BorderRadiusGeometry)this).ToString();
}

/// <summary>
/// Base type for <see cref="BorderRadius"/> that allows for text-direction aware resolution: the sum of a
/// physical and a directional part.
/// </summary>
public readonly record struct BorderRadiusGeometry
{
    private BorderRadiusGeometry(BorderRadius physical, BorderRadiusDirectional directional)
    {
        Physical = physical;
        DirectionalPart = directional;
    }

    /// <summary>The part expressed in left/right terms.</summary>
    internal BorderRadius Physical { get; }

    /// <summary>The part expressed in start/end terms.</summary>
    internal BorderRadiusDirectional DirectionalPart { get; }

    /// <summary>A border radius with all zero radii.</summary>
    public static BorderRadiusGeometry Zero => default;

    internal bool IsZero => this == default;

    /// <summary>Creates a border radius where all radii are <paramref name="radius"/>.</summary>
    public static BorderRadiusGeometry All(Radius radius) => BorderRadius.All(radius);

    /// <summary>Creates a border radius where all radii are <c>Radius.Circular(radius)</c>.</summary>
    public static BorderRadiusGeometry Circular(double radius) => BorderRadius.Circular(radius);

    /// <summary>
    /// Creates a horizontally symmetrical border radius, either from <paramref name="left"/> and
    /// <paramref name="right"/> or from <paramref name="start"/> and <paramref name="end"/>.
    /// </summary>
    public static BorderRadiusGeometry Horizontal(
        Radius? left = null,
        Radius? right = null,
        Radius? start = null,
        Radius? end = null)
    {
        DebugAssertions.Assert(
            (left is null && right is null) || (start is null && end is null),
            "The left and right values cannot be used in conjunction with start and end.");
        if (start is not null || end is not null)
        {
            return BorderRadiusDirectional.Horizontal(start: start ?? default, end: end ?? default);
        }

        return BorderRadius.Horizontal(left: left ?? default, right: right ?? default);
    }

    /// <summary>Creates a border radius with only the given non-zero physical values.</summary>
    public static BorderRadiusGeometry Only(
        Radius topLeft = default,
        Radius topRight = default,
        Radius bottomRight = default,
        Radius bottomLeft = default) => new BorderRadius(topLeft, topRight, bottomRight, bottomLeft);

    /// <summary>Creates a directional border radius with only the given non-zero values.</summary>
    /// <remarks>
    /// Dart's <c>BorderRadiusGeometry.directional</c>.
    /// </remarks>
    public static BorderRadiusGeometry Directional(
        Radius topStart = default,
        Radius topEnd = default,
        Radius bottomEnd = default,
        Radius bottomStart = default) => new BorderRadiusDirectional(topStart, topEnd, bottomEnd, bottomStart);

    /// <summary>
    /// Creates a vertically symmetric border radius: one radius for both top corners, another for both bottom.
    /// </summary>
    public static BorderRadiusGeometry Vertical(Radius top = default, Radius bottom = default) =>
        BorderRadius.Vertical(top, bottom);

    public BorderRadiusGeometry Subtract(BorderRadiusGeometry other) => this - other;

    public BorderRadiusGeometry Add(BorderRadiusGeometry other) => this + other;

    /// <summary>Converts this instance into a <see cref="BorderRadius"/>, which uses literal coordinates.</summary>
    /// <remarks>
    /// A purely physical radius ignores the direction, while a directional (or mixed) radius asserts that it is
    /// non-null.
    /// </remarks>
    public BorderRadius Resolve(TextDirection? direction) =>
        DirectionalPart == default ? Physical : Physical + DirectionalPart.Resolve(direction);

    public static BorderRadiusGeometry operator -(BorderRadiusGeometry a, BorderRadiusGeometry b) =>
        new(a.Physical - b.Physical, a.DirectionalPart - b.DirectionalPart);

    public static BorderRadiusGeometry operator +(BorderRadiusGeometry a, BorderRadiusGeometry b) =>
        new(a.Physical + b.Physical, a.DirectionalPart + b.DirectionalPart);

    public static BorderRadiusGeometry operator -(BorderRadiusGeometry value) =>
        new(-value.Physical, -value.DirectionalPart);

    public static BorderRadiusGeometry operator *(BorderRadiusGeometry value, double factor) =>
        new(value.Physical * factor, value.DirectionalPart * factor);

    public static BorderRadiusGeometry operator /(BorderRadiusGeometry value, double divisor) =>
        new(value.Physical / divisor, value.DirectionalPart / divisor);

    public static BorderRadiusGeometry operator %(BorderRadiusGeometry value, double divisor) =>
        new(value.Physical % divisor, value.DirectionalPart % divisor);

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public BorderRadiusGeometry TruncateDivide(double divisor) =>
        new(Physical.TruncateDivide(divisor), DirectionalPart.TruncateDivide(divisor));

    /// <summary>Linearly interpolates between two radii, treating a null side as zero.</summary>
    public static BorderRadiusGeometry? Lerp(BorderRadiusGeometry? a, BorderRadiusGeometry? b, double t)
    {
        if (a == b)
        {
            return a;
        }

        BorderRadiusGeometry from = a ?? Zero;
        BorderRadiusGeometry to = b ?? Zero;
        return from + ((to - from) * t);
    }

    public static implicit operator BorderRadiusGeometry(BorderRadius radius) => new(radius, default);

    public static implicit operator BorderRadiusGeometry(BorderRadiusDirectional radius) => new(default, radius);

    /// <inheritdoc />
    /// <remarks>
    /// Dart's <c>BorderRadiusGeometry.toString</c>: the physical part as <c>BorderRadius.circular</c>/
    /// <c>.all</c>/<c>.only</c>, the directional part as <c>BorderRadiusDirectional.*</c>, joined with
    /// <c> + </c> when both are non-zero, and <c>BorderRadius.zero</c> when neither is.
    /// </remarks>
    public override string ToString()
    {
        string? visual = Describe(
            "BorderRadius",
            ("topLeft", Physical.TopLeft),
            ("topRight", Physical.TopRight),
            ("bottomLeft", Physical.BottomLeft),
            ("bottomRight", Physical.BottomRight));
        string? logical = Describe(
            "BorderRadiusDirectional",
            ("topStart", DirectionalPart.TopStart),
            ("topEnd", DirectionalPart.TopEnd),
            ("bottomStart", DirectionalPart.BottomStart),
            ("bottomEnd", DirectionalPart.BottomEnd));
        if (visual is not null && logical is not null)
        {
            return $"{visual} + {logical}";
        }

        return visual ?? logical ?? "BorderRadius.zero";
    }

    private static string? Describe(string type, params ReadOnlySpan<(string Name, Radius Radius)> corners)
    {
        Radius first = corners[0].Radius;
        if (first == corners[1].Radius && first == corners[2].Radius && first == corners[3].Radius)
        {
            if (first == Radius.Zero)
            {
                return null;
            }

            return first.X == first.Y
                ? $"{type}.circular({GeometryMath.Fixed(first.X)})"
                : $"{type}.all({first})";
        }

        var result = new StringBuilder($"{type}.only(");
        bool comma = false;
        foreach ((string name, Radius radius) in corners)
        {
            if (radius == Radius.Zero)
            {
                continue;
            }

            if (comma)
            {
                result.Append(", ");
            }

            result.Append(name).Append(": ").Append(radius);
            comma = true;
        }

        return result.Append(')').ToString();
    }
}
