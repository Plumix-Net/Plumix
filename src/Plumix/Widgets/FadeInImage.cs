using Plumix.Foundation;
using Plumix.UI;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source:
// flutter/packages/flutter/lib/src/widgets/fade_in_image.dart

/// <summary>How a <see cref="FadeInImage"/> replaces its placeholder with the loaded image.</summary>
public enum FadeInImageTransition
{
    /// <summary>The placeholder fades out, and only then does the image fade in.</summary>
    Sequential,

    /// <summary>
    /// The image fades in over the placeholder, which stays opaque and is removed once the image is shown.
    /// </summary>
    FadeInOver,
}

public class FadeInImage : StatefulWidget
{
    private static readonly Animation<double> OpaqueAnimation = new ConstantDoubleAnimation(1.0);

    public FadeInImage(
        ImageProvider placeholder,
        ImageProvider image,
        ImageErrorWidgetBuilder? placeholderErrorBuilder = null,
        ImageErrorWidgetBuilder? imageErrorBuilder = null,
        bool excludeFromSemantics = false,
        string? imageSemanticLabel = null,
        TimeSpan? fadeOutDuration = null,
        Curve? fadeOutCurve = null,
        TimeSpan? fadeInDuration = null,
        Curve? fadeInCurve = null,
        Color? color = null,
        BlendMode? colorBlendMode = null,
        Color? placeholderColor = null,
        BlendMode? placeholderColorBlendMode = null,
        double? width = null,
        double? height = null,
        BoxFit? fit = null,
        BoxFit? placeholderFit = null,
        FilterQuality filterQuality = FilterQuality.Medium,
        FilterQuality? placeholderFilterQuality = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        bool matchTextDirection = false,
        FadeInImageTransition transition = FadeInImageTransition.Sequential,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(
            transition != FadeInImageTransition.FadeInOver || (fadeOutDuration is null && fadeOutCurve is null),
            "fadeOutDuration and fadeOutCurve must be omitted or null when transition is "
            + "FadeInImageTransition.FadeInOver, since the placeholder is not faded out in that mode.");
        TimeSpan effectiveFadeOutDuration = fadeOutDuration ?? TimeSpan.FromMilliseconds(300);
        TimeSpan effectiveFadeInDuration = fadeInDuration ?? TimeSpan.FromMilliseconds(700);

        Placeholder = placeholder ?? throw new ArgumentNullException(nameof(placeholder));
        Image = image ?? throw new ArgumentNullException(nameof(image));
        PlaceholderErrorBuilder = placeholderErrorBuilder;
        ImageErrorBuilder = imageErrorBuilder;
        ExcludeFromSemantics = excludeFromSemantics;
        ImageSemanticLabel = imageSemanticLabel;
        FadeOutDuration = effectiveFadeOutDuration;
        FadeOutCurve = fadeOutCurve ?? Curves.EaseOut;
        FadeInDuration = effectiveFadeInDuration;
        FadeInCurve = fadeInCurve ?? Curves.EaseIn;
        Color = color;
        ColorBlendMode = colorBlendMode;
        PlaceholderColor = placeholderColor;
        PlaceholderColorBlendMode = placeholderColorBlendMode;
        Width = width;
        Height = height;
        Fit = fit;
        PlaceholderFit = placeholderFit;
        FilterQuality = filterQuality;
        PlaceholderFilterQuality = placeholderFilterQuality;
        Alignment = alignment;
        Repeat = repeat;
        MatchTextDirection = matchTextDirection;
        Transition = transition;
    }

    public ImageProvider Placeholder { get; }

    public ImageErrorWidgetBuilder? PlaceholderErrorBuilder { get; }

    public ImageProvider Image { get; }

    public ImageErrorWidgetBuilder? ImageErrorBuilder { get; }

    public bool ExcludeFromSemantics { get; }

    public string? ImageSemanticLabel { get; }

    public TimeSpan FadeOutDuration { get; }

    public Curve FadeOutCurve { get; }

    public TimeSpan FadeInDuration { get; }

    public Curve FadeInCurve { get; }

    public Color? Color { get; }

    public BlendMode? ColorBlendMode { get; }

    public Color? PlaceholderColor { get; }

    public BlendMode? PlaceholderColorBlendMode { get; }

    public double? Width { get; }

    public double? Height { get; }

    public BoxFit? Fit { get; }

    public BoxFit? PlaceholderFit { get; }

    public FilterQuality FilterQuality { get; }

    public FilterQuality? PlaceholderFilterQuality { get; }

    public AlignmentGeometry Alignment { get; }

    public ImageRepeat Repeat { get; }

    public bool MatchTextDirection { get; }

    /// <summary>How the image replaces the placeholder.</summary>
    public FadeInImageTransition Transition { get; }

    public static FadeInImage MemoryNetwork(
        byte[] placeholder,
        string image,
        ImageErrorWidgetBuilder? placeholderErrorBuilder = null,
        ImageErrorWidgetBuilder? imageErrorBuilder = null,
        double placeholderScale = 1.0,
        double imageScale = 1.0,
        bool excludeFromSemantics = false,
        string? imageSemanticLabel = null,
        TimeSpan? fadeOutDuration = null,
        Curve? fadeOutCurve = null,
        TimeSpan? fadeInDuration = null,
        Curve? fadeInCurve = null,
        double? width = null,
        double? height = null,
        BoxFit? fit = null,
        Color? color = null,
        BlendMode? colorBlendMode = null,
        Color? placeholderColor = null,
        BlendMode? placeholderColorBlendMode = null,
        BoxFit? placeholderFit = null,
        FilterQuality filterQuality = FilterQuality.Medium,
        FilterQuality? placeholderFilterQuality = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        bool matchTextDirection = false,
        int? placeholderCacheWidth = null,
        int? placeholderCacheHeight = null,
        int? imageCacheWidth = null,
        int? imageCacheHeight = null,
        bool useLogicalCacheSize = false,
        FadeInImageTransition transition = FadeInImageTransition.Sequential,
        Key? key = null)
    {
        return new FadeInImage(
            placeholder: ResizeImage.ResizeIfNeeded(
                placeholderCacheWidth,
                placeholderCacheHeight,
                new MemoryImage(placeholder, placeholderScale),
                useLogicalSize: useLogicalCacheSize),
            image: ResizeImage.ResizeIfNeeded(
                imageCacheWidth,
                imageCacheHeight,
                new NetworkImage(image, imageScale),
                useLogicalSize: useLogicalCacheSize),
            placeholderErrorBuilder: placeholderErrorBuilder,
            imageErrorBuilder: imageErrorBuilder,
            excludeFromSemantics: excludeFromSemantics,
            imageSemanticLabel: imageSemanticLabel,
            fadeOutDuration: fadeOutDuration,
            fadeOutCurve: fadeOutCurve,
            fadeInDuration: fadeInDuration,
            fadeInCurve: fadeInCurve,
            width: width,
            height: height,
            fit: fit,
            color: color,
            colorBlendMode: colorBlendMode,
            placeholderColor: placeholderColor,
            placeholderColorBlendMode: placeholderColorBlendMode,
            placeholderFit: placeholderFit,
            filterQuality: filterQuality,
            placeholderFilterQuality: placeholderFilterQuality,
            alignment: alignment,
            repeat: repeat,
            matchTextDirection: matchTextDirection,
            transition: transition,
            key: key);
    }

    public static FadeInImage AssetNetwork(
        string placeholder,
        string image,
        ImageErrorWidgetBuilder? placeholderErrorBuilder = null,
        ImageErrorWidgetBuilder? imageErrorBuilder = null,
        AssetBundle? bundle = null,
        double? placeholderScale = null,
        double imageScale = 1.0,
        bool excludeFromSemantics = false,
        string? imageSemanticLabel = null,
        TimeSpan? fadeOutDuration = null,
        Curve? fadeOutCurve = null,
        TimeSpan? fadeInDuration = null,
        Curve? fadeInCurve = null,
        double? width = null,
        double? height = null,
        BoxFit? fit = null,
        Color? color = null,
        BlendMode? colorBlendMode = null,
        Color? placeholderColor = null,
        BlendMode? placeholderColorBlendMode = null,
        BoxFit? placeholderFit = null,
        FilterQuality filterQuality = FilterQuality.Medium,
        FilterQuality? placeholderFilterQuality = null,
        AlignmentGeometry alignment = default,
        ImageRepeat repeat = ImageRepeat.NoRepeat,
        bool matchTextDirection = false,
        int? placeholderCacheWidth = null,
        int? placeholderCacheHeight = null,
        int? imageCacheWidth = null,
        int? imageCacheHeight = null,
        bool useLogicalCacheSize = false,
        FadeInImageTransition transition = FadeInImageTransition.Sequential,
        Key? key = null)
    {
        ImageProvider placeholderProvider = placeholderScale.HasValue
            ? new ExactAssetImage(placeholder, placeholderScale.Value, bundle)
            : new AssetImage(placeholder, bundle);
        return new FadeInImage(
            placeholder: ResizeImage.ResizeIfNeeded(
                placeholderCacheWidth,
                placeholderCacheHeight,
                placeholderProvider,
                useLogicalSize: useLogicalCacheSize),
            image: ResizeImage.ResizeIfNeeded(
                imageCacheWidth,
                imageCacheHeight,
                new NetworkImage(image, imageScale),
                useLogicalSize: useLogicalCacheSize),
            placeholderErrorBuilder: placeholderErrorBuilder,
            imageErrorBuilder: imageErrorBuilder,
            excludeFromSemantics: excludeFromSemantics,
            imageSemanticLabel: imageSemanticLabel,
            fadeOutDuration: fadeOutDuration,
            fadeOutCurve: fadeOutCurve,
            fadeInDuration: fadeInDuration,
            fadeInCurve: fadeInCurve,
            width: width,
            height: height,
            fit: fit,
            color: color,
            colorBlendMode: colorBlendMode,
            placeholderColor: placeholderColor,
            placeholderColorBlendMode: placeholderColorBlendMode,
            placeholderFit: placeholderFit,
            filterQuality: filterQuality,
            placeholderFilterQuality: placeholderFilterQuality,
            alignment: alignment,
            repeat: repeat,
            matchTextDirection: matchTextDirection,
            transition: transition,
            key: key);
    }

    public override State CreateState() => new FadeInImageState();

    private sealed class FadeInImageState : State<FadeInImage>
    {
        private bool _targetLoaded;
        private readonly ProxyAnimation _imageAnimation = new(OpaqueAnimation);
        private readonly ProxyAnimation _placeholderAnimation = new(OpaqueAnimation);

        private FadeInImage CurrentWidget => (FadeInImage)StateWidget;

        public override Widget Build(BuildContext context)
        {
            Widget result = BuildImage(
                image: CurrentWidget.Image,
                errorBuilder: CurrentWidget.ImageErrorBuilder,
                opacity: _imageAnimation,
                fit: CurrentWidget.Fit,
                color: CurrentWidget.Color,
                colorBlendMode: CurrentWidget.ColorBlendMode,
                filterQuality: CurrentWidget.FilterQuality,
                frameBuilder: (frameContext, child, frame, wasSynchronouslyLoaded) =>
                {
                    if (wasSynchronouslyLoaded || frame.HasValue)
                    {
                        _targetLoaded = true;
                    }

                    return new AnimatedFadeOutFadeIn(
                        target: child,
                        targetProxyAnimation: _imageAnimation,
                        placeholder: BuildImage(
                            image: CurrentWidget.Placeholder,
                            errorBuilder: CurrentWidget.PlaceholderErrorBuilder,
                            opacity: _placeholderAnimation,
                            fit: CurrentWidget.PlaceholderFit ?? CurrentWidget.Fit,
                            color: CurrentWidget.PlaceholderColor,
                            colorBlendMode: CurrentWidget.PlaceholderColorBlendMode,
                            filterQuality: CurrentWidget.PlaceholderFilterQuality ?? CurrentWidget.FilterQuality),
                        placeholderProxyAnimation: _placeholderAnimation,
                        isTargetLoaded: _targetLoaded,
                        wasSynchronouslyLoaded: wasSynchronouslyLoaded,
                        fadeInDuration: CurrentWidget.FadeInDuration,
                        fadeOutDuration: CurrentWidget.FadeOutDuration,
                        fadeInCurve: CurrentWidget.FadeInCurve,
                        fadeOutCurve: CurrentWidget.FadeOutCurve,
                        transition: CurrentWidget.Transition);
                });

            if (!CurrentWidget.ExcludeFromSemantics)
            {
                result = new Semantics(
                    child: result,
                    label: CurrentWidget.ImageSemanticLabel ?? string.Empty,
                    image: true,
                    container: CurrentWidget.ImageSemanticLabel is not null);
            }

            return result;
        }

        private Plumix.Widgets.Image BuildImage(
            ImageProvider image,
            ImageErrorWidgetBuilder? errorBuilder,
            Animation<double> opacity,
            BoxFit? fit,
            Color? color,
            BlendMode? colorBlendMode,
            FilterQuality filterQuality,
            ImageFrameBuilder? frameBuilder = null)
        {
            return new Plumix.Widgets.Image(
                image: image,
                errorBuilder: errorBuilder,
                frameBuilder: frameBuilder,
                opacity: opacity,
                width: CurrentWidget.Width,
                height: CurrentWidget.Height,
                fit: fit,
                color: color,
                colorBlendMode: colorBlendMode,
                filterQuality: filterQuality,
                alignment: CurrentWidget.Alignment,
                repeat: CurrentWidget.Repeat,
                matchTextDirection: CurrentWidget.MatchTextDirection,
                gaplessPlayback: true,
                excludeFromSemantics: true);
        }
    }

    private sealed class AnimatedFadeOutFadeIn : ImplicitlyAnimatedWidget
    {
        public AnimatedFadeOutFadeIn(
            Widget target,
            ProxyAnimation targetProxyAnimation,
            Widget placeholder,
            ProxyAnimation placeholderProxyAnimation,
            bool isTargetLoaded,
            TimeSpan fadeInDuration,
            TimeSpan fadeOutDuration,
            Curve fadeInCurve,
            Curve fadeOutCurve,
            bool wasSynchronouslyLoaded,
            FadeInImageTransition transition) : base(
                duration: transition == FadeInImageTransition.FadeInOver
                    ? fadeInDuration
                    : fadeInDuration + fadeOutDuration)
        {
            DebugAssertions.Assert(!wasSynchronouslyLoaded || isTargetLoaded);
            Target = target;
            TargetProxyAnimation = targetProxyAnimation;
            Placeholder = placeholder;
            PlaceholderProxyAnimation = placeholderProxyAnimation;
            IsTargetLoaded = isTargetLoaded;
            FadeInDuration = fadeInDuration;
            FadeOutDuration = fadeOutDuration;
            FadeInCurve = fadeInCurve;
            FadeOutCurve = fadeOutCurve;
            WasSynchronouslyLoaded = wasSynchronouslyLoaded;
            Transition = transition;
        }

        public Widget Target { get; }

        public ProxyAnimation TargetProxyAnimation { get; }

        public Widget Placeholder { get; }

        public ProxyAnimation PlaceholderProxyAnimation { get; }

        public bool IsTargetLoaded { get; }

        public TimeSpan FadeInDuration { get; }

        public TimeSpan FadeOutDuration { get; }

        public Curve FadeInCurve { get; }

        public Curve FadeOutCurve { get; }

        public bool WasSynchronouslyLoaded { get; }

        public FadeInImageTransition Transition { get; }

        public override State CreateState() => new AnimatedFadeOutFadeInState();
    }

    private sealed class AnimatedFadeOutFadeInState : ImplicitlyAnimatedWidgetState<AnimatedFadeOutFadeIn>
    {
        private DoubleTween? _targetOpacity;
        private DoubleTween? _placeholderOpacity;
        private Animation<double>? _targetOpacityAnimation;
        private Animation<double>? _placeholderOpacityAnimation;

        protected override void ForEachTween(TweenVisitor visitor)
        {
            _targetOpacity = (DoubleTween?)visitor.Visit(
                _targetOpacity,
                Widget.IsTargetLoaded ? 1.0 : 0.0,
                value => new DoubleTween(begin: value));

            // An image that fades in over the placeholder leaves it opaque: the placeholder is removed from the
            // tree once the animation completes.
            _placeholderOpacity = (DoubleTween?)visitor.Visit(
                _placeholderOpacity,
                Widget.IsTargetLoaded && Widget.Transition != FadeInImageTransition.FadeInOver ? 0.0 : 1.0,
                value => new DoubleTween(begin: value));
        }

        public override void InitState()
        {
            base.InitState();
            // Both opacity animations are recreated whenever the tweens change, so the listener is registered on
            // the controller that drives them.
            Controller.AddStatusListener(HandleAnimationStatusChanged);
        }

        public override void Dispose()
        {
            Controller.RemoveStatusListener(HandleAnimationStatusChanged);
            base.Dispose();
        }

        private void HandleAnimationStatusChanged(AnimationStatus status)
        {
            if (status.IsCompleted())
            {
                // Need to rebuild to remove the placeholder now that it is invisible.
                SetState(() => { });
            }
        }

        private TweenSequenceItem<double> FadeInItem(double weight) =>
            new(_targetOpacity!.Chain(new CurveTween(Widget.FadeInCurve)), weight);

        // Drives the items, or holds the value when every phase was dropped for having a zero duration.
        private Animation<double> DriveOpacity(List<TweenSequenceItem<double>> items, double valueWithoutAnimation) =>
            items.Count == 0
                ? Animation.Drive(new ConstantTween<double>(valueWithoutAnimation))
                : Animation.Drive(new TweenSequence<double>(items));

        protected override void DidUpdateTweens()
        {
            if (Widget.WasSynchronouslyLoaded)
            {
                // Opacity animations should not be reset if the image was synchronously loaded.
                return;
            }

            // A TweenSequenceItem must have a positive weight, so a phase with a zero duration is left out.
            double fadeOutWeight = Math.Truncate(Widget.FadeOutDuration.TotalMilliseconds);
            double fadeInWeight = Math.Truncate(Widget.FadeInDuration.TotalMilliseconds);
            bool hasFadeOut = fadeOutWeight > 0.0;
            bool hasFadeIn = fadeInWeight > 0.0;
            List<TweenSequenceItem<double>> placeholderItems = [];
            List<TweenSequenceItem<double>> targetItems = [];
            double placeholderEnd = _placeholderOpacity!.End!.Value;
            if (Widget.Transition == FadeInImageTransition.Sequential)
            {
                if (hasFadeOut)
                {
                    placeholderItems.Add(new TweenSequenceItem<double>(
                        _placeholderOpacity.Chain(new CurveTween(Widget.FadeOutCurve)),
                        fadeOutWeight));
                }

                if (hasFadeIn)
                {
                    placeholderItems.Add(new TweenSequenceItem<double>(
                        new ConstantTween<double>(placeholderEnd),
                        fadeInWeight));
                }

                // The image is held back while the placeholder fades out only if it fades in afterwards.
                if (hasFadeOut && hasFadeIn)
                {
                    targetItems.Add(new TweenSequenceItem<double>(new ConstantTween<double>(0.0), fadeOutWeight));
                }
            }
            else
            {
                placeholderEnd = 1.0;
            }

            if (hasFadeIn)
            {
                targetItems.Add(FadeInItem(fadeInWeight));
            }

            _placeholderOpacityAnimation = DriveOpacity(placeholderItems, placeholderEnd);
            _targetOpacityAnimation = DriveOpacity(targetItems, _targetOpacity!.End!.Value);
            Widget.TargetProxyAnimation.Parent = _targetOpacityAnimation;
            Widget.PlaceholderProxyAnimation.Parent = _placeholderOpacityAnimation;
        }

        public override Widget Build(BuildContext context)
        {
            if (Widget.WasSynchronouslyLoaded || (_placeholderOpacityAnimation?.Status.IsCompleted() ?? true))
            {
                return Widget.Target;
            }

            // The layer that fades is on top: the image over the placeholder, or the placeholder over the image.
            return new Stack(
                fit: StackFit.Passthrough,
                alignment: AlignmentDirectional.Center,
                // Text direction is irrelevant here since we're using center alignment, but it allows the Stack to
                // avoid a call to Directionality.Of.
                textDirection: TextDirection.Ltr,
                children: Widget.Transition == FadeInImageTransition.FadeInOver
                    ? [Widget.Placeholder, Widget.Target]
                    : [Widget.Target, Widget.Placeholder]);
        }

        public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
        {
            base.DebugFillProperties(properties);
            properties.Add(new DiagnosticsProperty<Animation<double>>("targetOpacity", _targetOpacityAnimation));
            properties.Add(new DiagnosticsProperty<Animation<double>>(
                "placeholderOpacity",
                _placeholderOpacityAnimation));
        }
    }

    private sealed class ConstantDoubleAnimation : Animation<double>
    {
        public ConstantDoubleAnimation(double value)
        {
            Value = value;
        }

        public override double Value { get; }

        public override AnimationStatus Status => Value == 1.0
            ? AnimationStatus.Completed
            : AnimationStatus.Dismissed;

        public override void AddListener(Action listener)
        {
        }

        public override void RemoveListener(Action listener)
        {
        }

        public override void AddStatusListener(Action<AnimationStatus> listener)
        {
        }

        public override void RemoveStatusListener(Action<AnimationStatus> listener)
        {
        }
    }
}
