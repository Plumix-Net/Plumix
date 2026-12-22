using Plumix.Foundation;
using Plumix.UI;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/morph.dart

/// An animation between two [RoundedPolygon] shapes.
///
/// Morphing between arbitrary objects can be problematic because it can be difficult to determine how the points of a
/// given shape map to the points of some other shape. [Morph] simplifies the problem by only operating on
/// [RoundedPolygon] objects, which are known to have similar, contiguous structures. For one thing, the shape of a
/// polygon is contiguous from start to end (compared to an arbitrary [Path] object, which could have one or more
/// `MoveTo` operations in the shape). Also, all edges of a polygon shape are represented by [CubicBezier] objects,
/// thus the start and end shapes use similar operations. Two Polygon shapes then only differ in the quantity and
/// placement of their curves. The morph works by determining how to map the curves of the two shapes together (based on
/// proximity and other information, such as distance to polygon vertices and concavity), and splitting curves when the
/// shapes do not have the same number of curves or when the curve placement within the shapes is very different.
internal sealed class Morph : IEquatable<Morph>
{
    /// The structure which holds the actual shape being morphed. It contains all cubics necessary to represent the
    /// start and end shapes (the original cubics in the shapes may be cut to align the start/end shapes), matched one
    /// to one in each pair.
    private readonly List<(CubicBezier From, CubicBezier To)> _morphMatch;

    /// Creates a [Morph] between the [start] and [end] polygons.
    ///
    /// The mapping between the two shapes is computed once, here, so a [Morph] should be created ahead of time and
    /// reused across frames rather than rebuilt for each value of progress.
    public Morph(RoundedPolygon start, RoundedPolygon end)
    {
        Start = start;
        End = end;
        _morphMatch = Match(start, end);
    }

    /// The shape this morph produces at a progress of 0.
    public RoundedPolygon Start { get; }

    /// The shape this morph produces at a progress of 1.
    public RoundedPolygon End { get; }

    /// [Match], called at [Morph] construction time, creates the structure used to animate between the start and end
    /// shapes. The technique is to match geometry (curves) between the shapes when and where possible, and to create
    /// new/placeholder curves when necessary (when one of the shapes has more curves than the other). The result is a
    /// list of pairs of CubicBezier curves. Those curves are the matched pairs: the first of each pair holds the
    /// geometry of the start shape, the second holds the geometry for the end shape. Changing the progress of a Morph
    /// object simply interpolates between all pairs of curves for the morph shape.
    ///
    /// Curves on both shapes are matched by running the [IMeasurer] to determine where the points are in each shape
    /// (proportionally, along the outline), and then running [FeatureMapping.FeatureMapper] which decides how to map
    /// (match) all of the curves with each other.
    private static List<(CubicBezier, CubicBezier)> Match(RoundedPolygon p1, RoundedPolygon p2)
    {
        // Measure polygons, returns lists of measured cubics for each polygon, which we then use to match start/end
        // curves.
        MeasuredPolygon measuredPolygon1 = MeasuredPolygon.Measure(LengthMeasurer.Instance, p1);
        MeasuredPolygon measuredPolygon2 = MeasuredPolygon.Measure(LengthMeasurer.Instance, p2);

        // features1 and 2 will contain the list of corners (just the inner circular curve) along with the progress at
        // the middle of those corners. These measurement values are then used to compare and match between the two
        // polygons.
        IReadOnlyList<ProgressableFeature> features1 = measuredPolygon1.Features;
        IReadOnlyList<ProgressableFeature> features2 = measuredPolygon2.Features;

        // Map features: doubleMapper is the result of mapping the features in each shape to the closest feature in the
        // other shape. Given a progress in one of the shapes it can be used to find the corresponding progress in the
        // other shape (in both directions).
        DoubleMapper doubleMapper = FeatureMapping.FeatureMapper(features1, features2);

        // cut point on poly2 is the mapping of the 0 point on poly1.
        double polygon2CutPoint = doubleMapper.Map(0);

        // Cut and rotate.
        // Polygons start at progress 0, and the featureMapper has decided that we want to match progress 0 in the first
        // polygon to `polygon2CutPoint` on the second polygon. So we need to cut the second polygon there and "rotate
        // it", so as we walk through both polygons we can find the matching. The resulting bs1/2 are MeasuredPolygons,
        // whose MeasuredCubics start from outlineProgress=0 and increasing until outlineProgress=1.
        MeasuredPolygon bs1 = measuredPolygon1;
        MeasuredPolygon bs2 = measuredPolygon2.CutAndShift(polygon2CutPoint);

        // Match.
        // Now we can compare the two lists of measured cubics and create a list of pairs of cubics [ret], which are the
        // start/end curves that represent the Morph object and the start and end shapes, and which can be interpolated
        // to animate the between those shapes.
        var ret = new List<(CubicBezier, CubicBezier)>();
        // i1/i2 are the indices of the current cubic on the start (1) and end (2) shapes.
        int i1 = 0;
        int i2 = 0;
        // b1, b2 are the current measured cubic for each polygon.
        MeasuredCubic? b1 = bs1.CubicAtOrNull(i1++);
        MeasuredCubic? b2 = bs2.CubicAtOrNull(i2++);
        // Iterate until all curves are accounted for and matched.
        while (b1 is not null && b2 is not null)
        {
            // Progresses are in shape1's perspective.
            // b1a, b2a are ending progress values of current measured cubics in [0,1] range.
            double b1a = i1 == bs1.Length ? 1.0 : b1.EndOutlineProgress;
            double b2a = i2 == bs2.Length
                ? 1.0
                : doubleMapper.MapBack(ShapeUtils.PositiveModulo(b2.EndOutlineProgress + polygon2CutPoint, 1));
            double minb = Math.Min(b1a, b2a);
            // min b is the progress at which the curve that ends first ends.
            // If both curves ends roughly there, no cutting is needed, we have a match.
            // If one curve extends beyond, we need to cut it.
            (MeasuredCubic seg1, MeasuredCubic? newb1) = b1a > minb + ShapeUtils.AngleEpsilon
                ? b1.CutAtProgress(minb)
                : (b1, bs1.CubicAtOrNull(i1++));

            (MeasuredCubic seg2, MeasuredCubic? newb2) = b2a > minb + ShapeUtils.AngleEpsilon
                ? b2.CutAtProgress(ShapeUtils.PositiveModulo(doubleMapper.Map(minb) - polygon2CutPoint, 1))
                : (b2, bs2.CubicAtOrNull(i2++));

            ret.Add((seg1.Cubic, seg2.Cubic));
            b1 = newb1;
            b2 = newb2;
        }

        if (b1 is not null || b2 is not null)
        {
            throw new InvalidOperationException("Expected both Polygon's CubicBezier to be fully matched");
        }

        return ret;
    }

    /// Calculates the axis-aligned bounds of this morph, covering both of its shapes.
    ///
    /// This solves for the actual extrema of every curve. See [CalculateApproximateBounds] for a cheaper result that is
    /// never smaller than this one.
    public Rect CalculateBounds() => Start.CalculateBounds().ExpandToInclude(End.CalculateBounds());

    /// A cheaper alternative to [CalculateBounds], based on the min/max values of all anchor and control points that
    /// make up the two shapes.
    ///
    /// The result is never smaller than [CalculateBounds], but can be larger.
    public Rect CalculateApproximateBounds() =>
        Start.CalculateApproximateBounds().ExpandToInclude(End.CalculateApproximateBounds());

    /// Like [CalculateBounds], calculates the axis-aligned bounds of this morph, but determines the max dimension of
    /// the shapes (by calculating the distance from their center to the start and midpoint of each curve) and returns a
    /// square which can be used to hold the morph in any rotation.
    ///
    /// This can be used, for example, to calculate the max size of a UI element meant to hold this morph in any
    /// rotation.
    public Rect CalculateMaxBounds() => Start.CalculateMaxBounds().ExpandToInclude(End.CalculateMaxBounds());

    /// Returns this morph's shape at [progress] as a list of [CubicBezier]s.
    ///
    /// [progress] runs from 0 at [Start] to 1 at [End], and a value in between gives a linear interpolation of the two.
    /// Values a little outside that range give an exaggerated effect, useful for a bounce or an overshoot, but values
    /// far outside it produce undefined shapes.
    ///
    /// This creates and populates a new list on every call.
    public IReadOnlyList<CubicBezier> ToCubics(double progress)
    {
        int matchCount = _morphMatch.Count;

        if (matchCount == 0)
        {
            return [];
        }

        // The result has exactly one cubic per matched pair. The last cubic's end anchor is replaced with the first
        // cubic's start anchor, ensuring that the final anchor point in the shape exactly matches the first anchor
        // point. There can be rendering artifacts introduced by those points being slightly off, even by much less than
        // a pixel.
        (CubicBezier firstFrom, CubicBezier firstTo) = _morphMatch[0];
        double firstAnchor0X = ShapeUtils.Lerp(firstFrom.Anchor0X, firstTo.Anchor0X, progress);
        double firstAnchor0Y = ShapeUtils.Lerp(firstFrom.Anchor0Y, firstTo.Anchor0Y, progress);

        var cubics = new CubicBezier[matchCount];
        for (int i = 0; i < matchCount; i++)
        {
            (CubicBezier from, CubicBezier to) = _morphMatch[i];
            bool isLast = i == matchCount - 1;

            cubics[i] = new CubicBezier(
                ShapeUtils.Lerp(from.Anchor0X, to.Anchor0X, progress),
                ShapeUtils.Lerp(from.Anchor0Y, to.Anchor0Y, progress),
                ShapeUtils.Lerp(from.Control0X, to.Control0X, progress),
                ShapeUtils.Lerp(from.Control0Y, to.Control0Y, progress),
                ShapeUtils.Lerp(from.Control1X, to.Control1X, progress),
                ShapeUtils.Lerp(from.Control1Y, to.Control1Y, progress),
                isLast ? firstAnchor0X : ShapeUtils.Lerp(from.Anchor1X, to.Anchor1X, progress),
                isLast ? firstAnchor0Y : ShapeUtils.Lerp(from.Anchor1Y, to.Anchor1Y, progress));
        }

        return cubics;
    }

    /// Returns a [Path] for this morph's shape at [progress].
    ///
    /// [progress] runs from 0 at [Start] to 1 at [End], and a value in between gives a linear interpolation of the two.
    /// See [ToCubics] for what values outside that range do.
    ///
    /// [startAngle] places the start point of the first curve at that angle, in radians, around [rotationPivot],
    /// rotating the whole path to get it there. Zero is to the right of the pivot and `pi / 2` below it, since y grows
    /// downwards. The default of zero is special: it skips the rotation entirely and leaves the curves as [ToCubics]
    /// produced them.
    ///
    /// If [repeatPath] is true, the curves are added twice before the [Path] is closed. This is useful when the caller
    /// would like to draw parts of the path while offsetting the start and stop positions, for example when phasing and
    /// rotating a path to simulate motion as a star-shaped circular progress indicator advances.
    ///
    /// If [closePath] is false, the returned [Path] is left open.
    ///
    /// [rotationPivot] is the point [startAngle] rotates the path around, and the point its angle is measured from. It
    /// defaults to the origin, which suits a [Morph] between polygons with a zero [RoundedPolygon.Center]. A [Morph]
    /// between polygons centered elsewhere should pass their center, (0.5, 0.5) for normalized ones.
    public Path ToPath(
        double progress,
        double startAngle = 0,
        bool repeatPath = false,
        bool closePath = true,
        Offset rotationPivot = default) =>
        CubicBezier.PathFromCubics(ToCubics(progress), startAngle, repeatPath, closePath, rotationPivot);

    public bool Equals(Morph? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null && other.Start.Equals(Start) && other.End.Equals(End);
    }

    public override bool Equals(object? obj) => Equals(obj as Morph);

    public override int GetHashCode() => HashCode.Combine(Start, End);

    public override string ToString() => $"{Diagnostics.ObjectRuntimeType(this, "Morph")}(start: {Start}, end: {End})";
}
