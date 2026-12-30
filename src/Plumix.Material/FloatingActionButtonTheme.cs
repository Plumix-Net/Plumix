using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;
using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/floating_action_button_theme.dart

public sealed record FloatingActionButtonThemeData(
    Color? ForegroundColor = null,
    Color? BackgroundColor = null,
    Color? FocusColor = null,
    Color? HoverColor = null,
    Color? SplashColor = null,
    double? Elevation = null,
    double? FocusElevation = null,
    double? HoverElevation = null,
    double? DisabledElevation = null,
    double? HighlightElevation = null,
    ShapeBorder? Shape = null,
    bool? EnableFeedback = null,
    double? IconSize = null,
    BoxConstraints? SizeConstraints = null,
    BoxConstraints? SmallSizeConstraints = null,
    BoxConstraints? LargeSizeConstraints = null,
    BoxConstraints? ExtendedSizeConstraints = null,
    double? ExtendedIconLabelSpacing = null,
    EdgeInsetsGeometry? ExtendedPadding = null,
    TextStyle? ExtendedTextStyle = null,
    IWidgetStateProperty<MouseCursor?>? MouseCursor = null,
    StyleVariant? Variant = null) : IDiagnosticable
{
    /// <summary>
    /// The shape to be used for the floating action button's <see cref="Material"/>. In Material 3 Expressive, this
    /// must be an <see cref="OutlinedBorder"/>.
    /// </summary>
    public ShapeBorder? Shape { get; init; } = Shape;

    /// <summary>The style variant of Material Design used by <see cref="FloatingActionButton"/>.</summary>
    /// <remarks>
    /// Set this to <see cref="StyleVariant.Material3Expressive"/> to opt floating action buttons into the Material 3
    /// Expressive style. This has no effect when <see cref="ThemeData.UseMaterial3"/> is false. If null, the variant
    /// is inherited from the closest enclosing <see cref="FloatingActionButtonTheme"/> that specifies one, then from
    /// <see cref="ThemeData.FloatingActionButtonTheme"/>, and defaults to <see cref="StyleVariant.Material3"/>. An
    /// enclosing <see cref="FloatingActionButtonTheme"/> takes precedence over
    /// <see cref="ThemeData.FloatingActionButtonTheme"/>, even when a closer <see cref="Theme"/> specifies a different
    /// variant. See <see cref="FloatingActionButtonTheme.VariantOf"/>.
    /// </remarks>
    public StyleVariant? Variant { get; init; } = Variant;

    public FloatingActionButtonThemeData CopyWith(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        double? elevation = null,
        double? focusElevation = null,
        double? hoverElevation = null,
        double? disabledElevation = null,
        double? highlightElevation = null,
        ShapeBorder? shape = null,
        bool? enableFeedback = null,
        double? iconSize = null,
        BoxConstraints? sizeConstraints = null,
        BoxConstraints? smallSizeConstraints = null,
        BoxConstraints? largeSizeConstraints = null,
        BoxConstraints? extendedSizeConstraints = null,
        double? extendedIconLabelSpacing = null,
        EdgeInsetsGeometry? extendedPadding = null,
        TextStyle? extendedTextStyle = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        StyleVariant? variant = null)
    {
        return new FloatingActionButtonThemeData(
            ForegroundColor: foregroundColor ?? ForegroundColor,
            BackgroundColor: backgroundColor ?? BackgroundColor,
            FocusColor: focusColor ?? FocusColor,
            HoverColor: hoverColor ?? HoverColor,
            SplashColor: splashColor ?? SplashColor,
            Elevation: elevation ?? Elevation,
            FocusElevation: focusElevation ?? FocusElevation,
            HoverElevation: hoverElevation ?? HoverElevation,
            DisabledElevation: disabledElevation ?? DisabledElevation,
            HighlightElevation: highlightElevation ?? HighlightElevation,
            Shape: shape ?? Shape,
            EnableFeedback: enableFeedback ?? EnableFeedback,
            IconSize: iconSize ?? IconSize,
            SizeConstraints: sizeConstraints ?? SizeConstraints,
            SmallSizeConstraints: smallSizeConstraints ?? SmallSizeConstraints,
            LargeSizeConstraints: largeSizeConstraints ?? LargeSizeConstraints,
            ExtendedSizeConstraints: extendedSizeConstraints ?? ExtendedSizeConstraints,
            ExtendedIconLabelSpacing: extendedIconLabelSpacing ?? ExtendedIconLabelSpacing,
            ExtendedPadding: extendedPadding ?? ExtendedPadding,
            ExtendedTextStyle: extendedTextStyle ?? ExtendedTextStyle,
            MouseCursor: mouseCursor ?? MouseCursor,
            Variant: variant ?? Variant);
    }

    public static FloatingActionButtonThemeData? Lerp(
        FloatingActionButtonThemeData? a,
        FloatingActionButtonThemeData? b,
        double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new FloatingActionButtonThemeData(
            ForegroundColor: MaterialThemeLerp.Color(a?.ForegroundColor, b?.ForegroundColor, clampedT),
            BackgroundColor: MaterialThemeLerp.Color(a?.BackgroundColor, b?.BackgroundColor, clampedT),
            FocusColor: MaterialThemeLerp.Color(a?.FocusColor, b?.FocusColor, clampedT),
            HoverColor: MaterialThemeLerp.Color(a?.HoverColor, b?.HoverColor, clampedT),
            SplashColor: MaterialThemeLerp.Color(a?.SplashColor, b?.SplashColor, clampedT),
            Elevation: MaterialThemeLerp.Double(a?.Elevation, b?.Elevation, clampedT),
            FocusElevation: MaterialThemeLerp.Double(a?.FocusElevation, b?.FocusElevation, clampedT),
            HoverElevation: MaterialThemeLerp.Double(a?.HoverElevation, b?.HoverElevation, clampedT),
            DisabledElevation: MaterialThemeLerp.Double(a?.DisabledElevation, b?.DisabledElevation, clampedT),
            HighlightElevation: MaterialThemeLerp.Double(a?.HighlightElevation, b?.HighlightElevation, clampedT),
            Shape: MaterialThemeLerp.Shape(a?.Shape, b?.Shape, clampedT),
            EnableFeedback: clampedT < 0.5 ? a?.EnableFeedback : b?.EnableFeedback,
            IconSize: MaterialThemeLerp.Double(a?.IconSize, b?.IconSize, clampedT),
            SizeConstraints: MaterialThemeLerp.BoxConstraints(
                a?.SizeConstraints,
                b?.SizeConstraints,
                clampedT),
            SmallSizeConstraints: MaterialThemeLerp.BoxConstraints(
                a?.SmallSizeConstraints,
                b?.SmallSizeConstraints,
                clampedT),
            LargeSizeConstraints: MaterialThemeLerp.BoxConstraints(
                a?.LargeSizeConstraints,
                b?.LargeSizeConstraints,
                clampedT),
            ExtendedSizeConstraints: MaterialThemeLerp.BoxConstraints(
                a?.ExtendedSizeConstraints,
                b?.ExtendedSizeConstraints,
                clampedT),
            ExtendedIconLabelSpacing: MaterialThemeLerp.Double(
                a?.ExtendedIconLabelSpacing,
                b?.ExtendedIconLabelSpacing,
                clampedT),
            ExtendedPadding: MaterialThemeLerp.EdgeInsets(
                a?.ExtendedPadding,
                b?.ExtendedPadding,
                clampedT),
            ExtendedTextStyle: MaterialThemeLerp.TextStyle(
                a?.ExtendedTextStyle,
                b?.ExtendedTextStyle,
                clampedT),
            MouseCursor: clampedT < 0.5 ? a?.MouseCursor : b?.MouseCursor,
            Variant: clampedT < 0.5 ? a?.Variant : b?.Variant);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "foregroundColor", ForegroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("focusColor", FocusColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("hoverColor", HoverColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("splashColor", SplashColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "focusElevation", FocusElevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "hoverElevation", HoverElevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "disabledElevation", DisabledElevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "highlightElevation", HighlightElevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableFeedback", EnableFeedback, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("iconSize", IconSize, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "sizeConstraints", SizeConstraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "smallSizeConstraints", SmallSizeConstraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "largeSizeConstraints", LargeSizeConstraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "extendedSizeConstraints", ExtendedSizeConstraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "extendedIconLabelSpacing", ExtendedIconLabelSpacing, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "extendedPadding", ExtendedPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "extendedTextStyle", ExtendedTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "mouseCursor", MouseCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<StyleVariant>(
            "variant", Variant, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class FloatingActionButtonTheme : InheritedTheme
{
    public FloatingActionButtonTheme(
        FloatingActionButtonThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public FloatingActionButtonThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new FloatingActionButtonTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((FloatingActionButtonTheme)oldWidget).Data, Data);
    }

    /// <summary>
    /// The data from the closest enclosing <see cref="FloatingActionButtonTheme"/>, or
    /// <see cref="ThemeData.FloatingActionButtonTheme"/> if there is none.
    /// </summary>
    /// <remarks>
    /// The returned <see cref="FloatingActionButtonThemeData.Variant"/> is the value specified by that theme, which can
    /// be null even when an ancestor specifies a variant. Use <see cref="VariantOf"/> to get the variant that applies.
    /// </remarks>
    public static FloatingActionButtonThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<FloatingActionButtonTheme>()?.Data
               ?? Theme.Of(context).FloatingActionButtonTheme;
    }

    /// <summary>
    /// Returns the <see cref="StyleVariant"/> that <see cref="FloatingActionButton"/>s use at the given
    /// <paramref name="context"/>.
    /// </summary>
    /// <remarks>
    /// The closest enclosing <see cref="FloatingActionButtonTheme"/> whose
    /// <see cref="FloatingActionButtonThemeData.Variant"/> is non-null determines the variant. If there is none, the
    /// variant of <see cref="ThemeData.FloatingActionButtonTheme"/> is used, then
    /// <see cref="StyleVariant.Material3"/>.
    /// </remarks>
    public static StyleVariant VariantOf(BuildContext context)
    {
        return StyleVariantLookup.Resolve<FloatingActionButtonTheme>(
            context,
            inheritedComponentVariant: static theme => theme.Data.Variant,
            themeDataComponentVariant: static theme => theme.FloatingActionButtonTheme.Variant);
    }
}
