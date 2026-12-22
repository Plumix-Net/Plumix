using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/page_transitions_builder.dart

namespace Plumix.Widgets;

/// <summary>
/// Defines a page transition animation from one route to another: the abstract base of the builders a theme
/// maps to each platform.
/// </summary>
public abstract class PageTransitionsBuilder
{
    /// <summary>Provides a secondary transition to the previous route.</summary>
    public virtual DelegatedTransitionBuilder? DelegatedTransition => null;

    /// <summary>The duration the transition going forwards. Defaults to 300 milliseconds.</summary>
    public virtual TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(300);

    /// <summary>The duration the transition going in reverse. Defaults to <see cref="TransitionDuration"/>.</summary>
    public virtual TimeSpan ReverseTransitionDuration => TransitionDuration;

    /// <summary>
    /// Wraps the child with one or more transition widgets which define how <paramref name="route"/> arrives
    /// on and leaves the screen.
    /// </summary>
    public abstract Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child);
}

/// <summary>
/// Dart's private <c>_FadeUpwardsPageTransition</c>: slides the page upwards and fades it in, starting from
/// 1/4 screen below the top. The transition is intended to match the default for Android O.
/// </summary>
internal sealed class FadeUpwardsPageTransition : StatelessWidget
{
    // Fractional offset from 1/4 screen below the top to fully on screen.
    private static readonly Tween<Offset> BottomUpTween = new(begin: new Offset(0.0, 0.25), end: Offset.Zero);
    private static readonly Animatable<double> FastOutSlowInTween = new CurveTween(Curves.FastOutSlowIn);
    private static readonly Animatable<double> EaseInTween = new CurveTween(Curves.EaseIn);

    private readonly Animation<Offset> _positionAnimation;
    private readonly Animation<double> _opacityAnimation;

    /// <param name="routeAnimation">The route's linear 0.0 - 1.0 animation.</param>
    /// <param name="child">The page.</param>
    public FadeUpwardsPageTransition(Animation<double> routeAnimation, Widget child)
    {
        _positionAnimation = routeAnimation.Drive(BottomUpTween.Chain(FastOutSlowInTween));
        _opacityAnimation = routeAnimation.Drive(EaseInTween);
        Child = child;
    }

    public Widget Child { get; }

    public override Widget Build(BuildContext context) => new SlideTransition(
        position: _positionAnimation,
        child: new FadeTransition(opacity: _opacityAnimation, child: Child));
}

/// <summary>
/// A page transition builder that animates incoming pages by fading them in while sliding them upwards from
/// 25% below the top of the screen.
/// </summary>
public class FadeUpwardsPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary>Only <paramref name="animation"/> and <paramref name="child"/> are used.</summary>
    public override Widget BuildTransitions(
        PageRoute? route,
        BuildContext? context,
        Animation<double> animation,
        Animation<double>? secondaryAnimation,
        Widget child) => new FadeUpwardsPageTransition(routeAnimation: animation, child: child);
}

/// <summary>
/// Dart's private <c>_OpenUpwardsPageTransition</c>: a clip reveals the new page as it slides up slightly
/// while the old page slides up under a scrim. The transition is intended to match the default for Android P.
/// </summary>
internal sealed class OpenUpwardsPageTransition : StatefulWidget
{
    // The new page slides upwards just a little as its clip rectangle exposes the page from bottom to top.
    internal static readonly Tween<Offset> PrimaryTranslationTween = new(
        begin: new Offset(0.0, 0.05),
        end: Offset.Zero);

    // The old page slides upwards a little as the new page appears.
    internal static readonly Tween<Offset> SecondaryTranslationTween = new(
        begin: Offset.Zero,
        end: new Offset(0.0, -0.025));

    // The scrim obscures the old page by becoming increasingly opaque.
    internal static readonly Color ScrimColor = new(0xFF000000);
    internal static readonly Tween<double> ScrimOpacityTween = new(begin: 0.0, end: 0.25);

    // Used by all of the transition animations.
    internal static readonly Curve TransitionCurve = new Cubic(0.20, 0.00, 0.00, 1.00);

    public OpenUpwardsPageTransition(
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        Animation = animation;
        SecondaryAnimation = secondaryAnimation;
        Child = child;
    }

    public Animation<double> Animation { get; }

    public Animation<double> SecondaryAnimation { get; }

    public Widget Child { get; }

    public override State CreateState() => new OpenUpwardsPageTransitionState();
}

internal sealed class OpenUpwardsPageTransitionState : State<OpenUpwardsPageTransition>
{
    private CurvedAnimation _primaryAnimation = null!;
    private CurvedAnimation _secondaryTranslationCurvedAnimation = null!;

    public override void InitState()
    {
        base.InitState();
        SetAnimations();
    }

    public override void DidUpdateWidget(OpenUpwardsPageTransition oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget.Animation, Widget.Animation)
            || !ReferenceEquals(oldWidget.SecondaryAnimation, Widget.SecondaryAnimation))
        {
            DisposeAnimations();
            SetAnimations();
        }
    }

    private void SetAnimations()
    {
        _primaryAnimation = new CurvedAnimation(
            parent: Widget.Animation,
            curve: OpenUpwardsPageTransition.TransitionCurve,
            reverseCurve: OpenUpwardsPageTransition.TransitionCurve.Flipped);
        _secondaryTranslationCurvedAnimation = new CurvedAnimation(
            parent: Widget.SecondaryAnimation,
            curve: OpenUpwardsPageTransition.TransitionCurve,
            reverseCurve: OpenUpwardsPageTransition.TransitionCurve.Flipped);
    }

    private void DisposeAnimations()
    {
        _primaryAnimation.Dispose();
        _secondaryTranslationCurvedAnimation.Dispose();
    }

    public override void Dispose()
    {
        DisposeAnimations();
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new LayoutBuilder((_, constraints) =>
    {
        Size size = constraints.Biggest;

        // Gradually expose the new page from bottom to top.
        Animation<double> clipAnimation = new Tween<double>(begin: 0.0, end: size.Height).Animate(_primaryAnimation);

        Animation<double> opacityAnimation =
            OpenUpwardsPageTransition.ScrimOpacityTween.Animate(_primaryAnimation);
        Animation<Offset> primaryTranslationAnimation =
            OpenUpwardsPageTransition.PrimaryTranslationTween.Animate(_primaryAnimation);
        Animation<Offset> secondaryTranslationAnimation =
            OpenUpwardsPageTransition.SecondaryTranslationTween.Animate(_secondaryTranslationCurvedAnimation);

        return new AnimatedBuilder(
            animation: Listenable.Merge(Widget.Animation, Widget.SecondaryAnimation),
            builder: (_, _) => new ColoredBox(
                color: OpenUpwardsPageTransition.ScrimColor.WithOpacity(opacityAnimation.Value),
                child: new Align(
                    alignment: Alignment.BottomLeft,
                    child: new ClipRect(
                        child: new SizedBox(
                            height: clipAnimation.Value,
                            child: new OverflowBox(
                                alignment: Alignment.BottomLeft,
                                maxHeight: size.Height,
                                child: new FractionalTranslation(
                                    translation: secondaryTranslationAnimation.Value,
                                    child: new FractionalTranslation(
                                        translation: primaryTranslationAnimation.Value,
                                        child: Widget.Child))))))));
    });
}

/// <summary>
/// A vertical page transition animation that looks like the default page transition used on Android P.
/// </summary>
public class OpenUpwardsPageTransitionsBuilder : PageTransitionsBuilder
{
    /// <summary><paramref name="route"/> and <paramref name="context"/> are not used.</summary>
    public override Widget BuildTransitions(
        PageRoute? route,
        BuildContext? context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => new OpenUpwardsPageTransition(
        animation: animation,
        secondaryAnimation: secondaryAnimation,
        child: child);
}
