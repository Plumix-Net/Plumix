using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/animated_scroll_view.dart
// (_SliverAnimatedMultiBoxAdaptorState, shared by SliverAnimatedListState and SliverAnimatedGridState)

/// <summary>The items of a sliver that animates its children in and out.</summary>
internal sealed class SliverAnimatedItems(
    ITickerProvider vsync,
    Action<Action> setState,
    Func<AnimatedItemBuilder> itemBuilder,
    Func<ChildIndexGetter?> findChildIndexCallback)
{
    private static readonly TimeSpan DefaultDuration = TimeSpan.FromMilliseconds(300);

    private readonly List<ActiveItem> _incomingItems = [];
    private readonly List<ActiveItem> _outgoingItems = [];

    public int ItemsCount { get; private set; }

    /// <summary>
    /// The children still animating out from earlier <see cref="RemoveItem"/> calls. They still count
    /// towards <see cref="ItemsCount"/>.
    /// </summary>
    public int OutgoingItemsCount => _outgoingItems.Count;

    public void InitState(int initialItemCount) => ItemsCount = initialItemCount;

    public void Dispose()
    {
        foreach (ActiveItem item in _incomingItems.Concat(_outgoingItems))
        {
            item.Controller.Dispose();
        }
    }

    public void InsertItem(int index, TimeSpan? duration)
    {
        DebugAssertions.Assert(index >= 0, "index >= 0");

        int itemIndex = IndexToItemIndex(index);
        DebugAssertions.Assert(
            itemIndex >= 0 && itemIndex <= ItemsCount,
            "itemIndex >= 0 && itemIndex <= _itemsCount");

        // Increment the incoming and outgoing item indices to account for the insertion.
        foreach (ActiveItem item in _incomingItems.Concat(_outgoingItems))
        {
            if (item.ItemIndex >= itemIndex)
            {
                item.ItemIndex += 1;
            }
        }

        var controller = new AnimationController(duration: duration ?? DefaultDuration, vsync: vsync);
        var incomingItem = new ActiveItem(controller, itemIndex, removedItemBuilder: null);
        setState(() =>
        {
            Add(_incomingItems, incomingItem);
            ItemsCount += 1;
        });

        controller.Forward().WhenComplete(() =>
            RemoveActiveItemAt(_incomingItems, incomingItem.ItemIndex)!.Controller.Dispose());
    }

    public void InsertAllItems(int index, int length, TimeSpan? duration)
    {
        for (int i = 0; i < length; i++)
        {
            InsertItem(index + i, duration);
        }
    }

    public void RemoveItem(int index, AnimatedRemovedItemBuilder builder, TimeSpan? duration)
    {
        DebugAssertions.Assert(index >= 0, "index >= 0");

        int itemIndex = IndexToItemIndex(index);
        DebugAssertions.Assert(
            itemIndex >= 0 && itemIndex < ItemsCount,
            "itemIndex >= 0 && itemIndex < _itemsCount");
        DebugAssertions.Assert(
            ActiveItemAt(_outgoingItems, itemIndex) is null,
            "_activeItemAt(_outgoingItems, itemIndex) == null");

        AnimationController controller =
            RemoveActiveItemAt(_incomingItems, itemIndex)?.Controller
            ?? new AnimationController(duration: duration ?? DefaultDuration, value: 1.0, vsync: vsync);
        var outgoingItem = new ActiveItem(controller, itemIndex, builder);
        setState(() => Add(_outgoingItems, outgoingItem));

        controller.Reverse().WhenComplete(() =>
        {
            RemoveActiveItemAt(_outgoingItems, outgoingItem.ItemIndex)!.Controller.Dispose();

            // Decrement the incoming and outgoing item indices to account for the removal.
            foreach (ActiveItem item in _incomingItems.Concat(_outgoingItems))
            {
                if (item.ItemIndex > outgoingItem.ItemIndex)
                {
                    item.ItemIndex -= 1;
                }
            }

            setState(() => ItemsCount -= 1);
        });
    }

    public void RemoveAllItems(AnimatedRemovedItemBuilder builder, TimeSpan? duration)
    {
        for (int i = ItemsCount - _outgoingItems.Count - 1; i >= 0; i--)
        {
            RemoveItem(i, builder, duration);
        }
    }

    public SliverChildDelegate CreateDelegate()
    {
        return new SliverChildBuilderDelegate(
            builder: BuildItem,
            childCount: ItemsCount,
            findChildIndexCallback: findChildIndexCallback() is null
                ? null
                : key => findChildIndexCallback()!(key) is { } index ? IndexToItemIndex(index) : null);
    }

    private Widget BuildItem(BuildContext context, int itemIndex)
    {
        if (ActiveItemAt(_outgoingItems, itemIndex) is { } outgoingItem)
        {
            return outgoingItem.RemovedItemBuilder!(context, outgoingItem.Controller.View);
        }

        Animation<double> animation = ActiveItemAt(_incomingItems, itemIndex)?.Controller.View
                                      ?? AnimationConstants.KAlwaysCompleteAnimation;
        return itemBuilder()(context, ItemIndexToIndex(itemIndex), animation);
    }

    // The InsertItem and RemoveItem index parameters are defined as if RemoveItem removed the
    // corresponding entry immediately. The entry is only removed when the remove animation finishes:
    // it is added to _outgoingItems when RemoveItem is called and removed from it at that moment.
    private int IndexToItemIndex(int index)
    {
        int itemIndex = index;
        foreach (ActiveItem item in _outgoingItems)
        {
            if (item.ItemIndex > itemIndex)
            {
                break;
            }

            itemIndex += 1;
        }

        return itemIndex;
    }

    private int ItemIndexToIndex(int itemIndex)
    {
        int index = itemIndex;
        foreach (ActiveItem item in _outgoingItems)
        {
            DebugAssertions.Assert(item.ItemIndex != itemIndex, "item.itemIndex != itemIndex");
            if (item.ItemIndex >= itemIndex)
            {
                break;
            }

            index -= 1;
        }

        return index;
    }

    private static void Add(List<ActiveItem> items, ActiveItem item)
    {
        items.Add(item);
        items.Sort(static (a, b) => a.ItemIndex - b.ItemIndex);
    }

    private static ActiveItem? RemoveActiveItemAt(List<ActiveItem> items, int itemIndex)
    {
        ActiveItem? item = ActiveItemAt(items, itemIndex);
        if (item is not null)
        {
            items.Remove(item);
        }

        return item;
    }

    private static ActiveItem? ActiveItemAt(List<ActiveItem> items, int itemIndex) =>
        items.Find(item => item.ItemIndex == itemIndex);

    // Incoming and outgoing animated items.
    private sealed class ActiveItem(
        AnimationController controller,
        int itemIndex,
        AnimatedRemovedItemBuilder? removedItemBuilder)
    {
        public AnimationController Controller { get; } = controller;

        public int ItemIndex { get; set; } = itemIndex;

        public AnimatedRemovedItemBuilder? RemovedItemBuilder { get; } = removedItemBuilder;
    }
}
