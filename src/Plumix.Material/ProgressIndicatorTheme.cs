using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/progress_indicator_theme.dart

public sealed partial record ProgressIndicatorThemeData(
    Color? Color = null,
    Color? LinearTrackColor = null,
    double? LinearMinHeight = null,
    Color? CircularTrackColor = null,
    Color? RefreshBackgroundColor = null,
    BorderRadiusGeometry? BorderRadius = null,
    Color? StopIndicatorColor = null,
    double? StopIndicatorRadius = null,
    double? StrokeWidth = null,
    double? StrokeAlign = null,
    StrokeCap? StrokeCap = null,
    BoxConstraints? Constraints = null,
    double? TrackGap = null,
    EdgeInsetsGeometry? CircularTrackPadding = null,
    bool? Year2023 = null,
    AnimationController? Controller = null) : IDiagnosticable
{
    public ProgressIndicatorThemeData CopyWith(
        Color? color = null,
        Color? linearTrackColor = null,
        double? linearMinHeight = null,
        Color? circularTrackColor = null,
        Color? refreshBackgroundColor = null,
        BorderRadiusGeometry? borderRadius = null,
        Color? stopIndicatorColor = null,
        double? stopIndicatorRadius = null,
        double? strokeWidth = null,
        double? strokeAlign = null,
        StrokeCap? strokeCap = null,
        BoxConstraints? constraints = null,
        double? trackGap = null,
        EdgeInsetsGeometry? circularTrackPadding = null,
        bool? year2023 = null,
        AnimationController? controller = null)
    {
        return new ProgressIndicatorThemeData(
            Color: color ?? Color,
            LinearTrackColor: linearTrackColor ?? LinearTrackColor,
            LinearMinHeight: linearMinHeight ?? LinearMinHeight,
            CircularTrackColor: circularTrackColor ?? CircularTrackColor,
            RefreshBackgroundColor: refreshBackgroundColor ?? RefreshBackgroundColor,
            BorderRadius: borderRadius ?? BorderRadius,
            StopIndicatorColor: stopIndicatorColor ?? StopIndicatorColor,
            StopIndicatorRadius: stopIndicatorRadius ?? StopIndicatorRadius,
            StrokeWidth: strokeWidth ?? StrokeWidth,
            StrokeAlign: strokeAlign ?? StrokeAlign,
            StrokeCap: strokeCap ?? StrokeCap,
            Constraints: constraints ?? Constraints,
            TrackGap: trackGap ?? TrackGap,
            CircularTrackPadding: circularTrackPadding ?? CircularTrackPadding,
            Year2023: year2023 ?? Year2023,
            Controller: controller ?? Controller);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "linearTrackColor", LinearTrackColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "linearMinHeight", LinearMinHeight, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "circularTrackColor", CircularTrackColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "refreshBackgroundColor", RefreshBackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BorderRadiusGeometry?>(
            "borderRadius", BorderRadius, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "stopIndicatorColor", StopIndicatorColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "stopIndicatorRadius", StopIndicatorRadius, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("strokeWidth", StrokeWidth, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("strokeAlign", StrokeAlign, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<StrokeCap?>(
            "strokeCap", StrokeCap, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>(
            "constraints", Constraints, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("trackGap", TrackGap, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "circularTrackPadding", CircularTrackPadding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "year2023", Year2023, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AnimationController?>(
            "controller", Controller, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class ProgressIndicatorTheme : InheritedTheme
{
    public ProgressIndicatorTheme(
        ProgressIndicatorThemeData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ProgressIndicatorThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new ProgressIndicatorTheme(data: Data, child: child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((ProgressIndicatorTheme)oldWidget).Data, Data);
    }

    public static ProgressIndicatorThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<ProgressIndicatorTheme>()?.Data
               ?? Theme.Of(context).ProgressIndicatorTheme;
    }
}
