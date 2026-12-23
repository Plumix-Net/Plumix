using Plumix.Foundation;
using Plumix.Widgets;
using Plumix.UI;
using Plumix.Rendering;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/switch_theme.dart

public sealed partial record SwitchThemeData(
    IWidgetStateProperty<Color?>? ThumbColor = null,
    IWidgetStateProperty<Color?>? TrackColor = null,
    IWidgetStateProperty<Color?>? TrackOutlineColor = null,
    WidgetStateProperty<double?>? TrackOutlineWidth = null,
    MaterialTapTargetSize? MaterialTapTargetSize = null,
    IWidgetStateProperty<MouseCursor?>? MouseCursor = null,
    IWidgetStateProperty<Color?>? OverlayColor = null,
    double? SplashRadius = null,
    WidgetStateProperty<Icon?>? ThumbIcon = null,
    EdgeInsetsGeometry? Padding = null) : IDiagnosticable
{
    public SwitchThemeData CopyWith(
        IWidgetStateProperty<Color?>? thumbColor = null,
        IWidgetStateProperty<Color?>? trackColor = null,
        IWidgetStateProperty<Color?>? trackOutlineColor = null,
        WidgetStateProperty<double?>? trackOutlineWidth = null,
        MaterialTapTargetSize? materialTapTargetSize = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        double? splashRadius = null,
        WidgetStateProperty<Icon?>? thumbIcon = null,
        EdgeInsetsGeometry? padding = null) => this with
    {
        ThumbColor = thumbColor ?? ThumbColor,
        TrackColor = trackColor ?? TrackColor,
        TrackOutlineColor = trackOutlineColor ?? TrackOutlineColor,
        TrackOutlineWidth = trackOutlineWidth ?? TrackOutlineWidth,
        MaterialTapTargetSize = materialTapTargetSize ?? MaterialTapTargetSize,
        MouseCursor = mouseCursor ?? MouseCursor,
        OverlayColor = overlayColor ?? OverlayColor,
        SplashRadius = splashRadius ?? SplashRadius,
        ThumbIcon = thumbIcon ?? ThumbIcon,
        Padding = padding ?? Padding,
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "thumbColor", ThumbColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "trackColor", TrackColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "trackOutlineColor", TrackOutlineColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<double?>?>(
            "trackOutlineWidth", TrackOutlineWidth, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<MaterialTapTargetSize?>(
            "materialTapTargetSize", MaterialTapTargetSize, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "mouseCursor", MouseCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "overlayColor", OverlayColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("splashRadius", SplashRadius, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<Icon?>?>(
            "thumbIcon", ThumbIcon, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class SwitchTheme : InheritedWidget
{
    public SwitchTheme(
        SwitchThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public SwitchThemeData Data { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((SwitchTheme)oldWidget).Data, Data);
    }

    public static SwitchThemeData Of(BuildContext context)
    {
        var localTheme = context.DependOnInheritedWidgetOfExactType<SwitchTheme>();
        if (localTheme is not null)
        {
            return localTheme.Data;
        }

        return Theme.Of(context).SwitchTheme;
    }
}
