using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/services/predictive_back_event.dart

public enum SwipeEdge
{
    Left,
    Right,
}

public sealed record PredictiveBackEvent
{
    public PredictiveBackEvent(
        double progress,
        SwipeEdge swipeEdge,
        Offset? touchOffset = null)
    {
        DebugAssertions.Assert(progress is >= 0.0 and <= 1.0, "progress >= 0.0 && progress <= 1.0");

        Progress = progress;
        SwipeEdge = swipeEdge;
        TouchOffset = touchOffset;
    }

    public Offset? TouchOffset { get; }

    public double Progress { get; }

    public SwipeEdge SwipeEdge { get; }

    public bool IsButtonEvent => TouchOffset is null
                                 || (Progress == 0.0 && TouchOffset.Value == new Offset(0.0, 0.0));

    public static PredictiveBackEvent FromMap(IReadOnlyDictionary<string, object?> map)
    {
        ArgumentNullException.ThrowIfNull(map);
        double progress = Convert.ToDouble(map["progress"]);
        int edge = Convert.ToInt32(map["swipeEdge"]);
        ArgumentOutOfRangeException.ThrowIfNegative(edge, "swipeEdge");
        ArgumentOutOfRangeException.ThrowIfGreaterThan(edge, (int)SwipeEdge.Right, "swipeEdge");
        var swipeEdge = (SwipeEdge)edge;
        Offset? touchOffset = null;
        if (map.TryGetValue("touchOffset", out object? rawTouchOffset)
            && rawTouchOffset is IReadOnlyList<object?> values
            && values.Count >= 2)
        {
            touchOffset = new Offset(Convert.ToDouble(values[0]), Convert.ToDouble(values[1]));
        }

        return new PredictiveBackEvent(
            progress,
            swipeEdge,
            touchOffset);
    }

    public override string ToString() =>
        $"PredictiveBackEvent{{touchOffset: {TouchOffset?.ToString() ?? "null"}, "
        + $"progress: {DartFormat.Number(Progress)}, "
        + $"swipeEdge: SwipeEdge.{(SwipeEdge == SwipeEdge.Left ? "left" : "right")}}}";
}
