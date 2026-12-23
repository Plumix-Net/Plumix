using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/sheet.dart

/// <summary>Ports the private constants and tweens at the top of Flutter's <c>sheet.dart</c>.</summary>
internal static class CupertinoSheetConstants
{
    // Smoothing factor applied to the device's top padding (which approximates the corner radius) to achieve
    // a smoother end to the corner radius animation.
    internal const double DeviceCornerRadiusSmoothingFactor = 0.9;

    // Threshold in logical pixels. If the calculated device corner radius is below this value, the radius
    // animation starts from zero.
    internal const double RoundedDeviceCornersThreshold = 20.0;

    // The minimum velocity needed for a drag downwards to dismiss the sheet, in screen heights per second.
    internal const double MinFlingVelocity = 2.0;

    // Amount the sheet in the background scales down.
    internal const double SheetScaleFactor = 0.0835;

    // The sheet's top gap at rest and fully stretched, as ratios of the screen height.
    internal const double TopGapRatio = 0.08;
    internal const double StretchedTopGapRatio = 0.072;

    internal static readonly TimeSpan DroppedSheetDragAnimationDuration = TimeSpan.FromMilliseconds(300);

    // Offset from offscreen below to stopping below the top of the screen.
    internal static readonly VectorTween BottomUpTween = new(begin: new Offset(0.0, 1.0), end: Offset.Zero);

    // Offset change for when a new sheet covers another sheet. '0.0' represents the top of the space available
    // for the new sheet, but because the previous route was lowered slightly, the new sheet needs to go
    // slightly higher than that, hence the end offset is negative.
    internal static readonly VectorTween BottomUpTweenWhenCoveringOtherSheet =
        new(begin: new Offset(0.0, 1.0), end: new Offset(0.0, -0.02));

    // Offset that makes a sheet covered by another sheet move slightly upwards.
    internal static readonly VectorTween MidUpTween = new(begin: Offset.Zero, end: new Offset(0.0, -0.005));

    // Offset from top of screen to slightly down when covered by a sheet.
    internal static readonly VectorTween TopDownTween = new(begin: Offset.Zero, end: new Offset(0.0, 0.07));

    // Opacity of the overlay color put over the sheet as it moves into the background.
    internal static readonly DoubleTween OpacityTween = new(begin: 0.0, end: 0.10);

    internal static readonly DoubleTween ScaleTween = new(begin: 1.0, end: 1.0 - SheetScaleFactor);

    // Reads the height from the render box instead of the context's size, which throws in debug mode when the
    // box is dirty for layout. A drag can end while a relayout is pending, and the last laid out height is the
    // one the drag was made against.
    internal static double SheetHeightOf(BuildContext context)
    {
        return ((RenderBox)context.FindRenderObject()!).Size.Height;
    }
}

/// <summary>The iOS sheet transition used by <see cref="CupertinoSheetRoute{T}"/>.</summary>
public class CupertinoSheetTransition : StatefulWidget
{
    /// <summary>The default ratio of the screen height left above the sheet.</summary>
    public const double DefaultTopGap = CupertinoSheetConstants.TopGapRatio;

    public CupertinoSheetTransition(
        Animation<double> primaryRouteAnimation,
        Animation<double> secondaryRouteAnimation,
        Widget child,
        bool linearTransition,
        double topGap = DefaultTopGap,
        Key? key = null,
        bool hasPlatformViews = false) : base(key)
    {
        PrimaryRouteAnimation = primaryRouteAnimation
                                ?? throw new ArgumentNullException(nameof(primaryRouteAnimation));
        SecondaryRouteAnimation = secondaryRouteAnimation
                                  ?? throw new ArgumentNullException(nameof(secondaryRouteAnimation));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        LinearTransition = linearTransition;
        TopGap = topGap;
        HasPlatformViews = hasPlatformViews;
    }

    /// <summary>Goes from 0.0 to 1.0 when the sheet is pushed and back when it is popped.</summary>
    public Animation<double> PrimaryRouteAnimation { get; }

    /// <summary>Goes from 0.0 to 1.0 when a new sheet is pushed on top of this one.</summary>
    public Animation<double> SecondaryRouteAnimation { get; }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget Child { get; }

    /// <summary>Whether to run the primary transition linearly, as while the sheet is being dragged.</summary>
    public bool LinearTransition { get; }

    /// <summary>The gap between the top of the screen and the sheet, as a ratio of the screen height.</summary>
    public double TopGap { get; }

    /// <summary>
    /// Whether the sheet or the route underneath it contains a platform view that is composited by the host
    /// platform.
    /// </summary>
    /// <remarks>
    /// When <see langword="false"/> (the default), the transition uses image-filtered scaling for high-quality
    /// rendering, which can make a native-composited platform view appear detached from the rest of the route.
    /// Set this to <see langword="true"/> to keep it synchronized with the rest of the transition.
    /// </remarks>
    public bool HasPlatformViews { get; }

    internal static Widget? DelegateTransitionWithPlatformViews(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child)
    {
        return DelegateTransition(
            context,
            animation,
            secondaryAnimation,
            allowSnapshotting,
            child,
            hasPlatformViews: true);
    }

    /// <summary>
    /// The primary delegated transition. Slides a non-<see cref="CupertinoSheetRoute{T}"/> page down; if a
    /// sheet already exists in the stack, slides the previous sheet upwards instead.
    /// </summary>
    public static Widget? DelegateTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child)
    {
        return DelegateTransition(
            context,
            animation,
            secondaryAnimation,
            allowSnapshotting,
            child,
            hasPlatformViews: false);
    }

    /// <inheritdoc cref="DelegateTransition(BuildContext, Animation{double}, Animation{double}, bool, Widget)"/>
    /// <param name="hasPlatformViews">See <see cref="HasPlatformViews"/>.</param>
    public static Widget? DelegateTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child,
        bool hasPlatformViews)
    {
        if (CupertinoSheetRoute<object?>.HasParentSheet(context))
        {
            return DelegatedCoverSheetSecondaryTransition(secondaryAnimation, child, hasPlatformViews);
        }

        bool linear = Navigator.Of(context).UserGestureInProgress;
        Curve curve = linear ? Curves.Linear : Curves.LinearToEaseOut;
        Curve reverseCurve = linear ? Curves.Linear : Curves.EaseInToLinear;
        var curvedAnimation = new CurvedAnimation(secondaryAnimation, curve, reverseCurve);

        double deviceCornerRadius = (MediaQuery.MaybeViewPaddingOf(context)?.Top ?? 0.0)
                                    * CupertinoSheetConstants.DeviceCornerRadiusSmoothingFactor;
        bool roundedDeviceCorners = deviceCornerRadius > CupertinoSheetConstants.RoundedDeviceCornersThreshold;
        var decorationTween = new BorderRadiusTween(
            begin: BorderRadius.Vertical(top: Radius.Circular(roundedDeviceCorners ? deviceCornerRadius : 0.0)),
            end: BorderRadius.Circular(12.0));
        Animation<BorderRadius?> radiusAnimation = curvedAnimation.Drive(decorationTween);
        Animation<double> opacityAnimation = curvedAnimation.Drive(CupertinoSheetConstants.OpacityTween);
        Animation<Offset> slideAnimation = curvedAnimation.Drive(CupertinoSheetConstants.TopDownTween);
        Animation<double> scaleAnimation = curvedAnimation.Drive(CupertinoSheetConstants.ScaleTween);
        curvedAnimation.Dispose();

        bool isDarkMode = CupertinoTheme.BrightnessOf(context) == Brightness.Dark;
        Color overlayColor = isDarkMode ? new Color(0xFFC8C8C8) : new Color(0xFF000000);
        Widget? contrastedChild = child is not null && !secondaryAnimation.IsDismissed
            ? new Stack(children:
            [
                child,
                new FadeTransition(
                    opacity: opacityAnimation,
                    child: new ColoredBox(color: overlayColor, child: SizedBox.Expand())),
            ])
            : child;

        double topGapHeight = MediaQuery.SizeOf(context).Height * CupertinoSheetConstants.TopGapRatio;
        return new Stack(children:
        [
            new AnnotatedRegion<SystemUiOverlayStyle>(
                value: new SystemUiOverlayStyle(
                    statusBarBrightness: Brightness.Dark,
                    statusBarIconBrightness: Brightness.Light),
                child: new SizedBox(width: double.PositiveInfinity, height: topGapHeight)),
            new SlideTransition(
                position: slideAnimation,
                child: new ScaleTransition(
                    scale: scaleAnimation,
                    // During animation, FilterQuality.Medium uses an image filter layer, which is usually
                    // worthwhile for animated transforms and avoids subpixel drift. A null filter quality
                    // always uses a transform layer to keep platform views synchronized with the host.
                    filterQuality: hasPlatformViews ? null : FilterQuality.Medium,
                    alignment: Alignment.TopCenter,
                    child: new AnimatedBuilder(
                        animation: radiusAnimation,
                        child: child,
                        builder: (_, _) => new ClipRSuperellipse(
                            borderRadius: !secondaryAnimation.IsDismissed
                                ? radiusAnimation.Value!.Value
                                : BorderRadius.Zero,
                            child: contrastedChild)))),
        ]);
    }

    private static Widget DelegatedCoverSheetSecondaryTransition(
        Animation<double> secondaryAnimation,
        Widget? child,
        bool hasPlatformViews)
    {
        var curvedAnimation = new CurvedAnimation(
            secondaryAnimation,
            Curves.LinearToEaseOut,
            Curves.EaseInToLinear);
        Animation<Offset> slideAnimation = curvedAnimation.Drive(CupertinoSheetConstants.MidUpTween);
        Animation<double> scaleAnimation = curvedAnimation.Drive(CupertinoSheetConstants.ScaleTween);
        curvedAnimation.Dispose();

        return new SlideTransition(
            position: slideAnimation,
            transformHitTests: false,
            child: new ScaleTransition(
                scale: scaleAnimation,
                filterQuality: hasPlatformViews ? null : FilterQuality.Medium,
                alignment: Alignment.TopCenter,
                child: new ClipRSuperellipse(
                    borderRadius: BorderRadius.Vertical(top: Radius.Circular(12.0)),
                    child: child)));
    }

    public override State CreateState() => new CupertinoSheetTransitionState();
}

/// <summary>Ports Flutter's private <c>_CupertinoSheetTransitionState</c>.</summary>
internal sealed class CupertinoSheetTransitionState : State<CupertinoSheetTransition>
{
    // Controls the top padding animation when the sheet is being slightly stretched upward.
    private AnimationController _stretchDragController = null!;

    // Animates the top padding of the sheet based on the _stretchDragController's value.
    private Animation<double> _stretchDragAnimation = null!;

    // The offset animation when this page is being covered by another sheet.
    private Animation<Offset> _secondaryPositionAnimation = null!;

    // The scale animation when this page is being covered by another sheet.
    private Animation<double> _secondaryScaleAnimation = null!;

    // Curve of primary page which is coming in to cover another route.
    private CurvedAnimation? _primaryPositionCurve;

    // Curve of the secondary page which is becoming covered by another sheet.
    private CurvedAnimation? _secondaryPositionCurve;

        public override void InitState()
    {
        base.InitState();
        _stretchDragController = new AnimationController(
            duration: TimeSpan.FromMicroseconds(1),
            vsync: this);
        SetupAnimation();
    }

    public override void DidUpdateWidget(CupertinoSheetTransition oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.PrimaryRouteAnimation, Widget.PrimaryRouteAnimation)
            || !ReferenceEquals(oldWidget.SecondaryRouteAnimation, Widget.SecondaryRouteAnimation))
        {
            DisposeCurve();
            SetupAnimation();
        }
    }

    public override void Dispose()
    {
        DisposeCurve();
        _stretchDragController.Dispose();
        base.Dispose();
    }

    private void SetupAnimation()
    {
        _primaryPositionCurve = new CurvedAnimation(
            Widget.PrimaryRouteAnimation,
            Curves.FastEaseInToSlowEaseOut,
            new FlippedCurve(Curves.FastEaseInToSlowEaseOut));
        _secondaryPositionCurve = new CurvedAnimation(
            Widget.SecondaryRouteAnimation,
            Curves.LinearToEaseOut,
            Curves.EaseInToLinear);
        const double stretchDistance =
            CupertinoSheetConstants.TopGapRatio - CupertinoSheetConstants.StretchedTopGapRatio;
        double stretchedTopGap = Widget.TopGap - stretchDistance;
        _stretchDragAnimation = _stretchDragController.Drive(
            new DoubleTween(begin: Widget.TopGap, end: stretchedTopGap));
        _secondaryPositionAnimation = _secondaryPositionCurve.Drive(CupertinoSheetConstants.MidUpTween);
        _secondaryScaleAnimation = _secondaryPositionCurve.Drive(CupertinoSheetConstants.ScaleTween);
    }

    private void DisposeCurve()
    {
        _primaryPositionCurve?.Dispose();
        _secondaryPositionCurve?.Dispose();
        _primaryPositionCurve = null;
        _secondaryPositionCurve = null;
    }

    private static Widget CoverSheetPrimaryTransition(
        BuildContext context,
        Animation<double> animation,
        bool linearTransition,
        Widget child)
    {
        VectorTween offsetTween = CupertinoSheetRoute<object?>.HasParentSheet(context)
            ? CupertinoSheetConstants.BottomUpTweenWhenCoveringOtherSheet
            : CupertinoSheetConstants.BottomUpTween;
        var curvedAnimation = new CurvedAnimation(
            animation,
            linearTransition ? Curves.Linear : Curves.FastEaseInToSlowEaseOut,
            linearTransition ? Curves.Linear : new FlippedCurve(Curves.FastEaseInToSlowEaseOut));
        Animation<Offset> positionAnimation = curvedAnimation.Drive(offsetTween);
        curvedAnimation.Dispose();
        return new SlideTransition(position: positionAnimation, child: child);
    }

    private Widget CoverSheetSecondaryTransition(Widget child)
    {
        return new SlideTransition(
            position: _secondaryPositionAnimation,
            transformHitTests: false,
            child: new ScaleTransition(
                scale: _secondaryScaleAnimation,
                filterQuality: Widget.HasPlatformViews ? null : FilterQuality.Medium,
                alignment: Alignment.TopCenter,
                child: child));
    }

    public override Widget Build(BuildContext context)
    {
        return new StretchDragControllerProvider(
            controller: _stretchDragController,
            child: SizedBox.Expand(
                child: new AnimatedBuilder(
                    animation: _stretchDragAnimation,
                    builder: (builderContext, _) => CoverSheetSecondaryTransition(
                        new Padding(
                            EdgeInsets.Only(
                                top: MediaQuery.HeightOf(builderContext) * _stretchDragAnimation.Value),
                            child: CoverSheetPrimaryTransition(
                                builderContext,
                                Widget.PrimaryRouteAnimation,
                                Widget.LinearTransition,
                                Widget.Child))))));
    }
}

/// <summary>
/// Ports Flutter's private <c>_StretchDragControllerProvider</c>: provides the controller of the upward
/// stretch to the drag gesture detector.
/// </summary>
internal sealed class StretchDragControllerProvider : InheritedWidget
{
    public StretchDragControllerProvider(AnimationController controller, Widget child) : base(child)
    {
        Controller = controller;
    }

    public AnimationController Controller { get; }

    public static StretchDragControllerProvider? MaybeOf(BuildContext context)
    {
        return context.GetInheritedWidgetOfExactType<StretchDragControllerProvider>();
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) => false;
}

/// <summary>A non-opaque page route that presents content as an iOS sheet.</summary>
public class CupertinoSheetRoute<T> : PageRoute, ICupertinoSheetRouteTransitionMixin
{
    internal override Type ResultType => typeof(T);

    private readonly ScrollableWidgetBuilder _effectiveBuilder;
    private readonly WidgetBuilder? _builder;
    private readonly double? _topGap;

    public CupertinoSheetRoute(
        WidgetBuilder? builder = null,
        ScrollableWidgetBuilder? scrollableBuilder = null,
        bool enableDrag = true,
        bool showDragHandle = false,
        double? topGap = null,
        RouteSettings? settings = null,
        bool hasPlatformViews = false) : base(settings)
    {
        DebugAssertions.Assert(topGap is null or (>= 0.0 and <= 0.9), "topGap must be between 0.0 and 0.9.");
        DebugAssertions.Assert(
            builder is not null || scrollableBuilder is not null,
            "Either scrollableBuilder or builder must not be null.");

        _builder = builder;
        ScrollableBuilder = scrollableBuilder;
        EnableDrag = enableDrag;
        ShowDragHandle = showDragHandle;
        HasPlatformViews = hasPlatformViews;
        _topGap = topGap;
        _effectiveBuilder = scrollableBuilder ?? ((context, _) => builder!(context));
    }

    [Obsolete("Use ScrollableBuilder instead.")]
    public WidgetBuilder? Builder => _builder;

    public ScrollableWidgetBuilder? ScrollableBuilder { get; }

    public bool EnableDrag { get; }

    public bool ShowDragHandle { get; }

    /// <inheritdoc cref="CupertinoSheetTransition.HasPlatformViews"/>
    public bool HasPlatformViews { get; }

    public double TopGap => _topGap ?? CupertinoSheetTransition.DefaultTopGap;

    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();
    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(500);

    public override Color? BarrierColor => CupertinoColors.Transparent;

    public override bool BarrierDismissible => false;

    public override string? BarrierLabel => null;

    public override bool MaintainState => true;

    public override bool Opaque => false;

    public override DelegatedTransitionBuilder? DelegatedTransition
    {
        get
        {
            if (_topGap is not null)
            {
                return null;
            }

            return HasPlatformViews
                ? CupertinoSheetTransition.DelegateTransitionWithPlatformViews
                : CupertinoSheetTransition.DelegateTransition;
        }
    }

    public static bool HasParentSheet(BuildContext context)
    {
        return CupertinoSheetScope.MaybeOf(context) is not null;
    }

    public static void PopSheet(BuildContext context)
    {
        if (HasParentSheet(context))
        {
            Plumix.Widgets.Navigator.Of(context, rootNavigator: true).Pop();
        }
    }

    public override bool CanTransitionFrom(TransitionRoute previousRoute) => _topGap is null;

    public override bool CanTransitionTo(TransitionRoute nextRoute)
    {
        if (_topGap is not null)
        {
            return false;
        }

        return nextRoute is ICupertinoSheetRouteTransitionMixin;
    }

    public override Widget BuildPage(BuildContext context) => BuildContent(context);

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        return new CupertinoSheetTransition(
            primaryRouteAnimation: animation,
            secondaryRouteAnimation: secondaryAnimation,
            linearTransition: PopGestureInProgress,
            topGap: TopGap,
            hasPlatformViews: HasPlatformViews,
            child: new CupertinoDragGestureDetector(
                enabledCallback: () => EnableDrag,
                onStartPopGesture: StartPopGesture,
                child: child));
    }

    /// <summary>Ports Flutter's private <c>_startPopGesture</c>.</summary>
    private CupertinoDragGestureController StartPopGesture()
    {
        return new CupertinoDragGestureController(
            navigator: Navigator!,
            getIsCurrent: () => IsCurrent,
            getIsActive: () => IsActive,
            popDragController: Controller,
            topGap: TopGap);
    }

    private Widget BuildContent(BuildContext context)
    {
        return MediaQuery.RemovePadding(
            context,
            new ClipRSuperellipse(
                borderRadius: BorderRadius.Vertical(top: Radius.Circular(12.0)),
                child: new CupertinoUserInterfaceLevel(
                    data: CupertinoUserInterfaceLevelData.Elevated,
                    child: new CupertinoSheetScope(
                        child: new CupertinoDraggableScrollableSheet(
                            enabledCallback: () => EnableDrag,
                            onStartPopGesture: StartPopGesture,
                            builder: SheetWithDragHandle)))),
            removeTop: true);
    }

    private Widget SheetWithDragHandle(BuildContext context, ScrollController controller)
    {
        if (!ShowDragHandle)
        {
            return _effectiveBuilder(context, controller);
        }

        MediaQueryData media = MediaQuery.Of(context).CopyWith(padding: EdgeInsets.FromLTRB(0.0, 15.0, 0.0, 0.0));
        return new Stack(
            fit: StackFit.Expand,
            children:
            [
                new MediaQuery(media, _effectiveBuilder(context, controller)),
                new Align(
                    alignment: Alignment.TopCenter,
                    child: new Padding(
                        EdgeInsetsGeometry.Only(top: 5.0),
                        child: new DecoratedBox(
                            decoration: new ShapeDecoration(
                                Shape: new RoundedSuperellipseBorder(
                                    borderRadius: BorderRadius.Circular(18.0)),
                                Color: CupertinoColors.TertiaryLabel),
                            child: new SizedBox(width: 36.0, height: 5.0)))),
            ]);
    }
}

/// <summary>Ports Flutter's private <c>_CupertinoSheetScope</c>: marks the content of a sheet.</summary>
internal sealed class CupertinoSheetScope : InheritedWidget
{
    public CupertinoSheetScope(Widget child) : base(child)
    {
    }

    public static CupertinoSheetScope? MaybeOf(BuildContext context)
    {
        return context.GetInheritedWidgetOfExactType<CupertinoSheetScope>();
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) => false;
}

/// <summary>
/// Ports Flutter's private <c>_CupertinoSheetRouteTransitionMixin</c>, whose only user is
/// <see cref="CupertinoSheetRoute{T}"/>: the members live there, and this interface identifies the route whatever its
/// result type, for <c>nextRoute is _CupertinoSheetRouteTransitionMixin</c>.
/// </summary>
internal interface ICupertinoSheetRouteTransitionMixin;

/// <summary>
/// Ports Flutter's private <c>_CupertinoDragGestureDetector</c>: the widget side of the downward drag that
/// dismisses the sheet and of the upward drag that stretches it.
/// </summary>
internal sealed class CupertinoDragGestureDetector : StatefulWidget
{
    public CupertinoDragGestureDetector(
        Func<bool> enabledCallback,
        Func<CupertinoDragGestureController> onStartPopGesture,
        Widget child)
    {
        EnabledCallback = enabledCallback;
        OnStartPopGesture = onStartPopGesture;
        Child = child;
    }

    public Widget Child { get; }

    public Func<bool> EnabledCallback { get; }

    public Func<CupertinoDragGestureController> OnStartPopGesture { get; }

    public override State CreateState() => new CupertinoDragGestureDetectorState();
}

/// <summary>Ports Flutter's private <c>_CupertinoDragGestureDetectorState</c>.</summary>
internal sealed class CupertinoDragGestureDetectorState : State<CupertinoDragGestureDetector>
{
    private CupertinoDragGestureController? _dragGestureController;
    private VerticalDragGestureRecognizer _recognizer = null!;
    private StretchDragControllerProvider? _stretchDragController;

        public override void InitState()
    {
        base.InitState();
        DebugAssertions.Assert(_stretchDragController is null);
        _stretchDragController = StretchDragControllerProvider.MaybeOf(Context);
        _recognizer = new VerticalDragGestureRecognizer
        {
            DebugOwner = this,
            VelocityTrackerBuilder = @event => new IOSScrollViewFlingVelocityTracker(@event.Kind),
            OnStart = HandleDragStart,
            OnUpdate = HandleDragUpdate,
            OnEnd = HandleDragEnd,
            OnCancel = HandleDragCancel,
        };
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        _stretchDragController = StretchDragControllerProvider.MaybeOf(Context);
    }

    public override void Dispose()
    {
        _recognizer.Dispose();
        CupertinoDragGestureController.StopGestureAfterFrame(ref _dragGestureController);
        base.Dispose();
    }

    private void HandleDragStart(DragStartDetails details)
    {
        DebugAssertions.Assert(Mounted);
        DebugAssertions.Assert(_dragGestureController is null);
        _dragGestureController = Widget.OnStartPopGesture();
    }

    private void HandleDragUpdate(DragUpdateDetails details)
    {
        DebugAssertions.Assert(Mounted);
        DebugAssertions.Assert(_dragGestureController is not null);
        if (_stretchDragController is null)
        {
            return;
        }

        // Divide by size of the sheet.
        double sheetHeight = CupertinoSheetConstants.SheetHeightOf(Context);
        double delta = sheetHeight > 0.0 ? details.PrimaryDelta!.Value / sheetHeight : 0.0;
        _dragGestureController!.DragUpdate(delta, _stretchDragController.Controller);
    }

    private void HandleDragEnd(DragEndDetails details)
    {
        DebugAssertions.Assert(Mounted);
        DebugAssertions.Assert(_dragGestureController is not null);
        if (_stretchDragController is null)
        {
            _dragGestureController = null;
            return;
        }

        double sheetHeight = CupertinoSheetConstants.SheetHeightOf(Context);
        double velocity = sheetHeight > 0.0 ? details.Velocity.PixelsPerSecond.Dy / sheetHeight : 0.0;
        _dragGestureController!.DragEnd(velocity, _stretchDragController.Controller);
        _dragGestureController = null;
    }

    private void HandleDragCancel()
    {
        DebugAssertions.Assert(Mounted);

        // This can be called even if start is not called, paired with the "down" event that we don't consider
        // here.
        if (_stretchDragController is null)
        {
            _dragGestureController = null;
            return;
        }

        _dragGestureController?.DragEnd(0.0, _stretchDragController.Controller);
        _dragGestureController = null;
    }

    private void HandlePointerDown(PointerDownEvent @event)
    {
        if (Widget.EnabledCallback())
        {
            _recognizer.AddPointer(@event);
        }
    }

    public override Widget Build(BuildContext context)
    {
        return new Listener(
            onPointerDown: HandlePointerDown,
            behavior: HitTestBehavior.Translucent,
            child: Widget.Child);
    }
}

/// <summary>
/// Ports Flutter's private <c>_CupertinoDragGestureController</c>: drives the route and stretch animations
/// from a drag and decides, when it ends, whether the sheet is popped or settles back.
/// </summary>
internal sealed class CupertinoDragGestureController
{
    public CupertinoDragGestureController(
        NavigatorState navigator,
        AnimationController popDragController,
        Func<bool> getIsActive,
        Func<bool> getIsCurrent,
        double topGap)
    {
        Navigator = navigator;
        PopDragController = popDragController;
        GetIsActive = getIsActive;
        GetIsCurrent = getIsCurrent;
        TopGap = topGap;
        navigator.DidStartUserGesture();
    }

    public AnimationController PopDragController { get; }

    public NavigatorState Navigator { get; }

    public Func<bool> GetIsActive { get; }

    public Func<bool> GetIsCurrent { get; }

    public double TopGap { get; }

    /// <summary>
    /// If a drag is still in progress when its detector goes away, tells the navigator that the gesture stopped
    /// once the frame is over, so the navigator is not marked dirty during finalization.
    /// </summary>
    public static void StopGestureAfterFrame(ref CupertinoDragGestureController? controller)
    {
        if (controller is not { } active)
        {
            return;
        }

        controller = null;
        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            if (active.Navigator.Mounted)
            {
                active.Navigator.DidStopUserGesture();
            }
        });
    }

    /// <summary>The drag gesture has changed by <paramref name="delta"/>, as a ratio of the sheet's height.</summary>
    public void DragUpdate(double delta, AnimationController? upController)
    {
        if (upController is not null && PopDragController.Value == 1.0 && (upController.Value > 0.0 || delta < 0.0))
        {
            // Divide by stretchable range (when dragging upward at max extent).
            const double stretchDistance =
                CupertinoSheetConstants.TopGapRatio - CupertinoSheetConstants.StretchedTopGapRatio;
            upController.SetValue(upController.Value - (delta / stretchDistance));
        }
        else
        {
            PopDragController.SetValue(PopDragController.Value - delta);
        }
    }

    public bool IsDragged() => PopDragController.Value != 1.0;

    /// <summary>
    /// The drag gesture has ended with a vertical motion of <paramref name="velocity"/> as a ratio of the
    /// sheet's height per second.
    /// </summary>
    public void DragEnd(double velocity, AnimationController? upController)
    {
        // If the sheet is in a stretched state (dragged upward beyond max size), reverse the stretch to return
        // to the normal max height.
        if (upController is not null && upController.Value > 0.0)
        {
            _ = upController.AnimateBack(0.0, TimeSpan.FromMilliseconds(180), Curves.EaseOut);
            Navigator.DidStopUserGesture();
            return;
        }

        // Fling in the appropriate direction. This curve has been determined through rigorously eyeballing
        // native iOS animations on a simulator running iOS 18.0.
        Curve animationCurve = Curves.EaseOut;
        bool isCurrent = GetIsCurrent();
        bool animateForward;
        if (!isCurrent)
        {
            // If the page has already been navigated away from, then the animation direction depends on whether
            // or not it's still in the navigation stack, regardless of velocity or drag position.
            animateForward = GetIsActive();
        }
        else if (Math.Abs(velocity) >= CupertinoSheetConstants.MinFlingVelocity)
        {
            // If the user releases the sheet with sufficient velocity, the drag direction decides.
            animateForward = velocity <= 0.0;
        }
        else
        {
            // If the drag is dropped with low velocity, the sheet pops if its position is above a threshold.
            animateForward = PopDragController.Value > 0.52;
        }

        if (animateForward)
        {
            _ = PopDragController.AnimateTo(
                1.0,
                CupertinoSheetConstants.DroppedSheetDragAnimationDuration,
                animationCurve);
        }
        else
        {
            if (isCurrent)
            {
                // This route is destined to pop at this point. Reuse navigator's pop.
                Navigator.Pop();
            }

            if (PopDragController.IsAnimating)
            {
                // Otherwise, use a custom popping animation duration and curve.
                _ = PopDragController.AnimateBack(
                    0.0,
                    CupertinoSheetConstants.DroppedSheetDragAnimationDuration,
                    animationCurve);
            }
        }

        if (PopDragController.IsAnimating)
        {
            // Keep the userGestureInProgress in true state so we don't change the curve of the page transition
            // mid-flight since CupertinoPageTransition depends on userGestureInProgress.
            void AnimationStatusCallback(AnimationStatus status)
            {
                Navigator.DidStopUserGesture();
                PopDragController.RemoveStatusListener(AnimationStatusCallback);
            }

            PopDragController.AddStatusListener(AnimationStatusCallback);
        }
        else
        {
            Navigator.DidStopUserGesture();
        }
    }
}

/// <summary>
/// Ports Flutter's private <c>_CupertinoSheetScrollController</c>: a scroll controller whose position hands
/// drags at the top of the scrollable over to the sheet.
/// </summary>
internal sealed class CupertinoSheetScrollController : ScrollController
{
    private readonly Action _onDragStart;
    private readonly Action<double> _onDragUpdate;
    private readonly Action<double> _onDragEnd;
    private readonly Func<bool> _sheetIsDraggedDown;

    public CupertinoSheetScrollController(
        Action onDragStart,
        Action<double> onDragUpdate,
        Action<double> onDragEnd,
        Func<bool> sheetIsDraggedDown)
    {
        _onDragStart = onDragStart;
        _onDragUpdate = onDragUpdate;
        _onDragEnd = onDragEnd;
        _sheetIsDraggedDown = sheetIsDraggedDown;
    }

    public override ScrollPosition CreateScrollPosition(
        ScrollPhysics physics,
        IScrollContext context,
        ScrollPosition? oldPosition)
    {
        return new CupertinoSheetScrollPosition(
            physics.ApplyTo(new AlwaysScrollableScrollPhysics()),
            context,
            oldPosition,
            _onDragStart,
            _onDragUpdate,
            _onDragEnd,
            _sheetIsDraggedDown);
    }
}

/// <summary>
/// Ports Flutter's private <c>_CupertinoSheetScrollPosition</c>. Dart's <c>_ballisticControllers</c> set is
/// never filled there, so its loops have no counterpart here.
/// </summary>
internal sealed class CupertinoSheetScrollPosition : ScrollPositionWithSingleContext
{
    private readonly Action _onDragStart;
    private readonly Action<double> _onDragUpdate;
    private readonly Action<double> _onDragEnd;
    private readonly Func<bool> _sheetIsDraggedDown;
    private Action? _dragCancelCallback;

    public CupertinoSheetScrollPosition(
        ScrollPhysics physics,
        IScrollContext context,
        ScrollPosition? oldPosition,
        Action onDragStart,
        Action<double> onDragUpdate,
        Action<double> onDragEnd,
        Func<bool> sheetIsDraggedDown) : base(
        physics,
        context,
        initialPixels: 0.0,
        oldPosition: oldPosition)
    {
        _onDragStart = onDragStart;
        _onDragUpdate = onDragUpdate;
        _onDragEnd = onDragEnd;
        _sheetIsDraggedDown = sheetIsDraggedDown;
    }

    private bool ListShouldScroll => Pixels > 0.0;

    public override void Absorb(ScrollPosition other)
    {
        base.Absorb(other);
        DebugAssertions.Assert(_dragCancelCallback is null);
        if (other is CupertinoSheetScrollPosition { _dragCancelCallback: not null } sheetPosition)
        {
            _dragCancelCallback = sheetPosition._dragCancelCallback;
            sheetPosition._dragCancelCallback = null;
        }
    }

    public override void ApplyUserOffset(double delta)
    {
        _onDragStart();
        if (!ListShouldScroll && (delta > 0.0 || _sheetIsDraggedDown()))
        {
            _onDragUpdate(delta);
        }
        else
        {
            base.ApplyUserOffset(delta);
        }
    }

    public override void GoBallistic(double velocity)
    {
        if (velocity == 0.0
            || (velocity < 0.0 && ListShouldScroll)
            || (velocity > 0.0 && Pixels != MaxScrollExtent))
        {
            _onDragEnd(0.0);
            base.GoBallistic(velocity);
            return;
        }

        // Scrollable expects that we will dispose of its current _dragCancelCallback.
        _dragCancelCallback?.Invoke();
        _dragCancelCallback = null;

        if (velocity < 0.0 && !ListShouldScroll)
        {
            _onDragEnd(velocity);
            base.GoBallistic(0.0);
            return;
        }

        _onDragEnd(0.0);
        base.GoBallistic(velocity);
    }

    public override ScrollDragController Drag(DragStartDetails details, Action? dragCancelCallback = null)
    {
        // Save this so we can call it later if we have to goBallistic on our own.
        _dragCancelCallback = dragCancelCallback;
        return base.Drag(details, dragCancelCallback);
    }
}

/// <summary>
/// Ports Flutter's private <c>_CupertinoDraggableScrollableSheet</c>: owns the scroll controller that
/// coordinates scrollable content with dragging the sheet.
/// </summary>
internal sealed class CupertinoDraggableScrollableSheet : StatefulWidget
{
    public CupertinoDraggableScrollableSheet(
        Func<bool> enabledCallback,
        Func<CupertinoDragGestureController> onStartPopGesture,
        ScrollableWidgetBuilder builder)
    {
        EnabledCallback = enabledCallback;
        OnStartPopGesture = onStartPopGesture;
        Builder = builder;
    }

    public ScrollableWidgetBuilder Builder { get; }

    public Func<bool> EnabledCallback { get; }

    public Func<CupertinoDragGestureController> OnStartPopGesture { get; }

    public override State CreateState() => new CupertinoDraggableScrollableSheetState();
}

/// <summary>Ports Flutter's private <c>_CupertinoDraggableScrollableSheetState</c>.</summary>
internal sealed class CupertinoDraggableScrollableSheetState : State<CupertinoDraggableScrollableSheet>
{
    private CupertinoSheetScrollController _scrollController = null!;
    private CupertinoDragGestureController? _dragGestureController;

        public override void InitState()
    {
        base.InitState();
        _scrollController = new CupertinoSheetScrollController(
            onDragStart: DragStart,
            onDragUpdate: DragUpdate,
            onDragEnd: HandleDragEnd,
            sheetIsDraggedDown: () => _dragGestureController?.IsDragged() ?? false);
    }

    public override void Dispose()
    {
        CupertinoDragGestureController.StopGestureAfterFrame(ref _dragGestureController);
        _scrollController.Dispose();
        base.Dispose();
    }

    private void DragStart()
    {
        DebugAssertions.Assert(Mounted);
        _dragGestureController ??= Widget.OnStartPopGesture();
    }

    private void DragUpdate(double delta)
    {
        DebugAssertions.Assert(Mounted);
        if (_dragGestureController is { } controller)
        {
            double sheetHeight = CupertinoSheetConstants.SheetHeightOf(Context);
            controller.DragUpdate(
                delta / (sheetHeight - (sheetHeight * CupertinoSheetConstants.TopGapRatio)),
                upController: null);
        }
    }

    private void HandleDragEnd(double velocity)
    {
        DebugAssertions.Assert(Mounted);
        if (_dragGestureController is { } controller)
        {
            controller.DragEnd(-velocity / CupertinoSheetConstants.SheetHeightOf(Context), upController: null);
            _dragGestureController = null;
        }
    }

    public override Widget Build(BuildContext context) => Widget.Builder(context, _scrollController);
}

/// <summary>Helpers corresponding to Dart's top-level <c>showCupertinoSheet</c> function.</summary>
public static class CupertinoSheets
{
    public static Task<T?> ShowCupertinoSheet<T>(
        BuildContext context,
        WidgetBuilder? pageBuilder = null,
        WidgetBuilder? builder = null,
        ScrollableWidgetBuilder? scrollableBuilder = null,
        bool useNestedNavigation = false,
        bool enableDrag = true,
        RouteSettings? settings = null,
        double? topGap = null,
        bool showDragHandle = false,
        bool hasPlatformViews = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        DebugAssertions.Assert(topGap is null or (>= 0.0 and <= 0.9), "topGap must be between 0.0 and 0.9.");
        DebugAssertions.Assert(
            pageBuilder is not null || builder is not null || scrollableBuilder is not null,
            "A pageBuilder, builder, or scrollableBuilder is required.");
        DebugAssertions.Assert(
            scrollableBuilder is null || (pageBuilder is null && builder is null),
            "scrollableBuilder must be the only builder when provided.");

        WidgetBuilder? effectiveBuilder = builder ?? pageBuilder;
        ScrollableWidgetBuilder? routeScrollableBuilder = scrollableBuilder;
        if (useNestedNavigation)
        {
            var nestedNavigatorKey = new LabeledGlobalKey<NavigatorState>("CupertinoSheet nested navigator");
            WidgetBuilder? nestedBuilder = effectiveBuilder;
            ScrollableWidgetBuilder? nestedScrollableBuilder = scrollableBuilder;
            routeScrollableBuilder = (_, controller) =>
            {
                WidgetBuilder contentBuilder = nestedScrollableBuilder is not null
                    ? contentContext => nestedScrollableBuilder(contentContext, controller)
                    : nestedBuilder!;
                return new NavigatorPopHandler<object?>(
                    onPopWithResult: _ => nestedNavigatorKey.CurrentState!.MaybePop(),
                    child: new Navigator(
                        key: nestedNavigatorKey,
                        initialRoute: "/",
                        onGenerateInitialRoutes: (_, _) =>
                        [
                            new CupertinoPageRoute<object?>(pageContext => new PopScope<object?>(
                                canPop: false,
                                onPopInvokedWithResult: (didPop, result) =>
                                {
                                    if (didPop)
                                    {
                                        return;
                                    }

                                    Navigator.Of(pageContext, rootNavigator: true).Pop(result);
                                },
                                child: contentBuilder(pageContext))),
                        ]));
            };
            effectiveBuilder = null;
        }

        var route = new CupertinoSheetRoute<T>(
            builder: effectiveBuilder,
            scrollableBuilder: routeScrollableBuilder,
            enableDrag: enableDrag,
            settings: settings,
            topGap: topGap,
            hasPlatformViews: hasPlatformViews,
            showDragHandle: showDragHandle);
        Navigator.Of(context, rootNavigator: true).Push(route);
        return route.Popped;
    }
}
