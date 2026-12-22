namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/shapes/double_mapping.dart

/// [DoubleMapper] creates mappings from values in the [0..1) source space to values in the [0..1) target space,
/// and back.
///
/// This mapping is created given a finite list of representative mappings, and this is extended to the whole
/// interval by linear interpolation, and wrapping around.
///
/// For example, if we have mappings 0.2 to 0.5 and 0.4 to 0.6, then 0.3 (which is in the middle of the source
/// interval) will be mapped to 0.55 (the middle of the targets for the interval), 0.21 will map to 0.505, and so
/// on.
///
/// As a more complete example, if we use x to represent a value in the source space and y for the target space,
/// and given as input the mappings 0 to 0, 0.5 to 0.25, this will create a mapping that:
/// { if x in [0 .. 0.5] } y = x / 2 { if x in [0.5 .. 1] } y = 0.25 + (x - 0.5) * 1.5 = x * 1.5 - 0.5
///
/// The mapping can also be used the other way around (using the [MapBack] function), resulting in:
/// { if y in [0 .. 0.25] } x = y * 2 { if y in [0.25 .. 1] } x = (y + 0.5) / 1.5
/// This is used to create mappings of progress values between the start and end shape, which is then used to insert
/// new curves and match curves overall.
internal sealed class DoubleMapper
{
    private readonly double[] _sourceValues;
    private readonly double[] _targetValues;

    public DoubleMapper(IReadOnlyList<(double Source, double Target)> mappings)
    {
        _sourceValues = new double[mappings.Count];
        _targetValues = new double[mappings.Count];
        for (int i = 0; i < mappings.Count; i++)
        {
            (_sourceValues[i], _targetValues[i]) = mappings[i];
        }

        DoubleMapping.ValidateProgress(_sourceValues);
        DoubleMapping.ValidateProgress(_targetValues);
    }

    // Any 2 points in the (x, x) diagonal, with x in the [0, 1) range, define the identity mapping. They are spread
    // out as much as possible to minimize floating point errors.
    public static DoubleMapper Identity { get; } = new([(0.0, 0.0), (0.5, 0.5)]);

    /// Maps a value from the source to the target space.
    public double Map(double x) => DoubleMapping.LinearMap(_sourceValues, _targetValues, x);

    /// Maps a value from the target back to the source space.
    public double MapBack(double x) => DoubleMapping.LinearMap(_targetValues, _sourceValues, x);
}

/// The top-level functions of Dart's `double_mapping.dart`.
internal static class DoubleMapping
{
    /// Checks if the given progress is in the given progress range.
    ///
    /// Since progress is in the [0..1) interval and wraps, there is a special case when [progressTo] is less than
    /// [progressFrom]. For example, if the progress range is 0.7 to 0.2, both 0.8 and 0.1 are inside and 0.5 is
    /// outside.
    public static bool ProgressInRange(double progress, double progressFrom, double progressTo)
    {
        if (progressTo >= progressFrom)
        {
            return progress >= progressFrom && progress <= progressTo;
        }

        return progress >= progressFrom || progress <= progressTo;
    }

    /// Maps from one set of progress values to another.
    ///
    /// This is used to retrieve the value on one shape that maps to the appropriate value on the other.
    public static double LinearMap(double[] xValues, double[] yValues, double x)
    {
        if (!(x >= 0 && x <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(x), $"Invalid progress {x}");
        }

        int segmentStartIndex = -1;

        for (int i = 0; i < xValues.Length; i++)
        {
            if (ProgressInRange(x, xValues[i], xValues[(i + 1) % xValues.Length]))
            {
                segmentStartIndex = i;
                break;
            }
        }

        if (segmentStartIndex == -1)
        {
            throw new InvalidOperationException("segmentStartIndex not found.");
        }

        int segmentEndIndex = (segmentStartIndex + 1) % xValues.Length;
        double segmentSizeX = ShapeUtils.PositiveModulo(xValues[segmentEndIndex] - xValues[segmentStartIndex], 1);
        double segmentSizeY = ShapeUtils.PositiveModulo(yValues[segmentEndIndex] - yValues[segmentStartIndex], 1);
        double positionInSegment = segmentSizeX < 0.001
            ? 0.5
            : ShapeUtils.PositiveModulo(x - xValues[segmentStartIndex], 1) / segmentSizeX;

        return ShapeUtils.PositiveModulo(yValues[segmentStartIndex] + segmentSizeY * positionInSegment, 1);
    }

    /// Verifies that a list of progress values are all in the range [0.0, 1.0) and are monotonically increasing,
    /// allowing at most one wraparound.
    ///
    /// Throws [ArgumentException] if validation fails.
    public static void ValidateProgress(double[] p)
    {
        if (p.Length == 0)
        {
            throw new ArgumentException("List is empty.", nameof(p));
        }

        double prev = p[^1];
        int wraps = 0;

        foreach (double curr in p)
        {
            if (curr < 0 || curr >= 1)
            {
                throw new ArgumentException($"Progress outside of range: {string.Join(", ", p)}", nameof(p));
            }

            if (Math.Abs(ProgressDistance(curr, prev)) <= ShapeUtils.DistanceEpsilon)
            {
                throw new ArgumentException($"Progress repeats a value: {string.Join(", ", p)}", nameof(p));
            }

            if (curr < prev)
            {
                wraps++;
                if (wraps > 1)
                {
                    throw new ArgumentException($"Progress wraps more than once: {string.Join(", ", p)}", nameof(p));
                }
            }

            prev = curr;
        }
    }

    /// Distance between two progress values, considering wrap-around.
    ///
    /// For example, the distance between 0.99 and 0.0 is 0.01.
    public static double ProgressDistance(double p1, double p2)
    {
        double diff = Math.Abs(p1 - p2);
        return Math.Min(diff, 1.0 - diff);
    }
}
