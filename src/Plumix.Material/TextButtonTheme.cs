using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_button_theme.dart

/// <summary>Dart parity: `TextButtonThemeData`.</summary>
public sealed record TextButtonThemeData : IDiagnosticable
{
    public TextButtonThemeData(ButtonStyle? style = null, StyleVariant? variant = null)
    {
        Style = style;
        Variant = variant;
    }

    public ButtonStyle? Style { get; init; }

    /// <summary>The style variant of Material Design used by <see cref="TextButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt text buttons into the Material 3 Expressive
    /// style. If null, the variant is inherited from the closest enclosing
    /// <see cref="TextButtonTheme"/> that specifies one, then from <see cref="ThemeData.TextButtonTheme"/>, and is
    /// <see cref="StyleVariant.Material3"/> if none of them does. An enclosing <see cref="TextButtonTheme"/> takes
    /// precedence over <see cref="ThemeData.TextButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a
    /// different variant; to change the variant of a subtree, wrap it in a <see cref="TextButtonTheme"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; }

    public static TextButtonThemeData? Lerp(TextButtonThemeData? a, TextButtonThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new TextButtonThemeData(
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

/// <summary>Dart parity: `TextButtonTheme`.</summary>
public class TextButtonTheme : InheritedTheme
{
    public TextButtonTheme(
        TextButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public TextButtonThemeData Data { get; }

    public static TextButtonThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<TextButtonTheme>();
        return localTheme is not null ? localTheme.Data : Theme.Of(context).TextButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="TextButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="TextButtonTheme"/> whose <see cref="TextButtonThemeData.Variant"/> is
    /// non-null determines the variant. If there is none, the variant of
    /// <see cref="ThemeData.TextButtonTheme"/> is used, then <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        return StyleVariantLookup.Resolve<TextButtonTheme>(
            context,
            inheritedComponentVariant: static theme => theme.Data.Variant,
            themeDataComponentVariant: static theme => theme.TextButtonTheme.Variant);
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new TextButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((TextButtonTheme)oldWidget).Data, Data);
    }
}
