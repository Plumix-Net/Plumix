using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/painting/image_test_utils.dart

/// <summary>An image provider whose image arrives when <see cref="Complete"/> is called.</summary>
internal sealed class DartTestImageProvider(RasterImage testImage) : ImageProvider<DartTestImageProvider>
{
    private readonly TaskCompletionSource<ImageInfo> _completer = new();

    public ImageConfiguration? Configuration { get; private set; }

    public int LoadCallCount { get; private set; }

    /// <summary>flutter_test's <c>createTestImage</c>: an image with no pixels behind it.</summary>
    public static RasterImage CreateTestImage(int width = 1, int height = 1) =>
        new(new object(), width, height, new Size(width, height));

    public override ValueTask<DartTestImageProvider> ObtainKey(ImageConfiguration configuration) =>
        ValueTask.FromResult(this);

    protected override void ResolveStreamForKey(
        ImageConfiguration configuration,
        ImageStream stream,
        DartTestImageProvider key,
        ImageErrorListener handleError)
    {
        Configuration = configuration;
        base.ResolveStreamForKey(configuration, stream, key, handleError);
    }

    protected override ImageStreamCompleter LoadImage(DartTestImageProvider key, ImageDecoderCallback decode)
    {
        LoadCallCount += 1;
        return new OneFrameImageStreamCompleter(_completer.Task);
    }

    public ImageInfo Complete()
    {
        var imageInfo = new ImageInfo(testImage);
        _completer.SetResult(imageInfo);
        EventLoop.FlushMicrotasks();
        return imageInfo;
    }
}
