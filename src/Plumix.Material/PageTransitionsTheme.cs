using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/page_transitions_theme.dart

/// <summary>
/// Dart's private <c>_ZoomPageTransition</c>: zooms and fades a new page in, zooming out the previous page.
/// This transition is designed to match the Android Q activity transition.
/// </summary>
internal sealed class ZoomPageTransition : StatelessWidget
{
    // A curve sequence that is similar to the 'fastOutExtraSlowIn' curve used in the native transition.
    internal static readonly IReadOnlyList<TweenSequenceItem<double>> FastOutExtraSlowInTweenSequenceItems =
    [
        new TweenSequenceItem<double>(
            tween: new Tween<double>(begin: 0.0, end: 0.4)
                .Chain(new CurveTween(new Cubic(0.05, 0.0, 0.133333, 0.06))),
            weight: 0.166666),
        new TweenSequenceItem<double>(
            tween: new Tween<double>(begin: 0.4, end: 1.0)
                .Chain(new CurveTween(new Cubic(0.208333, 0.82, 0.25, 1.0))),
            weight: 1.0 - 0.166666),
    ];

    internal static readonly TweenSequence<double> ScaleCurveSequence = new(FastOutExtraSlowInTweenSequenceItems);

    public ZoomPageTransition(
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        bool allowEnterRouteSnapshotting,
        Color? backgroundColor = null,
        Widget? child = null)
    {
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        AllowSnapshotting = allowSnapshotting;
        AllowEnterRouteSnapshotting = allowEnterRouteSnapshotting;
        BackgroundColor = backgroundColor;
        Child = child;
    }

    /// <summary>The animation that drives the <see cref="Child"/>'s entrance and exit.</summary>
    public Animation<double> Animation { get; }

    /// <summary>The animation that transitions <see cref="Child"/> when new content is pushed on top of it.</summary>
    public Animation<double> SecondaryAnimation { get; }

    /// <summary>Whether the <see cref="SnapshotWidget"/> will be used.</summary>
    public bool AllowSnapshotting { get; }

    /// <summary>The color of the scrim (background) that fades in and out during the transition.</summary>
    public Color? BackgroundColor { get; }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget? Child { get; }

    /// <summary>Whether to enable snapshotting on the entering route during the transition animation.</summary>
    public bool AllowEnterRouteSnapshotting { get; }

    public override Widget Build(BuildContext context)
    {
        Color enterTransitionBackgroundColor = BackgroundColor ?? Theme.Of(context).ColorScheme.Surface;
        return new DualTransitionBuilder(
            animation: Animation,
            forwardBuilder: (_, animation, child) => new ZoomEnterTransition(
                animation: animation,
                allowSnapshotting: AllowSnapshotting && AllowEnterRouteSnapshotting,
                backgroundColor: enterTransitionBackgroundColor,
                child: child),
            reverseBuilder: (_, animation, child) => new ZoomExitTransition(
                animation: animation,
                allowSnapshotting: AllowSnapshotting,
                reverse: true,
                child: child),
            child: ZoomPageTransitionsBuilder.SnapshotAwareDelegatedTransition(
                context,
                Animation,
                SecondaryAnimation,
                Child,
                AllowSnapshotting,
                AllowEnterRouteSnapshotting,
                enterTransitionBackgroundColor));
    }
}

/// <summary>Dart's private <c>_ZoomEnterTransition</c>.</summary>
internal sealed class ZoomEnterTransition : StatefulWidget
{
    public ZoomEnterTransition(
        Animation<double> animation,
        bool allowSnapshotting,
        Color backgroundColor,
        bool reverse = false,
        Widget? child = null)
    {
        Animation = animation;
        AllowSnapshotting = allowSnapshotting;
        BackgroundColor = backgroundColor;
        Reverse = reverse;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public Widget? Child { get; }

    public bool AllowSnapshotting { get; }

    public bool Reverse { get; }

    public Color BackgroundColor { get; }

    public override State CreateState() => new ZoomEnterTransitionState();
}

internal sealed class ZoomEnterTransitionState : ZoomTransitionBase<ZoomEnterTransition>
{
    internal static readonly Animatable<double> FadeInTransition =
        new Tween<double>(begin: 0.0, end: 1.00).Chain(new CurveTween(new Interval(0.125, 0.250)));

    internal static readonly Animatable<double> ScaleDownTransition =
        new Tween<double>(begin: 1.10, end: 1.00).Chain(ZoomPageTransition.ScaleCurveSequence);

    internal static readonly Animatable<double> ScaleUpTransition =
        new Tween<double>(begin: 0.85, end: 1.00).Chain(ZoomPageTransition.ScaleCurveSequence);

    internal static readonly Animatable<double> ScrimOpacityTween =
        new Tween<double>(begin: 0.0, end: 0.60).Chain(new CurveTween(new Interval(0.2075, 0.4175)));

    private ZoomEnterTransitionPainter _delegate = null!;

    // Snapshotting is disabled on the web: its backends share one thread between UI and raster work, which
    // diminishes the impact of this performance improvement.
    protected override bool UseSnapshot => !Constants.KIsWeb && Widget.AllowSnapshotting;

    private void UpdateAnimations()
    {
        FadeTransition = Widget.Reverse
            ? AnimationConstants.KAlwaysCompleteAnimation
            : FadeInTransition.Animate(Widget.Animation);
        ScaleTransition = (Widget.Reverse ? ScaleDownTransition : ScaleUpTransition).Animate(Widget.Animation);
        Widget.Animation.AddListener(OnAnimationValueChange);
        Widget.Animation.AddStatusListener(OnAnimationStatusChange);
    }

    private ZoomEnterTransitionPainter CreatePainter() => new(
        reverse: Widget.Reverse,
        fade: FadeTransition,
        scale: ScaleTransition,
        animation: Widget.Animation,
        backgroundColor: Widget.BackgroundColor);

    public override void InitState()
    {
        UpdateAnimations();
        _delegate = CreatePainter();
        base.InitState();
    }

    public override void DidUpdateWidget(ZoomEnterTransition oldWidget)
    {
        if (oldWidget.Reverse != Widget.Reverse || !ReferenceEquals(oldWidget.Animation, Widget.Animation))
        {
            oldWidget.Animation.RemoveListener(OnAnimationValueChange);
            oldWidget.Animation.RemoveStatusListener(OnAnimationStatusChange);
            UpdateAnimations();
            _delegate.Dispose();
            _delegate = CreatePainter();
        }

        base.DidUpdateWidget(oldWidget);
    }

    public override void Dispose()
    {
        Widget.Animation.RemoveListener(OnAnimationValueChange);
        Widget.Animation.RemoveStatusListener(OnAnimationStatusChange);
        _delegate.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new SnapshotWidget(
        painter: _delegate,
        controller: Controller,
        mode: SnapshotMode.Permissive,
        autoresize: true,
        child: Widget.Child);
}

/// <summary>Dart's private <c>_ZoomExitTransition</c>.</summary>
internal sealed class ZoomExitTransition : StatefulWidget
{
    public ZoomExitTransition(
        Animation<double> animation,
        bool allowSnapshotting,
        bool reverse = false,
        Widget? child = null)
    {
        Animation = animation;
        AllowSnapshotting = allowSnapshotting;
        Reverse = reverse;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public bool AllowSnapshotting { get; }

    public bool Reverse { get; }

    public Widget? Child { get; }

    public override State CreateState() => new ZoomExitTransitionState();
}

internal sealed class ZoomExitTransitionState : ZoomTransitionBase<ZoomExitTransition>
{
    internal static readonly Animatable<double> FadeOutTransition =
        new Tween<double>(begin: 1.0, end: 0.0).Chain(new CurveTween(new Interval(0.0825, 0.2075)));

    internal static readonly Animatable<double> ScaleUpTransition =
        new Tween<double>(begin: 1.00, end: 1.05).Chain(ZoomPageTransition.ScaleCurveSequence);

    internal static readonly Animatable<double> ScaleDownTransition =
        new Tween<double>(begin: 1.00, end: 0.90).Chain(ZoomPageTransition.ScaleCurveSequence);

    private ZoomExitTransitionPainter _delegate = null!;

    // See ZoomEnterTransitionState.UseSnapshot.
    protected override bool UseSnapshot => !Constants.KIsWeb && Widget.AllowSnapshotting;

    private void UpdateAnimations()
    {
        FadeTransition = Widget.Reverse
            ? FadeOutTransition.Animate(Widget.Animation)
            : AnimationConstants.KAlwaysCompleteAnimation;
        ScaleTransition = (Widget.Reverse ? ScaleDownTransition : ScaleUpTransition).Animate(Widget.Animation);
        Widget.Animation.AddListener(OnAnimationValueChange);
        Widget.Animation.AddStatusListener(OnAnimationStatusChange);
    }

    private ZoomExitTransitionPainter CreatePainter() => new(
        reverse: Widget.Reverse,
        fade: FadeTransition,
        scale: ScaleTransition,
        animation: Widget.Animation);

    public override void InitState()
    {
        UpdateAnimations();
        _delegate = CreatePainter();
        base.InitState();
    }

    public override void DidUpdateWidget(ZoomExitTransition oldWidget)
    {
        if (oldWidget.Reverse != Widget.Reverse || !ReferenceEquals(oldWidget.Animation, Widget.Animation))
        {
            oldWidget.Animation.RemoveListener(OnAnimationValueChange);
            oldWidget.Animation.RemoveStatusListener(OnAnimationStatusChange);
            UpdateAnimations();
            _delegate.Dispose();
            _delegate = CreatePainter();
        }

        base.DidUpdateWidget(oldWidget);
    }

    public override void Dispose()
    {
        Widget.Animation.RemoveListener(OnAnimationValueChange);
        Widget.Animation.RemoveStatusListener(OnAnimationStatusChange);
        _delegate.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new SnapshotWidget(
        painter: _delegate,
        controller: Controller,
        mode: SnapshotMode.Permissive,
        autoresize: true,
        child: Widget.Child);
}

/// <summary>
/// Dart's private <c>_FadeForwardsPageTransition</c>: fades and slides a new page in from right to left while
/// the previous page fades and slides out. Designed to match the Android U activity transition.
/// </summary>
internal sealed class FadeForwardsPageTransition : StatelessWidget
{
    // The new page slides in from right to left.
    private static readonly Animatable<Offset> ForwardTranslationTween =
        new Tween<Offset>(begin: new Offset(0.25, 0.0), end: Offset.Zero)
            .Chain(new CurveTween(FadeForwardsPageTransitionsBuilder.TransitionCurve));

    // The old page slides back from left to right.
    private static readonly Animatable<Offset> BackwardTranslationTween =
        new Tween<Offset>(begin: Offset.Zero, end: new Offset(0.25, 0.0))
            .Chain(new CurveTween(FadeForwardsPageTransitionsBuilder.TransitionCurve));

    public FadeForwardsPageTransition(
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Color? backgroundColor = null,
        Widget? child = null)
    {
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        AllowSnapshotting = allowSnapshotting;
        BackgroundColor = backgroundColor;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public Animation<double> SecondaryAnimation { get; }

    /// <summary>
    /// Whether the <see cref="SnapshotWidget"/> will be used. When true, animations on both the outgoing and
    /// the incoming route are frozen during the transition for performance.
    /// </summary>
    public bool AllowSnapshotting { get; }

    public Color? BackgroundColor { get; }

    public Widget? Child { get; }

    public override Widget Build(BuildContext context) => new DualTransitionBuilder(
        animation: Animation,
        forwardBuilder: (_, animation, child) => new FadeTransition(
            opacity: FadeForwardsPageTransitionsBuilder.FadeInTransition.Animate(animation),
            child: new SlideTransition(
                position: ForwardTranslationTween.Animate(animation),
                child: new FadeForwardsSnapshot(
                    animation: animation,
                    allowSnapshotting: AllowSnapshotting,
                    child: child))),
        reverseBuilder: (_, animation, child) => new IgnorePointer(
            ignoring: animation.Status == AnimationStatus.Forward,
            child: new FadeTransition(
                opacity: FadeForwardsPageTransitionsBuilder.FadeOutTransition.Animate(animation),
                child: new SlideTransition(
                    position: BackwardTranslationTween.Animate(animation),
                    child: new FadeForwardsSnapshot(
                        animation: animation,
                        allowSnapshotting: AllowSnapshotting,
                        child: child)))),
        child: FadeForwardsPageTransitionsBuilder.SnapshotAwareDelegatedTransition(
            context,
            SecondaryAnimation,
            BackgroundColor,
            AllowSnapshotting,
            Child));
}

/// <summary>
/// Dart's private <c>_FadeForwardsSnapshot</c>: paints a snapshot of its child instead of the live child while
/// <see cref="Animation"/> is running, for performance purposes.
/// </summary>
/// <remarks>
/// The child is rasterized once at the start of the animation. On each following frame the enclosing
/// <see cref="FadeTransition"/> and <see cref="SlideTransition"/> only composite a single image, which can
/// absorb the opacity of the parent layer. Animations inside the child are frozen for the duration of the
/// transition, the same tradeoff <see cref="ZoomPageTransitionsBuilder"/> makes.
/// </remarks>
internal sealed class FadeForwardsSnapshot : StatefulWidget
{
    public FadeForwardsSnapshot(Animation<double> animation, bool allowSnapshotting, Widget? child = null)
    {
        Animation = animation;
        AllowSnapshotting = allowSnapshotting;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public bool AllowSnapshotting { get; }

    public Widget? Child { get; }

    public override State CreateState() => new FadeForwardsSnapshotState();
}

internal sealed class FadeForwardsSnapshotState : State<FadeForwardsSnapshot>
{
    private readonly SnapshotController _controller = new();

    // See ZoomEnterTransitionState.UseSnapshot.
    private bool UseSnapshot => !Constants.KIsWeb && Widget.AllowSnapshotting;

    public override void InitState()
    {
        base.InitState();
        AddListeners(Widget.Animation);
        UpdateSnapshotting();
    }

    // Listen to value changes as well as status changes. DualTransitionBuilder may replace its proxy
    // animation's parent without a status notification, so a status listener alone can miss the start of an
    // animation.
    private void AddListeners(Animation<double> animation)
    {
        animation.AddListener(UpdateSnapshotting);
        animation.AddStatusListener(HandleStatusChange);
    }

    private void RemoveListeners(Animation<double> animation)
    {
        animation.RemoveListener(UpdateSnapshotting);
        animation.RemoveStatusListener(HandleStatusChange);
    }

    private void HandleStatusChange(AnimationStatus status) => UpdateSnapshotting();

    private void UpdateSnapshotting() =>
        _controller.AllowSnapshotting = UseSnapshot && Widget.Animation.Status.IsAnimating();

    public override void DidUpdateWidget(FadeForwardsSnapshot oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.Animation, Widget.Animation))
        {
            RemoveListeners(oldWidget.Animation);
            AddListeners(Widget.Animation);
        }

        UpdateSnapshotting();
    }

    public override void Dispose()
    {
        RemoveListeners(Widget.Animation);
        _controller.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new SnapshotWidget(
        controller: _controller,
        mode: SnapshotMode.Permissive,
        autoresize: true,
        child: Widget.Child);
}

/// <summary>
/// Used by <see cref="PageTransitionsTheme"/> to define a horizontal <see cref="MaterialPageRoute{T}"/> page
/// transition animation that looks like the default page transition used on Android U.
/// </summary>
public class FadeForwardsPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary>Dart's <c>kTransitionMilliseconds</c>: Google Pixel launch and exit duration.</summary>
    public const int TransitionMilliseconds = 450;

    // Used by all of the sliding transition animations.
    internal static readonly Curve TransitionCurve = Curves.EaseInOutCubicEmphasized;

    // The previous page slides from right to left as the current page appears.
    private static readonly Animatable<Offset> SecondaryBackwardTranslationTween =
        new Tween<Offset>(begin: Offset.Zero, end: new Offset(-0.25, 0.0)).Chain(new CurveTween(TransitionCurve));

    // The previous page slides from left to right as the current page disappears.
    private static readonly Animatable<Offset> SecondaryForwardTranslationTween =
        new Tween<Offset>(begin: new Offset(-0.25, 0.0), end: Offset.Zero).Chain(new CurveTween(TransitionCurve));

    // The fade in transition when the new page appears.
    internal static readonly Animatable<double> FadeInTransition =
        new Tween<double>(begin: 0.0, end: 1.0).Chain(new CurveTween(new Interval(0.0, 0.75)));

    // The fade out transition of the old page when the new page appears.
    internal static readonly Animatable<double> FadeOutTransition =
        new Tween<double>(begin: 1.0, end: 0.0).Chain(new CurveTween(new Interval(0.0, 0.25)));

    /// <summary>Constructs a page transition animation that matches the transition used on Android U.</summary>
    public FadeForwardsPageTransitionsBuilder(bool allowSnapshotting = true, Color? backgroundColor = null)
    {
        AllowSnapshotting = allowSnapshotting;
        BackgroundColor = backgroundColor;
    }

    /// <summary>
    /// Whether the transition will prefer to animate a snapshot of the entering and exiting routes. Defaults to
    /// true. Animations that occur on a route while the route animation plays may then appear frozen, unless
    /// they are a hero animation or drawn in a separate overlay.
    /// </summary>
    public bool AllowSnapshotting { get; }

    /// <summary>
    /// The background color during transition between two routes; <see langword="null"/> uses
    /// <see cref="ColorScheme.Surface"/>.
    /// </summary>
    public Color? BackgroundColor { get; }

    public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(TransitionMilliseconds);

    public override DelegatedTransitionBuilder? DelegatedTransition => BuildDelegatedTransition;

    private Widget BuildDelegatedTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child) => SnapshotAwareDelegatedTransition(
        context,
        secondaryAnimation,
        BackgroundColor,
        !ZoomPageTransitionsBuilder.ProfileForceDisableSnapshotting && allowSnapshotting && AllowSnapshotting,
        child);

    // A transition builder that takes into account the snapshotting properties of
    // FadeForwardsPageTransitionsBuilder.
    internal static Widget SnapshotAwareDelegatedTransition(
        BuildContext context,
        Animation<double> secondaryAnimation,
        Color? backgroundColor,
        bool allowSnapshotting,
        Widget? child)
    {
        Widget builder = new DualTransitionBuilder(
            animation: new ReverseAnimation(secondaryAnimation),
            forwardBuilder: (_, animation, transitionChild) => new FadeTransition(
                opacity: FadeInTransition.Animate(animation),
                child: new SlideTransition(
                    position: SecondaryForwardTranslationTween.Animate(animation),
                    child: new FadeForwardsSnapshot(
                        animation: animation,
                        allowSnapshotting: allowSnapshotting,
                        child: transitionChild))),
            reverseBuilder: (_, animation, transitionChild) => new FadeTransition(
                opacity: FadeOutTransition.Animate(animation),
                child: new SlideTransition(
                    position: SecondaryBackwardTranslationTween.Animate(animation),
                    child: new FadeForwardsSnapshot(
                        animation: animation,
                        allowSnapshotting: allowSnapshotting,
                        child: transitionChild))),
            child: child);

        bool isOpaque = ModalRoute.OpaqueOf(context) ?? true;
        if (!isOpaque)
        {
            return builder;
        }

        return new ColoredBox(
            color: secondaryAnimation.Status.IsAnimating()
                ? backgroundColor ?? Theme.Of(context).ColorScheme.Surface
                : Colors.Transparent,
            child: builder);
    }

    public override Widget BuildTransitions(
        PageRoute? route,
        BuildContext? context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => new FadeForwardsPageTransition(
        animation: animation,
        secondaryAnimation: secondaryAnimation,
        allowSnapshotting: !ZoomPageTransitionsBuilder.ProfileForceDisableSnapshotting
                           && AllowSnapshotting
                           && (route?.AllowSnapshotting ?? true),
        backgroundColor: BackgroundColor,
        child: child);
}

/// <summary>
/// Used by <see cref="PageTransitionsTheme"/> to define a zooming <see cref="MaterialPageRoute{T}"/> page
/// transition animation that looks like the default page transition used on Android Q.
/// </summary>
public class ZoomPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary>
    /// Dart's <c>bool.fromEnvironment('flutter.benchmarks.force_disable_snapshot')</c>, an
    /// <see cref="AppContext"/> switch here.
    /// </summary>
    internal static readonly bool ProfileForceDisableSnapshotting =
        AppContext.TryGetSwitch("flutter.benchmarks.force_disable_snapshot", out bool disabled) && disabled;

    /// <summary>Constructs a page transition animation that matches the transition used on Android Q.</summary>
    public ZoomPageTransitionsBuilder(
        bool allowSnapshotting = true,
        bool allowEnterRouteSnapshotting = true,
        Color? backgroundColor = null)
    {
        AllowSnapshotting = allowSnapshotting;
        AllowEnterRouteSnapshotting = allowEnterRouteSnapshotting;
        BackgroundColor = backgroundColor;
    }

    /// <summary>
    /// Whether zoom page transitions will prefer to animate a snapshot of the entering and exiting routes.
    /// Defaults to true.
    /// </summary>
    public bool AllowSnapshotting { get; }

    /// <summary>
    /// Whether to enable snapshotting on the entering route during the transition animation. Defaults to true;
    /// if false, the route being animated into is not snapshotted.
    /// </summary>
    public bool AllowEnterRouteSnapshotting { get; }

    /// <summary>
    /// The color of the scrim (background) that fades in and out during the transition;
    /// <see langword="null"/> uses <see cref="ColorScheme.Surface"/>.
    /// </summary>
    public Color? BackgroundColor { get; }

    public override DelegatedTransitionBuilder? DelegatedTransition => BuildDelegatedTransition;

    private Widget BuildDelegatedTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child) => SnapshotAwareDelegatedTransition(
        context,
        animation,
        secondaryAnimation,
        child,
        allowSnapshotting && AllowSnapshotting,
        AllowEnterRouteSnapshotting,
        BackgroundColor);

    // A transition builder that takes into account the snapshotting properties of ZoomPageTransitionsBuilder.
    internal static Widget SnapshotAwareDelegatedTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget? child,
        bool allowSnapshotting,
        bool allowEnterRouteSnapshotting,
        Color? backgroundColor)
    {
        Color enterTransitionBackgroundColor = backgroundColor ?? Theme.Of(context).ColorScheme.Surface;
        return new DualTransitionBuilder(
            animation: new ReverseAnimation(secondaryAnimation),
            forwardBuilder: (_, transitionAnimation, transitionChild) => new ZoomEnterTransition(
                animation: transitionAnimation,
                allowSnapshotting: allowSnapshotting && allowEnterRouteSnapshotting,
                reverse: true,
                backgroundColor: enterTransitionBackgroundColor,
                child: transitionChild),
            reverseBuilder: (_, transitionAnimation, transitionChild) => new ZoomExitTransition(
                animation: transitionAnimation,
                allowSnapshotting: allowSnapshotting,
                child: transitionChild),
            child: child);
    }

    public override Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        if (ProfileForceDisableSnapshotting)
        {
            return new ZoomPageTransitionNoCache(
                animation: animation,
                secondaryAnimation: secondaryAnimation,
                child: child);
        }

        return new ZoomPageTransition(
            animation: animation,
            secondaryAnimation: secondaryAnimation,
            allowSnapshotting: AllowSnapshotting && route.AllowSnapshotting,
            allowEnterRouteSnapshotting: AllowEnterRouteSnapshotting,
            backgroundColor: BackgroundColor,
            child: child);
    }
}

/// <summary>
/// Defines the page transition animations used by <see cref="MaterialPageRoute{T}"/> for different
/// <see cref="TargetPlatform"/>s.
/// </summary>
public class PageTransitionsTheme : Diagnosticable, IEquatable<PageTransitionsTheme>
{
    // Dart's canonical `const` fallback instances.
    internal static readonly PageTransitionsBuilder FallbackCupertinoBuilder = new CupertinoPageTransitionsBuilder();
    internal static readonly PageTransitionsBuilder FallbackZoomBuilder = new ZoomPageTransitionsBuilder();

    private static readonly IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder> DefaultBuilders =
        new Dictionary<TargetPlatform, PageTransitionsBuilder>
        {
            [TargetPlatform.Android] = new PredictiveBackPageTransitionsBuilder(),
            [TargetPlatform.IOS] = FallbackCupertinoBuilder,
            [TargetPlatform.MacOS] = FallbackCupertinoBuilder,
            [TargetPlatform.Windows] = FallbackZoomBuilder,
            [TargetPlatform.Linux] = FallbackZoomBuilder,
        };

    /// <summary>
    /// Constructs an object that selects a transition based on the platform. By default Android predictive
    /// back, the Cupertino transition on Apple platforms and the zoom transition elsewhere.
    /// </summary>
    public PageTransitionsTheme(IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder>? builders = null)
    {
        Builders = builders ?? DefaultBuilders;
    }

    /// <summary>The <see cref="PageTransitionsBuilder"/>s supported by this theme.</summary>
    public IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder> Builders { get; }

    /// <summary>
    /// Delegates to the builder for the current <see cref="ThemeData.Platform"/>. If a builder for the current
    /// platform is not found, then <see cref="ZoomPageTransitionsBuilder"/> is used (the Cupertino one on iOS).
    /// </summary>
    public Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => new PageTransitionsThemeTransitions(
        builders: Builders,
        route: route,
        animation: animation,
        secondaryAnimation: secondaryAnimation,
        child: child);

    /// <summary>
    /// Provides the delegate transition for the target platform: the transition that will be applied to the
    /// route below, based on the page transition theme.
    /// </summary>
    public DelegatedTransitionBuilder? DelegatedTransition(TargetPlatform platform)
    {
        PageTransitionsBuilder matchingBuilder = Builders.GetValueOrDefault(platform) ?? FallbackZoomBuilder;
        return matchingBuilder.DelegatedTransition;
    }

    // Map the builders to a list with one PageTransitionsBuilder per platform for equality and hash code.
    private static IEnumerable<PageTransitionsBuilder?> All(
        IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder> builders) =>
        Enum.GetValues<TargetPlatform>().Select(platform => builders.GetValueOrDefault(platform));

    public bool Equals(PageTransitionsTheme? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null || other.GetType() != GetType())
        {
            return false;
        }

        return ReferenceEquals(Builders, other.Builders) || All(other.Builders).SequenceEqual(All(Builders));
    }

    public override bool Equals(object? obj) => Equals(obj as PageTransitionsTheme);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (PageTransitionsBuilder? builder in All(Builders))
        {
            hash.Add(builder);
        }

        return hash.ToHashCode();
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder>>(
            "builders",
            Builders,
            defaultValue: DefaultBuilders));
    }
}

/// <summary>Dart's private <c>_PageTransitionsThemeTransitions</c>.</summary>
internal sealed class PageTransitionsThemeTransitions : StatefulWidget
{
    public PageTransitionsThemeTransitions(
        IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder> builders,
        PageRoute route,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        Builders = builders;
        Route = route;
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        Child = child;
    }

    public IReadOnlyDictionary<TargetPlatform, PageTransitionsBuilder> Builders { get; }

    public PageRoute Route { get; }

    public Animation<double> Animation { get; }

    public Animation<double> SecondaryAnimation { get; }

    public Widget Child { get; }

    public override State CreateState() => new PageTransitionsThemeTransitionsState();
}

internal sealed class PageTransitionsThemeTransitionsState : State<PageTransitionsThemeTransitions>
{
    private TargetPlatform? _transitionPlatform;

    public override Widget Build(BuildContext context)
    {
        TargetPlatform platform = Theme.Of(context).Platform;

        // If the theme platform is changed in the middle of a pop gesture, keep the transition that the gesture
        // began with until the gesture is finished.
        if (Widget.Route.PopGestureInProgress)
        {
            _transitionPlatform ??= platform;
            platform = _transitionPlatform.Value;
        }
        else
        {
            _transitionPlatform = null;
        }

        PageTransitionsBuilder matchingBuilder = Widget.Builders.GetValueOrDefault(platform)
                                                 ?? (platform == TargetPlatform.IOS
                                                     ? PageTransitionsTheme.FallbackCupertinoBuilder
                                                     : PageTransitionsTheme.FallbackZoomBuilder);
        return matchingBuilder.BuildTransitions(
            Widget.Route,
            context,
            Widget.Animation,
            Widget.SecondaryAnimation,
            Widget.Child);
    }
}

/// <summary>The top-level private functions of <c>page_transitions_theme.dart</c>.</summary>
internal static class ZoomTransitionPainting
{
    // Take an image and draw it centered and scaled. The image is already scaled by the pixel ratio.
    public static void DrawImageScaledAndCentered(
        PaintingContext context,
        RasterImage image,
        double scale,
        double opacity,
        double pixelRatio)
    {
        if (scale <= 0.0 || opacity <= 0.0)
        {
            return;
        }

        var paint = new Paint
        {
            FilterQuality = FilterQuality.Medium,
            Color = Color.FromRGBO(0, 0, 0, opacity),
        };
        double logicalWidth = image.Width / pixelRatio;
        double logicalHeight = image.Height / pixelRatio;
        double scaledLogicalWidth = logicalWidth * scale;
        double scaledLogicalHeight = logicalHeight * scale;
        double left = (logicalWidth - scaledLogicalWidth) / 2;
        double top = (logicalHeight - scaledLogicalHeight) / 2;
        Rect dst = Rect.FromLTWH(left, top, scaledLogicalWidth, scaledLogicalHeight);
        context.Canvas.DrawImageRect(image, Rect.FromLTWH(0, 0, image.Width, image.Height), dst, paint);
    }

    public static void UpdateScaledTransform(Matrix4 transform, double scale, Size size)
    {
        transform.SetIdentity();
        if (scale == 1.0)
        {
            return;
        }

        transform.ScaleByDouble(scale, scale, scale, 1);
        double dx = ((size.Width * scale) - size.Width) / 2;
        double dy = ((size.Height * scale) - size.Height) / 2;
        transform.TranslateByDouble(-dx, -dy, 0, 1);
    }
}

/// <summary>Dart's private <c>_ZoomTransitionBase</c> mixin.</summary>
internal abstract class ZoomTransitionBase<T> : State<T> where T : StatefulWidget
{
    // Don't rasterize if:
    // 1. Rasterization is disabled by the platform.
    // 2. The animation is paused/stopped.
    // 3. The values of the scale/fade transition do not benefit from rasterization.
    protected abstract bool UseSnapshot { get; }

    protected SnapshotController Controller { get; } = new();

    protected Animation<double> FadeTransition { get; set; } = null!;

    protected Animation<double> ScaleTransition { get; set; } = null!;

    protected void OnAnimationValueChange()
    {
        if (ScaleTransition.Value == 1.0 && FadeTransition.Value is 0.0 or 1.0)
        {
            Controller.AllowSnapshotting = false;
        }
        else
        {
            Controller.AllowSnapshotting = UseSnapshot;
        }
    }

    protected void OnAnimationStatusChange(AnimationStatus status) =>
        Controller.AllowSnapshotting = status.IsAnimating() && UseSnapshot;

    public override void Dispose()
    {
        Controller.Dispose();
        base.Dispose();
    }
}

/// <summary>Dart's private <c>_ZoomEnterTransitionPainter</c>.</summary>
internal sealed class ZoomEnterTransitionPainter : SnapshotPainter
{
    private readonly bool _reverse;
    private readonly Animation<double> _animation;
    private readonly Animation<double> _scale;
    private readonly Animation<double> _fade;
    private readonly Color _backgroundColor;
    private readonly Matrix4 _transform = Matrix4.Zero();
    private readonly LayerHandle<OpacityLayer> _opacityHandle = new();
    private readonly LayerHandle<TransformLayer> _transformHandler = new();

    public ZoomEnterTransitionPainter(
        bool reverse,
        Animation<double> scale,
        Animation<double> fade,
        Animation<double> animation,
        Color backgroundColor)
    {
        _reverse = reverse;
        _scale = scale;
        _fade = fade;
        _animation = animation;
        _backgroundColor = backgroundColor;
        animation.AddListener(NotifyListeners);
        animation.AddStatusListener(OnStatusChange);
        scale.AddListener(NotifyListeners);
        fade.AddListener(NotifyListeners);
    }

    private void OnStatusChange(AnimationStatus status) => NotifyListeners();

    private void DrawScrim(PaintingContext context, Offset offset, Size size)
    {
        double scrimOpacity = 0.0;

        // The transition's scrim opacity only increases on the forward transition. In the reverse transition, the
        // opacity should always be 0.0.
        if (!_reverse && !_animation.Status.IsCompleted())
        {
            scrimOpacity = ZoomEnterTransitionState.ScrimOpacityTween.Evaluate(_animation);
        }

        DebugAssertions.Assert(!_reverse || scrimOpacity == 0.0);
        if (scrimOpacity > 0.0)
        {
            context.Canvas.DrawRect(
                offset & size,
                new Paint { Color = _backgroundColor.WithOpacity(scrimOpacity) });
        }
    }

    public override void Paint(PaintingContext context, Offset offset, Size size, PaintingContextCallback painter)
    {
        if (!_animation.Status.IsAnimating())
        {
            painter(context, offset);
            return;
        }

        DrawScrim(context, offset, size);
        ZoomTransitionPainting.UpdateScaledTransform(_transform, _scale.Value, size);
        _transformHandler.Layer = context.PushTransform(
            true,
            offset,
            _transform,
            (innerContext, innerOffset) => _opacityHandle.Layer = innerContext.PushOpacity(
                innerOffset,
                (int)Math.Round(_fade.Value * 255, MidpointRounding.AwayFromZero),
                painter,
                oldLayer: _opacityHandle.Layer),
            oldLayer: _transformHandler.Layer);
    }

    public override void PaintSnapshot(
        PaintingContext context,
        Offset offset,
        Size size,
        RasterImage image,
        Size sourceSize,
        double pixelRatio)
    {
        DrawScrim(context, offset, size);
        ZoomTransitionPainting.DrawImageScaledAndCentered(context, image, _scale.Value, _fade.Value, pixelRatio);
    }

    public override void Dispose()
    {
        _animation.RemoveListener(NotifyListeners);
        _animation.RemoveStatusListener(OnStatusChange);
        _scale.RemoveListener(NotifyListeners);
        _fade.RemoveListener(NotifyListeners);
        _opacityHandle.Layer = null;
        _transformHandler.Layer = null;
        base.Dispose();
    }

    public override bool ShouldRepaint(SnapshotPainter oldPainter)
    {
        var oldDelegate = (ZoomEnterTransitionPainter)oldPainter;
        return oldDelegate._reverse != _reverse
               || oldDelegate._animation.Value != _animation.Value
               || oldDelegate._scale.Value != _scale.Value
               || oldDelegate._fade.Value != _fade.Value;
    }
}

/// <summary>Dart's private <c>_ZoomExitTransitionPainter</c>.</summary>
internal sealed class ZoomExitTransitionPainter : SnapshotPainter
{
    private readonly bool _reverse;
    private readonly Animation<double> _scale;
    private readonly Animation<double> _fade;
    private readonly Animation<double> _animation;
    private readonly Matrix4 _transform = Matrix4.Zero();
    private readonly LayerHandle<OpacityLayer> _opacityHandle = new();
    private readonly LayerHandle<TransformLayer> _transformHandler = new();

    public ZoomExitTransitionPainter(
        bool reverse,
        Animation<double> scale,
        Animation<double> fade,
        Animation<double> animation)
    {
        _reverse = reverse;
        _scale = scale;
        _fade = fade;
        _animation = animation;
        scale.AddListener(NotifyListeners);
        fade.AddListener(NotifyListeners);
        animation.AddStatusListener(OnStatusChange);
    }

    private void OnStatusChange(AnimationStatus status) => NotifyListeners();

    public override void PaintSnapshot(
        PaintingContext context,
        Offset offset,
        Size size,
        RasterImage image,
        Size sourceSize,
        double pixelRatio) =>
        ZoomTransitionPainting.DrawImageScaledAndCentered(context, image, _scale.Value, _fade.Value, pixelRatio);

    public override void Paint(PaintingContext context, Offset offset, Size size, PaintingContextCallback painter)
    {
        if (!_animation.Status.IsAnimating())
        {
            painter(context, offset);
            return;
        }

        ZoomTransitionPainting.UpdateScaledTransform(_transform, _scale.Value, size);
        _transformHandler.Layer = context.PushTransform(
            true,
            offset,
            _transform,
            (innerContext, innerOffset) => _opacityHandle.Layer = innerContext.PushOpacity(
                innerOffset,
                (int)Math.Round(_fade.Value * 255, MidpointRounding.AwayFromZero),
                painter,
                oldLayer: _opacityHandle.Layer),
            oldLayer: _transformHandler.Layer);
    }

    public override bool ShouldRepaint(SnapshotPainter oldPainter)
    {
        var oldDelegate = (ZoomExitTransitionPainter)oldPainter;
        return oldDelegate._reverse != _reverse
               || oldDelegate._fade.Value != _fade.Value
               || oldDelegate._scale.Value != _scale.Value;
    }

    public override void Dispose()
    {
        _opacityHandle.Layer = null;
        _transformHandler.Layer = null;
        _scale.RemoveListener(NotifyListeners);
        _fade.RemoveListener(NotifyListeners);
        _animation.RemoveStatusListener(OnStatusChange);
        base.Dispose();
    }
}

/// <summary>
/// Dart's private <c>_ZoomPageTransitionNoCache</c>: the zoom transition without snapshots, kept for
/// benchmarks.
/// </summary>
internal sealed class ZoomPageTransitionNoCache(
    Animation<double> animation,
    Animation<double> secondaryAnimation,
    Widget? child = null) : StatelessWidget
{
    public override Widget Build(BuildContext context) => new DualTransitionBuilder(
        animation: animation,
        forwardBuilder: (_, forward, forwardChild) =>
            new ZoomEnterTransitionNoCache(animation: forward, child: forwardChild),
        reverseBuilder: (_, reverse, reverseChild) =>
            new ZoomExitTransitionNoCache(animation: reverse, reverse: true, child: reverseChild),
        child: new DualTransitionBuilder(
            animation: new ReverseAnimation(secondaryAnimation),
            forwardBuilder: (_, forward, forwardChild) =>
                new ZoomEnterTransitionNoCache(animation: forward, reverse: true, child: forwardChild),
            reverseBuilder: (_, reverse, reverseChild) =>
                new ZoomExitTransitionNoCache(animation: reverse, child: reverseChild),
            child: child));
}

/// <summary>Dart's private <c>_ZoomEnterTransitionNoCache</c>.</summary>
internal sealed class ZoomEnterTransitionNoCache(
    Animation<double> animation,
    bool reverse = false,
    Widget? child = null) : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        double opacity = 0;

        // The transition's scrim opacity only increases on the forward transition. In the reverse transition, the
        // opacity should always be 0.0.
        if (!reverse && !animation.Status.IsCompleted())
        {
            opacity = ZoomEnterTransitionState.ScrimOpacityTween.Evaluate(animation);
        }

        Animation<double> fadeTransition = reverse
            ? AnimationConstants.KAlwaysCompleteAnimation
            : ZoomEnterTransitionState.FadeInTransition.Animate(animation);
        Animation<double> scaleTransition = (reverse
            ? ZoomEnterTransitionState.ScaleDownTransition
            : ZoomEnterTransitionState.ScaleUpTransition).Animate(animation);

        return new AnimatedBuilder(
            animation: animation,
            builder: (_, builderChild) =>
                new ColoredBox(color: Colors.Black.WithOpacity(opacity), child: builderChild),
            child: new FadeTransition(
                opacity: fadeTransition,
                child: new ScaleTransition(
                    scale: scaleTransition,
                    filterQuality: FilterQuality.Medium,
                    child: child)));
    }
}

/// <summary>Dart's private <c>_ZoomExitTransitionNoCache</c>.</summary>
internal sealed class ZoomExitTransitionNoCache(
    Animation<double> animation,
    bool reverse = false,
    Widget? child = null) : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        Animation<double> fadeTransition = reverse
            ? ZoomExitTransitionState.FadeOutTransition.Animate(animation)
            : AnimationConstants.KAlwaysCompleteAnimation;
        Animation<double> scaleTransition = (reverse
            ? ZoomExitTransitionState.ScaleDownTransition
            : ZoomExitTransitionState.ScaleUpTransition).Animate(animation);

        return new FadeTransition(
            opacity: fadeTransition,
            child: new ScaleTransition(
                scale: scaleTransition,
                filterQuality: FilterQuality.Medium,
                child: child));
    }
}
