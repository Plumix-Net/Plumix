using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/refresh_indicator.dart

/// <summary>
/// Called when the user has dragged a <see cref="RefreshIndicator"/> far enough to trigger a refresh. The returned
/// task must complete when the refresh operation is finished.
/// </summary>
public delegate Task RefreshCallback();

/// <summary>Indicates current status of a <see cref="RefreshIndicator"/>.</summary>
public enum RefreshIndicatorStatus
{
    /// <summary>Pointer is down.</summary>
    Drag,

    /// <summary>Dragged far enough that an up event will run the onRefresh callback.</summary>
    Armed,

    /// <summary>Animating to the indicator's final "displacement".</summary>
    Snap,

    /// <summary>Running the refresh callback.</summary>
    Refresh,

    /// <summary>Animating the indicator's fade-out after refreshing.</summary>
    Done,

    /// <summary>Animating the indicator's fade-out after not arming.</summary>
    Canceled,
}

/// <summary>Used to configure how <see cref="RefreshIndicator"/> can be triggered.</summary>
public enum RefreshIndicatorTriggerMode
{
    /// <summary>
    /// The indicator can be triggered regardless of the scroll position of the scrollable when the drag starts.
    /// </summary>
    Anywhere,

    /// <summary>The indicator can only be triggered if the scrollable is at the edge when the drag starts.</summary>
    OnEdge,
}

internal enum RefreshIndicatorType
{
    Material,
    Adaptive,
    NoSpinner,
}

public class RefreshIndicator : StatefulWidget
{
    public RefreshIndicator(
        RefreshCallback onRefresh,
        Widget child,
        double displacement = 40.0,
        double edgeOffset = 0.0,
        Color? color = null,
        Color? backgroundColor = null,
        ScrollNotificationPredicate? notificationPredicate = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        double strokeWidth = RefreshProgressIndicator.DefaultStrokeWidth,
        RefreshIndicatorTriggerMode triggerMode = RefreshIndicatorTriggerMode.OnEdge,
        double elevation = 2.0,
        Key? key = null) : this(
        onRefresh,
        child,
        displacement,
        edgeOffset,
        color,
        backgroundColor,
        notificationPredicate,
        semanticsLabel,
        semanticsValue,
        strokeWidth,
        triggerMode,
        elevation,
        indicatorType: RefreshIndicatorType.Material,
        onStatusChange: null,
        key: key)
    {
    }

    private RefreshIndicator(
        RefreshCallback onRefresh,
        Widget child,
        double displacement,
        double edgeOffset,
        Color? color,
        Color? backgroundColor,
        ScrollNotificationPredicate? notificationPredicate,
        string? semanticsLabel,
        string? semanticsValue,
        double strokeWidth,
        RefreshIndicatorTriggerMode triggerMode,
        double elevation,
        RefreshIndicatorType indicatorType,
        Action<RefreshIndicatorStatus?>? onStatusChange,
        Key? key) : base(key)
    {
        ArgumentNullException.ThrowIfNull(onRefresh);
        ArgumentNullException.ThrowIfNull(child);
        if (!double.IsFinite(elevation) || elevation < 0) throw new ArgumentOutOfRangeException(nameof(elevation));

        OnRefresh = onRefresh;
        Child = child;
        Displacement = displacement;
        EdgeOffset = edgeOffset;
        Color = color;
        BackgroundColor = backgroundColor;
        NotificationPredicate = notificationPredicate ?? RawScrollbar.DefaultScrollNotificationPredicate;
        SemanticsLabel = semanticsLabel;
        SemanticsValue = semanticsValue;
        StrokeWidth = strokeWidth;
        TriggerMode = triggerMode;
        Elevation = elevation;
        IndicatorType = indicatorType;
        OnStatusChange = onStatusChange;
    }

    public Widget Child { get; }
    public double Displacement { get; }
    public double EdgeOffset { get; }
    public RefreshCallback OnRefresh { get; }
    public Action<RefreshIndicatorStatus?>? OnStatusChange { get; }
    public Color? Color { get; }
    public Color? BackgroundColor { get; }
    public ScrollNotificationPredicate NotificationPredicate { get; }
    public string? SemanticsLabel { get; }
    public string? SemanticsValue { get; }
    public double StrokeWidth { get; }
    public RefreshIndicatorTriggerMode TriggerMode { get; }
    public double Elevation { get; }
    internal RefreshIndicatorType IndicatorType { get; }

    public static RefreshIndicator Adaptive(
        RefreshCallback onRefresh,
        Widget child,
        double displacement = 40.0,
        double edgeOffset = 0.0,
        Color? color = null,
        Color? backgroundColor = null,
        ScrollNotificationPredicate? notificationPredicate = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        double strokeWidth = RefreshProgressIndicator.DefaultStrokeWidth,
        RefreshIndicatorTriggerMode triggerMode = RefreshIndicatorTriggerMode.OnEdge,
        double elevation = 2.0,
        Key? key = null) => new(
        onRefresh,
        child,
        displacement,
        edgeOffset,
        color,
        backgroundColor,
        notificationPredicate,
        semanticsLabel,
        semanticsValue,
        strokeWidth,
        triggerMode,
        elevation,
        RefreshIndicatorType.Adaptive,
        onStatusChange: null,
        key);

    public static RefreshIndicator NoSpinner(
        RefreshCallback onRefresh,
        Widget child,
        Action<RefreshIndicatorStatus?>? onStatusChange = null,
        ScrollNotificationPredicate? notificationPredicate = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        RefreshIndicatorTriggerMode triggerMode = RefreshIndicatorTriggerMode.OnEdge,
        double elevation = 2.0,
        Key? key = null) => new(
        onRefresh,
        child,
        displacement: 0,
        edgeOffset: 0,
        color: null,
        backgroundColor: null,
        notificationPredicate,
        semanticsLabel,
        semanticsValue,
        strokeWidth: 0,
        triggerMode,
        elevation,
        RefreshIndicatorType.NoSpinner,
        onStatusChange,
        key);

    public override State CreateState() => new RefreshIndicatorState();
}

/// <summary>
/// Contains the state for a <see cref="RefreshIndicator"/>. This class can be used to programmatically show the
/// refresh indicator, see the <see cref="Show"/> method.
/// </summary>
public class RefreshIndicatorState : State<RefreshIndicator>
{
    // The over-scroll distance that moves the indicator to its maximum displacement, as a percentage of the
    // scrollable's container extent.
    private const double DragContainerExtentPercentage = 0.25;

    // How much the scroll's drag gesture can overshoot the RefreshIndicator's displacement;
    // max displacement = DragSizeFactorLimit * displacement.
    private const double DragSizeFactorLimit = 1.5;

    // When the scroll ends, the duration of the refresh indicator's animation to the RefreshIndicator's
    // displacement.
    private static readonly TimeSpan IndicatorSnapDuration = TimeSpan.FromMilliseconds(150);

    // The duration of the ScaleTransition that starts when the refresh action has completed.
    private static readonly TimeSpan IndicatorScaleDuration = TimeSpan.FromMilliseconds(200);

    private static readonly Animatable<double> ThreeQuarterTween = new DoubleTween(begin: 0.0, end: 0.75);

    private static readonly Animatable<double> DragSizeFactorLimitTween =
        new DoubleTween(begin: 0.0, end: DragSizeFactorLimit);

    private static readonly Animatable<double> OneToZeroTween = new DoubleTween(begin: 1.0, end: 0.0);

    private AnimationController _positionController = null!;
    private AnimationController _scaleController = null!;
    private Animation<double> _positionFactor = null!;
    private Animation<double> _scaleFactor = null!;
    private Animation<double> _value = null!;
    private Animation<Color?> _valueColor = null!;

    private RefreshIndicatorStatus? _status;
    private Task _pendingRefreshFuture = null!;
    private bool? _isIndicatorAtTop;
    private double? _dragOffset;

    internal RefreshIndicatorStatus? Status => _status;

    internal double PositionValue => _positionController.Value;

    public override void InitState()
    {
        base.InitState();
        _positionController = new AnimationController(vsync: this);
        _positionFactor = _positionController.Drive(DragSizeFactorLimitTween);

        // The "value" of the circular progress indicator during a drag.
        _value = _positionController.Drive(ThreeQuarterTween);

        _scaleController = new AnimationController(vsync: this);
        _scaleFactor = _scaleController.Drive(OneToZeroTween);
    }

    public override void DidChangeDependencies()
    {
        SetupColorTween();
        base.DidChangeDependencies();
    }

    public override void DidUpdateWidget(RefreshIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (oldWidget.Color != Widget.Color)
        {
            SetupColorTween();
        }
    }

    public override void Dispose()
    {
        _positionController.Dispose();
        _scaleController.Dispose();
        base.Dispose();
    }

    private void SetupColorTween()
    {
        // Reset the current value color.
        Color color = Widget.Color ?? Theme.Of(Context).ColorScheme.Primary;
        if (color.Alpha == 0x00)
        {
            // Set an always stopped animation instead of a driven tween.
            _valueColor = new AlwaysStoppedAnimation<Color?>(color);
        }
        else
        {
            // Respect the alpha of the given color.
            _valueColor = _positionController.Drive(
                new ColorTween(
                    begin: color.WithAlpha(0),
                    end: color.WithAlpha(color.Alpha))
                    .Chain(new CurveTween(curve: new Interval(0.0, 1.0 / DragSizeFactorLimit))));
        }
    }

    private bool ShouldStart(ScrollNotification notification)
    {
        // If the notification.dragDetails is null, this scroll is not triggered by
        // user dragging. It may be a result of ScrollController.jumpTo or ballistic scroll.
        // In this case, we don't want to trigger the refresh indicator.
        return (notification is ScrollStartNotification { HasDragDetails: true }
                || (notification is ScrollUpdateNotification { HasDragDetails: true }
                    && Widget.TriggerMode == RefreshIndicatorTriggerMode.Anywhere))
               && ((notification.Metrics.AxisDirection == AxisDirection.Up
                    && notification.Metrics.ExtentAfter == 0.0)
                   || (notification.Metrics.AxisDirection == AxisDirection.Down
                       && notification.Metrics.ExtentBefore == 0.0))
               && _status is null
               && Start(notification.Metrics.AxisDirection);
    }

    private bool HandleScrollNotification(ScrollNotification notification)
    {
        if (!Widget.NotificationPredicate(notification))
        {
            return false;
        }

        if (ShouldStart(notification))
        {
            SetState(() =>
            {
                _status = RefreshIndicatorStatus.Drag;
                Widget.OnStatusChange?.Invoke(_status);
            });
            return false;
        }

        bool? indicatorAtTopNow = notification.Metrics.AxisDirection switch
        {
            AxisDirection.Down or AxisDirection.Up => true,
            _ => null,
        };
        if (indicatorAtTopNow != _isIndicatorAtTop)
        {
            if (_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
            {
                Dismiss(RefreshIndicatorStatus.Canceled);
            }
        }
        else if (notification is ScrollUpdateNotification update)
        {
            if (_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
            {
                if (notification.Metrics.AxisDirection == AxisDirection.Down)
                {
                    _dragOffset -= update.ScrollDelta!.Value;
                }
                else if (notification.Metrics.AxisDirection == AxisDirection.Up)
                {
                    _dragOffset += update.ScrollDelta!.Value;
                }

                CheckDragOffset(notification.Metrics.ViewportDimension, isDrag: update.HasDragDetails);
            }

            if (_status == RefreshIndicatorStatus.Armed && !update.HasDragDetails)
            {
                // On iOS start the refresh when the Scrollable bounces back from the
                // overscroll (ScrollNotification indicating this don't have dragDetails
                // because the scroll activity is not directly triggered by a drag).
                ShowIndicator();
            }
        }
        else if (notification is OverscrollNotification overscroll)
        {
            if (_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
            {
                if (notification.Metrics.AxisDirection == AxisDirection.Down)
                {
                    _dragOffset -= overscroll.Overscroll;
                }
                else if (notification.Metrics.AxisDirection == AxisDirection.Up)
                {
                    _dragOffset += overscroll.Overscroll;
                }

                CheckDragOffset(
                    notification.Metrics.ViewportDimension,
                    isDrag: overscroll.DragDetails is not null);
            }
        }
        else if (notification is ScrollEndNotification)
        {
            switch (_status)
            {
                case RefreshIndicatorStatus.Armed:
                    ShowIndicator();
                    break;
                case RefreshIndicatorStatus.Drag:
                    Dismiss(RefreshIndicatorStatus.Canceled);
                    break;
            }
        }

        return false;
    }

    private bool HandleIndicatorNotification(OverscrollIndicatorNotification notification)
    {
        if (notification.Depth != 0 || !notification.Leading)
        {
            return false;
        }

        if (_status == RefreshIndicatorStatus.Drag)
        {
            notification.DisallowIndicator();
            return true;
        }

        return false;
    }

    private bool Start(AxisDirection direction)
    {
        DebugAssertions.Assert(_status is null);
        DebugAssertions.Assert(_isIndicatorAtTop is null);
        DebugAssertions.Assert(_dragOffset is null);
        switch (direction)
        {
            case AxisDirection.Down:
            case AxisDirection.Up:
                _isIndicatorAtTop = true;
                break;
            case AxisDirection.Left:
            case AxisDirection.Right:
                _isIndicatorAtTop = null;
                // we do not support horizontal scroll views.
                return false;
        }

        _dragOffset = 0.0;
        _scaleController.SetValue(0.0);
        _positionController.SetValue(0.0);
        return true;
    }

    private void CheckDragOffset(double containerExtent, bool isDrag)
    {
        DebugAssertions.Assert(_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed);
        double newValue = _dragOffset!.Value / (containerExtent * DragContainerExtentPercentage);
        if (_status == RefreshIndicatorStatus.Armed && !isDrag)
        {
            newValue = Math.Max(newValue, 1.0 / DragSizeFactorLimit);
        }

        // This triggers various rebuilds.
        _positionController.SetValue(BoxConstraints.ClampDouble(newValue, 0.0, 1.0));
        bool isAtArmedThreshold = newValue >= 1.0 / DragSizeFactorLimit;
        if (_status == RefreshIndicatorStatus.Drag && isAtArmedThreshold)
        {
            _status = RefreshIndicatorStatus.Armed;
            Widget.OnStatusChange?.Invoke(_status);
        }
        else if (_status == RefreshIndicatorStatus.Armed && !isAtArmedThreshold)
        {
            _status = RefreshIndicatorStatus.Drag;
            Widget.OnStatusChange?.Invoke(_status);
        }
    }

    // Stop showing the refresh indicator.
    private void Dismiss(RefreshIndicatorStatus newMode) => EventLoop.RunAsync(async () =>
    {
        await Task.Yield();
        // This can only be called from ShowIndicator() when refreshing and
        // HandleScrollNotification in response to a ScrollEndNotification or
        // direction change.
        DebugAssertions.Assert(newMode is RefreshIndicatorStatus.Canceled or RefreshIndicatorStatus.Done);
        SetState(() =>
        {
            _status = newMode;
            Widget.OnStatusChange?.Invoke(_status);
        });
        switch (_status)
        {
            case RefreshIndicatorStatus.Done:
                await _scaleController.AnimateTo(1.0, duration: IndicatorScaleDuration);
                break;
            case RefreshIndicatorStatus.Canceled:
                await _positionController.AnimateTo(0.0, duration: IndicatorScaleDuration);
                break;
            default:
                DebugAssertions.Assert(false);
                break;
        }

        if (Mounted && _status == newMode)
        {
            _dragOffset = null;
            _isIndicatorAtTop = null;
            SetState(() => _status = null);
        }
    });

    // Dart's `_show`.
    private void ShowIndicator()
    {
        DebugAssertions.Assert(_status != RefreshIndicatorStatus.Refresh);
        DebugAssertions.Assert(_status != RefreshIndicatorStatus.Snap);
        var completer = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingRefreshFuture = completer.Task;
        _status = RefreshIndicatorStatus.Snap;
        Widget.OnStatusChange?.Invoke(_status);
        _positionController
            .AnimateTo(1.0 / DragSizeFactorLimit, duration: IndicatorSnapDuration)
            .WhenComplete(() =>
            {
                if (Mounted && _status == RefreshIndicatorStatus.Snap)
                {
                    // Show the indeterminate progress indicator.
                    SetState(() => _status = RefreshIndicatorStatus.Refresh);
                    EventLoop.RunAsync(() => RunRefresh(completer));
                }
            });
    }

    // Dart's `widget.onRefresh().whenComplete(...)`: an error of the refresh still ends the indicator and is then
    // reported as unhandled.
    private async Task RunRefresh(TaskCompletionSource completer)
    {
        Task refreshResult = Widget.OnRefresh();
        try
        {
            await refreshResult;
        }
        finally
        {
            if (Mounted && _status == RefreshIndicatorStatus.Refresh)
            {
                completer.SetResult();
                Dismiss(RefreshIndicatorStatus.Done);
            }
        }
    }

    /// <summary>
    /// Show the refresh indicator and run the refresh callback as if it had been started interactively. If this
    /// method is called while the refresh callback is running, it quietly does nothing.
    /// </summary>
    /// <returns>A task that completes when the refresh callback's task completes.</returns>
    public Task Show(bool atTop = true)
    {
        if (_status is not (RefreshIndicatorStatus.Refresh or RefreshIndicatorStatus.Snap))
        {
            if (_status is null)
            {
                Start(atTop ? AxisDirection.Down : AxisDirection.Up);
            }

            ShowIndicator();
        }

        return _pendingRefreshFuture;
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        Widget child = new NotificationListener<ScrollNotification>(
            onNotification: HandleScrollNotification,
            child: new NotificationListener<OverscrollIndicatorNotification>(
                onNotification: HandleIndicatorNotification,
                child: Widget.Child));
        DebugAssertions.Assert(_status is null == _dragOffset is null);
        DebugAssertions.Assert(_status is null == _isIndicatorAtTop is null);

        bool showIndeterminateIndicator = _status is RefreshIndicatorStatus.Refresh or RefreshIndicatorStatus.Done;

        var children = new List<Widget> { child };
        if (_status is not null)
        {
            bool atTop = _isIndicatorAtTop!.Value;
            children.Add(new Positioned(
                top: atTop ? Widget.EdgeOffset : null,
                bottom: !atTop ? Widget.EdgeOffset : null,
                left: 0.0,
                right: 0.0,
                child: new SizeTransition(
                    alignment: new AlignmentDirectional(-1.0, atTop ? 1.0 : -1.0),
                    sizeFactor: _positionFactor, // This is what brings it down.
                    child: new Padding(
                        atTop
                            ? EdgeInsets.Only(top: Widget.Displacement)
                            : EdgeInsets.Only(bottom: Widget.Displacement),
                        new Align(
                            alignment: atTop ? Alignment.TopCenter : Alignment.BottomCenter,
                            child: new ScaleTransition(
                                scale: _scaleFactor,
                                child: new AnimatedBuilder(
                                    animation: _positionController,
                                    builder: (indicatorContext, _) =>
                                        BuildIndicator(indicatorContext, showIndeterminateIndicator))))))));
        }

        return new Stack(children: children);
    }

    // The body of the AnimatedBuilder's builder.
    private Widget BuildIndicator(BuildContext context, bool showIndeterminateIndicator)
    {
        Widget materialIndicator = new RefreshProgressIndicator(
            semanticsLabel: Widget.SemanticsLabel ?? MaterialLocalizations.Of(context).RefreshIndicatorSemanticLabel,
            semanticsValue: Widget.SemanticsValue,
            value: showIndeterminateIndicator ? null : _value.Value,
            valueColor: _valueColor,
            backgroundColor: Widget.BackgroundColor,
            strokeWidth: Widget.StrokeWidth,
            elevation: Widget.Elevation);

        Widget cupertinoIndicator = new CupertinoActivityIndicator(color: Widget.Color);

        return Widget.IndicatorType switch
        {
            RefreshIndicatorType.Material => materialIndicator,
            RefreshIndicatorType.Adaptive => Theme.Of(context).Platform switch
            {
                TargetPlatform.IOS or TargetPlatform.MacOS => cupertinoIndicator,
                _ => materialIndicator,
            },
            _ => new Container(),
        };
    }
}
