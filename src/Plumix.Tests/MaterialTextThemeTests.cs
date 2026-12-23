using Plumix.Foundation;
using Plumix.Material;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/text_theme.dart
// Ports the "TextTheme apply" group and the debugFillProperties tests of material_ui/test/text_theme_test.dart.
public sealed class MaterialTextThemeTests
{
    [Fact]
    public void Apply_AppliesCustomProperties()
    {
        // The display color is applied to displayLarge, displayMedium, displaySmall, headlineLarge,
        // headlineMedium and bodySmall; the body color to the remaining styles.
        var displayColor = new Color(0x00000001);
        var bodyColor = new Color(0x00000002);
        string[] fontFamilyFallback = ["font", "family", "fallback"];
        var decorationColor = new Color(0x00000003);
        const TextDecoration decoration = TextDecoration.Underline | TextDecoration.LineThrough;

        TextTheme theme = Typography.Material2018().Black.Apply(
            fontFamily: "fontFamily",
            fontFamilyFallback: fontFamilyFallback,
            displayColor: displayColor,
            bodyColor: bodyColor,
            decoration: decoration,
            decorationColor: decorationColor,
            decorationStyle: TextDecorationStyle.Dashed);

        Assert.Equal(displayColor, theme.DisplayLarge!.Color);
        Assert.Equal(displayColor, theme.DisplayMedium!.Color);
        Assert.Equal(displayColor, theme.DisplaySmall!.Color);
        Assert.Equal(displayColor, theme.HeadlineLarge!.Color);
        Assert.Equal(displayColor, theme.HeadlineMedium!.Color);
        Assert.Equal(bodyColor, theme.HeadlineSmall!.Color);
        Assert.Equal(bodyColor, theme.TitleLarge!.Color);
        Assert.Equal(bodyColor, theme.TitleMedium!.Color);
        Assert.Equal(bodyColor, theme.TitleSmall!.Color);
        Assert.Equal(bodyColor, theme.BodyLarge!.Color);
        Assert.Equal(bodyColor, theme.BodyMedium!.Color);
        Assert.Equal(displayColor, theme.BodySmall!.Color);
        Assert.Equal(bodyColor, theme.LabelLarge!.Color);
        Assert.Equal(bodyColor, theme.LabelMedium!.Color);
        Assert.Equal(bodyColor, theme.LabelSmall!.Color);

        Assert.All(StylesForTheme(theme), style =>
        {
            Assert.Equal("fontFamily", style.FontFamily);
            Assert.Equal(fontFamilyFallback, style.FontFamilyFallback);
            Assert.Equal(decorationColor, style.DecorationColor);
            Assert.Equal(TextDecorationStyle.Dashed, style.DecorationStyle);
            Assert.Equal(decoration, style.Decoration);
        });
    }

    [Fact]
    public void Apply_AppliesPackageToFontFamilyAndFallback()
    {
        TextTheme theme = Typography.Material2018().Black.Apply(
            fontFamily: "fontFamily",
            fontFamilyFallback: ["fallback"],
            package: "package");

        Assert.All(StylesForTheme(theme), style =>
        {
            Assert.Equal("packages/package/fontFamily", style.FontFamily);
            Assert.Equal(["packages/package/fallback"], style.FontFamilyFallback);
        });
    }

    [Fact]
    public void Apply_LeavesNullStylesNull()
    {
        var bodyColor = new Color(0x00000002);
        TextTheme theme = new TextTheme(bodyMedium: new TextStyle(FontSize: 10.0))
            .Apply(bodyColor: bodyColor, displayColor: bodyColor, fontFamily: "fontFamily");

        Assert.Equal(
            new TextTheme(bodyMedium: new TextStyle(FontSize: 10.0, Color: bodyColor, FontFamily: "fontFamily")),
            theme);
    }

    [Fact]
    public void Apply_AppliesFontFeaturesAndFontVariations()
    {
        FontFeature[] fontFeatures = [FontFeature.Enable("smcp")];
        FontVariation[] fontVariations = [new FontVariation("wght", 400.0)];
        TextTheme theme = Typography.Material2018().Black.Apply(
            fontFeatures: fontFeatures,
            fontVariations: fontVariations);

        Assert.All(StylesForTheme(theme), style =>
        {
            Assert.Equal(fontFeatures, style.FontFeatures);
            Assert.Equal(fontVariations, style.FontVariations);
        });
    }

    [Fact]
    public void Apply_NullFontFeaturesAndFontVariationsPreserveTheOriginal()
    {
        FontFeature[] fontFeatures = [FontFeature.Enable("smcp")];
        FontVariation[] fontVariations = [new FontVariation("wght", 400.0)];
        TextTheme black = Typography.Material2018().Black;
        TextTheme theme = black.CopyWith(
            displayLarge: black.DisplayLarge!.CopyWith(
                fontFeatures: fontFeatures,
                fontVariations: fontVariations)).Apply();

        Assert.Equal(fontFeatures, theme.DisplayLarge!.FontFeatures);
        Assert.Equal(fontVariations, theme.DisplayLarge.FontVariations);
        Assert.Null(theme.DisplayMedium!.FontFeatures);
        Assert.Null(theme.DisplayMedium.FontVariations);
    }

    [Fact]
    public void Apply_AppliesFontSizeFactorAndDelta()
    {
        TextTheme baseTheme = Typography.EnglishLike2018.Merge(Typography.Material2018().Black);
        AssertScaled(
            baseTheme,
            baseTheme.Apply(fontSizeFactor: 2.0, fontSizeDelta: 5.0),
            style => style.FontSize);
    }

    [Fact]
    public void Apply_AppliesLetterSpacingFactorAndDelta()
    {
        TextTheme baseTheme = Typography.EnglishLike2018.Merge(Typography.Material2018().Black);
        AssertScaled(
            baseTheme,
            baseTheme.Apply(letterSpacingFactor: 2.0, letterSpacingDelta: 5.0),
            style => style.LetterSpacing);
    }

    [Fact]
    public void Apply_AppliesWordSpacingFactorAndDelta()
    {
        TextTheme theme = Typography.EnglishLike2018.Merge(Typography.Material2018().Black);
        TextTheme baseTheme = theme.CopyWith(
            displayLarge: theme.DisplayLarge!.CopyWith(wordSpacing: 1.0),
            displayMedium: theme.DisplayMedium!.CopyWith(wordSpacing: 1.0),
            displaySmall: theme.DisplaySmall!.CopyWith(wordSpacing: 1.0),
            headlineLarge: theme.HeadlineLarge!.CopyWith(wordSpacing: 1.0),
            headlineMedium: theme.HeadlineMedium!.CopyWith(wordSpacing: 1.0),
            headlineSmall: theme.HeadlineSmall!.CopyWith(wordSpacing: 1.0),
            titleLarge: theme.TitleLarge!.CopyWith(wordSpacing: 1.0),
            titleMedium: theme.TitleMedium!.CopyWith(wordSpacing: 1.0),
            titleSmall: theme.TitleSmall!.CopyWith(wordSpacing: 1.0),
            bodyLarge: theme.BodyLarge!.CopyWith(wordSpacing: 1.0),
            bodyMedium: theme.BodyMedium!.CopyWith(wordSpacing: 1.0),
            bodySmall: theme.BodySmall!.CopyWith(wordSpacing: 1.0),
            labelLarge: theme.LabelLarge!.CopyWith(wordSpacing: 1.0),
            labelMedium: theme.LabelMedium!.CopyWith(wordSpacing: 1.0),
            labelSmall: theme.LabelSmall!.CopyWith(wordSpacing: 1.0));
        AssertScaled(
            baseTheme,
            baseTheme.Apply(wordSpacingFactor: 2.0, wordSpacingDelta: 5.0),
            style => style.WordSpacing);
    }

    [Fact]
    public void Apply_AppliesHeightFactorAndDelta()
    {
        TextTheme baseTheme = Typography.EnglishLike2021.Merge(Typography.Material2021().Black);
        AssertScaled(
            baseTheme,
            baseTheme.Apply(heightFactor: 2.0, heightDelta: 5.0),
            style => style.Height);
    }

    [DebugOnlyFact]
    public void DebugFillProperties_ReportsNothingForTheDefault()
    {
        Assert.Empty(NonDefaultPropertyNames(ThemeData.Fallback.TextTheme));
    }

    [DebugOnlyFact]
    public void DebugFillProperties_ReportsCustomStyles()
    {
        var theme = new TextTheme(
            displayLarge: new TextStyle(FontSize: 40.0),
            bodyMedium: new TextStyle(Color: new Color(0xFF123456)));

        Assert.Equal(["displayLarge", "bodyMedium"], NonDefaultPropertyNames(theme));
    }

    [DebugOnlyFact]
    public void DebugFillProperties_DoesNotReportStylesThatMatchTheDefault()
    {
        var theme = new TextTheme(
            displayLarge: ThemeData.Fallback.TextTheme.DisplayLarge,
            bodyMedium: new TextStyle(Color: new Color(0xFF123456)));

        Assert.Equal(["bodyMedium"], NonDefaultPropertyNames(theme));
    }

    private static List<string> NonDefaultPropertyNames(IDiagnosticable value)
    {
        var builder = new DiagnosticPropertiesBuilder();
        value.DebugFillProperties(builder);
        return builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.Name!)
            .ToList();
    }

    private static void AssertScaled(TextTheme baseTheme, TextTheme scaled, Func<TextStyle, double?> value)
    {
        foreach ((TextStyle before, TextStyle after) in StylesForTheme(baseTheme).Zip(StylesForTheme(scaled)))
        {
            Assert.NotNull(value(before));
            Assert.Equal((value(before)!.Value * 2.0) + 5.0, value(after)!.Value, 1e-9);
        }
    }

    private static TextStyle[] StylesForTheme(TextTheme theme) =>
    [
        theme.DisplayLarge!, theme.DisplayMedium!, theme.DisplaySmall!,
        theme.HeadlineLarge!, theme.HeadlineMedium!, theme.HeadlineSmall!,
        theme.TitleLarge!, theme.TitleMedium!, theme.TitleSmall!,
        theme.BodyLarge!, theme.BodyMedium!, theme.BodySmall!,
        theme.LabelLarge!, theme.LabelMedium!, theme.LabelSmall!,
    ];
}
