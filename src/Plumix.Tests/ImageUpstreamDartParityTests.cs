using System.Diagnostics;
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

// Dart parity source: flutter/packages/flutter/test/widgets/image_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageUpstreamDartParityTests : UpstreamDartTestBase
{
    private int _originalCacheSize;

    private RasterImage _image10x10 = null!;

    private void SetUp()
    {
        _originalCacheSize = PaintingBinding.Instance.ImageCache.MaximumSize;
        PaintingBinding.Instance.ImageCache.Clear();
        PaintingBinding.Instance.ImageCache.ClearLiveImages();
        _image10x10 = CreateTestImage(width: 10, height: 10);
    }

    private void TearDown()
    {
        PaintingBinding.Instance.ImageCache.MaximumSize = _originalCacheSize;
    }

    [Fact(DisplayName = "Verify Image does not use disposed handles")]
    public void VerifyImageDoesNotUseDisposedHandles()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        RasterImage image100x100 = tester.RunAsync(() => CreateTestImage(width: 100, height: 100))!;

        var imageProvider1 = new TestImageProvider();
        var imageProvider2 = new TestImageProvider();

        var imageListenable = new ValueNotifier<TestImageProvider>(imageProvider1);
        var innerListenable = new ValueNotifier<int>(0);

        bool imageLoaded = false;

        tester.PumpWidget(new ValueListenableBuilder<TestImageProvider>(
            valueListenable: imageListenable,
            builder: (context, image, child) => new Image(
                image: image,
                frameBuilder: (context, child, frame, wasSynchronouslyLoaded) =>
                {
                    if (frame == 0)
                    {
                        imageLoaded = true;
                    }
                    return new LayoutBuilder(builder: (context, constraints) => new ValueListenableBuilder<int>(
                        valueListenable: innerListenable,
                        builder: (context, value, valueListenableChild) => new KeyedSubtree(
                            key: new UniqueKey(),
                            child: child)));
                })));

        imageLoaded = false;
        imageProvider1.Complete(_image10x10);
        tester.Idle();
        tester.Pump();
        Assert.True(imageLoaded);

        imageLoaded = false;
        imageListenable.Value = imageProvider2;
        innerListenable.Value += 1;
        imageProvider2.Complete(image100x100);
        tester.Idle();
        tester.Pump();
        Assert.True(imageLoaded);
    }

    [Fact(DisplayName = "Verify Image resets its RenderImage when changing providers")]
    public void VerifyImageResetsItsRenderImageWhenChangingProviders()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        var imageProvider1 = new TestImageProvider();
        tester.PumpWidget(
            new Container(key: key, child: new Image(image: imageProvider1, excludeFromSemantics: true)),
            phase: EnginePhase.Layout);
        var renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);

        imageProvider1.Complete(_image10x10);
        tester.Idle();
        // resolve the future from the image provider
        tester.Pump(null, EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);

        var imageProvider2 = new TestImageProvider();
        tester.PumpWidget(
            new Container(key: key, child: new Image(image: imageProvider2, excludeFromSemantics: true)),
            phase: EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);
    }

    [Fact(DisplayName =
        "Verify Image doesn't reset its RenderImage when changing providers if it has gaplessPlayback set")]
    public void VerifyImageDoesntResetItsRenderImageWhenChangingProvidersIfItHasGaplessPlaybackS()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        var imageProvider1 = new TestImageProvider();
        tester.PumpWidget(
            new Container(
                key: key,
                child: new Image(gaplessPlayback: true, image: imageProvider1, excludeFromSemantics: true)),
            phase: EnginePhase.Layout);
        var renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);

        imageProvider1.Complete(_image10x10);
        tester.Idle();
        // resolve the future from the image provider
        tester.Pump(null, EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);

        var imageProvider2 = new TestImageProvider();
        tester.PumpWidget(
            new Container(
                key: key,
                child: new Image(gaplessPlayback: true, image: imageProvider2, excludeFromSemantics: true)),
            phase: EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);
    }

    [Fact(DisplayName = "Verify Image resets its RenderImage when changing providers if it has a key")]
    public void VerifyImageResetsItsRenderImageWhenChangingProvidersIfItHasAKey()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        var imageProvider1 = new TestImageProvider();
        tester.PumpWidget(
            new Image(key: key, image: imageProvider1, excludeFromSemantics: true),
            phase: EnginePhase.Layout);
        var renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);

        imageProvider1.Complete(_image10x10);
        tester.Idle();
        // resolve the future from the image provider
        tester.Pump(null, EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);

        var imageProvider2 = new TestImageProvider();
        tester.PumpWidget(
            new Image(key: key, image: imageProvider2, excludeFromSemantics: true),
            phase: EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);
    }

    [Fact(DisplayName =
        "Verify Image doesn't reset its RenderImage when changing providers if it has gaplessPlayback set")]
    public void VerifyImageDoesntResetItsRenderImageWhenChangingProvidersIfItHasGaplessPlaybackS2()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        var imageProvider1 = new TestImageProvider();
        tester.PumpWidget(
            new Image(key: key, gaplessPlayback: true, image: imageProvider1, excludeFromSemantics: true),
            phase: EnginePhase.Layout);
        var renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);

        imageProvider1.Complete(_image10x10);
        tester.Idle();
        // resolve the future from the image provider
        tester.Pump(null, EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);

        var imageProvider2 = new TestImageProvider();
        tester.PumpWidget(
            new Image(key: key, gaplessPlayback: true, excludeFromSemantics: true, image: imageProvider2),
            phase: EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);
    }

    [Fact(DisplayName = "Verify ImageProvider configuration inheritance")]
    public void VerifyImageProviderConfigurationInheritance()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var mediaQueryKey1 = new LabeledGlobalKey<State>("mediaQueryKey1");
        var mediaQueryKey2 = new LabeledGlobalKey<State>("mediaQueryKey2");
        var imageKey = new LabeledGlobalKey<State>("image");
        var imageProvider = new ConfigurationKeyedTestImageProvider();
        HashSet<object> seenKeys = [];
        var debouncingProvider = new DebouncingImageProvider(imageProvider, seenKeys);

        // Of the two nested MediaQuery objects, the innermost one,
        // mediaQuery2, should define the configuration of the imageProvider.
        tester.PumpWidget(new MediaQuery(
            key: mediaQueryKey1,
            data: new MediaQueryData(DevicePixelRatio: 10.0),
            child: new MediaQuery(
                key: mediaQueryKey2,
                data: new MediaQueryData(DevicePixelRatio: 5.0),
                child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider))));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);

        // This is the same widget hierarchy as before except that the
        // two MediaQuery objects have exchanged places. The imageProvider
        // should be resolved again, with the new innermost MediaQuery.
        tester.PumpWidget(new MediaQuery(
            key: mediaQueryKey2,
            data: new MediaQueryData(DevicePixelRatio: 5.0),
            child: new MediaQuery(
                key: mediaQueryKey1,
                data: new MediaQueryData(DevicePixelRatio: 10.0),
                child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider))));

        Assert.Equal(10.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);
    }

    [Fact(DisplayName = "Verify ImageProvider configuration inheritance again")]
    public void VerifyImageProviderConfigurationInheritanceAgain()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var mediaQueryKey1 = new LabeledGlobalKey<State>("mediaQueryKey1");
        var mediaQueryKey2 = new LabeledGlobalKey<State>("mediaQueryKey2");
        var imageKey = new LabeledGlobalKey<State>("image");
        var imageProvider = new ConfigurationKeyedTestImageProvider();
        HashSet<object> seenKeys = [];
        var debouncingProvider = new DebouncingImageProvider(imageProvider, seenKeys);

        // This is just a variation on the previous test. In this version the location
        // of the Image changes and the MediaQuery widgets do not.
        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new MediaQuery(
                    key: mediaQueryKey2,
                    data: new MediaQueryData(DevicePixelRatio: 5.0),
                    child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider)),
                new MediaQuery(
                    key: mediaQueryKey1,
                    data: new MediaQueryData(DevicePixelRatio: 10.0),
                    child: new Container(width: 100.0)),
            ]));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);

        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new MediaQuery(
                    key: mediaQueryKey2,
                    data: new MediaQueryData(DevicePixelRatio: 5.0),
                    child: new Container(width: 100.0)),
                new MediaQuery(
                    key: mediaQueryKey1,
                    data: new MediaQueryData(DevicePixelRatio: 10.0),
                    child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider)),
            ]));

        Assert.Equal(10.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);
    }

    [Fact(DisplayName = "Verify ImageProvider does not inherit configuration when it does not key to it")]
    public void VerifyImageProviderDoesNotInheritConfigurationWhenItDoesNotKeyToIt()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var mediaQueryKey1 = new LabeledGlobalKey<State>("mediaQueryKey1");
        var mediaQueryKey2 = new LabeledGlobalKey<State>("mediaQueryKey2");
        var imageKey = new LabeledGlobalKey<State>("image");
        var imageProvider = new TestImageProvider();
        HashSet<object> seenKeys = [];
        var debouncingProvider = new DebouncingImageProvider(imageProvider, seenKeys);

        // Of the two nested MediaQuery objects, the innermost one,
        // mediaQuery2, should define the configuration of the imageProvider.
        tester.PumpWidget(new MediaQuery(
            key: mediaQueryKey1,
            data: new MediaQueryData(DevicePixelRatio: 10.0),
            child: new MediaQuery(
                key: mediaQueryKey2,
                data: new MediaQueryData(DevicePixelRatio: 5.0),
                child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider))));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);

        // This is the same widget hierarchy as before except that the
        // two MediaQuery objects have exchanged places. The imageProvider
        // should not be resolved again, because it does not key to configuration.
        tester.PumpWidget(new MediaQuery(
            key: mediaQueryKey2,
            data: new MediaQueryData(DevicePixelRatio: 5.0),
            child: new MediaQuery(
                key: mediaQueryKey1,
                data: new MediaQueryData(DevicePixelRatio: 10.0),
                child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider))));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);
    }

    [Fact(DisplayName = "Verify ImageProvider does not inherit configuration when it does not key to it again")]
    public void VerifyImageProviderDoesNotInheritConfigurationWhenItDoesNotKeyToItAgain()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var mediaQueryKey1 = new LabeledGlobalKey<State>("mediaQueryKey1");
        var mediaQueryKey2 = new LabeledGlobalKey<State>("mediaQueryKey2");
        var imageKey = new LabeledGlobalKey<State>("image");
        var imageProvider = new TestImageProvider();
        HashSet<object> seenKeys = [];
        var debouncingProvider = new DebouncingImageProvider(imageProvider, seenKeys);

        // This is just a variation on the previous test. In this version the location
        // of the Image changes and the MediaQuery widgets do not.
        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new MediaQuery(
                    key: mediaQueryKey2,
                    data: new MediaQueryData(DevicePixelRatio: 5.0),
                    child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider)),
                new MediaQuery(
                    key: mediaQueryKey1,
                    data: new MediaQueryData(DevicePixelRatio: 10.0),
                    child: new Container(width: 100.0)),
            ]));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);

        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new MediaQuery(
                    key: mediaQueryKey2,
                    data: new MediaQueryData(DevicePixelRatio: 5.0),
                    child: new Container(width: 100.0)),
                new MediaQuery(
                    key: mediaQueryKey1,
                    data: new MediaQueryData(DevicePixelRatio: 10.0),
                    child: new Image(excludeFromSemantics: true, key: imageKey, image: debouncingProvider)),
            ]));

        Assert.Equal(5.0, imageProvider._lastResolvedConfiguration.DevicePixelRatio);
    }

    [Fact(DisplayName = "Verify Image stops listening to ImageStream")]
    public void VerifyImageStopsListeningToImageStream()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        RasterImage image100x100 = tester.RunAsync(() => CreateTestImage(width: 100, height: 100))!;
        // Web does not override the toString, whereas VM does
        string imageString = image100x100.ToString();

        var imageProvider = new TestImageProvider();
        tester.PumpWidget(new Image(image: imageProvider, excludeFromSemantics: true));
        State<Image> image = tester.State<State<Image>>(Find.ByType<Image>());
        Assert.Equal(
            "ImageState#00000(stream: ImageStream#00000(OneFrameImageStreamCompleter#00000, unresolved, 2 "
                + "listeners, 0 ephemeralErrorListeners), pixels: null, loadingProgress: null, frameNumber: null, "
                + "wasSynchronouslyLoaded: false)",
            FrameworkDartTester.IgnoringHashCodes(image.ToString()));
        imageProvider.Complete(image100x100);
        tester.Pump();
        Assert.Equal(
            $"ImageState#00000(stream: ImageStream#00000(OneFrameImageStreamCompleter#00000, {imageString} @ 1.0x, "
                + $"1 listener, 0 ephemeralErrorListeners), pixels: {imageString} @ 1.0x, loadingProgress: null, "
                + $"frameNumber: 0, wasSynchronouslyLoaded: false)",
            FrameworkDartTester.IgnoringHashCodes(image.ToString()));
        tester.PumpWidget(new Container());
        Assert.Equal(
            $"ImageState#00000(lifecycle state: defunct, not mounted, stream: "
                + $"ImageStream#00000(OneFrameImageStreamCompleter#00000, {imageString} @ 1.0x, 0 listeners, 0 "
                + $"ephemeralErrorListeners), pixels: null, loadingProgress: null, frameNumber: 0, "
                + $"wasSynchronouslyLoaded: false)",
            FrameworkDartTester.IgnoringHashCodes(image.ToString()));
    }

    [Fact(DisplayName = "Stream completer errors can be listened to by attaching before resolving")]
    public void StreamCompleterErrorsCanBeListenedToByAttachingBeforeResolving()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Exception? capturedException = null;
        ImageInfo? capturedImage = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            capturedException = exception;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        imageProvider.Resolve(configuration);
        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        Assert.Null(capturedImage);
        // The image stream listeners should never be called.
        // The image stream error handler should have the original exception.
        Assert.Equal(testException, capturedException);
        // If there is an error listener, there should be no FlutterError reported.
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Stream completer errors can be listened to by attaching after resolving")]
    public void StreamCompleterErrorsCanBeListenedToByAttachingAfterResolving()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Exception? capturedException = null;
        object reportedException = null!;
        ImageInfo? capturedImage = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            capturedException = exception;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        FlutterError.OnError = flutterError =>
        {
            reportedException = flutterError.Exception;
        };

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        ImageStream streamUnderTest = imageProvider.Resolve(configuration);

        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        // Since there's no listeners attached yet, report error up via
        // FlutterError.
        Assert.Equal(testException, reportedException);

        streamUnderTest.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));

        Assert.Null(capturedImage);
        // The image stream listeners should never be called.
        // The image stream error handler should have the original exception.
        Assert.Equal(testException, capturedException);
    }

    [Fact(DisplayName = "Duplicate listener registration does not affect error listeners")]
    public void DuplicateListenerRegistrationDoesNotAffectErrorListeners()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Exception? capturedException = null;
        ImageInfo? capturedImage = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            capturedException = exception;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        // Add the exact same listener a second time without the errorListener.
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener));
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        imageProvider.Resolve(configuration);
        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        Assert.Null(capturedImage);
        // The image stream listeners should never be called.
        // The image stream error handler should have the original exception.
        Assert.Equal(testException, capturedException);
        // If there is an error listener, there should be no FlutterError reported.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Duplicate error listeners are all called")]
    public void DuplicateErrorListenersAreAllCalled()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Exception? capturedException = null;
        ImageInfo? capturedImage = null;
        int errorListenerCalled = 0;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            capturedException = exception;
            errorListenerCalled++;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        // Add the exact same errorListener a second time.
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        imageProvider.Resolve(configuration);
        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        Assert.Null(capturedImage);
        // The image stream listeners should never be called.
        // The image stream error handler should have the original exception.
        Assert.Equal(testException, capturedException);
        Assert.Equal(2, errorListenerCalled);
        // If there is an error listener, there should be no FlutterError reported.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Listeners are only removed if callback tuple matches")]
    public void ListenersAreOnlyRemovedIfCallbackTupleMatches()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        bool errorListenerCalled = false;
        object reportedException = null!;
        ImageInfo? capturedImage = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            errorListenerCalled = true;
            reportedException = exception;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        // Now remove the listener the error listener is attached to.
        // Don't explicitly remove the error listener.
        imageProvider._streamCompleter.RemoveListener(new ImageStreamListener(Listener));
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        imageProvider.Resolve(configuration);

        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        Assert.True(errorListenerCalled);
        Assert.Equal(testException, reportedException);
        Assert.Null(capturedImage);
    }

    [Fact(DisplayName = "Removing listener removes one listener and error listener")]
    public void RemovingListenerRemovesOneListenerAndErrorListener()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        int errorListenerCalled = 0;
        ImageInfo? capturedImage = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            errorListenerCalled++;
        }

        void Listener(ImageInfo info, bool synchronous)
        {
            capturedImage = info;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        // Duplicates the same set of listener and errorListener.
        imageProvider._streamCompleter.AddListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        // Now remove one entry of the specified listener and associated error listener.
        // Don't explicitly remove the error listener.
        imageProvider._streamCompleter.RemoveListener(new ImageStreamListener(Listener, OnError: ErrorListener));
        ImageConfiguration configuration = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            configuration = ImageConfigurationUtils.CreateLocalImageConfiguration(context);
            return new Container();
        }));
        imageProvider.Resolve(configuration);

        imageProvider.Fail(testException);

        tester.Idle();
        // Let the failed completer's future hit the stream completer.

        Assert.Equal(1, errorListenerCalled);
        Assert.Null(capturedImage);
    }

    [Fact(DisplayName = "Image.memory control test")]
    public void ImageMemoryControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(Image.Memory(DartImageData.TransparentImage, excludeFromSemantics: true));
    }

    [Fact(DisplayName = "Image opacity parameter")]
    public void ImageOpacityParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Animation<double> opacity = new AlwaysStoppedAnimation<double>(0.5);
        tester.PumpWidget(new Image(excludeFromSemantics: true, image: new TestImageProvider(), opacity: opacity));
        RenderImage renderer = tester.RenderObject<RenderImage>(Find.ByType<Image>());
        Assert.Equal(opacity, renderer.Opacity);
    }

    [Fact(DisplayName = "Precache")]
    public void Precache()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var provider = new TestImageProvider();
        Task precache = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            precache = ImageConfigurationUtils.PrecacheImage(provider, context);
            return new Container();
        }));
        provider.Complete(_image10x10);
        Await(precache);
        Assert.NotNull(provider._lastResolvedConfiguration);

        // Check that a second resolve of the same image is synchronous.
        ImageStream stream = provider.Resolve(provider._lastResolvedConfiguration);
        bool isSync = default;
        stream.AddListener(new ImageStreamListener((image, sync) =>
        {
            image.Dispose();
            isSync = sync;
        }));
        Assert.True(isSync);
    }

    [Fact(DisplayName =
        "Precache removes original listener immediately after future completes, does not crash on "
        + "successive calls #25143")]
    public void PrecacheRemovesOriginalListenerImmediatelyAfterFutureCompletesDoesNotCrashOnSucc()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var imageStreamCompleter = new TestImageStreamCompleter();
        var provider = new TestImageProvider(streamCompleter: imageStreamCompleter);

        tester.PumpWidget(new Builder(builder: context =>
        {
            ImageConfigurationUtils.PrecacheImage(provider, context);
            return new Container();
        }));

        // Two listeners - one is the listener added by precacheImage, the other by the ImageCache.
        List<ImageStreamListener> listeners = imageStreamCompleter.Listeners.ToList();
        Assert.Equal(2, listeners.Count);

        // Make sure the first listener can be called re-entrantly
        var imageInfo = new ImageInfo(image: _image10x10);

        listeners[1].OnImage(imageInfo.Clone(), false);
        listeners[1].OnImage(imageInfo.Clone(), false);

        // Make sure the second listener can be called re-entrantly.
        listeners[0].OnImage(imageInfo.Clone(), false);
        listeners[0].OnImage(imageInfo.Clone(), false);

        imageInfo.Dispose();
        imageStreamCompleter.Dispose();
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "Precache completes with onError on error")]
    public void PrecacheCompletesWithOnErrorOnError()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Exception? capturedException = null;
        void ErrorListener(Exception exception, StackTrace? stackTrace)
        {
            capturedException = exception;
        }

        var testException = new Exception("cannot resolve host");
        var imageProvider = new TestImageProvider();
        Task precache = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            precache = ImageConfigurationUtils.PrecacheImage(imageProvider, context, onError: ErrorListener);
            return new Container();
        }));
        imageProvider.Fail(testException);
        Await(precache);

        // The image stream error handler should have the original exception.
        Assert.Equal(testException, capturedException);
        // If there is an error listener, there should be no FlutterError reported.
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TickerMode controls stream registration")]
    public void TickerModeControlsStreamRegistration()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var imageStreamCompleter = new TestImageStreamCompleter();
        var image = new Image(
            excludeFromSemantics: true,
            image: new TestImageProvider(streamCompleter: imageStreamCompleter));

        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;
        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        Assert.Equal(0, imageStreamCompleter.Listeners.Count);
        tester.PumpWidget(new TickerMode(enabled: true, child: image));
        Assert.Equal(2, imageStreamCompleter.Listeners.Count);
        tester.PumpWidget(new TickerMode(enabled: false, child: image));
        // Despite being paused, the first frame hasn't come in yet, so it's still
        // listening.
        Assert.Equal(2, imageStreamCompleter.Listeners.Count);

        // Send the first frame and the listeners will be removed.
        imageStreamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, imageStreamCompleter.Listeners.Count);
    }

    [Fact(DisplayName = "MediaQuery.disableAnimations controls stream registration")]
    public void MediaQueryDisableAnimationsControlsStreamRegistration()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var imageStreamCompleter = new TestImageStreamCompleter();
        var image = new Image(
            excludeFromSemantics: true,
            image: new TestImageProvider(streamCompleter: imageStreamCompleter));
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;
        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        Assert.Equal(0, imageStreamCompleter.Listeners.Count);
        tester.PumpWidget(image);
        Assert.Equal(2, imageStreamCompleter.Listeners.Count);
        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(DisableAnimations: true), child: image));
        // Despite being paused, the first frame hasn't come in yet, so it's still
        // listening.
        Assert.Equal(2, imageStreamCompleter.Listeners.Count);

        // Send the first frame and the listeners will be removed.
        imageStreamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, imageStreamCompleter.Listeners.Count);
    }

    [Fact(DisplayName = "Verify Image shows correct RenderImage when changing to an already completed provider")]
    public void VerifyImageShowsCorrectRenderImageWhenChangingToAnAlreadyCompletedProvider()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);

        var imageProvider1 = new TestImageProvider();
        var imageProvider2 = new TestImageProvider();
        RasterImage image100x100 = tester.RunAsync(() => CreateTestImage(width: 100, height: 100))!;

        tester.PumpWidget(
            new Container(key: key, child: new Image(excludeFromSemantics: true, image: imageProvider1)),
            phase: EnginePhase.Layout);
        var renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.Null(renderImage.Image);

        imageProvider1.Complete(_image10x10);
        imageProvider2.Complete(image100x100);
        tester.Idle();
        // resolve the future from the image provider
        tester.Pump(null, EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);

        RasterImage oldImage = renderImage.Image!;

        tester.PumpWidget(
            new Container(key: key, child: new Image(excludeFromSemantics: true, image: imageProvider2)),
            phase: EnginePhase.Layout);

        renderImage = (RenderImage)key.CurrentContext!.FindRenderObject()!;
        Assert.NotNull(renderImage.Image);
        Assert.NotEqual(oldImage, renderImage.Image);
    }

    [Fact(DisplayName = "Image State can be reconfigured to use another image")]
    public void ImageStateCanBeReconfiguredToUseAnotherImage()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var image1 = new Image(
            image: DartMatchers.Also(
                new TestImageProvider(),
                it =>
                {
                    it.Complete(_image10x10.Clone());
                }),
            width: 10.0,
            excludeFromSemantics: true);
        var image2 = new Image(
            image: DartMatchers.Also(
                new TestImageProvider(),
                it =>
                {
                    it.Complete(_image10x10.Clone());
                }),
            width: 20.0,
            excludeFromSemantics: true);

        var column = new Column(children: [image1, image2]);
        tester.PumpWidget(column, phase: EnginePhase.Layout);

        var columnSwapped = new Column(children: [image2, image1]);
        tester.PumpWidget(columnSwapped, phase: EnginePhase.Layout);

        List<RenderImage> renderObjects = tester.RenderObjectList<RenderImage>(Find.ByType<Image>()).ToList();
        Assert.Equal(2, renderObjects.Count);
        Assert.NotNull(renderObjects[0].Image);
        Assert.Equal(20.0, renderObjects[0].Width);
        Assert.NotNull(renderObjects[1].Image);
        Assert.Equal(10.0, renderObjects[1].Width);
    }

    [Fact(DisplayName = "Image invokes frameBuilder with correct frameNumber argument")]
    public void ImageInvokesFrameBuilderWithCorrectFrameNumberArgument()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;

        tester.PumpWidget(new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) =>
            {
                lastFrame = frame;
                return new Center(child: child);
            }));

        Assert.Null(lastFrame);
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(1, lastFrame);
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
    }

    [Fact(DisplayName = "Image invokes frameBuilder with correct wasSynchronouslyLoaded=false")]
    public void ImageInvokesFrameBuilderWithCorrectWasSynchronouslyLoadedFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        bool lastFrameWasSync = default;

        tester.PumpWidget(new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) =>
            {
                lastFrame = frame;
                lastFrameWasSync = wasSynchronouslyLoaded;
                return child;
            }));

        Assert.Null(lastFrame);
        Assert.False(lastFrameWasSync);
        Finds.OneWidget(Find.ByType<RawImage>());

        var info = new ImageInfo(image: _image10x10);
        streamCompleter.SetData(imageInfo: info);
        tester.Pump();

        Assert.Equal(0, lastFrame);
        Assert.False(lastFrameWasSync);
    }

    [Fact(DisplayName = "Image invokes frameBuilder with correct wasSynchronouslyLoaded=true")]
    public void ImageInvokesFrameBuilderWithCorrectWasSynchronouslyLoadedTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter(new ImageInfo(image: _image10x10.Clone()));
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        bool lastFrameWasSync = default;

        tester.PumpWidget(new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) =>
            {
                lastFrame = frame;
                lastFrameWasSync = wasSynchronouslyLoaded;
                return child;
            }));

        Assert.Equal(0, lastFrame);
        Assert.True(lastFrameWasSync);
        Finds.OneWidget(Find.ByType<RawImage>());
        streamCompleter.SetData(imageInfo: new ImageInfo(image: _image10x10.Clone()));
        tester.Pump();
        Assert.Equal(1, lastFrame);
        Assert.True(lastFrameWasSync);
    }

    [Fact(DisplayName = "Image state handles frameBuilder update")]
    public void ImageStateHandlesFrameBuilderUpdate()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) => new Center(child: child)));

        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        State<Image> state = tester.State<State<Image>>(Find.ByType<Image>());

        tester.PumpWidget(new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) => new Padding(
                insets: EdgeInsets.All(1.0),
                child: child)));

        Finds.Nothing(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<Padding>());
        Finds.OneWidget(Find.ByType<RawImage>());
        Assert.Same(state, tester.State<State>(Find.ByType<Image>()));
    }

    [Fact(DisplayName = "Image state handles enabling and disabling of tickers")]
    public void ImageStateHandlesEnablingAndDisablingOfTickers()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        tester.PumpWidget(new TickerMode(
            enabled: true,
            child: new Image(image: imageProvider, frameBuilder: BuildFrame)));

        State<Image> state = tester.State<State<Image>>(Find.ByType<Image>());
        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        tester.PumpWidget(new TickerMode(
            enabled: false,
            child: new Image(image: imageProvider, frameBuilder: BuildFrame)));

        Assert.Same(state, tester.State<State>(Find.ByType<Image>()));
        Assert.Equal(0, lastFrame);
        Assert.Equal(3, buildCount);
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(3, buildCount);

        tester.PumpWidget(new TickerMode(
            enabled: true,
            child: new Image(image: imageProvider, frameBuilder: BuildFrame)));

        Assert.Same(state, tester.State<State>(Find.ByType<Image>()));
        Assert.Equal(1, lastFrame);
        // missed a frame because we weren't animating at the time
        Assert.Equal(4, buildCount);
    }

    [Fact(DisplayName = "disableAnimations prevents the image from updating")]
    public void DisableAnimationsPreventsTheImageFromUpdating()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        bool disableAnimations = false;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return new MediaQuery(
                data: new MediaQueryData(DisableAnimations: disableAnimations),
                child: new Image(image: imageProvider, frameBuilder: BuildFrame));
        }));

        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // When some data comes through for the image, it updates to show the image.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // When another image frame comes, it updates again.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(1, lastFrame);
        Assert.Equal(3, buildCount);

        // Disable animations. A rebuild happens of the same frame.
        setState(() => disableAnimations = true);
        tester.Pump();
        Assert.Equal(1, lastFrame);
        Assert.Equal(4, buildCount);

        // A new frame arriving does nothing because animations are disabled.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(1, lastFrame);
        Assert.Equal(4, buildCount);

        // Re-enable animations. The image updates to show the frame that was
        // received while disabled.
        setState(() => disableAnimations = false);
        tester.Pump();
        Assert.Equal(2, lastFrame);
        Assert.Equal(5, buildCount);

        // Subsequent frames showing up update the image.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(3, lastFrame);
        Assert.Equal(6, buildCount);
    }

    [Fact(DisplayName = "initial load")]
    public void InitialLoad()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        tester.PumpWidget(new Image(image: imageProvider, frameBuilder: BuildFrame));

        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // When some image data comes through, it updates to show the image.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "initial load with existing image data")]
    public void InitialLoadWithExistingImageData()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        // Load a frame before even pumping the widget.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));

        Assert.Null(lastFrame);
        Assert.Equal(0, buildCount);

        tester.PumpWidget(new Image(image: imageProvider, frameBuilder: BuildFrame));

        // The first frame of the image is shown in the first frame of the app.
        Assert.Equal(0, lastFrame);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(1, buildCount);
    }

    [Theory(DisplayName = "image source swapping with X")]
    [InlineData(DisableMethod.TickerMode)]
    [InlineData(DisableMethod.MediaQuery)]
    public void ImageSourceSwappingWithX(DisableMethod disableMethod)
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter1 = new TestImageStreamCompleter();
        var imageProvider1 = new TestImageProvider(streamCompleter: streamCompleter1);
        var streamCompleter2 = new TestImageStreamCompleter();
        var imageProvider2 = new TestImageProvider(streamCompleter: streamCompleter2);
        int? lastFrame1 = null;
        int? lastFrame2 = null;
        int buildCount = 0;

        var imageProvider = imageProvider1;
        Widget BuildFrame1(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame1 = frame;
            buildCount++;
            return child;
        }

        Widget BuildFrame2(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame2 = frame;
            buildCount++;
            return child;
        }

        bool disableAnimations = false;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return disableMethod switch
            {
                DisableMethod.TickerMode => new TickerMode(
                    enabled: !disableAnimations,
                    child: new Image(
                        image: imageProvider,
                        frameBuilder: imageProvider == imageProvider1 ? BuildFrame1 : BuildFrame2)),
                DisableMethod.MediaQuery => new MediaQuery(
                    data: new MediaQueryData(DisableAnimations: disableAnimations),
                    child: new Image(
                        image: imageProvider,
                        frameBuilder: imageProvider == imageProvider1 ? BuildFrame1 : BuildFrame2)),
            };
        }));

        Assert.Null(lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(1, buildCount);

        // When some data comes through for image 1, it updates to show the image.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // Swap the image source and pump a frame. The second image hasn't
        // displayed because its first frame hasn't arrived yet.
        setState(() => imageProvider = imageProvider2);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(3, buildCount);

        // If another frame comes for image 1, nothing happens, because we have
        // swapped the image source to image 2.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(3, buildCount);

        // When image 2's first frame comes, it updates.
        streamCompleter2.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(4, buildCount);

        // Disable animations. A rebuild happens of the same frame.
        setState(() => disableAnimations = true);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);

        // A new frame arriving for either image does nothing because animations
        // are disabled.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);
        streamCompleter2.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);

        // Swapping the image source back rebuilds to show the old image.
        setState(() => imageProvider = imageProvider1);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(6, buildCount);

        // Re-enable animations. Subsequent frames showing up update the image.
        setState(() => disableAnimations = false);
        tester.Pump();
        Assert.Equal(1, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(7, buildCount);
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(2, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(8, buildCount);
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(3, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(9, buildCount);
    }

    [Theory(DisplayName = "image source swapping while paused with X")]
    [InlineData(DisableMethod.TickerMode)]
    [InlineData(DisableMethod.MediaQuery)]
    public void ImageSourceSwappingWhilePausedWithX(DisableMethod disableMethod)
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter1 = new TestImageStreamCompleter();
        var imageProvider1 = new TestImageProvider(streamCompleter: streamCompleter1);
        var streamCompleter2 = new TestImageStreamCompleter();
        var imageProvider2 = new TestImageProvider(streamCompleter: streamCompleter2);
        int? lastFrame1 = null;
        int? lastFrame2 = null;
        int buildCount = 0;

        var imageProvider = imageProvider1;
        Widget BuildFrame1(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame1 = frame;
            buildCount++;
            return child;
        }

        Widget BuildFrame2(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame2 = frame;
            buildCount++;
            return child;
        }

        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return disableMethod switch
            {
                DisableMethod.TickerMode => new TickerMode(
                    enabled: false,
                    child: new Image(
                        image: imageProvider,
                        frameBuilder: imageProvider == imageProvider1 ? BuildFrame1 : BuildFrame2)),
                DisableMethod.MediaQuery => new MediaQuery(
                    data: new MediaQueryData(DisableAnimations: true),
                    child: new Image(
                        image: imageProvider,
                        frameBuilder: imageProvider == imageProvider1 ? BuildFrame1 : BuildFrame2)),
            };
        }));

        Assert.Null(lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(1, buildCount);

        // When some data comes through for image 1, it updates to show the
        // first frame.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // When some data comes through for image 2, it doesn't update because
        // it's not showing that image.
        streamCompleter2.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // Subsequent frames do nothing because it's paused.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);
        streamCompleter2.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Null(lastFrame2);
        Assert.Equal(2, buildCount);

        // Swap the image source and pump a frame. The second image updates with
        // the frame that already came in.
        setState(() => imageProvider = imageProvider2);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(3, buildCount);

        // Subsequently swapping the image source loads the new image but does
        // not advance the frame.
        setState(() => imageProvider = imageProvider1);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(4, buildCount);
        setState(() => imageProvider = imageProvider2);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);

        // Even when new frames come in, they are not displayed.
        streamCompleter1.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);
        streamCompleter2.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(5, buildCount);

        // Even when the source is swapped again, the new frames that previously
        // came in are not displayed.
        setState(() => imageProvider = imageProvider1);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(6, buildCount);
        setState(() => imageProvider = imageProvider2);
        tester.Pump();
        Assert.Equal(0, lastFrame1);
        Assert.Equal(0, lastFrame2);
        Assert.Equal(7, buildCount);
    }

    [Theory(DisplayName = "image source swapping and image disposal with X")]
    [InlineData(DisableMethod.TickerMode)]
    [InlineData(DisableMethod.MediaQuery)]
    public void ImageSourceSwappingAndImageDisposalWithX(DisableMethod disableMethod)
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        RasterImage image1 = tester.RunAsync(() => CreateTestImage(cache: false))!;
        var imageProvider1 = new TestImageProvider(streamCompleter: new OneFrameImageStreamCompleter(
            Task.FromResult<ImageInfo>(new ImageInfo(image: image1, debugLabel: "_TestImage1"))));
        RasterImage image2 = tester.RunAsync(() => CreateTestImage(cache: false))!;
        var imageProvider2 = new TestImageProvider(streamCompleter: new OneFrameImageStreamCompleter(
            Task.FromResult<ImageInfo>(new ImageInfo(image: image2, debugLabel: "_TestImage2"))));

        Assert.Equal(1, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        var imageProvider = imageProvider1;
        bool disableAnimations = false;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return disableMethod switch
            {
                DisableMethod.TickerMode => new TickerMode(
                    enabled: !disableAnimations,
                    child: new Image(image: imageProvider)),
                DisableMethod.MediaQuery => new MediaQuery(
                    data: new MediaQueryData(DisableAnimations: disableAnimations),
                    child: new Image(image: imageProvider)),
            };
        }));

        // Image widget + 1, render object + 1 for the active image.
        Assert.Equal(3, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Pumping another frame doesn't change anything.
        tester.Pump();
        Assert.Equal(3, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Swap the image source and pump a frame.
        // Image widget + 1, render object + 1 for the active image.
        // Image widget - 1, render object - 1 for the inactive image.
        setState(() => imageProvider = imageProvider2);
        tester.Pump();
        Assert.Equal(1, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(3, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Disable animations.
        setState(() => disableAnimations = true);
        tester.Pump();
        Assert.Equal(1, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(3, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Swapping the image source back.
        // Image widget + 1, render object + 1 for the active image.
        // Image widget - 1, render object + 1 for the inactive image.
        setState(() => imageProvider = imageProvider1);
        tester.Pump();
        Assert.Equal(3, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Re-enable animations.
        setState(() => disableAnimations = false);
        tester.Pump();
        Assert.Equal(3, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        // Disposing disposes both the active and inactive images.
        tester.PumpWidget(new SizedBox());

        // Image widget and render object go away.
        Assert.Equal(1, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(1, image2.DebugGetOpenHandleStackTraces()!.Count);

        Await(imageProvider1.Evict());
        Await(imageProvider2.Evict());

        tester.Binding.ScheduleFrame();
        tester.Pump();
        Assert.Equal(0, image1.DebugGetOpenHandleStackTraces()!.Count);
        Assert.Equal(0, image2.DebugGetOpenHandleStackTraces()!.Count);
    }

    [Fact(DisplayName = "the first frame is still loaded when disableAnimations is true on first load")]
    public void TheFirstFrameIsStillLoadedWhenDisableAnimationsIsTrueOnFirstLoad()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(DisableAnimations: true),
            child: new Image(image: imageProvider, frameBuilder: BuildFrame)));

        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // When some data comes through for the image, it updates to show the image,
        // even though disableAnimations is true.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Subsequent frames arriving don't do anything, because disableAnimations
        // is true.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "the first frame is still loaded when TickerMode is disabled on first load")]
    public void TheFirstFrameIsStillLoadedWhenTickerModeIsDisabledOnFirstLoad()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;
        int buildCount = 0;

        Widget BuildFrame(BuildContext context, Widget child, int? frame, bool wasSynchronouslyLoaded)
        {
            lastFrame = frame;
            buildCount++;
            return child;
        }

        tester.PumpWidget(new TickerMode(
            enabled: false,
            child: new Image(image: imageProvider, frameBuilder: BuildFrame)));

        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Null(lastFrame);
        Assert.Equal(1, buildCount);

        // When some data comes through for the image, it updates to show the image,
        // even though disableAnimations is true.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Pumping another frame doesn't do anything.
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);

        // Subsequent frames arriving don't do anything, because disableAnimations
        // is true.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);
        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "Image invokes loadingBuilder on chunk event notification")]
    public void ImageInvokesLoadingBuilderOnChunkEventNotification()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        List<ImageChunkEvent?> chunkEvents = [];

        tester.PumpWidget(new Image(
            image: imageProvider,
            loadingBuilder: (context, child, loadingProgress) =>
            {
                chunkEvents.Add(loadingProgress);
                if (loadingProgress == null)
                {
                    return child;
                }
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Text(
                        $"loading {loadingProgress.CumulativeBytesLoaded} / {loadingProgress.ExpectedTotalBytes}"));
            }));

        Assert.Equal(1, chunkEvents.Count);
        Assert.Null(chunkEvents[0]);
        Assert.False(tester.Binding.HasScheduledFrame);
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Assert.Equal(2, chunkEvents.Count);
        Finds.OneWidget(Find.Text("loading 10 / 100"));
        Finds.Nothing(Find.ByType<RawImage>());
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 30, expectedTotalBytes: 100));
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Assert.Equal(3, chunkEvents.Count);
        Finds.OneWidget(Find.Text("loading 30 / 100"));
        Finds.Nothing(Find.ByType<RawImage>());

        var info = new ImageInfo(image: _image10x10);
        streamCompleter.SetData(imageInfo: info);
        tester.Pump();

        Assert.Equal(4, chunkEvents.Count);
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.ByType<RawImage>());
    }

    [Fact(DisplayName = "Image doesn't rebuild on chunk events if loadingBuilder is null")]
    public void ImageDoesntRebuildOnChunkEventsIfLoadingBuilderIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Image(image: imageProvider, excludeFromSemantics: true));

        Assert.False(tester.Binding.HasScheduledFrame);
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.False(tester.Binding.HasScheduledFrame);
        var info = new ImageInfo(image: _image10x10);
        streamCompleter.SetData(imageInfo: info);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.False(tester.Binding.HasScheduledFrame);
        Finds.OneWidget(Find.ByType<RawImage>());
    }

    [Fact(DisplayName = "Image chains the results of frameBuilder and loadingBuilder")]
    public void ImageChainsTheResultsOfFrameBuilderAndLoadingBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Image(
            image: imageProvider,
            excludeFromSemantics: true,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) => new Padding(
                insets: EdgeInsets.All(1.0),
                child: child),
            loadingBuilder: (context, child, loadingProgress) => new Center(child: child)));

        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<Padding>());
        Finds.OneWidget(Find.ByType<RawImage>());
        Assert.IsAssignableFrom<RawImage>(tester.Widget<Padding>(Find.ByType<Padding>()).Child);
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        tester.Pump();
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<Padding>());
        Finds.OneWidget(Find.ByType<RawImage>());
        Assert.IsAssignableFrom<Padding>(tester.Widget<Center>(Find.ByType<Center>()).Child);
        Assert.IsAssignableFrom<RawImage>(tester.Widget<Padding>(Find.ByType<Padding>()).Child);
    }

    [Fact(DisplayName = "Image state handles loadingBuilder update from null to non-null")]
    public void ImageStateHandlesLoadingBuilderUpdateFromNullToNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Image(image: imageProvider));

        Finds.OneWidget(Find.ByType<RawImage>());
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.False(tester.Binding.HasScheduledFrame);
        State<Image> state = tester.State<State<Image>>(Find.ByType<Image>());

        tester.PumpWidget(new Image(
            image: imageProvider,
            loadingBuilder: (context, child, loadingProgress) => new Center(child: child)));

        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        Assert.Same(state, tester.State<State>(Find.ByType<Image>()));
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
    }

    [Fact(DisplayName = "Image state handles loadingBuilder update from non-null to null")]
    public void ImageStateHandlesLoadingBuilderUpdateFromNonNullToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Image(
            image: imageProvider,
            loadingBuilder: (context, child, loadingProgress) => new Center(child: child)));

        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        State<Image> state = tester.State<State<Image>>(Find.ByType<Image>());

        tester.PumpWidget(new Image(image: imageProvider));

        Finds.Nothing(Find.ByType<Center>());
        Finds.OneWidget(Find.ByType<RawImage>());
        Assert.Same(state, tester.State<State>(Find.ByType<Image>()));
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "Verify Image resets its ImageListeners")]
    public void VerifyImageResetsItsImageListeners()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        var imageStreamCompleter = new TestImageStreamCompleter();
        var imageProvider1 = new TestImageProvider(streamCompleter: imageStreamCompleter);
        tester.PumpWidget(new Container(key: key, child: new Image(image: imageProvider1)));
        // listener from resolveStreamForKey is always added.
        Assert.Equal(2, imageStreamCompleter.Listeners.Count);

        var imageProvider2 = new TestImageProvider();
        tester.PumpWidget(
            new Container(key: key, child: new Image(image: imageProvider2, excludeFromSemantics: true)),
            phase: EnginePhase.Layout);

        // only listener from resolveStreamForKey is left.
        Assert.Equal(1, imageStreamCompleter.Listeners.Count);
    }

    [Fact(DisplayName = "Image defers loading while fast scrolling")]
    public void ImageDefersLoadingWhileFastScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        const int gridCells = 1000;
        List<TestImageProvider> imageProviders = [];
        var controller = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Builder(
                controller: controller,
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 3),
                itemCount: gridCells,
                itemBuilder: (_, index) =>
                {
                    var provider = new TestImageProvider();
                    imageProviders.Add(provider);
                    return SizedBox.Square(
                        dimension: 250.0,
                        child: new Image(image: provider, semanticLabel: index.ToString()));
                })));

        bool LoadCalled(TestImageProvider provider) => provider.LoadCalled;
        bool LoadNotCalled(TestImageProvider provider) => !provider.LoadCalled;

        Finds.OneWidget(Find.BySemanticsLabel("5"));
        Assert.Equal(12, imageProviders.Count);
        Assert.True(imageProviders.All(LoadCalled));

        imageProviders.Clear();

        // Simulate a very fast fling.
        controller.AnimateTo(30000.0, duration: TimeSpan.FromSeconds(2), curve: Curves.Linear);
        tester.PumpAndSettle();
        // The last 15 images on screen have loaded because the scrolling settled there.
        // The rest have not loaded.
        Assert.Equal(309, imageProviders.Count);
        Assert.True(imageProviders.Skip(309 - 15).All(LoadCalled));
        Assert.True(imageProviders.Take(309 - 15).All(LoadNotCalled));
    }

    [Fact(DisplayName = "Same image provider in multiple parts of the tree, no cache room left")]
    public void SameImageProviderInMultiplePartsOfTheTreeNoCacheRoomLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        PaintingBinding.Instance.ImageCache.MaximumSize = 0;

        var provider1 = new TestImageProvider();
        var provider2 = new TestImageProvider();

        Assert.Equal(0, provider1.LoadCallCount);
        Assert.Equal(0, provider2.LoadCallCount);
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.LiveImageCount);

        tester.PumpWidget(new Column(
            children:
            [
                new Image(image: provider1),
                new Image(image: provider2),
                new Image(image: provider1),
                new Image(image: provider1),
                new Image(image: provider2),
            ]));

        Assert.Equal(2, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider1).Live);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider1).Pending);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider1).KeepAlive);
        Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).Live);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).Pending);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).KeepAlive);

        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(1, provider2.LoadCallCount);

        provider1.Complete(_image10x10.Clone());
        tester.Idle();

        provider2.Complete(_image10x10.Clone());
        tester.Idle();

        Assert.Equal(2, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.CurrentSize);

        tester.PumpWidget(new Image(image: provider2));
        tester.Idle();
        Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider1).Untracked);
        Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).Live);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).Pending);
        Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider2).KeepAlive);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);

        tester.PumpWidget(new SizedBox());
        tester.Idle();
        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(1, provider2.LoadCallCount);
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.LiveImageCount);
    }

    [Fact(DisplayName = "precacheImage does not hold weak ref for more than a frame")]
    public void PrecacheImageDoesNotHoldWeakRefForMoreThanAFrame()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        PaintingBinding.Instance.ImageCache.MaximumSize = 0;
        var provider = new TestImageProvider();
        Task precache = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            precache = ImageConfigurationUtils.PrecacheImage(provider, context);
            return new Container();
        }));
        provider.Complete(_image10x10);
        Await(precache);

        // Should have ended up with only a weak ref, not in cache because cache size is 0
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.False(PaintingBinding.Instance.ImageCache.ContainsKey(provider));

        ImageCacheStatus? providerLocation = Await(provider.ObtainCacheStatus(configuration: ImageConfiguration.Empty))!;

        Assert.NotNull(providerLocation);
        Assert.True(providerLocation!.Value.Live);
        Assert.False(providerLocation!.Value.KeepAlive);
        Assert.False(providerLocation!.Value.Pending);

        // Check that a second resolve of the same image is synchronous.
        Assert.NotNull(provider._lastResolvedConfiguration);
        ImageStream stream = provider.Resolve(provider._lastResolvedConfiguration);
        bool isSync = default;
        var listener = new ImageStreamListener((image, syncCall) =>
        {
            image.Dispose();
            isSync = syncCall;
        });

        // Still have live ref because frame has not pumped yet.
        tester.Pump();
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);

        SchedulerBinding.Instance.ScheduleFrame();
        tester.Pump();
        // Live ref should be gone - we didn't listen to the stream.
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.CurrentSize);

        stream.AddListener(listener);
        Assert.True(isSync);
        // because the stream still has the image.
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(0, PaintingBinding.Instance.ImageCache.CurrentSize);

        Assert.Equal(1, provider.LoadCallCount);
    }

    [Fact(DisplayName = "precacheImage allows time to take over weak reference")]
    public void PrecacheImageAllowsTimeToTakeOverWeakReference()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var provider = new TestImageProvider();
        Task precache = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            precache = ImageConfigurationUtils.PrecacheImage(provider, context);
            return new Container();
        }));
        provider.Complete(_image10x10);
        Await(precache);

        // Should have ended up in the cache and have a weak reference.
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        Assert.True(PaintingBinding.Instance.ImageCache.ContainsKey(provider));

        // Check that a second resolve of the same image is synchronous.
        Assert.NotNull(provider._lastResolvedConfiguration);
        ImageStream stream = provider.Resolve(provider._lastResolvedConfiguration);
        bool isSync = default;
        var listener = new ImageStreamListener((image, syncCall) => isSync = syncCall);

        // Should have ended up in the cache and still have a weak reference.
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        Assert.True(PaintingBinding.Instance.ImageCache.ContainsKey(provider));

        stream.AddListener(listener);
        Assert.True(isSync);

        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        Assert.True(PaintingBinding.Instance.ImageCache.ContainsKey(provider));

        SchedulerBinding.Instance.ScheduleFrame();
        tester.Pump();

        Assert.Equal(1, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        Assert.True(PaintingBinding.Instance.ImageCache.ContainsKey(provider));
        stream.RemoveListener(listener);

        Assert.Equal(0, PaintingBinding.Instance.ImageCache.LiveImageCount);
        Assert.Equal(1, PaintingBinding.Instance.ImageCache.CurrentSize);
        Assert.True(PaintingBinding.Instance.ImageCache.ContainsKey(provider));
        Assert.Equal(1, provider.LoadCallCount);
    }

    [Fact(DisplayName = "evict an image during precache")]
    public void EvictAnImageDuringPrecache()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        // This test checks that the live image tracking does not hold on to a
        // pending image that will never complete because it has been evicted from
        // the cache.
        // The scenario may arise in a test harness that is trying to load real
        // images using `tester.runAsync()`, and wants to make sure that widgets
        // under test have not also tried to resolve the image in a FakeAsync zone.
        // The image loaded in the FakeAsync zone will never complete, and the
        // runAsync call wants to make sure it gets a load attempt from the correct
        // zone.
        byte[] bytes = DartImageData.TransparentImage;
        var provider = new MemoryImage(bytes);

        tester.RunAsync(() =>
        {
            List<Task> futures = [];
            tester.PumpWidget(new Builder(builder: context =>
            {
                futures.Add(ImageConfigurationUtils.PrecacheImage(provider, context));
                PaintingBinding.Instance.ImageCache.Evict(provider);
                futures.Add(ImageConfigurationUtils.PrecacheImage(provider, context));
                return SizedBox.Expand();
            }));
            Await(Task.WhenAll(futures));
            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).KeepAlive);
            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Live);

            // Schedule a frame to get precacheImage to stop listening.
            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();
            Assert.True(PaintingBinding.Instance.ImageCache.StatusForKey(provider).KeepAlive);
            Assert.False(PaintingBinding.Instance.ImageCache.StatusForKey(provider).Live);

            PaintingBinding.Instance.ImageCache.Clear();
        });
    }

    [Fact(DisplayName = "errorBuilder - fails on key")]
    public void ErrorBuilderFailsOnKey()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var errorKey = new UniqueKey();
        Exception caughtException = null!;
        tester.PumpWidget(new Image(
            image: new FailingImageProvider(failOnObtainKey: true, throws: new Exception("threw"), image: _image10x10),
            errorBuilder: (context, error, stackTrace) =>
            {
                caughtException = error;
                return SizedBox.Expand(key: errorKey);
            }));

        tester.Pump();

        Finds.OneWidget(Find.ByKey(errorKey));
        Assert.Equal("threw", caughtException.Message);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "errorBuilder - fails on load")]
    public void ErrorBuilderFailsOnLoad()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var errorKey = new UniqueKey();
        Exception caughtException = null!;
        tester.PumpWidget(new Image(
            image: new FailingImageProvider(failOnLoad: true, throws: new Exception("threw"), image: _image10x10),
            errorBuilder: (context, error, stackTrace) =>
            {
                caughtException = error;
                return SizedBox.Expand(key: errorKey);
            }));

        tester.Pump();

        Finds.OneWidget(Find.ByKey(errorKey));
        Assert.Equal("threw", caughtException.Message);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "no errorBuilder - failure reported to FlutterError")]
    public void NoErrorBuilderFailureReportedToFlutterError()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(new Image(image: new FailingImageProvider(
            failOnLoad: true,
            throws: new Exception("threw"),
            image: _image10x10)));

        tester.Pump();

        Assert.Equal("threw", ((Exception)tester.TakeException()!).Message);
    }

    private static void TestRotatedImage(FrameworkDartTester tester, bool isAntiAlias)
    {
        Key key = new UniqueKey();
        tester.PumpWidget(new RepaintBoundary(
            key: key,
            child: Transform.Rotate(
                angle: PathMath.Pi / 180.0,
                child: Image.Memory(TestImageData.BlueRectPng, isAntiAlias: isAntiAlias))));

        // precacheImage is needed, or the image in the golden file will be empty.
        Finder allImages = Find.ByType<Image>();
        foreach (Element e in allImages.Evaluate())
        {
            tester.RunAsync(() =>
            {
                var image = (Image)e.Widget;
                Await(ImageConfigurationUtils.PrecacheImage(image.ImageProvider, e));
            });
        }
        tester.PumpAndSettle();

        _ = 0 /* golden 'rotated_image_${isAntiAlias ? 'aa' : 'noaa'}.png' */;
    }

    [Fact(DisplayName = "Rotated images")]
    public void RotatedImages()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        TestRotatedImage(tester, true);
        TestRotatedImage(tester, false);
    }

    [Fact(DisplayName = "Image opacity")]
    public void ImageOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Key key = new UniqueKey();
        tester.PumpWidget(new RepaintBoundary(
            key: key,
            child: new Row(
                mainAxisAlignment: MainAxisAlignment.SpaceAround,
                textDirection: TextDirection.Ltr,
                children:
                [
                    Image.Memory(TestImageData.BlueRectPng, opacity: new AlwaysStoppedAnimation<double>(0.25)),
                    Image.Memory(TestImageData.BlueRectPng, opacity: new AlwaysStoppedAnimation<double>(0.5)),
                    Image.Memory(TestImageData.BlueRectPng, opacity: new AlwaysStoppedAnimation<double>(0.75)),
                    Image.Memory(TestImageData.BlueRectPng, opacity: new AlwaysStoppedAnimation<double>(1.0)),
                ])));

        // precacheImage is needed, or the image in the golden file will be empty.
        Finder allImages = Find.ByType<Image>();
        foreach (Element e in allImages.Evaluate())
        {
            tester.RunAsync(() =>
            {
                var image = (Image)e.Widget;
                Await(ImageConfigurationUtils.PrecacheImage(image.ImageProvider, e));
            });
        }
        tester.PumpAndSettle();

        _ = 0 /* golden 'transparent_image.png' */;
    }

    [Fact(DisplayName = "Disposes image handle when disposed")]
    public void DisposesImageHandleWhenDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        RasterImage image = tester.RunAsync(() => CreateTestImage(cache: false))!;

        Assert.Equal(1, image.DebugGetOpenHandleStackTraces()!.Count);

        ImageProvider<object> provider = new TestImageProvider(streamCompleter: new OneFrameImageStreamCompleter(
            Task.FromResult<ImageInfo>(new ImageInfo(image: image, debugLabel: "_TestImage"))));

        // creating the provider should not have changed anything, and the provider
        // now owns the handle.
        Assert.Equal(1, image.DebugGetOpenHandleStackTraces()!.Count);

        tester.PumpWidget(new Image(image: provider));

        // Image widget + 1, render object + 1
        Assert.Equal(3, image.DebugGetOpenHandleStackTraces()!.Count);

        tester.PumpWidget(new SizedBox());

        // Image widget and render object go away
        Assert.Equal(1, image.DebugGetOpenHandleStackTraces()!.Count);

        Await(provider.Evict());

        tester.Binding.ScheduleFrame();
        tester.Pump();

        // Image cache listener go away and Image stream listeners go away.
        // Image is now at zero.
        Assert.Equal(0, image.DebugGetOpenHandleStackTraces()!.Count);
    }

    [Fact(DisplayName = "Keeps stream alive when ticker mode is disabled")]
    public void KeepsStreamAliveWhenTickerModeIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        PaintingBinding.Instance.ImageCache.MaximumSize = 0;
        RasterImage image = tester.RunAsync(() => CreateTestImage(cache: false))!;
        var provider = new TestImageProvider();
        provider.Complete(image);

        tester.PumpWidget(new TickerMode(enabled: true, child: new Image(image: provider)));
        Finds.OneWidget(Find.ByType<Image>());

        tester.PumpWidget(new TickerMode(enabled: false, child: new Image(image: provider)));
        Finds.OneWidget(Find.ByType<Image>());

        tester.PumpWidget(new TickerMode(enabled: true, child: new Image(image: provider)));
        Finds.OneWidget(Find.ByType<Image>());
    }

    [Fact(DisplayName = "Keeps stream alive when animations are disabled")]
    public void KeepsStreamAliveWhenAnimationsAreDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        PaintingBinding.Instance.ImageCache.MaximumSize = 0;
        RasterImage image = tester.RunAsync(() => CreateTestImage(cache: false))!;
        var provider = new TestImageProvider();
        provider.Complete(image);

        bool disableAnimations = false;
        StateSetter setState = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return new MediaQuery(
                data: new MediaQueryData(DisableAnimations: disableAnimations),
                child: new Image(image: provider));
        }));
        Finds.OneWidget(Find.ByType<Image>());

        setState(() => disableAnimations = true);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Image>());

        setState(() => disableAnimations = false);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Image>());
    }

    [Fact(DisplayName = "Load a good image after a bad image was loaded should not call errorBuilder")]
    public void LoadAGoodImageAfterABadImageWasLoadedShouldNotCallErrorBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var errorKey = new UniqueKey();
        RasterImage image = tester.RunAsync(() => CreateTestImage())!;
        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);

        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 50.0,
            child: new Image(
                image: imageProvider,
                excludeFromSemantics: true,
                errorBuilder: (context, error, stackTrace) => new Container(key: errorKey),
                frameBuilder: (context, child, frame, wasSynchronouslyLoaded) => new Padding(
                    insets: EdgeInsets.All(1.0),
                    child: child)))));

        // No error widget before loading a invalid image.
        Finds.Nothing(Find.ByKey(errorKey));

        // Loading good image succeed
        streamCompleter.SetData(chunkEvent: new ImageChunkEvent(cumulativeBytesLoaded: 10, expectedTotalBytes: 100));
        tester.Pump();
        Finds.OneWidget(Find.ByType<Padding>());

        // Loading bad image shows the error widget.
        streamCompleter.SetError(exception: new Exception("thrown"));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(errorKey));

        // Loading good image shows the image widget instead of the error widget.
        streamCompleter.SetData(imageInfo: new ImageInfo(image: image));
        tester.Pump();
        Finds.OneWidget(Find.ByType<Padding>());
        Assert.IsAssignableFrom<RawImage>(tester.Widget<Padding>(Find.ByType<Padding>()).Child);
        Finds.Nothing(Find.ByKey(errorKey));
    }

    [Fact(DisplayName = "Failed image loads in debug mode")]
    public void FailedImageLoadsInDebugMode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Key key = new UniqueKey();
        tester.PumpWidget(new Center(child: new RepaintBoundary(
            key: key,
            child: new Container(
                width: 150.0,
                height: 50.0,
                decoration: new BoxDecoration(Border: Border.All(width: 2.0, color: new Color(0xFF00FF99))),
                child: Image.Asset("missing-asset")))));
        _ = 0 /* golden 'image_test.missing.1.png' */;
        Assert.Equal(
            "Unable to load asset: \"missing-asset\".\n" + "The asset does not exist or has empty data.",
            tester.TakeException()!.ToString());
        tester.Pump();
        _ = 0 /* golden 'image_test.missing.2.png' */;
    }

    [DebugOnlyFact(DisplayName = "Image.file throws a non-implemented error on web")]
    public void ImageFileThrowsANonImplementedErrorOnWeb()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        const string expectedError = "Image.file is not supported on Flutter Web. "
            + "Consider using either Image.asset or Image.network instead.";
        _ = Image.File("/home/flutter/dash.png");
    }

    [Fact(DisplayName = "Animated GIFs do not require layout for subsequent frames")]
    public void AnimatedGIFsDoNotRequireLayoutForSubsequentFrames()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        Codec codec = tester.RunAsync(() => ImageDecoding.InstantiateImageCodec(KAnimatedGif))!;

        RasterImage NextFrame()
        {
            FrameInfo frameInfo = tester.RunAsync(codec.GetNextFrame)!;
            return frameInfo.Image;
        }

        var streamCompleter = new TestImageStreamCompleter();
        var imageProvider = new TestImageProvider(streamCompleter: streamCompleter);
        int? lastFrame = null;

        tester.PumpWidget(new Center(child: new Image(
            image: imageProvider,
            frameBuilder: (context, child, frame, wasSynchronouslyLoaded) =>
            {
                lastFrame = frame;
                return child;
            })));

        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Image>()));

        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(0, lastFrame);
        Assert.False(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsLayout);
        Assert.False(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsPaint);
        Assert.Equal(new Size(1.0, 1.0), tester.GetSize(Find.ByType<Image>()));

        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        // We only complete the build phase and expect that it does not mark the
        // RenderImage for layout because the new frame has the same dimensions as
        // the old one. We only need to repaint.
        tester.Pump(null, EnginePhase.Build);
        Assert.Equal(1, lastFrame);
        Assert.False(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsLayout);
        Assert.True(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsPaint);
        Assert.Equal(new Size(1.0, 1.0), tester.GetSize(Find.ByType<Image>()));

        streamCompleter.SetData(imageInfo: new ImageInfo(image: NextFrame()));
        tester.Pump();
        Assert.Equal(2, lastFrame);
        Assert.False(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsLayout);
        Assert.False(tester.AllRenderObjects.OfType<RenderImage>().Single().DebugNeedsPaint);
        Assert.Equal(new Size(1.0, 1.0), tester.GetSize(Find.ByType<Image>()));

        codec.Dispose();
    }

    [DebugOnlyFact(DisplayName = "errorBuilder prevents FlutterError report even if widget is disposed")]
    public void ErrorBuilderPreventsFlutterErrorReportEvenIfWidgetIsDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        // This test verifies that if an errorBuilder is provided, FlutterError.reportError
        // is NOT called, even if the Image widget is removed from the tree before the
        // image load fails. Regression test for https://github.com/flutter/flutter/issues/97077.
        // 1. Setup: Capture FlutterError reports
        List<FlutterErrorDetails> reportedErrors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = reportedErrors.Add;
        AddTearDown(() => FlutterError.OnError = oldHandler);
        // Ensure handler is restored
        var provider = new TestImageProvider();
        var testException = new Exception("Network failed");

        Widget BuildImage()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Image(image: provider, errorBuilder: (_, _, _) => new SizedBox(width: 10.0, height: 10.0)));
        }

        // 2. Pump the widget with the Image.
        tester.PumpWidget(BuildImage());
        Finds.OneWidget(Find.ByType<Image>());
        Assert.Empty(reportedErrors);
        // No errors yet
        // 3. Remove the Image widget from the tree.
        tester.PumpWidget(SizedBox.Shrink());
        Finds.Nothing(Find.ByType<Image>());

        // 4. Now, make the image provider fail *after* the widget state is disposed.
        provider.Fail(testException);

        // 5. Allow asynchronous error propagation to complete robustly.
        tester.PumpAndSettle();
        // Restore the handler now in case `expect`s in step 6 fail.
        FlutterError.OnError = oldHandler;

        // 6. CRITICAL ASSERTION: Verify that no FlutterError was reported via the onError handler
        Assert.Empty(reportedErrors);
        // Also check takeException as a standard backup.
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "errorBuilder prevents FlutterError report even if errorBuilder is later removed")]
    public void ErrorBuilderPreventsFlutterErrorReportEvenIfErrorBuilderIsLaterRemoved()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        // Originally verified that errors were reported when errorBuilder was removed
        // before the widget is disposed. With the reportErrors fix for
        // https://github.com/flutter/flutter/issues/81931, the completer remembers
        // that an error handler was once present, so errors are no longer reported.
        // 1. Setup: Capture FlutterError reports
        List<FlutterErrorDetails> reportedErrors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = reportedErrors.Add;
        AddTearDown(() => FlutterError.OnError = oldHandler);
        // Ensure handler is restored
        var provider = new TestImageProvider();
        var testException = new Exception("Network failed");

        // Function to build the widget with the Image
        Widget BuildImage(bool hasErrorBuilder)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Image(
                    image: provider,
                    errorBuilder: hasErrorBuilder ? (_, _, _) => new SizedBox(width: 10.0, height: 10.0) : null));
        }

        // 2. Pump the widget with an errorBuilder
        tester.PumpWidget(BuildImage(hasErrorBuilder: true));
        Finds.OneWidget(Find.ByType<Image>());
        Assert.Empty(reportedErrors);
        // No errors yet
        // 3. Update the widget with no errorBuilder
        tester.PumpWidget(BuildImage(hasErrorBuilder: false));
        Finds.OneWidget(Find.ByType<Image>());
        Assert.Empty(reportedErrors);
        // No errors yet
        // 4. Remove the Image widget from the tree.
        tester.PumpWidget(SizedBox.Shrink());
        Finds.Nothing(Find.ByType<Image>());

        // 5. Now, make the image provider fail *after* the widget state is disposed.
        provider.Fail(testException);

        // 5. Allow asynchronous error propagation to complete robustly.
        tester.PumpAndSettle();
        // Restore the handler now in case `expect`s in step 6 fail.
        FlutterError.OnError = oldHandler;

        // 6. Verify error reporting behavior.
        Assert.Empty(reportedErrors);
        // Also check takeException as a standard backup.
        Assert.Null(tester.TakeException());
    }

    private sealed class ConfigurationAwareKey
    {
        public ImageProvider<object> Provider { get; }

        public ImageConfiguration Configuration { get; }

        public ConfigurationAwareKey(ImageProvider<object> provider, ImageConfiguration configuration)
        {
            Provider = provider;
            Configuration = configuration;
        }

        public override bool Equals(object? other)
        {
            if (other?.GetType() != GetType())
            {
                return false;
            }
            return other is ConfigurationAwareKey key
                && key.Provider == Provider
                && key.Configuration == Configuration;
        }

        public override int GetHashCode() => HashCode.Combine(Provider, Configuration);
    }

    private sealed class ConfigurationKeyedTestImageProvider : TestImageProvider
    {
        public override ValueTask<object> ObtainKey(ImageConfiguration configuration)
        {
            return new ValueTask<object>(new ConfigurationAwareKey(this, configuration));
        }
    }

    private class TestImageProvider : ImageProvider<object>
    {
        private readonly TaskCompletionSource<ImageInfo> _completer = new TaskCompletionSource<ImageInfo>();

        internal ImageStreamCompleter _streamCompleter = null!;

        internal ImageConfiguration _lastResolvedConfiguration = null!;

        private int _loadCallCount = 0;

        public TestImageProvider(ImageStreamCompleter? streamCompleter = null)
        {
            _streamCompleter = streamCompleter ?? new OneFrameImageStreamCompleter(_completer.Task);
        }

        public bool LoadCalled => _loadCallCount > 0;

        public int LoadCallCount => _loadCallCount;

        public override ValueTask<object> ObtainKey(ImageConfiguration configuration)
        {
            return new ValueTask<object>(this);
        }

        protected override void ResolveStreamForKey(
            ImageConfiguration configuration,
            ImageStream stream,
            object key,
            ImageErrorListener handleError)
        {
            _lastResolvedConfiguration = configuration;
            base.ResolveStreamForKey(configuration, stream, key, handleError);
        }

        protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode)
        {
            _loadCallCount += 1;
            return _streamCompleter;
        }

        public void InvokeResolveStreamForKey(
            ImageConfiguration configuration,
            ImageStream stream,
            object key,
            ImageErrorListener handleError) => ResolveStreamForKey(configuration, stream, key, handleError);

        public ImageStreamCompleter InvokeLoadImage(object key, ImageDecoderCallback decode) => LoadImage(key, decode);

        public void Complete(RasterImage image)
        {
            _completer.SetResult(new ImageInfo(image: image));
        }

        public void Fail(Exception exception)
        {
            _completer.SetException(exception);
        }

        public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}()";
    }

    private sealed class TestImageStreamCompleter : ImageStreamCompleter
    {
        private ImageInfo? _currentImage;

        public HashSet<ImageStreamListener> Listeners { get; } = [];

        public TestImageStreamCompleter(ImageInfo? currentImage = null)
        {
            _currentImage = currentImage;
        }

        public override void AddListener(ImageStreamListener listener)
        {
            Listeners.Add(listener);
            if (_currentImage != null)
            {
                listener.OnImage(_currentImage!.Clone(), true);
            }
        }

        public override void RemoveListener(ImageStreamListener listener)
        {
            Listeners.Remove(listener);
        }

        public void SetData(ImageInfo? imageInfo = null, ImageChunkEvent? chunkEvent = null)
        {
            if (imageInfo != null)
            {
                _currentImage?.Dispose();
                _currentImage = imageInfo;
            }
            List<ImageStreamListener> localListeners = Listeners.ToList();
            foreach (var listener in localListeners)
            {
                if (imageInfo != null)
                {
                    listener.OnImage(imageInfo.Clone(), false);
                }
                if (chunkEvent != null && listener.OnChunk != null)
                {
                    listener.OnChunk!(chunkEvent);
                }
            }
        }

        public void SetError(Exception exception, StackTrace? stackTrace = null)
        {
            List<ImageStreamListener> localListeners = Listeners.ToList();
            foreach (var listener in localListeners)
            {
                listener.OnError?.Invoke(exception, stackTrace);
            }
        }

        public void Dispose()
        {
            List<ImageStreamListener> listenersCopy = Listeners.ToList();
            listenersCopy.ForEach(RemoveListener);
        }
    }

    private sealed class DebouncingImageProvider : ImageProvider<object>
    {
        public HashSet<object> SeenKeys { get; }

        public TestImageProvider ImageProvider { get; }

        public DebouncingImageProvider(TestImageProvider imageProvider, HashSet<object> seenKeys)
        {
            ImageProvider = imageProvider;
            SeenKeys = seenKeys;
        }

        protected override void ResolveStreamForKey(
            ImageConfiguration configuration,
            ImageStream stream,
            object key,
            ImageErrorListener handleError)
        {
            if (SeenKeys.Add(key))
            {
                ImageProvider.InvokeResolveStreamForKey(configuration, stream, key, handleError);
            }
        }

        public override ValueTask<object> ObtainKey(ImageConfiguration configuration) => ImageProvider.ObtainKey(
            configuration);

        protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode) =>
            ImageProvider.InvokeLoadImage(key, decode);
    }

    private sealed class FailingImageProvider : ImageProvider<int>
    {
        public bool FailOnObtainKey { get; }

        public bool FailOnLoad { get; }

        public Exception Throws { get; }

        public RasterImage Image { get; }

        public FailingImageProvider(
            Exception throws,
            RasterImage image,
            bool failOnObtainKey = false,
            bool failOnLoad = false)
        {
            FailOnObtainKey = failOnObtainKey;
            FailOnLoad = failOnLoad;
            Throws = throws;
            Image = image;
        }

        public override ValueTask<int> ObtainKey(ImageConfiguration configuration)
        {
            if (FailOnObtainKey)
            {
                throw Throws;
            }
            return new ValueTask<int>(GetHashCode());
        }

        protected override ImageStreamCompleter LoadImage(int key, ImageDecoderCallback decode)
        {
            if (FailOnLoad)
            {
                throw Throws;
            }
            return new OneFrameImageStreamCompleter(
                Task.FromResult<ImageInfo>(new ImageInfo(image: Image, scale: 0.0)));
        }
    }

    public enum DisableMethod
    {
        TickerMode,
        MediaQuery,
    }
}
