using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/radio.dart (and generated/radio_defaults_m3.g.dart)

/// <summary>Dart's private <c>_RadioType</c>.</summary>
internal enum RadioType
{
    Material,
    Adaptive,
}

/// <summary>
/// A Material Design radio button, used to select between a number of mutually exclusive values. Radios of one group
/// usually share a <see cref="RadioGroup{T}"/> ancestor, which holds the selected value.
/// </summary>
/// <remarks>Requires one of its ancestors to be a <see cref="Material"/> widget.</remarks>
public class Radio<T> : StatefulWidget
{
    /// <summary>Creates a Material Design radio button.</summary>
    public Radio(
        T value,
        T? groupValue = default,
        Action<T?>? onChanged = null,
        MouseCursor? mouseCursor = null,
        bool toggleable = false,
        Color? activeColor = null,
        IWidgetStateProperty<Color?>? fillColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        double? splashRadius = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        VisualDensity? visualDensity = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        bool? enabled = null,
        RadioGroupRegistry<T>? groupRegistry = null,
        IWidgetStateProperty<Color?>? backgroundColor = null,
        WidgetStateBorderSide? side = null,
        IWidgetStateProperty<double?>? innerRadius = null,
        Key? key = null) : this(
            radioType: RadioType.Material,
            value: value,
            groupValue: groupValue,
            onChanged: onChanged,
            mouseCursor: mouseCursor,
            toggleable: toggleable,
            activeColor: activeColor,
            fillColor: fillColor,
            focusColor: focusColor,
            hoverColor: hoverColor,
            overlayColor: overlayColor,
            splashRadius: splashRadius,
            materialTapTargetSize: materialTapTargetSize,
            visualDensity: visualDensity,
            focusNode: focusNode,
            autofocus: autofocus,
            useCupertinoCheckmarkStyle: false,
            enabled: enabled,
            groupRegistry: groupRegistry,
            backgroundColor: backgroundColor,
            side: side,
            innerRadius: innerRadius,
            key: key)
    {
    }

    private Radio(
        RadioType radioType,
        T value,
        T? groupValue,
        Action<T?>? onChanged,
        MouseCursor? mouseCursor,
        bool toggleable,
        Color? activeColor,
        IWidgetStateProperty<Color?>? fillColor,
        Color? focusColor,
        Color? hoverColor,
        IWidgetStateProperty<Color?>? overlayColor,
        double? splashRadius,
        MaterialTapTargetSize? materialTapTargetSize,
        VisualDensity? visualDensity,
        FocusNode? focusNode,
        bool autofocus,
        bool useCupertinoCheckmarkStyle,
        bool? enabled,
        RadioGroupRegistry<T>? groupRegistry,
        IWidgetStateProperty<Color?>? backgroundColor,
        WidgetStateBorderSide? side,
        IWidgetStateProperty<double?>? innerRadius,
        Key? key) : base(key)
    {
        RadioType = radioType;
        Value = value;
        GroupValue = groupValue;
        OnChanged = onChanged;
        MouseCursor = mouseCursor;
        Toggleable = toggleable;
        ActiveColor = activeColor;
        FillColor = fillColor;
        FocusColor = focusColor;
        HoverColor = hoverColor;
        OverlayColor = overlayColor;
        SplashRadius = splashRadius;
        MaterialTapTargetSize = materialTapTargetSize;
        VisualDensity = visualDensity;
        FocusNode = focusNode;
        Autofocus = autofocus;
        UseCupertinoCheckmarkStyle = useCupertinoCheckmarkStyle;
        Enabled = enabled;
        GroupRegistry = groupRegistry;
        BackgroundColor = backgroundColor;
        Side = side;
        InnerRadius = innerRadius;
    }

    /// <summary>
    /// Creates an adaptive radio button: a <see cref="CupertinoRadio{T}"/> on iOS and macOS, a Material one elsewhere.
    /// Dart's <c>Radio.adaptive</c>.
    /// </summary>
    public static Radio<T> Adaptive(
        T value,
        T? groupValue = default,
        Action<T?>? onChanged = null,
        MouseCursor? mouseCursor = null,
        bool toggleable = false,
        Color? activeColor = null,
        IWidgetStateProperty<Color?>? fillColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        double? splashRadius = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        VisualDensity? visualDensity = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        bool useCupertinoCheckmarkStyle = false,
        bool? enabled = null,
        RadioGroupRegistry<T>? groupRegistry = null,
        IWidgetStateProperty<Color?>? backgroundColor = null,
        WidgetStateBorderSide? side = null,
        IWidgetStateProperty<double?>? innerRadius = null,
        Key? key = null) => new(
        radioType: RadioType.Adaptive,
        value: value,
        groupValue: groupValue,
        onChanged: onChanged,
        mouseCursor: mouseCursor,
        toggleable: toggleable,
        activeColor: activeColor,
        fillColor: fillColor,
        focusColor: focusColor,
        hoverColor: hoverColor,
        overlayColor: overlayColor,
        splashRadius: splashRadius,
        materialTapTargetSize: materialTapTargetSize,
        visualDensity: visualDensity,
        focusNode: focusNode,
        autofocus: autofocus,
        useCupertinoCheckmarkStyle: useCupertinoCheckmarkStyle,
        enabled: enabled,
        groupRegistry: groupRegistry,
        backgroundColor: backgroundColor,
        side: side,
        innerRadius: innerRadius,
        key: key);

    public T Value { get; }

    public T? GroupValue { get; }

    public Action<T?>? OnChanged { get; }

    public MouseCursor? MouseCursor { get; }

    public bool Toggleable { get; }

    public Color? ActiveColor { get; }

    public IWidgetStateProperty<Color?>? FillColor { get; }

    public Color? FocusColor { get; }

    public Color? HoverColor { get; }

    public IWidgetStateProperty<Color?>? OverlayColor { get; }

    public double? SplashRadius { get; }

    public MaterialTapTargetSize? MaterialTapTargetSize { get; }

    public VisualDensity? VisualDensity { get; }

    public FocusNode? FocusNode { get; }

    public bool Autofocus { get; }

    public bool UseCupertinoCheckmarkStyle { get; }

    public bool? Enabled { get; }

    public RadioGroupRegistry<T>? GroupRegistry { get; }

    public IWidgetStateProperty<Color?>? BackgroundColor { get; }

    public WidgetStateBorderSide? Side { get; }

    public IWidgetStateProperty<double?>? InnerRadius { get; }

    internal RadioType RadioType { get; }

    public override State CreateState() => new RadioState<T>();
}

/// <summary>Dart's private <c>_RadioState</c>.</summary>
internal sealed class RadioState<T> : State<Radio<T>>
{
    private FocusNode? _internalFocusNode;
    private RadioRegistry<T>? _internalRadioRegistry;

    private FocusNode FocusNode => Widget.FocusNode ?? (_internalFocusNode ??= new FocusNode());

    private bool Enabled => Widget.Enabled
                            ?? (Widget.OnChanged is not null
                                || Widget.GroupRegistry is not null
                                || RadioGroup<T>.MaybeOf(Context) is not null);

    private RadioGroupRegistry<T> EffectiveRegistry => Widget.GroupRegistry
                                                       ?? RadioGroup<T>.MaybeOf(Context)
                                                       ?? (_internalRadioRegistry ??= new RadioRegistry<T>(this));

    public override void Dispose()
    {
        _internalFocusNode?.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(
            !(Widget.Enabled ?? false)
            || Widget.OnChanged is not null
            || Widget.GroupRegistry is not null
            || RadioGroup<T>.MaybeOf(context) is not null,
            "Radio is enabled but has no Radio.onChange or registry above");
        MaterialDebug.DebugCheckHasMaterial(context);
        if (Widget.RadioType == RadioType.Adaptive
            && Theme.Of(context).Platform is TargetPlatform.IOS or TargetPlatform.MacOS)
        {
            return new CupertinoRadio<T>(
                value: Widget.Value,
                groupValue: Widget.GroupValue,
                onChanged: Widget.OnChanged,
                mouseCursor: Widget.MouseCursor,
                toggleable: Widget.Toggleable,
                activeColor: Widget.ActiveColor,
                focusColor: Widget.FocusColor,
                focusNode: FocusNode,
                autofocus: Widget.Autofocus,
                useCheckmarkStyle: Widget.UseCupertinoCheckmarkStyle,
                groupRegistry: EffectiveRegistry,
                enabled: Enabled);
        }

        RadioThemeData radioTheme = RadioTheme.Of(context);
        WidgetStateProperty<MouseCursor> effectiveMouseCursor = WidgetStateProperty<MouseCursor>.ResolveWith(
            states => WidgetStateProperty<MouseCursor?>.ResolveAs(Widget.MouseCursor, states)
                      ?? radioTheme.MouseCursor?.Resolve(states)
                      ?? WidgetStateMouseCursor.AdaptiveClickable.Resolve(states));
        return new RawRadio<T>(
            value: Widget.Value,
            mouseCursor: effectiveMouseCursor,
            toggleable: Widget.Toggleable,
            focusNode: FocusNode,
            autofocus: Widget.Autofocus,
            groupRegistry: EffectiveRegistry,
            enabled: Enabled,
            builder: (_, state) => new RadioPaint<T>(
                toggleableState: state,
                activeColor: Widget.ActiveColor,
                fillColor: Widget.FillColor,
                hoverColor: Widget.HoverColor,
                focusColor: Widget.FocusColor,
                overlayColor: Widget.OverlayColor,
                splashRadius: Widget.SplashRadius,
                visualDensity: Widget.VisualDensity,
                materialTapTargetSize: Widget.MaterialTapTargetSize,
                backgroundColor: Widget.BackgroundColor,
                side: Widget.Side,
                innerRadius: Widget.InnerRadius));
    }
}

/// <summary>
/// Dart's private <c>_RadioRegistry</c>: a registry for a radio without a group, on top of
/// <see cref="Radio{T}.GroupValue"/> and <see cref="Radio{T}.OnChanged"/>.
/// </summary>
internal sealed class RadioRegistry<T>(RadioState<T> state) : RadioGroupRegistry<T>
{
    public override T? GroupValue => state.Widget.GroupValue;

    public override Action<T?> OnChanged => state.Widget.OnChanged!;

    public override void RegisterClient(RadioClient<T> radio)
    {
    }

    public override void UnregisterClient(RadioClient<T> radio)
    {
    }
}

/// <summary>Dart's private <c>_RadioPaint</c>.</summary>
internal sealed class RadioPaint<T>(
    RawRadioState<T> toggleableState,
    Color? activeColor,
    IWidgetStateProperty<Color?>? fillColor,
    Color? hoverColor,
    Color? focusColor,
    IWidgetStateProperty<Color?>? overlayColor,
    double? splashRadius,
    VisualDensity? visualDensity,
    MaterialTapTargetSize? materialTapTargetSize,
    IWidgetStateProperty<Color?>? backgroundColor,
    WidgetStateBorderSide? side,
    IWidgetStateProperty<double?>? innerRadius) : StatefulWidget
{
    public RawRadioState<T> ToggleableState { get; } = toggleableState;

    public Color? ActiveColor { get; } = activeColor;

    public IWidgetStateProperty<Color?>? FillColor { get; } = fillColor;

    public Color? HoverColor { get; } = hoverColor;

    public Color? FocusColor { get; } = focusColor;

    public IWidgetStateProperty<Color?>? OverlayColor { get; } = overlayColor;

    public double? SplashRadius { get; } = splashRadius;

    public VisualDensity? VisualDensity { get; } = visualDensity;

    public MaterialTapTargetSize? MaterialTapTargetSize { get; } = materialTapTargetSize;

    public IWidgetStateProperty<Color?>? BackgroundColor { get; } = backgroundColor;

    public WidgetStateBorderSide? Side { get; } = side;

    public IWidgetStateProperty<double?>? InnerRadius { get; } = innerRadius;

    public override State CreateState() => new RadioPaintState<T>();
}

/// <summary>Dart's private <c>_RadioPaintState</c>.</summary>
internal sealed class RadioPaintState<T> : State<RadioPaint<T>>
{
    // Dart's kRadialReactionRadius and kRadialReactionAlpha (constants.dart).
    private const double RadialReactionRadius = 20.0;
    private const double DefaultInnerRadius = 4.5;
    private const double MinInteractiveDimension = 48.0;

    // Dart assigns the four animations to the painter in build; here the painter takes them when it is created. The
    // toggleable state is the one that builds this widget, so it never changes.
    private RadioPainter _painter = null!;

    public override void InitState()
    {
        base.InitState();
        RawRadioState<T> state = Widget.ToggleableState;
        _painter = new RadioPainter(
            state.PositionAnimation,
            state.ReactionAnimation,
            state.ReactionHoverFadeAnimation,
            state.ReactionFocusFadeAnimation);
    }

    public override void Dispose()
    {
        _painter.Dispose();
        base.Dispose();
    }

    private Color? WidgetFillColor(IReadOnlySet<WidgetState> states) =>
        !states.Contains(WidgetState.Disabled) && states.Contains(WidgetState.Selected) ? Widget.ActiveColor : null;

    public override Widget Build(BuildContext context)
    {
        RadioThemeData radioTheme = RadioTheme.Of(context);
        RadioThemeData defaults = Theme.Of(context).UseMaterial3
            ? RadioDefaults.M3(context)
            : RadioDefaults.M2(context);

        // Colors need to be resolved in selected and non selected states separately.
        HashSet<WidgetState> activeStates = [.. Widget.ToggleableState.States, WidgetState.Selected];
        HashSet<WidgetState> inactiveStates = [.. Widget.ToggleableState.States];
        inactiveStates.Remove(WidgetState.Selected);
        Color? activeColor = Widget.FillColor?.Resolve(activeStates)
                             ?? WidgetFillColor(activeStates)
                             ?? radioTheme.FillColor?.Resolve(activeStates);
        Color effectiveActiveColor = activeColor ?? defaults.FillColor!.Resolve(activeStates)!;
        Color? inactiveColor = Widget.FillColor?.Resolve(inactiveStates)
                               ?? WidgetFillColor(inactiveStates)
                               ?? radioTheme.FillColor?.Resolve(inactiveStates);
        Color effectiveInactiveColor = inactiveColor ?? defaults.FillColor!.Resolve(inactiveStates)!;
        Color activeBackgroundColor = Widget.BackgroundColor?.Resolve(activeStates)
                                      ?? radioTheme.BackgroundColor?.Resolve(activeStates)
                                      ?? defaults.BackgroundColor!.Resolve(activeStates)!;
        Color inactiveBackgroundColor = Widget.BackgroundColor?.Resolve(inactiveStates)
                                        ?? radioTheme.BackgroundColor?.Resolve(inactiveStates)
                                        ?? defaults.BackgroundColor!.Resolve(inactiveStates)!;

        HashSet<WidgetState> focusedStates = [.. Widget.ToggleableState.States, WidgetState.Focused];
        Color effectiveFocusOverlayColor = Widget.OverlayColor?.Resolve(focusedStates)
                                           ?? Widget.FocusColor
                                           ?? radioTheme.OverlayColor?.Resolve(focusedStates)
                                           ?? defaults.OverlayColor!.Resolve(focusedStates)!;

        HashSet<WidgetState> hoveredStates = [.. Widget.ToggleableState.States, WidgetState.Hovered];
        Color effectiveHoverOverlayColor = Widget.OverlayColor?.Resolve(hoveredStates)
                                           ?? Widget.HoverColor
                                           ?? radioTheme.OverlayColor?.Resolve(hoveredStates)
                                           ?? defaults.OverlayColor!.Resolve(hoveredStates)!;

        // Like Dart's cascades, these add to activeStates and inactiveStates themselves: the side and the inner radius
        // below are resolved with the pressed state too.
        HashSet<WidgetState> activePressedStates = activeStates;
        activePressedStates.Add(WidgetState.Pressed);
        Color effectiveActivePressedOverlayColor = Widget.OverlayColor?.Resolve(activePressedStates)
                                                   ?? radioTheme.OverlayColor?.Resolve(activePressedStates)
                                                   ?? activeColor?.WithAlpha(RadioDefaults.RadialReactionAlpha)
                                                   ?? defaults.OverlayColor!.Resolve(activePressedStates)!;

        HashSet<WidgetState> inactivePressedStates = inactiveStates;
        inactivePressedStates.Add(WidgetState.Pressed);
        Color effectiveInactivePressedOverlayColor = Widget.OverlayColor?.Resolve(inactivePressedStates)
                                                     ?? radioTheme.OverlayColor?.Resolve(inactivePressedStates)
                                                     ?? inactiveColor?.WithAlpha(RadioDefaults.RadialReactionAlpha)
                                                     ?? defaults.OverlayColor!.Resolve(inactivePressedStates)!;

        if (Widget.ToggleableState.PressPosition is not null)
        {
            effectiveHoverOverlayColor = Widget.ToggleableState.States.Contains(WidgetState.Selected)
                ? effectiveActivePressedOverlayColor
                : effectiveInactivePressedOverlayColor;
            effectiveFocusOverlayColor = effectiveHoverOverlayColor;
        }

        MaterialTapTargetSize effectiveMaterialTapTargetSize = Widget.MaterialTapTargetSize
                                                               ?? radioTheme.MaterialTapTargetSize
                                                               ?? defaults.MaterialTapTargetSize!.Value;
        VisualDensity effectiveVisualDensity = Widget.VisualDensity
                                               ?? radioTheme.VisualDensity
                                               ?? defaults.VisualDensity!.Value;
        double dimension = effectiveMaterialTapTargetSize == MaterialTapTargetSize.Padded
            ? MinInteractiveDimension
            : MinInteractiveDimension - 8.0;
        Size size = new Size(dimension, dimension) + effectiveVisualDensity.BaseSizeAdjustment;

        // A WidgetStateBorderSide made from a plain BorderSide applies to the unselected state only (Dart's
        // _resolveSide).
        BorderSide activeSide = Widget.Side?.Resolve(activeStates)
                                ?? radioTheme.Side?.Resolve(activeStates)
                                ?? new BorderSide(
                                    effectiveActiveColor,
                                    width: 2.0,
                                    strokeAlign: BorderSide.StrokeAlignCenter);
        BorderSide inactiveSide = Widget.Side?.Resolve(inactiveStates)
                                  ?? radioTheme.Side?.Resolve(inactiveStates)
                                  ?? new BorderSide(
                                      effectiveInactiveColor,
                                      width: 2.0,
                                      strokeAlign: BorderSide.StrokeAlignCenter);

        double innerRadius = Widget.InnerRadius?.Resolve(activeStates)
                             ?? radioTheme.InnerRadius?.Resolve(activeStates)
                             ?? DefaultInnerRadius;

        _painter.InactiveReactionColor = effectiveInactivePressedOverlayColor;
        _painter.ReactionColor = effectiveActivePressedOverlayColor;
        _painter.HoverColor = effectiveHoverOverlayColor;
        _painter.FocusColor = effectiveFocusOverlayColor;
        _painter.SplashRadius = Widget.SplashRadius ?? radioTheme.SplashRadius ?? RadialReactionRadius;
        _painter.DownPosition = Widget.ToggleableState.PressPosition;
        _painter.IsFocused = Widget.ToggleableState.States.Contains(WidgetState.Focused);
        _painter.IsHovered = Widget.ToggleableState.States.Contains(WidgetState.Hovered);
        _painter.ActiveColor = effectiveActiveColor;
        _painter.InactiveColor = effectiveInactiveColor;
        _painter.ActiveBackgroundColor = activeBackgroundColor;
        _painter.InactiveBackgroundColor = inactiveBackgroundColor;
        _painter.ActiveSide = activeSide;
        _painter.InactiveSide = inactiveSide;
        _painter.InnerRadius = innerRadius;
        return new CustomPaint(size: size, painter: _painter);
    }
}

/// <summary>Dart's private <c>_RadioPainter</c>.</summary>
internal sealed class RadioPainter(
    Animation<double> position,
    Animation<double> reaction,
    Animation<double> reactionHoverFade,
    Animation<double> reactionFocusFade)
    : ToggleablePainter(position, reaction, reactionHoverFade, reactionFocusFade)
{
    private const double OuterRadius = 8.0;

    private Color? _inactiveBackgroundColor;
    private Color? _activeBackgroundColor;
    private BorderSide? _inactiveSide;
    private BorderSide? _activeSide;
    private double? _innerRadius;

    public Color InactiveBackgroundColor
    {
        get => _inactiveBackgroundColor!;
        set => SetValue(ref _inactiveBackgroundColor, value);
    }

    public Color ActiveBackgroundColor
    {
        get => _activeBackgroundColor!;
        set => SetValue(ref _activeBackgroundColor, value);
    }

    public BorderSide InactiveSide
    {
        get => _inactiveSide!.Value;
        set => SetValue(ref _inactiveSide, value);
    }

    public BorderSide ActiveSide
    {
        get => _activeSide!.Value;
        set => SetValue(ref _activeSide, value);
    }

    public double InnerRadius
    {
        get => _innerRadius!.Value;
        set => SetValue(ref _innerRadius, value);
    }

    public override void Paint(PaintingContext context, Size size)
    {
        PaintRadialReaction(context, size.Center(Offset.Zero));

        Offset center = (Offset.Zero & size).Center;
        Rect effectiveRect = (center & new Size(OuterRadius * 2, OuterRadius * 2))
            .Translate(-OuterRadius, -OuterRadius);

        // Background.
        context.Canvas.DrawCircle(
            center,
            OuterRadius,
            new Paint
            {
                Color = Color.Lerp(InactiveBackgroundColor, ActiveBackgroundColor, Position.Value),
                Style = PaintingStyle.Fill,
            });

        // Outer circle.
        BorderSide side = BorderSide.Lerp(InactiveSide, ActiveSide, Position.Value);
        new CircleBorder(side: side).Paint(context, effectiveRect);

        // Inner circle.
        if (!Position.Status.IsDismissed())
        {
            context.Canvas.DrawCircle(
                center,
                InnerRadius * Position.Value,
                new Paint
                {
                    Style = PaintingStyle.Fill,
                    Color = Color.Lerp(InactiveColor, ActiveColor, Position.Value),
                });
        }
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate) => true;

    private void SetValue<TValue>(ref TValue field, TValue value)
    {
        if (EqualityComparer<TValue>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        NotifyPainterChanged();
    }
}

/// <summary>Dart's private <c>_RadioDefaultsM2</c> and <c>_RadioDefaultsM3</c>.</summary>
internal static class RadioDefaults
{
    // Dart's kRadialReactionAlpha (constants.dart).
    public const int RadialReactionAlpha = 0x1F;

    public static RadioThemeData M2(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;

        Color FillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return theme.DisabledColor;
            }

            return states.Contains(WidgetState.Selected) ? colors.Secondary : theme.UnselectedWidgetColor;
        }

        return new RadioThemeData(
            FillColor: WidgetStateProperty<Color?>.ResolveWith(FillColor),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Pressed))
                {
                    return FillColor(states).WithAlpha(RadialReactionAlpha);
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return theme.HoverColor;
                }

                return states.Contains(WidgetState.Focused) ? theme.FocusColor : Colors.Transparent;
            }),
            MaterialTapTargetSize: theme.MaterialTapTargetSize,
            VisualDensity: theme.VisualDensity,
            BackgroundColor: WidgetStateProperty<Color?>.All(Colors.Transparent));
    }

    public static RadioThemeData M3(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        return new RadioThemeData(
            FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithOpacity(0.38);
                }

                if (states.Contains(WidgetState.Selected))
                {
                    return colors.Primary;
                }

                return states.Contains(WidgetState.Pressed)
                       || states.Contains(WidgetState.Hovered)
                       || states.Contains(WidgetState.Focused)
                    ? colors.OnSurface
                    : colors.OnSurfaceVariant;
            }),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                bool selected = states.Contains(WidgetState.Selected);
                if (states.Contains(WidgetState.Pressed))
                {
                    return (selected ? colors.OnSurface : colors.Primary).WithOpacity(0.1);
                }

                if (states.Contains(WidgetState.Hovered))
                {
                    return (selected ? colors.Primary : colors.OnSurface).WithOpacity(0.08);
                }

                return states.Contains(WidgetState.Focused)
                    ? (selected ? colors.Primary : colors.OnSurface).WithOpacity(0.1)
                    : Colors.Transparent;
            }),
            MaterialTapTargetSize: theme.MaterialTapTargetSize,
            VisualDensity: theme.VisualDensity,
            BackgroundColor: WidgetStateProperty<Color?>.All(Colors.Transparent));
    }
}
