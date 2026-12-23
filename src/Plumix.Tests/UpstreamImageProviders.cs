using System.Diagnostics;
using Avalonia.Media;
using Plumix.Rendering;
using Plumix.UI;
using Diagnostics = Plumix.Foundation.Diagnostics;

namespace Plumix.Tests;

/// <summary>The upstream tests' <c>_TestImageProvider</c>: an image that loads when the test says so.</summary>
internal sealed class TestImageProvider : ImageProvider<object>
{
    private readonly TaskCompletionSource<ImageInfo> _completer = new();
    private readonly ImageStreamCompleter _streamCompleter;

    public TestImageProvider(ImageStreamCompleter? streamCompleter = null)
    {
        _streamCompleter = streamCompleter ?? new OneFrameImageStreamCompleter(_completer.Task);
    }

    public int LoadCallCount { get; private set; }

    public bool LoadCalled => LoadCallCount > 0;

    /// <summary>image_test_utils' <c>createTestImage</c>: an image of the given size without content.</summary>
    public static RasterImage CreateTestImage(int width = 1, int height = 1) =>
        AvaloniaImages.Wrap(new EmptyImage(width, height));

    public override ValueTask<object> ObtainKey(ImageConfiguration configuration) => new(this);

    public void Complete(RasterImage image) => _completer.SetResult(new ImageInfo(image: image));

    public void Fail(Exception exception) => _completer.SetException(exception);

    public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}()";

    protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode)
    {
        LoadCallCount += 1;
        return _streamCompleter;
    }

    private sealed class EmptyImage(int width, int height) : IImage
    {
        public global::Avalonia.Size Size { get; } = new(width, height);

        public void Draw(DrawingContext context, global::Avalonia.Rect sourceRect, global::Avalonia.Rect destRect)
        {
        }
    }
}

/// <summary>The upstream tests' <c>DelayedImageProvider</c>: it completes with a given image.</summary>
internal sealed class DelayedImageProvider(RasterImage image) : ImageProvider<DelayedImageProvider>
{
    private readonly TaskCompletionSource<ImageInfo> _completer = new();

    public override ValueTask<DelayedImageProvider> ObtainKey(ImageConfiguration configuration) => new(this);

    public void Complete() => _completer.SetResult(new ImageInfo(image: image));

    public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}()";

    protected override ImageStreamCompleter LoadImage(DelayedImageProvider key, ImageDecoderCallback decode) =>
        new OneFrameImageStreamCompleter(_completer.Task);
}
