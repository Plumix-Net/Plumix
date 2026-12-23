using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/image_provider_resize_image_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageProviderResizeImageDartParityTests : IDisposable
{
    public void Dispose()
    {
        ImageCache.Shared.Clear();
        ImageCache.Shared.ClearLiveImages();
    }

    [Fact(DisplayName = "ResizeImage equality and hashCode")]
    public void EqualityAndHashCode()
    {
        // Two identical instances should be equal and have same hashCode.
        byte[] bytes = DartImageData.TransparentImage;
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
        Assert.Equal(resizeImage1, resizeImage2);
        Assert.Equal(resizeImage2.GetHashCode(), resizeImage1.GetHashCode());

        // Different ResizeImage instances should not be equal.
        Assert.NotEqual(
            new ResizeImage(new MemoryImage(bytes), width: 100, height: 200),
            new ResizeImage(new MemoryImage(bytes), width: 150, height: 200));
    }

    [Theory(DisplayName = "ResizeImage resizing")]
    // upscales to the correct dimensions
    [InlineData("transparent", 14, 7, true, 14, 7)]
    // downscales to the correct dimensions
    [InlineData("square", 25, 25, true, 25, 25)]
    // refuses upscaling when allowUpscaling=false
    [InlineData("transparent", 50, 50, false, 1, 1)]
    public void Resizing(
        string image,
        int width,
        int height,
        bool allowUpscaling,
        double expectedWidth,
        double expectedHeight)
    {
        var resizedImage = new ResizeImage(CreateImage(image), width, height, allowUpscaling: allowUpscaling);
        ExpectImageSize(
            resizedImage,
            new Size(expectedWidth, expectedHeight),
            new ImageConfiguration(Size: new Size(width, height)));
    }

    [Theory(DisplayName = "ResizeImage resizing with policy=fit and allowResize=false")]
    // constrains square image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("square", 25, 50, 25, 25)]
    [InlineData("square", 50, 25, 25, 25)]
    [InlineData("square", 25, 25, 25, 25)]
    [InlineData("square", 25, null, 25, 25)]
    [InlineData("square", null, 25, 25, 25)]
    // constrains portrait image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("portrait", 25, 60, 25, 50)]
    [InlineData("portrait", 60, 25, 12, 25)]
    [InlineData("portrait", 25, 25, 12, 25)]
    [InlineData("portrait", 25, null, 25, 50)]
    [InlineData("portrait", null, 25, 12, 25)]
    // constrains landscape image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("landscape", 25, 60, 25, 12)]
    [InlineData("landscape", 60, 25, 50, 25)]
    [InlineData("landscape", 25, 25, 25, 12)]
    [InlineData("landscape", 25, null, 25, 12)]
    [InlineData("landscape", null, 25, 50, 25)]
    // leaves image as-is if constraints are bigger than image
    [InlineData("square", 120, 100, 50, 50)]
    public void FitWithoutUpscaling(
        string image,
        int? width,
        int? height,
        double expectedWidth,
        double expectedHeight)
    {
        ExpectImageSize(
            new ResizeImage(CreateImage(image), width, height, ResizeImagePolicy.Fit),
            new Size(expectedWidth, expectedHeight));
    }

    [Theory(DisplayName = "ResizeImage resizing with policy=fit and allowResize=true")]
    // constrains square image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("square", 100, 200, 100, 100)]
    [InlineData("square", 200, 100, 100, 100)]
    [InlineData("square", 100, 100, 100, 100)]
    [InlineData("square", 100, null, 100, 100)]
    [InlineData("square", null, 100, 100, 100)]
    // constrains portrait image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("portrait", 100, 250, 100, 200)]
    [InlineData("portrait", 400, 200, 100, 200)]
    [InlineData("portrait", 200, 200, 100, 200)]
    [InlineData("portrait", 100, null, 100, 200)]
    [InlineData("portrait", null, 200, 100, 200)]
    // constrains landscape image to bounded portrait rect, landscape rect, square, width, height
    [InlineData("landscape", 200, 400, 200, 100)]
    [InlineData("landscape", 250, 100, 200, 100)]
    [InlineData("landscape", 200, 200, 200, 100)]
    [InlineData("landscape", 200, null, 200, 100)]
    [InlineData("landscape", null, 100, 200, 100)]
    // shrinks image if constraints are smaller than image
    [InlineData("square", 25, 30, 25, 25)]
    public void FitWithUpscaling(
        string image,
        int? width,
        int? height,
        double expectedWidth,
        double expectedHeight)
    {
        ExpectImageSize(
            new ResizeImage(CreateImage(image), width, height, ResizeImagePolicy.Fit, allowUpscaling: true),
            new Size(expectedWidth, expectedHeight));
    }

    [Fact(DisplayName = "ResizeImage does not resize when no size is passed")]
    public void DoesNotResizeWhenNoSizeIsPassed()
    {
        ExpectImageSize(ResizeImage.ResizeIfNeeded(null, null, CreateImage("transparent")), new Size(1.0, 1.0));
    }

    [Theory(DisplayName = "ResizeImage stores values, takes one dim")]
    [InlineData(20)]
    [InlineData(null)]
    public void StoresValues(int? height)
    {
        var memoryImage = new MemoryImage(DartImageData.TransparentImage);
        var resizeImage = new ResizeImage(memoryImage, width: 10, height: height);
        Assert.Equal(10, resizeImage.Width);
        Assert.Equal(height, resizeImage.Height);
        Assert.Equal(memoryImage, resizeImage.ImageProvider);
        Assert.NotSame(
            memoryImage.Resolve(ImageConfiguration.Empty),
            resizeImage.Resolve(ImageConfiguration.Empty));
    }

    [Fact(DisplayName = "ResizeImage forms closure")]
    public void FormsClosure()
    {
        var resizeImage = new ResizeImage(
            new MemoryImage(DartImageData.TransparentImage),
            width: 123,
            height: 321,
            allowUpscaling: true);

        TargetImageSize? targetSize = null;
        Task<Codec> Decode(ImmutableBuffer buffer, TargetImageSizeCallback? getTargetSize = null)
        {
            Assert.NotNull(getTargetSize);
            return PaintingBinding.Instance.InstantiateImageCodecWithSize(
                buffer,
                (width, height) =>
                {
                    TargetImageSize size = getTargetSize(width, height);
                    targetSize = size;
                    return size;
                });
        }

        ValueTask<ResizeImageKey> key = resizeImage.ObtainKey(ImageConfiguration.Empty);
        Assert.True(key.IsCompletedSuccessfully);
        resizeImage.LoadImageWithDecoder(key.Result, Decode);

        Assert.True(EventLoopPump.SpinUntil(() => targetSize is not null));
        Assert.Equal((123, 321), (targetSize!.Width, targetSize.Height));
    }

    [Fact(DisplayName = "ResizeImage handles sync obtainKey")]
    public void HandlesSyncObtainKey()
    {
        var resizeImage = new ResizeImage(CreateImage("transparent"), width: 123, height: 321);

        Assert.True(resizeImage.ObtainKey(ImageConfiguration.Empty).IsCompletedSuccessfully);
    }

    [Fact(DisplayName = "ResizeImage handles async obtainKey")]
    public void HandlesAsyncObtainKey()
    {
        var memoryImage = new AsyncKeyMemoryImage(DartImageData.TransparentImage);
        var resizeImage = new ResizeImage(memoryImage, width: 123, height: 321);

        ValueTask<ResizeImageKey> key = resizeImage.ObtainKey(ImageConfiguration.Empty);
        Assert.False(key.IsCompleted);

        memoryImage.KeyGate.SetResult();
        Assert.True(EventLoopPump.SpinUntil(() => key.IsCompleted));
        Assert.Same(memoryImage, key.Result.ProviderCacheKey);
    }

    private static MemoryImage CreateImage(string name)
    {
        (byte[] bytes, Size size) = name switch
        {
            "square" => (DartImageData.BlueSquarePng, new Size(50.0, 50.0)),
            "portrait" => (DartImageData.BluePortraitPng, new Size(50.0, 100.0)),
            "landscape" => (DartImageData.BlueLandscapePng, new Size(100.0, 50.0)),
            _ => (DartImageData.TransparentImage, new Size(1.0, 1.0)),
        };
        var image = new MemoryImage(bytes);
        ExpectImageSize(image, size);
        return image;
    }

    private static void ExpectImageSize(
        ImageProvider imageProvider,
        Size expected,
        ImageConfiguration? configuration = null)
    {
        Size? actual = null;
        Exception? error = null;
        ImageStream stream = imageProvider.Resolve(configuration ?? ImageConfiguration.Empty);
        stream.AddListener(new ImageStreamListener(
            (image, _) => actual = new Size(image.Image.Width, image.Image.Height),
            OnError: (exception, _) => error = exception));
        Assert.True(EventLoopPump.SpinUntil(() => actual is not null || error is not null));
        Assert.Null(error);
        Assert.Equal(expected, actual);
    }

    private sealed class AsyncKeyMemoryImage(byte[] bytes) : MemoryImage(bytes)
    {
        public TaskCompletionSource KeyGate { get; } = new();

        public override async ValueTask<MemoryImage> ObtainKey(ImageConfiguration configuration)
        {
            await KeyGate.Task;
            return this;
        }
    }
}
