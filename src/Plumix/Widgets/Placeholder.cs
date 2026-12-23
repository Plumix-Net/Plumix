using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/placeholder.dart

internal sealed class PlaceholderPainter : CustomPainter
{
    public PlaceholderPainter(Color color, double strokeWidth)
    {
        Color = color;
        StrokeWidth = strokeWidth;
    }

    internal Color Color { get; }

    internal double StrokeWidth { get; }

    public override void Paint(Canvas canvas, Size size)
    {
        var paint = new Paint { Color = Color, Style = PaintingStyle.Stroke, StrokeWidth = StrokeWidth };
        var rect = Offset.Zero & size;
        var path = new Plumix.UI.Path();
        path.AddRect(rect);
        path.AddPolygon([rect.TopRight, rect.BottomLeft], close: false);
        path.AddPolygon([rect.TopLeft, rect.BottomRight], close: false);
        canvas.DrawPath(path, paint);
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        return oldDelegate is not PlaceholderPainter oldPainter
               || oldPainter.Color != Color
               || oldPainter.StrokeWidth != StrokeWidth;
    }

    public override bool? HitTest(Offset position) => false;
}

public sealed class Placeholder : StatelessWidget
{
    public static Color DefaultColor { get; } = Color.FromARGB(0xFF, 0x45, 0x5A, 0x64);

    public Placeholder(
        Color? color = null,
        double strokeWidth = 2.0,
        double fallbackWidth = 400.0,
        double fallbackHeight = 400.0,
        Widget? child = null,
        Key? key = null) : base(key)
    {
        Color = color ?? DefaultColor;
        StrokeWidth = strokeWidth;
        FallbackWidth = fallbackWidth;
        FallbackHeight = fallbackHeight;
        Child = child;
    }

    public Color Color { get; }

    public double StrokeWidth { get; }

    public double FallbackWidth { get; }

    public double FallbackHeight { get; }

    public Widget? Child { get; }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: new Color(0xFF455A64)));
        properties.Add(new DoubleProperty("strokeWidth", StrokeWidth, defaultValue: 2.0));
        properties.Add(new DoubleProperty("fallbackWidth", FallbackWidth, defaultValue: 400.0));
        properties.Add(new DoubleProperty("fallbackHeight", FallbackHeight, defaultValue: 400.0));
    }

    public override Widget Build(BuildContext context)
    {
        return new LimitedBox(
            maxWidth: FallbackWidth,
            maxHeight: FallbackHeight,
            child: new CustomPaint(
                size: new Size(double.PositiveInfinity, double.PositiveInfinity),
                painter: new PlaceholderPainter(Color, StrokeWidth),
                child: Child));
    }
}
