using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/button_style.dart

/// <summary>
/// Defines size variants for Material 3 Expressive button components. Each one is a named visual scale: a
/// Material 3 Expressive <see cref="IconButton"/> uses it to choose its container size, icon size and padding.
/// </summary>
public enum ButtonSizeVariant
{
    /// <summary>The smallest button size.</summary>
    XSmall,

    /// <summary>A small button size.</summary>
    Small,

    /// <summary>A medium button size.</summary>
    Medium,

    /// <summary>A large button size.</summary>
    Large,

    /// <summary>The largest button size.</summary>
    XLarge,
}

/// <summary>Defines the width variants for Material 3 Expressive <see cref="IconButton"/>.</summary>
public enum IconButtonWidthVariant
{
    /// <summary>A narrower icon button.</summary>
    Narrow,

    /// <summary>The standard icon button width.</summary>
    Standard,

    /// <summary>A wider icon button.</summary>
    Wide,
}

/// <summary>Defines shape variants for Material 3 Expressive button components.</summary>
public enum ButtonShapeVariant
{
    /// <summary>A rounded button shape, with rounder default container shapes.</summary>
    Round,

    /// <summary>A squared button shape, with more squared default container shapes.</summary>
    Square,
}

public delegate Widget ButtonLayerBuilder(
    BuildContext context,
    IReadOnlySet<WidgetState> states,
    Widget? child);

/// <summary>
/// Dart parity: `ButtonStyle`. Field order, `CopyWith`, `Merge`, `Lerp`, `==`/`GetHashCode` and
/// `DebugFillProperties` follow `material_ui/lib/src/button_style.dart` exactly.
/// </summary>
/// <param name="SizeVariant">
/// The Material 3 Expressive size variant: selects a component-defined token set (container size, padding, icon
/// size) for a button that uses <see cref="StyleVariant.Material3Expressive"/>. Use the individual size and
/// padding properties to override those tokens directly.
/// </param>
/// <param name="IconButtonWidth">
/// The Material 3 Expressive width variant of an <see cref="IconButton"/>: selects its default horizontal padding
/// and minimum width, not its height or icon size. Other buttons do not use it.
/// </param>
/// <param name="ShapeVariant">
/// The Material 3 Expressive shape variant: selects the round or the square token family. State-specific tokens,
/// such as the pressed shape, are still resolved by the component defaults. Use <paramref name="Shape"/> to
/// provide a specific border instead.
/// </param>
public sealed record ButtonStyle(
    IWidgetStateProperty<TextStyle?>? TextStyle = null,
    IWidgetStateProperty<Color?>? BackgroundColor = null,
    IWidgetStateProperty<Color?>? ForegroundColor = null,
    IWidgetStateProperty<Color?>? OverlayColor = null,
    IWidgetStateProperty<Color?>? ShadowColor = null,
    IWidgetStateProperty<Color?>? SurfaceTintColor = null,
    WidgetStateProperty<double?>? Elevation = null,
    WidgetStateProperty<EdgeInsetsGeometry?>? Padding = null,
    WidgetStateProperty<Size?>? MinimumSize = null,
    WidgetStateProperty<Size?>? FixedSize = null,
    WidgetStateProperty<Size?>? MaximumSize = null,
    IWidgetStateProperty<Color?>? IconColor = null,
    WidgetStateProperty<double?>? IconSize = null,
    IconAlignment? IconAlignment = null,
    WidgetStateProperty<BorderSide?>? Side = null,
    WidgetStateProperty<OutlinedBorder?>? Shape = null,
    IWidgetStateProperty<MouseCursor?>? MouseCursor = null,
    VisualDensity? VisualDensity = null,
    MaterialTapTargetSize? TapTargetSize = null,
    TimeSpan? AnimationDuration = null,
    bool? EnableFeedback = null,
    AlignmentGeometry? Alignment = null,
    InteractiveInkFeatureFactory? SplashFactory = null,
    ButtonLayerBuilder? BackgroundBuilder = null,
    ButtonLayerBuilder? ForegroundBuilder = null,
    ButtonSizeVariant? SizeVariant = null,
    IconButtonWidthVariant? IconButtonWidth = null,
    ButtonShapeVariant? ShapeVariant = null) : IDiagnosticable
{
    /// Dart's `ButtonStyle.copyWith`: a null argument keeps the current value, it never clears one.
    public ButtonStyle CopyWith(
        IWidgetStateProperty<TextStyle?>? textStyle = null,
        IWidgetStateProperty<Color?>? backgroundColor = null,
        IWidgetStateProperty<Color?>? foregroundColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        IWidgetStateProperty<Color?>? shadowColor = null,
        IWidgetStateProperty<Color?>? surfaceTintColor = null,
        WidgetStateProperty<double?>? elevation = null,
        WidgetStateProperty<EdgeInsetsGeometry?>? padding = null,
        WidgetStateProperty<Size?>? minimumSize = null,
        WidgetStateProperty<Size?>? fixedSize = null,
        WidgetStateProperty<Size?>? maximumSize = null,
        IWidgetStateProperty<Color?>? iconColor = null,
        WidgetStateProperty<double?>? iconSize = null,
        IconAlignment? iconAlignment = null,
        WidgetStateProperty<BorderSide?>? side = null,
        WidgetStateProperty<OutlinedBorder?>? shape = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TimeSpan? animationDuration = null,
        bool? enableFeedback = null,
        AlignmentGeometry? alignment = null,
        InteractiveInkFeatureFactory? splashFactory = null,
        ButtonLayerBuilder? backgroundBuilder = null,
        ButtonLayerBuilder? foregroundBuilder = null,
        ButtonSizeVariant? sizeVariant = null,
        IconButtonWidthVariant? iconButtonWidth = null,
        ButtonShapeVariant? shapeVariant = null)
    {
        return new ButtonStyle(
            TextStyle: textStyle ?? TextStyle,
            BackgroundColor: backgroundColor ?? BackgroundColor,
            ForegroundColor: foregroundColor ?? ForegroundColor,
            OverlayColor: overlayColor ?? OverlayColor,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            Elevation: elevation ?? Elevation,
            Padding: padding ?? Padding,
            MinimumSize: minimumSize ?? MinimumSize,
            FixedSize: fixedSize ?? FixedSize,
            MaximumSize: maximumSize ?? MaximumSize,
            IconColor: iconColor ?? IconColor,
            IconSize: iconSize ?? IconSize,
            IconAlignment: iconAlignment ?? IconAlignment,
            Side: side ?? Side,
            Shape: shape ?? Shape,
            MouseCursor: mouseCursor ?? MouseCursor,
            VisualDensity: visualDensity ?? VisualDensity,
            TapTargetSize: tapTargetSize ?? TapTargetSize,
            AnimationDuration: animationDuration ?? AnimationDuration,
            EnableFeedback: enableFeedback ?? EnableFeedback,
            Alignment: alignment ?? Alignment,
            SplashFactory: splashFactory ?? SplashFactory,
            BackgroundBuilder: backgroundBuilder ?? BackgroundBuilder,
            ForegroundBuilder: foregroundBuilder ?? ForegroundBuilder,
            SizeVariant: sizeVariant ?? SizeVariant,
            IconButtonWidth: iconButtonWidth ?? IconButtonWidth,
            ShapeVariant: shapeVariant ?? ShapeVariant);
    }

    /// Dart's `ButtonStyle.merge`: this style wins on every field, `style` only fills its nulls.
    /// A null argument returns this same instance, exactly as Dart does.
    public ButtonStyle Merge(ButtonStyle? style)
    {
        if (style is null)
        {
            return this;
        }

        return CopyWith(
            textStyle: TextStyle ?? style.TextStyle,
            backgroundColor: BackgroundColor ?? style.BackgroundColor,
            foregroundColor: ForegroundColor ?? style.ForegroundColor,
            overlayColor: OverlayColor ?? style.OverlayColor,
            shadowColor: ShadowColor ?? style.ShadowColor,
            surfaceTintColor: SurfaceTintColor ?? style.SurfaceTintColor,
            elevation: Elevation ?? style.Elevation,
            padding: Padding ?? style.Padding,
            minimumSize: MinimumSize ?? style.MinimumSize,
            fixedSize: FixedSize ?? style.FixedSize,
            maximumSize: MaximumSize ?? style.MaximumSize,
            iconColor: IconColor ?? style.IconColor,
            iconSize: IconSize ?? style.IconSize,
            iconAlignment: IconAlignment ?? style.IconAlignment,
            side: Side ?? style.Side,
            shape: Shape ?? style.Shape,
            mouseCursor: MouseCursor ?? style.MouseCursor,
            visualDensity: VisualDensity ?? style.VisualDensity,
            tapTargetSize: TapTargetSize ?? style.TapTargetSize,
            animationDuration: AnimationDuration ?? style.AnimationDuration,
            enableFeedback: EnableFeedback ?? style.EnableFeedback,
            alignment: Alignment ?? style.Alignment,
            splashFactory: SplashFactory ?? style.SplashFactory,
            backgroundBuilder: BackgroundBuilder ?? style.BackgroundBuilder,
            foregroundBuilder: ForegroundBuilder ?? style.ForegroundBuilder,
            sizeVariant: SizeVariant ?? style.SizeVariant,
            iconButtonWidth: IconButtonWidth ?? style.IconButtonWidth,
            shapeVariant: ShapeVariant ?? style.ShapeVariant);
    }

    /// Dart's `ButtonStyle.lerp`. `t` is not clamped, and `identical(a, b)` returns `a` — including
    /// the null/null case, which is how `lerp(null, null, t)` yields null.
    public static ButtonStyle? Lerp(ButtonStyle? a, ButtonStyle? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new ButtonStyle(
            TextStyle: WidgetStateProperty<TextStyle?>.Lerp(
                a?.TextStyle,
                b?.TextStyle,
                t,
                MaterialThemeLerp.TextStyle),
            BackgroundColor: LerpColor(a?.BackgroundColor, b?.BackgroundColor, t),
            ForegroundColor: LerpColor(a?.ForegroundColor, b?.ForegroundColor, t),
            OverlayColor: LerpColor(a?.OverlayColor, b?.OverlayColor, t),
            ShadowColor: LerpColor(a?.ShadowColor, b?.ShadowColor, t),
            SurfaceTintColor: LerpColor(a?.SurfaceTintColor, b?.SurfaceTintColor, t),
            Elevation: LerpDouble(a?.Elevation, b?.Elevation, t),
            Padding: WidgetStateProperty<EdgeInsetsGeometry?>.Lerp(
                a?.Padding,
                b?.Padding,
                t,
                MaterialThemeLerp.EdgeInsets),
            MinimumSize: LerpSize(a?.MinimumSize, b?.MinimumSize, t),
            FixedSize: LerpSize(a?.FixedSize, b?.FixedSize, t),
            MaximumSize: LerpSize(a?.MaximumSize, b?.MaximumSize, t),
            IconColor: LerpColor(a?.IconColor, b?.IconColor, t),
            IconSize: LerpDouble(a?.IconSize, b?.IconSize, t),
            IconAlignment: t < 0.5 ? a?.IconAlignment : b?.IconAlignment,
            Side: WidgetStateBorderSideLerp.Lerp(a?.Side, b?.Side, t),
            Shape: WidgetStateProperty<OutlinedBorder?>.Lerp(
                a?.Shape,
                b?.Shape,
                t,
                OutlinedBorder.Lerp),
            MouseCursor: t < 0.5 ? a?.MouseCursor : b?.MouseCursor,
            VisualDensity: t < 0.5 ? a?.VisualDensity : b?.VisualDensity,
            TapTargetSize: t < 0.5 ? a?.TapTargetSize : b?.TapTargetSize,
            AnimationDuration: t < 0.5 ? a?.AnimationDuration : b?.AnimationDuration,
            EnableFeedback: t < 0.5 ? a?.EnableFeedback : b?.EnableFeedback,
            Alignment: AlignmentGeometry.Lerp(a?.Alignment, b?.Alignment, t),
            SplashFactory: t < 0.5 ? a?.SplashFactory : b?.SplashFactory,
            BackgroundBuilder: t < 0.5 ? a?.BackgroundBuilder : b?.BackgroundBuilder,
            ForegroundBuilder: t < 0.5 ? a?.ForegroundBuilder : b?.ForegroundBuilder,
            SizeVariant: t < 0.5 ? a?.SizeVariant : b?.SizeVariant,
            IconButtonWidth: t < 0.5 ? a?.IconButtonWidth : b?.IconButtonWidth,
            ShapeVariant: t < 0.5 ? a?.ShapeVariant : b?.ShapeVariant);
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString()
    {
        IDiagnosticable self = this;
        return Constants.KDebugMode
            ? self.ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, DiagnosticLevel.Info)
            : self.ToStringShort();
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        object nullDefault = DiagnosticsDefaults.NullValue;
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "textStyle",
            TextStyle,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "backgroundColor",
            BackgroundColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "foregroundColor",
            ForegroundColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "overlayColor",
            OverlayColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "shadowColor",
            ShadowColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "surfaceTintColor",
            SurfaceTintColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<double?>?>(
            "elevation",
            Elevation,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<EdgeInsetsGeometry?>?>(
            "padding",
            Padding,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<Size?>?>(
            "minimumSize",
            MinimumSize,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<Size?>?>(
            "fixedSize",
            FixedSize,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<Size?>?>(
            "maximumSize",
            MaximumSize,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "iconColor",
            IconColor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<double?>?>(
            "iconSize",
            IconSize,
            defaultValue: nullDefault));
        properties.Add(new EnumProperty<IconAlignment>(
            "iconAlignment",
            IconAlignment,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<BorderSide?>?>(
            "side",
            Side,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<OutlinedBorder?>?>(
            "shape",
            Shape,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "mouseCursor",
            MouseCursor,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<VisualDensity?>(
            "visualDensity",
            VisualDensity,
            defaultValue: nullDefault));
        properties.Add(new EnumProperty<MaterialTapTargetSize>(
            "tapTargetSize",
            TapTargetSize,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TimeSpan?>(
            "animationDuration",
            AnimationDuration,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableFeedback",
            EnableFeedback,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry?>(
            "alignment",
            Alignment,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ButtonLayerBuilder?>(
            "backgroundBuilder",
            BackgroundBuilder,
            defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ButtonLayerBuilder?>(
            "foregroundBuilder",
            ForegroundBuilder,
            defaultValue: nullDefault));
        properties.Add(new EnumProperty<ButtonSizeVariant>(
            "sizeVariant",
            SizeVariant,
            defaultValue: nullDefault));
        properties.Add(new EnumProperty<IconButtonWidthVariant>(
            "iconButtonWidth",
            IconButtonWidth,
            defaultValue: nullDefault));
        properties.Add(new EnumProperty<ButtonShapeVariant>(
            "shapeVariant",
            ShapeVariant,
            defaultValue: nullDefault));
    }

    internal Color? ResolveForegroundColor(IReadOnlySet<WidgetState> states) => ForegroundColor?.Resolve(states);

    internal Color? ResolveBackgroundColor(IReadOnlySet<WidgetState> states) => BackgroundColor?.Resolve(states);

    internal Color? ResolveOverlayColor(IReadOnlySet<WidgetState> states) => OverlayColor?.Resolve(states);

    internal Color? ResolveShadowColor(IReadOnlySet<WidgetState> states) => ShadowColor?.Resolve(states);

    internal Color? ResolveSurfaceTintColor(IReadOnlySet<WidgetState> states) => SurfaceTintColor?.Resolve(states);

    internal double? ResolveElevation(IReadOnlySet<WidgetState> states) => Elevation?.Resolve(states);

    internal Color? ResolveIconColor(IReadOnlySet<WidgetState> states) => IconColor?.Resolve(states);

    internal double? ResolveIconSize(IReadOnlySet<WidgetState> states) => IconSize?.Resolve(states);

    internal BorderSide? ResolveSide(IReadOnlySet<WidgetState> states) => Side?.Resolve(states);

    internal EdgeInsetsGeometry? ResolvePadding(IReadOnlySet<WidgetState> states) => Padding?.Resolve(states);

    internal OutlinedBorder? ResolveShape(IReadOnlySet<WidgetState> states) => Shape?.Resolve(states);

    internal Size? ResolveMinimumSize(IReadOnlySet<WidgetState> states) => MinimumSize?.Resolve(states);

    internal Size? ResolveFixedSize(IReadOnlySet<WidgetState> states) => FixedSize?.Resolve(states);

    internal Size? ResolveMaximumSize(IReadOnlySet<WidgetState> states) => MaximumSize?.Resolve(states);

    internal MaterialTapTargetSize? ResolveTapTargetSize() => TapTargetSize;

    internal IconAlignment? ResolveIconAlignment() => IconAlignment;

    internal TextStyle? ResolveTextStyle(IReadOnlySet<WidgetState> states) => TextStyle?.Resolve(states);

    internal MouseCursor? ResolveMouseCursor(IReadOnlySet<WidgetState> states) => MouseCursor?.Resolve(states);

    private static WidgetStateProperty<Color?>? LerpColor(
        IWidgetStateProperty<Color?>? a,
        IWidgetStateProperty<Color?>? b,
        double t)
    {
        return WidgetStateProperty<Color?>.Lerp(a, b, t, MaterialThemeLerp.Color);
    }

    private static WidgetStateProperty<double?>? LerpDouble(
        WidgetStateProperty<double?>? a,
        WidgetStateProperty<double?>? b,
        double t)
    {
        return WidgetStateProperty<double?>.Lerp(a, b, t, MaterialThemeLerp.Double);
    }

    private static WidgetStateProperty<Size?>? LerpSize(
        WidgetStateProperty<Size?>? a,
        WidgetStateProperty<Size?>? b,
        double t)
    {
        return WidgetStateProperty<Size?>.Lerp(a, b, t, MaterialThemeLerp.Size);
    }
}

/// <summary>
/// Dart parity: `WidgetStateBorderSide.lerp` and its private `_LerpSides` resolver
/// (`flutter/packages/flutter/lib/src/widgets/widget_state.dart`). A side that resolves to null on
/// one end is synthesized as a zero-width, zero-alpha side of the other end's color, so a border
/// fades in or out instead of snapping.
/// </summary>
internal static class WidgetStateBorderSideLerp
{
    public static WidgetStateProperty<BorderSide?>? Lerp(
        WidgetStateProperty<BorderSide?>? a,
        WidgetStateProperty<BorderSide?>? b,
        double t)
    {
        if (a is null && b is null)
        {
            return null;
        }

        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return WidgetStateProperty<BorderSide?>.ResolveWith(states =>
        {
            BorderSide? resolvedA = a?.Resolve(states);
            BorderSide? resolvedB = b?.Resolve(states);
            if (!resolvedA.HasValue && !resolvedB.HasValue)
            {
                return null;
            }

            if (!resolvedA.HasValue)
            {
                return BorderSide.Lerp(Faded(resolvedB!.Value), resolvedB.Value, t);
            }

            if (!resolvedB.HasValue)
            {
                return BorderSide.Lerp(resolvedA.Value, Faded(resolvedA.Value), t);
            }

            return BorderSide.Lerp(resolvedA.Value, resolvedB.Value, t);
        });
    }

    private static BorderSide Faded(BorderSide side)
    {
        Color color = side.Color;
        return new BorderSide(Color.FromARGB(0, color.Red, color.Green, color.Blue), 0.0);
    }
}
