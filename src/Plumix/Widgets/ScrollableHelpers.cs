using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/scrollable_helpers.dart

/// <summary>
/// Describes the type of scroll increment being requested of a <see cref="ScrollIncrementCalculator"/>.
/// </summary>
public enum ScrollIncrementType
{
    /// The distance to move when the user requests to scroll by a "line".
    Line,

    /// The distance to move when the user requests to scroll by a "page".
    Page,
}

/// <summary>
/// A details object that describes the type of scroll increment being requested, plus the current
/// metrics of the scrollable being scrolled.
/// </summary>
public class ScrollIncrementDetails
{
    public ScrollIncrementDetails(ScrollIncrementType type, IScrollMetrics metrics)
    {
        Type = type;
        Metrics = metrics;
    }

    /// The type of scroll this is (e.g. line, page).
    public ScrollIncrementType Type { get; }

    /// The current metrics of the scrollable that is being scrolled.
    public IScrollMetrics Metrics { get; }
}

/// <summary>Computes the scroll distance for one keyboard-driven scroll request.</summary>
public delegate double ScrollIncrementCalculator(ScrollIncrementDetails details);

/// <summary>
/// An [Intent] that represents scrolling the nearest scrollable by an amount appropriate for the
/// [Type] specified.
/// </summary>
public class ScrollIntent : Intent
{
    public ScrollIntent(AxisDirection direction, ScrollIncrementType type = ScrollIncrementType.Line)
    {
        Direction = direction;
        Type = type;
    }

    /// The direction in which to scroll the scrollable containing the focused widget.
    public AxisDirection Direction { get; }

    /// The type of scrolling that is intended.
    public ScrollIncrementType Type { get; }
}

/// <summary>
/// An action that scrolls the relevant [Scrollable] by the amount configured in the
/// <see cref="ScrollIntent"/> given to it.
/// </summary>
public class ScrollAction : ContextAction<ScrollIntent>
{
    /// The duration of the animation a keyboard-driven scroll runs.
    private static readonly TimeSpan ScrollDuration = TimeSpan.FromMilliseconds(100);

    public override bool IsEnabled(ScrollIntent intent, BuildContext? context)
    {
        if (context is not { } buildContext)
        {
            return false;
        }

        if (Scrollable.MaybeOf(buildContext) is not null)
        {
            return true;
        }

        ScrollController? primaryScrollController = PrimaryScrollController.MaybeOf(buildContext);
        return primaryScrollController is not null && primaryScrollController.HasClients;
    }

    /// <summary>
    /// The scroll increment for a single scroll request, taking the scrollable's own calculator into
    /// account. Defaults are 80% of the viewport for a page and 50 logical pixels for a line.
    /// </summary>
    public static double CalculateScrollIncrement(
        ScrollableState state,
        ScrollIncrementType type = ScrollIncrementType.Line)
    {
        if (state.IncrementCalculator is { } calculator)
        {
            return calculator(new ScrollIncrementDetails(type, state.Position.CopyWith()));
        }

        return type switch
        {
            ScrollIncrementType.Line => 50.0,
            _ => 0.8 * state.Position.ViewportDimension,
        };
    }

    /// <summary>The signed increment for the intent, accounting for the scrollable's axis.</summary>
    public static double GetDirectionalIncrement(ScrollableState state, ScrollIntent intent)
    {
        if (ScrollDirectionUtils.AxisDirectionToAxis(intent.Direction)
            != ScrollDirectionUtils.AxisDirectionToAxis(state.AxisDirection))
        {
            return 0.0;
        }

        double increment = CalculateScrollIncrement(state, intent.Type);
        return intent.Direction == state.AxisDirection ? increment : -increment;
    }

    public override object? Invoke(ScrollIntent intent, BuildContext? context)
    {
        DebugAssertions.Assert(context is not null, "Cannot scroll without a context.");
        ScrollableState? state = Scrollable.MaybeOf(context!);
        if (state is null)
        {
            ScrollController primary = PrimaryScrollController.Of(context!);
            if (Constants.KDebugMode && primary.Positions.Count != 1)
            {
                throw new FlutterError(
                [
                    new ErrorSummary(
                        "A ScrollAction was invoked with the PrimaryScrollController, but more than one "
                        + "ScrollPosition is attached."),
                    new ErrorDescription("Only one ScrollPosition can be manipulated by a ScrollAction at a time."),
                    new ErrorHint(
                        "The PrimaryScrollController can be inherited automatically by descendant ScrollViews based "
                        + "on the TargetPlatform and scroll direction. By default, the PrimaryScrollController is "
                        + "automatically inherited on mobile platforms for vertical ScrollViews. ScrollView.primary "
                        + "can also override this behavior."),
                ]);
            }

            state = primary.Position.Context.NotificationContext is { } notificationContext
                ? Scrollable.MaybeOf(notificationContext)
                : null;
            if (state is null)
            {
                return null;
            }
        }

        DebugAssertions.Assert(
            state.Position.HasPixels,
            "Scrollable must be laid out before it can be scrolled via a ScrollAction");

        // Don't do anything if the user isn't allowed to scroll.
        if (state.ResolvedPhysics is { } physics && !physics.ShouldAcceptUserOffset(state.Position))
        {
            return null;
        }

        double increment = GetDirectionalIncrement(state, intent);
        if (increment == 0.0)
        {
            return null;
        }

        state.Position.MoveTo(state.Position.Pixels + increment, ScrollDuration, Curves.EaseInOut);
        return null;
    }
}

/// <summary>Continuously scrolls a viewport while a dragged rectangle extends beyond an edge.</summary>
/// <remarks>
/// The drag target is anchored to the scroll origin, so an auto scroll that is no longer being fed
/// a fresh target stops once the content has scrolled far enough to bring the anchored target back
/// inside the viewport.
/// </remarks>
public class EdgeDraggingAutoScroller
{
    private const double OverDragMax = 20.0;

    private readonly ScrollableState _scrollable;
    private Rect _dragTargetRelatedToScrollOrigin;
    private bool _scrolling;

    public EdgeDraggingAutoScroller(
        ScrollableState scrollable,
        double velocityScalar,
        Action? onScrollViewScrolled = null)
    {
        _scrollable = scrollable ?? throw new ArgumentNullException(nameof(scrollable));
        if (!double.IsFinite(velocityScalar) || velocityScalar <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(velocityScalar));
        }

        VelocityScalar = velocityScalar;
        OnScrollViewScrolled = onScrollViewScrolled;
    }

    /// <summary>The <see cref="Widgets.Scrollable"/> this auto scroller drives.</summary>
    public ScrollableState Scrollable => _scrollable;

    /// <summary>The velocity scalar per pixel over scroll, in logical pixels per second.</summary>
    public double VelocityScalar { get; }

    /// <summary>Called when a scroll view is scrolled.</summary>
    /// <remarks>
    /// The scroll view may be scrolled multiple times in a row until the drag target no longer triggers the auto
    /// scroll. This callback will be called in between each scroll.
    /// </remarks>
    public Action? OnScrollViewScrolled { get; }

    /// <summary>Whether the auto scroll is in progress.</summary>
    public bool Scrolling => _scrolling;

    /// Starts the auto scroll if `dragTarget` is close to the edge.
    ///
    /// The `dragTarget` is given in global coordinates and stored relative to the scroll origin,
    /// so it stays anchored to the content while the viewport moves under it.
    ///
    /// If the scrollable is already scrolling, this updates the previous drag target to the new
    /// value and the change is picked up by the next hop.
    ///
    /// If the scrollable's resolved physics refuses user-driven scrolling (for example
    /// [NeverScrollableScrollPhysics]), no auto scroll is started and any in-flight auto
    /// scroll is stopped.
    public void StartAutoScrollIfNecessary(Rect dragTarget)
    {
        ScrollPhysics? physics = _scrollable.ResolvedPhysics;
        if (physics is not null && !physics.ShouldAcceptUserOffset(_scrollable.Position))
        {
            StopAutoScroll();
            return;
        }

        Offset deltaToOrigin = _scrollable.DeltaToScrollOrigin;
        _dragTargetRelatedToScrollOrigin =
            dragTarget.Shift(new Offset(deltaToOrigin.Dx, deltaToOrigin.Dy));
        if (_scrolling)
        {
            // The change will be picked up in the next scroll.
            return;
        }

        DebugAssertions.Assert(!_scrolling, "An auto scroll is already in flight.");
        EventLoop.RunAsync(Scroll);
    }

    /// <summary>Stops any ongoing auto scrolling.</summary>
    public void StopAutoScroll()
    {
        _scrolling = false;
    }

    /// Dart's `_scroll`: resolve one hop of at most <see cref="OverDragMax"/> pixels, animate to it
    /// linearly over `1000 / velocityScalar` milliseconds, then re-resolve against the anchored
    /// drag target until it no longer sits outside the viewport.
    private async Task Scroll()
    {
        var scrollRenderBox = (RenderBox)_scrollable.Context.FindRenderObject()!;
        Matrix4 transform = scrollRenderBox.GetTransformTo(null);
        Rect globalRect = MatrixUtils.TransformRect(
            transform,
            Rect.FromLTWH(0, 0, scrollRenderBox.Size.Width, scrollRenderBox.Size.Height));
        Rect transformedDragTarget = MatrixUtils.TransformRect(transform, _dragTargetRelatedToScrollOrigin);
        DebugAssertions.Assert(
            globalRect.Size.Width + Constants.PrecisionErrorTolerance >= transformedDragTarget.Width
            && globalRect.Size.Height + Constants.PrecisionErrorTolerance >= transformedDragTarget.Height,
            "Drag target size is larger than scrollable size, which may cause bouncing");

        _scrolling = true;
        double? newOffset = null;

        ScrollPosition position = _scrollable.Position;
        AxisDirection direction = _scrollable.AxisDirection;
        Axis scrollDirection = ScrollDirectionUtils.AxisDirectionToAxis(direction);
        Offset deltaToOrigin = _scrollable.DeltaToScrollOrigin;
        Offset viewportOrigin = globalRect.TopLeft + new Offset(deltaToOrigin.Dx, deltaToOrigin.Dy);
        double viewportStart = OffsetExtent(viewportOrigin, scrollDirection);
        double viewportEnd = viewportStart + SizeExtent(globalRect.Size, scrollDirection);

        double proxyStart = OffsetExtent(_dragTargetRelatedToScrollOrigin.TopLeft, scrollDirection);
        double proxyEnd = OffsetExtent(_dragTargetRelatedToScrollOrigin.BottomRight, scrollDirection);
        switch (direction)
        {
            case AxisDirection.Up:
            case AxisDirection.Left:
                if (proxyEnd > viewportEnd && position.Pixels > position.MinScrollExtent)
                {
                    double overDrag = Math.Min(proxyEnd - viewportEnd, OverDragMax);
                    newOffset = Math.Max(position.MinScrollExtent, position.Pixels - overDrag);
                }
                else if (proxyStart < viewportStart && position.Pixels < position.MaxScrollExtent)
                {
                    double overDrag = Math.Min(viewportStart - proxyStart, OverDragMax);
                    newOffset = Math.Min(position.MaxScrollExtent, position.Pixels + overDrag);
                }

                break;
            case AxisDirection.Right:
            case AxisDirection.Down:
                if (proxyStart < viewportStart && position.Pixels > position.MinScrollExtent)
                {
                    double overDrag = Math.Min(viewportStart - proxyStart, OverDragMax);
                    newOffset = Math.Max(position.MinScrollExtent, position.Pixels - overDrag);
                }
                else if (proxyEnd > viewportEnd && position.Pixels < position.MaxScrollExtent)
                {
                    double overDrag = Math.Min(proxyEnd - viewportEnd, OverDragMax);
                    newOffset = Math.Min(position.MaxScrollExtent, position.Pixels + overDrag);
                }

                break;
        }

        if (newOffset is not { } target || Math.Abs(target - position.Pixels) < 1.0)
        {
            // Drag should not trigger scroll.
            _scrolling = false;
            return;
        }

        var duration = TimeSpan.FromMilliseconds(Math.Round(1000.0 / VelocityScalar));
        await position.AnimateTo(target, duration, Curves.Linear);
        OnScrollViewScrolled?.Invoke();
        if (_scrolling)
        {
            await Scroll();
        }
    }

    private static double OffsetExtent(Offset offset, Axis scrollDirection) =>
        scrollDirection == Axis.Horizontal ? offset.Dx : offset.Dy;

    private static double SizeExtent(Size size, Axis scrollDirection) =>
        scrollDirection == Axis.Horizontal ? size.Width : size.Height;
}
