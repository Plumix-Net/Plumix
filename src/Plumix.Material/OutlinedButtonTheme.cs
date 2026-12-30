using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/outlined_button_theme.dart

/// <summary>Dart parity: `OutlinedButtonThemeData`.</summary>
public sealed record OutlinedButtonThemeData : IDiagnosticable
{
    public OutlinedButtonThemeData(ButtonStyle? style = null, StyleVariant? variant = null)
    {
        Style = style;
        Variant = variant;
    }

    public ButtonStyle? Style { get; init; }

    /// <summary>The style variant of Material Design used by <see cref="OutlinedButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt outlined buttons into the Material 3
    /// Expressive style. If null, the variant is inherited from the closest enclosing
    /// <see cref="OutlinedButtonTheme"/> that specifies one, then from
    /// <see cref="ThemeData.OutlinedButtonTheme"/>, and is <see cref="StyleVariant.Material3"/> if none of them
    /// does. An enclosing <see cref="OutlinedButtonTheme"/> takes precedence over
    /// <see cref="ThemeData.OutlinedButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a different
    /// variant; to change the variant of a subtree, wrap it in an <see cref="OutlinedButtonTheme"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; }

    public static OutlinedButtonThemeData? Lerp(OutlinedButtonThemeData? a, OutlinedButtonThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new OutlinedButtonThemeData(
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

/// <summary>Dart parity: `OutlinedButtonTheme`.</summary>
public class OutlinedButtonTheme : InheritedTheme
{
    public OutlinedButtonTheme(
        OutlinedButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public OutlinedButtonThemeData Data { get; }

    public static OutlinedButtonThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<OutlinedButtonTheme>();
        return localTheme is not null ? localTheme.Data : Theme.Of(context).OutlinedButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="OutlinedButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="OutlinedButtonTheme"/> whose <see cref="OutlinedButtonThemeData.Variant"/> is
    /// non-null determines the variant. If there is none, the variant of
    /// <see cref="ThemeData.OutlinedButtonTheme"/> is used, then <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        return StyleVariantLookup.Resolve<OutlinedButtonTheme>(
            context,
            inheritedComponentVariant: static theme => theme.Data.Variant,
            themeDataComponentVariant: static theme => theme.OutlinedButtonTheme.Variant);
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new OutlinedButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((OutlinedButtonTheme)oldWidget).Data, Data);
    }
}
