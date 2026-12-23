using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using BoxShadow = Plumix.Rendering.BoxShadow;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/sliding_segmented_control.dart

// Default values have been updated to match iOS 17 figma file:
// https://www.figma.com/community/file/1248375255495415511.
//
// Dart gives this file's private `_SegmentedControlState`, `_SegmentedControlRenderWidget`,
// `_RenderSegmentedControl` and `_SegmentedControlContainerBoxParentData` the names segmented_control.dart
// uses too; here they carry a `Sliding` prefix.

/// <summary>Dart's file-level constants of <c>sliding_segmented_control.dart</c>.</summary>
internal static class SlidingSegmentedControlConstants
{
    // The corner radius of the segmented control.
    public static readonly Radius CornerRadius = Radius.Circular(9.0);

    // The corner radius of the thumb.
    public static readonly Radius ThumbRadius = Radius.Circular(7.0);

    // The amount of space by which to expand the thumb from the size of the currently
    // selected child.
    public static readonly EdgeInsets ThumbInsets = EdgeInsets.Symmetric(horizontal: 1.0);

    // Minimum height of the segmented control.
    public const double MinSegmentedControlHeight = 28.0;

    public static readonly Color SeparatorColor = new(0x4D8E8E93);

    // The amount of space by which to inset each separator.
    public static readonly EdgeInsets SeparatorInset = EdgeInsets.Symmetric(vertical: 5.0);
    public const double SeparatorWidth = 1.0;
    public static readonly Radius SeparatorRadius = Radius.Circular(SeparatorWidth / 2.0);

    // The minimum scale factor of the thumb, when being pressed on for a sufficient
    // amount of time.
    public const double MinThumbScale = 0.95;

    // The peak scale factor of the thumb during the pressing animation of a
    // momentary variant.
    public const double MaxThumbScaleForMomentary = 1.05;

    // The minimum horizontal distance between the edges of the separator and the
    // closest child.
    public const double SegmentMinPadding = 10.0;

    // The threshold value used in hasDraggedTooFar, for checking against the square
    // L2 distance from the location of the current drag pointer, to the closest
    // vertex of the CupertinoSlidingSegmentedControl's Rect.
    //
    // Both the mechanism and the value are speculated.
    public const double TouchYDistanceThreshold = 50.0 * 50.0;

    // The minimum opacity of an unselected segment, when the user presses on the
    // segment and it starts to fadeout.
    //
    // Inspected from iOS 17.5 simulator.
    public const double ContentPressedMinOpacity = 0.2;

    // Inspected from iOS 17.5 simulator.
    public const double FontSize = 13.0;

    // Inspected from iOS 17.5 simulator.
    public static readonly FontWeight FontWeight = FontWeight.W500;

    // Inspected from iOS 17.5 simulator.
    public static readonly FontWeight HighlightedFontWeight = FontWeight.W600;

    // Inspected from iOS 17.5 simulator
    public static readonly Color DisabledContentColor = Color.FromARGB(115, 122, 122, 122);

    // The spring animation used when the thumb changes its rect.
    public static readonly SpringSimulation ThumbSpringAnimationSimulation = new(
        new SpringDescription(mass: 1.0, stiffness: 503.551, damping: 44.8799),
        start: 0.0,
        end: 1.0,
        velocity: 0.0); // Every time a new spring animation starts the previous animation stops.

    public static readonly TimeSpan SpringAnimationDuration = TimeSpan.FromMilliseconds(412);

    public static readonly TimeSpan OpacityAnimationDuration = TimeSpan.FromMilliseconds(470);

    public static readonly TimeSpan HighlightAnimationDuration = TimeSpan.FromMilliseconds(200);
}

/// <summary>One segment's content with its press fade and scale animations. Dart's <c>_Segment</c>.</summary>
internal sealed class Segment<T> : StatefulWidget where T : notnull
{
    public Segment(
        ValueKey<T> key,
        Widget child,
        bool pressed,
        bool highlighted,
        bool isDragging,
        bool enabled,
        SegmentLocation segmentLocation,
        bool isMomentary) : base(key)
    {
        Child = child;
        Pressed = pressed;
        Highlighted = highlighted;
        IsDragging = isDragging;
        Enabled = enabled;
        SegmentLocation = segmentLocation;
        IsMomentary = isMomentary;
    }

    public Widget Child { get; }

    public bool Pressed { get; }

    public bool Highlighted { get; }

    public bool Enabled { get; }

    public SegmentLocation SegmentLocation { get; }

    public bool IsMomentary { get; }

    // Whether the thumb of the parent widget (CupertinoSlidingSegmentedControl)
    // is currently being dragged.
    public bool IsDragging { get; }

    public bool ShouldFadeoutContent => Pressed && !Highlighted && Enabled && !IsMomentary;

    public bool ShouldScaleContent => Pressed && Enabled && ((Highlighted && IsDragging) || IsMomentary);

    public bool ShouldHighlightContent => Highlighted && !IsMomentary;

    public override State CreateState() => new SegmentState<T>();
}

internal sealed class SegmentState<T> : State<Segment<T>> where T : notnull
{
    private AnimationController _highlightPressScaleController = null!;
    private Animation<double> _highlightPressScaleAnimation = null!;

    public override void InitState()
    {
        base.InitState();
        _highlightPressScaleController = new AnimationController(
            duration: SlidingSegmentedControlConstants.OpacityAnimationDuration,
            value: Widget.ShouldScaleContent ? 1.0 : 0.0,
            vsync: this);

        _highlightPressScaleAnimation = _highlightPressScaleController.Drive(
            new DoubleTween(begin: 1.0, end: SlidingSegmentedControlConstants.MinThumbScale));
    }

    public override void DidUpdateWidget(Segment<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        DebugAssertions.Assert(Equals(oldWidget.Key, Widget.Key));

        if (oldWidget.ShouldScaleContent != Widget.ShouldScaleContent)
        {
            Animatable<double> scaleAnimation = Widget.IsMomentary && Widget.ShouldScaleContent
                ? new TweenSequence<double>(
                [
                    new TweenSequenceItem<double>(
                        tween: new DoubleTween(
                            begin: _highlightPressScaleAnimation.Value,
                            end: SlidingSegmentedControlConstants.MaxThumbScaleForMomentary),
                        weight: 50.0),
                    new TweenSequenceItem<double>(
                        tween: new DoubleTween(
                            begin: SlidingSegmentedControlConstants.MaxThumbScaleForMomentary,
                            end: 1.0),
                        weight: 50.0),
                ])
                : new DoubleTween(
                    begin: _highlightPressScaleAnimation.Value,
                    end: Widget.ShouldScaleContent ? SlidingSegmentedControlConstants.MinThumbScale : 1.0);
            _highlightPressScaleAnimation = _highlightPressScaleController.Drive(scaleAnimation);
            _highlightPressScaleController.AnimateWith(
                SlidingSegmentedControlConstants.ThumbSpringAnimationSimulation);
        }
    }

    public override void Dispose()
    {
        _highlightPressScaleController.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        Alignment scaleAlignment = Widget.SegmentLocation switch
        {
            SegmentLocation.Leftmost => Alignment.CenterLeft,
            SegmentLocation.Rightmost => Alignment.CenterRight,
            _ => Alignment.Center,
        };

        return new MetaData(
            // Expand the hitTest area of this widget.
            behavior: HitTestBehavior.Opaque,
            child: new IndexedStack(
                alignment: Alignment.Center,
                children:
                [
                    new AnimatedOpacity(
                        opacity: Widget.ShouldFadeoutContent
                            ? SlidingSegmentedControlConstants.ContentPressedMinOpacity
                            : 1.0,
                        duration: SlidingSegmentedControlConstants.OpacityAnimationDuration,
                        curve: Curves.Ease,
                        child: new AnimatedDefaultTextStyle(
                            style: DefaultTextStyle.Of(context).Style.Merge(new TextStyle(
                                FontWeight: Widget.ShouldHighlightContent
                                    ? SlidingSegmentedControlConstants.HighlightedFontWeight
                                    : SlidingSegmentedControlConstants.FontWeight,
                                FontSize: SlidingSegmentedControlConstants.FontSize,
                                Color: Widget.Enabled
                                    ? null
                                    : SlidingSegmentedControlConstants.DisabledContentColor)),
                            duration: SlidingSegmentedControlConstants.HighlightAnimationDuration,
                            curve: Curves.Ease,
                            child: new ScaleTransition(
                                alignment: scaleAlignment,
                                scale: _highlightPressScaleAnimation,
                                child: Widget.Child))),

                    // The entire widget will assume the size of this widget, so when a
                    // segment's "highlight" animation plays the size of the parent stays
                    // the same and will always be greater than equal to that of the
                    // visible child (at index 0), to keep the size of the entire
                    // SegmentedControl widget consistent throughout the animation.
                    DefaultTextStyle.Merge(
                        style: new TextStyle(
                            FontWeight: SlidingSegmentedControlConstants.HighlightedFontWeight,
                            FontSize: SlidingSegmentedControlConstants.FontSize),
                        child: Widget.Child),
                ]));
    }
}

/// <summary>
/// Fadeout the separator when either adjacent segment is highlighted. Dart's <c>_SegmentSeparator</c>.
/// </summary>
internal sealed class SegmentSeparator : StatefulWidget
{
    public SegmentSeparator(ValueKey<int> key, bool highlighted) : base(key)
    {
        Highlighted = highlighted;
    }

    public bool Highlighted { get; }

    public override State CreateState() => new SegmentSeparatorState();
}

internal sealed class SegmentSeparatorState : State<SegmentSeparator>
{
    private AnimationController _separatorOpacityController = null!;

    public override void InitState()
    {
        base.InitState();

        _separatorOpacityController = new AnimationController(
            duration: SlidingSegmentedControlConstants.SpringAnimationDuration,
            value: Widget.Highlighted ? 0.0 : 1.0,
            vsync: this);
    }

    public override void DidUpdateWidget(SegmentSeparator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        DebugAssertions.Assert(Equals(oldWidget.Key, Widget.Key));

        if (oldWidget.Highlighted != Widget.Highlighted)
        {
            _separatorOpacityController.AnimateTo(
                Widget.Highlighted ? 0.0 : 1.0,
                duration: SlidingSegmentedControlConstants.SpringAnimationDuration,
                curve: Curves.Ease);
        }
    }

    public override void Dispose()
    {
        _separatorOpacityController.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        return new AnimatedBuilder(
            animation: _separatorOpacityController,
            child: new SizedBox(width: SlidingSegmentedControlConstants.SeparatorWidth),
            builder: (_, child) => new Padding(
                SlidingSegmentedControlConstants.SeparatorInset,
                new DecoratedBox(
                    decoration: new BoxDecoration(
                        Color: SlidingSegmentedControlConstants.SeparatorColor.WithOpacity(
                            SlidingSegmentedControlConstants.SeparatorColor.Opacity
                            * _separatorOpacityController.Value),
                        // Use RRect instead of RSuperellipse here since the radius is too
                        // small to make enough visual difference.
                        BorderRadius: BorderRadius.All(SlidingSegmentedControlConstants.SeparatorRadius)),
                    child: child)));
    }
}

/// <summary>An iOS sliding segmented control with a spring-animated selection thumb.</summary>
public class CupertinoSlidingSegmentedControl<T> : StatefulWidget where T : notnull
{
    // Minimum padding from edges of the segmented control to edges of
    // encompassing widget.
    internal static readonly EdgeInsetsGeometry DefaultPadding =
        EdgeInsetsGeometry.Symmetric(horizontal: 3.0, vertical: 2.0);

    internal static readonly CupertinoDynamicColor DefaultThumbColor = CupertinoDynamicColor.WithBrightness(
        color: new Color(0xFFFFFFFF),
        darkColor: new Color(0xFF636366));

    public CupertinoSlidingSegmentedControl(
        IReadOnlyDictionary<T, Widget> children,
        Action<T?> onValueChanged,
        IReadOnlySet<T>? disabledChildren = null,
        T? groupValue = default,
        Color? thumbColor = null,
        EdgeInsetsGeometry? padding = null,
        Color? backgroundColor = null,
        bool proportionalWidth = false,
        bool isMomentary = false,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(onValueChanged);
        DebugAssertions.Assert(
            children.Count >= 2,
            "CupertinoSlidingSegmentedControl requires at least two children.");

        DebugAssertions.Assert(
            groupValue is null || children.Keys.Contains(groupValue),
            "The groupValue must be either null or one of the keys in the children map.");

        Children = children;
        OnValueChanged = onValueChanged;
        DisabledChildren = disabledChildren ?? EmptyReadOnlySet<T>.Instance;
        GroupValue = groupValue;
        ThumbColor = thumbColor ?? DefaultThumbColor;
        Padding = padding ?? DefaultPadding;
        BackgroundColor = backgroundColor ?? CupertinoColors.TertiarySystemFill;
        ProportionalWidth = proportionalWidth;
        IsMomentary = isMomentary;
    }

    public IReadOnlyDictionary<T, Widget> Children { get; }

    public IReadOnlySet<T> DisabledChildren { get; }

    public T? GroupValue { get; }

    public Action<T?> OnValueChanged { get; }

    public Color BackgroundColor { get; }

    public bool ProportionalWidth { get; }

    public Color ThumbColor { get; }

    public EdgeInsetsGeometry Padding { get; }

    public bool IsMomentary { get; }

    public override State CreateState() => new SlidingSegmentedControlState<T>();
}

/// <summary>
/// One segment as a client of the control's <see cref="RadioGroup{T}"/>. Dart's
/// <c>_SlidingSegmentButton</c>.
/// </summary>
internal sealed class SlidingSegmentButton<T> : StatefulWidget where T : notnull
{
    public SlidingSegmentButton(T value, Widget child, bool enabled, Key? key = null) : base(key)
    {
        Value = value;
        Child = child;
        Enabled = enabled;
    }

    public T Value { get; }

    public Widget Child { get; }

    public bool Enabled { get; }

    public override State CreateState() => new SlidingSegmentButtonState<T>();
}

internal sealed class SlidingSegmentButtonState<T> : State<SlidingSegmentButton<T>>, RadioClient<T> where T : notnull
{
    private FocusNode? _focusNode;
    private RadioGroupRegistry<T>? _registry;

    public override void InitState()
    {
        base.InitState();
        _focusNode = new FocusNode(
            debugLabel: $"CupertinoSlidingSegmentedControl<{Diagnostics.DescribeType(typeof(T))}>[{Widget.Value}]");
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        Registry = Widget.Enabled ? RadioGroup<T>.MaybeOf(Context) : null;
    }

    public override void DidUpdateWidget(SlidingSegmentButton<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (oldWidget.Enabled != Widget.Enabled)
        {
            Registry = Widget.Enabled ? RadioGroup<T>.MaybeOf(Context) : null;
        }
    }

    public override void Dispose()
    {
        Registry = null;
        _focusNode!.Dispose();
        base.Dispose();
    }

    // Dart's `RadioClient.registry` setter.
    private RadioGroupRegistry<T>? Registry
    {
        set
        {
            if (ReferenceEquals(_registry, value))
            {
                return;
            }

            _registry?.UnregisterClient(this);
            _registry = value;
            _registry?.RegisterClient(this);
        }
    }

    public bool Enabled => Widget.Enabled;

    public T RadioValue => Widget.Value;

    public FocusNode FocusNode => _focusNode!;

    public bool Tristate => false;

    public void RequestFocus()
    {
        if (Widget.Enabled)
        {
            _focusNode!.RequestFocus();
        }
    }

    public override Widget Build(BuildContext context)
    {
        return new Focus(
            focusNode: _focusNode,
            canRequestFocus: Widget.Enabled,
            onKeyEvent: (_, _) => KeyEventResult.Ignored,
            child: Widget.Child);
    }
}

/// <summary>Dart's <c>_SegmentedControlState</c> of <c>sliding_segmented_control.dart</c>.</summary>
internal sealed class SlidingSegmentedControlState<T> : State<CupertinoSlidingSegmentedControl<T>> where T : notnull
{
    internal AnimationController ThumbController { get; private set; } = null!;

    internal Animatable<Rect?>? ThumbAnimatable { get; set; }

    private AnimationController _thumbScaleController = null!;
    private Animation<double> _thumbScaleAnimation = null!;

    internal TapGestureRecognizer Tap { get; } = new();

    internal HorizontalDragGestureRecognizer Drag { get; } = new();

    internal LongPressGestureRecognizer LongPress { get; } = new();

    private readonly GlobalKey _segmentedControlRenderWidgetKey = new LabeledGlobalKey<State>(null);
    private readonly Dictionary<T, GlobalKey<SlidingSegmentButtonState<T>>> _segmentKeys = [];

    public override void InitState()
    {
        base.InitState();

        ThumbController = new AnimationController(
            duration: SlidingSegmentedControlConstants.SpringAnimationDuration,
            value: 0.0,
            vsync: this);
        _thumbScaleController = new AnimationController(
            duration: SlidingSegmentedControlConstants.SpringAnimationDuration,
            value: 0.0,
            vsync: this);
        _thumbScaleAnimation = _thumbScaleController.Drive(
            new DoubleTween(begin: 1.0, end: SlidingSegmentedControlConstants.MinThumbScale));

        // If the long press or horizontal drag recognizer gets accepted, we know for
        // sure the gesture is meant for the segmented control. Hand everything to
        // the drag gesture recognizer.
        var team = new GestureArenaTeam();
        LongPress.Team = team;
        Drag.Team = team;
        team.Captain = Drag;

        Drag.OnDown = OnDown;
        Drag.OnUpdate = OnUpdate;
        Drag.OnEnd = OnEnd;
        Drag.OnCancel = OnCancel;

        Tap.OnTapUp = OnTapUp;

        // Empty callback to enable the long press recognizer.
        LongPress.OnLongPress = () => { };

        Highlighted = Widget.GroupValue;
    }

    public override void DidUpdateWidget(CupertinoSlidingSegmentedControl<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        // Temporarily ignore highlight changes from the widget when the thumb is
        // being dragged. When the drag gesture finishes the widget will be forced
        // to build (see the onEnd method), and didUpdateWidget will be called again.
        if (!IsThumbDragging && !Equals(Highlighted, Widget.GroupValue))
        {
            ThumbController.AnimateWith(SlidingSegmentedControlConstants.ThumbSpringAnimationSimulation);
            ThumbAnimatable = null;
            Highlighted = Widget.GroupValue;
        }
    }

    public override void Dispose()
    {
        _thumbScaleController.Dispose();
        ThumbController.Dispose();

        Drag.Dispose();
        Tap.Dispose();
        LongPress.Dispose();

        base.Dispose();
    }

    // Whether the current drag gesture started on a selected segment. When this
    // flag is false, the `onUpdate` method does not update `highlighted`.
    // Otherwise the thumb can be dragged around in an ongoing drag gesture.
    private bool? _startedOnSelectedSegment;

    // Whether the current drag gesture started on a disabled segment. When this
    // flag is true, drag gestures will be ignored.
    private bool _startedOnDisabledSegment;

    // Whether an ongoing horizontal drag gesture that started on the thumb is
    // present. When true, defer/ignore changes to the `highlighted` variable
    // from other sources (except for semantics) until the gesture ends, preventing
    // them from interfering with the active drag gesture.
    internal bool IsThumbDragging => (_startedOnSelectedSegment ?? false) && !_startedOnDisabledSegment;

    // Converts local coordinate to segments.
    private T SegmentForXPosition(double dx)
    {
        BuildContext currentContext = _segmentedControlRenderWidgetKey.CurrentContext!;
        var renderBox = (RenderSlidingSegmentedControl<T>)currentContext.FindRenderObject()!;

        int numOfChildren = Widget.Children.Count;
        DebugAssertions.Assert(renderBox.HasSize);
        DebugAssertions.Assert(numOfChildren >= 2);

        int segmentIndex = renderBox.GetClosestSegmentIndex(dx);

        if (Directionality.Of(Context) == TextDirection.Rtl)
        {
            segmentIndex = numOfChildren - 1 - segmentIndex;
        }

        return Widget.Children.Keys.ElementAt(segmentIndex);
    }

    private bool HasDraggedTooFar(DragUpdateDetails details)
    {
        var renderBox = (RenderBox)Context.FindRenderObject()!;
        DebugAssertions.Assert(renderBox.HasSize);
        Size size = renderBox.Size;
        Offset offCenter = details.LocalPosition - new Offset(size.Width / 2.0, size.Height / 2.0);
        double l2 = Math.Pow(Math.Max(0.0, Math.Abs(offCenter.Dx) - (size.Width / 2.0)), 2.0)
                    + Math.Pow(Math.Max(0.0, Math.Abs(offCenter.Dy) - (size.Height / 2.0)), 2.0);
        return l2 > SlidingSegmentedControlConstants.TouchYDistanceThreshold;
    }

    // The thumb shrinks when the user presses on it, and starts expanding when
    // the user lets go.
    // This animation must be synced with the segment scale animation (see the
    // Segment widget) to make the overall animation look natural when the thumb
    // is not sliding.
    private void PlayThumbScaleAnimation(bool isExpanding)
    {
        _thumbScaleAnimation = _thumbScaleController.Drive(new DoubleTween(
            begin: _thumbScaleAnimation.Value,
            end: isExpanding ? 1.0 : SlidingSegmentedControlConstants.MinThumbScale));
        _thumbScaleController.AnimateWith(SlidingSegmentedControlConstants.ThumbSpringAnimationSimulation);
    }

    private void OnHighlightChangedByGesture(object newValue)
    {
        if (Equals(Highlighted, newValue))
        {
            return;
        }

        SetState(() => Highlighted = newValue);

        // Additionally, start the thumb animation if the highlighted segment
        // changes. If the thumbController is already running, the render object's
        // paint method will create a new tween to drive the animation with.
        // TODO(LongCatIsLooong): https://github.com/flutter/flutter/issues/74356:
        // the current thumb will be painted at the same location twice (before and
        // after the new animation starts).
        ThumbController.AnimateWith(SlidingSegmentedControlConstants.ThumbSpringAnimationSimulation);
        ThumbAnimatable = null;
    }

    private void OnPressedChangedByGesture(object? newValue)
    {
        if (!Equals(Pressed, newValue))
        {
            SetState(() => Pressed = newValue);
        }
    }

    private void OnTapUp(TapUpDetails details)
    {
        // No gesture should interfere with an ongoing thumb drag.
        if (IsThumbDragging)
        {
            return;
        }

        T segment = SegmentForXPosition(details.LocalPosition.Dx);
        OnPressedChangedByGesture(null);

        if (!Widget.DisabledChildren.Contains(segment))
        {
            RequestFocus(segment);

            if (!Equals(segment, Widget.GroupValue))
            {
                Widget.OnValueChanged(segment);
            }
        }
    }

    private void OnDown(DragDownDetails details)
    {
        T touchDownSegment = SegmentForXPosition(details.LocalPosition.Dx);
        _startedOnSelectedSegment = Equals(touchDownSegment, Highlighted);
        _startedOnDisabledSegment = Widget.DisabledChildren.Contains(touchDownSegment);
        if (Widget.DisabledChildren.Contains(touchDownSegment))
        {
            return;
        }

        OnPressedChangedByGesture(touchDownSegment);

        if (IsThumbDragging)
        {
            PlayThumbScaleAnimation(isExpanding: false);
        }
    }

    private void OnUpdate(DragUpdateDetails details)
    {
        // If drag gesture starts on disabled segment, no update needed.
        if (_startedOnDisabledSegment)
        {
            return;
        }

        // If drag gesture starts on enabled segment and dragging on disabled segment,
        // no update needed.
        T touchDownSegment = SegmentForXPosition(details.LocalPosition.Dx);
        if (Widget.DisabledChildren.Contains(touchDownSegment))
        {
            return;
        }

        if (IsThumbDragging)
        {
            OnPressedChangedByGesture(touchDownSegment);
            OnHighlightChangedByGesture(touchDownSegment);
        }
        else
        {
            object? segment = HasDraggedTooFar(details)
                ? null
                : SegmentForXPosition(details.LocalPosition.Dx);
            OnPressedChangedByGesture(segment);
        }
    }

    private void OnEnd(DragEndDetails details)
    {
        object? pressed = Pressed;
        if (IsThumbDragging)
        {
            PlayThumbScaleAnimation(isExpanding: true);
            if (!Equals(Highlighted, Widget.GroupValue))
            {
                RequestFocus(Highlighted);
                Widget.OnValueChanged((T?)Highlighted);
            }
        }
        else if (pressed is not null)
        {
            OnHighlightChangedByGesture(pressed);
            DebugAssertions.Assert(Equals(pressed, Highlighted));
            if (!Equals(Highlighted, Widget.GroupValue))
            {
                RequestFocus(Highlighted);
                Widget.OnValueChanged((T?)Highlighted);
            }
        }

        OnPressedChangedByGesture(null);
        _startedOnSelectedSegment = null;
    }

    private void OnCancel()
    {
        if (IsThumbDragging)
        {
            PlayThumbScaleAnimation(isExpanding: true);
        }

        OnPressedChangedByGesture(null);
        _startedOnSelectedSegment = null;
    }

    private void RequestFocus(object? segment)
    {
        if (segment is T key)
        {
            _segmentKeys.GetValueOrDefault(key)?.CurrentState?.RequestFocus();
        }
    }

    // The segment the sliding thumb is currently located at, or animating to. It
    // may have a different value from widget.groupValue, since this widget does
    // not report a selection change via `onValueChanged` until the user stops
    // interacting with the widget (onTapUp). For example, the user can drag the
    // thumb around, and the `onValueChanged` callback will not be invoked until
    // the thumb is let go.
    //
    // Boxed, because `T?` cannot hold Dart's null when `T` is a value type.
    internal object? Highlighted { get; private set; }

    // The segment the user is currently pressing.
    internal object? Pressed { get; private set; }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(Widget.Children.Count >= 2);
        var children = new List<Widget>();
        bool isPreviousSegmentHighlighted = false;

        int index = 0;
        int? highlightedIndex = null;
        foreach (KeyValuePair<T, Widget> entry in Widget.Children)
        {
            bool isHighlighted = Equals(Highlighted, entry.Key);
            if (isHighlighted)
            {
                highlightedIndex = index;
            }

            if (index != 0)
            {
                children.Add(new SegmentSeparator(
                    // Let separators be TextDirection-invariant. If the TextDirection
                    // changes, the separators should mostly stay where they were.
                    key: new ValueKey<int>(index),
                    highlighted: isPreviousSegmentHighlighted || isHighlighted));
            }

            TextDirection textDirection = Directionality.Of(context);
            SegmentLocation segmentLocation = textDirection switch
            {
                TextDirection.Ltr when index == 0 => SegmentLocation.Leftmost,
                TextDirection.Ltr when index == Widget.Children.Count - 1 => SegmentLocation.Rightmost,
                TextDirection.Rtl when index == Widget.Children.Count - 1 => SegmentLocation.Leftmost,
                TextDirection.Rtl when index == 0 => SegmentLocation.Rightmost,
                _ => SegmentLocation.Inbetween,
            };
            if (!_segmentKeys.TryGetValue(entry.Key, out GlobalKey<SlidingSegmentButtonState<T>>? segmentKey))
            {
                segmentKey = new LabeledGlobalKey<SlidingSegmentButtonState<T>>(null);
                _segmentKeys[entry.Key] = segmentKey;
            }

            children.Add(new SlidingSegmentButton<T>(
                key: segmentKey,
                value: entry.Key,
                enabled: !Widget.DisabledChildren.Contains(entry.Key),
                child: new Semantics(
                    button: true,
                    onTap: () =>
                    {
                        if (Widget.DisabledChildren.Contains(entry.Key))
                        {
                            return;
                        }

                        RequestFocus(entry.Key);
                        Widget.OnValueChanged(entry.Key);
                    },
                    inMutuallyExclusiveGroup: true,
                    selected: Equals(Widget.GroupValue, entry.Key),
                    child: new MouseRegion(
                        cursor: PlatformDefaults.IsWeb ? SystemMouseCursors.Click : MouseCursor.Defer,
                        child: new Segment<T>(
                            key: new ValueKey<T>(entry.Key),
                            highlighted: isHighlighted,
                            pressed: Equals(Pressed, entry.Key),
                            isDragging: IsThumbDragging,
                            enabled: !Widget.DisabledChildren.Contains(entry.Key),
                            segmentLocation: segmentLocation,
                            isMomentary: Widget.IsMomentary,
                            child: entry.Value)))));

            index += 1;
            isPreviousSegmentHighlighted = isHighlighted;
        }

        DebugAssertions.Assert((highlightedIndex is null) == (Highlighted is null));

        if (Directionality.Of(context) == TextDirection.Rtl)
        {
            children.Reverse();
            if (highlightedIndex is { } logicalIndex)
            {
                highlightedIndex = index - 1 - logicalIndex;
            }
        }

        return new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(VoidCallbackIntent)] = new VoidCallbackAction(),
            },
            child: new RadioGroup<T>(
                groupValue: Widget.GroupValue,
                onChanged: value =>
                {
                    if (value is not null && !Widget.DisabledChildren.Contains(value))
                    {
                        Widget.OnValueChanged(value);
                    }
                },
                child: new UnconstrainedBox(
                    constrainedAxis: Axis.Horizontal,
                    child: new Container(
                        // Clip the thumb shadow if it is outside of the segmented control. This
                        // behavior is eyeballed by the iOS 17.5 simulator.
                        clipBehavior: Clip.AntiAlias,
                        padding: Widget.Padding.Resolve(Directionality.Of(context)),
                        decoration: new ShapeDecoration(
                            Shape: new RoundedSuperellipseBorder(
                                borderRadius: BorderRadius.All(SlidingSegmentedControlConstants.CornerRadius)),
                            Color: CupertinoDynamicColor.Resolve(Widget.BackgroundColor, context)),
                        child: new AnimatedBuilder(
                            animation: _thumbScaleAnimation,
                            builder: (builderContext, _) => new SlidingSegmentedControlRenderWidget<T>(
                                key: _segmentedControlRenderWidgetKey,
                                highlightedIndex: Widget.IsMomentary ? null : highlightedIndex,
                                thumbColor: CupertinoDynamicColor.Resolve(Widget.ThumbColor, builderContext),
                                thumbScale: _thumbScaleAnimation.Value,
                                proportionalWidth: Widget.ProportionalWidth,
                                state: this,
                                children: children))))));
    }
}

internal sealed class SlidingSegmentedControlRenderWidget<T> : MultiChildRenderObjectWidget where T : notnull
{
    public SlidingSegmentedControlRenderWidget(
        IReadOnlyList<Widget> children,
        int? highlightedIndex,
        Color thumbColor,
        double thumbScale,
        bool proportionalWidth,
        SlidingSegmentedControlState<T> state,
        Key? key = null) : base(children, key)
    {
        HighlightedIndex = highlightedIndex;
        ThumbColor = thumbColor;
        ThumbScale = thumbScale;
        ProportionalWidth = proportionalWidth;
        State = state;
    }

    public int? HighlightedIndex { get; }

    public Color ThumbColor { get; }

    public double ThumbScale { get; }

    public bool ProportionalWidth { get; }

    public SlidingSegmentedControlState<T> State { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderSlidingSegmentedControl<T>(
        highlightedIndex: HighlightedIndex,
        thumbColor: ThumbColor,
        thumbScale: ThumbScale,
        proportionalWidth: ProportionalWidth,
        state: State);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var control = (RenderSlidingSegmentedControl<T>)renderObject;
        DebugAssertions.Assert(ReferenceEquals(control.State, State));
        control.ThumbColor = ThumbColor;
        control.ThumbScale = ThumbScale;
        control.HighlightedIndex = HighlightedIndex;
        control.ProportionalWidth = ProportionalWidth;
    }
}

internal sealed class SlidingSegmentedControlContainerBoxParentData : ContainerBoxParentData<RenderBox>
{
}

internal enum SegmentLocation
{
    Leftmost,
    Rightmost,
    Inbetween,
}

// The behavior of a UISegmentedControl as observed on iOS 13.1:
//
// 1. Tap up inside events will set the current selected index to the index of the
//    segment at the tap up location instantaneously (there might be animation but
//    the index change seems to happen before animation finishes), unless the tap
//    down event from the same touch event didn't happen within the segmented
//    control, in which case the touch event will be ignored entirely (will be
//    referring to these touch events as invalid touch events below).
//
// 2. A valid tap up event will also trigger the sliding CASpringAnimation (even
//    when it lands on the current segment), starting from the current `frame`
//    of the thumb. The previous sliding animation, if still playing, will be
//    removed and its velocity reset to 0. The sliding animation has a fixed
//    duration, regardless of the distance or transform.
//
// 3. When the sliding animation plays two other animations take place. In one animation
//    the content of the current segment gradually becomes "highlighted", turning the
//    font weight to semibold (CABasicAnimation, timingFunction = default, duration = 0.2).
//    The other is the separator fadein/fadeout animation (duration = 0.41).
//
// 4. A tap down event on the segment pointed to by the current selected
//    index will trigger a CABasicAnimation that shrinks the thumb to 95% of its
//    original size, even if the sliding animation is still playing.
//
// 5. A tap down event on other segments will trigger a CABasicAnimation
//    (timingFunction = default, duration = 0.47.) that fades out the content
//    from its current alpha, eventually reducing the alpha of that segment to
//    20% unless interrupted by a tap up event or the pointer moves out of the
//    region (either outside of the segmented control's vicinity or to a
//    different segment). The reverse animation has the same duration and timing
//    function.
internal sealed class RenderSlidingSegmentedControl<T> : RenderBox,
    IRenderBoxContainerDefaultsMixin<RenderBox, SlidingSegmentedControlContainerBoxParentData>,
    IRenderObjectContainer where T : notnull
{
    // Colors extracted from https://developer.apple.com/design/resources/.
    private static readonly BoxShadow[] ThumbShadow =
    [
        new(color: new Color(0x1F000000), offset: new Offset(0.0, 3.0), blurRadius: 8.0),
        new(color: new Color(0x0A000000), offset: new Offset(0.0, 3.0), blurRadius: 1.0),
    ];

    private readonly RenderBoxContainerDefaultsMixin<RenderBox, SlidingSegmentedControlContainerBoxParentData>
        _children;

    private double _thumbScale;
    private int? _highlightedIndex;
    private Color _thumbColor;
    private bool _proportionalWidth;

    public RenderSlidingSegmentedControl(
        int? highlightedIndex,
        Color thumbColor,
        double thumbScale,
        bool proportionalWidth,
        SlidingSegmentedControlState<T> state)
    {
        _children = new RenderBoxContainerDefaultsMixin<RenderBox, SlidingSegmentedControlContainerBoxParentData>(
            this);
        _highlightedIndex = highlightedIndex;
        _thumbColor = thumbColor;
        _thumbScale = thumbScale;
        _proportionalWidth = proportionalWidth;
        State = state;
    }

    public SlidingSegmentedControlState<T> State { get; }

    // The current **Unscaled** Thumb Rect in this RenderBox's coordinate space.
    public Rect? CurrentThumbRect { get; private set; }

    protected override void OnAttach()
    {
        base.OnAttach();
        State.ThumbController.AddListener(MarkNeedsPaint);
    }

    protected override void OnDetach()
    {
        State.ThumbController.RemoveListener(MarkNeedsPaint);
        base.OnDetach();
    }

    public double ThumbScale
    {
        get => _thumbScale;
        set
        {
            if (_thumbScale == value)
            {
                return;
            }

            _thumbScale = value;
            if (State.Highlighted is not null)
            {
                MarkNeedsPaint();
            }
        }
    }

    public int? HighlightedIndex
    {
        get => _highlightedIndex;
        set
        {
            if (_highlightedIndex == value)
            {
                return;
            }

            _highlightedIndex = value;
            MarkNeedsPaint();
        }
    }

    public Color ThumbColor
    {
        get => _thumbColor;
        set
        {
            if (_thumbColor == value)
            {
                return;
            }

            _thumbColor = value;
            MarkNeedsPaint();
        }
    }

    public bool ProportionalWidth
    {
        get => _proportionalWidth;
        set
        {
            if (_proportionalWidth == value)
            {
                return;
            }

            _proportionalWidth = value;
            MarkNeedsLayout();
        }
    }

    public override void HandleEvent(PointerEvent @event, HitTestEntry entry)
    {
        DebugHandleEvent(@event, entry);
        // No gesture should interfere with an ongoing thumb drag.
        if (@event is PointerDownEvent down && !State.IsThumbDragging)
        {
            State.Tap.AddPointer(down);
            State.LongPress.AddPointer(down);
            State.Drag.AddPointer(down);
        }
    }

    // Intrinsic Dimensions
    private static double SeparatorWidth =>
        SlidingSegmentedControlConstants.SeparatorInset.Horizontal + SlidingSegmentedControlConstants.SeparatorWidth;

    private double TotalSeparatorWidth => SeparatorWidth * (ChildCount / 2);

    public int GetClosestSegmentIndex(double dx)
    {
        int index = 0;
        RenderBox? child = FirstChild;
        while (child is not null)
        {
            var childParentData = (SlidingSegmentedControlContainerBoxParentData)child.parentData!;
            double clampX = Math.Clamp(
                dx,
                childParentData.offset.Dx,
                child.Size.Width + childParentData.offset.Dx);

            if (dx <= clampX)
            {
                break;
            }

            index++;
            child = NonSeparatorChildAfter(child);
        }

        int segmentCount = (ChildCount / 2) + 1;
        // When the thumb is dragging out of bounds, the return result must be
        // smaller than segment count.
        return Math.Min(index, segmentCount - 1);
    }

    private RenderBox? NonSeparatorChildAfter(RenderBox child)
    {
        RenderBox? nextChild = ChildAfter(child);
        return nextChild is null ? null : ChildAfter(nextChild);
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        int childCount = (ChildCount / 2) + 1;
        double maxMinChildWidth = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            maxMinChildWidth = Math.Max(maxMinChildWidth, child.GetMinIntrinsicWidth(height));
        }

        return ((maxMinChildWidth + (2.0 * SlidingSegmentedControlConstants.SegmentMinPadding)) * childCount)
               + TotalSeparatorWidth;
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        int childCount = (ChildCount / 2) + 1;
        double maxMaxChildWidth = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            maxMaxChildWidth = Math.Max(maxMaxChildWidth, child.GetMaxIntrinsicWidth(height));
        }

        return ((maxMaxChildWidth + (2.0 * SlidingSegmentedControlConstants.SegmentMinPadding)) * childCount)
               + TotalSeparatorWidth;
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        double maxMinChildHeight = SlidingSegmentedControlConstants.MinSegmentedControlHeight;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            maxMinChildHeight = Math.Max(maxMinChildHeight, child.GetMinIntrinsicHeight(width));
        }

        return maxMinChildHeight;
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        double maxMaxChildHeight = SlidingSegmentedControlConstants.MinSegmentedControlHeight;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            maxMaxChildHeight = Math.Max(maxMaxChildHeight, child.GetMaxIntrinsicHeight(width));
        }

        return maxMaxChildHeight;
    }

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) =>
        _children.DefaultComputeDistanceToHighestActualBaseline(baseline);

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not SlidingSegmentedControlContainerBoxParentData)
        {
            child.parentData = new SlidingSegmentedControlContainerBoxParentData();
        }
    }

    private double GetMaxChildWidth(BoxConstraints constraints)
    {
        int childCount = (ChildCount / 2) + 1;
        double childWidth = (constraints.MinWidth - TotalSeparatorWidth) / childCount;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            childWidth = Math.Max(
                childWidth,
                child.GetMaxIntrinsicWidth(double.PositiveInfinity)
                + (2.0 * SlidingSegmentedControlConstants.SegmentMinPadding));
        }

        return Math.Min(childWidth, (constraints.MaxWidth - TotalSeparatorWidth) / childCount);
    }

    private double GetMaxChildHeight(double childWidth)
    {
        double maxHeight = SlidingSegmentedControlConstants.MinSegmentedControlHeight;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            maxHeight = Math.Max(maxHeight, child.GetMaxIntrinsicHeight(childWidth));
        }

        return maxHeight;
    }

    private double[] GetChildWidths(BoxConstraints constraints)
    {
        double[] segmentWidths = new double[(ChildCount / 2) + 1];
        if (!ProportionalWidth)
        {
            Array.Fill(segmentWidths, GetMaxChildWidth(constraints));
            return segmentWidths;
        }

        int index = 0;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            segmentWidths[index++] = child.GetMaxIntrinsicWidth(double.PositiveInfinity)
                                     + (2.0 * SlidingSegmentedControlConstants.SegmentMinPadding);
        }

        double totalWidth = segmentWidths.Sum();

        // If the sum of the children's width is larger than the allowed max width,
        // each segment width should scale down until the overall size can fit in
        // the parent constraints; similarly, if the sum of the children's width is
        // smaller than the allowed min width, each segment width should scale up
        // until the overall size can fit in the parent constraints.
        double allowedMaxWidth = constraints.MaxWidth - TotalSeparatorWidth;
        double allowedMinWidth = constraints.MinWidth - TotalSeparatorWidth;

        double scale = Math.Clamp(totalWidth, allowedMinWidth, allowedMaxWidth) / totalWidth;
        if (scale != 1.0)
        {
            for (int i = 0; i < segmentWidths.Length; i++)
            {
                segmentWidths[i] *= scale;
            }
        }

        return segmentWidths;
    }

    private Size ComputeOverallSize(BoxConstraints constraints)
    {
        double maxChildHeight = GetMaxChildHeight(constraints.MaxWidth);
        return constraints.Constrain(
            new Size(GetChildWidths(constraints).Sum() + TotalSeparatorWidth, maxChildHeight));
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        double[] segmentWidths = GetChildWidths(constraints);
        double childHeight = GetMaxChildHeight(constraints.MaxWidth);

        int index = 0;
        BaselineOffset baselineOffset = BaselineOffset.NoBaseline;
        for (RenderBox? child = FirstChild; child is not null; child = NonSeparatorChildAfter(child))
        {
            BoxConstraints childConstraints = BoxConstraints.Tight(new Size(segmentWidths[index], childHeight));
            baselineOffset = baselineOffset.MinOf(
                new BaselineOffset(child.GetDryBaseline(childConstraints, baseline)));
            index++;
        }

        return baselineOffset.Offset;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) => ComputeOverallSize(constraints);

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        double[] segmentWidths = GetChildWidths(constraints);

        double childHeight = GetMaxChildHeight(double.PositiveInfinity);
        var separatorConstraints = new BoxConstraints(MinHeight: childHeight, MaxHeight: childHeight);
        int index = 0;
        double start = 0.0;
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            BoxConstraints childConstraints = BoxConstraints.Tight(new Size(segmentWidths[index / 2], childHeight));
            child.Layout(int.IsEvenInteger(index) ? childConstraints : separatorConstraints, parentUsesSize: true);
            var childParentData = (SlidingSegmentedControlContainerBoxParentData)child.parentData!;
            childParentData.offset = new Offset(start, 0.0);
            start += child.Size.Width;
            DebugAssertions.Assert(
                int.IsEvenInteger(index) || child.Size.Width == SeparatorWidth,
                $"{child.Size.Width} != {SeparatorWidth}");
            index += 1;
        }

        Size = ComputeOverallSize(constraints);
    }

    // This method is used to convert the original unscaled thumb rect painted in
    // the previous frame, to a Rect that is within the valid boundary defined by
    // the child segments.
    //
    // The overall size does not include that of the thumb. That is, if the thumb
    // is located at the first or the last segment, the thumb can get cut off if
    // one of the values in ThumbInsets is positive.
    private Rect? MoveThumbRectInBound(Rect? thumbRect, List<RenderBox> children)
    {
        DebugAssertions.Assert(HasSize);
        DebugAssertions.Assert(children.Count >= 2);
        if (thumbRect is not { } rect)
        {
            return null;
        }

        EdgeInsets thumbInsets = SlidingSegmentedControlConstants.ThumbInsets;
        Offset firstChildOffset = ((SlidingSegmentedControlContainerBoxParentData)children[0].parentData!).offset;
        double leftMost = firstChildOffset.Dx;
        double rightMost = ((SlidingSegmentedControlContainerBoxParentData)children[^1].parentData!).offset.Dx
                           + children[^1].Size.Width;
        DebugAssertions.Assert(rightMost > leftMost);

        // Ignore the horizontal position and the height of `thumbRect`, and
        // calculates them from `children`.
        return Rect.FromLTRB(
            Math.Max(rect.Left, leftMost - thumbInsets.Left),
            firstChildOffset.Dy - thumbInsets.Top,
            Math.Min(rect.Right, rightMost + thumbInsets.Right),
            firstChildOffset.Dy + children[0].Size.Height + thumbInsets.Bottom);
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        List<RenderBox> children = _children.GetChildrenAsList();

        // Children contains both segment and separator and the order is segment ->
        // separator -> segment. So to paint separators, index should start from 1 and
        // the step should be 2.
        for (int index = 1; index < ChildCount; index += 2)
        {
            PaintSeparator(context, offset, children[index]);
        }

        // Paint thumb if there's a highlighted segment.
        if (HighlightedIndex is { } highlightedChildIndex)
        {
            RenderBox selectedChild = children[highlightedChildIndex * 2];

            var childParentData = (SlidingSegmentedControlContainerBoxParentData)selectedChild.parentData!;
            Rect newThumbRect = SlidingSegmentedControlConstants.ThumbInsets.InflateRect(
                childParentData.offset & selectedChild.Size);

            // Update thumb animation's tween, in case the end rect changed (e.g., a
            // new segment is added during the animation).
            if (State.ThumbController.IsAnimating)
            {
                Animatable<Rect?>? thumbTween = State.ThumbAnimatable;
                if (thumbTween is null)
                {
                    // This is the first frame of the animation.
                    Rect startingRect = MoveThumbRectInBound(CurrentThumbRect, children) ?? newThumbRect;
                    State.ThumbAnimatable = new RectTween(begin: startingRect, end: newThumbRect);
                }
                else if (newThumbRect != thumbTween.Transform(1.0))
                {
                    // The thumbTween of the running sliding animation needs updating,
                    // without restarting the animation.
                    Rect startingRect = MoveThumbRectInBound(CurrentThumbRect, children) ?? newThumbRect;
                    State.ThumbAnimatable = new RectTween(begin: startingRect, end: newThumbRect)
                        .Chain(new CurveTween(curve: new Interval(State.ThumbController.Value, 1.0)));
                }
            }
            else
            {
                State.ThumbAnimatable = null;
            }

            Rect unscaledThumbRect = State.ThumbAnimatable?.Evaluate(State.ThumbController) ?? newThumbRect;
            CurrentThumbRect = unscaledThumbRect;

            SegmentLocation childLocation;
            if (highlightedChildIndex == 0)
            {
                childLocation = SegmentLocation.Leftmost;
            }
            else if (highlightedChildIndex == children.Count / 2)
            {
                childLocation = SegmentLocation.Rightmost;
            }
            else
            {
                childLocation = SegmentLocation.Inbetween;
            }

            double delta = childLocation switch
            {
                SegmentLocation.Leftmost => unscaledThumbRect.Width - (unscaledThumbRect.Width * ThumbScale),
                SegmentLocation.Rightmost => (unscaledThumbRect.Width * ThumbScale) - unscaledThumbRect.Width,
                _ => 0.0,
            };

            Rect thumbRect = Rect.FromCenter(
                center: unscaledThumbRect.Center - new Offset(delta / 2.0, 0.0),
                width: unscaledThumbRect.Width * ThumbScale,
                height: unscaledThumbRect.Height * ThumbScale);

            PaintThumb(context.Canvas, offset, thumbRect);
        }
        else
        {
            CurrentThumbRect = null;
        }

        for (int index = 0; index < children.Count; index += 2)
        {
            // Children contains both segment and separator and the order is segment ->
            // separator -> segment. So to paint segments, index should start from 0 and
            // the step should be 2.
            PaintChild(context, offset, children[index]);
        }
    }

    // Paint the separator to the right of the given child.
    private static void PaintSeparator(PaintingContext context, Offset offset, RenderBox child)
    {
        var childParentData = (SlidingSegmentedControlContainerBoxParentData)child.parentData!;
        context.PaintChild(child, offset + childParentData.offset);
    }

    private static void PaintChild(PaintingContext context, Offset offset, RenderBox child)
    {
        var childParentData = (SlidingSegmentedControlContainerBoxParentData)child.parentData!;
        context.PaintChild(child, childParentData.offset + offset);
    }

    private void PaintThumb(Canvas canvas, Offset offset, Rect thumbRect)
    {
        RSuperellipse thumbShape = RSuperellipse.FromRectAndRadius(
            thumbRect.Shift(offset),
            SlidingSegmentedControlConstants.ThumbRadius);

        foreach (BoxShadow shadow in ThumbShadow)
        {
            canvas.DrawRSuperellipse(thumbShape.Shift(shadow.Offset), shadow.ToPaint());
        }

        canvas.DrawRSuperellipse(thumbShape.Inflate(0.5), new Paint { Color = new Color(0x0A000000) });

        canvas.DrawRSuperellipse(thumbShape, new Paint { Color = ThumbColor });
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        for (RenderBox? child = LastChild; child is not null; child = ChildBefore(child))
        {
            var childParentData = (SlidingSegmentedControlContainerBoxParentData)child.parentData!;
            if ((childParentData.offset & child.Size).Contains(position))
            {
                RenderBox hitChild = child;
                return result.AddWithPaintOffset(
                    childParentData.offset,
                    position,
                    (boxResult, localOffset) =>
                    {
                        DebugAssertions.Assert(localOffset == position - childParentData.offset);
                        return hitChild.HitTest(boxResult, localOffset);
                    });
            }
        }

        return false;
    }

    public int ChildCount => _children.ChildCount;

    public RenderBox? FirstChild => _children.FirstChild;

    public RenderBox? LastChild => _children.LastChild;

    public void Add(RenderBox child) => _children.Add(child);

    public void AddAll(List<RenderBox>? children) => _children.AddAll(children);

    public void RemoveAll() => _children.RemoveAll();

    public RenderBox? ChildBefore(RenderBox child) => _children.ChildBefore(child);

    public RenderBox? ChildAfter(RenderBox child) => _children.ChildAfter(child);

    public void DefaultPaint(PaintingContext context, Offset offset) => _children.DefaultPaint(context, offset);

    public bool DefaultHitTestChildren(BoxHitTestResult result, Offset position) =>
        _children.DefaultHitTestChildren(result, position);

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        for (RenderBox? child = FirstChild; child is not null; child = ChildAfter(child))
        {
            visitor(child);
        }
    }

    public override void VisitChildrenForSemantics(Action<RenderObject> visitor) => VisitChildren(visitor);

    public void Insert(RenderBox child, RenderBox? after = null) => _children.Insert(child, after);

    public void Move(RenderBox child, RenderBox? after = null) => _children.Move(child, after);

    public void Remove(RenderBox child) => _children.Remove(child);

    bool IRenderObjectContainer.DebugValidateChild(RenderObject child) =>
        DebugValidateChildType<RenderBox>(this, child);

    void IRenderObjectContainer.Insert(RenderObject child, RenderObject? after) =>
        Insert((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Move(RenderObject child, RenderObject? after) =>
        Move((RenderBox)child, after as RenderBox);

    void IRenderObjectContainer.Remove(RenderObject child) => Remove((RenderBox)child);
}
