using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/floating_action_button.dart (the _FloatingActionButtonM3E part)
// and generated/fab_defaults_m3e.g.dart

/// <summary>
/// Dart's private <c>_FloatingActionButtonM3E</c>: the Material 3 Expressive floating action button.
/// </summary>
internal sealed class FloatingActionButtonM3E : ButtonStyleButton
{
    public FloatingActionButtonM3E(
        FloatingActionButtonType type,
        Color? foregroundColor,
        Action? onPressed,
        ButtonStyle? style,
        FocusNode? focusNode,
        bool autofocus,
        Clip clipBehavior,
        Widget? child) : base(
            onPressed: onPressed,
            onLongPress: null,
            onHover: null,
            onFocusChange: null,
            style: style,
            focusNode: focusNode,
            autofocus: autofocus,
            clipBehavior: clipBehavior,
            child: child)
    {
        Type = type;
        ForegroundColor = foregroundColor;
    }

    public FloatingActionButtonType Type { get; }

    /// <summary>
    /// The foreground color specified on the <see cref="FloatingActionButton"/>, which the default state layer colors
    /// are derived from.
    /// </summary>
    public Color? ForegroundColor { get; }

    /// <remarks>
    /// The default state layer colors are derived from the effective foreground color here, rather than in
    /// <see cref="StyleM3E"/>, so that explicit splash, hover and focus colors from the theme still take precedence
    /// over a foreground color specified on the widget.
    /// </remarks>
    protected internal override ButtonStyle DefaultStyleOf(BuildContext context)
    {
        return FloatingActionButtonDefaultsM3E.Create(
            Theme.Of(context),
            Type,
            ForegroundColor ?? FloatingActionButtonTheme.Of(context).ForegroundColor);
    }

    protected internal override ButtonStyle? ThemeStyleOf(BuildContext context)
    {
        FloatingActionButtonThemeData theme = FloatingActionButtonTheme.Of(context);
        DebugAssertions.Assert(
            theme.Shape is null or OutlinedBorder,
            "In Material 3 Expressive, FloatingActionButtonThemeData.Shape must be an OutlinedBorder.");
        bool isExtended = Type == FloatingActionButtonType.Extended;
        return StyleM3E(
            foregroundColor: theme.ForegroundColor,
            backgroundColor: theme.BackgroundColor,
            focusColor: theme.FocusColor,
            hoverColor: theme.HoverColor,
            splashColor: theme.SplashColor,
            elevation: theme.Elevation,
            focusElevation: theme.FocusElevation,
            hoverElevation: theme.HoverElevation,
            highlightElevation: theme.HighlightElevation,
            disabledElevation: theme.DisabledElevation ?? theme.Elevation,
            shape: theme.Shape,
            iconSize: theme.IconSize,
            sizeConstraints: Type switch
            {
                FloatingActionButtonType.Small => theme.SmallSizeConstraints,
                FloatingActionButtonType.Large => theme.LargeSizeConstraints,
                FloatingActionButtonType.Extended => theme.ExtendedSizeConstraints,
                _ => theme.SizeConstraints,
            },
            padding: isExtended ? theme.ExtendedPadding : null,
            textStyle: isExtended ? theme.ExtendedTextStyle : null,
            mouseCursor: theme.MouseCursor,
            enableFeedback: theme.EnableFeedback);
    }

    /// <summary>
    /// Dart's private <c>_styleM3E</c>: converts the flat floating action button properties, which are used by the
    /// widget and by <see cref="FloatingActionButtonThemeData"/>, into a <see cref="ButtonStyle"/>.
    /// </summary>
    public static ButtonStyle StyleM3E(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? highlightElevation = null,
        double? disabledElevation = null,
        ShapeBorder? shape = null,
        double? iconSize = null,
        BoxConstraints? sizeConstraints = null,
        EdgeInsetsGeometry? padding = null,
        TextStyle? textStyle = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        MaterialTapTargetSize? tapTargetSize = null,
        bool? enableFeedback = null)
    {
        bool hasOverlayColor = focusColor is not null || hoverColor is not null || splashColor is not null;
        bool hasElevation = elevation is not null
                            || focusElevation is not null
                            || hoverElevation is not null
                            || highlightElevation is not null
                            || disabledElevation is not null;
        return new ButtonStyle(
            BackgroundColor: AllOrNull(backgroundColor),
            ForegroundColor: foregroundColor is null
                ? null
                : WidgetStateProperty<Color?>.ResolveWith(states =>
                    WidgetStateProperty<Color?>.ResolveAs(foregroundColor, states)),
            OverlayColor: hasOverlayColor
                ? WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Pressed))
                    {
                        return splashColor;
                    }

                    if (states.Contains(WidgetState.Hovered))
                    {
                        return hoverColor;
                    }

                    return states.Contains(WidgetState.Focused) ? focusColor : null;
                })
                : null,
            Elevation: hasElevation
                ? WidgetStateProperty<double?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return disabledElevation;
                    }

                    if (states.Contains(WidgetState.Pressed))
                    {
                        return highlightElevation;
                    }

                    if (states.Contains(WidgetState.Hovered))
                    {
                        return hoverElevation;
                    }

                    return states.Contains(WidgetState.Focused) ? focusElevation : elevation;
                })
                : null,
            Shape: shape is OutlinedBorder outlinedBorder
                ? WidgetStateProperty<OutlinedBorder?>.ResolveWith(states =>
                    WidgetStateProperty<OutlinedBorder?>.ResolveAs(outlinedBorder, states))
                : null,
            IconSize: AllOrNullValue(iconSize),
            MinimumSize: AllOrNullValue(sizeConstraints?.Smallest),
            MaximumSize: AllOrNullValue(sizeConstraints?.Biggest),
            Padding: AllOrNullValue(padding),
            TextStyle: AllOrNull(textStyle),
            MouseCursor: mouseCursor,
            TapTargetSize: tapTargetSize,
            EnableFeedback: enableFeedback);
    }
}

/// <summary>
/// Dart's generated <c>_FABDefaultsM3E</c>, materialized as a value: the Material 3 Expressive defaults of
/// <see cref="FloatingActionButton"/> under <see cref="StyleVariant.Material3Expressive"/>. The values are the
/// Material Design token data; do not edit them by hand.
/// </summary>
internal static class FloatingActionButtonDefaultsM3E
{
    /// <summary>The space between the icon and the label of an extended floating action button.</summary>
    public const double ExtendedIconLabelSpacing = 8.0;

    public static ButtonStyle Create(ThemeData theme, FloatingActionButtonType type, Color? foregroundColor)
    {
        ColorScheme colors = theme.ColorScheme;
        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.All(theme.TextTheme.TitleMedium),
            BackgroundColor: WidgetStateProperty<Color?>.All(colors.PrimaryContainer),
            // The pressed, hovered, focused and resting tokens are all the same color.
            ForegroundColor: WidgetStateProperty<Color?>.All(colors.OnPrimaryContainer),
            OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
            {
                Color? foreground = WidgetStateProperty<Color?>.ResolveAs(foregroundColor, states);
                return ButtonDefaultsM3E.StateLayer(foreground ?? colors.OnPrimaryContainer, states);
            }),
            ShadowColor: WidgetStateProperty<Color?>.All(colors.Shadow),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.FromMap(
            [
                // There is no disabled elevation token, so a disabled floating action button keeps its resting
                // elevation.
                new(WidgetState.Disabled, 6.0),
                new(WidgetState.Pressed, 6.0),
                new(WidgetState.Hovered, 8.0),
                new(WidgetState.Focused, 6.0),
                new(WidgetStatesConstraint.Any, 6.0),
            ]),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(type == FloatingActionButtonType.Extended
                ? EdgeInsetsGeometry.Directional(start: 16.0, end: 16.0)
                : EdgeInsetsGeometry.Zero),
            MinimumSize: WidgetStateProperty<Size?>.All(type switch
            {
                FloatingActionButtonType.Regular => new Size(56.0, 56.0),
                FloatingActionButtonType.Small => new Size(40.0, 40.0),
                FloatingActionButtonType.Large => new Size(96.0, 96.0),
                FloatingActionButtonType.Extended => new Size(0.0, 56.0),
                _ => throw new ArgumentOutOfRangeException(nameof(type)),
            }),
            MaximumSize: WidgetStateProperty<Size?>.All(type switch
            {
                FloatingActionButtonType.Regular => new Size(56.0, 56.0),
                FloatingActionButtonType.Small => new Size(40.0, 40.0),
                FloatingActionButtonType.Large => new Size(96.0, 96.0),
                FloatingActionButtonType.Extended => new Size(double.PositiveInfinity, 56.0),
                _ => throw new ArgumentOutOfRangeException(nameof(type)),
            }),
            IconSize: WidgetStateProperty<double?>.All(type switch
            {
                FloatingActionButtonType.Regular => 24.0,
                FloatingActionButtonType.Small => 24.0,
                FloatingActionButtonType.Large => 36.0,
                FloatingActionButtonType.Extended => 24.0,
                _ => throw new ArgumentOutOfRangeException(nameof(type)),
            }),
            Shape: WidgetStateProperty<OutlinedBorder?>.All(new RoundedRectangleBorder(
                borderRadius: BorderRadius.Circular(type switch
                {
                    FloatingActionButtonType.Regular => 16.0,
                    FloatingActionButtonType.Small => 12.0,
                    FloatingActionButtonType.Large => 28.0,
                    FloatingActionButtonType.Extended => 16.0,
                    _ => throw new ArgumentOutOfRangeException(nameof(type)),
                }))),
            MouseCursor: ButtonStyleButton.AdaptiveClickableCursor,
            VisualDensity: VisualDensity.Standard,
            TapTargetSize: theme.MaterialTapTargetSize,
            AnimationDuration: ButtonStyleState.ThemeChangeDuration,
            EnableFeedback: true,
            Alignment: Alignment.Center,
            SplashFactory: theme.SplashFactory);
    }
}
