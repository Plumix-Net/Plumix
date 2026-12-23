using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/animated_size.dart

/// <summary>The state of the size animation of a <see cref="RenderAnimatedSize"/>.</summary>
public enum RenderAnimatedSizeState
{
    /// <summary>The first layout has not happened yet; the size follows the child with no animation.</summary>
    Start,

    /// <summary>The child has kept its size for two layouts in a row.</summary>
    Stable,

    /// <summary>The child has changed its size once since the last stable layout.</summary>
    Changed,

    /// <summary>The child changes its size in every layout; the size follows it with no animation.</summary>
    Unstable,
}

/// <summary>A render object that animates its size to its child's size.</summary>
public class RenderAnimatedSize : RenderAligningShiftedBox
{
    private readonly AnimationController _controller;
    private readonly CurvedAnimation _animation;
    private readonly SizeTween _sizeTween = new();
    private ITickerProvider _vsync;
    private Clip _clipBehavior;
    private bool _hasVisualOverflow;
    private double? _lastValue;
    private Size _currentSize;

    /// <summary>Creates a render object that animates its size to match its child.</summary>
    public RenderAnimatedSize(
        ITickerProvider vsync,
        TimeSpan duration,
        TimeSpan? reverseDuration = null,
        Curve? curve = null,
        AlignmentGeometry alignment = default,
        TextDirection? textDirection = null,
        RenderBox? child = null,
        Clip clipBehavior = Clip.HardEdge,
        Action? onEnd = null) : base(alignment, textDirection, child)
    {
        _vsync = vsync;
        _clipBehavior = clipBehavior;
        _controller = new AnimationController(duration: duration, reverseDuration: reverseDuration, vsync: vsync);
        _controller.AddListener(() =>
        {
            if (_controller.Value != _lastValue)
            {
                MarkNeedsLayout();
            }
        });
        _animation = new CurvedAnimation(parent: _controller, curve: curve ?? Curves.Linear);
        OnEnd = onEnd;
    }

    /// <summary>The animation controller, in debug builds only; for the framework's own tests.</summary>
    internal AnimationController? DebugController => Constants.KDebugMode ? _controller : null;

    /// <summary>The curved animation, in debug builds only; for the framework's own tests.</summary>
    internal CurvedAnimation? DebugAnimation => Constants.KDebugMode ? _animation : null;

    /// <summary>The state this size animation is in.</summary>
    public RenderAnimatedSizeState State { get; private set; } = RenderAnimatedSizeState.Start;

    /// <summary>The duration of the animation.</summary>
    public TimeSpan Duration
    {
        get => _controller.Duration!.Value;
        set => _controller.Duration = value;
    }

    /// <summary>The duration of the animation when running in reverse.</summary>
    public TimeSpan? ReverseDuration
    {
        get => _controller.ReverseDuration;
        set => _controller.ReverseDuration = value;
    }

    /// <summary>The curve of the animation.</summary>
    public Curve Curve
    {
        get => _animation.Curve;
        set => _animation.Curve = value;
    }

    /// <summary>How the child is clipped while it is larger than the animated size.</summary>
    public Clip ClipBehavior
    {
        get => _clipBehavior;
        set
        {
            if (_clipBehavior == value)
            {
                return;
            }

            _clipBehavior = value;
            MarkNeedsPaint();
            MarkNeedsSemanticsUpdate();
        }
    }

    /// <summary>Whether the size is being currently animated towards the child's size.</summary>
    public bool IsAnimating => _controller.IsAnimating;

    /// <summary>The ticker provider the animation runs on.</summary>
    public ITickerProvider Vsync
    {
        get => _vsync;
        set
        {
            if (Equals(_vsync, value))
            {
                return;
            }

            _vsync = value;
            _controller.Resync(value);
        }
    }

    /// <summary>Called every time an animation completes.</summary>
    public Action? OnEnd { get; set; }

    private Size? AnimatedSize => _sizeTween.Evaluate(_animation);

    protected override void OnAttach()
    {
        base.OnAttach();
        if (State is RenderAnimatedSizeState.Changed or RenderAnimatedSizeState.Unstable)
        {
            // Mark for layout in case the render object is not dirty already, to resume an
            // interrupted resizing animation.
            MarkNeedsLayout();
        }

        _controller.AddStatusListener(AnimationStatusListener);
    }

    protected override void OnDetach()
    {
        _controller.Stop();
        _controller.RemoveStatusListener(AnimationStatusListener);
        base.OnDetach();
    }

    protected override void PerformLayout()
    {
        _lastValue = _controller.Value;
        _hasVisualOverflow = false;
        BoxConstraints constraints = Constraints;
        if (Child is null || constraints.IsTight)
        {
            _controller.Stop();
            Size = _currentSize = constraints.Smallest;
            _sizeTween.Begin = _sizeTween.End = _currentSize;
            State = RenderAnimatedSizeState.Start;
            Child?.Layout(constraints);
            return;
        }

        Child.Layout(constraints, parentUsesSize: true);

        switch (State)
        {
            case RenderAnimatedSizeState.Start:
                LayoutStart();
                break;
            case RenderAnimatedSizeState.Stable:
                LayoutStable();
                break;
            case RenderAnimatedSizeState.Changed:
                LayoutChanged();
                break;
            case RenderAnimatedSizeState.Unstable:
                LayoutUnstable();
                break;
        }

        Size = _currentSize = constraints.Constrain(AnimatedSize!.Value);
        AlignChild();

        Size end = _sizeTween.End!.Value;
        if (Size.Width < end.Width || Size.Height < end.Height)
        {
            _hasVisualOverflow = true;
        }
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        if (Child is null || constraints.IsTight)
        {
            return constraints.Smallest;
        }

        // This simplified version of PerformLayout only calculates the current size without
        // modifying global state.
        Size childSize = Child.GetDryLayout(constraints);
        switch (State)
        {
            case RenderAnimatedSizeState.Start:
                return constraints.Constrain(childSize);
            case RenderAnimatedSizeState.Stable:
                if (_sizeTween.End != childSize)
                {
                    return constraints.Constrain(_currentSize);
                }

                if (_controller.Value == _controller.UpperBound)
                {
                    return constraints.Constrain(childSize);
                }

                break;
            case RenderAnimatedSizeState.Unstable:
            case RenderAnimatedSizeState.Changed:
                if (_sizeTween.End != childSize)
                {
                    return constraints.Constrain(childSize);
                }

                break;
        }

        return constraints.Constrain(AnimatedSize!.Value);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child?.GetDryBaseline(constraints, baseline) is not { } result)
        {
            return null;
        }

        // Account for the animated size, not just the child size, to match AlignChild.
        Offset offset = ResolvedAlignment.AlongOffset(GetDryLayout(constraints), Child.GetDryLayout(constraints));
        return result + offset.Dy;
    }

    private void RestartAnimation()
    {
        _lastValue = 0.0;
        _controller.Forward(from: 0.0);
    }

    /// <summary>Laying out the child for the first time: no animation, the size is the child's.</summary>
    private void LayoutStart()
    {
        _sizeTween.Begin = _sizeTween.End = Child!.Size;
        State = RenderAnimatedSizeState.Stable;
    }

    /// <summary>The child had the same size in the last two layouts: a new size starts the animation.</summary>
    private void LayoutStable()
    {
        if (_sizeTween.End != Child!.Size)
        {
            _sizeTween.Begin = Size;
            _sizeTween.End = Child.Size;
            RestartAnimation();
            State = RenderAnimatedSizeState.Changed;
        }
        else if (_controller.Value == _controller.UpperBound)
        {
            // Animation finished. Reset target sizes.
            _sizeTween.Begin = _sizeTween.End = Child.Size;
        }
        else if (!_controller.IsAnimating)
        {
            _controller.Forward(); // resume the animation after being detached
        }
    }

    /// <summary>The child changed its size once: another change makes the animation unstable.</summary>
    private void LayoutChanged()
    {
        if (_sizeTween.End != Child!.Size)
        {
            // Child size changed again. Match the child's size and restart animation.
            _sizeTween.Begin = _sizeTween.End = Child.Size;
            RestartAnimation();
            State = RenderAnimatedSizeState.Unstable;
        }
        else
        {
            // Child size stabilized.
            State = RenderAnimatedSizeState.Stable;
            if (!_controller.IsAnimating)
            {
                // Resume the animation after being detached.
                _controller.Forward();
            }
        }
    }

    /// <summary>The child changes its size in every layout: follow it until it stops.</summary>
    private void LayoutUnstable()
    {
        if (_sizeTween.End != Child!.Size)
        {
            // Still unstable. Continue tracking the child.
            _sizeTween.Begin = _sizeTween.End = Child.Size;
            RestartAnimation();
        }
        else
        {
            // Child size stabilized.
            _controller.Stop();
            State = RenderAnimatedSizeState.Stable;
        }
    }

    private void AnimationStatusListener(AnimationStatus status)
    {
        if (status.IsCompleted())
        {
            OnEnd?.Invoke();
        }
    }

    private readonly LayerHandle<ClipRectLayer> _clipRectLayer = new();

    public override void Paint(PaintingContext context, Offset offset)
    {
        if (Child is not null && _hasVisualOverflow && ClipBehavior != Clip.None)
        {
            _clipRectLayer.Layer = context.PushClipRect(
                NeedsCompositing,
                offset,
                Offset.Zero & Size,
                base.Paint,
                ClipBehavior,
                _clipRectLayer.Layer);
            return;
        }

        _clipRectLayer.Layer = null;
        base.Paint(context, offset);
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        _clipRectLayer.Layer = null;
        _controller.Dispose();
        _animation.Dispose();
        base.Dispose();
    }
}
