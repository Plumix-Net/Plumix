using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/badge_theme.dart

public sealed record BadgeThemeData(
    Color? BackgroundColor = null,
    Color? TextColor = null,
    double? SmallSize = null,
    double? LargeSize = null,
    TextStyle? TextStyle = null,
    EdgeInsetsGeometry? Padding = null,
    AlignmentGeometry? Alignment = null,
    Offset? Offset = null) : IDiagnosticable
{
    public BadgeThemeData CopyWith(
        Color? backgroundColor = null,
        Color? textColor = null,
        double? smallSize = null,
        double? largeSize = null,
        TextStyle? textStyle = null,
        EdgeInsetsGeometry? padding = null,
        AlignmentGeometry? alignment = null,
        Offset? offset = null)
    {
        return new BadgeThemeData(
            BackgroundColor: backgroundColor ?? BackgroundColor,
            TextColor: textColor ?? TextColor,
            SmallSize: smallSize ?? SmallSize,
            LargeSize: largeSize ?? LargeSize,
            TextStyle: textStyle ?? TextStyle,
            Padding: padding ?? Padding,
            Alignment: alignment ?? Alignment,
            Offset: offset ?? Offset);
    }

    public static BadgeThemeData Lerp(BadgeThemeData? a, BadgeThemeData? b, double t)
    {
        if (ReferenceEquals(a, b) && a is not null)
        {
            return a;
        }

        return new BadgeThemeData(
            BackgroundColor: LerpColor(a?.BackgroundColor, b?.BackgroundColor, t),
            TextColor: LerpColor(a?.TextColor, b?.TextColor, t),
            SmallSize: LerpDouble(a?.SmallSize, b?.SmallSize, t),
            LargeSize: LerpDouble(a?.LargeSize, b?.LargeSize, t),
            TextStyle: LerpTextStyle(a?.TextStyle, b?.TextStyle, t),
            Padding: EdgeInsetsGeometry.Lerp(a?.Padding, b?.Padding, t),
            Alignment: AlignmentGeometry.Lerp(a?.Alignment, b?.Alignment, t),
            Offset: LerpVector(a?.Offset, b?.Offset, t));
    }

    private static Color? LerpColor(Color? a, Color? b, double t) => Color.Lerp(a, b, t);

    private static double? LerpDouble(double? a, double? b, double t)
    {
        if (!a.HasValue && !b.HasValue)
        {
            return null;
        }

        double from = a ?? 0.0;
        double to = b ?? 0.0;
        return from + ((to - from) * t);
    }

    private static TextStyle? LerpTextStyle(TextStyle? a, TextStyle? b, double t)
    {
        if (a is null && b is null)
        {
            return null;
        }

        return TextStyle.Lerp(a ?? new TextStyle(), b ?? new TextStyle(), t);
    }

    private static Offset? LerpVector(Offset? a, Offset? b, double t)
    {
        if (!a.HasValue && !b.HasValue)
        {
            return null;
        }

        Offset from = a ?? default;
        Offset to = b ?? default;
        return new Offset(
            from.Dx + ((to.Dx - from.Dx) * t),
            from.Dy + ((to.Dy - from.Dy) * t));
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("textColor", TextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("smallSize", SmallSize, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("largeSize", LargeSize, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "textStyle", TextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry?>(
            "alignment", Alignment, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<Offset?>(
            "offset", Offset, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed class BadgeTheme : InheritedTheme
{
    public BadgeTheme(BadgeThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public BadgeThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new BadgeTheme(Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((BadgeTheme)oldWidget).Data, Data);
    }

    public static BadgeThemeData Of(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<BadgeTheme>()?.Data ?? Theme.Of(context).BadgeTheme;
    }
}
