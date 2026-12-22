using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/color_scheme_test.dart (fromImageProvider) and, for the quantizer, values
// computed with package material_color_utilities 0.13.0 on the Dart VM.
[Collection(SchedulerTestCollection.Name)]
public sealed class ColorSchemeFromImageProviderDartParityTests
{
    private static readonly byte[] BlueSquarePng =
    [
        0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a, 0x00, 0x00, 0x00, 0x0d, 0x49, 0x48, 0x44, 0x52, 0x00,
        0x00, 0x00, 0x32, 0x00, 0x00, 0x00, 0x32, 0x08, 0x06, 0x00, 0x00, 0x00, 0x1e, 0x3f, 0x88, 0xb1, 0x00,
        0x00, 0x00, 0x48, 0x49, 0x44, 0x41, 0x54, 0x78, 0xda, 0xed, 0xcf, 0x31, 0x0d, 0x00, 0x30, 0x08, 0x00,
        0xb0, 0x61, 0x63, 0x2f, 0xfe, 0x2d, 0x61, 0x05, 0x34, 0xf0, 0x92, 0xd6, 0x41, 0x23, 0x7f, 0xf5, 0x3b,
        0x20, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44,
        0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44, 0x44,
        0x44, 0x44, 0x44, 0x44, 0x44, 0x36, 0x06, 0x03, 0x6e, 0x69, 0x47, 0x12, 0x8e, 0xea, 0xaa, 0x00, 0x00,
        0x00, 0x00, 0x49, 0x45, 0x4e, 0x44, 0xae, 0x42, 0x60, 0x82,
    ];

    [Fact]
    public void FromImageProvider_LightSchemeMatchesFlutter()
    {
        ColorScheme scheme = Complete(ColorScheme.FromImageProvider(new MemoryImage(BlueSquarePng)));

        Assert.Equal(Brightness.Light, scheme.Brightness);
        AssertColors(
            ("primary", scheme.Primary, 0xff575992),
            ("onPrimary", scheme.OnPrimary, 0xffffffff),
            ("primaryContainer", scheme.PrimaryContainer, 0xffe1e0ff),
            ("onPrimaryContainer", scheme.OnPrimaryContainer, 0xff3f4178),
            ("primaryFixed", scheme.PrimaryFixed, 0xffe1e0ff),
            ("primaryFixedDim", scheme.PrimaryFixedDim, 0xffc0c1ff),
            ("onPrimaryFixed", scheme.OnPrimaryFixed, 0xff13144b),
            ("onPrimaryFixedVariant", scheme.OnPrimaryFixedVariant, 0xff3f4178),
            ("secondary", scheme.Secondary, 0xff5d5c72),
            ("onSecondary", scheme.OnSecondary, 0xffffffff),
            ("secondaryContainer", scheme.SecondaryContainer, 0xffe2e0f9),
            ("onSecondaryContainer", scheme.OnSecondaryContainer, 0xff454559),
            ("secondaryFixed", scheme.SecondaryFixed, 0xffe2e0f9),
            ("secondaryFixedDim", scheme.SecondaryFixedDim, 0xffc6c4dd),
            ("onSecondaryFixed", scheme.OnSecondaryFixed, 0xff191a2c),
            ("onSecondaryFixedVariant", scheme.OnSecondaryFixedVariant, 0xff454559),
            ("tertiary", scheme.Tertiary, 0xff79536a),
            ("onTertiary", scheme.OnTertiary, 0xffffffff),
            ("tertiaryContainer", scheme.TertiaryContainer, 0xffffd8ec),
            ("onTertiaryContainer", scheme.OnTertiaryContainer, 0xff5f3c51),
            ("tertiaryFixed", scheme.TertiaryFixed, 0xffffd8ec),
            ("tertiaryFixedDim", scheme.TertiaryFixedDim, 0xffe9b9d3),
            ("onTertiaryFixed", scheme.OnTertiaryFixed, 0xff2e1125),
            ("onTertiaryFixedVariant", scheme.OnTertiaryFixedVariant, 0xff5f3c51),
            ("error", scheme.Error, 0xffba1a1a),
            ("onError", scheme.OnError, 0xffffffff),
            ("errorContainer", scheme.ErrorContainer, 0xffffdad6),
            ("onErrorContainer", scheme.OnErrorContainer, 0xff93000a),
            ("background", scheme.Background, 0xfffcf8ff),
            ("onBackground", scheme.OnBackground, 0xff1b1b21),
            ("surface", scheme.Surface, 0xfffcf8ff),
            ("surfaceDim", scheme.SurfaceDim, 0xffdcd9e0),
            ("surfaceBright", scheme.SurfaceBright, 0xfffcf8ff),
            ("surfaceContainerLowest", scheme.SurfaceContainerLowest, 0xffffffff),
            ("surfaceContainerLow", scheme.SurfaceContainerLow, 0xfff6f2fa),
            ("surfaceContainer", scheme.SurfaceContainer, 0xfff0ecf4),
            ("surfaceContainerHigh", scheme.SurfaceContainerHigh, 0xffeae7ef),
            ("surfaceContainerHighest", scheme.SurfaceContainerHighest, 0xffe4e1e9),
            ("onSurface", scheme.OnSurface, 0xff1b1b21),
            ("surfaceVariant", scheme.SurfaceVariant, 0xffe4e1ec),
            ("onSurfaceVariant", scheme.OnSurfaceVariant, 0xff46464f),
            ("outline", scheme.Outline, 0xff777680),
            ("outlineVariant", scheme.OutlineVariant, 0xffc8c5d0),
            ("shadow", scheme.Shadow, 0xff000000),
            ("scrim", scheme.Scrim, 0xff000000),
            ("inverseSurface", scheme.InverseSurface, 0xff303036),
            ("onInverseSurface", scheme.OnInverseSurface, 0xfff3eff7),
            ("inversePrimary", scheme.InversePrimary, 0xffc0c1ff),
            ("surfaceTint", scheme.SurfaceTint, 0xff575992));
    }

    [Fact]
    public void FromImageProvider_DarkSchemeMatchesFlutter()
    {
        ColorScheme scheme = Complete(ColorScheme.FromImageProvider(
            new MemoryImage(BlueSquarePng),
            brightness: Brightness.Dark));

        Assert.Equal(Brightness.Dark, scheme.Brightness);
        AssertColors(
            ("primary", scheme.Primary, 0xffc0c1ff),
            ("onPrimary", scheme.OnPrimary, 0xff292a60),
            ("primaryContainer", scheme.PrimaryContainer, 0xff3f4178),
            ("onPrimaryContainer", scheme.OnPrimaryContainer, 0xffe1e0ff),
            ("primaryFixed", scheme.PrimaryFixed, 0xffe1e0ff),
            ("primaryFixedDim", scheme.PrimaryFixedDim, 0xffc0c1ff),
            ("onPrimaryFixed", scheme.OnPrimaryFixed, 0xff13144b),
            ("onPrimaryFixedVariant", scheme.OnPrimaryFixedVariant, 0xff3f4178),
            ("secondary", scheme.Secondary, 0xffc6c4dd),
            ("onSecondary", scheme.OnSecondary, 0xff2e2f42),
            ("secondaryContainer", scheme.SecondaryContainer, 0xff454559),
            ("onSecondaryContainer", scheme.OnSecondaryContainer, 0xffe2e0f9),
            ("secondaryFixed", scheme.SecondaryFixed, 0xffe2e0f9),
            ("secondaryFixedDim", scheme.SecondaryFixedDim, 0xffc6c4dd),
            ("onSecondaryFixed", scheme.OnSecondaryFixed, 0xff191a2c),
            ("onSecondaryFixedVariant", scheme.OnSecondaryFixedVariant, 0xff454559),
            ("tertiary", scheme.Tertiary, 0xffe9b9d3),
            ("onTertiary", scheme.OnTertiary, 0xff46263a),
            ("tertiaryContainer", scheme.TertiaryContainer, 0xff5f3c51),
            ("onTertiaryContainer", scheme.OnTertiaryContainer, 0xffffd8ec),
            ("tertiaryFixed", scheme.TertiaryFixed, 0xffffd8ec),
            ("tertiaryFixedDim", scheme.TertiaryFixedDim, 0xffe9b9d3),
            ("onTertiaryFixed", scheme.OnTertiaryFixed, 0xff2e1125),
            ("onTertiaryFixedVariant", scheme.OnTertiaryFixedVariant, 0xff5f3c51),
            ("error", scheme.Error, 0xffffb4ab),
            ("onError", scheme.OnError, 0xff690005),
            ("errorContainer", scheme.ErrorContainer, 0xff93000a),
            ("onErrorContainer", scheme.OnErrorContainer, 0xffffdad6),
            ("background", scheme.Background, 0xff131318),
            ("onBackground", scheme.OnBackground, 0xffe4e1e9),
            ("surface", scheme.Surface, 0xff131318),
            ("surfaceDim", scheme.SurfaceDim, 0xff131318),
            ("surfaceBright", scheme.SurfaceBright, 0xff39383f),
            ("surfaceContainerLowest", scheme.SurfaceContainerLowest, 0xff0e0e13),
            ("surfaceContainerLow", scheme.SurfaceContainerLow, 0xff1b1b21),
            ("surfaceContainer", scheme.SurfaceContainer, 0xff1f1f25),
            ("surfaceContainerHigh", scheme.SurfaceContainerHigh, 0xff2a292f),
            ("surfaceContainerHighest", scheme.SurfaceContainerHighest, 0xff35343a),
            ("onSurface", scheme.OnSurface, 0xffe4e1e9),
            ("surfaceVariant", scheme.SurfaceVariant, 0xff46464f),
            ("onSurfaceVariant", scheme.OnSurfaceVariant, 0xffc8c5d0),
            ("outline", scheme.Outline, 0xff918f9a),
            ("outlineVariant", scheme.OutlineVariant, 0xff46464f),
            ("inverseSurface", scheme.InverseSurface, 0xffe4e1e9),
            ("onInverseSurface", scheme.OnInverseSurface, 0xff303036),
            ("inversePrimary", scheme.InversePrimary, 0xff575992),
            ("surfaceTint", scheme.SurfaceTint, 0xffc0c1ff));
    }

    [Fact]
    public void FromImageProvider_GivenColorsReplaceGeneratedOnes()
    {
        ColorScheme scheme = Complete(ColorScheme.FromImageProvider(
            new MemoryImage(BlueSquarePng),
            primary: new Color(0xff123456)));

        Assert.Equal(new Color(0xff123456), scheme.Primary);
        Assert.Equal(new Color(0xffffffff), scheme.OnPrimary);
    }

    [Theory]
    [InlineData(-1.5)]
    [InlineData(1.5)]
    public void FromImageProvider_RejectsInvalidContrastLevels(double contrastLevel)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Complete(
            ColorScheme.FromImageProvider(new MemoryImage(BlueSquarePng), contrastLevel: contrastLevel)));
    }

    [Fact]
    public void FromImageProvider_ReportsAnImageThatCannotBeRendered()
    {
        Exception exception = Assert.ThrowsAny<Exception>(() => Complete(
            ColorScheme.FromImageProvider(new MemoryImage(BlueSquarePng[5..]))));

        Assert.True(
            exception is TimeoutException || exception.Message.Contains("Failed to render image"),
            exception.ToString());
    }

    [Theory]
    [InlineData(1, 400, 3, 3, 517445380, "ff67eb0e ff1c67ea ff781e49")]
    [InlineData(2, 2000, 40, 31, 490405598, "ff2bfb2f ffdd4342 ff2721a4 ff3fc6db")]
    [InlineData(3, 4000, 1000, 128, 2039747395, "ff3af830 fff02152 ff4a16ee ff1f869c")]
    [InlineData(4, 12544, 12544, 128, 1400187971, "ff2dea2c ffdd22b6 ff6995ea ffed9420")]
    [InlineData(5, 100, 1, 1, 2095178518, "ff8dfb85")]
    public void QuantizerAndScore_MatchTheDartPackage(
        long seed,
        int pixels,
        int paletteSize,
        int clusters,
        long hash,
        string scored)
    {
        OrderedDictionary<long, int> result = QuantizerCelebi.Quantize(CreateImage(seed, pixels, paletteSize), 128);

        Assert.Equal(clusters, result.Count);
        long actualHash = 17;
        foreach ((long color, int count) in result)
        {
            actualHash = (actualHash * 31 + color * 7 + count) & 0x7fffffff;
        }

        Assert.Equal(hash, actualHash);
        Assert.Equal(scored, string.Join(' ', ColorScore.Score(result).Select(color => color.ToString("x"))));
    }

    // The image loads on the framework's event loop, so the loop has to turn while the scheme is awaited.
    private static ColorScheme Complete(Task<ColorScheme> scheme)
    {
        Assert.True(EventLoopPump.SpinUntil(() => scheme.IsCompleted));
        return scheme.GetAwaiter().GetResult();
    }

    private static List<long> CreateImage(long seed, int pixels, int paletteSize)
    {
        long state = seed;
        long Next() => state = (state * 1103515245 + 12345) & 0x7fffffff;
        List<long> palette = [];
        for (int i = 0; i < paletteSize; i++)
        {
            palette.Add(0xff000000 | (Next() >> 4 & 0xffffff));
        }

        List<long> image = [];
        for (int i = 0; i < pixels; i++)
        {
            image.Add(palette[(int)((Next() >> 8) % paletteSize)]);
        }

        return image;
    }

    private static void AssertColors(params (string Name, Color Actual, uint Expected)[] colors)
    {
        Assert.NotEmpty(colors);
        foreach ((string name, Color actual, uint expected) in colors)
        {
            Assert.True(new Color(expected) == actual, $"{name}: expected {expected:x8}, was {actual}");
        }
    }
}
