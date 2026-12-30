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

// Dart parity source: material_ui/test/theme_data_test.dart (material_ui 1.14.0)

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

    [Fact(DisplayName = "ThemeData supports Material 3 contrast levels")]
    public void ThemeDataSupportsMaterial3ContrastLevels()
    {
        var standardTheme = new ThemeData();
        var mediumContrastTheme = new ThemeData(contrastLevel: ContrastLevel.Medium);
        var highContrastTheme = new ThemeData(contrastLevel: ContrastLevel.High);
        var darkMediumContrastTheme = new ThemeData(brightness: Brightness.Dark, contrastLevel: ContrastLevel.Medium);
        var darkHighContrastTheme = new ThemeData(brightness: Brightness.Dark, contrastLevel: ContrastLevel.High);

        Assert.NotEqual(mediumContrastTheme.ColorScheme.Primary, standardTheme.ColorScheme.Primary);
        Assert.Equal(new Color(0xFF4F378B), mediumContrastTheme.ColorScheme.Primary);
        Assert.Equal(new Color(0xFF000000), mediumContrastTheme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xFF381E72), highContrastTheme.ColorScheme.Primary);
        Assert.Equal(new Color(0xFF000000), highContrastTheme.ColorScheme.OnSurfaceVariant);
        Assert.Equal(new Color(0xFFEADDFF), darkMediumContrastTheme.ColorScheme.Primary);
        Assert.Equal(new Color(0xFFFFFFFF), darkMediumContrastTheme.ColorScheme.OnSurface);
        Assert.Equal(new Color(0xFFF6EDFF), darkHighContrastTheme.ColorScheme.Primary);
        Assert.Equal(new Color(0xFFFFFFFF), darkHighContrastTheme.ColorScheme.OnSurfaceVariant);
    }

    [Fact(DisplayName = "ThemeData supports custom Material 3 contrast levels from seed colors")]
    public void ThemeDataSupportsCustomMaterial3ContrastLevelsFromSeedColors()
    {
        double contrastLevel = 0.25;
        var theme = new ThemeData(colorSchemeSeed: MaterialColors.Blue, contrastLevel: contrastLevel);

        Assert.Equal(
            ColorScheme.FromSeed(seedColor: MaterialColors.Blue, contrastLevel: contrastLevel),
            theme.ColorScheme);
    }

    [DebugOnlyFact(DisplayName = "ThemeData requires a seed color for custom contrast levels")]
    public void ThemeDataRequiresASeedColorForCustomContrastLevels()
    {
        Assert.Throws<AssertionError>(() => new ThemeData(contrastLevel: 0.25));
        Assert.Throws<AssertionError>(() => new ThemeData(colorScheme: ColorScheme.Light(), contrastLevel: 0.25));
    }

    [DebugOnlyFact(DisplayName = "ThemeData throws for contrast levels outside the valid range")]
    public void ThemeDataThrowsForContrastLevelsOutsideTheValidRange()
    {
        Assert.Throws<AssertionError>(() => new ThemeData(contrastLevel: -1.5));
        Assert.Throws<AssertionError>(() => new ThemeData(contrastLevel: 1.5));
    }

    [Fact(DisplayName = "ThemeData allows precision errors at contrast level limits")]
    public void ThemeDataAllowsPrecisionErrorsAtContrastLevelLimits()
    {
        double precisionError = Constants.PrecisionErrorTolerance / 2.0;

        Assert.NotNull(new ThemeData(colorSchemeSeed: MaterialColors.Blue, contrastLevel: -1.0 - precisionError));
        Assert.NotNull(new ThemeData(colorSchemeSeed: MaterialColors.Blue, contrastLevel: 1.0 + precisionError));
    }

    [Theory(DisplayName =
        "Defaults to MaterialTapTargetBehavior.padded on mobile platforms and "
        + "MaterialTapTargetBehavior.shrinkWrap on desktop")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultsToMaterialTapTargetBehaviorPaddedOnMobilePlatformsAndMaterialTapTargetBehaviorShri(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(platform: PlatformDefaults.TargetPlatform);
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
                Assert.Equal(MaterialTapTargetSize.Padded, themeData.MaterialTapTargetSize);
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(MaterialTapTargetSize.ShrinkWrap, themeData.MaterialTapTargetSize);
                break;
        }
    }

    [Fact(DisplayName = "Can estimate brightness - directly")]
    public void CanEstimateBrightnessDirectly()
    {
        Assert.Equal(Brightness.Light, ThemeData.EstimateBrightnessForColor(MaterialColors.White));
        Assert.Equal(Brightness.Dark, ThemeData.EstimateBrightnessForColor(MaterialColors.Black));
        Assert.Equal(Brightness.Dark, ThemeData.EstimateBrightnessForColor(MaterialColors.Blue));
        Assert.Equal(Brightness.Light, ThemeData.EstimateBrightnessForColor(MaterialColors.Yellow));
        Assert.Equal(Brightness.Dark, ThemeData.EstimateBrightnessForColor(MaterialColors.DeepOrange));
        Assert.Equal(Brightness.Light, ThemeData.EstimateBrightnessForColor(MaterialColors.Orange));
        Assert.Equal(Brightness.Light, ThemeData.EstimateBrightnessForColor(MaterialColors.Lime));
        Assert.Equal(Brightness.Light, ThemeData.EstimateBrightnessForColor(MaterialColors.Grey));
        Assert.Equal(Brightness.Dark, ThemeData.EstimateBrightnessForColor(MaterialColors.Teal));
        Assert.Equal(Brightness.Dark, ThemeData.EstimateBrightnessForColor(MaterialColors.Indigo));
    }

    [Theory(DisplayName = "VisualDensity.adaptivePlatformDensity returns adaptive values")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void VisualDensityAdaptivePlatformDensityReturnsAdaptiveValues(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
                Assert.Equal(VisualDensity.Standard, VisualDensity.AdaptivePlatformDensity);
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(VisualDensity.Compact, VisualDensity.AdaptivePlatformDensity);
                break;
        }
    }

    [Theory(DisplayName = "VisualDensity.getDensityForPlatform returns adaptive values")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void VisualDensityGetDensityForPlatformReturnsAdaptiveValues(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
                Assert.Equal(
                    VisualDensity.Standard,
                    VisualDensity.DefaultDensityForPlatform(PlatformDefaults.DebugTargetPlatformOverride!.Value));
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(
                    VisualDensity.Compact,
                    VisualDensity.DefaultDensityForPlatform(PlatformDefaults.DebugTargetPlatformOverride!.Value));
                break;
        }
    }

    [Theory(DisplayName = "VisualDensity in ThemeData defaults to \"compact\" on desktop and \"standard\" on mobile")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void VisualDensityInThemeDataDefaultsToCompactOnDesktopAndStandardOnMobile(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
                Assert.Equal(VisualDensity.Standard, themeData.VisualDensity);
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(VisualDensity.Compact, themeData.VisualDensity);
                break;
        }
    }

    [Theory(DisplayName = "VisualDensity in ThemeData defaults to the right thing when a platform is supplied to it")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void VisualDensityInThemeDataDefaultsToTheRightThingWhenAPlatformIsSuppliedToIt(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData =
            new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride!.Value == TargetPlatform.Android
            ? TargetPlatform.Linux
            : TargetPlatform.Android);
        switch (PlatformDefaults.DebugTargetPlatformOverride!.Value)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(VisualDensity.Standard, themeData.VisualDensity);
                break;
            case TargetPlatform.Android:
                Assert.Equal(VisualDensity.Compact, themeData.VisualDensity);
                break;
        }
    }

    [Fact(DisplayName = "Ensure Visual Density effective constraints are clamped")]
    public void EnsureVisualDensityEffectiveConstraintsAreClamped()
    {
        using FrameworkDartTester tester = CreateTester();
        var square = BoxConstraints.TightFor(width: 35, height: 35);
        BoxConstraints expanded = new VisualDensity(horizontal: 4.0, vertical: 4.0).EffectiveConstraints(square);
        Assert.Equal(35.0, expanded.MinWidth);
        Assert.Equal(35.0, expanded.MinHeight);
        Assert.Equal(35.0, expanded.MaxWidth);
        Assert.Equal(35.0, expanded.MaxHeight);

        BoxConstraints contracted = new VisualDensity(horizontal: -4.0, vertical: -4.0).EffectiveConstraints(square);
        Assert.Equal(19.0, contracted.MinWidth);
        Assert.Equal(19.0, contracted.MinHeight);
        Assert.Equal(35.0, expanded.MaxWidth);
        Assert.Equal(35.0, expanded.MaxHeight);

        var small = BoxConstraints.TightFor(width: 4, height: 4);
        expanded = new VisualDensity(horizontal: 4.0, vertical: 4.0).EffectiveConstraints(small);
        Assert.Equal(4.0, expanded.MinWidth);
        Assert.Equal(4.0, expanded.MinHeight);
        Assert.Equal(4.0, expanded.MaxWidth);
        Assert.Equal(4.0, expanded.MaxHeight);

        contracted = new VisualDensity(horizontal: -4.0, vertical: -4.0).EffectiveConstraints(small);
        Assert.Equal(0.0, contracted.MinWidth);
        Assert.Equal(0.0, contracted.MinHeight);
        Assert.Equal(4.0, expanded.MaxWidth);
        Assert.Equal(4.0, expanded.MaxHeight);
    }

    [Fact(DisplayName = "Ensure Visual Density effective constraints expand and contract")]
    public void EnsureVisualDensityEffectiveConstraintsExpandAndContract()
    {
        using FrameworkDartTester tester = CreateTester();
        var square = BoxConstraints.Unbounded;
        BoxConstraints expanded = new VisualDensity(horizontal: 4.0, vertical: 4.0).EffectiveConstraints(square);
        Assert.Equal(16.0, expanded.MinWidth);
        Assert.Equal(16.0, expanded.MinHeight);
        Assert.Equal(double.PositiveInfinity, expanded.MaxWidth);
        Assert.Equal(double.PositiveInfinity, expanded.MaxHeight);

        BoxConstraints contracted = new VisualDensity(horizontal: -4.0, vertical: -4.0).EffectiveConstraints(square);
        Assert.Equal(0.0, contracted.MinWidth);
        Assert.Equal(0.0, contracted.MinHeight);
        Assert.Equal(double.PositiveInfinity, expanded.MaxWidth);
        Assert.Equal(double.PositiveInfinity, expanded.MaxHeight);
    }

    private static readonly Key ContainerKey = new ValueKey<string>("container");

    [Fact(DisplayName = "can be obtained")]
    public void CanBeObtained()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(extensions: new HashSet<ThemeExtension>
            {
                new MyThemeExtensionA(color1: MaterialColors.Black, color2: MaterialColors.Amber),
                new MyThemeExtensionB(textStyle: new TextStyle(FontSize: 50))
            }),
            home: new Container(key: ContainerKey)));

        ThemeData theme = Theme.Of(tester.Element(Find.ByKey(ContainerKey)));

        Assert.Equal(MaterialColors.Black, theme.Extension<MyThemeExtensionA>()!.Color1);
        Assert.Equal(MaterialColors.Amber, theme.Extension<MyThemeExtensionA>()!.Color2);
        Assert.Equal(new TextStyle(FontSize: 50), theme.Extension<MyThemeExtensionB>()!.TextStyle);
    }

    [Fact(DisplayName = "can use copyWith")]
    public void CanUseCopyWith()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(extensions: new HashSet<ThemeExtension>
            {
                new MyThemeExtensionA(
                    color1: MaterialColors.Black,
                    color2: MaterialColors.Amber).CopyWith(color1: MaterialColors.Blue)
            }),
            home: new Container(key: ContainerKey)));

        ThemeData theme = Theme.Of(tester.Element(Find.ByKey(ContainerKey)));

        Assert.Equal(MaterialColors.Blue, theme.Extension<MyThemeExtensionA>()!.Color1);
        Assert.Equal(MaterialColors.Amber, theme.Extension<MyThemeExtensionA>()!.Color2);
    }

    [Fact(DisplayName = "can lerp")]
    public void CanLerp()
    {
        using FrameworkDartTester tester = CreateTester();
        var extensionA1 = new MyThemeExtensionA(color1: MaterialColors.Black, color2: MaterialColors.Amber);
        var extensionA2 = new MyThemeExtensionA(color1: MaterialColors.White, color2: MaterialColors.Blue);
        var extensionB1 = new MyThemeExtensionB(textStyle: new TextStyle(FontSize: 50));
        var extensionB2 = new MyThemeExtensionB(textStyle: new TextStyle(FontSize: 100));

        // Both ThemeData arguments include both extensions.
        ThemeData lerped = ThemeData.Lerp(
            new ThemeData(extensions: [extensionA1, extensionB1]),
            new ThemeData(extensions: new HashSet<ThemeExtension> { extensionA2, extensionB2 }),
            0.5);

        AssertSameColor(new Color(0xff7f7f7f), lerped.Extension<MyThemeExtensionA>()!.Color1);
        AssertSameColor(new Color(0xff90ab7d), lerped.Extension<MyThemeExtensionA>()!.Color2);
        Assert.Equal(new TextStyle(FontSize: 75), lerped.Extension<MyThemeExtensionB>()!.TextStyle);

        // Missing from 2nd ThemeData
        lerped = ThemeData.Lerp(
            new ThemeData(extensions: new HashSet<ThemeExtension> { extensionA1, extensionB1 }),
            new ThemeData(extensions: new HashSet<ThemeExtension> { extensionB2 }),
            0.5);
        AssertSameColor(MaterialColors.Black, lerped.Extension<MyThemeExtensionA>()!.Color1); // Not lerped
        AssertSameColor(MaterialColors.Amber, lerped.Extension<MyThemeExtensionA>()!.Color2); // Not lerped
        Assert.Equal(new TextStyle(FontSize: 75), lerped.Extension<MyThemeExtensionB>()!.TextStyle);

        // Missing from 1st ThemeData
        lerped = ThemeData.Lerp(
            new ThemeData(extensions: new HashSet<ThemeExtension> { extensionA1 }),
            new ThemeData(extensions: new HashSet<ThemeExtension> { extensionA2, extensionB2 }),
            0.5);
        AssertSameColor(new Color(0xff7f7f7f), lerped.Extension<MyThemeExtensionA>()!.Color1);
        AssertSameColor(new Color(0xff90ab7d), lerped.Extension<MyThemeExtensionA>()!.Color2);
        Assert.Equal(new TextStyle(FontSize: 100), lerped.Extension<MyThemeExtensionB>()!.TextStyle); // Not lerped
    }

    [Fact(DisplayName = "should return null on extension not found")]
    public void ShouldReturnNullOnExtensionNotFound()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(extensions: new HashSet<ThemeExtension>());

        Assert.Null(theme.Extension<MyThemeExtensionA>());
    }

    [Fact(DisplayName = "copyWith, ==, hashCode basics")]
    public void CopyWithHashCodeBasics()
    {
        Assert.Equal(new ThemeData().CopyWith(), new ThemeData());
        Assert.Equal(new ThemeData().CopyWith().GetHashCode(), new ThemeData().GetHashCode());
    }

    [Fact(DisplayName = "== and hashCode include focusColor and hoverColor")]
    public void AndHashCodeIncludeFocusColorAndHoverColor()
    {
        // regression test for https://github.com/flutter/flutter/issues/91587
        // Focus color and hover color are used in the default button theme, so
        // use an empty one to ensure that just focus and hover colors are tested.
        var buttonTheme = new ButtonThemeData();

        var focusColorBlack = new ThemeData(focusColor: MaterialColors.Black, buttonTheme: buttonTheme);
        var focusColorWhite = new ThemeData(focusColor: MaterialColors.White, buttonTheme: buttonTheme);
        Assert.True(!Equals(focusColorBlack, focusColorWhite));
        Assert.True(focusColorBlack.GetHashCode() != focusColorWhite.GetHashCode());

        var hoverColorBlack = new ThemeData(hoverColor: MaterialColors.Black, buttonTheme: buttonTheme);
        var hoverColorWhite = new ThemeData(hoverColor: MaterialColors.White, buttonTheme: buttonTheme);
        Assert.True(!Equals(hoverColorBlack, hoverColorWhite));
        Assert.True(hoverColorBlack.GetHashCode() != hoverColorWhite.GetHashCode());
    }

    [Fact(DisplayName = "ThemeData.copyWith correctly creates new ThemeData with all copied arguments")]
    public void ThemeDataCopyWithCorrectlyCreatesNewThemeDataWithAllCopiedArguments()
    {
        using FrameworkDartTester tester = CreateTester();
        var sliderTheme = SliderThemeData.FromPrimaryColors(
            primaryColor: MaterialColors.Black,
            primaryColorDark: MaterialColors.Black,
            primaryColorLight: MaterialColors.Black,
            valueIndicatorTextStyle: new TextStyle(Color: MaterialColors.Black));

        var chipTheme = ChipThemeData.FromDefaults(
            primaryColor: MaterialColors.Black,
            secondaryColor: MaterialColors.White,
            labelStyle: new TextStyle(Color: MaterialColors.Black));

        var pageTransitionTheme =
            new PageTransitionsTheme(builders: new Dictionary<TargetPlatform, PageTransitionsBuilder>
        {
            [TargetPlatform.IOS] = new CupertinoPageTransitionsBuilder(),
            [TargetPlatform.MacOS] = new CupertinoPageTransitionsBuilder()
        });

        var theme = ThemeData.Light with
        {
            AdaptationMap = new Dictionary<Type, Adaptation>(),
            ApplyElevationOverlayColor = false,
            CupertinoOverrideTheme = null,
            Extensions = new Dictionary<Type, ThemeExtension>(),
            InputDecorationTheme = ThemeData.Dark.InputDecorationTheme.CopyWith(border: new OutlineInputBorder()),
            MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap,
            PageTransitionsTheme = pageTransitionTheme,
            Platform = TargetPlatform.IOS,
            ScrollbarTheme = new ScrollbarThemeData(radius: Radius.Circular(10.0)),
            SplashFactory = InkRipple.SplashFactory,
            UseMaterial3 = false,
            VisualDensity = VisualDensity.Standard,
            CanvasColor = MaterialColors.Black,
            CardColor = MaterialColors.Black,
            ColorScheme = ColorScheme.Light(),
            DisabledColor = MaterialColors.Black,
            DividerColor = MaterialColors.Black,
            FocusColor = MaterialColors.Black,
            HighlightColor = MaterialColors.Black,
            HintColor = MaterialColors.Black,
            HoverColor = MaterialColors.Black,
            PrimaryColor = MaterialColors.Black,
            PrimaryColorDark = MaterialColors.Black,
            PrimaryColorLight = MaterialColors.Black,
            ScaffoldBackgroundColor = MaterialColors.Black,
            SecondaryHeaderColor = MaterialColors.Black,
            ShadowColor = MaterialColors.Black,
            SplashColor = MaterialColors.Black,
            UnselectedWidgetColor = MaterialColors.Black,
            IconTheme = ThemeData.Dark.IconTheme,
            PrimaryIconTheme = ThemeData.Dark.IconTheme,
            PrimaryTextTheme = ThemeData.Dark.TextTheme,
            TextTheme = ThemeData.Dark.TextTheme,
            Typography = Typography.Material2018(),
            ActionIconTheme = new ActionIconThemeData(),
            AppBarTheme = new AppBarThemeData(BackgroundColor: MaterialColors.Black),
            BadgeTheme = new BadgeThemeData(BackgroundColor: MaterialColors.Black),
            BannerTheme = new MaterialBannerThemeData(BackgroundColor: MaterialColors.Black),
            BottomAppBarTheme = new BottomAppBarThemeData(Color: MaterialColors.Black),
            BottomNavigationBarTheme = new BottomNavigationBarThemeData(Type: BottomNavigationBarType.Fixed),
            BottomSheetTheme = new BottomSheetThemeData(BackgroundColor: MaterialColors.Black),
            ButtonTheme = new ButtonThemeData(ColorScheme: ColorScheme.Dark()),
            CardTheme = new CardThemeData(Color: MaterialColors.Black),
            CarouselViewTheme = new CarouselViewThemeData(),
            CheckboxTheme = new CheckboxThemeData(),
            ChipTheme = chipTheme,
            DataTableTheme = new DataTableThemeData(),
            DatePickerTheme = new DatePickerThemeData(),
            DialogTheme = new DialogThemeData(BackgroundColor: MaterialColors.Black),
            DividerTheme = new DividerThemeData(Color: MaterialColors.Black),
            DrawerTheme = new DrawerThemeData(),
            DropdownMenuTheme = new DropdownMenuThemeData(),
            ElevatedButtonTheme = new ElevatedButtonThemeData(
                style: ElevatedButton.StyleFrom(backgroundColor: MaterialColors.Green)),
            ExpansionTileTheme = new ExpansionTileThemeData(BackgroundColor: MaterialColors.Black),
            FilledButtonTheme = new FilledButtonThemeData(
                style: FilledButton.StyleFrom(foregroundColor: MaterialColors.Green)),
            FloatingActionButtonTheme = new FloatingActionButtonThemeData(BackgroundColor: MaterialColors.Black),
            IconButtonTheme = new IconButtonThemeData(
                style: IconButton.StyleFrom(foregroundColor: MaterialColors.Pink)),
            ListTileTheme = new ListTileThemeData(),
            LoadingIndicatorTheme = new LoadingIndicatorThemeData(),
            MenuBarTheme = new MenuBarThemeData(
                style: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Black))),
            MenuButtonTheme = new MenuButtonThemeData(
                style: MenuItemButton.StyleFrom(backgroundColor: MaterialColors.Black)),
            MenuTheme = new MenuThemeData(
                style: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Black))),
            NavigationBarTheme = new NavigationBarThemeData(BackgroundColor: MaterialColors.Black),
            NavigationDrawerTheme = new NavigationDrawerThemeData(BackgroundColor: MaterialColors.Black),
            NavigationRailTheme = new NavigationRailThemeData(BackgroundColor: MaterialColors.Black),
            OutlinedButtonTheme = new OutlinedButtonThemeData(
                style: OutlinedButton.StyleFrom(foregroundColor: MaterialColors.Blue)),
            PopupMenuTheme = new PopupMenuThemeData(Color: MaterialColors.Black),
            ProgressIndicatorTheme = new ProgressIndicatorThemeData(),
            RadioTheme = new RadioThemeData(),
            SearchBarTheme = new SearchBarThemeData(),
            SearchViewTheme = new SearchViewThemeData(),
            SegmentedButtonTheme = new SegmentedButtonThemeData(),
            SliderTheme = sliderTheme,
            SnackBarTheme = new SnackBarThemeData(backgroundColor: MaterialColors.Black),
            SwitchTheme = new SwitchThemeData(),
            TabBarTheme = new TabBarThemeData(LabelColor: MaterialColors.Black),
            TextButtonTheme = new TextButtonThemeData(style: TextButton.StyleFrom(foregroundColor: MaterialColors.Red)),
            TextSelectionTheme = new TextSelectionThemeData(CursorColor: MaterialColors.Black),
            TimePickerTheme = new TimePickerThemeData(BackgroundColor: MaterialColors.Black),
            ToggleButtonsTheme = new ToggleButtonsThemeData(TextStyle: new TextStyle(Color: MaterialColors.Black)),
            TooltipTheme = new TooltipThemeData(Height: 100),
            ButtonBarTheme = new ButtonBarThemeData(Alignment: MainAxisAlignment.Start),
            DialogBackgroundColor = MaterialColors.Black,
            IndicatorColor = MaterialColors.Black,
        };

        var otherSliderTheme = SliderThemeData.FromPrimaryColors(
            primaryColor: MaterialColors.White,
            primaryColorDark: MaterialColors.White,
            primaryColorLight: MaterialColors.White,
            valueIndicatorTextStyle: new TextStyle(Color: MaterialColors.White));

        var otherChipTheme = ChipThemeData.FromDefaults(
            primaryColor: MaterialColors.White,
            secondaryColor: MaterialColors.Black,
            labelStyle: new TextStyle(Color: MaterialColors.White));

        var otherTheme = ThemeData.Light with
        {
            AdaptationMap = new Dictionary<Type, Adaptation>
            {
                [typeof(SwitchThemeData)] = new SwitchThemeAdaptation()
            },
            ApplyElevationOverlayColor = true,
            CupertinoOverrideTheme = new ThemeData().CupertinoOverrideTheme,
            Extensions = new Dictionary<Type, ThemeExtension>
            {
                [typeof(MyThemeExtensionB)] = new MyThemeExtensionB(textStyle: new TextStyle())
            },
            InputDecorationTheme = new ThemeData().InputDecorationTheme.CopyWith(border: InputBorder.None),
            MaterialTapTargetSize = MaterialTapTargetSize.Padded,
            PageTransitionsTheme = new PageTransitionsTheme(),
            Platform = TargetPlatform.Android,
            ScrollbarTheme = new ScrollbarThemeData(radius: Radius.Circular(10.0)),
            SplashFactory = InkRipple.SplashFactory,
            UseMaterial3 = true,
            VisualDensity = VisualDensity.Standard,
            CanvasColor = MaterialColors.White,
            CardColor = MaterialColors.White,
            ColorScheme = ColorScheme.Light(),
            DisabledColor = MaterialColors.White,
            DividerColor = MaterialColors.White,
            FocusColor = MaterialColors.White,
            HighlightColor = MaterialColors.White,
            HintColor = MaterialColors.White,
            HoverColor = MaterialColors.White,
            PrimaryColor = MaterialColors.White,
            PrimaryColorDark = MaterialColors.White,
            PrimaryColorLight = MaterialColors.White,
            ScaffoldBackgroundColor = MaterialColors.White,
            SecondaryHeaderColor = MaterialColors.White,
            ShadowColor = MaterialColors.White,
            SplashColor = MaterialColors.White,
            UnselectedWidgetColor = MaterialColors.White,
            IconTheme = new ThemeData().IconTheme,
            PrimaryIconTheme = new ThemeData().IconTheme,
            PrimaryTextTheme = new ThemeData().TextTheme,
            TextTheme = new ThemeData().TextTheme,
            Typography = Typography.Material2018(platform: TargetPlatform.IOS),
            ActionIconTheme = new ActionIconThemeData(),
            AppBarTheme = new AppBarThemeData(BackgroundColor: MaterialColors.White),
            BadgeTheme = new BadgeThemeData(BackgroundColor: MaterialColors.Black),
            BannerTheme = new MaterialBannerThemeData(BackgroundColor: MaterialColors.White),
            BottomAppBarTheme = new BottomAppBarThemeData(Color: MaterialColors.White),
            BottomNavigationBarTheme = new BottomNavigationBarThemeData(Type: BottomNavigationBarType.Shifting),
            BottomSheetTheme = new BottomSheetThemeData(BackgroundColor: MaterialColors.White),
            ButtonTheme = new ButtonThemeData(ColorScheme: ColorScheme.Light()),
            CardTheme = new CardThemeData(Color: MaterialColors.White),
            CarouselViewTheme = new CarouselViewThemeData(),
            CheckboxTheme = new CheckboxThemeData(),
            ChipTheme = otherChipTheme,
            DataTableTheme = new DataTableThemeData(),
            DatePickerTheme = new DatePickerThemeData(backgroundColor: MaterialColors.Amber),
            DialogTheme = new DialogThemeData(BackgroundColor: MaterialColors.White),
            DividerTheme = new DividerThemeData(Color: MaterialColors.White),
            DrawerTheme = new DrawerThemeData(),
            DropdownMenuTheme = new DropdownMenuThemeData(),
            ElevatedButtonTheme = new ElevatedButtonThemeData(),
            ExpansionTileTheme = new ExpansionTileThemeData(BackgroundColor: MaterialColors.Black),
            FilledButtonTheme = new FilledButtonThemeData(),
            FloatingActionButtonTheme = new FloatingActionButtonThemeData(BackgroundColor: MaterialColors.White),
            IconButtonTheme = new IconButtonThemeData(),
            ListTileTheme = new ListTileThemeData(),
            LoadingIndicatorTheme = new LoadingIndicatorThemeData(Color: MaterialColors.Black),
            MenuBarTheme = new MenuBarThemeData(
                style: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.White))),
            MenuButtonTheme = new MenuButtonThemeData(
                style: MenuItemButton.StyleFrom(backgroundColor: MaterialColors.Black)),
            MenuTheme = new MenuThemeData(
                style: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.White))),
            NavigationBarTheme = new NavigationBarThemeData(BackgroundColor: MaterialColors.White),
            NavigationDrawerTheme = new NavigationDrawerThemeData(BackgroundColor: MaterialColors.White),
            NavigationRailTheme = new NavigationRailThemeData(BackgroundColor: MaterialColors.White),
            OutlinedButtonTheme = new OutlinedButtonThemeData(),
            PopupMenuTheme = new PopupMenuThemeData(Color: MaterialColors.White),
            ProgressIndicatorTheme = new ProgressIndicatorThemeData(),
            RadioTheme = new RadioThemeData(),
            SearchBarTheme = new SearchBarThemeData(),
            SearchViewTheme = new SearchViewThemeData(),
            SegmentedButtonTheme = new SegmentedButtonThemeData(),
            SliderTheme = otherSliderTheme,
            SnackBarTheme = new SnackBarThemeData(backgroundColor: MaterialColors.White),
            SwitchTheme = new SwitchThemeData(),
            TabBarTheme = new TabBarThemeData(LabelColor: MaterialColors.White),
            TextButtonTheme = new TextButtonThemeData(),
            TextSelectionTheme = new TextSelectionThemeData(CursorColor: MaterialColors.White),
            TimePickerTheme = new TimePickerThemeData(BackgroundColor: MaterialColors.White),
            ToggleButtonsTheme = new ToggleButtonsThemeData(TextStyle: new TextStyle(Color: MaterialColors.White)),
            TooltipTheme = new TooltipThemeData(Height: 100),
            ButtonBarTheme = new ButtonBarThemeData(Alignment: MainAxisAlignment.End),
            DialogBackgroundColor = MaterialColors.White,
            IndicatorColor = MaterialColors.White,
        };

        ThemeData themeDataCopy = (theme.CopyWith(
            adaptations: otherTheme.AdaptationMap.Values,
            extensions: otherTheme.Extensions.Values,
            cupertinoOverrideTheme: otherTheme.CupertinoOverrideTheme) with
        {
            ApplyElevationOverlayColor = otherTheme.ApplyElevationOverlayColor,
            InputDecorationTheme = otherTheme.InputDecorationTheme,
            MaterialTapTargetSize = otherTheme.MaterialTapTargetSize,
            PageTransitionsTheme = otherTheme.PageTransitionsTheme,
            Platform = otherTheme.Platform,
            ScrollbarTheme = otherTheme.ScrollbarTheme,
            SplashFactory = otherTheme.SplashFactory,
            UseMaterial3 = otherTheme.UseMaterial3,
            VisualDensity = otherTheme.VisualDensity,
            CanvasColor = otherTheme.CanvasColor,
            CardColor = otherTheme.CardColor,
            ColorScheme = otherTheme.ColorScheme,
            DisabledColor = otherTheme.DisabledColor,
            DividerColor = otherTheme.DividerColor,
            FocusColor = otherTheme.FocusColor,
            HighlightColor = otherTheme.HighlightColor,
            HintColor = otherTheme.HintColor,
            HoverColor = otherTheme.HoverColor,
            PrimaryColor = otherTheme.PrimaryColor,
            PrimaryColorDark = otherTheme.PrimaryColorDark,
            PrimaryColorLight = otherTheme.PrimaryColorLight,
            ScaffoldBackgroundColor = otherTheme.ScaffoldBackgroundColor,
            SecondaryHeaderColor = otherTheme.SecondaryHeaderColor,
            ShadowColor = otherTheme.ShadowColor,
            SplashColor = otherTheme.SplashColor,
            UnselectedWidgetColor = otherTheme.UnselectedWidgetColor,
            IconTheme = otherTheme.IconTheme,
            PrimaryIconTheme = otherTheme.PrimaryIconTheme,
            PrimaryTextTheme = otherTheme.PrimaryTextTheme,
            TextTheme = otherTheme.TextTheme,
            Typography = otherTheme.Typography,
            ActionIconTheme = otherTheme.ActionIconTheme,
            AppBarTheme = otherTheme.AppBarTheme,
            BadgeTheme = otherTheme.BadgeTheme,
            BannerTheme = otherTheme.BannerTheme,
            BottomAppBarTheme = otherTheme.BottomAppBarTheme,
            BottomNavigationBarTheme = otherTheme.BottomNavigationBarTheme,
            BottomSheetTheme = otherTheme.BottomSheetTheme,
            ButtonTheme = otherTheme.ButtonTheme,
            CardTheme = otherTheme.CardTheme,
            CheckboxTheme = otherTheme.CheckboxTheme,
            ChipTheme = otherTheme.ChipTheme,
            DataTableTheme = otherTheme.DataTableTheme,
            DialogTheme = otherTheme.DialogTheme,
            DatePickerTheme = otherTheme.DatePickerTheme,
            DividerTheme = otherTheme.DividerTheme,
            DrawerTheme = otherTheme.DrawerTheme,
            ElevatedButtonTheme = otherTheme.ElevatedButtonTheme,
            ExpansionTileTheme = otherTheme.ExpansionTileTheme,
            FilledButtonTheme = otherTheme.FilledButtonTheme,
            FloatingActionButtonTheme = otherTheme.FloatingActionButtonTheme,
            IconButtonTheme = otherTheme.IconButtonTheme,
            ListTileTheme = otherTheme.ListTileTheme,
            LoadingIndicatorTheme = otherTheme.LoadingIndicatorTheme,
            MenuBarTheme = otherTheme.MenuBarTheme,
            MenuButtonTheme = otherTheme.MenuButtonTheme,
            MenuTheme = otherTheme.MenuTheme,
            NavigationBarTheme = otherTheme.NavigationBarTheme,
            NavigationDrawerTheme = otherTheme.NavigationDrawerTheme,
            NavigationRailTheme = otherTheme.NavigationRailTheme,
            OutlinedButtonTheme = otherTheme.OutlinedButtonTheme,
            PopupMenuTheme = otherTheme.PopupMenuTheme,
            ProgressIndicatorTheme = otherTheme.ProgressIndicatorTheme,
            RadioTheme = otherTheme.RadioTheme,
            SearchBarTheme = otherTheme.SearchBarTheme,
            SearchViewTheme = otherTheme.SearchViewTheme,
            SliderTheme = otherTheme.SliderTheme,
            SnackBarTheme = otherTheme.SnackBarTheme,
            SwitchTheme = otherTheme.SwitchTheme,
            TabBarTheme = otherTheme.TabBarTheme,
            TextButtonTheme = otherTheme.TextButtonTheme,
            TextSelectionTheme = otherTheme.TextSelectionTheme,
            TimePickerTheme = otherTheme.TimePickerTheme,
            ToggleButtonsTheme = otherTheme.ToggleButtonsTheme,
            TooltipTheme = otherTheme.TooltipTheme,
            ButtonBarTheme = otherTheme.ButtonBarTheme,
            DialogBackgroundColor = otherTheme.DialogBackgroundColor,
            IndicatorColor = otherTheme.IndicatorColor
        });

        // For the sanity of the reader, make sure these properties are in the same
        // order everywhere that they are separated by section comments (e.g.
        // GENERAL CONFIGURATION). Each section except for deprecations should be
        // alphabetical by symbol name.
        // GENERAL CONFIGURATION
        Assert.Equal(otherTheme.AdaptationMap, themeDataCopy.AdaptationMap);
        Assert.Equal(otherTheme.ApplyElevationOverlayColor, themeDataCopy.ApplyElevationOverlayColor);
        Assert.Equal(otherTheme.CupertinoOverrideTheme, themeDataCopy.CupertinoOverrideTheme);
        Assert.Equal(otherTheme.Extensions, themeDataCopy.Extensions);
        Assert.Equal(otherTheme.InputDecorationTheme, themeDataCopy.InputDecorationTheme);
        Assert.Equal(otherTheme.MaterialTapTargetSize, themeDataCopy.MaterialTapTargetSize);
        Assert.Equal(otherTheme.PageTransitionsTheme, themeDataCopy.PageTransitionsTheme);
        Assert.Equal(otherTheme.Platform, themeDataCopy.Platform);
        Assert.Equal(otherTheme.ScrollbarTheme, themeDataCopy.ScrollbarTheme);
        Assert.Equal(otherTheme.SplashFactory, themeDataCopy.SplashFactory);
        Assert.Equal(otherTheme.UseMaterial3, themeDataCopy.UseMaterial3);
        Assert.Equal(otherTheme.VisualDensity, themeDataCopy.VisualDensity);
        // COLOR
        Assert.Equal(otherTheme.CanvasColor, themeDataCopy.CanvasColor);
        Assert.Equal(otherTheme.CardColor, themeDataCopy.CardColor);
        Assert.Equal(otherTheme.ColorScheme, themeDataCopy.ColorScheme);
        Assert.Equal(otherTheme.DisabledColor, themeDataCopy.DisabledColor);
        Assert.Equal(otherTheme.DividerColor, themeDataCopy.DividerColor);
        Assert.Equal(otherTheme.FocusColor, themeDataCopy.FocusColor);
        Assert.Equal(otherTheme.HighlightColor, themeDataCopy.HighlightColor);
        Assert.Equal(otherTheme.HintColor, themeDataCopy.HintColor);
        Assert.Equal(otherTheme.HoverColor, themeDataCopy.HoverColor);
        Assert.Equal(otherTheme.PrimaryColor, themeDataCopy.PrimaryColor);
        Assert.Equal(otherTheme.PrimaryColorDark, themeDataCopy.PrimaryColorDark);
        Assert.Equal(otherTheme.PrimaryColorLight, themeDataCopy.PrimaryColorLight);
        Assert.Equal(otherTheme.ScaffoldBackgroundColor, themeDataCopy.ScaffoldBackgroundColor);
        Assert.Equal(otherTheme.SecondaryHeaderColor, themeDataCopy.SecondaryHeaderColor);
        Assert.Equal(otherTheme.ShadowColor, themeDataCopy.ShadowColor);
        Assert.Equal(otherTheme.SplashColor, themeDataCopy.SplashColor);
        Assert.Equal(otherTheme.UnselectedWidgetColor, themeDataCopy.UnselectedWidgetColor);
        // TYPOGRAPHY & ICONOGRAPHY
        Assert.Equal(otherTheme.IconTheme, themeDataCopy.IconTheme);
        Assert.Equal(otherTheme.PrimaryIconTheme, themeDataCopy.PrimaryIconTheme);
        Assert.Equal(otherTheme.PrimaryTextTheme, themeDataCopy.PrimaryTextTheme);
        Assert.Equal(otherTheme.TextTheme, themeDataCopy.TextTheme);
        Assert.Equal(otherTheme.Typography, themeDataCopy.Typography);
        // COMPONENT THEMES
        Assert.Equal(otherTheme.ActionIconTheme, themeDataCopy.ActionIconTheme);
        Assert.Equal(otherTheme.AppBarTheme, themeDataCopy.AppBarTheme);
        Assert.Equal(otherTheme.BadgeTheme, themeDataCopy.BadgeTheme);
        Assert.Equal(otherTheme.BannerTheme, themeDataCopy.BannerTheme);
        Assert.Equal(otherTheme.BottomAppBarTheme, themeDataCopy.BottomAppBarTheme);
        Assert.Equal(otherTheme.BottomNavigationBarTheme, themeDataCopy.BottomNavigationBarTheme);
        Assert.Equal(otherTheme.BottomSheetTheme, themeDataCopy.BottomSheetTheme);
        Assert.Equal(otherTheme.ButtonTheme, themeDataCopy.ButtonTheme);
        Assert.Equal(otherTheme.CardTheme, themeDataCopy.CardTheme);
        Assert.Equal(otherTheme.CheckboxTheme, themeDataCopy.CheckboxTheme);
        Assert.Equal(otherTheme.ChipTheme, themeDataCopy.ChipTheme);
        Assert.Equal(otherTheme.DataTableTheme, themeDataCopy.DataTableTheme);
        Assert.Equal(otherTheme.DatePickerTheme, themeDataCopy.DatePickerTheme);
        Assert.Equal(otherTheme.DialogTheme, themeDataCopy.DialogTheme);
        Assert.Equal(otherTheme.DividerTheme, themeDataCopy.DividerTheme);
        Assert.Equal(otherTheme.DrawerTheme, themeDataCopy.DrawerTheme);
        Assert.Equal(otherTheme.ElevatedButtonTheme, themeDataCopy.ElevatedButtonTheme);
        Assert.Equal(otherTheme.ExpansionTileTheme, themeDataCopy.ExpansionTileTheme);
        Assert.Equal(otherTheme.FilledButtonTheme, themeDataCopy.FilledButtonTheme);
        Assert.Equal(otherTheme.FloatingActionButtonTheme, themeDataCopy.FloatingActionButtonTheme);
        Assert.Equal(otherTheme.IconButtonTheme, themeDataCopy.IconButtonTheme);
        Assert.Equal(otherTheme.ListTileTheme, themeDataCopy.ListTileTheme);
        Assert.Equal(otherTheme.LoadingIndicatorTheme, themeDataCopy.LoadingIndicatorTheme);
        Assert.Equal(otherTheme.MenuBarTheme, themeDataCopy.MenuBarTheme);
        Assert.Equal(otherTheme.MenuButtonTheme, themeDataCopy.MenuButtonTheme);
        Assert.Equal(otherTheme.MenuTheme, themeDataCopy.MenuTheme);
        Assert.Equal(otherTheme.NavigationBarTheme, themeDataCopy.NavigationBarTheme);
        Assert.Equal(otherTheme.NavigationRailTheme, themeDataCopy.NavigationRailTheme);
        Assert.Equal(otherTheme.OutlinedButtonTheme, themeDataCopy.OutlinedButtonTheme);
        Assert.Equal(otherTheme.PopupMenuTheme, themeDataCopy.PopupMenuTheme);
        Assert.Equal(otherTheme.ProgressIndicatorTheme, themeDataCopy.ProgressIndicatorTheme);
        Assert.Equal(otherTheme.RadioTheme, themeDataCopy.RadioTheme);
        Assert.Equal(otherTheme.SearchBarTheme, themeDataCopy.SearchBarTheme);
        Assert.Equal(otherTheme.SearchViewTheme, themeDataCopy.SearchViewTheme);
        Assert.Equal(otherTheme.SliderTheme, themeDataCopy.SliderTheme);
        Assert.Equal(otherTheme.SnackBarTheme, themeDataCopy.SnackBarTheme);
        Assert.Equal(otherTheme.SwitchTheme, themeDataCopy.SwitchTheme);
        Assert.Equal(otherTheme.TabBarTheme, themeDataCopy.TabBarTheme);
        Assert.Equal(otherTheme.TextButtonTheme, themeDataCopy.TextButtonTheme);
        Assert.Equal(otherTheme.TextSelectionTheme, themeDataCopy.TextSelectionTheme);
        Assert.Equal(otherTheme.TextSelectionTheme.SelectionColor, themeDataCopy.TextSelectionTheme.SelectionColor);
        Assert.Equal(otherTheme.TextSelectionTheme.CursorColor, themeDataCopy.TextSelectionTheme.CursorColor);
        Assert.Equal(
            otherTheme.TextSelectionTheme.SelectionHandleColor,
            themeDataCopy.TextSelectionTheme.SelectionHandleColor);
        Assert.Equal(otherTheme.TimePickerTheme, themeDataCopy.TimePickerTheme);
        Assert.Equal(otherTheme.ToggleButtonsTheme, themeDataCopy.ToggleButtonsTheme);
        Assert.Equal(otherTheme.TooltipTheme, themeDataCopy.TooltipTheme);
        // DEPRECATED (newest deprecations at the bottom)
        Assert.Equal(otherTheme.ButtonBarTheme, themeDataCopy.ButtonBarTheme);
        Assert.Equal(otherTheme.DialogBackgroundColor, themeDataCopy.DialogBackgroundColor);
        Assert.Equal(otherTheme.IndicatorColor, themeDataCopy.IndicatorColor);
    }

    [Fact(DisplayName = "ThemeData.toString has less than 200 characters output")]
    public void ThemeDataToStringHasLessThan200CharactersOutput()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test makes sure that the ThemeData debug output doesn't get too
        // verbose, which has been a problem in the past.
        var darkColors = ColorScheme.Dark();
        var darkTheme = ThemeData.From(colorScheme: darkColors);

        Assert.True(darkTheme.ToString().Length < 200);

        var lightColors = ColorScheme.Light();
        var lightTheme = ThemeData.From(colorScheme: lightColors);

        Assert.True(lightTheme.ToString().Length < 200);
    }

    [DebugOnlyFact(DisplayName = "ThemeData brightness parameter overrides ColorScheme brightness")]
    public void ThemeDataBrightnessParameterOverridesColorSchemeBrightness()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightColors = ColorScheme.Light();
        Assert.Throws<AssertionError>(() => new ThemeData(colorScheme: lightColors, brightness: Brightness.Dark));
    }

    [Fact(DisplayName = "ThemeData.copyWith brightness parameter overrides ColorScheme brightness")]
    public void ThemeDataCopyWithBrightnessParameterOverridesColorSchemeBrightness()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightColors = ColorScheme.Light();
        ThemeData theme = ThemeData.From(colorScheme: lightColors).CopyWith(brightness: Brightness.Dark);

        // The brightness parameter only overrides ColorScheme.brightness.
        Assert.Equal(Brightness.Dark, theme.Brightness);
        Assert.Equal(Brightness.Dark, theme.ColorScheme.Brightness);
        Assert.Equal(lightColors.Primary, theme.PrimaryColor);
        Assert.Equal(lightColors.Surface, theme.CardColor);
        Assert.Equal(lightColors.Surface, theme.CanvasColor);
        Assert.Equal(lightColors.Surface, theme.ScaffoldBackgroundColor);
        Assert.Equal(lightColors.Surface, theme.DialogBackgroundColor);
        Assert.False(theme.ApplyElevationOverlayColor);
    }

    [DebugOnlyFact(DisplayName = "ThemeData diagnostics include all properties")]
    public void ThemeDataDiagnosticsIncludeAllProperties()
    {
        // List of properties must match the properties in ThemeData.hashCode()
        var expectedPropertyNames = new HashSet<string>
        {
            "adaptations",
            "applyElevationOverlayColor",
            "cupertinoOverrideTheme",
            "extensions",
            "inputDecorationTheme",
            "materialTapTargetSize",
            "pageTransitionsTheme",
            "platform",
            "scrollbarTheme",
            "splashFactory",
            "visualDensity",
            "useMaterial3",
            "colorScheme",
            "primaryColor",
            "primaryColorLight",
            "primaryColorDark",
            "focusColor",
            "hoverColor",
            "shadowColor",
            "canvasColor",
            "scaffoldBackgroundColor",
            "cardColor",
            "dividerColor",
            "highlightColor",
            "splashColor",
            "unselectedWidgetColor",
            "disabledColor",
            "secondaryHeaderColor",
            "hintColor",
            "typography",
            "textTheme",
            "primaryTextTheme",
            "iconTheme",
            "primaryIconTheme",
            "actionIconTheme",
            "appBarTheme",
            "badgeTheme",
            "bannerTheme",
            "bottomAppBarTheme",
            "bottomNavigationBarTheme",
            "bottomSheetTheme",
            "buttonTheme",
            "cardTheme",
            "carouselViewTheme",
            "checkboxTheme",
            "chipTheme",
            "dataTableTheme",
            "datePickerTheme",
            "dialogTheme",
            "dividerTheme",
            "drawerTheme",
            "dropdownMenuTheme",
            "elevatedButtonTheme",
            "expansionTileTheme",
            "filledButtonTheme",
            "floatingActionButtonTheme",
            "iconButtonTheme",
            "listTileTheme",
            "loadingIndicatorTheme",
            "menuBarTheme",
            "menuButtonTheme",
            "menuTheme",
            "navigationBarTheme",
            "navigationDrawerTheme",
            "navigationRailTheme",
            "outlinedButtonTheme",
            "popupMenuTheme",
            "progressIndicatorTheme",
            "radioTheme",
            "searchBarTheme",
            "searchViewTheme",
            "segmentedButtonTheme",
            "sliderTheme",
            "snackBarTheme",
            "switchTheme",
            "tabBarTheme",
            "textButtonTheme",
            "textSelectionTheme",
            "timePickerTheme",
            "toggleButtonsTheme",
            "tooltipTheme",
            "buttonBarTheme",
            "dialogBackgroundColor",
            "indicatorColor"
        };

        var properties = new DiagnosticPropertiesBuilder();
        new ThemeData().DebugFillProperties(properties);
        List<string> propertyNameList = properties.Properties.Select<DiagnosticsNode, string?>(
            node => node.Name).OfType<string>().ToList();
        HashSet<string> propertyNames = propertyNameList.ToHashSet();

        // Ensure there are no duplicates.
        Assert.Equal(propertyNames.Count, propertyNameList.Count);

        // Ensure they are all there.
        Assert.Equal(expectedPropertyNames, propertyNames);
    }

    private static readonly Key ContainerKey2 = new ValueKey<string>("container");

    [Fact(DisplayName = "can be obtained")]
    public void CanBeObtained2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(adaptations: [new StringAdaptation(), new SwitchThemeAdaptation()]),
            home: new Container(key: ContainerKey2)));

        ThemeData theme = Theme.Of(tester.Element(Find.ByKey(ContainerKey2)));
        string adaptiveString = theme.GetAdaptation<string>()!.Adapt(theme, "Default theme");
        SwitchThemeData adaptiveSwitchTheme = theme.GetAdaptation<SwitchThemeData>()!.Adapt(theme, theme.SwitchTheme);

        Assert.Equal("Adaptive theme.", adaptiveString);
        AssertSameColor(MaterialColors.Brown, adaptiveSwitchTheme.ThumbColor?.Resolve(new HashSet<WidgetState>()));
    }

    [Fact(DisplayName = "should return null on extension not found")]
    public void ShouldReturnNullOnExtensionNotFound2()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(adaptations: [new StringAdaptation()]);

        Assert.Null(theme.GetAdaptation<SwitchThemeAdaptation>());
    }

    [DebugOnlyFact(DisplayName =
        "ThemeData.brightness not matching ColorScheme.brightness throws a helpful error message")]
    public void ThemeDataBrightnessNotMatchingColorSchemeBrightnessThrowsAHelpfulErrorMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        AssertionError? error = null;

        // Test `ColorScheme.light()` and `ThemeData.brightness == Brightness.dark`.
        try
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(colorScheme: ColorScheme.Light(), brightness: Brightness.Dark),
                home: new Placeholder()));
        }
        catch (AssertionError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Contains(
                "ThemeData.brightness does not match ColorScheme.brightness. "
                    + "Either override ColorScheme.brightness or ThemeData.brightness to "
                    + "match the other.",
                error?.Message);
        }

        // Test `ColorScheme.dark()` and `ThemeData.brightness == Brightness.light`.
        try
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(colorScheme: ColorScheme.Dark(), brightness: Brightness.Light),
                home: new Placeholder()));
        }
        catch (AssertionError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Contains(
                "ThemeData.brightness does not match ColorScheme.brightness. "
                    + "Either override ColorScheme.brightness or ThemeData.brightness to "
                    + "match the other.",
                error?.Message);
        }

        // Test `ColorScheme.fromSeed()` and `ThemeData.brightness == Brightness.dark`.
        try
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    colorScheme: ColorScheme.FromSeed(seedColor: new Color(0xffff0000)),
                    brightness: Brightness.Dark),
                home: new Placeholder()));
        }
        catch (AssertionError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Contains(
                "ThemeData.brightness does not match ColorScheme.brightness. "
                    + "Either override ColorScheme.brightness or ThemeData.brightness to "
                    + "match the other.",
                error?.Message);
        }

        // Test `ColorScheme.fromSeed()` using `Brightness.dark` and `ThemeData.brightness ==
        // Brightness.light`.
        try
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    colorScheme: ColorScheme.FromSeed(seedColor: new Color(0xffff0000), brightness: Brightness.Dark),
                    brightness: Brightness.Light),
                home: new Placeholder()));
        }
        catch (AssertionError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Contains(
                "ThemeData.brightness does not match ColorScheme.brightness. "
                    + "Either override ColorScheme.brightness or ThemeData.brightness to "
                    + "match the other.",
                error?.Message);
        }
    }

    private sealed class MyThemeExtensionA : ThemeExtension<MyThemeExtensionA>
    {
        public MyThemeExtensionA(Color? color1, Color? color2)
        {
            Color1 = color1;
            Color2 = color2;
        }

        public Color? Color1 { get; }

        public Color? Color2 { get; }

        public MyThemeExtensionA CopyWith(Color? color1 = null, Color? color2 = null)
        {
            return new MyThemeExtensionA(color1: color1 ?? this.Color1, color2: color2 ?? this.Color2);
        }

        public override MyThemeExtensionA Lerp(MyThemeExtensionA? other, double t)
        {
            if (other is not MyThemeExtensionA)
            {
                return this;
            }
            return new MyThemeExtensionA(
                color1: Color.Lerp(Color1, other.Color1, t),
                color2: Color.Lerp(Color2, other.Color2, t));
        }
    }

    private sealed class MyThemeExtensionB : ThemeExtension<MyThemeExtensionB>
    {
        public MyThemeExtensionB(TextStyle? textStyle)
        {
            TextStyle = textStyle;
        }

        public TextStyle? TextStyle { get; }

        public MyThemeExtensionB CopyWith(Color? color = null, TextStyle? textStyle = null)
        {
            return new MyThemeExtensionB(textStyle: textStyle ?? this.TextStyle);
        }

        public override MyThemeExtensionB Lerp(MyThemeExtensionB? other, double t)
        {
            if (other is not MyThemeExtensionB)
            {
                return this;
            }
            return new MyThemeExtensionB(textStyle: TextStyle.Lerp(TextStyle, other.TextStyle, t));
        }
    }

    private sealed class SwitchThemeAdaptation : Adaptation<SwitchThemeData>
    {
        public SwitchThemeAdaptation()
        {
        }

        public override SwitchThemeData Adapt(ThemeData theme, SwitchThemeData defaultValue) =>
            new SwitchThemeData(ThumbColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown));
    }

    private sealed class StringAdaptation : Adaptation<string>
    {
        public StringAdaptation()
        {
        }

        public override string Adapt(ThemeData theme, string defaultValue) => "Adaptive theme.";
    }
}
