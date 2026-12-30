using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity sources, the parts that are the same in all of them:
// material_ui/lib/src/generated/elevated_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/filled_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/filled_tonal_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/outlined_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/text_button_defaults_m3e.g.dart
// material_ui/lib/src/generated/*icon_button_defaults_m3e.g.dart (the shape and the state layer)
// The values are the Material Design token data; do not edit them by hand.

/// <summary>
/// The token tables that the generated `_*ButtonDefaultsM3E` classes of the common buttons and of the icon
/// buttons repeat verbatim.
/// </summary>
internal static class ButtonDefaultsM3E
{
    /// <summary>
    /// The defaults that the elevated, filled, filled tonal, outlined and text buttons share, completed with the
    /// tokens that differ between them.
    /// </summary>
    /// <param name="theme">The theme that provides the text styles, the colors and the splash.</param>
    /// <param name="toggleable">Whether the selected state changes the shape.</param>
    /// <param name="sizeVariant">The size, or null for <see cref="ButtonSizeVariant.Small"/>.</param>
    /// <param name="shapeVariant">The shape, or null for <see cref="ButtonShapeVariant.Round"/>.</param>
    /// <param name="containerColor">The background color in every state.</param>
    /// <param name="contentColor">
    /// The color of the enabled label and icon, which is also the color of the state layer.
    /// </param>
    /// <param name="elevation">The elevation in every state.</param>
    /// <param name="side">The outline, or null if the button has none.</param>
    public static ButtonStyle CommonButton(
        ThemeData theme,
        bool toggleable,
        ButtonSizeVariant? sizeVariant,
        ButtonShapeVariant? shapeVariant,
        Func<IReadOnlySet<WidgetState>, Color> containerColor,
        Func<IReadOnlySet<WidgetState>, Color> contentColor,
        WidgetStateProperty<double?> elevation,
        WidgetStateProperty<BorderSide?>? side = null)
    {
        ColorScheme colors = theme.ColorScheme;
        ButtonSizeVariant size = sizeVariant ?? ButtonSizeVariant.Small;
        ButtonShapeVariant shape = shapeVariant ?? ButtonShapeVariant.Round;
        WidgetStateProperty<Color?> foregroundColor = WidgetStateProperty<Color?>.ResolveWith(states =>
            states.Contains(WidgetState.Disabled)
                ? colors.OnSurface.WithValues(alpha: 0.38)
                : contentColor(states));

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
            BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states => containerColor(states)),
            ForegroundColor: foregroundColor,
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states => StateLayer(contentColor(states), states)),
            ShadowColor: WidgetStateProperty<Color?>.All(colors.Shadow),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: elevation,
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
            IconColor: foregroundColor,
            IconSize: WidgetStateProperty<double?>.All(size switch
            {
                ButtonSizeVariant.XSmall => 20.0,
                ButtonSizeVariant.Small => 20.0,
                ButtonSizeVariant.Medium => 24.0,
                ButtonSizeVariant.Large => 32.0,
                ButtonSizeVariant.XLarge => 40.0,
                _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
            }),
            Side: side,
            Shape: Shape(toggleable, size, shape),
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

    /// <summary>
    /// The space between the icon and the label of a common button for the given <paramref name="sizeVariant"/>.
    /// </summary>
    public static double IconLabelSpace(ButtonSizeVariant sizeVariant) => sizeVariant switch
    {
        ButtonSizeVariant.XSmall => 4.0,
        ButtonSizeVariant.Small => 8.0,
        ButtonSizeVariant.Medium => 8.0,
        ButtonSizeVariant.Large => 12.0,
        ButtonSizeVariant.XLarge => 16.0,
        _ => throw new ArgumentOutOfRangeException(nameof(sizeVariant)),
    };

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
