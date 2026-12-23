using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/animated_scroll_view.dart

public delegate Widget AnimatedItemBuilder(
    BuildContext context,
    int index,
    Animation<double> animation);

public delegate Widget AnimatedRemovedItemBuilder(
    BuildContext context,
    Animation<double> animation);

/// <summary>A scrolling list that animates items as they are inserted and removed.</summary>
public sealed class AnimatedList : StatefulWidget
{
    public AnimatedList(
        AnimatedItemBuilder itemBuilder,
        int initialItemCount = 0,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        ScrollController? controller = null,
        bool? primary = null,
        ScrollPhysics? physics = null,
        bool shrinkWrap = false,
        EdgeInsetsGeometry? padding = null,
        Clip clipBehavior = Clip.HardEdge,
        ScrollCacheExtent? scrollCacheExtent = null,
        Key? key = null) : this(
            itemBuilder,
            removedSeparatorBuilder: null,
            initialItemCount,
            scrollDirection,
            reverse,
            controller,
            primary,
            physics,
            shrinkWrap,
            padding,
            clipBehavior,
            scrollCacheExtent,
            key)
    {
    }

    private AnimatedList(
        AnimatedItemBuilder itemBuilder,
        AnimatedItemBuilder? removedSeparatorBuilder,
        int initialItemCount,
        Axis scrollDirection,
        bool reverse,
        ScrollController? controller,
        bool? primary,
        ScrollPhysics? physics,
        bool shrinkWrap,
        EdgeInsetsGeometry? padding,
        Clip clipBehavior,
        ScrollCacheExtent? scrollCacheExtent,
        Key? key) : base(key)
    {
        DebugAssertions.Assert(initialItemCount >= 0, "initialItemCount >= 0");

        ItemBuilder = itemBuilder ?? throw new ArgumentNullException(nameof(itemBuilder));
        RemovedSeparatorBuilder = removedSeparatorBuilder;
        InitialItemCount = initialItemCount;
        ScrollDirection = scrollDirection;
        Reverse = reverse;
        Controller = controller;
        Primary = primary;
        Physics = physics;
        ShrinkWrap = shrinkWrap;
        Padding = padding;
        ClipBehavior = clipBehavior;
        ScrollCacheExtent = scrollCacheExtent;
    }

    public AnimatedItemBuilder ItemBuilder { get; }

    public int InitialItemCount { get; }

    public Axis ScrollDirection { get; }

    public bool Reverse { get; }

    public ScrollController? Controller { get; }

    public bool? Primary { get; }

    public ScrollPhysics? Physics { get; }

    public bool ShrinkWrap { get; }

    public EdgeInsetsGeometry? Padding { get; }

    public Clip ClipBehavior { get; }

    public ScrollCacheExtent? ScrollCacheExtent { get; }

    internal AnimatedItemBuilder? RemovedSeparatorBuilder { get; }

    public static AnimatedList Separated(
        AnimatedItemBuilder itemBuilder,
        AnimatedItemBuilder separatorBuilder,
        AnimatedItemBuilder removedSeparatorBuilder,
        int initialItemCount = 0,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        ScrollController? controller = null,
        bool? primary = null,
        ScrollPhysics? physics = null,
        bool shrinkWrap = false,
        EdgeInsetsGeometry? padding = null,
        Clip clipBehavior = Clip.HardEdge,
        ScrollCacheExtent? scrollCacheExtent = null,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(itemBuilder);
        ArgumentNullException.ThrowIfNull(separatorBuilder);
        ArgumentNullException.ThrowIfNull(removedSeparatorBuilder);
        DebugAssertions.Assert(initialItemCount >= 0, "initialItemCount >= 0");

        int childCount = ComputeChildCountWithSeparators(initialItemCount);
        return new AnimatedList(
            itemBuilder: (context, index, animation) => index % 2 == 0
                ? itemBuilder(context, index / 2, animation)
                : separatorBuilder(context, index / 2, animation),
            removedSeparatorBuilder: removedSeparatorBuilder,
            initialItemCount: childCount,
            scrollDirection: scrollDirection,
            reverse: reverse,
            controller: controller,
            primary: primary,
            physics: physics,
            shrinkWrap: shrinkWrap,
            padding: padding,
            clipBehavior: clipBehavior,
            scrollCacheExtent: scrollCacheExtent,
            key: key);
    }

    public static AnimatedListState Of(BuildContext context)
    {
        AnimatedListState? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
            [
                new ErrorSummary(
                    "AnimatedList.of() called with a context that does not contain an AnimatedList."),
                new ErrorDescription(
                    "No AnimatedList ancestor could be found starting from the context that was passed to "
                    + "AnimatedList.of()."),
                new ErrorHint(
                    "This can happen when the context provided is from the same StatefulWidget that "
                    + "built the AnimatedList. Please see the AnimatedList documentation for examples "
                    + "of how to refer to an AnimatedListState object:\n"
                    + "  https://api.flutter.dev/flutter/widgets/AnimatedListState-class.html"),
                context.DescribeElement("The context used was"),
            ]);
        }

        return result!;
    }

    public static AnimatedListState? MaybeOf(BuildContext context)
    {
        return context.FindAncestorStateOfType<AnimatedListState>();
    }

    public override State CreateState() => new AnimatedListState();

    private static int ComputeChildCountWithSeparators(int itemCount)
    {
        return itemCount == 0 ? 0 : (itemCount * 2) - 1;
    }
}

public sealed class AnimatedListState : State<AnimatedList>
{
    private readonly LabeledGlobalKey<SliverAnimatedListState> _sliverKey = new("AnimatedList");

    private SliverAnimatedListState SliverState => _sliverKey.CurrentState!;

    public void InsertItem(int index, TimeSpan? duration = null)
    {
        var widget = Widget;
        if (widget.RemovedSeparatorBuilder is null)
        {
            SliverState.InsertItem(index, duration);
            return;
        }

        int itemIndex = ComputeItemIndex(index);
        SliverState.InsertItem(itemIndex, duration);
        if (ItemsCount > 1)
        {
            SliverState.InsertItem(itemIndex, duration);
        }
    }

    public void InsertAllItems(
        int index,
        int length,
        TimeSpan? duration = null,
        bool isAsync = false)
    {
        var widget = Widget;
        if (widget.RemovedSeparatorBuilder is null)
        {
            SliverState.InsertAllItems(index, length, duration);
            return;
        }

        int itemIndex = ComputeItemIndex(index);
        int lengthWithSeparators = ItemsCount == 0 ? (length * 2) - 1 : length * 2;
        SliverState.InsertAllItems(itemIndex, lengthWithSeparators, duration);
    }

    public void RemoveItem(
        int index,
        AnimatedRemovedItemBuilder builder,
        TimeSpan? duration = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        AnimatedItemBuilder? removedSeparatorBuilder = Widget.RemovedSeparatorBuilder;
        if (removedSeparatorBuilder is null)
        {
            SliverState.RemoveItem(index, builder, duration);
            return;
        }

        int itemIndex = ComputeItemIndex(index);

        // Children animating out from earlier RemoveItem calls still count towards ItemsCount, so
        // subtract them to recognize the new tail of the visible list while a previous removal is
        // still in flight.
        int visibleItemsCount = ItemsCount - OutgoingItemsCount;
        SliverState.RemoveItem(itemIndex, builder, duration);
        if (visibleItemsCount <= 1)
        {
            return;
        }

        if (itemIndex == visibleItemsCount - 1)
        {
            SliverState.RemoveItem(
                itemIndex - 1,
                ToRemovedItemBuilder(removedSeparatorBuilder, index - 1),
                duration);
        }
        else
        {
            SliverState.RemoveItem(
                itemIndex,
                ToRemovedItemBuilder(removedSeparatorBuilder, index),
                duration);
        }
    }

    public void RemoveAllItems(AnimatedRemovedItemBuilder builder, TimeSpan? duration = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        AnimatedItemBuilder? removedSeparatorBuilder = Widget.RemovedSeparatorBuilder;
        if (removedSeparatorBuilder is null)
        {
            SliverState.RemoveAllItems(builder, duration);
            return;
        }

        for (int index = ItemsCount - 1; index >= 0; index--)
        {
            SliverState.RemoveItem(
                index,
                index % 2 == 0
                    ? builder
                    : ToRemovedItemBuilder(removedSeparatorBuilder, index / 2),
                duration);
        }
    }

    public override Widget Build(BuildContext context)
    {
        var widget = Widget;
        Widget sliver = new SliverAnimatedList(
            itemBuilder: widget.ItemBuilder,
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
            shrinkWrap: widget.ShrinkWrap,
            clipBehavior: widget.ClipBehavior);
    }

    private int ItemsCount => SliverState.ItemsCount;

    private int OutgoingItemsCount => SliverState.OutgoingItemsCount;

    private int ComputeItemIndex(int index)
    {
        if (index == 0)
        {
            return 0;
        }

        int itemsAndSeparatorsCount = ItemsCount;
        int separatorsCount = itemsAndSeparatorsCount / 2;
        int separatedItemsCount = itemsAndSeparatorsCount - separatorsCount;
        int indexAdjustedForSeparators = index * 2;
        return index == separatedItemsCount
            ? indexAdjustedForSeparators - 1
            : indexAdjustedForSeparators;
    }

    private static AnimatedRemovedItemBuilder ToRemovedItemBuilder(
        AnimatedItemBuilder builder,
        int index)
    {
        return (context, animation) => builder(context, index, animation);
    }
}

/// <summary>A sliver list that animates items as they are inserted and removed.</summary>
public sealed class SliverAnimatedList : StatefulWidget
{
    public SliverAnimatedList(
        AnimatedItemBuilder itemBuilder,
        ChildIndexGetter? findChildIndexCallback = null,
        int initialItemCount = 0,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(initialItemCount >= 0, "initialItemCount >= 0");

        ItemBuilder = itemBuilder ?? throw new ArgumentNullException(nameof(itemBuilder));
        FindChildIndexCallback = findChildIndexCallback;
        InitialItemCount = initialItemCount;
    }

    public AnimatedItemBuilder ItemBuilder { get; }

    public ChildIndexGetter? FindChildIndexCallback { get; }

    public int InitialItemCount { get; }

    public static SliverAnimatedListState Of(BuildContext context)
    {
        SliverAnimatedListState? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
                "SliverAnimatedList.of() called with a context that does not contain a SliverAnimatedList.\n"
                + "No SliverAnimatedListState ancestor could be found starting from the "
                + "context that was passed to SliverAnimatedListState.of(). This can "
                + "happen when the context provided is from the same StatefulWidget that "
                + "built the AnimatedList. Please see the SliverAnimatedList documentation "
                + "for examples of how to refer to an AnimatedListState object: "
                + "https://api.flutter.dev/flutter/widgets/SliverAnimatedListState-class.html\n"
                + "The context used was:\n"
                + $"  {context}");
        }

        return result!;
    }

    public static SliverAnimatedListState? MaybeOf(BuildContext context)
    {
        return context.FindAncestorStateOfType<SliverAnimatedListState>();
    }

    public override State CreateState() => new SliverAnimatedListState();
}

public sealed class SliverAnimatedListState : State<SliverAnimatedList>
{
    private readonly SliverAnimatedItems _items;

    public SliverAnimatedListState()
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

    public override Widget Build(BuildContext context) => new SliverList(_items.CreateDelegate());
}
