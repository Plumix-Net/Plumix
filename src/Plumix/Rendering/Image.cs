using Plumix.Foundation;
using Plumix.UI;
using Plumix.Painting;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/image.dart

public class RenderImage : RenderBox
{
    private RasterImage? _image;
    private double? _width;
    private double? _height;
    private double _scale;
    private Color? _color;
    private IValueListenable<double>? _opacity;
    private BlendMode? _colorBlendMode;
    private BoxFit? _fit;
    private AlignmentGeometry _alignment;
    private ImageRepeat _repeat;
    private Rect? _centerSlice;
    private bool _matchTextDirection;
    private TextDirection? _textDirection;
    private bool _invertColors;
    private bool _isAntiAlias;
    private FilterQuality _filterQuality;
    private BlendMode _blendMode;
    private Alignment? _resolvedAlignment;
    private bool? _flipHorizontally;

    public RenderImage(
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
        TextDirection? textDirection = null,
        bool invertColors = false,
        bool isAntiAlias = false,
        FilterQuality filterQuality = FilterQuality.Medium,
        BlendMode blendMode = BlendMode.SrcOver)
    {
        _image = image;
        DebugImageLabel = debugImageLabel;
        _width = width;
        _height = height;
        _scale = scale;
        _color = color;
        _opacity = opacity;
        _colorBlendMode = colorBlendMode;
        _fit = fit;
        _alignment = alignment;
        _repeat = repeat;
        _centerSlice = centerSlice;
        _matchTextDirection = matchTextDirection;
        _textDirection = textDirection;
        _invertColors = invertColors;
        _isAntiAlias = isAntiAlias;
        _filterQuality = filterQuality;
        _blendMode = blendMode;
    }

    public RasterImage? Image
    {
        get => _image;
        set
        {
            if (ReferenceEquals(_image, value))
            {
                return;
            }

            // If we get a clone of our image, it's the same underlying native data -
            // dispose of the new clone and return early.
            if (value is not null && _image is not null && value.IsCloneOf(_image))
            {
                value.Dispose();
                return;
            }

            bool sizeChanged = _image?.Width != value?.Width || _image?.Height != value?.Height;
            _image?.Dispose();
            _image = value;
            MarkNeedsPaint();
            if (sizeChanged && (!_width.HasValue || !_height.HasValue))
            {
                MarkNeedsLayout();
            }
        }
    }

    public string? DebugImageLabel { get; set; }

    public double? Width
    {
        get => _width;
        set
        {
            if (_width == value)
            {
                return;
            }

            _width = value;
            MarkNeedsLayout();
        }
    }

    public double? Height
    {
        get => _height;
        set
        {
            if (_height == value)
            {
                return;
            }

            _height = value;
            MarkNeedsLayout();
        }
    }

    public double Scale
    {
        get => _scale;
        set
        {
            if (_scale.Equals(value))
            {
                return;
            }

            _scale = value;
            MarkNeedsLayout();
        }
    }

    public Color? Color
    {
        get => _color;
        set
        {
            if (_color == value)
            {
                return;
            }

            _color = value;
            MarkNeedsPaint();
        }
    }

    public IValueListenable<double>? Opacity
    {
        get => _opacity;
        set
        {
            if (ReferenceEquals(_opacity, value))
            {
                return;
            }

            if (Attached)
            {
                _opacity?.RemoveListener(HandleOpacityChanged);
            }

            _opacity = value;
            if (Attached)
            {
                _opacity?.AddListener(HandleOpacityChanged);
            }
        }
    }

    public BlendMode? ColorBlendMode
    {
        get => _colorBlendMode;
        set
        {
            if (_colorBlendMode == value)
            {
                return;
            }

            _colorBlendMode = value;
            MarkNeedsPaint();
        }
    }

    public BoxFit? Fit
    {
        get => _fit;
        set
        {
            if (_fit == value)
            {
                return;
            }

            _fit = value;
            MarkNeedsPaint();
        }
    }

    public AlignmentGeometry Alignment
    {
        get => _alignment;
        set
        {
            if (_alignment == value)
            {
                return;
            }

            _alignment = value;
            MarkNeedsResolution();
        }
    }

    public ImageRepeat Repeat
    {
        get => _repeat;
        set
        {
            if (_repeat == value)
            {
                return;
            }

            _repeat = value;
            MarkNeedsPaint();
        }
    }

    public Rect? CenterSlice
    {
        get => _centerSlice;
        set
        {
            if (_centerSlice == value)
            {
                return;
            }

            _centerSlice = value;
            MarkNeedsPaint();
        }
    }

    public bool MatchTextDirection
    {
        get => _matchTextDirection;
        set
        {
            if (_matchTextDirection == value)
            {
                return;
            }

            _matchTextDirection = value;
            MarkNeedsResolution();
        }
    }

    public TextDirection? TextDirection
    {
        get => _textDirection;
        set
        {
            if (_textDirection == value)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsResolution();
        }
    }

    public bool InvertColors
    {
        get => _invertColors;
        set
        {
            if (_invertColors == value)
            {
                return;
            }

            _invertColors = value;
            MarkNeedsPaint();
        }
    }

    public bool IsAntiAlias
    {
        get => _isAntiAlias;
        set
        {
            if (_isAntiAlias == value)
            {
                return;
            }

            _isAntiAlias = value;
            MarkNeedsPaint();
        }
    }

    /// <summary>
    /// Combines the image with the destination when painting onto the canvas; forwarded to <c>paintImage</c>.
    /// </summary>
    public BlendMode BlendMode
    {
        get => _blendMode;
        set
        {
            if (value == _blendMode)
            {
                return;
            }

            _blendMode = value;
            MarkNeedsPaint();
        }
    }

    public FilterQuality FilterQuality
    {
        get => _filterQuality;
        set
        {
            if (_filterQuality == value)
            {
                return;
            }

            _filterQuality = value;
            MarkNeedsPaint();
        }
    }

    protected override void PerformLayout()
    {
        Size = SizeForConstraints(Constraints);
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        return !_width.HasValue && !_height.HasValue
            ? 0.0
            : SizeForConstraints(BoxConstraints.TightForFinite(height: height)).Width;
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        return SizeForConstraints(BoxConstraints.TightForFinite(height: height)).Width;
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        return !_width.HasValue && !_height.HasValue
            ? 0.0
            : SizeForConstraints(BoxConstraints.TightForFinite(width: width)).Height;
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        return SizeForConstraints(BoxConstraints.TightForFinite(width: width)).Height;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) => SizeForConstraints(constraints);

    protected override bool HitTestSelf(Offset position) => true;

    protected override void OnAttach()
    {
        base.OnAttach();
        _opacity?.AddListener(HandleOpacityChanged);
    }

    protected override void OnDetach()
    {
        _opacity?.RemoveListener(HandleOpacityChanged);
        base.OnDetach();
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        if (_image is null)
        {
            return;
        }

        Resolve();
        ColorFilter? colorFilter = _color != null
            ? new ColorFilter.Mode(_color!, _colorBlendMode ?? BlendMode.SrcIn)
            : null;
        ImagePainting.PaintImage(
            canvas: context.Canvas,
            rect: (offset & Size),
            image: _image,
            debugImageLabel: DebugImageLabel,
            scale: _scale,
            opacity: _opacity?.Value ?? 1.0,
            colorFilter: colorFilter,
            fit: _fit,
            alignment: _resolvedAlignment!.Value,
            centerSlice: _centerSlice,
            repeat: _repeat,
            flipHorizontally: _flipHorizontally!.Value,
            invertColors: _invertColors,
            filterQuality: _filterQuality,
            isAntiAlias: _isAntiAlias,
            blendMode: _blendMode);
    }

    internal Size SizeForConstraints(BoxConstraints constraints)
    {
        BoxConstraints effective = BoxConstraints.TightFor(_width, _height).Enforce(constraints);
        if (_image is null)
        {
            return effective.Smallest;
        }

        return effective.ConstrainSizeAndAttemptToPreserveAspectRatio(
            new Size(_image.Width / _scale, _image.Height / _scale));
    }

    public override void Dispose()
    {
        _image?.Dispose();
        _image = null;
        base.Dispose();
    }

    private void Resolve()
    {
        if (_resolvedAlignment.HasValue)
        {
            return;
        }

        if ((_alignment.IsDirectional || _matchTextDirection) && !_textDirection.HasValue)
        {
            throw new InvalidOperationException(
                "A text direction is required for directional image alignment or matchTextDirection.");
        }

        TextDirection direction = _textDirection ?? Plumix.UI.TextDirection.Ltr;
        _resolvedAlignment = _alignment.Resolve(direction);
        _flipHorizontally = _matchTextDirection && direction == Plumix.UI.TextDirection.Rtl;
    }

    private void MarkNeedsResolution()
    {
        _resolvedAlignment = null;
        _flipHorizontally = null;
        MarkNeedsPaint();
    }

    private void HandleOpacityChanged() => MarkNeedsPaint();

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<RasterImage>("image", Image));
        properties.Add(new DoubleProperty("width", Width, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("height", Height, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("scale", Scale, defaultValue: 1.0));
        properties.Add(new ColorProperty("color", Color, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IValueListenable<double>>(
            "opacity",
            Opacity,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BlendMode>(
            "colorBlendMode",
            ColorBlendMode,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<BoxFit>("fit", Fit, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<AlignmentGeometry>(
            "alignment",
            Alignment,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<ImageRepeat>("repeat", Repeat, defaultValue: ImageRepeat.NoRepeat));
        properties.Add(new DiagnosticsProperty<Rect?>(
            "centerSlice",
            CenterSlice,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty("matchTextDirection", MatchTextDirection, ifTrue: "match text direction"));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection",
            TextDirection,
            defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool>("invertColors", InvertColors));
        properties.Add(new EnumProperty<FilterQuality>("filterQuality", FilterQuality));
        properties.Add(new EnumProperty<BlendMode>("blendMode", BlendMode, defaultValue: BlendMode.SrcOver));
    }
}
