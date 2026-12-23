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

// Dart parity source: flutter/packages/flutter/test/rendering/image_filter_config_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageFilterConfigUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ImageFilterConfig ImageFilterContext control")]
    public void ImageFilterContextControl()
    {
        var context = new ImageFilterContext(Bounds: Rect.Zero);
        Assert.Equal(Rect.Zero, context.Bounds);
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.new == and hashCode")]
    public void ImageFilterConfigNewAndHashCode()
    {
        var imageFilter1 = new ImageFilter.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var imageFilter2 = new ImageFilter.Blur(sigmaX: 10.1, sigmaY: 10.1);
        var imageFilter3 = new ImageFilter.Blur(sigmaX: 10.1, sigmaY: 10.1);

        var config1 = new ImageFilterConfig(imageFilter1);
        var config2 = new ImageFilterConfig(imageFilter1);
        var config3 = new ImageFilterConfig(imageFilter2);
        var config4 = new ImageFilterConfig(imageFilter3);

        Assert.Equal(config2, config1);
        Assert.Equal(config2.GetHashCode(), config1.GetHashCode());
        Assert.NotEqual(config3, config1);
        Assert.NotEqual(config3.GetHashCode(), config1.GetHashCode());
        Assert.Equal(config4, config3);
        Assert.Equal(config4.GetHashCode(), config3.GetHashCode());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.new toString and debugShortDescription")]
    public void ImageFilterConfigNewToStringAndDebugShortDescription()
    {
        var imageFilter = new ImageFilter.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var config = new ImageFilterConfig(imageFilter);

        Assert.Equal("blur(5.1, 5.1, unspecified)", config.DebugShortDescription);
        Assert.Equal("ImageFilterConfig(blur(5.1, 5.1, unspecified))", config.ToString());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.new get filter")]
    public void ImageFilterConfigNewGetFilter()
    {
        var imageFilter = new ImageFilter.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var config = new ImageFilterConfig(imageFilter);

        Assert.Equal("ImageFilter.blur(5.1, 5.1, unspecified)", config.Filter!.ToString());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.blur == and hashCode")]
    public void ImageFilterConfigBlurAndHashCode()
    {
        var config1 = new ImageFilterConfig.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var config2 = new ImageFilterConfig.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var config3 = new ImageFilterConfig.Blur(sigmaX: 10.1, sigmaY: 10.1);
        var config4 = new ImageFilterConfig.Blur(sigmaX: 5.1, sigmaY: 5.1, bounded: true);

        Assert.Equal(config2, config1);
        Assert.Equal(config2.GetHashCode(), config1.GetHashCode());
        Assert.NotEqual(config3, config1);
        Assert.NotEqual(config3.GetHashCode(), config1.GetHashCode());
        Assert.NotEqual(config4, config1);
        Assert.NotEqual(config4.GetHashCode(), config1.GetHashCode());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.blur toString and debugShortDescription")]
    public void ImageFilterConfigBlurToStringAndDebugShortDescription()
    {
        var config = new ImageFilterConfig.Blur(
            sigmaX: 2.5,
            sigmaY: 3.5,
            tileMode: TileMode.Decal);
        Assert.Equal("blur(2.5, 3.5, decal, unbounded)", config.DebugShortDescription);
        Assert.Equal("ImageFilterConfig.blur(2.5, 3.5, decal, unbounded)", config.ToString());

        var config2 = new ImageFilterConfig.Blur(sigmaX: 2.5, sigmaY: 3.5, bounded: true);
        Assert.Equal("blur(2.5, 3.5, clamp, bounded)", config2.DebugShortDescription);
        Assert.Equal("ImageFilterConfig.blur(2.5, 3.5, clamp, bounded)", config2.ToString());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.compose == and hashCode")]
    public void ImageFilterConfigComposeAndHashCode()
    {
        var blur1 = new ImageFilterConfig.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var blur2 = new ImageFilterConfig.Blur(sigmaX: 10.1, sigmaY: 10.1);

        var config1 = new ImageFilterConfig.Compose(outer: blur1, inner: blur2);
        var config2 = new ImageFilterConfig.Compose(outer: blur1, inner: blur2);
        var config3 = new ImageFilterConfig.Compose(outer: blur2, inner: blur1);

        Assert.Equal(config2, config1);
        Assert.Equal(config2.GetHashCode(), config1.GetHashCode());
        Assert.NotEqual(config3, config1);
        Assert.NotEqual(config3.GetHashCode(), config1.GetHashCode());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilterConfig.compose toString and debugShortDescription")]
    public void ImageFilterConfigComposeToStringAndDebugShortDescription()
    {
        var blur1 = new ImageFilterConfig.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var blur2 = new ImageFilterConfig.Blur(sigmaX: 10.1, sigmaY: 10.1);
        var config = new ImageFilterConfig.Compose(outer: blur1, inner: blur2);

        string expectedShortDescription = $"{blur2.DebugShortDescription} -> {blur1.DebugShortDescription}";
        Assert.Equal(expectedShortDescription, config.DebugShortDescription);
        Assert.Equal($"ImageFilterConfig.compose(source -> {expectedShortDescription} -> result)", config.ToString());
    }

    [Fact(DisplayName = "ImageFilterConfig ImageFilter resolves correctly")]
    public void ImageFilterResolvesCorrectly()
    {
        var bounds = Rect.FromLTWH(0.1, 0.1, 100.1, 100.1);
        var context = new ImageFilterContext(Bounds: bounds);

        var imageFilter = new ImageFilter.Blur(sigmaX: 5.1, sigmaY: 5.1);
        var directConfig = new ImageFilterConfig(imageFilter);
        Assert.Equal(imageFilter, directConfig.Resolve(context));

        var blurConfig = new ImageFilterConfig.Blur(sigmaX: 10.1, sigmaY: 10.1);
        ImageFilter resolvedBlur = blurConfig.Resolve(context);
        Assert.IsAssignableFrom<ImageFilter>(resolvedBlur);
        Assert.Equal("blur(10.1, 10.1, clamp)", resolvedBlur.DebugShortDescription);

        var boundedBlurConfig = new ImageFilterConfig.Blur(
            sigmaX: 10.1,
            sigmaY: 10.1,
            bounded: true);
        ImageFilter resolvedBoundedBlur = boundedBlurConfig.Resolve(context);
        Assert.IsAssignableFrom<ImageFilter>(resolvedBoundedBlur);
        Assert.Equal(
            "blur(10.1, 10.1, clamp, bounds: Rect.fromLTRB(0.1, 0.1, 100.2, 100.2))",
            resolvedBoundedBlur.DebugShortDescription);

        var composeConfig = new ImageFilterConfig.Compose(
            outer: blurConfig,
            inner: boundedBlurConfig);
        ImageFilter resolvedCompose = composeConfig.Resolve(context);
        Assert.IsAssignableFrom<ImageFilter>(resolvedCompose);
        Assert.Equal(
            "blur(10.1, 10.1, clamp, bounds: Rect.fromLTRB(0.1, 0.1, 100.2, 100.2)) " + "-> blur(10.1, 10.1, clamp)",
            resolvedCompose.DebugShortDescription);
    }
}
