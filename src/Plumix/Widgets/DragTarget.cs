using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/drag_target.dart

public delegate Widget DragTargetBuilder<T>(
    BuildContext context,
    IReadOnlyList<T?> candidateData,
    IReadOnlyList<object?> rejectedData);

public delegate Offset DragAnchorStrategy<T>(
    Draggable<T> draggable,
    BuildContext context,
    Offset position);

public readonly record struct DraggableDetails(
    bool WasAccepted,
    Velocity Velocity,
    Offset Offset)
{
    public DraggableDetails(Velocity velocity, Offset offset) : this(
        WasAccepted: false,
        Velocity: velocity,
        Offset: offset)
    {
    }
}

public readonly record struct DragTargetDetails<T>(T Data, Offset Offset);

public class Draggable<T> : StatefulWidget
{
    public Draggable(
        Widget child,
        Widget feedback,
        T? data = default,
        Axis? axis = null,
        Widget? childWhenDragging = null,
        Offset feedbackOffset = default,
        DragAnchorStrategy<T>? dragAnchorStrategy = null,
        Axis? affinity = null,
        int? maxSimultaneousDrags = null,
        Action? onDragStarted = null,
        Action<DragUpdateDetails>? onDragUpdate = null,
        Action<Velocity, Offset>? onDraggableCanceled = null,
        Action<DraggableDetails>? onDragEnd = null,
        Action? onDragCompleted = null,
        bool ignoringFeedbackSemantics = true,
        bool ignoringFeedbackPointer = true,
        bool rootOverlay = false,
        HitTestBehavior hitTestBehavior = HitTestBehavior.DeferToChild,
        AllowedButtonsFilter? allowedButtonsFilter = null,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(maxSimultaneousDrags is null or >= 0);
        Child = child ?? throw new ArgumentNullException(nameof(child));
        Feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));
        Data = data;
        Axis = axis;
        ChildWhenDragging = childWhenDragging;
        FeedbackOffset = feedbackOffset;
        DragAnchorStrategy = dragAnchorStrategy ?? ChildDragAnchorStrategy;
        Affinity = affinity;
        MaxSimultaneousDrags = maxSimultaneousDrags;
        OnDragStarted = onDragStarted;
        OnDragUpdate = onDragUpdate;
        OnDraggableCanceled = onDraggableCanceled;
        OnDragEnd = onDragEnd;
        OnDragCompleted = onDragCompleted;
        IgnoringFeedbackSemantics = ignoringFeedbackSemantics;
        IgnoringFeedbackPointer = ignoringFeedbackPointer;
        RootOverlay = rootOverlay;
        HitTestBehavior = hitTestBehavior;
        AllowedButtonsFilter = allowedButtonsFilter;
    }

    public T? Data { get; }

    public Axis? Axis { get; }

    public Widget Child { get; }

    public Widget? ChildWhenDragging { get; }

    public Widget Feedback { get; }

    public Offset FeedbackOffset { get; }

    public DragAnchorStrategy<T> DragAnchorStrategy { get; }

    public bool IgnoringFeedbackSemantics { get; }

    public bool IgnoringFeedbackPointer { get; }

    public Axis? Affinity { get; }

    public int? MaxSimultaneousDrags { get; }

    public Action? OnDragStarted { get; }

    public Action<DragUpdateDetails>? OnDragUpdate { get; }

    public Action<Velocity, Offset>? OnDraggableCanceled { get; }

    public Action? OnDragCompleted { get; }

    public Action<DraggableDetails>? OnDragEnd { get; }

    public bool RootOverlay { get; }

    public HitTestBehavior HitTestBehavior { get; }

    public AllowedButtonsFilter? AllowedButtonsFilter { get; }

    public static Offset ChildDragAnchorStrategy(
        Draggable<T> draggable,
        BuildContext context,
        Offset position)
    {
        _ = draggable;
        var renderObject = (RenderBox)context.FindRenderObject()!;
        return renderObject.GlobalToLocal(position);
    }

    public static Offset PointerDragAnchorStrategy(
        Draggable<T> draggable,
        BuildContext context,
        Offset position)
    {
        _ = draggable;
        _ = context;
        _ = position;
        return default;
    }

    /// <summary>
    /// Creates a gesture recognizer that recognizes the start of the drag.
    /// </summary>
    protected internal virtual MultiDragGestureRecognizer CreateRecognizer(GestureMultiDragStartCallback onStart)
    {
        MultiDragGestureRecognizer recognizer = Affinity switch
        {
            Rendering.Axis.Horizontal => new HorizontalMultiDragGestureRecognizer(
                allowedButtonsFilter: AllowedButtonsFilter),
            Rendering.Axis.Vertical => new VerticalMultiDragGestureRecognizer(
                allowedButtonsFilter: AllowedButtonsFilter),
            _ => new ImmediateMultiDragGestureRecognizer(allowedButtonsFilter: AllowedButtonsFilter),
        };
        recognizer.OnStart = onStart;
        return recognizer;
    }

    public override State CreateState() => new DraggableState<T>();
}

public class LongPressDraggable<T> : Draggable<T>
{
    public LongPressDraggable(
        Widget child,
        Widget feedback,
        T? data = default,
        Axis? axis = null,
        Widget? childWhenDragging = null,
        Offset feedbackOffset = default,
        DragAnchorStrategy<T>? dragAnchorStrategy = null,
        int? maxSimultaneousDrags = null,
        Action? onDragStarted = null,
        Action<DragUpdateDetails>? onDragUpdate = null,
        Action<Velocity, Offset>? onDraggableCanceled = null,
        Action<DraggableDetails>? onDragEnd = null,
        Action? onDragCompleted = null,
        bool hapticFeedbackOnStart = true,
        bool ignoringFeedbackSemantics = true,
        bool ignoringFeedbackPointer = true,
        TimeSpan? delay = null,
        AllowedButtonsFilter? allowedButtonsFilter = null,
        HitTestBehavior hitTestBehavior = HitTestBehavior.DeferToChild,
        bool rootOverlay = false,
        Key? key = null) : base(
        child: child,
        feedback: feedback,
        data: data,
        axis: axis,
        childWhenDragging: childWhenDragging,
        feedbackOffset: feedbackOffset,
        dragAnchorStrategy: dragAnchorStrategy,
        maxSimultaneousDrags: maxSimultaneousDrags,
        onDragStarted: onDragStarted,
        onDragUpdate: onDragUpdate,
        onDraggableCanceled: onDraggableCanceled,
        onDragEnd: onDragEnd,
        onDragCompleted: onDragCompleted,
        ignoringFeedbackSemantics: ignoringFeedbackSemantics,
        ignoringFeedbackPointer: ignoringFeedbackPointer,
        rootOverlay: rootOverlay,
        hitTestBehavior: hitTestBehavior,
        allowedButtonsFilter: allowedButtonsFilter,
        key: key)
    {
        HapticFeedbackOnStart = hapticFeedbackOnStart;
        Delay = delay ?? TimeSpan.FromMilliseconds(500);
    }

    public bool HapticFeedbackOnStart { get; }

    public TimeSpan Delay { get; }

    protected internal override MultiDragGestureRecognizer CreateRecognizer(GestureMultiDragStartCallback onStart) =>
        new DelayedMultiDragGestureRecognizer(delay: Delay, allowedButtonsFilter: AllowedButtonsFilter)
        {
            OnStart = position =>
            {
                Drag? result = onStart(position);
                if (result is not null && HapticFeedbackOnStart)
                {
                    _ = HapticFeedback.SelectionClick();
                }

                return result;
            },
        };
}

internal sealed class DraggableState<T> : State<Draggable<T>>
{
    // This gesture recognizer has an unusual lifetime. We want to support the use
    // case of removing the Draggable from the tree in the middle of a drag. That
    // means we need to keep this recognizer alive after this state object has
    // been disposed because it's the one listening to the pointer events that are
    // driving the drag.
    //
    // We achieve that by keeping count of the number of active drags and only
    // disposing the gesture recognizer after (a) this state object has been
    // disposed and (b) there are no more active drags.
    private MultiDragGestureRecognizer? _recognizer;
    private int _activeCount;

    public override void InitState()
    {
        base.InitState();
        _recognizer = Widget.CreateRecognizer(StartDrag);
    }

    public override void Dispose()
    {
        DisposeRecognizerIfInactive();
        base.Dispose();
    }

    public override void DidChangeDependencies()
    {
        _recognizer!.GestureSettings = MediaQuery.MaybeGestureSettingsOf(Context);
        base.DidChangeDependencies();
    }

    private void DisposeRecognizerIfInactive()
    {
        if (_activeCount > 0)
        {
            return;
        }

        _recognizer!.Dispose();
        _recognizer = null;
    }

    private void RoutePointer(PointerDownEvent @event)
    {
        if (Widget.MaxSimultaneousDrags is { } maxDrags && _activeCount >= maxDrags)
        {
            return;
        }

        _recognizer!.AddPointer(@event);
    }

    private DragAvatar<T>? StartDrag(Offset position)
    {
        // A drag can outlive this state, so the callbacks below read the widget it last had, as Dart's do.
        Draggable<T> widget = Widget;
        if (widget.MaxSimultaneousDrags is { } maxDrags && _activeCount >= maxDrags)
        {
            return null;
        }

        Offset dragStartPoint = widget.DragAnchorStrategy(widget, Context, position);
        SetState(() => _activeCount += 1);
        var avatar = new DragAvatar<T>(
            overlayState: Overlay.Of(Context, debugRequiredFor: widget, rootOverlay: widget.RootOverlay),
            data: widget.Data,
            axis: widget.Axis,
            initialPosition: position,
            dragStartPoint: dragStartPoint,
            feedback: widget.Feedback,
            feedbackOffset: widget.FeedbackOffset,
            ignoringFeedbackSemantics: widget.IgnoringFeedbackSemantics,
            ignoringFeedbackPointer: widget.IgnoringFeedbackPointer,
            viewId: View.Of(Context).ViewId,
            onDragUpdate: details =>
            {
                if (Mounted)
                {
                    Widget.OnDragUpdate?.Invoke(details);
                }
            },
            onDragEnd: HandleDragEnd);
        widget.OnDragStarted?.Invoke();
        return avatar;
    }

    private void HandleDragEnd(Velocity velocity, Offset offset, bool wasAccepted)
    {
        if (Mounted)
        {
            SetState(() => _activeCount -= 1);
        }
        else
        {
            _activeCount -= 1;
            DisposeRecognizerIfInactive();
        }

        if (Mounted)
        {
            Widget.OnDragEnd?.Invoke(
                new DraggableDetails(WasAccepted: wasAccepted, Velocity: velocity, Offset: offset));
        }

        if (wasAccepted)
        {
            Widget.OnDragCompleted?.Invoke();
        }
        else
        {
            Widget.OnDraggableCanceled?.Invoke(velocity, offset);
        }
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasOverlay(context));
        bool canDrag = Widget.MaxSimultaneousDrags is not { } maxDrags || _activeCount < maxDrags;
        bool showChild = _activeCount == 0 || Widget.ChildWhenDragging is null;
        return new Listener(
            behavior: Widget.HitTestBehavior,
            onPointerDown: canDrag ? RoutePointer : null,
            child: showChild ? Widget.Child : Widget.ChildWhenDragging);
    }
}

#pragma warning disable CS0618

public class DragTarget<T> : StatefulWidget
{
    public DragTarget(
        DragTargetBuilder<T> builder,
        Func<T?, bool>? onWillAccept = null,
        Func<DragTargetDetails<T>, bool>? onWillAcceptWithDetails = null,
        Action<T>? onAccept = null,
        Action<DragTargetDetails<T>>? onAcceptWithDetails = null,
        Action<T?>? onLeave = null,
        Action<DragTargetDetails<T>>? onMove = null,
        HitTestBehavior hitTestBehavior = HitTestBehavior.Translucent,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(
            onWillAccept is null || onWillAcceptWithDetails is null,
            "Don't pass both onWillAccept and onWillAcceptWithDetails.");

        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        OnWillAccept = onWillAccept;
        OnWillAcceptWithDetails = onWillAcceptWithDetails;
        OnAccept = onAccept;
        OnAcceptWithDetails = onAcceptWithDetails;
        OnLeave = onLeave;
        OnMove = onMove;
        HitTestBehavior = hitTestBehavior;
    }

    public DragTargetBuilder<T> Builder { get; }

    [Obsolete("Use OnWillAcceptWithDetails.")]
    public Func<T?, bool>? OnWillAccept { get; }

    public Func<DragTargetDetails<T>, bool>? OnWillAcceptWithDetails { get; }

    [Obsolete("Use OnAcceptWithDetails.")]
    public Action<T>? OnAccept { get; }

    public Action<DragTargetDetails<T>>? OnAcceptWithDetails { get; }

    public Action<T?>? OnLeave { get; }

    public Action<DragTargetDetails<T>>? OnMove { get; }

    public HitTestBehavior HitTestBehavior { get; }

    public override State CreateState() => new DragTargetState<T>();
}

internal interface IDragTargetState
{
    bool IsExpectedDataType(object? data);

    bool DidEnter(DragAvatar avatar);

    void DidLeave(DragAvatar avatar);

    void DidDrop(DragAvatar avatar);

    void DidMove(DragAvatar avatar);
}

internal sealed class DragTargetState<T> : State<DragTarget<T>>, IDragTargetState
{
    private readonly List<DragAvatar> _candidateAvatars = [];
    private readonly List<DragAvatar> _rejectedAvatars = [];

    public bool IsExpectedDataType(object? data) => data is null || data is T;

    // Dart passes null for an avatar without data; a value type T has no null, so it gets the default.
    private static T? DataOf(DragAvatar avatar) => avatar.Data is T data ? data : default;

    public bool DidEnter(DragAvatar avatar)
    {
        DebugAssertions.Assert(!_candidateAvatars.Contains(avatar));
        DebugAssertions.Assert(!_rejectedAvatars.Contains(avatar));
        bool resolvedWillAccept =
            (Widget.OnWillAccept is null && Widget.OnWillAcceptWithDetails is null)
            || (Widget.OnWillAccept is not null
                && Widget.OnWillAccept(DataOf(avatar)))
            || (Widget.OnWillAcceptWithDetails is not null
                && avatar.Data is T data
                && Widget.OnWillAcceptWithDetails(
                    new DragTargetDetails<T>(data, avatar.LastOffset)));

        SetState(() =>
        {
            if (resolvedWillAccept)
            {
                _candidateAvatars.Add(avatar);
            }
            else
            {
                _rejectedAvatars.Add(avatar);
            }
        });
        return resolvedWillAccept;
    }

    public void DidLeave(DragAvatar avatar)
    {
        DebugAssertions.Assert(_candidateAvatars.Contains(avatar) || _rejectedAvatars.Contains(avatar));
        if (!Mounted)
        {
            return;
        }

        SetState(() =>
        {
            _candidateAvatars.Remove(avatar);
            _rejectedAvatars.Remove(avatar);
        });
        Widget.OnLeave?.Invoke(DataOf(avatar));
    }

    public void DidDrop(DragAvatar avatar)
    {
        DebugAssertions.Assert(_candidateAvatars.Contains(avatar));
        if (!Mounted)
        {
            return;
        }

        SetState(() => _candidateAvatars.Remove(avatar));
        if (avatar.Data is T data)
        {
            Widget.OnAccept?.Invoke(data);
            Widget.OnAcceptWithDetails?.Invoke(
                new DragTargetDetails<T>(data, avatar.LastOffset));
        }
    }

    public void DidMove(DragAvatar avatar)
    {
        if (!Mounted || avatar.Data is not T data)
        {
            return;
        }

        Widget.OnMove?.Invoke(new DragTargetDetails<T>(data, avatar.LastOffset));
    }

    public override Widget Build(BuildContext context) => new MetaData(
        metaData: this,
        behavior: Widget.HitTestBehavior,
        child: Widget.Builder(
            context,
            _candidateAvatars.Select(DataOf).ToArray(),
            _rejectedAvatars.Select(avatar => avatar.Data).ToArray()));
}

#pragma warning restore CS0618

internal abstract class DragAvatar : Drag
{
    public abstract object? Data { get; }

    /// <summary>The top-left corner of the feedback in global coordinates.</summary>
    public Offset LastOffset { get; protected set; }
}

// The lifetime of this object is a little dubious right now. Specifically, it
// lives as long as the pointer is down. Arguably it should self-immolate if the
// overlay goes away. DraggableState has some delicate logic to continue
// needing this object pointer events even after it has been disposed.
internal sealed class DragAvatar<T> : DragAvatar
{
    private readonly OverlayState _overlayState;
    private readonly T? _data;
    private readonly Axis? _axis;
    private readonly Offset _dragStartPoint;
    private readonly Widget _feedback;
    private readonly Offset _feedbackOffset;
    private readonly bool _ignoringFeedbackSemantics;
    private readonly bool _ignoringFeedbackPointer;
    private readonly int _viewId;
    private readonly Action<DragUpdateDetails>? _onDragUpdate;
    private readonly Action<Velocity, Offset, bool>? _onDragEnd;
    private readonly List<IDragTargetState> _enteredTargets = [];
    private IDragTargetState? _activeTarget;
    private Offset _position;
    private Offset _overlayOffset;
    private OverlayEntry? _entry;

    public DragAvatar(
        OverlayState overlayState,
        T? data,
        Axis? axis,
        Offset initialPosition,
        Offset dragStartPoint,
        Widget feedback,
        Offset feedbackOffset,
        bool ignoringFeedbackSemantics,
        bool ignoringFeedbackPointer,
        int viewId,
        Action<DragUpdateDetails>? onDragUpdate,
        Action<Velocity, Offset, bool>? onDragEnd)
    {
        _overlayState = overlayState;
        _data = data;
        _axis = axis;
        _position = initialPosition;
        _dragStartPoint = dragStartPoint;
        _feedback = feedback;
        _feedbackOffset = feedbackOffset;
        _ignoringFeedbackSemantics = ignoringFeedbackSemantics;
        _ignoringFeedbackPointer = ignoringFeedbackPointer;
        _viewId = viewId;
        _onDragUpdate = onDragUpdate;
        _onDragEnd = onDragEnd;
        _entry = new OverlayEntry(Build);
        _overlayState.Insert(_entry);
        UpdateDrag(initialPosition);
    }

    public override object? Data => _data;

    public override void Update(DragUpdateDetails details)
    {
        Offset oldPosition = _position;
        _position += RestrictAxis(details.Delta);
        UpdateDrag(_position);
        if (_position != oldPosition)
        {
            _onDragUpdate?.Invoke(details);
        }
    }

    public override void End(DragEndDetails details) =>
        FinishDrag(dropped: true, RestrictVelocityAxis(details.Velocity));

    public override void Cancel() => FinishDrag(dropped: false, Velocity.Zero);

    private void UpdateDrag(Offset globalPosition)
    {
        LastOffset = globalPosition - _dragStartPoint;
        if (_overlayState.Mounted)
        {
            var box = (RenderBox)_overlayState.Context.FindRenderObject()!;
            Offset overlaySpaceOffset = box.GlobalToLocal(globalPosition);
            _overlayOffset = overlaySpaceOffset - _dragStartPoint;
            _entry!.MarkNeedsBuild();
        }

        var result = new HitTestResult();
        RendererBinding.Instance.HitTestInView(result, globalPosition + _feedbackOffset, _viewId);
        List<IDragTargetState> targets = GetDragTargets(result.Path);

        bool listsMatch = targets.Count >= _enteredTargets.Count && _enteredTargets.Count > 0;
        for (int index = 0; listsMatch && index < _enteredTargets.Count; index++)
        {
            listsMatch = ReferenceEquals(targets[index], _enteredTargets[index]);
        }

        // If everything's the same, report moves, and bail early. A prefix match is only enough once a target has
        // accepted the drag: the targets below it are ignored on purpose. While nothing has accepted, every hit
        // target is entered, so a longer list means that a new (lower) one has appeared under the pointer.
        if (listsMatch && (_activeTarget is not null || targets.Count == _enteredTargets.Count))
        {
            foreach (IDragTargetState target in _enteredTargets)
            {
                target.DidMove(this);
            }

            return;
        }

        // Leave old targets.
        LeaveAllEntered();

        // Enter new targets.
        IDragTargetState? newTarget = null;
        foreach (IDragTargetState target in targets)
        {
            _enteredTargets.Add(target);
            if (target.DidEnter(this))
            {
                newTarget = target;
                break;
            }
        }

        // Report moves to the targets.
        foreach (IDragTargetState target in _enteredTargets)
        {
            target.DidMove(this);
        }

        _activeTarget = newTarget;
    }

    // Look for the RenderBoxes that corresponds to the hit target (the hit target
    // widgets build RenderMetaData boxes for us for this purpose).
    private List<IDragTargetState> GetDragTargets(IReadOnlyList<HitTestEntry> path)
    {
        var targets = new List<IDragTargetState>();
        foreach (HitTestEntry entry in path)
        {
            if (entry.Target is RenderMetaData { MetaData: IDragTargetState target }
                && target.IsExpectedDataType(Data))
            {
                targets.Add(target);
            }
        }

        return targets;
    }

    private void LeaveAllEntered()
    {
        foreach (IDragTargetState target in _enteredTargets)
        {
            target.DidLeave(this);
        }

        _enteredTargets.Clear();
    }

    private void FinishDrag(bool dropped, Velocity velocity)
    {
        bool wasAccepted = false;
        if (dropped && _activeTarget is { } activeTarget)
        {
            activeTarget.DidDrop(this);
            wasAccepted = true;
            _enteredTargets.Remove(activeTarget);
        }

        LeaveAllEntered();
        _activeTarget = null;
        _entry!.Remove();
        _entry.Dispose();
        _entry = null;
        _onDragEnd?.Invoke(velocity, LastOffset, wasAccepted);
    }

    private Widget Build(BuildContext context) => new Positioned(
        left: _overlayOffset.Dx,
        top: _overlayOffset.Dy,
        child: new ExcludeSemantics(
            excluding: _ignoringFeedbackSemantics,
            child: new IgnorePointer(ignoring: _ignoringFeedbackPointer, child: _feedback)));

    private Velocity RestrictVelocityAxis(Velocity velocity) => _axis is null
        ? velocity
        : new Velocity(RestrictAxis(velocity.PixelsPerSecond));

    private Offset RestrictAxis(Offset offset) => _axis switch
    {
        Axis.Horizontal => new Offset(offset.Dx, 0.0),
        Axis.Vertical => new Offset(0.0, offset.Dy),
        _ => offset,
    };
}
