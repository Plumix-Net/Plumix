using Plumix.Foundation;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/basic.dart (KeyedSubtree)

/// <summary>A widget that builds its child. Useful for attaching a key to an existing widget.</summary>
public class KeyedSubtree : StatelessWidget
{
    /// <summary>Creates a widget that builds its child.</summary>
    public KeyedSubtree(Widget child, Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget Child { get; }

    /// <summary>
    /// Creates a KeyedSubtree for <paramref name="child"/> with a key that is based on the child's existing key,
    /// or on <paramref name="childIndex"/>.
    /// </summary>
    /// <remarks>Dart's named constructor <c>KeyedSubtree.wrap</c>.</remarks>
    public static KeyedSubtree Wrap(Widget child, int childIndex)
    {
        ArgumentNullException.ThrowIfNull(child);
        return new KeyedSubtree(child, new ValueKey<object>((object?)child.Key ?? childIndex));
    }

    /// <summary>
    /// Wraps each item in a KeyedSubtree whose key is based on the item's existing key or its list index +
    /// <paramref name="baseIndex"/>.
    /// </summary>
    public static IReadOnlyList<Widget> EnsureUniqueKeysForList(IReadOnlyList<Widget> items, int baseIndex = 0)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            return items;
        }

        var itemsWithUniqueKeys = new Widget[items.Count];
        for (int i = 0; i < items.Count; i++)
        {
            itemsWithUniqueKeys[i] = Wrap(items[i], baseIndex + i);
        }

        DebugAssertions.Assert(!WidgetsDebug.DebugItemsHaveDuplicateKeys(itemsWithUniqueKeys));
        return itemsWithUniqueKeys;
    }

    public override Widget Build(BuildContext context) => Child;
}
