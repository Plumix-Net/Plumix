using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/bottom_app_bar_theme.dart

public sealed record BottomAppBarThemeData(
    Color? Color = null,
    double? Elevation = null,
    NotchedShape? Shape = null,
    double? Height = null,
    Color? SurfaceTintColor = null,
    Color? ShadowColor = null,
    EdgeInsetsGeometry? Padding = null) : IDiagnosticable
{
    public BottomAppBarThemeData CopyWith(
        Color? color = null,
        double? elevation = null,
        NotchedShape? shape = null,
        double? height = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        EdgeInsetsGeometry? padding = null)
    {
        return new BottomAppBarThemeData(
            Color: color ?? Color,
            Elevation: elevation ?? Elevation,
            Shape: shape ?? Shape,
            Height: height ?? Height,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            ShadowColor: shadowColor ?? ShadowColor,
            Padding: padding ?? Padding);
    }

    public static BottomAppBarThemeData? Lerp(BottomAppBarThemeData? a, BottomAppBarThemeData? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new BottomAppBarThemeData(
            Color: MaterialThemeLerp.Color(a?.Color, b?.Color, clampedT),
            Elevation: MaterialThemeLerp.Double(a?.Elevation, b?.Elevation, clampedT),
            Shape: clampedT < 0.5 ? a?.Shape : b?.Shape,
            Height: MaterialThemeLerp.Double(a?.Height, b?.Height, clampedT),
            SurfaceTintColor: MaterialThemeLerp.Color(
                a?.SurfaceTintColor,
                b?.SurfaceTintColor,
                clampedT),
            ShadowColor: MaterialThemeLerp.Color(a?.ShadowColor, b?.ShadowColor, clampedT),
            Padding: MaterialThemeLerp.EdgeInsets(a?.Padding, b?.Padding, clampedT));
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<NotchedShape?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class BottomAppBarTheme : InheritedTheme
{
    public BottomAppBarTheme(
        BottomAppBarThemeData? data = null,
        Widget? child = null,
        Color? color = null,
        double? elevation = null,
        NotchedShape? shape = null,
        double? height = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        EdgeInsetsGeometry? padding = null,
        Key? key = null) : base(child ?? SizedBox.Shrink(), key)
    {
        if (data is not null
            && (color is not null
                || elevation is not null
                || shape is not null
                || height is not null
                || surfaceTintColor is not null
                || shadowColor is not null
                || padding is not null))
        {
            throw new ArgumentException(
                "data cannot be combined with individual BottomAppBarTheme properties.",
                nameof(data));
        }

        Data = data ?? new BottomAppBarThemeData(
            Color: color,
            Elevation: elevation,
            Shape: shape,
            Height: height,
            SurfaceTintColor: surfaceTintColor,
            ShadowColor: shadowColor,
            Padding: padding);
    }

    public BottomAppBarThemeData Data { get; }

    public Color? Color => Data.Color;

    public double? Elevation => Data.Elevation;

    public NotchedShape? Shape => Data.Shape;

    public double? Height => Data.Height;

    public Color? SurfaceTintColor => Data.SurfaceTintColor;

    public Color? ShadowColor => Data.ShadowColor;

    public EdgeInsetsGeometry? Padding => Data.Padding;

    /// <summary>Creates a copy of this theme with the given values replaced. The copy has no child.</summary>
    public BottomAppBarTheme CopyWith(
        Color? color = null,
        double? elevation = null,
        NotchedShape? shape = null,
        double? height = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        EdgeInsetsGeometry? padding = null)
    {
        return new BottomAppBarTheme(
            data: Data.CopyWith(color, elevation, shape, height,
                surfaceTintColor, shadowColor, padding));
    }

    /// <summary>Linearly interpolates between two bottom app bar themes. The result has no child.</summary>
    public static BottomAppBarTheme Lerp(BottomAppBarTheme? a, BottomAppBarTheme? b, double t)
    {
        return ReferenceEquals(a, b) && a is not null
            ? a
            : new BottomAppBarTheme(data: BottomAppBarThemeData.Lerp(a?.Data, b?.Data, t));
    }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new BottomAppBarTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(((BottomAppBarTheme)oldWidget).Data, Data);

    public static BottomAppBarThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<BottomAppBarTheme>()?.Data ?? Theme.Of(context).BottomAppBarTheme;
}
