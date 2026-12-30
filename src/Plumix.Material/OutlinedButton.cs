using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/outlined_button.dart

public class OutlinedButton : ButtonStyleButton
{
    public OutlinedButton(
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

    private OutlinedButton(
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

    /// <summary>Dart's `OutlinedButton.icon`. Unlike the other three, it does not default the clip.</summary>
    public static OutlinedButton Icon(
        Widget label,
        Action? onPressed,
        Widget? icon = null,
        Action? onLongPress = null,
        Action<bool>? onHover = null,
        Action<bool>? onFocusChange = null,
        ButtonStyle? style = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Clip? clipBehavior = null,
        WidgetStatesController? statesController = null,
        IconAlignment? iconAlignment = null,
        bool? isSelected = null,
        Key? key = null)
    {
        return new OutlinedButton(
            child: icon is null
                ? label
                : new OutlinedButtonWithIconChild(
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

    /// <summary>Dart's `OutlinedButton.styleFrom`.</summary>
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
            TextStyle: AllOrNull(textStyle),
            BackgroundColor: SingleValueOrDefaultColor(backgroundColor, disabledBackgroundColor),
            ForegroundColor: DefaultColor(foregroundColor, disabledForegroundColor),
            OverlayColor: DefaultOverlayColor(foregroundColor, overlayColor),
            ShadowColor: AllOrNull(shadowColor),
            SurfaceTintColor: AllOrNull(surfaceTintColor),
            Elevation: AllOrNullValue(elevation),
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
        return OutlinedButtonTheme.Of(context).Style;
    }

    protected internal override ButtonStyle DefaultStyleOf(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        // The Material 3 Expressive defaults use the same padding with or without an icon.
        if (theme.UseMaterial3 && OutlinedButtonTheme.VariantOf(context) == StyleVariant.Material3Expressive)
        {
            ButtonStyle? themeStyle = OutlinedButtonTheme.Of(context).Style;
            ButtonSizeVariant? sizeVariant = Style?.SizeVariant ?? themeStyle?.SizeVariant;
            ButtonShapeVariant? shapeVariant = Style?.ShapeVariant ?? themeStyle?.ShapeVariant;
            return OutlinedButtonDefaultsM3E.Create(theme, IsSelected is not null, sizeVariant, shapeVariant);
        }

        ButtonStyle buttonStyle = theme.UseMaterial3
            ? OutlinedButtonDefaultsM3(context, theme, colors)
            : StyleFrom(
                foregroundColor: colors.Primary,
                disabledForegroundColor: WithOpacity(colors.OnSurface, 0.38),
                backgroundColor: Colors.Transparent,
                disabledBackgroundColor: Colors.Transparent,
                shadowColor: theme.ShadowColor,
                elevation: 0,
                textStyle: theme.TextTheme.LabelLarge,
                padding: ScaledPaddingOf(context, theme),
                minimumSize: new Size(64, 36),
                maximumSize: InfiniteSize,
                side: new BorderSide(WithOpacity(colors.OnSurface, 0.12)),
                shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(4)),
                enabledMouseCursor: PlatformDefaults.IsWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
                disabledMouseCursor: SystemMouseCursors.Basic,
                visualDensity: theme.VisualDensity,
                tapTargetSize: theme.MaterialTapTargetSize,
                animationDuration: ButtonStyleState.ThemeChangeDuration,
                enableFeedback: true,
                alignment: Alignment.Center,
                splashFactory: InkRipple.SplashFactory);

        // Dart only overrides the icon padding on the Material 3 branch here; Material 2 keeps the
        // plain scaled padding, which is why its `.icon` form measures the same as the plain form.
        if (!AddPadding || !theme.UseMaterial3)
        {
            return buttonStyle;
        }

        double defaultFontSize = buttonStyle.TextStyle?.Resolve(new HashSet<WidgetState>())?.FontSize ?? 14.0;
        double effectiveTextScale = EffectiveTextScale(context, defaultFontSize);
        EdgeInsetsGeometry iconPadding = ScaledPadding(
            EdgeInsetsGeometry.Directional(start: 16, end: 24),
            EdgeInsetsGeometry.Directional(start: 8, end: 12),
            EdgeInsetsGeometry.Directional(start: 4, end: 6),
            effectiveTextScale);
        return buttonStyle.CopyWith(padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(iconPadding));
    }

    private static EdgeInsetsGeometry ScaledPaddingOf(BuildContext context, ThemeData theme)
    {
        double effectiveTextScale = EffectiveTextScale(context, theme.TextTheme.LabelLarge!.FontSize);
        double padding1x = theme.UseMaterial3 ? 24.0 : 16.0;
        return ScaledPadding(
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x),
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x / 2),
            EdgeInsetsGeometry.Symmetric(horizontal: padding1x / 2 / 2),
            effectiveTextScale);
    }

    /// Dart's `_OutlinedButtonDefaultsM3`, materialized as a value (see `TextButton`).
    private static ButtonStyle OutlinedButtonDefaultsM3(BuildContext context, ThemeData theme, ColorScheme colors)
    {
        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.All(theme.TextTheme.LabelLarge),
            BackgroundColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? WithOpacity(colors.OnSurface, 0.38) : colors.Primary),
            OverlayColor: StateOverlay(colors.Primary),
            ShadowColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
            Elevation: WidgetStateProperty<double?>.All(0.0),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(ScaledPaddingOf(context, theme)),
            MinimumSize: WidgetStateProperty<Size?>.All(new Size(64.0, 40.0)),
            MaximumSize: WidgetStateProperty<Size?>.All(InfiniteSize),
            IconColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? WithOpacity(colors.OnSurface, 0.38) : colors.Primary),
            IconSize: WidgetStateProperty<double?>.All(18.0),
            Side: WidgetStateProperty<BorderSide?>.ResolveWith(states =>
            {
                if (states.Contains(WidgetState.Disabled))
                {
                    return new BorderSide(WithOpacity(colors.OnSurface, 0.12));
                }

                return states.Contains(WidgetState.Focused)
                    ? new BorderSide(colors.Primary)
                    : new BorderSide(colors.Outline);
            }),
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

/// <summary>Dart parity: `_OutlinedButtonWithIconChild`.</summary>
internal sealed class OutlinedButtonWithIconChild : StatelessWidget
{
    public OutlinedButtonWithIconChild(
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
        ButtonStyle? themeStyle = OutlinedButtonTheme.Of(context).Style;
        bool useExpressive = Theme.Of(context).UseMaterial3
                             && OutlinedButtonTheme.VariantOf(context) == StyleVariant.Material3Expressive;
        double? spacing = useExpressive
            ? ButtonDefaultsM3E.IconLabelSpace(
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
