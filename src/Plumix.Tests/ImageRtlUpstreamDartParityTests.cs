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

// Dart parity source: flutter/packages/flutter/test/widgets/image_rtl_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageRtlUpstreamDartParityTests : UpstreamDartTestBase
{
    private RasterImage _testImage = null!;

    private void SetUp()
    {
        _testImage = CreateTestImage(width: 16, height: 9);
    }

    [Fact(DisplayName = "Image - Switch needing direction")]
    public void ImageSwitchNeedingDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var provider = new TestImageProvider(_testImage);

        tester.PumpWidget(
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Image(image: provider, alignment: Alignment.CenterRight)),
            duration: TimeSpan.Zero,
            phase: EnginePhase.Layout);

        tester.PumpWidget(
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Image(image: provider, alignment: AlignmentDirectional.CenterEnd, matchTextDirection: true)),
            duration: TimeSpan.Zero,
            phase: EnginePhase.Layout);

        tester.PumpWidget(
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Image(image: provider, alignment: Alignment.CenterRight)),
            duration: TimeSpan.Zero,
            phase: EnginePhase.Layout);

        PaintingBinding.Instance.ImageCache.Clear();
    }

    private sealed class TestImageProvider : ImageProvider<TestImageProvider>
    {
        private OneFrameImageStreamCompleter _completer = null!;

        public TestImageProvider(RasterImage image)
        {
            _completer = new OneFrameImageStreamCompleter(Task.FromResult(new ImageInfo(image: image)));
        }

        public override ValueTask<TestImageProvider> ObtainKey(ImageConfiguration configuration)
        {
            return new ValueTask<TestImageProvider>(this);
        }

        protected override ImageStreamCompleter LoadImage(TestImageProvider key, ImageDecoderCallback decode)
        {
            return _completer;
        }
    }
}
