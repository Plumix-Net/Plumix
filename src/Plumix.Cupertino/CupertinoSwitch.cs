using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using BoxShadow = Plumix.Rendering.BoxShadow;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/switch.dart

public sealed class CupertinoSwitch : StatefulWidget
{
    public CupertinoSwitch(
        bool value,
        Action<bool>? onChanged,
        Color? activeColor = null,
        Color? trackColor = null,
        Color? activeTrackColor = null,
        Color? inactiveTrackColor = null,
        Color? thumbColor = null,
        Color? inactiveThumbColor = null,
        bool? applyTheme = null,
        Color? focusColor = null,
        Color? onLabelColor = null,
        Color? offLabelColor = null,
        ImageProvider? activeThumbImage = null,
        ImageErrorListener? onActiveThumbImageError = null,
        ImageProvider? inactiveThumbImage = null,
        ImageErrorListener? onInactiveThumbImageError = null,
        IWidgetStateProperty<Color?>? trackOutlineColor = null,
        WidgetStateProperty<double?>? trackOutlineWidth = null,
        WidgetStateProperty<Icon?>? thumbIcon = null,
        IWidgetStateProperty<MouseCursor>? mouseCursor = null,
        FocusNode? focusNode = null,
        Action<bool>? onFocusChange = null,
        bool autofocus = false,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        Key? key = null) : base(key)
    {
        if (activeThumbImage is null && onActiveThumbImageError is not null)
        {
            throw new ArgumentException(
                "onActiveThumbImageError requires activeThumbImage.",
                nameof(onActiveThumbImageError));
        }
        if (inactiveThumbImage is null && onInactiveThumbImageError is not null)
        {
            throw new ArgumentException(
                "onInactiveThumbImageError requires inactiveThumbImage.",
                nameof(onInactiveThumbImageError));
        }
        if (activeTrackColor is not null && activeColor is not null)
        {
            throw new ArgumentException("activeTrackColor and activeColor cannot both be supplied.");
        }
        if (inactiveTrackColor is not null && trackColor is not null)
        {
            throw new ArgumentException("inactiveTrackColor and trackColor cannot both be supplied.");
        }

        Value = value;
        OnChanged = onChanged;
        ActiveTrackColor = activeTrackColor ?? activeColor;
        InactiveTrackColor = inactiveTrackColor ?? trackColor;
        ThumbColor = thumbColor;
        InactiveThumbColor = inactiveThumbColor;
        ApplyTheme = applyTheme;
        FocusColor = focusColor;
        OnLabelColor = onLabelColor;
        OffLabelColor = offLabelColor;
        ActiveThumbImage = activeThumbImage;
        OnActiveThumbImageError = onActiveThumbImageError;
        InactiveThumbImage = inactiveThumbImage;
        OnInactiveThumbImageError = onInactiveThumbImageError;
        TrackOutlineColor = trackOutlineColor;
        TrackOutlineWidth = trackOutlineWidth;
        ThumbIcon = thumbIcon;
        MouseCursor = mouseCursor;
        FocusNode = focusNode;
        OnFocusChange = onFocusChange;
        Autofocus = autofocus;
        DragStartBehavior = dragStartBehavior;
    }

    public bool Value { get; }

    public Action<bool>? OnChanged { get; }

    [Obsolete("Use ActiveTrackColor instead. Mirrors Flutter's deprecation after v3.24.0-0.2.pre.")]
    public Color? ActiveColor => ActiveTrackColor;

    [Obsolete("Use InactiveTrackColor instead. Mirrors Flutter's deprecation after v3.24.0-0.2.pre.")]
    public Color? TrackColor => InactiveTrackColor;

    public Color? ActiveTrackColor { get; }

    public Color? InactiveTrackColor { get; }

    public Color? ThumbColor { get; }

    public Color? InactiveThumbColor { get; }

    public bool? ApplyTheme { get; }

    public Color? FocusColor { get; }

    public Color? OnLabelColor { get; }

    public Color? OffLabelColor { get; }

    public ImageProvider? ActiveThumbImage { get; }

    public ImageErrorListener? OnActiveThumbImageError { get; }

    public ImageProvider? InactiveThumbImage { get; }

    public ImageErrorListener? OnInactiveThumbImageError { get; }

    public IWidgetStateProperty<Color?>? TrackOutlineColor { get; }

    public WidgetStateProperty<double?>? TrackOutlineWidth { get; }

    public WidgetStateProperty<Icon?>? ThumbIcon { get; }

    public IWidgetStateProperty<MouseCursor>? MouseCursor { get; }

    public FocusNode? FocusNode { get; }

    public Action<bool>? OnFocusChange { get; }

    public bool Autofocus { get; }

    public DragStartBehavior DragStartBehavior { get; }

    public override State CreateState() => new CupertinoSwitchState();

    private sealed class CupertinoSwitchState : ToggleableState<CupertinoSwitch>
    {
        private const double DisabledOpacity = 0.5;
        private const double TrackWidth = 51.0;
        // The fraction of the track width a drag has to cover before the switch commits to the other value.
        private const double DragCommitThreshold = 0.7;
        // The same fraction for a drag that goes back after the value changed while dragging.
        private const double DragReverseThreshold = 0.2;
        private static readonly Size SwitchSize = new(59.0, 39.0);
        private static readonly CupertinoDynamicColor DefaultOffLabelColor =
            CupertinoDynamicColor.WithBrightnessAndContrast(
                debugLabel: "offSwitchLabel",
                // Source: https://github.com/flutter/flutter/pull/39993#discussion_r321946033
                color: Color.FromARGB(255, 179, 179, 179),
                // Source: https://github.com/flutter/flutter/pull/39993#issuecomment-535196665
                darkColor: Color.FromARGB(255, 179, 179, 179),
                // Source: https://github.com/flutter/flutter/pull/127776#discussion_r1244208264
                highContrastColor: Color.FromARGB(255, 255, 255, 255),
                darkHighContrastColor: Color.FromARGB(255, 255, 255, 255));

        private readonly CupertinoSwitchPainter _painter = new();

        // The global position where the user first touched the screen. This value to
        // calculate the initial drag delta.
        private Offset _dragStartPosition = Offset.Zero;

        // The cumulative horizontal drag delta, normalized as a fraction of the
        // track width.
        private double _dragDelta;

        // The transient value of the switch determined by _dragDelta during a
        // drag.
        private bool? _dragValue;
        private bool _needsPositionAnimation;

        public override void InitState()
        {
            base.InitState();
            PositionController.Duration = TimeSpan.FromMilliseconds(200);
            ReactionController.Duration = TimeSpan.FromMilliseconds(300);
            Position.Curve = Curves.Ease;
            Position.ReverseCurve = new FlippedCurve(Curves.Ease);
        }

        public override void DidUpdateWidget(CupertinoSwitch oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.Value != Widget.Value)
            {
                AnimateToValue();
            }
        }

        public override void Dispose()
        {
            _painter.Dispose();
            base.Dispose();
        }

        public override Action<bool?>? OnChanged => Widget.OnChanged is not null ? HandleChanged : null;

        public override bool Tristate => false;

        public override bool? Value => Widget.Value;

        public override Widget Build(BuildContext context)
        {
            if (_needsPositionAnimation)
            {
                _needsPositionAnimation = false;
                AnimateToValue();
            }

            CupertinoThemeData theme = CupertinoTheme.Of(context);

            // Colors need to be resolved in selected and non selected states separately
            // so that they can be lerped between.
            HashSet<WidgetState> activeStates = States;
            activeStates.Add(WidgetState.Selected);
            HashSet<WidgetState> inactiveStates = States;
            inactiveStates.Remove(WidgetState.Selected);
            Color activeColor = CupertinoDynamicColor.Resolve(
                Widget.ActiveTrackColor
                ?? ((Widget.ApplyTheme ?? theme.ApplyThemeToAll) ? theme.PrimaryColor : null)
                ?? CupertinoColors.SystemGreen,
                context);
            Color activeThumbColor = ResolveThumbColor(Widget.ThumbColor, activeStates)
                                     ?? WidgetThumbColor(activeStates)
                                     ?? CupertinoColors.White;
            Color inactiveThumbColor = ResolveThumbColor(Widget.InactiveThumbColor, inactiveStates)
                                       ?? WidgetThumbColor(inactiveStates)
                                       ?? activeThumbColor;
            Color activeTrackColor = WidgetTrackColor(activeStates) ?? activeColor;
            Color inactiveTrackColor = ResolveTrackColor(Widget.InactiveTrackColor, inactiveStates)
                                       ?? CupertinoDynamicColor.Resolve(CupertinoColors.SecondarySystemFill, context);
            var activePressedStates = new HashSet<WidgetState>(activeStates) { WidgetState.Pressed };
            Color activePressedThumbColor = ResolveThumbColor(Widget.ThumbColor, activePressedStates)
                                            ?? WidgetThumbColor(activePressedStates)
                                            ?? CupertinoColors.White;
            var inactivePressedStates = new HashSet<WidgetState>(inactiveStates) { WidgetState.Pressed };
            Color inactivePressedThumbColor = ResolveThumbColor(Widget.ThumbColor, inactivePressedStates)
                                              ?? WidgetThumbColor(inactivePressedStates)
                                              ?? CupertinoColors.White;
            Color focusColor = CupertinoDynamicColor.Resolve(
                Widget.FocusColor
                ?? HSLColor.FromColor(activeColor.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity))
                    .WithLightness(CupertinoConstants.CupertinoFocusColorBrightness)
                    .WithSaturation(CupertinoConstants.CupertinoFocusColorSaturation)
                    .ToColor(),
                context);
            bool showLabels = MediaQuery.OnOffSwitchLabelsOf(context);
            Color onLabelColor = CupertinoDynamicColor.Resolve(
                Widget.OnLabelColor ?? CupertinoColors.White,
                context);
            Color offLabelColor = CupertinoDynamicColor.Resolve(
                Widget.OffLabelColor ?? DefaultOffLabelColor,
                context);
            HashSet<WidgetState> currentStates = States;

            _painter.Position = Position;
            _painter.Reaction = Reaction;
            _painter.ReactionFocusFade = ReactionFocusFade;
            _painter.ReactionHoverFade = ReactionHoverFade;
            _painter.DownPosition = DownPosition;
            _painter.IsHovered = currentStates.Contains(WidgetState.Hovered);
            _painter.PositionController = PositionController;
            _painter.Configure(
                textDirection: Directionality.Of(context),
                focused: currentStates.Contains(WidgetState.Focused),
                activeTrackColor: activeTrackColor,
                inactiveTrackColor: inactiveTrackColor,
                activeThumbColor: activeThumbColor,
                inactiveThumbColor: inactiveThumbColor,
                activePressedThumbColor: activePressedThumbColor,
                inactivePressedThumbColor: inactivePressedThumbColor,
                activeOutlineColor: Widget.TrackOutlineColor?.Resolve(activeStates),
                inactiveOutlineColor: Widget.TrackOutlineColor?.Resolve(inactiveStates),
                activeOutlineWidth: Widget.TrackOutlineWidth?.Resolve(activeStates),
                inactiveOutlineWidth: Widget.TrackOutlineWidth?.Resolve(inactiveStates),
                activeIcon: Widget.ThumbIcon?.Resolve(activeStates),
                inactiveIcon: Widget.ThumbIcon?.Resolve(inactiveStates),
                iconTheme: IconTheme.Of(context),
                focusColor: focusColor,
                showLabels: showLabels,
                onLabelColor: onLabelColor,
                offLabelColor: offLabelColor,
                activeThumbImage: Widget.ActiveThumbImage,
                onActiveThumbImageError: Widget.OnActiveThumbImageError,
                inactiveThumbImage: Widget.InactiveThumbImage,
                onInactiveThumbImageError: Widget.OnInactiveThumbImageError,
                backgroundColor: theme.ScaffoldBackgroundColor,
                imageConfiguration: ImageConfigurationUtils.CreateLocalImageConfiguration(context));

            return new Semantics(
                toggled: Widget.Value,
                child: new GestureDetector(
                    excludeFromSemantics: true,
                    onTapDown: HandleOnTapDown,
                    onHorizontalDragStart: HandleDragStart,
                    onHorizontalDragUpdate: HandleDragUpdate,
                    onHorizontalDragEnd: HandleDragEnd,
                    dragStartBehavior: Widget.DragStartBehavior,
                    child: new Opacity(
                        OnChanged is null ? DisabledOpacity : 1.0,
                        BuildToggleable(
                            mouseCursor: Widget.MouseCursor ?? DefaultMouseCursor(),
                            focusNode: Widget.FocusNode,
                            onFocusChange: Widget.OnFocusChange,
                            autofocus: Widget.Autofocus,
                            size: SwitchSize,
                            painter: _painter))));
        }

        // Dart's `_widgetThumbColor.resolve(states)`.
        private Color? WidgetThumbColor(IReadOnlySet<WidgetState> states) =>
            states.Contains(WidgetState.Selected) ? Widget.ThumbColor : Widget.InactiveThumbColor;

        // Dart's `_widgetTrackColor.resolve(states)`.
        private Color? WidgetTrackColor(IReadOnlySet<WidgetState> states) =>
            states.Contains(WidgetState.Selected) ? Widget.ActiveTrackColor : Widget.InactiveTrackColor;

        // Dart's `_resolveTrackColor`.
        private static Color? ResolveTrackColor(Color? trackColor, IReadOnlySet<WidgetState> states) =>
            trackColor is WidgetStateColor ? WidgetStateProperty<Color?>.ResolveAs(trackColor, states) : trackColor;

        // Dart's `_resolveThumbColor`.
        private static Color? ResolveThumbColor(Color? thumbColor, IReadOnlySet<WidgetState> states) =>
            thumbColor is WidgetStateColor ? WidgetStateProperty<Color?>.ResolveAs(thumbColor, states) : thumbColor;

        private static WidgetStateProperty<MouseCursor> DefaultMouseCursor()
        {
            return WidgetStateProperty<MouseCursor>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return Plumix.UI.MouseCursor.Defer;
                }
                return OperatingSystem.IsBrowser()
                    ? SystemMouseCursors.Click
                    : Plumix.UI.MouseCursor.Defer;
            });
        }

        private void HandleOnTapDown(TapDownDetails details)
        {
            if (IsInteractive)
            {
                _dragStartPosition = details.GlobalPosition;
            }
        }

        private void HandleDragStart(DragStartDetails details)
        {
            if (IsInteractive)
            {
                ReactionController.Forward();

                if (_dragStartPosition != Offset.Zero)
                {
                    double delta = (details.GlobalPosition - _dragStartPosition).Dx / TrackWidth;
                    _dragDelta = Directionality.Of(Context) == TextDirection.Rtl ? -delta : delta;
                }

                _dragValue = Value;
            }
        }

        private void HandleDragUpdate(DragUpdateDetails details)
        {
            if (IsInteractive)
            {
                double delta = details.PrimaryDelta!.Value / TrackWidth;
                _dragDelta += Directionality.Of(Context) == TextDirection.Rtl ? -delta : delta;

                bool valueChangedWhileDragging = Widget.Value != _dragValue;
                double threshold = valueChangedWhileDragging ? DragReverseThreshold : DragCommitThreshold;
                double effectiveThreshold = Widget.Value ? -threshold : threshold;

                bool newDragValue = _dragDelta >= effectiveThreshold;
                if (_dragValue != newDragValue)
                {
                    EmitVibration();
                    if (newDragValue)
                    {
                        PositionController.Forward();
                    }
                    else
                    {
                        PositionController.Reverse();
                    }

                    _dragValue = newDragValue;
                }
            }
        }

        private void HandleDragEnd(DragEndDetails details)
        {
            if (_dragValue != Widget.Value)
            {
                Widget.OnChanged?.Invoke(!Widget.Value);
                // Wait to finish the animation until Widget.Value has changed to
                // !Widget.Value as part of the Widget.OnChanged call above.
                SetState(() => _needsPositionAnimation = true);
            }

            _dragStartPosition = Offset.Zero;
            _dragDelta = 0.0;
            _dragValue = null;
            ReactionController.Reverse();
        }

        private void HandleChanged(bool? value)
        {
            DebugAssertions.Assert(value is not null);
            DebugAssertions.Assert(Widget.OnChanged is not null);
            Widget.OnChanged?.Invoke(value!.Value);
            EmitVibration();
        }

        private static void EmitVibration()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                _ = HapticFeedback.LightImpact();
            }
        }
    }
}

internal sealed class CupertinoSwitchPainter : ToggleablePainter
{
    private const double TrackWidth = 51.0;
    private const double TrackHeight = 31.0;
    private const double TrackRadius = TrackHeight / 2.0;
    private const double ThumbDiameter = 28.0;
    private const double DefaultIconSize = 16.0;
    private static readonly Color ThumbBorderColor = new Color(0x0A000000);

    // switch.dart `_kSwitchBoxShadows`.
    private static readonly IReadOnlyList<BoxShadow> SwitchBoxShadows =
    [
        new BoxShadow(color: new Color(0x26000000), offset: new Offset(0, 3), blurRadius: 8.0),
        new BoxShadow(color: new Color(0x0F000000), offset: new Offset(0, 3), blurRadius: 1.0),
    ];

    private AnimationController? _positionController;
    private CurvedAnimation? _colorAnimation;
    private BoxPainter? _thumbPainter;
    private TextPainter? _textPainter;
    private Color? _cachedThumbColor;
    private ImageProvider? _cachedThumbImage;
    private ImageErrorListener? _cachedThumbImageError;
    private bool _isPainting;
    private TextDirection _textDirection;
    private Color _activeTrackColor = null!;
    private Color _inactiveTrackColor = null!;
    private Color _activeThumbColor = null!;
    private Color _inactiveThumbColor = null!;
    private Color _activePressedThumbColor = null!;
    private Color _inactivePressedThumbColor = null!;
    private Color? _activeOutlineColor;
    private Color? _inactiveOutlineColor;
    private double? _activeOutlineWidth;
    private double? _inactiveOutlineWidth;
    private Icon? _activeIcon;
    private Icon? _inactiveIcon;
    private IconThemeData _iconTheme = IconThemeData.Fallback;
    private bool _showLabels;
    private Color _onLabelColor = null!;
    private Color _offLabelColor = null!;
    private ImageProvider? _activeThumbImage;
    private ImageErrorListener? _onActiveThumbImageError;
    private ImageProvider? _inactiveThumbImage;
    private ImageErrorListener? _onInactiveThumbImageError;
    private Color _backgroundColor = null!;
    private ImageConfiguration _imageConfiguration = ImageConfiguration.Empty;

    public AnimationController PositionController
    {
        get => _positionController!;
        set
        {
            if (ReferenceEquals(value, _positionController))
            {
                return;
            }

            _positionController = value;
            _colorAnimation?.Dispose();
            _colorAnimation = new CurvedAnimation(
                parent: value,
                curve: Curves.EaseOut,
                reverseCurve: Curves.EaseIn);
            NotifyListeners();
        }
    }

    internal static Size TrackSize => new(TrackWidth, TrackHeight);

    internal Color ActiveTrackColor => _activeTrackColor;

    internal Color InactiveTrackColor => _inactiveTrackColor;

    internal Color ActiveThumbColor => _activeThumbColor;

    internal Color EffectiveFocusColor => FocusColor;

    internal Color? ActiveOutlineColor => _activeOutlineColor;

    internal Color? InactiveOutlineColor => _inactiveOutlineColor;

    internal double? ActiveOutlineWidth => _activeOutlineWidth;

    internal double? InactiveOutlineWidth => _inactiveOutlineWidth;

    internal double PositionValue => Position.Value;

    internal bool ShowLabels => _showLabels;

    internal Color OnLabelColor => _onLabelColor;

    internal Color OffLabelColor => _offLabelColor;

    public void Configure(
        TextDirection textDirection,
        bool focused,
        Color activeTrackColor,
        Color inactiveTrackColor,
        Color activeThumbColor,
        Color inactiveThumbColor,
        Color activePressedThumbColor,
        Color inactivePressedThumbColor,
        Color? activeOutlineColor,
        Color? inactiveOutlineColor,
        double? activeOutlineWidth,
        double? inactiveOutlineWidth,
        Icon? activeIcon,
        Icon? inactiveIcon,
        IconThemeData iconTheme,
        Color focusColor,
        bool showLabels,
        Color onLabelColor,
        Color offLabelColor,
        ImageProvider? activeThumbImage,
        ImageErrorListener? onActiveThumbImageError,
        ImageProvider? inactiveThumbImage,
        ImageErrorListener? onInactiveThumbImageError,
        Color backgroundColor,
        ImageConfiguration imageConfiguration)
    {
        _textDirection = textDirection;
        IsFocused = focused;
        _activeTrackColor = activeTrackColor;
        _inactiveTrackColor = inactiveTrackColor;
        _activeThumbColor = activeThumbColor;
        _inactiveThumbColor = inactiveThumbColor;
        _activePressedThumbColor = activePressedThumbColor;
        _inactivePressedThumbColor = inactivePressedThumbColor;
        _activeOutlineColor = activeOutlineColor;
        _inactiveOutlineColor = inactiveOutlineColor;
        _activeOutlineWidth = activeOutlineWidth;
        _inactiveOutlineWidth = inactiveOutlineWidth;
        _activeIcon = activeIcon;
        _inactiveIcon = inactiveIcon;
        _iconTheme = iconTheme;
        FocusColor = focusColor;
        _showLabels = showLabels;
        _onLabelColor = onLabelColor;
        _offLabelColor = offLabelColor;
        _activeThumbImage = activeThumbImage;
        _onActiveThumbImageError = onActiveThumbImageError;
        _inactiveThumbImage = inactiveThumbImage;
        _onInactiveThumbImageError = onInactiveThumbImageError;
        _backgroundColor = backgroundColor;
        _imageConfiguration = imageConfiguration;
        NotifyListeners();
    }

    public override void Paint(PaintingContext context, Size size)
    {
        double currentValue = Position.Value;
        double visualPosition = _textDirection == TextDirection.Ltr ? currentValue : 1.0 - currentValue;
        double pressedExtension = Reaction.Value * CupertinoThumbPainter.Extension;
        var thumbSize = new Size(ThumbDiameter + pressedExtension, ThumbDiameter);
        double colorPosition = _colorAnimation!.Value;
        Color trackColor = Color.Lerp(_inactiveTrackColor, _activeTrackColor, currentValue);
        Color thumbColor = ResolveThumbColor(colorPosition);
        thumbColor = Color.AlphaBlend(thumbColor, _backgroundColor);
        Color? outlineColor = _inactiveOutlineColor != null && _activeOutlineColor != null
            ? Color.Lerp(_inactiveOutlineColor!, _activeOutlineColor!, colorPosition)
            : null;
        double? outlineWidth = ColorUtilities.LerpDouble(
            _inactiveOutlineWidth,
            _activeOutlineWidth,
            colorPosition);
        Icon? icon = currentValue < 0.5 ? _inactiveIcon : _activeIcon;
        ImageProvider? image = currentValue < 0.5 ? _inactiveThumbImage : _activeThumbImage;
        ImageErrorListener? imageError = currentValue < 0.5
            ? _onInactiveThumbImageError
            : _onActiveThumbImageError;

        double trackX = (size.Width - TrackWidth) / 2.0;
        double trackY = (size.Height - TrackHeight) / 2.0;
        var trackRect = Rect.FromLTWH(trackX, trackY, TrackWidth, TrackHeight);
        var trackRRect = RRect.FromRectAndRadius(trackRect, TrackRadius);
        double horizontalProgress = visualPosition * (20.0 - pressedExtension);
        double thumbX = trackX + TrackRadius + (pressedExtension / 2.0)
                        - (thumbSize.Width / 2.0) + horizontalProgress;
        double thumbY = trackY - ((thumbSize.Height / 2.0) - TrackRadius);
        var thumbBounds = Rect.FromLTWH(thumbX, thumbY, thumbSize.Width, thumbSize.Height);

        context.Canvas.DrawRRect(trackRRect, new Paint { Color = trackColor });
        if (outlineColor != null)
        {
            Rect outlineRect = trackRect.Deflate(1.0);
            context.Canvas.DrawRRect(
                RRect.FromRectAndRadius(outlineRect, TrackRadius),
                new Paint
                {
                    Color = outlineColor,
                    Style = PaintingStyle.Stroke,
                    StrokeWidth = outlineWidth ?? 2.0,
                });
        }
        if (IsFocused)
        {
            context.Canvas.DrawRRect(
                RRect.FromRectAndRadius(trackRect.Inflate(1.75), TrackRadius + 1.75),
                new Paint
                {
                    Color = FocusColor,
                    Style = PaintingStyle.Stroke,
                    StrokeWidth = 3.5,
                });
        }

        context.PushClipRRect(
            false,
            new Offset(0, 0),
            trackRect,
            RRect.FromRectAndRadius(trackRect, TrackRadius),
            (clippedContext, _) =>
        {
            if (_showLabels)
            {
                PaintLabels(clippedContext, trackRect, visualPosition);
            }
            PaintThumb(clippedContext, thumbBounds, thumbColor, image, imageError);
            if (icon?.IconData is not null)
            {
                PaintIcon(clippedContext, thumbBounds, icon, colorPosition);
            }
        });
    }

    public override void Dispose()
    {
        _thumbPainter?.Dispose();
        _thumbPainter = null;
        _cachedThumbColor = null;
        _cachedThumbImage = null;
        _cachedThumbImageError = null;
        _textPainter?.Dispose();
        _textPainter = null;
        _colorAnimation?.Dispose();
        base.Dispose();
    }

    private Color ResolveThumbColor(double currentValue)
    {
        if (Reaction.Status != AnimationStatus.Dismissed)
        {
            return Color.Lerp(
                _inactivePressedThumbColor,
                _activePressedThumbColor,
                currentValue);
        }
        if (PositionController.Status == AnimationStatus.Forward)
        {
            return Color.Lerp(_inactivePressedThumbColor, _activeThumbColor, currentValue);
        }
        if (PositionController.Status == AnimationStatus.Reverse)
        {
            return Color.Lerp(_inactiveThumbColor, _activePressedThumbColor, currentValue);
        }
        return Color.Lerp(_inactiveThumbColor, _activeThumbColor, currentValue);
    }

    private void PaintLabels(PaintingContext context, Rect trackRect, double visualPosition)
    {
        double reactionOpacity = 1.0 - Reaction.Value;
        double onOpacity = visualPosition * reactionOpacity;
        double offOpacity = (1.0 - visualPosition) * reactionOpacity;
        Offset onCenter;
        Offset offCenter;
        if (_textDirection == TextDirection.Ltr)
        {
            onCenter = new Offset(trackRect.Left + 11.0, trackRect.Center.Dy);
            offCenter = new Offset(trackRect.Right - 12.0, trackRect.Center.Dy);
        }
        else
        {
            onCenter = new Offset(trackRect.Right - 11.0, trackRect.Center.Dy);
            offCenter = new Offset(trackRect.Left + 12.0, trackRect.Center.Dy);
            (onOpacity, offOpacity) = (offOpacity, onOpacity);
        }

        Color onColor = WithOpacity(_onLabelColor, onOpacity);
        Color offColor = WithOpacity(_offLabelColor, offOpacity);
        context.Canvas.DrawRect(
            Rect.FromLTWH(onCenter.Dx - 0.5, onCenter.Dy - 5.0, 1.0, 10.0),
            new Paint { Color = onColor });
        context.Canvas.DrawCircle(
            offCenter,
            5.0,
            new Paint { Color = offColor, Style = PaintingStyle.Stroke, StrokeWidth = 1.0 });
    }

    private void PaintThumb(
        PaintingContext context,
        Rect thumbBounds,
        Color thumbColor,
        ImageProvider? image,
        ImageErrorListener? imageError)
    {
        try
        {
            _isPainting = true;
            if (_thumbPainter is null
                || _cachedThumbColor != thumbColor
                || !ReferenceEquals(_cachedThumbImage, image)
                || !ReferenceEquals(_cachedThumbImageError, imageError))
            {
                _thumbPainter?.Dispose();
                _cachedThumbColor = thumbColor;
                _cachedThumbImage = image;
                _cachedThumbImageError = imageError;
                var decoration = new ShapeDecoration(
                    Shape: new StadiumBorder(),
                    Color: thumbColor,
                    Image: image is null ? null : new DecorationImage(image, onError: imageError));
                _thumbPainter = decoration.CreateBoxPainter(HandleDecorationChanged);
            }

            BoxPainter thumbPainter = _thumbPainter;
            PaintCupertinoThumbShadowAndBorder(context.Canvas, thumbBounds.TopLeft, thumbBounds.Size);
            thumbPainter.Paint(
                context,
                thumbBounds.TopLeft,
                _imageConfiguration.CopyWith(size: thumbBounds.Size));
        }
        finally
        {
            _isPainting = false;
        }
    }

    private static void PaintCupertinoThumbShadowAndBorder(Canvas canvas, Offset thumbPaintOffset, Size thumbSize)
    {
        RRect thumbBounds = RRect.FromLTRBR(
            thumbPaintOffset.Dx,
            thumbPaintOffset.Dy,
            thumbPaintOffset.Dx + thumbSize.Width,
            thumbPaintOffset.Dy + thumbSize.Height,
            Radius.Circular(thumbSize.Height / 2.0));
        foreach (BoxShadow shadow in SwitchBoxShadows)
        {
            canvas.DrawRRect(thumbBounds.Shift(shadow.Offset), shadow.ToPaint());
        }

        canvas.DrawRRect(thumbBounds.Inflate(0.5), new Paint { Color = ThumbBorderColor });
    }

    private void PaintIcon(PaintingContext context, Rect thumbBounds, Icon icon, double currentValue)
    {
        Color inactiveColor = _inactiveIcon?.Color ?? CupertinoColors.Black;
        Color activeColor = _activeIcon?.Color ?? CupertinoColors.Black;
        Color iconColor = Color.Lerp(inactiveColor, activeColor, currentValue);
        double iconSize = icon.Size ?? DefaultIconSize;
        var style = new TextStyle(
            FontFamily: icon.IconData!.FontFamily,
            Package: icon.IconData.FontPackage,
            FontSize: iconSize,
            Color: iconColor,
            FontWeight: icon.FontWeight,
            Inherit: false,
            Shadows: icon.Shadows ?? _iconTheme.Shadows,
            FontVariations: BuildIconVariations(icon));
        _textPainter ??= new TextPainter(textDirection: _textDirection, maxLines: 1);
        _textPainter.TextDirection = _textDirection;
        _textPainter.Text = new TextSpan(char.ConvertFromUtf32(icon.IconData!.CodePoint), style: style);
        _textPainter.Layout();
        Offset offset = new(
            thumbBounds.Left + ((thumbBounds.Width - iconSize) / 2.0),
            thumbBounds.Top + ((thumbBounds.Height - iconSize) / 2.0));
        _textPainter.Paint(context.Canvas, offset);
    }

    private void HandleDecorationChanged()
    {
        if (!_isPainting)
        {
            NotifyListeners();
        }
    }

    private static Color WithOpacity(Color color, double opacity) => color.WithOpacity(opacity);

    private IReadOnlyList<FontVariation> BuildIconVariations(Icon icon)
    {
        var variations = new List<FontVariation>();
        if ((icon.Fill ?? _iconTheme.Fill) is double fill) variations.Add(new FontVariation("FILL", fill));
        if ((icon.Weight ?? _iconTheme.Weight) is double weight) variations.Add(new FontVariation("wght", weight));
        if ((icon.Grade ?? _iconTheme.Grade) is double grade) variations.Add(new FontVariation("GRAD", grade));
        if ((icon.OpticalSize ?? _iconTheme.OpticalSize) is double size)
        {
            variations.Add(new FontVariation("opsz", size));
        }
        return variations;
    }
}
