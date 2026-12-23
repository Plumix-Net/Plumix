using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/test/widgets/list_tile_tester.dart, sliver_utils.dart,
// route_tester.dart

namespace Plumix.Tests;

/// <summary>list_tile_tester.dart's <c>TestListTile</c>.</summary>
internal sealed class TestListTile(Widget? title = null, Action? onTap = null, Key? key = null) : StatelessWidget(key)
{
    public override Widget Build(BuildContext context)
    {
        Widget content = new Container(
            constraints: new BoxConstraints(MinHeight: 56.0),
            padding: EdgeInsets.Symmetric(horizontal: 16.0, vertical: 4.0),
            child: title);

        return onTap is not null
            ? new GestureDetector(onTap: onTap, behavior: HitTestBehavior.Opaque, child: content)
            : content;
    }
}

/// <summary>sliver_utils.dart's <c>RenderMockSliverToBoxAdapter</c>: counts its paints.</summary>
internal sealed class RenderMockSliverToBoxAdapter(Action incrementCounter, RenderBox? child = null)
    : RenderSliverToBoxAdapter(child)
{
    public override void Paint(PaintingContext context, Offset offset) => incrementCounter();
}

/// <summary>sliver_utils.dart's <c>MockSliverToBoxAdapter</c>.</summary>
internal sealed class MockSliverToBoxAdapter(Action incrementCounter, Widget? child = null, Key? key = null)
    : SingleChildRenderObjectWidget(child, key)
{
    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderMockSliverToBoxAdapter(incrementCounter);
}

/// <summary>route_tester.dart's <c>TestRoute</c>: a page route without a transition by default.</summary>
internal class TestRoute : PageRoute
{
    private readonly Widget? _child;
    private readonly WidgetBuilder? _builder;

    public TestRoute(
        Widget? child = null,
        WidgetBuilder? builder = null,
        RouteSettings? settings = null,
        Color? barrierColor = null,
        bool maintainState = false,
        TimeSpan? transitionDuration = null,
        TimeSpan? reverseTransitionDuration = null,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true)
        : base(
            settings: settings ?? new RouteSettings(),
            fullscreenDialog: fullscreenDialog,
            maintainState: maintainState,
            allowSnapshotting: allowSnapshotting)
    {
        _child = child;
        _builder = builder;
        BarrierColor = barrierColor;
        TransitionDuration = transitionDuration ?? TimeSpan.Zero;
        ReverseTransitionDuration = reverseTransitionDuration ?? TimeSpan.Zero;
    }

    public override TimeSpan TransitionDuration { get; }

    public override TimeSpan ReverseTransitionDuration { get; }

    public override Color? BarrierColor { get; }

    public override string? BarrierLabel => null;

    public override Widget BuildPage(BuildContext context) =>
        _child ?? _builder?.Invoke(context) ?? SizedBox.Shrink();
}

/// <summary>Helpers of flutter/packages/flutter/test/widgets/utils.dart.</summary>
internal static class DartTestUtils
{
    private static readonly Color[] Colors =
    [
        new(0xFFFF0000), new(0xFF00FF00), new(0xFF0000FF), new(0xFFFFFF00), new(0xFFFF00FF), new(0xFF00FFFF),
    ];

    /// <summary>Dart's <c>getTestColor</c>: a color that differs between neighbouring indices.</summary>
    public static Color GetTestColor(int index) => Colors[index % Colors.Length];

    /// <summary>
    /// Dart's <c>memoryEvents</c>: what <paramref name="callback"/> reports about <typeparamref name="T"/>.
    /// </summary>
    public static List<string> MemoryEvents<T>(Action callback)
    {
        List<string> events = [];
        void Listener(ObjectEvent @event)
        {
            if (@event.Object is T)
            {
                events.Add(@event is ObjectCreated ? "Created" : "Disposed");
            }
        }

        FlutterMemoryAllocations.Instance.AddListener(Listener);
        try
        {
            callback();
        }
        finally
        {
            FlutterMemoryAllocations.Instance.RemoveListener(Listener);
        }

        return events;
    }

    /// <summary>Dart's <c>List.removeLast</c>.</summary>
    public static T RemoveLast<T>(this List<T> list)
    {
        T last = list[^1];
        list.RemoveAt(list.Count - 1);
        return last;
    }
}
