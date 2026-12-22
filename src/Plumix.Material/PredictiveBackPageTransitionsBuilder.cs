using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/predictive_back_page_transitions_builder.dart

/// <summary>
/// Used by <see cref="PageTransitionsTheme"/> to define a <see cref="MaterialPageRoute{T}"/> page transition
/// animation that looks like the default page transition used on Android U and above when using predictive back:
/// the "Shared Element" transition while the gesture runs, the fade-forwards transition otherwise.
/// </summary>
public class PredictiveBackPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary>Creates a builder that matches Android U's predictive back transition.</summary>
    public PredictiveBackPageTransitionsBuilder(Color? fallbackColor = null, bool allowSnapshotting = true)
    {
        FallbackColor = fallbackColor;
        AllowSnapshotting = allowSnapshotting;
    }

    /// <summary>
    /// Whether page transitions will prefer to animate a snapshot of the entering and exiting routes. Defaults
    /// to true.
    /// </summary>
    public bool AllowSnapshotting { get; }

    /// <summary>
    /// The color of the scrim (background) when the predictive back transition is not supported;
    /// <see langword="null"/> uses <see cref="ColorScheme.Surface"/>.
    /// </summary>
    public Color? FallbackColor { get; }

    public override TimeSpan TransitionDuration =>
        TimeSpan.FromMilliseconds(FadeForwardsPageTransitionsBuilder.TransitionMilliseconds);

    public override Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => new PredictiveBackGestureDetector(
        route: route,
        builder: (builderContext, phase, startBackEvent, currentBackEvent) =>
        {
            // Only do a predictive back transition when the user is performing a pop gesture. Otherwise, for
            // things like button presses or other programmatic navigation, fall back to
            // FadeForwardsPageTransitionsBuilder.
            if (route.PopGestureInProgress)
            {
                return new PredictiveBackSharedElementPageTransition(
                    isDelegatedTransition: true,
                    animation: animation,
                    phase: phase,
                    secondaryAnimation: secondaryAnimation,
                    startBackEvent: startBackEvent,
                    currentBackEvent: currentBackEvent,
                    child: child);
            }

            return new FadeForwardsPageTransitionsBuilder(
                allowSnapshotting: AllowSnapshotting,
                backgroundColor: FallbackColor).BuildTransitions(
                route,
                builderContext,
                animation,
                secondaryAnimation,
                child);
        });
}

/// <summary>
/// Used by <see cref="PageTransitionsTheme"/> to define a <see cref="MaterialPageRoute{T}"/> page transition
/// animation that looks like the "Full screen" predictive back transition of Android U.
/// </summary>
public class PredictiveBackFullscreenPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary>Creates a builder that matches Android U's full screen predictive back transition.</summary>
    public PredictiveBackFullscreenPageTransitionsBuilder(Color? fallbackColor = null)
    {
        FallbackColor = fallbackColor;
    }

    /// <inheritdoc cref="PredictiveBackPageTransitionsBuilder.FallbackColor"/>
    public Color? FallbackColor { get; }

    public override Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => new PredictiveBackGestureDetector(
        route: route,
        builder: (builderContext, phase, _, _) =>
        {
            // Only do a predictive back transition when the user is performing a pop gesture. Otherwise, for
            // things like button presses or other programmatic navigation, fall back to
            // ZoomPageTransitionsBuilder.
            if (route.PopGestureInProgress)
            {
                return new PredictiveBackFullscreenPageTransition(
                    animation: animation,
                    secondaryAnimation: secondaryAnimation,
                    getIsCurrent: () => route.IsCurrent,
                    phase: phase,
                    child: child);
            }

            return new ZoomPageTransitionsBuilder(backgroundColor: FallbackColor).BuildTransitions(
                route,
                builderContext,
                animation,
                secondaryAnimation,
                child);
        });
}

/// <summary>Dart's private <c>_PredictiveBackGestureDetectorWidgetBuilder</c>.</summary>
internal delegate Widget PredictiveBackGestureDetectorWidgetBuilder(
    BuildContext context,
    PredictiveBackPhase phase,
    PredictiveBackEvent? startBackEvent,
    PredictiveBackEvent? currentBackEvent);

/// <summary>Dart's private <c>_PredictiveBackPhase</c>: the phases of a predictive back gesture.</summary>
internal enum PredictiveBackPhase
{
    /// <summary>There is no predictive back gesture in progress.</summary>
    Idle,

    /// <summary>The user has just started a back gesture.</summary>
    Start,

    /// <summary>The user is continuing the back gesture.</summary>
    Update,

    /// <summary>The user has completed the back gesture, and the route pops.</summary>
    Commit,

    /// <summary>The user has canceled the back gesture, and the route remains.</summary>
    Cancel,
}

/// <summary>Dart's private <c>_PredictiveBackGestureDetector</c>.</summary>
internal sealed class PredictiveBackGestureDetector : StatefulWidget
{
    public PredictiveBackGestureDetector(PageRoute route, PredictiveBackGestureDetectorWidgetBuilder builder)
    {
        Route = route;
        Builder = builder;
    }

    public PredictiveBackGestureDetectorWidgetBuilder Builder { get; }

    public PageRoute Route { get; }

    public override State CreateState() => new PredictiveBackGestureDetectorState();
}

internal sealed class PredictiveBackGestureDetectorState : State<PredictiveBackGestureDetector>, WidgetsBindingObserver
{
    private PredictiveBackPhase _phase = PredictiveBackPhase.Idle;
    private PredictiveBackEvent? _startBackEvent;
    private PredictiveBackEvent? _currentBackEvent;

    /// <summary>True when the predictive back gesture is enabled.</summary>
    private bool IsEnabled => Widget.Route.IsCurrent && Widget.Route.PopGestureEnabled;

    private PredictiveBackPhase Phase
    {
        get => _phase;
        set
        {
            if (_phase != value && Mounted)
            {
                SetState(() => _phase = value);
            }
        }
    }

    /// <summary>The back event when the gesture first started.</summary>
    private PredictiveBackEvent? StartBackEvent
    {
        get => _startBackEvent;
        set
        {
            if (_startBackEvent != value && Mounted)
            {
                SetState(() => _startBackEvent = value);
            }
        }
    }

    /// <summary>The most recent back event during the gesture.</summary>
    private PredictiveBackEvent? CurrentBackEvent
    {
        get => _currentBackEvent;
        set
        {
            if (_currentBackEvent != value && Mounted)
            {
                SetState(() => _currentBackEvent = value);
            }
        }
    }

    public bool HandleStartBackGesture(PredictiveBackEvent backEvent)
    {
        Phase = PredictiveBackPhase.Start;
        bool gestureInProgress = !backEvent.IsButtonEvent && IsEnabled;
        if (!gestureInProgress)
        {
            return false;
        }

        Widget.Route.HandleStartBackGesture(progress: 1 - backEvent.Progress);
        CurrentBackEvent = backEvent;
        StartBackEvent = backEvent;
        return true;
    }

    public void HandleUpdateBackGestureProgress(PredictiveBackEvent backEvent)
    {
        Phase = PredictiveBackPhase.Update;

        Widget.Route.HandleUpdateBackGestureProgress(progress: 1 - backEvent.Progress);
        CurrentBackEvent = backEvent;
    }

    public void HandleCancelBackGesture()
    {
        Phase = PredictiveBackPhase.Cancel;

        Widget.Route.HandleCancelBackGesture();
        CurrentBackEvent = null;
        StartBackEvent = null;
    }

    public void HandleCommitBackGesture()
    {
        Phase = PredictiveBackPhase.Commit;

        Widget.Route.HandleCommitBackGesture();
        CurrentBackEvent = null;
        StartBackEvent = null;
    }

    public override void InitState()
    {
        base.InitState();
        WidgetsBinding.Instance.AddObserver(this);
    }

    public override void Dispose()
    {
        WidgetsBinding.Instance.RemoveObserver(this);
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        PredictiveBackPhase effectivePhase = Widget.Route.PopGestureInProgress ? Phase : PredictiveBackPhase.Idle;
        return Widget.Builder(context, effectivePhase, StartBackEvent, CurrentBackEvent);
    }
}

/// <summary>
/// Dart's private <c>_PredictiveBackSharedElementPageTransition</c>: Android's predictive back page transition
/// where the page follows the finger, then shrinks away (or springs back) on release.
/// </summary>
internal sealed class PredictiveBackSharedElementPageTransition : StatefulWidget
{
    public PredictiveBackSharedElementPageTransition(
        bool isDelegatedTransition,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        PredictiveBackPhase phase,
        PredictiveBackEvent? startBackEvent,
        PredictiveBackEvent? currentBackEvent,
        Widget child)
    {
        IsDelegatedTransition = isDelegatedTransition;
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        Phase = phase;
        StartBackEvent = startBackEvent;
        CurrentBackEvent = currentBackEvent;
        Child = child;
    }

    public bool IsDelegatedTransition { get; }

    public Animation<double> Animation { get; }

    public Animation<double> SecondaryAnimation { get; }

    public PredictiveBackPhase Phase { get; }

    public PredictiveBackEvent? StartBackEvent { get; }

    public PredictiveBackEvent? CurrentBackEvent { get; }

    public Widget Child { get; }

    public override State CreateState() => new PredictiveBackSharedElementPageTransitionState();
}

internal sealed class PredictiveBackSharedElementPageTransitionState : State<PredictiveBackSharedElementPageTransition>
{
    // Constants as per the motion specs:
    // https://developer.android.com/design/ui/mobile/guides/patterns/predictive-back#motion-specs
    private const double MinScale = 0.90;
    private const double DivisionFactor = 20.0;
    private const double Margin = 8.0;
    private const double YPositionFactor = 0.1;

    // The duration of the commit transition. This is not the same as PredictiveBackPageTransitionsBuilder's
    // duration, which is the duration of widget.Animation, so Interval is used.
    private const int CommitMilliseconds = 400;
    private static readonly Curve MotionCurve = Curves.EaseInOutCubicEmphasized;
    private static readonly Interval CommitInterval = new(
        0.0,
        (double)CommitMilliseconds / FadeForwardsPageTransitionsBuilder.TransitionMilliseconds,
        curve: MotionCurve);

    // Ideally this would match the curvature of the physical Android device being used.
    internal const double DeviceBorderRadius = 32.0;

    // Since we don't know the device border radius, this provides a smooth transition from the default radius to
    // the actual radius.
    private readonly Tween<double> _borderRadiusTween = new(begin: 0.0, end: DeviceBorderRadius);

    // The route fades out after commit.
    private readonly Tween<double> _opacityTween = new(begin: 1.0, end: 0.0);

    // The route shrinks during the gesture and animates back to normal after commit.
    private readonly Tween<double> _scaleTween = new(begin: 1.0, end: MinScale);

    // An animation that stays constant at zero before the commit, and after the commit goes from zero to one.
    private readonly ProxyAnimation _commitAnimation = new();

    // An animation that increases from zero to a maximum of one before the commit, and after the commit
    // decreases back to zero.
    private readonly ProxyAnimation _bounceAnimation = new();
    private double _lastBounceAnimationValue;

    // An animation that proxies to the widget's animation before the commit and to a curved animation after.
    private readonly ProxyAnimation _animation = new();

    // The same as widget.Animation but with a curve applied.
    private CurvedAnimation? _curvedAnimation;

    // The reverse of _curvedAnimation.
    private CurvedAnimation? _curvedAnimationReversed;

    private Animation<Offset> _positionAnimation = null!;

    private Offset _lastDrag = Offset.Zero;

    // This isn't done as an animation because it's based on the vertical drag amount, not the progression of the
    // back gesture like widget.Animation is.
    private double GetYShiftPosition(double screenHeight)
    {
        double startTouchY = Widget.StartBackEvent?.TouchOffset?.Dy ?? 0;
        double currentTouchY = Widget.CurrentBackEvent?.TouchOffset?.Dy ?? 0;

        double yShiftMax = (screenHeight / DivisionFactor) - Margin;

        double rawYShift = currentTouchY - startTouchY;
        double easedYShift =
            // This curve was eyeballed on a Pixel 9 running Android 16.
            Curves.EaseOut.Transform(Math.Clamp(Math.Abs(rawYShift) / screenHeight, 0.0, 1.0))
            * Math.Sign(rawYShift)
            * yShiftMax;

        return Math.Clamp(easedYShift, -yShiftMax, yShiftMax);
    }

    private void UpdateAnimations(Size screenSize)
    {
        _animation.Parent = Widget.Phase == PredictiveBackPhase.Commit
            ? _curvedAnimationReversed
            : Widget.Animation;

        _bounceAnimation.Parent = Widget.Phase == PredictiveBackPhase.Commit
            ? new Tween<double>(begin: 0.0, end: _lastBounceAnimationValue).Animate(_curvedAnimation!)
            : new ReverseAnimation(Widget.Animation);

        _commitAnimation.Parent = Widget.Phase == PredictiveBackPhase.Commit
            ? _animation
            : AnimationConstants.KAlwaysDismissedAnimation;

        double xShift = (screenSize.Width / DivisionFactor) - Margin;
        _positionAnimation = _animation.Drive(Widget.Phase == PredictiveBackPhase.Commit
            ? new Tween<Offset>(
                begin: _lastDrag,
                end: new Offset(screenSize.Height * YPositionFactor, 0.0))
            : new Tween<Offset>(
                // The y position before commit is given by the vertical drag, not by an animation.
                begin: Widget.CurrentBackEvent?.SwipeEdge == SwipeEdge.Right
                    ? new Offset(-xShift, GetYShiftPosition(screenSize.Height))
                    : new Offset(xShift, GetYShiftPosition(screenSize.Height)),
                end: Offset.Zero));
    }

    private void UpdateCurvedAnimations()
    {
        _curvedAnimation?.Dispose();
        _curvedAnimationReversed?.Dispose();
        _curvedAnimation = new CurvedAnimation(parent: Widget.Animation, curve: CommitInterval);
        _curvedAnimationReversed = new CurvedAnimation(
            parent: new ReverseAnimation(Widget.Animation),
            curve: CommitInterval);
    }

    public override void DidUpdateWidget(PredictiveBackSharedElementPageTransition oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        if (!ReferenceEquals(Widget.Animation, oldWidget.Animation))
        {
            UpdateCurvedAnimations();
        }

        if (Widget.Phase != oldWidget.Phase && Widget.Phase == PredictiveBackPhase.Commit)
        {
            UpdateAnimations(MediaQuery.SizeOf(Context));
        }
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        UpdateCurvedAnimations();
        UpdateAnimations(MediaQuery.SizeOf(Context));
    }

    public override void Dispose()
    {
        _curvedAnimation!.Dispose();
        _curvedAnimationReversed!.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new AnimatedBuilder(
        animation: Widget.Animation,
        builder: (builderContext, child) =>
        {
            _lastBounceAnimationValue = _bounceAnimation.Value;
            Offset offset = Widget.Phase == PredictiveBackPhase.Commit
                ? _positionAnimation.Value
                : _lastDrag = new Offset(
                    _positionAnimation.Value.Dx,
                    GetYShiftPosition(MediaQuery.HeightOf(builderContext)));
            return Transform.Scale(
                scale: _scaleTween.Evaluate(_bounceAnimation),
                child: Transform.Translate(
                    offset: offset,
                    child: new Opacity(
                        opacity: _opacityTween.Evaluate(_commitAnimation),
                        child: new ClipRRect(
                            borderRadius: MediaQuery.DisplayCornerRadiiOf(builderContext)
                                          ?? BorderRadius.Circular(_borderRadiusTween.Evaluate(_bounceAnimation)),
                            child: child))));
        },
        child: Widget.Child);
}

/// <summary>
/// Dart's private <c>_PredictiveBackFullscreenPageTransition</c>: Android's predictive back page transition for
/// full screen surfaces.
/// </summary>
internal sealed class PredictiveBackFullscreenPageTransition : StatefulWidget
{
    public PredictiveBackFullscreenPageTransition(
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Func<bool> getIsCurrent,
        PredictiveBackPhase phase,
        Widget child)
    {
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        GetIsCurrent = getIsCurrent;
        Phase = phase;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public Animation<double> SecondaryAnimation { get; }

    public PredictiveBackPhase Phase { get; }

    public Func<bool> GetIsCurrent { get; }

    public Widget Child { get; }

    public override State CreateState() => new PredictiveBackFullscreenPageTransitionState();
}

internal sealed class PredictiveBackFullscreenPageTransitionState : State<PredictiveBackFullscreenPageTransition>
{
    // These values were eyeballed to match the Android spec for the Full screen page transition:
    // https://developer.android.com/design/ui/mobile/guides/patterns/predictive-back#full-screen-surfaces
    private const double ScaleStart = 1.0;
    private const double ScaleCommit = 0.95;
    private const double OpacityFullyOpened = 1.0;
    private const double OpacityStartTransition = 0.95;
    private const double CommitAt = 0.65;
    private const double WeightPreCommit = CommitAt;
    private const double WeightPostCommit = 1 - WeightPreCommit;
    private const double ScreenWidthDivisionFactor = 20.0;
    private const double XShiftAdjustment = 8.0;
    private static readonly TimeSpan CommitDuration = TimeSpan.FromMilliseconds(100);

    private readonly Animatable<double> _primaryOpacityTween = new Tween<double>(
        begin: OpacityStartTransition,
        end: OpacityFullyOpened);

    private readonly Animatable<double> _primaryScaleTween = Sequence<double>(
        new Tween<double>(begin: ScaleStart, end: ScaleStart),
        new Tween<double>(begin: ScaleCommit, end: ScaleStart));

    private readonly ConstantTween<double> _secondaryScaleTweenCurrent = new(ScaleStart);

    private readonly TweenSequence<double> _secondaryTweenScale = Sequence<double>(
        new Tween<double>(begin: ScaleCommit, end: ScaleStart),
        new Tween<double>(begin: ScaleStart, end: ScaleStart));

    private readonly ConstantTween<double> _secondaryOpacityTweenCurrent = new(OpacityFullyOpened);

    private readonly TweenSequence<double> _secondaryOpacityTween = Sequence<double>(
        new Tween<double>(begin: OpacityFullyOpened, end: OpacityStartTransition),
        new Tween<double>(begin: OpacityFullyOpened, end: OpacityFullyOpened));

    private Animatable<Offset> _primaryPositionTween = null!;
    private Animatable<Offset> _secondaryPositionTween = null!;
    private Animatable<Offset> _secondaryCurrentPositionTween = null!;

    // Every sequence of this transition splits at the commit threshold.
    private static TweenSequence<T> Sequence<T>(Animatable<T> preCommit, Animatable<T> postCommit) => new(
    [
        new TweenSequenceItem<T>(tween: preCommit, weight: WeightPreCommit),
        new TweenSequenceItem<T>(tween: postCommit, weight: WeightPostCommit),
    ]);

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        double screenWidth = MediaQuery.WidthOf(Context);
        double xShift = (screenWidth / ScreenWidthDivisionFactor) - XShiftAdjustment;
        _primaryPositionTween = Sequence<Offset>(
            new Tween<Offset>(begin: Offset.Zero, end: Offset.Zero),
            new Tween<Offset>(begin: new Offset(xShift, 0.0), end: Offset.Zero));

        _secondaryCurrentPositionTween = new ConstantTween<Offset>(Offset.Zero);
        _secondaryPositionTween = new Tween<Offset>(begin: new Offset(xShift, 0.0), end: Offset.Zero);
    }

    private Widget SecondaryAnimatedBuilder(BuildContext context, Widget? child)
    {
        bool isCurrent = Widget.GetIsCurrent();
        Animatable<Offset> position = isCurrent ? _secondaryCurrentPositionTween : _secondaryPositionTween;
        Animatable<double> scale = isCurrent ? _secondaryScaleTweenCurrent : _secondaryTweenScale;
        Animatable<double> opacity = isCurrent ? _secondaryOpacityTweenCurrent : _secondaryOpacityTween;

        return Transform.Translate(
            offset: position.Evaluate(Widget.SecondaryAnimation),
            child: Transform.Scale(
                scale: scale.Evaluate(Widget.SecondaryAnimation),
                child: new Opacity(opacity: opacity.Evaluate(Widget.SecondaryAnimation), child: child)));
    }

    private Widget PrimaryAnimatedBuilder(BuildContext context, Widget? child) => Transform.Translate(
        offset: _primaryPositionTween.Evaluate(Widget.Animation),
        child: Transform.Scale(
            scale: _primaryScaleTween.Evaluate(Widget.Animation),
            child: new Opacity(
                opacity: _primaryOpacityTween.Evaluate(Widget.Animation),
                child: new AnimatedOpacity(
                    opacity: Widget.Phase == PredictiveBackPhase.Commit || Widget.Animation.Value < CommitAt
                        ? 0.0
                        : 1.0,
                    duration: CommitDuration,
                    child: child))));

    public override Widget Build(BuildContext context) => new AnimatedBuilder(
        animation: Widget.SecondaryAnimation,
        builder: SecondaryAnimatedBuilder,
        child: new AnimatedBuilder(
            animation: Widget.Animation,
            builder: PrimaryAnimatedBuilder,
            child: new ClipRRect(
                borderRadius: MediaQuery.DisplayCornerRadiiOf(context)
                              ?? BorderRadius.Circular(
                                  PredictiveBackSharedElementPageTransitionState.DeviceBorderRadius),
                child: Widget.Child)));
}
