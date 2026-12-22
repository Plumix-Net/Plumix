using System.Collections.ObjectModel;
using Plumix.Foundation;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/features.dart

/// While a polygon's shape can be drawn solely using a list of [CubicBezier] objects representing its raw curves and
/// lines, features add an extra layer of context to groups of cubics. Features group cubics into (straight) edges,
/// convex corners, or concave corners. For example, rounding a rectangle adds many cubics around its edges, but the
/// rectangle's overall number of corners remains the same. [Morph] therefore uses this grouping for several reasons:
///   - Noise Reduction: Grouping cubics reduces the amount of noise introduced by individual cubics (as seen in the
///     rounded rectangle example).
///   - Mapping Base: The grouping serves as the base set for [Morph]'s mapping process.
///   - Curve Type Mapping: [Morph] maps similar curve types (convex, concave) together. Note that edges or features
///     created with [PolygonFeature.Ignorable] are ignored in the default mapping.
///
/// By using features, you can manipulate polygon shapes with more context and control.
internal abstract class PolygonFeature : IEquatable<PolygonFeature>
{
    /// Creates a [PolygonFeature] spanning the given [cubics].
    ///
    /// The list is defensively copied into an unmodifiable one, so later changes to [cubics] do not affect this
    /// feature, and [PolygonFeature.Cubics] can return the stored list directly instead of allocating a wrapper per
    /// call.
    private protected PolygonFeature(IEnumerable<CubicBezier> cubics)
    {
        Cubics = new ReadOnlyCollection<CubicBezier>([.. cubics]);
    }

    /// Groups a list of [CubicBezier] objects into a feature that should be ignored in the default [Morph] mapping.
    /// The feature can have any indentation.
    ///
    /// Sometimes, it's helpful to ignore certain features when morphing shapes. This is because only the features you
    /// mark as important will be smoothly transitioned between the start and end shapes. Additionally, the default
    /// morph algorithm will try to match convex corners to convex corners and concave to concave. Marking features as
    /// ignorable will influence this matching.
    ///
    /// For example, given a 12-pointed star, marking all concave corners as ignorable will create a [Morph] that only
    /// considers the outer corners of the star. As a result, depending on the morphed to shape, the animation may have
    /// fewer intersections and rotations. Another example for the other way around is a [Morph] between a pointed up
    /// triangle to a square. Marking the square's top edge as a convex corner matches it to the triangle's upper
    /// corner. Instead of moving triangle's upper corner to one of rectangle's corners, the animation now splits the
    /// triangle to match squares' outer corners.
    ///
    /// Throws [ArgumentException] for lists of empty cubics or non-continuous cubics.
    public static PolygonFeature Ignorable(IEnumerable<CubicBezier> cubics) => Validated(new EdgeFeature(cubics));

    /// Groups a [CubicBezier] object into an edge (neither inward nor outward indentation in a shape).
    public static PolygonFeature Edge(CubicBezier cubic) => new EdgeFeature([cubic]);

    /// Groups a list of [CubicBezier] objects into a convex corner (outward indentation in a shape).
    ///
    /// Throws [ArgumentException] for lists of empty cubics or non-continuous cubics.
    public static PolygonFeature ConvexCorner(IEnumerable<CubicBezier> cubics) => Validated(new CornerFeature(cubics));

    /// Groups a list of [CubicBezier] objects into a concave corner (inward indentation in a shape).
    ///
    /// Throws [ArgumentException] for lists of empty cubics or non-continuous cubics.
    public static PolygonFeature ConcaveCorner(IEnumerable<CubicBezier> cubics) =>
        Validated(new CornerFeature(cubics, convex: false));

    private static PolygonFeature Validated(PolygonFeature feature)
    {
        if (feature.Cubics.Count == 0)
        {
            throw new ArgumentException("Features need at least one cubic.");
        }

        if (!IsContinuous(feature))
        {
            throw new ArgumentException(
                "PolygonFeature must be continuous, with the anchor points of all cubics "
                + "matching the anchor points of the preceding and succeeding cubics");
        }

        return feature;
    }

    private static bool IsContinuous(PolygonFeature feature)
    {
        CubicBezier prevCubic = feature.Cubics[0];
        for (int i = 1; i < feature.Cubics.Count; i++)
        {
            CubicBezier cubic = feature.Cubics[i];
            if (Math.Abs(cubic.Anchor0X - prevCubic.Anchor1X) > ShapeUtils.DistanceEpsilon
                || Math.Abs(cubic.Anchor0Y - prevCubic.Anchor1Y) > ShapeUtils.DistanceEpsilon)
            {
                return false;
            }

            prevCubic = cubic;
        }

        return true;
    }

    /// The cubic curves defining this feature, as an unmodifiable list.
    public IReadOnlyList<CubicBezier> Cubics { get; }

    /// Whether this feature gets ignored in the [Morph] mapping.
    ///
    /// See [PolygonFeature.Ignorable] for more details.
    public abstract bool IsIgnorable { get; }

    /// Whether this feature is an Edge with no inward or outward indentation.
    public abstract bool IsEdge { get; }

    /// Whether this feature is a corner.
    public abstract bool IsCorner { get; }

    /// Whether this feature is a convex corner (outward indentation in a shape).
    public abstract bool IsConvexCorner { get; }

    /// Whether this feature is a concave corner (inward indentation in a shape).
    public abstract bool IsConcaveCorner { get; }

    /// Transforms the points in this [PolygonFeature] with the given [transformer] and returns a new
    /// [PolygonFeature].
    public abstract PolygonFeature Transformed(ShapePointTransformer transformer);

    /// A new [PolygonFeature] with the points that define the shape of this [PolygonFeature] in reversed order.
    public abstract PolygonFeature Reversed { get; }

    public virtual bool Equals(PolygonFeature? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null && other.GetType() == GetType() && other.Cubics.SequenceEqual(Cubics);
    }

    public sealed override bool Equals(object? obj) => Equals(obj as PolygonFeature);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (CubicBezier cubic in Cubics)
        {
            hash.Add(cubic);
        }

        return hash.ToHashCode();
    }
}

/// Edges have only a list of the cubic curves which make up the edge. Edges lie between corners and have no vertex or
/// concavity; the curves are simply straight lines (represented by [CubicBezier] curves).
internal sealed class EdgeFeature : PolygonFeature
{
    /// Creates an [EdgeFeature] from the given cubics.
    public EdgeFeature(IEnumerable<CubicBezier> cubics) : base(cubics)
    {
    }

    public override PolygonFeature Transformed(ShapePointTransformer transformer) =>
        new EdgeFeature(Cubics.Select(cubic => cubic.Transformed(transformer)));

    public override PolygonFeature Reversed =>
        new EdgeFeature(Cubics.Reverse().Select(static cubic => cubic.Reversed));

    public override bool IsIgnorable => true;

    public override bool IsEdge => true;

    public override bool IsCorner => false;

    public override bool IsConvexCorner => false;

    public override bool IsConcaveCorner => false;

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "EdgeFeature")}(cubics: [{string.Join(", ", Cubics)}])";
}

/// Corners contain the list of cubic curves which describe how the corner is rounded (or not), and a flag indicating
/// whether the corner is convex. A regular polygon has all convex corners, while a star polygon generally (but not
/// necessarily) has both convex (outer) and concave (inner) corners.
internal sealed class CornerFeature : PolygonFeature
{
    /// Creates a [CornerFeature] from the given cubics.
    public CornerFeature(IEnumerable<CubicBezier> cubics, bool convex = true) : base(cubics)
    {
        Convex = convex;
    }

    /// Whether this corner is convex.
    public bool Convex { get; }

    public override PolygonFeature Transformed(ShapePointTransformer transformer) =>
        new CornerFeature(Cubics.Select(cubic => cubic.Transformed(transformer)), Convex);

    public override PolygonFeature Reversed =>
        new CornerFeature(Cubics.Reverse().Select(static cubic => cubic.Reversed), !Convex);

    public override bool IsIgnorable => false;

    public override bool IsEdge => false;

    public override bool IsCorner => true;

    public override bool IsConvexCorner => Convex;

    public override bool IsConcaveCorner => !Convex;

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "CornerFeature")}"
        + $"(cubics: [{string.Join(", ", Cubics)}], convex: {(Convex ? "true" : "false")})";

    public override bool Equals(PolygonFeature? other) =>
        base.Equals(other) && other is CornerFeature corner && corner.Convex == Convex;

    public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Convex);
}
