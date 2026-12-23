using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/drawer_theme.dart

public sealed partial record DrawerThemeData(
    Color? BackgroundColor = null,
    Color? ScrimColor = null,
    double? Elevation = null,
    Color? ShadowColor = null,
    Color? SurfaceTintColor = null,
    ShapeBorder? Shape = null,
    ShapeBorder? EndShape = null,
    double? Width = null,
    Clip? ClipBehavior = null) : IDiagnosticable
{
    public DrawerThemeData CopyWith(
        Color? backgroundColor = null,
        Color? scrimColor = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        ShapeBorder? shape = null,
        ShapeBorder? endShape = null,
        double? width = null,
        Clip? clipBehavior = null)
    {
        return new DrawerThemeData(
            BackgroundColor: backgroundColor ?? BackgroundColor,
            ScrimColor: scrimColor ?? ScrimColor,
            Elevation: elevation ?? Elevation,
            ShadowColor: shadowColor ?? ShadowColor,
            SurfaceTintColor: surfaceTintColor ?? SurfaceTintColor,
            Shape: shape ?? Shape,
            EndShape: endShape ?? EndShape,
            Width: width ?? Width,
            ClipBehavior: clipBehavior ?? ClipBehavior);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("scrimColor", ScrimColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("shadowColor", ShadowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "surfaceTintColor", SurfaceTintColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "endShape", EndShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("width", Width, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Clip?>(
            "clipBehavior", ClipBehavior, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class DrawerTheme : InheritedTheme
{
    public DrawerTheme(
        DrawerThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public DrawerThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new DrawerTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((DrawerTheme)oldWidget).Data, Data);
    }

    public static DrawerThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<DrawerTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).DrawerTheme;
    }
}
