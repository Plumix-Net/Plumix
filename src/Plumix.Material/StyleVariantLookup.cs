using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/style_variant_lookup.dart

/// <summary>Implements the <c>VariantOf</c> methods of component themes.</summary>
internal static class StyleVariantLookup
{
    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that applies at <paramref name="context"/> for the component theme
    /// widget of type <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <typeparamref name="T"/> whose variant, as returned by
    /// <paramref name="inheritedComponentVariant"/>, is non-null determines the variant, so a
    /// <typeparamref name="T"/> that doesn't specify a variant inherits it from its ancestors. If none of them does,
    /// the variant returned by <paramref name="themeDataComponentVariant"/> for the closest <see cref="Theme"/> is
    /// used, then <see cref="StyleVariant.Material3"/>. The context depends on every <typeparamref name="T"/> that is
    /// visited, so that a change to any of them rebuilds the dependent.
    /// </remarks>
    public static StyleVariant Resolve<T>(
        BuildContext context,
        Func<T, StyleVariant?> inheritedComponentVariant,
        Func<ThemeData, StyleVariant?> themeDataComponentVariant)
        where T : InheritedWidget
    {
        InheritedElement? element = context.GetElementForInheritedWidgetOfExactType<T>();
        while (element is not null)
        {
            context.DependOnInheritedElement(element);
            if (inheritedComponentVariant((T)element.Widget) is StyleVariant variant)
            {
                return variant;
            }

            // Calling GetElementForInheritedWidgetOfExactType on the element itself would return the same
            // element, so continue the search from its parent.
            Element? parent = null;
            element.VisitAncestorElements(ancestor =>
            {
                parent = ancestor;
                return false;
            });
            element = parent?.GetElementForInheritedWidgetOfExactType<T>();
        }

        return themeDataComponentVariant(Theme.Of(context)) ?? StyleVariant.Material3;
    }
}
