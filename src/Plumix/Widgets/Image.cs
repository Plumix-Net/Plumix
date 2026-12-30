using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity sources:
// - flutter/packages/flutter/lib/src/widgets/image.dart (Image)
// - flutter/packages/flutter/lib/src/widgets/basic.dart (RawImage)

public delegate Widget ImageFrameBuilder(
    BuildContext context,
    Widget child,
    int? frame,
    bool wasSynchronouslyLoaded);

public delegate Widget ImageLoadingBuilder(
    BuildContext context,
    Widget child,
    ImageChunkEvent? loadingProgress);

public delegate Widget ImageErrorWidgetBuilder(
    BuildContext context,
    Exception error,
    System.Diagnostics.StackTrace? stackTrace);

public class Image : StatefulWidget
{
    public Image(
        ImageProvider image,
        ImageFrameBuilder? frameBuilder = null,
        ImageLoadingBuilder? loadingBuilder = null,
        ImageErrorWidgetBuilder? errorBuilder = null,
        string? semanticLabel = null,
        bool excludeFromSemantics = false,
        double? width = null,
        double? height = null,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool gaplessPlayback = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        Key? key = null) : base(key)
    {
        ImageProvider = image ?? throw new ArgumentNullException(nameof(image));
        FrameBuilder = frameBuilder;
        LoadingBuilder = loadingBuilder;
        ErrorBuilder = errorBuilder;
        SemanticLabel = semanticLabel;
        ExcludeFromSemantics = excludeFromSemantics;
        Width = width;
        Height = height;
        Color = color;
        Opacity = opacity;
        ColorBlendMode = colorBlendMode;
        Fit = fit;
        Alignment = alignment;
        Repeat = repeat;
        CenterSlice = centerSlice;
        MatchTextDirection = matchTextDirection;
        GaplessPlayback = gaplessPlayback;
        IsAntiAlias = isAntiAlias;
        FilterQuality = filterQuality;
    }

    public ImageProvider ImageProvider { get; }
    public ImageFrameBuilder? FrameBuilder { get; }
    public ImageLoadingBuilder? LoadingBuilder { get; }
    public ImageErrorWidgetBuilder? ErrorBuilder { get; }
    public string? SemanticLabel { get; }
    public bool ExcludeFromSemantics { get; }
    public double? Width { get; }
    public double? Height { get; }
    public Color? Color { get; }
    public IValueListenable<double>? Opacity { get; }
    public BlendMode? ColorBlendMode { get; }
    public BoxFit? Fit { get; }
    public AlignmentGeometry Alignment { get; }
    public ImageRepeat Repeat { get; }
    public Rect? CenterSlice { get; }
    public bool MatchTextDirection { get; }
    public bool GaplessPlayback { get; }
    public bool IsAntiAlias { get; }
    public FilterQuality FilterQuality { get; }

    public static Image Network(
        string source,
        double scale = 1.0,
        IReadOnlyDictionary<string, string>? headers = null,
        int? cacheWidth = null,
        int? cacheHeight = null,
        ImageFrameBuilder? frameBuilder = null,
        ImageLoadingBuilder? loadingBuilder = null,
        ImageErrorWidgetBuilder? errorBuilder = null,
        string? semanticLabel = null,
        bool excludeFromSemantics = false,
        double? width = null,
        double? height = null,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool gaplessPlayback = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        bool useLogicalCacheSize = false,
        Key? key = null)
    {
        DebugCheckCacheDimensions(cacheWidth, cacheHeight);
        return new Image(
            image: ResizeImage.ResizeIfNeeded(
                cacheWidth,
                cacheHeight,
                new NetworkImage(source, scale, headers),
                useLogicalSize: useLogicalCacheSize),
            frameBuilder: frameBuilder,
            loadingBuilder: loadingBuilder,
            errorBuilder: errorBuilder,
            semanticLabel: semanticLabel,
            excludeFromSemantics: excludeFromSemantics,
            width: width,
            height: height,
            color: color,
            opacity: opacity,
            colorBlendMode: colorBlendMode,
            fit: fit,
            alignment: alignment,
            repeat: repeat,
            centerSlice: centerSlice,
            matchTextDirection: matchTextDirection,
            gaplessPlayback: gaplessPlayback,
            isAntiAlias: isAntiAlias,
            filterQuality: filterQuality,
            key: key);
    }

    public static Image File(
        string filePath,
        double scale = 1.0,
        int? cacheWidth = null,
        int? cacheHeight = null,
        ImageFrameBuilder? frameBuilder = null,
        ImageErrorWidgetBuilder? errorBuilder = null,
        string? semanticLabel = null,
        bool excludeFromSemantics = false,
        double? width = null,
        double? height = null,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool gaplessPlayback = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        bool useLogicalCacheSize = false,
        Key? key = null)
    {
        DebugCheckCacheDimensions(cacheWidth, cacheHeight);
        return new Image(
            image: ResizeImage.ResizeIfNeeded(
                cacheWidth,
                cacheHeight,
                new FileImage(filePath, scale),
                useLogicalSize: useLogicalCacheSize),
            frameBuilder: frameBuilder,
            errorBuilder: errorBuilder,
            semanticLabel: semanticLabel,
            excludeFromSemantics: excludeFromSemantics,
            width: width,
            height: height,
            color: color,
            opacity: opacity,
            colorBlendMode: colorBlendMode,
            fit: fit,
            alignment: alignment,
            repeat: repeat,
            centerSlice: centerSlice,
            matchTextDirection: matchTextDirection,
            gaplessPlayback: gaplessPlayback,
            isAntiAlias: isAntiAlias,
            filterQuality: filterQuality,
            key: key);
    }

    public static Image Asset(
        string name,
        AssetBundle? bundle = null,
        double? scale = null,
        string? package = null,
        int? cacheWidth = null,
        int? cacheHeight = null,
        ImageFrameBuilder? frameBuilder = null,
        ImageErrorWidgetBuilder? errorBuilder = null,
        string? semanticLabel = null,
        bool excludeFromSemantics = false,
        double? width = null,
        double? height = null,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool gaplessPlayback = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        bool useLogicalCacheSize = false,
        Key? key = null)
    {
        DebugCheckCacheDimensions(cacheWidth, cacheHeight);
        ImageProvider provider = scale.HasValue
            ? new ExactAssetImage(name, scale.Value, bundle, package)
            : new AssetImage(name, bundle, package);
        return new Image(
            image: ResizeImage.ResizeIfNeeded(
                cacheWidth,
                cacheHeight,
                provider,
                useLogicalSize: useLogicalCacheSize),
            frameBuilder: frameBuilder,
            errorBuilder: errorBuilder,
            semanticLabel: semanticLabel,
            excludeFromSemantics: excludeFromSemantics,
            width: width,
            height: height,
            color: color,
            opacity: opacity,
            colorBlendMode: colorBlendMode,
            fit: fit,
            alignment: alignment,
            repeat: repeat,
            centerSlice: centerSlice,
            matchTextDirection: matchTextDirection,
            gaplessPlayback: gaplessPlayback,
            isAntiAlias: isAntiAlias,
            filterQuality: filterQuality,
            key: key);
    }

    public static Image Memory(
        byte[] bytes,
        double scale = 1.0,
        int? cacheWidth = null,
        int? cacheHeight = null,
        ImageFrameBuilder? frameBuilder = null,
        ImageErrorWidgetBuilder? errorBuilder = null,
        string? semanticLabel = null,
        bool excludeFromSemantics = false,
        double? width = null,
        double? height = null,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool gaplessPlayback = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        bool useLogicalCacheSize = false,
        Key? key = null)
    {
        DebugCheckCacheDimensions(cacheWidth, cacheHeight);
        return new Image(
            image: ResizeImage.ResizeIfNeeded(
                cacheWidth,
                cacheHeight,
                new MemoryImage(bytes, scale),
                useLogicalSize: useLogicalCacheSize),
            frameBuilder: frameBuilder,
            errorBuilder: errorBuilder,
            semanticLabel: semanticLabel,
            excludeFromSemantics: excludeFromSemantics,
            width: width,
            height: height,
            color: color,
            opacity: opacity,
            colorBlendMode: colorBlendMode,
            fit: fit,
            alignment: alignment,
            repeat: repeat,
            centerSlice: centerSlice,
            matchTextDirection: matchTextDirection,
            gaplessPlayback: gaplessPlayback,
            isAntiAlias: isAntiAlias,
            filterQuality: filterQuality,
            key: key);
    }

    public override State CreateState() => new ImageState();

    private static void DebugCheckCacheDimensions(int? cacheWidth, int? cacheHeight)
    {
        DebugAssertions.Assert(cacheWidth is null or > 0, "cacheWidth == null || cacheWidth > 0");
        DebugAssertions.Assert(cacheHeight is null or > 0, "cacheHeight == null || cacheHeight > 0");
    }

    private sealed class ImageState : State<Image>, WidgetsBindingObserver
    {
        private ImageStream? _imageStream;
        private ImageInfo? _imageInfo;
        private ImageChunkEvent? _loadingProgress;
        private bool _isListeningToStream;
        private bool _invertColors;
        private int? _frameNumber;
        private bool _wasSynchronouslyLoaded;
        private DisposableBuildContext<State<Image>>? _scrollAwareContext;
        private Exception? _lastException;
        private System.Diagnostics.StackTrace? _lastStack;
        private ImageStreamCompleterHandle? _completerHandle;
        private ImageStreamListener? _imageStreamListener;

        /// True when animations are disabled and the image should not update, such as when
        /// `TickerMode` is disabled or `MediaQueryData.DisableAnimations` is true.
        private bool _isPaused;

        public override void InitState()
        {
            base.InitState();
            WidgetsBinding.Instance.AddObserver(this);
            _scrollAwareContext = new DisposableBuildContext<State<Image>>(this);
        }

        public override void Dispose()
        {
            DebugAssertions.Assert(_imageStream is not null);
            WidgetsBinding.Instance.RemoveObserver(this);
            StopListeningToStream();
            _completerHandle?.Dispose();
            _scrollAwareContext!.Dispose();
            ReplaceImage(info: null);
            base.Dispose();
        }

        public override void DidChangeDependencies()
        {
            UpdateInvertColors();
            ResolveImage();

            _isPaused = !TickerMode.Of(Context) || (MediaQuery.MaybeDisableAnimationsOf(Context) ?? false);

            if (_isPaused && _frameNumber is not null)
            {
                StopListeningToStream(keepStreamAlive: true);
            }
            else
            {
                ListenToStream();
            }

            base.DidChangeDependencies();
        }

        public override void DidUpdateWidget(Image oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (_isListeningToStream && (Widget.LoadingBuilder is null) != (oldWidget.LoadingBuilder is null))
            {
                ImageStreamListener oldListener = GetListener();
                _imageStream!.AddListener(GetListener(recreateListener: true));
                _imageStream.RemoveListener(oldListener);
            }

            if (!Equals(Widget.ImageProvider, oldWidget.ImageProvider))
            {
                ResolveImage();
                ListenToStream();
            }
        }

        public void DidChangeAccessibilityFeatures()
        {
            SetState(UpdateInvertColors);
        }

        public override void Reassemble()
        {
            ResolveImage(); // in case the image cache was flushed
            base.Reassemble();
        }

        private void UpdateInvertColors()
        {
            _invertColors = MediaQuery.MaybeInvertColorsOf(Context)
                ?? SemanticsBinding.Instance.AccessibilityFeatures.InvertColors;
        }

        private void ResolveImage()
        {
            var provider = new ScrollAwareImageProvider(_scrollAwareContext!, Widget.ImageProvider);
            ImageStream newStream = provider.Resolve(ImageConfigurationUtils.CreateLocalImageConfiguration(
                Context,
                size: Widget is { Width: { } width, Height: { } height } ? new Size(width, height) : null));
            UpdateSourceStream(newStream);
        }

        private ImageStreamListener GetListener(bool recreateListener = false)
        {
            if (_imageStreamListener is null || recreateListener)
            {
                _lastException = null;
                _lastStack = null;
                _imageStreamListener = new ImageStreamListener(
                    HandleImageFrame,
                    OnChunk: Widget.LoadingBuilder is null ? null : HandleImageChunk,
                    OnError: Widget.ErrorBuilder is not null || Constants.KDebugMode ? HandleImageError : null,
                    // Only suppress error reporting when errorBuilder is provided.
                    ReportErrors: Widget.ErrorBuilder is null);
            }

            return _imageStreamListener;
        }

        private void HandleImageError(Exception error, System.Diagnostics.StackTrace? stackTrace)
        {
            SetState(() =>
            {
                _lastException = error;
                _lastStack = stackTrace;
            });
            if (Constants.KDebugMode && Widget.ErrorBuilder is null)
            {
                throw error; // Ensures the error message is printed to the console.
            }
        }

        private void HandleImageFrame(ImageInfo imageInfo, bool synchronousCall)
        {
            SetState(() =>
            {
                ReplaceImage(info: imageInfo);
                _loadingProgress = null;
                _lastException = null;
                _lastStack = null;
                _frameNumber = _frameNumber is null ? 0 : _frameNumber + 1;
                _wasSynchronouslyLoaded = _wasSynchronouslyLoaded | synchronousCall;
            });
            if (_isPaused)
            {
                StopListeningToStream(keepStreamAlive: true);
            }
        }

        private void HandleImageChunk(ImageChunkEvent @event)
        {
            DebugAssertions.Assert(Widget.LoadingBuilder is not null);
            SetState(() =>
            {
                _loadingProgress = @event;
                _lastException = null;
                _lastStack = null;
            });
        }

        private void ReplaceImage(ImageInfo? info)
        {
            ImageInfo? oldImageInfo = _imageInfo;
            if (oldImageInfo is not null)
            {
                SchedulerBinding.Instance.AddPostFrameCallback(
                    _ => oldImageInfo.Dispose(),
                    debugLabel: "Image.disposeOldInfo");
            }

            _imageInfo = info;
        }

        // Updates _imageStream to newStream, and moves the stream listener registration from the old
        // stream to the new stream (if a listener was registered).
        private void UpdateSourceStream(ImageStream newStream)
        {
            if (Equals(_imageStream?.Key, newStream.Key))
            {
                return;
            }

            if (_isListeningToStream)
            {
                _imageStream!.RemoveListener(GetListener());
            }

            if (!Widget.GaplessPlayback)
            {
                SetState(() => ReplaceImage(info: null));
            }

            SetState(() =>
            {
                _loadingProgress = null;
                _frameNumber = null;
                _wasSynchronouslyLoaded = false;
            });

            _imageStream = newStream;
            if (_isListeningToStream)
            {
                _imageStream.AddListener(GetListener());
            }
        }

        private void ListenToStream()
        {
            if (_isListeningToStream)
            {
                return;
            }

            _isListeningToStream = true;
            _imageStream!.AddListener(GetListener());
            _completerHandle?.Dispose();
            _completerHandle = null;
        }

        /// Stops listening to the image stream, if this state object has attached a listener.
        ///
        /// If the listener from this state is the last listener on the stream, the stream will be
        /// disposed. To keep the stream alive, set `keepStreamAlive` to true, which creates an
        /// `ImageStreamCompleterHandle` to keep the completer alive and is compatible with the
        /// `TickerMode` being off.
        private void StopListeningToStream(bool keepStreamAlive = false)
        {
            if (!_isListeningToStream)
            {
                return;
            }

            if (keepStreamAlive && _completerHandle is null && _imageStream?.Completer is not null)
            {
                _completerHandle = _imageStream.Completer.KeepAlive();
            }

            // It's almost time to remove the last listener, which triggers the disposal. But before
            // that, add an ephemeral listener to potentially suppress errors: an app that provides an
            // errorBuilder expects the widget to never report errors through FlutterError, and a stream
            // that fails after the disposal has no listener left to suppress them. The ephemeral
            // listener does not hinder the disposal (https://github.com/flutter/flutter/issues/97077).
            if (_imageStream!.Completer is not null && Widget.ErrorBuilder is not null)
            {
                _imageStream.Completer.AddEphemeralErrorListener((_, _) =>
                {
                    // Intentionally blank.
                });
            }

            _imageStream.RemoveListener(GetListener());
            _isListeningToStream = false;
        }

        private static Widget DebugBuildErrorWidget(Exception error)
        {
            return new Stack(
                alignment: Rendering.Alignment.Center,
                children:
                [
                    Positioned.Fill(child: new Placeholder(color: new Color(0xCF8D021F))),
                    new Padding(
                        insets: EdgeInsets.All(4.0),
                        child: new FittedBox(
                            child: new Text(
                                error.ToString(),
                                textAlign: TextAlign.Center,
                                textDirection: TextDirection.Ltr,
                                style: new TextStyle(Shadows: [new Shadow(blurRadius: 1.0)])))),
                ]);
        }

        public override Widget Build(BuildContext context)
        {
            if (_lastException is not null)
            {
                if (Widget.ErrorBuilder is not null)
                {
                    return Widget.ErrorBuilder(context, _lastException, _lastStack);
                }

                if (Constants.KDebugMode)
                {
                    return DebugBuildErrorWidget(_lastException);
                }
            }

            Widget result = new RawImage(
                // Do not clone the image, because RawImage is a stateless wrapper. The image will be
                // disposed by this state object when it is not needed anymore, such as when it is
                // unmounted or when the image stream pushes a new image.
                image: _imageInfo?.Image,
                debugImageLabel: _imageInfo?.DebugLabel,
                width: Widget.Width,
                height: Widget.Height,
                scale: _imageInfo?.Scale ?? 1.0,
                color: Widget.Color,
                opacity: Widget.Opacity,
                colorBlendMode: Widget.ColorBlendMode,
                fit: Widget.Fit,
                alignment: Widget.Alignment,
                repeat: Widget.Repeat,
                centerSlice: Widget.CenterSlice,
                matchTextDirection: Widget.MatchTextDirection,
                invertColors: _invertColors,
                isAntiAlias: Widget.IsAntiAlias,
                filterQuality: Widget.FilterQuality);

            if (!Widget.ExcludeFromSemantics)
            {
                result = new Semantics(
                    container: Widget.SemanticLabel is not null,
                    image: true,
                    label: Widget.SemanticLabel ?? string.Empty,
                    child: result);
            }

            if (Widget.FrameBuilder is not null)
            {
                result = Widget.FrameBuilder(context, result, _frameNumber, _wasSynchronouslyLoaded);
            }

            if (Widget.LoadingBuilder is not null)
            {
                result = Widget.LoadingBuilder(context, result, _loadingProgress);
            }

            return result;
        }

        public override void DebugFillProperties(DiagnosticPropertiesBuilder description)
        {
            base.DebugFillProperties(description);
            description.Add(new DiagnosticsProperty<ImageStream>("stream", _imageStream));
            description.Add(new DiagnosticsProperty<ImageInfo>("pixels", _imageInfo));
            description.Add(new DiagnosticsProperty<ImageChunkEvent>("loadingProgress", _loadingProgress));
            description.Add(new DiagnosticsProperty<int?>("frameNumber", _frameNumber));
            description.Add(new DiagnosticsProperty<bool>("wasSynchronouslyLoaded", _wasSynchronouslyLoaded));
        }
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<ImageProvider?>("image", ImageProvider));
        properties.Add(new DiagnosticsProperty<ImageFrameBuilder?>("frameBuilder", FrameBuilder));
        properties.Add(new DiagnosticsProperty<ImageLoadingBuilder?>("loadingBuilder", LoadingBuilder));
        properties.Add(new DoubleProperty("width", Width, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IValueListenable<double>?>(
            "opacity", Opacity, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BlendMode>(
            "colorBlendMode", ColorBlendMode, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BoxFit>("fit", Fit, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry?>(
            "alignment", Alignment, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<ImageRepeat>("repeat", Repeat, defaultValue: ImageRepeat.NoRepeat));
        properties.Add(new DiagnosticsProperty<Rect?>(
            "centerSlice", CenterSlice, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "matchTextDirection", value: MatchTextDirection, ifTrue: "match text direction"));
        properties.Add(new StringProperty(
            "semanticLabel", SemanticLabel, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool?>("this.excludeFromSemantics", ExcludeFromSemantics));
        properties.Add(new EnumProperty<FilterQuality>("filterQuality", FilterQuality));
    }
}

public class RawImage : LeafRenderObjectWidget
{
    public RawImage(
        RasterImage? image = null,
        string? debugImageLabel = null,
        double? width = null,
        double? height = null,
        double scale = 1.0,
        Color? color = null,
        IValueListenable<double>? opacity = null,
        BlendMode? colorBlendMode = null,
        BoxFit? fit = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        Rect? centerSlice = null,
        bool matchTextDirection = false,
        bool invertColors = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        bool isAntiAlias = false,
        BlendMode blendMode = BlendMode.SrcOver,
        Key? key = null) : base(key)
    {
        Image = image;
        DebugImageLabel = debugImageLabel;
        Width = width;
        Height = height;
        Scale = scale;
        Color = color;
        Opacity = opacity;
        ColorBlendMode = colorBlendMode;
        Fit = fit;
        Alignment = alignment;
        Repeat = repeat;
        CenterSlice = centerSlice;
        MatchTextDirection = matchTextDirection;
        InvertColors = invertColors;
        FilterQuality = filterQuality;
        IsAntiAlias = isAntiAlias;
        BlendMode = blendMode;
    }

    public RasterImage? Image { get; }
    public string? DebugImageLabel { get; }
    public double? Width { get; }
    public double? Height { get; }
    public double Scale { get; }
    public Color? Color { get; }
    public IValueListenable<double>? Opacity { get; }
    public BlendMode? ColorBlendMode { get; }
    public BoxFit? Fit { get; }
    public AlignmentGeometry Alignment { get; }
    public ImageRepeat Repeat { get; }
    public Rect? CenterSlice { get; }
    public bool MatchTextDirection { get; }
    public bool InvertColors { get; }
    public FilterQuality FilterQuality { get; }
    public bool IsAntiAlias { get; }

    /// Combines the image with the destination when painting onto the canvas; forwarded to `paintImage`.
    public BlendMode BlendMode { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        DebugAssertions.Assert(
            (!MatchTextDirection && !Alignment.IsDirectional)
            || WidgetsDebug.DebugCheckHasDirectionality(context));
        DebugCheckImage();
        return new RenderImage(
            image: Image?.Clone(),
            debugImageLabel: DebugImageLabel,
            width: Width,
            height: Height,
            scale: Scale,
            color: Color,
            opacity: Opacity,
            colorBlendMode: ColorBlendMode,
            fit: Fit,
            alignment: Alignment,
            repeat: Repeat,
            centerSlice: CenterSlice,
            matchTextDirection: MatchTextDirection,
            textDirection: MatchTextDirection || Alignment.IsDirectional ? Directionality.Of(context) : null,
            invertColors: InvertColors,
            isAntiAlias: IsAntiAlias,
            filterQuality: FilterQuality,
            blendMode: BlendMode);
    }

    private void DebugCheckImage() => DebugAssertions.Assert(
        Image?.DebugGetOpenHandleStackTraces() is not { Count: 0 },
        "Creator of a RawImage disposed of the image when the RawImage still needed it.");

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        DebugCheckImage();
        var image = (RenderImage)renderObject;
        image.Image = Image?.Clone();
        image.DebugImageLabel = DebugImageLabel;
        image.Width = Width;
        image.Height = Height;
        image.Scale = Scale;
        image.Color = Color;
        image.Opacity = Opacity;
        image.ColorBlendMode = ColorBlendMode;
        image.Fit = Fit;
        image.Alignment = Alignment;
        image.Repeat = Repeat;
        image.CenterSlice = CenterSlice;
        image.MatchTextDirection = MatchTextDirection;
        image.TextDirection = MatchTextDirection || Alignment.IsDirectional ? Directionality.Of(context) : null;
        image.InvertColors = InvertColors;
        image.IsAntiAlias = IsAntiAlias;
        image.FilterQuality = FilterQuality;
        image.BlendMode = BlendMode;
    }

    public override void DidUnmountRenderObject(RenderObject renderObject)
    {
        // Have the render object dispose its image handle.
        ((RenderImage)renderObject).Image = null;
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<RasterImage?>("image", Image));
        properties.Add(new DoubleProperty("width", Width, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("scale", Scale, defaultValue: 1.0));
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IValueListenable<double>?>(
            "opacity", Opacity, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BlendMode>(
            "colorBlendMode", ColorBlendMode, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BoxFit>("fit", Fit, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry?>(
            "alignment", Alignment, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<ImageRepeat>("repeat", Repeat, defaultValue: ImageRepeat.NoRepeat));
        properties.Add(new DiagnosticsProperty<Rect?>(
            "centerSlice", CenterSlice, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "matchTextDirection", value: MatchTextDirection, ifTrue: "match text direction"));
        properties.Add(new DiagnosticsProperty<bool?>("invertColors", InvertColors));
        properties.Add(new EnumProperty<FilterQuality>("filterQuality", FilterQuality));
        properties.Add(new EnumProperty<BlendMode>("blendMode", BlendMode, defaultValue: BlendMode.SrcOver));
    }
}
