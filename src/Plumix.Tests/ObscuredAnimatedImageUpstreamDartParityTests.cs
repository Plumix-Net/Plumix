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

// Dart parity source: flutter/packages/flutter/test/widgets/obscured_animated_image_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ObscuredAnimatedImageUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly FakeImageProvider _fakeImageProvider = new(FakeCodec.FromData(KAnimatedGif));

    [Fact(DisplayName = "Obscured image does not animate")]
    public void ObscuredImageDoesNotAnimate()
    {
        using FrameworkDartTester tester = CreateTester();
        var imageKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(
            home: new Image(image: _fakeImageProvider, excludeFromSemantics: true, key: imageKey),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/page"] = (BuildContext context) => new Container(),
            }));
        RenderImage renderImage = tester.RenderObject<RenderImage>(Find.ByType<Image>());
        RasterImage? image1 = renderImage.Image;
        tester.Pump(TimeSpan.FromMilliseconds(100));
        RasterImage? image2 = renderImage.Image;
        Assert.NotSame(image2, image1);

        Navigator.PushNamed(imageKey.CurrentContext!, "/page");
        tester.Pump();
        // Starts the page animation.
        tester.Pump(TimeSpan.FromSeconds(1));
        // Let the page animation complete.
        // The image is now obscured by another page, it should not be changing
        // frames.
        RasterImage? image3 = renderImage.Image;
        tester.Pump(TimeSpan.FromMilliseconds(100));
        RasterImage? image4 = renderImage.Image;
        Assert.Same(image4, image3);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    private sealed class FakeImageProvider(Codec codec, double scale = 1.0) : ImageProvider<FakeImageProvider>
    {
        public override ValueTask<FakeImageProvider> ObtainKey(ImageConfiguration configuration) => new(this);

        protected override ImageStreamCompleter LoadImage(FakeImageProvider key, ImageDecoderCallback decode)
        {
            Assert.Same(this, key);
            return new MultiFrameImageStreamCompleter(codec: Task.FromResult(codec), scale: scale);
        }
    }
}
