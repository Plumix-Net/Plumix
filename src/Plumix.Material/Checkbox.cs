using Plumix;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/checkbox.dart

public sealed class Checkbox : StatefulWidget
{
    private readonly CheckboxType _checkboxType;

    private enum CheckboxType
    {
        Material,
        Adaptive
    }

    public const double Width = 18.0;

    public Checkbox(
        bool? value,
        Action<bool?>? onChanged,
        bool tristate = false,
        MouseCursor? mouseCursor = null,
        Color? activeColor = null,
        IWidgetStateProperty<Color?>? fillColor = null,
        Color? checkColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        double? splashRadius = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        VisualDensity? visualDensity = null,
        OutlinedBorder? shape = null,
        WidgetStateBorderSide? side = null,
        bool isError = false,
        string? semanticLabel = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Key? key = null,
        EdgeInsets? markInsets = null) : this(
            value: value,
            onChanged: onChanged,
            tristate: tristate,
            mouseCursor: mouseCursor,
            activeColor: activeColor,
            fillColor: fillColor,
            checkColor: checkColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            overlayColor: overlayColor,
            splashRadius: splashRadius,
            materialTapTargetSize: materialTapTargetSize,
            visualDensity: visualDensity,
            shape: shape,
            side: side,
            isError: isError,
            semanticLabel: semanticLabel,
            focusNode: focusNode,
            autofocus: autofocus,
            checkboxType: CheckboxType.Material,
            markInsets: markInsets,
            key: key)
    {
    }

    private Checkbox(
        bool? value,
        Action<bool?>? onChanged,
        bool tristate,
        MouseCursor? mouseCursor,
        Color? activeColor,
        IWidgetStateProperty<Color?>? fillColor,
        Color? checkColor,
        Color? focusColor,
        Color? hoverColor,
        IWidgetStateProperty<Color?>? overlayColor,
        double? splashRadius,
        MaterialTapTargetSize? materialTapTargetSize,
        VisualDensity? visualDensity,
        OutlinedBorder? shape,
        WidgetStateBorderSide? side,
        bool isError,
        string? semanticLabel,
        FocusNode? focusNode,
        bool autofocus,
        CheckboxType checkboxType,
        EdgeInsets? markInsets,
        Key? key) : base(key)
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
        FillColor = fillColor;
        CheckColor = checkColor;
        FocusColor = focusColor;
        HoverColor = hoverColor;
        OverlayColor = overlayColor;
        SplashRadius = splashRadius;
        MaterialTapTargetSize = materialTapTargetSize;
        VisualDensity = visualDensity;
        Shape = shape;
        Side = side;
        IsError = isError;
        SemanticLabel = semanticLabel;
        FocusNode = focusNode;
        Autofocus = autofocus;
        MarkInsets = markInsets;
        _checkboxType = checkboxType;
    }

    public bool? Value { get; }

    public Action<bool?>? OnChanged { get; }

    public bool Tristate { get; }

    public MouseCursor? MouseCursor { get; }

    public Color? ActiveColor { get; }

    public IWidgetStateProperty<Color?>? FillColor { get; }

    public Color? CheckColor { get; }

    public Color? FocusColor { get; }

    public Color? HoverColor { get; }

    public IWidgetStateProperty<Color?>? OverlayColor { get; }

    public double? SplashRadius { get; }

    public MaterialTapTargetSize? MaterialTapTargetSize { get; }

    public VisualDensity? VisualDensity { get; }

    public OutlinedBorder? Shape { get; }

    public WidgetStateBorderSide? Side { get; }

    public bool IsError { get; }

    public string? SemanticLabel { get; }

    public FocusNode? FocusNode { get; }

    public bool Autofocus { get; }

    /// <summary>
    /// The insets applied around the check mark when the checkbox is checked or in its indeterminate
    /// (tristate) state.
    /// </summary>
    /// <remarks>
    /// This insets the check mark inward; the size of the checkbox box itself is not affected. The check
    /// mark and its stroke shrink to fit the remaining space, so the mark stays proportional. Its size is
    /// the smaller of the remaining width and height, and it is centered in the remaining space, so an
    /// inset on one axis also shrinks it on the other. For example, <c>EdgeInsets.Only(left: 9.0)</c>
    /// draws a half-size mark centered in the right half of the box.
    /// <para>
    /// On iOS and macOS, when using <see cref="Adaptive"/>, this property has no effect, because the
    /// checkbox delegates to <see cref="CupertinoCheckbox"/>, which does not support insets.
    /// </para>
    /// <para>
    /// Must be non-negative. If the horizontal or vertical insets are greater than or equal to the
    /// checkbox size, the check mark or indeterminate dash is not painted.
    /// </para>
    /// <para>
    /// If null, <see cref="CheckboxThemeData.MarkInsets"/> is used. If that is also null, it defaults to
    /// <see cref="EdgeInsets.Zero"/> and the check mark renders at full size.
    /// </para>
    /// </remarks>
    public EdgeInsets? MarkInsets { get; }

    public static Checkbox Adaptive(
        bool? value,
        Action<bool?>? onChanged,
        bool tristate = false,
        MouseCursor? mouseCursor = null,
        Color? activeColor = null,
        IWidgetStateProperty<Color?>? fillColor = null,
        Color? checkColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        double? splashRadius = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        VisualDensity? visualDensity = null,
        OutlinedBorder? shape = null,
        WidgetStateBorderSide? side = null,
        bool isError = false,
        string? semanticLabel = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Key? key = null,
        EdgeInsets? markInsets = null)
    {
        return new Checkbox(
            value: value,
            onChanged: onChanged,
            tristate: tristate,
            mouseCursor: mouseCursor,
            activeColor: activeColor,
            fillColor: fillColor,
            checkColor: checkColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            overlayColor: overlayColor,
            splashRadius: splashRadius,
            materialTapTargetSize: materialTapTargetSize,
            visualDensity: visualDensity,
            shape: shape,
            side: side,
            isError: isError,
            semanticLabel: semanticLabel,
            focusNode: focusNode,
            autofocus: autofocus,
            checkboxType: CheckboxType.Adaptive,
            markInsets: markInsets,
            key: key);
    }

    public override State CreateState() => new CheckboxState();

    private sealed class CheckboxState : ToggleableState<Checkbox>
    {
        // Dart's kRadialReactionRadius, kRadialReactionAlpha, kRadialReactionDuration and kMinInteractiveDimension
        // (constants.dart).
        private const double RadialReactionRadius = 20.0;
        private const int RadialReactionAlpha = 0x1F;
        private const double MinInteractiveDimension = 48.0;
        private static readonly TimeSpan RadialReactionDuration = TimeSpan.FromMilliseconds(100);

        private readonly CheckboxPainter _painter = new();
        private bool? _previousValue;

        public override void InitState()
        {
            base.InitState();
            _previousValue = Widget.Value;
        }

        public override void DidUpdateWidget(Checkbox oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.Value != Widget.Value)
            {
                _previousValue = oldWidget.Value;
                AnimateToValue();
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

        public override TimeSpan? ReactionAnimationDuration => RadialReactionDuration;

        private Color? WidgetFillColor(IReadOnlySet<WidgetState> states) =>
            !states.Contains(WidgetState.Disabled) && states.Contains(WidgetState.Selected)
                ? Widget.ActiveColor
                : null;

        public override Widget Build(BuildContext context)
        {
            if (Widget._checkboxType == CheckboxType.Adaptive
                && Theme.Of(context).Platform is TargetPlatform.IOS or TargetPlatform.MacOS)
            {
                return new CupertinoCheckbox(
                    value: Value,
                    tristate: Tristate,
                    onChanged: OnChanged,
                    mouseCursor: Widget.MouseCursor,
                    activeColor: Widget.ActiveColor,
                    checkColor: Widget.CheckColor,
                    focusColor: Widget.FocusColor,
                    focusNode: Widget.FocusNode,
                    autofocus: Widget.Autofocus,
                    side: Widget.Side,
                    shape: Widget.Shape,
                    semanticLabel: Widget.SemanticLabel);
            }

            MaterialDebug.DebugCheckHasMaterial(context);
            CheckboxThemeData checkboxTheme = CheckboxTheme.Of(context);
            ThemeData theme = Theme.Of(context);
            CheckboxThemeData defaults = Defaults(theme);
            MaterialTapTargetSize effectiveMaterialTapTargetSize = Widget.MaterialTapTargetSize
                                                                   ?? checkboxTheme.MaterialTapTargetSize
                                                                   ?? defaults.MaterialTapTargetSize!.Value;
            VisualDensity effectiveVisualDensity = Widget.VisualDensity
                                                   ?? checkboxTheme.VisualDensity
                                                   ?? defaults.VisualDensity!.Value;
            double dimension = effectiveMaterialTapTargetSize == Plumix.Material.MaterialTapTargetSize.Padded
                ? MinInteractiveDimension
                : MinInteractiveDimension - 8.0;
            Size size = new Size(dimension, dimension) + effectiveVisualDensity.BaseSizeAdjustment;

            WidgetStateProperty<MouseCursor> effectiveMouseCursor = WidgetStateProperty<MouseCursor>.ResolveWith(
                states => WidgetStateProperty<MouseCursor?>.ResolveAs(Widget.MouseCursor, states)
                          ?? checkboxTheme.MouseCursor?.Resolve(states)
                          ?? WidgetStateMouseCursor.AdaptiveClickable.Resolve(states));

            // Colors need to be resolved in selected and non selected states separately.
            HashSet<WidgetState> activeStates = States;
            activeStates.Add(WidgetState.Selected);
            HashSet<WidgetState> inactiveStates = States;
            inactiveStates.Remove(WidgetState.Selected);
            if (Widget.IsError)
            {
                activeStates.Add(WidgetState.Error);
                inactiveStates.Add(WidgetState.Error);
            }

            Color? activeColor = Widget.FillColor?.Resolve(activeStates)
                                 ?? WidgetFillColor(activeStates)
                                 ?? checkboxTheme.FillColor?.Resolve(activeStates);
            Color effectiveActiveColor = activeColor ?? defaults.FillColor!.Resolve(activeStates)!;
            Color? inactiveColor = Widget.FillColor?.Resolve(inactiveStates)
                                   ?? WidgetFillColor(inactiveStates)
                                   ?? checkboxTheme.FillColor?.Resolve(inactiveStates);
            Color effectiveInactiveColor = inactiveColor ?? defaults.FillColor!.Resolve(inactiveStates)!;

            // A WidgetStateBorderSide made from a plain BorderSide applies to the unselected state only (Dart's
            // _resolveSide).
            BorderSide activeSide = Widget.Side?.Resolve(activeStates)
                                    ?? checkboxTheme.Side?.Resolve(activeStates)
                                    ?? defaults.Side!.Resolve(activeStates)!.Value;
            BorderSide inactiveSide = Widget.Side?.Resolve(inactiveStates)
                                      ?? checkboxTheme.Side?.Resolve(inactiveStates)
                                      ?? defaults.Side!.Resolve(inactiveStates)!.Value;

            HashSet<WidgetState> focusedStates = States;
            focusedStates.Add(WidgetState.Focused);
            if (Widget.IsError)
            {
                focusedStates.Add(WidgetState.Error);
            }

            Color effectiveFocusOverlayColor = Widget.OverlayColor?.Resolve(focusedStates)
                                               ?? Widget.FocusColor
                                               ?? checkboxTheme.OverlayColor?.Resolve(focusedStates)
                                               ?? defaults.OverlayColor!.Resolve(focusedStates)!;

            HashSet<WidgetState> hoveredStates = States;
            hoveredStates.Add(WidgetState.Hovered);
            if (Widget.IsError)
            {
                hoveredStates.Add(WidgetState.Error);
            }

            Color effectiveHoverOverlayColor = Widget.OverlayColor?.Resolve(hoveredStates)
                                               ?? Widget.HoverColor
                                               ?? checkboxTheme.OverlayColor?.Resolve(hoveredStates)
                                               ?? defaults.OverlayColor!.Resolve(hoveredStates)!;

            HashSet<WidgetState> activePressedStates = activeStates;
            activePressedStates.Add(WidgetState.Pressed);
            Color effectiveActivePressedOverlayColor = Widget.OverlayColor?.Resolve(activePressedStates)
                                                       ?? checkboxTheme.OverlayColor?.Resolve(activePressedStates)
                                                       ?? activeColor?.WithAlpha(RadialReactionAlpha)
                                                       ?? defaults.OverlayColor!.Resolve(activePressedStates)!;

            HashSet<WidgetState> inactivePressedStates = inactiveStates;
            inactivePressedStates.Add(WidgetState.Pressed);
            Color effectiveInactivePressedOverlayColor = Widget.OverlayColor?.Resolve(inactivePressedStates)
                                                         ?? checkboxTheme.OverlayColor?.Resolve(inactivePressedStates)
                                                         ?? inactiveColor?.WithAlpha(RadialReactionAlpha)
                                                         ?? defaults.OverlayColor!.Resolve(inactivePressedStates)!;

            HashSet<WidgetState> states = States;
            if (DownPosition is not null)
            {
                effectiveHoverOverlayColor = states.Contains(WidgetState.Selected)
                    ? effectiveActivePressedOverlayColor
                    : effectiveInactivePressedOverlayColor;
                effectiveFocusOverlayColor = effectiveHoverOverlayColor;
            }

            HashSet<WidgetState> checkStates = States;
            if (Widget.IsError)
            {
                checkStates.Add(WidgetState.Error);
            }

            Color effectiveCheckColor = Widget.CheckColor
                                        ?? checkboxTheme.CheckColor?.Resolve(checkStates)
                                        ?? defaults.CheckColor!.Resolve(checkStates)!;

            _painter.Position = Position;
            _painter.Reaction = Reaction;
            _painter.ReactionFocusFade = ReactionFocusFade;
            _painter.ReactionHoverFade = ReactionHoverFade;
            _painter.InactiveReactionColor = effectiveInactivePressedOverlayColor;
            _painter.ReactionColor = effectiveActivePressedOverlayColor;
            _painter.HoverColor = effectiveHoverOverlayColor;
            _painter.FocusColor = effectiveFocusOverlayColor;
            _painter.SplashRadius = Widget.SplashRadius
                                    ?? checkboxTheme.SplashRadius
                                    ?? defaults.SplashRadius!.Value;
            _painter.DownPosition = DownPosition;
            _painter.IsFocused = states.Contains(WidgetState.Focused);
            _painter.IsHovered = states.Contains(WidgetState.Hovered);
            _painter.ActiveColor = effectiveActiveColor;
            _painter.InactiveColor = effectiveInactiveColor;
            _painter.CheckColor = effectiveCheckColor;
            _painter.Value = Value;
            _painter.PreviousValue = _previousValue;
            _painter.Shape = Widget.Shape ?? checkboxTheme.Shape ?? defaults.Shape!;
            _painter.ActiveSide = activeSide;
            _painter.MarkInsets = Widget.MarkInsets ?? checkboxTheme.MarkInsets ?? EdgeInsets.Zero;
            _painter.InactiveSide = inactiveSide;

            return new Semantics(
                label: Widget.SemanticLabel,
                @checked: Widget.Value ?? false,
                mixed: Widget.Tristate ? Widget.Value is null : null,
                child: BuildToggleable(
                    mouseCursor: effectiveMouseCursor,
                    focusNode: Widget.FocusNode,
                    autofocus: Widget.Autofocus,
                    size: size,
                    painter: _painter));
        }

        // Dart's _CheckboxDefaultsM2 and _CheckboxDefaultsM3.
        private static CheckboxThemeData Defaults(ThemeData theme) => new(
            FillColor: WidgetStateProperty<Color?>.ResolveWith(states => ResolveDefaultFillColor(theme, states)),
            CheckColor: WidgetStateProperty<Color?>.ResolveWith(states => ResolveDefaultCheckColor(theme, states)),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states => ResolveDefaultOverlayColor(theme, states)),
            SplashRadius: RadialReactionRadius,
            MaterialTapTargetSize: theme.MaterialTapTargetSize,
            VisualDensity: theme.UseMaterial3 ? Plumix.Material.VisualDensity.Standard : theme.VisualDensity,
            Shape: new RoundedRectangleBorder(
                borderRadius: Plumix.Rendering.BorderRadius.Circular(theme.UseMaterial3 ? 2.0 : 1.0)),
            Side: WidgetStateBorderSide.ResolveWith(states => ResolveDefaultSide(theme, states)));

        private static Color ResolveDefaultFillColor(ThemeData theme, IReadOnlySet<WidgetState> states)
        {
            bool disabled = states.Contains(WidgetState.Disabled);
            bool selected = states.Contains(WidgetState.Selected);
            if (!theme.UseMaterial3)
            {
                if (disabled)
                {
                    return selected ? theme.DisabledColor : Colors.Transparent;
                }
                return selected ? theme.ColorScheme.Secondary : Colors.Transparent;
            }

            if (disabled)
            {
                return selected
                    ? theme.ColorScheme.OnSurface.WithOpacity(0.38)
                    : Colors.Transparent;
            }
            if (selected && states.Contains(WidgetState.Error))
            {
                return theme.ColorScheme.Error;
            }
            return selected ? theme.ColorScheme.Primary : Colors.Transparent;
        }

        private static Color ResolveDefaultCheckColor(ThemeData theme, IReadOnlySet<WidgetState> states)
        {
            if (!theme.UseMaterial3)
            {
                return Colors.White;
            }

            bool disabled = states.Contains(WidgetState.Disabled);
            bool selected = states.Contains(WidgetState.Selected);
            if (disabled)
            {
                return selected ? theme.ColorScheme.Surface : Colors.Transparent;
            }
            if (selected && states.Contains(WidgetState.Error))
            {
                return theme.ColorScheme.OnError;
            }
            return selected ? theme.ColorScheme.OnPrimary : Colors.Transparent;
        }

        private static BorderSide ResolveDefaultSide(ThemeData theme, IReadOnlySet<WidgetState> states)
        {
            bool disabled = states.Contains(WidgetState.Disabled);
            bool selected = states.Contains(WidgetState.Selected);
            if (!theme.UseMaterial3)
            {
                Color color = disabled
                    ? selected ? Colors.Transparent : theme.DisabledColor
                    : selected ? Colors.Transparent : theme.UnselectedWidgetColor;
                return new BorderSide(color, 2.0);
            }

            if (disabled)
            {
                return selected
                    ? new BorderSide(Colors.Transparent, 2.0)
                    : new BorderSide(theme.ColorScheme.OnSurface.WithOpacity(0.38), 2.0);
            }
            if (selected)
            {
                return new BorderSide(Colors.Transparent, 0.0);
            }
            if (states.Contains(WidgetState.Error))
            {
                return new BorderSide(theme.ColorScheme.Error, 2.0);
            }
            if (states.Contains(WidgetState.Pressed)
                || states.Contains(WidgetState.Hovered)
                || states.Contains(WidgetState.Focused))
            {
                return new BorderSide(theme.ColorScheme.OnSurface, 2.0);
            }
            return new BorderSide(theme.ColorScheme.OnSurfaceVariant, 2.0);
        }

        private static Color ResolveDefaultOverlayColor(ThemeData theme, IReadOnlySet<WidgetState> states)
        {
            if (!theme.UseMaterial3)
            {
                if (states.Contains(WidgetState.Pressed))
                {
                    return ResolveDefaultFillColor(theme, states).WithAlpha(RadialReactionAlpha);
                }
                if (states.Contains(WidgetState.Hovered))
                {
                    return theme.HoverColor;
                }
                if (states.Contains(WidgetState.Focused))
                {
                    return theme.FocusColor;
                }
                return Colors.Transparent;
            }

            bool error = states.Contains(WidgetState.Error);
            bool selected = states.Contains(WidgetState.Selected);
            bool pressed = states.Contains(WidgetState.Pressed);
            bool hovered = states.Contains(WidgetState.Hovered);
            bool focused = states.Contains(WidgetState.Focused);
            if (error)
            {
                if (pressed || focused)
                {
                    return theme.ColorScheme.Error.WithOpacity(0.10);
                }
                if (hovered)
                {
                    return theme.ColorScheme.Error.WithOpacity(0.08);
                }
            }
            if (selected)
            {
                if (pressed)
                {
                    return theme.ColorScheme.OnSurface.WithOpacity(0.10);
                }
                if (hovered)
                {
                    return theme.ColorScheme.Primary.WithOpacity(0.08);
                }
                if (focused)
                {
                    return theme.ColorScheme.Primary.WithOpacity(0.10);
                }
                return Colors.Transparent;
            }
            if (pressed)
            {
                return theme.ColorScheme.Primary.WithOpacity(0.10);
            }
            if (hovered)
            {
                return theme.ColorScheme.OnSurface.WithOpacity(0.08);
            }
            if (focused)
            {
                return theme.ColorScheme.OnSurface.WithOpacity(0.10);
            }
            return Colors.Transparent;
        }


    }
}

internal sealed class CheckboxPainter : ToggleablePainter
{
    private const double EdgeSize = Checkbox.Width;
    private const double StrokeWidth = 2.0;

    private Color? _checkColor;
    private bool? _value;
    private bool? _previousValue;
    private OutlinedBorder? _shape;
    private EdgeInsets _markInsets = EdgeInsets.Zero;
    private BorderSide? _activeSide;
    private BorderSide? _inactiveSide;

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

    public EdgeInsets MarkInsets
    {
        get => _markInsets;
        set
        {
            DebugAssertions.Assert(value.IsNonNegative, "markInsets must be non-negative.");
            SetField(ref _markInsets, value);
        }
    }

    public BorderSide ActiveSide
    {
        get => _activeSide!.Value;
        set => SetField(ref _activeSide, value);
    }

    public BorderSide InactiveSide
    {
        get => _inactiveSide!.Value;
        set => SetField(ref _inactiveSide, value);
    }

    // The square outer bounds of the checkbox at t, with the specified origin.
    // At t == 0.0, the outer rect's size is EdgeSize (Checkbox.Width)
    // At t == 0.5, .. is EdgeSize - StrokeWidth
    // At t == 1.0, .. is EdgeSize
    private static Rect OuterRectAt(Offset origin, double t)
    {
        double inset = 1.0 - (Math.Abs(t - 0.5) * 2.0);
        double size = EdgeSize - (inset * StrokeWidth);
        return Rect.FromLTWH(origin.Dx + inset, origin.Dy + inset, size, size);
    }

    // The checkbox's fill color.
    private Color ColorAt(double t)
    {
        // As t goes from 0.0 to 0.25, animate from the inactiveColor to activeColor.
        return t >= 0.25 ? ActiveColor : Color.Lerp(InactiveColor, ActiveColor, t * 4.0);
    }

    // White stroke used to paint the check and dash.
    private Paint CreateStrokePaint() => new()
    {
        Color = CheckColor,
        Style = PaintingStyle.Stroke,
        StrokeWidth = StrokeWidth,
    };

    // The square that the check mark or the indeterminate dash is drawn in.
    //
    // The square is inset by the mark insets and then scaled down uniformly to fit whatever space is left,
    // so that the mark keeps its aspect ratio no matter how asymmetric the insets are. It is centered in
    // the space the insets leave behind. Returns null when the insets leave no room to draw in.
    private Rect? MarkSquare()
    {
        double innerWidth = Math.Clamp(EdgeSize - _markInsets.Horizontal, 0.0, EdgeSize);
        double innerHeight = Math.Clamp(EdgeSize - _markInsets.Vertical, 0.0, EdgeSize);
        if (innerWidth <= 0.0 || innerHeight <= 0.0)
        {
            return null;
        }

        double side = innerWidth < innerHeight ? innerWidth : innerHeight;
        return Rect.FromLTWH(
            _markInsets.Left + ((innerWidth - side) / 2.0),
            _markInsets.Top + ((innerHeight - side) / 2.0),
            side,
            side);
    }

    private void DrawBox(PaintingContext context, Rect outer, Paint paint, BorderSide? side)
    {
        if (Shape.PreferPaintInterior)
        {
            Shape.PaintInterior(context, outer, paint);
        }
        else
        {
            context.Canvas.DrawPath(Shape.GetOuterPath(outer), paint);
        }

        if (side is not null)
        {
            Shape.CopyWith(side: side).Paint(context, outer);
        }
    }

    private void DrawCheck(Canvas canvas, Offset origin, double t, Paint paint)
    {
        DebugAssertions.Assert(t is >= 0.0 and <= 1.0);
        // As t goes from 0.0 to 1.0, animate the two check mark strokes from the
        // short side to the long side.
        if (MarkSquare() is not { } square)
        {
            return;
        }

        // Shrink the stroke by the same factor so a smaller mark doesn't look chunky.
        paint.StrokeWidth = StrokeWidth * (square.Width / EdgeSize);

        var path = new Plumix.UI.Path();
        var start = new Offset(square.Left + (square.Width * 0.15), square.Top + (square.Height * 0.45));
        var mid = new Offset(square.Left + (square.Width * 0.4), square.Top + (square.Height * 0.7));
        var end = new Offset(square.Left + (square.Width * 0.85), square.Top + (square.Height * 0.25));
        if (t < 0.5)
        {
            double strokeT = t * 2.0;
            Offset drawMid = Offset.Lerp(start, mid, strokeT);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + drawMid.Dx, origin.Dy + drawMid.Dy);
        }
        else
        {
            double strokeT = (t - 0.5) * 2.0;
            Offset drawEnd = Offset.Lerp(mid, end, strokeT);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + mid.Dx, origin.Dy + mid.Dy);
            path.LineTo(origin.Dx + drawEnd.Dx, origin.Dy + drawEnd.Dy);
        }

        canvas.DrawPath(path, paint);
    }

    private void DrawDash(Canvas canvas, Offset origin, double t, Paint paint)
    {
        DebugAssertions.Assert(t is >= 0.0 and <= 1.0);
        // As t goes from 0.0 to 1.0, animate the horizontal line from the
        // mid point outwards.
        if (MarkSquare() is not { } square)
        {
            return;
        }

        paint.StrokeWidth = StrokeWidth * (square.Width / EdgeSize);

        var start = new Offset(square.Left + (square.Width * 0.2), square.Top + (square.Height * 0.5));
        var mid = new Offset(square.Left + (square.Width * 0.5), square.Top + (square.Height * 0.5));
        var end = new Offset(square.Left + (square.Width * 0.8), square.Top + (square.Height * 0.5));
        Offset drawStart = Offset.Lerp(start, mid, 1.0 - t);
        Offset drawEnd = Offset.Lerp(mid, end, t);
        canvas.DrawLine(origin + drawStart, origin + drawEnd, paint);
    }

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        PaintRadialReaction(canvas, origin: size.Center(Offset.Zero));

        Paint strokePaint = CreateStrokePaint();
        var origin = new Offset((size.Width / 2.0) - (EdgeSize / 2.0), (size.Height / 2.0) - (EdgeSize / 2.0));
        double tNormalized = Position.Status is AnimationStatus.Forward or AnimationStatus.Completed
            ? Position.Value
            : 1.0 - Position.Value;

        // Four cases: false to null, false to true, null to false, true to false
        if (PreviousValue == false || Value == false)
        {
            double t = Value == false ? 1.0 - tNormalized : tNormalized;
            Rect outer = OuterRectAt(origin, t);
            var paint = new Paint { Color = ColorAt(t) };

            if (t <= 0.5)
            {
                BorderSide border = BorderSide.Lerp(InactiveSide, ActiveSide, t);
                DrawBox(context, outer, paint, border);
            }
            else
            {
                DrawBox(context, outer, paint, ActiveSide);
                double tShrink = (t - 0.5) * 2.0;
                if (PreviousValue is null || Value is null)
                {
                    DrawDash(canvas, origin, tShrink, strokePaint);
                }
                else
                {
                    DrawCheck(canvas, origin, tShrink, strokePaint);
                }
            }
        }
        else
        {
            // Two cases: null to true, true to null
            Rect outer = OuterRectAt(origin, 1.0);
            var paint = new Paint { Color = ColorAt(1.0) };

            DrawBox(context, outer, paint, ActiveSide);
            if (tNormalized <= 0.5)
            {
                double tShrink = 1.0 - (tNormalized * 2.0);
                if (PreviousValue ?? false)
                {
                    DrawCheck(canvas, origin, tShrink, strokePaint);
                }
                else
                {
                    DrawDash(canvas, origin, tShrink, strokePaint);
                }
            }
            else
            {
                double tExpand = (tNormalized - 0.5) * 2.0;
                if (Value ?? false)
                {
                    DrawCheck(canvas, origin, tExpand, strokePaint);
                }
                else
                {
                    DrawDash(canvas, origin, tExpand, strokePaint);
                }
            }
        }
    }
}
