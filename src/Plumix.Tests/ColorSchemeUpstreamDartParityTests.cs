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

// Dart parity source: material_ui/test/color_scheme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ColorSchemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ColorScheme lerp special cases")]
    public void ColorSchemeLerpSpecialCases()
    {
        var scheme = ColorScheme.Light();
        Assert.True(ReferenceEquals(ColorScheme.Lerp(scheme, scheme, 0.5), scheme));
    }

    [Fact(DisplayName = "light scheme matches the spec")]
    public void LightSchemeMatchesTheSpec()
    {
        // Colors should match the Material Design baseline default theme:
        // https://material.io/design/color/dark-theme.html#ui-application
        // with the new Material 3 colors defaulting to values from the M2
        // baseline.
        var scheme = ColorScheme.Light();
        Assert.Equal(Brightness.Light, scheme.Brightness);
        Assert.Equal(new Color(0xff6200ee), scheme.Primary);
        Assert.Equal(new Color(0xffffffff), scheme.OnPrimary);
        Assert.Equal(scheme.Primary, scheme.PrimaryContainer);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryContainer);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixed);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixedDim);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixed);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff03dac6), scheme.Secondary);
        Assert.Equal(new Color(0xff000000), scheme.OnSecondary);
        Assert.Equal(scheme.Secondary, scheme.SecondaryContainer);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryContainer);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixed);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixedDim);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixed);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixedVariant);
        Assert.Equal(scheme.Secondary, scheme.Tertiary);
        Assert.Equal(scheme.OnSecondary, scheme.OnTertiary);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryContainer);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryContainer);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixed);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixedDim);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixed);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffb00020), scheme.Error);
        Assert.Equal(new Color(0xffffffff), scheme.OnError);
        Assert.Equal(scheme.Error, scheme.ErrorContainer);
        Assert.Equal(scheme.OnError, scheme.OnErrorContainer);
        Assert.Equal(new Color(0xffffffff), scheme.Background);
        Assert.Equal(new Color(0xff000000), scheme.OnBackground);
        Assert.Equal(new Color(0xffffffff), scheme.Surface);
        Assert.Equal(scheme.Surface, scheme.SurfaceBright);
        Assert.Equal(scheme.Surface, scheme.SurfaceDim);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLowest);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLow);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainer);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHigh);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xff000000), scheme.OnSurface);
        Assert.Equal(scheme.Surface, scheme.SurfaceVariant);
        Assert.Equal(scheme.OnSurface, scheme.OnSurfaceVariant);
        Assert.Equal(scheme.OnBackground, scheme.Outline);
        Assert.Equal(scheme.OnBackground, scheme.OutlineVariant);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(scheme.OnSurface, scheme.InverseSurface);
        Assert.Equal(scheme.Surface, scheme.OnInverseSurface);
        Assert.Equal(scheme.OnPrimary, scheme.InversePrimary);
        Assert.Equal(scheme.Primary, scheme.SurfaceTint);
    }

    [Fact(DisplayName = "dark scheme matches the spec")]
    public void DarkSchemeMatchesTheSpec()
    {
        // Colors should match the Material Design baseline dark theme:
        // https://material.io/design/color/dark-theme.html#ui-application
        // with the new Material 3 colors defaulting to values from the M2
        // baseline.
        var scheme = ColorScheme.Dark();
        Assert.Equal(Brightness.Dark, scheme.Brightness);
        Assert.Equal(new Color(0xffbb86fc), scheme.Primary);
        Assert.Equal(new Color(0xff000000), scheme.OnPrimary);
        Assert.Equal(scheme.Primary, scheme.PrimaryContainer);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryContainer);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixed);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixedDim);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixed);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff03dac6), scheme.Secondary);
        Assert.Equal(new Color(0xff000000), scheme.OnSecondary);
        Assert.Equal(scheme.Secondary, scheme.SecondaryContainer);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryContainer);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixed);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixedDim);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixed);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixedVariant);
        Assert.Equal(scheme.Secondary, scheme.Tertiary);
        Assert.Equal(scheme.OnSecondary, scheme.OnTertiary);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryContainer);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryContainer);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixed);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixedDim);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixed);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffcf6679), scheme.Error);
        Assert.Equal(new Color(0xff000000), scheme.OnError);
        Assert.Equal(scheme.Error, scheme.ErrorContainer);
        Assert.Equal(scheme.OnError, scheme.OnErrorContainer);
        Assert.Equal(new Color(0xff121212), scheme.Background);
        Assert.Equal(new Color(0xffffffff), scheme.OnBackground);
        Assert.Equal(new Color(0xff121212), scheme.Surface);
        Assert.Equal(scheme.Surface, scheme.SurfaceBright);
        Assert.Equal(scheme.Surface, scheme.SurfaceDim);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLowest);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLow);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainer);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHigh);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xffffffff), scheme.OnSurface);
        Assert.Equal(scheme.Surface, scheme.SurfaceVariant);
        Assert.Equal(scheme.OnSurface, scheme.OnSurfaceVariant);
        Assert.Equal(scheme.OnBackground, scheme.Outline);
        Assert.Equal(scheme.OnBackground, scheme.OutlineVariant);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(scheme.OnSurface, scheme.InverseSurface);
        Assert.Equal(scheme.Surface, scheme.OnInverseSurface);
        Assert.Equal(scheme.OnPrimary, scheme.InversePrimary);
        Assert.Equal(scheme.Primary, scheme.SurfaceTint);
    }

    [Fact(DisplayName = "high contrast light scheme matches the spec")]
    public void HighContrastLightSchemeMatchesTheSpec()
    {
        // Colors are based off of the Material Design baseline default theme:
        // https://material.io/design/color/dark-theme.html#ui-application
        // with the new Material 3 colors defaulting to values from the M2
        // baseline.
        var scheme = ColorScheme.HighContrastLight();
        Assert.Equal(Brightness.Light, scheme.Brightness);
        Assert.Equal(new Color(0xff0000ba), scheme.Primary);
        Assert.Equal(new Color(0xffffffff), scheme.OnPrimary);
        Assert.Equal(scheme.Primary, scheme.PrimaryContainer);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryContainer);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixed);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixedDim);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixed);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff66fff9), scheme.Secondary);
        Assert.Equal(new Color(0xff000000), scheme.OnSecondary);
        Assert.Equal(scheme.Secondary, scheme.SecondaryContainer);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryContainer);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixed);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixedDim);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixed);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixedVariant);
        Assert.Equal(scheme.Secondary, scheme.Tertiary);
        Assert.Equal(scheme.OnSecondary, scheme.OnTertiary);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryContainer);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryContainer);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixed);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixedDim);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixed);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xff790000), scheme.Error);
        Assert.Equal(new Color(0xffffffff), scheme.OnError);
        Assert.Equal(scheme.Error, scheme.ErrorContainer);
        Assert.Equal(scheme.OnError, scheme.OnErrorContainer);
        Assert.Equal(new Color(0xffffffff), scheme.Background);
        Assert.Equal(new Color(0xff000000), scheme.OnBackground);
        Assert.Equal(new Color(0xffffffff), scheme.Surface);
        Assert.Equal(scheme.Surface, scheme.SurfaceBright);
        Assert.Equal(scheme.Surface, scheme.SurfaceDim);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLowest);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLow);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainer);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHigh);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xff000000), scheme.OnSurface);
        Assert.Equal(scheme.Surface, scheme.SurfaceVariant);
        Assert.Equal(scheme.OnSurface, scheme.OnSurfaceVariant);
        Assert.Equal(scheme.OnBackground, scheme.Outline);
        Assert.Equal(scheme.OnBackground, scheme.OutlineVariant);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(scheme.OnSurface, scheme.InverseSurface);
        Assert.Equal(scheme.Surface, scheme.OnInverseSurface);
        Assert.Equal(scheme.OnPrimary, scheme.InversePrimary);
        Assert.Equal(scheme.Primary, scheme.SurfaceTint);
    }

    [Fact(DisplayName = "high contrast dark scheme matches the spec")]
    public void HighContrastDarkSchemeMatchesTheSpec()
    {
        // Colors are based off of the Material Design baseline dark theme:
        // https://material.io/design/color/dark-theme.html#ui-application
        // with the new Material 3 colors defaulting to values from the M2
        // baseline.
        var scheme = ColorScheme.HighContrastDark();
        Assert.Equal(Brightness.Dark, scheme.Brightness);
        Assert.Equal(new Color(0xffefb7ff), scheme.Primary);
        Assert.Equal(new Color(0xff000000), scheme.OnPrimary);
        Assert.Equal(scheme.Primary, scheme.PrimaryContainer);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryContainer);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixed);
        Assert.Equal(scheme.Primary, scheme.PrimaryFixedDim);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixed);
        Assert.Equal(scheme.OnPrimary, scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff66fff9), scheme.Secondary);
        Assert.Equal(new Color(0xff000000), scheme.OnSecondary);
        Assert.Equal(scheme.Secondary, scheme.SecondaryContainer);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryContainer);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixed);
        Assert.Equal(scheme.Secondary, scheme.SecondaryFixedDim);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixed);
        Assert.Equal(scheme.OnSecondary, scheme.OnSecondaryFixedVariant);
        Assert.Equal(scheme.Secondary, scheme.Tertiary);
        Assert.Equal(scheme.OnSecondary, scheme.OnTertiary);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryContainer);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryContainer);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixed);
        Assert.Equal(scheme.Tertiary, scheme.TertiaryFixedDim);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixed);
        Assert.Equal(scheme.OnTertiary, scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xff9b374d), scheme.Error);
        Assert.Equal(new Color(0xff000000), scheme.OnError);
        Assert.Equal(scheme.Error, scheme.ErrorContainer);
        Assert.Equal(scheme.OnError, scheme.OnErrorContainer);
        Assert.Equal(new Color(0xff121212), scheme.Background);
        Assert.Equal(new Color(0xffffffff), scheme.OnBackground);
        Assert.Equal(new Color(0xff121212), scheme.Surface);
        Assert.Equal(scheme.Surface, scheme.SurfaceBright);
        Assert.Equal(scheme.Surface, scheme.SurfaceDim);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLowest);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerLow);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainer);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHigh);
        Assert.Equal(scheme.Surface, scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xffffffff), scheme.OnSurface);
        Assert.Equal(scheme.Surface, scheme.SurfaceVariant);
        Assert.Equal(scheme.OnSurface, scheme.OnSurfaceVariant);
        Assert.Equal(scheme.OnBackground, scheme.Outline);
        Assert.Equal(scheme.OnBackground, scheme.OutlineVariant);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(scheme.OnSurface, scheme.InverseSurface);
        Assert.Equal(scheme.Surface, scheme.OnInverseSurface);
        Assert.Equal(scheme.OnPrimary, scheme.InversePrimary);
        Assert.Equal(scheme.Primary, scheme.SurfaceTint);
    }

    [Fact(DisplayName = "can generate a light scheme from a seed color")]
    public void CanGenerateALightSchemeFromASeedColor()
    {
        var scheme = ColorScheme.FromSeed(seedColor: MaterialColors.Blue);
        Assert.Equal(new Color(0xff36618e), scheme.Primary);
        Assert.Equal(new Color(0xffffffff), scheme.OnPrimary);
        Assert.Equal(new Color(0xffd1e4ff), scheme.PrimaryContainer);
        Assert.Equal(new Color(0xff194975), scheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), scheme.PrimaryFixed);
        Assert.Equal(new Color(0xffa0cafd), scheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff001d36), scheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff194975), scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff535f70), scheme.Secondary);
        Assert.Equal(new Color(0xffffffff), scheme.OnSecondary);
        Assert.Equal(new Color(0xffd7e3f7), scheme.SecondaryContainer);
        Assert.Equal(new Color(0xff3b4858), scheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), scheme.SecondaryFixed);
        Assert.Equal(new Color(0xffbbc7db), scheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff101c2b), scheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff3b4858), scheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xff6b5778), scheme.Tertiary);
        Assert.Equal(new Color(0xffffffff), scheme.OnTertiary);
        Assert.Equal(new Color(0xfff2daff), scheme.TertiaryContainer);
        Assert.Equal(new Color(0xff523f5f), scheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), scheme.TertiaryFixed);
        Assert.Equal(new Color(0xffd6bee4), scheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff251431), scheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff523f5f), scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffba1a1a), scheme.Error);
        Assert.Equal(new Color(0xffffffff), scheme.OnError);
        Assert.Equal(new Color(0xffffdad6), scheme.ErrorContainer);
        Assert.Equal(new Color(0xff93000a), scheme.OnErrorContainer);
        Assert.Equal(new Color(0xff73777f), scheme.Outline);
        Assert.Equal(new Color(0xffc3c7cf), scheme.OutlineVariant);
        Assert.Equal(new Color(0xfff8f9ff), scheme.Background);
        Assert.Equal(new Color(0xff191c20), scheme.OnBackground);
        Assert.Equal(new Color(0xfff8f9ff), scheme.Surface);
        Assert.Equal(new Color(0xfff8f9ff), scheme.SurfaceBright);
        Assert.Equal(new Color(0xffd8dae0), scheme.SurfaceDim);
        Assert.Equal(new Color(0xffffffff), scheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xfff2f3fa), scheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xffeceef4), scheme.SurfaceContainer);
        Assert.Equal(new Color(0xffe6e8ee), scheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xffe1e2e8), scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xff191c20), scheme.OnSurface);
        Assert.Equal(new Color(0xffdfe2eb), scheme.SurfaceVariant);
        Assert.Equal(new Color(0xff43474e), scheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xff2e3135), scheme.InverseSurface);
        Assert.Equal(new Color(0xffeff0f7), scheme.OnInverseSurface);
        Assert.Equal(new Color(0xffa0cafd), scheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(new Color(0xff36618e), scheme.SurfaceTint);
        Assert.Equal(Brightness.Light, scheme.Brightness);
    }

    [Fact(DisplayName = "copyWith overrides given colors")]
    public void CopyWithOverridesGivenColors()
    {
        ColorScheme scheme = ColorScheme.Light().CopyWith(
            brightness: Brightness.Dark,
            primary: new Color(0x00000001),
            onPrimary: new Color(0x00000002),
            primaryContainer: new Color(0x00000003),
            onPrimaryContainer: new Color(0x00000004),
            primaryFixed: new Color(0x0000001D),
            primaryFixedDim: new Color(0x0000001E),
            onPrimaryFixed: new Color(0x0000001F),
            onPrimaryFixedVariant: new Color(0x00000020),
            secondary: new Color(0x00000005),
            onSecondary: new Color(0x00000006),
            secondaryContainer: new Color(0x00000007),
            onSecondaryContainer: new Color(0x00000008),
            secondaryFixed: new Color(0x00000021),
            secondaryFixedDim: new Color(0x00000022),
            onSecondaryFixed: new Color(0x00000023),
            onSecondaryFixedVariant: new Color(0x00000024),
            tertiary: new Color(0x00000009),
            onTertiary: new Color(0x0000000A),
            tertiaryContainer: new Color(0x0000000B),
            onTertiaryContainer: new Color(0x0000000C),
            tertiaryFixed: new Color(0x00000025),
            tertiaryFixedDim: new Color(0x00000026),
            onTertiaryFixed: new Color(0x00000027),
            onTertiaryFixedVariant: new Color(0x00000028),
            error: new Color(0x0000000D),
            onError: new Color(0x0000000E),
            errorContainer: new Color(0x0000000F),
            onErrorContainer: new Color(0x00000010),
            background: new Color(0x00000011),
            onBackground: new Color(0x00000012),
            surface: new Color(0x00000013),
            surfaceDim: new Color(0x00000029),
            surfaceBright: new Color(0x0000002A),
            surfaceContainerLowest: new Color(0x0000002B),
            surfaceContainerLow: new Color(0x0000002C),
            surfaceContainer: new Color(0x0000002D),
            surfaceContainerHigh: new Color(0x0000002E),
            surfaceContainerHighest: new Color(0x0000002F),
            onSurface: new Color(0x00000014),
            surfaceVariant: new Color(0x00000015),
            onSurfaceVariant: new Color(0x00000016),
            outline: new Color(0x00000017),
            outlineVariant: new Color(0x00000117),
            shadow: new Color(0x00000018),
            scrim: new Color(0x00000118),
            inverseSurface: new Color(0x00000019),
            onInverseSurface: new Color(0x0000001A),
            inversePrimary: new Color(0x0000001B),
            surfaceTint: new Color(0x0000001C));

        Assert.Equal(Brightness.Dark, scheme.Brightness);
        Assert.Equal(new Color(0x00000001), scheme.Primary);
        Assert.Equal(new Color(0x00000002), scheme.OnPrimary);
        Assert.Equal(new Color(0x00000003), scheme.PrimaryContainer);
        Assert.Equal(new Color(0x00000004), scheme.OnPrimaryContainer);
        Assert.Equal(new Color(0x0000001D), scheme.PrimaryFixed);
        Assert.Equal(new Color(0x0000001E), scheme.PrimaryFixedDim);
        Assert.Equal(new Color(0x0000001F), scheme.OnPrimaryFixed);
        Assert.Equal(new Color(0x00000020), scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0x00000005), scheme.Secondary);
        Assert.Equal(new Color(0x00000006), scheme.OnSecondary);
        Assert.Equal(new Color(0x00000007), scheme.SecondaryContainer);
        Assert.Equal(new Color(0x00000008), scheme.OnSecondaryContainer);
        Assert.Equal(new Color(0x00000021), scheme.SecondaryFixed);
        Assert.Equal(new Color(0x00000022), scheme.SecondaryFixedDim);
        Assert.Equal(new Color(0x00000023), scheme.OnSecondaryFixed);
        Assert.Equal(new Color(0x00000024), scheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0x00000009), scheme.Tertiary);
        Assert.Equal(new Color(0x0000000A), scheme.OnTertiary);
        Assert.Equal(new Color(0x0000000B), scheme.TertiaryContainer);
        Assert.Equal(new Color(0x0000000C), scheme.OnTertiaryContainer);
        Assert.Equal(new Color(0x00000025), scheme.TertiaryFixed);
        Assert.Equal(new Color(0x00000026), scheme.TertiaryFixedDim);
        Assert.Equal(new Color(0x00000027), scheme.OnTertiaryFixed);
        Assert.Equal(new Color(0x00000028), scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0x0000000D), scheme.Error);
        Assert.Equal(new Color(0x0000000E), scheme.OnError);
        Assert.Equal(new Color(0x0000000F), scheme.ErrorContainer);
        Assert.Equal(new Color(0x00000010), scheme.OnErrorContainer);
        Assert.Equal(new Color(0x00000011), scheme.Background);
        Assert.Equal(new Color(0x00000012), scheme.OnBackground);
        Assert.Equal(new Color(0x00000013), scheme.Surface);
        Assert.Equal(new Color(0x00000029), scheme.SurfaceDim);
        Assert.Equal(new Color(0x0000002A), scheme.SurfaceBright);
        Assert.Equal(new Color(0x0000002B), scheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0x0000002C), scheme.SurfaceContainerLow);
        Assert.Equal(new Color(0x0000002D), scheme.SurfaceContainer);
        Assert.Equal(new Color(0x0000002E), scheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0x0000002F), scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0x00000014), scheme.OnSurface);
        Assert.Equal(new Color(0x00000015), scheme.SurfaceVariant);
        Assert.Equal(new Color(0x00000016), scheme.OnSurfaceVariant);
        Assert.Equal(new Color(0x00000017), scheme.Outline);
        Assert.Equal(new Color(0x00000117), scheme.OutlineVariant);
        Assert.Equal(new Color(0x00000018), scheme.Shadow);
        Assert.Equal(new Color(0x00000118), scheme.Scrim);
        Assert.Equal(new Color(0x00000019), scheme.InverseSurface);
        Assert.Equal(new Color(0x0000001A), scheme.OnInverseSurface);
        Assert.Equal(new Color(0x0000001B), scheme.InversePrimary);
        Assert.Equal(new Color(0x0000001C), scheme.SurfaceTint);
    }

    [Fact(DisplayName = "can generate a dark scheme from a seed color")]
    public void CanGenerateADarkSchemeFromASeedColor()
    {
        var scheme = ColorScheme.FromSeed(seedColor: MaterialColors.Blue, brightness: Brightness.Dark);
        Assert.Equal(new Color(0xffa0cafd), scheme.Primary);
        Assert.Equal(new Color(0xff003258), scheme.OnPrimary);
        Assert.Equal(new Color(0xff194975), scheme.PrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), scheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), scheme.PrimaryFixed);
        Assert.Equal(new Color(0xffa0cafd), scheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff001d36), scheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff194975), scheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xffbbc7db), scheme.Secondary);
        Assert.Equal(new Color(0xff253140), scheme.OnSecondary);
        Assert.Equal(new Color(0xff3b4858), scheme.SecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), scheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), scheme.SecondaryFixed);
        Assert.Equal(new Color(0xffbbc7db), scheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff101c2b), scheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff3b4858), scheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xffd6bee4), scheme.Tertiary);
        Assert.Equal(new Color(0xff3b2948), scheme.OnTertiary);
        Assert.Equal(new Color(0xff523f5f), scheme.TertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), scheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), scheme.TertiaryFixed);
        Assert.Equal(new Color(0xffd6bee4), scheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff251431), scheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff523f5f), scheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffffb4ab), scheme.Error);
        Assert.Equal(new Color(0xff690005), scheme.OnError);
        Assert.Equal(new Color(0xff93000a), scheme.ErrorContainer);
        Assert.Equal(new Color(0xffffdad6), scheme.OnErrorContainer);
        Assert.Equal(new Color(0xff8d9199), scheme.Outline);
        Assert.Equal(new Color(0xff43474e), scheme.OutlineVariant);
        Assert.Equal(new Color(0xff111418), scheme.Background);
        Assert.Equal(new Color(0xffe1e2e8), scheme.OnBackground);
        Assert.Equal(new Color(0xff111418), scheme.Surface);
        Assert.Equal(new Color(0xff111418), scheme.SurfaceDim);
        Assert.Equal(new Color(0xff36393e), scheme.SurfaceBright);
        Assert.Equal(new Color(0xff0b0e13), scheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xff191c20), scheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xff1d2024), scheme.SurfaceContainer);
        Assert.Equal(new Color(0xff272a2f), scheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xff32353a), scheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xffe1e2e8), scheme.OnSurface);
        Assert.Equal(new Color(0xff43474e), scheme.SurfaceVariant);
        Assert.Equal(new Color(0xffc3c7cf), scheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xffe1e2e8), scheme.InverseSurface);
        Assert.Equal(new Color(0xff2e3135), scheme.OnInverseSurface);
        Assert.Equal(new Color(0xff36618e), scheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), scheme.Shadow);
        Assert.Equal(new Color(0xff000000), scheme.Scrim);
        Assert.Equal(new Color(0xffa0cafd), scheme.SurfaceTint);
        Assert.Equal(Brightness.Dark, scheme.Brightness);
    }

    [Fact(DisplayName = "can override specific colors in a generated scheme")]
    public void CanOverrideSpecificColorsInAGeneratedScheme()
    {
        var baseScheme = ColorScheme.FromSeed(seedColor: MaterialColors.Blue);
        var primaryOverride = new Color(0xffabcdef);
        var scheme = ColorScheme.FromSeed(seedColor: MaterialColors.Blue, primary: primaryOverride);
        Assert.Equal(primaryOverride, scheme.Primary);
        // The rest should be the same.
        Assert.Equal(baseScheme.OnPrimary, scheme.OnPrimary);
        Assert.Equal(baseScheme.PrimaryContainer, scheme.PrimaryContainer);
        Assert.Equal(baseScheme.OnPrimaryContainer, scheme.OnPrimaryContainer);
        Assert.Equal(baseScheme.PrimaryFixed, scheme.PrimaryFixed);
        Assert.Equal(baseScheme.PrimaryFixedDim, scheme.PrimaryFixedDim);
        Assert.Equal(baseScheme.OnPrimaryFixed, scheme.OnPrimaryFixed);
        Assert.Equal(baseScheme.OnPrimaryFixedVariant, scheme.OnPrimaryFixedVariant);
        Assert.Equal(baseScheme.Secondary, scheme.Secondary);
        Assert.Equal(baseScheme.OnSecondary, scheme.OnSecondary);
        Assert.Equal(baseScheme.SecondaryContainer, scheme.SecondaryContainer);
        Assert.Equal(baseScheme.OnSecondaryContainer, scheme.OnSecondaryContainer);
        Assert.Equal(baseScheme.SecondaryFixed, scheme.SecondaryFixed);
        Assert.Equal(baseScheme.SecondaryFixedDim, scheme.SecondaryFixedDim);
        Assert.Equal(baseScheme.OnSecondaryFixed, scheme.OnSecondaryFixed);
        Assert.Equal(baseScheme.OnSecondaryFixedVariant, scheme.OnSecondaryFixedVariant);
        Assert.Equal(baseScheme.Tertiary, scheme.Tertiary);
        Assert.Equal(baseScheme.OnTertiary, scheme.OnTertiary);
        Assert.Equal(baseScheme.TertiaryContainer, scheme.TertiaryContainer);
        Assert.Equal(baseScheme.OnTertiaryContainer, scheme.OnTertiaryContainer);
        Assert.Equal(baseScheme.TertiaryFixed, scheme.TertiaryFixed);
        Assert.Equal(baseScheme.TertiaryFixedDim, scheme.TertiaryFixedDim);
        Assert.Equal(baseScheme.OnTertiaryFixed, scheme.OnTertiaryFixed);
        Assert.Equal(baseScheme.OnTertiaryFixedVariant, scheme.OnTertiaryFixedVariant);
        Assert.Equal(baseScheme.Error, scheme.Error);
        Assert.Equal(baseScheme.OnError, scheme.OnError);
        Assert.Equal(baseScheme.ErrorContainer, scheme.ErrorContainer);
        Assert.Equal(baseScheme.OnErrorContainer, scheme.OnErrorContainer);
        Assert.Equal(baseScheme.Outline, scheme.Outline);
        Assert.Equal(baseScheme.OutlineVariant, scheme.OutlineVariant);
        Assert.Equal(baseScheme.Background, scheme.Background);
        Assert.Equal(baseScheme.OnBackground, scheme.OnBackground);
        Assert.Equal(baseScheme.Surface, scheme.Surface);
        Assert.Equal(baseScheme.SurfaceBright, scheme.SurfaceBright);
        Assert.Equal(baseScheme.SurfaceDim, scheme.SurfaceDim);
        Assert.Equal(baseScheme.SurfaceContainerLowest, scheme.SurfaceContainerLowest);
        Assert.Equal(baseScheme.SurfaceContainerLow, scheme.SurfaceContainerLow);
        Assert.Equal(baseScheme.SurfaceContainer, scheme.SurfaceContainer);
        Assert.Equal(baseScheme.SurfaceContainerHigh, scheme.SurfaceContainerHigh);
        Assert.Equal(baseScheme.SurfaceContainerHighest, scheme.SurfaceContainerHighest);
        Assert.Equal(baseScheme.OnSurface, scheme.OnSurface);
        Assert.Equal(baseScheme.SurfaceVariant, scheme.SurfaceVariant);
        Assert.Equal(baseScheme.OnSurfaceVariant, scheme.OnSurfaceVariant);
        Assert.Equal(baseScheme.InverseSurface, scheme.InverseSurface);
        Assert.Equal(baseScheme.OnInverseSurface, scheme.OnInverseSurface);
        Assert.Equal(baseScheme.InversePrimary, scheme.InversePrimary);
        Assert.Equal(baseScheme.Shadow, scheme.Shadow);
        Assert.Equal(baseScheme.Shadow, scheme.Scrim);
        Assert.Equal(baseScheme.SurfaceTint, scheme.SurfaceTint);
        Assert.Equal(baseScheme.Brightness, scheme.Brightness);
    }

    [DebugOnlyFact(DisplayName = "fromSeed() asserts on invalid contrast levels")]
    public void FromSeedAssertsOnInvalidContrastLevels()
    {
        Assert.Throws<AssertionError>(() =>
        {
            ColorScheme.FromSeed(seedColor: MaterialColors.Blue, contrastLevel: -1.5);
        });

        Assert.Throws<AssertionError>(() =>
        {
            ColorScheme.FromSeed(seedColor: MaterialColors.Blue, contrastLevel: 1.5);
        });
    }

    [Fact(DisplayName = "generated scheme \"on\" colors meet a11y contrast guidelines")]
    public void GeneratedSchemeOnColorsMeetA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var colors = ColorScheme.FromSeed(seedColor: MaterialColors.Teal);

        Widget Label(string text, Color textColor, Color background)
        {
            return new Container(
                color: background,
                padding: EdgeInsets.All(8),
                child: new Text(text, style: new TextStyle(Color: textColor)));
        }

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colors),
            home: new Scaffold(body: new Column(children: [
                Label("primary", colors.OnPrimary, colors.Primary),
                Label("secondary", colors.OnSecondary, colors.Secondary),
                Label("tertiary", colors.OnTertiary, colors.Tertiary),
                Label("error", colors.OnError, colors.Error),
                Label("background", colors.OnBackground, colors.Background),
                Label("surface", colors.OnSurface, colors.Surface)
            ]))));
        // textContrastGuideline: needs rasterized text, not checked here.
    }

    [Fact(DisplayName = "Color values in ColorScheme.fromSeed with different variants matches values in DynamicScheme")]
    public void ColorValuesInColorSchemeFromSeedWithDifferentVariantsMatchesValuesInDynamicScheme()
    {
        foreach (DynamicSchemeVariant schemeVariant in Enum.GetValues<DynamicSchemeVariant>())
        {
            var colorScheme = ColorScheme.FromSeed(
                seedColor: MaterialColors.Orange,
                dynamicSchemeVariant: schemeVariant);
            DynamicSchemeColors.AssertMatches(DynamicSchemeColors.Orange, schemeVariant, colorScheme);
        }
    }

    [Fact(DisplayName = "ColorScheme.fromSeed with different variants spot checks")]
    public void ColorSchemeFromSeedWithDifferentVariantsSpotChecks()
    {
        using FrameworkDartTester tester = CreateTester();
        // Default (Variant.tonalSpot).
        TestFilledButtonColor(tester, ColorScheme.FromSeed(seedColor: new Color(0xFF000000)), new Color(0xFF8C4A60));
        TestFilledButtonColor(tester, ColorScheme.FromSeed(seedColor: new Color(0xFF00FF00)), new Color(0xFF406836));
        TestFilledButtonColor(tester, ColorScheme.FromSeed(seedColor: new Color(0xFF6559F5)), new Color(0xFF5B5891));
        TestFilledButtonColor(tester, ColorScheme.FromSeed(seedColor: new Color(0xFFFFFFFF)), new Color(0xFF006874));

        // Variant.fidelity.
        TestFilledButtonColor(
            tester,
            ColorScheme.FromSeed(
                seedColor: new Color(0xFF000000),
                dynamicSchemeVariant: DynamicSchemeVariant.Fidelity),
            new Color(0xFF000000));
        TestFilledButtonColor(
            tester,
            ColorScheme.FromSeed(
                seedColor: new Color(0xFF00FF00),
                dynamicSchemeVariant: DynamicSchemeVariant.Fidelity),
            new Color(0xFF026E00));
        TestFilledButtonColor(
            tester,
            ColorScheme.FromSeed(
                seedColor: new Color(0xFF6559F5),
                dynamicSchemeVariant: DynamicSchemeVariant.Fidelity),
            new Color(0xFF4C3CDB));
        TestFilledButtonColor(
            tester,
            ColorScheme.FromSeed(
                seedColor: new Color(0xFFFFFFFF),
                dynamicSchemeVariant: DynamicSchemeVariant.Fidelity),
            new Color(0xFF5D5F5F));
    }

    [Fact(DisplayName = "Colors in high-contrast color scheme matches colors in DynamicScheme")]
    public void ColorsInHighContrastColorSchemeMatchesColorsInDynamicScheme()
    {
        static void ColorsMatchDynamicSchemeColors(
            string[] expected,
            DynamicSchemeVariant schemeVariant,
            Brightness brightness,
            double contrastLevel)
        {
            var colorScheme = ColorScheme.FromSeed(
                seedColor: MaterialColors.Blue,
                brightness: brightness,
                dynamicSchemeVariant: schemeVariant,
                contrastLevel: contrastLevel);
            DynamicSchemeColors.AssertMatches(expected, schemeVariant, colorScheme);
        }

        foreach (DynamicSchemeVariant variant in Enum.GetValues<DynamicSchemeVariant>())
        {
            // High contrast
            ColorsMatchDynamicSchemeColors(
                DynamicSchemeColors.BlueLightHighContrast, variant, Brightness.Light, 1.0);
            ColorsMatchDynamicSchemeColors(
                DynamicSchemeColors.BlueDarkHighContrast, variant, Brightness.Dark, 1.0);

            // Medium contrast
            ColorsMatchDynamicSchemeColors(
                DynamicSchemeColors.BlueLightMediumContrast, variant, Brightness.Light, 0.5);
            ColorsMatchDynamicSchemeColors(
                DynamicSchemeColors.BlueDarkMediumContrast, variant, Brightness.Dark, 0.5);
        }
    }

    [Fact(DisplayName = "ColorScheme.of(context) is equivalent to Theme.of(context).colorScheme")]
    public void ColorSchemeOfContextIsEquivalentToThemeOfContextColorScheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var sizedBoxKey = new ValueKey<string>("sizedBox");
        var colorScheme = ColorScheme.FromSeed(seedColor: MaterialColors.Red);

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colorScheme),
            home: new SizedBox(key: sizedBoxKey)));

        BuildContext context = tester.Element(Find.ByKey(sizedBoxKey));
        ColorScheme colorSchemeOfTheme = Theme.Of(context).ColorScheme;
        ColorScheme colorSchemeFromContext = ColorScheme.Of(context);

        Assert.Equal(colorScheme, colorSchemeOfTheme);
        Assert.Equal(colorScheme, colorSchemeFromContext);
    }

    // skip: kIsWeb
    [DebugOnlyFact(DisplayName = "ColorScheme from an invalid network image should only throw one error")]
    public void ColorSchemeFromAnInvalidNetworkImageShouldOnlyThrowOneError()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/170413
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = error => errors.Add(error);

        tester.PumpWidget(new MaterialApp(home: new NetworkImageScheme(imageUrl: "random_non_exist_image.png")));

        FlutterError.OnError = oldHandler;

        Assert.IsAssignableFrom<Exception>(errors.Single().Exception);
        Assert.Contains("Failed to render image:", errors.Single().Exception.ToString());
    }

    private static void TestFilledButtonColor(FrameworkDartTester tester, ColorScheme scheme, Color expectation)
    {
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new Container()); // reset
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: scheme),
            home: new FilledButton(key: key, onPressed: () => { }, child: SizedBox.Square(dimension: 200))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<FilledButton>(),
            matching: Find.ByType<Material.Material>());
        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);

        Assert.Equal(expectation, material.Color);
    }

    private sealed class NetworkImageScheme : StatefulWidget
    {
        public NetworkImageScheme(string imageUrl)
        {
            ImageUrl = imageUrl;
        }

        public string ImageUrl { get; }

        public override NetworkImageSchemeState CreateState() => new NetworkImageSchemeState();
    }

    private sealed class NetworkImageSchemeState : State<NetworkImageScheme>
    {
        private Color? _textColors;

        public override void InitState()
        {
            base.InitState();
            Init();
        }

        private async void Init()
        {
            try
            {
                ColorScheme dynamicColorScheme = await ColorScheme.FromImageProvider(
                    provider: new NetworkImage(Widget.ImageUrl));
                SetState(() =>
                {
                    _textColors = dynamicColorScheme.Primary;
                });
            }
            catch (Exception e)
            {
                FlutterError.ReportError(new FlutterErrorDetails(exception: e));
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(body: new Center(child: new Text(
                "Dynamic color text",
                style: new TextStyle(Color: _textColors ?? MaterialColors.Black))));
        }
    }
}
