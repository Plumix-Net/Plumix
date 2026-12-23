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

// Dart parity source: flutter/packages/flutter/test/widgets/image_package_asset_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImagePackageAssetUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "AssetImage from package")]
    public void AssetImageFromPackage()
    {
        var image = new AssetImage("assets/image.png", package: "test_package");
        Assert.Equal("avares://test_package/assets/image.png", image.KeyName);
    }

    [Fact(DisplayName = "ExactAssetImage from package")]
    public void ExactAssetImageFromPackage()
    {
        var image = new ExactAssetImage("assets/image.png", scale: 1.5, package: "test_package");
        Assert.Equal("avares://test_package/assets/image.png", image.KeyName);
    }

    [Fact(DisplayName = "Image.asset from package")]
    public void ImageAssetFromPackage()
    {
        var imageWidget = Image.Asset("assets/image.png", package: "test_package");
        Assert.True(imageWidget.ImageProvider is AssetImage);
        var assetImage = (AssetImage)imageWidget.ImageProvider;
        Assert.Equal("avares://test_package/assets/image.png", assetImage.KeyName);
    }

    [Fact(DisplayName = "Image.asset from package")]
    public void ImageAssetFromPackage2()
    {
        var imageWidget = Image.Asset("assets/image.png", scale: 1.5, package: "test_package");
        Assert.True(imageWidget.ImageProvider is ExactAssetImage);
        var assetImage = (ExactAssetImage)imageWidget.ImageProvider;
        Assert.Equal("avares://test_package/assets/image.png", assetImage.KeyName);
    }
}
