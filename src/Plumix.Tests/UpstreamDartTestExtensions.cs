using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// C#-only test infrastructure: the flutter_test helpers the `*UpstreamDartParityTests` classes need on top of
// `FrameworkDartTester` and `PaintPattern`.

namespace Plumix.Tests;

internal static class UpstreamDartTestExtensions
{
    // matchers.dart's `precisionErrorTolerance`, the default epsilon of `moreOrLessEquals` and its siblings.
    internal const double PrecisionErrorTolerance = 1e-10;

    /// <summary>Dart's <c>Duration(milliseconds: value)</c>.</summary>
    public static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    /// <summary>Dart's <c>await future</c> on a framework future.</summary>
    public static void Await(Task task)
    {
        Assert.True(EventLoopPump.SpinUntil(() => task.IsCompleted), "the future never completed");
        task.GetAwaiter().GetResult();
    }

    /// <summary>Dart's <c>await future</c> for a value task.</summary>
    public static T Await<T>(ValueTask<T> task) => Await(task.AsTask());

    /// <inheritdoc cref="Await(Task)"/>
    public static T Await<T>(Task<T> task)
    {
        Await((Task)task);
        return task.Result;
    }

    /// <summary><c>moreOrLessEquals(expected, epsilon: epsilon)</c> and <c>closeTo</c>.</summary>
    public static void Near(double expected, double? actual, double epsilon = PrecisionErrorTolerance) =>
        Assert.True(
            actual is { } value && Math.Abs(value - expected) <= epsilon,
            $"Expected {expected} (±{epsilon}), got {actual}");

    /// <summary><c>offsetMoreOrLessEquals(expected, epsilon: epsilon)</c>.</summary>
    public static void Near(Offset expected, Offset actual, double epsilon = PrecisionErrorTolerance) =>
        Assert.True((actual - expected).Distance <= epsilon, $"Expected {expected} (±{epsilon}), got {actual}");

    /// <summary>input_decorator_test.dart's <c>getBorder</c>: the border the painter paints right now.</summary>
    public static InputBorder BorderValue(this InputBorderPainter painter) =>
        painter.Border.Evaluate(painter.BorderAnimation);

    /// <summary><c>rectMoreOrLessEquals(expected, epsilon: epsilon)</c>.</summary>
    public static void Near(Rect expected, Rect actual, double epsilon = PrecisionErrorTolerance)
    {
        double[] deltas =
        [
            actual.Left - expected.Left,
            actual.Top - expected.Top,
            actual.Right - expected.Right,
            actual.Bottom - expected.Bottom,
        ];
        Assert.True(
            deltas.All(delta => Math.Abs(delta) <= epsilon),
            $"Expected {expected} (±{epsilon}), got {actual}");
    }

    /// <summary><c>inExclusiveRange(low, high)</c>.</summary>
    public static void InExclusiveRange(double low, double high, double actual) =>
        Assert.True(actual > low && actual < high, $"Expected a value between {low} and {high}, got {actual}");

    /// <summary><c>unorderedEquals(expected)</c>.</summary>
    public static void UnorderedEquals<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        List<T> rest = [.. actual];
        Assert.All(expected, item => Assert.True(rest.Remove(item), $"{item} is missing"));
        Assert.Empty(rest);
    }

    /// <summary>mock_canvas.dart's <c>..drrect(outer:, inner:, color:)</c>.</summary>
    public static PaintPattern DRRect(
        this PaintPattern pattern,
        RRect? outer = null,
        RRect? inner = null,
        Color? color = null) => pattern.Something(call =>
    {
        if (call.Method != "drawDRRect")
        {
            return false;
        }

        if (outer is { } expectedOuter)
        {
            Assert.Equal(expectedOuter, call.RRect);
        }

        if (inner is { } expectedInner)
        {
            Assert.Equal(expectedInner, call.InnerRRect);
        }

        if (color is not null)
        {
            ColorMatchers.AssertSameColorAs(color, call.Color);
        }

        return true;
    });

    /// <summary>
    /// flutter_test's <c>FinderBase.hitTestable({at})</c>: only the matches a pointer at that point reaches.
    /// </summary>
    public static Finder HitTestable(this Finder finder, Alignment? at = null) => new HitTestableFinder(
        finder,
        at ?? Alignment.Center);

    private sealed class HitTestableFinder(Finder parent, Alignment alignment) : Finder(parent.SkipOffstage)
    {
        public override string Description => $"{parent.Description} (considering only hit-testable ones)";

        protected internal override IEnumerable<Element> AllCandidates(FrameworkDartTester tester) =>
            parent.Evaluate(tester);

        protected internal override IEnumerable<Element> FindInCandidates(IEnumerable<Element> candidates) =>
            candidates.Where(IsHitTestable);

        private bool IsHitTestable(Element candidate)
        {
            var box = (RenderBox)candidate.FindRenderObject()!;
            Offset absoluteOffset = box.LocalToGlobal(alignment.AlongSize(box.Size));
            var result = new HitTestResult();
            FrameworkDartTester.RequireCurrent().RenderView.HitTest(result, absoluteOffset);
            return result.Path.Any(entry => ReferenceEquals(entry.Target, box));
        }
    }
}
