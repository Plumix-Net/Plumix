using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/generated/elevated_button_defaults_m3e.g.dart
// The values are the Material Design token data; do not edit them by hand.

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
        ButtonSizeVariant size = sizeVariant ?? ButtonSizeVariant.Small;
        ButtonShapeVariant shape = shapeVariant ?? ButtonShapeVariant.Round;
        WidgetStateProperty<Color?> contentColor = WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return colors.OnSurface.WithValues(alpha: 0.38);
            }

            return toggleable && states.Contains(WidgetState.Selected) ? colors.OnPrimary : colors.Primary;
        });

        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.All(size switch
            {
                ButtonSizeVariant.XSmall => theme.TextTheme.LabelLarge,
                ButtonSizeVariant.Small => theme.TextTheme.LabelLarge,
                ButtonSizeVariant.Medium => theme.TextTheme.TitleMedium,
                ButtonSizeVariant.Large => theme.TextTheme.HeadlineSmall,
                ButtonSizeVariant.XLarge => theme.TextTheme.HeadlineLarge,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            }),
            BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return colors.OnSurface.WithValues(alpha: 0.1);
                }

                return toggleable && states.Contains(WidgetState.Selected)
                    ? colors.Primary
                    : colors.SurfaceContainerLow;
            }),
            ForegroundColor: contentColor,
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states => ButtonDefaultsM3E.StateLayer(
                toggleable && states.Contains(WidgetState.Selected) ? colors.OnPrimary : colors.Primary,
                states)),
            ShadowColor: WidgetStateProperty<Color?>.All(colors.Shadow),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? 0.0 : 1.0),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(EdgeInsetsGeometry.Symmetric(horizontal: size switch
            {
                ButtonSizeVariant.XSmall => 12.0,
                ButtonSizeVariant.Small => 16.0,
                ButtonSizeVariant.Medium => 24.0,
                ButtonSizeVariant.Large => 48.0,
                ButtonSizeVariant.XLarge => 64.0,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            })),
            MinimumSize: WidgetStateProperty<Size?>.All(size switch
            {
                ButtonSizeVariant.XSmall => new Size(64.0, 32.0),
                ButtonSizeVariant.Small => new Size(64.0, 40.0),
                ButtonSizeVariant.Medium => new Size(64.0, 56.0),
                ButtonSizeVariant.Large => new Size(64.0, 96.0),
                ButtonSizeVariant.XLarge => new Size(64.0, 136.0),
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            }),
            MaximumSize: WidgetStateProperty<Size?>.All(ButtonStyleButton.InfiniteSize),
            IconColor: contentColor,
            IconSize: WidgetStateProperty<double?>.All(size switch
            {
                ButtonSizeVariant.XSmall => 20.0,
                ButtonSizeVariant.Small => 20.0,
                ButtonSizeVariant.Medium => 24.0,
                ButtonSizeVariant.Large => 32.0,
                ButtonSizeVariant.XLarge => 40.0,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            }),
            Shape: ButtonDefaultsM3E.Shape(toggleable, size, shape),
            MouseCursor: ButtonStyleButton.AdaptiveClickableCursor,
            VisualDensity: VisualDensity.Standard,
            TapTargetSize: MaterialTapTargetSize.Padded,
            AnimationDuration: ButtonStyleState.ThemeChangeDuration,
            EnableFeedback: true,
            Alignment: Alignment.Center,
            SplashFactory: theme.SplashFactory,
            SizeVariant: size,
            ShapeVariant: shape);
    }

    /// <summary>The space between the icon and the label for the given <paramref name="sizeVariant"/>.</summary>
    public static double IconLabelSpace(ButtonSizeVariant sizeVariant) => sizeVariant switch
    {
        ButtonSizeVariant.XSmall => 4.0,
        ButtonSizeVariant.Small => 8.0,
        ButtonSizeVariant.Medium => 8.0,
        ButtonSizeVariant.Large => 12.0,
        ButtonSizeVariant.XLarge => 16.0,
        _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
    };
}

/// <summary>
/// The token tables that the generated `_ElevatedButtonDefaultsM3E` and the four generated
/// `_*IconButtonDefaultsM3E` classes repeat verbatim.
/// </summary>
internal static class ButtonDefaultsM3E
{
    /// <summary>
    /// The container shape: pressed wins over everything, a selected toggle swaps round and square, and the
    /// round resting shape is a stadium.
    /// </summary>
    public static WidgetStateProperty<OutlinedBorder?> Shape(
        bool toggleable,
        ButtonSizeVariant sizeVariant,
        ButtonShapeVariant shapeVariant)
    {
        return WidgetStateProperty<OutlinedBorder?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return Rounded(sizeVariant switch
                {
                    ButtonSizeVariant.XSmall => 8.0,
                    ButtonSizeVariant.Small => 8.0,
                    ButtonSizeVariant.Medium => 12.0,
                    ButtonSizeVariant.Large => 16.0,
                    ButtonSizeVariant.XLarge => 16.0,
                    _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
                });
            }

            bool selected = toggleable && states.Contains(WidgetState.Selected);
            bool stadium = shapeVariant == ButtonShapeVariant.Round ? !selected : selected;
            if (stadium)
            {
                return new StadiumBorder();
            }

            return Rounded(sizeVariant switch
            {
                ButtonSizeVariant.XSmall => 12.0,
                ButtonSizeVariant.Small => 12.0,
                ButtonSizeVariant.Medium => 16.0,
                ButtonSizeVariant.Large => 28.0,
                ButtonSizeVariant.XLarge => 28.0,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            });
        });
    }

    /// <summary>The state layer over <paramref name="color"/>: pressed 0.1, hovered 0.08, focused 0.1.</summary>
    public static Color? StateLayer(Color color, IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Pressed))
        {
            return color.WithValues(alpha: 0.1);
        }

        if (states.Contains(WidgetState.Hovered))
        {
            return color.WithValues(alpha: 0.08);
        }

        return states.Contains(WidgetState.Focused) ? color.WithValues(alpha: 0.1) : null;
    }

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));
}
