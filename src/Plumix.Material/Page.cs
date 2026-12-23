using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/page.dart

/// <summary>Marks every <see cref="MaterialRouteTransitionMixin{T}"/> whatever its result type.</summary>
internal interface IMaterialRouteTransition;

/// <summary>
/// A modal route that replaces the entire screen with a platform-adaptive transition, configured by
/// <see cref="PageTransitionsTheme"/>.
/// </summary>
/// <typeparam name="T">The return type of the route, delivered by <see cref="Popped"/>.</typeparam>
public class MaterialPageRoute<T> : MaterialRouteTransitionMixin<T>
{
    private Task<T?>? _typedCompleted;
    private Task<T?>? _typedPopped;

    /// <summary>Constructs a route whose contents are defined by <paramref name="builder"/>.</summary>
    public MaterialPageRoute(
        WidgetBuilder builder,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool includeRouteSemantics = true,
        bool barrierDismissible = false,
        TraversalEdgeBehavior? traversalEdgeBehavior = null,
        TraversalEdgeBehavior? directionalTraversalEdgeBehavior = null) : base(
        settings,
        requestFocus,
        maintainState,
        fullscreenDialog,
        allowSnapshotting,
        barrierDismissible,
        traversalEdgeBehavior,
        directionalTraversalEdgeBehavior)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        IncludeRouteSemantics = includeRouteSemantics;
        DebugAssertions.Assert(Opaque);
    }

    /// <summary>Builds the primary contents of the route.</summary>
    public WidgetBuilder Builder { get; }

    public override bool IncludeRouteSemantics { get; }

    public override string DebugLabel => $"{base.DebugLabel}({Settings.Name ?? "null"})";

    /// <summary>Completes after the reverse transition and overlay disposal.</summary>
    public new Task<T?> Completed => _typedCompleted ??= CompletedAs<T>();

    /// <summary>Completes with the result as soon as the route is popped.</summary>
    public new Task<T?> Popped => _typedPopped ??= PoppedAs<T>();

    protected override Widget BuildContent(BuildContext context) => Builder(context);
}

/// <summary>
/// C#-only spelling of Dart's <c>MaterialPageRoute</c> without a type argument
/// (<c>MaterialPageRoute&lt;dynamic&gt;</c>).
/// </summary>
public class MaterialPageRoute : MaterialPageRoute<object?>
{
    /// <inheritdoc cref="MaterialPageRoute{T}"/>
    public MaterialPageRoute(
        WidgetBuilder builder,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool includeRouteSemantics = true,
        bool barrierDismissible = false,
        TraversalEdgeBehavior? traversalEdgeBehavior = null,
        TraversalEdgeBehavior? directionalTraversalEdgeBehavior = null) : base(
        builder,
        settings,
        requestFocus,
        maintainState,
        fullscreenDialog,
        allowSnapshotting,
        includeRouteSemantics,
        barrierDismissible,
        traversalEdgeBehavior,
        directionalTraversalEdgeBehavior)
    {
    }
}

/// <summary>
/// Provides platform-adaptive transitions for a route: Dart's <c>MaterialRouteTransitionMixin</c>, an abstract
/// base because C# has no mixins.
/// </summary>
public abstract class MaterialRouteTransitionMixin<T> : PageRoute, IMaterialRouteTransition
{
    internal override Type ResultType => typeof(T);

    protected MaterialRouteTransitionMixin(
        RouteSettings? settings = null,
        bool? requestFocus = null,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool barrierDismissible = false,
        TraversalEdgeBehavior? traversalEdgeBehavior = null,
        TraversalEdgeBehavior? directionalTraversalEdgeBehavior = null) : base(
        settings,
        fullscreenDialog,
        maintainState,
        requestFocus: requestFocus,
        traversalEdgeBehavior: traversalEdgeBehavior,
        directionalTraversalEdgeBehavior: directionalTraversalEdgeBehavior,
        allowSnapshotting: allowSnapshotting,
        barrierDismissible: barrierDismissible)
    {
    }

    /// <summary>Builds the primary contents of the route.</summary>
    protected abstract Widget BuildContent(BuildContext context);

    /// <summary>
    /// Whether this route introduces a route scope in the semantics tree. Defaults to true.
    /// </summary>
    /// <remarks>
    /// When true, screen readers can treat pushes and pops of this route as navigation to a new screen and
    /// announce the change to users. Set this to false for routes that update only part of the screen, such as
    /// tab or shell content in a nested navigator.
    /// </remarks>
    public virtual bool IncludeRouteSemantics => true;

    public override TimeSpan TransitionDuration => GetPageTransitionBuilder(Navigator!.Context).TransitionDuration;

    public override TimeSpan ReverseTransitionDuration =>
        GetPageTransitionBuilder(Navigator!.Context).ReverseTransitionDuration;

    private static PageTransitionsBuilder GetPageTransitionBuilder(BuildContext context)
    {
        TargetPlatform platform = Theme.Of(context).Platform;
        PageTransitionsTheme pageTransitionsTheme = Theme.Of(context).PageTransitionsTheme;
        if (pageTransitionsTheme.Builders.TryGetValue(platform, out PageTransitionsBuilder? builder))
        {
            return builder;
        }

        return platform is TargetPlatform.IOS or TargetPlatform.MacOS
            ? PageTransitionsTheme.FallbackCupertinoBuilder
            : PageTransitionsTheme.FallbackZoomBuilder;
    }

    // The transitionDuration is used to create the AnimationController which is only built once, so when page
    // transitions change, the controller's durations are refreshed before each run.
    public override TickerFuture DidPush()
    {
        Controller.Duration = TransitionDuration;
        return base.DidPush();
    }

    public override bool DidPop(object? result)
    {
        Controller.ReverseDuration = ReverseTransitionDuration;
        return base.DidPop(result);
    }

    public override Color? BarrierColor => null;

    public override string? BarrierLabel => null;

    public override DelegatedTransitionBuilder? DelegatedTransition => BuildDelegatedTransition;

    private static Widget? BuildDelegatedTransition(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        bool allowSnapshotting,
        Widget? child)
    {
        PageTransitionsTheme theme = Theme.Of(context).PageTransitionsTheme;
        DelegatedTransitionBuilder? themeDelegatedTransition =
            theme.DelegatedTransition(Theme.Of(context).Platform);
        return themeDelegatedTransition?.Invoke(context, animation, secondaryAnimation, allowSnapshotting, child);
    }

    public override bool CanTransitionTo(TransitionRoute nextRoute)
    {
        // Don't perform outgoing animation if the next route is a fullscreen dialog, or there is no matching
        // transition to use.
        bool nextRouteIsNotFullscreen = nextRoute is not PageRoute { FullscreenDialog: true };

        // If the next route has a delegated transition, then this route is able to use that delegated
        // transition to smoothly sync with the next route's transition.
        bool nextRouteHasDelegatedTransition = nextRoute is ModalRoute { DelegatedTransition: not null };

        // Otherwise if the next route has the same route transition mixin as this one, then this route will
        // already be synced with its transition.
        return nextRouteIsNotFullscreen
               && (nextRoute is IMaterialRouteTransition || nextRouteHasDelegatedTransition);
    }

    public override bool CanTransitionFrom(TransitionRoute previousRoute) =>
        // Suppress previous route from transitioning if this is a fullscreenDialog route.
        previousRoute is PageRoute && !FullscreenDialog;

    public override Widget BuildPage(BuildContext context)
    {
        Widget result = BuildContent(context);
        return IncludeRouteSemantics
            ? new Semantics(scopesRoute: true, explicitChildNodes: true, child: result)
            : result;
    }

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) => Theme.Of(context).PageTransitionsTheme.BuildTransitions(
        this,
        context,
        animation,
        secondaryAnimation,
        child);
}

/// <summary>A page that creates a material style <see cref="PageRoute"/> for a declarative navigator.</summary>
public record MaterialPage<T> : Plumix.Widgets.Page
{
    /// <summary>Creates a material page.</summary>
    public MaterialPage(
        Widget child,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        bool includeRouteSemantics = true,
        Key? key = null,
        bool canPop = true,
        PopInvokedWithResultCallback<T>? onPopInvoked = null,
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
        FullscreenDialog = fullscreenDialog;
        AllowSnapshotting = allowSnapshotting;
        IncludeRouteSemantics = includeRouteSemantics;
    }

    /// <summary>The content to be shown in the <see cref="Route"/> created by this page.</summary>
    public Widget Child { get; }

    /// <inheritdoc cref="ModalRoute.MaintainState"/>
    public bool MaintainState { get; }

    /// <inheritdoc cref="PageRoute.FullscreenDialog"/>
    public bool FullscreenDialog { get; }

    /// <inheritdoc cref="TransitionRoute.AllowSnapshotting"/>
    public bool AllowSnapshotting { get; }

    /// <inheritdoc cref="MaterialRouteTransitionMixin{T}.IncludeRouteSemantics"/>
    public bool IncludeRouteSemantics { get; }

    public override Route CreateRoute(BuildContext context) =>
        new PageBasedMaterialPageRoute<T>(page: this, allowSnapshotting: AllowSnapshotting);
}

/// <summary>
/// A page-based version of <see cref="MaterialPageRoute{T}"/>. It uses the builder from the page to build its
/// content, so that the content updates after the page updates.
/// </summary>
internal sealed class PageBasedMaterialPageRoute<T> : MaterialRouteTransitionMixin<T>
{
    public PageBasedMaterialPageRoute(MaterialPage<T> page, bool allowSnapshotting = true) : base(
        settings: page,
        allowSnapshotting: allowSnapshotting)
    {
        DebugAssertions.Assert(Opaque);
    }

    private MaterialPage<T> Page => (MaterialPage<T>)Settings;

    protected override Widget BuildContent(BuildContext context) => Page.Child;

    public override bool MaintainState => Page.MaintainState;

    public override bool FullscreenDialog => Page.FullscreenDialog;

    public override bool IncludeRouteSemantics => Page.IncludeRouteSemantics;

    public override string DebugLabel => $"{base.DebugLabel}({Page.Name ?? "null"})";
}
