using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/icon_button_theme.dart

/// <summary>Dart parity: `IconButtonThemeData`.</summary>
    /// <remarks>
    /// `IconButton` reads this theme only when `ThemeData.useMaterial3` is true; under Material 2
    /// it takes its colours from the ambient `IconTheme` instead.
    /// </remarks>

public sealed record IconButtonThemeData : IDiagnosticable
{
    public IconButtonThemeData(ButtonStyle? style = null, StyleVariant? variant = null)
    {
        Style = style;
        Variant = variant;
    }

    public ButtonStyle? Style { get; init; }

    /// <summary>The style variant of Material Design used by <see cref="IconButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt icon buttons into the Material 3
    /// Expressive style. If null, the variant is inherited from the closest enclosing
    /// <see cref="IconButtonTheme"/> that specifies one, then from
    /// <see cref="ThemeData.IconButtonTheme"/>, and is <see cref="StyleVariant.Material3"/> if none of them
    /// does. An enclosing <see cref="IconButtonTheme"/> takes precedence over
    /// <see cref="ThemeData.IconButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a different
    /// variant; to change the variant of a subtree, wrap it in an <see cref="IconButtonTheme"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; }

    public static IconButtonThemeData? Lerp(IconButtonThemeData? a, IconButtonThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new IconButtonThemeData(
            style: ButtonStyle.Lerp(a?.Style, b?.Style, t),
            variant: t < 0.5 ? a?.Variant : b?.Variant);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<ButtonStyle?>(
            "style",
            Style,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<StyleVariant>(
            "variant",
            Variant,
            defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

/// <summary>Dart parity: `IconButtonTheme`.</summary>
public sealed class IconButtonTheme : InheritedTheme
{
    public IconButtonTheme(
        IconButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public IconButtonThemeData Data { get; }

    public static IconButtonThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<IconButtonTheme>();
        return localTheme is not null ? localTheme.Data : Theme.Of(context).IconButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="IconButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="IconButtonTheme"/> whose <see cref="IconButtonThemeData.Variant"/> is
    /// non-null determines the variant. If there is none, the variant of
    /// <see cref="ThemeData.IconButtonTheme"/> is used, then <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        InheritedElement? element = context.GetElementForInheritedWidgetOfExactType<IconButtonTheme>();
        while (element is not null)
        {
            // Depend on every theme that is visited, so that a change to any of them rebuilds the dependent.
            context.DependOnInheritedElement(element);
            if (((IconButtonTheme)element.Widget).Data.Variant is StyleVariant variant)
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
            element = parent?.GetElementForInheritedWidgetOfExactType<IconButtonTheme>();
        }

        return Theme.Of(context).IconButtonTheme.Variant ?? StyleVariant.Material3;
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new IconButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((IconButtonTheme)oldWidget).Data, Data);
    }
}
