using Plumix.Foundation;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/dialog.dart

namespace Plumix.Widgets;

/// <summary>Signature for a function that creates a dialog route.</summary>
/// <remarks>Dart's <c>RawDialogRouteBuilder&lt;T&gt;</c>.</remarks>
public delegate Route RawDialogRouteBuilder(BuildContext context, WidgetBuilder builder);

/// <summary>The top-level functions of Dart's <c>widgets/dialog.dart</c>.</summary>
public static class RawDialogs
{
    /// <summary>Displays a dialog over the contents of the app.</summary>
    /// <remarks>
    /// Dart's <c>showRawDialog</c>: pushes <paramref name="routeBuilder"/>'s route, or a
    /// <see cref="RawDialogRoute{T}"/> whose page is <paramref name="builder"/>. The task completes with the
    /// value the dialog was popped with. For a dialog in its own window, register a
    /// <see cref="DialogWindowController"/> with the <see cref="WindowRegistry"/>.
    /// </remarks>
    public static Task<T?> ShowRawDialog<T>(
        BuildContext context,
        WidgetBuilder builder,
        RawDialogRouteBuilder? routeBuilder = null,
        bool useRootNavigator = true,
        RouteSettings? routeSettings = null,
        bool fullscreenDialog = false)
    {
        WidgetsDebug.DebugCheckHasWidgetsLocalizations(context);

        NavigatorState navigator = Navigator.Of(context, rootNavigator: useRootNavigator);

        Route route = routeBuilder?.Invoke(context, builder)
                      ?? new RawDialogRoute<T>(
                          pageBuilder: (pageContext, _, _) => builder(pageContext),
                          settings: routeSettings,
                          fullscreenDialog: fullscreenDialog);

        navigator.Push(route);
        return route is RawDialogRoute<T> rawDialogRoute ? rawDialogRoute.Popped : ResultOf<T>(route);
    }

    /// <summary>
    /// Dart's <c>navigator.push&lt;T&gt;</c> future: the route's pop result as a <typeparamref name="T"/>.
    /// </summary>
    private static async Task<T?> ResultOf<T>(Route route)
    {
        object? result = await route.Popped.ConfigureAwait(true);
        return result is T typed ? typed : default;
    }
}
