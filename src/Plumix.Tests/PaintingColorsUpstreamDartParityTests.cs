using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/colors_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintingColorsUpstreamDartParityTests : UpstreamDartTestBase
{
    private const double DoubleColorPrecision = 0.01;

    [Fact(DisplayName = "HSVColor control test")]
    public void HSVColorControlTest()
    {
        var color = HSVColor.FromAHSV(0.7, 28.0, 0.3, 0.6);

        DartMatchers.HasOneLineDescription(color.ToString());
        Assert.Equal(HSVColor.FromAHSV(0.7, 28.0, 0.3, 0.6).GetHashCode(), color.GetHashCode());

        Assert.Equal(HSVColor.FromAHSV(0.8, 28.0, 0.3, 0.6), color.WithAlpha(0.8));
        Assert.Equal(HSVColor.FromAHSV(0.7, 123.0, 0.3, 0.6), color.WithHue(123.0));
        Assert.Equal(HSVColor.FromAHSV(0.7, 28.0, 0.9, 0.6), color.WithSaturation(0.9));
        Assert.Equal(HSVColor.FromAHSV(0.7, 28.0, 0.3, 0.1), color.WithValue(0.1));

        Assert.Equal(new Color(0xb399816b), color.ToColor());

        HSVColor result = HSVColor.Lerp(color, HSVColor.FromAHSV(0.3, 128.0, 0.7, 0.2), 0.25)!;
        Assert.Equal(0.6, result.Alpha, 1e-10);
        Assert.Equal(53.0, result.Hue, 1e-10);
        Assert.True(result.Saturation > 0.3999);
        Assert.True(result.Saturation < 0.4001);
        Assert.Equal(0.5, result.Value, 1e-10);
    }

    [Fact(DisplayName = "HSVColor hue sweep test")]
    public void HSVColorHueSweepTest()
    {
        List<Color> output = [];
        for (double hue = 0.0; hue <= 360.0; hue += 36.0)
        {
            var hsvColor = HSVColor.FromAHSV(1.0, hue, 1.0, 1.0);
            Color color = hsvColor.ToColor();
            output.Add(color);
            if (hue != 360.0)
            {
                // Check that it's reversible.
                DartMatchers.Near(hsvColor, HSVColor.FromColor(color), DoubleColorPrecision);
            }
        }
        List<Color> expectedColors =
        [
            new Color(0xffff0000),
            new Color(0xffff9900),
            new Color(0xffccff00),
            new Color(0xff33ff00),
            new Color(0xff00ff66),
            new Color(0xff00ffff),
            new Color(0xff0066ff),
            new Color(0xff3300ff),
            new Color(0xffcc00ff),
            new Color(0xffff0099),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSVColor saturation sweep test")]
    public void HSVColorSaturationSweepTest()
    {
        List<Color> output = [];
        for (double saturation = 0.0; saturation < 1.0; saturation += 0.1)
        {
            var hslColor = HSVColor.FromAHSV(1.0, 0.0, saturation, 1.0);
            Color color = hslColor.ToColor();
            output.Add(color);
            // Check that it's reversible.
            DartMatchers.Near(hslColor, HSVColor.FromColor(color), DoubleColorPrecision);
        }
        List<Color> expectedColors =
        [
            new Color(0xffffffff),
            new Color(0xffffe6e6),
            new Color(0xffffcccc),
            new Color(0xffffb3b3),
            new Color(0xffff9999),
            new Color(0xffff8080),
            new Color(0xffff6666),
            new Color(0xffff4d4d),
            new Color(0xffff3333),
            new Color(0xffff1a1a),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSVColor value sweep test")]
    public void HSVColorValueSweepTest()
    {
        List<Color> output = [];
        for (double value = 0.0; value < 1.0; value += 0.1)
        {
            var hsvColor = HSVColor.FromAHSV(1.0, 0.0, 1.0, value);
            Color color = hsvColor.ToColor();
            output.Add(color);
            // Check that it's reversible. Discontinuities at the ends for saturation,
            // so we skip those.
            if (value >= DoubleColorPrecision && value <= (1.0 - DoubleColorPrecision))
            {
                DartMatchers.Near(hsvColor, HSVColor.FromColor(color), DoubleColorPrecision);
            }
        }
        List<Color> expectedColors =
        [
            new Color(0xff000000),
            new Color(0xff1a0000),
            new Color(0xff330000),
            new Color(0xff4d0000),
            new Color(0xff660000),
            new Color(0xff800000),
            new Color(0xff990000),
            new Color(0xffb30000),
            new Color(0xffcc0000),
            new Color(0xffe50000),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSVColor.lerp identical a,b")]
    public void HSVColorLerpIdenticalAB()
    {
        Assert.Null(HSVColor.Lerp(null, null, 0.0));
        var color = HSVColor.FromAHSV(1.0, 0.0, 1.0, 1.0);
        Assert.True(ReferenceEquals(HSVColor.Lerp(color, color, 0.5), color));
    }

    [Fact(DisplayName = "HSVColor lerps hue correctly.")]
    public void HSVColorLerpsHueCorrectly()
    {
        List<Color> output = [];
        var startColor = HSVColor.FromAHSV(1.0, 0.0, 1.0, 1.0);
        var endColor = HSVColor.FromAHSV(1.0, 180.0, 1.0, 1.0);

        for (double t = -0.5; t < 1.5; t += 0.1)
        {
            output.Add(HSVColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xff8000ff),
            new Color(0xffcc00ff),
            new Color(0xffff00e6),
            new Color(0xffff0099),
            new Color(0xffff004c),
            new Color(0xffff0000),
            new Color(0xffff4c00),
            new Color(0xffff9900),
            new Color(0xffffe600),
            new Color(0xffccff00),
            new Color(0xff80ff00),
            new Color(0xff33ff00),
            new Color(0xff00ff19),
            new Color(0xff00ff66),
            new Color(0xff00ffb2),
            new Color(0xff00ffff),
            new Color(0xff00b3ff),
            new Color(0xff0066ff),
            new Color(0xff001aff),
            new Color(0xff3300ff),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Theory(DisplayName = "HSVColor lerps hue along the shortest arc.")]
    [InlineData(300.0, 60.0, 0.25, 330.0)]
    [InlineData(300.0, 60.0, 0.5, 0.0)]
    [InlineData(300.0, 60.0, 0.75, 30.0)]
    [InlineData(60.0, 300.0, 0.25, 30.0)]
    [InlineData(60.0, 300.0, 0.5, 0.0)]
    [InlineData(60.0, 300.0, 0.75, 330.0)]
    [InlineData(350.0, 10.0, 0.5, 0.0)]
    [InlineData(10.0, 350.0, 0.5, 0.0)]
    [InlineData(20.0, 200.0, 0.5, 110.0)]
    [InlineData(0.0, 90.0, 0.5, 45.0)]
    [InlineData(0.0, 360.0, 0.5, 0.0)]
    [InlineData(300.0, 60.0, 1.5, 120.0)]
    [InlineData(300.0, 60.0, -0.5, 240.0)]
    // Antipodal hues are reversible.
    [InlineData(0.0, 180.0, 0.5, 90.0)]
    [InlineData(180.0, 0.0, 0.5, 90.0)]
    [InlineData(60.0, 240.0, 0.75, 195.0)]
    [InlineData(240.0, 60.0, 0.25, 195.0)]
    public void HSVColorLerpsHueAlongTheShortestArc(double startHue, double endHue, double t, double expected)
    {
        HSVColor result = HSVColor.Lerp(
            HSVColor.FromAHSV(1.0, startHue, 1.0, 1.0),
            HSVColor.FromAHSV(1.0, endHue, 1.0, 1.0),
            t)!;
        Assert.Equal(expected, result.Hue, 6);
    }

    [Fact(DisplayName = "HSVColor lerps saturation correctly.")]
    public void HSVColorLerpsSaturationCorrectly()
    {
        List<Color> output = [];
        var startColor = HSVColor.FromAHSV(1.0, 0.0, 0.0, 1.0);
        var endColor = HSVColor.FromAHSV(1.0, 0.0, 1.0, 1.0);

        for (double t = -0.1; t < 1.1; t += 0.1)
        {
            output.Add(HSVColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xffffffff),
            new Color(0xffffffff),
            new Color(0xffffe6e6),
            new Color(0xffffcccc),
            new Color(0xffffb3b3),
            new Color(0xffff9999),
            new Color(0xffff8080),
            new Color(0xffff6666),
            new Color(0xffff4d4d),
            new Color(0xffff3333),
            new Color(0xffff1a1a),
            new Color(0xffff0000),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSVColor lerps value correctly.")]
    public void HSVColorLerpsValueCorrectly()
    {
        List<Color> output = [];
        var startColor = HSVColor.FromAHSV(1.0, 0.0, 1.0, 0.0);
        var endColor = HSVColor.FromAHSV(1.0, 0.0, 1.0, 1.0);

        for (double t = -0.1; t < 1.1; t += 0.1)
        {
            output.Add(HSVColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xff000000),
            new Color(0xff000000),
            new Color(0xff1a0000),
            new Color(0xff330000),
            new Color(0xff4d0000),
            new Color(0xff660000),
            new Color(0xff800000),
            new Color(0xff990000),
            new Color(0xffb30000),
            new Color(0xffcc0000),
            new Color(0xffe50000),
            new Color(0xffff0000),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSLColor control test")]
    public void HSLColorControlTest()
    {
        var color = HSLColor.FromAHSL(0.7, 28.0, 0.3, 0.6);

        DartMatchers.HasOneLineDescription(color.ToString());
        Assert.Equal(HSLColor.FromAHSL(0.7, 28.0, 0.3, 0.6).GetHashCode(), color.GetHashCode());

        Assert.Equal(HSLColor.FromAHSL(0.8, 28.0, 0.3, 0.6), color.WithAlpha(0.8));
        Assert.Equal(HSLColor.FromAHSL(0.7, 123.0, 0.3, 0.6), color.WithHue(123.0));
        Assert.Equal(HSLColor.FromAHSL(0.7, 28.0, 0.9, 0.6), color.WithSaturation(0.9));
        Assert.Equal(HSLColor.FromAHSL(0.7, 28.0, 0.3, 0.1), color.WithLightness(0.1));

        Assert.Equal(new Color(0xb3b8977a), color.ToColor());

        HSLColor result = HSLColor.Lerp(color, HSLColor.FromAHSL(0.3, 128.0, 0.7, 0.2), 0.25)!;
        Assert.Equal(0.6, result.Alpha, 1e-10);
        Assert.Equal(53.0, result.Hue, 1e-10);
        Assert.True(result.Saturation > 0.3999);
        Assert.True(result.Saturation < 0.4001);
        Assert.Equal(0.5, result.Lightness, 1e-10);
    }

    [Fact(DisplayName = "HSLColor hue sweep test")]
    public void HSLColorHueSweepTest()
    {
        List<Color> output = [];
        for (double hue = 0.0; hue <= 360.0; hue += 36.0)
        {
            var hslColor = HSLColor.FromAHSL(1.0, hue, 0.5, 0.5);
            Color color = hslColor.ToColor();
            output.Add(color);
            if (hue != 360.0)
            {
                // Check that it's reversible.
                DartMatchers.Near(hslColor, HSLColor.FromColor(color), DoubleColorPrecision);
            }
        }
        List<Color> expectedColors =
        [
            new Color(0xffbf4040),
            new Color(0xffbf8c40),
            new Color(0xffa6bf40),
            new Color(0xff59bf40),
            new Color(0xff40bf73),
            new Color(0xff40bfbf),
            new Color(0xff4073bf),
            new Color(0xff5940bf),
            new Color(0xffa640bf),
            new Color(0xffbf408c),
            new Color(0xffbf4040),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSLColor saturation sweep test")]
    public void HSLColorSaturationSweepTest()
    {
        List<Color> output = [];
        for (double saturation = 0.0; saturation < 1.0; saturation += 0.1)
        {
            var hslColor = HSLColor.FromAHSL(1.0, 0.0, saturation, 0.5);
            Color color = hslColor.ToColor();
            output.Add(color);
            // Check that it's reversible.
            DartMatchers.Near(hslColor, HSLColor.FromColor(color), DoubleColorPrecision);
        }
        List<Color> expectedColors =
        [
            new Color(0xff808080),
            new Color(0xff8c7373),
            new Color(0xff996666),
            new Color(0xffa65959),
            new Color(0xffb34d4d),
            new Color(0xffbf4040),
            new Color(0xffcc3333),
            new Color(0xffd92626),
            new Color(0xffe51a1a),
            new Color(0xfff20d0d),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSLColor lightness sweep test")]
    public void HSLColorLightnessSweepTest()
    {
        List<Color> output = [];
        for (double lightness = 0.0; lightness < 1.0; lightness += 0.1)
        {
            var hslColor = HSLColor.FromAHSL(1.0, 0.0, 0.5, lightness);
            Color color = hslColor.ToColor();
            output.Add(color);
            // Check that it's reversible. Discontinuities at the ends for saturation,
            // so we skip those.
            if (lightness >= DoubleColorPrecision && lightness <= (1.0 - DoubleColorPrecision))
            {
                DartMatchers.Near(hslColor, HSLColor.FromColor(color), DoubleColorPrecision);
            }
        }
        List<Color> expectedColors =
        [
            new Color(0xff000000),
            new Color(0xff260d0d),
            new Color(0xff4d1a1a),
            new Color(0xff732626),
            new Color(0xff993333),
            new Color(0xffbf4040),
            new Color(0xffcc6666),
            new Color(0xffd98c8c),
            new Color(0xffe6b3b3),
            new Color(0xfff2d9d9),
            new Color(0xffffffff),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSLColor.fromColor tests Pink")]
    public void HSLColorFromColorTestsPink()
    {
        var color = Color.FromARGB(255, 255, 51, 152);
        var hslColor = HSLColor.FromColor(color);
        Assert.Equal(1.0, hslColor.Alpha);
        Assert.Equal(330.0, hslColor.Hue, .3);
        Assert.Equal(1.0, hslColor.Saturation);
        Assert.Equal(0.6, hslColor.Lightness, DoubleColorPrecision);
    }

    [Fact(DisplayName = "HSLColor.fromColor tests White")]
    public void HSLColorFromColorTestsWhite()
    {
        var color = new Color(0xffffffff);
        var hslColor = HSLColor.FromColor(color);
        Assert.Equal(1.0, hslColor.Alpha);
        Assert.Equal(0.0, hslColor.Hue);
        Assert.Equal(0.0, hslColor.Saturation);
        Assert.Equal(1.0, hslColor.Lightness);
    }

    [Fact(DisplayName = "HSLColor.fromColor tests Black")]
    public void HSLColorFromColorTestsBlack()
    {
        var color = new Color(0xff000000);
        var hslColor = HSLColor.FromColor(color);
        Assert.Equal(1.0, hslColor.Alpha);
        Assert.Equal(0.0, hslColor.Hue);
        Assert.Equal(0.0, hslColor.Saturation);
        Assert.Equal(0.0, hslColor.Lightness);
    }

    [Fact(DisplayName = "HSLColor.fromColor tests Gray")]
    public void HSLColorFromColorTestsGray()
    {
        var color = new Color(0xff808080);
        var hslColor = HSLColor.FromColor(color);
        Assert.Equal(1.0, hslColor.Alpha);
        Assert.Equal(0.0, hslColor.Hue);
        Assert.Equal(0.0, hslColor.Saturation);
        Assert.Equal(0.5, hslColor.Lightness, DoubleColorPrecision);
    }

    [Fact(DisplayName = "HSLColor.lerp identical a,b")]
    public void HSLColorLerpIdenticalAB()
    {
        Assert.Null(HSLColor.Lerp(null, null, 0.0));
        var color = HSLColor.FromAHSL(1.0, 0.0, 0.5, 0.5);
        Assert.True(ReferenceEquals(HSLColor.Lerp(color, color, 0.5), color));
    }

    [Fact(DisplayName = "HSLColor lerps hue correctly.")]
    public void HSLColorLerpsHueCorrectly()
    {
        List<Color> output = [];
        var startColor = HSLColor.FromAHSL(1.0, 0.0, 0.5, 0.5);
        var endColor = HSLColor.FromAHSL(1.0, 180.0, 0.5, 0.5);

        for (double t = -0.5; t < 1.5; t += 0.1)
        {
            output.Add(HSLColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xff8040bf),
            new Color(0xffa640bf),
            new Color(0xffbf40b3),
            new Color(0xffbf408c),
            new Color(0xffbf4066),
            new Color(0xffbf4040),
            new Color(0xffbf6640),
            new Color(0xffbf8c40),
            new Color(0xffbfb340),
            new Color(0xffa6bf40),
            new Color(0xff80bf40),
            new Color(0xff59bf40),
            new Color(0xff40bf4c),
            new Color(0xff40bf73),
            new Color(0xff40bf99),
            new Color(0xff40bfbf),
            new Color(0xff4099bf),
            new Color(0xff4073bf),
            new Color(0xff404dbf),
            new Color(0xff5940bf),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Theory(DisplayName = "HSLColor lerps hue along the shortest arc.")]
    [InlineData(300.0, 60.0, 0.25, 330.0)]
    [InlineData(300.0, 60.0, 0.5, 0.0)]
    [InlineData(300.0, 60.0, 0.75, 30.0)]
    [InlineData(60.0, 300.0, 0.25, 30.0)]
    [InlineData(60.0, 300.0, 0.5, 0.0)]
    [InlineData(60.0, 300.0, 0.75, 330.0)]
    [InlineData(350.0, 10.0, 0.5, 0.0)]
    [InlineData(10.0, 350.0, 0.5, 0.0)]
    [InlineData(20.0, 200.0, 0.5, 110.0)]
    [InlineData(0.0, 90.0, 0.5, 45.0)]
    [InlineData(0.0, 360.0, 0.5, 0.0)]
    [InlineData(300.0, 60.0, 1.5, 120.0)]
    [InlineData(300.0, 60.0, -0.5, 240.0)]
    // Antipodal hues are reversible.
    [InlineData(0.0, 180.0, 0.5, 90.0)]
    [InlineData(180.0, 0.0, 0.5, 90.0)]
    [InlineData(60.0, 240.0, 0.75, 195.0)]
    [InlineData(240.0, 60.0, 0.25, 195.0)]
    public void HSLColorLerpsHueAlongTheShortestArc(double startHue, double endHue, double t, double expected)
    {
        HSLColor result = HSLColor.Lerp(
            HSLColor.FromAHSL(1.0, startHue, 0.5, 0.5),
            HSLColor.FromAHSL(1.0, endHue, 0.5, 0.5),
            t)!;
        Assert.Equal(expected, result.Hue, 6);
    }

    [Fact(DisplayName = "HSLColor lerps saturation correctly.")]
    public void HSLColorLerpsSaturationCorrectly()
    {
        List<Color> output = [];
        var startColor = HSLColor.FromAHSL(1.0, 0.0, 0.0, 0.5);
        var endColor = HSLColor.FromAHSL(1.0, 0.0, 1.0, 0.5);

        for (double t = -0.1; t < 1.1; t += 0.1)
        {
            output.Add(HSLColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xff808080),
            new Color(0xff808080),
            new Color(0xff8c7373),
            new Color(0xff996666),
            new Color(0xffa65959),
            new Color(0xffb34d4d),
            new Color(0xffbf4040),
            new Color(0xffcc3333),
            new Color(0xffd92626),
            new Color(0xffe51a1a),
            new Color(0xfff20d0d),
            new Color(0xffff0000),
            new Color(0xffff0000),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "HSLColor lerps lightness correctly.")]
    public void HSLColorLerpsLightnessCorrectly()
    {
        List<Color> output = [];
        var startColor = HSLColor.FromAHSL(1.0, 0.0, 0.5, 0.0);
        var endColor = HSLColor.FromAHSL(1.0, 0.0, 0.5, 1.0);

        for (double t = -0.1; t < 1.1; t += 0.1)
        {
            output.Add(HSLColor.Lerp(startColor, endColor, t)!.ToColor());
        }
        List<Color> expectedColors =
        [
            new Color(0xff000000),
            new Color(0xff000000),
            new Color(0xff260d0d),
            new Color(0xff4d1a1a),
            new Color(0xff732626),
            new Color(0xff993333),
            new Color(0xffbf4040),
            new Color(0xffcc6666),
            new Color(0xffd98c8c),
            new Color(0xffe6b3b3),
            new Color(0xfff2d9d9),
            new Color(0xffffffff),
            new Color(0xffffffff),
        ];
        Assert.Equal(expectedColors, output);
    }

    [Fact(DisplayName = "Wikipedia Examples Table test")]
    public void WikipediaExamplesTableTest()
    {
        // ignore: always_specify_types
        List<(uint, double, double, double, double, double, double, double, double, string)> colors =
        [
            (0xFFFFFFFF, 1.0, 1.0, 1.0, 0.0, 1.0, 1.0, 0.0, 0.0, "white"),
            (0xFF808080, 0.5, 0.5, 0.5, 0.0, 0.5, 0.5, 0.0, 0.0, "gray"),
            (0xFF000000, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, "black"),
            (0xFFFF0000, 1.0, 0.0, 0.0, 0.0, 1.0, 0.5, 1.0, 1.0, "red"),
            (0xFFBFBF00, .75, .75, 0.0, 60.0, .75, .375, 1.0, 1.0, "lime"),
            (0xFF008000, 0.0, 0.5, 0.0, 120.0, 0.5, .25, 1.0, 1.0, "green"),
            (0xFF80FFFF, 0.5, 1.0, 1.0, 180.0, 1.0, 0.75, 0.5, 1.0, "cyan"),
            (0xFF8080FF, 0.5, 0.5, 1.0, 240.0, 1.0, 0.75, 0.5, 1.0, "light purple"),
            (0xFFBF40BF, 0.75, 0.25, 0.75, 300.0, .75, .5, 2.0 / 3.0, .5, "mute magenta"),
        ];

        foreach ((uint rgb, double r, double g, double b, double hue, double v, double l, double sHsv, double sHsl, _)
            in colors)
        {
            var color = Color.From(alpha: 1.0, red: r, green: g, blue: b);
            var intColor = new Color(rgb);
            Assert.Equal(r, intColor.R, DoubleColorPrecision);
            Assert.Equal(g, intColor.G, DoubleColorPrecision);
            Assert.Equal(b, intColor.B, DoubleColorPrecision);
            var hsv = HSVColor.FromAHSV(1.0, hue, sHsv, v);
            var hsl = HSLColor.FromAHSL(1.0, hue, sHsl, l);
            AssertSameColor(intColor, color);
            AssertSameColor(color, hsv.ToColor());
            AssertSameColor(color, hsl.ToColor());
            DartMatchers.Near(hsv, HSVColor.FromColor(color), DoubleColorPrecision);
            DartMatchers.Near(hsl, HSLColor.FromColor(color), DoubleColorPrecision);
        }
    }

    [Fact(DisplayName = "Display P3 to extended sRGB color conversion")]
    public void DisplayP3ToExtendedSRGBColorConversion()
    {
        // P3 #1ECAD3 (30/255, 202/255, 211/255)
        var p3Color = Color.From(
            alpha: 1.0,
            red: 30.0 / 255.0,
            green: 202.0 / 255.0,
            blue: 211.0 / 255.0,
            colorSpace: ColorSpace.DisplayP3);

        Color esrgb = p3Color.WithValues(colorSpace: ColorSpace.ExtendedSRGB);
        Assert.Equal(ColorSpace.ExtendedSRGB, esrgb.ColorSpace);

        // Correct values from linearize -> matrix -> encode pipeline.
        // The red channel must be strongly negative for a P3 teal in extended sRGB.
        // Correct: ~-0.376. Wrong (gamma-encoded matrix): ~-0.120.
        Assert.Equal(-0.376, esrgb.R, 0.01);
        Assert.Equal(0.807, esrgb.G, 0.01);
        Assert.Equal(0.837, esrgb.B, 0.01);
    }

    [Fact(DisplayName = "Display P3 pure green to extended sRGB")]
    public void DisplayP3PureGreenToExtendedSRGB()
    {
        var p3Green = Color.From(alpha: 1.0, red: 0.0, green: 1.0, blue: 0.0, colorSpace: ColorSpace.DisplayP3);
        Color esrgb = p3Green.WithValues(colorSpace: ColorSpace.ExtendedSRGB);

        // P3 pure green -> extended sRGB should have negative red and blue.
        // Correct: R ~-0.512, G ~1.018, B ~-0.311
        Assert.Equal(-0.512, esrgb.R, 0.01);
        Assert.Equal(1.018, esrgb.G, 0.01);
        Assert.Equal(-0.311, esrgb.B, 0.01);
    }

    [Fact(DisplayName = "sRGB to Display P3 round-trip")]
    public void SRGBToDisplayP3RoundTrip()
    {
        var srgbColor = Color.From(alpha: 1.0, red: 0.5, green: 0.3, blue: 0.8);
        // sRGB -> P3 -> sRGB should round-trip.
        Color p3 = srgbColor.WithValues(colorSpace: ColorSpace.DisplayP3);
        Color backToSrgb = p3.WithValues(colorSpace: ColorSpace.ExtendedSRGB);
        Assert.Equal(srgbColor.R, backToSrgb.R, 0.01);
        Assert.Equal(srgbColor.G, backToSrgb.G, 0.01);
        Assert.Equal(srgbColor.B, backToSrgb.B, 0.01);
    }

    [Fact(DisplayName = "ColorDiagnosticsProperty includes valueProperties in JSON")]
    public void ColorDiagnosticsPropertyIncludesValuePropertiesInJSON()
    {
        var property = new ColorProperty("foo", Color.FromARGB(10, 20, 30, 40));
        var valueProperties = (Dictionary<string, object>)property.ToJsonMap(
            new DefaultDiagnosticsSerializationDelegate()).GetValueOrDefault("valueProperties")!;
        Assert.Equal(10, valueProperties.GetValueOrDefault("alpha"));
        Assert.Equal(20, valueProperties.GetValueOrDefault("red"));
        Assert.Equal(30, valueProperties.GetValueOrDefault("green"));
        Assert.Equal(40, valueProperties.GetValueOrDefault("blue"));

        property = new ColorProperty("foo", null);
        Dictionary<string, object?> json = property.ToJsonMap(new DefaultDiagnosticsSerializationDelegate());
        Assert.False(json.ContainsKey("valueProperties"));
    }

    [Fact(DisplayName = "MaterialColor swatch comparison")]
    public void MaterialColorSwatchComparison()
    {
        Dictionary<int, Color> sampleMap = new Dictionary<int, Color>
        {
            [0] = Plumix.Material.Colors.LightBlue,
            [1] = Plumix.Material.Colors.DeepOrange,
            [2] = Plumix.Material.Colors.BlueGrey,
        };
        var first = new MaterialColor(0, sampleMap);
        var second = new MaterialColor(0, sampleMap);
        var third = new MaterialColor(
            0,
            new Dictionary<int, Color>
            {
                [0] = Plumix.Material.Colors.LightBlue,
                [1] = Plumix.Material.Colors.DeepOrange,
                [2] = Plumix.Material.Colors.BlueGrey,
            });
        Assert.True(Equals(first, second));
        Assert.True(Equals(first, third));
    }
}
