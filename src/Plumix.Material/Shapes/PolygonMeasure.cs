using Plumix.Foundation;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/polygon_measure.dart

/// A [RoundedPolygon] whose cubics have been measured, so that each one is associated with the [0..1] progress range it
/// covers along the outline.
internal sealed class MeasuredPolygon
{
    private readonly IMeasurer _measurer;
    private readonly List<MeasuredCubic> _cubics;

    private MeasuredPolygon(
        IMeasurer measurer,
        IReadOnlyList<ProgressableFeature> features,
        IReadOnlyList<CubicBezier> cubics,
        double[] outlineProgress)
    {
        if (outlineProgress.Length != cubics.Count + 1)
        {
            throw new ArgumentException(
                "Outline progress length is expected to be the cubics length + 1",
                nameof(outlineProgress));
        }

        if (outlineProgress[0] != 0)
        {
            throw new ArgumentException(
                "First outline progress value is expected to be zero",
                nameof(outlineProgress));
        }

        if (outlineProgress[^1] != 1)
        {
            throw new ArgumentException(
                "Last outline progress value is expected to be one",
                nameof(outlineProgress));
        }

        _measurer = measurer;
        Features = features;

        var measuredCubics = new List<MeasuredCubic>();
        double startOutlineProgress = 0.0;
        for (int i = 0; i < cubics.Count; i++)
        {
            // Filter out "empty" cubics.
            if (outlineProgress[i + 1] - outlineProgress[i] > ShapeUtils.DistanceEpsilon)
            {
                measuredCubics.Add(new MeasuredCubic(
                    measurer,
                    cubics[i],
                    startOutlineProgress,
                    outlineProgress[i + 1]));
                // The next measured cubic will start exactly where this one ends.
                startOutlineProgress = outlineProgress[i + 1];
            }
        }

        // We could have removed empty cubics at the end. Ensure the last measured cubic ends at 1.
        measuredCubics[^1].UpdateProgressRange(endOutlineProgress: 1);
        _cubics = measuredCubics;
    }

    public static MeasuredPolygon Measure(IMeasurer measurer, RoundedPolygon polygon)
    {
        var cubics = new List<CubicBezier>();
        var featureToCubic = new List<(PolygonFeature Feature, int CubicIndex)>();

        // Get the cubics from the polygon, at the same time, extract the features and keep a reference to the
        // representative cubic we will use.
        foreach (PolygonFeature feature in polygon.Features)
        {
            IReadOnlyList<CubicBezier> featureCubics = feature.Cubics;
            for (int cubicIndex = 0; cubicIndex < featureCubics.Count; cubicIndex++)
            {
                if (feature is CornerFeature && cubicIndex == featureCubics.Count / 2)
                {
                    featureToCubic.Add((feature, cubics.Count));
                }

                cubics.Add(featureCubics[cubicIndex]);
            }
        }

        double[] measures = new double[cubics.Count + 1];
        double totalMeasure = 0.0;

        for (int i = 0; i < cubics.Count; i++)
        {
            double measure = measurer.MeasureCubic(cubics[i]);
            if (measure < 0)
            {
                throw new InvalidOperationException("Measured cubic is expected to be greater or equal to zero");
            }

            totalMeasure += measure;
            measures[i + 1] = totalMeasure;
        }

        double[] outlineProgress = new double[measures.Length];
        if (totalMeasure < ShapeUtils.DistanceEpsilon)
        {
            // A degenerate polygon, e.g. one with all of its points coincident, has no measurable outline to divide by.
            // Space the cubics evenly along the progress range instead, so the polygon can still be morphed.
            for (int i = 0; i < measures.Length; i++)
            {
                outlineProgress[i] = (double)i / cubics.Count;
            }
        }
        else
        {
            for (int i = 0; i < measures.Length; i++)
            {
                outlineProgress[i] = measures[i] / totalMeasure;
            }
        }

        var features = new ProgressableFeature[featureToCubic.Count];
        for (int i = 0; i < features.Length; i++)
        {
            (PolygonFeature feature, int ix) = featureToCubic[i];
            features[i] = new ProgressableFeature(
                ShapeUtils.PositiveModulo((outlineProgress[ix] + outlineProgress[ix + 1]) / 2, 1),
                feature);
        }

        return new MeasuredPolygon(measurer, features, cubics, outlineProgress);
    }

    public IReadOnlyList<ProgressableFeature> Features { get; }

    public MeasuredCubic First => _cubics[0];

    public MeasuredCubic Last => _cubics[^1];

    public int Length => _cubics.Count;

    public MeasuredCubic this[int index] => _cubics[index];

    public MeasuredCubic? CubicAtOrNull(int index) => index < 0 || index >= _cubics.Count ? null : _cubics[index];

    /// Finds the point in the input list of measured cubics that passes the given outline progress, and generates a new
    /// [MeasuredPolygon] (equivalent to this), that starts at that point.
    ///
    /// This usually means cutting the cubic that crosses the outline progress (unless the cut is at one of its ends).
    /// For example, given outline progress 0.4 and measured cubics on these outline progress ranges:
    ///
    /// c1 [0 -> 0.2] c2 [0.2 -> 0.5] c3 [0.5 -> 1.0]
    ///
    /// c2 will be cut in two, at the given outline progress, we can name these c2a [0.2 -> 0.4] and c2b [0.4 -> 0.5]
    ///
    /// The return then will have measured cubics [c2b, c3, c1, c2a], and they will have their outline progress ranges
    /// adjusted so the new list starts at 0.
    ///
    /// c2b [0 -> 0.1] c3 [0.1 -> 0.6] c1 [0.6 -> 0.8] c2a [0.8 -> 1.0]
    public MeasuredPolygon CutAndShift(double cuttingPoint)
    {
        if (cuttingPoint < 0 || cuttingPoint > 1)
        {
            throw new ArgumentException("Cutting point is expected to be between 0 and 1", nameof(cuttingPoint));
        }

        if (cuttingPoint < ShapeUtils.DistanceEpsilon)
        {
            return this;
        }

        // Find the index of cubic we want to cut
        int targetIndex = _cubics.FindIndex(
            c => cuttingPoint >= c.StartOutlineProgress && cuttingPoint <= c.EndOutlineProgress);
        MeasuredCubic target = _cubics[targetIndex];

        // Cut the target cubic. b1, b2 are two resulting cubics after cut
        (MeasuredCubic b1, MeasuredCubic b2) = target.CutAtProgress(cuttingPoint);

        // Construct the list of the cubics we need:
        // * The second part of the target cubic (after the cut)
        // * All cubics after the target, until the end + All cubics from the start, before the target cubic
        // * The first part of the target cubic (before the cut)
        var retCubics = new List<CubicBezier>(_cubics.Count + 1) { b2.Cubic };
        for (int i = 1; i < _cubics.Count; i++)
        {
            retCubics.Add(_cubics[(i + targetIndex) % _cubics.Count].Cubic);
        }

        retCubics.Add(b1.Cubic);

        // Construct the array of outline progress.
        // For example, if we have 3 cubics with outline progress [0 .. 0.3], [0.3 .. 0.8] & [0.8 .. 1.0], and we cut +
        // shift at 0.6:
        // 0.  0123456789
        //     |--|--/-|-|
        // The outline progresses will start at 0 (the cutting point, that shifts to 0.0), then 0.8 - 0.6 = 0.2, then
        // 1 - 0.6 = 0.4, then 0.3 - 0.6 + 1 = 0.7, then 1 (the cutting point again), all together: (0.0, 0.2, 0.4, 0.7,
        // 1.0)
        double[] retOutlineProgress = new double[_cubics.Count + 2];

        for (int i = 0; i < _cubics.Count + 2; i++)
        {
            if (i == 0)
            {
                retOutlineProgress[i] = 0;
            }
            else if (i == _cubics.Count + 1)
            {
                retOutlineProgress[i] = 1;
            }
            else
            {
                int cubicIndex = (targetIndex + i - 1) % _cubics.Count;
                double progress = ShapeUtils.PositiveModulo(_cubics[cubicIndex].EndOutlineProgress - cuttingPoint, 1);

                // Only the first cubic may end at 0. For any other cubic, 0 means its end was a rounding error before
                // the cutting point and wrapped around: it ends at 1, or it would be dropped as empty below.
                if (i > 1 && progress == 0)
                {
                    progress = 1;
                }

                retOutlineProgress[i] = progress;
            }
        }

        // Shift the feature's outline progress too.
        var newFeatures = new ProgressableFeature[Features.Count];
        for (int i = 0; i < newFeatures.Length; i++)
        {
            newFeatures[i] = new ProgressableFeature(
                ShapeUtils.PositiveModulo(Features[i].Progress - cuttingPoint, 1),
                Features[i].Feature);
        }

        // Filter out all empty cubics (i.e. start and end anchor are (almost) the same point.)
        return new MeasuredPolygon(_measurer, newFeatures, retCubics, retOutlineProgress);
    }
}

/// A [MeasuredCubic] holds information about the cubic itself, the feature (if any) associated with it, and the outline
/// progress values (start and end) for the cubic.
///
/// This information is used to match cubics between shapes that lie at similar outline progress positions along their
/// respective shapes (after matching features and shifting).
///
/// Outline progress is a value in [0..1) that represents the distance traveled along the overall outline path of the
/// shape.
internal sealed class MeasuredCubic
{
    public MeasuredCubic(
        IMeasurer measurer,
        CubicBezier cubic,
        double startOutlineProgress,
        double endOutlineProgress)
    {
        if (!(startOutlineProgress >= 0 && startOutlineProgress <= 1))
        {
            throw new ArgumentOutOfRangeException(
                nameof(startOutlineProgress),
                "startOutlineProgress has to be in [0..1] range");
        }

        if (!(endOutlineProgress >= 0 && endOutlineProgress <= 1))
        {
            throw new ArgumentOutOfRangeException(
                nameof(endOutlineProgress),
                "endOutlineProgress has to be in range [0..1]");
        }

        if (!(endOutlineProgress >= startOutlineProgress))
        {
            throw new ArgumentException(
                "endOutlineProgress is expected to be equal or greater than startOutlineProgress",
                nameof(endOutlineProgress));
        }

        Measurer = measurer;
        Cubic = cubic;
        StartOutlineProgress = startOutlineProgress;
        EndOutlineProgress = endOutlineProgress;
        MeasuredSize = measurer.MeasureCubic(cubic);
    }

    public IMeasurer Measurer { get; }

    public CubicBezier Cubic { get; }

    public double MeasuredSize { get; }

    public double StartOutlineProgress { get; private set; }

    public double EndOutlineProgress { get; private set; }

    public void UpdateProgressRange(double? startOutlineProgress = null, double? endOutlineProgress = null)
    {
        double start = startOutlineProgress ?? StartOutlineProgress;
        double end = endOutlineProgress ?? EndOutlineProgress;

        if (end < start)
        {
            throw new ArgumentException(
                "endOutlineProgress is expected to be equal or greater than startOutlineProgress",
                nameof(endOutlineProgress));
        }

        StartOutlineProgress = start;
        EndOutlineProgress = end;
    }

    /// Cuts this [MeasuredCubic] into two at the given outline progress value.
    public (MeasuredCubic First, MeasuredCubic Second) CutAtProgress(double cutOutlineProgress)
    {
        // Floating point errors further up can cause cutOutlineProgress to land just slightly outside of the start/end
        // progress for this cubic, so we limit it to those bounds to avoid further errors later
        double boundedCutOutlineProgress = Math.Clamp(cutOutlineProgress, StartOutlineProgress, EndOutlineProgress);
        double outlineProgressSize = EndOutlineProgress - StartOutlineProgress;
        double progressFromStart = boundedCutOutlineProgress - StartOutlineProgress;

        // Note that in earlier parts of the computation, we have empty MeasuredCubics (cubics with progressSize == 0),
        // but those cubics are filtered out before this method is called.
        double relativeProgress = progressFromStart / outlineProgressSize;
        double t = Measurer.FindCubicCutPoint(Cubic, relativeProgress * MeasuredSize);

        if (t < 0 || t > 1)
        {
            throw new ArgumentException("CubicBezier cut point is expected to be between 0 and 1.");
        }

        // c1/c2 are the two new cubics, then we return MeasuredCubics created from them.
        (CubicBezier c1, CubicBezier c2) = Cubic.Split(t);
        return (
            new MeasuredCubic(Measurer, c1, StartOutlineProgress, boundedCutOutlineProgress),
            new MeasuredCubic(Measurer, c2, boundedCutOutlineProgress, EndOutlineProgress));
    }

    public override string ToString() =>
        "MeasuredCubic(outlineProgress="
        + $"[{BindingBase.DartDoubleToString(StartOutlineProgress)} .. "
        + $"{BindingBase.DartDoubleToString(EndOutlineProgress)}], "
        + $"size={BindingBase.DartDoubleToString(MeasuredSize)}, cubic={Cubic})";
}

/// Interface for measuring a cubic (Dart's `Measurer`). Implementations can use whatever algorithm desired to produce
/// these measurement values.
internal interface IMeasurer
{
    /// Returns size of given cubic, according to however the implementation wants to measure the size (angle, length,
    /// etc). It has to be greater or equal to 0.
    double MeasureCubic(CubicBezier cubic);

    /// Given a cubic and a measure that should be between 0 and the value returned by [MeasureCubic] (if not, it will
    /// be capped), finds the parameter t of the cubic at which that measure is reached.
    double FindCubicCutPoint(CubicBezier cubic, double measure);
}

/// Approximates the arc lengths of cubics by splitting the arc into segments and calculating their sizes. The more
/// segments, the more accurate the result will be to the true arc length. The default implementation has at least 98.5%
/// accuracy on the case of a circular arc, which is the worst case for our standard shapes.
internal sealed class LengthMeasurer : IMeasurer
{
    // The minimum number needed to achieve up to 98.5% accuracy from the true arc length.
    private const int Segments = 3;

    private LengthMeasurer()
    {
    }

    /// Dart's canonicalized `const LengthMeasurer()`.
    public static LengthMeasurer Instance { get; } = new();

    public double MeasureCubic(CubicBezier cubic) => ClosestProgressTo(cubic, double.PositiveInfinity).Measure;

    public double FindCubicCutPoint(CubicBezier cubic, double measure) => ClosestProgressTo(cubic, measure).Progress;

    private static (double Progress, double Measure) ClosestProgressTo(CubicBezier cubic, double threshold)
    {
        if (threshold <= 0.0)
        {
            return (0.0, 0.0);
        }

        double total = 0.0;
        double remainder = threshold;
        double prevX = cubic.Anchor0X;
        double prevY = cubic.Anchor0Y;

        for (int i = 1; i <= Segments; i++)
        {
            double progress = (double)i / Segments;
            double x = cubic.PointAtX(progress);
            double y = cubic.PointAtY(progress);
            double dx = x - prevX;
            double dy = y - prevY;
            double segment = Math.Sqrt(dx * dx + dy * dy);

            if (segment >= remainder)
            {
                return (progress - (1.0 - remainder / segment) / Segments, threshold);
            }

            remainder -= segment;
            total += segment;
            prevX = x;
            prevY = y;
        }

        return (1.0, total);
    }
}
