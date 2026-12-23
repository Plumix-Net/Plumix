using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/navigation_bar_theme.dart

public sealed record NavigationBarThemeData(
    double? Height = null,
    Color? BackgroundColor = null,
    double? Elevation = null,
    Color? ShadowColor = null,
    Color? SurfaceTintColor = null,
    Color? IndicatorColor = null,
    ShapeBorder? IndicatorShape = null,
    IWidgetStateProperty<TextStyle?>? LabelTextStyle = null,
    WidgetStateProperty<IconThemeData?>? IconTheme = null,
    NavigationDestinationLabelBehavior? LabelBehavior = null,
    IWidgetStateProperty<Color?>? OverlayColor = null,
    EdgeInsetsGeometry? LabelPadding = null) : IDiagnosticable
{
    public NavigationBarThemeData CopyWith(
        double? height = null,
        Color? backgroundColor = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        WidgetStateProperty<IconThemeData?>? iconTheme = null,
        NavigationDestinationLabelBehavior? labelBehavior = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        EdgeInsetsGeometry? labelPadding = null)
    {
        return new NavigationBarThemeData(
            Height: height ?? Height,
            BackgroundColor: backgroundColor ?? BackgroundColor,
            Elevation: elevation ?? Elevation,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            IndicatorColor: indicatorColor ?? IndicatorColor,
            IndicatorShape: indicatorShape ?? IndicatorShape,
            LabelTextStyle: labelTextStyle ?? LabelTextStyle,
            IconTheme: iconTheme ?? IconTheme,
            LabelBehavior: labelBehavior ?? LabelBehavior,
            OverlayColor: overlayColor ?? OverlayColor,
            LabelPadding: labelPadding ?? LabelPadding);
    }

    public static NavigationBarThemeData? Lerp(
        NavigationBarThemeData? a,
        NavigationBarThemeData? b,
        double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new NavigationBarThemeData(
            Height: MaterialThemeLerp.Double(a?.Height, b?.Height, clampedT),
            BackgroundColor: MaterialThemeLerp.Color(a?.BackgroundColor, b?.BackgroundColor, clampedT),
            Elevation: MaterialThemeLerp.Double(a?.Elevation, b?.Elevation, clampedT),
            ShadowColor: MaterialThemeLerp.Color(a?.ShadowColor, b?.ShadowColor, clampedT),
            SurfaceTintColor: MaterialThemeLerp.Color(
                a?.SurfaceTintColor,
                b?.SurfaceTintColor,
                clampedT),
            IndicatorColor: MaterialThemeLerp.Color(a?.IndicatorColor, b?.IndicatorColor, clampedT),
            IndicatorShape: MaterialThemeLerp.Shape(a?.IndicatorShape, b?.IndicatorShape, clampedT),
            LabelTextStyle: MaterialThemeLerp.StateProperty(
                a?.LabelTextStyle,
                b?.LabelTextStyle,
                clampedT,
                MaterialThemeLerp.TextStyle),
            IconTheme: MaterialThemeLerp.StateProperty(
                a?.IconTheme,
                b?.IconTheme,
                clampedT,
                MaterialThemeLerp.IconTheme),
            LabelBehavior: clampedT < 0.5 ? a?.LabelBehavior : b?.LabelBehavior,
            OverlayColor: MaterialThemeLerp.ColorStateProperty(
                a?.OverlayColor,
                b?.OverlayColor,
                clampedT),
            LabelPadding: MaterialThemeLerp.EdgeInsets(a?.LabelPadding, b?.LabelPadding, clampedT));
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "indicatorColor", IndicatorColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "indicatorShape", IndicatorShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "labelTextStyle", LabelTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<IconThemeData?>?>(
            "iconTheme", IconTheme, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<NavigationDestinationLabelBehavior?>(
            "labelBehavior", LabelBehavior, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "overlayColor", OverlayColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "labelPadding", LabelPadding, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class NavigationBarTheme : InheritedTheme
{
    public NavigationBarTheme(NavigationBarThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public NavigationBarThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new NavigationBarTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((NavigationBarTheme)oldWidget).Data, Data);
    }

    public static NavigationBarThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<NavigationBarTheme>()?.Data
               ?? Theme.Of(context).NavigationBarTheme;
    }
}
