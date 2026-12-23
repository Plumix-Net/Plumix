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

// Dart parity source: flutter/packages/flutter/test/widgets/image_resolution_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageResolutionUpstreamDartParityTests : UpstreamDartTestBase
{
    // Plumix's bundles list the variants themselves instead of an `AssetManifest.bin`.
    private static readonly string[] TestManifest =
    [
        "assets/image.png",
        "assets/1.5x/image.png",
        "assets/2.0x/image.png",
        "assets/3.0x/image.png",
        "assets/4.0x/image.png",
    ];

    private const string Image = "assets/image.png";

    private readonly Dictionary<double, RasterImage> _images = new Dictionary<double, RasterImage>();

    private void SetUpAll()
    {
        foreach (double scale in (double[])[0.5, 1.0, 1.5, 2.0, 4.0, 10.0])
        {
            int dimension = (int)Math.Floor((48.0 * scale));
            _images[scale] = CreateTestImage(width: dimension, height: dimension);
        }
    }

    private void TearDownAll()
    {
        foreach (RasterImage image in _images.Values)
        {
            image.Dispose();
        }
    }

    [Fact(DisplayName = "Image for device pixel ratio 1.0")]
    public void ImageForDevicePixelRatio10()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 1.0;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 0.5")]
    public void ImageForDevicePixelRatio05()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 0.5;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 1.5")]
    public void ImageForDevicePixelRatio15()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 1.5;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.5, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(1.5, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 1.75")]
    public void ImageForDevicePixelRatio175()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 1.75;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(2.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(2.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 2.3")]
    public void ImageForDevicePixelRatio23()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 2.3;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(2.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(2.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 3.7")]
    public void ImageForDevicePixelRatio37()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 3.7;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(4.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(4.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 5.1")]
    public void ImageForDevicePixelRatio51()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        const double ratio = 5.1;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        Assert.Equal(4.0, GetRenderImage(tester, key).Scale);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images));
        Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
        Assert.Equal(4.0, GetRenderImage(tester, key).Scale);
    }

    [Fact(DisplayName = "Image for device pixel ratio 1.0, with a main asset and a 1.0x asset")]
    public void ImageForDevicePixelRatio10WithAMainAssetAndA10xAsset()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        // If both a main asset and a 1.0x asset are specified, then prefer
        // the 1.0x asset.
        string[] manifest =
        [
            "assets/1.0x/image.png",
            "assets/1.5x/image.png",
            "assets/2.0x/image.png",
            "assets/3.0x/image.png",
            "assets/4.0x/image.png",
        ];
        AssetBundle bundle = new TestAssetBundle(manifest: manifest);

        const double ratio = 1.0;
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images, bundle));
        Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
        // Verify we got the 10x scaled image, since the test ByteData said it should be 10x.
        Assert.Equal(480, GetRenderImage(tester, key).Image!.Height);
        key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images, bundle));
        Assert.Equal(new Size(480.0, 480.0), GetRenderImage(tester, key).Size);
        // Verify we got the 10x scaled image, since the test ByteData said it should be 10x.
        Assert.Equal(480, GetRenderImage(tester, key).Image!.Height);
    }

    [Fact(DisplayName = "Image cache resize upscale display 5")]
    public void ImageCacheResizeUpscaleDisplay5()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageCacheResized(Image, key, 5, 5, 20, 20));
        Assert.Equal(new Size(5.0, 5.0), GetRenderImage(tester, key).Size);
    }

    [Fact(DisplayName = "Image cache resize upscale display 50")]
    public void ImageCacheResizeUpscaleDisplay50()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageCacheResized(Image, key, 50, 50, 20, 20));
        Assert.Equal(new Size(50.0, 50.0), GetRenderImage(tester, key).Size);
    }

    [Fact(DisplayName = "Image cache resize downscale display 5")]
    public void ImageCacheResizeDownscaleDisplay5()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        Key key = new LabeledGlobalKey<State>(null);
        PumpTreeToLayout(tester, BuildImageCacheResized(Image, key, 5, 5, 1, 1));
        Assert.Equal(new Size(5.0, 5.0), GetRenderImage(tester, key).Size);
    }

    [Fact(DisplayName = "Low-resolution assets")]
    public void LowResolutionAssets()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        AddTearDown(TearDownAll);
        string[] manifest = ["assets/image.png", "assets/1.5x/image.png"];
        AssetBundle bundle = new TestAssetBundle(manifest: manifest);

        void TestRatio(double ratio, double expectedScale)
        {
            Key key = new LabeledGlobalKey<State>(null);
            PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, false, _images, bundle));
            Assert.Equal(new Size(200.0, 200.0), GetRenderImage(tester, key).Size);
            Assert.Equal(expectedScale, GetRenderImage(tester, key).Scale);
            key = new LabeledGlobalKey<State>(null);
            PumpTreeToLayout(tester, BuildImageAtRatio(Image, key, ratio, true, _images, bundle));
            Assert.Equal(new Size(48.0, 48.0), GetRenderImage(tester, key).Size);
            Assert.Equal(expectedScale, GetRenderImage(tester, key).Scale);
        }

        // Choose higher resolution image as it's the lowest available.
        TestRatio(ratio: 0.25, expectedScale: 1.0);
        TestRatio(ratio: 0.5, expectedScale: 1.0);
        TestRatio(ratio: 0.75, expectedScale: 1.0);
        TestRatio(ratio: 1.0, expectedScale: 1.0);

        // Choose higher resolution image even though a lower resolution
        // image is closer.
        TestRatio(ratio: 1.20, expectedScale: 1.5);

        // Choose higher resolution image because it's closer.
        TestRatio(ratio: 1.25, expectedScale: 1.5);
        TestRatio(ratio: 1.5, expectedScale: 1.5);

        // Choose lower resolution image because no higher resolution assets
        // are not available.
        TestRatio(ratio: 1.75, expectedScale: 1.5);
        TestRatio(ratio: 2.0, expectedScale: 1.5);
        TestRatio(ratio: 2.25, expectedScale: 1.5);
        TestRatio(ratio: 10.0, expectedScale: 1.5);
    }

    private static ByteData TestByteData(double scale) => DartMatchers.Also(
        new ByteData(8),
        it =>
        {
            it.SetFloat64(0, scale);
        });

    private static double ScaleOf(ByteData data) => data.GetFloat64(0);

    private sealed class TestAssetBundle(string[] manifest) : CachingAssetBundle
    {
        public override Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default)
        {
            ByteData data = key switch
            {
                "assets/image.png" => TestByteData(1.0),
                "assets/1.0x/image.png" => TestByteData(10.0), // see "...with a main asset and a 1.0x asset"
                "assets/1.5x/image.png" => TestByteData(1.5),
                "assets/2.0x/image.png" => TestByteData(2.0),
                "assets/3.0x/image.png" => TestByteData(3.0),
                "assets/4.0x/image.png" => TestByteData(4.0),
                _ => throw new ArgumentException($"Unexpected key: {key}"),
            };
            return Task.FromResult<Stream>(new MemoryStream(data.ToUint8List()));
        }

        public override Task<IReadOnlyList<string>> ListAssetsAsync(
            string key,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<string>>(manifest);

        public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}()";
    }

    private sealed class FakeImageStreamCompleter : ImageStreamCompleter
    {
        public FakeImageStreamCompleter(Task<ImageInfo> image)
        {
            DartFutureExtensions.Then(image, SetImage);
        }
    }

    private sealed class TestAssetImage : AssetImage
    {
        public Dictionary<double, RasterImage> Images { get; }

        public TestAssetImage(string assetName, Dictionary<double, RasterImage> images) : base(assetName: assetName)
        {
            Images = images;
        }

        protected override ImageStreamCompleter LoadImage(AssetBundleImageKey key, ImageDecoderCallback decode)
        {
            ImageInfo imageInfo = null!;
            var bytes = key.Bundle.LoadBytesAsync(key.Name).GetAwaiter().GetResult();
                ByteData data = ByteData.SublistView(bytes.ToArray());
                RasterImage image = Images.GetValueOrDefault(ScaleOf(data))!;
                imageInfo = new ImageInfo(image: image, scale: key.Scale);
            return new FakeImageStreamCompleter(Task.FromResult(imageInfo));
        }
    }

    private static Widget BuildImageAtRatio(
        string imageName,
        Key key,
        double ratio,
        bool inferSize,
        Dictionary<double, RasterImage> images,
        AssetBundle? bundle = null)
    {
        const double windowSize = 500.0;
        // 500 logical pixels
        const double imageSize = 200.0;
        // 200 logical pixels
        return new MediaQuery(
            data: new MediaQueryData(Size: new Size(windowSize, windowSize), DevicePixelRatio: ratio),
            child: new DefaultAssetBundle(
                bundle: bundle ?? new TestAssetBundle(manifest: TestManifest),
                child: new Center(
                    child: inferSize
                        ? new Image(
                            key: key,
                            excludeFromSemantics: true,
                            image: new TestAssetImage(imageName, images))
                        : new Image(
                            key: key,
                            excludeFromSemantics: true,
                            image: new TestAssetImage(imageName, images),
                            height: imageSize,
                            width: imageSize,
                            fit: BoxFit.Fill))));
    }

    private static Widget BuildImageCacheResized(
        string name,
        Key key,
        int width,
        int height,
        int cacheWidth,
        int cacheHeight)
    {
        return new Center(child: new RepaintBoundary(child: SizedBox.Square(
            dimension: 250.0,
            child: new Center(child: Plumix.Widgets.Image.Memory(
                KTransparentImage,
                key: key,
                excludeFromSemantics: true,
                color: new Color(0xFF00FFFF),
                colorBlendMode: BlendMode.Plus,
                width: (double)width,
                height: (double)height,
                cacheWidth: cacheWidth,
                cacheHeight: cacheHeight)))));
    }

    private static RenderImage GetRenderImage(FrameworkDartTester tester, Key key)
    {
        return tester.RenderObject<RenderImage>(Find.ByKey(key));
    }

    private static void PumpTreeToLayout(FrameworkDartTester tester, Widget widget)
    {
        tester.PumpWidget(widget, duration: TimeSpan.Zero, phase: EnginePhase.Layout);
    }
}
