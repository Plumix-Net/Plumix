using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/divider_theme.dart

public sealed partial record DividerThemeData(
    Color? Color = null,
    double? Space = null,
    double? Thickness = null,
    double? Indent = null,
    double? EndIndent = null,
    BorderRadiusGeometry? Radius = null) : IDiagnosticable
{
    public DividerThemeData CopyWith(
        Color? color = null,
        double? space = null,
        double? thickness = null,
        double? indent = null,
        double? endIndent = null,
        BorderRadiusGeometry? radius = null)
    {
        return new DividerThemeData(
            Color: color ?? Color,
            Space: space ?? Space,
            Thickness: thickness ?? Thickness,
            Indent: indent ?? Indent,
            EndIndent: endIndent ?? EndIndent,
            Radius: radius ?? Radius);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("space", Space, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("thickness", Thickness, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("indent", Indent, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("endIndent", EndIndent, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BorderRadiusGeometry?>(
            "radius", Radius, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class DividerTheme : InheritedTheme
{
    public DividerTheme(
        DividerThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public DividerThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new DividerTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((DividerTheme)oldWidget).Data, Data);
    }

    public static DividerThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<DividerTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).DividerTheme;
    }
}
