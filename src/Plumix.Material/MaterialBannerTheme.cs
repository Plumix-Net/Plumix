using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/banner_theme.dart

public sealed partial record MaterialBannerThemeData : IDiagnosticable
{
    public MaterialBannerThemeData(
        Color? BackgroundColor = null,
        Color? SurfaceTintColor = null,
        Color? ShadowColor = null,
        Color? DividerColor = null,
        TextStyle? ContentTextStyle = null,
        double? Elevation = null,
        EdgeInsetsGeometry? Padding = null,
        EdgeInsetsGeometry? LeadingPadding = null)
    {
        if (Elevation.HasValue && (!double.IsFinite(Elevation.Value) || Elevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(Elevation), "Elevation must be non-negative and finite.");
        }
        this.BackgroundColor = BackgroundColor;
        this.SurfaceTintColor = SurfaceTintColor;
        this.ShadowColor = ShadowColor;
        this.DividerColor = DividerColor;
        this.ContentTextStyle = ContentTextStyle;
        this.Elevation = Elevation;
        this.Padding = Padding;
        this.LeadingPadding = LeadingPadding;
    }

    public Color? BackgroundColor { get; init; }
    public Color? SurfaceTintColor { get; init; }
    public Color? ShadowColor { get; init; }
    public Color? DividerColor { get; init; }
    public TextStyle? ContentTextStyle { get; init; }
    public double? Elevation { get; init; }
    public EdgeInsetsGeometry? Padding { get; init; }
    public EdgeInsetsGeometry? LeadingPadding { get; init; }

    public MaterialBannerThemeData CopyWith(
        Color? backgroundColor = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        Color? dividerColor = null,
        TextStyle? contentTextStyle = null,
        double? elevation = null,
        EdgeInsetsGeometry? padding = null,
        EdgeInsetsGeometry? leadingPadding = null)
    {
        return new MaterialBannerThemeData(
            backgroundColor ?? BackgroundColor,
            surfaceTintColor ?? SurfaceTintColor,
            shadowColor ?? ShadowColor,
            dividerColor ?? DividerColor,
            contentTextStyle ?? ContentTextStyle,
            elevation ?? Elevation,
            padding ?? Padding,
            leadingPadding ?? LeadingPadding);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("dividerColor", DividerColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "contentTextStyle", ContentTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "leadingPadding", LeadingPadding, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class MaterialBannerTheme : InheritedTheme
{
    public MaterialBannerTheme(MaterialBannerThemeData? data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data;
    }

    public MaterialBannerThemeData? Data { get; }
    public override Widget Wrap(BuildContext context, Widget child) => new MaterialBannerTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(((MaterialBannerTheme)oldWidget).Data, Data);

    public static MaterialBannerThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<MaterialBannerTheme>()?.Data ?? Theme.Of(context).BannerTheme;
}
