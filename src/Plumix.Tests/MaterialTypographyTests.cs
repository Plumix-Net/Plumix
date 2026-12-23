using Plumix.Foundation;
using Plumix.Material;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/typography.dart
// Ports the Typography.material2021 and debugFillProperties tests of material_ui/test/typography_test.dart.
public sealed class MaterialTypographyTests
{
    private static readonly Color OnSurface = new(0xFF000001);
    private static readonly Color Surface = new(0xFFFFFFF1);

    private static ColorScheme LightScheme => ColorScheme.Light(onSurface: OnSurface, surface: Surface);

    private static TextTheme Custom => new(
        bodyMedium: new TextStyle(
            FontFamily: "Custom",
            Color: new Color(0xFFFF0000),
            DecorationColor: new Color(0xFF00FF00)));

    [DebugOnlyFact]
    public void DebugFillProperties_ReportsEveryCustomTheme()
    {
        var typography = new Typography(
            black: new TextTheme(),
            white: new TextTheme(),
            englishLike: new TextTheme(),
            dense: new TextTheme(),
            tall: new TextTheme());

        Assert.Equal(["black", "white", "englishLike", "dense", "tall"], NonDefaultPropertyNames(typography));
    }

    [DebugOnlyFact]
    public void DebugFillProperties_ReportsNothingForTheDefault()
    {
        Assert.Empty(NonDefaultPropertyNames(ThemeData.Fallback.Typography));
    }

    [Fact]
    public void Material2021_KeepsNonColorPropertiesButReplacesColorsFromTheColorScheme()
    {
        Typography typography = Typography.Material2021(
            colorScheme: LightScheme,
            black: Custom,
            white: Custom);

        Assert.Equal("Custom", typography.Black.BodyMedium!.FontFamily);
        Assert.Equal(OnSurface, typography.Black.BodyMedium.Color);
        Assert.Equal(OnSurface, typography.Black.BodyMedium.DecorationColor);
        Assert.Equal("Custom", typography.White.BodyMedium!.FontFamily);
        Assert.Equal(Surface, typography.White.BodyMedium.Color);
        Assert.Equal(Surface, typography.White.BodyMedium.DecorationColor);
    }

    [Fact]
    public void Material2021_CopyWithCustomizesColorsInstead()
    {
        Typography baseTypography = Typography.Material2021(colorScheme: LightScheme);
        Typography typography = baseTypography.CopyWith(
            black: baseTypography.Black.Merge(Custom),
            white: baseTypography.White.Merge(Custom));

        Assert.Equal("Custom", typography.Black.BodyMedium!.FontFamily);
        Assert.Equal(new Color(0xFFFF0000), typography.Black.BodyMedium.Color);
        Assert.Equal(new Color(0xFFFF0000), typography.White.BodyMedium!.Color);
        // Styles that are not overridden keep the generated values.
        Assert.Equal("Roboto", typography.Black.BodyLarge!.FontFamily);
        Assert.Equal(OnSurface, typography.Black.BodyLarge.Color);
    }

    [Fact]
    public void Material2021_ColorsBlackAndWhiteTextThemesFromTheColorScheme()
    {
        var darkOnSurface = new Color(0xFFFFFFF2);
        var darkSurface = new Color(0xFF000002);

        Typography light = Typography.Material2021(colorScheme: LightScheme);
        AssertUniform(light.Black, OnSurface);
        AssertUniform(light.White, Surface);

        Typography dark = Typography.Material2021(
            colorScheme: ColorScheme.Dark(onSurface: darkOnSurface, surface: darkSurface));
        AssertUniform(dark.Black, darkSurface);
        AssertUniform(dark.White, darkOnSurface);
    }

    [Fact]
    public void Material2021_UsesTheProvidedGeometryTextThemes()
    {
        var englishLike = new TextTheme(bodyMedium: new TextStyle(FontSize: 1.0));
        var dense = new TextTheme(bodyMedium: new TextStyle(FontSize: 2.0));
        var tall = new TextTheme(bodyMedium: new TextStyle(FontSize: 3.0));

        Typography typography = Typography.Material2021(englishLike: englishLike, dense: dense, tall: tall);
        Assert.Equal(englishLike, typography.EnglishLike);
        Assert.Equal(dense, typography.Dense);
        Assert.Equal(tall, typography.Tall);

        Typography defaults = Typography.Material2021();
        Assert.Equal(Typography.EnglishLike2021, defaults.EnglishLike);
        Assert.Equal(Typography.Dense2021, defaults.Dense);
        Assert.Equal(Typography.Tall2021, defaults.Tall);
    }

    private static void AssertUniform(TextTheme theme, Color color)
    {
        TextStyle[] styles =
        [
            theme.DisplayLarge!, theme.DisplayMedium!, theme.DisplaySmall!,
            theme.HeadlineLarge!, theme.HeadlineMedium!, theme.HeadlineSmall!,
            theme.TitleLarge!, theme.TitleMedium!, theme.TitleSmall!,
            theme.BodyLarge!, theme.BodyMedium!, theme.BodySmall!,
            theme.LabelLarge!, theme.LabelMedium!, theme.LabelSmall!,
        ];
        Assert.All(styles, style =>
        {
            Assert.Equal(color, style.Color);
            Assert.Equal(color, style.DecorationColor);
        });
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
}
