using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/navigation_drawer_theme.dart

public sealed record NavigationDrawerThemeData(
    double? TileHeight = null,
    Color? BackgroundColor = null,
    double? Elevation = null,
    Color? ShadowColor = null,
    Color? SurfaceTintColor = null,
    Color? IndicatorColor = null,
    ShapeBorder? IndicatorShape = null,
    Size? IndicatorSize = null,
    IWidgetStateProperty<TextStyle?>? LabelTextStyle = null,
    WidgetStateProperty<IconThemeData?>? IconTheme = null) : IDiagnosticable
{
    public NavigationDrawerThemeData CopyWith(
        double? tileHeight = null,
        Color? backgroundColor = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        Size? indicatorSize = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        WidgetStateProperty<IconThemeData?>? iconTheme = null)
    {
        return new NavigationDrawerThemeData(
            TileHeight: tileHeight ?? TileHeight,
            BackgroundColor: backgroundColor ?? BackgroundColor,
            Elevation: elevation ?? Elevation,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            IndicatorColor: indicatorColor ?? IndicatorColor,
            IndicatorShape: indicatorShape ?? IndicatorShape,
            IndicatorSize: indicatorSize ?? IndicatorSize,
            LabelTextStyle: labelTextStyle ?? LabelTextStyle,
            IconTheme: iconTheme ?? IconTheme);
    }

    public static NavigationDrawerThemeData? Lerp(
        NavigationDrawerThemeData? a,
        NavigationDrawerThemeData? b,
        double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new NavigationDrawerThemeData(
            TileHeight: MaterialThemeLerp.Double(a?.TileHeight, b?.TileHeight, clampedT),
            BackgroundColor: MaterialThemeLerp.Color(
                a?.BackgroundColor,
                b?.BackgroundColor,
                clampedT),
            Elevation: MaterialThemeLerp.Double(a?.Elevation, b?.Elevation, clampedT),
            ShadowColor: MaterialThemeLerp.Color(a?.ShadowColor, b?.ShadowColor, clampedT),
            SurfaceTintColor: MaterialThemeLerp.Color(
                a?.SurfaceTintColor,
                b?.SurfaceTintColor,
                clampedT),
            IndicatorColor: MaterialThemeLerp.Color(
                a?.IndicatorColor,
                b?.IndicatorColor,
                clampedT),
            IndicatorShape: MaterialThemeLerp.Shape(
                a?.IndicatorShape,
                b?.IndicatorShape,
                clampedT),
            // Flutter currently lerps indicatorSize from the first value to itself.
            IndicatorSize: MaterialThemeLerp.Size(a?.IndicatorSize, a?.IndicatorSize, clampedT),
            LabelTextStyle: MaterialThemeLerp.StateProperty(
                a?.LabelTextStyle,
                b?.LabelTextStyle,
                clampedT,
                MaterialThemeLerp.TextStyle),
            IconTheme: MaterialThemeLerp.StateProperty(
                a?.IconTheme,
                b?.IconTheme,
                clampedT,
                MaterialThemeLerp.IconTheme));
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DoubleProperty("tileHeight", TileHeight, defaultValue: DiagnosticsDefaults.NullValue));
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
        properties.Add(new DiagnosticsProperty<Size?>(
            "indicatorSize", IndicatorSize, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "labelTextStyle", LabelTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<IconThemeData?>?>(
            "iconTheme", IconTheme, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class NavigationDrawerTheme : InheritedTheme
{
    public NavigationDrawerTheme(
        NavigationDrawerThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public NavigationDrawerThemeData Data { get; }
    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new NavigationDrawerTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((NavigationDrawerTheme)oldWidget).Data, Data);
    }

    public static NavigationDrawerThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<NavigationDrawerTheme>()?.Data
               ?? Theme.Of(context).NavigationDrawerTheme;
    }
}
