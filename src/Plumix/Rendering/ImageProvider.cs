using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using Plumix.Foundation;
using Plumix.UI;
using IOPath = System.IO.Path;
using Locale = Plumix.Widgets.Locale;

namespace Plumix.Rendering;

// Dart parity sources:
// flutter/packages/flutter/lib/src/painting/image_provider.dart
// flutter/packages/flutter/lib/src/painting/image_resolution.dart

public delegate Task<Codec> ImageDecoderCallback(
    ImmutableBuffer buffer, TargetImageSizeCallback? getTargetSize = null);

public sealed record ImageConfiguration(
    AssetBundle? Bundle = null,
    double? DevicePixelRatio = null,
    Locale? Locale = null,
    TextDirection? TextDirection = null,
    Size? Size = null,
    TargetPlatform? Platform = null)
{
    public static ImageConfiguration Empty { get; } = new();

    public ImageConfiguration CopyWith(
        AssetBundle? bundle = null,
        double? devicePixelRatio = null,
        Locale? locale = null,
        TextDirection? textDirection = null,
        Size? size = null,
        TargetPlatform? platform = null)
    {
        return new ImageConfiguration(
            Bundle: bundle ?? Bundle,
            DevicePixelRatio: devicePixelRatio ?? DevicePixelRatio,
            Locale: locale ?? Locale,
            TextDirection: textDirection ?? TextDirection,
            Size: size ?? Size,
            Platform: platform ?? Platform);
    }

    /// <remarks>
    /// Dart's <c>ImageConfiguration.toString</c> (painting/image_provider.dart): only the non-null fields,
    /// e.g. <c>ImageConfiguration()</c> for <see cref="Empty"/>.
    /// </remarks>
    public override string ToString()
    {
        var parts = new List<string>();
        if (Bundle is not null)
        {
            parts.Add($"bundle: {Bundle}");
        }

        if (DevicePixelRatio is { } ratio)
        {
            parts.Add($"devicePixelRatio: {DartFormat.Fixed(ratio)}");
        }

        if (Locale is not null)
        {
            parts.Add($"locale: {Locale}");
        }

        if (TextDirection is { } textDirection)
        {
            parts.Add($"textDirection: TextDirection.{Plumix.Foundation.Diagnostics.EnumName(textDirection)}");
        }

        if (Size is { } size)
        {
            parts.Add($"size: {DartFormat.SizeOf(size)}");
        }

        if (Platform is { } platform)
        {
            parts.Add($"platform: {Plumix.Foundation.Diagnostics.EnumName(platform)}");
        }

        return $"ImageConfiguration({string.Join(", ", parts)})";
    }
}

public abstract class AssetBundle
{
    /// <inheritdoc />
    public override string ToString() => $"{Diagnostics.DescribeIdentity(this)}()";

    public abstract Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Retrieves the bytes of the asset at <paramref name="key"/> (Dart's <c>load</c>).</summary>
    public virtual async Task<ReadOnlyMemory<byte>> LoadBytesAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        await using Stream stream = await LoadAsync(key, cancellationToken).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        return buffer.ToArray();
    }

    /// <summary>
    /// Retrieve a string from the asset bundle, decoded as UTF-8.
    /// </summary>
    /// <param name="key">The asset key.</param>
    /// <param name="cache">
    /// Whether a caching bundle may keep the result: set it to false if the data is used only once, or is
    /// kept elsewhere in a parsed form.
    /// </param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <remarks>Dart's <c>loadString</c>.</remarks>
    public virtual async Task<string> LoadStringAsync(
        string key,
        bool cache = true,
        CancellationToken cancellationToken = default)
    {
        ReadOnlyMemory<byte> data = await LoadBytesAsync(key, cancellationToken);
        return DecodeUtf8(data.Span);
    }

    // Dart's `utf8.decode` drops a leading byte order mark.
    private protected static string DecodeUtf8(ReadOnlySpan<byte> data) =>
        System.Text.Encoding.UTF8.GetString(data.StartsWith(System.Text.Encoding.UTF8.Preamble) ? data[3..] : data);

    /// <summary>
    /// Retrieve a string from the asset bundle, parse it with the given function, and return that function's
    /// result.
    /// </summary>
    /// <remarks>
    /// Dart's <c>loadStructuredData</c>. A caching bundle returns the first result for the key again, so the
    /// parser must be the same for each key.
    /// </remarks>
    public virtual async Task<T> LoadStructuredDataAsync<T>(string key, Func<string, Task<T>> parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        return await parser(await LoadStringAsync(key));
    }

    /// <summary>
    /// Retrieve bytes from the asset bundle, parse them with the given function, and return that function's
    /// result.
    /// </summary>
    /// <remarks>Dart's <c>loadStructuredBinaryData</c>; see <see cref="LoadStructuredDataAsync"/>.</remarks>
    public virtual async Task<T> LoadStructuredBinaryDataAsync<T>(
        string key,
        Func<ReadOnlyMemory<byte>, Task<T>> parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        return await parser(await LoadBytesAsync(key));
    }

    /// <summary>
    /// If this is a caching asset bundle, and the given key describes a cached asset, then evict the asset from
    /// the cache so that the next time it is loaded, the cache will be reread from the asset bundle.
    /// </summary>
    public virtual void Evict(string key) { }

    /// <summary>If this is a caching asset bundle, clear all cached data.</summary>
    public virtual void Clear() { }

    public virtual Task<IReadOnlyList<string>> ListAssetsAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<string>>([]);
    }
}

/// <summary>
/// An <see cref="AssetBundle"/> that permanently caches string and structured resources that have been fetched.
/// </summary>
/// <remarks>
/// Strings and parsed data are kept until they are evicted. A load or a parse that fails is not cached, so the
/// next attempt tries again.
/// </remarks>
public abstract class CachingAssetBundle : AssetBundle
{
    private readonly Dictionary<string, Task<string>> _stringCache = [];
    private readonly Dictionary<string, Task> _structuredDataCache = [];
    private readonly Dictionary<string, Task> _structuredBinaryDataCache = [];

    public override Task<string> LoadStringAsync(
        string key,
        bool cache = true,
        CancellationToken cancellationToken = default)
    {
        if (!cache)
        {
            return base.LoadStringAsync(key, cache, cancellationToken);
        }

        if (!_stringCache.TryGetValue(key, out Task<string>? result))
        {
            result = base.LoadStringAsync(key, cache, cancellationToken);
            _stringCache[key] = result;
        }

        return result;
    }

    public override Task<T> LoadStructuredDataAsync<T>(string key, Func<string, Task<T>> parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        return Cached(
            _structuredDataCache,
            key,
            async () => await parser(await LoadStringAsync(key, cache: false)));
    }

    public override Task<T> LoadStructuredBinaryDataAsync<T>(string key, Func<ReadOnlyMemory<byte>, Task<T>> parser)
    {
        ArgumentNullException.ThrowIfNull(parser);
        return Cached(_structuredBinaryDataCache, key, async () => await parser(await LoadBytesAsync(key)));
    }

    // Everyone who asks while the load is pending waits for the same task; a failure reaches them all, then
    // the key is forgotten because future attempts should try again.
    private static Task<T> Cached<T>(Dictionary<string, Task> cache, string key, Func<Task<T>> load)
    {
        if (cache.TryGetValue(key, out Task? cached))
        {
            return (Task<T>)cached;
        }

        bool failed = false;
        Task<T> result = Run();
        if (!failed)
        {
            cache[key] = result;
        }

        return result;

        async Task<T> Run()
        {
            try
            {
                return await load();
            }
            catch
            {
                failed = true;
                cache.Remove(key);
                throw;
            }
        }
    }

    public override void Evict(string key)
    {
        _stringCache.Remove(key);
        _structuredDataCache.Remove(key);
        _structuredBinaryDataCache.Remove(key);
    }

    public override void Clear()
    {
        _stringCache.Clear();
        _structuredDataCache.Clear();
        _structuredBinaryDataCache.Clear();
    }
}

/// <summary>An <see cref="AssetBundle"/> that loads resources over the network.</summary>
/// <remarks>This asset bundle does not cache any resources, though the underlying network stack may.</remarks>
public class NetworkAssetBundle : AssetBundle
{
    private readonly Uri _baseUrl;
    private readonly HttpClient _httpClient = new();

    /// <summary>
    /// Creates a network asset bundle that resolves asset keys as URLs relative to the given base URL.
    /// </summary>
    public NetworkAssetBundle(Uri baseUrl)
    {
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
    }

    public override async Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default)
    {
        ReadOnlyMemory<byte> bytes = await LoadBytesAsync(key, cancellationToken);
        return new MemoryStream(bytes.ToArray(), writable: false);
    }

    public override async Task<ReadOnlyMemory<byte>> LoadBytesAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(new Uri(_baseUrl, key), cancellationToken);
        if (response.StatusCode != System.Net.HttpStatusCode.OK)
        {
            throw new Foundation.FlutterError(
            [
                new Foundation.ErrorSummary($"Unable to load asset: \"{key}\"."),
                new Foundation.IntProperty("HTTP status code", (int)response.StatusCode),
            ]);
        }

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    public override string ToString() => $"{Plumix.Foundation.Diagnostics.DescribeIdentity(this)}({_baseUrl})";
}

public class PlatformAssetBundle : CachingAssetBundle
{
    public PlatformAssetBundle(Uri? baseUri = null)
    {
        BaseUri = baseUri;
    }

    internal static PlatformAssetBundle Root { get; } = new();
    internal Uri? BaseUri { get; }

    /// <summary>
    /// The assembly that owns the app's relative asset keys, set by a host whose runtime has no entry
    /// assembly (.NET for Android); null falls back to the entry assembly.
    /// </summary>
    internal static string? ApplicationAssemblyName { get; set; }

    public override Task<Stream> LoadAsync(string key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Open(key));
    }

    // Embedded resources are already in memory: hand the bytes over without a continuation, so a
    // font loaded from the bundle is registered before `FontLoader.Load` returns.
    public override Task<ReadOnlyMemory<byte>> LoadBytesAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using Stream stream = Open(key);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return Task.FromResult<ReadOnlyMemory<byte>>(buffer.ToArray());
    }

    public override Task<IReadOnlyList<string>> ListAssetsAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var uri = ResolveUri(key);
        string path = uri.AbsolutePath;
        int slash = path.LastIndexOf('/');
        string directoryPath = slash >= 0 ? path[..(slash + 1)] : "/";
        var directory = new UriBuilder(uri) { Path = directoryPath }.Uri;
        IEnumerable<Uri> found = EmbeddedAssets.GetAssets(directory, BaseUri);
        if (ImageBackend.HasHostAssets)
        {
            found = found.Concat(ImageBackend.Assets.GetAssets(directory, BaseUri));
        }

        string[] assets = found.Select(asset => asset.ToString()).Distinct().ToArray();
        return Task.FromResult<IReadOnlyList<string>>(assets);
    }

    // Assets a package embeds as manifest resources resolve without a host; the rest are the host's.
    private Stream Open(string key)
    {
        Uri uri = ResolveUri(key);
        try
        {
            return EmbeddedAssets.TryOpen(uri, BaseUri) ?? ImageBackend.Assets.Open(uri, BaseUri);
        }
        catch (FileNotFoundException)
        {
            throw new Foundation.FlutterError(
            [
                new Foundation.ErrorSummary($"Unable to load asset: \"{key}\"."),
                new Foundation.ErrorDescription("The asset does not exist or has empty data."),
            ]);
        }
    }

    private Uri ResolveUri(string key)
    {
        var uri = new Uri(key, UriKind.RelativeOrAbsolute);
        if (uri.IsAbsoluteUri || BaseUri is not null)
        {
            return uri;
        }

        // Dart's `packages/<package>/<path>` keys name an asset of another package (assembly).
        const string packagesPrefix = "packages/";
        if (
            key.StartsWith(
                packagesPrefix,
                StringComparison.Ordinal) && key.IndexOf('/', packagesPrefix.Length) is > 0 and int end)
        {
            return new Uri($"avares://{key[packagesPrefix.Length..end]}/{key[(end + 1)..]}");
        }

        string assemblyName = ResolveApplicationAssemblyName(
            ApplicationAssemblyName,
            System.Reflection.Assembly.GetEntryAssembly());
        return new Uri($"avares://{assemblyName}/{key.TrimStart('/')}");
    }

    // The assembly a relative key belongs to: the host's application assembly, else the entry assembly.
    internal static string ResolveApplicationAssemblyName(
        string? applicationAssemblyName,
        System.Reflection.Assembly? entryAssembly) =>
        applicationAssemblyName
        ?? entryAssembly?.GetName().Name
        ?? throw new InvalidOperationException(
            "A relative asset key requires an entry assembly or an explicit PlatformAssetBundle baseUri.");
}

public abstract class ImageProvider
{
    internal virtual ImageStreamCompleter LoadImageWithDecoder(object key, ImageDecoderCallback decode) =>
        throw new NotSupportedException("This image provider does not support decoder callbacks.");

    /// <summary><c>ResolveStreamForKey</c> for a caller that only knows the key as an object.</summary>
    internal virtual void ResolveStreamForKeyObject(
        ImageConfiguration configuration,
        ImageStream stream,
        object key,
        ImageErrorListener handleError) =>
        throw new NotSupportedException("This image provider does not resolve streams by key.");

    public abstract ImageStream Resolve(ImageConfiguration configuration);
    public abstract ValueTask<object> ObtainKeyObject(ImageConfiguration configuration);
    public abstract Task<bool> Evict(
        ImageCache? cache = null,
        ImageConfiguration? configuration = null);
    public abstract Task<ImageCacheStatus?> ObtainCacheStatus(
        ImageConfiguration configuration,
        ImageErrorListener? handleError = null);

    public override string ToString() => $"{Diagnostics.ObjectRuntimeType(this, "ImageConfiguration")}()";
}

public abstract class ImageProvider<T> : ImageProvider where T : notnull
{
    public sealed override ImageStream Resolve(ImageConfiguration configuration)
    {
        configuration ??= ImageConfiguration.Empty;
        ImageStream stream = CreateStream(configuration);
        // Load the key (potentially asynchronously), set up an error handler, and call ResolveStreamForKey.
        CreateErrorHandlerAndKey(
            configuration,
            (key, errorHandler) => ResolveStreamForKey(configuration, stream, key, errorHandler),
            (key, exception, stack) => EventLoop.ScheduleMicrotask(() =>
            {
                // A microtask later, in case a listener has been added to the image stream.
                if (stream.Completer is null)
                {
                    stream.SetCompleter(new ErrorImageStreamCompleter());
                }

                stream.Completer!.ReportError(
                    exception,
                    stack,
                    context: new ErrorDescription("while resolving an image"),
                    informationCollector: DescribeResolution(configuration, key),
                    silent: true); // could be a network error or whatnot
            }));
        return stream;
    }

    // A key available synchronously stays synchronous, so a wrapping provider resolves in the same turn.
    public sealed override ValueTask<object> ObtainKeyObject(ImageConfiguration configuration)
    {
        ValueTask<T> key = ObtainKey(configuration);
        return key.IsCompletedSuccessfully ? ValueTask.FromResult<object>(key.Result) : Box(key);

        static async ValueTask<object> Box(ValueTask<T> pending) => await pending.ConfigureAwait(false);
    }

    internal sealed override void ResolveStreamForKeyObject(
        ImageConfiguration configuration,
        ImageStream stream,
        object key,
        ImageErrorListener handleError) => ResolveStreamForKey(configuration, stream, (T)key, handleError);

    public sealed override async Task<bool> Evict(
        ImageCache? cache = null,
        ImageConfiguration? configuration = null)
    {
        // Dart's `await obtainKey(...)` resumes on the isolate: the cache is only used on the
        // framework thread, so the continuation stays on the caller's context.
        var key = await ObtainKey(configuration ?? ImageConfiguration.Empty);
        return (cache ?? ImageCache.Shared).Evict(key);
    }

    public sealed override Task<ImageCacheStatus?> ObtainCacheStatus(
        ImageConfiguration configuration,
        ImageErrorListener? handleError = null)
    {
        var completer = new TaskCompletionSource<ImageCacheStatus?>();
        CreateErrorHandlerAndKey(
            configuration,
            (key, _) => completer.SetResult(ImageCache.Shared.StatusForKey(key)),
            (key, exception, stack) =>
            {
                if (handleError is not null)
                {
                    handleError(exception, stack);
                }
                else
                {
                    FlutterError.ReportError(new FlutterErrorDetails(
                        exception,
                        context: new ErrorDescription("while checking the cache location of an image"),
                        informationCollector: DescribeResolution(configuration, key),
                        stack: stack?.ToString()));
                }

                completer.TrySetResult(null);
            });
        return completer.Task;
    }

    private InformationCollector? DescribeResolution(ImageConfiguration configuration, object? key)
    {
        return Constants.KDebugMode
            ? () =>
            [
                new DiagnosticsProperty<ImageProvider>("Image provider", this),
                new DiagnosticsProperty<ImageConfiguration>("Image configuration", configuration),
                new DiagnosticsProperty<object>("Image key", key, defaultValue: DiagnosticsDefaults.NullValue),
            ]
            : null;
    }

    /// <summary>
    /// Used by both <see cref="Resolve"/> and <see cref="ObtainCacheStatus"/> to ensure that errors thrown
    /// during key creation are handled whether synchronous or asynchronous.
    /// </summary>
    private void CreateErrorHandlerAndKey(
        ImageConfiguration configuration,
        Action<T, ImageErrorListener> successCallback,
        Action<object?, Exception, StackTrace?> errorCallback)
    {
        object? obtainedKey = null;
        bool didError = false;
        ValueTask<T> keyTask;
        try
        {
            keyTask = ObtainKey(configuration);
        }
        catch (Exception error)
        {
            HandleError(error, new StackTrace(error, true));
            return;
        }

        if (keyTask.IsCompletedSuccessfully)
        {
            OnKey(keyTask.Result);
        }
        else
        {
            EventLoop.RunAsync(async () =>
            {
                T key;
                try
                {
                    key = await keyTask;
                }
                catch (Exception error)
                {
                    HandleError(error, new StackTrace(error, true));
                    return;
                }

                OnKey(key);
            });
        }

        void OnKey(T key)
        {
            obtainedKey = key;
            try
            {
                successCallback(key, HandleError);
            }
            catch (Exception error)
            {
                HandleError(error, new StackTrace(error, true));
            }
        }

        void HandleError(Exception exception, StackTrace? stack)
        {
            if (didError)
            {
                return;
            }

            didError = true;
            errorCallback(obtainedKey, exception, stack);
        }
    }

    protected virtual ImageStream CreateStream(ImageConfiguration configuration) => new();

    protected virtual void ResolveStreamForKey(
        ImageConfiguration configuration,
        ImageStream stream,
        T key,
        ImageErrorListener handleError)
    {
        if (stream.Completer is not null)
        {
            ImageCache.Shared.PutIfAbsent(key, () => stream.Completer, handleError);
            return;
        }

        var completer = ImageCache.Shared.PutIfAbsent(
            key,
            () => LoadImage(key, Painting.PaintingBinding.Instance.InstantiateImageCodecWithSize),
            handleError);
        if (completer is not null)
        {
            stream.SetCompleter(completer);
        }
    }

    public abstract ValueTask<T> ObtainKey(ImageConfiguration configuration);

    /// <summary>
    /// Converts a key into an <see cref="ImageStreamCompleter"/>, and begins fetching the image; the bytes are
    /// decoded with <paramref name="decode"/>, which lets <see cref="ResizeImage"/> choose the size.
    /// </summary>
    protected virtual ImageStreamCompleter LoadImage(T key, ImageDecoderCallback decode) =>
        throw new NotSupportedException("Implement LoadImage to load this provider's image.");

    internal sealed override ImageStreamCompleter LoadImageWithDecoder(object key, ImageDecoderCallback decode) =>
        LoadImage((T)key, decode);

    // A completer used when resolving an image fails synchronously.
    private sealed class ErrorImageStreamCompleter : ImageStreamCompleter
    {
    }
}

public class MemoryImage : ImageProvider<MemoryImage>, IEquatable<MemoryImage>
{
    public MemoryImage(byte[] bytes, double scale = 1.0)
    {
        Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        Scale = scale;
    }

    public byte[] Bytes { get; }
    public double Scale { get; }

    public override ValueTask<MemoryImage> ObtainKey(ImageConfiguration configuration) => ValueTask.FromResult(this);

    protected override ImageStreamCompleter LoadImage(MemoryImage key, ImageDecoderCallback decode)
    {
        return new MultiFrameImageStreamCompleter(
            DecodeCodecAsync(key.Bytes, decode), key.Scale,
            debugLabel: $"MemoryImage({Diagnostics.DescribeIdentity(key.Bytes)})");
    }

    public bool Equals(MemoryImage? other)
    {
        return other is not null
               && other.GetType() == GetType()
               && ReferenceEquals(Bytes, other.Bytes)
               && Scale.Equals(other.Scale);
    }

    public override bool Equals(object? obj) => Equals(obj as MemoryImage);
    public override int GetHashCode() => HashCode.Combine(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Bytes), Scale);
    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "MemoryImage")}({Diagnostics.DescribeIdentity(Bytes)}, "
        + $"scale: {DartFormat.Fixed(Scale)})";

    internal static async Task<Codec> DecodeCodecAsync(byte[] bytes, ImageDecoderCallback decode)
    {
        await Task.Yield();
        ImmutableBuffer buffer = await ImmutableBuffer.FromUint8List(bytes);
        return await decode(buffer);
    }
}

public class FileImage : ImageProvider<FileImage>, IEquatable<FileImage>
{
    public FileImage(string filePath, double scale = 1.0)
    {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));
        FilePath = IOPath.GetFullPath(filePath);
        Scale = scale;
    }

    public string FilePath { get; }
    public double Scale { get; }

    public override ValueTask<FileImage> ObtainKey(ImageConfiguration configuration) => ValueTask.FromResult(this);

    protected override ImageStreamCompleter LoadImage(FileImage key, ImageDecoderCallback decode)
    {
        return new MultiFrameImageStreamCompleter(
            LoadAsync(key, decode),
            key.Scale,
            debugLabel: key.FilePath,
            informationCollector: () => [new ErrorDescription($"Path: {FilePath}")]);
    }

    private static async Task<Codec> LoadAsync(FileImage key, ImageDecoderCallback decode)
    {
        byte[] bytes = await File.ReadAllBytesAsync(key.FilePath).ConfigureAwait(false);
        if (bytes.Length == 0)
        {
            EventLoop.ScheduleMicrotask(() => ImageCache.Shared.Evict(key));
            throw new InvalidOperationException($"File: '{key.FilePath}' is empty and cannot be loaded as an image.");
        }

        return await MemoryImage.DecodeCodecAsync(bytes, decode).ConfigureAwait(false);
    }

    public bool Equals(FileImage? other)
    {
        return other is not null
               && StringComparer.Ordinal.Equals(FilePath, other.FilePath)
               && Scale.Equals(other.Scale);
    }

    public override bool Equals(object? obj) => Equals(obj as FileImage);
    public override int GetHashCode() => HashCode.Combine(StringComparer.Ordinal.GetHashCode(FilePath), Scale);
    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "FileImage")}(\"{FilePath}\", scale: {DartFormat.Fixed(Scale)})";
}

public class NetworkImage : ImageProvider<NetworkImage>, IEquatable<NetworkImage>
{
    private static readonly HttpClient SharedClient = new();

    // We set the client in debug builds only, so that production code never pays for the check.
    private static HttpClient Client => Foundation.Constants.KDebugMode
        && Painting.PaintingDebug.DebugNetworkImageHttpClientProvider is { } provider
        ? provider()
        : SharedClient;

    public NetworkImage(string url, double scale = 1.0, IReadOnlyDictionary<string, string>? headers = null)
    {
        if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("URL is required.", nameof(url));
        Url = url;
        Scale = scale;
        Headers = headers is null
            ? null
            : new ReadOnlyDictionary<string, string>(headers.ToDictionary(
                pair => pair.Key,
                pair => pair.Value,
                StringComparer.Ordinal));
    }

    public string Url { get; }
    public double Scale { get; }
    public IReadOnlyDictionary<string, string>? Headers { get; }

    public override ValueTask<NetworkImage> ObtainKey(ImageConfiguration configuration) => ValueTask.FromResult(this);

    protected override ImageStreamCompleter LoadImage(NetworkImage key, ImageDecoderCallback decode)
    {
        MultiFrameImageStreamCompleter? completer = null;
        Task<Codec> task = LoadAsync(key, decode, @event => EventLoop.ScheduleMicrotask(() =>
        {
            if (completer is { IsDisposed: false }) completer.ReportImageChunkEvent(@event);
        }));
        completer = new MultiFrameImageStreamCompleter(
            task,
            key.Scale,
            debugLabel: key.Url,
            informationCollector: () =>
            [
                new DiagnosticsProperty<ImageProvider>("Image provider", this),
                new DiagnosticsProperty<NetworkImage>("Image key", key),
            ]);
        return completer;
    }

    private static async Task<Codec> LoadAsync(
        NetworkImage key, ImageDecoderCallback decode, Action<ImageChunkEvent> onChunk)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, key.Url);
            if (key.Headers is not null)
            {
                foreach (var header in key.Headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            using var response = await Client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new NetworkImageLoadException((int)response.StatusCode, request.RequestUri!);
            }

            long? expected = response.Content.Headers.ContentLength;
            await using var network = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            using var bytes = new MemoryStream();
            byte[] buffer = new byte[16 * 1024];
            long loaded = 0;
            while (true)
            {
                int count = await network.ReadAsync(buffer).ConfigureAwait(false);
                if (count == 0) break;
                await bytes.WriteAsync(buffer.AsMemory(0, count)).ConfigureAwait(false);
                loaded += count;
                onChunk(new ImageChunkEvent(loaded, expected));
            }

            if (bytes.Length == 0)
            {
                throw new InvalidOperationException($"NetworkImage is an empty file: {request.RequestUri}");
            }

            return await MemoryImage.DecodeCodecAsync(bytes.ToArray(), decode).ConfigureAwait(false);
        }
        catch
        {
            EventLoop.ScheduleMicrotask(() => ImageCache.Shared.Evict(key));
            throw;
        }
    }

    public bool Equals(NetworkImage? other)
    {
        if (other is null || !StringComparer.Ordinal.Equals(Url, other.Url) || !Scale.Equals(other.Scale)) return false;
        if (ReferenceEquals(Headers, other.Headers)) return true;
        if (Headers is null || other.Headers is null || Headers.Count != other.Headers.Count) return false;
        return Headers.All(pair => other.Headers.TryGetValue(pair.Key, out string? value) && value == pair.Value);
    }

    public override bool Equals(object? obj) => Equals(obj as NetworkImage);
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Url, StringComparer.Ordinal);
        hash.Add(Scale);
        if (Headers is not null)
        {
            foreach (var pair in Headers.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                hash.Add(pair.Key, StringComparer.Ordinal);
                hash.Add(pair.Value, StringComparer.Ordinal);
            }
        }
        return hash.ToHashCode();
    }

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "NetworkImage")}(\"{Url}\", scale: {DartFormat.Fixed(Scale)}, "
        + $"webHtmlElementStrategy: never, headers: {DescribeHeaders()})";

    private string DescribeHeaders() => Headers is null
        ? "null"
        : $"{{{string.Join(", ", Headers.Select(header => $"{header.Key}: {header.Value}"))}}}";
}

public class NetworkImageLoadException : Exception
{
    public NetworkImageLoadException(int statusCode, Uri uri)
        : base($"HTTP request failed, statusCode: {statusCode}, {uri}")
    {
        StatusCode = statusCode;
        Uri = uri;
    }

    public int StatusCode { get; }
    public Uri Uri { get; }
}

public sealed record AssetBundleImageKey(AssetBundle Bundle, string Name, double Scale)
{
    public override string ToString() =>
        $"AssetBundleImageKey(bundle: {Bundle}, name: \"{Name}\", scale: {BindingBase.DartDoubleToString(Scale)})";
}

public abstract class AssetBundleImageProvider : ImageProvider<AssetBundleImageKey>
{
    protected override ImageStreamCompleter LoadImage(AssetBundleImageKey key, ImageDecoderCallback decode)
    {
        return new MultiFrameImageStreamCompleter(
            LoadAsync(key, decode),
            key.Scale,
            debugLabel: key.Name,
            informationCollector: Constants.KDebugMode
                ? () =>
                [
                    new DiagnosticsProperty<ImageProvider>("Image provider", this),
                    new DiagnosticsProperty<AssetBundleImageKey>("Image key", key),
                ]
                : null);
    }

    private static async Task<Codec> LoadAsync(AssetBundleImageKey key, ImageDecoderCallback decode)
    {
        try
        {
            await using var stream = await key.Bundle.LoadAsync(key.Name).ConfigureAwait(false);
            using var bytes = new MemoryStream();
            await stream.CopyToAsync(bytes).ConfigureAwait(false);
            return await MemoryImage.DecodeCodecAsync(bytes.ToArray(), decode).ConfigureAwait(false);
        }
        catch
        {
            EventLoop.ScheduleMicrotask(() => ImageCache.Shared.Evict(key));
            throw;
        }
    }
}

public class ExactAssetImage : AssetBundleImageProvider, IEquatable<ExactAssetImage>
{
    public ExactAssetImage(
        string assetName,
        double scale = 1.0,
        AssetBundle? bundle = null,
        string? package = null)
    {
        if (string.IsNullOrWhiteSpace(assetName)) throw new ArgumentException("Asset name is required.", nameof(assetName));
        AssetName = assetName;
        Scale = scale;
        Bundle = bundle;
        Package = package;
    }

    public string AssetName { get; }
    public double Scale { get; }
    public AssetBundle? Bundle { get; }
    public string? Package { get; }
    public string KeyName => Package is null ? AssetName : $"avares://{Package}/{AssetName.TrimStart('/')}";

    public override ValueTask<AssetBundleImageKey> ObtainKey(ImageConfiguration configuration)
    {
        return ValueTask.FromResult(new AssetBundleImageKey(
            Bundle ?? configuration.Bundle ?? PlatformAssetBundle.Root,
            KeyName,
            Scale));
    }

    public bool Equals(ExactAssetImage? other)
    {
        return other is not null
               && KeyName == other.KeyName
               && Scale.Equals(other.Scale)
               && Equals(Bundle, other.Bundle);
    }

    public override bool Equals(object? obj) => Equals(obj as ExactAssetImage);
    public override int GetHashCode() => HashCode.Combine(KeyName, Scale, Bundle);

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "ExactAssetImage")}(name: \"{KeyName}\", "
        + $"scale: {DartFormat.Fixed(Scale)}, bundle: {Bundle?.ToString() ?? "null"})";
}

public class AssetImage : AssetBundleImageProvider, IEquatable<AssetImage>
{
    private const double NaturalResolution = 1.0;
    private const double LowDprLimit = 2.0;

    public AssetImage(string assetName, AssetBundle? bundle = null, string? package = null)
    {
        if (string.IsNullOrWhiteSpace(assetName)) throw new ArgumentException("Asset name is required.", nameof(assetName));
        AssetName = assetName;
        Bundle = bundle;
        Package = package;
    }

    public string AssetName { get; }
    public AssetBundle? Bundle { get; }
    public string? Package { get; }
    public string KeyName => Package is null ? AssetName : $"avares://{Package}/{AssetName.TrimStart('/')}";

    public override async ValueTask<AssetBundleImageKey> ObtainKey(ImageConfiguration configuration)
    {
        var bundle = Bundle ?? configuration.Bundle ?? PlatformAssetBundle.Root;
        double? dpr = configuration.DevicePixelRatio;
        if (!dpr.HasValue)
        {
            return new AssetBundleImageKey(bundle, KeyName, NaturalResolution);
        }

        var variants = await bundle.ListAssetsAsync(KeyName).ConfigureAwait(false);
        var candidates = new SortedDictionary<double, string>();
        candidates[NaturalResolution] = KeyName;
        foreach (string variant in variants)
        {
            if (TryParseVariantScale(KeyName, variant, out double scale))
            {
                candidates[scale] = variant;
            }
        }

        double selected = FindBestVariant(candidates.Keys.ToArray(), dpr.Value);
        return new AssetBundleImageKey(bundle, candidates[selected], selected);
    }

    internal static double FindBestVariant(IReadOnlyList<double> sortedCandidates, double value)
    {
        if (sortedCandidates.Count == 0) return NaturalResolution;
        if (sortedCandidates.Contains(value)) return value;
        double lower = sortedCandidates.Where(candidate => candidate < value).LastOrDefault(double.NaN);
        double upper = sortedCandidates.FirstOrDefault(candidate => candidate > value, double.NaN);
        if (double.IsNaN(lower)) return upper;
        if (double.IsNaN(upper)) return lower;
        return value < LowDprLimit || value > (lower + upper) / 2.0 ? upper : lower;
    }

    private static bool TryParseVariantScale(string keyName, string candidate, out double scale)
    {
        scale = 0;
        string fileName = IOPath.GetFileName(keyName);
        if (!candidate.EndsWith(fileName, StringComparison.OrdinalIgnoreCase)) return false;
        string[] segments = candidate.Replace('\\', '/').Split('/');
        if (segments.Length < 2) return false;
        string density = segments[^2];
        return density.EndsWith('x')
               && double.TryParse(density[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out scale)
               && scale > 0;
    }

    public bool Equals(AssetImage? other)
    {
        return other is not null && KeyName == other.KeyName && Equals(Bundle, other.Bundle);
    }

    public override bool Equals(object? obj) => Equals(obj as AssetImage);
    public override int GetHashCode() => HashCode.Combine(KeyName, Bundle);

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "AssetImage")}(bundle: {Bundle?.ToString() ?? "null"}, "
        + $"name: \"{KeyName}\")";
}

/// <summary>Configures the behavior for <see cref="ResizeImage"/>.</summary>
public enum ResizeImagePolicy
{
    /// <summary>
    /// Sizes the image to the exact width and height specified by <see cref="ResizeImage.Width"/> and
    /// <see cref="ResizeImage.Height"/>, which may change its aspect ratio.
    /// </summary>
    Exact,

    /// <summary>
    /// Scales the image as necessary to ensure that it fits within the bounding box specified by
    /// <see cref="ResizeImage.Width"/> and <see cref="ResizeImage.Height"/> while maintaining its aspect ratio.
    /// </summary>
    Fit,
}

public class ResizeImageKey : IEquatable<ResizeImageKey>
{
    internal ResizeImageKey(
        object providerCacheKey,
        ResizeImagePolicy policy,
        int? width,
        int? height,
        bool allowUpscaling)
    {
        ProviderCacheKey = providerCacheKey;
        Policy = policy;
        Width = width;
        Height = height;
        AllowUpscaling = allowUpscaling;
    }

    internal object ProviderCacheKey { get; }
    internal ResizeImagePolicy Policy { get; }
    internal int? Width { get; }
    internal int? Height { get; }
    internal bool AllowUpscaling { get; }

    public bool Equals(ResizeImageKey? other)
    {
        return other is not null
               && Equals(ProviderCacheKey, other.ProviderCacheKey)
               && Policy == other.Policy
               && Width == other.Width
               && Height == other.Height
               && AllowUpscaling == other.AllowUpscaling;
    }

    public override bool Equals(object? obj) => Equals(obj as ResizeImageKey);
    public override int GetHashCode() => HashCode.Combine(ProviderCacheKey, Policy, Width, Height, AllowUpscaling);
}

public class ResizeImage : ImageProvider<ResizeImageKey>, IEquatable<ResizeImage>
{
    public ResizeImage(
        ImageProvider imageProvider,
        int? width = null,
        int? height = null,
        ResizeImagePolicy policy = ResizeImagePolicy.Exact,
        bool allowUpscaling = false,
        bool useLogicalSize = false)
    {
        DebugAssertions.Assert(width is not null || height is not null, "ResizeImage requires a width or a height.");

        ImageProvider = imageProvider ?? throw new ArgumentNullException(nameof(imageProvider));
        Width = width;
        Height = height;
        Policy = policy;
        AllowUpscaling = allowUpscaling;
        UseLogicalSize = useLogicalSize;
    }

    public ImageProvider ImageProvider { get; }
    public int? Width { get; }
    public int? Height { get; }

    /// <summary>The policy that determines how <see cref="Width"/> and <see cref="Height"/> are interpreted.</summary>
    public ResizeImagePolicy Policy { get; }

    public bool AllowUpscaling { get; }

    /// <summary>
    /// Whether <see cref="Width"/> and <see cref="Height"/> are logical pixels, multiplied by
    /// <see cref="ImageConfiguration.DevicePixelRatio"/> (1.0 when it is null) and rounded up when the image is
    /// resolved, instead of physical pixels.
    /// </summary>
    public bool UseLogicalSize { get; }

    public static ImageProvider ResizeIfNeeded(
        int? cacheWidth,
        int? cacheHeight,
        ImageProvider provider,
        bool useLogicalSize = false)
    {
        return cacheWidth.HasValue || cacheHeight.HasValue
            ? new ResizeImage(provider, cacheWidth, cacheHeight, useLogicalSize: useLogicalSize)
            : provider;
    }

    public override async ValueTask<ResizeImageKey> ObtainKey(ImageConfiguration configuration)
    {
        double devicePixelRatio = UseLogicalSize ? configuration.DevicePixelRatio ?? 1.0 : 1.0;
        return new ResizeImageKey(
            providerCacheKey: await ImageProvider.ObtainKeyObject(configuration).ConfigureAwait(false),
            policy: Policy,
            width: Width is { } width ? (int)Math.Ceiling(width * devicePixelRatio) : null,
            height: Height is { } height ? (int)Math.Ceiling(height * devicePixelRatio) : null,
            allowUpscaling: AllowUpscaling);
    }

    protected override ImageStreamCompleter LoadImage(ResizeImageKey key, ImageDecoderCallback decode)
    {
        Task<Codec> DecodeResize(ImmutableBuffer buffer, TargetImageSizeCallback? getTargetSize = null)
        {
            if (Foundation.Constants.KDebugMode && getTargetSize is not null)
            {
                throw new Foundation.AssertionError(
                    "ResizeImage cannot be composed with another ImageProvider that applies getTargetSize.");
            }

            return decode(
                buffer,
                (intrinsicWidth, intrinsicHeight) => GetTargetSize(key, intrinsicWidth, intrinsicHeight));
        }

        ImageStreamCompleter completer = ImageProvider.LoadImageWithDecoder(key.ProviderCacheKey, DecodeResize);
        if (!Foundation.Constants.KReleaseMode)
        {
            completer.DebugLabel = $"{completer.DebugLabel} - Resized({key.Width}×{key.Height})";
        }

        completer.AddEphemeralErrorListener((_, _) =>
            EventLoop.ScheduleMicrotask(() => ImageCache.Shared.Evict(key)));
        return completer;
    }

    private TargetImageSize GetTargetSize(ResizeImageKey key, int intrinsicWidth, int intrinsicHeight)
    {
        if (Policy == ResizeImagePolicy.Exact)
        {
            int? exactWidth = key.Width;
            int? exactHeight = key.Height;
            if (!AllowUpscaling)
            {
                if (exactWidth > intrinsicWidth)
                {
                    exactWidth = intrinsicWidth;
                }

                if (exactHeight > intrinsicHeight)
                {
                    exactHeight = intrinsicHeight;
                }
            }

            return new TargetImageSize(exactWidth, exactHeight);
        }

        double aspectRatio = (double)intrinsicWidth / intrinsicHeight;
        int maxWidth = key.Width ?? intrinsicWidth;
        int maxHeight = key.Height ?? intrinsicHeight;
        int targetWidth = intrinsicWidth;
        int targetHeight = intrinsicHeight;

        if (targetWidth > maxWidth)
        {
            targetWidth = maxWidth;
            targetHeight = (int)(targetWidth / aspectRatio);
        }

        if (targetHeight > maxHeight)
        {
            targetHeight = maxHeight;
            targetWidth = (int)Math.Floor(targetHeight * aspectRatio);
        }

        if (AllowUpscaling)
        {
            if (key.Width is not { } width)
            {
                targetHeight = key.Height!.Value;
                targetWidth = (int)Math.Floor(targetHeight * aspectRatio);
            }
            else if (key.Height is null)
            {
                targetWidth = width;
                targetHeight = (int)(targetWidth / aspectRatio);
            }
            else
            {
                int derivedMaxWidth = (int)Math.Floor(maxHeight * aspectRatio);
                int derivedMaxHeight = (int)(maxWidth / aspectRatio);
                targetWidth = Math.Min(maxWidth, derivedMaxWidth);
                targetHeight = Math.Min(maxHeight, derivedMaxHeight);
            }
        }

        return new TargetImageSize(targetWidth, targetHeight);
    }

    public bool Equals(ResizeImage? other)
    {
        return other is not null
               && Equals(ImageProvider, other.ImageProvider)
               && Width == other.Width
               && Height == other.Height
               && Policy == other.Policy
               && AllowUpscaling == other.AllowUpscaling
               && UseLogicalSize == other.UseLogicalSize;
    }

    public override bool Equals(object? obj) => Equals(obj as ResizeImage);
    public override int GetHashCode() =>
        HashCode.Combine(ImageProvider, Width, Height, Policy, AllowUpscaling, UseLogicalSize);
}
