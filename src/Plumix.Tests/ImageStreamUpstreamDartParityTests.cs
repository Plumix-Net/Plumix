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

// Dart parity source: flutter/packages/flutter/test/painting/image_stream_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImageStreamUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "re-adding a listener while a frame callback is pending does not crash")]
    public void ReAddingAListenerWhileAFrameCallbackIsPendingDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var mockCodec = new MockCodec { FrameCountValue = 2, RepetitionCountValue = -1 };
        var codecCompleter = new TaskCompletionSource<Codec>();
        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);
        List<ImageInfo> emittedImages = [];
        var listener = new ImageStreamListener((image, synchronousCall) => emittedImages.Add(image));
        imageStream.AddListener(listener);
        // Mirrors ImageCache keeping the completer alive with zero listeners.
        ImageStreamCompleterHandle handle = imageStream.KeepAlive();

        codecCompleter.SetResult(mockCodec);
        tester.Idle();

        // Decoding the first frame schedules a frame callback.
        mockCodec.CompleteNextFrame(new FrameInfo(TimeSpan.FromMilliseconds(200), _image20x10));
        tester.Idle();
        Assert.Equal(1, mockCodec.NumFramesAsked);

        // Before it runs, drop to zero listeners and add one again: decoding restarts, the frame is discarded.
        imageStream.RemoveListener(listener);
        imageStream.AddListener(listener);
        Assert.Equal(2, mockCodec.NumFramesAsked);

        tester.Pump();
        Assert.Null(tester.TakeException());
        Assert.Empty(emittedImages);

        mockCodec.CompleteNextFrame(new FrameInfo(TimeSpan.FromMilliseconds(200), _image200x100));
        tester.Idle();
        tester.Pump();
        Assert.Equal(200, Assert.Single(emittedImages).Image.Width);

        handle.Dispose();
        imageStream.RemoveListener(listener);
        emittedImages[0].Dispose();
        PaintingBinding.Instance.ImageCache.Clear();
    }

    private RasterImage _image20x10 = null!;

    private RasterImage _image200x100 = null!;

    private void SetUp()
    {
        _image20x10 = CreateTestImage(width: 20, height: 10);
        _image200x100 = CreateTestImage(width: 200, height: 100);
    }

    [Fact(DisplayName = "Codec future fails")]
    public void CodecFutureFails()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var completer = new TaskCompletionSource<Codec>();
        new MultiFrameImageStreamCompleter(codec: completer.Task, scale: 1.0);
        completer.SetException(new DartStreamError("failure message", null));
        tester.Idle();
        Assert.Equal("failure message", tester.TakeException()?.ToString());
    }

    [Fact(DisplayName = "Decoding does not crash when disposed")]
    public void DecodingDoesNotCrashWhenDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var completer = new TaskCompletionSource<Codec>();
        var mockCodec = new MockCodec();
        mockCodec.FrameCountValue = 1;
        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: completer.Task, scale: 1.0);

        completer.SetResult(mockCodec);
        tester.Idle();
        Assert.Equal(0, mockCodec.NumFramesAsked);

        void Listener(ImageInfo image, bool synchronousCall)
        {
        }

        var streamListener = new ImageStreamListener(Listener);
        imageStream.AddListener(streamListener);
        tester.Idle();
        Assert.Equal(1, mockCodec.NumFramesAsked);

        FrameInfo frame = new FrameInfo(TimeSpan.FromMilliseconds(200), _image20x10);
        mockCodec.CompleteNextFrame(frame);
        Assert.False(mockCodec.Disposed);
        imageStream.RemoveListener(streamListener);
        Assert.True(mockCodec.Disposed);
        tester.Idle();
    }

    [Fact(DisplayName = "Chunk events of base ImageStreamCompleter are delivered")]
    public void ChunkEventsOfBaseImageStreamCompleterAreDelivered()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        List<ImageChunkEvent> chunkEvents = [];
        var streamController = new StreamController<ImageChunkEvent>();
        ImageStreamCompleter imageStream = new FakeEventReportingImageStreamCompleter(
            chunkEvents: streamController.Stream);

        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => { },
            OnChunk: @event => chunkEvents.Add(@event)));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 1, expectedTotalBytes: 3));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 2, expectedTotalBytes: 3));
        tester.Idle();

        Assert.Equal(2, chunkEvents.Count);
        Assert.Equal(1, chunkEvents[0].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[0].ExpectedTotalBytes);
        Assert.Equal(2, chunkEvents[1].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[1].ExpectedTotalBytes);
    }

    [Fact(DisplayName = "Chunk events of base ImageStreamCompleter are not buffered before listener registration")]
    public void ChunkEventsOfBaseImageStreamCompleterAreNotBufferedBeforeListenerRegistration()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        List<ImageChunkEvent> chunkEvents = [];
        var streamController = new StreamController<ImageChunkEvent>();
        ImageStreamCompleter imageStream = new FakeEventReportingImageStreamCompleter(
            chunkEvents: streamController.Stream);

        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 1, expectedTotalBytes: 3));
        tester.Idle();
        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => { },
            OnChunk: @event => chunkEvents.Add(@event)));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 2, expectedTotalBytes: 3));
        tester.Idle();

        Assert.Equal(1, chunkEvents.Count);
        Assert.Equal(2, chunkEvents[0].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[0].ExpectedTotalBytes);
    }

    [Fact(DisplayName = "Chunk events of MultiFrameImageStreamCompleter are delivered")]
    public void ChunkEventsOfMultiFrameImageStreamCompleterAreDelivered()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        List<ImageChunkEvent> chunkEvents = [];
        var completer = new TaskCompletionSource<Codec>();
        var streamController = new StreamController<ImageChunkEvent>();
        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(
            codec: completer.Task,
            chunkEvents: streamController.Stream,
            scale: 1.0);

        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => { },
            OnChunk: @event => chunkEvents.Add(@event)));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 1, expectedTotalBytes: 3));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 2, expectedTotalBytes: 3));
        tester.Idle();

        Assert.Equal(2, chunkEvents.Count);
        Assert.Equal(1, chunkEvents[0].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[0].ExpectedTotalBytes);
        Assert.Equal(2, chunkEvents[1].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[1].ExpectedTotalBytes);
    }

    [Fact(DisplayName = "Chunk events of MultiFrameImageStreamCompleter are not buffered before listener registration")]
    public void ChunkEventsOfMultiFrameImageStreamCompleterAreNotBufferedBeforeListenerRegistrat()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        List<ImageChunkEvent> chunkEvents = [];
        var completer = new TaskCompletionSource<Codec>();
        var streamController = new StreamController<ImageChunkEvent>();
        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(
            codec: completer.Task,
            chunkEvents: streamController.Stream,
            scale: 1.0);

        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 1, expectedTotalBytes: 3));
        tester.Idle();
        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => { },
            OnChunk: @event => chunkEvents.Add(@event)));
        streamController.Add(new ImageChunkEvent(cumulativeBytesLoaded: 2, expectedTotalBytes: 3));
        tester.Idle();

        Assert.Equal(1, chunkEvents.Count);
        Assert.Equal(2, chunkEvents[0].CumulativeBytesLoaded);
        Assert.Equal(3, chunkEvents[0].ExpectedTotalBytes);
    }

    [Fact(DisplayName = "getNextFrame future fails")]
    public void GetNextFrameFutureFails()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var mockCodec = new MockCodec();
        mockCodec.FrameCountValue = 1;
        var codecCompleter = new TaskCompletionSource<Codec>();

        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);

        void Listener(ImageInfo image, bool synchronousCall)
        {
        }

        imageStream.AddListener(new ImageStreamListener(Listener));
        codecCompleter.SetResult(mockCodec);
        // MultiFrameImageStreamCompleter only sets an error handler for the next
        // frame future after the codec future has completed.
        // Idling here lets the MultiFrameImageStreamCompleter advance and set the
        // error handler for the nextFrame future.
        tester.Idle();

        mockCodec.FailNextFrame("frame completion error");
        tester.Idle();

        Assert.Equal("frame completion error", tester.TakeException()?.ToString());
        Assert.False(mockCodec.Disposed);
    }

    [Fact(DisplayName = "ImageStream emits frames (animated images)")]
    public void ImageStreamEmitsFramesAnimatedImages()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var mockCodec = new MockCodec();
        mockCodec.FrameCountValue = 2;
        mockCodec.RepetitionCountValue = -1;
        var codecCompleter = new TaskCompletionSource<Codec>();

        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);

        List<ImageInfo> emittedImages = [];
        var listener = new ImageStreamListener((image, synchronousCall) =>
        {
            emittedImages.Add(image);
        });
        imageStream.AddListener(listener);

        codecCompleter.SetResult(mockCodec);
        tester.Idle();

        FrameInfo frame1 = new FrameInfo(TimeSpan.FromMilliseconds(200), _image20x10);
        mockCodec.CompleteNextFrame(frame1);
        tester.Idle();
        // We are waiting for the next animation tick, so at this point no frames
        // should have been emitted.
        Assert.Equal(0, emittedImages.Count);

        tester.Pump();
        Assert.True(emittedImages.Single().Image.IsCloneOf(frame1.Image));

        FrameInfo frame2 = new FrameInfo(TimeSpan.FromMilliseconds(400), _image200x100);
        mockCodec.CompleteNextFrame(frame2);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        // The duration for the current frame was 200ms, so we don't emit the next
        // frame yet even though it is ready.
        Assert.Equal(1, emittedImages.Count);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(emittedImages[0].Image.IsCloneOf(frame1.Image));
        Assert.True(emittedImages[1].Image.IsCloneOf(frame2.Image));

        // Let the pending timer for the next frame to complete so we can cleanly
        // quit the test without pending timers.
        tester.Pump(TimeSpan.FromMilliseconds(400));

        Assert.False(mockCodec.Disposed);
        imageStream.RemoveListener(listener);
        Assert.True(mockCodec.Disposed);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "animation wraps back")]
    public void AnimationWrapsBack()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var mockCodec = new MockCodec();
        mockCodec.FrameCountValue = 2;
        mockCodec.RepetitionCountValue = -1;
        var codecCompleter = new TaskCompletionSource<Codec>();

        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);

        List<ImageInfo> emittedImages = [];
        var listener = new ImageStreamListener((image, synchronousCall) =>
        {
            emittedImages.Add(image);
        });
        imageStream.AddListener(listener);

        codecCompleter.SetResult(mockCodec);
        tester.Idle();

        var frame1 = new FrameInfo(TimeSpan.FromMilliseconds(200), _image20x10);
        var frame2 = new FrameInfo(TimeSpan.FromMilliseconds(400), _image200x100);

        mockCodec.CompleteNextFrame(frame1 with { Image = frame1.Image.Clone() });
        tester.Idle();
        // let nextFrameFuture complete
        tester.Pump();
        // first animation frame shows on first app frame.
        mockCodec.CompleteNextFrame(frame2 with { Image = frame2.Image.Clone() });
        tester.Idle();
        // let nextFrameFuture complete
        tester.Pump(TimeSpan.FromMilliseconds(200));
        // emit 2nd frame.
        mockCodec.CompleteNextFrame(frame1 with { Image = frame1.Image.Clone() });
        tester.Idle();
        // let nextFrameFuture complete
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // emit 3rd frame
        Assert.True(emittedImages[0].Image.IsCloneOf(frame1.Image));
        Assert.True(emittedImages[1].Image.IsCloneOf(frame2.Image));
        Assert.True(emittedImages[2].Image.IsCloneOf(frame1.Image));

        // Let the pending timer for the next frame to complete so we can cleanly
        // quit the test without pending timers.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        Assert.False(mockCodec.Disposed);
        imageStream.RemoveListener(listener);
        Assert.True(mockCodec.Disposed);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "frames are only decoded when there are listeners")]
    public void FramesAreOnlyDecodedWhenThereAreListeners()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var mockCodec = new MockCodec();
        mockCodec.FrameCountValue = 2;
        mockCodec.RepetitionCountValue = -1;
        var codecCompleter = new TaskCompletionSource<Codec>();

        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);

        var listener = new ImageStreamListener((image, synchronousCall) =>
        {
        });
        imageStream.AddListener(listener);
        ImageStreamCompleterHandle handle = imageStream.KeepAlive();

        codecCompleter.SetResult(mockCodec);
        tester.Idle();

        FrameInfo frame1 = new FrameInfo(TimeSpan.FromMilliseconds(200), _image20x10);
        FrameInfo frame2 = new FrameInfo(TimeSpan.FromMilliseconds(400), _image200x100);

        mockCodec.CompleteNextFrame(frame1);
        tester.Idle();
        // let nextFrameFuture complete
        tester.Pump();
        // first animation frame shows on first app frame.
        mockCodec.CompleteNextFrame(frame2);
        imageStream.RemoveListener(listener);
        tester.Idle();
        // let nextFrameFuture complete
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // emit 2nd frame.
        // Decoding of the 3rd frame should not start as there are no registered
        // listeners to the stream
        Assert.Equal(2, mockCodec.NumFramesAsked);

        imageStream.AddListener(listener);
        tester.Idle();
        // let nextFrameFuture complete
        Assert.Equal(3, mockCodec.NumFramesAsked);

        handle.Dispose();
        Assert.False(mockCodec.Disposed);
        imageStream.RemoveListener(listener);
        Assert.True(mockCodec.Disposed);
        PaintingBinding.Instance.ImageCache.Clear();
    }

    [Fact(DisplayName = "ImageStreamListener hashCode and equals")]
    public void ImageStreamListenerHashCodeAndEquals()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        void HandleImage(ImageInfo image, bool synchronousCall)
        {
        }
        void HandleImageDifferently(ImageInfo image, bool synchronousCall)
        {
        }
        void HandleError(Exception error, System.Diagnostics.StackTrace? stackTrace)
        {
        }
        void HandleChunk(ImageChunkEvent @event)
        {
        }

        void Compare(
            ImageListener onImage1,
            ImageListener onImage2,
            ImageChunkListener? onChunk1 = null,
            ImageChunkListener? onChunk2 = null,
            ImageErrorListener? onError1 = null,
            ImageErrorListener? onError2 = null,
            bool areEqual = true)
        {
            var l1 = new ImageStreamListener(onImage1, OnChunk: onChunk1, OnError: onError1);
            var l2 = new ImageStreamListener(onImage2, OnChunk: onChunk2, OnError: onError2);
            Assert.Equal(areEqual, Equals(l1, l2));
            Assert.Equal(areEqual, l1.GetHashCode() == l2.GetHashCode());
        }

        Compare(onImage1: HandleImage, onImage2: HandleImage);
        Compare(onImage1: HandleImage, onImage2: HandleImageDifferently, areEqual: false);
        Compare(onImage1: HandleImage, onChunk1: HandleChunk, onImage2: HandleImage, onChunk2: HandleChunk);
        Compare(
            onImage1: HandleImage,
            onChunk1: HandleChunk,
            onError1: HandleError,
            onImage2: HandleImage,
            onChunk2: HandleChunk,
            onError2: HandleError);
        Compare(onImage1: HandleImage, onChunk1: HandleChunk, onImage2: HandleImage, areEqual: false);
        Compare(
            onImage1: HandleImage,
            onChunk1: HandleChunk,
            onError1: HandleError,
            onImage2: HandleImage,
            areEqual: false);
        Compare(
            onImage1: HandleImage,
            onChunk1: HandleChunk,
            onError1: HandleError,
            onImage2: HandleImage,
            onChunk2: HandleChunk,
            areEqual: false);
        Compare(
            onImage1: HandleImage,
            onChunk1: HandleChunk,
            onError1: HandleError,
            onImage2: HandleImage,
            onError2: HandleError,
            areEqual: false);
    }

    [Fact(DisplayName = "MultiFrameImageStreamCompleter - one frame image should only be decoded once")]
    public void MultiFrameImageStreamCompleterOneFrameImageShouldOnlyBeDecodedOnce()
    {
        SetUp();
        FakeCodec oneFrameCodec = FakeCodec.FromData(KTransparentImage);
        var codecCompleter = new TaskCompletionSource<Codec>();
        var decodeCompleter = new TaskCompletionSource<object?>();
        ImageStreamCompleter imageStream = new MultiFrameImageStreamCompleter(codec: codecCompleter.Task, scale: 1.0);
        var imageListener = new ImageStreamListener((info, syncCall) => decodeCompleter.SetResult(null));

        imageStream.KeepAlive();
        // do not dispose
        imageStream.AddListener(imageListener);
        codecCompleter.SetResult(oneFrameCodec);
        Await(decodeCompleter.Task);

        imageStream.RemoveListener(imageListener);
        Assert.Equal(1, oneFrameCodec.NumFramesAsked);

        // Adding a new listener for decoded imageSteam, the one frame image should
        // not be decoded again.
        imageStream.AddListener(new ImageStreamListener((info, syncCall) => { }));
        Assert.Equal(1, oneFrameCodec.NumFramesAsked);
    }

    [Fact(DisplayName = "Multi-frame complete unsubscribes to chunk events when disposed")]
    public void MultiFrameCompleteUnsubscribesToChunkEventsWhenDisposed()
    {
        SetUp();
        FakeCodec codec = FakeCodec.FromData(KTransparentImage);
        var chunkStream = new StreamController<ImageChunkEvent>();

        var completer = new MultiFrameImageStreamCompleter(
            codec: Task.FromResult<Codec>(codec),
            scale: 1.0,
            chunkEvents: chunkStream.Stream);

        Assert.True(chunkStream.HasListener);

        chunkStream.Add(new ImageChunkEvent(cumulativeBytesLoaded: 1, expectedTotalBytes: 3));

        var listener = new ImageStreamListener((info, syncCall) => { });
        // Cause the completer to dispose.
        completer.AddListener(listener);
        completer.RemoveListener(listener);

        Assert.False(chunkStream.HasListener);

        // The above expectation should cover this, but the point of this test is to
        // make sure the completer does not assert that it's disposed and still
        // receiving chunk events. Streams from the network can keep sending data
        // even after evicting an image from the cache, for example.
        chunkStream.Add(new ImageChunkEvent(cumulativeBytesLoaded: 2, expectedTotalBytes: 3));
    }

    [Fact(DisplayName = "ImageStream, setCompleter before addListener - synchronousCall should be true")]
    public void ImageStreamSetCompleterBeforeAddListenerSynchronousCallShouldBeTrue()
    {
        SetUp();
        RasterImage image = CreateTestImage(width: 100, height: 100);
        var imageStreamCompleter = new OneFrameImageStreamCompleter(
            Task.FromResult<ImageInfo>(new TestImageInfo(1, image: image)));
        EventLoop.FlushMicrotasks();

        var imageStream = new ImageStream();
        imageStream.SetCompleter(imageStreamCompleter);

        bool? synchronouslyCalled = null;
        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => synchronouslyCalled = synchronousCall));

        Assert.True(synchronouslyCalled);
    }

    [Fact(DisplayName = "ImageStream, setCompleter after addListener - synchronousCall should be false")]
    public void ImageStreamSetCompleterAfterAddListenerSynchronousCallShouldBeFalse()
    {
        SetUp();
        RasterImage image = CreateTestImage(width: 100, height: 100);
        var imageStreamCompleter = new OneFrameImageStreamCompleter(
            Task.FromResult<ImageInfo>(new TestImageInfo(1, image: image)));
        EventLoop.FlushMicrotasks();

        var imageStream = new ImageStream();

        bool? synchronouslyCalled = null;
        imageStream.AddListener(new ImageStreamListener(
            (image, synchronousCall) => synchronouslyCalled = synchronousCall));

        imageStream.SetCompleter(imageStreamCompleter);

        Assert.False(synchronouslyCalled);
    }

    [DebugOnlyFact(DisplayName = "ImageStreamCompleterHandle dispatches memory events")]
    public void ImageStreamCompleterHandleDispatchesMemoryEvents()
    {
        SetUp();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<ImageStreamCompleterHandle>(() =>
            {
                var streamController = new StreamController<ImageChunkEvent>();
                ImageStreamCompleterHandle imageStreamCompleterHandle = new FakeEventReportingImageStreamCompleter(
                    chunkEvents: streamController.Stream).KeepAlive();
                imageStreamCompleterHandle.Dispose();
            }));
    }

    [Fact(DisplayName = "ImageInfo.isCloneOf returns false when scales differ")]
    public void ImageInfoIsCloneOfReturnsFalseWhenScalesDiffer()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        RasterImage image = _image20x10.Clone();

        var imageInfo1 = new ImageInfo(image: image.Clone());
        var imageInfo2 = new ImageInfo(image: image.Clone(), scale: 2.0);

        // These should NOT be considered clones because their scales differ
        Assert.False(imageInfo1.IsCloneOf(imageInfo2));
    }

    [Fact(DisplayName = "ImageInfo.isCloneOf returns true when all properties match")]
    public void ImageInfoIsCloneOfReturnsTrueWhenAllPropertiesMatch()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        RasterImage image = _image20x10.Clone();

        var imageInfo1 = new ImageInfo(image: image.Clone(), scale: 2.0);
        var imageInfo2 = new ImageInfo(image: image.Clone(), scale: 2.0);

        // These should be considered clones because all properties match
        Assert.True(imageInfo1.IsCloneOf(imageInfo2));
    }

    private sealed class MockCodec : Codec
    {
        public int FrameCountValue { get; set; }

        public override int FrameCount => FrameCountValue;

        public int RepetitionCountValue { get; set; }

        public override int RepetitionCount => RepetitionCountValue;

        public int NumFramesAsked { get; set; } = 0;

        public bool Disposed { get; set; } = false;

        private TaskCompletionSource<FrameInfo> _nextFrameCompleter = new TaskCompletionSource<FrameInfo>();

        public override Task<FrameInfo> GetNextFrame()
        {
            if (Disposed)
            {
                throw new InvalidOperationException("Codec is disposed");
            }

            NumFramesAsked += 1;
            return _nextFrameCompleter.Task;
        }

        public void CompleteNextFrame(FrameInfo frameInfo)
        {
            _nextFrameCompleter.SetResult(frameInfo);
            _nextFrameCompleter = new TaskCompletionSource<FrameInfo>();
        }

        public void FailNextFrame(string err)
        {
            _nextFrameCompleter.SetException(new DartStreamError(err, null));
        }

        public override void Dispose()
        {
            if (Disposed)
            {
                throw new InvalidOperationException("Codec is already disposed");
            }

            Disposed = true;
        }
    }

    private sealed class FakeEventReportingImageStreamCompleter : ImageStreamCompleter
    {
        public FakeEventReportingImageStreamCompleter(IObservable<ImageChunkEvent>? chunkEvents = null)
        {
            chunkEvents?.Subscribe(new ChunkObserver(ReportImageChunkEvent));
        }
    }

    private sealed class ChunkObserver(Action<ImageChunkEvent> onEvent) : IObserver<ImageChunkEvent>
    {
        public void OnNext(ImageChunkEvent value) => onEvent(value);

        public void OnError(Exception error)
        {
        }

        public void OnCompleted()
        {
        }
    }
}
