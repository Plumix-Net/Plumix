using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources:
// material_ui/lib/src/generated/icon_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/filled_icon_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/filled_tonal_icon_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/outlined_icon_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.

/// <summary>
/// The Material 3 Expressive defaults of <see cref="IconButton"/> under
/// <see cref="StyleVariant.Material3Expressive"/>, materialized as values. The four Dart classes differ only in
/// the colors and the side; the geometry is one shared token table.
/// </summary>
internal static class IconButtonDefaultsM3E
{
    /// <summary>Dart's `_IconButtonDefaultsM3E`.</summary>
    public static ButtonStyle Standard(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        IconButtonWidthVariant? iconButtonWidth,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return Create(
            theme,
            toggleable,
            sizeVariant,
            iconButtonWidth,
            shapeVariant,
            backgroundColor: _ => Colors.Transparent,
            foregroundColor: (_, selected) => selected ? colors.Primary : colors.OnSurfaceVariant);
    }

    /// <summary>Dart's `_FilledIconButtonDefaultsM3E`.</summary>
    public static ButtonStyle Filled(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        IconButtonWidthVariant? iconButtonWidth,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return Create(
            theme,
            toggleable,
            sizeVariant,
            iconButtonWidth,
            shapeVariant,
            backgroundColor: states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithValues(alpha: 0.1);
                }

                if (toggleable && !states.Contains(WidgetState.Selected))
                {
                    return colors.SurfaceContainer;
                }

                return colors.Primary;
            },
            foregroundColor: (isToggleable, selected) =>
                isToggleable && !selected ? colors.OnSurfaceVariant : colors.OnPrimary);
    }

    /// <summary>Dart's `_FilledTonalIconButtonDefaultsM3E`.</summary>
    public static ButtonStyle FilledTonal(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        IconButtonWidthVariant? iconButtonWidth,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        return Create(
            theme,
            toggleable,
            sizeVariant,
            iconButtonWidth,
            shapeVariant,
            backgroundColor: states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithValues(alpha: 0.1);
                }

                return toggleable && states.Contains(WidgetState.Selected)
                    ? colors.Secondary
                    : colors.SecondaryContainer;
            },
            foregroundColor: (_, selected) => selected ? colors.OnSecondary : colors.OnSecondaryContainer);
    }

    /// <summary>Dart's `_OutlinedIconButtonDefaultsM3E`.</summary>
    public static ButtonStyle Outlined(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        IconButtonWidthVariant? iconButtonWidth,
        ButtonShapeVariant? shapeVariant)
    {
        ColorScheme colors = theme.ColorScheme;
        double sideWidth = (sizeVariant ?? ButtonSizeVariant.Small) switch
        {
            ButtonSizeVariant.XSmall => 1.0,
            ButtonSizeVariant.Small => 1.0,
            ButtonSizeVariant.Medium => 1.0,
            ButtonSizeVariant.Large => 2.0,
            ButtonSizeVariant.XLarge => 3.0,
            _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
        };
        return Create(
            theme,
            toggleable,
            sizeVariant,
            iconButtonWidth,
            shapeVariant,
            backgroundColor: states =>
            {
                if (!toggleable || !states.Contains(WidgetState.Selected))
                {
                    return Colors.Transparent;
                }

                return states.Contains(WidgetState.Disabled)
                    ? colors.OnSurface.WithValues(alpha: 0.1)
                    : colors.InverseSurface;
            },
            foregroundColor: (_, selected) => selected ? colors.OnInverseSurface : colors.OnSurfaceVariant,
            side: WidgetStateProperty<BorderSide?>.ResolveWith(states =>
                toggleable && states.Contains(WidgetState.Selected)
                    ? null
                    : new BorderSide(colors.OutlineVariant, sideWidth)));
    }

    // `foregroundColor` receives (toggleable, toggleable && selected). The overlay is a state layer of the
    // same color in every one of the four Dart classes.
    private static ButtonStyle Create(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        IconButtonWidthVariant? iconButtonWidth,
        ButtonShapeVariant? shapeVariant,
        Func<IReadOnlySet<WidgetState>, Color> backgroundColor,
        Func<bool, bool, Color> foregroundColor,
        WidgetStateProperty<BorderSide?>? side = null)
    {
        ButtonSizeVariant size = sizeVariant ?? ButtonSizeVariant.Small;
        IconButtonWidthVariant width = iconButtonWidth ?? IconButtonWidthVariant.Standard;
        ButtonShapeVariant shape = shapeVariant ?? ButtonShapeVariant.Round;
        (double horizontal, double vertical) = PaddingTokens(size, width);

        return new ButtonStyle(
            BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states => backgroundColor(states)),
            ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled)
                    ? theme.ColorScheme.OnSurface.WithValues(alpha: 0.38)
                    : foregroundColor(toggleable, toggleable && states.Contains(WidgetState.Selected))),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                ButtonDefaultsM3E.StateLayer(
                    foregroundColor(toggleable, toggleable && states.Contains(WidgetState.Selected)),
                    states)
                ?? Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.All(0.0),
            ShadowColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(EdgeInsetsGeometry.DirectionalOnly(
                start: horizontal,
                top: vertical,
                end: horizontal,
                bottom: vertical)),
            MinimumSize: WidgetStateProperty<Size?>.All(MinimumSizeTokens(size, width)),
            MaximumSize: WidgetStateProperty<Size?>.All(ButtonStyleButton.InfiniteSize),
            IconSize: WidgetStateProperty<double?>.All(size switch
            {
                ButtonSizeVariant.XSmall => 20.0,
                ButtonSizeVariant.Small => 24.0,
                ButtonSizeVariant.Medium => 24.0,
                ButtonSizeVariant.Large => 32.0,
                ButtonSizeVariant.XLarge => 40.0,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            }),
            Shape: ButtonDefaultsM3E.Shape(toggleable, size, shape),
            Side: side,
            MouseCursor: ButtonStyleButton.AdaptiveClickableCursor,
            VisualDensity: VisualDensity.Standard,
            TapTargetSize: MaterialTapTargetSize.Padded,
            AnimationDuration: ButtonStyleState.ThemeChangeDuration,
            EnableFeedback: true,
            Alignment: Alignment.Center,
            SplashFactory: theme.SplashFactory,
            SizeVariant: size,
            IconButtonWidth: width,
            ShapeVariant: shape);
    }

    private static (double Horizontal, double Vertical) PaddingTokens(
        ButtonSizeVariant sizeVariant,
        IconButtonWidthVariant iconButtonWidth)
    {
        return (sizeVariant, iconButtonWidth) switch
        {
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Narrow) => (4.0, 6.0),
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Standard) => (6.0, 6.0),
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Wide) => (10.0, 6.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Narrow) => (4.0, 8.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Standard) => (8.0, 8.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Wide) => (14.0, 8.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Narrow) => (12.0, 16.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Standard) => (16.0, 16.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Wide) => (24.0, 16.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Narrow) => (16.0, 32.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Standard) => (32.0, 32.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Wide) => (48.0, 32.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Narrow) => (32.0, 48.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Standard) => (48.0, 48.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Wide) => (72.0, 48.0),
            _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
        };
    }

    private static Size MinimumSizeTokens(ButtonSizeVariant sizeVariant, IconButtonWidthVariant iconButtonWidth)
    {
        return (sizeVariant, iconButtonWidth) switch
        {
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Narrow) => new Size(28.0, 32.0),
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Standard) => new Size(32.0, 32.0),
            (ButtonSizeVariant.XSmall, IconButtonWidthVariant.Wide) => new Size(40.0, 32.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Narrow) => new Size(32.0, 40.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Standard) => new Size(40.0, 40.0),
            (ButtonSizeVariant.Small, IconButtonWidthVariant.Wide) => new Size(52.0, 40.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Narrow) => new Size(48.0, 56.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Standard) => new Size(56.0, 56.0),
            (ButtonSizeVariant.Medium, IconButtonWidthVariant.Wide) => new Size(72.0, 56.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Narrow) => new Size(64.0, 96.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Standard) => new Size(96.0, 96.0),
            (ButtonSizeVariant.Large, IconButtonWidthVariant.Wide) => new Size(128.0, 96.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Narrow) => new Size(104.0, 136.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Standard) => new Size(136.0, 136.0),
            (ButtonSizeVariant.XLarge, IconButtonWidthVariant.Wide) => new Size(184.0, 136.0),
            _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
        };
    }
}
