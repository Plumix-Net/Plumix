using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/refresh_indicator.dart

public enum RefreshIndicatorStatus
{
    Drag,
    Armed,
    Snap,
    Refresh,
    Done,
    Canceled,
}

public enum RefreshIndicatorTriggerMode
{
    Anywhere,
    OnEdge,
}

internal enum RefreshIndicatorType
{
    Material,
    Adaptive,
    NoSpinner,
}

public sealed class RefreshIndicator : StatefulWidget
{
    public RefreshIndicator(
        Func<Task> onRefresh,
        Widget child,
        double displacement = 40.0,
        double edgeOffset = 0.0,
        Color? color = null,
        Color? backgroundColor = null,
        Func<ScrollNotification, bool>? notificationPredicate = null,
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
        Func<Task> onRefresh,
        Widget child,
        double displacement,
        double edgeOffset,
        Color? color,
        Color? backgroundColor,
        Func<ScrollNotification, bool>? notificationPredicate,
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
        if (indicatorType != RefreshIndicatorType.NoSpinner && (!double.IsFinite(strokeWidth) || strokeWidth <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(strokeWidth));
        }

        OnRefresh = onRefresh;
        Child = child;
        Displacement = displacement;
        EdgeOffset = edgeOffset;
        Color = color;
        BackgroundColor = backgroundColor;
        NotificationPredicate = notificationPredicate ?? DefaultScrollNotificationPredicate;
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
    public Func<Task> OnRefresh { get; }
    public Action<RefreshIndicatorStatus?>? OnStatusChange { get; }
    public Color? Color { get; }
    public Color? BackgroundColor { get; }
    public Func<ScrollNotification, bool> NotificationPredicate { get; }
    public string? SemanticsLabel { get; }
    public string? SemanticsValue { get; }
    public double StrokeWidth { get; }
    public RefreshIndicatorTriggerMode TriggerMode { get; }
    public double Elevation { get; }
    internal RefreshIndicatorType IndicatorType { get; }

    public static RefreshIndicator Adaptive(
        Func<Task> onRefresh,
        Widget child,
        double displacement = 40.0,
        double edgeOffset = 0.0,
        Color? color = null,
        Color? backgroundColor = null,
        Func<ScrollNotification, bool>? notificationPredicate = null,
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
        Func<Task> onRefresh,
        Widget child,
        Action<RefreshIndicatorStatus?>? onStatusChange = null,
        Func<ScrollNotification, bool>? notificationPredicate = null,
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

    public static bool DefaultScrollNotificationPredicate(ScrollNotification notification) => notification.Depth == 0;

    public override State CreateState() => new RefreshIndicatorState();
}

public sealed class RefreshIndicatorState : State<RefreshIndicator>
{
    private const double DragContainerExtentPercentage = 0.25;
    private const double DragSizeFactorLimit = 1.5;
    private static readonly TimeSpan SnapDuration = TimeSpan.FromMilliseconds(150);
    private static readonly TimeSpan ScaleDuration = TimeSpan.FromMilliseconds(200);

    private AnimationController? _positionController;
    private AnimationController? _scaleController;
    private Animation<double>? _positionFactor;
    private Animation<double>? _scaleFactor;
    private RefreshIndicatorStatus? _status;
    private bool? _isIndicatorAtTop;
    private double? _dragOffset;
    private TaskCompletionSource? _pendingRefresh;
    private Color _effectiveValueColor = null!;

    private RefreshIndicator CurrentWidget => (RefreshIndicator)StateWidget;

    public RefreshIndicatorStatus? Status => _status;

    public double PositionValue => _positionController?.Value ?? 0.0;

    public override void InitState()
    {
        _positionController = new AnimationController(duration: SnapDuration, vsync: this);
        _scaleController = new AnimationController(duration: ScaleDuration, vsync: this);
        _positionFactor = new DoubleTween(begin: 0.0, end: DragSizeFactorLimit).Animate(_positionController);
        _scaleFactor = new DoubleTween(begin: 1.0, end: 0.0).Animate(_scaleController);
    }

    public override void DidChangeDependencies()
    {
        SetupColor();
        base.DidChangeDependencies();
    }

    public override void DidUpdateWidget(RefreshIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var oldIndicator = (RefreshIndicator)oldWidget;
        if (oldIndicator.Color != CurrentWidget.Color)
        {
            SetupColor();
        }
    }

    public override void Dispose()
    {
        _positionController?.Dispose();
        _positionController = null;
        _scaleController?.Dispose();
        _scaleController = null;

        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        var notificationChild = new NotificationListener<ScrollNotification>(
            onNotification: HandleScrollNotification,
            child: new NotificationListener<OverscrollIndicatorNotification>(
                onNotification: HandleIndicatorNotification,
                child: CurrentWidget.Child));
        var children = new List<Widget> { notificationChild };

        if (_status is not null)
        {
            bool atTop = _isIndicatorAtTop ?? true;
            Widget transition = new AnimatedBuilder(
                animation: _positionController!,
                builder: (indicatorContext, _) => BuildIndicator(indicatorContext));
            transition = new ScaleTransition(
                scale: _scaleFactor!,
                child: transition);
            transition = new Align(
                alignment: atTop ? Alignment.TopCenter : Alignment.BottomCenter,
                child: transition);
            transition = new Padding(
                atTop
                    ? EdgeInsets.FromLTRB(0, CurrentWidget.Displacement, 0, 0)
                    : EdgeInsets.FromLTRB(0, 0, 0, CurrentWidget.Displacement),
                transition);
            transition = new SizeTransition(
                sizeFactor: _positionFactor!,
                alignment: new AlignmentDirectional(-1.0, atTop ? 1.0 : -1.0),
                child: transition);

            children.Add(new Positioned(
                left: 0,
                right: 0,
                top: atTop ? CurrentWidget.EdgeOffset : null,
                bottom: atTop ? null : CurrentWidget.EdgeOffset,
                child: transition));
        }

        return new Stack(children: children);
    }

    public Task Show(bool atTop = true)
    {
        if (_status is RefreshIndicatorStatus.Refresh or RefreshIndicatorStatus.Snap)
        {
            return _pendingRefresh?.Task ?? Task.CompletedTask;
        }

        if (_status is null)
        {
            Start(atTop ? AxisDirection.Down : AxisDirection.Up);
        }

        ShowIndicator();
        return _pendingRefresh?.Task ?? Task.CompletedTask;
    }

    private Widget BuildIndicator(BuildContext context)
    {
        var widget = CurrentWidget;
        var theme = Theme.Of(context);
        bool showIndeterminate = _status is RefreshIndicatorStatus.Refresh or RefreshIndicatorStatus.Done;

        if (widget.IndicatorType == RefreshIndicatorType.NoSpinner)
        {
            return new Container();
        }

        Color color = _effectiveValueColor;
        if (!showIndeterminate)
        {
            color = WithOpacity(color, Math.Clamp(PositionValue * DragSizeFactorLimit, 0.0, 1.0));
        }

        Widget materialIndicator = new RefreshProgressIndicator(
            value: showIndeterminate ? null : Math.Clamp(PositionValue * 0.75, 0.0, 0.75),
            valueColor: new AlwaysStoppedAnimation<Color?>(color),
            backgroundColor: widget.BackgroundColor,
            strokeWidth: widget.StrokeWidth,
            elevation: widget.Elevation,
            semanticsLabel: widget.SemanticsLabel ?? MaterialLocalizations.Of(context).RefreshIndicatorSemanticLabel,
            semanticsValue: widget.SemanticsValue);

        if (widget.IndicatorType == RefreshIndicatorType.Adaptive
            && theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS)
        {
            return new CupertinoActivityIndicator(color: widget.Color);
        }

        return materialIndicator;
    }

    private bool HandleScrollNotification(ScrollNotification notification)
    {
        if (!CurrentWidget.NotificationPredicate(notification)) return false;

        if (ShouldStart(notification))
        {
            SetStatus(RefreshIndicatorStatus.Drag);
            return false;
        }

        bool? atTopNow = notification.Metrics.AxisDirection switch
        {
            AxisDirection.Down or AxisDirection.Up => true,
            _ => (bool?)null,
        };
        if (atTopNow != _isIndicatorAtTop)
        {
            if (_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
            {
                BeginDismiss(RefreshIndicatorStatus.Canceled);
            }
            return false;
        }

        if (notification is ScrollUpdateNotification update)
        {
            if (_status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
            {
                double delta = update.ScrollDelta ?? 0.0;
                _dragOffset = notification.Metrics.AxisDirection == AxisDirection.Down
                    ? (_dragOffset ?? 0) - delta
                    : (_dragOffset ?? 0) + delta;
                CheckDragOffset(notification.Metrics.ViewportDimension);
            }

            if (_status == RefreshIndicatorStatus.Armed && !update.HasDragDetails)
            {
                ShowIndicator();
            }
        }
        else if (notification is OverscrollNotification overscroll
                 && _status is RefreshIndicatorStatus.Drag or RefreshIndicatorStatus.Armed)
        {
            _dragOffset = notification.Metrics.AxisDirection == AxisDirection.Down
                ? (_dragOffset ?? 0) - overscroll.Overscroll
                : (_dragOffset ?? 0) + overscroll.Overscroll;
            CheckDragOffset(notification.Metrics.ViewportDimension);
        }
        else if (notification is ScrollEndNotification)
        {
            if (_status == RefreshIndicatorStatus.Armed && PositionValue >= 1.0)
            {
                ShowIndicator();
            }
            else if (_status is RefreshIndicatorStatus.Armed or RefreshIndicatorStatus.Drag)
            {
                BeginDismiss(RefreshIndicatorStatus.Canceled);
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

    private bool ShouldStart(ScrollNotification notification)
    {
        bool isDragStart = notification is ScrollStartNotification { HasDragDetails: true };
        bool isAnywhereUpdate = notification is ScrollUpdateNotification { HasDragDetails: true }
                                && CurrentWidget.TriggerMode == RefreshIndicatorTriggerMode.Anywhere;
        if (!isDragStart && !isAnywhereUpdate) return false;

        var metrics = notification.Metrics;
        bool atSupportedEdge = (metrics.AxisDirection == AxisDirection.Down && metrics.ExtentBefore == 0.0)
                               || (metrics.AxisDirection == AxisDirection.Up && metrics.ExtentAfter == 0.0);
        return atSupportedEdge && _status is null && Start(metrics.AxisDirection);
    }

    private bool Start(AxisDirection direction)
    {
        if (direction is AxisDirection.Left or AxisDirection.Right) return false;
        _isIndicatorAtTop = true;
        _dragOffset = 0;
        _scaleController!.SetValue(0.0);
        _positionController!.SetValue(0.0);
        return true;
    }

    private void CheckDragOffset(double containerExtent)
    {
        if (containerExtent <= 0) return;
        double newValue = (_dragOffset ?? 0) / (containerExtent * DragContainerExtentPercentage);
        if (_status == RefreshIndicatorStatus.Armed)
        {
            newValue = Math.Max(newValue, 1.0 / DragSizeFactorLimit);
        }

        _positionController!.SetValue(Math.Clamp(newValue, 0.0, 1.0));
        if (_status == RefreshIndicatorStatus.Drag
            && ResolveValueColor().Alpha == _effectiveValueColor.Alpha)
        {
            SetStatus(RefreshIndicatorStatus.Armed);
        }
    }

    private void ShowIndicator()
    {
        _pendingRefresh = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        SetStatus(RefreshIndicatorStatus.Snap);
        EventLoop.RunAsync(() => SnapAndRefreshAsync());
    }

    private async Task SnapAndRefreshAsync()
    {
        await _positionController!
            .AnimateTo(1.0 / DragSizeFactorLimit, SnapDuration)
            .Task;
        if (!Mounted || _status != RefreshIndicatorStatus.Snap)
        {
            return;
        }

        SetStatus(RefreshIndicatorStatus.Refresh);
        try
        {
            await CurrentWidget.OnRefresh();
        }
        catch
        {
            // Flutter completes the show future and dismisses even when the refresh future fails.
        }

        _pendingRefresh?.TrySetResult();
        if (Mounted && _status == RefreshIndicatorStatus.Refresh)
        {
            await DismissAsync(RefreshIndicatorStatus.Done);
        }
    }

    private void BeginDismiss(RefreshIndicatorStatus status)
    {
        EventLoop.RunAsync(() => DismissAsync(status));
    }

    private async Task DismissAsync(RefreshIndicatorStatus status)
    {
        await Task.Yield();
        if (!Mounted)
        {
            return;
        }

        SetStatus(status);
        if (status == RefreshIndicatorStatus.Done)
        {
            await _scaleController!.AnimateTo(1.0, ScaleDuration).Task;
        }
        else
        {
            await _positionController!.AnimateTo(0.0, ScaleDuration).Task;
        }

        if (Mounted && _status == status)
        {
            ResetToIdle();
        }
    }

    private void ResetToIdle()
    {
        _status = null;
        _dragOffset = null;
        _isIndicatorAtTop = null;
        _positionController!.SetValue(0.0);
        _scaleController!.SetValue(0.0);
        _pendingRefresh = null;
        SetState(static () => { });
    }

    private void SetStatus(RefreshIndicatorStatus status)
    {
        _status = status;
        CurrentWidget.OnStatusChange?.Invoke(status);
        SetState(static () => { });
    }

    private void SetupColor()
    {
        _effectiveValueColor = CurrentWidget.Color ?? Theme.Of(Context).ColorScheme.Primary;
    }

    private Color ResolveValueColor()
    {
        if (_effectiveValueColor.Alpha == 0)
        {
            return _effectiveValueColor;
        }

        return WithOpacity(
            _effectiveValueColor,
            Math.Clamp(PositionValue * DragSizeFactorLimit, 0.0, 1.0));
    }

    // Dart: `ColorTween(begin: color.withAlpha(0), end: color.withAlpha(color.alpha))` at the drag fraction.
    private static Color WithOpacity(Color color, double opacity) =>
        Color.Lerp(color.WithAlpha(0), color.WithAlpha(color.Alpha), opacity);
}
