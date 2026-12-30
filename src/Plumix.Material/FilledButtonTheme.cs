using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/filled_button_theme.dart

/// <summary>Dart parity: `FilledButtonThemeData`.</summary>
public sealed record FilledButtonThemeData : IDiagnosticable
{
    public FilledButtonThemeData(ButtonStyle? style = null, StyleVariant? variant = null)
    {
        Style = style;
        Variant = variant;
    }

    public ButtonStyle? Style { get; init; }

    /// <summary>The style variant of Material Design used by <see cref="FilledButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt filled buttons into the Material 3 Expressive
    /// style, including filled tonal buttons. If null, the variant is inherited from the closest enclosing
    /// <see cref="FilledButtonTheme"/> that specifies one, then from <see cref="ThemeData.FilledButtonTheme"/>, and is
    /// <see cref="StyleVariant.Material3"/> if none of them does. An enclosing <see cref="FilledButtonTheme"/> takes
    /// precedence over <see cref="ThemeData.FilledButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a
    /// different variant; to change the variant of a subtree, wrap it in a <see cref="FilledButtonTheme"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; }

    public static FilledButtonThemeData? Lerp(FilledButtonThemeData? a, FilledButtonThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new FilledButtonThemeData(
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

/// <summary>Dart parity: `FilledButtonTheme`.</summary>
public class FilledButtonTheme : InheritedTheme
{
    public FilledButtonTheme(
        FilledButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public FilledButtonThemeData Data { get; }

    public static FilledButtonThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<FilledButtonTheme>();
        return localTheme is not null ? localTheme.Data : Theme.Of(context).FilledButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="FilledButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="FilledButtonTheme"/> whose <see cref="FilledButtonThemeData.Variant"/> is
    /// non-null determines the variant. If there is none, the variant of
    /// <see cref="ThemeData.FilledButtonTheme"/> is used, then <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        return StyleVariantLookup.Resolve<FilledButtonTheme>(
            context,
            inheritedComponentVariant: static theme => theme.Data.Variant,
            themeDataComponentVariant: static theme => theme.FilledButtonTheme.Variant);
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new FilledButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((FilledButtonTheme)oldWidget).Data, Data);
    }
}
