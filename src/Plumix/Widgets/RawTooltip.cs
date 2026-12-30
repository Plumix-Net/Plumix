using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/raw_tooltip.dart

public delegate Widget TooltipComponentBuilder(
    BuildContext context,
    Animation<double> animation);

public delegate Offset TooltipPositionDelegate(TooltipPositionContext context);

public delegate void TooltipTriggeredCallback();

public sealed record TooltipPositionContext
{
    public TooltipPositionContext(
        Offset Target,
        Size TargetSize,
        Size TooltipSize,
        double VerticalOffset,
        bool PreferBelow = true) : this(
        Target,
        TargetSize,
        TooltipSize,
        VerticalOffset,
        PreferBelow,
        new Size(double.PositiveInfinity, double.PositiveInfinity))
    {
    }

    public TooltipPositionContext(
        Offset Target,
        Size TargetSize,
        Size TooltipSize,
        double VerticalOffset,
        Size OverlaySize) : this(
        Target,
        TargetSize,
        TooltipSize,
        VerticalOffset,
        PreferBelow: true,
        OverlaySize)
    {
    }

    public TooltipPositionContext(
        Offset Target,
        Size TargetSize,
        Size TooltipSize,
        double VerticalOffset,
        bool PreferBelow,
        Size OverlaySize)
    {
        this.Target = Target;
        this.TargetSize = TargetSize;
        this.TooltipSize = TooltipSize;
        this.VerticalOffset = VerticalOffset;
        this.PreferBelow = PreferBelow;
        this.OverlaySize = OverlaySize;
    }

    public Offset Target { get; init; }

    public Size TargetSize { get; init; }

    public Size TooltipSize { get; init; }

    public double VerticalOffset { get; init; }

    public bool PreferBelow { get; init; }

    public Size OverlaySize { get; init; }
}

public enum TooltipTriggerMode
{
    Manual,
    LongPress,
    Tap,
}

public class RawTooltip : StatefulWidget
{
    internal static readonly List<RawTooltipState> OpenedTooltips = [];

    internal static readonly AnimationStyle DefaultAnimationStyle = new(
        Duration: TimeSpan.FromMilliseconds(150),
        ReverseDuration: TimeSpan.FromMilliseconds(75),
        Curve: Curves.FastOutSlowIn);

    public RawTooltip(
        string? semanticsTooltip,
        TooltipComponentBuilder tooltipBuilder,
        Widget child,
        TimeSpan? hoverDelay = null,
        TimeSpan? touchDelay = null,
        TimeSpan? dismissDelay = null,
        bool enableTapToDismiss = true,
        TooltipTriggerMode triggerMode = TooltipTriggerMode.LongPress,
        bool enableFeedback = true,
        TooltipTriggeredCallback? onTriggered = null,
        AnimationStyle? animationStyle = null,
        TooltipPositionDelegate? positionDelegate = null,
        bool ignorePointer = false,
        Key? key = null) : base(key)
    {
        SemanticsTooltip = semanticsTooltip;
        TooltipBuilder = tooltipBuilder ?? throw new ArgumentNullException(nameof(tooltipBuilder));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        HoverDelay = hoverDelay ?? TimeSpan.Zero;
        TouchDelay = touchDelay ?? TimeSpan.FromMilliseconds(1500);
        DismissDelay = dismissDelay ?? TimeSpan.FromMilliseconds(100);
        EnableTapToDismiss = enableTapToDismiss;
        TriggerMode = triggerMode;
        EnableFeedback = enableFeedback;
        OnTriggered = onTriggered;
        AnimationStyle = animationStyle ?? DefaultAnimationStyle;
        PositionDelegate = positionDelegate;
        IgnorePointer = ignorePointer;
    }

    public string? SemanticsTooltip { get; }

    public TooltipComponentBuilder TooltipBuilder { get; }

    public TimeSpan HoverDelay { get; }

    public TimeSpan TouchDelay { get; }

    public TimeSpan DismissDelay { get; }

    public bool EnableTapToDismiss { get; }

    public TooltipTriggerMode TriggerMode { get; }

    public bool EnableFeedback { get; }

    public TooltipTriggeredCallback? OnTriggered { get; }

    public AnimationStyle AnimationStyle { get; }

    public TooltipPositionDelegate? PositionDelegate { get; }

    public bool IgnorePointer { get; }

    public Widget Child { get; }

    public static bool DismissAllToolTips()
    {
        if (OpenedTooltips.Count == 0)
        {
            return false;
        }

        foreach (RawTooltipState state in OpenedTooltips.ToArray())
        {
            DebugAssertions.Assert(state.Mounted, "state.mounted");
            state.ScheduleDismissTooltip(withDelay: TimeSpan.Zero);
        }

        return true;
    }

    public override State CreateState() => new RawTooltipState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new StringProperty(
            "semantics",
            SemanticsTooltip,
            showName: string.IsNullOrEmpty(SemanticsTooltip),
            defaultValue: string.IsNullOrEmpty(SemanticsTooltip)
                ? DiagnosticsDefaults.NullValue
                : DiagnosticsDefaults.NoDefaultValue));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "hover delay", HoverDelay, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "touch delay", TouchDelay, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "dismiss delay", DismissDelay, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TooltipTriggerMode?>(
            "triggerMode", TriggerMode, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty("enableFeedback", value: EnableFeedback, ifTrue: "true", showName: true));
        properties.Add(new DiagnosticsProperty<TooltipPositionDelegate?>(
            "positionDelegate", PositionDelegate, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AnimationStyle>(
            "animationStyle", AnimationStyle, defaultValue: DefaultAnimationStyle));
    }
}

public class RawTooltipState : State<RawTooltip>
{
    private static readonly IReadOnlySet<PointerDeviceKind> TriggerModeDeviceKinds = new HashSet<PointerDeviceKind>
    {
        PointerDeviceKind.InvertedStylus,
        PointerDeviceKind.Stylus,
        PointerDeviceKind.Touch,
        PointerDeviceKind.Unknown,
        // MouseRegion only tracks PointerDeviceKind.Mouse, so a trackpad counts as a touch device.
        PointerDeviceKind.Trackpad,
    };

    private readonly OverlayPortalController _overlayController = new();

    // The ids of the mouse devices that are keeping the tooltip from being dismissed.
    private readonly HashSet<int> _activeHoveringPointerDevices = [];

    // The delay before the tooltip shows or hides; null when no change is scheduled.
    private Timer? _timer;
    private AnimationController? _backingController;
    private CurvedAnimation? _backingOverlayAnimation;
    private LongPressGestureRecognizer? _longPressRecognizer;
    private TapGestureRecognizer? _tapRecognizer;
    private AnimationStatus _animationStatus = AnimationStatus.Dismissed;

    private AnimationController Controller
    {
        get
        {
            if (_backingController is null)
            {
                _backingController = new AnimationController(
                    duration: ShowDuration,
                    reverseDuration: HideDuration,
                    vsync: this);
                _backingController.AddStatusListener(HandleStatusChanged);
            }

            return _backingController;
        }
    }

    private CurvedAnimation OverlayAnimation => _backingOverlayAnimation ??= new CurvedAnimation(
        parent: Controller,
        curve: ShowCurve,
        reverseCurve: Widget.AnimationStyle.ReverseCurve);

    private TimeSpan ShowDuration =>
        Widget.AnimationStyle.Duration ?? RawTooltip.DefaultAnimationStyle.Duration!.Value;

    private TimeSpan HideDuration =>
        Widget.AnimationStyle.ReverseDuration ?? RawTooltip.DefaultAnimationStyle.ReverseDuration!.Value;

    private Curve ShowCurve => Widget.AnimationStyle.Curve ?? RawTooltip.DefaultAnimationStyle.Curve!;

    private bool HasActiveTimer => _timer?.IsActive ?? false;

    private void HandleStatusChanged(AnimationStatus status)
    {
        DebugAssertions.Assert(Mounted, "mounted");
        switch (_animationStatus.IsDismissed(), status.IsDismissed())
        {
            case (false, true):
                RemoveFromOpenedTooltips();
                _overlayController.Hide();
                break;
            case (true, false):
                _overlayController.Show();
                if (RawTooltip.OpenedTooltips.Count == 0)
                {
                    // The early handler runs before the focus tree is walked and stops propagation, so Escape
                    // does not also reach a focused descendant or an ancestor route's DismissIntent. The
                    // hardware keyboard handler only covers the case without a primary focus: alone, it would
                    // run before the FocusManager and let Escape fall through to WidgetsApp's shortcut.
                    FocusManager.Instance.AddEarlyKeyEventHandler(HandleEarlyKeyEvent);
                    HardwareKeyboard.Instance.AddHandler(HandleHardwareKeyEvent);
                }

                RawTooltip.OpenedTooltips.Add(this);
                SemanticsService.Tooltip(Widget.SemanticsTooltip ?? "");
                break;
        }

        _animationStatus = status;
    }

    private void RemoveFromOpenedTooltips()
    {
        if (RawTooltip.OpenedTooltips.Remove(this) && RawTooltip.OpenedTooltips.Count == 0)
        {
            FocusManager.Instance.RemoveEarlyKeyEventHandler(HandleEarlyKeyEvent);
            HardwareKeyboard.Instance.RemoveHandler(HandleHardwareKeyEvent);
        }
    }

    private static bool IsEscapePress(KeyEvent @event) =>
        @event is KeyDownEvent or KeyRepeatEvent && @event.LogicalKey.Equals(LogicalKeyboardKey.Escape);

    private static KeyEventResult HandleEarlyKeyEvent(KeyEvent @event) =>
        IsEscapePress(@event) && RawTooltip.DismissAllToolTips()
            ? KeyEventResult.Handled
            : KeyEventResult.Ignored;

    private static bool HandleHardwareKeyEvent(KeyEvent @event) =>
        FocusManager.Instance.PrimaryFocus is null && IsEscapePress(@event) && RawTooltip.DismissAllToolTips();

    public override void DidUpdateWidget(RawTooltip oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (Widget.AnimationStyle == oldWidget.AnimationStyle)
        {
            return;
        }

        if (_backingController is not null)
        {
            _backingController.Duration = ShowDuration;
            _backingController.ReverseDuration = HideDuration;
        }

        if (_backingOverlayAnimation is not null)
        {
            _backingOverlayAnimation.Curve = ShowCurve;
            _backingOverlayAnimation.ReverseCurve = Widget.AnimationStyle.ReverseCurve;
        }
    }

    private void ScheduleShowTooltip(TimeSpan withDelay, TimeSpan? touchDelay = null)
    {
        DebugAssertions.Assert(Mounted, "mounted");

        void Show()
        {
            DebugAssertions.Assert(Mounted, "mounted");
            Controller.Forward();
            _timer?.Cancel();
            _timer = touchDelay is { } delay ? new Timer(delay, () => Controller.Reverse()) : null;
        }

        DebugAssertions.Assert(
            !HasActiveTimer || Controller.Status != AnimationStatus.Reverse,
            "timer must not be active when the tooltip is animating out");
        if (Controller.Status.IsDismissed() && withDelay > TimeSpan.Zero)
        {
            _timer?.Cancel();
            _timer = new Timer(withDelay, Show);
        }
        else
        {
            // If the tooltip is already animating in or visible, show it immediately.
            Show();
        }
    }

    internal void ScheduleDismissTooltip(TimeSpan withDelay)
    {
        DebugAssertions.Assert(Mounted, "mounted");
        DebugAssertions.Assert(
            !HasActiveTimer || _backingController?.Status != AnimationStatus.Reverse,
            "timer must not be active when the tooltip is animating out");

        _timer?.Cancel();
        _timer = null;
        // Use _backingController instead of Controller to prevent the lazy getter from
        // instantiating an AnimationController unnecessarily.
        if (_backingController?.Status.IsForwardOrCompleted() ?? false)
        {
            // Dismiss when the tooltip is animating in: if there's a dismiss delay we'll allow the
            // enter animation to continue until the delay is up.
            if (withDelay > TimeSpan.Zero)
            {
                _timer = new Timer(withDelay, () => Controller.Reverse());
            }
            else
            {
                Controller.Reverse();
            }
        }
    }

    private void HandlePointerDown(PointerDownEvent @event)
    {
        switch (Widget.TriggerMode)
        {
            case TooltipTriggerMode.LongPress:
                _longPressRecognizer ??= new LongPressGestureRecognizer
                {
                    DebugOwner = this,
                    SupportedDevices = TriggerModeDeviceKinds,
                };
                _longPressRecognizer.OnLongPressCancel = HandleTapToDismiss;
                _longPressRecognizer.OnLongPress = HandleLongPress;
                _longPressRecognizer.OnLongPressUp = HandlePressUp;
                _longPressRecognizer.AddPointer(@event);
                break;
            case TooltipTriggerMode.Tap:
                _tapRecognizer ??= new TapGestureRecognizer
                {
                    DebugOwner = this,
                    SupportedDevices = TriggerModeDeviceKinds,
                };
                _tapRecognizer.OnTapCancel = HandleTapToDismiss;
                _tapRecognizer.OnTap = HandleTap;
                _tapRecognizer.AddPointer(@event);
                break;
            case TooltipTriggerMode.Manual:
                break;
        }
    }

    // For PointerDownEvents, this method will be called after HandlePointerDown.
    private void HandleGlobalPointerEvent(PointerEvent @event)
    {
        DebugAssertions.Assert(Mounted, "mounted");
        if (_tapRecognizer?.PrimaryPointer == @event.Pointer
            || _longPressRecognizer?.PrimaryPointer == @event.Pointer)
        {
            // This is a pointer of interest to the trigger gesture: the recognizers' cancel and up
            // callbacks take care of it.
            return;
        }

        if ((_timer is null && Controller.Status.IsDismissed()) || @event is not PointerDownEvent)
        {
            return;
        }

        HandleTapToDismiss();
    }

    // The primary pointer is not part of a trigger gesture, so the tooltip should be dismissed.
    private void HandleTapToDismiss()
    {
        if (!Widget.EnableTapToDismiss)
        {
            return;
        }

        ScheduleDismissTooltip(withDelay: TimeSpan.Zero);
        _activeHoveringPointerDevices.Clear();
    }

    private void HandleTap()
    {
        bool tooltipCreated = Controller.Status.IsDismissed();
        if (tooltipCreated && Widget.EnableFeedback)
        {
            DebugAssertions.Assert(
                Widget.TriggerMode == TooltipTriggerMode.Tap,
                "widget.triggerMode == TooltipTriggerMode.tap");
            _ = Feedback.ForTap(Context);
        }

        Widget.OnTriggered?.Invoke();
        ScheduleShowTooltip(
            withDelay: TimeSpan.Zero,
            // ScheduleDismissTooltip will be called when the mouse exits, if a mouse hovers the tooltip.
            touchDelay: _activeHoveringPointerDevices.Count == 0 ? Widget.TouchDelay : null);
    }

    // When a "trigger" gesture is recognized and the pointer down event is a part of it.
    private void HandleLongPress()
    {
        bool tooltipCreated = Controller.Status.IsDismissed();
        if (tooltipCreated && Widget.EnableFeedback)
        {
            DebugAssertions.Assert(
                Widget.TriggerMode == TooltipTriggerMode.LongPress,
                "widget.triggerMode == TooltipTriggerMode.longPress");
            _ = Feedback.ForLongPress(Context);
        }

        Widget.OnTriggered?.Invoke();
        ScheduleShowTooltip(withDelay: TimeSpan.Zero);
    }

    private void HandlePressUp()
    {
        if (_activeHoveringPointerDevices.Count != 0)
        {
            return;
        }

        ScheduleDismissTooltip(withDelay: Widget.TouchDelay);
    }

    // Mouse hover events only dismiss other tooltips that no mouse hovers.
    private void HandleMouseEnter(PointerEnterEvent @event)
    {
        // The callback is also called while the tooltip is hovered, as the regions of the child and
        // of the tooltip share it.
        _activeHoveringPointerDevices.Add(@event.Device);
        // Dismiss other open tooltips unless they are kept visible by other mice. The tooltip shows
        // without its delay when it replaces one that was already visible.
        List<RawTooltipState> tooltipsToDismiss =
            RawTooltip.OpenedTooltips.Where(tooltip => tooltip._activeHoveringPointerDevices.Count == 0).ToList();
        foreach (RawTooltipState tooltip in tooltipsToDismiss)
        {
            DebugAssertions.Assert(tooltip.Mounted, "tooltip.mounted");
            tooltip.ScheduleDismissTooltip(withDelay: TimeSpan.Zero);
        }

        ScheduleShowTooltip(withDelay: tooltipsToDismiss.Count != 0 ? TimeSpan.Zero : Widget.HoverDelay);
    }

    private void HandleMouseExit(PointerExitEvent @event)
    {
        if (_activeHoveringPointerDevices.Count == 0)
        {
            return;
        }

        _activeHoveringPointerDevices.Remove(@event.Device);
        if (_activeHoveringPointerDevices.Count == 0)
        {
            ScheduleDismissTooltip(withDelay: Widget.DismissDelay);
        }
    }

    /// <summary>
    /// Shows the tooltip if it is not already visible. Returns <c>false</c> when the tooltip
    /// shouldn't be shown or when it was already visible.
    /// </summary>
    public bool EnsureTooltipVisible()
    {
        _timer?.Cancel();
        _timer = null;
        if (Controller.Status.IsForwardOrCompleted())
        {
            return false;
        }

        ScheduleShowTooltip(withDelay: TimeSpan.Zero);
        return true;
    }

    public override void InitState()
    {
        base.InitState();
        // Listen to global pointer events so that we can hide a tooltip immediately if some other
        // control is clicked on.
        GestureBinding.Instance.PointerRouter.AddGlobalRoute(HandleGlobalPointerEvent);
    }

    private Widget BuildTooltipOverlay(BuildContext context, OverlayChildLayoutInfo layoutInfo)
    {
        if (layoutInfo.ChildPaintTransform.Determinant() == 0.0)
        {
            // The child is not visible.
            return SizedBox.Shrink();
        }

        Offset target = MatrixUtils.TransformPoint(
            layoutInfo.ChildPaintTransform,
            layoutInfo.ChildSize.Center(Offset.Zero));

        Widget tooltip = new IgnorePointer(
            ignoring: Widget.IgnorePointer,
            child: new ExclusiveMouseRegion(
                onEnter: HandleMouseEnter,
                onExit: HandleMouseExit,
                child: Widget.TooltipBuilder(context, OverlayAnimation)));

        Widget overlayChild = Positioned.Fill(
            bottom: MediaQuery.MaybeViewInsetsOf(context)?.Bottom ?? 0.0,
            child: new CustomSingleChildLayout(
                @delegate: new RawTooltipPositionLayoutDelegate(
                    target,
                    layoutInfo.ChildSize,
                    Widget.PositionDelegate),
                child: tooltip));

        return SelectionContainer.MaybeOf(context) is null
            ? overlayChild
            : SelectionContainer.Disabled(overlayChild);
    }

    public override void Dispose()
    {
        GestureBinding.Instance.PointerRouter.RemoveGlobalRoute(HandleGlobalPointerEvent);
        RemoveFromOpenedTooltips();
        // Disposing a recognizer can call its cancel callback synchronously, which would use the
        // state that is being torn down.
        if (_longPressRecognizer is not null)
        {
            _longPressRecognizer.OnLongPressCancel = null;
            _longPressRecognizer.Dispose();
        }

        if (_tapRecognizer is not null)
        {
            _tapRecognizer.OnTapCancel = null;
            _tapRecognizer.Dispose();
        }

        _timer?.Cancel();
        _backingController?.Dispose();
        _backingOverlayAnimation?.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        // If message is empty then no need to create a tooltip overlay to show the empty black
        // container so just return the wrapped child as is.
        if (Widget.SemanticsTooltip?.Length == 0)
        {
            return Widget.Child;
        }

        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasOverlay(context));
        Widget result = new Semantics(tooltip: Widget.SemanticsTooltip, child: Widget.Child);

        // Only check for gestures if tooltip should be visible.
        result = new ExclusiveMouseRegion(
            onEnter: HandleMouseEnter,
            onExit: HandleMouseExit,
            child: new Listener(
                onPointerDown: HandlePointerDown,
                behavior: HitTestBehavior.Opaque,
                child: result));

        return OverlayPortal.WithLayoutBuilder(
            controller: _overlayController,
            overlayChildBuilder: BuildTooltipOverlay,
            child: result);
    }
}

internal sealed class RawTooltipPositionLayoutDelegate : SingleChildLayoutDelegate
{
    public RawTooltipPositionLayoutDelegate(
        Offset target,
        Size targetSize,
        TooltipPositionDelegate? positionDelegate)
    {
        Target = target;
        TargetSize = targetSize;
        PositionDelegate = positionDelegate;
    }

    public Offset Target { get; }

    public Size TargetSize { get; }

    public TooltipPositionDelegate? PositionDelegate { get; }

    public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints) =>
        constraints.Loosen();

    public override Offset GetPositionForChild(Size size, Size childSize)
    {
        var context = new TooltipPositionContext(
            Target,
            TargetSize,
            childSize,
            VerticalOffset: 0,
            OverlaySize: size);
        return PositionDelegate?.Invoke(context)
               ?? PositionDependentBox(
                   size,
                   childSize,
                   Target,
                   preferBelow: true);
    }

    public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
    {
        return oldDelegate is not RawTooltipPositionLayoutDelegate oldTooltip
               || Target != oldTooltip.Target
               || TargetSize != oldTooltip.TargetSize
               || PositionDelegate != oldTooltip.PositionDelegate;
    }

    /// <summary>Dart's <c>positionDependentBox</c>; see <see cref="PaintingGeometry.PositionDependentBox"/>.</summary>
    public static Offset PositionDependentBox(
        Size size,
        Size childSize,
        Offset target,
        bool preferBelow,
        double verticalOffset = 0,
        double margin = 10) =>
        PaintingGeometry.PositionDependentBox(size, childSize, target, preferBelow, verticalOffset, margin);
}

/// <summary>
/// A <see cref="MouseRegion"/> that only the innermost one under the pointer receives events for.
/// Dart's `_ExclusiveMouseRegion` in `tooltip.dart`.
/// </summary>
internal sealed class ExclusiveMouseRegion : MouseRegion
{
    public ExclusiveMouseRegion(
        PointerEnterEventListener? onEnter = null,
        PointerExitEventListener? onExit = null,
        Widget? child = null) : base(child: child, onEnter: onEnter, onExit: onExit)
    {
    }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderExclusiveMouseRegion(OnEnter, OnExit);
    }
}

internal sealed class RenderExclusiveMouseRegion : RenderMouseRegion
{
    [ThreadStatic]
    private static bool _isOutermostMouseRegion;

    [ThreadStatic]
    private static bool _foundInnermostMouseRegion;

    public RenderExclusiveMouseRegion(
        PointerEnterEventListener? onEnter,
        PointerExitEventListener? onExit) : base(
        onEnter: onEnter,
        onExit: onExit)
    {
    }

    public override bool HitTest(BoxHitTestResult result, Offset position)
    {
        bool outermost = !_isOutermostMouseRegion;
        if (outermost)
        {
            _isOutermostMouseRegion = true;
            _foundInnermostMouseRegion = false;
        }

        bool hit = false;
        if (position.Dx >= 0 && position.Dy >= 0 && position.Dx <= Size.Width && position.Dy <= Size.Height)
        {
            hit = HitTestChildren(result, position) || HitTestSelf(position);
            if ((hit || Behavior == Plumix.Rendering.HitTestBehavior.Translucent)
                && !_foundInnermostMouseRegion)
            {
                _foundInnermostMouseRegion = true;
                result.Add(new BoxHitTestEntry(this, position));
            }
        }

        if (outermost)
        {
            _isOutermostMouseRegion = false;
            _foundInnermostMouseRegion = false;
        }

        return hit;
    }
}
