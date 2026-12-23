using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/search_bar_theme.dart

public sealed partial record SearchBarThemeData(
    WidgetStateProperty<double?>? Elevation = null,
    IWidgetStateProperty<Color?>? BackgroundColor = null,
    IWidgetStateProperty<Color?>? ShadowColor = null,
    IWidgetStateProperty<Color?>? SurfaceTintColor = null,
    IWidgetStateProperty<Color?>? OverlayColor = null,
    WidgetStateProperty<BorderSide?>? Side = null,
    WidgetStateProperty<OutlinedBorder?>? Shape = null,
    WidgetStateProperty<EdgeInsetsGeometry?>? Padding = null,
    IWidgetStateProperty<TextStyle?>? TextStyle = null,
    IWidgetStateProperty<TextStyle?>? HintStyle = null,
    BoxConstraints? Constraints = null,
    TextCapitalization? TextCapitalization = null) : IDiagnosticable
{
    public SearchBarThemeData CopyWith(
        WidgetStateProperty<double?>? elevation = null,
        IWidgetStateProperty<Color?>? backgroundColor = null,
        IWidgetStateProperty<Color?>? shadowColor = null,
        IWidgetStateProperty<Color?>? surfaceTintColor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        WidgetStateProperty<BorderSide?>? side = null,
        WidgetStateProperty<OutlinedBorder?>? shape = null,
        WidgetStateProperty<EdgeInsetsGeometry?>? padding = null,
        IWidgetStateProperty<TextStyle?>? textStyle = null,
        IWidgetStateProperty<TextStyle?>? hintStyle = null,
        BoxConstraints? constraints = null,
        TextCapitalization? textCapitalization = null) => this with
    {
        Elevation = elevation ?? Elevation,
        BackgroundColor = backgroundColor ?? BackgroundColor,
        ShadowColor = shadowColor ?? ShadowColor,
        SurfaceTintColor = surfaceTintColor ?? SurfaceTintColor,
        OverlayColor = overlayColor ?? OverlayColor,
        Side = side ?? Side,
        Shape = shape ?? Shape,
        Padding = padding ?? Padding,
        TextStyle = textStyle ?? TextStyle,
        HintStyle = hintStyle ?? HintStyle,
        Constraints = constraints ?? Constraints,
        TextCapitalization = textCapitalization ?? TextCapitalization,
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<double?>?>(
            "elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "overlayColor", OverlayColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<BorderSide?>?>(
            "side", Side, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<OutlinedBorder?>?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<EdgeInsetsGeometry?>?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "textStyle", TextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "hintStyle", HintStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "constraints", Constraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextCapitalization?>(
            "textCapitalization", TextCapitalization, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class SearchBarTheme : InheritedWidget
{
    public SearchBarTheme(
        SearchBarThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public SearchBarThemeData Data { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((SearchBarTheme)oldWidget).Data, Data);
    }

    public static SearchBarThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<SearchBarTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).SearchBarTheme;
    }
}
