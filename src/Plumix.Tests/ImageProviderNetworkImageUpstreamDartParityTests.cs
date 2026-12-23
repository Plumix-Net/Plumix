using System.Net;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/image_provider_network_image_test.dart

namespace Plumix.Tests;

/// <remarks>
/// Dart resolves a relative URL against <c>Uri.base</c>; a C# <see cref="HttpClient"/> only takes absolute ones,
/// so these tests use those. dart:io's fake client is a <see cref="HttpClient"/> over a fake message handler.
/// </remarks>
[Collection(SchedulerTestCollection.Name)]
public sealed class ImageProviderNetworkImageUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly FakeHttpHandler _http = new();

    public ImageProviderNetworkImageUpstreamDartParityTests()
    {
        var client = new HttpClient(_http);
        PaintingDebug.DebugNetworkImageHttpClientProvider = () => client;
        AddTearDown(() =>
        {
            PaintingDebug.DebugNetworkImageHttpClientProvider = null;
            ImageCache.Clear();
            ImageCache.ClearLiveImages();
        });
    }

    private static ImageCache ImageCache => PaintingBinding.Instance.ImageCache;

    private void ExpectStatusCodeError(ImageProvider imageProvider, string requestUrl)
    {
        _http.StatusCode = HttpStatusCode.NotFound;
        var caughtError = new TaskCompletionSource<Exception>();
        Assert.Equal(0, ImageCache.PendingImageCount);
        Assert.True(ImageCache.StatusForKey(imageProvider).Untracked);

        ImageStream result = imageProvider.Resolve(ImageConfiguration.Empty);
        Assert.Equal(1, ImageCache.PendingImageCount);
        result.AddListener(new ImageStreamListener(
            (_, _) => { },
            OnError: (error, _) => caughtError.SetResult(error)));

        var error = Assert.IsType<NetworkImageLoadException>(Await(caughtError.Task));
        EventLoop.FlushMicrotasks();

        Assert.Equal(0, ImageCache.PendingImageCount);
        Assert.True(ImageCache.StatusForKey(imageProvider).Untracked);
        Assert.Equal(404, error.StatusCode);
        Assert.Equal(new Uri(requestUrl), error.Uri);
        Assert.True(_http.ResponseReleased);
    }

    [DebugOnlyFact(DisplayName = "Expect thrown exception with statusCode - evicts from cache and drains")]
    public void ExpectThrownExceptionWithStatusCodeEvictsFromCacheAndDrains()
    {
        const string requestUrl = "http://foo-url/";
        ExpectStatusCodeError(new NetworkImage(requestUrl), requestUrl);
    }

    [DebugOnlyFact(DisplayName =
        "Expect thrown exception with statusCode - evicts from cache and drains, when using ResizeImage")]
    public void ExpectThrownExceptionWithStatusCodeEvictsFromCacheAndDrainsWhenUsingResizeImage()
    {
        const string requestUrl = "http://foo-url/";
        ExpectStatusCodeError(new ResizeImage(new NetworkImage(requestUrl), width: 5, height: 5), requestUrl);
    }

    [DebugOnlyFact(DisplayName = "Uses the HttpClient provided by debugNetworkImageHttpClientProvider if set")]
    public void UsesTheHttpClientProvidedByDebugNetworkImageHttpClientProviderIfSet()
    {
        _http.ThrownError = new HttpRequestException("client1");
        List<string> capturedErrors = [];

        void LoadNetworkImage()
        {
            int count = capturedErrors.Count;
            var networkImage = new NetworkImage("http://foo");
            ImageStreamCompleter completer = networkImage.LoadImageWithDecoder(
                networkImage,
                PaintingBinding.Instance.InstantiateImageCodecWithSize);
            completer.AddListener(new ImageStreamListener(
                (_, _) => { },
                OnError: (error, _) => capturedErrors.Add(error.Message)));
            EventLoopPump.SpinUntil(() => capturedErrors.Count > count);
        }

        LoadNetworkImage();
        Assert.Equal(["client1"], capturedErrors);
        var client2 = new HttpClient(new FakeHttpHandler { ThrownError = new HttpRequestException("client2") });
        PaintingDebug.DebugNetworkImageHttpClientProvider = () => client2;
        LoadNetworkImage();
        Assert.Equal(["client1", "client2"], capturedErrors);
    }

    [DebugOnlyFact(DisplayName = "Propagates http client errors during resolve()")]
    public void PropagatesHttpClientErrorsDuringResolve()
    {
        _http.ThrownError = new InvalidOperationException();
        FlutterExceptionHandler? oldError = FlutterError.OnError;
        AddTearDown(() => FlutterError.OnError = oldError);
        FlutterError.OnError = _ => throw new InvalidOperationException("reported");

        var caughtError = new TaskCompletionSource<bool>();
        ImageStream result = new NetworkImage("http://asdasdasdas").Resolve(ImageConfiguration.Empty);
        result.AddListener(new ImageStreamListener((_, _) => { }, OnError: (_, _) => caughtError.SetResult(true)));

        Assert.True(Await(caughtError.Task));
        EventLoop.FlushMicrotasks();
    }

    [DebugOnlyFact(DisplayName = "Notifies listeners of chunk events")]
    public void NotifiesListenersOfChunkEvents()
    {
        const int chunkSize = 8;
        byte[][] chunks = [.. KTransparentImage.Chunk(chunkSize)];
        var imageAvailable = new TaskCompletionSource();
        _http.Content = chunks;

        ImageStream result = new NetworkImage("http://foo").Resolve(ImageConfiguration.Empty);
        List<ImageChunkEvent> events = [];
        result.AddListener(new ImageStreamListener(
            (_, _) => imageAvailable.SetResult(),
            OnChunk: events.Add,
            OnError: (error, _) => imageAvailable.SetException(error)));
        Await(imageAvailable.Task);

        Assert.Equal(chunks.Length, events.Count);
        for (int i = 0; i < events.Count; i++)
        {
            Assert.Equal(Math.Min((i + 1) * chunkSize, KTransparentImage.Length), events[i].CumulativeBytesLoaded);
            Assert.Equal(KTransparentImage.Length, events[i].ExpectedTotalBytes);
        }
    }

    [DebugOnlyFact(DisplayName = "NetworkImage is evicted from cache on SocketException")]
    public void NetworkImageIsEvictedFromCacheOnSocketException()
    {
        _http.ThrownError = new System.Net.Sockets.SocketException();
        var imageProvider = new NetworkImage("http://testing.url");
        Assert.Equal(0, ImageCache.PendingImageCount);
        Assert.True(ImageCache.StatusForKey(imageProvider).Untracked);

        ImageStream result = imageProvider.Resolve(ImageConfiguration.Empty);

        Assert.Equal(1, ImageCache.PendingImageCount);
        Assert.True(ImageCache.StatusForKey(imageProvider).Pending);
        var caughtError = new TaskCompletionSource<Exception>();
        result.AddListener(new ImageStreamListener(
            (_, _) => { },
            OnError: (error, _) => caughtError.SetResult(error)));

        Assert.IsType<System.Net.Sockets.SocketException>(Await(caughtError.Task));
        EventLoop.FlushMicrotasks();
        Assert.Equal(0, ImageCache.PendingImageCount);
        Assert.True(ImageCache.StatusForKey(imageProvider).Untracked);
        Assert.False(ImageCache.ContainsKey(result));
    }

    [DebugOnlyFact(DisplayName = "Network image with same arguments uses cache")]
    public void NetworkImageWithSameArgumentsUsesCache()
    {
        _http.Content = [KTransparentImage];
        Assert.Equal(0, ImageCache.LiveImageCount);

        void Load()
        {
            var imageAvailable = new TaskCompletionSource();
            var imageProvider = new NetworkImage(
                "http://testing.url",
                headers: new Dictionary<string, string> { ["key"] = "value" });
            imageProvider.Resolve(ImageConfiguration.Empty).AddListener(
                new ImageStreamListener((_, _) => imageAvailable.SetResult()));
            Await(imageAvailable.Task);
        }

        Load();
        Assert.Equal(1, ImageCache.LiveImageCount);

        // NetworkImage should not make another request.
        _http.StatusCode = HttpStatusCode.BadRequest;
        Load();
        Assert.Equal(1, ImageCache.LiveImageCount);
    }

    [DebugOnlyFact(DisplayName = "Network image sets tag")]
    public void NetworkImageSetsTag()
    {
        const string url = "http://test.png";
        _http.Content = [.. KTransparentImage.Chunk(8)];
        var provider = new NetworkImage(url);

        ImageStreamCompleter completer = provider.LoadImageWithDecoder(provider, NoOpDecoderBufferCallback);

        Assert.Equal(url, completer.DebugLabel);
    }

    private sealed class FakeHttpHandler : HttpMessageHandler
    {
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

        public byte[][] Content { get; set; } = [];

        public Exception? ThrownError { get; set; }

        public bool ResponseReleased { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (ThrownError is { } error)
            {
                return Task.FromException<HttpResponseMessage>(error);
            }

            var content = new StreamContent(new ChunkStream(Content, () => ResponseReleased = true));
            content.Headers.ContentLength = Content.Sum(chunk => chunk.Length);
            return Task.FromResult(new HttpResponseMessage(StatusCode) { Content = content });
        }
    }

    // Delivers one chunk for every read.
    private sealed class ChunkStream(byte[][] chunks, Action onDispose) : MemoryStream
    {
        private int _index;

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (_index == chunks.Length)
            {
                return ValueTask.FromResult(0);
            }

            byte[] chunk = chunks[_index++];
            chunk.CopyTo(buffer);
            return ValueTask.FromResult(chunk.Length);
        }

        protected override void Dispose(bool disposing)
        {
            onDispose();
            base.Dispose(disposing);
        }
    }
}
