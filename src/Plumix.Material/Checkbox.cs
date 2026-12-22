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
        private const double DefaultSplashRadius = 20.0;
        private const byte RadialReactionAlpha = 0x1F;

        private CheckboxPainter? _painter;
        private bool? _previousValue;

        private Checkbox CurrentWidget => (Checkbox)StateWidget;

        protected override bool IsInteractive => CurrentWidget.OnChanged is not null;

        protected override bool IsValueSelected => IsSelected(CurrentWidget.Value);

        public override void InitState()
        {
            base.InitState();
            _previousValue = CurrentWidget.Value;
            _painter = new CheckboxPainter(
                Position,
                Reaction,
                ReactionHoverFade,
                ReactionFocusFade);
        }

        public override void DidUpdateWidget(Checkbox oldWidget)
        {
            var oldCheckbox = (Checkbox)oldWidget;
            base.DidUpdateWidget(oldWidget);
            if (oldCheckbox.Value == CurrentWidget.Value)
            {
                return;
            }

            _previousValue = oldCheckbox.Value;
            AnimateToValue(CurrentWidget.Value, CurrentWidget.Tristate);
        }

        public override void Dispose()
        {
            _painter?.Dispose();
            _painter = null;
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            ThemeData theme = Theme.Of(context);
            if (IsAdaptiveCupertino(theme))
            {
                return BuildAdaptive();
            }

            CheckboxThemeData checkboxTheme = CheckboxTheme.Of(context);
            IReadOnlySet<WidgetState> states = WithError(CurrentWidgetStates);
            IReadOnlySet<WidgetState> activeStates = WithSelected(states, selected: true);
            IReadOnlySet<WidgetState> inactiveStates = WithSelected(states, selected: false);

            Color? nonDefaultActiveColor = ResolveNonDefaultFillColor(
                checkboxTheme,
                activeStates);
            Color? nonDefaultInactiveColor = ResolveNonDefaultFillColor(
                checkboxTheme,
                inactiveStates);
            Color activeColor = nonDefaultActiveColor ?? ResolveDefaultFillColor(theme, activeStates);
            Color inactiveColor = nonDefaultInactiveColor ?? ResolveDefaultFillColor(theme, inactiveStates);
            Color checkColor = ResolveCheckColor(theme, checkboxTheme, states);
            BorderSide? activeSide = ResolveSide(theme, checkboxTheme, activeStates);
            BorderSide? inactiveSide = ResolveSide(theme, checkboxTheme, inactiveStates);
            Color activeReactionColor = ResolvePressedOverlayColor(
                theme,
                checkboxTheme,
                activeStates,
                nonDefaultActiveColor);
            Color inactiveReactionColor = ResolvePressedOverlayColor(
                theme,
                checkboxTheme,
                inactiveStates,
                nonDefaultInactiveColor);
            Color hoverColor = ResolveLegacyOverlayColor(
                theme,
                checkboxTheme,
                WithInteractionState(states, WidgetState.Hovered),
                CurrentWidget.HoverColor);
            Color focusColor = ResolveLegacyOverlayColor(
                theme,
                checkboxTheme,
                WithInteractionState(states, WidgetState.Focused),
                CurrentWidget.FocusColor);
            Color reactionColor = IsValueSelected
                ? activeReactionColor
                : inactiveReactionColor;
            if (DownPosition.HasValue)
            {
                hoverColor = reactionColor;
                focusColor = reactionColor;
            }

            ShapeBorder shape = CurrentWidget.Shape
                                ?? checkboxTheme.Shape
                                ?? new RoundedRectangleBorder(borderRadius:
                                    Plumix.Rendering.BorderRadius.Circular(theme.UseMaterial3 ? 2.0 : 1.0));
            double splashRadius = CurrentWidget.SplashRadius
                                  ?? checkboxTheme.SplashRadius
                                  ?? DefaultSplashRadius;
            if (!double.IsFinite(splashRadius) || splashRadius <= 0.0)
            {
                splashRadius = DefaultSplashRadius;
            }

            _painter!.Configure(
                value: CurrentWidget.Value,
                previousValue: _previousValue,
                activeColor: activeColor,
                inactiveColor: inactiveColor,
                checkColor: checkColor,
                activeSide: activeSide,
                inactiveSide: inactiveSide,
                shape: shape,
                markInsets: CurrentWidget.MarkInsets ?? checkboxTheme.MarkInsets ?? EdgeInsets.Zero,
                splashRadius: splashRadius,
                reactionColor: activeReactionColor,
                inactiveReactionColor: inactiveReactionColor,
                hoverColor: hoverColor,
                focusColor: focusColor,
                downPosition: DownPosition,
                isFocused: IsFocused,
                isHovered: IsHovered);

            MaterialTapTargetSize tapTargetSize = CurrentWidget.MaterialTapTargetSize
                                                  ?? checkboxTheme.MaterialTapTargetSize
                                                  ?? theme.MaterialTapTargetSize;
            VisualDensity visualDensity = CurrentWidget.VisualDensity
                                          ?? checkboxTheme.VisualDensity
                                          ?? (theme.UseMaterial3
                                              ? Plumix.Material.VisualDensity.Standard
                                              : theme.VisualDensity);
            double baseSize = tapTargetSize == Plumix.Material.MaterialTapTargetSize.Padded
                ? 48.0
                : 40.0;
            Offset densityAdjustment = visualDensity.BaseSizeAdjustment;
            var size = new Size(
                Math.Max(0.0, baseSize + densityAdjustment.Dx),
                Math.Max(0.0, baseSize + densityAdjustment.Dy));
            MouseCursor mouseCursor = ResolveMouseCursor(checkboxTheme, states);

            Widget toggleable = BuildToggleable(
                painter: _painter,
                size: size,
                mouseCursor: mouseCursor,
                onTap: HandleTap,
                focusNode: CurrentWidget.FocusNode,
                autofocus: CurrentWidget.Autofocus);
            return new Semantics(
                label: CurrentWidget.SemanticLabel,
                enabled: IsInteractive ? true : null,
                @checked: CurrentWidget.Value ?? false,
                mixed: CurrentWidget.Tristate ? CurrentWidget.Value is null : null,
                onTap: IsInteractive ? HandleTap : null,
                child: toggleable);
        }

        private Widget BuildAdaptive()
        {
            return new CupertinoCheckbox(
                value: CurrentWidget.Value,
                tristate: CurrentWidget.Tristate,
                onChanged: CurrentWidget.OnChanged,
                mouseCursor: CurrentWidget.MouseCursor,
                activeColor: CurrentWidget.ActiveColor,
                checkColor: CurrentWidget.CheckColor,
                focusColor: CurrentWidget.FocusColor,
                focusNode: CurrentWidget.FocusNode,
                autofocus: CurrentWidget.Autofocus,
                side: CurrentWidget.Side,
                shape: CurrentWidget.Shape,
                semanticLabel: CurrentWidget.SemanticLabel);
        }

        private void HandleTap()
        {
            CurrentWidget.OnChanged?.Invoke(NextValue());
            SemanticsService.SendEvent(
                new TapSemanticEvent(Context.FindRenderObject()?.SemanticsNodeId));
        }

        private bool? NextValue()
        {
            if (!CurrentWidget.Tristate)
            {
                return !(CurrentWidget.Value ?? false);
            }

            return CurrentWidget.Value switch
            {
                false => true,
                true => null,
                _ => false,
            };
        }

        private Color? ResolveNonDefaultFillColor(
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states)
        {
            Color? widgetFill = CurrentWidget.FillColor?.Resolve(states);
            if (widgetFill != null)
            {
                return widgetFill;
            }

            if (!states.Contains(WidgetState.Disabled)
                && states.Contains(WidgetState.Selected)
                && CurrentWidget.ActiveColor != null)
            {
                return CurrentWidget.ActiveColor;
            }

            return checkboxTheme.FillColor?.Resolve(states);
        }

        private Color ResolveCheckColor(
            ThemeData theme,
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states)
        {
            return CurrentWidget.CheckColor
                   ?? checkboxTheme.CheckColor?.Resolve(states)
                   ?? ResolveDefaultCheckColor(theme, states);
        }

        private BorderSide? ResolveSide(
            ThemeData theme,
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states)
        {
            BorderSide? widgetSide = CurrentWidget.Side?.Resolve(states);
            if (widgetSide.HasValue)
            {
                return widgetSide;
            }

            BorderSide? themeSide = checkboxTheme.Side?.Resolve(states);
            return themeSide ?? ResolveDefaultSide(theme, states);
        }

        private Color ResolvePressedOverlayColor(
            ThemeData theme,
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states,
            Color? nonDefaultFillColor)
        {
            IReadOnlySet<WidgetState> pressedStates = WithInteractionState(states, WidgetState.Pressed);
            return CurrentWidget.OverlayColor?.Resolve(pressedStates)
                   ?? checkboxTheme.OverlayColor?.Resolve(pressedStates)
                   ?? (nonDefaultFillColor != null
                       ? WithAlpha(nonDefaultFillColor!, RadialReactionAlpha)
                       : ResolveDefaultOverlayColor(theme, pressedStates));
        }

        private Color ResolveLegacyOverlayColor(
            ThemeData theme,
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states,
            Color? legacyColor)
        {
            return CurrentWidget.OverlayColor?.Resolve(states)
                   ?? legacyColor
                   ?? checkboxTheme.OverlayColor?.Resolve(states)
                   ?? ResolveDefaultOverlayColor(theme, states);
        }

        private MouseCursor ResolveMouseCursor(
            CheckboxThemeData checkboxTheme,
            IReadOnlySet<WidgetState> states)
        {
            return ResolveWidgetMouseCursor(CurrentWidget.MouseCursor, states)
                   ?? checkboxTheme.MouseCursor?.Resolve(states)
                   ?? (OperatingSystem.IsBrowser()
                       && !states.Contains(WidgetState.Disabled)
                           ? SystemMouseCursors.Click
                           : SystemMouseCursors.Basic);
        }

        private static MouseCursor? ResolveWidgetMouseCursor(
            MouseCursor? cursor,
            IReadOnlySet<WidgetState> states)
        {
            return cursor is WidgetStateMouseCursor stateCursor
                ? stateCursor.Resolve(states)
                : cursor;
        }

        private bool IsAdaptiveCupertino(ThemeData theme)
        {
            return CurrentWidget._checkboxType == CheckboxType.Adaptive
                   && theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS;
        }

        private IReadOnlySet<WidgetState> WithError(IReadOnlySet<WidgetState> states)
        {
            var result = new HashSet<WidgetState>(states);
            if (CurrentWidget.IsError)
            {
                result.Add(WidgetState.Error);
            }
            else
            {
                result.Remove(WidgetState.Error);
            }

            return result;
        }

        private static IReadOnlySet<WidgetState> WithSelected(IReadOnlySet<WidgetState> states, bool selected)
        {
            var result = new HashSet<WidgetState>(states);
            if (selected)
            {
                result.Add(WidgetState.Selected);
            }
            else
            {
                result.Remove(WidgetState.Selected);
            }

            return result;
        }

        private static IReadOnlySet<WidgetState> WithInteractionState(
            IReadOnlySet<WidgetState> states,
            WidgetState interaction)
        {
            return new HashSet<WidgetState>(states) { interaction };
        }

        private static bool IsSelected(bool? value) => value ?? true;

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
                    ? WithOpacity(theme.ColorScheme.OnSurface, 0.38)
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
                    : new BorderSide(WithOpacity(theme.ColorScheme.OnSurface, 0.38), 2.0);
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
                    return WithAlpha(
                        ResolveDefaultFillColor(theme, states),
                        RadialReactionAlpha);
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
                    return WithOpacity(theme.ColorScheme.Error, 0.10);
                }
                if (hovered)
                {
                    return WithOpacity(theme.ColorScheme.Error, 0.08);
                }
            }
            if (selected)
            {
                if (pressed)
                {
                    return WithOpacity(theme.ColorScheme.OnSurface, 0.10);
                }
                if (hovered)
                {
                    return WithOpacity(theme.ColorScheme.Primary, 0.08);
                }
                if (focused)
                {
                    return WithOpacity(theme.ColorScheme.Primary, 0.10);
                }
                return Colors.Transparent;
            }
            if (pressed)
            {
                return WithOpacity(theme.ColorScheme.Primary, 0.10);
            }
            if (hovered)
            {
                return WithOpacity(theme.ColorScheme.OnSurface, 0.08);
            }
            if (focused)
            {
                return WithOpacity(theme.ColorScheme.OnSurface, 0.10);
            }
            return Colors.Transparent;
        }

        private static Color WithAlpha(Color color, int alpha) => color.WithAlpha(alpha);

private static Color WithOpacity(Color color, double opacity) => color.WithOpacity(opacity);
    }
}

internal sealed class CheckboxPainter : ToggleablePainter
{
    private const double EdgeSize = 18.0;
    private const double StrokeWidth = 2.0;

    private bool? _value;
    private bool? _previousValue;
    private Color _checkColor = null!;
    private BorderSide? _activeSide;
    private BorderSide? _inactiveSide;
    private EdgeInsets _markInsets = EdgeInsets.Zero;
    private ShapeBorder _shape = new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(2.0));

    public CheckboxPainter(
        Animation<double> position,
        Animation<double> reaction,
        Animation<double> reactionHoverFade,
        Animation<double> reactionFocusFade)
        : base(position, reaction, reactionHoverFade, reactionFocusFade)
    {
    }

    internal bool? Value => _value;

    internal bool? PreviousValue => _previousValue;

    internal Color CheckColor => _checkColor;

    internal BorderSide? ActiveSide => _activeSide;

    internal BorderSide? InactiveSide => _inactiveSide;

    internal ShapeBorder Shape => _shape;

    internal Color ActiveReactionColor => ReactionColor;

    internal void Configure(
        bool? value,
        bool? previousValue,
        Color activeColor,
        Color inactiveColor,
        Color checkColor,
        BorderSide? activeSide,
        BorderSide? inactiveSide,
        ShapeBorder shape,
        EdgeInsets markInsets,
        double splashRadius,
        Color reactionColor,
        Color inactiveReactionColor,
        Color hoverColor,
        Color focusColor,
        Offset? downPosition,
        bool isFocused,
        bool isHovered)
    {
        DebugAssertions.Assert(markInsets.IsNonNegative, "markInsets must be non-negative.");
        _value = value;
        _previousValue = previousValue;
        ActiveColor = activeColor;
        InactiveColor = inactiveColor;
        _checkColor = checkColor;
        _activeSide = activeSide;
        _inactiveSide = inactiveSide;
        _shape = shape;
        _markInsets = markInsets;
        SplashRadius = splashRadius;
        ReactionColor = reactionColor;
        InactiveReactionColor = inactiveReactionColor;
        HoverColor = hoverColor;
        FocusColor = focusColor;
        DownPosition = downPosition;
        IsFocused = isFocused;
        IsHovered = isHovered;
        NotifyPainterChanged();
    }

    public override void Paint(PaintingContext context, Size size)
    {
        var center = new Offset(size.Width / 2.0, size.Height / 2.0);
        PaintRadialReaction(context, center);

        var origin = new Offset(
            center.Dx - (EdgeSize / 2.0),
            center.Dy - (EdgeSize / 2.0));
        double normalized = Position.Status is AnimationStatus.Forward or AnimationStatus.Completed
            ? Position.Value
            : 1.0 - Position.Value;

        if (_previousValue == false || _value == false)
        {
            double t = _value == false ? 1.0 - normalized : normalized;
            if (t <= 0.5)
            {
                BorderSide? side = MaterialThemeLerp.BorderSide(
                    _inactiveSide,
                    _activeSide,
                    t * 2.0);
                DrawBox(context, origin, t, side);
                return;
            }

            DrawBox(context, origin, t, _activeSide);
            double shrink = (t - 0.5) * 2.0;
            if (_value is null || _previousValue is null)
            {
                DrawDash(context, origin, shrink);
            }
            else
            {
                DrawCheck(context, origin, shrink);
            }
            return;
        }

        DrawBox(context, origin, 1.0, _activeSide);
        if (normalized <= 0.5)
        {
            double shrink = 1.0 - (normalized * 2.0);
            if (_previousValue is null)
            {
                DrawDash(context, origin, shrink);
            }
            else
            {
                DrawCheck(context, origin, shrink);
            }
        }
        else
        {
            double shrink = (normalized - 0.5) * 2.0;
            if (_value is null)
            {
                DrawDash(context, origin, shrink);
            }
            else
            {
                DrawCheck(context, origin, shrink);
            }
        }
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        return !ReferenceEquals(this, oldDelegate);
    }

    private void DrawBox(
        PaintingContext context,
        Offset origin,
        double t,
        BorderSide? side)
    {
        // Dart's `_drawBox`: the interior through the shape, then the side through `shape.copyWith`.
        Rect outer = OuterRectAt(origin, t);
        var paint = new Paint { Color = ColorAt(t) };
        if (_shape.PreferPaintInterior)
        {
            _shape.PaintInterior(context, outer, paint);
        }
        else
        {
            context.Canvas.DrawPath(_shape.GetOuterPath(outer), paint);
        }

        if (side is { } borderSide && _shape is OutlinedBorder outlined)
        {
            outlined.CopyWith(side: borderSide).Paint(context, outer);
        }
    }

    private Rect OuterRectAt(Offset origin, double t)
    {
        double inset = 1.0 - (Math.Abs(t - 0.5) * 2.0);
        double size = EdgeSize - (inset * 2.0);
        return Rect.FromLTWH(
            origin.Dx + inset,
            origin.Dy + inset,
            size,
            size);
    }

    private Color ColorAt(double t)
    {
        return t >= 0.25
            ? ActiveColor
            : LerpColor(InactiveColor, ActiveColor, t * 4.0);
    }

    // Dart's `_createStrokePaint`.
    private Paint CreateStrokePaint(Rect square) => new()
    {
        Color = _checkColor,
        Style = PaintingStyle.Stroke,
        // Shrink the stroke by the same factor so a smaller mark doesn't look chunky.
        StrokeWidth = StrokeWidth * (square.Width / EdgeSize),
    };

    // Dart's `_markSquare`: the square that the check mark or the indeterminate dash is drawn in.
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

    // Dart's `_drawCheck`: both strokes are one path, so they meet in a miter join.
    private void DrawCheck(PaintingContext context, Offset origin, double t)
    {
        if (MarkSquare() is not { } square)
        {
            return;
        }

        var start = new Offset(square.Left + (square.Width * 0.15), square.Top + (square.Height * 0.45));
        var middle = new Offset(square.Left + (square.Width * 0.40), square.Top + (square.Height * 0.70));
        var end = new Offset(square.Left + (square.Width * 0.85), square.Top + (square.Height * 0.25));
        var path = new Plumix.UI.Path();
        if (t < 0.5)
        {
            Offset drawMiddle = LerpPoint(start, middle, t * 2.0);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + drawMiddle.Dx, origin.Dy + drawMiddle.Dy);
        }
        else
        {
            Offset drawEnd = LerpPoint(middle, end, (t - 0.5) * 2.0);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + middle.Dx, origin.Dy + middle.Dy);
            path.LineTo(origin.Dx + drawEnd.Dx, origin.Dy + drawEnd.Dy);
        }

        context.Canvas.DrawPath(path, CreateStrokePaint(square));
    }

    // Dart's `_drawDash`.
    private void DrawDash(PaintingContext context, Offset origin, double t)
    {
        if (MarkSquare() is not { } square)
        {
            return;
        }

        var start = new Offset(square.Left + (square.Width * 0.20), square.Top + (square.Height * 0.50));
        var middle = new Offset(square.Left + (square.Width * 0.50), square.Top + (square.Height * 0.50));
        var end = new Offset(square.Left + (square.Width * 0.80), square.Top + (square.Height * 0.50));
        Offset drawStart = LerpPoint(start, middle, 1.0 - t);
        Offset drawEnd = LerpPoint(middle, end, t);
        context.Canvas.DrawLine(
            origin + (Offset)drawStart,
            origin + (Offset)drawEnd,
            CreateStrokePaint(square));
    }

    private static Offset LerpPoint(Offset from, Offset to, double t)
    {
        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new Offset(
            from.Dx + ((to.Dx - from.Dx) * clampedT),
            from.Dy + ((to.Dy - from.Dy) * clampedT));
    }
}
