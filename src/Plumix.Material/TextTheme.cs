using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_theme.dart

/// <summary>
/// Material Design text theme: the fifteen text styles of the type scale and their Material 3 Expressive emphasized
/// versions, which only <see cref="Typography.Material2025"/> provides. A style that is null is not set: it is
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
        TextStyle? labelSmall = null,
        TextStyle? displayLargeEmphasized = null,
        TextStyle? displayMediumEmphasized = null,
        TextStyle? displaySmallEmphasized = null,
        TextStyle? headlineLargeEmphasized = null,
        TextStyle? headlineMediumEmphasized = null,
        TextStyle? headlineSmallEmphasized = null,
        TextStyle? titleLargeEmphasized = null,
        TextStyle? titleMediumEmphasized = null,
        TextStyle? titleSmallEmphasized = null,
        TextStyle? bodyLargeEmphasized = null,
        TextStyle? bodyMediumEmphasized = null,
        TextStyle? bodySmallEmphasized = null,
        TextStyle? labelLargeEmphasized = null,
        TextStyle? labelMediumEmphasized = null,
        TextStyle? labelSmallEmphasized = null)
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
        DisplayLargeEmphasized = displayLargeEmphasized;
        DisplayMediumEmphasized = displayMediumEmphasized;
        DisplaySmallEmphasized = displaySmallEmphasized;
        HeadlineLargeEmphasized = headlineLargeEmphasized;
        HeadlineMediumEmphasized = headlineMediumEmphasized;
        HeadlineSmallEmphasized = headlineSmallEmphasized;
        TitleLargeEmphasized = titleLargeEmphasized;
        TitleMediumEmphasized = titleMediumEmphasized;
        TitleSmallEmphasized = titleSmallEmphasized;
        BodyLargeEmphasized = bodyLargeEmphasized;
        BodyMediumEmphasized = bodyMediumEmphasized;
        BodySmallEmphasized = bodySmallEmphasized;
        LabelLargeEmphasized = labelLargeEmphasized;
        LabelMediumEmphasized = labelMediumEmphasized;
        LabelSmallEmphasized = labelSmallEmphasized;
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

    /// <summary>The Material 3 Expressive emphasized version of <see cref="DisplayLarge"/>.</summary>
    public TextStyle? DisplayLargeEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="DisplayMedium"/>.</summary>
    public TextStyle? DisplayMediumEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="DisplaySmall"/>.</summary>
    public TextStyle? DisplaySmallEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="HeadlineLarge"/>.</summary>
    public TextStyle? HeadlineLargeEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="HeadlineMedium"/>.</summary>
    public TextStyle? HeadlineMediumEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="HeadlineSmall"/>.</summary>
    public TextStyle? HeadlineSmallEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="TitleLarge"/>.</summary>
    public TextStyle? TitleLargeEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="TitleMedium"/>.</summary>
    public TextStyle? TitleMediumEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="TitleSmall"/>.</summary>
    public TextStyle? TitleSmallEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="BodyLarge"/>.</summary>
    public TextStyle? BodyLargeEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="BodyMedium"/>.</summary>
    public TextStyle? BodyMediumEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="BodySmall"/>.</summary>
    public TextStyle? BodySmallEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="LabelLarge"/>.</summary>
    public TextStyle? LabelLargeEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="LabelMedium"/>.</summary>
    public TextStyle? LabelMediumEmphasized { get; init; }

    /// <summary>The Material 3 Expressive emphasized version of <see cref="LabelSmall"/>.</summary>
    public TextStyle? LabelSmallEmphasized { get; init; }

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
        TextStyle? labelSmall = null,
        TextStyle? displayLargeEmphasized = null,
        TextStyle? displayMediumEmphasized = null,
        TextStyle? displaySmallEmphasized = null,
        TextStyle? headlineLargeEmphasized = null,
        TextStyle? headlineMediumEmphasized = null,
        TextStyle? headlineSmallEmphasized = null,
        TextStyle? titleLargeEmphasized = null,
        TextStyle? titleMediumEmphasized = null,
        TextStyle? titleSmallEmphasized = null,
        TextStyle? bodyLargeEmphasized = null,
        TextStyle? bodyMediumEmphasized = null,
        TextStyle? bodySmallEmphasized = null,
        TextStyle? labelLargeEmphasized = null,
        TextStyle? labelMediumEmphasized = null,
        TextStyle? labelSmallEmphasized = null)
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
            labelSmall: labelSmall ?? LabelSmall,
            displayLargeEmphasized: displayLargeEmphasized ?? DisplayLargeEmphasized,
            displayMediumEmphasized: displayMediumEmphasized ?? DisplayMediumEmphasized,
            displaySmallEmphasized: displaySmallEmphasized ?? DisplaySmallEmphasized,
            headlineLargeEmphasized: headlineLargeEmphasized ?? HeadlineLargeEmphasized,
            headlineMediumEmphasized: headlineMediumEmphasized ?? HeadlineMediumEmphasized,
            headlineSmallEmphasized: headlineSmallEmphasized ?? HeadlineSmallEmphasized,
            titleLargeEmphasized: titleLargeEmphasized ?? TitleLargeEmphasized,
            titleMediumEmphasized: titleMediumEmphasized ?? TitleMediumEmphasized,
            titleSmallEmphasized: titleSmallEmphasized ?? TitleSmallEmphasized,
            bodyLargeEmphasized: bodyLargeEmphasized ?? BodyLargeEmphasized,
            bodyMediumEmphasized: bodyMediumEmphasized ?? BodyMediumEmphasized,
            bodySmallEmphasized: bodySmallEmphasized ?? BodySmallEmphasized,
            labelLargeEmphasized: labelLargeEmphasized ?? LabelLargeEmphasized,
            labelMediumEmphasized: labelMediumEmphasized ?? LabelMediumEmphasized,
            labelSmallEmphasized: labelSmallEmphasized ?? LabelSmallEmphasized);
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
            labelSmall: MergeStyles(LabelSmall, other.LabelSmall),
            displayLargeEmphasized: MergeStyles(DisplayLargeEmphasized, other.DisplayLargeEmphasized),
            displayMediumEmphasized: MergeStyles(DisplayMediumEmphasized, other.DisplayMediumEmphasized),
            displaySmallEmphasized: MergeStyles(DisplaySmallEmphasized, other.DisplaySmallEmphasized),
            headlineLargeEmphasized: MergeStyles(HeadlineLargeEmphasized, other.HeadlineLargeEmphasized),
            headlineMediumEmphasized: MergeStyles(HeadlineMediumEmphasized, other.HeadlineMediumEmphasized),
            headlineSmallEmphasized: MergeStyles(HeadlineSmallEmphasized, other.HeadlineSmallEmphasized),
            titleLargeEmphasized: MergeStyles(TitleLargeEmphasized, other.TitleLargeEmphasized),
            titleMediumEmphasized: MergeStyles(TitleMediumEmphasized, other.TitleMediumEmphasized),
            titleSmallEmphasized: MergeStyles(TitleSmallEmphasized, other.TitleSmallEmphasized),
            bodyLargeEmphasized: MergeStyles(BodyLargeEmphasized, other.BodyLargeEmphasized),
            bodyMediumEmphasized: MergeStyles(BodyMediumEmphasized, other.BodyMediumEmphasized),
            bodySmallEmphasized: MergeStyles(BodySmallEmphasized, other.BodySmallEmphasized),
            labelLargeEmphasized: MergeStyles(LabelLargeEmphasized, other.LabelLargeEmphasized),
            labelMediumEmphasized: MergeStyles(LabelMediumEmphasized, other.LabelMediumEmphasized),
            labelSmallEmphasized: MergeStyles(LabelSmallEmphasized, other.LabelSmallEmphasized));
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
            labelSmall: ApplyTo(LabelSmall, bodyColor),
            displayLargeEmphasized: ApplyTo(DisplayLargeEmphasized, displayColor),
            displayMediumEmphasized: ApplyTo(DisplayMediumEmphasized, displayColor),
            displaySmallEmphasized: ApplyTo(DisplaySmallEmphasized, displayColor),
            headlineLargeEmphasized: ApplyTo(HeadlineLargeEmphasized, displayColor),
            headlineMediumEmphasized: ApplyTo(HeadlineMediumEmphasized, displayColor),
            headlineSmallEmphasized: ApplyTo(HeadlineSmallEmphasized, bodyColor),
            titleLargeEmphasized: ApplyTo(TitleLargeEmphasized, bodyColor),
            titleMediumEmphasized: ApplyTo(TitleMediumEmphasized, bodyColor),
            titleSmallEmphasized: ApplyTo(TitleSmallEmphasized, bodyColor),
            bodyLargeEmphasized: ApplyTo(BodyLargeEmphasized, bodyColor),
            bodyMediumEmphasized: ApplyTo(BodyMediumEmphasized, bodyColor),
            bodySmallEmphasized: ApplyTo(BodySmallEmphasized, displayColor),
            labelLargeEmphasized: ApplyTo(LabelLargeEmphasized, bodyColor),
            labelMediumEmphasized: ApplyTo(LabelMediumEmphasized, bodyColor),
            labelSmallEmphasized: ApplyTo(LabelSmallEmphasized, bodyColor));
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
            labelSmall: TextStyle.Lerp(a?.LabelSmall, b?.LabelSmall, t),
            displayLargeEmphasized: TextStyle.Lerp(a?.DisplayLargeEmphasized, b?.DisplayLargeEmphasized, t),
            displayMediumEmphasized: TextStyle.Lerp(a?.DisplayMediumEmphasized, b?.DisplayMediumEmphasized, t),
            displaySmallEmphasized: TextStyle.Lerp(a?.DisplaySmallEmphasized, b?.DisplaySmallEmphasized, t),
            headlineLargeEmphasized: TextStyle.Lerp(a?.HeadlineLargeEmphasized, b?.HeadlineLargeEmphasized, t),
            headlineMediumEmphasized: TextStyle.Lerp(a?.HeadlineMediumEmphasized, b?.HeadlineMediumEmphasized, t),
            headlineSmallEmphasized: TextStyle.Lerp(a?.HeadlineSmallEmphasized, b?.HeadlineSmallEmphasized, t),
            titleLargeEmphasized: TextStyle.Lerp(a?.TitleLargeEmphasized, b?.TitleLargeEmphasized, t),
            titleMediumEmphasized: TextStyle.Lerp(a?.TitleMediumEmphasized, b?.TitleMediumEmphasized, t),
            titleSmallEmphasized: TextStyle.Lerp(a?.TitleSmallEmphasized, b?.TitleSmallEmphasized, t),
            bodyLargeEmphasized: TextStyle.Lerp(a?.BodyLargeEmphasized, b?.BodyLargeEmphasized, t),
            bodyMediumEmphasized: TextStyle.Lerp(a?.BodyMediumEmphasized, b?.BodyMediumEmphasized, t),
            bodySmallEmphasized: TextStyle.Lerp(a?.BodySmallEmphasized, b?.BodySmallEmphasized, t),
            labelLargeEmphasized: TextStyle.Lerp(a?.LabelLargeEmphasized, b?.LabelLargeEmphasized, t),
            labelMediumEmphasized: TextStyle.Lerp(a?.LabelMediumEmphasized, b?.LabelMediumEmphasized, t),
            labelSmallEmphasized: TextStyle.Lerp(a?.LabelSmallEmphasized, b?.LabelSmallEmphasized, t));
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
        Add("displayLargeEmphasized", DisplayLargeEmphasized, defaultTheme.DisplayLargeEmphasized);
        Add("displayMediumEmphasized", DisplayMediumEmphasized, defaultTheme.DisplayMediumEmphasized);
        Add("displaySmallEmphasized", DisplaySmallEmphasized, defaultTheme.DisplaySmallEmphasized);
        Add("headlineLargeEmphasized", HeadlineLargeEmphasized, defaultTheme.HeadlineLargeEmphasized);
        Add("headlineMediumEmphasized", HeadlineMediumEmphasized, defaultTheme.HeadlineMediumEmphasized);
        Add("headlineSmallEmphasized", HeadlineSmallEmphasized, defaultTheme.HeadlineSmallEmphasized);
        Add("titleLargeEmphasized", TitleLargeEmphasized, defaultTheme.TitleLargeEmphasized);
        Add("titleMediumEmphasized", TitleMediumEmphasized, defaultTheme.TitleMediumEmphasized);
        Add("titleSmallEmphasized", TitleSmallEmphasized, defaultTheme.TitleSmallEmphasized);
        Add("bodyLargeEmphasized", BodyLargeEmphasized, defaultTheme.BodyLargeEmphasized);
        Add("bodyMediumEmphasized", BodyMediumEmphasized, defaultTheme.BodyMediumEmphasized);
        Add("bodySmallEmphasized", BodySmallEmphasized, defaultTheme.BodySmallEmphasized);
        Add("labelLargeEmphasized", LabelLargeEmphasized, defaultTheme.LabelLargeEmphasized);
        Add("labelMediumEmphasized", LabelMediumEmphasized, defaultTheme.LabelMediumEmphasized);
        Add("labelSmallEmphasized", LabelSmallEmphasized, defaultTheme.LabelSmallEmphasized);
    }
}
