using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/sliver_clip.dart

/// <summary>A sliver that clips its sliver child using a rectangle.</summary>
/// <remarks>
/// Unlike <see cref="ClipRect"/>, it works directly on slivers, and its clip can follow the edge of slivers
/// that overlap it, such as a pinned header.
/// </remarks>
public class SliverClipRect : SingleChildRenderObjectWidget
{
    /// <summary>Creates a rectangular clip around a sliver.</summary>
    public SliverClipRect(
        Widget sliver,
        CustomClipper<Rect>? clipper = null,
        Clip clipBehavior = Clip.HardEdge,
        ClipOverlapBehavior clipOverlap = ClipOverlapBehavior.FollowEdge,
        Key? key = null) : base(sliver, key)
    {
        ArgumentNullException.ThrowIfNull(sliver);
        Clipper = clipper;
        ClipBehavior = clipBehavior;
        ClipOverlap = clipOverlap;
    }

    /// <summary>
    /// Supplies the rectangle to clip to; <see langword="null"/> clips to the sliver's maximum paint rect.
    /// </summary>
    public CustomClipper<Rect>? Clipper { get; }

    /// <summary>How the clip is applied. Defaults to <see cref="Clip.HardEdge"/>.</summary>
    public Clip ClipBehavior { get; }

    /// <summary>
    /// How the clip reacts to slivers overlapping this one. Defaults to
    /// <see cref="ClipOverlapBehavior.FollowEdge"/>.
    /// </summary>
    public ClipOverlapBehavior ClipOverlap { get; }

    /// <inheritdoc />
    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderSliverClipRect(clipper: Clipper, clipBehavior: ClipBehavior, clipOverlap: ClipOverlap);

    /// <inheritdoc />
    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var clipRect = (RenderSliverClipRect)renderObject;
        clipRect.Clipper = Clipper;
        clipRect.ClipBehavior = ClipBehavior;
        clipRect.ClipOverlap = ClipOverlap;
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<CustomClipper<Rect>?>(
            "clipper", Clipper, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.HardEdge));
        properties.Add(new EnumProperty<ClipOverlapBehavior>(
            "clipOverlap", ClipOverlap, defaultValue: ClipOverlapBehavior.FollowEdge));
    }
}

/// <summary>A sliver that clips its sliver child using a rounded rectangle.</summary>
/// <remarks>
/// Unlike <see cref="ClipRRect"/>, it works directly on slivers, and its clip can follow the edge of slivers
/// that overlap it, such as a pinned header, optionally keeping its rounded corners visible.
/// </remarks>
public class SliverClipRRect : SingleChildRenderObjectWidget
{
    /// <summary>Creates a rounded-rectangular clip around a sliver.</summary>
    public SliverClipRRect(
        Widget sliver,
        BorderRadiusGeometry? borderRadius = null,
        CustomClipper<RRect>? clipper = null,
        Clip clipBehavior = Clip.AntiAlias,
        ClipOverlapBehavior clipOverlap = ClipOverlapBehavior.FollowEdge,
        Key? key = null) : base(sliver, key)
    {
        ArgumentNullException.ThrowIfNull(sliver);
        BorderRadius = borderRadius ?? Rendering.BorderRadius.Zero;
        Clipper = clipper;
        ClipBehavior = clipBehavior;
        ClipOverlap = clipOverlap;
    }

    /// <summary>The border radius of the rounded corners; ignored when there is a <see cref="Clipper"/>.</summary>
    public BorderRadiusGeometry BorderRadius { get; }

    /// <summary>
    /// Supplies the rounded rectangle to clip to; <see langword="null"/> applies <see cref="BorderRadius"/>
    /// to the sliver's maximum paint rect.
    /// </summary>
    public CustomClipper<RRect>? Clipper { get; }

    /// <summary>How the clip is applied. Defaults to <see cref="Clip.AntiAlias"/>.</summary>
    public Clip ClipBehavior { get; }

    /// <summary>
    /// How the clip reacts to slivers overlapping this one. Defaults to
    /// <see cref="ClipOverlapBehavior.FollowEdge"/>.
    /// </summary>
    public ClipOverlapBehavior ClipOverlap { get; }

    /// <inheritdoc />
    public override RenderObject CreateRenderObject(BuildContext context) => new RenderSliverClipRRect(
        borderRadius: BorderRadius,
        clipper: Clipper,
        clipBehavior: ClipBehavior,
        clipOverlap: ClipOverlap,
        textDirection: Directionality.MaybeOf(context));

    /// <inheritdoc />
    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var clipRRect = (RenderSliverClipRRect)renderObject;
        clipRRect.BorderRadius = BorderRadius;
        clipRRect.Clipper = Clipper;
        clipRRect.ClipBehavior = ClipBehavior;
        clipRRect.ClipOverlap = ClipOverlap;
        clipRRect.TextDirection = Directionality.MaybeOf(context);
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<BorderRadiusGeometry>(
            "borderRadius", BorderRadius, defaultValue: (BorderRadiusGeometry)Rendering.BorderRadius.Zero));
        properties.Add(new DiagnosticsProperty<CustomClipper<RRect>?>(
            "clipper", Clipper, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.AntiAlias));
        properties.Add(new EnumProperty<ClipOverlapBehavior>(
            "clipOverlap", ClipOverlap, defaultValue: ClipOverlapBehavior.FollowEdge));
    }
}
