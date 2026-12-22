using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/painting/fractional_offset.dart
//
// Dart's FractionalOffset extends Alignment. Alignment is a value type here, so the relation is an implicit
// conversion; mixed arithmetic with an Alignment converts first and gives an Alignment, as in Dart.

/// <summary>An offset that's expressed as a fraction of a <see cref="Size"/>.</summary>
/// <remarks>
/// <c>new FractionalOffset(1.0, 0.0)</c> represents the top right of the size and
/// <c>new FractionalOffset(0.0, 1.0)</c> the bottom left. It is the same as <see cref="Alignment"/> with a
/// different coordinate system: the origin is the top left corner, not the center.
/// </remarks>
/// <param name="Dx">
/// The distance fraction in the horizontal direction: 0.0 is the leftmost edge, 1.0 the rightmost one.
/// </param>
/// <param name="Dy">The distance fraction in the vertical direction: 0.0 is the top edge, 1.0 the bottom one.</param>
public readonly record struct FractionalOffset(double Dx, double Dy)
{
    /// <summary>
    /// Creates an alignment that represents a specific offset inside a rectangle of the given size, whose top left
    /// corner is at the origin.
    /// </summary>
    public static FractionalOffset FromOffsetAndSize(Offset offset, Size size) =>
        new(offset.Dx / size.Width, offset.Dy / size.Height);

    /// <summary>Creates an alignment that represents a specific offset inside the given rectangle.</summary>
    public static FractionalOffset FromOffsetAndRect(Offset offset, Rect rect) =>
        FromOffsetAndSize(offset - rect.TopLeft, rect.Size);

    /// <summary>The top left corner of a rectangle.</summary>
    public static FractionalOffset TopLeft => new(0.0, 0.0);

    /// <summary>The top center point of a rectangle.</summary>
    public static FractionalOffset TopCenter => new(0.5, 0.0);

    /// <summary>The top right corner of a rectangle.</summary>
    public static FractionalOffset TopRight => new(1.0, 0.0);

    /// <summary>The center left point of a rectangle.</summary>
    public static FractionalOffset CenterLeft => new(0.0, 0.5);

    /// <summary>The center point of a rectangle.</summary>
    public static FractionalOffset Center => new(0.5, 0.5);

    /// <summary>The center right point of a rectangle.</summary>
    public static FractionalOffset CenterRight => new(1.0, 0.5);

    /// <summary>The bottom left corner of a rectangle.</summary>
    public static FractionalOffset BottomLeft => new(0.0, 1.0);

    /// <summary>The bottom center point of a rectangle.</summary>
    public static FractionalOffset BottomCenter => new(0.5, 1.0);

    /// <summary>The bottom right corner of a rectangle.</summary>
    public static FractionalOffset BottomRight => new(1.0, 1.0);

    public static FractionalOffset operator -(FractionalOffset a, FractionalOffset b) =>
        new(a.Dx - b.Dx, a.Dy - b.Dy);

    public static FractionalOffset operator +(FractionalOffset a, FractionalOffset b) =>
        new(a.Dx + b.Dx, a.Dy + b.Dy);

    public static FractionalOffset operator -(FractionalOffset value) => new(-value.Dx, -value.Dy);

    public static FractionalOffset operator *(FractionalOffset value, double factor) =>
        new(value.Dx * factor, value.Dy * factor);

    public static FractionalOffset operator /(FractionalOffset value, double divisor) =>
        new(value.Dx / divisor, value.Dy / divisor);

    public static FractionalOffset operator %(FractionalOffset value, double divisor) =>
        new(GeometryMath.Modulo(value.Dx, divisor), GeometryMath.Modulo(value.Dy, divisor));

    /// <remarks>Dart's <c>operator ~/</c>, which C# cannot declare.</remarks>
    public FractionalOffset TruncateDivide(double divisor) =>
        new(GeometryMath.TruncateQuotient(Dx, divisor), GeometryMath.TruncateQuotient(Dy, divisor));

    /// <summary>Linearly interpolates between two offsets; a null side means the center.</summary>
    public static FractionalOffset? Lerp(FractionalOffset? a, FractionalOffset? b, double t)
    {
        if (a == b)
        {
            return a;
        }

        FractionalOffset from = a ?? Center;
        FractionalOffset to = b ?? Center;
        return new FractionalOffset(
            GeometryMath.LerpDouble(from.Dx, to.Dx, t),
            GeometryMath.LerpDouble(from.Dy, to.Dy, t));
    }

    public static implicit operator Alignment(FractionalOffset value) =>
        new((value.Dx * 2.0) - 1.0, (value.Dy * 2.0) - 1.0);

    public static implicit operator AlignmentGeometry(FractionalOffset value) => (Alignment)value;

    public override string ToString() => $"FractionalOffset({GeometryMath.Fixed(Dx)}, {GeometryMath.Fixed(Dy)})";
}
