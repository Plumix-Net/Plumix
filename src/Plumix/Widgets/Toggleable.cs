using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/toggleable.dart

/// <summary>
/// Dart's <c>ToggleableStateMixin</c>: the animation logic of toggleable controls such as the checkbox and the switch.
/// </summary>
/// <remarks>
/// This base class works with any toggleable: it runs the position, reaction and hover/focus fade animations, and
/// <see cref="BuildToggleable"/> wires the gestures, focus and semantics around a painter. Derive from
/// <see cref="ToggleableState{TWidget}"/>, C#'s spelling of a mixin applied to <c>State&lt;T&gt;</c>.
/// </remarks>
public abstract class ToggleableState : State
{
    // Duration of the animation that moves the toggle from one state to another.
    private static readonly TimeSpan ToggleDuration = TimeSpan.FromMilliseconds(200);

    // Duration of the fade animation for the reaction when focus and hover occur.
    private static readonly TimeSpan ReactionFadeDuration = TimeSpan.FromMilliseconds(50);

    // Default duration of the radial reaction animation.
    private static readonly TimeSpan DefaultReactionAnimationDuration = TimeSpan.FromMilliseconds(100);

    private AnimationController _positionController = null!;
    private CurvedAnimation _position = null!;
    private AnimationController _reactionController = null!;
    private CurvedAnimation _reaction = null!;
    private CurvedAnimation _reactionHoverFade = null!;
    private AnimationController _reactionHoverFadeController = null!;
    private CurvedAnimation _reactionFocusFade = null!;
    private AnimationController _reactionFocusFadeController = null!;
    private Dictionary<Type, FlutterAction>? _actionMap;
    private Offset? _downPosition;
    private bool _focused;
    private bool _hovering;

    /// <summary>
    /// Used by subclasses to manipulate the visual value of the control.
    /// </summary>
    /// <remarks>
    /// Some controls respond to user input by updating their visual value. For example, the thumb of a switch moves
    /// from one position to another when dragged. These controls manipulate this animation controller to update their
    /// <see cref="Position"/> and eventually trigger an <see cref="OnChanged"/> callback when the animation reaches
    /// either 0.0 or 1.0.
    /// </remarks>
    public AnimationController PositionController => _positionController;

    /// <summary>
    /// The visual value of the control: 0.0 when it is inactive, 1.0 when it is active, and in between while it
    /// animates from one state to the other.
    /// </summary>
    public CurvedAnimation Position => _position;

    /// <summary>
    /// Used by subclasses to control the radial reaction animation, which some controls have in response to touches.
    /// </summary>
    public AnimationController ReactionController => _reactionController;

    /// <summary>The visual value of the radial reaction animation.</summary>
    public CurvedAnimation Reaction => _reaction;

    /// <summary>Controls the radial reaction's opacity animation for hover changes.</summary>
    public CurvedAnimation ReactionHoverFade => _reactionHoverFade;

    /// <summary>Controls the radial reaction's opacity animation for focus changes.</summary>
    public CurvedAnimation ReactionFocusFade => _reactionFocusFade;

    /// <summary>The amount of time a circular ink response should take to expand to its full size.</summary>
    public virtual TimeSpan? ReactionAnimationDuration => DefaultReactionAnimationDuration;

    /// <summary>
    /// Whether <see cref="Value"/> of this control can be changed by user interaction: true if
    /// <see cref="OnChanged"/> is not null.
    /// </summary>
    public virtual bool IsInteractive => OnChanged is not null;

    /// <summary>
    /// Called when the control changes value; if null, the control is not interactive.
    /// </summary>
    public abstract Action<bool?>? OnChanged { get; }

    /// <summary>
    /// False if this control is "inactive" (not checked, off, or unselected), true if it is active, and null for the
    /// indeterminate state of a <see cref="Tristate"/> control.
    /// </summary>
    public abstract bool? Value { get; }

    /// <summary>If true, <see cref="Value"/> can be true, false, or null, otherwise it must be true or false.</summary>
    public abstract bool Tristate { get; }

    public override void InitState()
    {
        base.InitState();
        _positionController = new AnimationController(
            duration: ToggleDuration,
            value: Value == false ? 0.0 : 1.0,
            vsync: this);
        _position = new CurvedAnimation(
            parent: _positionController,
            curve: Curves.EaseIn,
            reverseCurve: Curves.EaseOut);
        _reactionController = new AnimationController(
            duration: ReactionAnimationDuration ?? DefaultReactionAnimationDuration,
            vsync: this);
        _reaction = new CurvedAnimation(parent: _reactionController, curve: Curves.FastOutSlowIn);
        _reactionHoverFadeController = new AnimationController(
            duration: ReactionFadeDuration,
            value: _hovering || _focused ? 1.0 : 0.0,
            vsync: this);
        _reactionHoverFade = new CurvedAnimation(
            parent: _reactionHoverFadeController,
            curve: Curves.FastOutSlowIn);
        _reactionFocusFadeController = new AnimationController(
            duration: ReactionFadeDuration,
            value: _hovering || _focused ? 1.0 : 0.0,
            vsync: this);
        _reactionFocusFade = new CurvedAnimation(
            parent: _reactionFocusFadeController,
            curve: Curves.FastOutSlowIn);
    }

    /// <summary>
    /// Runs the <see cref="Position"/> animation to transition the control to a new <see cref="Value"/>.
    /// </summary>
    public void AnimateToValue()
    {
        if (Tristate)
        {
            if (Value is null)
            {
                _positionController.SetValue(0.0);
            }

            if (Value ?? true)
            {
                _positionController.Forward();
            }
            else
            {
                _positionController.Reverse();
            }
        }
        else
        {
            if (Value ?? false)
            {
                _positionController.Forward();
            }
            else
            {
                _positionController.Reverse();
            }
        }
    }

    public override void Dispose()
    {
        _positionController.Dispose();
        _position.Dispose();
        _reactionController.Dispose();
        _reaction.Dispose();
        _reactionHoverFadeController.Dispose();
        _reactionHoverFade.Dispose();
        _reactionFocusFadeController.Dispose();
        _reactionFocusFade.Dispose();
        base.Dispose();
    }

    /// <summary>
    /// The most recent <see cref="Offset"/> at which a pointer touched this control, or null if the control is not
    /// currently receiving a pointer event.
    /// </summary>
    public Offset? DownPosition => _downPosition;

    private void HandleTapDown(TapDownDetails details)
    {
        if (IsInteractive)
        {
            SetState(() => _downPosition = details.LocalPosition);
            _reactionController.Forward();
        }
    }

    private void HandleTap()
    {
        if (!IsInteractive)
        {
            return;
        }

        switch (Value)
        {
            case false:
                OnChanged!(true);
                break;
            case true:
                OnChanged!(Tristate ? null : false);
                break;
            case null:
                OnChanged!(false);
                break;
        }

        Context.FindRenderObject()!.SendSemanticsEvent(new TapSemanticEvent());
    }

    private void HandleTapEnd()
    {
        if (_downPosition is not null)
        {
            SetState(() => _downPosition = null);
        }

        _reactionController.Reverse();
    }

    private void HandleFocusHighlightChanged(bool focused)
    {
        if (focused != _focused)
        {
            SetState(() => _focused = focused);
            if (focused)
            {
                _reactionFocusFadeController.Forward();
            }
            else
            {
                _reactionFocusFadeController.Reverse();
            }
        }
    }

    private void HandleHoverChanged(bool hovering)
    {
        if (hovering != _hovering)
        {
            SetState(() => _hovering = hovering);
            if (hovering)
            {
                _reactionHoverFadeController.Forward();
            }
            else
            {
                _reactionHoverFadeController.Reverse();
            }
        }
    }

    /// <summary>
    /// Describes the current <see cref="WidgetState"/> of the control: disabled, hovered, focused and selected.
    /// </summary>
    /// <remarks>The getter makes a new set every time, so a caller can edit it in place.</remarks>
    public HashSet<WidgetState> States
    {
        get
        {
            var states = new HashSet<WidgetState>();
            if (!IsInteractive)
            {
                states.Add(WidgetState.Disabled);
            }

            if (_hovering)
            {
                states.Add(WidgetState.Hovered);
            }

            if (_focused)
            {
                states.Add(WidgetState.Focused);
            }

            if (Value ?? true)
            {
                states.Add(WidgetState.Selected);
            }

            return states;
        }
    }

    /// <summary>
    /// Typically wraps a <paramref name="painter"/> that draws the actual visuals of the control with logic to toggle
    /// it.
    /// </summary>
    /// <remarks>
    /// Consider providing a subclass of <see cref="ToggleablePainter"/> as the <paramref name="painter"/>. This is
    /// best used in a <see cref="State.Build"/> override.
    /// </remarks>
    public Widget BuildToggleable(
        Size size,
        CustomPainter painter,
        FocusNode? focusNode = null,
        Action<bool>? onFocusChange = null,
        bool autofocus = false,
        IWidgetStateProperty<MouseCursor>? mouseCursor = null)
    {
        return BuildToggleableWithChild(
            focusNode: focusNode,
            onFocusChange: onFocusChange,
            autofocus: autofocus,
            mouseCursor: mouseCursor,
            child: new CustomPaint(size: size, painter: painter));
    }

    /// <summary>
    /// Wraps a <paramref name="child"/> with the gestures, focus, mouse cursor and semantics that toggle this control.
    /// </summary>
    public Widget BuildToggleableWithChild(
        Widget child,
        FocusNode? focusNode = null,
        Action<bool>? onFocusChange = null,
        bool autofocus = false,
        IWidgetStateProperty<MouseCursor>? mouseCursor = null)
    {
        _actionMap ??= new Dictionary<Type, FlutterAction>
        {
            [typeof(ActivateIntent)] = new CallbackAction<ActivateIntent>(_ =>
            {
                HandleTap();
                return null;
            }),
        };
        return new FocusableActionDetector(
            actions: _actionMap,
            focusNode: focusNode,
            autofocus: autofocus,
            onFocusChange: onFocusChange,
            enabled: IsInteractive,
            onShowFocusHighlight: HandleFocusHighlightChanged,
            onShowHoverHighlight: HandleHoverChanged,
            mouseCursor: mouseCursor?.Resolve(States) ?? SystemMouseCursors.Basic,
            child: new GestureDetector(
                excludeFromSemantics: !IsInteractive,
                onTapDown: IsInteractive ? HandleTapDown : null,
                onTap: IsInteractive ? HandleTap : null,
                onTapUp: IsInteractive ? _ => HandleTapEnd() : null,
                onTapCancel: IsInteractive ? HandleTapEnd : null,
                child: new Semantics(enabled: IsInteractive, child: child)));
    }
}

/// <summary>A toggleable state whose widget type follows Dart's <c>State&lt;T&gt;</c> contract.</summary>
public abstract class ToggleableState<TWidget> : ToggleableState where TWidget : StatefulWidget
{
    public TWidget Widget => (TWidget)StateWidget;

    protected internal override bool DebugTypesAreRight(Widget widget) => widget is TWidget;

    public sealed override void DidUpdateWidget(StatefulWidget oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        DidUpdateWidget((TWidget)oldWidget);
    }

    public virtual void DidUpdateWidget(TWidget oldWidget)
    {
    }

    protected internal override bool DebugDidUpdateWidgetIsAsync() =>
        DebugOverrideIsAsync(nameof(DidUpdateWidget), [typeof(TWidget)]);
}

/// <summary>
/// A base class for a <see cref="CustomPainter"/> that may be passed to <see cref="ToggleableState.BuildToggleable"/>
/// to draw the visual representation of a toggleable.
/// </summary>
/// <remarks>
/// Subclasses must implement <see cref="CustomPainter.Paint"/> and may call <see cref="PaintRadialReaction"/>. Dart's
/// class extends <c>ChangeNotifier</c> and implements <c>CustomPainter</c>; C# derives from the painter and holds the
/// notifier.
/// </remarks>
public abstract class ToggleablePainter : CustomPainter
{
    private readonly PainterNotifier _notifier = new();
    private Animation<double>? _position;
    private Animation<double>? _reaction;
    private Animation<double>? _reactionFocusFade;
    private Animation<double>? _reactionHoverFade;
    private Color? _activeColor;
    private Color? _inactiveColor;
    private Color? _inactiveReactionColor;
    private Color? _reactionColor;
    private Color? _hoverColor;
    private Color? _focusColor;
    private double? _splashRadius;
    private Offset? _downPosition;
    private bool? _isFocused;
    private bool? _isHovered;
    private bool? _isActive;

    /// <summary>The visual value of the control, usually <see cref="ToggleableState.Position"/>.</summary>
    public Animation<double> Position
    {
        get => _position!;
        set => SetAnimation(ref _position, value);
    }

    /// <summary>
    /// The visual value of the radial reaction animation, usually <see cref="ToggleableState.Reaction"/>.
    /// </summary>
    public Animation<double> Reaction
    {
        get => _reaction!;
        set => SetAnimation(ref _reaction, value);
    }

    /// <summary>
    /// Controls the radial reaction's opacity animation for focus changes, usually
    /// <see cref="ToggleableState.ReactionFocusFade"/>.
    /// </summary>
    public Animation<double> ReactionFocusFade
    {
        get => _reactionFocusFade!;
        set => SetAnimation(ref _reactionFocusFade, value);
    }

    /// <summary>
    /// Controls the radial reaction's opacity animation for hover changes, usually
    /// <see cref="ToggleableState.ReactionHoverFade"/>.
    /// </summary>
    public Animation<double> ReactionHoverFade
    {
        get => _reactionHoverFade!;
        set => SetAnimation(ref _reactionHoverFade, value);
    }

    /// <summary>The color that should be used in the active state, when <see cref="Position"/> is 1.0.</summary>
    public Color ActiveColor
    {
        get => _activeColor!;
        set => SetField(ref _activeColor, value);
    }

    /// <summary>The color that should be used in the inactive state, when <see cref="Position"/> is 0.0.</summary>
    public Color InactiveColor
    {
        get => _inactiveColor!;
        set => SetField(ref _inactiveColor, value);
    }

    /// <summary>The color of the radial reaction when the toggleable is inactive.</summary>
    public Color InactiveReactionColor
    {
        get => _inactiveReactionColor!;
        set => SetField(ref _inactiveReactionColor, value);
    }

    /// <summary>The color of the radial reaction when the toggleable is active.</summary>
    public Color ReactionColor
    {
        get => _reactionColor!;
        set => SetField(ref _reactionColor, value);
    }

    /// <summary>The color of the radial reaction when <see cref="IsHovered"/> is true.</summary>
    public Color HoverColor
    {
        get => _hoverColor!;
        set => SetField(ref _hoverColor, value);
    }

    /// <summary>The color of the radial reaction when <see cref="IsFocused"/> is true.</summary>
    public Color FocusColor
    {
        get => _focusColor!;
        set => SetField(ref _focusColor, value);
    }

    /// <summary>The splash radius for the radial reaction.</summary>
    public double SplashRadius
    {
        get => _splashRadius!.Value;
        set => SetField(ref _splashRadius, value);
    }

    /// <summary>
    /// The <see cref="Offset"/> within the toggleable at which a pointer touched it, or null if there is none.
    /// </summary>
    public Offset? DownPosition
    {
        get => _downPosition;
        set => SetField(ref _downPosition, value);
    }

    /// <summary>True if this toggleable has the input focus.</summary>
    public bool IsFocused
    {
        get => _isFocused!.Value;
        set => SetField(ref _isFocused, value);
    }

    /// <summary>True if this toggleable is being hovered over by a pointer.</summary>
    public bool IsHovered
    {
        get => _isHovered!.Value;
        set => SetField(ref _isHovered, value);
    }

    /// <summary>Determines whether the toggleable shows as active.</summary>
    public bool IsActive
    {
        get => _isActive!.Value;
        set => SetField(ref _isActive, value);
    }

    /// <summary>
    /// Used by subclasses to paint the radial ink reaction for this control: a circle centered on
    /// <paramref name="origin"/> moved by <paramref name="offset"/>.
    /// </summary>
    public void PaintRadialReaction(Canvas canvas, Offset origin, Offset offset = default)
    {
        if (!Reaction.IsDismissed || !ReactionFocusFade.IsDismissed || !ReactionHoverFade.IsDismissed)
        {
            var reactionPaint = new Paint
            {
                Color = Color.Lerp(
                    Color.Lerp(
                        Color.Lerp(InactiveReactionColor, ReactionColor, Position.Value),
                        HoverColor,
                        ReactionHoverFade.Value),
                    FocusColor,
                    ReactionFocusFade.Value),
            };
            var radialReactionRadiusTween = new Tween<double>(begin: 0.0, end: SplashRadius);
            double reactionRadius = IsFocused || IsHovered
                ? SplashRadius
                : radialReactionRadiusTween.Evaluate(Reaction);
            if (reactionRadius > 0.0)
            {
                canvas.DrawCircle(origin + offset, reactionRadius, reactionPaint);
            }
        }
    }

    public override void AddListener(Action listener) => _notifier.AddListener(listener);

    public override void RemoveListener(Action listener) => _notifier.RemoveListener(listener);

    /// <summary>Tells the listeners that a property of the painter changed.</summary>
    protected void NotifyListeners() => _notifier.Notify();

    public override void Dispose()
    {
        _position?.RemoveListener(NotifyListeners);
        _reaction?.RemoveListener(NotifyListeners);
        _reactionFocusFade?.RemoveListener(NotifyListeners);
        _reactionHoverFade?.RemoveListener(NotifyListeners);
        _notifier.Dispose();
        base.Dispose();
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate) => true;

    public override bool? HitTest(Offset position) => null;

    public override SemanticsBuilderCallback? SemanticsBuilder => null;

    public override bool ShouldRebuildSemantics(CustomPainter oldDelegate) => false;

    public override string ToString() => Diagnostics.DescribeIdentity(this);

    /// <summary>
    /// The setter of a Dart painter property: stores a changed <paramref name="value"/> and notifies the listeners.
    /// </summary>
    private protected void SetField<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        NotifyListeners();
    }

    private void SetAnimation(ref Animation<double>? field, Animation<double> value)
    {
        if (ReferenceEquals(value, field))
        {
            return;
        }

        field?.RemoveListener(NotifyListeners);
        value.AddListener(NotifyListeners);
        field = value;
        NotifyListeners();
    }

    private sealed class PainterNotifier : ChangeNotifier
    {
        public void Notify() => NotifyListeners();
    }
}
