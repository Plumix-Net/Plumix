using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/scrollbar_theme.dart

public sealed partial record ScrollbarThemeData : IDiagnosticable
{
    public ScrollbarThemeData(
        WidgetStateProperty<bool?>? thumbVisibility = null,
        WidgetStateProperty<double?>? thickness = null,
        WidgetStateProperty<bool?>? trackVisibility = null,
        Radius? radius = null,
        IWidgetStateProperty<Color?>? thumbColor = null,
        IWidgetStateProperty<Color?>? trackColor = null,
        IWidgetStateProperty<Color?>? trackBorderColor = null,
        double? crossAxisMargin = null,
        double? mainAxisMargin = null,
        double? minThumbLength = null,
        bool? interactive = null)
    {
        ThumbVisibility = thumbVisibility;
        Thickness = thickness;
        TrackVisibility = trackVisibility;
        Radius = radius;
        ThumbColor = thumbColor;
        TrackColor = trackColor;
        TrackBorderColor = trackBorderColor;
        CrossAxisMargin = crossAxisMargin;
        MainAxisMargin = mainAxisMargin;
        MinThumbLength = minThumbLength;
        Interactive = interactive;
    }

    public WidgetStateProperty<bool?>? ThumbVisibility { get; init; }
    public WidgetStateProperty<double?>? Thickness { get; init; }
    public WidgetStateProperty<bool?>? TrackVisibility { get; init; }
    public bool? Interactive { get; init; }
    public Radius? Radius { get; init; }
    public IWidgetStateProperty<Color?>? ThumbColor { get; init; }
    public IWidgetStateProperty<Color?>? TrackColor { get; init; }
    public IWidgetStateProperty<Color?>? TrackBorderColor { get; init; }
    public double? CrossAxisMargin { get; init; }
    public double? MainAxisMargin { get; init; }
    public double? MinThumbLength { get; init; }

    public ScrollbarThemeData CopyWith(
        WidgetStateProperty<bool?>? thumbVisibility = null,
        WidgetStateProperty<double?>? thickness = null,
        WidgetStateProperty<bool?>? trackVisibility = null,
        bool? interactive = null,
        Radius? radius = null,
        IWidgetStateProperty<Color?>? thumbColor = null,
        IWidgetStateProperty<Color?>? trackColor = null,
        IWidgetStateProperty<Color?>? trackBorderColor = null,
        double? crossAxisMargin = null,
        double? mainAxisMargin = null,
        double? minThumbLength = null)
    {
        return new ScrollbarThemeData(
            thumbVisibility: thumbVisibility ?? ThumbVisibility,
            thickness: thickness ?? Thickness,
            trackVisibility: trackVisibility ?? TrackVisibility,
            interactive: interactive ?? Interactive,
            radius: radius ?? Radius,
            thumbColor: thumbColor ?? ThumbColor,
            trackColor: trackColor ?? TrackColor,
            trackBorderColor: trackBorderColor ?? TrackBorderColor,
            crossAxisMargin: crossAxisMargin ?? CrossAxisMargin,
            mainAxisMargin: mainAxisMargin ?? MainAxisMargin,
            minThumbLength: minThumbLength ?? MinThumbLength);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<bool?>?>(
            "thumbVisibility", ThumbVisibility, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<double?>?>(
            "thickness", Thickness, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<WidgetStateProperty<bool?>?>(
            "trackVisibility", TrackVisibility, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>(
            "interactive", Interactive, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Radius?>(
            "radius", Radius, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "thumbColor", ThumbColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "trackColor", TrackColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "trackBorderColor", TrackBorderColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "crossAxisMargin", CrossAxisMargin, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "mainAxisMargin", MainAxisMargin, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "minThumbLength", MinThumbLength, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class ScrollbarTheme : InheritedTheme
{
    public ScrollbarTheme(ScrollbarThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public ScrollbarThemeData Data { get; }
    public override Widget Wrap(BuildContext context, Widget child) => new ScrollbarTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(((ScrollbarTheme)oldWidget).Data, Data);

    public static ScrollbarThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<ScrollbarTheme>()?.Data ?? Theme.Of(context).ScrollbarTheme;
}
