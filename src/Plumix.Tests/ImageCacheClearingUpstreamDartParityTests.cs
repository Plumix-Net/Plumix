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

// Dart parity source: flutter/packages/flutter/test/painting/image_cache_clearing_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageCacheClearingUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Clearing images while they're pending does not crash")]
    public void ClearingImagesWhileTheyrePendingDoesNotCrash()
    {
        byte[] bytes = KTransparentImage;
        var memoryImage = new MemoryImage(bytes);
        ImageStream stream = memoryImage.Resolve(ImageConfiguration.Empty);
        var completer = new TaskCompletionSource<object?>();
        FlutterExceptionHandler? previous = FlutterError.OnError;
        AddTearDown(() => FlutterError.OnError = previous);
        FlutterError.OnError = error => completer.SetException((Exception)error.Exception);
        stream.AddListener(new ImageStreamListener((image, synchronousCall) => completer.SetResult(null)));
        PaintingBinding.Instance.ImageCache.ClearLiveImages();
        Await(completer.Task);
    }
}
