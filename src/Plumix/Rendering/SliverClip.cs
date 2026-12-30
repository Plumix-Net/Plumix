using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/sliver_clip.dart

/// <summary>Describes how a sliver's clip reacts to the area overlapped by other slivers.</summary>
/// <remarks>
/// It decides whether the content underneath that overlap is clipped out and, if so, how the shape of the
/// clip handles the moving boundary of the overlapping region.
/// </remarks>
public enum ClipOverlapBehavior
{
    /// <summary>
    /// The clip ignores any overlap: content covered by overlapping slivers may render underneath them
    /// when they are semi-transparent.
    /// </summary>
    None,

    /// <summary>
    /// The clip is truncated along the scroll axis so that it never intrudes into the overlap area.
    /// </summary>
    FollowEdge,

    /// <summary>
    /// The whole shape of the clip shifts inwards, so features such as rounded corners stay visible while
    /// the sliver scrolls underneath the overlap. For a plain rectangle this behaves like
    /// <see cref="FollowEdge"/>.
    /// </summary>
    PreserveShape,
}

/// <summary>The clipper, cached clip and overlap handling shared by the sliver clip render objects.</summary>
/// <remarks>
/// Flutter's private <c>_RenderSliverCustomClip&lt;T&gt;</c>. C# cannot derive a public class from a less
/// accessible one, so the type is public and its constructor keeps subclassing inside this assembly.
/// </remarks>
public abstract class RenderSliverCustomClip<T> : RenderProxySliver where T : struct
{
    private CustomClipper<T>? _clipper;
    private Clip _clipBehavior;
    private ClipOverlapBehavior _clipOverlap;
    private T? _clip;

    private protected RenderSliverCustomClip(
        CustomClipper<T>? clipper,
        Clip clipBehavior,
        ClipOverlapBehavior clipOverlap)
    {
        _clipper = clipper;
        _clipBehavior = clipBehavior;
        _clipOverlap = clipOverlap;
    }

    /// <summary>If non-null, determines which clip to use on the child.</summary>
    public CustomClipper<T>? Clipper
    {
        get => _clipper;
        set
        {
            if (Equals(_clipper, value))
            {
                return;
            }

            CustomClipper<T>? oldClipper = _clipper;
            _clipper = value;
            DebugAssertions.Assert(value is not null || oldClipper is not null);
            if (value is null
                || oldClipper is null
                || value.GetType() != oldClipper.GetType()
                || value.ShouldReclip(oldClipper))
            {
                MarkNeedsClip();
            }

            if (Attached)
            {
                oldClipper?.RemoveListener(MarkNeedsClip);
                value?.AddListener(MarkNeedsClip);
            }
        }
    }

    /// <summary>How to clip.</summary>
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
            MarkNeedsClip();
        }
    }

    /// <summary>Whether to clip starting from the overlap area.</summary>
    public ClipOverlapBehavior ClipOverlap
    {
        get => _clipOverlap;
        set
        {
            if (_clipOverlap == value)
            {
                return;
            }

            _clipOverlap = value;
            MarkNeedsClip();
        }
    }

    /// <summary>Builds the clip to apply to the child.</summary>
    /// <remarks>
    /// Called lazily during painting or hit testing; the result is cached until the next layout or
    /// <see cref="MarkNeedsClip"/>.
    /// </remarks>
    protected abstract T BuildClip();

    /// <summary>The clip to apply to the child, or <see langword="null"/> when no clipping is necessary.</summary>
    private protected T? GetClip()
    {
        if (ClipBehavior == Clip.None)
        {
            _clip = null;
        }
        else
        {
            _clip ??= BuildClip();
        }

        return _clip;
    }

    /// <summary>Whether <paramref name="offset"/> is inside <paramref name="clip"/>; used by hit testing.</summary>
    protected abstract bool ClipContains(Offset offset, T clip);

    /// <inheritdoc />
    protected override void OnAttach()
    {
        base.OnAttach();
        _clipper?.AddListener(MarkNeedsClip);
    }

    /// <inheritdoc />
    protected override void OnDetach()
    {
        _clipper?.RemoveListener(MarkNeedsClip);
        base.OnDetach();
    }

    /// <summary>
    /// Drops the cached clip, which <see cref="BuildClip"/> recomputes in the next paint or hit test.
    /// </summary>
    protected void MarkNeedsClip()
    {
        _clip = null;
        MarkNeedsPaint();
        MarkNeedsSemanticsUpdate();
    }

    /// <inheritdoc />
    protected override void PerformLayout()
    {
        base.PerformLayout();
        _clip = null;
    }

    /// <inheritdoc />
    public override bool HitTest(SliverHitTestResult result, double mainAxisPosition, double crossAxisPosition)
    {
        if (ClipBehavior != Clip.None)
        {
            Offset hitOffset = EffectiveAxisDirection switch
            {
                AxisDirection.Down => new Offset(crossAxisPosition, mainAxisPosition),
                AxisDirection.Right => new Offset(mainAxisPosition, crossAxisPosition),
                AxisDirection.Up => new Offset(crossAxisPosition, Geometry!.PaintExtent - mainAxisPosition),
                _ => new Offset(Geometry!.PaintExtent - mainAxisPosition, crossAxisPosition),
            };

            if (GetClip() is { } clip && !ClipContains(hitOffset, clip))
            {
                return false;
            }
        }

        return base.HitTest(result, mainAxisPosition, crossAxisPosition);
    }

    /// <inheritdoc />
    protected override Rect? DescribeApproximatePaintClip(RenderObject? child)
    {
        if (ClipBehavior == Clip.None)
        {
            return null;
        }

        Rect maxPaintRect = GetMaxPaintRect();
        return _clipper?.GetApproximateClipRect(maxPaintRect.Size).Shift(maxPaintRect.TopLeft) ?? maxPaintRect;
    }

    private protected AxisDirection EffectiveAxisDirection =>
        ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(
            Constraints.AxisDirection,
            Constraints.GrowthDirection);

    /// <summary>
    /// Computes the main-axis offset at which the clip's leading edge starts so that it reacts to the region
    /// overlapped by other slivers, such as a pinned header.
    /// </summary>
    /// <param name="insideClipExtent">
    /// The part of the clip allowed to slide under the overlap before its edge moves: the full extent for
    /// <see cref="ClipOverlapBehavior.FollowEdge"/>, the middle rect for
    /// <see cref="ClipOverlapBehavior.PreserveShape"/>.
    /// </param>
    protected double GetClipOriginForOverlap(double insideClipExtent)
    {
        double effectiveOverlap = Math.Max(0.0, Constraints.Overlap);
        double flexibleClipExtent = Math.Max(0.0, insideClipExtent - Geometry!.MaxScrollObstructionExtent);
        // To handle the leading side of the viewport.
        double minClipOrigin = -Math.Min(flexibleClipExtent, Constraints.ScrollOffset);

        // When flexibleClipExtent is scrolled, the clip can be pushed up.
        return Math.Clamp(flexibleClipExtent - Constraints.ScrollOffset, minClipOrigin, effectiveOverlap);
    }

    /// <summary>The edges of a clip, moved so that its leading edge starts at the overlap.</summary>
    private protected (double Left, double Top, double Right, double Bottom) ApplyOverlap(
        Rect clip,
        double insideClipExtent)
    {
        double clipOrigin = GetClipOriginForOverlap(insideClipExtent);
        double paintExtent = Geometry!.PaintExtent;
        return EffectiveAxisDirection switch
        {
            AxisDirection.Down => (clip.Left, Math.Max(clip.Top, clipOrigin), clip.Right, clip.Bottom),
            AxisDirection.Up => (clip.Left, clip.Top, clip.Right, Math.Min(clip.Bottom, paintExtent - clipOrigin)),
            AxisDirection.Right => (Math.Max(clip.Left, clipOrigin), clip.Top, clip.Right, clip.Bottom),
            _ => (clip.Left, clip.Top, Math.Min(clip.Right, paintExtent - clipOrigin), clip.Bottom),
        };
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<CustomClipper<T>?>(
            "clipper", Clipper, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<T?>("clip", _clip));
        properties.Add(new EnumProperty<ClipOverlapBehavior>(
            "clipOverlap", ClipOverlap, defaultValue: ClipOverlapBehavior.FollowEdge));
    }
}

/// <summary>A sliver render object that clips its child using a rectangle.</summary>
/// <remarks>
/// By default it uses its own bounds as the base rectangle for the clip; the size and location of the clip
/// can be customized with a clipper.
/// </remarks>
public class RenderSliverClipRect : RenderSliverCustomClip<Rect>
{
    /// <summary>Creates a rectangular clip.</summary>
    public RenderSliverClipRect(
        CustomClipper<Rect>? clipper = null,
        Clip clipBehavior = Clip.HardEdge,
        ClipOverlapBehavior clipOverlap = ClipOverlapBehavior.FollowEdge)
        : base(clipper, clipBehavior, clipOverlap)
    {
    }

    /// <inheritdoc />
    protected override Rect BuildClip()
    {
        Rect maxPaintRect = GetMaxPaintRect();
        Rect newClip = Clipper?.GetClip(maxPaintRect.Size).Shift(maxPaintRect.TopLeft) ?? maxPaintRect;
        if (ClipOverlap == ClipOverlapBehavior.None)
        {
            return newClip;
        }

        (double left, double top, double right, double bottom) = ApplyOverlap(
            newClip,
            Constraints.Axis == Axis.Horizontal ? newClip.Width : newClip.Height);
        return Rect.FromLTRB(left, top, right, bottom);
    }

    /// <inheritdoc />
    protected override bool ClipContains(Offset offset, Rect clip) => clip.Contains(offset);

    /// <inheritdoc />
    public override void Paint(PaintingContext context, Offset offset)
    {
        if (Child is null || !Child.Geometry!.Visible)
        {
            Layer = null;
            return;
        }

        if (GetClip() is not { } clipRect)
        {
            Layer = null;
            context.PaintChild(Child, offset);
            return;
        }

        Layer = clipRect.IsEmpty
            ? null
            : context.PushClipRect(
                NeedsCompositing,
                offset,
                clipRect,
                base.Paint,
                clipBehavior: ClipBehavior,
                oldLayer: Layer as ClipRectLayer);
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.HardEdge));
    }
}

/// <summary>A sliver render object that clips its child using a rounded rectangle.</summary>
/// <remarks>
/// By default it uses its own bounds as the base rectangle for the clip; the size and location of the clip
/// can be customized with a clipper.
/// </remarks>
public class RenderSliverClipRRect : RenderSliverCustomClip<RRect>
{
    private BorderRadiusGeometry _borderRadius;
    private TextDirection? _textDirection;

    /// <summary>Creates a rounded-rectangular clip.</summary>
    /// <remarks>
    /// Dart's <c>borderRadius</c> defaults to <c>BorderRadius.zero</c>; <see cref="BorderRadiusGeometry"/>'s
    /// <c>default</c> is that same zero radius. It is ignored when <paramref name="clipper"/> is not null.
    /// </remarks>
    public RenderSliverClipRRect(
        BorderRadiusGeometry borderRadius = default,
        CustomClipper<RRect>? clipper = null,
        Clip clipBehavior = Clip.AntiAlias,
        ClipOverlapBehavior clipOverlap = ClipOverlapBehavior.FollowEdge,
        TextDirection? textDirection = null)
        : base(clipper, clipBehavior, clipOverlap)
    {
        _borderRadius = borderRadius;
        _textDirection = textDirection;
    }

    /// <summary>The border radius of the rounded corners; ignored when there is a clipper.</summary>
    public BorderRadiusGeometry BorderRadius
    {
        get => _borderRadius;
        set
        {
            if (_borderRadius == value)
            {
                return;
            }

            _borderRadius = value;
            MarkNeedsClip();
        }
    }

    /// <summary>The text direction with which to resolve <see cref="BorderRadius"/>.</summary>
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
            MarkNeedsClip();
        }
    }

    /// <inheritdoc />
    protected override RRect BuildClip()
    {
        Rect maxPaintRect = GetMaxPaintRect();
        RRect newClip = Clipper?.GetClip(maxPaintRect.Size).Shift(maxPaintRect.TopLeft)
                        ?? BorderRadius.Resolve(TextDirection).ToRRect(maxPaintRect);
        if (ClipOverlap == ClipOverlapBehavior.None)
        {
            return newClip;
        }

        Rect insideClip = ClipOverlap == ClipOverlapBehavior.PreserveShape ? newClip.MiddleRect : newClip.OuterRect;
        (double left, double top, double right, double bottom) = ApplyOverlap(
            newClip.OuterRect,
            Constraints.Axis == Axis.Horizontal ? insideClip.Width : insideClip.Height);
        return RRect.FromLTRBAndCorners(
            left,
            top,
            right,
            bottom,
            topLeft: newClip.TlRadius,
            topRight: newClip.TrRadius,
            bottomLeft: newClip.BlRadius,
            bottomRight: newClip.BrRadius);
    }

    /// <inheritdoc />
    protected override bool ClipContains(Offset offset, RRect clip) => clip.Contains(offset);

    /// <inheritdoc />
    public override void Paint(PaintingContext context, Offset offset)
    {
        if (Child is null || !Child.Geometry!.Visible)
        {
            Layer = null;
            return;
        }

        if (GetClip() is not { } clip)
        {
            Layer = null;
            context.PaintChild(Child, offset);
            return;
        }

        Layer = clip.IsEmpty
            ? null
            : context.PushClipRRect(
                NeedsCompositing,
                offset,
                clip.OuterRect,
                clip,
                base.Paint,
                clipBehavior: ClipBehavior,
                oldLayer: Layer as ClipRRectLayer);
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.AntiAlias));
        properties.Add(new DiagnosticsProperty<BorderRadiusGeometry>(
            "borderRadius", BorderRadius, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection", TextDirection, defaultValue: DiagnosticsDefaults.NullValue));
    }
}
