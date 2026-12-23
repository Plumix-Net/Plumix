using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/search_view_theme.dart

public sealed partial record SearchViewThemeData(
    Color? BackgroundColor = null,
    double? Elevation = null,
    Color? SurfaceTintColor = null,
    BoxConstraints? Constraints = null,
    EdgeInsetsGeometry? Padding = null,
    EdgeInsetsGeometry? BarPadding = null,
    bool? ShrinkWrap = null,
    BorderSide? Side = null,
    OutlinedBorder? Shape = null,
    double? HeaderHeight = null,
    TextStyle? HeaderTextStyle = null,
    TextStyle? HeaderHintStyle = null,
    Color? DividerColor = null) : IDiagnosticable
{
    public SearchViewThemeData CopyWith(
        Color? backgroundColor = null,
        double? elevation = null,
        Color? surfaceTintColor = null,
        BoxConstraints? constraints = null,
        EdgeInsetsGeometry? padding = null,
        EdgeInsetsGeometry? barPadding = null,
        bool? shrinkWrap = null,
        BorderSide? side = null,
        OutlinedBorder? shape = null,
        double? headerHeight = null,
        TextStyle? headerTextStyle = null,
        TextStyle? headerHintStyle = null,
        Color? dividerColor = null) => this with
    {
        BackgroundColor = backgroundColor ?? BackgroundColor,
        Elevation = elevation ?? Elevation,
        SurfaceTintColor = surfaceTintColor ?? SurfaceTintColor,
        Constraints = constraints ?? Constraints,
        Padding = padding ?? Padding,
        BarPadding = barPadding ?? BarPadding,
        ShrinkWrap = shrinkWrap ?? ShrinkWrap,
        Side = side ?? Side,
        Shape = shape ?? Shape,
        HeaderHeight = headerHeight ?? HeaderHeight,
        HeaderTextStyle = headerTextStyle ?? HeaderTextStyle,
        HeaderHintStyle = headerHintStyle ?? HeaderHintStyle,
        DividerColor = dividerColor ?? DividerColor,
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<Color?>(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<double?>(
            "elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Color?>(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BorderSide?>(
            "side", Side, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<OutlinedBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<double?>(
            "headerHeight", HeaderHeight, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "headerTextStyle", HeaderTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "headerHintStyle", HeaderHintStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "constraints", Constraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "barPadding", BarPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "shrinkWrap", ShrinkWrap, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Color?>(
            "dividerColor", DividerColor, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class SearchViewTheme : InheritedTheme
{
    public SearchViewTheme(
        SearchViewThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public SearchViewThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new SearchViewTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((SearchViewTheme)oldWidget).Data, Data);
    }

    public static SearchViewThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<SearchViewTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).SearchViewTheme;
    }
}
