using Plumix;
using Plumix.Foundation;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/route.dart

/// <summary>Dart's `kCupertinoModalBarrierColor` from `cupertino_ui/lib/src/route.dart`.</summary>
public static class CupertinoRouteConstants
{
    public static CupertinoDynamicColor ModalBarrierColor { get; } = CupertinoDynamicColor.WithBrightness(
        new Color(0x33000000),
        new Color(0x7A000000));
}

/// <summary>A dialog route with iOS-style spring entrance/exit transitions.</summary>
public sealed class CupertinoDialogRoute<T> : RawDialogRoute<T>
{
    // The curve and initial scale values were mostly eyeballed from iOS, however they reuse the same
    // animation curve that was modeled after native page transitions.
    private static readonly Tween<double> DialogScaleTween = new(1.3, 1.0);

    public CupertinoDialogRoute(
        WidgetBuilder builder,
        BuildContext context,
        bool barrierDismissible = true,
        Color? barrierColor = null,
        string? barrierLabel = null,
        TimeSpan? transitionDuration = null,
        RouteTransitionsBuilder? transitionBuilder = null,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        Offset? anchorPoint = null) : base(
        pageBuilder: (pageContext, _, _) => builder(pageContext),
        barrierDismissible: barrierDismissible,
        barrierColor: barrierColor ?? CupertinoRouteConstants.ModalBarrierColor.ResolveFrom(context),
        barrierLabel: barrierLabel ?? CupertinoLocalizations.Of(context).ModalBarrierDismissLabel,
        transitionDuration: transitionDuration ?? TimeSpan.FromMilliseconds(250),
        transitionBuilder: transitionBuilder,
        settings: settings,
        requestFocus: requestFocus,
        anchorPoint: anchorPoint)
    {
        TransitionBuilder = transitionBuilder;
    }

    /// <summary>Custom transition builder.</summary>
    public RouteTransitionsBuilder? TransitionBuilder { get; set; }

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

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        if (TransitionBuilder is not null)
        {
            return base.BuildTransitions(context, animation, secondaryAnimation, child);
        }

        if (animation.Status == AnimationStatus.Reverse)
        {
            return new FadeTransition(opacity: animation, child: child);
        }

        return new FadeTransition(
            opacity: animation,
            child: new ScaleTransition(scale: animation.Drive(DialogScaleTween), child: child));
    }
}

/// <summary>Dart's free function `showCupertinoDialog`.</summary>
public static class CupertinoDialogs
{
    public static Task<T?> ShowCupertinoModalPopup<T>(
        BuildContext context,
        WidgetBuilder builder,
        ImageFilter? filter = null,
        Color? barrierColor = null,
        bool barrierDismissible = true,
        bool useRootNavigator = true,
        bool semanticsDismissible = false,
        RouteSettings? routeSettings = null,
        Offset? anchorPoint = null,
        bool? requestFocus = null)
    {
        Color resolvedBarrierColor = barrierColor
                                     ?? CupertinoRouteConstants.ModalBarrierColor.ResolveFrom(context);
        var route = new CupertinoModalPopupRoute<T>(
            builder: builder,
            filter: filter,
            barrierColor: resolvedBarrierColor,
            barrierDismissible: barrierDismissible,
            semanticsDismissible: semanticsDismissible,
            settings: routeSettings,
            anchorPoint: anchorPoint,
            requestFocus: requestFocus);
        Navigator.Of(context, rootNavigator: useRootNavigator).Push(route);
        return route.Popped;
    }

    public static Task<T?> ShowCupertinoDialog<T>(
        BuildContext context,
        WidgetBuilder builder,
        string? barrierLabel = null,
        Color? barrierColor = null,
        bool useRootNavigator = true,
        bool barrierDismissible = false,
        RouteSettings? routeSettings = null,
        Offset? anchorPoint = null,
        bool? requestFocus = null)
    {
        var route = new CupertinoDialogRoute<T>(
            builder: builder,
            context: context,
            barrierDismissible: barrierDismissible,
            barrierColor: barrierColor,
            barrierLabel: barrierLabel,
            settings: routeSettings,
            requestFocus: requestFocus,
            anchorPoint: anchorPoint);
        Navigator.Of(context, rootNavigator: useRootNavigator).Push(route);
        return route.Popped;
    }
}
