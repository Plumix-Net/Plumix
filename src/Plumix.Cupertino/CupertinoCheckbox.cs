using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/checkbox.dart

/// A macOS style checkbox.
///
/// The checkbox itself does not maintain any state. When the state of the checkbox changes, the
/// widget calls the <see cref="OnChanged"/> callback. The checkbox can optionally display three
/// values — true, false, and null — if <see cref="Tristate"/> is true; when <see cref="Value"/> is
/// null a dash is displayed.
public sealed class CupertinoCheckbox : StatefulWidget
{
    public CupertinoCheckbox(
        bool? value,
        Action<bool?>? onChanged,
        bool tristate = false,
        MouseCursor? mouseCursor = null,
        Color? activeColor = null,
        Color? inactiveColor = null,
        IWidgetStateProperty<Color?>? fillColor = null,
        Color? checkColor = null,
        Color? focusColor = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Size? tapTargetSize = null,
        string? semanticLabel = null,
        Key? key = null) : base(key)
    {
        if (!tristate && value is null)
        {
            throw new ArgumentException(
                "Checkbox value cannot be null when tristate is false.",
                nameof(value));
        }

        Value = value;
        OnChanged = onChanged;
        Tristate = tristate;
        MouseCursor = mouseCursor;
        ActiveColor = activeColor;
        _inactiveColor = inactiveColor;
        FillColor = fillColor;
        CheckColor = checkColor;
        FocusColor = focusColor;
        FocusNode = focusNode;
        Autofocus = autofocus;
        Side = side;
        Shape = shape;
        TapTargetSize = tapTargetSize;
        SemanticLabel = semanticLabel;
    }

    private readonly Color? _inactiveColor;

    /// Whether this checkbox is checked. When <see cref="Tristate"/> is true, a value of null
    /// corresponds to the mixed state.
    public bool? Value { get; }

    /// Called when the value of the checkbox should change. If null, the checkbox is displayed as
    /// disabled. When <see cref="Tristate"/> is true the callback cycles false => true => null.
    public Action<bool?>? OnChanged { get; }

    /// The cursor for a mouse pointer when it enters or is hovering over the widget. A
    /// <see cref="WidgetStateMouseCursor"/> resolves in the selected/focused/disabled states.
    public MouseCursor? MouseCursor { get; }

    /// The color to use when this checkbox is checked. Defaults to `CupertinoColors.activeBlue`.
    public Color? ActiveColor { get; }

    /// The color used to fill this checkbox, resolved in the selected/hovered/focused/disabled
    /// states. Takes precedence over <see cref="ActiveColor"/> when it resolves non-null.
    public IWidgetStateProperty<Color?>? FillColor { get; }

    /// The color used if the checkbox is inactive. Currently unused: <see cref="FillColor"/>
    /// controls the background color in all states, including when unselected.
    [Obsolete("Use FillColor instead. FillColor now manages the background color in all states. "
              + "Mirrors Flutter's deprecation after v3.24.0-0.2.pre.")]
    public Color? InactiveColor => _inactiveColor;

    /// The color to use for the check icon when this checkbox is checked.
    public Color? CheckColor { get; }

    /// If true, the checkbox's <see cref="Value"/> can be true, false, or null.
    public bool Tristate { get; }

    /// The color for the checkbox's border shadow when it has the input focus. If null, a paler
    /// form of the <see cref="ActiveColor"/> is used.
    public Color? FocusColor { get; }

    public FocusNode? FocusNode { get; }

    public bool Autofocus { get; }

    /// The color and width of the checkbox's border. A stateful side resolves in the
    /// pressed/selected/hovered/focused/disabled/error states; a plain side is only rendered when
    /// the checkbox's value is false, for backwards compatibility.
    public WidgetStateBorderSide? Side { get; }

    /// The shape of the checkbox. Defaults to a `RoundedRectangleBorder` with a circular corner
    /// radius of 4.0.
    public OutlinedBorder? Shape { get; }

    /// The tap target and layout size of the checkbox. If null, defaults to a square of
    /// <see cref="Width"/> pixels on desktop and `kMinInteractiveDimensionCupertino` on mobile.
    public Size? TapTargetSize { get; }

    /// The semantic label for the checkbox that is announced by screen readers.
    public string? SemanticLabel { get; }

    /// The width of a checkbox widget.
    public const double Width = 14.0;

    public override State CreateState() => new CupertinoCheckboxState();

    private sealed class CupertinoCheckboxState : ToggleableState<CupertinoCheckbox>
    {
        private readonly CupertinoCheckboxPainter _painter = new();
        private bool? _previousValue;

        public override void InitState()
        {
            base.InitState();
            _previousValue = Widget.Value;
        }

        public override void DidUpdateWidget(CupertinoCheckbox oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.Value != Widget.Value)
            {
                _previousValue = oldWidget.Value;
            }
        }

        public override void Dispose()
        {
            _painter.Dispose();
            base.Dispose();
        }

        public override Action<bool?>? OnChanged => Widget.OnChanged;

        public override bool Tristate => Widget.Tristate;

        public override bool? Value => Widget.Value;

        private WidgetStateProperty<Color> DefaultFillColor => WidgetStateProperty<Color>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return CupertinoColors.White.WithOpacity(0.5);
            }
            if (states.Contains(WidgetState.Selected))
            {
                return Widget.ActiveColor
                       ?? CupertinoDynamicColor.Resolve(CupertinoCheckboxPainter.KDefaultFillColor, Context);
            }
            return CupertinoColors.White;
        });

        private WidgetStateProperty<Color> DefaultCheckColor => WidgetStateProperty<Color>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled) && states.Contains(WidgetState.Selected))
            {
                return Widget.CheckColor
                       ?? CupertinoDynamicColor.Resolve(CupertinoCheckboxPainter.KDisabledCheckColor, Context);
            }
            if (states.Contains(WidgetState.Selected))
            {
                return Widget.CheckColor
                       ?? CupertinoDynamicColor.Resolve(CupertinoCheckboxPainter.KDefaultCheckColor, Context);
            }
            return CupertinoColors.White;
        });

        private WidgetStateProperty<BorderSide> DefaultSide => WidgetStateProperty<BorderSide>.ResolveWith(states =>
        {
            if ((states.Contains(WidgetState.Selected) || states.Contains(WidgetState.Focused))
                && !states.Contains(WidgetState.Disabled))
            {
                return new BorderSide(CupertinoColors.Transparent, 0.0);
            }
            if (states.Contains(WidgetState.Disabled))
            {
                return new BorderSide(
                    CupertinoDynamicColor.Resolve(CupertinoCheckboxPainter.KDisabledBorderColor, Context));
            }
            return new BorderSide(
                CupertinoDynamicColor.Resolve(CupertinoCheckboxPainter.KDefaultBorderColor, Context));
        });

        private static BorderSide? ResolveSide(WidgetStateBorderSide? side, IReadOnlySet<WidgetState> states)
        {
            // The wrapper carries Dart's `side is WidgetStateBorderSide` split: a stateful side
            // resolves with the states, a plain side only renders when not selected.
            return side?.Resolve(states);
        }

        public override Widget Build(BuildContext context)
        {
            // Colors need to be resolved in selected and non selected states separately.
            var activeStates = new HashSet<WidgetState>(States) { WidgetState.Selected };
            var inactiveStates = new HashSet<WidgetState>(States);
            inactiveStates.Remove(WidgetState.Selected);
            IReadOnlySet<WidgetState> currentStates = States;

            Color effectiveActiveColor = Widget.FillColor?.Resolve(activeStates)
                                         ?? DefaultFillColor.Resolve(activeStates);

            Color effectiveInactiveColor = Widget.FillColor?.Resolve(inactiveStates)
                                           ?? DefaultFillColor.Resolve(inactiveStates);

            BorderSide effectiveBorderSide = ResolveSide(Widget.Side, currentStates)
                                             ?? DefaultSide.Resolve(currentStates);

            Color effectiveFocusOverlayColor = Widget.FocusColor
                ?? HSLColor.FromColor(effectiveActiveColor.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity))
                    .WithLightness(CupertinoConstants.CupertinoFocusColorBrightness)
                    .WithSaturation(CupertinoConstants.CupertinoFocusColorSaturation)
                    .ToColor();

            WidgetStateProperty<MouseCursor> effectiveMouseCursor =
                WidgetStateProperty<MouseCursor>.ResolveWith(states =>
                    (Widget.MouseCursor is WidgetStateMouseCursor stateCursor
                        ? stateCursor.Resolve(states)
                        : Widget.MouseCursor)
                    ?? (PlatformDefaults.IsWeb && !states.Contains(WidgetState.Disabled)
                        ? SystemMouseCursors.Click
                        : SystemMouseCursors.Basic));

            Size effectiveSize = Widget.TapTargetSize
                ?? PlatformDefaults.TargetPlatform switch
                {
                    TargetPlatform.IOS or TargetPlatform.Android or TargetPlatform.Fuchsia =>
                        new Size(
                            CupertinoConstants.MinInteractiveDimensionCupertino,
                            CupertinoConstants.MinInteractiveDimensionCupertino),
                    _ => new Size(CupertinoCheckbox.Width, CupertinoCheckbox.Width),
                };

            _painter.Position = Position;
            _painter.Reaction = Reaction;
            _painter.FocusColor = effectiveFocusOverlayColor;
            _painter.DownPosition = DownPosition;
            _painter.IsFocused = currentStates.Contains(WidgetState.Focused);
            _painter.IsHovered = currentStates.Contains(WidgetState.Hovered);
            _painter.ActiveColor = effectiveActiveColor;
            _painter.InactiveColor = effectiveInactiveColor;
            _painter.CheckColor = DefaultCheckColor.Resolve(currentStates);
            _painter.Value = Value;
            _painter.PreviousValue = _previousValue;
            _painter.IsActive = Widget.OnChanged is not null;
            _painter.Shape = Widget.Shape
                             ?? new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(4.0));
            _painter.Side = effectiveBorderSide;
            _painter.Brightness = CupertinoTheme.Of(context).Brightness;

            return new Semantics(
                label: Widget.SemanticLabel,
                @checked: Widget.Value ?? false,
                mixed: Widget.Tristate ? Widget.Value is null : null,
                child: BuildToggleable(
                    mouseCursor: effectiveMouseCursor,
                    focusNode: Widget.FocusNode,
                    autofocus: Widget.Autofocus,
                    size: effectiveSize,
                    painter: _painter));
        }
    }
}

internal sealed class CupertinoCheckboxPainter : ToggleablePainter
{
    // Eyeballed from a checkbox on a physical Macbook Pro running macOS version 14.5.
    internal static readonly CupertinoDynamicColor KDisabledCheckColor = CupertinoDynamicColor.WithBrightness(
        color: Color.FromARGB(64, 0, 0, 0),
        darkColor: Color.FromARGB(64, 255, 255, 255));
    internal static readonly CupertinoDynamicColor KDisabledBorderColor = CupertinoDynamicColor.WithBrightness(
        color: Color.FromARGB(13, 0, 0, 0),
        darkColor: Color.FromARGB(13, 0, 0, 0));
    internal static readonly CupertinoDynamicColor KDefaultBorderColor = CupertinoDynamicColor.WithBrightness(
        color: Color.FromARGB(255, 209, 209, 214),
        darkColor: Color.FromARGB(50, 128, 128, 128));
    internal static readonly CupertinoDynamicColor KDefaultFillColor = CupertinoDynamicColor.WithBrightness(
        color: CupertinoColors.ActiveBlue,
        darkColor: Color.FromARGB(255, 50, 100, 215));
    internal static readonly CupertinoDynamicColor KDefaultCheckColor = CupertinoDynamicColor.WithBrightness(
        color: CupertinoColors.White,
        darkColor: Color.FromARGB(255, 222, 232, 248));
    internal const double KPressedOverlayOpacity = 0.15;
    // In dark mode, the fill color of a checkbox is an opacity gradient of the background color.
    internal static readonly IReadOnlyList<double> KDarkGradientOpacities = [0.14, 0.29];
    internal static readonly IReadOnlyList<double> KDisabledDarkGradientOpacities = [0.08, 0.14];

    private Color? _checkColor;
    private bool? _value;
    private bool? _previousValue;
    private OutlinedBorder? _shape;
    private BorderSide? _side;
    private Brightness? _brightness;

    public Color CheckColor
    {
        get => _checkColor!;
        set => SetField(ref _checkColor, value);
    }

    public bool? Value
    {
        get => _value;
        set => SetField(ref _value, value);
    }

    public bool? PreviousValue
    {
        get => _previousValue;
        set => SetField(ref _previousValue, value);
    }

    public OutlinedBorder Shape
    {
        get => _shape!;
        set => SetField(ref _shape, value);
    }

    public BorderSide? Side
    {
        get => _side;
        set => SetField(ref _side, value);
    }

    public Brightness? Brightness
    {
        get => _brightness;
        set => SetField(ref _brightness, value);
    }

    private static Rect OuterRectAt(Offset origin) =>
        Rect.FromLTWH(origin.Dx, origin.Dy, CupertinoCheckbox.Width, CupertinoCheckbox.Width);

    // The checkbox's border color if value == false, or its fill color when value == true or null.
    private Color ColorAt(bool value) => value && IsActive ? ActiveColor : InactiveColor;

    // White stroke used to paint the check and dash.
    private Paint CreateStrokePaint() => new()
    {
        Color = CheckColor,
        Style = PaintingStyle.Stroke,
        StrokeWidth = 2.0,
        StrokeCap = StrokeCap.Round,
    };

    private void PaintInterior(PaintingContext context, Rect outer, Paint paint)
    {
        if (Shape.PreferPaintInterior)
        {
            Shape.PaintInterior(context, outer, paint);
        }
        else
        {
            context.Canvas.DrawPath(Shape.GetOuterPath(outer), paint);
        }
    }

    // Draw a gradient from the top to the bottom of the checkbox.
    private void DrawFillGradient(PaintingContext context, Rect outer, Color topColor, Color bottomColor)
    {
        var fillGradient = new LinearGradient(
            begin: Alignment.TopCenter,
            end: Alignment.BottomCenter,
            // Eyeballed from a checkbox on a physical Macbook Pro running macOS version 14.5.
            colors: [topColor, bottomColor]);
        PaintInterior(context, outer, new Paint { Shader = fillGradient.CreateShader(outer) });
    }

    private void DrawBox(PaintingContext context, Rect outer, Paint paint, BorderSide? side, bool value)
    {
        // Draw a gradient in dark mode except when the checkbox is enabled and checked.
        if (Brightness == Plumix.UI.Brightness.Dark && !(IsActive && value))
        {
            DrawFillGradient(
                context,
                outer,
                paint.Color.WithOpacity(IsActive ? KDarkGradientOpacities[0] : KDisabledDarkGradientOpacities[0]),
                paint.Color.WithOpacity(IsActive ? KDarkGradientOpacities[1] : KDisabledDarkGradientOpacities[1]));
        }
        else
        {
            PaintInterior(context, outer, paint);
        }

        if (side is not null)
        {
            Shape.CopyWith(side: side).Paint(context, outer);
        }
    }

    private static void DrawCheck(Canvas canvas, Offset origin, Paint paint)
    {
        var path = new Plumix.UI.Path();
        // The ratios for the offsets below were found from looking at the checkbox
        // examples on in the HIG docs. The distance from the needed point to the
        // edge was measured, then divided by the total width.
        var start = new Offset(CupertinoCheckbox.Width * 0.22, CupertinoCheckbox.Width * 0.54);
        var mid = new Offset(CupertinoCheckbox.Width * 0.40, CupertinoCheckbox.Width * 0.75);
        var end = new Offset(CupertinoCheckbox.Width * 0.78, CupertinoCheckbox.Width * 0.25);
        path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
        path.LineTo(origin.Dx + mid.Dx, origin.Dy + mid.Dy);
        path.MoveTo(origin.Dx + mid.Dx, origin.Dy + mid.Dy);
        path.LineTo(origin.Dx + end.Dx, origin.Dy + end.Dy);
        canvas.DrawPath(path, paint);
    }

    private static void DrawDash(Canvas canvas, Offset origin, Paint paint)
    {
        // From measuring the checkbox example in the HIG docs, the dash was found
        // to be half the total width, centered in the middle.
        var start = new Offset(CupertinoCheckbox.Width * 0.25, CupertinoCheckbox.Width * 0.5);
        var end = new Offset(CupertinoCheckbox.Width * 0.75, CupertinoCheckbox.Width * 0.5);
        canvas.DrawLine(origin + start, origin + end, paint);
    }

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        Paint strokePaint = CreateStrokePaint();
        var origin = new Offset(
            (size.Width / 2.0) - (CupertinoCheckbox.Width / 2.0),
            (size.Height / 2.0) - (CupertinoCheckbox.Width / 2.0));
        Rect outer = OuterRectAt(origin);
        var paint = new Paint { Color = ColorAt(Value ?? true) };

        DrawBox(context, outer, paint, Side, Value ?? true);
        switch (Value)
        {
            case true:
                DrawCheck(canvas, origin, strokePaint);
                break;
            case null:
                DrawDash(canvas, origin, strokePaint);
                break;
        }

        // The checkbox's opacity changes when pressed.
        if (DownPosition is not null)
        {
            var pressedPaint = new Paint
            {
                Color = Brightness == Plumix.UI.Brightness.Light
                    ? CupertinoColors.Black.WithOpacity(KPressedOverlayOpacity)
                    : CupertinoColors.White.WithOpacity(KPressedOverlayOpacity),
            };
            PaintInterior(context, outer, pressedPaint);
        }

        if (IsFocused)
        {
            Rect focusOuter = outer.Inflate(1);
            var borderPaint = new Paint
            {
                Color = FocusColor,
                Style = PaintingStyle.Stroke,
                StrokeWidth = 3.5,
            };
            DrawBox(context, focusOuter, borderPaint, Side, Value ?? true);
        }
    }
}
