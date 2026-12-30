using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/fade_in_image_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FadeInImageDartParityTests
{
    private static readonly TimeSpan AnimationDuration = TimeSpan.FromMilliseconds(50);

    private RasterImage _targetImage = null!;

    private RasterImage _placeholderImage = null!;

    private RasterImage _replacementImage = null!;

    private void SetUpAll()
    {
        _targetImage = DartTestImageProvider.CreateTestImage();
        _placeholderImage = DartTestImageProvider.CreateTestImage();
        _replacementImage = DartTestImageProvider.CreateTestImage();
    }

    private void TearDownAll()
    {
        _targetImage.Dispose();
        _placeholderImage.Dispose();
        _replacementImage.Dispose();
    }

    [Fact(DisplayName = "FadeInImage animates an uncached image")]
    public void AnimatesAnUncachedImage()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            fadeOutCurve: Curves.Linear,
            fadeInCurve: Curves.Linear,
            excludeFromSemantics: true));

        Assert.Null(FindFadeInImage(tester).Placeholder!.RawImage.Image);
        Assert.Null(FindFadeInImage(tester).Target.RawImage.Image);

        placeholderProvider.Complete();
        tester.Pump();
        Assert.True(FindFadeInImage(tester).Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));
        Assert.Null(FindFadeInImage(tester).Target.RawImage.Image);

        imageProvider.Complete();
        tester.Pump();
        for (int i = 0; i < 5; i += 1)
        {
            FadeInImageParts parts = FindFadeInImage(tester);
            Assert.True(parts.Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));
            Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_targetImage));
            Assert.Equal(1.0 - (double)i / 5, parts.Placeholder!.Opacity, 1e-10);
            Assert.Equal(0.0, parts.Target.Opacity);
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }

        for (int i = 0; i < 5; i += 1)
        {
            FadeInImageParts parts = FindFadeInImage(tester);
            Assert.True(parts.Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));
            Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_targetImage));
            Assert.Equal(0.0, parts.Placeholder!.Opacity);
            Assert.Equal((double)i / 5, parts.Target.Opacity, 1e-10);
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));
        Assert.True(FindFadeInImage(tester).Target.RawImage.Image!.IsCloneOf(_targetImage));
        Assert.Equal(1.0, FindFadeInImage(tester).Target.Opacity);
    }

    // `find.byType(Image)` in [placeholder, target] stack order.
    private static List<(RawImage Raw, double Opacity)> FadeInOverImages(FrameworkDartTester tester) =>
        tester.WidgetList<RawImage>(Find.ByType<RawImage>())
            .Select(static raw => (raw, raw.Opacity!.Value))
            .ToList();

    [Fact(DisplayName = "FadeInImage fadeInOver keeps the placeholder opaque until the image is shown")]
    public void FadeInOverKeepsThePlaceholderOpaqueUntilTheImageIsShown()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);
        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeInDuration: AnimationDuration,
            fadeInCurve: Curves.Linear,
            transition: FadeInImageTransition.FadeInOver,
            excludeFromSemantics: true));
        placeholderProvider.Complete();
        tester.Pump();
        imageProvider.Complete();
        tester.Pump();

        for (int i = 0; i < 5; i += 1)
        {
            List<(RawImage Raw, double Opacity)> images = FadeInOverImages(tester);
            Assert.Equal(2, images.Count);
            Assert.True(images[0].Raw.Image!.IsCloneOf(_placeholderImage));
            Assert.True(images[1].Raw.Image!.IsCloneOf(_targetImage));
            Assert.Equal(1.0, images[0].Opacity);
            Assert.Equal((double)i / 5, images[1].Opacity, 1e-10);
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }

        tester.PumpAndSettle();
        (RawImage raw, double opacity) = Assert.Single(FadeInOverImages(tester));
        Assert.True(raw.Image!.IsCloneOf(_targetImage));
        Assert.Equal(1.0, opacity);
    }

    [Theory(DisplayName = "FadeInImage handles a zero fadeInDuration")]
    [InlineData(FadeInImageTransition.Sequential)]
    [InlineData(FadeInImageTransition.FadeInOver)]
    public void HandlesAZeroFadeInDuration(FadeInImageTransition transition)
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);
        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeInDuration: TimeSpan.Zero,
            transition: transition,
            excludeFromSemantics: true));
        placeholderProvider.Complete();
        imageProvider.Complete();
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(1.0, Assert.Single(FadeInOverImages(tester)).Opacity);
    }

    [DebugOnlyFact(DisplayName = "FadeInImage asserts when a fade-out is given to fadeInOver")]
    public void AssertsWhenAFadeOutIsGivenToFadeInOver()
    {
        FadeInImage Create(TimeSpan? duration, Curve? curve) => new(
            placeholder: new DartTestImageProvider(null!),
            image: new DartTestImageProvider(null!),
            fadeOutDuration: duration,
            fadeOutCurve: curve,
            transition: FadeInImageTransition.FadeInOver);
        Assert.ThrowsAny<Exception>(() => Create(TimeSpan.Zero, null));
        Assert.ThrowsAny<Exception>(() => Create(null, Curves.Linear));
        Assert.Equal(FadeInImageTransition.FadeInOver, Create(null, null).Transition);
    }

    [Fact(DisplayName = "FadeInImage FadeInImage's image obeys gapless playback")]
    public void FadeInImagesImageObeysGaplessPlayback()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);
        var secondImageProvider = new DartTestImageProvider(_replacementImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration));

        imageProvider.Complete();
        placeholderProvider.Complete();
        tester.Pump();
        tester.Pump(AnimationDuration * 2);
        // Calls setState after the animation, which removes the placeholder image.
        tester.Pump(TimeSpan.FromMilliseconds(100));

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: secondImageProvider));
        tester.Pump();

        FadeInImageParts parts = FindFadeInImage(tester);
        // Continually shows previously loaded image,
        Assert.Null(parts.Placeholder);
        Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_targetImage));
        Assert.Equal(1.0, parts.Target.Opacity);

        // Until the new image provider provides the image.
        secondImageProvider.Complete();
        tester.Pump();

        parts = FindFadeInImage(tester);
        Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_replacementImage));
        Assert.Equal(1.0, parts.Target.Opacity);
    }

    [Fact(DisplayName =
        "FadeInImage FadeInImage's image obeys gapless playback when first image is cached but second isn't")]
    public void FadeInImagesImageObeysGaplessPlaybackWhenFirstImageIsCachedButSecondIsnt()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);
        var secondImageProvider = new DartTestImageProvider(_replacementImage);

        // Pre-cache the initial image.
        imageProvider.Resolve(ImageConfiguration.Empty);
        imageProvider.Complete();
        placeholderProvider.Complete();

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));
        tester.PumpAndSettle();

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: secondImageProvider));

        FadeInImageParts parts = FindFadeInImage(tester);
        // Continually shows previously loaded image until the new image provider provides the image.
        Assert.Null(parts.Placeholder);
        Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_targetImage));
        Assert.Equal(1.0, parts.Target.Opacity);

        // Now, provide the image.
        secondImageProvider.Complete();
        tester.Pump();

        parts = FindFadeInImage(tester);
        Assert.True(parts.Target.RawImage.Image!.IsCloneOf(_replacementImage));
        Assert.Equal(1.0, parts.Target.Opacity);
    }

    [Fact(DisplayName = "FadeInImage FadeInImage's placeholder obeys gapless playback")]
    public void FadeInImagesPlaceholderObeysGaplessPlayback()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var secondPlaceholderProvider = new DartTestImageProvider(_replacementImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));

        placeholderProvider.Complete();
        tester.Pump();

        FadeInImageParts parts = FindFadeInImage(tester);
        Assert.True(parts.Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));
        Assert.Equal(1.0, parts.Placeholder!.Opacity);

        tester.PumpWidget(new FadeInImage(placeholder: secondPlaceholderProvider, image: imageProvider));

        parts = FindFadeInImage(tester);
        // continually shows previously loaded image.
        Assert.True(parts.Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));
        Assert.Equal(1.0, parts.Placeholder!.Opacity);

        // Until the new image provider provides the image.
        secondPlaceholderProvider.Complete();
        tester.Pump();

        parts = FindFadeInImage(tester);
        Assert.True(parts.Placeholder!.RawImage.Image!.IsCloneOf(_replacementImage));
        Assert.Equal(1.0, parts.Placeholder!.Opacity);
    }

    [Fact(DisplayName = "FadeInImage shows a cached image immediately when skipFadeOnSynchronousLoad=true")]
    public void ShowsACachedImageImmediatelyWhenSkipFadeOnSynchronousLoadTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);
        imageProvider.Resolve(ImageConfiguration.Empty);
        imageProvider.Complete();

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));

        Assert.True(FindFadeInImage(tester).Target.RawImage.Image!.IsCloneOf(_targetImage));
        Assert.Null(FindFadeInImage(tester).Placeholder);
        Assert.Equal(1.0, FindFadeInImage(tester).Target.Opacity);
    }

    [Fact(DisplayName = "FadeInImage handles updating the placeholder image")]
    public void HandlesUpdatingThePlaceholderImage()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var secondPlaceholderProvider = new DartTestImageProvider(_replacementImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            excludeFromSemantics: true));

        State? state = FindFadeInImage(tester).State;
        placeholderProvider.Complete();
        tester.Pump();
        Assert.True(FindFadeInImage(tester).Placeholder!.RawImage.Image!.IsCloneOf(_placeholderImage));

        tester.PumpWidget(new FadeInImage(
            placeholder: secondPlaceholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            excludeFromSemantics: true));

        secondPlaceholderProvider.Complete();
        tester.Pump();
        Assert.True(FindFadeInImage(tester).Placeholder!.RawImage.Image!.IsCloneOf(_replacementImage));
        Assert.Same(state, FindFadeInImage(tester).State);
    }

    [Fact(DisplayName = "FadeInImage does not keep the placeholder in the tree if it is invisible")]
    public void DoesNotKeepThePlaceholderInTheTreeIfItIsInvisible()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            excludeFromSemantics: true));

        placeholderProvider.Complete();
        tester.PumpAndSettle();

        Finds.NWidgets(Find.ByType<Image>(), 2);

        imageProvider.Complete();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<Image>());
    }

    [Fact(DisplayName = "FadeInImage doesn't interrupt in-progress animation when animation values are updated")]
    public void DoesntInterruptInProgressAnimationWhenAnimationValuesAreUpdated()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            excludeFromSemantics: true));

        State? state = FindFadeInImage(tester).State;
        placeholderProvider.Complete();
        imageProvider.Complete();
        tester.Pump();
        tester.Pump(AnimationDuration);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration * 2,
            fadeInDuration: AnimationDuration * 2,
            excludeFromSemantics: true));

        Assert.Same(state, FindFadeInImage(tester).State);
        Assert.Equal(0.0, FindFadeInImage(tester).Placeholder!.Opacity, 1e-10);
        Assert.Equal(0.0, FindFadeInImage(tester).Target.Opacity, 1e-10);
        tester.Pump(AnimationDuration);
        Assert.Equal(0.0, FindFadeInImage(tester).Placeholder!.Opacity, 1e-10);
        Assert.Equal(1.0, FindFadeInImage(tester).Target.Opacity, 1e-10);
    }

    [Fact(DisplayName = "FadeInImage Image color and colorBlend parameters")]
    public void ImageColorAndColorBlendParameters()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            color: new Color(0xFF00FF00),
            colorBlendMode: BlendMode.Clear,
            placeholderColor: new Color(0xFF0000FF),
            placeholderColorBlendMode: BlendMode.Modulate,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration,
            excludeFromSemantics: true));

        Assert.Equal(new Color(0xFF0000FF), FindFadeInImage(tester).Placeholder?.Color);
        Assert.Equal(BlendMode.Modulate, FindFadeInImage(tester).Placeholder?.ColorBlendMode);
        tester.Pump(AnimationDuration);
        Assert.Equal(new Color(0xFF00FF00), FindFadeInImage(tester).Target.Color);
        Assert.Equal(BlendMode.Clear, FindFadeInImage(tester).Target.ColorBlendMode);
    }

    // Flutter's tests go through the deprecated `loadBuffer`, whose decoder takes the cache dimensions;
    // here the decoder gets the target size callback that carries them.
    [Fact(DisplayName = "FadeInImage ImageProvider memory placeholder cacheWidth and cacheHeight is passed through")]
    public void MemoryPlaceholderCacheWidthAndCacheHeightIsPassedThrough()
    {
        var image = FadeInImage.MemoryNetwork(
            placeholder: DartImageData.TransparentImage,
            image: "test.com",
            placeholderCacheWidth: 20,
            placeholderCacheHeight: 30,
            imageCacheWidth: 40,
            imageCacheHeight: 50);

        Assert.IsType<ResizeImage>(image.Placeholder);
        TargetImageSizeCallback getTargetSize = LoadAndTakeTargetSizeCallback(image.Placeholder)!;
        Assert.NotNull(getTargetSize);
        TargetImageSize target = getTargetSize(100, 100);
        Assert.Equal(20, target.Width);
        Assert.Equal(30, target.Height);
        // Not allowed to upscale.
        target = getTargetSize(1, 1);
        Assert.Equal(1, target.Width);
        Assert.Equal(1, target.Height);
    }

    [Fact(DisplayName = "FadeInImage ImageProvider do not resize when null cache dimensions")]
    public void DoNotResizeWhenNullCacheDimensions()
    {
        var image = FadeInImage.MemoryNetwork(placeholder: DartImageData.TransparentImage, image: "test.com");

        // image.placeholder should be an instance of MemoryImage instead of ResizeImage
        Assert.IsType<MemoryImage>(image.Placeholder);
        Assert.Null(LoadAndTakeTargetSizeCallback(image.Placeholder));
    }

    private static TargetImageSizeCallback? LoadAndTakeTargetSizeCallback(ImageProvider provider)
    {
        bool called = false;
        TargetImageSizeCallback? result = null;

        Task<Codec> Decode(ImmutableBuffer buffer, TargetImageSizeCallback? getTargetSize = null)
        {
            called = true;
            result = getTargetSize;
            return PaintingBinding.Instance.InstantiateImageCodecWithSize(buffer, getTargetSize);
        }

        ValueTask<object> key = provider.ObtainKeyObject(ImageConfiguration.Empty);
        Assert.True(EventLoopPump.SpinUntil(() => key.IsCompleted));
        ImageStreamCompleter streamCompleter = provider.LoadImageWithDecoder(key.Result, Decode);

        bool completed = false;
        streamCompleter.AddListener(new ImageStreamListener((imageInfo, syncCall) => completed = true));
        Assert.True(EventLoopPump.SpinUntil(() => completed));
        Assert.True(called);
        return result;
    }

    [Fact(DisplayName = "FadeInImage semantics only one Semantics node appears within FadeInImage")]
    public void OnlyOneSemanticsNodeAppearsWithinFadeInImage()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));

        Finds.OneWidget(Find.ByType<Semantics>());
    }

    [Fact(DisplayName = "FadeInImage semantics is excluded if excludeFromSemantics is true")]
    public void IsExcludedIfExcludeFromSemanticsIsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            excludeFromSemantics: true));

        Finds.Nothing(Find.ByType<Semantics>());
    }

    private const string ImageSemanticText = "Test image semantic label";

    [Fact(DisplayName = "FadeInImage semantics label defaults to image label if placeholder label is unspecified")]
    public void DefaultsToImageLabelIfPlaceholderLabelIsUnspecified()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        Semantics SemanticsWidget() => tester.Widget<Semantics>(Find.ByType<Semantics>());

        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FadeInImage(
                placeholder: placeholderProvider,
                image: imageProvider,
                fadeOutDuration: AnimationDuration,
                fadeInDuration: AnimationDuration,
                imageSemanticLabel: ImageSemanticText)));

        placeholderProvider.Complete();
        tester.Pump();
        Assert.Equal(ImageSemanticText, SemanticsWidget().Properties.Label);

        imageProvider.Complete();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(51));
        Assert.Equal(ImageSemanticText, SemanticsWidget().Properties.Label);
    }

    [Fact(DisplayName = "FadeInImage semantics label is empty without any specified semantics labels")]
    public void IsEmptyWithoutAnySpecifiedSemanticsLabels()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        Semantics SemanticsWidget() => tester.Widget<Semantics>(Find.ByType<Semantics>());

        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fadeOutDuration: AnimationDuration,
            fadeInDuration: AnimationDuration));

        placeholderProvider.Complete();
        tester.Pump();
        Assert.Equal("", SemanticsWidget().Properties.Label);

        imageProvider.Complete();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(51));
        Assert.Equal("", SemanticsWidget().Properties.Label);
    }

    [Fact(DisplayName = "FadeInImage placeholder's BoxFit should be the image's BoxFit when not set")]
    public void ShouldBeTheImagesBoxFitWhenNotSet()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider, fit: BoxFit.Cover));

        Assert.Equal(FindFadeInImage(tester).Target.Fit, FindFadeInImage(tester).Placeholder!.Fit);
        Assert.Equal(BoxFit.Cover, FindFadeInImage(tester).Placeholder!.Fit);
    }

    [Fact(DisplayName = "FadeInImage placeholder's BoxFit should be the given value when set")]
    public void ShouldBeTheGivenValueWhenSet()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            fit: BoxFit.Cover,
            placeholderFit: BoxFit.Fill));

        Assert.Equal(BoxFit.Cover, FindFadeInImage(tester).Target.Fit);
        Assert.Equal(BoxFit.Fill, FindFadeInImage(tester).Placeholder!.Fit);
    }

    [Fact(DisplayName = "FadeInImage placeholder's FilterQuality should be the image's FilterQuality when not set")]
    public void ShouldBeTheImagesFilterQualityWhenNotSet()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(placeholder: placeholderProvider, image: imageProvider));

        Assert.Equal(FindFadeInImage(tester).Target.FilterQuality, FindFadeInImage(tester).Placeholder!.FilterQuality);
        Assert.Equal(FilterQuality.Medium, FindFadeInImage(tester).Placeholder!.FilterQuality);
    }

    [Fact(DisplayName = "FadeInImage placeholder's FilterQuality should be the given value when set")]
    public void FadeInImagePlaceholdersFilterQualityShouldBeTheGivenValueWhenSet()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        var placeholderProvider = new DartTestImageProvider(_placeholderImage);
        var imageProvider = new DartTestImageProvider(_targetImage);

        tester.PumpWidget(new FadeInImage(
            placeholder: placeholderProvider,
            image: imageProvider,
            placeholderFilterQuality: FilterQuality.High));

        Assert.Equal(FilterQuality.Medium, FindFadeInImage(tester).Target.FilterQuality);
        Assert.Equal(FilterQuality.High, FindFadeInImage(tester).Placeholder!.FilterQuality);
    }

    [Fact(DisplayName = "FadeInImage FadeInImage does not crash at zero area")]
    public void FadeInImageDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUpAll();
        tester.AddTearDown(TearDownAll);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new FadeInImage(
                placeholder: new DartTestImageProvider(_placeholderImage),
                image: new DartTestImageProvider(_targetImage))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FadeInImage>()));
    }

    private sealed class FadeInImageParts
    {
        public ComponentElement FadeInImageElement { get; }

        public FadeInImageElements? Placeholder { get; }

        public FadeInImageElements Target { get; }

        public FadeInImageParts(
            ComponentElement fadeInImageElement,
            FadeInImageElements? placeholder,
            FadeInImageElements target)
        {
            FadeInImageElement = fadeInImageElement;
            Placeholder = placeholder;
            Target = target;
        }

        public State? State
        {
            get
            {
                StatefulElement? animatedFadeOutFadeInElement = null;
                FadeInImageElement.VisitChildren(child =>
                {
                    Assert.Null(animatedFadeOutFadeInElement);
                    animatedFadeOutFadeInElement = (StatefulElement)child;
                });
                Assert.NotNull(animatedFadeOutFadeInElement);
                return animatedFadeOutFadeInElement!.State;
            }
        }
    }

    private sealed class FadeInImageElements
    {
        public Element RawImageElement { get; }

        public FadeInImageElements(Element rawImageElement)
        {
            RawImageElement = rawImageElement;
        }

        public RawImage RawImage => (RawImage)RawImageElement.Widget;

        public double Opacity => RawImage.Opacity?.Value ?? 1.0;

        public BoxFit? Fit => RawImage.Fit;

        public FilterQuality? FilterQuality => RawImage.FilterQuality;

        public Color? Color => RawImage.Color;

        public BlendMode? ColorBlendMode => RawImage.ColorBlendMode;
    }

    private static FadeInImageParts FindFadeInImage(FrameworkDartTester tester)
    {
        List<FadeInImageElements> elements = [];
        IEnumerable<Element> rawImageElements = tester.ElementList(Find.ByType<RawImage>());
        ComponentElement? fadeInImageElement = null;
        foreach (var rawImageElement in rawImageElements)
        {
            rawImageElement.VisitAncestorElements(ancestor =>
            {
                if (ancestor.Widget is FadeInImage)
                {
                    if (fadeInImageElement == null)
                    {
                        fadeInImageElement = (ComponentElement)ancestor;
                    }
                    else
                    {
                        Assert.Same(ancestor, fadeInImageElement);
                    }
                    return false;
                }
                return true;
            });
            Assert.NotNull(fadeInImageElement);
            elements.Add(new FadeInImageElements(rawImageElement));
        }
        if (elements.Count == 2)
        {
            return new FadeInImageParts(fadeInImageElement!, elements[^1], elements[0]);
        }
        else
        {
            Assert.Equal(1, elements.Count);
            return new FadeInImageParts(fadeInImageElement!, null, elements[0]);
        }
    }
}
