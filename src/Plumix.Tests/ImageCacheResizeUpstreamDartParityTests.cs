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

// Dart parity source: flutter/packages/flutter/test/painting/image_cache_resize_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageCacheResizeUpstreamDartParityTests : UpstreamDartTestBase
{
    private void TearDown()
    {
        PaintingBinding.Instance.ImageCache.Clear();
        PaintingBinding.Instance.ImageCache.MaximumSize = 1000;
        PaintingBinding.Instance.ImageCache.MaximumSizeBytes = 10485760;
    }

    [Fact(DisplayName = "Image cache resizing based on count")]
    public void ImageCacheResizingBasedOnCount()
    {
        try
        {
            PaintingBinding.Instance.ImageCache.MaximumSize = 2;

            var a = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 1, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            var b = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(2, 2, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            var c = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(3, 3, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            var d = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 4, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(1, a.Value);
            Assert.Equal(2, b.Value);
            Assert.Equal(3, c.Value);
            Assert.Equal(4, d.Value);

            PaintingBinding.Instance.ImageCache.MaximumSize = 0;

            var e = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 5, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(5, e.Value);

            var f = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 6, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(6, f.Value);

            PaintingBinding.Instance.ImageCache.MaximumSize = 3;

            var g = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 7, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(7, g.Value);

            var h = (TestImageInfo)Await(
                ExtractOneFrame(new TestKeyImageProvider(1, 8, image: CreateTestImage()).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(7, h.Value);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Image cache resizing based on size")]
    public void ImageCacheResizingBasedOnSize()
    {
        try
        {
            RasterImage testImage = CreateTestImage(width: 8, height: 8);
            // 256 B.
            PaintingBinding.Instance.ImageCache.MaximumSizeBytes = 256 * 2;

            var a = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 1, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            var b = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(2, 2, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            var c = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(3, 3, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            var d = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 4, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(1, a.Value);
            Assert.Equal(2, b.Value);
            Assert.Equal(3, c.Value);
            Assert.Equal(4, d.Value);

            PaintingBinding.Instance.ImageCache.MaximumSizeBytes = 0;

            var e = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 5, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(5, e.Value);

            var f = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 6, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(6, f.Value);

            PaintingBinding.Instance.ImageCache.MaximumSizeBytes = 256 * 3;

            var g = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 7, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(7, g.Value);

            var h = (TestImageInfo)Await(ExtractOneFrame(new TestKeyImageProvider(1, 8, image: testImage).Resolve(
                ImageConfiguration.Empty)));
            Assert.Equal(7, h.Value);
        }
        finally
        {
            TearDown();
        }
    }
}
