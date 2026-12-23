using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/image_provider_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageProviderUpstreamDartParityTests : UpstreamDartTestBase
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

    [DebugOnlyFact(DisplayName = "obtainKey errors will be caught")]
    public void ObtainKeyErrorsWillBeCaught()
    {
        SetUp();
        try
        {
            ImageProvider imageProvider = new ObtainKeyErrorImageProvider();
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
        }
    }

    [DebugOnlyFact(DisplayName = "obtainKey errors will be caught - check location")]
    public void ObtainKeyErrorsWillBeCaughtCheckLocation()
    {
        SetUp();
        try
        {
            ImageProvider imageProvider = new ObtainKeyErrorImageProvider();
            var caughtError = new TaskCompletionSource<bool>();
            FlutterError.OnError = details => caughtError.SetResult(true);
            Await(imageProvider.ObtainCacheStatus(configuration: ImageConfiguration.Empty));

            Assert.True(Await(caughtError.Task));
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "File image with empty file throws expected error and evicts from cache")]
    public void FileImageWithEmptyFileThrowsExpectedErrorAndEvictsFromCache()
    {
        SetUp();
        try
        {
            var error = new TaskCompletionSource<InvalidOperationException>();
            FlutterError.OnError = details => error.SetResult((InvalidOperationException)details.Exception);
            string directory = Directory.CreateTempSubdirectory().FullName;
            AddTearDown(() => Directory.Delete(directory, recursive: true));
            string file = System.IO.Path.Combine(directory, "empty.png");
            File.WriteAllBytes(file, []);
            var provider = new FileImage(file);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.PendingImageCount);

            provider.Resolve(ImageConfiguration.Empty);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Pending);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.PendingImageCount);

            Assert.IsAssignableFrom<InvalidOperationException>(Await(error.Task));
            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.PendingImageCount);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "File image with empty file throws expected error (load)")]
    public void FileImageWithEmptyFileThrowsExpectedErrorLoad()
    {
        SetUp();
        try
        {
            var error = new TaskCompletionSource<InvalidOperationException>();
            FlutterError.OnError = details => error.SetResult((InvalidOperationException)details.Exception);
            string directory = Directory.CreateTempSubdirectory().FullName;
            AddTearDown(() => Directory.Delete(directory, recursive: true));
            string file = System.IO.Path.Combine(directory, "empty.png");
            File.WriteAllBytes(file, []);
            var provider = new FileImage(file);

            Assert.IsAssignableFrom<MultiFrameImageStreamCompleter>(provider.LoadImageWithDecoder(
                provider,
                (_, _) => Task.FromResult<Codec>(CreateNoOpCodec())));

            Assert.IsAssignableFrom<InvalidOperationException>(Await(error.Task));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "File image sets tag")]
    public void FileImageSetsTag()
    {
        SetUp();
        try
        {
            string directory = Directory.CreateTempSubdirectory().FullName;
            AddTearDown(() => Directory.Delete(directory, recursive: true));
            string file = System.IO.Path.Combine(directory, "blue.png");
            File.WriteAllBytes(file, KBlueSquarePng);
            var provider = new FileImage(file);

            var completer =
                (MultiFrameImageStreamCompleter)provider.LoadImageWithDecoder(provider, NoOpDecoderBufferCallback);

            Assert.Equal(file, completer.DebugLabel);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Memory image sets tag")]
    public void MemoryImageSetsTag()
    {
        SetUp();
        try
        {
            byte[] bytes = KBlueSquarePng;
            var provider = new MemoryImage(bytes);

            var completer =
                (MultiFrameImageStreamCompleter)provider.LoadImageWithDecoder(provider, NoOpDecoderBufferCallback);

            Assert.Equal($"MemoryImage({Diagnostics.DescribeIdentity(bytes)})", completer.DebugLabel);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Asset image sets tag")]
    public void AssetImageSetsTag()
    {
        SetUp();
        try
        {
            const string asset = "images/blue.png";
            var provider = new ExactAssetImage(asset, bundle: new TestAssetBundle());
            AssetBundleImageKey key = Await(provider.ObtainKey(ImageConfiguration.Empty));
            var completer =
                (MultiFrameImageStreamCompleter)provider.LoadImageWithDecoder(key, NoOpDecoderBufferCallback);

            Assert.Equal(asset, completer.DebugLabel);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "Resize image sets tag")]
    public void ResizeImageSetsTag()
    {
        SetUp();
        try
        {
            byte[] bytes = KBlueSquarePng;
            var provider = new ResizeImage(new MemoryImage(bytes), width: 40, height: 40);
            var completer = (MultiFrameImageStreamCompleter)provider.LoadImageWithDecoder(
                Await(provider.ObtainKey(ImageConfiguration.Empty)),
                NoOpDecoderBufferCallback);

            Assert.Equal($"MemoryImage({Diagnostics.DescribeIdentity(bytes)}) - Resized(40×40)", completer.DebugLabel);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "File image throws error when given a real but non-image file")]
    public void FileImageThrowsErrorWhenGivenARealButNonImageFile()
    {
        SetUp();
        try
        {
            var error = new TaskCompletionSource<Exception>();
            FlutterError.OnError = details => error.SetResult((Exception)details.Exception);
            string directory = Directory.CreateTempSubdirectory().FullName;
            AddTearDown(() => Directory.Delete(directory, recursive: true));
            string file = System.IO.Path.Combine(directory, "pubspec.yaml");
            File.WriteAllBytes(file, "name: flutter"u8.ToArray());
            var provider = new FileImage(file);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(0, PaintingBinding.Instance.ImageCache.PendingImageCount);

            provider.Resolve(ImageConfiguration.Empty);

            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Pending);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.PendingImageCount);

            Assert.Contains("Invalid image data", Await(error.Task).ToString());

            // Invalid images are marked as pending so that we do not attempt to reload them.
            Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Untracked);
            Assert.Equal(1, PaintingBinding.Instance.ImageCache.PendingImageCount);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "ImageProvider toStrings")]
    public void ImageProviderToStrings()
    {
        SetUp();
        try
        {
            Assert.Equal(
                "NetworkImage(\"test\", scale: 1.2, webHtmlElementStrategy: never, headers: null)",
                new NetworkImage("test", scale: 1.21).ToString());
            Assert.Equal(
                "ExactAssetImage(name: \"test\", scale: 1.2, bundle: null)",
                new ExactAssetImage("test", scale: 1.21).ToString());
            Assert.Equal(
                "MemoryImage(Byte[]#00000, scale: 1.2)",
                FrameworkDartTester.IgnoringHashCodes(new MemoryImage(new byte[0], scale: 1.21).ToString()));
        }
        finally
        {
            TearDown();
        }
    }

    private sealed class TestAssetBundle : CachingAssetBundle
    {
        public override Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream>(new MemoryStream(Load(key).ToUint8List()));

        private ByteData Load(string key)
        {
            return ByteData.SublistView(KBlueSquarePng);
        }
    }
}
