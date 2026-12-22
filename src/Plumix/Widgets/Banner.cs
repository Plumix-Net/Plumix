using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using BoxShadow = Plumix.Rendering.BoxShadow;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/banner.dart

public enum BannerLocation
{
    TopStart,
    TopEnd,
    BottomStart,
    BottomEnd,
}

public sealed class BannerPainter : CustomPainter
{
    public const double Offset = 40.0;
    public const double Height = 12.0;
    public static double BottomOffset => Offset + (Math.Sqrt(0.5) * Height);
    internal static Rect BannerRect { get; } = Rect.FromLTWH(-Offset, Offset - Height, Offset * 2.0, Height);
    internal static Color DefaultColor { get; } = Color.FromARGB(0xA0, 0xB7, 0x1C, 0x1C);
    public static TextStyle DefaultTextStyle { get; } = new(
        FontSize: Height * 0.85,
        Color: new Color(0xFFFFFFFF),
        FontWeight: FontWeight.W900,
        Height: 1.0);
    internal static BoxShadow DefaultShadow { get; } = new(
        color: Color.FromARGB(0x7F, 0, 0, 0),
        blurRadius: 6.0);

    private bool _prepared;
    private TextPainter? _textPainter;
    private Paint _paintShadow = null!;
    private Paint _paintBanner = null!;
    private bool _disposed;

    public BannerPainter(
        string message,
        TextDirection textDirection,
        BannerLocation location,
        TextDirection layoutDirection,
        Color? color = null,
        TextStyle? textStyle = null,
        BoxShadow? shadow = null) : base(PaintingBinding.Instance.SystemFonts)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        TextDirection = textDirection;
        Location = location;
        LayoutDirection = layoutDirection;
        Color = color ?? DefaultColor;
        TextStyle = textStyle ?? DefaultTextStyle;
        Shadow = shadow ?? DefaultShadow;
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchCreated("widgets", "BannerPainter", this);
        }
    }

    public string Message { get; }
    public TextDirection TextDirection { get; }
    public BannerLocation Location { get; }
    public TextDirection LayoutDirection { get; }
    public Color Color { get; }
    public TextStyle TextStyle { get; }
    public BoxShadow Shadow { get; }

    public double TranslationX(double width)
    {
        return (LayoutDirection, Location) switch
        {
            (TextDirection.Rtl, BannerLocation.TopStart) => width,
            (TextDirection.Ltr, BannerLocation.TopStart) => 0,
            (TextDirection.Rtl, BannerLocation.TopEnd) => 0,
            (TextDirection.Ltr, BannerLocation.TopEnd) => width,
            (TextDirection.Rtl, BannerLocation.BottomStart) => width - BottomOffset,
            (TextDirection.Ltr, BannerLocation.BottomStart) => BottomOffset,
            (TextDirection.Rtl, BannerLocation.BottomEnd) => BottomOffset,
            (TextDirection.Ltr, BannerLocation.BottomEnd) => width - BottomOffset,
            _ => 0,
        };
    }

    public double TranslationY(double height)
    {
        return Location is BannerLocation.BottomStart or BannerLocation.BottomEnd
            ? height - BottomOffset
            : 0;
    }

    public double Rotation => Math.PI / 4.0 * ((LayoutDirection, Location) switch
    {
        (TextDirection.Rtl, BannerLocation.TopStart or BannerLocation.BottomEnd) => 1,
        (TextDirection.Ltr, BannerLocation.TopStart or BannerLocation.BottomEnd) => -1,
        (TextDirection.Rtl, BannerLocation.BottomStart or BannerLocation.TopEnd) => -1,
        (TextDirection.Ltr, BannerLocation.BottomStart or BannerLocation.TopEnd) => 1,
        _ => 0,
    });

    public override void Paint(PaintingContext context, Size size)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_prepared)
        {
            Prepare();
        }

        Canvas canvas = context.Canvas;
        canvas.Translate(TranslationX(size.Width), TranslationY(size.Height));
        canvas.Rotate(Rotation);
        canvas.DrawRect(BannerRect, _paintShadow);
        canvas.DrawRect(BannerRect, _paintBanner);
        const double width = Offset * 2.0;
        _textPainter!.Layout(minWidth: width, maxWidth: width);
        _textPainter.Paint(
            canvas,
            BannerRect.TopLeft + new Offset(0.0, (BannerRect.Height - _textPainter.Height) / 2.0));
    }

    public bool ShouldRepaint(BannerPainter oldDelegate)
    {
        return Message != oldDelegate.Message
               || Location != oldDelegate.Location
               || Color != oldDelegate.Color
               || !Equals(TextStyle, oldDelegate.TextStyle);
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate) =>
        oldDelegate is not BannerPainter bannerPainter || ShouldRepaint(bannerPainter);

    public override bool? HitTest(Offset position) => false;

    public override void Dispose()
    {
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }
        _disposed = true;
        _textPainter?.Dispose();
        _textPainter = null;
    }

    private void Prepare()
    {
        _paintShadow = Shadow.ToPaint();
        _paintBanner = new Paint { Color = Color };
        _textPainter?.Dispose();
        _textPainter = new TextPainter(
            text: new TextSpan(style: TextStyle, text: Message),
            textAlign: TextAlign.Center,
            textDirection: TextDirection);
        _prepared = true;
    }
}

public sealed class Banner : StatefulWidget
{
    public Banner(
        string message,
        BannerLocation location,
        Widget? child = null,
        TextDirection? textDirection = null,
        TextDirection? layoutDirection = null,
        Color? color = null,
        TextStyle? textStyle = null,
        BoxShadow? shadow = null,
        Key? key = null) : base(key)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Location = location;
        Child = child;
        TextDirection = textDirection;
        LayoutDirection = layoutDirection;
        Color = color ?? BannerPainter.DefaultColor;
        TextStyle = textStyle ?? BannerPainter.DefaultTextStyle;
        Shadow = shadow ?? BannerPainter.DefaultShadow;
    }

    public Widget? Child { get; }
    public string Message { get; }
    public TextDirection? TextDirection { get; }
    public BannerLocation Location { get; }
    public TextDirection? LayoutDirection { get; }
    public Color Color { get; }
    public TextStyle TextStyle { get; }
    public BoxShadow Shadow { get; }

    public override State CreateState() => new BannerState();

    private sealed class BannerState : State<Banner>
    {
        private BannerPainter? _painter;

        private Banner CurrentWidget => (Banner)StateWidget;

        public override Widget Build(BuildContext context)
        {
            _painter?.Dispose();
            Plumix.UI.TextDirection? directionality = null;
            if (CurrentWidget.TextDirection is null || CurrentWidget.LayoutDirection is null)
            {
                directionality = Directionality.Of(context);
            }
            _painter = new BannerPainter(
                message: CurrentWidget.Message,
                textDirection: CurrentWidget.TextDirection ?? directionality!.Value,
                location: CurrentWidget.Location,
                layoutDirection: CurrentWidget.LayoutDirection ?? directionality!.Value,
                color: CurrentWidget.Color,
                textStyle: CurrentWidget.TextStyle,
                shadow: CurrentWidget.Shadow);
            return new CustomPaint(foregroundPainter: _painter, child: CurrentWidget.Child);
        }

        public override void Dispose()
        {
            _painter?.Dispose();
            base.Dispose();
        }
    }

}

public sealed class CheckedModeBanner : StatelessWidget
{
    public CheckedModeBanner(Widget child, Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
#if DEBUG
        return new Banner(
            message: "DEBUG",
            textDirection: TextDirection.Ltr,
            location: BannerLocation.TopEnd,
            child: Child);
#else
        return Child;
#endif
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        string message = Constants.KDebugMode ? "\"DEBUG\"" : "disabled";
        properties.Add(DiagnosticsNode.Message(message));
    }
}
