using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources:
// material_ui/lib/src/generated/filled_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/filled_tonal_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.
// The tokens that all the common buttons share are in ButtonDefaultsM3E.

/// <summary>
/// Dart's `_FilledButtonDefaultsM3E` and `_FilledTonalButtonDefaultsM3E`, materialized as values: the Material 3
/// Expressive defaults of <see cref="FilledButton"/> under <see cref="StyleVariant.Material3Expressive"/>.
/// </summary>
internal static class FilledButtonDefaultsM3E
{
    /// <summary>Dart's `_FilledButtonDefaultsM3E`.</summary>
    public static ButtonStyle Filled(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return Create(
            theme,
            toggleable,
            sizeVariant,
            shapeVariant,
            container: colors.Primary,
            content: colors.OnPrimary,
            selectedContainer: colors.Primary,
            selectedContent: colors.OnPrimary,
            unselectedContainer: colors.SurfaceContainer,
            unselectedContent: colors.OnSurfaceVariant);
    }

    /// <summary>Dart's `_FilledTonalButtonDefaultsM3E`.</summary>
    public static ButtonStyle Tonal(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return Create(
            theme,
            toggleable,
            sizeVariant,
            shapeVariant,
            container: colors.SecondaryContainer,
            content: colors.OnSecondaryContainer,
            selectedContainer: colors.Secondary,
            selectedContent: colors.OnSecondary,
            unselectedContainer: colors.SecondaryContainer,
            unselectedContent: colors.OnSecondaryContainer);
    }

    private static ButtonStyle Create(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant,
        Color container,
        Color content,
        Color selectedContainer,
        Color selectedContent,
        Color unselectedContainer,
        Color unselectedContent)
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

                if (!toggleable)
                {
                    return container;
                }

                return states.Contains(WidgetState.Selected) ? selectedContainer : unselectedContainer;
            },
            contentColor: states =>
            {
                if (!toggleable)
                {
                    return content;
                }

                return states.Contains(WidgetState.Selected) ? selectedContent : unselectedContent;
            },
            elevation: WidgetStateProperty<double?>.All(0.0));
    }
}
