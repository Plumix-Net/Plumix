using Plumix.Widgets;
using Plumix.UI;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/painting/box_decoration.dart
// Dart parity source: flutter/packages/flutter/lib/src/painting/decoration.dart
// Dart parity source: flutter/packages/flutter/lib/src/painting/shape_decoration.dart
// Dart parity source: flutter/packages/flutter/lib/src/painting/borders.dart
// Dart parity source: flutter/engine/src/flutter/lib/ui/geometry.dart (Radius)

namespace Plumix.Rendering;

public enum BoxShape
{
    Rectangle,
    Circle,
}

public enum DecorationPosition
{
    Background,
    Foreground,
}

public enum BorderStyle
{
    None,
    Solid,
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/decoration.dart
public abstract record Decoration : IDiagnosticable
{
    public abstract BoxPainter CreateBoxPainter(Action? onChanged = null);

    /// <inheritdoc />
    public virtual string ToStringShort() => Diagnostics.ObjectRuntimeType(this, "Decoration");

    /// <inheritdoc />
    public sealed override string ToString() => Constants.KDebugMode
        ? ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, DiagnosticLevel.Info)
        : ToStringShort();

    /// <inheritdoc />
    public virtual DiagnosticsNode ToDiagnosticsNode(string? name = null, DiagnosticsTreeStyle? style = null)
        => new DiagnosticableNode<IDiagnosticable>(name, this, style);

    /// <inheritdoc />
    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
    }

    /// <summary>In debug mode, throws an <see cref="AssertionError"/> if the decoration is invalid.</summary>
    /// <remarks>Dart's <c>debugAssertIsValid</c>; always returns true, as Dart's does.</remarks>
    public virtual bool DebugAssertIsValid() => true;

    /// Returns the insets to apply when using this decoration on a box that has contents.
    public virtual EdgeInsetsGeometry Padding => EdgeInsetsGeometry.Zero;

    /// Whether this decoration is complex enough to benefit from caching its painting.
    public virtual bool IsComplex => false;

    /// Tests whether the given point, on a box of the given size, would be considered a hit.
    public virtual bool HitTest(Size size, Offset position, TextDirection? textDirection = null)
    {
        return true;
    }

    /// Returns the path this decoration would use to clip its contents.
    public virtual Plumix.UI.Path GetClipPath(Rect rect, TextDirection textDirection)
    {
        throw new NotSupportedException(
            $"{GetType().Name} does not expect to be used for clipping.");
    }

    public virtual Decoration? LerpFrom(Decoration? a, double t)
    {
        return null;
    }

    public virtual Decoration? LerpTo(Decoration? b, double t)
    {
        return null;
    }

    public static Decoration? Lerp(Decoration? a, Decoration? b, double t)
    {
        if (ReferenceEquals(a, b) || Equals(a, b))
        {
            return a;
        }

        if (a is null)
        {
            return b!.LerpFrom(null, t) ?? b;
        }

        if (b is null)
        {
            return a.LerpTo(null, t) ?? a;
        }

        if (t == 0.0)
        {
            return a;
        }

        if (t == 1.0)
        {
            return b;
        }

        return b.LerpFrom(a, t)
               ?? a.LerpTo(b, t)
               ?? (t < 0.5
                   ? a.LerpTo(null, t * 2.0) ?? a
                   : b.LerpFrom(null, (t - 0.5) * 2.0) ?? b);
    }
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/decoration.dart
public abstract class BoxPainter : IDisposable
{
    protected BoxPainter(Action? onChanged = null)
    {
        OnChanged = onChanged;
    }

    protected Action? OnChanged { get; }

    public abstract void Paint(
        Canvas canvas,
        Offset offset,
        ImageConfiguration configuration);

    public virtual void Dispose()
    {
    }
}

// Dart parity source: flutter/engine/src/flutter/lib/ui/geometry.dart (Radius)
// `==` follows Dart (a NaN radius is unequal to itself); Equals/GetHashCode are reflexive, like
// double's, so Radius works as a dictionary key.
public readonly struct Radius : IEquatable<Radius>
{
    public Radius(double x, double y) { X = x; Y = y; }

    public double X { get; }
    public double Y { get; }
    public static Radius Zero => new(0.0, 0.0);
    public static implicit operator Radius(double value) => Circular(value);
    public static Radius Circular(double radius) => new(radius, radius);
    public static Radius Elliptical(double x, double y) => new(x, y);

    // Compatibility convenience; Dart clamps at the RRect-like inflation boundary.
    public Radius Deflate(double amount) => new(Math.Max(0.0, X - amount), Math.Max(0.0, Y - amount));

    public Radius Clamp(Radius maximum) => Clamp(minimum: null, maximum: maximum);

    public Radius Clamp(Radius? minimum = null, Radius? maximum = null) => ClampValues(
        minimum?.X, minimum?.Y, maximum?.X, maximum?.Y);

    public Radius ClampValues(
        double? minimumX = null,
        double? minimumY = null,
        double? maximumX = null,
        double? maximumY = null) => new(
            CurveFormat.ClampDouble(X, minimumX ?? double.NegativeInfinity, maximumX ?? double.PositiveInfinity),
            CurveFormat.ClampDouble(Y, minimumY ?? double.NegativeInfinity, maximumY ?? double.PositiveInfinity));

    public bool Equals(Radius other) => X.Equals(other.X) && Y.Equals(other.Y);
    public override bool Equals(object? obj) => obj is Radius other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public static bool operator ==(Radius a, Radius b) => a.X == b.X && a.Y == b.Y;
    public static bool operator !=(Radius a, Radius b) => !(a == b);

    public static Radius operator -(Radius value) => new(-value.X, -value.Y);
    public static Radius operator -(Radius a, Radius b) => new(a.X - b.X, a.Y - b.Y);
    public static Radius operator +(Radius a, Radius b) => new(a.X + b.X, a.Y + b.Y);
    public static Radius operator *(Radius radius, double factor) => new(radius.X * factor, radius.Y * factor);
    public static Radius operator /(Radius radius, double divisor) => new(radius.X / divisor, radius.Y / divisor);
    public static Radius operator %(Radius radius, double divisor) => new(
        GeometryMath.Modulo(radius.X, divisor), GeometryMath.Modulo(radius.Y, divisor));

    public Radius TruncateDivide(double divisor) => new(
        GeometryMath.TruncateQuotient(X, divisor), GeometryMath.TruncateQuotient(Y, divisor));

    public static Radius Lerp(Radius a, Radius b, double t) => new(
        GeometryMath.LerpDouble(a.X, b.X, t), GeometryMath.LerpDouble(a.Y, b.Y, t));

    public static Radius? Lerp(Radius? a, Radius? b, double t) =>
        b is null ? a * (1.0 - t) : a is null ? b * t : Lerp(a.Value, b.Value, t);

    public override string ToString() => X == Y
        ? $"Radius.circular({GeometryMath.Fixed(X)})"
        : $"Radius.elliptical({GeometryMath.Fixed(X)}, {GeometryMath.Fixed(Y)})";
}

public readonly record struct BorderSide : IDiagnosticable
{
    public const double StrokeAlignInside = -1.0;
    public const double StrokeAlignCenter = 0.0;
    public const double StrokeAlignOutside = 1.0;

    /// <summary>A solid black side one logical pixel wide, as Dart's `BorderSide()`.</summary>
    public BorderSide() : this(color: null)
    {
    }

    public BorderSide(
        Color? color = null,
        double width = 1.0,
        BorderStyle style = BorderStyle.Solid,
        double strokeAlign = StrokeAlignInside)
    {
        DebugAssertions.Assert(width >= 0.0, "'width >= 0.0': is not true.");
        Color = color ?? new Color(0xFF000000);
        Width = Math.Max(0, width);
        Style = style;
        StrokeAlign = strokeAlign;
    }

    public Color Color { get; }

    public double Width { get; }

    public BorderStyle Style { get; }

    public double StrokeAlign { get; }

    public double StrokeInset => Width * (1.0 - ((1.0 + StrokeAlign) / 2.0));

    public double StrokeOutset => Width * ((1.0 + StrokeAlign) / 2.0);

    public double StrokeOffset => Width * StrokeAlign;

    public static BorderSide None => new(Color.FromARGB(0xFF, 0, 0, 0), 0.0, BorderStyle.None);

    public BorderSide CopyWith(
        Color? color = null,
        double? width = null,
        BorderStyle? style = null,
        double? strokeAlign = null) =>
        new(color ?? Color, width ?? Width, style ?? Style, strokeAlign ?? StrokeAlign);

    /// Whether the two given [BorderSide]s can be merged using [Merge].
    public static bool CanMerge(BorderSide a, BorderSide b)
    {
        if ((a.Style == BorderStyle.None && a.Width == 0.0)
            || (b.Style == BorderStyle.None && b.Width == 0.0))
        {
            return true;
        }

        return a.Style == b.Style && a.Color == b.Color;
    }

    /// Creates a [BorderSide] that represents the addition of the two given [BorderSide]s.
    public static BorderSide Merge(BorderSide a, BorderSide b)
    {
        DebugAssertions.Assert(CanMerge(a, b), "canMerge(a, b)");

        bool aIsNone = a.Style == BorderStyle.None && a.Width == 0.0;
        bool bIsNone = b.Style == BorderStyle.None && b.Width == 0.0;
        if (aIsNone && bIsNone)
        {
            return None;
        }

        if (aIsNone)
        {
            return b;
        }

        if (bIsNone)
        {
            return a;
        }

        return new BorderSide(
            a.Color,
            a.Width + b.Width,
            a.Style,
            Math.Max(a.StrokeAlign, b.StrokeAlign));
    }

    /// <summary>Create a <see cref="Paint"/> object that, if used to stroke a line, will draw the line
    /// in this border's style.</summary>
    /// <remarks>
    /// Dart's <c>BorderSide.toPaint</c>. The <see cref="StrokeAlign"/> property is not reflected in the
    /// paint. Not all borders use this method to paint their border sides; for example, non-uniform
    /// rectangular borders are painted with filled shapes rather than strokes.
    /// </remarks>
    public Paint ToPaint()
    {
        return Style switch
        {
            BorderStyle.Solid => new Paint
            {
                Color = Color,
                StrokeWidth = Width,
                Style = PaintingStyle.Stroke,
            },
            _ => new Paint
            {
                Color = new Color(0x00000000),
                StrokeWidth = 0.0,
                Style = PaintingStyle.Stroke,
            },
        };
    }

    /// <summary>Dart's <c>BorderSide.toStringShort</c>.</summary>
    public string ToStringShort() => "BorderSide";

    /// <summary>Dart's <c>BorderSide.debugFillProperties</c> (BorderSide is <c>Diagnosticable</c>).</summary>
    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<Color>("color", Color, defaultValue: new Color(0xFF000000)));
        properties.Add(new DoubleProperty("width", Width, defaultValue: 1.0));
        properties.Add(new DoubleProperty("strokeAlign", StrokeAlign, defaultValue: StrokeAlignInside));
        properties.Add(new EnumProperty<BorderStyle>("style", Style, defaultValue: BorderStyle.Solid));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString()
    {
        IDiagnosticable self = this;
        return Constants.KDebugMode
            ? self.ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, DiagnosticLevel.Info)
            : ToStringShort();
    }

    // Flutter does not carry strokeAlign through scale, so the result is always stroke-aligned inside.
    public BorderSide Scale(double t) => new(
        Color,
        Math.Max(0.0, Width * t),
        t <= 0.0 ? BorderStyle.None : Style);

    public static BorderSide Lerp(BorderSide a, BorderSide b, double t)
    {
        if (t == 0.0)
        {
            return a;
        }

        if (t == 1.0)
        {
            return b;
        }

        double width = a.Width + ((b.Width - a.Width) * t);
        if (width < 0.0)
        {
            return None;
        }

        if (a.Style == b.Style && a.StrokeAlign == b.StrokeAlign)
        {
            return new BorderSide(LerpColor(a.Color, b.Color, t), width, a.Style, a.StrokeAlign);
        }

        Color colorA = a.Style == BorderStyle.Solid ? a.Color : a.Color.WithAlpha(0x00);
        Color colorB = b.Style == BorderStyle.Solid ? b.Color : b.Color.WithAlpha(0x00);
        return new BorderSide(
            LerpColor(colorA, colorB, t),
            width,
            BorderStyle.Solid,
            a.StrokeAlign + ((b.StrokeAlign - a.StrokeAlign) * t));
    }

    private static Color LerpColor(Color a, Color b, double t) => Color.Lerp(a, b, t);
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/shape_decoration.dart
public sealed record ShapeDecoration : Decoration
{
    /// <summary>Creates a shape decoration.</summary>
    /// <remarks>Dart's <c>ShapeDecoration</c> constructor, including its
    /// <c>!(color != null &amp;&amp; gradient != null)</c> assert.</remarks>
    public ShapeDecoration(
        ShapeBorder Shape,
        Color? Color = null,
        Gradient? Gradient = null,
        DecorationImage? Image = null,
        IReadOnlyList<BoxShadow>? Shadows = null)
    {
        if (Constants.KDebugMode && Color is not null && Gradient is not null)
        {
            throw new AssertionError("A ShapeDecoration cannot have both a color and a gradient.");
        }

        this.Shape = Shape;
        this.Color = Color;
        this.Gradient = Gradient;
        this.Image = Image;
        this.Shadows = Shadows;
    }

    /// <summary>The shape to fill the <see cref="Color"/>, <see cref="Gradient"/>, and <see cref="Image"/>
    /// into and to cast as the <see cref="Shadows"/>.</summary>
    public ShapeBorder Shape { get; init; }

    /// <summary>The color to fill in the background of the shape.</summary>
    public Color? Color { get; init; }

    /// <summary>A gradient to use when filling the shape.</summary>
    public Gradient? Gradient { get; init; }

    /// <summary>An image to paint inside the shape (clipped to its outline).</summary>
    public DecorationImage? Image { get; init; }

    /// <summary>A list of shadows cast by the <see cref="Shape"/>.</summary>
    public IReadOnlyList<BoxShadow>? Shadows { get; init; }

    /// Creates a shape decoration configured to match a [BoxDecoration].
    public static ShapeDecoration FromBoxDecoration(BoxDecoration source)
    {
        ArgumentNullException.ThrowIfNull(source);
        ShapeBorder shape;
        switch (source.Shape)
        {
            case BoxShape.Circle:
                shape = source.Border is { } circleBorder
                    ? new CircleBorder(circleBorder.Top)
                    : new CircleBorder();
                break;
            default:
                shape = source.BorderRadius is { } radius
                    ? new RoundedRectangleBorder(source.Border?.Top ?? BorderSide.None, radius)
                    : source.Border ?? new Border();
                break;
        }

        return new ShapeDecoration(
            Shape: shape,
            Color: source.Color,
            Gradient: source.Gradient,
            Image: source.Image,
            Shadows: source.BoxShadow);
    }

    public override EdgeInsetsGeometry Padding => Shape.Dimensions;

    public override bool IsComplex => Shadows is not null;

    public override Plumix.UI.Path GetClipPath(Rect rect, TextDirection textDirection)
    {
        return Shape.GetOuterPath(rect, textDirection);
    }

    public override bool HitTest(Size size, Offset position, TextDirection? textDirection = null)
    {
        return Shape.HitTest(new Offset(0, 0) & size, position, textDirection);
    }

    public override BoxPainter CreateBoxPainter(Action? onChanged = null)
    {
        return new ShapeDecorationPainter(this, onChanged);
    }

    public override Decoration? LerpFrom(Decoration? a, double t)
    {
        return a switch
        {
            BoxDecoration box => Lerp(FromBoxDecoration(box), this, t),
            ShapeDecoration or null => Lerp(a as ShapeDecoration, this, t),
            _ => base.LerpFrom(a, t),
        };
    }

    public override Decoration? LerpTo(Decoration? b, double t)
    {
        return b switch
        {
            BoxDecoration box => Lerp(this, FromBoxDecoration(box), t),
            ShapeDecoration or null => Lerp(this, b as ShapeDecoration, t),
            _ => base.LerpTo(b, t),
        };
    }

    public static ShapeDecoration? Lerp(ShapeDecoration? a, ShapeDecoration? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        if (a is not null && b is not null)
        {
            if (t == 0.0)
            {
                return a;
            }

            if (t == 1.0)
            {
                return b;
            }
        }

        // Dart bridges a plain color into a uniform gradient of the other side's kind, so a
        // color-to-gradient transition interpolates instead of cross-fading.
        Gradient? aGradient = a?.Gradient;
        Gradient? bGradient = b?.Gradient;
        if (aGradient is null && bGradient is not null && a?.Color is { } aColor)
        {
            aGradient = bGradient.FromColor(aColor);
        }
        else if (bGradient is null && aGradient is not null && b?.Color is { } bColor)
        {
            bGradient = aGradient.FromColor(bColor);
        }

        Gradient? gradient = Plumix.Rendering.Gradient.Lerp(aGradient, bGradient, t);
        return new ShapeDecoration(
            Shape: ShapeBorder.Lerp(a?.Shape, b?.Shape, t)!,
            Color: gradient is null ? BoxDecoration.LerpColor(a?.Color, b?.Color, t) : null,
            Gradient: gradient,
            Image: DecorationImage.Lerp(a?.Image, b?.Image, t),
            Shadows: Rendering.BoxShadow.LerpList(a?.Shadows, b?.Shadows, t));
    }

    public bool Equals(ShapeDecoration? other)
    {
        return other is not null
               && Shape.Equals(other.Shape)
               && Nullable.Equals(Color, other.Color)
               && Equals(Gradient, other.Gradient)
               && Equals(Image, other.Image)
               && ShadowList.Equals(Shadows, other.Shadows);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Shape, Color, Gradient, Image, ShadowList.GetHashCode(Shadows));
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        ArgumentNullException.ThrowIfNull(properties);
        properties.DefaultDiagnosticsTreeStyle = DiagnosticsTreeStyle.Whitespace;
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Gradient>(
            "gradient",
            Gradient,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<DecorationImage>(
            "image",
            Image,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new IterableProperty<BoxShadow>(
            "shadows",
            Shadows,
            defaultValue: DiagnosticsDefaults.NullValue,
            style: DiagnosticsTreeStyle.Whitespace));
        properties.Add(new DiagnosticsProperty<ShapeBorder>("shape", Shape));
    }
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/shape_decoration.dart (_ShapeDecorationPainter)
internal sealed class ShapeDecorationPainter : BoxPainter
{
    private readonly ShapeDecoration _decoration;

    private Rect? _lastRect;
    private TextDirection? _lastTextDirection;
    private Plumix.UI.Path _outerPath = null!;
    private Plumix.UI.Path? _innerPath;
    private Paint? _interiorPaint;
    private int? _shadowCount;
    private List<Rect> _shadowBounds = null!;
    private List<Plumix.UI.Path> _shadowPaths = null!;
    private List<Paint> _shadowPaints = null!;
    private DecorationImagePainter? _imagePainter;

    public ShapeDecorationPainter(ShapeDecoration decoration, Action? onChanged = null) : base(onChanged)
    {
        _decoration = decoration;
    }

    private void Precache(Rect rect, TextDirection? textDirection)
    {
        if (rect == _lastRect && textDirection == _lastTextDirection)
        {
            return;
        }

        // We reach here in two cases:
        //  - the very first time we paint, in which case everything except _decoration is null
        //  - subsequent times, if the rect has changed, in which case we only need to update
        //    the features that depend on the actual rect.
        if (_interiorPaint is null && (_decoration.Color is not null || _decoration.Gradient is not null))
        {
            _interiorPaint = new Paint();
            if (_decoration.Color is { } color)
            {
                _interiorPaint.Color = color;
            }
        }

        if (_decoration.Gradient is not null)
        {
            _interiorPaint!.Shader = _decoration.Gradient.CreateShader(rect, textDirection);
        }

        if (_decoration.Shadows is { } shadows)
        {
            if (_shadowCount is null)
            {
                _shadowCount = shadows.Count;
                _shadowPaints = [.. shadows.Select(static shadow => shadow.ToPaint())];
            }

            if (_decoration.Shape.PreferPaintInterior)
            {
                _shadowBounds = [.. shadows.Select(shadow => ShiftInflate(rect, shadow))];
            }
            else
            {
                _shadowPaths = [.. shadows.Select(shadow =>
                    _decoration.Shape.GetOuterPath(ShiftInflate(rect, shadow), textDirection))];
            }
        }

        if (!_decoration.Shape.PreferPaintInterior && (_interiorPaint is not null || _shadowCount is not null))
        {
            _outerPath = _decoration.Shape.GetOuterPath(rect, textDirection);
        }

        if (_decoration.Image is not null)
        {
            _innerPath = _decoration.Shape.GetInnerPath(rect, textDirection);
        }

        _lastRect = rect;
        _lastTextDirection = textDirection;
    }

    // Dart's `rect.shift(shadow.offset).inflate(shadow.spreadRadius)`.
    internal static Rect ShiftInflate(Rect rect, BoxShadow shadow) => Rect.FromLTRB(
        rect.Left + shadow.Offset.Dx - shadow.SpreadRadius,
        rect.Top + shadow.Offset.Dy - shadow.SpreadRadius,
        rect.Right + shadow.Offset.Dx + shadow.SpreadRadius,
        rect.Bottom + shadow.Offset.Dy + shadow.SpreadRadius);

    private void PaintShadows(Canvas canvas, Rect rect, TextDirection? textDirection)
    {
        // The DebugHandleDisabledShadowStart and DebugHandleDisabledShadowEnd methods are used in
        // debug mode only to support BlurStyle.outer when RenderingDebug.DisableShadows is set.
        // Without these clips, the shadows would extend to the inside of the shape, which would
        // likely obscure important portions of the rendering and would cause unit tests of widgets
        // that use BlurStyle.outer to significantly diverge from the original intent.
        void DebugHandleDisabledShadowStart(BoxShadow boxShadow, Plumix.UI.Path path)
        {
            if (Constants.KDebugMode && RenderingDebug.DisableShadows && boxShadow.BlurStyle == BlurStyle.Outer)
            {
                canvas.Save();
                var clipPath = new Plumix.UI.Path { FillType = PathFillType.EvenOdd };
                clipPath.AddRect(LargestRect);
                clipPath.AddPath(path);
                canvas.ClipPath(clipPath);
            }
        }

        void DebugHandleDisabledShadowEnd(BoxShadow boxShadow)
        {
            if (Constants.KDebugMode && RenderingDebug.DisableShadows && boxShadow.BlurStyle == BlurStyle.Outer)
            {
                canvas.Restore();
            }
        }

        if (_shadowCount is not { } shadowCount)
        {
            return;
        }

        IReadOnlyList<BoxShadow> shadows = _decoration.Shadows!;
        if (_decoration.Shape.PreferPaintInterior)
        {
            for (int index = 0; index < shadowCount; index += 1)
            {
                DebugHandleDisabledShadowStart(
                    shadows[index],
                    _decoration.Shape.GetOuterPath(_shadowBounds[index], textDirection));
                _decoration.Shape.PaintInterior(canvas, _shadowBounds[index], _shadowPaints[index], textDirection);
                DebugHandleDisabledShadowEnd(shadows[index]);
            }
        }
        else
        {
            for (int index = 0; index < shadowCount; index += 1)
            {
                DebugHandleDisabledShadowStart(shadows[index], _shadowPaths[index]);
                canvas.DrawPath(_shadowPaths[index], _shadowPaints[index]);
                DebugHandleDisabledShadowEnd(shadows[index]);
            }
        }
    }

    private void PaintInterior(Canvas canvas, Rect rect, TextDirection? textDirection)
    {
        if (_interiorPaint is null)
        {
            return;
        }

        if (_decoration.Shape.PreferPaintInterior)
        {
            // When border is filled, the rect is reduced to avoid anti-aliasing
            // rounding error leaking the background color around the clipped shape.
            Rect adjustedRect = AdjustedRectOnOutlinedBorder(rect);
            _decoration.Shape.PaintInterior(canvas, adjustedRect, _interiorPaint, textDirection);
        }
        else
        {
            canvas.DrawPath(_outerPath, _interiorPaint);
        }
    }

    private Rect AdjustedRectOnOutlinedBorder(Rect rect)
    {
        if (_decoration.Shape is OutlinedBorder outlined && _decoration.Color is not null)
        {
            BorderSide side = outlined.Side;
            if (side.Color.Alpha == 255 && side.Style == BorderStyle.Solid)
            {
                double inset = side.StrokeInset / 2.0;
                return Rect.FromLTRB(
                    rect.Left + inset,
                    rect.Top + inset,
                    rect.Right - inset,
                    rect.Bottom - inset);
            }
        }

        return rect;
    }

    private void PaintImage(Canvas canvas, ImageConfiguration configuration)
    {
        if (_decoration.Image is null)
        {
            return;
        }

        _imagePainter ??= _decoration.Image.CreatePainter(HandleImageChanged);
        _imagePainter.Paint(canvas, _lastRect!.Value, _innerPath, configuration);
    }

    public override void Dispose()
    {
        _imagePainter?.Dispose();
        _imagePainter = null;
    }

    public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
    {
        if (Constants.KDebugMode && configuration.Size is null)
        {
            throw new AssertionError("A ShapeDecoration painter needs an ImageConfiguration with a size.");
        }

        var rect = offset & (configuration.Size ?? default);
        TextDirection? textDirection = configuration.TextDirection;
        Precache(rect, textDirection);
        PaintShadows(canvas, rect, textDirection);
        PaintInterior(canvas, rect, textDirection);
        PaintImage(canvas, configuration);
        _decoration.Shape.Paint(canvas, rect, textDirection);
    }

    // Dart's `Rect.largest`.
    internal static readonly Rect LargestRect = Rect.FromLTRB(-1.0e9, -1.0e9, 1.0e9, 1.0e9);

    private void HandleImageChanged()
    {
        OnChanged?.Invoke();
    }
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/box_decoration.dart
public sealed record BoxDecoration : Decoration
{
    /// <summary>Creates a box decoration.</summary>
    /// <remarks>
    /// Dart's <c>BoxDecoration</c> constructor; the parameter order keeps Plumix's historical positional
    /// order, with <paramref name="BackgroundBlendMode"/> appended. The <c>backgroundBlendMode</c> assert
    /// runs here, as Dart's constructor initializer does.
    /// </remarks>
    public BoxDecoration(
        Color? Color = null,
        Gradient? Gradient = null,
        BoxBorder? Border = null,
        BorderRadiusGeometry? BorderRadius = null,
        IReadOnlyList<BoxShadow>? BoxShadow = null,
        DecorationImage? Image = null,
        BoxShape Shape = BoxShape.Rectangle,
        BlendMode? BackgroundBlendMode = null)
    {
        if (Constants.KDebugMode && BackgroundBlendMode is not null && Color is null && Gradient is null)
        {
            throw new AssertionError(
                "backgroundBlendMode applies to BoxDecoration's background color or "
                + "gradient, but no color or gradient was provided.");
        }

        this.Color = Color;
        this.Gradient = Gradient;
        this.Border = Border;
        this.BorderRadius = BorderRadius;
        this.BoxShadow = BoxShadow;
        this.Image = Image;
        this.Shape = Shape;
        this.BackgroundBlendMode = BackgroundBlendMode;
    }

    /// <summary>Creates a copy of this object but with the given fields replaced with the new values.</summary>
    public BoxDecoration CopyWith(
        Color? color = null,
        DecorationImage? image = null,
        BoxBorder? border = null,
        BorderRadiusGeometry? borderRadius = null,
        IReadOnlyList<BoxShadow>? boxShadow = null,
        Gradient? gradient = null,
        BlendMode? backgroundBlendMode = null,
        BoxShape? shape = null)
    {
        return new BoxDecoration(
            Color: color ?? Color,
            Image: image ?? Image,
            Border: border ?? Border,
            BorderRadius: borderRadius ?? BorderRadius,
            BoxShadow: boxShadow ?? BoxShadow,
            Gradient: gradient ?? Gradient,
            BackgroundBlendMode: backgroundBlendMode ?? BackgroundBlendMode,
            Shape: shape ?? Shape);
    }

    public override bool DebugAssertIsValid()
    {
        if (Constants.KDebugMode && Shape == BoxShape.Circle && BorderRadius is not null)
        {
            // Can't have a border radius if you're a circle.
            throw new AssertionError(CircleBorderRadiusMessage);
        }

        return base.DebugAssertIsValid();
    }

    internal const string CircleBorderRadiusMessage =
        "A circle cannot have a border radius. Remove either the shape or the borderRadius argument.";

    /// <summary>The color to fill in the background of the box.</summary>
    public Color? Color { get; init; }

    /// <summary>An image to paint above the background <see cref="Color"/> or <see cref="Gradient"/>.</summary>
    public DecorationImage? Image { get; init; }

    /// <summary>A border to draw above the background <see cref="Color"/>, <see cref="Gradient"/>, or
    /// <see cref="Image"/>.</summary>
    public BoxBorder? Border { get; init; }

    /// <summary>If non-null, the corners of this box are rounded by this radius.</summary>
    /// <remarks>Applies only to boxes with rectangular shapes; ignored if <see cref="Shape"/> is not
    /// <see cref="BoxShape.Rectangle"/>.</remarks>
    public BorderRadiusGeometry? BorderRadius { get; init; }

    /// <summary>A list of shadows cast by this box behind the box (Dart's <c>boxShadow</c>).</summary>
    public IReadOnlyList<BoxShadow>? BoxShadow { get; init; }

    /// <summary>A gradient to use when filling the box.</summary>
    public Gradient? Gradient { get; init; }

    /// <summary>The blend mode applied to the <see cref="Color"/> or <see cref="Gradient"/> background of
    /// the box.</summary>
    /// <remarks>If no <see cref="BackgroundBlendMode"/> is provided then the default painting blend mode
    /// is used.</remarks>
    public BlendMode? BackgroundBlendMode { get; init; }

    /// <summary>The shape to fill the background <see cref="Color"/>, <see cref="Gradient"/>, and
    /// <see cref="Image"/> into and to cast as the <see cref="BoxShadow"/>.</summary>
    public BoxShape Shape { get; init; }

    public override EdgeInsetsGeometry Padding => Border?.Dimensions ?? EdgeInsetsGeometry.Zero;

    public override Plumix.UI.Path GetClipPath(Rect rect, TextDirection textDirection)
    {
        var path = new Plumix.UI.Path();
        switch (Shape)
        {
            case BoxShape.Circle:
                Offset center = rect.Center;
                double radius = rect.ShortestSide / 2.0;
                path.AddOval(Rect.FromCircle(center, radius));
                return path;
            default:
                if (BorderRadius is { } borderRadius)
                {
                    path.AddRRect(borderRadius.Resolve(textDirection).ToRRect(rect));
                    return path;
                }

                path.AddRect(rect);
                return path;
        }
    }

    /// <summary>Returns a new box decoration that is scaled by the given factor.</summary>
    /// <remarks>Dart's <c>scale</c>; like Dart's, the result has no <see cref="BackgroundBlendMode"/>.</remarks>
    public BoxDecoration Scale(double factor)
    {
        return new BoxDecoration(
            Color: LerpColor(null, Color, factor),
            Image: DecorationImage.Lerp(null, Image, factor),
            Border: BoxBorder.Lerp(null, Border, factor),
            BorderRadius: BorderRadiusGeometry.Lerp(null, BorderRadius, factor),
            BoxShadow: Rendering.BoxShadow.LerpList(null, BoxShadow, factor),
            Gradient: Gradient?.Scale(factor),
            Shape: Shape);
    }

    public override bool IsComplex => BoxShadow is not null;

    public override Decoration? LerpFrom(Decoration? a, double t) => a switch
    {
        null => Scale(t),
        BoxDecoration box => Lerp(box, this, t),
        _ => base.LerpFrom(a, t) as BoxDecoration,
    };

    public override Decoration? LerpTo(Decoration? b, double t) => b switch
    {
        null => Scale(1.0 - t),
        BoxDecoration box => Lerp(this, box, t),
        _ => base.LerpTo(b, t) as BoxDecoration,
    };

    /// <summary>Linearly interpolate between two box decorations.</summary>
    /// <remarks>Dart's <c>BoxDecoration.lerp</c>; like Dart's, the result has no
    /// <see cref="BackgroundBlendMode"/>.</remarks>
    public static BoxDecoration? Lerp(BoxDecoration? a, BoxDecoration? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        if (a is null)
        {
            return b!.Scale(t);
        }

        if (b is null)
        {
            return a.Scale(1.0 - t);
        }

        if (t == 0.0)
        {
            return a;
        }

        if (t == 1.0)
        {
            return b;
        }

        return new BoxDecoration(
            Color: LerpColor(a.Color, b.Color, t),
            Image: DecorationImage.Lerp(a.Image, b.Image, t),
            Border: BoxBorder.Lerp(a.Border, b.Border, t),
            BorderRadius: BorderRadiusGeometry.Lerp(a.BorderRadius, b.BorderRadius, t),
            BoxShadow: Rendering.BoxShadow.LerpList(a.BoxShadow, b.BoxShadow, t),
            Gradient: Plumix.Rendering.Gradient.Lerp(a.Gradient, b.Gradient, t),
            Shape: t < 0.5 ? a.Shape : b.Shape);
    }

    public bool Equals(BoxDecoration? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null
               && Nullable.Equals(other.Color, Color)
               && Equals(other.Image, Image)
               && Equals(other.Border, Border)
               && Nullable.Equals(other.BorderRadius, BorderRadius)
               && ShadowList.Equals(other.BoxShadow, BoxShadow)
               && Equals(other.Gradient, Gradient)
               && other.BackgroundBlendMode == BackgroundBlendMode
               && other.Shape == Shape;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Color,
            Image,
            Border,
            BorderRadius,
            BoxShadow is null ? (int?)null : ShadowList.GetHashCode(BoxShadow),
            Gradient,
            BackgroundBlendMode,
            Shape);
    }

    internal static Color? LerpColor(Color? a, Color? b, double t) => Plumix.UI.Color.Lerp(a, b, t);

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        ArgumentNullException.ThrowIfNull(properties);
        properties.DefaultDiagnosticsTreeStyle = DiagnosticsTreeStyle.Whitespace;
        properties.EmptyBodyDescription = "<no decorations specified>";

        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<DecorationImage>(
            "image",
            Image,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxBorder>(
            "border",
            Border,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BorderRadiusGeometry?>(
            "borderRadius",
            BorderRadius,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new IterableProperty<BoxShadow>(
            "boxShadow",
            BoxShadow,
            defaultValue: DiagnosticsDefaults.NullValue,
            style: DiagnosticsTreeStyle.Whitespace));
        properties.Add(new DiagnosticsProperty<Gradient>(
            "gradient",
            Gradient,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BoxShape>("shape", Shape, defaultValue: BoxShape.Rectangle));
    }

    public override bool HitTest(Size size, Offset position, TextDirection? textDirection = null)
    {
        var bounds = Offset.Zero & size;
        if (Constants.KDebugMode && !bounds.Contains(position))
        {
            throw new AssertionError($"The hit-test position {position} is outside the box {size}.");
        }

        switch (Shape)
        {
            case BoxShape.Rectangle:
                if (BorderRadius is { } borderRadius)
                {
                    return borderRadius.Resolve(textDirection).ToRRect(bounds).Contains(position);
                }

                return true;
            case BoxShape.Circle:
                // Circles are inscribed into our smallest dimension.
                Offset center = bounds.Center;
                double deltaX = position.Dx - center.Dx;
                double deltaY = position.Dy - center.Dy;
                double radius = Math.Min(size.Width, size.Height) / 2.0;
                // Comparing squared distances avoids computing the square root.
                return (deltaX * deltaX) + (deltaY * deltaY) <= radius * radius;
            default:
                return true;
        }
    }

    public override BoxPainter CreateBoxPainter(Action? onChanged = null)
    {
        if (Constants.KDebugMode && onChanged is null && Image is not null)
        {
            throw new AssertionError("A BoxDecoration with an image needs an onChanged callback.");
        }

        return new BoxDecorationPainter(this, onChanged);
    }
}

// Dart parity source: flutter/packages/flutter/lib/src/painting/box_decoration.dart (_BoxDecorationPainter)
/// <summary>An object that paints a <see cref="BoxDecoration"/> into a canvas.</summary>
internal sealed class BoxDecorationPainter : BoxPainter
{
    private readonly BoxDecoration _decoration;
    private Paint? _cachedBackgroundPaint;
    private Rect? _rectForCachedBackgroundPaint;
    private DecorationImagePainter? _imagePainter;

    public BoxDecorationPainter(BoxDecoration decoration, Action? onChanged = null) : base(onChanged)
    {
        _decoration = decoration;
    }

    private Paint GetBackgroundPaint(Rect rect, TextDirection? textDirection)
    {
        if (Constants.KDebugMode && _decoration.Gradient is null && _rectForCachedBackgroundPaint is not null)
        {
            throw new AssertionError();
        }

        if (_cachedBackgroundPaint is null
            || (_decoration.Gradient is not null && _rectForCachedBackgroundPaint != rect))
        {
            var paint = new Paint();
            if (_decoration.BackgroundBlendMode is { } blendMode)
            {
                paint.BlendMode = blendMode;
            }

            if (_decoration.Color is { } color)
            {
                paint.Color = color;
            }

            if (_decoration.Gradient is { } gradient)
            {
                paint.Shader = gradient.CreateShader(rect, textDirection);
                _rectForCachedBackgroundPaint = rect;
            }

            _cachedBackgroundPaint = paint;
        }

        return _cachedBackgroundPaint;
    }

    private void PaintBox(Canvas canvas, Rect rect, Paint paint, TextDirection? textDirection)
    {
        switch (_decoration.Shape)
        {
            case BoxShape.Circle:
                if (Constants.KDebugMode && _decoration.BorderRadius is not null)
                {
                    throw new AssertionError(BoxDecoration.CircleBorderRadiusMessage);
                }

                Offset center = rect.Center;
                double radius = rect.ShortestSide / 2.0;
                canvas.DrawCircle(center, radius, paint);
                break;
            case BoxShape.Rectangle:
                if (_decoration.BorderRadius is not { } borderRadius || borderRadius == BorderRadius.Zero)
                {
                    canvas.DrawRect(rect, paint);
                }
                else
                {
                    canvas.DrawRRect(borderRadius.Resolve(textDirection).ToRRect(rect), paint);
                }

                break;
        }
    }

    private void PaintShadows(Canvas canvas, Rect rect, TextDirection? textDirection)
    {
        if (_decoration.BoxShadow is not { } boxShadows)
        {
            return;
        }

        foreach (BoxShadow boxShadow in boxShadows)
        {
            Paint paint = boxShadow.ToPaint();
            Rect bounds = ShapeDecorationPainter.ShiftInflate(rect, boxShadow);
            bool clipOuter = Constants.KDebugMode
                             && RenderingDebug.DisableShadows
                             && boxShadow.BlurStyle == BlurStyle.Outer;
            if (clipOuter)
            {
                canvas.Save();
                canvas.ClipRect(bounds);
            }

            PaintBox(canvas, bounds, paint, textDirection);
            if (clipOuter)
            {
                canvas.Restore();
            }
        }
    }

    private void PaintBackgroundColor(Canvas canvas, Rect rect, TextDirection? textDirection)
    {
        if (_decoration.Color is not null || _decoration.Gradient is not null)
        {
            // When border is filled, the rect is reduced to avoid anti-aliasing
            // rounding error leaking the background color around the clipped shape.
            Rect adjustedRect = AdjustedRectOnOutlinedBorder(rect, textDirection);
            PaintBox(canvas, adjustedRect, GetBackgroundPaint(rect, textDirection), textDirection);
        }
    }

    private static double CalculateAdjustedSide(BorderSide side)
    {
        if (side.Color.Alpha == 255 && side.Style == BorderStyle.Solid)
        {
            return side.StrokeInset;
        }

        return 0;
    }

    private Rect AdjustedRectOnOutlinedBorder(Rect rect, TextDirection? textDirection)
    {
        switch (_decoration.Border)
        {
            case null:
                return rect;
            case Border border:
                return Deflate(
                    rect,
                    CalculateAdjustedSide(border.Left) / 2.0,
                    CalculateAdjustedSide(border.Top) / 2.0,
                    CalculateAdjustedSide(border.Right) / 2.0,
                    CalculateAdjustedSide(border.Bottom) / 2.0);
            case BorderDirectional directional when textDirection is not null:
                BorderSide leftSide = textDirection == TextDirection.Rtl ? directional.End : directional.Start;
                BorderSide rightSide = textDirection == TextDirection.Rtl ? directional.Start : directional.End;
                return Deflate(
                    rect,
                    CalculateAdjustedSide(leftSide) / 2.0,
                    CalculateAdjustedSide(directional.Top) / 2.0,
                    CalculateAdjustedSide(rightSide) / 2.0,
                    CalculateAdjustedSide(directional.Bottom) / 2.0);
            default:
                return rect;
        }
    }

    private static Rect Deflate(Rect rect, double left, double top, double right, double bottom) =>
        Rect.FromLTRB(rect.Left + left, rect.Top + top, rect.Right - right, rect.Bottom - bottom);

    private void PaintBackgroundImage(Canvas canvas, Rect rect, ImageConfiguration configuration)
    {
        if (_decoration.Image is null)
        {
            return;
        }

        _imagePainter ??= _decoration.Image.CreatePainter(HandleImageChanged);
        Plumix.UI.Path? clipPath = null;
        switch (_decoration.Shape)
        {
            case BoxShape.Circle:
                if (Constants.KDebugMode && _decoration.BorderRadius is not null)
                {
                    throw new AssertionError(BoxDecoration.CircleBorderRadiusMessage);
                }

                Offset center = rect.Center;
                double radius = rect.ShortestSide / 2.0;
                Rect square = Rect.FromCircle(center, radius);
                clipPath = new Plumix.UI.Path();
                clipPath.AddOval(square);
                break;
            case BoxShape.Rectangle:
                if (_decoration.BorderRadius is { } borderRadius)
                {
                    clipPath = new Plumix.UI.Path();
                    clipPath.AddRRect(borderRadius.Resolve(configuration.TextDirection).ToRRect(rect));
                }

                break;
        }

        _imagePainter.Paint(canvas, rect, clipPath, configuration);
    }

    public override void Dispose()
    {
        _imagePainter?.Dispose();
        _imagePainter = null;
    }

    /// <summary>Paint the box decoration into the given location on the given canvas.</summary>
    public override void Paint(
        Canvas canvas,
        Offset offset,
        ImageConfiguration configuration)
    {
        if (Constants.KDebugMode && configuration.Size is null)
        {
            throw new AssertionError("A BoxDecoration painter needs an ImageConfiguration with a size.");
        }

        var rect = offset & (configuration.Size ?? default);
        TextDirection? textDirection = configuration.TextDirection;
        PaintShadows(canvas, rect, textDirection);
        PaintBackgroundColor(canvas, rect, textDirection);
        PaintBackgroundImage(canvas, rect, configuration);
        _decoration.Border?.Paint(
            canvas,
            rect,
            configuration.TextDirection,
            _decoration.Shape,
            _decoration.BorderRadius?.Resolve(textDirection));
    }

    public override string ToString() => $"BoxPainter for {_decoration}";

    private void HandleImageChanged()
    {
        OnChanged?.Invoke();
    }
}
