using Plumix.Foundation;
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
    internal const double Margin = 16.0;
    public const double MiniButtonOffsetAdjustment = 4.0;

    /// <summary>Start-aligned button at the top, straddling the app bar.</summary>
    public static FloatingActionButtonLocation StartTop { get; } = new StartTopFabLocation();

    /// <summary>Start-aligned button at the top, straddling the app bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniStartTop { get; } = new MiniStartTopFabLocation();

    /// <summary>Centered button at the top, straddling the app bar.</summary>
    public static FloatingActionButtonLocation CenterTop { get; } = new CenterTopFabLocation();

    /// <summary>Centered button at the top, straddling the app bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniCenterTop { get; } = new MiniCenterTopFabLocation();

    /// <summary>End-aligned button at the top, straddling the app bar.</summary>
    public static FloatingActionButtonLocation EndTop { get; } = new EndTopFabLocation();

    /// <summary>End-aligned button at the top, straddling the app bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniEndTop { get; } = new MiniEndTopFabLocation();

    /// <summary>Start-aligned button floating at the bottom of the screen.</summary>
    public static FloatingActionButtonLocation StartFloat { get; } = new StartFloatFabLocation();

    /// <summary>Start-aligned button floating at the bottom of the screen, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniStartFloat { get; } = new MiniStartFloatFabLocation();

    /// <summary>Centered button floating at the bottom of the screen.</summary>
    public static FloatingActionButtonLocation CenterFloat { get; } = new CenterFloatFabLocation();

    /// <summary>Centered button floating at the bottom of the screen, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniCenterFloat { get; } = new MiniCenterFloatFabLocation();

    /// <summary>End-aligned button floating at the bottom of the screen.</summary>
    public static FloatingActionButtonLocation EndFloat { get; } = new EndFloatFabLocation();

    /// <summary>End-aligned button floating at the bottom of the screen, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniEndFloat { get; } = new MiniEndFloatFabLocation();

    /// <summary>Start-aligned button at the bottom, docked on the bottom bar.</summary>
    public static FloatingActionButtonLocation StartDocked { get; } = new StartDockedFabLocation();

    /// <summary>Start-aligned button at the bottom, docked on the bottom bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniStartDocked { get; } = new MiniStartDockedFabLocation();

    /// <summary>Centered button at the bottom, docked on the bottom bar.</summary>
    public static FloatingActionButtonLocation CenterDocked { get; } = new CenterDockedFabLocation();

    /// <summary>Centered button at the bottom, docked on the bottom bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniCenterDocked { get; } = new MiniCenterDockedFabLocation();

    /// <summary>End-aligned button at the bottom, docked on the bottom bar.</summary>
    public static FloatingActionButtonLocation EndDocked { get; } = new EndDockedFabLocation();

    /// <summary>End-aligned button at the bottom, docked on the bottom bar, offset for a mini button.</summary>
    public static FloatingActionButtonLocation MiniEndDocked { get; } = new MiniEndDockedFabLocation();

    /// <summary>End-aligned button at the bottom, contained in the bottom bar.</summary>
    public static FloatingActionButtonLocation EndContained { get; } = new EndContainedFabLocation();

    /// <summary>
    /// Places the <see cref="FloatingActionButton"/> based on the <see cref="Scaffold"/>'s layout.
    /// </summary>
    public abstract Offset GetOffset(ScaffoldPrelayoutGeometry scaffoldGeometry);

    public override string ToString() => Diagnostics.ObjectRuntimeType(this, "FloatingActionButtonLocation");
}

/// <summary>
/// A <see cref="FloatingActionButtonLocation"/> that positions the button with separate horizontal and vertical
/// rules. Dart's <c>StandardFabLocation</c>.
/// </summary>
/// <remarks>
/// Dart mixes the rules in (<c>FabStartOffsetX</c>, <c>FabTopOffsetY</c>, …). C# has no mixins, so each one is a
/// static class whose method an override calls: <see cref="FabStartOffsetX"/>, <see cref="FabCenterOffsetX"/>,
/// <see cref="FabEndOffsetX"/>, <see cref="FabTopOffsetY"/>, <see cref="FabFloatOffsetY"/>,
/// <see cref="FabDockedOffsetY"/>, <see cref="FabContainedOffsetY"/> and
/// <see cref="FabMiniOffsetAdjustment"/>.
/// </remarks>
public abstract class StandardFabLocation : FloatingActionButtonLocation
{
    /// <summary>The x-offset of the button for the given geometry and mini adjustment.</summary>
    public abstract double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment);

    /// <summary>The y-offset of the button for the given geometry and mini adjustment.</summary>
    public abstract double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment);

    /// <summary>Whether this location is for mini floating action buttons.</summary>
    public virtual bool IsMini() => false;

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

/// <summary>Adjusts the location for a mini button. Dart's <c>FabMiniOffsetAdjustment</c> mixin.</summary>
public static class FabMiniOffsetAdjustment
{
    public static bool IsMini() => true;
}

internal sealed class StartTopFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.startTop";
}

internal sealed class MiniStartTopFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniStartTop";
}

internal sealed class CenterTopFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.centerTop";
}

internal sealed class MiniCenterTopFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniCenterTop";
}

internal sealed class EndTopFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.endTop";
}

internal sealed class MiniEndTopFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniEndTop";
}

internal sealed class StartFloatFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.startFloat";
}

internal sealed class MiniStartFloatFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniStartFloat";
}

internal sealed class CenterFloatFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.centerFloat";
}

internal sealed class MiniCenterFloatFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniCenterFloat";
}

internal sealed class EndFloatFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.endFloat";
}

internal sealed class MiniEndFloatFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabFloatOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniEndFloat";
}

internal sealed class StartDockedFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.startDocked";
}

internal sealed class MiniStartDockedFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniStartDocked";
}

internal sealed class CenterDockedFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.centerDocked";
}

internal sealed class MiniCenterDockedFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabCenterOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniCenterDocked";
}

internal sealed class EndDockedFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.endDocked";
}

internal sealed class MiniEndDockedFabLocation : StandardFabLocation
{
    public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();

    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabDockedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.miniEndDocked";
}

internal sealed class EndContainedFabLocation : StandardFabLocation
{
    public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabEndOffsetX.GetOffsetX(scaffoldGeometry, adjustment);

    public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
        FabContainedOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

    public override string ToString() => "FloatingActionButtonLocation.endContained";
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

    public override string ToString() => Diagnostics.ObjectRuntimeType(this, "FloatingActionButtonAnimator");

    private sealed class ScalingFabMotionAnimator : FloatingActionButtonAnimator
    {
        private static readonly Curve ScaleCurve = new Interval(0.5, 1.0, Curves.Ease);

        // Because we only see the last half of the rotation tween, it needs to go twice as far.
        private static readonly Animatable<double> RotationTween = new DoubleTween(
            begin: 1.0 - (FloatingActionButtonConstants.TurnInterval * 2.0),
            end: 1.0);

        private static readonly Animatable<double> ThresholdCenterTween = new CurveTween(new Threshold(0.5));

        public override Offset GetOffset(Offset begin, Offset end, double progress) => progress < 0.5 ? begin : end;

        public override Animation<double> GetScaleAnimation(Animation<double> parent)
        {
            ArgumentNullException.ThrowIfNull(parent);
            // Animate the scale down from 1 to 0 in the first half of the animation
            // then from 0 back to 1 in the second half.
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
            new AlwaysStoppedAnimation<double>(1.0);

        public override Animation<double> GetRotationAnimation(Animation<double> parent) =>
            new AlwaysStoppedAnimation<double>(1.0);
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
