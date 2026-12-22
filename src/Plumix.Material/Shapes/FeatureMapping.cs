using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/feature_mapping.dart

/// A [PolygonFeature] paired with the [0..1] progress at which it sits along the outline of its polygon.
///
/// Compared by identity, as in Dart.
internal sealed class ProgressableFeature(double progress, PolygonFeature feature)
{
    /// The [0..1] progress at which [Feature] sits along the polygon outline.
    public double Progress { get; } = progress;

    /// The feature at [Progress].
    public PolygonFeature Feature { get; } = feature;
}

/// A candidate pairing of two features, along with the distance between them.
internal sealed class DistanceVertex(double distance, ProgressableFeature f1, ProgressableFeature f2)
{
    /// The distance between [F1] and [F2].
    public double Distance { get; } = distance;

    /// The feature from the first polygon.
    public ProgressableFeature F1 { get; } = f1;

    /// The feature from the second polygon.
    public ProgressableFeature F2 { get; } = f2;
}

/// The top-level functions of Dart's `feature_mapping.dart`.
internal static class FeatureMapping
{
    /// Creates a mapping between the "features" (rounded corners) of two shapes.
    public static DoubleMapper FeatureMapper(
        IReadOnlyList<ProgressableFeature> features1,
        IReadOnlyList<ProgressableFeature> features2)
    {
        // We only use corners for this mapping.
        List<ProgressableFeature> filteredFeatures1 = [.. features1.Where(static f => f.Feature.IsCorner)];
        List<ProgressableFeature> filteredFeatures2 = [.. features2.Where(static f => f.Feature.IsCorner)];

        return new DoubleMapper(DoMapping(filteredFeatures1, filteredFeatures2));
    }

    /// Returns a mapping of the features between [features1] and [features2].
    ///
    /// The return is a list of pairs in which the first element is the progress of a feature in [features1] and the
    /// second element is the progress of the feature in [features2] that we mapped it to. The list is sorted by the
    /// first element. To do this:
    ///
    /// 1) Compute the distance for all pairs of features in ([features1] x [features2]).
    /// 2) Sort ascending by such distance.
    /// 3) Try to add them, from smallest distance to biggest, ensuring that:
    ///    a) The features we are mapping haven't been mapped yet.
    ///    b) We are not adding a crossing in the mapping. Since the mapping is sorted by the first element of each
    ///       pair, this means that the second elements of each pair are monotonically increasing, except maybe one
    ///       time (counting all pairs of consecutive elements, and the last element to first element).
    public static IReadOnlyList<(double, double)> DoMapping(
        IReadOnlyList<ProgressableFeature> features1,
        IReadOnlyList<ProgressableFeature> features2)
    {
        var distanceVertexList = new List<DistanceVertex>();

        foreach (ProgressableFeature f1 in features1)
        {
            foreach (ProgressableFeature f2 in features2)
            {
                double d = FeatureDistSquared(f1.Feature, f2.Feature);
                if (d != double.MaxValue)
                {
                    distanceVertexList.Add(new DistanceVertex(d, f1, f2));
                }
            }
        }

        // Dart's own algorithm: regular shapes give many equal distances, and the order they come out in decides
        // which corners get paired.
        DartListSort.Sort(distanceVertexList, static (a, b) => a.Distance.CompareTo(b.Distance));

        var helper = new MappingHelper();

        foreach (DistanceVertex d in distanceVertexList)
        {
            helper.AddMapping(d.F1, d.F2);
        }

        // The mapping needs at least two pairs to be valid.
        if (helper.Mapping.Count == 0)
        {
            // No candidate pair was usable, fall back to the identity mapping.
            return [(0.0, 0.0), (0.5, 0.5)];
        }

        if (helper.Mapping.Count == 1)
        {
            // All but one candidate pair were rejected, synthesize a second pair half a turn away from the
            // surviving one on both shapes.
            (double f1, double f2) = helper.Mapping[0];
            return [(f1, f2), ((f1 + 0.5) % 1, (f2 + 0.5) % 1)];
        }

        return helper.Mapping;
    }

    private sealed class MappingHelper
    {
        // List of mappings from progress in the start shape to progress in the end shape. We keep this list sorted by
        // the first element.
        public List<(double First, double Second)> Mapping { get; } = [];

        // Which features in the start shape have we used and which in the end shape.
        private readonly HashSet<ProgressableFeature> _usedF1 = [];
        private readonly HashSet<ProgressableFeature> _usedF2 = [];

        public void AddMapping(ProgressableFeature f1, ProgressableFeature f2)
        {
            // We don't want to map the same feature twice.
            if (_usedF1.Contains(f1) || _usedF2.Contains(f2))
            {
                return;
            }

            // List is sorted, find where we need to insert this new mapping.
            int index = ShapeUtils.BinarySearchBy(
                Mapping,
                static it => it.First,
                static (a, b) => a.CompareTo(b),
                f1.Progress);

            // Two features at exactly the same progress, e.g. the sharp corners at a duplicated vertex, can't both be
            // mapped. The first one to get here took the spot.
            if (index >= 0)
            {
                return;
            }

            int insertionIndex = -index - 1;
            int n = Mapping.Count;

            // We can always add the first 1 element.
            if (n >= 1)
            {
                (double before1, double before2) = Mapping[(insertionIndex + n - 1) % n];
                (double after1, double after2) = Mapping[insertionIndex % n];

                // We don't want features that are way too close to each other, that will make the DoubleMapper
                // unstable, and ValidateProgress rejects them.
                if (DoubleMapping.ProgressDistance(f1.Progress, before1) <= ShapeUtils.DistanceEpsilon
                    || DoubleMapping.ProgressDistance(f1.Progress, after1) <= ShapeUtils.DistanceEpsilon
                    || DoubleMapping.ProgressDistance(f2.Progress, before2) <= ShapeUtils.DistanceEpsilon
                    || DoubleMapping.ProgressDistance(f2.Progress, after2) <= ShapeUtils.DistanceEpsilon)
                {
                    return;
                }

                // When we have 2 or more elements, we need to ensure we are not adding extra crossings.
                if (n > 1 && !DoubleMapping.ProgressInRange(f2.Progress, before2, after2))
                {
                    return;
                }
            }

            // All good, we can add the mapping.
            Mapping.Insert(insertionIndex, (f1.Progress, f2.Progress));
            _usedF1.Add(f1);
            _usedF2.Add(f2);
        }
    }

    /// Returns the squared distance between the representative points of two features on the two different shapes.
    ///
    /// This information is used to determine how to map features (and the curves that make up those features).
    public static double FeatureDistSquared(PolygonFeature f1, PolygonFeature f2)
    {
        if (f1 is CornerFeature corner1 && f2 is CornerFeature corner2 && corner1.Convex != corner2.Convex)
        {
            // Simple hack to force all features to map only to features of the same concavity, by returning an
            // infinitely large distance in that case.
            return double.MaxValue;
        }

        return (FeatureRepresentativePoint(f1) - FeatureRepresentativePoint(f2)).DistanceSquared;
    }

    /// Returns the point that best represents [feature] when matching features between two shapes.
    public static Offset FeatureRepresentativePoint(PolygonFeature feature)
    {
        IReadOnlyList<CubicBezier> cubics = feature.Cubics;
        double x = (cubics[0].Anchor0X + cubics[^1].Anchor1X) / 2;
        double y = (cubics[0].Anchor0Y + cubics[^1].Anchor1Y) / 2;
        return new Offset(x, y);
    }
}
