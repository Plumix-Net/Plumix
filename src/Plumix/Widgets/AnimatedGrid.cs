using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/animated_scroll_view.dart

/// <summary>A scrolling grid that animates items as they are inserted and removed.</summary>
public sealed class AnimatedGrid : StatefulWidget
{
    public AnimatedGrid(
        AnimatedItemBuilder itemBuilder,
        SliverGridDelegate gridDelegate,
        int initialItemCount = 0,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        ScrollController? controller = null,
        bool? primary = null,
        ScrollPhysics? physics = null,
        EdgeInsetsGeometry? padding = null,
        Clip clipBehavior = Clip.HardEdge,
        ScrollCacheExtent? scrollCacheExtent = null,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(initialItemCount >= 0, "initialItemCount >= 0");

        ItemBuilder = itemBuilder ?? throw new ArgumentNullException(nameof(itemBuilder));
        GridDelegate = gridDelegate ?? throw new ArgumentNullException(nameof(gridDelegate));
        InitialItemCount = initialItemCount;
        ScrollDirection = scrollDirection;
        Reverse = reverse;
        Controller = controller;
        Primary = primary;
        Physics = physics;
        Padding = padding;
        ClipBehavior = clipBehavior;
        ScrollCacheExtent = scrollCacheExtent;
    }

    public AnimatedItemBuilder ItemBuilder { get; }

    public SliverGridDelegate GridDelegate { get; }

    public int InitialItemCount { get; }

    public Axis ScrollDirection { get; }

    public bool Reverse { get; }

    public ScrollController? Controller { get; }

    public bool? Primary { get; }

    public ScrollPhysics? Physics { get; }

    public EdgeInsetsGeometry? Padding { get; }

    public Clip ClipBehavior { get; }

    public ScrollCacheExtent? ScrollCacheExtent { get; }

    public static AnimatedGridState Of(BuildContext context)
    {
        AnimatedGridState? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
            [
                new ErrorSummary(
                    "AnimatedGrid.of() called with a context that does not contain an AnimatedGrid."),
                new ErrorDescription(
                    "No AnimatedGrid ancestor could be found starting from the context that was passed to "
                    + "AnimatedGrid.of()."),
                new ErrorHint(
                    "This can happen when the context provided is from the same StatefulWidget that "
                    + "built the AnimatedGrid. Please see the AnimatedGrid documentation for examples "
                    + "of how to refer to an AnimatedGridState object:\n"
                    + "  https://api.flutter.dev/flutter/widgets/AnimatedGridState-class.html"),
                context.DescribeElement("The context used was"),
            ]);
        }

        return result!;
    }

    public static AnimatedGridState? MaybeOf(BuildContext context)
    {
        return context.FindAncestorStateOfType<AnimatedGridState>();
    }

    public override State CreateState() => new AnimatedGridState();
}

public sealed class AnimatedGridState : State<AnimatedGrid>
{
    private readonly LabeledGlobalKey<SliverAnimatedGridState> _sliverKey = new("AnimatedGrid");

    private SliverAnimatedGridState SliverState => _sliverKey.CurrentState!;

    public void InsertItem(int index, TimeSpan? duration = null)
    {
        SliverState.InsertItem(index, duration);
    }

    public void InsertAllItems(
        int index,
        int length,
        TimeSpan? duration = null,
        bool isAsync = false)
    {
        SliverState.InsertAllItems(index, length, duration);
    }

    public void RemoveItem(
        int index,
        AnimatedRemovedItemBuilder builder,
        TimeSpan? duration = null)
    {
        SliverState.RemoveItem(index, builder, duration);
    }

    public void RemoveAllItems(AnimatedRemovedItemBuilder builder, TimeSpan? duration = null)
    {
        SliverState.RemoveAllItems(builder, duration);
    }

    public override Widget Build(BuildContext context)
    {
        AnimatedGrid widget = Widget;
        Widget sliver = new SliverAnimatedGrid(
            itemBuilder: widget.ItemBuilder,
            gridDelegate: widget.GridDelegate,
            initialItemCount: widget.InitialItemCount,
            key: _sliverKey);

        EdgeInsetsGeometry? effectivePadding = widget.Padding;
        if (!effectivePadding.HasValue && MediaQuery.MaybeOf(context) is { } mediaQuery)
        {
            EdgeInsets horizontalPadding = EdgeInsets.FromLTRB(mediaQuery.Padding.Left, 0, mediaQuery.Padding.Right, 0);
            EdgeInsets verticalPadding = EdgeInsets.FromLTRB(0, mediaQuery.Padding.Top, 0, mediaQuery.Padding.Bottom);
            effectivePadding = widget.ScrollDirection == Axis.Vertical ? verticalPadding : horizontalPadding;
            sliver = new MediaQuery(
                mediaQuery.CopyWith(
                    padding: widget.ScrollDirection == Axis.Vertical ? horizontalPadding : verticalPadding),
                sliver);
        }

        if (effectivePadding.HasValue)
        {
            sliver = new SliverPadding(effectivePadding.Value, sliver);
        }

        return new CustomScrollView(
            slivers: [sliver],
            scrollDirection: widget.ScrollDirection,
            reverse: widget.Reverse,
            controller: widget.Controller,
            primary: widget.Primary,
            physics: widget.Physics,
            scrollCacheExtent: widget.ScrollCacheExtent,
            clipBehavior: widget.ClipBehavior);
    }
}

/// <summary>A sliver grid that animates items as they are inserted and removed.</summary>
public sealed class SliverAnimatedGrid : StatefulWidget
{
    public SliverAnimatedGrid(
        AnimatedItemBuilder itemBuilder,
        SliverGridDelegate gridDelegate,
        ChildIndexGetter? findChildIndexCallback = null,
        int initialItemCount = 0,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(initialItemCount >= 0, "initialItemCount >= 0");

        ItemBuilder = itemBuilder ?? throw new ArgumentNullException(nameof(itemBuilder));
        GridDelegate = gridDelegate ?? throw new ArgumentNullException(nameof(gridDelegate));
        FindChildIndexCallback = findChildIndexCallback;
        InitialItemCount = initialItemCount;
    }

    public AnimatedItemBuilder ItemBuilder { get; }

    public SliverGridDelegate GridDelegate { get; }

    public ChildIndexGetter? FindChildIndexCallback { get; }

    public int InitialItemCount { get; }

    public static SliverAnimatedGridState Of(BuildContext context)
    {
        SliverAnimatedGridState? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
                "SliverAnimatedGrid.of() called with a context that does not contain a SliverAnimatedGrid.\n"
                + "No SliverAnimatedGridState ancestor could be found starting from the "
                + "context that was passed to SliverAnimatedGridState.of(). This can "
                + "happen when the context provided is from the same StatefulWidget that "
                + "built the AnimatedGrid. Please see the SliverAnimatedGrid documentation "
                + "for examples of how to refer to an AnimatedGridState object: "
                + "https://api.flutter.dev/flutter/widgets/SliverAnimatedGridState-class.html\n"
                + "The context used was:\n"
                + $"  {context}");
        }

        return result!;
    }

    public static SliverAnimatedGridState? MaybeOf(BuildContext context)
    {
        return context.FindAncestorStateOfType<SliverAnimatedGridState>();
    }

    public override State CreateState() => new SliverAnimatedGridState();
}

public sealed class SliverAnimatedGridState : State<SliverAnimatedGrid>
{
    private readonly SliverAnimatedItems _items;

    public SliverAnimatedGridState()
    {
        _items = new SliverAnimatedItems(
            vsync: this,
            setState: SetState,
            itemBuilder: () => Widget.ItemBuilder,
            findChildIndexCallback: () => Widget.FindChildIndexCallback);
    }

    internal int ItemsCount => _items.ItemsCount;

    internal int OutgoingItemsCount => _items.OutgoingItemsCount;

    public override void InitState()
    {
        base.InitState();
        _items.InitState(Widget.InitialItemCount);
    }

    public override void Dispose()
    {
        _items.Dispose();
        base.Dispose();
    }

    /// <summary>Inserts an item at an index and starts the animation that is passed to the item builder.</summary>
    public void InsertItem(int index, TimeSpan? duration = null) => _items.InsertItem(index, duration);

    /// <summary>Inserts several items at an index.</summary>
    public void InsertAllItems(int index, int length, TimeSpan? duration = null) =>
        _items.InsertAllItems(index, length, duration);

    /// <summary>
    /// Removes the item at an index and starts the animation that is passed to <paramref name="builder"/>
    /// while the item is visible. An item that is still animating in keeps its own duration.
    /// </summary>
    public void RemoveItem(int index, AnimatedRemovedItemBuilder builder, TimeSpan? duration = null) =>
        _items.RemoveItem(index, builder, duration);

    /// <summary>Removes all the items.</summary>
    public void RemoveAllItems(AnimatedRemovedItemBuilder builder, TimeSpan? duration = null) =>
        _items.RemoveAllItems(builder, duration);

    public override Widget Build(BuildContext context) =>
        new SliverGrid(_items.CreateDelegate(), Widget.GridDelegate);
}
