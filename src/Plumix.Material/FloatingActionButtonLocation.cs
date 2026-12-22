using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/floating_action_button_location.dart

public static class FloatingActionButtonConstants
{
    /// <summary>Flutter's <c>kFloatingActionButtonSegue</c>: how long a FAB takes to appear or disappear.</summary>
    public static readonly TimeSpan Segue = TimeSpan.FromMilliseconds(200);

    /// <summary>
    /// Flutter's <c>kFloatingActionButtonTurnInterval</c>: the fraction of a circle the FAB rotates through
    /// when it is appearing or disappearing.
    /// </summary>
    public const double TurnInterval = 0.125;

    /// <summary>
    /// Flutter's <c>kFloatingActionButtonMargin</c>: the margin between a FAB and the edges of the scaffold.
    /// </summary>
    public const double Margin = FloatingActionButtonLocation.Margin;
}

public sealed record ScaffoldPrelayoutGeometry(
    Size ScaffoldSize,
    double ContentTop,
    double ContentBottom,
    Size FloatingActionButtonSize,
    Size BottomSheetSize,
    Size SnackBarSize,
    EdgeInsets MinInsets,
    EdgeInsets MinViewPadding,
    TextDirection TextDirection,
    Size MaterialBannerSize);

public abstract class FloatingActionButtonLocation
{
    public const double Margin = 16.0;
    public const double MiniButtonOffsetAdjustment = 4.0;

    public static FloatingActionButtonLocation StartTop { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Top);
    public static FloatingActionButtonLocation MiniStartTop { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Top, true);
    public static FloatingActionButtonLocation CenterTop { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Top);
    public static FloatingActionButtonLocation MiniCenterTop { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Top, true);
    public static FloatingActionButtonLocation EndTop { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Top);
    public static FloatingActionButtonLocation MiniEndTop { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Top, true);
    public static FloatingActionButtonLocation StartFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Float);
    public static FloatingActionButtonLocation MiniStartFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Float, true);
    public static FloatingActionButtonLocation CenterFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Float);
    public static FloatingActionButtonLocation MiniCenterFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Float, true);
    public static FloatingActionButtonLocation EndFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Float);
    public static FloatingActionButtonLocation MiniEndFloat { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Float, true);
    public static FloatingActionButtonLocation StartDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Docked);
    public static FloatingActionButtonLocation MiniStartDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.Start, FabVertical.Docked, true);
    public static FloatingActionButtonLocation CenterDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Docked);
    public static FloatingActionButtonLocation MiniCenterDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.Center, FabVertical.Docked, true);
    public static FloatingActionButtonLocation EndDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Docked);
    public static FloatingActionButtonLocation MiniEndDocked { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Docked, true);
    public static FloatingActionButtonLocation EndContained { get; } =
        new PredefinedFabLocation(FabHorizontal.End, FabVertical.Contained);

    public abstract Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry);

    private enum FabHorizontal { Start, Center, End }
    private enum FabVertical { Top, Float, Docked, Contained }

    // Dart composes the 19 locations below from mixins; here they are one class with two selectors.
    private sealed class PredefinedFabLocation(FabHorizontal horizontal, FabVertical vertical, bool mini = false)
        : StandardFabLocation
    {
        protected override bool IsMini() => mini;

        protected override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            horizontal switch
            {
                FabHorizontal.Start => FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment),
                FabHorizontal.Center => FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment),
                _ => FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment),
            };

        protected override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            vertical switch
            {
                FabVertical.Top => FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment),
                FabVertical.Float => FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment),
                FabVertical.Docked => FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment),
                _ => FabContainedOffsetY.GetOffsetY(scaffoldGeometry, adjustment),
            };
    }
}

/// <summary>
/// A <see cref="FloatingActionButtonLocation"/> that positions the button with separate horizontal and vertical
/// rules. Dart's <c>StandardFabLocation</c>.
/// </summary>
/// <remarks>
/// Dart mixes the rules in (<c>FabStartOffsetX</c>, <c>FabTopOffsetY</c>, …). C# has no mixins, so each one is a
/// static class whose method an override calls: <see cref="FabStartOffsetX"/>, <see cref="FabCenterOffsetX"/>,
/// <see cref="FabEndOffsetX"/>, <see cref="FabTopOffsetY"/>, <see cref="FabFloatOffsetY"/>,
/// <see cref="FabDockedOffsetY"/> and <see cref="FabContainedOffsetY"/>.
/// </remarks>
public abstract class StandardFabLocation : FloatingActionButtonLocation
{
    /// <summary>The x-offset of the button for the given geometry and mini adjustment.</summary>
    protected abstract double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment);

    /// <summary>The y-offset of the button for the given geometry and mini adjustment.</summary>
    protected abstract double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment);

    /// <summary>Whether this location is for mini floating action buttons.</summary>
    protected virtual bool IsMini() => false;

    public override Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry)
    {
        double adjustment = IsMini() ? MiniButtonOffsetAdjustment : 0.0;
        return new Offset(GetOffsetX(scaffoldGeometry, adjustment), GetOffsetY(scaffoldGeometry, adjustment));
    }

    internal static double LeftOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FloatingActionButtonLocation.Margin + scaffoldGeometry.MinInsets.Left - adjustment;

    internal static double RightOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        scaffoldGeometry.ScaffoldSize.Width
        - FloatingActionButtonLocation.Margin
        - scaffoldGeometry.MinInsets.Right
        - scaffoldGeometry.FloatingActionButtonSize.Width
        + adjustment;
}

/// <summary>Places the button at the start edge. Dart's <c>FabStartOffsetX</c> mixin.</summary>
public static class FabStartOffsetX
{
    public static double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        scaffoldGeometry.TextDirection == TextDirection.Rtl
            ? StandardFabLocation.RightOffsetX(scaffoldGeometry, adjustment)
            : StandardFabLocation.LeftOffsetX(scaffoldGeometry, adjustment);
}

/// <summary>Centers the button horizontally. Dart's <c>FabCenterOffsetX</c> mixin.</summary>
public static class FabCenterOffsetX
{
    public static double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        (scaffoldGeometry.ScaffoldSize.Width - scaffoldGeometry.FloatingActionButtonSize.Width) / 2.0;
}

/// <summary>Places the button at the end edge. Dart's <c>FabEndOffsetX</c> mixin.</summary>
public static class FabEndOffsetX
{
    public static double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        scaffoldGeometry.TextDirection == TextDirection.Rtl
            ? StandardFabLocation.LeftOffsetX(scaffoldGeometry, adjustment)
            : StandardFabLocation.RightOffsetX(scaffoldGeometry, adjustment);
}

/// <summary>Straddles the top of the content. Dart's <c>FabTopOffsetY</c> mixin.</summary>
public static class FabTopOffsetY
{
    public static double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment)
    {
        return scaffoldGeometry.ContentTop > scaffoldGeometry.MinViewPadding.Top
            ? scaffoldGeometry.ContentTop - scaffoldGeometry.FloatingActionButtonSize.Height / 2.0
            : scaffoldGeometry.MinViewPadding.Top;
    }
}

/// <summary>Floats the button above the bottom of the content. Dart's <c>FabFloatOffsetY</c> mixin.</summary>
public static class FabFloatOffsetY
{
    public static double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment)
    {
        double bottomContentHeight = scaffoldGeometry.ScaffoldSize.Height - scaffoldGeometry.ContentBottom;
        double safeMargin = Math.Max(
            FloatingActionButtonLocation.Margin,
            scaffoldGeometry.MinViewPadding.Bottom - bottomContentHeight + FloatingActionButtonLocation.Margin);
        double y = scaffoldGeometry.ContentBottom - scaffoldGeometry.FloatingActionButtonSize.Height - safeMargin;
        if (scaffoldGeometry.SnackBarSize.Height > 0)
        {
            y = Math.Min(
                y,
                scaffoldGeometry.ContentBottom
                - scaffoldGeometry.SnackBarSize.Height
                - scaffoldGeometry.FloatingActionButtonSize.Height
                - FloatingActionButtonLocation.Margin);
        }
        if (scaffoldGeometry.BottomSheetSize.Height > 0)
        {
            y = Math.Min(
                y,
                scaffoldGeometry.ContentBottom
                - scaffoldGeometry.BottomSheetSize.Height
                - scaffoldGeometry.FloatingActionButtonSize.Height / 2.0);
        }
        return y + adjustment;
    }
}

/// <summary>Docks the button on the bottom navigation bar. Dart's <c>FabDockedOffsetY</c> mixin.</summary>
public static class FabDockedOffsetY
{
    public static double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment)
    {
        double contentMargin = scaffoldGeometry.ScaffoldSize.Height - scaffoldGeometry.ContentBottom;
        double halfHeight = scaffoldGeometry.FloatingActionButtonSize.Height / 2.0;
        double safeMargin = contentMargin > scaffoldGeometry.MinInsets.Bottom + halfHeight
            ? 0.0
            : scaffoldGeometry.MinInsets.Bottom == 0.0
                ? scaffoldGeometry.MinViewPadding.Bottom
                : halfHeight + FloatingActionButtonLocation.Margin;
        double y = scaffoldGeometry.ContentBottom - halfHeight - safeMargin;
        if (scaffoldGeometry.SnackBarSize.Height > 0)
        {
            y = Math.Min(
                y,
                scaffoldGeometry.ContentBottom
                - scaffoldGeometry.SnackBarSize.Height
                - scaffoldGeometry.FloatingActionButtonSize.Height
                - FloatingActionButtonLocation.Margin);
        }
        if (scaffoldGeometry.BottomSheetSize.Height > 0)
        {
            y = Math.Min(y, scaffoldGeometry.ContentBottom - scaffoldGeometry.BottomSheetSize.Height - halfHeight);
        }
        double maximum = scaffoldGeometry.ScaffoldSize.Height
                         - scaffoldGeometry.FloatingActionButtonSize.Height
                         - safeMargin;
        return Math.Min(maximum, y);
    }
}

/// <summary>Centers the button inside the bottom app bar. Dart's <c>FabContainedOffsetY</c> mixin.</summary>
public static class FabContainedOffsetY
{
    public static double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment)
    {
        double contentMargin = scaffoldGeometry.ScaffoldSize.Height - scaffoldGeometry.ContentBottom;
        double height = scaffoldGeometry.FloatingActionButtonSize.Height;
        double safeMargin = contentMargin > scaffoldGeometry.MinViewPadding.Bottom + height
            ? 0.0
            : scaffoldGeometry.MinViewPadding.Bottom;
        double y = scaffoldGeometry.ContentBottom
                   + (contentMargin - scaffoldGeometry.MinViewPadding.Bottom - height) / 2.0;
        double maximum = scaffoldGeometry.ScaffoldSize.Height - height - safeMargin;
        return Math.Min(maximum, y);
    }
}

public abstract class FloatingActionButtonAnimator
{
    public static FloatingActionButtonAnimator Scaling { get; } = new ScalingFabMotionAnimator();
    public static FloatingActionButtonAnimator NoAnimation { get; } = new NoAnimationFabMotionAnimator();

    /// <summary>Gets the <see cref="FloatingActionButton"/>'s position relative to the origin of the
    /// <see cref="Scaffold"/> based on <paramref name="progress"/>.</summary>
    public abstract Offset GetOffset(Offset begin, Offset end, double progress);

    /// <summary>Animates the scale of the <see cref="FloatingActionButton"/>.</summary>
    public abstract Animation<double> GetScaleAnimation(Animation<double> parent);

    /// <summary>Animates the rotation of the <see cref="FloatingActionButton"/>, in turns.</summary>
    public abstract Animation<double> GetRotationAnimation(Animation<double> parent);

    /// <summary>
    /// Gets the progress value to restart a motion animation from when the animation is interrupted.
    /// </summary>
    public virtual double GetAnimationRestart(double previousValue) => 0.0;

    private sealed class ScalingFabMotionAnimator : FloatingActionButtonAnimator
    {
        private static readonly Curve ScaleCurve = new Interval(0.5, 1.0, Curves.Ease);

        // Animate the scale down from 1 to 0 in the first half of the animation, then scale back up from
        // 0 to 1 in the second half. The `flipped` curve is used so that the animation is symmetric.
        private static readonly Animatable<double> RotationTween = new DoubleTween(
            begin: 1.0 - (FloatingActionButtonConstants.TurnInterval * 2.0),
            end: 1.0);

        private static readonly Animatable<double> ThresholdCenterTween = new CurveTween(new Threshold(0.5));

        public override Offset GetOffset(Offset begin, Offset end, double progress) => progress < 0.5 ? begin : end;

        public override Animation<double> GetScaleAnimation(Animation<double> parent)
        {
            ArgumentNullException.ThrowIfNull(parent);
            return new AnimationSwap<double>(
                new ReverseAnimation(parent.Drive(new CurveTween(new FlippedCurve(ScaleCurve)))),
                parent.Drive(new CurveTween(ScaleCurve)),
                parent,
                0.5);
        }

        public override Animation<double> GetRotationAnimation(Animation<double> parent)
        {
            ArgumentNullException.ThrowIfNull(parent);
            // This rotation will turn on the way in, but not on the way out.
            return new AnimationSwap<double>(
                parent.Drive(RotationTween),
                new ReverseAnimation(parent.Drive(ThresholdCenterTween)),
                parent,
                0.5);
        }

        // If the animation was just starting, we'll continue from where we left off. If the animation was
        // finishing, we'll treat it as if we were starting at that point in reverse. This avoids a size jump
        // during the animation.
        public override double GetAnimationRestart(double previousValue) =>
            Math.Min(1.0 - previousValue, previousValue);
    }

    private sealed class NoAnimationFabMotionAnimator : FloatingActionButtonAnimator
    {
        public override Offset GetOffset(Offset begin, Offset end, double progress) => end;

        public override Animation<double> GetScaleAnimation(Animation<double> parent) =>
            new ConstantAnimation<double>(1.0);

        public override Animation<double> GetRotationAnimation(Animation<double> parent) =>
            new ConstantAnimation<double>(1.0);
    }
}

/// <summary>
/// Ports Flutter's private <c>_AnimationSwap</c>: an animation that swaps from one animation to the next
/// when the parent animation reaches the swap threshold.
/// </summary>
internal sealed class AnimationSwap<T> : CompoundAnimation<T>
{
    private readonly Animation<double> _parent;
    private readonly double _swapThreshold;

    public AnimationSwap(Animation<T> first, Animation<T> next, Animation<double> parent, double swapThreshold)
        : base(first, next)
    {
        _parent = parent ?? throw new ArgumentNullException(nameof(parent));
        _swapThreshold = swapThreshold;
    }

    public override T Value => _parent.Value < _swapThreshold ? First.Value : Next.Value;
}

/// <summary>
/// Ports Flutter's private <c>_TransitionSnapshotFabLocation</c>: freezes an in-flight FAB motion so a new
/// motion can start from the position the button currently occupies.
/// </summary>
internal sealed class TransitionSnapshotFabLocation : FloatingActionButtonLocation
{
    private readonly FloatingActionButtonLocation _begin;
    private readonly FloatingActionButtonLocation _end;
    private readonly FloatingActionButtonAnimator _animator;
    private readonly double _progress;

    public TransitionSnapshotFabLocation(
        FloatingActionButtonLocation begin,
        FloatingActionButtonLocation end,
        FloatingActionButtonAnimator animator,
        double progress)
    {
        _begin = begin;
        _end = end;
        _animator = animator;
        _progress = progress;
    }

    public override Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry)
    {
        return _animator.GetOffset(
            begin: _begin.GetOffset(scaffoldGeometry),
            end: _end.GetOffset(scaffoldGeometry),
            progress: _progress);
    }

    public override string ToString() =>
        $"TransitionSnapshotFabLocation(begin: {_begin}, end: {_end}, progress: {_progress})";
}

internal sealed class FloatingActionButtonPosition : SingleChildRenderObjectWidget
{
    public FloatingActionButtonPosition(
        ScaffoldPrelayoutGeometry geometry,
        FloatingActionButtonLocation location,
        Widget child)
        : base(child)
    {
        Geometry = geometry;
        Location = location;
    }

    public ScaffoldPrelayoutGeometry Geometry { get; }
    public FloatingActionButtonLocation Location { get; }

    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderFloatingActionButtonPosition(Geometry, Location);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var position = (RenderFloatingActionButtonPosition)renderObject;
        position.Geometry = Geometry;
        position.Location = Location;
    }
}

internal sealed class RenderFloatingActionButtonPosition : RenderShiftedBox
{
    private ScaffoldPrelayoutGeometry _geometry;
    private FloatingActionButtonLocation _location;

    public RenderFloatingActionButtonPosition(ScaffoldPrelayoutGeometry geometry, FloatingActionButtonLocation location)
        : base(null)
    {
        _geometry = geometry;
        _location = location;
    }

    public ScaffoldPrelayoutGeometry Geometry { get => _geometry; set { _geometry = value; MarkNeedsLayout(); } }
    public FloatingActionButtonLocation Location { get => _location; set { _location = value; MarkNeedsLayout(); } }

    protected override void PerformLayout()
    {
        Size = Constraints.Biggest;
        if (Child is null) return;
        Child.Layout(new BoxConstraints(MaxWidth: Size.Width, MaxHeight: Size.Height), parentUsesSize: true);
        var geometry = _geometry with { ScaffoldSize = Size, FloatingActionButtonSize = Child.Size };
        ((BoxParentData)Child.parentData!).offset = _location.GetOffset(geometry);
    }
}
