using Plumix.Foundation;

namespace Plumix;

// Dart parity source: flutter/packages/flutter/lib/src/animation/listener_helpers.dart

/// <summary>
/// The notification bodies of Dart's <c>AnimationLocalListenersMixin</c> and
/// <c>AnimationLocalStatusListenersMixin</c>. C# has no mixins, so the animations keep their own lists.
/// </summary>
internal static class AnimationListenerHelpers
{
    /// <summary>
    /// Calls all the listeners. A listener removed by an earlier one is skipped, and an exception is reported
    /// without keeping the other listeners from being called.
    /// </summary>
    public static void NotifyListeners(HashedObserverList<Action> listeners, object owner)
    {
        if (listeners.IsEmpty)
        {
            return;
        }

        foreach (Action listener in listeners.ToList())
        {
            try
            {
                if (listeners.Contains(listener))
                {
                    listener();
                }
            }
            catch (Exception exception)
            {
                ReportError(exception, owner, "listeners");
            }
        }
    }

    /// <summary>Calls all the status listeners, with the same guarantees as for the value listeners.</summary>
    public static void NotifyStatusListeners(
        List<Action<AnimationStatus>> statusListeners,
        AnimationStatus status,
        object owner)
    {
        if (statusListeners.Count == 0)
        {
            return;
        }

        foreach (Action<AnimationStatus> listener in statusListeners.ToArray())
        {
            try
            {
                if (statusListeners.Contains(listener))
                {
                    listener(status);
                }
            }
            catch (Exception exception)
            {
                ReportError(exception, owner, "status listeners");
            }
        }
    }

    private static void ReportError(Exception exception, object owner, string kind)
    {
        string type = Diagnostics.DescribeType(owner.GetType());
        InformationCollector? collector = Constants.KDebugMode
            ? () =>
            [
                new DiagnosticsProperty<object>(
                    $"The {type} notifying {kind} was",
                    owner,
                    style: DiagnosticsTreeStyle.ErrorProperty),
            ]
            : null;
        FlutterError.ReportError(new FlutterErrorDetails(
            exception: exception,
            stack: exception.StackTrace,
            library: "animation library",
            context: new ErrorDescription($"while notifying {kind} for {type}"),
            informationCollector: collector));
    }
}
