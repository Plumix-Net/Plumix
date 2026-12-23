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

// Dart parity source: flutter/packages/flutter/test/painting/image_decoder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageDecoderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Image decoder control test")]
    public void ImageDecoderControlTest()
    {
        PaintingBinding previous = PaintingBinding.Instance;
        AddTearDown(() => PaintingBinding.Instance = previous);
        var binding = new PaintingBindingSpy();
        Assert.Equal(0, binding.InstantiateImageCodecCalledCount);
        RasterImage image = Await(ImageDecoding.DecodeImageFromList(KTransparentImage));
        Assert.NotNull(image);
        Assert.Equal(1, image.Width);
        Assert.Equal(1, image.Height);
        Assert.Equal(1, binding.InstantiateImageCodecCalledCount);
    }

    private sealed class PaintingBindingSpy : PaintingBinding
    {
        public int InstantiateImageCodecCalledCount { get; private set; }

        public override Task<Codec> InstantiateImageCodecWithSize(
            ImmutableBuffer buffer,
            TargetImageSizeCallback? getTargetSize = null)
        {
            InstantiateImageCodecCalledCount++;
            return ImageDecoding.InstantiateImageCodecWithSize(buffer, getTargetSize);
        }
    }
}
