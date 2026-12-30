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

// Dart parity source: flutter/packages/flutter/test/painting/image_provider_resize_image_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageProviderResizeImageUpstreamDartParityTests : UpstreamDartTestBase
{
    [Theory(DisplayName = "ResizeImage useLogicalSize scales by the device pixel ratio")]
    [InlineData(25, 25, true, true, ResizeImagePolicy.Exact, 2.0, 50.0)]
    // 75x75 physical pixels are more than the image has.
    [InlineData(25, 25, true, false, ResizeImagePolicy.Exact, 3.0, 50.0)]
    [InlineData(25, 25, false, false, ResizeImagePolicy.Exact, 2.0, 25.0)]
    [InlineData(12, 25, true, false, ResizeImagePolicy.Fit, 2.0, 24.0)]
    public void UseLogicalSizeScalesByTheDevicePixelRatio(
        int width,
        int height,
        bool useLogicalSize,
        bool allowUpscaling,
        ResizeImagePolicy policy,
        double devicePixelRatio,
        double expected)
    {
        try
        {
            var resizedImage = new ResizeImage(
                new MemoryImage(KBlueSquarePng),
                width: width,
                height: height,
                policy: policy,
                allowUpscaling: allowUpscaling,
                useLogicalSize: useLogicalSize);
            Assert.Equal(
                new Size(expected, expected),
                ResolveAndGetSize(resizedImage, new ImageConfiguration(DevicePixelRatio: devicePixelRatio)));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage keys compare effective dimensions")]
    public async Task KeysCompareEffectiveDimensions()
    {
        byte[] bytes = KBlueSquarePng;
        var at1X = new ImageConfiguration(DevicePixelRatio: 1.0);
        var at2X = new ImageConfiguration(DevicePixelRatio: 2.0);
        var logical = new ResizeImage(new MemoryImage(bytes), width: 25, height: 25, useLogicalSize: true);
        var physical = new ResizeImage(new MemoryImage(bytes), width: 50, height: 50);

        ResizeImageKey logicalKey = await logical.ObtainKey(at2X);
        ResizeImageKey physicalKey = await physical.ObtainKey(at2X);
        Assert.Equal(physicalKey, logicalKey);
        Assert.Equal(physicalKey.GetHashCode(), logicalKey.GetHashCode());
        Assert.NotEqual(await logical.ObtainKey(at1X), logicalKey);
    }

    private void TearDown()
    {
        PaintingBinding.Instance.ImageCache.Clear();
        PaintingBinding.Instance.ImageCache.ClearLiveImages();
    }

    [Fact(DisplayName =
        "ResizeImage equality and hashCode Two identical instances should be equal and have same hashCode")]
    public void TwoIdenticalInstancesShouldBeEqualAndHaveSameHashCode()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var resizeImage1 = new ResizeImage(
                new MemoryImage(bytes),
                width: 100,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            var resizeImage2 = new ResizeImage(
                new MemoryImage(bytes),
                width: 100,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);

            Assert.True(Equals(resizeImage1, resizeImage2));
            Assert.Equal(resizeImage2.GetHashCode(), resizeImage1.GetHashCode());
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage equality and hashCode Different ResizeImage instances should not be equal")]
    public void DifferentResizeImageInstancesShouldNotBeEqual()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var resizeImage1 = new ResizeImage(new MemoryImage(bytes), width: 100, height: 200);
            var resizeImage2 = new ResizeImage(new MemoryImage(bytes), width: 150, height: 200);

            Assert.False(Equals(resizeImage1, resizeImage2));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage equality and hashCode Reflexivity: instance should be equal to itself")]
    public void ReflexivityInstanceShouldBeEqualToItself()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var resizeImage = new ResizeImage(new MemoryImage(bytes), width: 100, height: 200);

            Assert.True(Equals(resizeImage, resizeImage));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage resizing upscales to the correct dimensions")]
    public void UpscalesToTheCorrectDimensions()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var imageProvider = new MemoryImage(bytes);
            Size rawImageSize = ResolveAndGetSize(imageProvider);
            Assert.Equal(new Size(1.0, 1.0), rawImageSize);

            var resizeDims = new Size(14.0, 7.0);
            var resizedImage = new ResizeImage(
                new MemoryImage(bytes),
                width: (int)Math.Round(resizeDims.Width),
                height: (int)Math.Round(resizeDims.Height),
                allowUpscaling: true);
            var resizeConfig = new ImageConfiguration(Size: resizeDims);
            Size resizedImageSize = ResolveAndGetSize(resizedImage, configuration: resizeConfig);
            Assert.Equal(resizeDims, resizedImageSize);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage resizing downscales to the correct dimensions")]
    public void DownscalesToTheCorrectDimensions()
    {
        try
        {
            byte[] bytes = KBlueSquarePng;
            var imageProvider = new MemoryImage(bytes);
            Size rawImageSize = ResolveAndGetSize(imageProvider);
            Assert.Equal(new Size(50.0, 50.0), rawImageSize);

            var resizeDims = new Size(25.0, 25.0);
            var resizedImage = new ResizeImage(
                new MemoryImage(bytes),
                width: (int)Math.Round(resizeDims.Width),
                height: (int)Math.Round(resizeDims.Height),
                allowUpscaling: true);
            var resizeConfig = new ImageConfiguration(Size: resizeDims);
            Size resizedImageSize = ResolveAndGetSize(resizedImage, configuration: resizeConfig);
            Assert.Equal(resizeDims, resizedImageSize);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage resizing refuses upscaling when allowUpscaling=false")]
    public void RefusesUpscalingWhenAllowUpscalingFalse()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var imageProvider = new MemoryImage(bytes);
            Size rawImageSize = ResolveAndGetSize(imageProvider);
            Assert.Equal(new Size(1.0, 1.0), rawImageSize);

            var resizeDims = new Size(50.0, 50.0);
            var resizedImage = new ResizeImage(
                new MemoryImage(bytes),
                width: (int)Math.Round(resizeDims.Width),
                height: (int)Math.Round(resizeDims.Height));
            var resizeConfig = new ImageConfiguration(Size: resizeDims);
            Size resizedImageSize = ResolveAndGetSize(resizedImage, configuration: resizeConfig);
            Assert.Equal(new Size(1.0, 1.0), resizedImageSize);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains square image to bounded portrait rect")]
    public void ConstrainsSquareImageToBoundedPortraitRect()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 50, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains square image to bounded landscape rect")]
    public void ConstrainsSquareImageToBoundedLandscapeRect()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 50, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains square image to bounded square")]
    public void ConstrainsSquareImageToBoundedSquare()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains square image to bounded width")]
    public void ConstrainsSquareImageToBoundedWidth()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains square image to bounded height")]
    public void ConstrainsSquareImageToBoundedHeight()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains portrait image to bounded "
        + "portrait rect")]
    public void ConstrainsPortraitImageToBoundedPortraitRect()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 60, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 50.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains portrait image to bounded "
        + "landscape rect")]
    public void ConstrainsPortraitImageToBoundedLandscapeRect()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(rawImage, width: 60, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(12.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains portrait image to bounded square")]
    public void ConstrainsPortraitImageToBoundedSquare()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(12.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains portrait image to bounded width")]
    public void ConstrainsPortraitImageToBoundedWidth()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 50.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains portrait image to bounded height")]
    public void ConstrainsPortraitImageToBoundedHeight()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(rawImage, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(12.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains landscape image to bounded "
        + "portrait rect")]
    public void ConstrainsLandscapeImageToBoundedPortraitRect()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 60, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 12.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains landscape image to bounded "
        + "landscape rect")]
    public void ConstrainsLandscapeImageToBoundedLandscapeRect()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 60, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(50.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains landscape image to bounded square")]
    public void ConstrainsLandscapeImageToBoundedSquare()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 12.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains landscape image to bounded width")]
    public void ConstrainsLandscapeImageToBoundedWidth()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(25.0, 12.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false constrains landscape image to bounded height")]
    public void ConstrainsLandscapeImageToBoundedHeight()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, height: 25, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(50.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=false leaves image as-is if constraints are "
        + "bigger than image")]
    public void LeavesImageAsIsIfConstraintsAreBiggerThanImage()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(rawImage, width: 120, height: 100, policy: ResizeImagePolicy.Fit);
            ExpectImageSize(resizedImage, new Size(50.0, 50.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains square image to bounded portrait rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsSquareImageToBounded()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 100,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains square image to bounded landscape rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsSquareImageToBounded2()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 200,
                height: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains square image to bounded square")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsSquareImageToBounded3()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 100,
                height: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains square image to bounded width")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsSquareImageToBounded4()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains square image to bounded height")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsSquareImageToBounded5()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                height: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains portrait image to bounded portrait rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsPortraitImageToBound()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 100,
                height: 250,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 200.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains portrait image to bounded "
        + "landscape rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsPortraitImageToBound2()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 400,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 200.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains portrait image to bounded square")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsPortraitImageToBound3()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 200,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 200.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains portrait image to bounded width")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsPortraitImageToBound4()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 200.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains portrait image to bounded height")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsPortraitImageToBound5()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BluePortraitPng);
            ExpectImageSize(rawImage, new Size(50.0, 100.0));
            var resizedImage = new ResizeImage(
                rawImage,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(100.0, 200.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains landscape image to bounded "
        + "portrait rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsLandscapeImageToBoun()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 200,
                height: 400,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(200.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains landscape image to bounded "
        + "landscape rect")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsLandscapeImageToBoun2()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 250,
                height: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(200.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains landscape image to bounded square")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsLandscapeImageToBoun3()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 200,
                height: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(200.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains landscape image to bounded width")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsLandscapeImageToBoun4()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 200,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(200.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true constrains landscape image to bounded height")]
    public void ResizeImageResizingWithPolicyFitAndAllowResizeTrueConstrainsLandscapeImageToBoun5()
    {
        try
        {
            var rawImage = new MemoryImage(DartImageData.BlueLandscapePng);
            ExpectImageSize(rawImage, new Size(100.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                height: 100,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(200.0, 100.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "ResizeImage resizing with policy=fit and allowResize=true shrinks image if constraints are smaller "
        + "than image")]
    public void ShrinksImageIfConstraintsAreSmallerThanImage()
    {
        try
        {
            var rawImage = new MemoryImage(KBlueSquarePng);
            ExpectImageSize(rawImage, new Size(50.0, 50.0));
            var resizedImage = new ResizeImage(
                rawImage,
                width: 25,
                height: 30,
                policy: ResizeImagePolicy.Fit,
                allowUpscaling: true);
            ExpectImageSize(resizedImage, new Size(25.0, 25.0));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "ResizeImage takes one dim")]
    public void TakesOneDim()
    {
        try
        {
            byte[] bytes = KTransparentImage;
            var memoryImage = new MemoryImage(bytes);
            var resizeImage = new ResizeImage(memoryImage, width: 10);
            Assert.Equal(10, resizeImage.Width);
            Assert.Null(resizeImage.Height);
            Assert.Equal(memoryImage, resizeImage.ImageProvider);
            Assert.True(memoryImage.Resolve(ImageConfiguration.Empty) != resizeImage.Resolve(
                ImageConfiguration.Empty));
        }
        finally
        {
            TearDown();
        }
    }

    private static void ExpectImageSize(ImageProvider imageProvider, Size size)
    {
        Size actualSize = ResolveAndGetSize(imageProvider);
        Assert.Equal(size, actualSize);
    }

    private static Size ResolveAndGetSize(ImageProvider imageProvider, ImageConfiguration? configuration = null)
    {
        configuration ??= ImageConfiguration.Empty;
        ImageStream stream = imageProvider.Resolve(configuration);
        var completer = new TaskCompletionSource<Size>();
        var listener = new ImageStreamListener((image, synchronousCall) =>
        {
            int height = image.Image.Height;
            int width = image.Image.Width;
            completer.SetResult(new Size((double)width, (double)height));
        });
        stream.AddListener(listener);
        return Await(completer.Task);
    }
}
