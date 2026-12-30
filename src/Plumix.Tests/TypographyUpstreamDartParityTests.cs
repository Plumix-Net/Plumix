using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/typography_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TypographyUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Typography is defined for all target platforms")]
    public void TypographyIsDefinedForAllTargetPlatforms()
    {
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            var typography = Typography.Material2018(platform: platform);
            Assert.NotNull(typography);
            Assert.NotNull(typography.Black);
            Assert.NotNull(typography.White);
        }
    }

    [Fact(DisplayName = "Typography lerp special cases")]
    public void TypographyLerpSpecialCases()
    {
        var typography = new Typography();
        Assert.True(ReferenceEquals(Typography.Lerp(typography, typography, 0.5), typography));
    }

    [Fact(DisplayName = "Typography on non-Apple platforms defaults to the correct font")]
    public void TypographyOnNonApplePlatformsDefaultsToTheCorrectFont()
    {
        Assert.Equal("Roboto", Typography.Material2018().Black.TitleLarge!.FontFamily);
        Assert.Equal(
            "Roboto",
            Typography.Material2018(platform: TargetPlatform.Fuchsia).Black.TitleLarge!.FontFamily);
        Assert.Equal("Roboto", Typography.Material2018(platform: TargetPlatform.Linux).Black.TitleLarge!.FontFamily);
        Assert.Equal(
            new List<string> { "Ubuntu", "Adwaita Sans", "Cantarell", "DejaVu Sans", "Liberation Sans", "Arial" },
            Typography.Material2018(platform: TargetPlatform.Linux).Black.TitleLarge!.FontFamilyFallback);
        Assert.Equal(
            "Segoe UI",
            Typography.Material2018(platform: TargetPlatform.Windows).Black.TitleLarge!.FontFamily);
        Assert.Equal("Roboto", Typography.Material2018().White.TitleLarge!.FontFamily);
        Assert.Equal(
            "Roboto",
            Typography.Material2018(platform: TargetPlatform.Fuchsia).White.TitleLarge!.FontFamily);
        Assert.Equal("Roboto", Typography.Material2018(platform: TargetPlatform.Linux).White.TitleLarge!.FontFamily);
        Assert.Equal(
            new List<string> { "Ubuntu", "Adwaita Sans", "Cantarell", "DejaVu Sans", "Liberation Sans", "Arial" },
            Typography.Material2018(platform: TargetPlatform.Linux).White.TitleLarge!.FontFamilyFallback);
        Assert.Equal(
            "Segoe UI",
            Typography.Material2018(platform: TargetPlatform.Windows).White.TitleLarge!.FontFamily);
    }

    [Fact(DisplayName = "Typography on iOS defaults to the correct SF font family based on size")]
    public void TypographyOnIOSDefaultsToTheCorrectSFFontFamilyBasedOnSize()
    {
        var typography = Typography.Material2018(platform: TargetPlatform.IOS);
        foreach (var textTheme in ((TextTheme[])[typography.Black, typography.White]))
        {
            Assert.Equal("CupertinoSystemDisplay", textTheme.DisplayLarge!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.DisplayMedium!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.DisplaySmall!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.HeadlineLarge!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.HeadlineMedium!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.HeadlineSmall!.FontFamily);
            Assert.Equal("CupertinoSystemDisplay", textTheme.TitleLarge!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.TitleMedium!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.TitleSmall!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.BodyLarge!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.BodyMedium!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.BodySmall!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.LabelLarge!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.LabelMedium!.FontFamily);
            Assert.Equal("CupertinoSystemText", textTheme.LabelSmall!.FontFamily);
        }
    }

    [Fact(DisplayName = "Typography on macOS defaults to the system UI meta-font")]
    public void TypographyOnMacOSDefaultsToTheSystemUIMetaFont()
    {
        var typography = Typography.Material2018(platform: TargetPlatform.MacOS);
        foreach (var textTheme in ((TextTheme[])[typography.Black, typography.White]))
        {
            Assert.Equal(".AppleSystemUIFont", textTheme.DisplayLarge!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.DisplayMedium!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.DisplaySmall!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.HeadlineLarge!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.HeadlineMedium!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.HeadlineSmall!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.TitleLarge!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.TitleMedium!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.TitleSmall!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.BodyLarge!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.BodyMedium!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.BodySmall!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.LabelLarge!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.LabelMedium!.FontFamily);
            Assert.Equal(".AppleSystemUIFont", textTheme.LabelSmall!.FontFamily);
        }
    }

    [DebugOnlyFact(DisplayName = "Typography implements debugFillProperties")]
    public void TypographyImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        Typography.Material2014(
            black: Typography.BlackCupertino,
            white: Typography.WhiteCupertino,
            englishLike: Typography.EnglishLike2018,
            dense: Typography.Dense2018,
            tall: Typography.Tall2018).DebugFillProperties(builder);

        List<string> nonDefaultPropertyNames = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.Name!).ToList();

        Assert.Equal(new List<string> { "black", "white", "englishLike", "dense", "tall" }, nonDefaultPropertyNames);
    }

    [DebugOnlyFact(DisplayName = "Default Typography debugFillProperties")]
    public void DefaultTypographyDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        ThemeData.Fallback.Typography.DebugFillProperties(builder);

        List<string> nonDefaultPropertyNames = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.Name!).ToList();

        Assert.Empty(nonDefaultPropertyNames);
    }

    [Fact(DisplayName = "Can lerp between different typographies")]
    public void CanLerpBetweenDifferentTypographies()
    {
        List<Typography> all = [
            ..Enum.GetValues<TargetPlatform>().Select(platform => Typography.Material2014(platform: platform)),
            ..Enum.GetValues<TargetPlatform>().Select(platform => Typography.Material2018(platform: platform)),
            ..Enum.GetValues<TargetPlatform>().Select(platform => Typography.Material2021(platform: platform))
        ];

        foreach (var fromTypography in all)
        {
            foreach (var toTypography in all)
            {
                Typography.Lerp(fromTypography, toTypography, 0.5);
            }
        }
    }

    [Fact(DisplayName = "englishLike2018 TextTheme matches Material Design spec")]
    public void EnglishLike2018TextThemeMatchesMaterialDesignSpec()
    {
        // Check the default material text theme against the style values
        // shown https://material.io/design/typography/#type-scale.
        TextTheme theme = Typography.EnglishLike2018.Merge(Typography.BlackMountainView);
        FontWeight light = FontWeight.W300;
        FontWeight regular = FontWeight.W400;
        FontWeight medium = FontWeight.W500;

        // Display Large Roboto light 96 -1.5
        Assert.Equal("Roboto", theme.DisplayLarge!.FontFamily);
        Assert.Equal(light, theme.DisplayLarge!.FontWeight);
        Assert.Equal(96.0, theme.DisplayLarge!.FontSize);
        Assert.Equal(-1.5, theme.DisplayLarge!.LetterSpacing);

        // Display Medium Roboto light 60 -0.5
        Assert.Equal("Roboto", theme.DisplayMedium!.FontFamily);
        Assert.Equal(light, theme.DisplayMedium!.FontWeight);
        Assert.Equal(60.0, theme.DisplayMedium!.FontSize);
        Assert.Equal(-0.5, theme.DisplayMedium!.LetterSpacing);

        // Display Small Roboto regular 48 0
        Assert.Equal("Roboto", theme.DisplaySmall!.FontFamily);
        Assert.Equal(regular, theme.DisplaySmall!.FontWeight);
        Assert.Equal(48.0, theme.DisplaySmall!.FontSize);
        Assert.Equal(0.0, theme.DisplaySmall!.LetterSpacing);

        // Headline Large (from Material 3 for backwards compatibility) Roboto regular 40 0.25
        Assert.Equal("Roboto", theme.HeadlineLarge!.FontFamily);
        Assert.Equal(regular, theme.HeadlineLarge!.FontWeight);
        Assert.Equal(40.0, theme.HeadlineLarge!.FontSize);
        Assert.Equal(0.25, theme.HeadlineLarge!.LetterSpacing);

        // Headline Medium Roboto regular 34 0.25
        Assert.Equal("Roboto", theme.HeadlineMedium!.FontFamily);
        Assert.Equal(regular, theme.HeadlineMedium!.FontWeight);
        Assert.Equal(34.0, theme.HeadlineMedium!.FontSize);
        Assert.Equal(0.25, theme.HeadlineMedium!.LetterSpacing);

        // Headline Small Roboto regular 24 0
        Assert.Equal("Roboto", theme.HeadlineSmall!.FontFamily);
        Assert.Equal(regular, theme.HeadlineSmall!.FontWeight);
        Assert.Equal(24.0, theme.HeadlineSmall!.FontSize);
        Assert.Equal(0.0, theme.HeadlineSmall!.LetterSpacing);

        // Title Large Roboto medium 20 0.15
        Assert.Equal("Roboto", theme.TitleLarge!.FontFamily);
        Assert.Equal(medium, theme.TitleLarge!.FontWeight);
        Assert.Equal(20.0, theme.TitleLarge!.FontSize);
        Assert.Equal(0.15, theme.TitleLarge!.LetterSpacing);

        // Title Medium Roboto regular 16 0.15
        Assert.Equal("Roboto", theme.TitleMedium!.FontFamily);
        Assert.Equal(regular, theme.TitleMedium!.FontWeight);
        Assert.Equal(16.0, theme.TitleMedium!.FontSize);
        Assert.Equal(0.15, theme.TitleMedium!.LetterSpacing);

        // Title Small Roboto medium 14 0.1
        Assert.Equal("Roboto", theme.TitleSmall!.FontFamily);
        Assert.Equal(medium, theme.TitleSmall!.FontWeight);
        Assert.Equal(14.0, theme.TitleSmall!.FontSize);
        Assert.Equal(0.1, theme.TitleSmall!.LetterSpacing);

        // Body Large Roboto regular 16 0.5
        Assert.Equal("Roboto", theme.BodyLarge!.FontFamily);
        Assert.Equal(regular, theme.BodyLarge!.FontWeight);
        Assert.Equal(16.0, theme.BodyLarge!.FontSize);
        Assert.Equal(0.5, theme.BodyLarge!.LetterSpacing);

        // Body Medium Roboto regular 14 0.25
        Assert.Equal("Roboto", theme.BodyMedium!.FontFamily);
        Assert.Equal(regular, theme.BodyMedium!.FontWeight);
        Assert.Equal(14.0, theme.BodyMedium!.FontSize);
        Assert.Equal(0.25, theme.BodyMedium!.LetterSpacing);

        // Body Small Roboto regular 12 0.4
        Assert.Equal("Roboto", theme.BodySmall!.FontFamily);
        Assert.Equal(regular, theme.BodySmall!.FontWeight);
        Assert.Equal(12.0, theme.BodySmall!.FontSize);
        Assert.Equal(0.4, theme.BodySmall!.LetterSpacing);

        // Label Large Roboto medium 14 1.25
        Assert.Equal("Roboto", theme.LabelLarge!.FontFamily);
        Assert.Equal(medium, theme.LabelLarge!.FontWeight);
        Assert.Equal(14.0, theme.LabelLarge!.FontSize);
        Assert.Equal(1.25, theme.LabelLarge!.LetterSpacing);

        // Label Medium (from Material 3 for backwards compatibility) Roboto regular 11 1.5
        Assert.Equal("Roboto", theme.LabelMedium!.FontFamily);
        Assert.Equal(regular, theme.LabelMedium!.FontWeight);
        Assert.Equal(11.0, theme.LabelMedium!.FontSize);
        Assert.Equal(1.5, theme.LabelMedium!.LetterSpacing);

        // Label Small Roboto regular 10 1.5
        Assert.Equal("Roboto", theme.LabelSmall!.FontFamily);
        Assert.Equal(regular, theme.LabelSmall!.FontWeight);
        Assert.Equal(10.0, theme.LabelSmall!.FontSize);
        Assert.Equal(1.5, theme.LabelSmall!.LetterSpacing);
    }

    [Fact(DisplayName = "englishLike2021 TextTheme matches Material Design 3 spec")]
    public void EnglishLike2021TextThemeMatchesMaterialDesign3Spec()
    {
        // Check the default material text theme against the style values
        // shown https://m3.material.io/styles/typography/tokens.
        //
        // This may need to be updated if the token values change.
        TextTheme theme = Typography.EnglishLike2021.Merge(Typography.BlackMountainView);

        // Display large
        Assert.Equal("Roboto", theme.DisplayLarge!.FontFamily);
        Assert.Equal(57.0, theme.DisplayLarge!.FontSize);
        Assert.Equal(FontWeight.W400, theme.DisplayLarge!.FontWeight);
        Assert.Equal(-0.25, theme.DisplayLarge!.LetterSpacing);
        Assert.Equal(1.12, theme.DisplayLarge!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.DisplayLarge!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.DisplayLarge!.LeadingDistribution);

        // Display medium
        Assert.Equal("Roboto", theme.DisplayMedium!.FontFamily);
        Assert.Equal(45.0, theme.DisplayMedium!.FontSize);
        Assert.Equal(FontWeight.W400, theme.DisplayMedium!.FontWeight);
        Assert.Equal(0.0, theme.DisplayMedium!.LetterSpacing);
        Assert.Equal(1.16, theme.DisplayMedium!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.DisplayMedium!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.DisplayMedium!.LeadingDistribution);

        // Display small
        Assert.Equal("Roboto", theme.DisplaySmall!.FontFamily);
        Assert.Equal(36.0, theme.DisplaySmall!.FontSize);
        Assert.Equal(FontWeight.W400, theme.DisplaySmall!.FontWeight);
        Assert.Equal(0.0, theme.DisplaySmall!.LetterSpacing);
        Assert.Equal(1.22, theme.DisplaySmall!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.DisplaySmall!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.DisplaySmall!.LeadingDistribution);

        // Headline large
        Assert.Equal("Roboto", theme.HeadlineLarge!.FontFamily);
        Assert.Equal(32.0, theme.HeadlineLarge!.FontSize);
        Assert.Equal(FontWeight.W400, theme.HeadlineLarge!.FontWeight);
        Assert.Equal(0.0, theme.HeadlineLarge!.LetterSpacing);
        Assert.Equal(1.25, theme.HeadlineLarge!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.HeadlineLarge!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.HeadlineLarge!.LeadingDistribution);

        // Headline medium
        Assert.Equal("Roboto", theme.HeadlineMedium!.FontFamily);
        Assert.Equal(28.0, theme.HeadlineMedium!.FontSize);
        Assert.Equal(FontWeight.W400, theme.HeadlineMedium!.FontWeight);
        Assert.Equal(0.0, theme.HeadlineMedium!.LetterSpacing);
        Assert.Equal(1.29, theme.HeadlineMedium!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.HeadlineMedium!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.HeadlineMedium!.LeadingDistribution);

        // Headline small
        Assert.Equal("Roboto", theme.HeadlineSmall!.FontFamily);
        Assert.Equal(24.0, theme.HeadlineSmall!.FontSize);
        Assert.Equal(FontWeight.W400, theme.HeadlineSmall!.FontWeight);
        Assert.Equal(0.0, theme.HeadlineSmall!.LetterSpacing);
        Assert.Equal(1.33, theme.HeadlineSmall!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.HeadlineSmall!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.HeadlineSmall!.LeadingDistribution);

        // Title large
        Assert.Equal("Roboto", theme.TitleLarge!.FontFamily);
        Assert.Equal(22.0, theme.TitleLarge!.FontSize);
        Assert.Equal(FontWeight.W400, theme.TitleLarge!.FontWeight);
        Assert.Equal(0.0, theme.TitleLarge!.LetterSpacing);
        Assert.Equal(1.27, theme.TitleLarge!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.TitleLarge!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.TitleLarge!.LeadingDistribution);

        // Title medium
        Assert.Equal("Roboto", theme.TitleMedium!.FontFamily);
        Assert.Equal(16.0, theme.TitleMedium!.FontSize);
        Assert.Equal(FontWeight.W500, theme.TitleMedium!.FontWeight);
        Assert.Equal(0.15, theme.TitleMedium!.LetterSpacing);
        Assert.Equal(1.50, theme.TitleMedium!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.TitleMedium!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.TitleMedium!.LeadingDistribution);

        // Title small
        Assert.Equal("Roboto", theme.TitleSmall!.FontFamily);
        Assert.Equal(14.0, theme.TitleSmall!.FontSize);
        Assert.Equal(FontWeight.W500, theme.TitleSmall!.FontWeight);
        Assert.Equal(0.1, theme.TitleSmall!.LetterSpacing);
        Assert.Equal(1.43, theme.TitleSmall!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.TitleSmall!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.TitleSmall!.LeadingDistribution);

        // Label large
        Assert.Equal("Roboto", theme.LabelLarge!.FontFamily);
        Assert.Equal(14.0, theme.LabelLarge!.FontSize);
        Assert.Equal(FontWeight.W500, theme.LabelLarge!.FontWeight);
        Assert.Equal(0.1, theme.LabelLarge!.LetterSpacing);
        Assert.Equal(1.43, theme.LabelLarge!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.LabelLarge!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.LabelLarge!.LeadingDistribution);

        // Label medium
        Assert.Equal("Roboto", theme.LabelMedium!.FontFamily);
        Assert.Equal(12.0, theme.LabelMedium!.FontSize);
        Assert.Equal(FontWeight.W500, theme.LabelMedium!.FontWeight);
        Assert.Equal(0.5, theme.LabelMedium!.LetterSpacing);
        Assert.Equal(1.33, theme.LabelMedium!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.LabelMedium!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.LabelMedium!.LeadingDistribution);

        // Label small
        Assert.Equal("Roboto", theme.LabelSmall!.FontFamily);
        Assert.Equal(11.0, theme.LabelSmall!.FontSize);
        Assert.Equal(FontWeight.W500, theme.LabelSmall!.FontWeight);
        Assert.Equal(0.5, theme.LabelSmall!.LetterSpacing);
        Assert.Equal(1.45, theme.LabelSmall!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.LabelSmall!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.LabelSmall!.LeadingDistribution);

        // Body large
        Assert.Equal("Roboto", theme.BodyLarge!.FontFamily);
        Assert.Equal(16.0, theme.BodyLarge!.FontSize);
        Assert.Equal(FontWeight.W400, theme.BodyLarge!.FontWeight);
        Assert.Equal(0.5, theme.BodyLarge!.LetterSpacing);
        Assert.Equal(1.50, theme.BodyLarge!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.BodyLarge!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.BodyLarge!.LeadingDistribution);

        // Body medium
        Assert.Equal("Roboto", theme.BodyMedium!.FontFamily);
        Assert.Equal(14.0, theme.BodyMedium!.FontSize);
        Assert.Equal(FontWeight.W400, theme.BodyMedium!.FontWeight);
        Assert.Equal(0.25, theme.BodyMedium!.LetterSpacing);
        Assert.Equal(1.43, theme.BodyMedium!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.BodyMedium!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.BodyMedium!.LeadingDistribution);

        // Body small
        Assert.Equal("Roboto", theme.BodySmall!.FontFamily);
        Assert.Equal(12.0, theme.BodySmall!.FontSize);
        Assert.Equal(FontWeight.W400, theme.BodySmall!.FontWeight);
        Assert.Equal(0.4, theme.BodySmall!.LetterSpacing);
        Assert.Equal(1.33, theme.BodySmall!.Height);
        Assert.Equal(TextBaseline.Alphabetic, theme.BodySmall!.TextBaseline);
        Assert.Equal(TextLeadingDistribution.Even, theme.BodySmall!.LeadingDistribution);
    }

    [Fact(DisplayName = "Default M3 light textTheme styles all use onSurface")]
    public void DefaultM3LightTextThemeStylesAllUseOnSurface()
    {
        var theme = new ThemeData();
        TextTheme textTheme = theme.TextTheme;
        Color dark = theme.ColorScheme.OnSurface;
        Assert.Equal(dark, textTheme.DisplayLarge!.Color);
        Assert.Equal(dark, textTheme.DisplayMedium!.Color);
        Assert.Equal(dark, textTheme.DisplaySmall!.Color);
        Assert.Equal(dark, textTheme.HeadlineLarge!.Color);
        Assert.Equal(dark, textTheme.HeadlineMedium!.Color);
        Assert.Equal(dark, textTheme.HeadlineSmall!.Color);
        Assert.Equal(dark, textTheme.TitleLarge!.Color);
        Assert.Equal(dark, textTheme.TitleMedium!.Color);
        Assert.Equal(dark, textTheme.TitleSmall!.Color);
        Assert.Equal(dark, textTheme.BodyLarge!.Color);
        Assert.Equal(dark, textTheme.BodyMedium!.Color);
        Assert.Equal(dark, textTheme.BodySmall!.Color);
        Assert.Equal(dark, textTheme.LabelLarge!.Color);
        Assert.Equal(dark, textTheme.LabelMedium!.Color);
        Assert.Equal(dark, textTheme.LabelSmall!.Color);
    }

    [Fact(DisplayName = "Default M3 dark textTheme styles all use onSurface")]
    public void DefaultM3DarkTextThemeStylesAllUseOnSurface()
    {
        var theme = new ThemeData(brightness: Brightness.Dark);
        TextTheme textTheme = theme.TextTheme;
        Color light = theme.ColorScheme.OnSurface;
        Assert.Equal(light, textTheme.DisplayLarge!.Color);
        Assert.Equal(light, textTheme.DisplayMedium!.Color);
        Assert.Equal(light, textTheme.DisplaySmall!.Color);
        Assert.Equal(light, textTheme.HeadlineLarge!.Color);
        Assert.Equal(light, textTheme.HeadlineMedium!.Color);
        Assert.Equal(light, textTheme.HeadlineSmall!.Color);
        Assert.Equal(light, textTheme.TitleLarge!.Color);
        Assert.Equal(light, textTheme.TitleMedium!.Color);
        Assert.Equal(light, textTheme.TitleSmall!.Color);
        Assert.Equal(light, textTheme.BodyLarge!.Color);
        Assert.Equal(light, textTheme.BodyMedium!.Color);
        Assert.Equal(light, textTheme.BodySmall!.Color);
        Assert.Equal(light, textTheme.LabelLarge!.Color);
        Assert.Equal(light, textTheme.LabelMedium!.Color);
        Assert.Equal(light, textTheme.LabelSmall!.Color);
    }

    private static readonly TextTheme Custom = new TextTheme(bodyMedium: new TextStyle(
        FontFamily: "Custom",
        Color: new Color(0xFFFF0000),
        DecorationColor: new Color(0xFF00FF00)));

    // group('Typography.material2025')

    private static readonly ColorScheme LightScheme =
        ColorScheme.Light(onSurface: new Color(0xFF000001), surface: new Color(0xFFFFFFF1));

    private static readonly ColorScheme DarkScheme =
        ColorScheme.Dark(onSurface: new Color(0xFFFFFFF2), surface: new Color(0xFF000002));

    // Each pair of corresponding material2021 and material2025 text themes.
    private static IEnumerable<(TextTheme M3, TextTheme M3E)> TextThemePairs()
    {
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            foreach (ColorScheme colorScheme in new[] { LightScheme, DarkScheme })
            {
                var m3 = Typography.Material2021(platform: platform, colorScheme: colorScheme);
                var m3e = Typography.Material2025(platform: platform, colorScheme: colorScheme);
                yield return (m3.Black, m3e.Black);
                yield return (m3.White, m3e.White);
                yield return (m3.EnglishLike, m3e.EnglishLike);
                yield return (m3.Dense, m3e.Dense);
                yield return (m3.Tall, m3e.Tall);
            }
        }
    }

    [Fact(DisplayName = "Typography.material2025 matches material2021 baseline styles")]
    public void Material2025MatchesMaterial2021BaselineStyles()
    {
        foreach ((TextTheme m3, TextTheme m3e) in TextThemePairs())
        {
            List<TextStyle?> m3Baseline = TextThemeStyleLists.Baseline(m3);
            Assert.All(m3Baseline, Assert.NotNull);
            // TextStyle equality ignores debugLabel, which differs between
            // the two versions.
            Assert.Equal(m3Baseline, TextThemeStyleLists.Baseline(m3e));
        }
    }

    [Fact(DisplayName = "Typography.material2025 adds emphasized styles that material2021 does not have")]
    public void Material2025AddsEmphasizedStylesThatMaterial2021DoesNotHave()
    {
        foreach ((TextTheme m3, TextTheme m3e) in TextThemePairs())
        {
            Assert.All(TextThemeStyleLists.Emphasized(m3), Assert.Null);
            Assert.All(TextThemeStyleLists.Emphasized(m3e), Assert.NotNull);
        }
    }

    [Fact(DisplayName = "Typography.material2025 emphasized styles inherit the font of their baseline style")]
    public void EmphasizedStylesInheritTheFontOfTheirBaselineStyle()
    {
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            var typography = Typography.Material2025(platform: platform);
            foreach (TextTheme theme in new[] { typography.Black, typography.White })
            {
                Assert.Equal(TextThemeStyleLists.Baseline(theme), TextThemeStyleLists.Emphasized(theme));
            }
        }
    }

    [Fact(DisplayName =
        "Typography.material2025 emphasized geometry matches the baseline geometry with a heavier weight")]
    public void EmphasizedGeometryMatchesTheBaselineGeometryWithAHeavierWeight()
    {
        foreach (TextTheme theme in new[] { Typography.EnglishLike2025, Typography.Dense2025, Typography.Tall2025 })
        {
            List<TextStyle?> baseline = TextThemeStyleLists.Baseline(theme);
            List<TextStyle?> emphasized = TextThemeStyleLists.Emphasized(theme);
            for (int i = 0; i < baseline.Count; i++)
            {
                TextStyle style = baseline[i]!;
                TextStyle emphasizedStyle = emphasized[i]!;
                Assert.Equal(style.FontSize, emphasizedStyle.FontSize);
                Assert.Equal(style.Height, emphasizedStyle.Height);
                Assert.Equal(style.LetterSpacing, emphasizedStyle.LetterSpacing);
                Assert.Equal(style.TextBaseline, emphasizedStyle.TextBaseline);
                Assert.Equal(style.LeadingDistribution, emphasizedStyle.LeadingDistribution);
                Assert.True(
                    emphasizedStyle.FontWeight!.Value.Value > style.FontWeight!.Value.Value,
                    emphasizedStyle.DebugLabel);
            }
        }
    }

    [Fact(DisplayName =
        "Typography.material2025 englishLike2025 emphasized styles match Material 3 Expressive spec")]
    public void EnglishLike2025EmphasizedStylesMatchMaterial3ExpressiveSpec()
    {
        TextTheme theme = Typography.EnglishLike2025;
        Assert.Equal(FontWeight.W500, theme.DisplayLargeEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W500, theme.HeadlineMediumEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W500, theme.TitleLargeEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W700, theme.TitleMediumEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W700, theme.TitleSmallEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W500, theme.BodyLargeEmphasized!.FontWeight);
        Assert.Equal(FontWeight.W700, theme.LabelLargeEmphasized!.FontWeight);
        Assert.Equal(11.0, theme.LabelSmallEmphasized!.FontSize);
        Assert.Equal(1.45, theme.LabelSmallEmphasized!.Height);
    }

    [DebugOnlyFact(DisplayName = "Typography.material2025 styles have their Dart debug labels")]
    public void Material2025StylesHaveTheirDartDebugLabels()
    {
        Assert.Equal(
            "englishLike labelSmallEmphasized 2025",
            Typography.EnglishLike2025.LabelSmallEmphasized!.DebugLabel);
        Assert.Equal("mountainView bodyLarge", Typography.MountainView.BodyLarge!.DebugLabel);
    }

    [Fact(DisplayName = "Typography.material2025 colors black and white text themes from the colorScheme")]
    public void Material2025ColorsBlackAndWhiteTextThemesFromTheColorScheme()
    {
        static void ExpectUniform(TextTheme theme, Color color)
        {
            foreach (TextStyle? style in
                TextThemeStyleLists.Baseline(theme).Concat(TextThemeStyleLists.Emphasized(theme)))
            {
                Assert.Equal(color, style!.Color);
                Assert.Equal(color, style.DecorationColor);
            }
        }

        var light = Typography.Material2025(colorScheme: LightScheme);
        ExpectUniform(light.Black, LightScheme.OnSurface);
        ExpectUniform(light.White, LightScheme.Surface);

        var dark = Typography.Material2025(colorScheme: DarkScheme);
        ExpectUniform(dark.Black, DarkScheme.Surface);
        ExpectUniform(dark.White, DarkScheme.OnSurface);
    }

    [Fact(DisplayName = "Typography.material2025 defaults the typeface based on the platform")]
    public void Material2025DefaultsTheTypefaceBasedOnThePlatform()
    {
        var expected = new Dictionary<TargetPlatform, TextTheme>
        {
            [TargetPlatform.Android] = Typography.MountainView,
            [TargetPlatform.Fuchsia] = Typography.MountainView,
            [TargetPlatform.IOS] = Typography.Cupertino,
            [TargetPlatform.Linux] = Typography.Helsinki,
            [TargetPlatform.MacOS] = Typography.RedwoodCity,
            [TargetPlatform.Windows] = Typography.Redmond,
        };
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            List<TextStyle?> actual =
                TextThemeStyleLists.Baseline(Typography.Material2025(platform: platform).Black);
            List<TextStyle?> typeface = TextThemeStyleLists.Baseline(expected[platform]);
            for (int i = 0; i < actual.Count; i++)
            {
                Assert.Null(typeface[i]!.Color);
                Assert.Equal(typeface[i]!.FontFamily, actual[i]!.FontFamily);
                Assert.Equal(typeface[i]!.FontFamilyFallback, actual[i]!.FontFamilyFallback);
            }
        }
    }

    [Fact(DisplayName = "Typography.material2025 uses the provided typeface for non-color properties")]
    public void Material2025UsesTheProvidedTypefaceForNonColorProperties()
    {
        TextTheme typeface = Custom.Merge(new TextTheme(
            titleMedium: new TextStyle(FontFamily: "CustomTitle"),
            titleMediumEmphasized: new TextStyle(FontFamily: "CustomEmphasized")));

        // The typeface takes precedence over the platform's typeface.
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            Assert.Equal(
                "Custom",
                Typography.Material2025(platform: platform, typeface: typeface).Black.BodyMedium!.FontFamily);
        }

        // The typeface is used even when platform is null.
        var typography = Typography.Material2025(platform: null, colorScheme: LightScheme, typeface: typeface);

        Assert.Equal("Custom", typography.Black.BodyMedium!.FontFamily);
        Assert.Equal(LightScheme.OnSurface, typography.Black.BodyMedium!.Color);
        Assert.Equal(LightScheme.OnSurface, typography.Black.BodyMedium!.DecorationColor);
        Assert.Equal("Custom", typography.White.BodyMedium!.FontFamily);
        Assert.Equal(LightScheme.Surface, typography.White.BodyMedium!.Color);
        Assert.Equal(LightScheme.Surface, typography.White.BodyMedium!.DecorationColor);

        // A null emphasized style falls back to its baseline style.
        Assert.Equal("Custom", typography.Black.BodyMediumEmphasized!.FontFamily);
        Assert.Equal(LightScheme.OnSurface, typography.Black.BodyMediumEmphasized!.Color);
        // A provided emphasized style is kept, even when its baseline style is
        // also provided.
        Assert.Equal("CustomTitle", typography.Black.TitleMedium!.FontFamily);
        Assert.Equal("CustomEmphasized", typography.Black.TitleMediumEmphasized!.FontFamily);
        Assert.Equal(LightScheme.OnSurface, typography.Black.TitleMediumEmphasized!.Color);
        // Styles that are null in both the baseline and emphasized variants stay null.
        Assert.Null(typography.Black.BodyLarge);
        Assert.Null(typography.Black.BodyLargeEmphasized);
    }

    [Fact(DisplayName = "Typography.material2025 needs a platform or a typeface")]
    public void Material2025NeedsAPlatformOrATypeface()
    {
        Assert.Throws<ArgumentException>(() => Typography.Material2025(platform: null));
    }

    [Fact(DisplayName = "Typography.material2025 uses the provided geometry text themes")]
    public void Material2025UsesTheProvidedGeometryTextThemes()
    {
        var englishLike = new TextTheme(bodyMedium: new TextStyle(FontSize: 1.0));
        var dense = new TextTheme(bodyMedium: new TextStyle(FontSize: 2.0));
        var tall = new TextTheme(bodyMedium: new TextStyle(FontSize: 3.0));

        var typography = Typography.Material2025(englishLike: englishLike, dense: dense, tall: tall);
        Assert.Equal(englishLike, typography.EnglishLike);
        Assert.Equal(dense, typography.Dense);
        Assert.Equal(tall, typography.Tall);

        var defaults = Typography.Material2025();
        Assert.Equal(Typography.EnglishLike2025, defaults.EnglishLike);
        Assert.Equal(Typography.Dense2025, defaults.Dense);
        Assert.Equal(Typography.Tall2025, defaults.Tall);
    }

    [Fact(DisplayName = "Typography.material2025 is not the default ThemeData typography")]
    public void Material2025IsNotTheDefaultThemeDataTypography()
    {
        var theme = new ThemeData();
        Assert.Equal(Typography.Material2021(colorScheme: theme.ColorScheme), theme.Typography);
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            var platformTheme = new ThemeData(platform: platform);
            Assert.Equal(
                Typography.Material2021(platform: platform, colorScheme: platformTheme.ColorScheme),
                platformTheme.Typography);
            Assert.All(TextThemeStyleLists.Emphasized(platformTheme.TextTheme), Assert.Null);
        }
    }

    [Fact(DisplayName =
        "Typography.material2025 provides emphasized styles when used as the ThemeData typography")]
    public void Material2025ProvidesEmphasizedStylesWhenUsedAsTheThemeDataTypography()
    {
        var colorScheme = ColorScheme.FromSeed(seedColor: new Color(0xFF6750A4));
        var theme = new ThemeData(
            colorScheme: colorScheme,
            typography: Typography.Material2025(colorScheme: colorScheme));

        // Geometry is merged into the text theme when it is localized.
        TextTheme textTheme = ThemeData.Localize(theme, theme.Typography.EnglishLike).TextTheme;
        foreach (TextStyle? style in TextThemeStyleLists.Emphasized(textTheme))
        {
            Assert.NotNull(style);
            Assert.Equal(theme.ColorScheme.OnSurface, style.Color);
            Assert.Equal("Roboto", style.FontFamily);
        }

        Assert.Equal(16.0, textTheme.TitleMediumEmphasized!.FontSize);
        Assert.Equal(FontWeight.W700, textTheme.TitleMediumEmphasized!.FontWeight);
    }

    [Fact(DisplayName = "Typography.material2025 default ThemeData keeps a custom baseline TextTheme unchanged")]
    public void DefaultThemeDataKeepsACustomBaselineTextThemeUnchanged()
    {
        // Regression test for https://github.com/flutter/flutter/issues/198069.
        TextTheme baselineTextTheme = Typography.Material2021().Black
            .Merge(Typography.EnglishLike2021)
            .Apply(fontFamily: "Custom");
        Assert.Equal(baselineTextTheme, new ThemeData(textTheme: baselineTextTheme).TextTheme);
    }

    [Fact(DisplayName = "Typography.material2025 lerps to and from material2021")]
    public void Material2025LerpsToAndFromMaterial2021()
    {
        var m3 = Typography.Material2021(colorScheme: LightScheme);
        var m3e = Typography.Material2025(colorScheme: LightScheme);

        foreach (double t in new[] { 0.0, 0.25, 0.5, 0.75, 1.0 })
        {
            foreach ((Typography a, Typography b) in new[] { (m3, m3e), (m3e, m3) })
            {
                var lerped = Typography.Lerp(a, b, t);
                // The baseline styles are identical, so they are unchanged by lerping.
                Assert.Equal(TextThemeStyleLists.Baseline(m3.Black), TextThemeStyleLists.Baseline(lerped.Black));
                Assert.Equal(TextThemeStyleLists.Baseline(m3.White), TextThemeStyleLists.Baseline(lerped.White));
                Assert.Equal(
                    TextThemeStyleLists.Baseline(m3.EnglishLike),
                    TextThemeStyleLists.Baseline(lerped.EnglishLike));
            }
        }

        // Emphasized styles animate between null and the material2025 styles.
        Assert.Equal(
            TextThemeStyleLists.Emphasized(m3e.EnglishLike),
            TextThemeStyleLists.Emphasized(Typography.Lerp(m3, m3e, 1.0).EnglishLike));
        Assert.Equal(
            TextThemeStyleLists.Emphasized(m3e.EnglishLike),
            TextThemeStyleLists.Emphasized(Typography.Lerp(m3e, m3, 0.0).EnglishLike));
    }

    [Fact(DisplayName = "Typography.material2025 ThemeData lerps to and from material2021")]
    public void ThemeDataLerpsToAndFromMaterial2021()
    {
        var m3Theme = new ThemeData(typography: Typography.Material2021());
        var m3eTheme = new ThemeData(typography: Typography.Material2025());

        foreach (double t in new[] { 0.0, 0.25, 0.5, 0.75, 1.0 })
        {
            Assert.Equal(
                TextThemeStyleLists.Baseline(m3Theme.TextTheme),
                TextThemeStyleLists.Baseline(ThemeData.Lerp(m3Theme, m3eTheme, t).TextTheme));
        }

        Assert.Equal(
            TextThemeStyleLists.Emphasized(m3eTheme.TextTheme),
            TextThemeStyleLists.Emphasized(ThemeData.Lerp(m3Theme, m3eTheme, 1.0).TextTheme));
    }

    [Fact(DisplayName =
        "Typography.material2025 ThemeData.textTheme overrides do not apply to emphasized styles")]
    public void ThemeDataTextThemeOverridesDoNotApplyToEmphasizedStyles()
    {
        // ThemeData merges a custom text theme field by field, so overriding a
        // baseline style does not change its emphasized variant.
        var customTextTheme = new ThemeData(
            typography: Typography.Material2025(),
            textTheme: new TextTheme(bodyMedium: new TextStyle(FontFamily: "Custom")));
        Assert.Equal("Custom", customTextTheme.TextTheme.BodyMedium!.FontFamily);
        Assert.Equal("Roboto", customTextTheme.TextTheme.BodyMediumEmphasized!.FontFamily);
    }

    [Fact(DisplayName =
        "Typography.material2025 ThemeData fontFamily and fontFamilyFallback apply to emphasized styles")]
    public void ThemeDataFontFamilyAndFontFamilyFallbackApplyToEmphasizedStyles()
    {
        string[] fontFamilyFallback = ["CustomFallback1", "CustomFallback2"];
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            var theme = new ThemeData(
                platform: platform,
                typography: Typography.Material2025(platform: platform),
                fontFamily: "Custom",
                fontFamilyFallback: fontFamilyFallback);
            foreach (TextStyle? style in TextThemeStyleLists.Baseline(theme.TextTheme)
                .Concat(TextThemeStyleLists.Emphasized(theme.TextTheme)))
            {
                Assert.Equal("Custom", style!.FontFamily);
                Assert.Equal(fontFamilyFallback, style.FontFamilyFallback!);
            }
        }
    }
}
