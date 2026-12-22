using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity sources:
// - flutter/packages/flutter/lib/src/widgets/overscroll_indicator.dart
// - flutter/packages/flutter/lib/src/widgets/stretch_effect.dart

public sealed class OverscrollIndicatorNotification : Notification, IViewportNotification
{
    public OverscrollIndicatorNotification(bool leading)
    {
        Leading = leading;
    }

    public bool Leading { get; }

    public int Depth { get; private set; }

    public double PaintOffset { get; set; }

    public bool Accepted { get; private set; } = true;

    public void DisallowIndicator()
    {
        Accepted = false;
    }

    protected override void DebugFillDescription(List<string> description)
    {
        base.DebugFillDescription(description);
        description.Add(Depth == 0 ? "depth: 0 (local)" : $"depth: {Depth} (remote)");
        description.Add(Leading ? "side: leading edge" : "side: trailing edge");
    }

    void IViewportNotification.IncrementDepth()
    {
        Depth += 1;
    }
}

public sealed class StretchEffect : StatelessWidget
{
    public StretchEffect(
        Axis axis,
        Widget child,
        double stretchStrength = 0.0,
        Key? key = null) : base(key)
    {
        if (!double.IsFinite(stretchStrength) || stretchStrength is < -1.0 or > 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(stretchStrength),
                "stretchStrength must be between -1.0 and 1.0.");
        }

        Axis = axis;
        Child = child ?? throw new ArgumentNullException(nameof(child));
        StretchStrength = stretchStrength;
    }

    public double StretchStrength { get; }

    public Axis Axis { get; }

    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        TextDirection direction = Directionality.Of(context);
        bool isForward = StretchStrength > 0.0;
        Alignment alignment;
        if (Axis == Axis.Vertical)
        {
            alignment = isForward ? Alignment.TopCenter : Alignment.BottomCenter;
        }
        else
        {
            alignment = direction == TextDirection.Rtl
                ? isForward
                    ? Alignment.CenterRight
                    : Alignment.CenterLeft
                : isForward
                    ? Alignment.CenterLeft
                    : Alignment.CenterRight;
        }

        double x = Axis == Axis.Horizontal ? 1.0 + Math.Abs(StretchStrength) : 1.0;
        double y = Axis == Axis.Vertical ? 1.0 + Math.Abs(StretchStrength) : 1.0;
        return new Transform(
            transform: Matrix4.Diagonal3Values(x, y, 1.0),
            alignment: alignment,
            filterQuality: StretchStrength == 0.0 ? null : FilterQuality.Medium,
            child: Child);
    }
}

public sealed class GlowingOverscrollIndicator : StatefulWidget
{
    public GlowingOverscrollIndicator(
        AxisDirection axisDirection,
        Color color,
        Widget? child = null,
        bool showLeading = true,
        bool showTrailing = true,
        ScrollNotificationPredicate? notificationPredicate = null,
        Key? key = null) : base(key)
    {
        AxisDirection = axisDirection;
        Color = color;
        Child = child;
        ShowLeading = showLeading;
        ShowTrailing = showTrailing;
        NotificationPredicate =
            notificationPredicate ?? RawScrollbar.DefaultScrollNotificationPredicate;
    }

    public bool ShowLeading { get; }

    public bool ShowTrailing { get; }

    public AxisDirection AxisDirection { get; }

    public Axis Axis => ScrollDirectionUtils.AxisDirectionToAxis(AxisDirection);

    public Color Color { get; }

    public ScrollNotificationPredicate NotificationPredicate { get; }

    public Widget? Child { get; }

    public override State CreateState() => new GlowingOverscrollIndicatorState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<AxisDirection>("axisDirection", AxisDirection));
        string showDescription = (ShowLeading, ShowTrailing) switch
        {
            (true, true) => "both sides",
            (true, false) => "leading side only",
            (false, true) => "trailing side only",
            (false, false) => "neither side (!)",
        };
        properties.Add(new MessageProperty("show", showDescription));
        properties.Add(new ColorProperty("color", Color, showName: false));
    }
}

internal sealed class GlowingOverscrollIndicatorState : State<GlowingOverscrollIndicator>
{
    private readonly Dictionary<bool, bool> _accepted = new()
    {
        [false] = true,
        [true] = true,
    };

    private GlowController _leadingController = null!;
    private GlowController _trailingController = null!;
    private MergedListenable _controllers = null!;

    private GlowingOverscrollIndicator CurrentWidget =>
        (GlowingOverscrollIndicator)StateWidget;

    internal GlowController LeadingController => _leadingController;

    internal GlowController TrailingController => _trailingController;

    public override void InitState()
    {
        base.InitState();
        _leadingController = new GlowController(CurrentWidget.Color, CurrentWidget.Axis, this);
        _trailingController = new GlowController(CurrentWidget.Color, CurrentWidget.Axis, this);
        _controllers = new MergedListenable(_leadingController, _trailingController);
    }

    public override void DidUpdateWidget(GlowingOverscrollIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var oldIndicator = (GlowingOverscrollIndicator)oldWidget;
        if (oldIndicator.Color == CurrentWidget.Color && oldIndicator.Axis == CurrentWidget.Axis)
        {
            return;
        }

        _leadingController.Color = CurrentWidget.Color;
        _leadingController.Axis = CurrentWidget.Axis;
        _trailingController.Color = CurrentWidget.Color;
        _trailingController.Axis = CurrentWidget.Axis;
    }

    public override Widget Build(BuildContext context)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: HandleScrollNotification,
            child: new RepaintBoundary(
                child: new CustomPaint(
                    foregroundPainter: new GlowingOverscrollIndicatorPainter(
                        CurrentWidget.ShowLeading ? _leadingController : null,
                        CurrentWidget.ShowTrailing ? _trailingController : null,
                        CurrentWidget.AxisDirection,
                        _controllers),
                    child: new RepaintBoundary(
                        child: CurrentWidget.Child))));
    }

    public override void Dispose()
    {
        _controllers.Dispose();
        _leadingController.Dispose();
        _trailingController.Dispose();

        base.Dispose();
    }

    private bool HandleScrollNotification(ScrollNotification notification)
    {
        if (!CurrentWidget.NotificationPredicate(notification)
            || notification.Metrics.Axis != CurrentWidget.Axis)
        {
            return false;
        }

        _leadingController.PaintOffsetScrollPixels = -Math.Min(
            notification.Metrics.Pixels - notification.Metrics.MinScrollExtent,
            _leadingController.PaintOffset);
        _trailingController.PaintOffsetScrollPixels = -Math.Min(
            notification.Metrics.MaxScrollExtent - notification.Metrics.Pixels,
            _trailingController.PaintOffset);

        if (notification is OverscrollNotification overscrollNotification)
        {
            if (Constants.KDebugMode && overscrollNotification.Overscroll == 0.0)
            {
                throw new FlutterError("Overscroll must be nonzero.");
            }

            bool isLeading = overscrollNotification.Overscroll < 0.0;
            GlowController controller = isLeading
                ? _leadingController
                : _trailingController;
            // Pinned Dart tests a Type with `is! OverscrollNotification`, so it confirms every event.
            {
                var confirmation = new OverscrollIndicatorNotification(isLeading);
                confirmation.Dispatch(Context);
                _accepted[isLeading] = confirmation.Accepted;
                if (confirmation.Accepted)
                {
                    controller.PaintOffset = confirmation.PaintOffset;
                }
            }

            if (_accepted[isLeading])
            {
                if (overscrollNotification.Velocity != 0.0)
                {
                    if (Constants.KDebugMode && overscrollNotification.DragDetails is not null)
                    {
                        throw new FlutterError("An overscroll impact cannot have drag details.");
                    }

                    controller.AbsorbImpact(Math.Abs(overscrollNotification.Velocity));
                }
                else if (overscrollNotification.DragDetails is DragUpdateDetails dragDetails)
                {
                    ResolvePullGeometry(
                        overscrollNotification,
                        dragDetails,
                        out double extent,
                        out double crossAxisOffset,
                        out double crossExtent);
                    controller.Pull(
                        Math.Abs(overscrollNotification.Overscroll),
                        extent,
                        crossAxisOffset,
                        crossExtent);
                }
            }
        }
        else if (notification is ScrollEndNotification { DragDetails: not null }
                 || notification is ScrollUpdateNotification { DragDetails: not null })
        {
            _leadingController.ScrollEnd();
            _trailingController.ScrollEnd();
        }

        return false;
    }

    private static void ResolvePullGeometry(
        OverscrollNotification notification,
        DragUpdateDetails dragDetails,
        out double extent,
        out double crossAxisOffset,
        out double crossExtent)
    {
        var renderBox = (RenderBox)notification.Context!.FindRenderObject()!;
        Size size = renderBox.Size;
        Offset position = renderBox.GlobalToLocal(dragDetails.GlobalPosition);
        if (notification.Metrics.Axis == Axis.Horizontal)
        {
            extent = size.Width;
            crossExtent = size.Height;
            crossAxisOffset = Math.Clamp(position.Dy, 0.0, crossExtent);
        }
        else
        {
            extent = size.Height;
            crossExtent = size.Width;
            crossAxisOffset = Math.Clamp(position.Dx, 0.0, crossExtent);
        }
    }
}

public sealed class StretchingOverscrollIndicator : StatefulWidget
{
    public StretchingOverscrollIndicator(
        AxisDirection axisDirection,
        Widget? child = null,
        ScrollNotificationPredicate? notificationPredicate = null,
        Clip clipBehavior = Clip.HardEdge,
        Key? key = null) : base(key)
    {
        AxisDirection = axisDirection;
        Child = child;
        NotificationPredicate =
            notificationPredicate ?? RawScrollbar.DefaultScrollNotificationPredicate;
        ClipBehavior = clipBehavior;
    }

    public AxisDirection AxisDirection { get; }

    public Axis Axis => ScrollDirectionUtils.AxisDirectionToAxis(AxisDirection);

    public ScrollNotificationPredicate NotificationPredicate { get; }

    public Clip ClipBehavior { get; }

    public Widget? Child { get; }

    public override State CreateState() => new StretchingOverscrollIndicatorState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<AxisDirection>("axisDirection", AxisDirection));
    }
}

internal sealed class StretchingOverscrollIndicatorState : State<StretchingOverscrollIndicator>
{
    private StretchController _stretchController = null!;
    private ScrollNotification? _lastNotification;
    private OverscrollNotification? _lastOverscrollNotification;
    private double _totalOverscroll;
    private bool _accepted = true;

    private StretchingOverscrollIndicator CurrentWidget =>
        (StretchingOverscrollIndicator)StateWidget;

    internal StretchController StretchController => _stretchController;

    public override void InitState()
    {
        base.InitState();
        _stretchController = new StretchController(this);
    }

    public override Widget Build(BuildContext context)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: HandleScrollNotification,
            child: new AnimatedBuilder(
                animation: _stretchController,
                builder: BuildStretch,
                child: CurrentWidget.Child));
    }

    public override void Dispose()
    {
        _stretchController.Dispose();

        base.Dispose();
    }

    private Widget BuildStretch(BuildContext context, Widget? child)
    {
        double stretch = _stretchController.Overscroll;
        double mainAxisSize = CurrentWidget.Axis == Axis.Horizontal
            ? MediaQuery.WidthOf(context)
            : MediaQuery.HeightOf(context);
        double viewportDimension =
            _lastOverscrollNotification?.Metrics.ViewportDimension ?? mainAxisSize;
        double overscroll = -stretch;
        if (CurrentWidget.AxisDirection is AxisDirection.Up or AxisDirection.Left)
        {
            overscroll = -overscroll;
        }

        Widget transform = new StretchEffect(
            stretchStrength: overscroll,
            axis: CurrentWidget.Axis,
            child: child ?? new SizedBox());
        return new ClipRect(
            clipBehavior: stretch != 0.0
                          && Math.Abs(viewportDimension - mainAxisSize) > 0.0001
                ? CurrentWidget.ClipBehavior
                : Clip.None,
            child: transform);
    }

    private bool HandleScrollNotification(ScrollNotification notification)
    {
        if (!CurrentWidget.NotificationPredicate(notification)
            || notification.Metrics.Axis != CurrentWidget.Axis)
        {
            return false;
        }

        if (notification is ScrollStartNotification)
        {
            _accepted = true;
            _totalOverscroll = 0.0;
        }
        else if (notification is OverscrollNotification overscrollNotification)
        {
            _lastOverscrollNotification = overscrollNotification;
            if (_lastNotification is not OverscrollNotification)
            {
                var confirmation = new OverscrollIndicatorNotification(
                    leading: overscrollNotification.Overscroll < 0.0);
                confirmation.Dispatch(Context);
                _accepted = confirmation.Accepted;
            }

            if (_accepted)
            {
                _totalOverscroll += overscrollNotification.Overscroll;
                if (overscrollNotification.Velocity != 0.0)
                {
                    _stretchController.AbsorbImpact(overscrollNotification.Velocity);
                }
                else if (overscrollNotification.DragDetails != null)
                {
                    double viewportDimension = Math.Max(
                        1.0,
                        overscrollNotification.Metrics.ViewportDimension);
                    double distanceForPull = _totalOverscroll / viewportDimension;
                    _stretchController.Pull(Math.Clamp(distanceForPull, -1.0, 1.0));
                }
            }
        }
        else if (notification is ScrollEndNotification scrollEnd)
        {
            double velocity = CurrentWidget.Axis == Axis.Vertical
                ? scrollEnd.DragDetails?.Velocity.PixelsPerSecond.Dy ?? 0.0
                : scrollEnd.DragDetails?.Velocity.PixelsPerSecond.Dx ?? 0.0;
            if (notification.Metrics.AxisDirection is AxisDirection.Left or AxisDirection.Up)
            {
                velocity = -velocity;
            }

            // Since the overscrolling ended, reset the total overscroll amount.
            _totalOverscroll = 0.0;
            if (_accepted)
            {
                _stretchController.ScrollEnd(velocity);
            }
        }
        else if (notification is ScrollUpdateNotification)
        {
            _totalOverscroll = 0.0;
            _stretchController.ScrollEnd(0.0);
        }

        _lastNotification = notification;
        return false;
    }
}

internal sealed class StretchController : ChangeNotifier
{
    private const double ExponentialScalar = Math.E / 0.33;
    private const double StretchIntensity = 0.016;
    private const double FlingVelocityFriction = 1.0 / 6000.0;
    private const double AbsorbImpactVelocityFriction = 1.0 / 3000.0;
    private const double MaxFlingVelocity = 0.5;
    private const double MaxAbsorbImpactVelocity = 1.25;
    private const double NaturalFrequency = 24.657;
    private const double DampingRatio = 0.98;
    private const double TimeCorrectionFactor = 0.8;
    private readonly Ticker _ticker;
    private double _initialOverscroll;
    private double _initialVelocity;
    private double _elapsedSeconds;
    private double _interruptedOverscroll;
    private double _overscroll;

    public StretchController(ITickerProvider? vsync = null)
    {
        _ticker = vsync?.CreateTicker(HandleTick) ?? new Ticker(HandleTick);
    }

    public double Overscroll
    {
        get => _overscroll;
        private set
        {
            double next = Math.Clamp(value, -1.0, 1.0);
            if (_overscroll == next)
            {
                return;
            }

            _overscroll = next;
            NotifyListeners();
        }
    }

    public void AbsorbImpact(double velocity)
    {
        if (velocity == 0.0)
        {
            return;
        }

        double scaledVelocity = Math.Clamp(
            velocity * AbsorbImpactVelocityFriction,
            -MaxAbsorbImpactVelocity,
            MaxAbsorbImpactVelocity);
        Animate(scaledVelocity);
    }

    public void ScrollEnd(double velocity)
    {
        if (velocity == 0.0 && Overscroll == 0.0)
        {
            return;
        }

        double scaledVelocity = Math.Clamp(
            -(velocity * FlingVelocityFriction),
            -MaxFlingVelocity,
            MaxFlingVelocity);
        if (!_ticker.IsActive)
        {
            Animate(scaledVelocity);
        }
    }

    public void Pull(double normalizedOverscroll)
    {
        if (_ticker.IsActive)
        {
            _interruptedOverscroll = Overscroll;
            _ticker.Stop();
        }
        else
        {
            _interruptedOverscroll = 0.0;
        }

        double absoluteDistance = Math.Abs(normalizedOverscroll);
        double linearIntensity = StretchIntensity * absoluteDistance;
        double exponentialIntensity =
            StretchIntensity * (1.0 - Math.Exp(-absoluteDistance * ExponentialScalar));
        double newOverscroll = Math.Sign(normalizedOverscroll)
                               * (linearIntensity + exponentialIntensity);
        Overscroll = newOverscroll + _interruptedOverscroll;
    }

    public override void Dispose()
    {
        _ticker.Dispose();
        base.Dispose();
    }

    private void Animate(double velocity)
    {
        _ticker.Stop();
        _initialOverscroll = Overscroll;
        _initialVelocity = velocity * TimeCorrectionFactor;
        _elapsedSeconds = 0.0;
        _ticker.Start();
    }

    private void HandleTick(TimeSpan elapsed)
    {
        _elapsedSeconds = elapsed.TotalSeconds;
        double angularFrequency = NaturalFrequency * TimeCorrectionFactor;
        double damping = DampingRatio * angularFrequency;
        double dampedFrequency =
            angularFrequency * Math.Sqrt(Math.Max(0.0, 1.0 - DampingRatio * DampingRatio));
        double exponential = Math.Exp(-damping * _elapsedSeconds);
        double cosine = Math.Cos(dampedFrequency * _elapsedSeconds);
        double sine = Math.Sin(dampedFrequency * _elapsedSeconds);
        double sineCoefficient = dampedFrequency <= 0.000001
            ? 0.0
            : (_initialVelocity + damping * _initialOverscroll) / dampedFrequency;
        double value = exponential * (_initialOverscroll * cosine + sineCoefficient * sine);
        Overscroll = value;
        if (_elapsedSeconds >= 2.0 || Math.Abs(value) <= 0.0001)
        {
            _ticker.Stop();
            _interruptedOverscroll = 0.0;
            Overscroll = 0.0;
        }
    }
}

internal enum GlowState
{
    Idle,
    Absorb,
    Pull,
    Recede,
}

internal sealed class GlowController : ChangeNotifier
{
    private static readonly TimeSpan RecedeTime = TimeSpan.FromMilliseconds(600);
    private static readonly TimeSpan PullTime = TimeSpan.FromMilliseconds(167);
    private static readonly TimeSpan PullHoldTime = TimeSpan.FromMilliseconds(167);
    private static readonly TimeSpan PullDecayTime = TimeSpan.FromMilliseconds(2000);
    private const double CrossAxisHalfTimeMicroseconds = 16667.0;
    private const double MaxOpacity = 0.5;
    private const double PullOpacityGlowFactor = 0.8;
    private const double VelocityGlowFactor = 0.00006;
    private const double Sqrt3 = 1.73205080757;
    private const double WidthToHeightFactor = 0.75 * (2.0 - Sqrt3);
    private const double MinVelocity = 100.0;
    private const double MaxVelocity = 10000.0;
    private readonly AnimationController _glowController;
    private readonly CurvedAnimation _glowAnimation;
    private readonly DoubleTween _glowOpacityTween = new(0.0, 0.0);
    private readonly DoubleTween _glowSizeTween = new(0.0, 0.0);
    private readonly Animation<double> _glowOpacity;
    private readonly Animation<double> _glowSize;
    private readonly Ticker _displacementTicker;
    private TimeSpan? _displacementTickerLastElapsed;
    private Axis _axis;
    private Color _color;
    private double _displacement = 0.5;
    private double _displacementTarget = 0.5;
    private double _pullDistance;
    private Timer? _pullRecedeTimer;
    private GlowState _state;

    public GlowController(Color color, Axis axis, ITickerProvider? vsync = null)
    {
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }

        _color = color;
        _axis = axis;
        _glowController = new AnimationController(vsync: vsync);
        _glowController.AddStatusListener(ChangePhase);
        _glowAnimation = new CurvedAnimation(_glowController, Curves.Decelerate);
        _glowAnimation.AddListener(NotifyListeners);
        _glowOpacity = _glowAnimation.Drive(_glowOpacityTween);
        _glowSize = _glowAnimation.Drive(_glowSizeTween);
        _displacementTicker = vsync?.CreateTicker(TickDisplacement) ?? new Ticker(TickDisplacement);
    }

    public Color Color
    {
        get => _color;
        set
        {
            if (_color == value)
            {
                return;
            }

            _color = value;
            NotifyListeners();
        }
    }

    public Axis Axis
    {
        get => _axis;
        set
        {
            if (_axis == value)
            {
                return;
            }

            _axis = value;
            NotifyListeners();
        }
    }

    public double PaintOffset { get; set; }

    public double PaintOffsetScrollPixels { get; set; }

    internal GlowState State => _state;

    internal double GlowOpacity => _glowOpacity.Value;

    internal double GlowSize => _glowSize.Value;

    internal double Displacement => _displacement;

    public void AbsorbImpact(double velocity)
    {
        if (Constants.KDebugMode && velocity < 0.0)
        {
            throw new FlutterError("Glow impact velocity must be nonnegative.");
        }

        _pullRecedeTimer?.Cancel();
        _pullRecedeTimer = null;
        velocity = Math.Clamp(velocity, MinVelocity, MaxVelocity);
        _glowOpacityTween.Begin = _state == GlowState.Idle ? 0.3 : GlowOpacity;
        _glowOpacityTween.End = Math.Clamp(velocity * VelocityGlowFactor, _glowOpacityTween.Begin.Value, MaxOpacity);
        _glowSizeTween.Begin = GlowSize;
        _glowSizeTween.End = Math.Min(0.025 + 7.5e-7 * velocity * velocity, 1.0);
        _glowController.Duration = TimeSpan.FromMilliseconds(
            Math.Round(0.15 + velocity * 0.02, MidpointRounding.AwayFromZero));
        _glowController.Forward(from: 0.0);
        _displacement = 0.5;
        _state = GlowState.Absorb;
    }

    public void Pull(double overscroll, double extent, double crossAxisOffset, double crossExtent)
    {
        _pullRecedeTimer?.Cancel();
        _pullDistance += overscroll / 200.0;
        // Each read evaluates the tween after the preceding assignment, as in Dart.
        _glowOpacityTween.Begin = GlowOpacity;
        _glowOpacityTween.End = Math.Min(GlowOpacity + overscroll / extent * PullOpacityGlowFactor, MaxOpacity);
        double height = Math.Min(extent, crossExtent * WidthToHeightFactor);
        _glowSizeTween.Begin = GlowSize;
        _glowSizeTween.End = Math.Max(1.0 - 1.0 / (0.7 * Math.Sqrt(_pullDistance * height)), GlowSize);
        _displacementTarget = crossAxisOffset / crossExtent;
        if (_displacementTarget != _displacement)
        {
            if (!_displacementTicker.IsTicking)
            {
                _displacementTicker.Start();
            }
        }
        else
        {
            _displacementTicker.Stop();
            _displacementTickerLastElapsed = null;
        }

        _glowController.Duration = PullTime;
        if (_state != GlowState.Pull)
        {
            _glowController.Forward(from: 0.0);
            _state = GlowState.Pull;
        }
        else if (!_glowController.IsAnimating)
        {
            NotifyListeners();
        }

        _pullRecedeTimer = new Timer(PullHoldTime, () => Recede(PullDecayTime));
    }

    public void ScrollEnd()
    {
        if (_state == GlowState.Pull)
        {
            Recede(RecedeTime);
        }
    }

    public void Paint(PaintingContext context, Size size)
    {
        if (GlowOpacity == 0.0)
        {
            return;
        }

        double baseGlowScale = size.Width > size.Height ? size.Height / size.Width : 1.0;
        double radius = size.Width * 1.5;
        double height = Math.Min(size.Height, size.Width * WidthToHeightFactor);
        double scaleY = GlowSize * baseGlowScale;
        var clipRect = Rect.FromLTWH(0.0, 0.0, size.Width, height);
        var center = new Offset(size.Width / 2.0 * (0.5 + _displacement), height - radius);
        var paint = new Paint { Color = Color.WithOpacity(GlowOpacity) };
        context.Canvas.Save();
        context.Canvas.Translate(0.0, PaintOffset + PaintOffsetScrollPixels);
        context.Canvas.Scale(1.0, scaleY);
        context.Canvas.ClipRect(clipRect, doAntiAlias: false);
        context.Canvas.DrawCircle(center, radius, paint);
        context.Canvas.Restore();
    }

    public override void Dispose()
    {
        _glowController.Dispose();
        _glowAnimation.Dispose();
        _displacementTicker.Dispose();
        _pullRecedeTimer?.Cancel();
        base.Dispose();
    }

    private void ChangePhase(AnimationStatus status)
    {
        if (status != AnimationStatus.Completed)
        {
            return;
        }

        if (_state == GlowState.Absorb)
        {
            Recede(RecedeTime);
        }
        else if (_state == GlowState.Recede)
        {
            _state = GlowState.Idle;
            _pullDistance = 0.0;
        }
    }

    private void TickDisplacement(TimeSpan elapsed)
    {
        if (_displacementTickerLastElapsed is TimeSpan lastElapsed)
        {
            long microseconds = (elapsed - lastElapsed).Ticks / 10;
            _displacement = _displacementTarget - (_displacementTarget - _displacement)
                * Math.Pow(2.0, -microseconds / CrossAxisHalfTimeMicroseconds);
            NotifyListeners();
            if (Plumix.Physics.PhysicsUtils.NearEqual(
                _displacementTarget, _displacement, Plumix.Physics.Tolerance.DefaultTolerance.Distance))
            {
                _displacementTicker.Stop();
                _displacementTickerLastElapsed = null;
                return;
            }
        }

        _displacementTickerLastElapsed = elapsed;
    }

    private void Recede(TimeSpan duration)
    {
        if (_state is GlowState.Recede or GlowState.Idle)
        {
            return;
        }

        _pullRecedeTimer?.Cancel();
        _pullRecedeTimer = null;
        _glowOpacityTween.Begin = GlowOpacity;
        _glowOpacityTween.End = 0.0;
        _glowSizeTween.Begin = GlowSize;
        _glowSizeTween.End = 0.0;
        _glowController.Duration = duration;
        _glowController.Forward(from: 0.0);
        _state = GlowState.Recede;
    }

    public override string ToString() => $"_GlowController(color: {Color}, axis: {Axis.ToString().ToLowerInvariant()})";
}

internal sealed class GlowingOverscrollIndicatorPainter : CustomPainter
{
    public GlowingOverscrollIndicatorPainter(
        GlowController? leadingController,
        GlowController? trailingController,
        AxisDirection axisDirection,
        IListenable repaint) : base(repaint)
    {
        LeadingController = leadingController;
        TrailingController = trailingController;
        AxisDirection = axisDirection;
    }

    internal GlowController? LeadingController { get; }

    internal GlowController? TrailingController { get; }

    internal AxisDirection AxisDirection { get; }

    public override string ToString() =>
        $"_GlowingOverscrollIndicatorPainter({LeadingController}, {TrailingController})";

    public override void Paint(PaintingContext context, Size size)
    {
        PaintSide(context, size, LeadingController, leading: true);
        PaintSide(context, size, TrailingController, leading: false);
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        return oldDelegate is not GlowingOverscrollIndicatorPainter oldPainter
               || !ReferenceEquals(oldPainter.LeadingController, LeadingController)
               || !ReferenceEquals(oldPainter.TrailingController, TrailingController);
    }

    private void PaintSide(
        PaintingContext context,
        Size size,
        GlowController? controller,
        bool leading)
    {
        if (controller == null)
        {
            return;
        }

        AxisDirection edge = ResolveEdge(AxisDirection, leading);
        if (edge == AxisDirection.Up)
        {
            controller.Paint(context, size);
            return;
        }

        PaintTransformed(context, EdgeTransform(edge, size), controller, EdgeSize(edge, size));
    }

    /// <summary>The canvas transform that rotates the up-edge glow onto <paramref name="edge"/>.</summary>
    internal static Matrix4 EdgeTransform(AxisDirection edge, Size size)
    {
        return edge switch
        {
            AxisDirection.Up => Matrix4.Identity(),
            AxisDirection.Down => new Matrix4(
                1.0, 0.0, 0.0, 0.0,
                0.0, -1.0, 0.0, 0.0,
                0.0, 0.0, 1.0, 0.0,
                0.0, size.Height, 0.0, 1.0),
            AxisDirection.Left => new Matrix4(
                0.0, 1.0, 0.0, 0.0,
                1.0, 0.0, 0.0, 0.0,
                0.0, 0.0, 1.0, 0.0,
                0.0, 0.0, 0.0, 1.0),
            AxisDirection.Right => new Matrix4(
                0.0, 1.0, 0.0, 0.0,
                -1.0, 0.0, 0.0, 0.0,
                0.0, 0.0, 1.0, 0.0,
                size.Width, 0.0, 0.0, 1.0),
            _ => throw new ArgumentOutOfRangeException(nameof(edge), edge, null),
        };
    }

    /// <summary>The size the glow is painted with once rotated onto <paramref name="edge"/>.</summary>
    internal static Size EdgeSize(AxisDirection edge, Size size)
    {
        return edge is AxisDirection.Left or AxisDirection.Right
            ? new Size(size.Height, size.Width)
            : size;
    }

    /// <remarks>Dart brackets each edge with <c>canvas.save()</c>/<c>canvas.restore()</c>.</remarks>
    private static void PaintTransformed(
        PaintingContext context,
        Matrix4 transform,
        GlowController controller,
        Size size)
    {
        context.Canvas.Save();
        context.Canvas.Transform(transform);
        controller.Paint(context, size);
        context.Canvas.Restore();
    }

    private static AxisDirection ResolveEdge(AxisDirection direction, bool leading)
    {
        return direction switch
        {
            AxisDirection.Down => leading ? AxisDirection.Up : AxisDirection.Down,
            AxisDirection.Up => leading ? AxisDirection.Down : AxisDirection.Up,
            AxisDirection.Right => leading ? AxisDirection.Left : AxisDirection.Right,
            AxisDirection.Left => leading ? AxisDirection.Right : AxisDirection.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };
    }
}

internal sealed class MergedListenable : IListenable, IDisposable
{
    private readonly IReadOnlyList<IListenable> _children;
    private readonly List<Action> _listeners = [];

    public MergedListenable(params IListenable[] children)
    {
        _children = children;
        foreach (IListenable child in _children)
        {
            child.AddListener(NotifyListeners);
        }
    }

    public void AddListener(Action listener)
    {
        _listeners.Add(listener);
    }

    public void RemoveListener(Action listener)
    {
        _listeners.Remove(listener);
    }

    public void Dispose()
    {
        foreach (IListenable child in _children)
        {
            child.RemoveListener(NotifyListeners);
        }

        _listeners.Clear();
    }

    private void NotifyListeners()
    {
        foreach (Action listener in _listeners.ToArray())
        {
            listener();
        }
    }
}
