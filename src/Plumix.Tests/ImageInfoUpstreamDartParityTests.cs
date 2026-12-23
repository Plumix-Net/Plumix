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

// Dart parity source: flutter/packages/flutter/test/painting/image_info_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageInfoUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly RasterImage _smallImage = CreateTestImage(width: 10, height: 20);

    private readonly RasterImage _middleImage = CreateTestImage(width: 20, height: 100);

    private readonly RasterImage _bigImage = CreateTestImage(width: 100, height: 200);

    [Fact(DisplayName = "ImageInfo sizeBytes")]
    public void ImageInfoSizeBytes()
    {
        var imageInfo = new ImageInfo(image: _smallImage);
        Assert.Equal(800, imageInfo.SizeBytes);

        imageInfo = new ImageInfo(image: _middleImage);
        Assert.Equal(8000, imageInfo.SizeBytes);

        imageInfo = new ImageInfo(image: _bigImage);
        Assert.Equal(80000, imageInfo.SizeBytes);
    }
}
