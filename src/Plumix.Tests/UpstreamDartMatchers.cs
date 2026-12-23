using System.Collections;
using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// C#-only test infrastructure: flutter_test matchers the `*UpstreamDartParityTests` classes share.

namespace Plumix.Tests;

internal static class UpstreamDartMatchers
{
    /// <summary>flutter_test's <c>isOnstage</c>.</summary>
    public static void ExpectOnstage(Finder finder) => Assert.False(IsOffstage(finder), $"{finder} is offstage");

    /// <summary>flutter_test's <c>isOffstage</c>.</summary>
    public static void ExpectOffstage(Finder finder) => Assert.True(IsOffstage(finder), $"{finder} is onstage");

    /// <summary>The events a long-pressed tooltip sends to the accessibility channel, in any order.</summary>
    public static void ExpectTooltipSemanticEvents(IEnumerable<object?> events, int nodeId)
    {
        Dictionary<string, IDictionary> byType = events.Cast<IDictionary>().ToDictionary(e => (string)e["type"]!);
        Assert.Equal(2, byType.Count);
        Assert.Equal(nodeId, Convert.ToInt32(byType["longPress"]["nodeId"]));
        Assert.Empty((IDictionary)byType["longPress"]["data"]!);
        Assert.False(byType["tooltip"].Contains("nodeId"));
        Assert.Equal("Foo", ((IDictionary)byType["tooltip"]["data"]!)["message"]);
    }

    /// <summary><c>within(distance: epsilon, from: expected)</c> for sizes: the larger of the two deltas.</summary>
    public static void Near(
        Size expected,
        Size actual,
        double epsilon = UpstreamDartTestExtensions.PrecisionErrorTolerance) => Assert.True(
        Math.Max(Math.Abs(actual.Width - expected.Width), Math.Abs(actual.Height - expected.Height)) <= epsilon,
        $"Expected {expected} (±{epsilon}), got {actual}");

    /// <summary>Dart's <c>isMethodCall(method, arguments: arguments)</c>.</summary>
    public static void ExpectMethodCall(string method, object? arguments, MethodCall actual)
    {
        Assert.Equal(method, actual.Method);
        Assert.Equal(arguments, actual.Arguments);
    }

    /// <summary><c>isNot(moreOrLessEquals(expected, epsilon: epsilon))</c>.</summary>
    public static void NotNear(double expected, double actual, double epsilon) =>
        Assert.True(Math.Abs(actual - expected) > epsilon, $"{actual} is within {epsilon} of {expected}");

    /// <summary>Dart's <c>future.whenComplete(callback)</c>.</summary>
    public static void WhenComplete(this Task future, Action callback) => EventLoop.RunAsync(async () =>
    {
        await future;
        callback();
    });

    /// <summary>Dart's <c>future.then(callback)</c> on a <c>Future&lt;void&gt;</c>.</summary>
    public static void Then(this Task future, Action callback) => future.WhenComplete(callback);

    /// <summary>Dart's <c>list.removeAt(index)</c>, which returns the removed item.</summary>
    public static T TakeAt<T>(this List<T> list, int index)
    {
        T item = list[index];
        list.RemoveAt(index);
        return item;
    }

    private static bool IsOffstage(Finder finder)
    {
        bool offstage = false;
        finder.Evaluate(FrameworkDartTester.RequireCurrent()).Single().VisitAncestorElements(ancestor =>
        {
            if (ancestor.Widget is not Offstage widget)
            {
                return true;
            }

            offstage = widget.IsOffstage;
            return false;
        });
        return offstage;
    }
}

/// <summary>flutter_test's <c>TransitionDurationObserver</c>.</summary>
internal sealed class TransitionDurationObserver : NavigatorObserver
{
    private TimeSpan? _transitionDuration;

    public TimeSpan TransitionDuration => _transitionDuration ?? throw new FlutterError(
        "No route transition has occurred, but the transition duration was requested.");

    public void PumpPastTransition(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(TransitionDuration + TimeSpan.FromMilliseconds(1));
    }

    public override void DidPush(Route route, Route? previousRoute)
    {
        _transitionDuration = (route as TransitionRoute)?.TransitionDuration ?? _transitionDuration;
        base.DidPush(route, previousRoute);
    }

    public override void DidPop(Route route, Route? previousRoute)
    {
        _transitionDuration = (route as TransitionRoute)?.ReverseTransitionDuration ?? _transitionDuration;
        base.DidPop(route, previousRoute);
    }

    public override void DidReplace(Route newRoute, Route? oldRoute)
    {
        _transitionDuration = (newRoute as TransitionRoute)?.TransitionDuration ?? _transitionDuration;
        base.DidReplace(newRoute, oldRoute);
    }
}
