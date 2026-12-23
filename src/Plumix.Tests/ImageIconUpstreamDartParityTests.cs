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

// Dart parity source: flutter/packages/flutter/test/widgets/image_icon_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageIconUpstreamDartParityTests : UpstreamDartTestBase
{
    private ImageProvider<object> _image = null!;

    private void SetUpAll()
    {
        _image = new MockImageProvider(21, 42, image: CreateTestImage(width: 10, height: 10));
    }

    [Fact(DisplayName = "ImageIcon sizing - no theme, default size")]
    public void ImageIconSizingNoThemeDefaultSize()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new ImageIcon(_image)));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<ImageIcon>());
        Assert.Equal(Size.Square(24.0), renderObject.Size);
        Finds.OneWidget(Find.ByType<Image>());

        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "Icon opacity")]
    public void IconOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new IconTheme(
            data: new IconThemeData(Opacity: 0.5),
            child: new ImageIcon(_image))));

        Assert.Equal(128, tester.Widget<Image>(Find.ByType<Image>()).Color!.Alpha);

        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "ImageIcon sizing - no theme, explicit size")]
    public void ImageIconSizingNoThemeExplicitSize()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new ImageIcon(null, size: 96.0)));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<ImageIcon>());
        Assert.Equal(Size.Square(96.0), renderObject.Size);
    }

    [Fact(DisplayName = "ImageIcon sizing - sized theme")]
    public void ImageIconSizingSizedTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new IconTheme(
            data: new IconThemeData(Size: 36.0),
            child: new ImageIcon(null))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<ImageIcon>());
        Assert.Equal(Size.Square(36.0), renderObject.Size);
    }

    [Fact(DisplayName = "ImageIcon sizing - sized theme, explicit size")]
    public void ImageIconSizingSizedThemeExplicitSize()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new IconTheme(
            data: new IconThemeData(Size: 36.0),
            child: new ImageIcon(null, size: 48.0))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<ImageIcon>());
        Assert.Equal(Size.Square(48.0), renderObject.Size);
    }

    [Fact(DisplayName = "ImageIcon sizing - sizeless theme, default size")]
    public void ImageIconSizingSizelessThemeDefaultSize()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Center(child: new IconTheme(data: new IconThemeData(), child: new ImageIcon(null))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<ImageIcon>());
        Assert.Equal(Size.Square(24.0), renderObject.Size);
    }

    [Fact(DisplayName = "ImageIcon has semantics data")]
    public void ImageIconHasSemanticsData()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconTheme(
                data: new IconThemeData(),
                child: new ImageIcon(null, semanticLabel: "test")))));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<ImageIcon>()),
            SemanticsMatchers.MatchesSemantics(label: "test", textDirection: TextDirection.Ltr));
        handle.Dispose();
    }

    [Fact(DisplayName = "ImageIcon respects IconTheme color by default")]
    public void ImageIconRespectsIconThemeColorByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF0000FF)),
                child: new ImageIcon(_image))));

        Assert.Equal(new Color(0xFF0000FF), tester.Widget<Image>(Find.ByType<Image>()).Color);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "ImageIcon ignores IconTheme color when useOriginalColors is true")]
    public void ImageIconIgnoresIconThemeColorWhenUseOriginalColorsIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF0000FF)),
                child: new ImageIcon(_image, useOriginalColors: true))));

        Assert.Null(tester.Widget<Image>(Find.ByType<Image>()).Color);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [DebugOnlyFact(DisplayName = "ImageIcon throws assertion error if color is provided and useOriginalColors is true")]
    public void ImageIconThrowsAssertionErrorIfColorIsProvidedAndUseOriginalColorsIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        Assert.ThrowsAny<AssertionError>(() => new ImageIcon(
            _image,
            color: new Color(0xFF0000FF),
            useOriginalColors: true));

        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "ImageIcon does not crash at zero area")]
    public void ImageIconDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUpAll();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new ImageIcon(_image)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ImageIcon>()));
        PaintingBinding.Instance.ImageCache.Clear();
    }

    // mocks_for_image_cache.dart's `TestImageProvider`.
    private sealed class MockImageProvider(int key, int imageValue, RasterImage image) : ImageProvider<object>
    {
        public override ValueTask<object> ObtainKey(ImageConfiguration configuration) => new(key);

        protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode) =>
            new OneFrameImageStreamCompleter(Task.FromResult(new ImageInfo(image)));

        public override string ToString() => $"TestImageProvider({key}, {imageValue})";
    }
}
