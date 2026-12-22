using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/elevated_button.dart

public sealed class ElevatedButton : ButtonStyleButton
{
    public ElevatedButton(
        Widget child,
        Action? onPressed,
        Action? onLongPress = null,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        ButtonStyle? style = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Clip? clipBehavior = null,
        WidgetStatesController? statesController = null,
        bool? isSelected = null,
        Key? key = null) : this(
            child: child,
            onPressed: onPressed,
            onLongPress: onLongPress,
            onHover: onHover,
            onFocusChange: onFocusChange,
            style: style,
            focusNode: focusNode,
            autofocus: autofocus,
            clipBehavior: clipBehavior,
            statesController: statesController,
            isSelected: isSelected,
            addPadding: false,
            key: key)
    {
    }

    private ElevatedButton(
        Widget? child,
        Action? onPressed,
        Action? onLongPress,
        Action<bool>? onHover,
        Action<bool>? onFocusChange,
        ButtonStyle? style,
        FocusNode? focusNode,
        bool autofocus,
        Clip? clipBehavior,
        WidgetStatesController? statesController,
        bool? isSelected,
        bool addPadding,
        Key? key) : base(
            onPressed: onPressed,
            onLongPress: onLongPress,
            onHover: onHover,
            onFocusChange: onFocusChange,
            style: style,
            focusNode: focusNode,
            autofocus: autofocus,
            clipBehavior: clipBehavior,
            child: child,
            statesController: statesController,
            isSelected: isSelected,
            key: key)
    {
        AddPadding = addPadding;
    }

    internal bool AddPadding { get; }

    /// <summary>Dart's `ElevatedButton.icon`.</summary>
    public static ElevatedButton Icon(
        Widget label,
        Action? onPressed,
        Widget? icon = null,
        Action? onLongPress = null,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        ButtonStyle? style = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Clip clipBehavior = Clip.None,
        WidgetStatesController? statesController = null,
        IconAlignment? iconAlignment = null,
        bool? isSelected = null,
        Key? key = null)
    {
        return new ElevatedButton(
            child: icon is null
                ? label
                : new ElevatedButtonWithIconChild(
                    label: label,
                    icon: icon,
                    buttonStyle: style,
                    iconAlignment: iconAlignment),
            onPressed: onPressed,
            onLongPress: onLongPress,
            onHover: onHover,
            onFocusChange: onFocusChange,
            style: style,
            focusNode: focusNode,
            autofocus: autofocus,
            clipBehavior: clipBehavior,
            statesController: statesController,
            isSelected: isSelected,
            addPadding: icon is not null,
            key: key);
    }

    /// <summary>Dart's `ElevatedButton.styleFrom`.</summary>
    public static ButtonStyle StyleFrom(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? disabledForegroundColor = null,
        Color? disabledBackgroundColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? iconColor = null,
        double? iconSize = null,
        IconAlignment? iconAlignment = null,
        Color? disabledIconColor = null,
        Color? overlayColor = null,
        double? elevation = null,
        TextStyle? textStyle = null,
        EdgeInsetsGeometry? padding = null,
        Size? minimumSize = null,
        Size? fixedSize = null,
        Size? maximumSize = null,
        BorderSide? side = null,
        OutlinedBorder? shape = null,
        MouseCursor? enabledMouseCursor = null,
        MouseCursor? disabledMouseCursor = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TimeSpan? animationDuration = null,
        bool? enableFeedback = null,
        AlignmentGeometry? alignment = null,
        InteractiveInkFeatureFactory? splashFactory = null,
        ButtonLayerBuilder? backgroundBuilder = null,
        ButtonLayerBuilder? foregroundBuilder = null,
        ButtonSizeVariant? sizeVariant = null,
        ButtonShapeVariant? shapeVariant = null)
    {
        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.All(textStyle),
            BackgroundColor: DefaultColor(backgroundColor, disabledBackgroundColor),
            ForegroundColor: DefaultColor(foregroundColor, disabledForegroundColor),
            OverlayColor: DefaultOverlayColor(foregroundColor, overlayColor),
            ShadowColor: AllOrNull(shadowColor),
            SurfaceTintColor: AllOrNull(surfaceTintColor),
            Elevation: ElevationTable(elevation),
            Padding: AllOrNullValue(padding),
            MinimumSize: AllOrNullValue(minimumSize),
            FixedSize: AllOrNullValue(fixedSize),
            MaximumSize: AllOrNullValue(maximumSize),
            IconColor: DefaultColor(iconColor, disabledIconColor),
            IconSize: AllOrNullValue(iconSize),
            IconAlignment: iconAlignment,
            Side: AllOrNullValue(side),
            Shape: AllOrNull(shape),
            MouseCursor: StyleFromMouseCursor(enabledMouseCursor, disabledMouseCursor),
            VisualDensity: visualDensity,
            TapTargetSize: tapTargetSize,
            AnimationDuration: animationDuration,
            EnableFeedback: enableFeedback,
            Alignment: alignment,
            SplashFactory: splashFactory,
            BackgroundBuilder: backgroundBuilder,
            ForegroundBuilder: foregroundBuilder,
            SizeVariant: sizeVariant,
            ShapeVariant: shapeVariant);
    }

    protected internal override ButtonStyle? ThemeStyleOf(BuildContext context)
    {
        return ElevatedButtonTheme.Of(context).Style;
    }

    protected internal override ButtonStyle DefaultStyleOf(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        // The Material 3 Expressive defaults use the same padding with or without an icon.
        if (theme.UseMaterial3 && ElevatedButtonTheme.VariantOf(context) == StyleVariant.Material3Expressive)
        {
            ButtonStyle? themeStyle = ElevatedButtonTheme.Of(context).Style;
            return ElevatedButtonDefaultsM3E.Create(
                theme,
                toggleable: IsSelected is not null,
                sizeVariant: Style?.SizeVariant ?? themeStyle?.SizeVariant,
                shapeVariant: Style?.ShapeVariant ?? themeStyle?.ShapeVariant);
        }

        ButtonStyle buttonStyle = theme.UseMaterial3
            ? ElevatedButtonDefaultsM3(context, theme, colors)
            : StyleFrom(
                backgroundColor: colors.Primary,
                foregroundColor: colors.OnPrimary,
                disabledBackgroundColor: WithOpacity(colors.OnSurface, 0.12),
                disabledForegroundColor: WithOpacity(colors.OnSurface, 0.38),
                shadowColor: theme.ShadowColor,
                elevation: 2,
                textStyle: theme.TextTheme.LabelLarge,
                padding: ScaledPaddingOf(context, theme),
                minimumSize: new Size(64, 36),
                maximumSize: InfiniteSize,
                shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(4)),
                enabledMouseCursor: PlatformDefaults.IsWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
                disabledMouseCursor: SystemMouseCursors.Basic,
                visualDensity: theme.VisualDensity,
                tapTargetSize: theme.MaterialTapTargetSize,
                animationDuration: ButtonStyleState.ThemeChangeDuration,
                enableFeedback: true,
                alignment: Alignment.Center,
                splashFactory: InkRipple.SplashFactory);

        if (!AddPadding)
        {
            return buttonStyle;
        }

        double defaultFontSize = buttonStyle.TextStyle?.Resolve(new HashSet<WidgetState>())?.FontSize ?? 14.0;
        double effectiveTextScale = EffectiveTextScale(context, defaultFontSize);
        EdgeInsetsGeometry iconPadding = theme.UseMaterial3
            ? ScaledPadding(
                EdgeInsetsGeometry.DirectionalOnly(start: 16, end: 24),
                EdgeInsetsGeometry.DirectionalOnly(start: 8, end: 12),
                EdgeInsetsGeometry.DirectionalOnly(start: 4, end: 6),
                effectiveTextScale)
            : ScaledPadding(
                EdgeInsetsGeometry.DirectionalOnly(start: 12, end: 16),
                EdgeInsetsGeometry.Symmetric(horizontal: 8),
                EdgeInsetsGeometry.DirectionalOnly(start: 8, end: 4),
                effectiveTextScale);
        return buttonStyle.CopyWith(padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(iconPadding));
    }

    /// Dart's `styleFrom` elevation table: disabled 0, pressed +6, hovered/focused +2, else the value.
    private static WidgetStateProperty<double?>? ElevationTable(double? elevation)
    {
        if (elevation is not { } value)
        {
            return null;
        }

        return WidgetStateProperty<double?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return 0.0;
            }

            if (states.Contains(WidgetState.Pressed))
            {
                return value + 6;
            }

            if (states.Contains(WidgetState.Hovered) || states.Contains(WidgetState.Focused))
            {
                return value + 2;
            }

            return value;
        });
    }

    private static EdgeInsetsGeometry ScaledPaddingOf(BuildContext context, ThemeData theme)
    {
        double effectiveTextScale = EffectiveTextScale(context, theme.TextTheme.LabelLarge.FontSize);
        double padding1x = theme.UseMaterial3 ? 24.0 : 16.0;
        return ScaledPadding(
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x),
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x / 2),
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x / 2 / 2),
            effectiveTextScale);
    }

    /// Dart's `_ElevatedButtonDefaultsM3`, materialized as a value (see `TextButton`).
    private static ButtonStyle ElevatedButtonDefaultsM3(BuildContext context, ThemeData theme, ColorScheme colors)
    {
        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.All(theme.TextTheme.LabelLarge),
            BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled)
                    ? WithOpacity(colors.OnSurface, 0.12)
                    : colors.SurfaceContainerLow),
            ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? WithOpacity(colors.OnSurface, 0.38) : colors.Primary),
            OverlayColor: StateOverlay(colors.Primary),
            ShadowColor: WidgetStateProperty<Color?>.All(colors.Shadow),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return 0.0;
                }

                return states.Contains(WidgetState.Hovered) ? 3.0 : 1.0;
            }),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(ScaledPaddingOf(context, theme)),
            MinimumSize: WidgetStateProperty<Size?>.All(new Size(64.0, 40.0)),
            MaximumSize: WidgetStateProperty<Size?>.All(InfiniteSize),
            IconColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? WithOpacity(colors.OnSurface, 0.38) : colors.Primary),
            IconSize: WidgetStateProperty<double?>.All(18.0),
            Shape: WidgetStateProperty<OutlinedBorder?>.All(new StadiumBorder()),
            MouseCursor: AdaptiveClickableCursor,
            VisualDensity: theme.VisualDensity,
            TapTargetSize: theme.MaterialTapTargetSize,
            AnimationDuration: ButtonStyleState.ThemeChangeDuration,
            EnableFeedback: true,
            Alignment: Alignment.Center,
            SplashFactory: theme.SplashFactory);
    }
}

/// <summary>Dart parity: `_ElevatedButtonWithIconChild`.</summary>
internal sealed class ElevatedButtonWithIconChild : StatelessWidget
{
    public ElevatedButtonWithIconChild(
        Widget label,
        Widget icon,
        ButtonStyle? buttonStyle,
        IconAlignment? iconAlignment,
        Key? key = null) : base(key)
    {
        Label = label;
        Icon = icon;
        ButtonStyle = buttonStyle;
        IconAlignment = iconAlignment;
    }

    public Widget Label { get; }

    public Widget Icon { get; }

    public ButtonStyle? ButtonStyle { get; }

    public IconAlignment? IconAlignment { get; }

    public override Widget Build(BuildContext context)
    {
        ButtonStyle? themeStyle = ElevatedButtonTheme.Of(context).Style;
        bool useExpressive = Theme.Of(context).UseMaterial3
                             && ElevatedButtonTheme.VariantOf(context) == StyleVariant.Material3Expressive;
        double? spacing = useExpressive
            ? ElevatedButtonDefaultsM3E.IconLabelSpace(
                ButtonStyle?.SizeVariant ?? themeStyle?.SizeVariant ?? ButtonSizeVariant.Small)
            : null;
        IconAlignment effectiveIconAlignment = IconAlignment
                                               ?? themeStyle?.IconAlignment
                                               ?? ButtonStyle?.IconAlignment
                                               ?? ButtonStyleButton.DefaultIconAlignment;
        return ButtonStyleButton.BuildIconChild(
            context,
            ButtonStyle,
            Icon,
            Label,
            effectiveIconAlignment,
            spacing);
    }
}
