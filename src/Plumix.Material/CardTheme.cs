using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/card_theme.dart

public sealed record CardThemeData : IDiagnosticable
{
    public CardThemeData(
        Clip? ClipBehavior = null,
        Color? Color = null,
        Color? ShadowColor = null,
        Color? SurfaceTintColor = null,
        double? Elevation = null,
        EdgeInsetsGeometry? Margin = null,
        ShapeBorder? Shape = null)
    {
        if (Elevation.HasValue
            && (double.IsNaN(Elevation.Value)
                || double.IsInfinity(Elevation.Value)
                || Elevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(Elevation),
                "Card theme elevation must be non-negative and finite.");
        }

        this.ClipBehavior = ClipBehavior;
        this.Color = Color;
        this.ShadowColor = ShadowColor;
        this.SurfaceTintColor = SurfaceTintColor;
        this.Elevation = Elevation;
        this.Margin = Margin;
        this.Shape = Shape;
    }

    public Clip? ClipBehavior { get; init; }

    public Color? Color { get; init; }

    public Color? ShadowColor { get; init; }

    public Color? SurfaceTintColor { get; init; }

    public double? Elevation { get; init; }

    public EdgeInsetsGeometry? Margin { get; init; }

    public ShapeBorder? Shape { get; init; }

    public CardThemeData CopyWith(
        Clip? clipBehavior = null,
        Color? color = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        double? elevation = null,
        EdgeInsetsGeometry? margin = null,
        ShapeBorder? shape = null)
    {
        return new CardThemeData(
            ClipBehavior: clipBehavior ?? ClipBehavior,
            Color: color ?? Color,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            Elevation: elevation ?? Elevation,
            Margin: margin ?? Margin,
            Shape: shape ?? Shape);
    }

    public static CardThemeData Lerp(CardThemeData? a, CardThemeData? b, double t)
    {
        if (ReferenceEquals(a, b) && a is not null)
        {
            return a;
        }

        double clampedT = Math.Clamp(t, 0.0, 1.0);
        return new CardThemeData(
            ClipBehavior: clampedT < 0.5 ? a?.ClipBehavior : b?.ClipBehavior,
            Color: MaterialThemeLerp.Color(a?.Color, b?.Color, clampedT),
            ShadowColor: MaterialThemeLerp.Color(a?.ShadowColor, b?.ShadowColor, clampedT),
            SurfaceTintColor: MaterialThemeLerp.Color(
                a?.SurfaceTintColor,
                b?.SurfaceTintColor,
                clampedT),
            Elevation: MaterialThemeLerp.Double(a?.Elevation, b?.Elevation, clampedT),
            Margin: MaterialThemeLerp.EdgeInsets(a?.Margin, b?.Margin, clampedT),
            Shape: MaterialThemeLerp.Shape(a?.Shape, b?.Shape, clampedT));
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<Clip?>(
            "clipBehavior", ClipBehavior, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<double?>(
            "elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "margin", Margin, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
    }
}

public sealed class CardTheme : InheritedWidget
{
    public CardTheme(
        Widget? child = null,
        Clip? clipBehavior = null,
        Color? color = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        double? elevation = null,
        EdgeInsetsGeometry? margin = null,
        ShapeBorder? shape = null,
        CardThemeData? data = null,
        Key? key = null) : base(child ?? new SizedBox(), key)
    {
        bool hasLegacyProperties = clipBehavior.HasValue
                                   || color != null
                                   || surfaceTintColor != null
                                   || shadowColor != null
                                   || elevation.HasValue
                                   || margin.HasValue
                                   || shape is not null;
        if (data is not null && hasLegacyProperties)
        {
            throw new ArgumentException(
                "data cannot be combined with individual CardTheme properties.",
                nameof(data));
        }

        Data = data ?? new CardThemeData(
            ClipBehavior: clipBehavior,
            Color: color,
            ShadowColor: shadowColor,
            SurfaceTintColor: surfaceTintColor,
            Elevation: elevation,
            Margin: margin,
            Shape: shape);
    }

    public CardTheme(
        CardThemeData themeData,
        Widget content,
        Key? key = null) : this(
        child: content,
        data: themeData,
        key: key)
    {
    }

    public CardThemeData Data { get; }

    public Clip? ClipBehavior => Data.ClipBehavior;

    public Color? Color => Data.Color;

    public Color? ShadowColor => Data.ShadowColor;

    public Color? SurfaceTintColor => Data.SurfaceTintColor;

    public double? Elevation => Data.Elevation;

    public EdgeInsetsGeometry? Margin => Data.Margin;

    public ShapeBorder? Shape => Data.Shape;

    public CardTheme CopyWith(
        Clip? clipBehavior = null,
        Color? color = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        double? elevation = null,
        EdgeInsetsGeometry? margin = null,
        ShapeBorder? shape = null)
    {
        return new CardTheme(
            clipBehavior: clipBehavior ?? ClipBehavior,
            color: color ?? Color,
            shadowColor: shadowColor ?? ShadowColor,
            surfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            elevation: elevation ?? Elevation,
            margin: margin ?? Margin,
            shape: shape ?? Shape);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((CardTheme)oldWidget).Data, Data);
    }

    public static CardThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<CardTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).CardTheme;
    }

    public static CardTheme Lerp(CardTheme? a, CardTheme? b, double t)
    {
        if (ReferenceEquals(a, b) && a is not null)
        {
            return a;
        }

        return new CardTheme(data: CardThemeData.Lerp(a?.Data, b?.Data, t));
    }
}
