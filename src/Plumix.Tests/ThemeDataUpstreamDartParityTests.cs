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

// Dart parity source: material_ui/test/theme_data_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ThemeDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Theme data control test")]
    public void ThemeDataControlTest()
    {
        var dark = ThemeData.Dark;

        Assert.DoesNotContain("\n", dark.ToString());
        Assert.Equal(dark.CopyWith(), dark);
        Assert.Equal(dark.CopyWith().GetHashCode(), dark.GetHashCode());

        var light = new ThemeData();
        ThemeData dawn = ThemeData.Lerp(dark, light, 0.25);

        Assert.Equal(Brightness.Dark, dawn.Brightness);
        Assert.Equal(Color.Lerp(dark.PrimaryColor, light.PrimaryColor, 0.25), dawn.PrimaryColor);
    }

    [Fact(DisplayName = "ThemeData objects with .styleFrom() members are equal")]
    public void ThemeDataObjectsWithStyleFromMembersAreEqual()
    {
        ThemeData CreateThemeData()
        {
            return new ThemeData(
                elevatedButtonTheme: new ElevatedButtonThemeData(style: ElevatedButton.StyleFrom(
                    foregroundColor: MaterialColors.Black,
                    backgroundColor: MaterialColors.Black,
                    elevation: 1.0)),
                filledButtonTheme: new FilledButtonThemeData(style: FilledButton.StyleFrom(
                    foregroundColor: MaterialColors.Black,
                    disabledForegroundColor: MaterialColors.Black,
                    backgroundColor: MaterialColors.Black,
                    disabledBackgroundColor: MaterialColors.Black,
                    overlayColor: MaterialColors.Black)),
                iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(
                    hoverColor: MaterialColors.Black,
                    focusColor: MaterialColors.Black,
                    highlightColor: MaterialColors.Black)),
                textButtonTheme: new TextButtonThemeData(style: TextButton.StyleFrom(
                    enabledMouseCursor: MouseCursor.Defer,
                    disabledMouseCursor: MouseCursor.Uncontrolled)));
        }

        Assert.True(Equals(CreateThemeData(), CreateThemeData()));
    }

    [Fact(DisplayName = "Defaults to the default typography for the platform")]
    public void DefaultsToTheDefaultTypographyForThePlatform()
    {
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            var theme = new ThemeData(platform: platform, useMaterial3: false);
            var typography = Typography.Material2018(platform: platform);
            Assert.Equal(typography.Black.Apply(decoration: TextDecoration.None), theme.TextTheme);
        }
    }

    [Fact(DisplayName = "Default text theme contrasts with brightness")]
    public void DefaultTextThemeContrastsWithBrightness()
    {
        var lightTheme = new ThemeData(brightness: Brightness.Light, useMaterial3: false);
        var darkTheme = new ThemeData(brightness: Brightness.Dark, useMaterial3: false);
        var typography = Typography.Material2018(platform: lightTheme.Platform);

        Assert.Equal(typography.Black.TitleLarge!.Color, lightTheme.TextTheme.TitleLarge!.Color);
        Assert.Equal(typography.White.TitleLarge!.Color, darkTheme.TextTheme.TitleLarge!.Color);
    }

    [Fact(DisplayName = "Default primary text theme contrasts with primary brightness")]
    public void DefaultPrimaryTextThemeContrastsWithPrimaryBrightness()
    {
        var lightTheme = new ThemeData(primaryColor: MaterialColors.White, useMaterial3: false);
        var darkTheme = new ThemeData(primaryColor: MaterialColors.Black, useMaterial3: false);
        var typography = Typography.Material2018(platform: lightTheme.Platform);

        Assert.Equal(typography.Black.TitleLarge!.Color, lightTheme.PrimaryTextTheme.TitleLarge!.Color);
        Assert.Equal(typography.White.TitleLarge!.Color, darkTheme.PrimaryTextTheme.TitleLarge!.Color);
    }

    [Fact(DisplayName = "Default icon theme contrasts with brightness")]
    public void DefaultIconThemeContrastsWithBrightness()
    {
        var lightTheme = new ThemeData(brightness: Brightness.Light, useMaterial3: false);
        var darkTheme = new ThemeData(brightness: Brightness.Dark, useMaterial3: false);
        var typography = Typography.Material2018(platform: lightTheme.Platform);

        Assert.Equal(typography.Black.TitleLarge!.Color, lightTheme.TextTheme.TitleLarge!.Color);
        Assert.Equal(typography.White.TitleLarge!.Color, darkTheme.TextTheme.TitleLarge!.Color);
    }

    [Fact(DisplayName = "Default primary icon theme contrasts with primary brightness")]
    public void DefaultPrimaryIconThemeContrastsWithPrimaryBrightness()
    {
        var lightTheme = new ThemeData(primaryColor: MaterialColors.White, useMaterial3: false);
        var darkTheme = new ThemeData(primaryColor: MaterialColors.Black, useMaterial3: false);
        var typography = Typography.Material2018(platform: lightTheme.Platform);

        Assert.Equal(typography.Black.TitleLarge!.Color, lightTheme.PrimaryTextTheme.TitleLarge!.Color);
        Assert.Equal(typography.White.TitleLarge!.Color, darkTheme.PrimaryTextTheme.TitleLarge!.Color);
    }

    [Fact(DisplayName = "light, dark and fallback constructors support useMaterial3")]
    public void LightDarkAndFallbackConstructorsSupportUseMaterial3()
    {
        var lightTheme = new ThemeData();
        Assert.True(lightTheme.UseMaterial3);
        Assert.Equal(Typography.Material2021(colorScheme: lightTheme.ColorScheme), lightTheme.Typography);

        var darkTheme = ThemeData.Dark;
        Assert.True(darkTheme.UseMaterial3);
        Assert.Equal(Typography.Material2021(colorScheme: darkTheme.ColorScheme), darkTheme.Typography);

        var fallbackTheme = new ThemeData();
        Assert.True(fallbackTheme.UseMaterial3);
        Assert.Equal(Typography.Material2021(colorScheme: fallbackTheme.ColorScheme), fallbackTheme.Typography);
    }

    [Fact(DisplayName = "Can control fontFamily default")]
    public void CanControlFontFamilyDefault()
    {
        var themeData = new ThemeData(
            fontFamily: "FlutterTest",
            textTheme: new TextTheme(titleLarge: new TextStyle(FontFamily: "Roboto")));

        Assert.Equal("FlutterTest", themeData.TextTheme.BodyLarge!.FontFamily);
        Assert.Equal("FlutterTest", themeData.PrimaryTextTheme.DisplaySmall!.FontFamily);

        // Shouldn't override the specified style's family
        Assert.Equal("Roboto", themeData.TextTheme.TitleLarge!.FontFamily);
    }

    [Fact(DisplayName = "cursorColor")]
    public void CursorColor()
    {
        Assert.Equal(MaterialColors.Red, new TextSelectionThemeData(CursorColor: MaterialColors.Red).CursorColor);
    }

    [Fact(DisplayName = "ThemeData can generate a light colorScheme from colorSchemeSeed")]
    public void ThemeDataCanGenerateALightColorSchemeFromColorSchemeSeed()
    {
        var theme = new ThemeData(colorSchemeSeed: MaterialColors.Blue);

        Assert.Equal(new Color(0xff36618e), theme.ColorScheme.Primary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnPrimary);
        Assert.Equal(new Color(0xffd1e4ff), theme.ColorScheme.PrimaryContainer);
        Assert.Equal(new Color(0xff194975), theme.ColorScheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), theme.ColorScheme.PrimaryFixed);
        Assert.Equal(new Color(0xffa0cafd), theme.ColorScheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff001d36), theme.ColorScheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff194975), theme.ColorScheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff535f70), theme.ColorScheme.Secondary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnSecondary);
        Assert.Equal(new Color(0xffd7e3f7), theme.ColorScheme.SecondaryContainer);
        Assert.Equal(new Color(0xff3b4858), theme.ColorScheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), theme.ColorScheme.SecondaryFixed);
        Assert.Equal(new Color(0xffbbc7db), theme.ColorScheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff101c2b), theme.ColorScheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff3b4858), theme.ColorScheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xff6b5778), theme.ColorScheme.Tertiary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnTertiary);
        Assert.Equal(new Color(0xfff2daff), theme.ColorScheme.TertiaryContainer);
        Assert.Equal(new Color(0xff523f5f), theme.ColorScheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), theme.ColorScheme.TertiaryFixed);
        Assert.Equal(new Color(0xffd6bee4), theme.ColorScheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff251431), theme.ColorScheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff523f5f), theme.ColorScheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffba1a1a), theme.ColorScheme.Error);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnError);
        Assert.Equal(new Color(0xffffdad6), theme.ColorScheme.ErrorContainer);
        Assert.Equal(new Color(0xff93000a), theme.ColorScheme.OnErrorContainer);
        Assert.Equal(new Color(0xff73777f), theme.ColorScheme.Outline);
        Assert.Equal(new Color(0xffc3c7cf), theme.ColorScheme.OutlineVariant);
        Assert.Equal(new Color(0xfff8f9ff), theme.ColorScheme.Background);
        Assert.Equal(new Color(0xff191c20), theme.ColorScheme.OnBackground);
        Assert.Equal(new Color(0xfff8f9ff), theme.ColorScheme.Surface);
        Assert.Equal(new Color(0xfff8f9ff), theme.ColorScheme.SurfaceBright);
        Assert.Equal(new Color(0xffd8dae0), theme.ColorScheme.SurfaceDim);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xfff2f3fa), theme.ColorScheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xffeceef4), theme.ColorScheme.SurfaceContainer);
        Assert.Equal(new Color(0xffe6e8ee), theme.ColorScheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xffe1e2e8), theme.ColorScheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xff191c20), theme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xffdfe2eb), theme.ColorScheme.SurfaceVariant);
        Assert.Equal(new Color(0xff43474e), theme.ColorScheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xff2e3135), theme.ColorScheme.InverseSurface);
        Assert.Equal(new Color(0xffeff0f7), theme.ColorScheme.OnInverseSurface);
        Assert.Equal(new Color(0xffa0cafd), theme.ColorScheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Shadow);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Scrim);
        Assert.Equal(new Color(0xff36618e), theme.ColorScheme.SurfaceTint);
        Assert.Equal(Brightness.Light, theme.ColorScheme.Brightness);

        Assert.Equal(theme.ColorScheme.Primary, theme.PrimaryColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CanvasColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CardColor);
        Assert.Equal(theme.ColorScheme.Outline, theme.DividerColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.DialogBackgroundColor);
        Assert.Equal(theme.ColorScheme.OnPrimary, theme.IndicatorColor);
        Assert.False(theme.ApplyElevationOverlayColor);
    }

    [Fact(DisplayName = "ThemeData can generate a dark colorScheme from colorSchemeSeed")]
    public void ThemeDataCanGenerateADarkColorSchemeFromColorSchemeSeed()
    {
        var theme = new ThemeData(colorSchemeSeed: MaterialColors.Blue, brightness: Brightness.Dark);

        Assert.Equal(new Color(0xffa0cafd), theme.ColorScheme.Primary);
        Assert.Equal(new Color(0xff003258), theme.ColorScheme.OnPrimary);
        Assert.Equal(new Color(0xff194975), theme.ColorScheme.PrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), theme.ColorScheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffd1e4ff), theme.ColorScheme.PrimaryFixed);
        Assert.Equal(new Color(0xffa0cafd), theme.ColorScheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff001d36), theme.ColorScheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff194975), theme.ColorScheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xffbbc7db), theme.ColorScheme.Secondary);
        Assert.Equal(new Color(0xff253140), theme.ColorScheme.OnSecondary);
        Assert.Equal(new Color(0xff3b4858), theme.ColorScheme.SecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), theme.ColorScheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffd7e3f7), theme.ColorScheme.SecondaryFixed);
        Assert.Equal(new Color(0xffbbc7db), theme.ColorScheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff101c2b), theme.ColorScheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff3b4858), theme.ColorScheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xffd6bee4), theme.ColorScheme.Tertiary);
        Assert.Equal(new Color(0xff3b2948), theme.ColorScheme.OnTertiary);
        Assert.Equal(new Color(0xff523f5f), theme.ColorScheme.TertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), theme.ColorScheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xfff2daff), theme.ColorScheme.TertiaryFixed);
        Assert.Equal(new Color(0xffd6bee4), theme.ColorScheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff251431), theme.ColorScheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff523f5f), theme.ColorScheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffffb4ab), theme.ColorScheme.Error);
        Assert.Equal(new Color(0xff690005), theme.ColorScheme.OnError);
        Assert.Equal(new Color(0xff93000a), theme.ColorScheme.ErrorContainer);
        Assert.Equal(new Color(0xffffdad6), theme.ColorScheme.OnErrorContainer);
        Assert.Equal(new Color(0xff8d9199), theme.ColorScheme.Outline);
        Assert.Equal(new Color(0xff43474e), theme.ColorScheme.OutlineVariant);
        Assert.Equal(new Color(0xff111418), theme.ColorScheme.Background);
        Assert.Equal(new Color(0xffe1e2e8), theme.ColorScheme.OnBackground);
        Assert.Equal(new Color(0xff111418), theme.ColorScheme.Surface);
        Assert.Equal(new Color(0xff111418), theme.ColorScheme.SurfaceDim);
        Assert.Equal(new Color(0xff36393e), theme.ColorScheme.SurfaceBright);
        Assert.Equal(new Color(0xff0b0e13), theme.ColorScheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xff191c20), theme.ColorScheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xff1d2024), theme.ColorScheme.SurfaceContainer);
        Assert.Equal(new Color(0xff272a2f), theme.ColorScheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xff32353a), theme.ColorScheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xffe1e2e8), theme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xff43474e), theme.ColorScheme.SurfaceVariant);
        Assert.Equal(new Color(0xffc3c7cf), theme.ColorScheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xffe1e2e8), theme.ColorScheme.InverseSurface);
        Assert.Equal(new Color(0xff2e3135), theme.ColorScheme.OnInverseSurface);
        Assert.Equal(new Color(0xff36618e), theme.ColorScheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Shadow);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Scrim);
        Assert.Equal(new Color(0xffa0cafd), theme.ColorScheme.SurfaceTint);
        Assert.Equal(Brightness.Dark, theme.ColorScheme.Brightness);

        Assert.Equal(theme.ColorScheme.Surface, theme.PrimaryColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CanvasColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CardColor);
        Assert.Equal(theme.ColorScheme.Outline, theme.DividerColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.DialogBackgroundColor);
        Assert.Equal(theme.ColorScheme.OnSurface, theme.IndicatorColor);
        Assert.True(theme.ApplyElevationOverlayColor);
    }

    [Fact(DisplayName = "ThemeData can generate a default M3 light colorScheme when useMaterial3 is true")]
    public void ThemeDataCanGenerateADefaultM3LightColorSchemeWhenUseMaterial3IsTrue()
    {
        var theme = new ThemeData();

        Assert.Equal(new Color(0xff6750a4), theme.ColorScheme.Primary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnPrimary);
        Assert.Equal(new Color(0xffeaddff), theme.ColorScheme.PrimaryContainer);
        Assert.Equal(new Color(0xff4f378b), theme.ColorScheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffeaddff), theme.ColorScheme.PrimaryFixed);
        Assert.Equal(new Color(0xffd0bcff), theme.ColorScheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff21005d), theme.ColorScheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff4f378b), theme.ColorScheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xff625b71), theme.ColorScheme.Secondary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnSecondary);
        Assert.Equal(new Color(0xffe8def8), theme.ColorScheme.SecondaryContainer);
        Assert.Equal(new Color(0xff4a4458), theme.ColorScheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffe8def8), theme.ColorScheme.SecondaryFixed);
        Assert.Equal(new Color(0xffccc2dc), theme.ColorScheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff1d192b), theme.ColorScheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff4a4458), theme.ColorScheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xff7d5260), theme.ColorScheme.Tertiary);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnTertiary);
        Assert.Equal(new Color(0xffffd8e4), theme.ColorScheme.TertiaryContainer);
        Assert.Equal(new Color(0xff633b48), theme.ColorScheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xffffd8e4), theme.ColorScheme.TertiaryFixed);
        Assert.Equal(new Color(0xffefb8c8), theme.ColorScheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff31111d), theme.ColorScheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff633b48), theme.ColorScheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xffb3261e), theme.ColorScheme.Error);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.OnError);
        Assert.Equal(new Color(0xfff9dedc), theme.ColorScheme.ErrorContainer);
        Assert.Equal(new Color(0xff8c1d18), theme.ColorScheme.OnErrorContainer);
        Assert.Equal(new Color(0xff79747e), theme.ColorScheme.Outline);
        Assert.Equal(new Color(0xfffef7ff), theme.ColorScheme.Background);
        Assert.Equal(new Color(0xff1d1b20), theme.ColorScheme.OnBackground);
        Assert.Equal(new Color(0xfffef7ff), theme.ColorScheme.Surface);
        Assert.Equal(new Color(0xff1d1b20), theme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xffe7e0ec), theme.ColorScheme.SurfaceVariant);
        Assert.Equal(new Color(0xff49454f), theme.ColorScheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xfffef7ff), theme.ColorScheme.SurfaceBright);
        Assert.Equal(new Color(0xffded8e1), theme.ColorScheme.SurfaceDim);
        Assert.Equal(new Color(0xfff3edf7), theme.ColorScheme.SurfaceContainer);
        Assert.Equal(new Color(0xffe6e0e9), theme.ColorScheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xffece6f0), theme.ColorScheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xffffffff), theme.ColorScheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xfff7f2fa), theme.ColorScheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xff322f35), theme.ColorScheme.InverseSurface);
        Assert.Equal(new Color(0xfff5eff7), theme.ColorScheme.OnInverseSurface);
        Assert.Equal(new Color(0xffd0bcff), theme.ColorScheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Shadow);
        Assert.Equal(Brightness.Light, theme.ColorScheme.Brightness);

        Assert.Equal(theme.ColorScheme.Primary, theme.PrimaryColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CanvasColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CardColor);
        Assert.Equal(theme.ColorScheme.Outline, theme.DividerColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.DialogBackgroundColor);
        Assert.Equal(theme.ColorScheme.OnPrimary, theme.IndicatorColor);
        Assert.False(theme.ApplyElevationOverlayColor);
    }

    [Fact(DisplayName = "ThemeData.dark() can generate a default M3 dark colorScheme when useMaterial3 is true")]
    public void ThemeDataDarkCanGenerateADefaultM3DarkColorSchemeWhenUseMaterial3IsTrue()
    {
        var theme = ThemeData.Dark;
        Assert.Equal(new Color(0xffd0bcff), theme.ColorScheme.Primary);
        Assert.Equal(new Color(0xff381e72), theme.ColorScheme.OnPrimary);
        Assert.Equal(new Color(0xff4f378b), theme.ColorScheme.PrimaryContainer);
        Assert.Equal(new Color(0xffeaddff), theme.ColorScheme.OnPrimaryContainer);
        Assert.Equal(new Color(0xffeaddff), theme.ColorScheme.PrimaryFixed);
        Assert.Equal(new Color(0xffd0bcff), theme.ColorScheme.PrimaryFixedDim);
        Assert.Equal(new Color(0xff21005d), theme.ColorScheme.OnPrimaryFixed);
        Assert.Equal(new Color(0xff4f378b), theme.ColorScheme.OnPrimaryFixedVariant);
        Assert.Equal(new Color(0xffccc2dc), theme.ColorScheme.Secondary);
        Assert.Equal(new Color(0xff332d41), theme.ColorScheme.OnSecondary);
        Assert.Equal(new Color(0xff4a4458), theme.ColorScheme.SecondaryContainer);
        Assert.Equal(new Color(0xffe8def8), theme.ColorScheme.OnSecondaryContainer);
        Assert.Equal(new Color(0xffe8def8), theme.ColorScheme.SecondaryFixed);
        Assert.Equal(new Color(0xffccc2dc), theme.ColorScheme.SecondaryFixedDim);
        Assert.Equal(new Color(0xff1d192b), theme.ColorScheme.OnSecondaryFixed);
        Assert.Equal(new Color(0xff4a4458), theme.ColorScheme.OnSecondaryFixedVariant);
        Assert.Equal(new Color(0xffefb8c8), theme.ColorScheme.Tertiary);
        Assert.Equal(new Color(0xff492532), theme.ColorScheme.OnTertiary);
        Assert.Equal(new Color(0xff633b48), theme.ColorScheme.TertiaryContainer);
        Assert.Equal(new Color(0xffffd8e4), theme.ColorScheme.OnTertiaryContainer);
        Assert.Equal(new Color(0xffffd8e4), theme.ColorScheme.TertiaryFixed);
        Assert.Equal(new Color(0xffefb8c8), theme.ColorScheme.TertiaryFixedDim);
        Assert.Equal(new Color(0xff31111d), theme.ColorScheme.OnTertiaryFixed);
        Assert.Equal(new Color(0xff633b48), theme.ColorScheme.OnTertiaryFixedVariant);
        Assert.Equal(new Color(0xfff2b8b5), theme.ColorScheme.Error);
        Assert.Equal(new Color(0xff601410), theme.ColorScheme.OnError);
        Assert.Equal(new Color(0xff8c1d18), theme.ColorScheme.ErrorContainer);
        Assert.Equal(new Color(0xfff9dedc), theme.ColorScheme.OnErrorContainer);
        Assert.Equal(new Color(0xff938f99), theme.ColorScheme.Outline);
        Assert.Equal(new Color(0xff141218), theme.ColorScheme.Background);
        Assert.Equal(new Color(0xffe6e0e9), theme.ColorScheme.OnBackground);
        Assert.Equal(new Color(0xff141218), theme.ColorScheme.Surface);
        Assert.Equal(new Color(0xffe6e0e9), theme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xff49454f), theme.ColorScheme.SurfaceVariant);
        Assert.Equal(new Color(0xffcac4d0), theme.ColorScheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xff3b383e), theme.ColorScheme.SurfaceBright);
        Assert.Equal(new Color(0xff141218), theme.ColorScheme.SurfaceDim);
        Assert.Equal(new Color(0xff211f26), theme.ColorScheme.SurfaceContainer);
        Assert.Equal(new Color(0xff36343b), theme.ColorScheme.SurfaceContainerHighest);
        Assert.Equal(new Color(0xff2b2930), theme.ColorScheme.SurfaceContainerHigh);
        Assert.Equal(new Color(0xff0f0d13), theme.ColorScheme.SurfaceContainerLowest);
        Assert.Equal(new Color(0xff1d1b20), theme.ColorScheme.SurfaceContainerLow);
        Assert.Equal(new Color(0xffe6e0e9), theme.ColorScheme.InverseSurface);
        Assert.Equal(new Color(0xff322f35), theme.ColorScheme.OnInverseSurface);
        Assert.Equal(new Color(0xff6750a4), theme.ColorScheme.InversePrimary);
        Assert.Equal(new Color(0xff000000), theme.ColorScheme.Shadow);
        Assert.Equal(Brightness.Dark, theme.ColorScheme.Brightness);

        Assert.Equal(theme.ColorScheme.Surface, theme.PrimaryColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CanvasColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.CardColor);
        Assert.Equal(theme.ColorScheme.Outline, theme.DividerColor);
        Assert.Equal(theme.ColorScheme.Surface, theme.DialogBackgroundColor);
        Assert.Equal(theme.ColorScheme.OnSurface, theme.IndicatorColor);
        Assert.True(theme.ApplyElevationOverlayColor);
    }

    [Fact(DisplayName = "ThemeData.from a light color scheme sets appropriate values")]
    public void ThemeDataFromALightColorSchemeSetsAppropriateValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightColors = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: lightColors);

        Assert.Equal(Brightness.Light, theme.Brightness);
        Assert.Equal(lightColors.Primary, theme.PrimaryColor);
        Assert.Equal(lightColors.Surface, theme.CardColor);
        Assert.Equal(lightColors.Surface, theme.CanvasColor);
        Assert.Equal(lightColors.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(lightColors.Surface, theme.DialogBackgroundColor);
        Assert.False(theme.ApplyElevationOverlayColor);
    }

    [Fact(DisplayName = "ThemeData.from a dark color scheme sets appropriate values")]
    public void ThemeDataFromADarkColorSchemeSetsAppropriateValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var darkColors = ColorScheme.Dark();
        var theme = ThemeData.From(colorScheme: darkColors);

        Assert.Equal(Brightness.Dark, theme.Brightness);
        // in dark theme's the color used for main components is surface instead of primary
        Assert.Equal(darkColors.Surface, theme.PrimaryColor);
        Assert.Equal(darkColors.Surface, theme.CardColor);
        Assert.Equal(darkColors.Surface, theme.CanvasColor);
        Assert.Equal(darkColors.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(darkColors.Surface, theme.DialogBackgroundColor);
        Assert.True(theme.ApplyElevationOverlayColor);
    }

    [Theory(DisplayName = "splashFactory is InkSparkle only for Android non-web when useMaterial3 is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SplashFactoryIsInkSparkleOnlyForAndroidNonWebWhenUseMaterial3IsTrue(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        // Basic check that this theme is in fact using material 3.
        Assert.True(theme.UseMaterial3);

        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.Android:
                if (false)
                {
                    Assert.Equal(InkRipple.SplashFactory, theme.SplashFactory);
                }
                else
                {
                    Assert.Equal(InkSparkle.SplashFactory, theme.SplashFactory);
                }
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(InkRipple.SplashFactory, theme.SplashFactory);
                break;
        }
    }

    [Theory(DisplayName =
        "splashFactory is InkSplash for every platform scenario, including Android non-web, when useMaterial3 "
        + "is false")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SplashFactoryIsInkSplashForEveryPlatformScenarioIncludingAndroidNonWebWhenUseMaterial3IsFa(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);

        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(InkSplash.SplashFactory, theme.SplashFactory);
                break;
        }
    }
}
