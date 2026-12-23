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

// Dart parity source: flutter/packages/flutter/test/painting/image_provider_and_image_cache_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageProviderAndImageCacheUpstreamDartParityTests : UpstreamDartTestBase
{
    private FlutterExceptionHandler? _oldError;

    private void SetUp()
    {
        _oldError = FlutterError.OnError;
    }

    private void TearDown()
    {
        FlutterError.OnError = _oldError;
        PaintingBinding.Instance.ImageCache.Clear();
        PaintingBinding.Instance.ImageCache.ClearLiveImages();
    }

    private void TearDown2()
    {
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [DebugOnlyFact(DisplayName = "AssetImageProvider - evicts on failure to load")]
    public void AssetImageProviderEvictsOnFailureToLoad()
    {
        SetUp();
        try
        {
            var error = new TaskCompletionSource<FlutterError>();
            FlutterError.OnError = details => error.SetResult((FlutterError)details.Exception);

            ImageProvider provider = new ExactAssetImage("does-not-exist");
            object key = Await(provider.ObtainKeyObject(ImageConfiguration.Empty));
            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.PendingImageCount);

            provider.Resolve(ImageConfiguration.Empty);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(key).Pending);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.PendingImageCount);

            Await(error.Task);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.PendingImageCount);
        }
        finally
        {
            TearDown();
            TearDown2();
        }
    }

    [Fact(DisplayName = "ImageProvider can evict images")]
    public void ImageProviderCanEvictImages()
    {
        SetUp();
        try
        {
            byte[] bytes = KTransparentImage;
            var imageProvider = new MemoryImage(bytes);
            ImageStream stream = imageProvider.Resolve(ImageConfiguration.Empty);
            var completer = new TaskCompletionSource<object?>();
            stream.AddListener(new ImageStreamListener((info, syncCall) => completer.SetResult(null)));
            Await(completer.Task);

            Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
            Assert.True(Await(new MemoryImage(bytes).Evict()));
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.CurrentSize);
        }
        finally
        {
            TearDown();
            TearDown2();
        }
    }

    [Fact(DisplayName = "ImageProvider.evict respects the provided ImageCache")]
    public void ImageProviderEvictRespectsTheProvidedImageCache()
    {
        SetUp();
        try
        {
            var otherCache = new ImageCache();
            byte[] bytes = KTransparentImage;
            var imageProvider = new MemoryImage(bytes);
            ImageStreamCompleter cacheStream = otherCache.PutIfAbsent(
                imageProvider,
                () => imageProvider.LoadImageWithDecoder(
                    imageProvider, PaintingBinding.Instance.InstantiateImageCodecWithSize))!;
            ImageStream stream = imageProvider.Resolve(ImageConfiguration.Empty);
            var completer = new TaskCompletionSource<object?>();
            var cacheCompleter = new TaskCompletionSource<object?>();
            stream.AddListener(new ImageStreamListener((info, syncCall) => completer.SetResult(null)));
            cacheStream.AddListener(new ImageStreamListener((info, syncCall) => cacheCompleter.SetResult(null)));
            Await(Task.WhenAll([completer.Task, cacheCompleter.Task]));

            Assert.Equal(1, otherCache.CurrentSize);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
            Assert.True(Await(imageProvider.Evict(cache: otherCache)));
            Assert.Equal(0, otherCache.CurrentSize);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        }
        finally
        {
            TearDown();
            TearDown2();
        }
    }

    [DebugOnlyFact(DisplayName = "ImageProvider errors can always be caught")]
    public void ImageProviderErrorsCanAlwaysBeCaught()
    {
        SetUp();
        try
        {
            var imageProvider = new ErrorImageProvider();
            var caughtError = new TaskCompletionSource<bool>();
            FlutterError.OnError = details => caughtError.SetResult(false);
            ImageStream stream = imageProvider.Resolve(ImageConfiguration.Empty);
            stream.AddListener(new ImageStreamListener(
                (info, syncCall) => caughtError.SetResult(false),
                OnError: (error, stackTrace) => caughtError.SetResult(true)));
            Assert.True(Await(caughtError.Task));
        }
        finally
        {
            TearDown();
            TearDown2();
        }
    }
}
