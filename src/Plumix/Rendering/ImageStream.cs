using System.Diagnostics;
using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/painting/image_stream.dart

public delegate void ImageListener(ImageInfo image, bool synchronousCall);
public delegate void ImageChunkListener(ImageChunkEvent @event);
public delegate void ImageErrorListener(Exception exception, StackTrace? stackTrace);

public sealed record ImageChunkEvent : IDiagnosticable
{
    public ImageChunkEvent(long cumulativeBytesLoaded, long? expectedTotalBytes)
    {
        if (cumulativeBytesLoaded < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cumulativeBytesLoaded));
        }

        if (expectedTotalBytes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expectedTotalBytes));
        }

        CumulativeBytesLoaded = cumulativeBytesLoaded;
        ExpectedTotalBytes = expectedTotalBytes;
    }

    public long CumulativeBytesLoaded { get; }
    public long? ExpectedTotalBytes { get; }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<long?>("cumulativeBytesLoaded", CumulativeBytesLoaded));
        properties.Add(new DiagnosticsProperty<long?>("expectedTotalBytes", ExpectedTotalBytes));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public sealed record ImageStreamListener(
    ImageListener OnImage,
    ImageChunkListener? OnChunk = null,
    ImageErrorListener? OnError = null,
    bool ReportErrors = true);

public class ImageInfo : IDisposable
{
    private int _disposed;

    /// <summary>Takes ownership of <paramref name="image"/>: disposing the info disposes the handle.</summary>
    public ImageInfo(RasterImage image, double scale = 1.0, string? debugLabel = null)
    {
        Image = image ?? throw new ArgumentNullException(nameof(image));
        Scale = scale;
        DebugLabel = debugLabel;
        FoundationDebug.DebugMaybeDispatchCreated("painting", "ImageInfo", this);
    }

    public RasterImage Image { get; }
    public double Scale { get; }
    public string? DebugLabel { get; }
    public long SizeBytes => checked((long)Image.Width * Image.Height * 4L);

    public virtual ImageInfo Clone() => new(Image.Clone(), Scale, DebugLabel);

    public bool IsCloneOf(ImageInfo other)
    {
        return Image.IsCloneOf(other.Image)
               && Scale.Equals(other.Scale)
               && string.Equals(DebugLabel, other.DebugLabel, StringComparison.Ordinal);
    }

    public virtual void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            Image.Dispose();
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }
    }

    public override string ToString() =>
        $"{(DebugLabel is null ? string.Empty : $"{DebugLabel} ")}{Image} @ "
        + $"{FoundationDebug.DebugFormatDouble(Scale)}x";

    public override int GetHashCode() => HashCode.Combine(Image, Scale, DebugLabel);

    public override bool Equals(object? obj) =>
        obj is ImageInfo other
        && other.GetType() == GetType()
        && Equals(other.Image, Image)
        && other.Scale.Equals(Scale)
        && other.DebugLabel == DebugLabel;
}

public class ImageStream : IDiagnosticable
{
    private ImageStreamCompleter? _completer;
    private List<ImageStreamListener>? _listeners;

    public ImageStreamCompleter? Completer => _completer;
    public object Key => (object?)_completer ?? this;

    public void SetCompleter(ImageStreamCompleter value)
    {
        DebugAssertions.Assert(_completer is null, "The stream has a completer already.");
        _completer = value ?? throw new ArgumentNullException(nameof(value));
        if (_listeners is null)
        {
            return;
        }

        var initialListeners = _listeners;
        _listeners = null;
        _completer.AddingInitialListeners = true;
        try
        {
            foreach (var listener in initialListeners)
            {
                _completer.AddListener(listener);
            }
        }
        finally
        {
            _completer.AddingInitialListeners = false;
        }
    }

    public void AddListener(ImageStreamListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (_completer is not null)
        {
            _completer.AddListener(listener);
            return;
        }

        _listeners ??= [];
        _listeners.Add(listener);
    }

    public void RemoveListener(ImageStreamListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (_completer is not null)
        {
            _completer.RemoveListener(listener);
            return;
        }

        _listeners?.Remove(listener);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ObjectFlagProperty<ImageStreamCompleter>(
            "completer",
            _completer,
            ifPresent: _completer is null ? null : Diagnostics.DescribeIdentity(_completer),
            ifNull: "unresolved"));
        properties.Add(new ObjectFlagProperty<IReadOnlyList<ImageStreamListener>>(
            "listeners",
            _listeners,
            ifPresent: $"{_listeners?.Count} listener{(_listeners?.Count == 1 ? string.Empty : "s")}",
            ifNull: "no listeners",
            level: _completer != null ? DiagnosticLevel.Hidden : DiagnosticLevel.Info));
        _completer?.DebugFillProperties(properties);
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class ImageStreamCompleterHandle : IDisposable
{
    private ImageStreamCompleter? _completer;

    internal ImageStreamCompleterHandle(ImageStreamCompleter completer)
    {
        _completer = completer;
        completer.AddKeepAliveHandle();
        FoundationDebug.DebugMaybeDispatchCreated("painting", "ImageStreamCompleterHandle", this);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _completer, null) is { } completer)
        {
            completer.RemoveKeepAliveHandle();
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }
    }
}

public abstract class ImageStreamCompleter : IDiagnosticable
{
    private readonly List<ImageStreamListener> _listeners = [];
    private readonly List<ImageErrorListener> _ephemeralErrorListeners = [];
    private readonly List<Action> _lastListenerRemovedCallbacks = [];
    private ImageInfo? _currentImage;
    private FlutterErrorDetails? _currentError;
    private StackTrace? _currentErrorStack;
    private int _keepAliveHandles;
    private bool _disposed;
    private bool _hadErrorListener;

    internal static event ImageErrorListener? UnhandledError;

    public string? DebugLabel { get; set; }
    public bool HasListeners => _listeners.Count > 0;
    internal bool IsDisposed => _disposed;
    internal bool AddingInitialListeners { get; set; }
    protected ImageInfo? CurrentImage => _currentImage;

    public virtual void AddListener(ImageStreamListener listener)
    {
        CheckNotDisposed();

        // Track that a listener opted out of error reporting.
        if (!listener.ReportErrors)
        {
            _hadErrorListener = true;
        }

        _listeners.Add(listener);
        if (_currentImage is not null)
        {
            try
            {
                listener.OnImage(_currentImage.Clone(), synchronousCall: !AddingInitialListeners);
            }
            catch (Exception exception)
            {
                ReportError(exception, new StackTrace(exception, true),
                    context: new ErrorDescription("by a synchronously-called image listener"));
            }
        }

        if (_currentError is { } error && listener.OnError is not null)
        {
            CallErrorListener(listener.OnError, error);
        }
    }

    public virtual void RemoveListener(ImageStreamListener listener)
    {
        CheckNotDisposed();
        _listeners.Remove(listener);
        if (_listeners.Count != 0)
        {
            return;
        }

        var callbacks = _lastListenerRemovedCallbacks.ToArray();
        foreach (var callback in callbacks)
        {
            callback();
        }

        _lastListenerRemovedCallbacks.Clear();
        MaybeDispose();
    }

    public void AddEphemeralErrorListener(ImageErrorListener listener)
    {
        CheckNotDisposed();
        if (_currentError is { } error)
        {
            CallErrorListener(listener, error);
        }
        else if (_currentImage is null)
        {
            _ephemeralErrorListeners.Add(listener);
        }
    }

    public ImageStreamCompleterHandle KeepAlive()
    {
        CheckNotDisposed();
        return new ImageStreamCompleterHandle(this);
    }

    public void AddOnLastListenerRemovedCallback(Action callback)
    {
        CheckNotDisposed();
        _lastListenerRemovedCallbacks.Add(callback);
    }

    public void RemoveOnLastListenerRemovedCallback(Action callback)
    {
        CheckNotDisposed();
        _lastListenerRemovedCallbacks.Remove(callback);
    }

    public void MaybeDispose()
    {
        if (_disposed || _listeners.Count > 0 || _keepAliveHandles > 0)
        {
            return;
        }

        _ephemeralErrorListeners.Clear();
        _currentImage?.Dispose();
        _currentImage = null;
        _disposed = true;
        OnDisposed();
    }

    protected virtual void OnDisposed()
    {
    }

    protected void SetImage(ImageInfo image)
    {
        CheckNotDisposed();
        _currentImage?.Dispose();
        _currentImage = image;
        _ephemeralErrorListeners.Clear();

        foreach (var listener in _listeners.ToArray())
        {
            try
            {
                listener.OnImage(image.Clone(), synchronousCall: false);
            }
            catch (Exception exception)
            {
                ReportError(exception, new StackTrace(exception, true),
                    context: new ErrorDescription("by an image listener"));
            }
        }
    }

    public void ReportError(
        Exception exception,
        StackTrace? stackTrace = null,
        DiagnosticsNode? context = null,
        InformationCollector? informationCollector = null,
        bool silent = false)
    {
        ArgumentNullException.ThrowIfNull(exception);
        _currentError = new FlutterErrorDetails(exception, library: "image resource service",
            stack: stackTrace?.ToString(), context: context,
            informationCollector: informationCollector, silent: silent);
        _currentErrorStack = stackTrace;
        var errorListeners = _listeners
            .Select(listener => listener.OnError)
            .Where(listener => listener is not null)
            .Cast<ImageErrorListener>()
            .Concat(_ephemeralErrorListeners)
            .ToArray();
        _ephemeralErrorListeners.Clear();

        bool handled = false;
        foreach (var listener in errorListeners)
        {
            try
            {
                listener(exception, stackTrace);
                handled = true;
            }
            catch (Exception newException)
            {
                if (!ReferenceEquals(newException, exception))
                {
                    FlutterError.ReportError(new FlutterErrorDetails(
                        exception: newException,
                        library: "image resource service",
                        context: new ErrorDescription("when reporting an error to an image listener"),
                        stack: newException.StackTrace));
                }
            }
        }

        if (!handled)
        {
            // If a listener with ReportErrors = false was previously registered, the error was
            // intended to be handled; skip reporting it after the widget is disposed.
            if (_hadErrorListener)
            {
                return;
            }

            UnhandledError?.Invoke(exception, stackTrace);
            FlutterError.ReportError(_currentError);
        }
    }

    private void CallErrorListener(ImageErrorListener listener, FlutterErrorDetails error)
    {
        try
        {
            listener((Exception)error.Exception, _currentErrorStack);
        }
        catch (Exception exception)
        {
            if (!ReferenceEquals(exception, error.Exception))
            {
                FlutterError.ReportError(new FlutterErrorDetails(exception, library: "image resource service",
                    context: new ErrorDescription("by a synchronously-called image error listener"),
                    stack: exception.StackTrace));
            }
        }
    }

    public void ReportImageChunkEvent(ImageChunkEvent @event)
    {
        CheckNotDisposed();
        foreach (var listener in _listeners.ToArray())
        {
            listener.OnChunk?.Invoke(@event);
        }
    }

    internal void AddKeepAliveHandle()
    {
        CheckNotDisposed();
        _keepAliveHandles++;
    }

    internal void RemoveKeepAliveHandle()
    {
        if (_keepAliveHandles <= 0)
        {
            return;
        }

        _keepAliveHandles--;
        MaybeDispose();
    }

    private void CheckNotDisposed()
    {
        if (_disposed)
        {
            throw new InvalidOperationException(
                "Stream has been disposed.\n"
                + "An ImageStream is considered disposed once at least one listener has "
                + "been added and subsequently all listeners have been removed and no "
                + "handles are outstanding from the keepAlive method.\n"
                + "To resolve this error, maintain at least one listener on the stream, "
                + "or create an ImageStreamCompleterHandle from the keepAlive "
                + "method, or create a new stream for the image.");
        }
    }

    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<ImageInfo?>(
            "current", _currentImage, ifNull: "unresolved", showName: false));
        properties.Add(new ObjectFlagProperty<List<ImageStreamListener>>(
            "listeners",
            _listeners,
            ifPresent: $"{_listeners.Count} listener{(_listeners.Count == 1 ? string.Empty : "s")}"));
        properties.Add(new ObjectFlagProperty<List<ImageErrorListener>>(
            "ephemeralErrorListeners",
            _ephemeralErrorListeners,
            ifPresent: $"{_ephemeralErrorListeners.Count} ephemeralErrorListener"
                       + (_ephemeralErrorListeners.Count == 1 ? string.Empty : "s")));
        properties.Add(new FlagProperty("disposed", value: _disposed, ifTrue: "<disposed>"));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class OneFrameImageStreamCompleter : ImageStreamCompleter
{
    public OneFrameImageStreamCompleter(Task<ImageInfo> image, string? debugLabel = null)
    {
        DebugLabel = debugLabel;
        EventLoop.RunAsync(() => CompleteAsync(image ?? throw new ArgumentNullException(nameof(image))));
    }

    private async Task CompleteAsync(Task<ImageInfo> image)
    {
        await Task.Yield();
        try
        {
            SetImage(await image);
        }
        catch (Exception exception)
        {
            ReportError(exception, new StackTrace(exception, fNeedFileInfo: true));
        }
    }
}
