using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/generated/outlined_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.
// The tokens that all the common buttons share are in ButtonDefaultsM3E.

/// <summary>
/// Dart's `_OutlinedButtonDefaultsM3E`, materialized as a value: the Material 3 Expressive defaults of
/// <see cref="OutlinedButton"/> under <see cref="StyleVariant.Material3Expressive"/>.
/// </summary>
internal static class OutlinedButtonDefaultsM3E
{
    public static ButtonStyle Create(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        double outlineWidth = (sizeVariant ?? ButtonSizeVariant.Small) switch
        {
            ButtonSizeVariant.XSmall => 1.0,
            ButtonSizeVariant.Small => 1.0,
            ButtonSizeVariant.Medium => 1.0,
            ButtonSizeVariant.Large => 2.0,
            ButtonSizeVariant.XLarge => 3.0,
            _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
        };
        return ButtonDefaultsM3E.CommonButton(
            theme,
            toggleable,
            sizeVariant,
            shapeVariant,
            containerColor: states =>
            {
                // Only a selected toggle button has a container, enabled or not.
                if (!toggleable || !states.Contains(WidgetState.Selected))
                {
                    return Colors.Transparent;
                }

                return states.Contains(WidgetState.Disabled)
                    ? colors.OnSurface.WithValues(alpha: 0.1)
                    : colors.InverseSurface;
            },
            contentColor: states => toggleable && states.Contains(WidgetState.Selected)
                ? colors.OnInverseSurface
                : colors.OnSurfaceVariant,
            elevation: WidgetStateProperty<double?>.All(0.0),
            side: WidgetStateProperty<BorderSide?>.ResolveWith(states =>
                toggleable && states.Contains(WidgetState.Selected)
                    ? BorderSide.None
                    : new BorderSide(colors.OutlineVariant, outlineWidth)));
    }
}
