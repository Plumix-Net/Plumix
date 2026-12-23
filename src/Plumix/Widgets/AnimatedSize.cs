using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/animated_size.dart

/// <summary>Animates its own size whenever its child's laid-out size changes.</summary>
public class AnimatedSize : StatefulWidget
{
    public AnimatedSize(
        TimeSpan duration,
        Widget? child = null,
        AlignmentGeometry alignment = default,
        Curve? curve = null,
        TimeSpan? reverseDuration = null,
        Clip clipBehavior = Clip.HardEdge,
        Action? onEnd = null,
        Key? key = null) : base(key)
    {
        Duration = duration;
        Child = child;
        Alignment = alignment;
        Curve = curve ?? Curves.Linear;
        ReverseDuration = reverseDuration;
        ClipBehavior = clipBehavior;
        OnEnd = onEnd;
    }

    public TimeSpan Duration { get; }

    public Widget? Child { get; }

    public AlignmentGeometry Alignment { get; }

    public Curve Curve { get; }

    public TimeSpan? ReverseDuration { get; }

    public Clip ClipBehavior { get; }

    public Action? OnEnd { get; }

    public override State CreateState() => new AnimatedSizeState();

    private sealed class AnimatedSizeState : State<AnimatedSize>
    {
        public override Widget Build(BuildContext context)
        {
            return new AnimatedSizeRenderObjectWidget(
                alignment: Widget.Alignment,
                curve: Widget.Curve,
                duration: Widget.Duration,
                reverseDuration: Widget.ReverseDuration,
                vsync: this,
                clipBehavior: Widget.ClipBehavior,
                onEnd: Widget.OnEnd,
                child: Widget.Child);
        }
    }

    // Dart: _AnimatedSize.
    private sealed class AnimatedSizeRenderObjectWidget : SingleChildRenderObjectWidget
    {
        private readonly AlignmentGeometry _alignment;
        private readonly Curve _curve;
        private readonly TimeSpan _duration;
        private readonly TimeSpan? _reverseDuration;
        private readonly ITickerProvider _vsync;
        private readonly Clip _clipBehavior;
        private readonly Action? _onEnd;

        public AnimatedSizeRenderObjectWidget(
            AlignmentGeometry alignment,
            Curve curve,
            TimeSpan duration,
            TimeSpan? reverseDuration,
            ITickerProvider vsync,
            Clip clipBehavior,
            Action? onEnd,
            Widget? child) : base(child)
        {
            _alignment = alignment;
            _curve = curve;
            _duration = duration;
            _reverseDuration = reverseDuration;
            _vsync = vsync;
            _clipBehavior = clipBehavior;
            _onEnd = onEnd;
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderAnimatedSize(
                alignment: _alignment,
                duration: _duration,
                reverseDuration: _reverseDuration,
                curve: _curve,
                vsync: _vsync,
                textDirection: Directionality.MaybeOf(context),
                clipBehavior: _clipBehavior,
                onEnd: _onEnd);
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            var animatedSize = (RenderAnimatedSize)renderObject;
            animatedSize.Alignment = _alignment;
            animatedSize.Duration = _duration;
            animatedSize.ReverseDuration = _reverseDuration;
            animatedSize.Curve = _curve;
            animatedSize.Vsync = _vsync;
            animatedSize.TextDirection = Directionality.MaybeOf(context);
            animatedSize.ClipBehavior = _clipBehavior;
            animatedSize.OnEnd = _onEnd;
        }

        public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
        {
            base.DebugFillProperties(properties);
            properties.Add(new DiagnosticsProperty<AlignmentGeometry>(
                "alignment",
                _alignment,
                defaultValue: AlignmentGeometry.TopCenter));
            properties.Add(new IntProperty("duration", (int)_duration.TotalMilliseconds, unit: "ms"));
            properties.Add(new IntProperty(
                "reverseDuration",
                (int?)_reverseDuration?.TotalMilliseconds,
                unit: "ms",
                defaultValue: DiagnosticsDefaults.NullValue));
        }
    }
}
