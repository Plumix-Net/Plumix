using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// C#-only test infrastructure: no Dart parity source. The scaffolding the ports of Flutter's own material_ui
// tests share: flutter_test's `addTearDown`, its tolerant matchers and `await` on a framework `Future`.

namespace Plumix.Tests;

/// <summary>Base of the <c>*UpstreamDartParityTests</c> classes.</summary>
public abstract class UpstreamDartTestBase : IDisposable
{
    // matchers.dart's `precisionErrorTolerance`, the default epsilon of `moreOrLessEquals` and its siblings.
    internal const double PrecisionErrorTolerance = 1e-10;

    private readonly Stack<Action> _tearDowns = new();
    private readonly TargetPlatform? _previousPlatform = PlatformDefaults.DebugTargetPlatformOverride;

    protected UpstreamDartTestBase()
    {
        FocusManager.Instance.ResetForTests();
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        while (_tearDowns.Count > 0)
        {
            _tearDowns.Pop()();
        }

        PlatformDefaults.DebugTargetPlatformOverride = _previousPlatform;
        FocusManager.Instance.ResetForTests();
    }

    /// <summary>flutter_test's <c>addTearDown</c>: runs after the tester unmounted the tree.</summary>
    internal void AddTearDown(Action tearDown) => _tearDowns.Push(tearDown);

    /// <summary>Dart's <c>Duration(milliseconds: value)</c>.</summary>
    internal static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    /// <summary>Dart's cascade on an expression (<c>value..property = …</c>).</summary>
    internal static T With<T>(T value, Action<T> configure)
    {
        configure(value);
        return value;
    }

    /// <summary>Dart's <c>await future</c> on a framework future.</summary>
    internal static void Await(Task task)
    {
        Assert.True(EventLoopPump.SpinUntil(() => task.IsCompleted), "the future never completed");
        task.GetAwaiter().GetResult();
    }

    /// <inheritdoc cref="Await(Task)"/>
    internal static T Await<T>(Task<T> task)
    {
        Await((Task)task);
        return task.Result;
    }

    /// <summary><c>moreOrLessEquals(expected, epsilon: epsilon)</c> and <c>closeTo</c>.</summary>
    internal static void Near(double expected, double? actual, double epsilon = PrecisionErrorTolerance) =>
        Assert.True(
            actual is { } value && Math.Abs(value - expected) <= epsilon,
            $"Expected {expected} (±{epsilon}), got {actual}");

    /// <summary><c>offsetMoreOrLessEquals(expected, epsilon: epsilon)</c>.</summary>
    internal static void Near(Offset expected, Offset actual, double epsilon = PrecisionErrorTolerance) =>
        Assert.True((actual - expected).Distance <= epsilon, $"Expected {expected} (±{epsilon}), got {actual}");

    /// <summary><c>rectMoreOrLessEquals(expected, epsilon: epsilon)</c>.</summary>
    internal static void Near(Rect expected, Rect actual, double epsilon = PrecisionErrorTolerance) =>
        Assert.True(
            new[]
            {
                actual.Left - expected.Left,
                actual.Top - expected.Top,
                actual.Right - expected.Right,
                actual.Bottom - expected.Bottom,
            }.All(delta => Math.Abs(delta) <= epsilon),
            $"Expected {expected} (±{epsilon}), got {actual}");
}
