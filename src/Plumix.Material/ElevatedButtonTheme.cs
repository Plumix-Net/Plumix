using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/elevated_button_theme.dart

/// <summary>Dart parity: `ElevatedButtonThemeData`.</summary>
public sealed record ElevatedButtonThemeData : IDiagnosticable
{
    public ElevatedButtonThemeData(ButtonStyle? style = null, StyleVariant? variant = null)
    {
        Style = style;
        Variant = variant;
    }

    public ButtonStyle? Style { get; init; }

    /// <summary>The style variant of Material Design used by <see cref="ElevatedButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt elevated buttons into the Material 3
    /// Expressive style. If null, the variant is inherited from the closest enclosing
    /// <see cref="ElevatedButtonTheme"/> that specifies one, then from
    /// <see cref="ThemeData.ElevatedButtonTheme"/>, and is <see cref="StyleVariant.Material3"/> if none of them
    /// does. An enclosing <see cref="ElevatedButtonTheme"/> takes precedence over
    /// <see cref="ThemeData.ElevatedButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a different
    /// variant; to change the variant of a subtree, wrap it in an <see cref="ElevatedButtonTheme"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; }

    public static ElevatedButtonThemeData? Lerp(ElevatedButtonThemeData? a, ElevatedButtonThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new ElevatedButtonThemeData(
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

/// <summary>Dart parity: `ElevatedButtonTheme`.</summary>
public sealed class ElevatedButtonTheme : InheritedTheme
{
    public ElevatedButtonTheme(
        ElevatedButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ElevatedButtonThemeData Data { get; }

    public static ElevatedButtonThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<ElevatedButtonTheme>();
        return localTheme is not null ? localTheme.Data : Theme.Of(context).ElevatedButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="ElevatedButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="ElevatedButtonTheme"/> whose <see cref="ElevatedButtonThemeData.Variant"/> is
    /// non-null determines the variant. If there is none, the variant of
    /// <see cref="ThemeData.ElevatedButtonTheme"/> is used, then <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        InheritedElement? element = context.GetElementForInheritedWidgetOfExactType<ElevatedButtonTheme>();
        while (element is not null)
        {
            // Depend on every theme that is visited, so that a change to any of them rebuilds the dependent.
            context.DependOnInheritedElement(element);
            if (((ElevatedButtonTheme)element.Widget).Data.Variant is StyleVariant variant)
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
            element = parent?.GetElementForInheritedWidgetOfExactType<ElevatedButtonTheme>();
        }

        return Theme.Of(context).ElevatedButtonTheme.Variant ?? StyleVariant.Material3;
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new ElevatedButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((ElevatedButtonTheme)oldWidget).Data, Data);
    }
}
