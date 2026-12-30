using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Painting;

// Dart parity source: flutter/packages/flutter/lib/src/painting/flutter_logo.dart

/// <summary>Possible ways to draw Flutter's logo.</summary>
public enum FlutterLogoStyle
{
    /// <summary>Show only Flutter's logo, not the "Flutter" label.</summary>
    MarkOnly,

    /// <summary>Show Flutter's logo on the left, and the "Flutter" label to its right.</summary>
    Horizontal,

    /// <summary>Show Flutter's logo above the "Flutter" label.</summary>
    Stacked,
}

/// <summary>An immutable description of how to paint Flutter's logo.</summary>
public sealed record FlutterLogoDecoration : Decoration
{
    // The following are set when lerping, to represent states that can't be
    // represented by the constructor.
    private readonly double _position; // -1.0 for stacked, 1.0 for horizontal, 0.0 for no logo
    private readonly double _opacity; // 0.0 .. 1.0

    /// <summary>Creates a decoration that knows how to paint Flutter's logo.</summary>
    /// <param name="textColor">The color of the "Flutter" label; 0xFF757575 by default.</param>
    /// <param name="style">Whether and where to draw the "Flutter" text.</param>
    /// <param name="margin">How far to inset the logo from the edge of the container.</param>
    public FlutterLogoDecoration(
        Color? textColor = null,
        FlutterLogoStyle style = FlutterLogoStyle.MarkOnly,
        EdgeInsets margin = default)
        : this(
            textColor ?? new Color(0xFF757575),
            style,
            margin,
            style switch
            {
                FlutterLogoStyle.MarkOnly => 0.0,
                FlutterLogoStyle.Horizontal => 1.0,
                _ => -1.0,
            },
            1.0)
    {
    }

    private FlutterLogoDecoration(
        Color textColor,
        FlutterLogoStyle style,
        EdgeInsets margin,
        double position,
        double opacity)
    {
        TextColor = textColor;
        Style = style;
        Margin = margin;
        _position = position;
        _opacity = opacity;
    }

    /// <summary>The color used to paint the "Flutter" text on the logo, if there is any.</summary>
    public Color TextColor { get; }

    /// <summary>Whether and where to draw the "Flutter" text. By default, only the logo itself is drawn.</summary>
    // This property isn't actually used when painting. It's only really used to
    // set the internal _position field.
    public FlutterLogoStyle Style { get; }

    /// <summary>How far to inset the logo from the edge of the container.</summary>
    public EdgeInsets Margin { get; }

    internal double Position => _position;

    internal double Opacity => _opacity;

    private bool InTransition => _opacity != 1.0 || (_position != -1.0 && _position != 0.0 && _position != 1.0);

    public override bool DebugAssertIsValid()
    {
        DebugAssertions.Assert(double.IsFinite(_position) && _opacity >= 0.0 && _opacity <= 1.0);
        return true;
    }

    public override bool IsComplex => !InTransition;

    /// <summary>
    /// Linearly interpolate between two Flutter logo descriptions, fading one in or out when the other is null.
    /// </summary>
    public static FlutterLogoDecoration? Lerp(FlutterLogoDecoration? a, FlutterLogoDecoration? b, double t)
    {
        DebugAssertions.Assert(a is null || a.DebugAssertIsValid());
        DebugAssertions.Assert(b is null || b.DebugAssertIsValid());
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        if (a is null)
        {
            return new FlutterLogoDecoration(
                b!.TextColor, b.Style, b.Margin * t, b._position, b._opacity * Math.Clamp(t, 0.0, 1.0));
        }

        if (b is null)
        {
            return new FlutterLogoDecoration(
                a.TextColor, a.Style, a.Margin * t, a._position, a._opacity * Math.Clamp(1.0 - t, 0.0, 1.0));
        }

        if (t == 0.0)
        {
            return a;
        }

        if (t == 1.0)
        {
            return b;
        }

        return new FlutterLogoDecoration(
            Color.Lerp(a.TextColor, b.TextColor, t)!,
            t < 0.5 ? a.Style : b.Style,
            EdgeInsets.Lerp(a.Margin, b.Margin, t)!.Value,
            a._position + ((b._position - a._position) * t),
            Math.Clamp(a._opacity + ((b._opacity - a._opacity) * t), 0.0, 1.0));
    }

    public override Decoration? LerpFrom(Decoration? a, double t)
    {
        DebugAssertions.Assert(DebugAssertIsValid());
        return a is null or FlutterLogoDecoration ? Lerp((FlutterLogoDecoration?)a, this, t) : base.LerpFrom(a, t);
    }

    public override Decoration? LerpTo(Decoration? b, double t)
    {
        DebugAssertions.Assert(DebugAssertIsValid());
        return b is null or FlutterLogoDecoration ? Lerp(this, (FlutterLogoDecoration?)b, t) : base.LerpTo(b, t);
    }

    // Dart: "better hit testing" is an upstream TODO.
    public override bool HitTest(Size size, Offset position, TextDirection? textDirection = null) => true;

    public override BoxPainter CreateBoxPainter(Action? onChanged = null)
    {
        DebugAssertions.Assert(DebugAssertIsValid());
        return new FlutterLogoPainter(this);
    }

    public override Path GetClipPath(Rect rect, TextDirection textDirection)
    {
        var path = new Path();
        path.AddRect(rect);
        return path;
    }

    public bool Equals(FlutterLogoDecoration? other) =>
        other is not null
        && other.TextColor == TextColor
        && other._position == _position
        && other._opacity == _opacity;

    public override int GetHashCode() => HashCode.Combine(TextColor, _position, _opacity);

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new ColorProperty("textColor", TextColor));
        properties.Add(new EnumProperty<FlutterLogoStyle>("style", Style));
        if (InTransition)
        {
            properties.Add(DiagnosticsNode.Message(
                $"transition {FoundationDebug.DebugFormatDouble(_position)}:"
                + FoundationDebug.DebugFormatDouble(_opacity)));
        }
    }
}

/// <summary>An object that paints a <see cref="FlutterLogoDecoration"/>.</summary>
/// <remarks>Dart's <c>_FlutterLogoPainter</c>.</remarks>
internal sealed class FlutterLogoPainter : BoxPainter
{
    private readonly FlutterLogoDecoration _config;

    // these are configured assuming a font size of 100.0.
    private readonly TextPainter _textPainter;
    private readonly Rect _textBoundingRect;

    public FlutterLogoPainter(FlutterLogoDecoration config)
    {
        DebugAssertions.Assert(config.DebugAssertIsValid());
        _config = config;

        const string label = "Flutter";
        _textPainter = new TextPainter(
            text: new TextSpan(
                text: label,
                style: new TextStyle(
                    Color: _config.TextColor,
                    FontFamily: "Roboto",
                    // 247 is the height of the F when the fontSize is 350, assuming device pixel ratio 1.0
                    FontSize: 100.0 * 350.0 / 247.0,
                    FontWeight: FontWeight.W300,
                    TextBaseline: TextBaseline.Alphabetic)),
            textDirection: TextDirection.Ltr);
        _textPainter.Layout();
        TextBox textSize = _textPainter
            .GetBoxesForSelection(new TextSelection(0, label.Length))
            .Single();
        _textBoundingRect = Rect.FromLTRB(textSize.Left, textSize.Top, textSize.Right, textSize.Bottom);
    }

    public override void Dispose()
    {
        _textPainter.Dispose();
        base.Dispose();
    }

    // This class contains a lot of magic numbers. They were derived from the
    // values in the SVG files exported from the original artwork source.

    private static Path PathOf(params ReadOnlySpan<(double X, double Y)> points)
    {
        var path = new Path();
        path.MoveTo(points[0].X, points[0].Y);
        foreach ((double x, double y) in points[1..])
        {
            path.LineTo(x, y);
        }

        return path;
    }

    private static void PaintLogo(Canvas canvas, Rect rect)
    {
        // Our points are in a coordinate space that's 166 pixels wide and 202 pixels high.
        // First, transform the rectangle so that our coordinate space is a square 202 pixels
        // to a side, with the top left at the origin.
        canvas.Save();
        canvas.Translate(rect.Left, rect.Top);
        canvas.Scale(rect.Width / 202.0, rect.Height / 202.0);
        // Next, offset it some more so that the 166 horizontal pixels are centered
        // in that square (as opposed to being on the left side of it). This means
        // that if we draw in the rectangle from 0,0 to 166,202, we are drawing in
        // the center of the given rect.
        canvas.Translate((202.0 - 166.0) / 2.0, 0.0);

        // Set up the styles.
        var lightPaint = new Paint { Color = new Color(0xFF54C5F8) };
        var mediumPaint = new Paint { Color = new Color(0xFF29B6F6) };
        var darkPaint = new Paint { Color = new Color(0xFF01579B) };

        Shader triangleGradient = GradientShader.Linear(
            new Offset(87.2623 + 37.9092, 28.8384 + 123.4389),
            new Offset(42.9205 + 37.9092, 35.0952 + 123.4389),
            [new Color(0x001A237E), new Color(0x661A237E)]);
        var trianglePaint = new Paint { Shader = triangleGradient };

        // Draw the basic shape.
        Path topBeam = PathOf((37.7, 128.9), (9.8, 101.0), (100.4, 10.4), (156.2, 10.4));
        canvas.DrawPath(topBeam, lightPaint);

        Path middleBeam = PathOf((156.2, 94.0), (100.4, 94.0), (78.5, 115.9), (106.4, 143.8));
        canvas.DrawPath(middleBeam, lightPaint);

        Path bottomBeam = PathOf((79.5, 170.7), (100.4, 191.6), (156.2, 191.6), (107.4, 142.8));
        canvas.DrawPath(bottomBeam, darkPaint);

        // The overlap between middle and bottom beam.
        canvas.Save();
        canvas.Transform(Matrix4.FromList(
        [
            // careful, this is in _column_-major order
            0.7071, -0.7071, 0.0, 0.0,
            0.7071, 0.7071, 0.0, 0.0,
            0.0, 0.0, 1.0, 0.0,
            -77.697, 98.057, 0.0, 1.0,
        ]));
        canvas.DrawRect(Rect.FromLTWH(59.8, 123.1, 39.4, 39.4), mediumPaint);
        canvas.Restore();

        // The gradients below the middle beam on top of the bottom beam.
        Path triangle = PathOf((79.5, 170.7), (120.9, 156.4), (107.4, 142.8));
        canvas.DrawPath(triangle, trianglePaint);

        canvas.Restore();
    }

    public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
    {
        double position = _config.Position;
        double opacity = _config.Opacity;
        offset += _config.Margin.TopLeft;
        Size canvasSize = _config.Margin.DeflateSize(configuration.Size!.Value);
        if (canvasSize.IsEmpty)
        {
            return;
        }

        Size logoSize = position switch
        {
            > 0.0 => new Size(820.0, 232.0), // horizontal style
            < 0.0 => new Size(252.0, 306.0), // stacked style
            _ => new Size(202.0, 202.0), // only the mark
        };
        FittedSizes fittedSize = BoxFitUtils.ApplyBoxFit(BoxFit.Contain, logoSize, canvasSize);
        DebugAssertions.Assert(fittedSize.Source == logoSize);
        Rect rect = Alignment.Center.Inscribe(fittedSize.Destination, offset & canvasSize);
        double centerSquareHeight = canvasSize.ShortestSide;
        Rect centerSquare = Rect.FromLTWH(
            offset.Dx + ((canvasSize.Width - centerSquareHeight) / 2.0),
            offset.Dy + ((canvasSize.Height - centerSquareHeight) / 2.0),
            centerSquareHeight,
            centerSquareHeight);

        Rect logoTargetSquare;
        if (position > 0.0)
        {
            // horizontal style
            logoTargetSquare = Rect.FromLTWH(rect.Left, rect.Top, rect.Height, rect.Height);
        }
        else if (position < 0.0)
        {
            // stacked style
            double logoHeight = rect.Height * 191.0 / 306.0;
            logoTargetSquare = Rect.FromLTWH(
                rect.Left + ((rect.Width - logoHeight) / 2.0),
                rect.Top,
                logoHeight,
                logoHeight);
        }
        else
        {
            // only the mark
            logoTargetSquare = centerSquare;
        }

        Rect logoSquare = Rect.Lerp(centerSquare, logoTargetSquare, Math.Abs(position));

        if (opacity < 1.0)
        {
            canvas.SaveLayer(
                offset & canvasSize,
                new Paint
                {
                    ColorFilter = new ColorFilter.Mode(
                        new Color(0xFFFFFFFF).WithValues(alpha: opacity),
                        BlendMode.Modulate),
                });
        }

        if (position > 0.0)
        {
            PaintHorizontalLabel(canvas, rect, logoSquare, position);
        }
        else if (position < 0.0)
        {
            PaintStackedLabel(canvas, logoTargetSquare, position);
        }

        PaintLogo(canvas, logoSquare);
        if (opacity < 1.0)
        {
            canvas.Restore();
        }
    }

    private void PaintHorizontalLabel(Canvas canvas, Rect rect, Rect logoSquare, double position)
    {
        double fontSize = 2.0 / 3.0 * logoSquare.Height * (1 - (10.4 * 2.0 / 202.0));
        double scale = fontSize / 100.0;
        // The position of text in rest position: 256.4 is the distance from the left edge to the left of the F
        // when the whole logo is 820.0 wide, 32 is the distance from the text bounding box edge to the left edge
        // of the F when the font size is 350.
        double finalLeftTextPosition = (256.4 / 820.0 * rect.Width) - (32.0 / 350.0 * fontSize);
        // The position of text when just starting the animation.
        double initialLeftTextPosition = (rect.Width / 2.0) - (_textBoundingRect.Width * scale);
        double left = initialLeftTextPosition + ((finalLeftTextPosition - initialLeftTextPosition) * position);
        var textOffset = new Offset(
            rect.Left + left,
            rect.Top + ((rect.Height - (_textBoundingRect.Height * scale)) / 2.0));
        canvas.Save();
        if (position < 1.0)
        {
            Offset center = logoSquare.Center;
            Path path = PathOf(
                (center.Dx, center.Dy),
                (center.Dx + rect.Width, center.Dy - rect.Width),
                (center.Dx + rect.Width, center.Dy + rect.Width));
            path.Close();
            canvas.ClipPath(path);
        }

        canvas.Translate(textOffset.Dx, textOffset.Dy);
        canvas.Scale(scale, scale);
        _textPainter.Paint(canvas, Offset.Zero);
        canvas.Restore();
    }

    private void PaintStackedLabel(Canvas canvas, Rect logoTargetSquare, double position)
    {
        double fontSize = 0.35 * logoTargetSquare.Height * (1 - (10.4 * 2.0 / 202.0));
        double scale = fontSize / 100.0;
        if (position > -1.0)
        {
            // This limits what the DrawRect call below is going to blend with.
            canvas.SaveLayer(_textBoundingRect, new Paint());
        }
        else
        {
            canvas.Save();
        }

        canvas.Translate(
            logoTargetSquare.Center.Dx - (_textBoundingRect.Width * scale / 2.0),
            logoTargetSquare.Bottom);
        canvas.Scale(scale, scale);
        _textPainter.Paint(canvas, Offset.Zero);
        if (position > -1.0)
        {
            double width = _textBoundingRect.Width;
            canvas.DrawRect(
                _textBoundingRect.Inflate(width * 0.5),
                new Paint
                {
                    BlendMode = BlendMode.Modulate,
                    Shader = GradientShader.Linear(
                        new Offset(width * -0.5, 0.0),
                        new Offset(width * 1.5, 0.0),
                        [
                            new Color(0xFFFFFFFF),
                            new Color(0xFFFFFFFF),
                            new Color(0x00FFFFFF),
                            new Color(0x00FFFFFF),
                        ],
                        [
                            0.0,
                            Math.Max(0.0, Math.Abs(position) - 0.1),
                            Math.Min(Math.Abs(position) + 0.1, 1.0),
                            1.0,
                        ]),
                });
        }

        canvas.Restore();
    }
}
