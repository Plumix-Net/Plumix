using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/dismissible.dart

public delegate void DismissDirectionCallback(DismissDirection direction);

public delegate Task<bool?> ConfirmDismissCallback(DismissDirection direction);

public delegate void DismissUpdateCallback(DismissUpdateDetails details);

public enum DismissDirection
{
    Vertical,
    Horizontal,
    EndToStart,
    StartToEnd,
    Up,
    Down,
    None,
}

public sealed class DismissUpdateDetails
{
    public DismissUpdateDetails(
        DismissDirection direction = DismissDirection.Horizontal,
        bool reached = false,
        bool previousReached = false,
        double progress = 0.0)
    {
        Direction = direction;
        Reached = reached;
        PreviousReached = previousReached;
        Progress = progress;
    }

    public DismissDirection Direction { get; }

    public bool Reached { get; }

    public bool PreviousReached { get; }

    public double Progress { get; }
}

public sealed class Dismissible : StatefulWidget
{
    public Dismissible(
        Key key,
        Widget child,
        Widget? background = null,
        Widget? secondaryBackground = null,
        ConfirmDismissCallback? confirmDismiss = null,
        Action? onResize = null,
        DismissUpdateCallback? onUpdate = null,
        DismissDirectionCallback? onDismissed = null,
        DismissDirection direction = DismissDirection.Horizontal,
        IReadOnlyDictionary<DismissDirection, double>? dismissThresholds = null,
        TimeSpan? movementDuration = null,
        double crossAxisEndOffset = 0.0,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        HitTestBehavior behavior = HitTestBehavior.Opaque) : this(
            key: key,
            child: child,
            resizeDuration: DefaultResizeDuration,
            background: background,
            secondaryBackground: secondaryBackground,
            confirmDismiss: confirmDismiss,
            onResize: onResize,
            onUpdate: onUpdate,
            onDismissed: onDismissed,
            direction: direction,
            dismissThresholds: dismissThresholds,
            movementDuration: movementDuration,
            crossAxisEndOffset: crossAxisEndOffset,
            dragStartBehavior: dragStartBehavior,
            behavior: behavior)
    {
    }

    public Dismissible(
        Key key,
        Widget child,
        TimeSpan? resizeDuration,
        Widget? background = null,
        Widget? secondaryBackground = null,
        ConfirmDismissCallback? confirmDismiss = null,
        Action? onResize = null,
        DismissUpdateCallback? onUpdate = null,
        DismissDirectionCallback? onDismissed = null,
        DismissDirection direction = DismissDirection.Horizontal,
        IReadOnlyDictionary<DismissDirection, double>? dismissThresholds = null,
        TimeSpan? movementDuration = null,
        double crossAxisEndOffset = 0.0,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        HitTestBehavior behavior = HitTestBehavior.Opaque) : base(
            key ?? throw new ArgumentNullException(nameof(key)))
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        DebugAssertions.Assert(secondaryBackground is null || background is not null);

        Background = background;
        SecondaryBackground = secondaryBackground;
        ConfirmDismiss = confirmDismiss;
        OnResize = onResize;
        OnUpdate = onUpdate;
        OnDismissed = onDismissed;
        Direction = direction;
        ResizeDuration = resizeDuration;
        DismissThresholds = dismissThresholds ?? new Dictionary<DismissDirection, double>();
        MovementDuration = movementDuration ?? DefaultMovementDuration;
        CrossAxisEndOffset = crossAxisEndOffset;
        DragStartBehavior = dragStartBehavior;
        Behavior = behavior;
    }

    internal static TimeSpan DefaultResizeDuration { get; } = TimeSpan.FromMilliseconds(300);

    internal static TimeSpan DefaultMovementDuration { get; } = TimeSpan.FromMilliseconds(200);

    public Widget Child { get; }

    public Widget? Background { get; }

    public Widget? SecondaryBackground { get; }

    public ConfirmDismissCallback? ConfirmDismiss { get; }

    public Action? OnResize { get; }

    public DismissUpdateCallback? OnUpdate { get; }

    public DismissDirectionCallback? OnDismissed { get; }

    public DismissDirection Direction { get; }

    public TimeSpan? ResizeDuration { get; }

    public IReadOnlyDictionary<DismissDirection, double> DismissThresholds { get; }

    public TimeSpan MovementDuration { get; }

    public double CrossAxisEndOffset { get; }

    public DragStartBehavior DragStartBehavior { get; }

    public HitTestBehavior Behavior { get; }

    public override State CreateState() => new DismissibleState();

    private sealed class DismissibleState : AutomaticKeepAliveClientMixin<Dismissible>
    {
        private const double MinFlingVelocity = 700.0;
        private const double MinFlingVelocityDelta = 400.0;
        private const double FlingVelocityScale = 1.0 / 300.0;
        private const double DefaultDismissThreshold = 0.4;

        private static readonly Curve ResizeTimeCurve = new Interval(0.4, 1.0, curve: Curves.Ease);

        private readonly LabeledGlobalKey<State> _contentKey = new(null);
        private AnimationController _moveController = null!;
        private Animation<Offset> _moveAnimation = null!;
        private AnimationController? _resizeController;
        private Animation<double>? _resizeAnimation;
        private double _dragExtent;
        private bool _confirming;
        private bool _dragUnderway;
        private Size? _sizePriorToCollapse;
        private bool _dismissThresholdReached;

        protected override bool WantKeepAlive =>
            _moveController.IsAnimating || (_resizeController?.IsAnimating ?? false);

        private bool DirectionIsXAxis => Widget.Direction is DismissDirection.Horizontal
            or DismissDirection.EndToStart
            or DismissDirection.StartToEnd;

        private DismissDirection CurrentDismissDirection => ExtentToDirection(_dragExtent);

        private double DismissThreshold =>
            Widget.DismissThresholds.TryGetValue(CurrentDismissDirection, out double threshold)
                ? threshold
                : DefaultDismissThreshold;

        private double OverallDragAxisExtent
        {
            get
            {
                Size size = Context.Size!.Value;
                return DirectionIsXAxis ? size.Width : size.Height;
            }
        }

        public override void InitState()
        {
            _moveController = new AnimationController(duration: Widget.MovementDuration, vsync: this);
            base.InitState();
            _moveController.AddStatusListener(HandleDismissStatusChanged);
            _moveController.AddListener(HandleDismissUpdateValueChanged);
            UpdateMoveAnimation();
        }

        public override void Dispose()
        {
            _moveController.Dispose();
            _resizeController?.Dispose();
            base.Dispose();
        }

        private DismissDirection ExtentToDirection(double extent)
        {
            if (extent == 0.0)
            {
                return DismissDirection.None;
            }

            if (DirectionIsXAxis)
            {
                return Directionality.Of(Context) switch
                {
                    TextDirection.Rtl when extent < 0 => DismissDirection.StartToEnd,
                    TextDirection.Ltr when extent > 0 => DismissDirection.StartToEnd,
                    _ => DismissDirection.EndToStart,
                };
            }

            return extent > 0 ? DismissDirection.Down : DismissDirection.Up;
        }

        private void HandleDragStart(DragStartDetails details)
        {
            if (_confirming)
            {
                return;
            }

            _dragUnderway = true;
            if (_moveController.IsAnimating)
            {
                _dragExtent = _moveController.Value * OverallDragAxisExtent * Math.Sign(_dragExtent);
                _moveController.Stop();
            }
            else
            {
                _dragExtent = 0.0;
                _moveController.SetValue(0.0);
            }

            SetState(UpdateMoveAnimation);
        }

        private void HandleDragUpdate(DragUpdateDetails details)
        {
            if (!_dragUnderway || _moveController.IsAnimating)
            {
                return;
            }

            double delta = details.PrimaryDelta!.Value;
            double oldDragExtent = _dragExtent;
            bool canMove = Widget.Direction switch
            {
                DismissDirection.Horizontal or DismissDirection.Vertical => true,
                DismissDirection.Up => _dragExtent + delta < 0,
                DismissDirection.Down => _dragExtent + delta > 0,
                DismissDirection.EndToStart => Directionality.Of(Context) == TextDirection.Rtl
                    ? _dragExtent + delta > 0
                    : _dragExtent + delta < 0,
                DismissDirection.StartToEnd => Directionality.Of(Context) == TextDirection.Rtl
                    ? _dragExtent + delta < 0
                    : _dragExtent + delta > 0,
                _ => false,
            };
            if (canMove)
            {
                _dragExtent += delta;
            }
            else if (Widget.Direction == DismissDirection.None)
            {
                _dragExtent = 0;
            }

            if (Math.Sign(oldDragExtent) != Math.Sign(_dragExtent))
            {
                SetState(UpdateMoveAnimation);
            }

            if (!_moveController.IsAnimating)
            {
                _moveController.SetValue(Math.Abs(_dragExtent) / OverallDragAxisExtent);
            }
        }

        private void HandleDismissUpdateValueChanged()
        {
            if (Widget.OnUpdate is null)
            {
                return;
            }

            bool oldDismissThresholdReached = _dismissThresholdReached;
            _dismissThresholdReached = _moveController.Value > DismissThreshold;
            Widget.OnUpdate(new DismissUpdateDetails(
                direction: CurrentDismissDirection,
                reached: _dismissThresholdReached,
                previousReached: oldDismissThresholdReached,
                progress: _moveController.Value));
        }

        private void UpdateMoveAnimation()
        {
            double end = Math.Sign(_dragExtent);
            _moveAnimation = _moveController.Drive(new Tween<Offset>(
                begin: Offset.Zero,
                end: DirectionIsXAxis
                    ? new Offset(end, Widget.CrossAxisEndOffset)
                    : new Offset(Widget.CrossAxisEndOffset, end)));
        }

        private FlingGestureKind DescribeFlingGesture(Velocity velocity)
        {
            if (_dragExtent == 0.0)
            {
                // If it was a fling, then it was a fling that was let loose at the exact
                // middle of the range (i.e. when there's no displacement). In that case,
                // we assume that the user meant to fling it back to the center, as
                // opposed to having wanted to drag it out one way, then fling it past the
                // center and into and out the other side.
                return FlingGestureKind.None;
            }

            double vx = velocity.PixelsPerSecond.Dx;
            double vy = velocity.PixelsPerSecond.Dy;
            DismissDirection flingDirection;

            // Verify that the fling is in the generally right direction and fast enough.
            if (DirectionIsXAxis)
            {
                if (Math.Abs(vx) - Math.Abs(vy) < MinFlingVelocityDelta || Math.Abs(vx) < MinFlingVelocity)
                {
                    return FlingGestureKind.None;
                }

                DebugAssertions.Assert(vx != 0.0);
                flingDirection = ExtentToDirection(vx);
            }
            else
            {
                if (Math.Abs(vy) - Math.Abs(vx) < MinFlingVelocityDelta || Math.Abs(vy) < MinFlingVelocity)
                {
                    return FlingGestureKind.None;
                }

                DebugAssertions.Assert(vy != 0.0);
                flingDirection = ExtentToDirection(vy);
            }

            return flingDirection == CurrentDismissDirection ? FlingGestureKind.Forward : FlingGestureKind.Reverse;
        }

        private void HandleDragEnd(DragEndDetails details)
        {
            if (!_dragUnderway || _moveController.IsAnimating)
            {
                return;
            }

            _dragUnderway = false;
            if (_moveController.IsCompleted)
            {
                EventLoop.RunAsync(HandleMoveCompletedAsync);
                return;
            }

            double flingVelocity = DirectionIsXAxis
                ? details.Velocity.PixelsPerSecond.Dx
                : details.Velocity.PixelsPerSecond.Dy;
            switch (DescribeFlingGesture(details.Velocity))
            {
                case FlingGestureKind.Forward:
                    DebugAssertions.Assert(_dragExtent != 0.0);
                    DebugAssertions.Assert(!_moveController.IsDismissed);
                    if (DismissThreshold >= 1.0)
                    {
                        _moveController.Reverse();
                        break;
                    }

                    _dragExtent = Math.Sign(flingVelocity);
                    _moveController.Fling(velocity: Math.Abs(flingVelocity) * FlingVelocityScale);
                    break;
                case FlingGestureKind.Reverse:
                    DebugAssertions.Assert(_dragExtent != 0.0);
                    DebugAssertions.Assert(!_moveController.IsDismissed);
                    _dragExtent = Math.Sign(flingVelocity);
                    _moveController.Fling(velocity: -Math.Abs(flingVelocity) * FlingVelocityScale);
                    break;
                case FlingGestureKind.None:
                    if (!_moveController.IsDismissed)
                    {
                        // We already know it's not completed, we check that above.
                        if (_moveController.Value > DismissThreshold)
                        {
                            _moveController.Forward();
                        }
                        else
                        {
                            _moveController.Reverse();
                        }
                    }

                    break;
            }
        }

        private void HandleDismissStatusChanged(AnimationStatus status) => EventLoop.RunAsync(async () =>
        {
            if (status.IsCompleted() && !_dragUnderway)
            {
                await HandleMoveCompletedAsync();
            }

            if (Mounted)
            {
                UpdateKeepAlive();
            }
        });

        private async Task HandleMoveCompletedAsync()
        {
            if (DismissThreshold >= 1.0)
            {
                _moveController.Reverse();
                return;
            }

            bool result = await ConfirmStartResizeAnimationAsync();
            if (Mounted)
            {
                if (result)
                {
                    StartResizeAnimation();
                }
                else
                {
                    _moveController.Reverse();
                }
            }
        }

        private async Task<bool> ConfirmStartResizeAnimationAsync()
        {
            if (Widget.ConfirmDismiss is null)
            {
                return true;
            }

            _confirming = true;
            DismissDirection direction = CurrentDismissDirection;
            try
            {
                return await Widget.ConfirmDismiss(direction) ?? false;
            }
            finally
            {
                _confirming = false;
            }
        }

        private void StartResizeAnimation()
        {
            DebugAssertions.Assert(_moveController.IsCompleted);
            DebugAssertions.Assert(_resizeController is null);
            DebugAssertions.Assert(_sizePriorToCollapse is null);
            if (Widget.ResizeDuration is null)
            {
                Widget.OnDismissed?.Invoke(CurrentDismissDirection);
                return;
            }

            _resizeController = new AnimationController(duration: Widget.ResizeDuration, vsync: this);
            _resizeController.AddListener(HandleResizeProgressChanged);
            _resizeController.AddStatusListener(_ => UpdateKeepAlive());
            _resizeController.Forward();
            SetState(() =>
            {
                _sizePriorToCollapse = Context.Size;
                _resizeAnimation = _resizeController
                    .Drive(new CurveTween(curve: ResizeTimeCurve))
                    .Drive(new Tween<double>(begin: 1.0, end: 0.0));
            });
        }

        private void HandleResizeProgressChanged()
        {
            if (_resizeController!.IsCompleted)
            {
                Widget.OnDismissed?.Invoke(CurrentDismissDirection);
            }
            else
            {
                Widget.OnResize?.Invoke();
            }
        }

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(!DirectionIsXAxis || WidgetsDebug.DebugCheckHasDirectionality(context));

            Widget? background = Widget.Background;
            if (Widget.SecondaryBackground is not null
                && CurrentDismissDirection is DismissDirection.EndToStart or DismissDirection.Up)
            {
                background = Widget.SecondaryBackground;
            }

            if (_resizeAnimation is not null)
            {
                // We've been dragged aside, and are now resizing.
                if (Constants.KDebugMode && _resizeAnimation.Status != AnimationStatus.Forward)
                {
                    DebugAssertions.Assert(_resizeAnimation.IsCompleted);
                    throw new FlutterError(
                    [
                        new ErrorSummary("A dismissed Dismissible widget is still part of the tree."),
                        new ErrorHint(
                            "Make sure to implement the onDismissed handler and to immediately remove the Dismissible "
                            + "widget from the application once that handler has fired."),
                    ]);
                }

                return new SizeTransition(
                    sizeFactor: _resizeAnimation,
                    axis: DirectionIsXAxis ? Axis.Vertical : Axis.Horizontal,
                    child: new SizedBox(
                        width: _sizePriorToCollapse!.Value.Width,
                        height: _sizePriorToCollapse.Value.Height,
                        child: background));
            }

            Widget content = new SlideTransition(
                position: _moveAnimation,
                child: new KeyedSubtree(key: _contentKey, child: Widget.Child));

            if (background is not null)
            {
                Widget child = content;
                content = new Stack(children:
                [
                    .. _moveAnimation.IsDismissed
                        ? (Widget[])[]
                        : [
                            Positioned.Fill(child: new ClipRect(
                                clipper: new DismissibleClipper(
                                    axis: DirectionIsXAxis ? Axis.Horizontal : Axis.Vertical,
                                    moveAnimation: _moveAnimation),
                                child: background)),
                        ],
                    child,
                ]);
            }

            // If the DismissDirection is none, we do not add drag gestures because the content
            // cannot be dragged.
            if (Widget.Direction == DismissDirection.None)
            {
                return content;
            }

            // We are not resizing but we may be being dragging in widget.direction.
            return new GestureDetector(
                onHorizontalDragStart: DirectionIsXAxis ? HandleDragStart : null,
                onHorizontalDragUpdate: DirectionIsXAxis ? HandleDragUpdate : null,
                onHorizontalDragEnd: DirectionIsXAxis ? HandleDragEnd : null,
                onVerticalDragStart: DirectionIsXAxis ? null : HandleDragStart,
                onVerticalDragUpdate: DirectionIsXAxis ? null : HandleDragUpdate,
                onVerticalDragEnd: DirectionIsXAxis ? null : HandleDragEnd,
                behavior: Widget.Behavior,
                dragStartBehavior: Widget.DragStartBehavior,
                child: content);
        }
    }

    private sealed class DismissibleClipper : CustomClipper<Rect>
    {
        public DismissibleClipper(Axis axis, Animation<Offset> moveAnimation) : base(moveAnimation)
        {
            Axis = axis;
            MoveAnimation = moveAnimation;
        }

        public Axis Axis { get; }

        public Animation<Offset> MoveAnimation { get; }

        public override Rect GetClip(Size size)
        {
            if (Axis == Axis.Horizontal)
            {
                double offset = MoveAnimation.Value.Dx * size.Width;
                return offset < 0.0
                    ? Rect.FromLTWH(size.Width + offset, 0.0, -offset, size.Height)
                    : Rect.FromLTWH(0.0, 0.0, offset, size.Height);
            }

            double verticalOffset = MoveAnimation.Value.Dy * size.Height;
            return verticalOffset < 0.0
                ? Rect.FromLTWH(0.0, size.Height + verticalOffset, size.Width, -verticalOffset)
                : Rect.FromLTWH(0.0, 0.0, size.Width, verticalOffset);
        }

        public override Rect GetApproximateClipRect(Size size) => GetClip(size);

        public override bool ShouldReclip(CustomClipper<Rect> oldClipper)
        {
            return oldClipper is not DismissibleClipper oldDismissibleClipper
                   || oldDismissibleClipper.Axis != Axis
                   || oldDismissibleClipper.MoveAnimation.Value != MoveAnimation.Value;
        }
    }

    private enum FlingGestureKind
    {
        None,
        Forward,
        Reverse,
    }
}
