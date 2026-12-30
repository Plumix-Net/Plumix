using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/generated/text_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.
// The tokens that all the common buttons share are in ButtonDefaultsM3E.

/// <summary>
/// Dart's `_TextButtonDefaultsM3E`, materialized as a value: the Material 3 Expressive defaults of
/// <see cref="TextButton"/> under <see cref="StyleVariant.Material3Expressive"/>. Material 3 Expressive doesn't
/// define selected colors for text buttons, so they are not toggleable.
/// </summary>
internal static class TextButtonDefaultsM3E
{
    public static ButtonStyle Create(
        ThemeData theme,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return ButtonDefaultsM3E.CommonButton(
            theme,
            toggleable: false,
            sizeVariant,
            shapeVariant,
            containerColor: states => states.Contains(WidgetState.Disabled)
                ? colors.OnSurface.WithValues(alpha: 0.1)
                : Colors.Transparent,
            contentColor: _ => colors.Primary,
            elevation: WidgetStateProperty<double?>.All(0.0));
    }
}
