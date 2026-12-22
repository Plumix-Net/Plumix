using System.Collections.ObjectModel;
using Plumix.Foundation;
using Plumix.UI;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/rounded_polygon.dart
// The members Dart keeps in the private-API extension `RoundedPolygonInternals` are `internal` here.

/// A closed polygonal shape, with optional rounding at its vertices.
///
/// A polygon can be built from a number of vertices, or from an ordered list of vertices.
public sealed class RoundedPolygon : IEquatable<RoundedPolygon>
{
    private int? _hashCode;

    /// Creates a regular polygon with [numVertices] vertices, equally spaced around a circle of the given [radius]
    /// about [center].
    ///
    /// The default radius of 1 puts the vertices on the unit circle, giving a shape 2 wide and 2 high, which will
    /// usually need [Normalized] to fit the unit square a shape border expects.
    ///
    /// [rounding] rounds every vertex the same way. [perVertexRounding] overrides it, and must have [numVertices]
    /// elements when it is not null. The default leaves the corners sharp and the edges straight.
    ///
    /// Throws [ArgumentException] if [numVertices] is less than 3, or if [perVertexRounding] has the wrong number of
    /// elements.
    public RoundedPolygon(
        int numVertices,
        double radius = 1,
        Offset center = default,
        CornerRounding? rounding = null,
        IReadOnlyList<CornerRounding>? perVertexRounding = null)
        : this(
            FeaturesFromVertices(
                VerticesFromNumVerts(numVertices, radius, center),
                rounding ?? CornerRounding.Unrounded,
                perVertexRounding),
            center)
    {
    }

    private RoundedPolygon(IEnumerable<PolygonFeature> features, Offset center)
    {
        Features = new ReadOnlyCollection<PolygonFeature>([.. features]);
        Center = center;
        Cubics = new ReadOnlyCollection<CubicBezier>(BuildCubics(Features, center));

        CubicBezier prevCubic = Cubics[^1];

        foreach (CubicBezier cubic in Cubics)
        {
            if (Math.Abs(cubic.Anchor0X - prevCubic.Anchor1X) > ShapeUtils.DistanceEpsilon
                || Math.Abs(cubic.Anchor0Y - prevCubic.Anchor1Y) > ShapeUtils.DistanceEpsilon)
            {
                throw new ArgumentException(
                    "RoundedPolygon must be contiguous, with the anchor points of all curves matching the anchor "
                    + "points of the preceding and succeeding cubics.");
            }

            prevCubic = cubic;
        }
    }

    /// Creates a polygon with the given [vertices].
    ///
    /// The list must be ordered: the outline runs from each vertex to the next and closes from the last back to the
    /// first. Any other order gives undefined results.
    ///
    /// [rounding] rounds every vertex the same way. [perVertexRounding] overrides it, and must have the same length as
    /// [vertices] when it is not null. The default leaves the corners sharp and the edges straight.
    ///
    /// [center] defaults to the average of [vertices].
    ///
    /// Throws [ArgumentException] if [vertices] has fewer than 3 elements, or if [perVertexRounding] has the wrong
    /// number of elements.
    public static RoundedPolygon FromVertices(
        IReadOnlyList<Offset> vertices,
        CornerRounding? rounding = null,
        IReadOnlyList<CornerRounding>? perVertexRounding = null,
        Offset? center = null)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        return FromFeatures(
            FeaturesFromVertices(vertices, rounding ?? CornerRounding.Unrounded, perVertexRounding),
            center ?? CalculateCenter(vertices));
    }

    private static List<PolygonFeature> FeaturesFromVertices(
        IReadOnlyList<Offset> vertices,
        CornerRounding rounding,
        IReadOnlyList<CornerRounding>? perVertexRounding)
    {
        if (vertices.Count < 3)
        {
            throw new ArgumentException("Polygons must have at least 3 vertices.", nameof(vertices));
        }

        if (perVertexRounding is not null && perVertexRounding.Count != vertices.Count)
        {
            throw new ArgumentException(
                "perVertexRounding list should be either null or the same size as the number of vertices.",
                nameof(perVertexRounding));
        }

        int n = vertices.Count;
        var roundedCorners = new RoundedCorner[n];
        for (int i = 0; i < n; i++)
        {
            CornerRounding vtxRounding = perVertexRounding?[i] ?? rounding;
            int prevIndex = (i + n - 1) % n;
            int nextIndex = (i + 1) % n;
            roundedCorners[i] = new RoundedCorner(
                vertices[prevIndex],
                vertices[i],
                vertices[nextIndex],
                vtxRounding);
        }

        // For each side, check if we have enough space to do the cuts needed, and if not split the available space,
        // first for round cuts, then for smoothing if there is space left. Each element in this list is a pair, that
        // represent how much we can do of the cut for the given side (side i goes from corner i to corner i+1), the
        // elements of the pair are: first is how much we can use of expectedRoundCut, second how much of expectedCut.
        var cutAdjusts = new (double RoundCutRatio, double CutRatio)[n];
        for (int ix = 0; ix < n; ix++)
        {
            double expectedRoundCut =
                roundedCorners[ix].ExpectedRoundCut + roundedCorners[(ix + 1) % n].ExpectedRoundCut;
            double expectedCut = roundedCorners[ix].ExpectedCut + roundedCorners[(ix + 1) % n].ExpectedCut;
            Offset vtx = vertices[ix];
            Offset nextVtx = vertices[(ix + 1) % n];
            double sideSize = (vtx - nextVtx).Distance;

            // Check expectedRoundCut first, and ensure we fulfill rounding needs first for both corners before using
            // space for smoothing.
            if (expectedRoundCut > sideSize)
            {
                // Not enough room for fully rounding, see how much we can actually do.
                cutAdjusts[ix] = (sideSize / expectedRoundCut, 0.0);
            }
            else if (expectedCut > sideSize)
            {
                // We can do full rounding, but not full smoothing.
                cutAdjusts[ix] = (1.0, (sideSize - expectedRoundCut) / (expectedCut - expectedRoundCut));
            }
            else
            {
                // There is enough room for rounding & smoothing.
                cutAdjusts[ix] = (1.0, 1.0);
            }
        }

        // Create and store list of beziers for each [potentially] rounded corner.
        var corners = new CubicBezier[n][];
        for (int i = 0; i < n; i++)
        {
            // The first allowed cut is for the side from the previous corner to this one, the second is for the side
            // from this corner to the next one.
            corners[i] = roundedCorners[i].GetCubics(AllowedCut(i, 0), AllowedCut(i, 1));
        }

        // Finally, store the calculated cubics. This includes all of the rounded corners from above, along with new
        // cubics representing the edges between those corners.
        var tempFeatures = new List<PolygonFeature>(n * 2);
        for (int i = 0; i < n; i++)
        {
            Offset currVertex = vertices[i];
            Offset prevVertex = vertices[(i + n - 1) % n];
            Offset nextVertex = vertices[(i + 1) % n];
            bool cvx = ShapeUtils.Convex(prevVertex, currVertex, nextVertex);
            tempFeatures.Add(new CornerFeature(corners[i], cvx));
            tempFeatures.Add(new EdgeFeature(
                [CubicBezier.StraightLine(corners[i][^1].Anchor1, corners[(i + 1) % n][0].Anchor0)]));
        }

        return tempFeatures;

        double AllowedCut(int i, int delta)
        {
            (double roundCutRatio, double cutRatio) = cutAdjusts[(i + n - 1 + delta) % n];
            return roundedCorners[i].ExpectedRoundCut * roundCutRatio
                   + (roundedCorners[i].ExpectedCut - roundedCorners[i].ExpectedRoundCut) * cutRatio;
        }
    }

    /// Creates a circle of the given [radius] about [center], approximated by rounding a polygon of [numVertices]
    /// vertices.
    ///
    /// Throws [ArgumentException] if [numVertices] is less than 3.
    public static RoundedPolygon Circle(int numVertices = 8, double radius = 1, Offset center = default)
    {
        if (numVertices < 3)
        {
            throw new ArgumentException("Circle must have at least three vertices.", nameof(numVertices));
        }

        // Half of the angle between two adjacent vertices on the polygon.
        double theta = Math.PI / numVertices;
        // Radius of the underlying RoundedPolygon object given the desired radius of the circle.
        double polygonRadius = radius / Math.Cos(theta);
        return new RoundedPolygon(numVertices, polygonRadius, center, new CornerRounding(radius));
    }

    /// Creates a rectangle [width] wide and [height] high about [center], with optional rounding at its four corners.
    ///
    /// The default dimensions and center fit the shape into the 2x2 box around the origin, which will usually need
    /// [Normalized] to fit the unit square a shape border expects.
    ///
    /// [rounding] rounds all four corners the same way. [perVertexRounding] overrides it, and must have 4 elements when
    /// it is not null. The default leaves the corners sharp.
    ///
    /// Throws [ArgumentException] if either [width] or [height] is not greater than 0.
    public static RoundedPolygon Rectangle(
        double width = 2,
        double height = 2,
        CornerRounding? rounding = null,
        IReadOnlyList<CornerRounding>? perVertexRounding = null,
        Offset center = default)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Rectangles must have positive width and height.");
        }

        double left = center.Dx - width / 2;
        double top = center.Dy - height / 2;
        double right = center.Dx + width / 2;
        double bottom = center.Dy + height / 2;

        return FromVertices(
            [new Offset(right, bottom), new Offset(left, bottom), new Offset(left, top), new Offset(right, top)],
            rounding,
            perVertexRounding,
            center);
    }

    /// Creates a star about [center], with [numVerticesPerRadius] vertices on the outer [radius] alternating with as
    /// many on the [innerRadius].
    ///
    /// Both radii must be greater than 0, and [innerRadius] must be less than [radius].
    ///
    /// [rounding] rounds every vertex the same way. [innerRounding] overrides it for the vertices on [innerRadius].
    /// [perVertexRounding] overrides both, and must have 2 * [numVerticesPerRadius] elements when it is not null,
    /// alternating outer and inner starting with an outer vertex. The default leaves the corners sharp and the edges
    /// straight.
    ///
    /// Throws [ArgumentException] if [numVerticesPerRadius] is less than 3, if either radius is not greater than 0, if
    /// [innerRadius] is not less than [radius], or if [perVertexRounding] has the wrong number of elements.
    public static RoundedPolygon Star(
        int numVerticesPerRadius,
        double radius = 1,
        double innerRadius = 0.5,
        CornerRounding? rounding = null,
        CornerRounding? innerRounding = null,
        IReadOnlyList<CornerRounding>? perVertexRounding = null,
        Offset center = default)
    {
        if (numVerticesPerRadius < 3)
        {
            throw new ArgumentException(
                "numVerticesPerRadius must be at least 3.",
                nameof(numVerticesPerRadius));
        }

        if (radius <= 0 || innerRadius <= 0)
        {
            throw new ArgumentException("Star radii must both be greater than 0.");
        }

        if (innerRadius >= radius)
        {
            throw new ArgumentException("innerRadius must be less than radius.", nameof(innerRadius));
        }

        // Star polygon is just a polygon with all vertices supplied (where we generate those vertices to be on the
        // inner/outer radii).
        return FromVertices(
            StarVerticesFromNumVerts(numVerticesPerRadius, radius, innerRadius, center),
            rounding,
            perVertexRounding ?? AlternatingRounding(numVerticesPerRadius, rounding, innerRounding),
            center);
    }

    // If no per-vertex rounding supplied and caller asked for inner rounding, create per-vertex rounding list based on
    // supplied outer/inner rounding parameters.
    private static CornerRounding[]? AlternatingRounding(
        int numVerticesPerRadius,
        CornerRounding? rounding,
        CornerRounding? innerRounding)
    {
        if (innerRounding is null)
        {
            return null;
        }

        var result = new CornerRounding[numVerticesPerRadius * 2];
        for (int i = 0; i < result.Length; i += 2)
        {
            result[i] = rounding ?? CornerRounding.Unrounded;
            result[i + 1] = innerRounding;
        }

        return result;
    }

    /// Creates a pill about [center], [width] wide and [height] high: a rectangle capped by a semicircle at either end
    /// of its longer dimension.
    ///
    /// [smoothing] extends the curve from the circular arc of each cap towards the edge between the two caps. The
    /// default of 0 leaves the caps as circular arcs.
    ///
    /// Throws [ArgumentException] if either [width] or [height] is not greater than 0.
    public static RoundedPolygon Pill(
        double width = 2,
        double height = 1,
        double smoothing = 0,
        Offset center = default)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Pill shapes must have positive width and height.");
        }

        double wHalf = width / 2;
        double hHalf = height / 2;

        return FromVertices(
            [
                new Offset(wHalf + center.Dx, hHalf + center.Dy),
                new Offset(-wHalf + center.Dx, hHalf + center.Dy),
                new Offset(-wHalf + center.Dx, -hHalf + center.Dy),
                new Offset(wHalf + center.Dx, -hHalf + center.Dy),
            ],
            new CornerRounding(Math.Min(wHalf, hHalf), smoothing),
            center: center);
    }

    /// Creates a pill star about [center], [width] wide and [height] high: a [RoundedPolygon.Pill] with inner and outer
    /// radii along its outline, the way a [RoundedPolygon.Star] has them along a circle, with [numVerticesPerRadius]
    /// vertices on each.
    ///
    /// [innerRadiusRatio] gives the inner radius as a fraction of the outer one. It must be greater than 0 and no
    /// greater than 1, and a value of 1 gives a pill with more vertices than [RoundedPolygon.Pill] would produce.
    ///
    /// [rounding] rounds every vertex the same way. [innerRounding] overrides it for the inner vertices.
    /// [perVertexRounding] overrides both, and must have 2 * [numVerticesPerRadius] elements when it is not null.
    ///
    /// How the two sets of vertices proceed along the curved ends is subtler than on a star, because of the curvature
    /// there: outer vertices lying along the curved outline force the inner ones closer together, while inner vertices
    /// lying along it force the outer ones further apart. [vertexSpacing] chooses between those extremes. A value of 0
    /// spaces the inner vertices as they are spaced along the straight edges, 1 does the same for the outer vertices,
    /// and the default of 0.5 averages the two, so that each set falls equally to either side of the pill outline.
    /// Which value suits a shape depends on its rounding and radius parameters.
    ///
    /// [startLocation] is how far along the perimeter the outline's curves begin, from 0 to 1. This is rarely needed or
    /// noticed, but it decides where the path starts and ends for a caller stroking it gradually.
    ///
    /// Throws [ArgumentException] if [numVerticesPerRadius] is less than 3, if either [width] or [height] is not
    /// greater than 0, if [innerRadiusRatio] is outside the range 0 (exclusive) to 1, or if [vertexSpacing] or
    /// [startLocation] is outside the range 0 to 1.
    public static RoundedPolygon PillStar(
        double width = 2,
        double height = 1,
        int numVerticesPerRadius = 8,
        double innerRadiusRatio = 0.5,
        CornerRounding? rounding = null,
        CornerRounding? innerRounding = null,
        IReadOnlyList<CornerRounding>? perVertexRounding = null,
        double vertexSpacing = 0.5,
        double startLocation = 0,
        Offset center = default)
    {
        if (numVerticesPerRadius < 3)
        {
            throw new ArgumentException(
                "numVerticesPerRadius must be at least 3.",
                nameof(numVerticesPerRadius));
        }

        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Pill shapes must have positive width and height.");
        }

        if (innerRadiusRatio <= 0 || innerRadiusRatio > 1)
        {
            throw new ArgumentException("innerRadiusRatio must be in (0, 1] range.", nameof(innerRadiusRatio));
        }

        if (vertexSpacing < 0 || vertexSpacing > 1)
        {
            throw new ArgumentException("vertexSpacing must be in [0, 1] range.", nameof(vertexSpacing));
        }

        if (startLocation < 0 || startLocation > 1)
        {
            throw new ArgumentException("startLocation must be in [0, 1] range.", nameof(startLocation));
        }

        return FromVertices(
            PillStarVerticesFromNumVerts(
                numVerticesPerRadius,
                width,
                height,
                innerRadiusRatio,
                vertexSpacing,
                startLocation,
                center),
            rounding,
            perVertexRounding ?? AlternatingRounding(numVerticesPerRadius, rounding, innerRounding),
            center);
    }

    /// Creates a polygon from [features], which describe each segment of its outline.
    ///
    /// Specifying the features directly controls precisely how the polygon's [CubicBezier]s are grouped into curves,
    /// and it is those groups that [Morph] maps: it pairs each curve with one of the same type in the other shape,
    /// convex with convex and concave with concave.
    ///
    /// [center] defaults to the average of every cubic's starting anchor point.
    ///
    /// Throws [ArgumentException] if [features] has fewer than 2 elements, or if the features don't describe a closed
    /// shape.
    internal static RoundedPolygon FromFeatures(IReadOnlyList<PolygonFeature> features, Offset? center = null)
    {
        if (features.Count < 2)
        {
            throw new ArgumentException("Polygons must have at least 2 features.", nameof(features));
        }

        if (center is { } explicitCenter)
        {
            return new RoundedPolygon(features, explicitCenter);
        }

        var vertices = new List<Offset>();

        foreach (PolygonFeature feature in features)
        {
            foreach (CubicBezier cubic in feature.Cubics)
            {
                vertices.Add(new Offset(cubic.Anchor0X, cubic.Anchor0Y));
            }
        }

        return new RoundedPolygon(features, CalculateCenter(vertices));
    }

    /// The [PolygonFeature]s this polygon is composed of.
    ///
    /// This list is unmodifiable.
    internal IReadOnlyList<PolygonFeature> Features { get; }

    /// A flattened version of the [PolygonFeature]s, as a list of [CubicBezier]s.
    ///
    /// This list is unmodifiable.
    internal IReadOnlyList<CubicBezier> Cubics { get; }

    /// The center of this polygon, around which all vertices are placed.
    internal Offset Center { get; }

    private static CubicBezier[] BuildCubics(IReadOnlyList<PolygonFeature> features, Offset center)
    {
        var cubics = new List<CubicBezier>();

        // The first/last mechanism here ensures that the final anchor point in the shape exactly matches the first
        // anchor point. There can be rendering artifacts introduced by those points being slightly off, even by much
        // less than a pixel.
        CubicBezier? firstCubic = null;
        CubicBezier? lastCubic = null;
        IReadOnlyList<CubicBezier>? firstFeatureSplitStart = null;
        IReadOnlyList<CubicBezier>? firstFeatureSplitEnd = null;

        if (features.Count > 0 && features[0].Cubics.Count == 3)
        {
            CubicBezier centerCubic = features[0].Cubics[1];
            (CubicBezier start, CubicBezier end) = centerCubic.Split(0.5);
            firstFeatureSplitStart = [features[0].Cubics[0], start];
            firstFeatureSplitEnd = [end, features[0].Cubics[2]];
        }

        // iterating one past the features list size allows us to insert the initial split cubic if it exists.
        for (int i = 0; i <= features.Count; i++)
        {
            IReadOnlyList<CubicBezier> featureCubics;

            if (i == 0 && firstFeatureSplitEnd is not null)
            {
                featureCubics = firstFeatureSplitEnd;
            }
            else if (i == features.Count)
            {
                if (firstFeatureSplitStart is null)
                {
                    break;
                }

                featureCubics = firstFeatureSplitStart;
            }
            else
            {
                featureCubics = features[i].Cubics;
            }

            foreach (CubicBezier cubic in featureCubics)
            {
                // Skip zero-length curves; they add nothing and can trigger rendering artifacts.
                if (!cubic.IsZeroLength)
                {
                    if (lastCubic is not null)
                    {
                        cubics.Add(lastCubic);
                    }

                    lastCubic = cubic;
                    firstCubic ??= cubic;
                }
                else if (lastCubic is not null)
                {
                    // Dropping several zero-ish length curves in a row can lead to enough discontinuity to throw an
                    // exception later, even though the distances are quite small. Account for that by making the last
                    // cubic use the latest anchor point, always.
                    lastCubic = WithAnchor1(lastCubic, cubic.Anchor1X, cubic.Anchor1Y);
                }
            }
        }

        cubics.Add(lastCubic is not null && firstCubic is not null
            ? WithAnchor1(lastCubic, firstCubic.Anchor0X, firstCubic.Anchor0Y)
            // Empty / 0-sized polygon.
            : CubicBezier.Point(center));

        return [.. cubics];

        static CubicBezier WithAnchor1(CubicBezier cubic, double anchor1X, double anchor1Y) => new(
            cubic.Anchor0X,
            cubic.Anchor0Y,
            cubic.Control0X,
            cubic.Control0Y,
            cubic.Control1X,
            cubic.Control1Y,
            anchor1X,
            anchor1Y);
    }

    /// Returns a new [RoundedPolygon], moving and resizing this one, so it's completely inside the (0, 0) -> (1, 1)
    /// square, centered if there is extra space in one direction.
    public RoundedPolygon Normalized()
    {
        Rect bounds = CalculateApproximateBounds();
        double side = Math.Max(bounds.Width, bounds.Height);

        if (side < ShapeUtils.DistanceEpsilon)
        {
            return this;
        }

        // Center the shape if bounds are not a square.
        double offsetX = (side - bounds.Width) / 2 - bounds.Left;
        double offsetY = (side - bounds.Height) / 2 - bounds.Top;

        return Transformed((x, y) => ((x + offsetX) / side, (y + offsetY) / side));
    }

    /// Returns a new [RoundedPolygon] with every point of this one, including its [Center], mapped through
    /// [transformer].
    internal RoundedPolygon Transformed(ShapePointTransformer transformer) =>
        new(Features.Select(feature => feature.Transformed(transformer)), Center.Transformed(transformer));

    /// Like [CalculateBounds], calculates the axis-aligned bounds of this shape, but determines the max dimension of
    /// the shape (by calculating the distance from its center to the start and midpoint of each curve) and returns a
    /// square which can be used to hold the object in any rotation.
    ///
    /// This can be used, for example, to calculate the max size of a UI element meant to hold this shape in any
    /// rotation.
    internal Rect CalculateMaxBounds()
    {
        double maxDistSquared = 0.0;
        foreach (CubicBezier cubic in Cubics)
        {
            double anchorDistance = (cubic.Anchor0 - Center).DistanceSquared;
            Offset middlePoint = cubic.PointAt(0.5);
            double middleDistance = (middlePoint - Center).DistanceSquared;
            maxDistSquared = Math.Max(maxDistSquared, Math.Max(anchorDistance, middleDistance));
        }

        double distance = Math.Sqrt(maxDistSquared);

        return Rect.FromLTRB(
            Center.Dx - distance,
            Center.Dy - distance,
            Center.Dx + distance,
            Center.Dy + distance);
    }

    /// Calculates the axis-aligned bounds of this shape.
    ///
    /// This solves for the actual extrema of every curve. See [CalculateApproximateBounds] for a cheaper result that is
    /// never smaller than this one.
    internal Rect CalculateBounds() => ComputeBounds(approximate: false);

    /// A cheaper alternative to [CalculateBounds], based on the min/max values of all anchor and control points that
    /// make up this shape.
    ///
    /// The result is never smaller than [CalculateBounds], but can be larger.
    internal Rect CalculateApproximateBounds() => ComputeBounds(approximate: true);

    private Rect ComputeBounds(bool approximate)
    {
        Rect bounds = BoundsOf(Cubics[0]);

        for (int i = 1; i < Cubics.Count; i++)
        {
            bounds = bounds.ExpandToInclude(BoundsOf(Cubics[i]));
        }

        return bounds;

        Rect BoundsOf(CubicBezier cubic) =>
            approximate ? cubic.CalculateApproximateBounds() : cubic.CalculateBounds();
    }

    /// Returns a [Path] for this polygon.
    ///
    /// [startAngle] places the start point of the polygon's first curve at that angle, in radians, around the polygon's
    /// [Center], rotating the polygon about that center to get it there. Zero is to the right of the center and `pi /
    /// 2` below it, since y grows downwards. The default of zero is special: it skips the rotation entirely and leaves
    /// the polygon as it was built.
    ///
    /// If [repeatPath] is true, the curves are added twice before the [Path] is closed. This is useful when the caller
    /// would like to draw parts of the path while offsetting the start and stop positions, for example when phasing and
    /// rotating a path to simulate motion as a star-shaped circular progress indicator advances.
    ///
    /// If [closePath] is false, the returned [Path] is left open.
    internal Path ToPath(double startAngle = 0, bool repeatPath = false, bool closePath = true) =>
        CubicBezier.PathFromCubics(Cubics, startAngle, repeatPath, closePath, rotationPivot: Center);

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "RoundedPolygon")}"
        + $"(center: {Center}, features: {Features.Count}, cubics: {Cubics.Count})";

    public bool Equals(RoundedPolygon? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null && other.Center == Center && other.Features.SequenceEqual(Features);
    }

    public override bool Equals(object? obj) => Equals(obj as RoundedPolygon);

    public static bool operator ==(RoundedPolygon? left, RoundedPolygon? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(RoundedPolygon? left, RoundedPolygon? right) => !(left == right);

    public override int GetHashCode()
    {
        return _hashCode ??= ComputeHashCode();

        int ComputeHashCode()
        {
            var hash = new HashCode();
            hash.Add(Center);
            foreach (PolygonFeature feature in Features)
            {
                hash.Add(feature);
            }

            return hash.ToHashCode();
        }
    }

    /// Calculates an estimated center position for the polygon, returning it. This function should only be called if
    /// the center is not already calculated or provided. The Polygon constructor which takes `numVertices` calculates
    /// its own center, since it knows exactly where it is centered, at (0, 0).
    ///
    /// Note that this center will be transformed whenever the shape itself is transformed. Any transforms that occur
    /// before the center is calculated will be taken into account automatically since the center calculation is an
    /// average of the current location of all cubic anchor points.
    internal static Offset CalculateCenter(IReadOnlyList<Offset> vertices)
    {
        double cumulativeX = 0.0;
        double cumulativeY = 0.0;
        foreach (Offset vertex in vertices)
        {
            cumulativeX += vertex.Dx;
            cumulativeY += vertex.Dy;
        }

        return new Offset(cumulativeX / vertices.Count, cumulativeY / vertices.Count);
    }

    private static Offset[] VerticesFromNumVerts(int numVertices, double radius, Offset center)
    {
        if (numVertices < 3)
        {
            throw new ArgumentException("numVertices must be at least 3.", nameof(numVertices));
        }

        var result = new Offset[numVertices];
        for (int i = 0; i < numVertices; i++)
        {
            result[i] = ShapeUtils.RadialToCartesian(radius, Math.PI / numVertices * 2 * i) + center;
        }

        return result;
    }

    private static Offset[] PillStarVerticesFromNumVerts(
        int numVerticesPerRadius,
        double width,
        double height,
        double innerRadius,
        double vertexSpacing,
        double startLocation,
        Offset center)
    {
        // The general approach here is to get the perimeter of the underlying pill outline, then the t value for each
        // vertex as we walk that perimeter. This tells us where on the outline to place that vertex, then we figure out
        // where to place the vertex depending on which "section" it is in. The possible sections are the vertical edges
        // on the sides, the circular sections on all four corners, or the horizontal edges on the top and bottom. Note
        // that either the vertical or horizontal edges will be of length zero (whichever dimension is smaller gets only
        // circular curvature for the pill shape).
        double endcapRadius = Math.Min(width, height);
        double vSegLen = Math.Max(height - width, 0.0);
        double hSegLen = Math.Max(width - height, 0.0);
        double vSegHalf = vSegLen / 2;
        double hSegHalf = hSegLen / 2;
        // vertexSpacing is used to position the vertices on the end caps. The caller has the choice of spacing the
        // inner (0) or outer (1) vertices like those along the edges, causing the other vertices to be either further
        // apart (0) or closer (1). The default is .5, which averages things. The magnitude of the inner and rounding
        // parameters may cause the caller to want a different value.
        double circlePerimeter = Math.PI * 2 * endcapRadius * ShapeUtils.Lerp(innerRadius, 1, vertexSpacing);
        // perimeter is circle perimeter plus horizontal and vertical sections of inner rectangle, whether either (or
        // even both) might be of length zero.
        double perimeter = 2 * hSegLen + 2 * vSegLen + circlePerimeter;

        // The sections array holds the t start values of that part of the outline. We use these to determine which
        // section a given vertex lies in, based on it's t value, as well as where in that section it lies.
        double[] sections = new double[11];
        sections[0] = 0;
        sections[1] = vSegLen / 2;
        sections[2] = sections[1] + circlePerimeter / 4;
        sections[3] = sections[2] + hSegLen;
        sections[4] = sections[3] + circlePerimeter / 4;
        sections[5] = sections[4] + vSegLen;
        sections[6] = sections[5] + circlePerimeter / 4;
        sections[7] = sections[6] + hSegLen;
        sections[8] = sections[7] + circlePerimeter / 4;
        sections[9] = sections[8] + vSegLen / 2;
        sections[10] = perimeter;

        // "t" is the length along the entire pill outline for a given vertex. With vertices spaced evenly along this
        // contour, we can determine for any vertex where it should lie.
        double tPerVertex = perimeter / (2 * numVerticesPerRadius);
        // separate iteration for inner vs outer, unlike the other shapes, because the vertices can lie in different
        // quadrants so each needs their own calculation.
        bool inner = false;
        // Increment section index as we walk around the pill contour with our increasing t values.
        int currSecIndex = 0;
        // secStart/End are used to determine how far along a given vertex is in the section in which it lands.
        double secStart = 0.0;
        double secEnd = sections[1];
        // t value is used to place each vertex. 0 is on the positive x axis, moving into section 0 to begin with.
        // startLocation, a value from 0 to 1, varies the location anywhere on the perimeter of the shape.
        double t = startLocation * perimeter;
        // The list of vertices to be returned.
        var result = new Offset[numVerticesPerRadius * 2];
        var rectBR = new Offset(hSegHalf, vSegHalf);
        var rectBL = new Offset(-hSegHalf, vSegHalf);
        var rectTL = new Offset(-hSegHalf, -vSegHalf);
        var rectTR = new Offset(hSegHalf, -vSegHalf);

        // Each iteration through this loop uses the next t value as we walk around the shape.
        for (int i = 0; i < numVerticesPerRadius * 2; i++)
        {
            // t could start (and end) after 0; extra boundedT logic makes sure it does the right thing when crossing
            // the boundary past 0 again.
            double boundedT = t % perimeter;
            if (boundedT < secStart)
            {
                currSecIndex = 0;
                secStart = 0;
                secEnd = sections[1];
            }

            while (boundedT >= sections[(currSecIndex + 1) % sections.Length])
            {
                currSecIndex = (currSecIndex + 1) % sections.Length;
                secStart = sections[currSecIndex];
                secEnd = sections[(currSecIndex + 1) % sections.Length];
            }

            // find t in section and its proportion of that section's total length
            double tInSection = boundedT - secStart;
            double tProportion = tInSection / (secEnd - secStart);

            // The vertex placement in a section varies depending on whether it is on one of the semicircle endcaps or
            // along one of the straight edges. For the endcaps, we use tProportion to get the angle along that circular
            // cap and add the starting angle for that section. For the edges we use a straight linear calculation given
            // tProportion and the start/end t values for that edge.
            double currRadius = inner ? endcapRadius * innerRadius : endcapRadius;
            Offset vertex = currSecIndex switch
            {
                0 => new Offset(currRadius, tProportion * vSegHalf),
                1 => ShapeUtils.RadialToCartesian(currRadius, tProportion * Math.PI / 2) + rectBR,
                2 => new Offset(hSegHalf - tProportion * hSegLen, currRadius),
                3 => ShapeUtils.RadialToCartesian(currRadius, Math.PI / 2 + tProportion * Math.PI / 2) + rectBL,
                4 => new Offset(-currRadius, vSegHalf - tProportion * vSegLen),
                5 => ShapeUtils.RadialToCartesian(currRadius, Math.PI + tProportion * Math.PI / 2) + rectTL,
                6 => new Offset(-hSegHalf + tProportion * hSegLen, -currRadius),
                7 => ShapeUtils.RadialToCartesian(currRadius, Math.PI * 1.5 + tProportion * Math.PI / 2) + rectTR,
                // 8
                _ => new Offset(currRadius, -vSegHalf + tProportion * vSegHalf),
            };
            result[i] = vertex + center;
            t += tPerVertex;
            inner = !inner;
        }

        return result;
    }

    private static Offset[] StarVerticesFromNumVerts(
        int numVerticesPerRadius,
        double radius,
        double innerRadius,
        Offset center)
    {
        var result = new Offset[numVerticesPerRadius * 2];

        for (int i = 0; i < numVerticesPerRadius; i++)
        {
            result[2 * i] = ShapeUtils.RadialToCartesian(radius, Math.PI / numVerticesPerRadius * 2 * i) + center;
            result[2 * i + 1] =
                ShapeUtils.RadialToCartesian(innerRadius, Math.PI / numVerticesPerRadius * (2 * i + 1)) + center;
        }

        return result;
    }

    /// The geometry of a single corner of a polygon, rounded according to its rounding.
    ///
    /// [p0], [p1] and [p2] are three consecutive vertices of the polygon, [p1] being the one this corner rounds.
    /// [GetCubics] returns the curves that describe the rounded corner.
    ///
    /// The corner is rounded with a curve approximating a circular arc of the radius the rounding specifies, or with
    /// three curves if it also has a nonzero smoothing parameter: a circular arc in the middle and two symmetrical
    /// flanking curves on either side, whose curvature the smoothing parameter determines.
    ///
    /// This is a class because the work usually happens in two steps, with state to keep between them: first we
    /// determine how much we want to cut to comply with the parameters, then we are given how much we can actually cut,
    /// because of space restrictions outside this corner.
    private sealed class RoundedCorner
    {
        private readonly Offset _p0;
        private readonly Offset _p1;
        private readonly Offset _p2;
        private readonly Offset _d1;
        private readonly Offset _d2;
        private readonly double _cornerRadius;
        private readonly double _smoothing;

        public RoundedCorner(Offset p0, Offset p1, Offset p2, CornerRounding rounding)
        {
            _p0 = p0;
            _p1 = p1;
            _p2 = p2;

            Offset v01 = p0 - p1;
            Offset v21 = p2 - p1;
            double d01 = v01.Distance;
            double d21 = v21.Distance;

            // If one (or both) of the sides is empty, not much we can do: everything stays zero.
            if (d01 > 0 && d21 > 0)
            {
                _d1 = v01 / d01;
                _d2 = v21 / d21;
                _cornerRadius = rounding.Radius;
                _smoothing = rounding.Smoothing;

                // cosine of angle at p1 is dot product of unit vectors to the other two vertices.
                double cosAngle = _d1.DotProduct(_d2);

                // identity: sin^2 + cos^2 = 1
                // sinAngle gives us the intersection
                double sinAngle = Math.Sqrt(1 - ShapeUtils.Square(cosAngle));

                // How much we need to cut, as measured on a side, to get the required radius calculating where the
                // rounding circle hits the edge. This uses the identity of tan(A/2) = sinA/(1 + cosA), where
                // tan(A/2) = radius/cut.
                ExpectedRoundCut = sinAngle > 1e-3 ? _cornerRadius * (cosAngle + 1) / sinAngle : 0;
            }
        }

        public double ExpectedRoundCut { get; }

        // Smoothing changes the actual cut. 0 is same as expectedRoundCut, 1 doubles it.
        public double ExpectedCut => (1 + _smoothing) * ExpectedRoundCut;

        public CubicBezier[] GetCubics(double allowedCut0, double allowedCut1)
        {
            // We use the minimum of both cuts to determine the radius, but if there is more space in one side we can
            // use it for smoothing.
            double allowedCut = Math.Min(allowedCut0, allowedCut1);

            // Nothing to do, just use lines, or a point
            if (ExpectedRoundCut < ShapeUtils.DistanceEpsilon
                || allowedCut < ShapeUtils.DistanceEpsilon
                || _cornerRadius < ShapeUtils.DistanceEpsilon)
            {
                return [CubicBezier.StraightLine(_p1, _p1)];
            }

            // How much of the cut is required for the rounding part.
            double actualRoundCut = Math.Min(allowedCut, ExpectedRoundCut);

            // We have two smoothing values, one for each side of the vertex.
            // Space is used for rounding values first. If there is space left over, then we apply smoothing, if it was
            // requested
            double actualSmoothing0 = CalculateActualSmoothingValue(allowedCut0);
            double actualSmoothing1 = CalculateActualSmoothingValue(allowedCut1);
            // Scale the radius if needed
            double actualR = _cornerRadius * actualRoundCut / ExpectedRoundCut;
            // Distance from the corner (p1) to the center
            double centerDistance = Math.Sqrt(ShapeUtils.Square(actualR) + ShapeUtils.Square(actualRoundCut));
            // Center of the arc we will use for rounding
            Offset center = _p1 + ((_d1 + _d2) / 2).UnitVector() * centerDistance;
            Offset circleIntersection0 = _p1 + _d1 * actualRoundCut;
            Offset circleIntersection2 = _p1 + _d2 * actualRoundCut;
            CubicBezier flanking0 = ComputeFlankingCurve(
                actualRoundCut,
                actualSmoothing0,
                _p1,
                _p0,
                circleIntersection0,
                circleIntersection2,
                center,
                actualR);
            CubicBezier flanking2 = ComputeFlankingCurve(
                actualRoundCut,
                actualSmoothing1,
                _p1,
                _p2,
                circleIntersection2,
                circleIntersection0,
                center,
                actualR).Reversed;

            return
            [
                flanking0,
                CubicBezier.CircularArc(center, flanking0.Anchor1, flanking2.Anchor0),
                flanking2,
            ];
        }

        /// If [allowedCut] (the amount we are able to cut) is greater than the expected cut (without smoothing applied
        /// yet), then there is room to apply smoothing and we calculate the actual smoothing value here.
        private double CalculateActualSmoothingValue(double allowedCut)
        {
            if (allowedCut > ExpectedCut)
            {
                return _smoothing;
            }

            if (allowedCut > ExpectedRoundCut)
            {
                return _smoothing * (allowedCut - ExpectedRoundCut) / (ExpectedCut - ExpectedRoundCut);
            }

            return 0;
        }

        /// Returns a [CubicBezier] smoothly connecting the linear side running from [sideStart] to [corner] with the
        /// circular segment of radius [actualR] about [circleCenter], starting on the linear side and ending on the
        /// circular segment.
        ///
        /// [actualRoundCut] is how much of the corner we are cutting to add the circular segment, before smoothing cuts
        /// any more, and [actualSmoothingValues] is how much we want to smooth: the smoothing parameter, adjusted down
        /// if there is not enough room.
        ///
        /// [circleSegmentIntersection] is where the linear side and the circle intersect, and
        /// [otherCircleSegmentIntersection] is where the opposing side and the circle do.
        private static CubicBezier ComputeFlankingCurve(
            double actualRoundCut,
            double actualSmoothingValues,
            Offset corner,
            Offset sideStart,
            Offset circleSegmentIntersection,
            Offset otherCircleSegmentIntersection,
            Offset circleCenter,
            double actualR)
        {
            // sideStart is the anchor, 'anchor' is actual control point
            Offset sideDirection = (sideStart - corner).UnitVector();
            Offset curveStart = corner + sideDirection * actualRoundCut * (1 + actualSmoothingValues);

            // We use an approximation to cut a part of the circle section proportional to 1 - smooth, When smooth = 0,
            // we take the full section, when smooth = 1, we take nothing.
            Offset p = ShapeUtils.Interpolate(
                circleSegmentIntersection,
                (circleSegmentIntersection + otherCircleSegmentIntersection) / 2,
                actualSmoothingValues);

            // The flanking curve ends on the circle
            Offset curveEnd = circleCenter + (p - circleCenter).UnitVector() * actualR;

            // The anchor on the circle segment side is in the intersection between the tangent to the circle in the
            // circle/flanking curve boundary and the linear segment.
            Offset circleTangent = (curveEnd - circleCenter).Rotate90();
            Offset anchorEnd = LineIntersection(sideStart, sideDirection, curveEnd, circleTangent)
                               ?? circleSegmentIntersection;

            // From what remains, we pick a point for the start anchor.
            // 2/3 seems to come from design tools?
            Offset anchorStart = (curveStart + anchorEnd * 2) / 3;

            return new CubicBezier(curveStart, anchorStart, anchorEnd, curveEnd);
        }

        /// Returns the point where the line through [p0] in direction [d0] meets the line through [p1] in direction
        /// [d1], or null if the two do not intersect.
        private static Offset? LineIntersection(Offset p0, Offset d0, Offset p1, Offset d1)
        {
            Offset rotatedD1 = d1.Rotate90();
            double den = d0.DotProduct(rotatedD1);

            if (Math.Abs(den) < ShapeUtils.DistanceEpsilon)
            {
                return null;
            }

            double num = (p1 - p0).DotProduct(rotatedD1);

            // Also check the relative value. This is equivalent to Abs(den/num) < DistanceEpsilon, but avoid doing a
            // division
            if (Math.Abs(den) < ShapeUtils.DistanceEpsilon * Math.Abs(num))
            {
                return null;
            }

            double k = num / den;
            return p0 + d0 * k;
        }
    }
}
