using System.Net;
using System.Text;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/services/asset_bundle_test.dart

public sealed class AssetBundleDartParityTests
{
    private const string Manifest = "AssetManifest.json";

    [Fact]
    public async Task CachingAssetBundleReadsBytesAndStrings()
    {
        var bundle = new TestAssetBundle();
        Assert.Equal((byte)49, (await bundle.LoadBytesAsync("one")).Span[0]);
        Assert.Equal(1, bundle.LoadCallCount["one"]);
        Assert.Equal("1", await bundle.LoadStringAsync("one"));
        Assert.Equal(2, bundle.LoadCallCount["one"]);
        await Assert.ThrowsAsync<FlutterError>(() => bundle.LoadStringAsync("foo"));
    }

    [Fact]
    public async Task CachesUntilClearedOrEvicted()
    {
        foreach (Action<TestAssetBundle, string>? drop in new Action<TestAssetBundle, string>?[]
                 {
                     null, (bundle, _) => bundle.Clear(), (bundle, key) => bundle.Evict(key),
                 })
        {
            var bundle = new TestAssetBundle();
            Assert.Equal("1", await bundle.LoadStringAsync("counter"));
            Assert.Equal("one", await bundle.LoadStructuredDataAsync(Manifest, _ => Task.FromResult("one")));
            Assert.Equal("one", await bundle.LoadStructuredBinaryDataAsync(Manifest, _ => Task.FromResult("one")));
            drop?.Invoke(bundle, "counter");
            drop?.Invoke(bundle, Manifest);
            string expected = drop is null ? "one" : "two";
            Assert.Equal(drop is null ? "1" : "2", await bundle.LoadStringAsync("counter"));
            Assert.Equal(expected, await bundle.LoadStructuredDataAsync(Manifest, _ => Task.FromResult("two")));
            Assert.Equal(expected, await bundle.LoadStructuredBinaryDataAsync(Manifest, _ => Task.FromResult("two")));
        }
    }

    [Fact]
    public async Task UncachedStringsAreReadAgain()
    {
        var bundle = new TestAssetBundle();
        Assert.Equal("1", await bundle.LoadStringAsync("counter", cache: false));
        Assert.Equal("2", await bundle.LoadStringAsync("counter", cache: false));
    }

    // Dart: "subsequent loadStructuredData calls are synchronous after the first call resolves".
    [Fact]
    public async Task LoadedStructuredDataIsAvailableAtOnce()
    {
        var bundle = new TestAssetBundle();
        await bundle.LoadStructuredDataAsync("one", _ => Task.FromResult(1));
        Assert.True(bundle.LoadStructuredDataAsync("one", _ => Task.FromResult(2)).IsCompletedSuccessfully);
        await bundle.LoadStructuredBinaryDataAsync("one", _ => Task.FromResult(1));
        Assert.True(bundle.LoadStructuredBinaryDataAsync("one", _ => Task.FromResult(2)).IsCompletedSuccessfully);
    }

    [Fact]
    public async Task ParserFailuresReachTheCallerAndAreNotCached()
    {
        var bundle = new TestAssetBundle();
        await Assert.ThrowsAsync<FormatException>(() => bundle.LoadStructuredDataAsync(
            Manifest, _ => Task.FromException<string>(new FormatException("what do they say?"))));
        Assert.Equal("two", await bundle.LoadStructuredDataAsync(Manifest, _ => Task.FromResult("two")));
        await Assert.ThrowsAsync<FormatException>(() => bundle.LoadStructuredBinaryDataAsync(
            Manifest, _ => Task.FromException<string>(new FormatException("buy more crystals"))));
        Assert.Equal("two", await bundle.LoadStructuredBinaryDataAsync(Manifest, _ => Task.FromResult("two")));
    }

    [DebugOnlyFact]
    public async Task NetworkAssetBundleResolvesKeysAndReportsTheStatusCode()
    {
        using var listener = new HttpListener();
        int port = FreePort();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        Task server = Task.Run(async () =>
        {
            for (int i = 0; i < 2; i++)
            {
                HttpListenerContext context = await listener.GetContextAsync();
                bool found = context.Request.Url!.AbsolutePath == "/path/key";
                context.Response.StatusCode = found ? 200 : 400;
                if (found)
                {
                    context.Response.OutputStream.Write("data"u8);
                }

                context.Response.Close();
            }
        });

        var uri = new Uri($"http://127.0.0.1:{port}/path/");
        var bundle = new NetworkAssetBundle(uri);
        Assert.Equal("data", await bundle.LoadStringAsync("key"));
        FlutterError error = await Assert.ThrowsAsync<FlutterError>(() => bundle.LoadBytesAsync("other"));
        await server;
        Assert.Equal(2, error.Diagnostics.Count);
        Assert.IsType<IntProperty>(error.Diagnostics[^1]);
        Assert.Contains("Unable to load asset: \"other\".", error.ToString());
        Assert.StartsWith("NetworkAssetBundle#", bundle.ToString());
        Assert.EndsWith($"({uri})", bundle.ToString());
    }

    [Fact(DisplayName = "AssetImage.obtainKey succeeds with ImageConfiguration.empty")]
    public async Task AssetImageObtainKeySucceedsWithImageConfigurationEmpty()
    {
        // This is a regression test for https://github.com/flutter/flutter/issues/12392
        var assetImage = new AssetImage("one", bundle: new TestAssetBundle());
        AssetBundleImageKey key = await assetImage.ObtainKey(ImageConfiguration.Empty);
        Assert.Equal("one", key.Name);
        Assert.Equal(1.0, key.Scale);
    }

    [DebugOnlyFact(DisplayName = "Throws expected exceptions when loading not exists asset")]
    public async Task ThrowsExpectedExceptionsWhenLoadingNotExistsAsset()
    {
        FlutterError error = await Assert.ThrowsAsync<FlutterError>(
            () => ServicesBinding.Instance.RootBundle.LoadAsync("not-exists"));
        Assert.Equal(
            "Unable to load asset: \"not-exists\".\nThe asset does not exist or has empty data.",
            error.Message);
    }

    private static int FreePort()
    {
        using var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        return ((IPEndPoint)probe.LocalEndpoint).Port;
    }

    private sealed class TestAssetBundle : CachingAssetBundle
    {
        public Dictionary<string, int> LoadCallCount { get; } = [];

        public override async Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default) =>
            new MemoryStream((await LoadBytesAsync(key, cancellationToken)).ToArray());

        public override Task<ReadOnlyMemory<byte>> LoadBytesAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            int count = LoadCallCount[key] = LoadCallCount.GetValueOrDefault(key) + 1;
            return key switch
            {
                Manifest => Task.FromResult<ReadOnlyMemory<byte>>("{\"one\": [\"one\"]}"u8.ToArray()),
                "counter" => Task.FromResult<ReadOnlyMemory<byte>>(Encoding.UTF8.GetBytes($"{count}")),
                "one" => Task.FromResult<ReadOnlyMemory<byte>>("1"u8.ToArray()),
                _ => Task.FromException<ReadOnlyMemory<byte>>(new FlutterError("key not found")),
            };
        }
    }
}
