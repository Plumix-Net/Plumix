using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/generated/elevated_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.
// The tokens that all the common buttons share are in ButtonDefaultsM3E.

/// <summary>
/// Dart's `_ElevatedButtonDefaultsM3E`, materialized as a value: the Material 3 Expressive defaults of
/// <see cref="ElevatedButton"/> under <see cref="StyleVariant.Material3Expressive"/>.
/// </summary>
internal static class ElevatedButtonDefaultsM3E
{
    public static ButtonStyle Create(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return ButtonDefaultsM3E.CommonButton(
            theme,
            toggleable,
            sizeVariant,
            shapeVariant,
            containerColor: states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithValues(alpha: 0.1);
                }

                return toggleable && states.Contains(WidgetState.Selected)
                    ? colors.Primary
                    : colors.SurfaceContainerLow;
            },
            contentColor: states =>
                toggleable && states.Contains(WidgetState.Selected) ? colors.OnPrimary : colors.Primary,
            elevation: WidgetStateProperty<double?>.ResolveWith(static states =>
                states.Contains(WidgetState.Disabled) ? 0.0 : 1.0));
    }
}
