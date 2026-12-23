using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_theme.dart

/// <summary>
/// Material Design text theme: the fifteen text styles of the type scale. A style that is null is not set: it is
/// left out of <see cref="Merge"/>, <see cref="Apply"/> and the theme it is given to falls back to its default.
/// </summary>
public record TextTheme : IDiagnosticable
{
    public TextTheme(
        TextStyle? displayLarge = null,
        TextStyle? displayMedium = null,
        TextStyle? displaySmall = null,
        TextStyle? headlineLarge = null,
        TextStyle? headlineMedium = null,
        TextStyle? headlineSmall = null,
        TextStyle? titleLarge = null,
        TextStyle? titleMedium = null,
        TextStyle? titleSmall = null,
        TextStyle? bodyLarge = null,
        TextStyle? bodyMedium = null,
        TextStyle? bodySmall = null,
        TextStyle? labelLarge = null,
        TextStyle? labelMedium = null,
        TextStyle? labelSmall = null)
    {
        DisplayLarge = displayLarge;
        DisplayMedium = displayMedium;
        DisplaySmall = displaySmall;
        HeadlineLarge = headlineLarge;
        HeadlineMedium = headlineMedium;
        HeadlineSmall = headlineSmall;
        TitleLarge = titleLarge;
        TitleMedium = titleMedium;
        TitleSmall = titleSmall;
        BodyLarge = bodyLarge;
        BodyMedium = bodyMedium;
        BodySmall = bodySmall;
        LabelLarge = labelLarge;
        LabelMedium = labelMedium;
        LabelSmall = labelSmall;
    }

    public TextStyle? DisplayLarge { get; init; }

    public TextStyle? DisplayMedium { get; init; }

    public TextStyle? DisplaySmall { get; init; }

    public TextStyle? HeadlineLarge { get; init; }

    public TextStyle? HeadlineMedium { get; init; }

    public TextStyle? HeadlineSmall { get; init; }

    public TextStyle? TitleLarge { get; init; }

    public TextStyle? TitleMedium { get; init; }

    public TextStyle? TitleSmall { get; init; }

    public TextStyle? BodyLarge { get; init; }

    public TextStyle? BodyMedium { get; init; }

    public TextStyle? BodySmall { get; init; }

    public TextStyle? LabelLarge { get; init; }

    public TextStyle? LabelMedium { get; init; }

    public TextStyle? LabelSmall { get; init; }

    public TextTheme CopyWith(
        TextStyle? displayLarge = null,
        TextStyle? displayMedium = null,
        TextStyle? displaySmall = null,
        TextStyle? headlineLarge = null,
        TextStyle? headlineMedium = null,
        TextStyle? headlineSmall = null,
        TextStyle? titleLarge = null,
        TextStyle? titleMedium = null,
        TextStyle? titleSmall = null,
        TextStyle? bodyLarge = null,
        TextStyle? bodyMedium = null,
        TextStyle? bodySmall = null,
        TextStyle? labelLarge = null,
        TextStyle? labelMedium = null,
        TextStyle? labelSmall = null)
    {
        return new TextTheme(
            displayLarge: displayLarge ?? DisplayLarge,
            displayMedium: displayMedium ?? DisplayMedium,
            displaySmall: displaySmall ?? DisplaySmall,
            headlineLarge: headlineLarge ?? HeadlineLarge,
            headlineMedium: headlineMedium ?? HeadlineMedium,
            headlineSmall: headlineSmall ?? HeadlineSmall,
            titleLarge: titleLarge ?? TitleLarge,
            titleMedium: titleMedium ?? TitleMedium,
            titleSmall: titleSmall ?? TitleSmall,
            bodyLarge: bodyLarge ?? BodyLarge,
            bodyMedium: bodyMedium ?? BodyMedium,
            bodySmall: bodySmall ?? BodySmall,
            labelLarge: labelLarge ?? LabelLarge,
            labelMedium: labelMedium ?? LabelMedium,
            labelSmall: labelSmall ?? LabelSmall);
    }

    public TextTheme Merge(TextTheme? other)
    {
        if (other is null)
        {
            return this;
        }

        static TextStyle? MergeStyles(TextStyle? style, TextStyle? otherStyle) =>
            style?.Merge(otherStyle) ?? otherStyle;

        return CopyWith(
            displayLarge: MergeStyles(DisplayLarge, other.DisplayLarge),
            displayMedium: MergeStyles(DisplayMedium, other.DisplayMedium),
            displaySmall: MergeStyles(DisplaySmall, other.DisplaySmall),
            headlineLarge: MergeStyles(HeadlineLarge, other.HeadlineLarge),
            headlineMedium: MergeStyles(HeadlineMedium, other.HeadlineMedium),
            headlineSmall: MergeStyles(HeadlineSmall, other.HeadlineSmall),
            titleLarge: MergeStyles(TitleLarge, other.TitleLarge),
            titleMedium: MergeStyles(TitleMedium, other.TitleMedium),
            titleSmall: MergeStyles(TitleSmall, other.TitleSmall),
            bodyLarge: MergeStyles(BodyLarge, other.BodyLarge),
            bodyMedium: MergeStyles(BodyMedium, other.BodyMedium),
            bodySmall: MergeStyles(BodySmall, other.BodySmall),
            labelLarge: MergeStyles(LabelLarge, other.LabelLarge),
            labelMedium: MergeStyles(LabelMedium, other.LabelMedium),
            labelSmall: MergeStyles(LabelSmall, other.LabelSmall));
    }

    public TextTheme Apply(
        string? fontFamily = null,
        IReadOnlyList<string>? fontFamilyFallback = null,
        string? package = null,
        double fontSizeFactor = 1.0,
        double fontSizeDelta = 0.0,
        double letterSpacingFactor = 1.0,
        double letterSpacingDelta = 0.0,
        double wordSpacingFactor = 1.0,
        double wordSpacingDelta = 0.0,
        double heightFactor = 1.0,
        double heightDelta = 0.0,
        Color? displayColor = null,
        Color? bodyColor = null,
        Plumix.UI.TextDecoration? decoration = null,
        Color? decorationColor = null,
        Plumix.UI.TextDecorationStyle? decorationStyle = null,
        IReadOnlyList<FontFeature>? fontFeatures = null,
        IReadOnlyList<FontVariation>? fontVariations = null)
    {
        TextStyle? ApplyTo(TextStyle? style, Color? color) => style?.Apply(
            color: color,
            decoration: decoration,
            decorationColor: decorationColor,
            decorationStyle: decorationStyle,
            fontFamily: fontFamily,
            fontFamilyFallback: fontFamilyFallback,
            fontSizeFactor: fontSizeFactor,
            fontSizeDelta: fontSizeDelta,
            letterSpacingDelta: letterSpacingDelta,
            letterSpacingFactor: letterSpacingFactor,
            wordSpacingDelta: wordSpacingDelta,
            wordSpacingFactor: wordSpacingFactor,
            heightFactor: heightFactor,
            heightDelta: heightDelta,
            package: package,
            fontFeatures: fontFeatures,
            fontVariations: fontVariations);

        return new TextTheme(
            displayLarge: ApplyTo(DisplayLarge, displayColor),
            displayMedium: ApplyTo(DisplayMedium, displayColor),
            displaySmall: ApplyTo(DisplaySmall, displayColor),
            headlineLarge: ApplyTo(HeadlineLarge, displayColor),
            headlineMedium: ApplyTo(HeadlineMedium, displayColor),
            headlineSmall: ApplyTo(HeadlineSmall, bodyColor),
            titleLarge: ApplyTo(TitleLarge, bodyColor),
            titleMedium: ApplyTo(TitleMedium, bodyColor),
            titleSmall: ApplyTo(TitleSmall, bodyColor),
            bodyLarge: ApplyTo(BodyLarge, bodyColor),
            bodyMedium: ApplyTo(BodyMedium, bodyColor),
            bodySmall: ApplyTo(BodySmall, displayColor),
            labelLarge: ApplyTo(LabelLarge, bodyColor),
            labelMedium: ApplyTo(LabelMedium, bodyColor),
            labelSmall: ApplyTo(LabelSmall, bodyColor));
    }

    public static TextTheme Lerp(TextTheme? a, TextTheme? b, double t)
    {
        if (ReferenceEquals(a, b) && a is not null)
        {
            return a;
        }

        return new TextTheme(
            displayLarge: TextStyle.Lerp(a?.DisplayLarge, b?.DisplayLarge, t),
            displayMedium: TextStyle.Lerp(a?.DisplayMedium, b?.DisplayMedium, t),
            displaySmall: TextStyle.Lerp(a?.DisplaySmall, b?.DisplaySmall, t),
            headlineLarge: TextStyle.Lerp(a?.HeadlineLarge, b?.HeadlineLarge, t),
            headlineMedium: TextStyle.Lerp(a?.HeadlineMedium, b?.HeadlineMedium, t),
            headlineSmall: TextStyle.Lerp(a?.HeadlineSmall, b?.HeadlineSmall, t),
            titleLarge: TextStyle.Lerp(a?.TitleLarge, b?.TitleLarge, t),
            titleMedium: TextStyle.Lerp(a?.TitleMedium, b?.TitleMedium, t),
            titleSmall: TextStyle.Lerp(a?.TitleSmall, b?.TitleSmall, t),
            bodyLarge: TextStyle.Lerp(a?.BodyLarge, b?.BodyLarge, t),
            bodyMedium: TextStyle.Lerp(a?.BodyMedium, b?.BodyMedium, t),
            bodySmall: TextStyle.Lerp(a?.BodySmall, b?.BodySmall, t),
            labelLarge: TextStyle.Lerp(a?.LabelLarge, b?.LabelLarge, t),
            labelMedium: TextStyle.Lerp(a?.LabelMedium, b?.LabelMedium, t),
            labelSmall: TextStyle.Lerp(a?.LabelSmall, b?.LabelSmall, t));
    }

    public static TextTheme Of(BuildContext context) => Theme.Of(context).TextTheme;

    public static TextTheme PrimaryOf(BuildContext context) => Theme.Of(context).PrimaryTextTheme;

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public sealed override string ToString()
    {
        IDiagnosticable self = this;
        return Constants.KDebugMode
            ? self.ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, DiagnosticLevel.Info)
            : self.ToStringShort();
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        TextTheme defaultTheme = ThemeData.Fallback.TextTheme;

        // A null style falls back to the default style when merged into a
        // ThemeData, so it is not reported as differing from the default.
        void Add(string name, TextStyle? style, TextStyle? defaultStyle)
        {
            properties.Add(new DiagnosticsProperty<TextStyle>(
                name,
                style,
                defaultValue: style is null ? DiagnosticsDefaults.NullValue : defaultStyle));
        }

        Add("displayLarge", DisplayLarge, defaultTheme.DisplayLarge);
        Add("displayMedium", DisplayMedium, defaultTheme.DisplayMedium);
        Add("displaySmall", DisplaySmall, defaultTheme.DisplaySmall);
        Add("headlineLarge", HeadlineLarge, defaultTheme.HeadlineLarge);
        Add("headlineMedium", HeadlineMedium, defaultTheme.HeadlineMedium);
        Add("headlineSmall", HeadlineSmall, defaultTheme.HeadlineSmall);
        Add("titleLarge", TitleLarge, defaultTheme.TitleLarge);
        Add("titleMedium", TitleMedium, defaultTheme.TitleMedium);
        Add("titleSmall", TitleSmall, defaultTheme.TitleSmall);
        Add("bodyLarge", BodyLarge, defaultTheme.BodyLarge);
        Add("bodyMedium", BodyMedium, defaultTheme.BodyMedium);
        Add("bodySmall", BodySmall, defaultTheme.BodySmall);
        Add("labelLarge", LabelLarge, defaultTheme.LabelLarge);
        Add("labelMedium", LabelMedium, defaultTheme.LabelMedium);
        Add("labelSmall", LabelSmall, defaultTheme.LabelSmall);
    }
}
