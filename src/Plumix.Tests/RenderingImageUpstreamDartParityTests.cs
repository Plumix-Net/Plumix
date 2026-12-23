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

// Dart parity source: flutter/packages/flutter/test/rendering/image_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingImageUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly RasterImage _squareImage = CreateTestImage(width: 10, height: 10);

    private readonly RasterImage _wideImage = CreateTestImage(width: 20, height: 10);

    private readonly RasterImage _tallImage = CreateTestImage(width: 10, height: 20);

    [DebugOnlyFact(DisplayName = "Image sizing")]
    public void ImageSizing()
    {
        RenderImage image = null!;

        image = new RenderImage(image: _squareImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 25.0, MinHeight: 25.0, MaxWidth: 100.0, MaxHeight: 100.0));
        Assert.Equal(25.0, image.Size.Width);
        Assert.Equal(25.0, image.Size.Height);
        Assert.Equal(
            "RenderImage#00000 relayoutBoundary=up2 NEEDS-PAINT\n"
                + "   parentData: <none> (can use size)\n"
                + "   constraints: BoxConstraints(25.0<=w<=100.0, 25.0<=h<=100.0)\n"
                + "   size: Size(25.0, 25.0)\n"
                + $"   image: {_squareImage}\n"
                + "   alignment: Alignment.center\n"
                + "   invertColors: false\n"
                + "   filterQuality: medium\n",
            FrameworkDartTester.IgnoringHashCodes(image.ToStringDeep(minLevel: DiagnosticLevel.Info)));

        image = new RenderImage(image: _wideImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 5.0, MinHeight: 30.0, MaxWidth: 100.0, MaxHeight: 100.0));
        Assert.Equal(60.0, image.Size.Width);
        Assert.Equal(30.0, image.Size.Height);

        image = new RenderImage(image: _tallImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 50.0, MinHeight: 5.0, MaxWidth: 75.0, MaxHeight: 75.0));
        Assert.Equal(50.0, image.Size.Width);
        Assert.Equal(75.0, image.Size.Height);

        image = new RenderImage(image: _wideImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 5.0, MinHeight: 5.0, MaxWidth: 100.0, MaxHeight: 100.0));
        Assert.Equal(20.0, image.Size.Width);
        Assert.Equal(10.0, image.Size.Height);

        image = new RenderImage(image: _wideImage);
        Layout(image, constraints: new BoxConstraints(MinWidth: 5.0, MinHeight: 5.0, MaxWidth: 16.0, MaxHeight: 16.0));
        Assert.Equal(16.0, image.Size.Width);
        Assert.Equal(8.0, image.Size.Height);

        image = new RenderImage(image: _tallImage);
        Layout(image, constraints: new BoxConstraints(MinWidth: 5.0, MinHeight: 5.0, MaxWidth: 16.0, MaxHeight: 16.0));
        Assert.Equal(8.0, image.Size.Width);
        Assert.Equal(16.0, image.Size.Height);

        image = new RenderImage(image: _squareImage);
        Layout(image, constraints: new BoxConstraints(MinWidth: 4.0, MinHeight: 4.0, MaxWidth: 8.0, MaxHeight: 8.0));
        Assert.Equal(8.0, image.Size.Width);
        Assert.Equal(8.0, image.Size.Height);

        image = new RenderImage(image: _wideImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 20.0, MinHeight: 20.0, MaxWidth: 30.0, MaxHeight: 30.0));
        Assert.Equal(30.0, image.Size.Width);
        Assert.Equal(20.0, image.Size.Height);

        image = new RenderImage(image: _tallImage);
        Layout(
            image,
            constraints: new BoxConstraints(MinWidth: 20.0, MinHeight: 20.0, MaxWidth: 30.0, MaxHeight: 30.0));
        Assert.Equal(20.0, image.Size.Width);
        Assert.Equal(30.0, image.Size.Height);
    }

    [DebugOnlyFact(DisplayName = "RenderImage does not dispose its image if setting the same image twice")]
    public void RenderImageDoesNotDisposeItsImageIfSettingTheSameImageTwice()
    {
        RasterImage image = CreateTestImage(width: 10, height: 10, cache: false);
        Assert.Equal(1, image.DebugGetOpenHandleStackTraces()!.Count);

        var renderImage = new RenderImage(image: image.Clone());
        Assert.Equal(2, image.DebugGetOpenHandleStackTraces()!.Count);

        // Testing short-circuit logic of setter.
        renderImage.Image = renderImage.Image;
        // ignore: no_self_assignments
        Assert.Equal(2, image.DebugGetOpenHandleStackTraces()!.Count);

        renderImage.Image = null;
        Assert.Equal(1, image.DebugGetOpenHandleStackTraces()!.Count);

        image.Dispose();
        Assert.Equal(0, image.DebugGetOpenHandleStackTraces()!.Count);
    }
}
