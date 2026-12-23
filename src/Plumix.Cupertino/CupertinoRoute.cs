using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/route.dart

internal interface ICupertinoRouteTransition
{
    string? Title { get; }

    IValueListenable<string?> PreviousTitle { get; }
}

internal static class CupertinoRoutePhysics
{
    public static SpringDescription StandardSpring { get; } = new(
        mass: 1.0,
        stiffness: 522.35,
        damping: 45.7099552);

    public static Tolerance StandardTolerance { get; } = new(velocity: 0.03);
}

/// <summary>Shared iOS page-route behavior corresponding to Dart's route transition mixin.</summary>
public abstract class CupertinoRouteTransitionMixin<T> : PageRoute, ICupertinoRouteTransition
{
    internal override Type ResultType => typeof(T);

    private static readonly Color PageTransitionBarrierColor = new Color(0x18000000);
    private ValueNotifier<string?>? _previousTitle;

    protected CupertinoRouteTransitionMixin(
        RouteSettings? settings = null,
        bool fullscreenDialog = false,
        bool maintainState = true,
        bool allowSnapshotting = true,
        bool barrierDismissible = false,
        bool? requestFocus = null) : base(
        settings,
        fullscreenDialog,
        maintainState,
        requestFocus: requestFocus,
        allowSnapshotting: allowSnapshotting,
        barrierDismissible: barrierDismissible)
    {
    }

    /// <summary>
    /// Whether this route introduces a route scope in the semantics tree. Defaults to true.
    /// </summary>
    /// <remarks>
    /// When true, screen readers can treat pushes and pops of this route as navigation to a new screen and
    /// announce the change to users. Set this to false for routes that update only part of the screen, such as
    /// tab or shell content in a nested navigator.
    /// </remarks>
    public virtual bool IncludeRouteSemantics => true;

    /// <summary>The title used by Cupertino navigation bars.</summary>
    public abstract string? Title { get; }

    /// <summary>The live title of the preceding Cupertino route.</summary>
    public IValueListenable<string?> PreviousTitle => _previousTitle
        ?? throw new InvalidOperationException(
            "Cannot read the previous title for a route that has not yet been installed.");

    public static TimeSpan CupertinoTransitionDuration { get; } = TimeSpan.FromMilliseconds(500);

    public override TimeSpan TransitionDuration => CupertinoTransitionDuration;

    public override Color? BarrierColor => FullscreenDialog ? null : PageTransitionBarrierColor;

    public override string? BarrierLabel => null;

    protected abstract Widget BuildContent(BuildContext context);

    public override bool CanTransitionTo(TransitionRoute nextRoute)
    {
        bool nextRouteIsNotFullscreen = nextRoute is not PageRoute pageRoute || !pageRoute.FullscreenDialog;
        bool nextRouteHasDelegatedTransition = nextRoute is ModalRoute modalRoute
                                                && modalRoute.DelegatedTransition is not null;
        return nextRouteIsNotFullscreen
               && (nextRoute is ICupertinoRouteTransition || nextRouteHasDelegatedTransition);
    }

    public override bool CanTransitionFrom(TransitionRoute previousRoute)
    {
        return previousRoute is PageRoute && !FullscreenDialog;
    }

    public override Widget BuildPage(BuildContext context)
    {
        Widget child = BuildContent(context);
        return IncludeRouteSemantics
            ? new Semantics(scopesRoute: true, explicitChildNodes: true, child: child)
            : child;
    }

    // Called by CupertinoBackGestureDetector when a native-style back drag gesture starts. The returned controller
    // handles all of the subsequent drag events.
    private static CupertinoBackGestureController StartPopGesture(PageRoute route) => new(
        navigator: route.Navigator!,
        getIsCurrent: () => route.IsCurrent,
        getIsActive: () => route.IsActive,
        controller: route.ProtectedController);

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        return BuildPageTransitions(this, context, animation, secondaryAnimation, child);
    }

    public static Widget BuildPageTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        bool linearTransition = route.PopGestureInProgress;
        if (route.FullscreenDialog)
        {
            return new CupertinoFullscreenDialogTransition(
                primaryRouteAnimation: animation,
                secondaryRouteAnimation: secondaryAnimation,
                linearTransition: linearTransition,
                child: child);
        }

        return new CupertinoPageTransition(
            primaryRouteAnimation: animation,
            secondaryRouteAnimation: secondaryAnimation,
            linearTransition: linearTransition,
            child: new CupertinoBackGestureDetector(
                enabledCallback: () => route.PopGestureEnabled,
                onStartPopGesture: () => StartPopGesture(route),
                child: child));
    }

    public override void DidChangePrevious(Route? previousRoute)
    {
        string? previousTitle = (previousRoute as ICupertinoRouteTransition)?.Title;
        if (_previousTitle is null)
        {
            _previousTitle = new ValueNotifier<string?>(previousTitle);
        }
        else
        {
            _previousTitle.Value = previousTitle;
        }

        base.DidChangePrevious(previousRoute);
    }

    public override void Dispose()
    {
        _previousTitle?.Dispose();
        base.Dispose();
    }
}

/// <summary>A page route with the native iOS push, pop, and leading-edge swipe transitions.</summary>
public class CupertinoPageRoute<T> : CupertinoRouteTransitionMixin<T>
{

    public CupertinoPageRoute(
        WidgetBuilder builder,
        string? title = null,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool includeRouteSemantics = true,
        bool barrierDismissible = false) : base(
        settings,
        fullscreenDialog,
        maintainState,
        allowSnapshotting,
        barrierDismissible,
        requestFocus)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        Title = title;
        IncludeRouteSemantics = includeRouteSemantics;
    }

    /// <summary>Builds the primary contents of the route.</summary>
    public WidgetBuilder Builder { get; }

    public override string? Title { get; }

    public override bool IncludeRouteSemantics { get; }

    public override string DebugLabel => $"{base.DebugLabel}({Settings.Name ?? "null"})";

    public override DelegatedTransitionBuilder DelegatedTransition =>
        CupertinoPageTransition.DelegatedTransition;

    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();
    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    protected override Widget BuildContent(BuildContext context) => Builder(context);
}

/// <summary>An immutable Navigator page that creates a <see cref="CupertinoPageRoute{T}"/>.</summary>
public sealed record CupertinoPage<T> : Page
{
    public CupertinoPage(
        Widget child,
        bool maintainState = true,
        string? title = null,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool includeRouteSemantics = true,
        bool canPop = true,
        PopInvokedWithResultCallback<T>? onPopInvoked = null,
        Key? key = null,
        string? name = null,
        object? arguments = null,
        string? restorationId = null) : base(
        key,
        name,
        arguments,
        restorationId,
        canPop,
        AdaptPopCallback(onPopInvoked))
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        MaintainState = maintainState;
        Title = title;
        FullscreenDialog = fullscreenDialog;
        AllowSnapshotting = allowSnapshotting;
        IncludeRouteSemantics = includeRouteSemantics;
    }

    public Widget Child { get; }

    public bool MaintainState { get; }

    public string? Title { get; }

    public bool FullscreenDialog { get; }

    public bool AllowSnapshotting { get; }

    /// <inheritdoc cref="CupertinoRouteTransitionMixin{T}.IncludeRouteSemantics"/>
    public bool IncludeRouteSemantics { get; }

    public override Route CreateRoute(BuildContext context)
    {
        _ = context;
        return new PageBasedCupertinoPageRoute<T>(this);
    }
}

internal sealed class PageBasedCupertinoPageRoute<T> : CupertinoRouteTransitionMixin<T>
{
    public PageBasedCupertinoPageRoute(CupertinoPage<T> page) : base(
        settings: page,
        fullscreenDialog: page.FullscreenDialog,
        maintainState: page.MaintainState,
        allowSnapshotting: page.AllowSnapshotting)
    {
    }

    private CupertinoPage<T> Page => (CupertinoPage<T>)Settings;

    public override string? Title => Page.Title;

    public override bool MaintainState => Page.MaintainState;

    public override bool FullscreenDialog => Page.FullscreenDialog;

    public override bool IncludeRouteSemantics => Page.IncludeRouteSemantics;

    public override string DebugLabel => $"{base.DebugLabel}({Page.Name ?? "null"})";

    public override DelegatedTransitionBuilder? DelegatedTransition => FullscreenDialog
        ? null
        : CupertinoPageTransition.DelegatedTransition;

    protected override Widget BuildContent(BuildContext context)
    {
        _ = context;
        return Page.Child;
    }
}

/// <summary>The horizontal iOS page transition with parallax and a directional leading-edge shadow.</summary>
public class CupertinoPageTransition : StatefulWidget
{
    public CupertinoPageTransition(
        Animation<double> primaryRouteAnimation,
        Animation<double> secondaryRouteAnimation,
        Widget child,
        bool linearTransition,
        Key? key = null) : base(key)
    {
        PrimaryRouteAnimation = primaryRouteAnimation
                                ?? throw new ArgumentNullException(nameof(primaryRouteAnimation));
        SecondaryRouteAnimation = secondaryRouteAnimation
                                  ?? throw new ArgumentNullException(nameof(secondaryRouteAnimation));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        LinearTransition = linearTransition;
    }

    public Widget Child { get; }

    public Animation<double> PrimaryRouteAnimation { get; }

    public Animation<double> SecondaryRouteAnimation { get; }

    public bool LinearTransition { get; }

    public static Widget? DelegatedTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child)
    {
        _ = animation;
        _ = allowSnapshotting;
        Animation<double> curve = new DirectionalCurveAnimation(
            secondaryAnimation,
            Curves.LinearToEaseOut,
            Curves.EaseInToLinear);
        Animation<Offset> position = curve.Drive(CupertinoRouteTweens.MiddleLeft);
        return new SlideTransition(
            position: position,
            textDirection: Directionality.Of(context),
            transformHitTests: false,
            child: child);
    }

    public override State CreateState() => new CupertinoPageTransitionState();

    private sealed class CupertinoPageTransitionState : State<CupertinoPageTransition>
    {
        private Animation<Offset> _primaryPositionAnimation = null!;
        private Animation<Offset> _secondaryPositionAnimation = null!;
        private Animation<Decoration> _primaryShadowAnimation = null!;
        private CurvedAnimation? _primaryPositionCurve;
        private CurvedAnimation? _secondaryPositionCurve;
        private CurvedAnimation? _primaryShadowCurve;

        private CupertinoPageTransition CurrentWidget => (CupertinoPageTransition)StateWidget;

        public override void InitState()
        {
            base.InitState();
            SetupAnimation();
        }

        public override void DidUpdateWidget(CupertinoPageTransition oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            var oldTransition = (CupertinoPageTransition)oldWidget;
            if (!ReferenceEquals(oldTransition.PrimaryRouteAnimation, CurrentWidget.PrimaryRouteAnimation)
                || !ReferenceEquals(oldTransition.SecondaryRouteAnimation, CurrentWidget.SecondaryRouteAnimation)
                || oldTransition.LinearTransition != CurrentWidget.LinearTransition)
            {
                DisposeCurves();
                SetupAnimation();
            }
        }

        public override Widget Build(BuildContext context)
        {
            TextDirection textDirection = Directionality.Of(context);
            return new SlideTransition(
                position: _secondaryPositionAnimation,
                textDirection: textDirection,
                transformHitTests: false,
                child: new SlideTransition(
                    position: _primaryPositionAnimation,
                    textDirection: textDirection,
                    child: new DecoratedBoxTransition(
                        decoration: _primaryShadowAnimation,
                        child: CurrentWidget.Child)));
        }

        public override void Dispose()
        {
            DisposeCurves();
            base.Dispose();
        }

        private void SetupAnimation()
        {
            if (!CurrentWidget.LinearTransition)
            {
                _primaryPositionCurve = new CurvedAnimation(
                    CurrentWidget.PrimaryRouteAnimation,
                    Curves.FastEaseInToSlowEaseOut,
                    new FlippedCurve(Curves.FastEaseInToSlowEaseOut));
                _secondaryPositionCurve = new CurvedAnimation(
                    CurrentWidget.SecondaryRouteAnimation,
                    Curves.LinearToEaseOut,
                    Curves.EaseInToLinear);
                _primaryShadowCurve = new CurvedAnimation(
                    CurrentWidget.PrimaryRouteAnimation,
                    Curves.LinearToEaseOut);
            }

            _primaryPositionAnimation = (_primaryPositionCurve ?? CurrentWidget.PrimaryRouteAnimation)
                .Drive(CupertinoRouteTweens.RightMiddle);
            _secondaryPositionAnimation = (_secondaryPositionCurve ?? CurrentWidget.SecondaryRouteAnimation)
                .Drive(CupertinoRouteTweens.MiddleLeft);
            _primaryShadowAnimation = (_primaryShadowCurve ?? CurrentWidget.PrimaryRouteAnimation)
                .Drive(CupertinoEdgeShadowDecoration.Tween);
        }

        private void DisposeCurves()
        {
            _primaryPositionCurve?.Dispose();
            _secondaryPositionCurve?.Dispose();
            _primaryShadowCurve?.Dispose();
            _primaryPositionCurve = null;
            _secondaryPositionCurve = null;
            _primaryShadowCurve = null;
        }
    }
}

/// <summary>The bottom-up iOS transition used by fullscreen dialogs.</summary>
public class CupertinoFullscreenDialogTransition : StatefulWidget
{
    public CupertinoFullscreenDialogTransition(
        Animation<double> primaryRouteAnimation,
        Animation<double> secondaryRouteAnimation,
        Widget child,
        bool linearTransition,
        Key? key = null) : base(key)
    {
        PrimaryRouteAnimation = primaryRouteAnimation
                                ?? throw new ArgumentNullException(nameof(primaryRouteAnimation));
        SecondaryRouteAnimation = secondaryRouteAnimation
                                  ?? throw new ArgumentNullException(nameof(secondaryRouteAnimation));
        Child = child ?? throw new ArgumentNullException(nameof(child));
        LinearTransition = linearTransition;
    }

    public Animation<double> PrimaryRouteAnimation { get; }

    public Animation<double> SecondaryRouteAnimation { get; }

    public bool LinearTransition { get; }

    public Widget Child { get; }

    public override State CreateState() => new CupertinoFullscreenDialogTransitionState();

    private sealed class CupertinoFullscreenDialogTransitionState : State<CupertinoFullscreenDialogTransition>
    {
        private Animation<Offset> _primaryPositionAnimation = null!;
        private Animation<Offset> _secondaryPositionAnimation = null!;
        private CurvedAnimation? _primaryPositionCurve;
        private CurvedAnimation? _secondaryPositionCurve;

        private CupertinoFullscreenDialogTransition CurrentWidget =>
            (CupertinoFullscreenDialogTransition)StateWidget;

        public override void InitState()
        {
            base.InitState();
            SetupAnimation();
        }

        public override void DidUpdateWidget(CupertinoFullscreenDialogTransition oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            var oldTransition = (CupertinoFullscreenDialogTransition)oldWidget;
            if (!ReferenceEquals(oldTransition.PrimaryRouteAnimation, CurrentWidget.PrimaryRouteAnimation)
                || !ReferenceEquals(oldTransition.SecondaryRouteAnimation, CurrentWidget.SecondaryRouteAnimation)
                || oldTransition.LinearTransition != CurrentWidget.LinearTransition)
            {
                DisposeCurves();
                SetupAnimation();
            }
        }

        public override Widget Build(BuildContext context)
        {
            TextDirection textDirection = Directionality.Of(context);
            return new SlideTransition(
                position: _secondaryPositionAnimation,
                textDirection: textDirection,
                transformHitTests: false,
                child: new SlideTransition(
                    position: _primaryPositionAnimation,
                    child: CurrentWidget.Child));
        }

        public override void Dispose()
        {
            DisposeCurves();
            base.Dispose();
        }

        private void SetupAnimation()
        {
            _primaryPositionCurve = new CurvedAnimation(
                CurrentWidget.PrimaryRouteAnimation,
                Curves.LinearToEaseOut,
                new FlippedCurve(Curves.LinearToEaseOut));
            _primaryPositionAnimation = _primaryPositionCurve.Drive(CupertinoRouteTweens.BottomUp);
            Animation<double> secondaryParent;
            if (CurrentWidget.LinearTransition)
            {
                secondaryParent = CurrentWidget.SecondaryRouteAnimation;
            }
            else
            {
                _secondaryPositionCurve = new CurvedAnimation(
                    CurrentWidget.SecondaryRouteAnimation,
                    Curves.LinearToEaseOut,
                    Curves.EaseInToLinear);
                secondaryParent = _secondaryPositionCurve;
            }

            _secondaryPositionAnimation = secondaryParent.Drive(CupertinoRouteTweens.MiddleLeft);
        }

        private void DisposeCurves()
        {
            _primaryPositionCurve?.Dispose();
            _secondaryPositionCurve?.Dispose();
            _primaryPositionCurve = null;
            _secondaryPositionCurve = null;
        }
    }
}

/// <summary>
/// A <see cref="PageTransitionsBuilder"/> that provides an iOS-style page transition animation: the page slides
/// in from the right and exits in reverse, and shifts to the left in parallax when another page covers it.
/// </summary>
public class CupertinoPageTransitionsBuilder : PageTransitionsBuilder
{
    internal const double BackGestureWidth = 20.0;
    internal const double MinFlingVelocity = 1.0;
    internal static readonly TimeSpan DroppedSwipePageAnimationDuration = TimeSpan.FromMilliseconds(350);

    public override TimeSpan TransitionDuration =>
        CupertinoRouteTransitionMixin<object>.CupertinoTransitionDuration;

    public override DelegatedTransitionBuilder DelegatedTransition => CupertinoPageTransition.DelegatedTransition;

    public override Widget BuildTransitions(
        PageRoute route,
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => CupertinoRouteTransitionMixin<object>.BuildPageTransitions(
        route,
        context,
        animation,
        secondaryAnimation,
        child);
}

/// <summary>A non-opaque iOS popup route that springs up from the bottom edge.</summary>
public class CupertinoModalPopupRoute<T> : PopupRoute
{
    internal override Type ResultType => typeof(T);

    private static readonly VectorTween OffsetTween = new(
        begin: new Offset(0.0, 1.0),
        end: new Offset(0.0, 0.0));

    private readonly bool _barrierDismissible;
    private readonly Color? _barrierColor;
    private readonly bool _usesDefaultBarrierColor;
    private readonly bool _semanticsDismissible;
    private readonly string _barrierLabel;

    public CupertinoModalPopupRoute(
        WidgetBuilder builder,
        string barrierLabel = "Dismiss",
        Color? barrierColor = null,
        bool barrierDismissible = true,
        bool semanticsDismissible = false,
        ImageFilter? filter = null,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        Offset? anchorPoint = null) : base(settings, filter, requestFocus)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        _barrierLabel = barrierLabel ?? throw new ArgumentNullException(nameof(barrierLabel));
        _barrierColor = barrierColor;
        _usesDefaultBarrierColor = barrierColor is null;
        _barrierDismissible = barrierDismissible;
        _semanticsDismissible = semanticsDismissible;
        AnchorPoint = anchorPoint;
    }

    /// <summary>A builder that builds the widget tree for the <see cref="CupertinoModalPopupRoute{T}"/>.</summary>
    public WidgetBuilder Builder { get; }

    public override string BarrierLabel => _barrierLabel;

    public override Color? BarrierColor => _usesDefaultBarrierColor
        ? Navigator is null
            ? new Color(0x33000000)
            : CupertinoRouteConstants.ModalBarrierColor.ResolveFrom(Navigator.Context)
        : _barrierColor;

    public override bool BarrierDismissible => _barrierDismissible;

    public override bool SemanticsDismissible => _semanticsDismissible;

    public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(335);

    public Offset? AnchorPoint { get; }

    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();
    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    protected internal override Simulation? CreateSimulation(bool forward)
    {
        return new SpringSimulation(
            CupertinoRoutePhysics.StandardSpring,
            Controller.Value,
            forward ? 1.0 : 0.0,
            velocity: 0.0,
            snapToEnd: true,
            tolerance: CupertinoRoutePhysics.StandardTolerance);
    }

    public override Widget BuildPage(BuildContext context)
    {
        _ = context;
        return new CupertinoUserInterfaceLevel(
            data: CupertinoUserInterfaceLevelData.Elevated,
            child: new DisplayFeatureSubScreen(
                anchorPoint: AnchorPoint,
                child: new Builder(Builder)));
    }

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        _ = context;
        _ = secondaryAnimation;
        return new Align(
            alignment: Alignment.BottomCenter,
            child: new FractionalTranslation(
                translation: (Offset)OffsetTween.Transform(animation.Value),
                child: child));
    }

}

internal static class CupertinoRouteTweens
{
    public static VectorTween RightMiddle { get; } = new(
        begin: new Offset(1.0, 0.0),
        end: new Offset(0.0, 0.0));

    public static VectorTween MiddleLeft { get; } = new(
        begin: new Offset(0.0, 0.0),
        end: new Offset(-1.0 / 3.0, 0.0));

    public static VectorTween BottomUp { get; } = new(
        begin: new Offset(0.0, 1.0),
        end: new Offset(0.0, 0.0));
}

internal sealed class DirectionalCurveAnimation : Animation<double>
{
    private readonly Animation<double> _parent;
    private readonly Curve _forwardCurve;
    private readonly Curve _reverseCurve;

    public DirectionalCurveAnimation(
        Animation<double> parent,
        Curve forwardCurve,
        Curve reverseCurve)
    {
        _parent = parent ?? throw new ArgumentNullException(nameof(parent));
        _forwardCurve = forwardCurve ?? throw new ArgumentNullException(nameof(forwardCurve));
        _reverseCurve = reverseCurve ?? throw new ArgumentNullException(nameof(reverseCurve));
    }

    public override double Value => Status == AnimationStatus.Reverse
        ? _reverseCurve.Transform(_parent.Value)
        : _forwardCurve.Transform(_parent.Value);

    public override AnimationStatus Status => _parent.Status;

    public override void AddListener(Action listener) => _parent.AddListener(listener);

    public override void RemoveListener(Action listener) => _parent.RemoveListener(listener);

    public override void AddStatusListener(Action<AnimationStatus> listener) =>
        _parent.AddStatusListener(listener);

    public override void RemoveStatusListener(Action<AnimationStatus> listener) =>
        _parent.RemoveStatusListener(listener);
}

internal sealed record CupertinoEdgeShadowDecoration : Decoration
{
    private static readonly IReadOnlyList<Color> ShadowColors =
    [
        new Color(0x04000000),
        CupertinoColors.Transparent,
    ];

    private readonly IReadOnlyList<Color>? _colors;

    private CupertinoEdgeShadowDecoration(IReadOnlyList<Color>? colors = null)
    {
        _colors = colors;
    }

    public static DecorationTween Tween { get; } = new(
        begin: new CupertinoEdgeShadowDecoration(),
        end: new CupertinoEdgeShadowDecoration(ShadowColors));

    public static CupertinoEdgeShadowDecoration? Lerp(
        CupertinoEdgeShadowDecoration? a,
        CupertinoEdgeShadowDecoration? b,
        double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        IReadOnlyList<Color>? aColors = a?._colors;
        IReadOnlyList<Color>? bColors = b?._colors;
        if (aColors is null && bColors is null)
        {
            return b ?? a;
        }

        int colorCount = bColors?.Count ?? aColors!.Count;
        if (aColors is not null && bColors is not null && aColors.Count != bColors.Count)
        {
            throw new InvalidOperationException("Cupertino edge-shadow gradients must have matching lengths.");
        }

        var colors = new List<Color>(colorCount);
        for (int index = 0; index < colorCount; index += 1)
        {
            colors.Add(LerpColor(aColors?[index], bColors?[index], t));
        }

        return new CupertinoEdgeShadowDecoration(colors);
    }

    public override Decoration? LerpFrom(Decoration? a, double t)
    {
        return a is CupertinoEdgeShadowDecoration decoration
            ? Lerp(decoration, this, t)
            : Lerp(null, this, t);
    }

    public override Decoration? LerpTo(Decoration? b, double t)
    {
        return b is CupertinoEdgeShadowDecoration decoration
            ? Lerp(this, decoration, t)
            : Lerp(this, null, t);
    }

    public override BoxPainter CreateBoxPainter(Action? onChanged = null)
    {
        return new CupertinoEdgeShadowPainter(this, onChanged);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new IterableProperty<Color>("colors", _colors));
    }

    private static Color LerpColor(Color? a, Color? b, double t) => Color.Lerp(a, b, t)!;

    private sealed class CupertinoEdgeShadowPainter : BoxPainter
    {
        private readonly CupertinoEdgeShadowDecoration _decoration;

        public CupertinoEdgeShadowPainter(
            CupertinoEdgeShadowDecoration decoration,
            Action? onChanged) : base(onChanged)
        {
            _decoration = decoration;
        }

        public override void Paint(
            Canvas canvas,
            Offset offset,
            ImageConfiguration configuration)
        {
            IReadOnlyList<Color>? colors = _decoration._colors;
            if (colors is null || configuration.Size is not { } size)
            {
                return;
            }

            double shadowWidth = 0.05 * size.Width;
            double shadowHeight = size.Height;
            double bandWidth = shadowWidth / (colors.Count - 1);
            TextDirection textDirection = configuration.TextDirection
                ?? throw new InvalidOperationException("The Cupertino page shadow requires a text direction.");
            double shadowDirection = textDirection == TextDirection.Rtl ? 1.0 : -1.0;
            double start = textDirection == TextDirection.Rtl ? offset.Dx + size.Width : offset.Dx;

            for (double dx = 0.0; dx < shadowWidth; dx += 1.0)
            {
                int bandColorIndex = Math.Min((int)(dx / bandWidth), colors.Count - 2);
                double localT = (dx % bandWidth) / bandWidth;
                Color color = LerpColor(colors[bandColorIndex], colors[bandColorIndex + 1], localT);
                double x = start + (shadowDirection * dx);
                canvas.DrawRect(
                    Rect.FromLTWH(x - 1.0, offset.Dy, 1.0, shadowHeight),
                    new Paint { Color = color });
            }
        }
    }
}

/// <summary>Dart's private <c>_CupertinoBackGestureDetector</c>.</summary>
/// <remarks>
/// The recognizer adds a pointer only when <see cref="EnabledCallback"/> allows it, which is why this is not a
/// <see cref="GestureDetector"/>.
/// </remarks>
internal sealed class CupertinoBackGestureDetector : StatefulWidget
{
    public CupertinoBackGestureDetector(
        Func<bool> enabledCallback,
        Func<CupertinoBackGestureController> onStartPopGesture,
        Widget child)
    {
        EnabledCallback = enabledCallback;
        OnStartPopGesture = onStartPopGesture;
        Child = child;
    }

    public Widget Child { get; }

    public Func<bool> EnabledCallback { get; }

    public Func<CupertinoBackGestureController> OnStartPopGesture { get; }

    public override State CreateState() => new CupertinoBackGestureDetectorState();
}

internal sealed class CupertinoBackGestureDetectorState : State<CupertinoBackGestureDetector>
{
    private CupertinoBackGestureController? _backGestureController;
    private HorizontalDragGestureRecognizer _recognizer = null!;

    public override void InitState()
    {
        base.InitState();
        _recognizer = new HorizontalDragGestureRecognizer
        {
            OnStart = HandleDragStart,
            OnUpdate = HandleDragUpdate,
            OnEnd = HandleDragEnd,
            OnCancel = HandleDragCancel,
        };
    }

    public override void Dispose()
    {
        _recognizer.Dispose();

        // If this is disposed during a drag, call navigator.DidStopUserGesture.
        if (_backGestureController is not null)
        {
            SchedulerBinding.Instance.AddPostFrameCallback(_ =>
            {
                if (_backGestureController?.Navigator.Mounted ?? false)
                {
                    _backGestureController.Navigator.DidStopUserGesture();
                }

                _backGestureController = null;
            });
        }

        base.Dispose();
    }

    private void HandleDragStart(DragStartDetails details)
    {
        _ = details;
        _backGestureController = Widget.OnStartPopGesture();
    }

    private void HandleDragUpdate(DragUpdateDetails details) => _backGestureController!.DragUpdate(
        ConvertToLogical(details.PrimaryDelta!.Value / Context.Size!.Value.Width));

    private void HandleDragEnd(DragEndDetails details)
    {
        _backGestureController!.DragEnd(
            ConvertToLogical(details.Velocity.PixelsPerSecond.Dx / Context.Size!.Value.Width));
        _backGestureController = null;
    }

    private void HandleDragCancel()
    {
        // This can be called even if start is not called, paired with the "down" event that we don't consider here.
        _backGestureController?.DragEnd(0.0);
        _backGestureController = null;
    }

    private void HandlePointerDown(PointerDownEvent pointerEvent)
    {
        if (Widget.EnabledCallback())
        {
            _recognizer.AddPointer(pointerEvent);
        }
    }

    private double ConvertToLogical(double value) =>
        Directionality.Of(Context) == TextDirection.Rtl ? -value : value;

    public override Widget Build(BuildContext context)
    {
        // For devices with notches, the drag area needs to be larger on the side that has the notch.
        double dragAreaWidth = Directionality.Of(context) == TextDirection.Rtl
            ? MediaQuery.PaddingOf(context).Right
            : MediaQuery.PaddingOf(context).Left;
        return new Stack(
            fit: StackFit.Passthrough,
            children:
            [
                Widget.Child,
                new PositionedDirectional(
                    start: 0.0,
                    width: Math.Max(dragAreaWidth, CupertinoPageTransitionsBuilder.BackGestureWidth),
                    top: 0.0,
                    bottom: 0.0,
                    child: new Listener(
                        onPointerDown: HandlePointerDown,
                        behavior: HitTestBehavior.Translucent)),
            ]);
    }
}

/// <summary>
/// Dart's private <c>_CupertinoBackGestureController</c>: drives an iOS-style back gesture. It is created when the
/// drag starts, which is also when it tells the navigator that a user gesture is in progress.
/// </summary>
internal sealed class CupertinoBackGestureController
{
    public CupertinoBackGestureController(
        NavigatorState navigator,
        AnimationController controller,
        Func<bool> getIsActive,
        Func<bool> getIsCurrent)
    {
        Navigator = navigator;
        Controller = controller;
        GetIsActive = getIsActive;
        GetIsCurrent = getIsCurrent;
        navigator.DidStartUserGesture();
    }

    public AnimationController Controller { get; }

    public NavigatorState Navigator { get; }

    public Func<bool> GetIsActive { get; }

    public Func<bool> GetIsCurrent { get; }

    /// <summary>
    /// The drag gesture has changed by <paramref name="delta"/>. The total range of the drag should be 0.0 to 1.0.
    /// </summary>
    public void DragUpdate(double delta) => Controller.SetValue(Controller.Value - delta);

    /// <summary>
    /// The drag gesture has ended with a horizontal motion of <paramref name="velocity"/> as a fraction of screen
    /// width per second.
    /// </summary>
    public void DragEnd(double velocity)
    {
        // Fling in the appropriate direction. This curve has been determined through rigorously eyeballing native
        // iOS animations.
        Curve animationCurve = Curves.FastEaseInToSlowEaseOut;
        bool isCurrent = GetIsCurrent();
        bool animateForward;
        if (!isCurrent)
        {
            // If the page has already been navigated away from, then the animation direction depends on whether or
            // not it's still in the navigation stack, regardless of velocity or drag position. For example, if a
            // route is being slowly dragged back by just a few pixels, but then a programmatic pop occurs, the
            // route should still be animated off the screen.
            animateForward = GetIsActive();
        }
        else if (Math.Abs(velocity) >= CupertinoPageTransitionsBuilder.MinFlingVelocity)
        {
            // If the user releases the page before mid screen with sufficient velocity, or after mid screen, we
            // should animate the page out. Otherwise, the page should be animated back in.
            animateForward = velocity <= 0;
        }
        else
        {
            animateForward = Controller.Value > 0.5;
        }

        if (animateForward)
        {
            _ = Controller.AnimateTo(
                1.0,
                CupertinoPageTransitionsBuilder.DroppedSwipePageAnimationDuration,
                animationCurve);
        }
        else
        {
            if (isCurrent)
            {
                // This route is destined to pop at this point. Reuse navigator's pop.
                Navigator.Pop();
            }

            // The popping may have finished inline if already at the target destination.
            if (Controller.IsAnimating)
            {
                // Otherwise, use a custom popping animation duration and curve.
                _ = Controller.AnimateBack(
                    0.0,
                    CupertinoPageTransitionsBuilder.DroppedSwipePageAnimationDuration,
                    animationCurve);
            }
        }

        if (!Controller.IsAnimating)
        {
            Navigator.DidStopUserGesture();
            return;
        }

        // Keep UserGestureInProgress true so we don't change the curve of the page transition mid-flight since
        // CupertinoPageTransition depends on it.
        void AnimationStatusCallback(AnimationStatus status)
        {
            _ = status;
            Navigator.DidStopUserGesture();
            Controller.RemoveStatusListener(AnimationStatusCallback);
        }

        Controller.AddStatusListener(AnimationStatusCallback);
    }
}
