namespace Plumix.Material;

// Dart parity sources: package material_color_utilities 0.13.0 (the version material_ui 1.11.1 resolves):
// quantize/quantizer_celebi.dart, quantizer_map.dart, quantizer_wsmeans.dart, quantizer_wu.dart,
// quantize/src/point_provider_lab.dart, score/score.dart and the L*a*b* part of utils/color_utils.dart.
// The MaterialTheming package behind ColorScheme.FromSeed has no public quantizer or scoring.
// Colors are ARGB ints widened to long, as Dart's are.

/// <summary>
/// An image quantizer that improves on the quality of a standard K-Means algorithm by setting the K-Means initial
/// state to the output of a Wu quantizer, instead of random centroids. Dart's <c>QuantizerCelebi</c>.
/// </summary>
internal static class QuantizerCelebi
{
    /// <summary>Returns the clusters' colors with the number of pixels in each.</summary>
    public static OrderedDictionary<long, int> Quantize(IReadOnlyList<long> pixels, int maxColors)
    {
        List<long> wuResult = new QuantizerWu().Quantize(pixels, maxColors);
        return QuantizerWsmeans.Quantize(pixels, maxColors, startingClusters: wuResult);
    }
}

/// <summary>Creates a dictionary with keys of colors, and values of count of the color.</summary>
internal static class QuantizerMap
{
    public static OrderedDictionary<long, int> Quantize(IReadOnlyList<long> pixels)
    {
        OrderedDictionary<long, int> countByColor = [];
        foreach (long pixel in pixels)
        {
            if ((pixel >> 24 & 255) < 255)
            {
                continue;
            }

            countByColor[pixel] = countByColor.GetValueOrDefault(pixel) + 1;
        }

        return countByColor;
    }
}

/// <summary>A K-Means quantizer weighted by how often each color occurs. Dart's <c>QuantizerWsmeans</c>.</summary>
internal static class QuantizerWsmeans
{
    private readonly record struct DistanceAndIndex(double Distance, int Index);

    private readonly record struct Lab(double L, double A, double B);

    public static OrderedDictionary<long, int> Quantize(
        IReadOnlyList<long> inputPixels,
        int maxColors,
        IReadOnlyList<long> startingClusters,
        int maxIterations = 5)
    {
        OrderedDictionary<long, int> pixelToCount = [];
        foreach (long inputPixel in inputPixels)
        {
            pixelToCount[inputPixel] = pixelToCount.GetValueOrDefault(inputPixel) + 1;
        }

        int pointCount = pixelToCount.Count;
        Lab[] points = [.. pixelToCount.Keys.Select(LabFromArgb)];
        int[] counts = [.. pixelToCount.Values];
        int clusterCount = Math.Min(maxColors, pointCount);
        List<Lab> clusters = [.. startingClusters.Select(LabFromArgb)];
        int additionalClustersNeeded = clusterCount - clusters.Count;
        if (additionalClustersNeeded > 0)
        {
            var random = new DartRandom(0x42688);
            List<int> indices = [];
            for (int i = 0; i < additionalClustersNeeded; i++)
            {
                // Use existing points rather than generating random centroids: a random centroid can end up with no
                // points, and then the quantizer returns fewer colors than it could.
                int index = random.NextInt(points.Length);
                while (indices.Contains(index))
                {
                    index = random.NextInt(points.Length);
                }

                indices.Add(index);
            }

            foreach (int index in indices)
            {
                clusters.Add(points[index]);
            }
        }

        int[] clusterIndices = [.. Enumerable.Range(0, pointCount).Select(index => index % clusterCount)];
        List<DistanceAndIndex>[] distanceToIndexMatrix =
        [
            .. Enumerable.Range(0, clusterCount).Select(_ =>
                Enumerable.Range(0, clusterCount).Select(index => new DistanceAndIndex(0, index)).ToList()),
        ];
        int[] pixelCountSums = new int[clusterCount];
        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            int pointsMoved = 0;
            for (int i = 0; i < clusterCount; i++)
            {
                for (int j = i + 1; j < clusterCount; j++)
                {
                    double distance = DistanceBetween(clusters[i], clusters[j]);
                    distanceToIndexMatrix[j][i] = new DistanceAndIndex(distance, i);
                    distanceToIndexMatrix[i][j] = new DistanceAndIndex(distance, j);
                }

                DartListSort.Sort(distanceToIndexMatrix[i], (a, b) => a.Distance.CompareTo(b.Distance));
            }

            for (int i = 0; i < pointCount; i++)
            {
                Lab point = points[i];
                int previousClusterIndex = clusterIndices[i];
                double previousDistance = DistanceBetween(point, clusters[previousClusterIndex]);
                double minimumDistance = previousDistance;
                int newClusterIndex = -1;
                for (int j = 0; j < clusterCount; j++)
                {
                    if (distanceToIndexMatrix[previousClusterIndex][j].Distance >= 4 * previousDistance)
                    {
                        continue;
                    }

                    double distance = DistanceBetween(point, clusters[j]);
                    if (distance < minimumDistance)
                    {
                        minimumDistance = distance;
                        newClusterIndex = j;
                    }
                }

                if (newClusterIndex != -1)
                {
                    pointsMoved++;
                    clusterIndices[i] = newClusterIndex;
                }
            }

            if (pointsMoved == 0 && iteration > 0)
            {
                break;
            }

            double[] componentASums = new double[clusterCount];
            double[] componentBSums = new double[clusterCount];
            double[] componentCSums = new double[clusterCount];
            Array.Clear(pixelCountSums);
            for (int i = 0; i < pointCount; i++)
            {
                int clusterIndex = clusterIndices[i];
                Lab point = points[i];
                int count = counts[i];
                pixelCountSums[clusterIndex] += count;
                componentASums[clusterIndex] += point.L * count;
                componentBSums[clusterIndex] += point.A * count;
                componentCSums[clusterIndex] += point.B * count;
            }

            for (int i = 0; i < clusterCount; i++)
            {
                int count = pixelCountSums[i];
                clusters[i] = count == 0
                    ? new Lab(0.0, 0.0, 0.0)
                    : new Lab(componentASums[i] / count, componentBSums[i] / count, componentCSums[i] / count);
            }
        }

        OrderedDictionary<long, int> result = [];
        for (int i = 0; i < clusterCount; i++)
        {
            int count = pixelCountSums[i];
            if (count == 0)
            {
                continue;
            }

            // An earlier cluster keeps a color that a later one rounds to as well.
            result.TryAdd(ArgbFromLab(clusters[i]), count);
        }

        return result;
    }

    private static double DistanceBetween(Lab one, Lab two)
    {
        double dL = one.L - two.L;
        double dA = one.A - two.A;
        double dB = one.B - two.B;

        // Standard CIE 1976 delta E formula also takes the square root, unneeded here: this is only ever compared.
        return dL * dL + dA * dA + dB * dB;
    }

    private static Lab LabFromArgb(long argb)
    {
        double linearR = Linearized((int)(argb >> 16 & 255));
        double linearG = Linearized((int)(argb >> 8 & 255));
        double linearB = Linearized((int)(argb & 255));
        double x = 0.41233895 * linearR + 0.35762064 * linearG + 0.18051042 * linearB;
        double y = 0.2126 * linearR + 0.7152 * linearG + 0.0722 * linearB;
        double z = 0.01932141 * linearR + 0.11916382 * linearG + 0.95034478 * linearB;
        double fx = LabF(x / 95.047);
        double fy = LabF(y / 100.0);
        double fz = LabF(z / 108.883);
        return new Lab(116.0 * fy - 16, 500.0 * (fx - fy), 200.0 * (fy - fz));
    }

    private static long ArgbFromLab(Lab lab)
    {
        double fy = (lab.L + 16.0) / 116.0;
        double fx = lab.A / 500.0 + fy;
        double fz = fy - lab.B / 200.0;
        double x = LabInvf(fx) * 95.047;
        double y = LabInvf(fy) * 100.0;
        double z = LabInvf(fz) * 108.883;
        return ArgbFromRgb(
            Delinearized(3.2413774792388685 * x + -1.5376652402851851 * y + -0.49885366846268053 * z),
            Delinearized(-0.9691452513005321 * x + 1.8758853451067872 * y + 0.04156585616912061 * z),
            Delinearized(0.05562093689691305 * x + -0.20395524564742123 * y + 1.0571799111220335 * z));
    }

    internal static long ArgbFromRgb(int red, int green, int blue) =>
        255L << 24 | (uint)(red & 255) << 16 | (uint)(green & 255) << 8 | (uint)(blue & 255);

    private static double Linearized(int rgbComponent)
    {
        double normalized = rgbComponent / 255.0;
        return normalized <= 0.040449936
            ? normalized / 12.92 * 100.0
            : Math.Pow((normalized + 0.055) / 1.055, 2.4) * 100.0;
    }

    private static int Delinearized(double rgbComponent)
    {
        double normalized = rgbComponent / 100.0;
        double delinearized = normalized <= 0.0031308
            ? normalized * 12.92
            : 1.055 * Math.Pow(normalized, 1.0 / 2.4) - 0.055;
        return Math.Clamp((int)Math.Round(delinearized * 255.0, MidpointRounding.AwayFromZero), 0, 255);
    }

    private static double LabF(double t) =>
        t > 216.0 / 24389.0 ? Math.Pow(t, 1.0 / 3.0) : (24389.0 / 27.0 * t + 16) / 116;

    private static double LabInvf(double ft)
    {
        double ft3 = ft * ft * ft;
        return ft3 > 216.0 / 24389.0 ? ft3 : (116 * ft - 16) / (24389.0 / 27.0);
    }

    /// <summary>
    /// The Dart VM's seeded <c>math.Random</c>, so an image with few colors gets the same clusters as in Flutter.
    /// </summary>
    private sealed class DartRandom
    {
        private ulong _state;

        public DartRandom(long seed)
        {
            ulong n = unchecked((ulong)seed);
            unchecked
            {
                n = ~n + (n << 21);
                n ^= n >> 24;
                n *= 265;
                n ^= n >> 14;
                n *= 21;
                n ^= n >> 28;
                n += n << 31;
            }

            _state = n == 0 ? 0x5a17 : n;
            for (int i = 0; i < 4; i++)
            {
                NextState();
            }
        }

        private void NextState() => _state = unchecked(0xffffda61UL * (uint)_state + (_state >> 32));

        public int NextInt(int max)
        {
            if ((max & -max) == max)
            {
                NextState();
                return (int)((uint)_state & (uint)(max - 1));
            }

            long rnd32;
            long result;
            do
            {
                NextState();
                rnd32 = (uint)_state;
                result = rnd32 % max;
            }
            while (rnd32 - result + max > 1L << 32);

            return (int)result;
        }
    }
}

/// <summary>
/// An image quantizer that divides the image's pixels into clusters by recursively cutting an RGB cube, based on the
/// weight of pixels in each area of the cube. Dart's <c>QuantizerWu</c>.
/// </summary>
internal sealed class QuantizerWu
{
    private const int IndexBits = 5;
    private const int MaxIndex = 32;
    private const int SideLength = 33;
    private const int TotalSize = 35937;

    private readonly long[] _weights = new long[TotalSize];
    private readonly long[] _momentsR = new long[TotalSize];
    private readonly long[] _momentsG = new long[TotalSize];
    private readonly long[] _momentsB = new long[TotalSize];
    private readonly double[] _moments = new double[TotalSize];
    private Box[] _cubes = [];

    private enum Direction { Red, Green, Blue }

    private readonly record struct MaximizeResult(int CutLocation, double Maximum);

    private sealed class Box
    {
        public int R0;
        public int R1;
        public int G0;
        public int G1;
        public int B0;
        public int B1;
        public int Vol;
    }

    public List<long> Quantize(IReadOnlyList<long> pixels, int colorCount)
    {
        ConstructHistogram(QuantizerMap.Quantize(pixels));
        ComputeMoments();
        return CreateResult(CreateBoxes(colorCount));
    }

    private static int GetIndex(int r, int g, int b) =>
        (r << (IndexBits * 2)) + (r << (IndexBits + 1)) + (g << IndexBits) + r + g + b;

    private void ConstructHistogram(OrderedDictionary<long, int> pixels)
    {
        foreach ((long pixel, int count) in pixels)
        {
            int red = (int)(pixel >> 16 & 255);
            int green = (int)(pixel >> 8 & 255);
            int blue = (int)(pixel & 255);
            const int bitsToRemove = 8 - IndexBits;
            int index = GetIndex(
                (red >> bitsToRemove) + 1,
                (green >> bitsToRemove) + 1,
                (blue >> bitsToRemove) + 1);
            _weights[index] += count;
            _momentsR[index] += (long)red * count;
            _momentsG[index] += (long)green * count;
            _momentsB[index] += (long)blue * count;
            _moments[index] += (double)count * (red * red + green * green + blue * blue);
        }
    }

    private void ComputeMoments()
    {
        for (int r = 1; r < SideLength; ++r)
        {
            long[] area = new long[SideLength];
            long[] areaR = new long[SideLength];
            long[] areaG = new long[SideLength];
            long[] areaB = new long[SideLength];
            double[] area2 = new double[SideLength];
            for (int g = 1; g < SideLength; g++)
            {
                long line = 0;
                long lineR = 0;
                long lineG = 0;
                long lineB = 0;
                double line2 = 0.0;
                for (int b = 1; b < SideLength; b++)
                {
                    int index = GetIndex(r, g, b);
                    line += _weights[index];
                    lineR += _momentsR[index];
                    lineG += _momentsG[index];
                    lineB += _momentsB[index];
                    line2 += _moments[index];

                    area[b] += line;
                    areaR[b] += lineR;
                    areaG[b] += lineG;
                    areaB[b] += lineB;
                    area2[b] += line2;

                    int previousIndex = GetIndex(r - 1, g, b);
                    _weights[index] = _weights[previousIndex] + area[b];
                    _momentsR[index] = _momentsR[previousIndex] + areaR[b];
                    _momentsG[index] = _momentsG[previousIndex] + areaG[b];
                    _momentsB[index] = _momentsB[previousIndex] + areaB[b];
                    _moments[index] = _moments[previousIndex] + area2[b];
                }
            }
        }
    }

    private int CreateBoxes(int maxColorCount)
    {
        _cubes = [.. Enumerable.Range(0, maxColorCount).Select(_ => new Box())];
        _cubes[0] = new Box { R1 = MaxIndex, G1 = MaxIndex, B1 = MaxIndex };

        double[] volumeVariance = new double[maxColorCount];
        int next = 0;
        int generatedColorCount = maxColorCount;
        for (int i = 1; i < maxColorCount; i++)
        {
            if (Cut(_cubes[next], _cubes[i]))
            {
                volumeVariance[next] = _cubes[next].Vol > 1 ? Variance(_cubes[next]) : 0.0;
                volumeVariance[i] = _cubes[i].Vol > 1 ? Variance(_cubes[i]) : 0.0;
            }
            else
            {
                volumeVariance[next] = 0.0;
                i--;
            }

            next = 0;
            double temp = volumeVariance[0];
            for (int j = 1; j <= i; j++)
            {
                if (volumeVariance[j] > temp)
                {
                    temp = volumeVariance[j];
                    next = j;
                }
            }

            if (temp <= 0.0)
            {
                generatedColorCount = i + 1;
                break;
            }
        }

        return generatedColorCount;
    }

    private List<long> CreateResult(int colorCount)
    {
        // Dart collects the colors as map keys, so a repeated color counts once.
        OrderedDictionary<long, int> colors = [];
        for (int i = 0; i < colorCount; ++i)
        {
            Box cube = _cubes[i];
            long weight = Volume(cube, _weights);
            if (weight > 0)
            {
                colors.TryAdd(
                    QuantizerWsmeans.ArgbFromRgb(
                        Round(Volume(cube, _momentsR), weight),
                        Round(Volume(cube, _momentsG), weight),
                        Round(Volume(cube, _momentsB), weight)),
                    0);
            }
        }

        return [.. colors.Keys];
    }

    private static int Round(long moment, long weight) =>
        (int)Math.Round((double)moment / weight, MidpointRounding.AwayFromZero);

    private double Variance(Box cube)
    {
        long dr = Volume(cube, _momentsR);
        long dg = Volume(cube, _momentsG);
        long db = Volume(cube, _momentsB);
        double xx = _moments[GetIndex(cube.R1, cube.G1, cube.B1)]
                    - _moments[GetIndex(cube.R1, cube.G1, cube.B0)]
                    - _moments[GetIndex(cube.R1, cube.G0, cube.B1)]
                    + _moments[GetIndex(cube.R1, cube.G0, cube.B0)]
                    - _moments[GetIndex(cube.R0, cube.G1, cube.B1)]
                    + _moments[GetIndex(cube.R0, cube.G1, cube.B0)]
                    + _moments[GetIndex(cube.R0, cube.G0, cube.B1)]
                    - _moments[GetIndex(cube.R0, cube.G0, cube.B0)];
        long hypotenuse = dr * dr + dg * dg + db * db;
        return xx - (double)hypotenuse / Volume(cube, _weights);
    }

    private bool Cut(Box one, Box two)
    {
        long wholeR = Volume(one, _momentsR);
        long wholeG = Volume(one, _momentsG);
        long wholeB = Volume(one, _momentsB);
        long wholeW = Volume(one, _weights);

        MaximizeResult maxRResult = Maximize(
            one, Direction.Red, one.R0 + 1, one.R1, wholeR, wholeG, wholeB, wholeW);
        MaximizeResult maxGResult = Maximize(
            one, Direction.Green, one.G0 + 1, one.G1, wholeR, wholeG, wholeB, wholeW);
        MaximizeResult maxBResult = Maximize(
            one, Direction.Blue, one.B0 + 1, one.B1, wholeR, wholeG, wholeB, wholeW);

        Direction cutDirection;
        double maxR = maxRResult.Maximum;
        double maxG = maxGResult.Maximum;
        double maxB = maxBResult.Maximum;
        if (maxR >= maxG && maxR >= maxB)
        {
            cutDirection = Direction.Red;
            if (maxRResult.CutLocation < 0)
            {
                return false;
            }
        }
        else if (maxG >= maxR && maxG >= maxB)
        {
            cutDirection = Direction.Green;
        }
        else
        {
            cutDirection = Direction.Blue;
        }

        two.R1 = one.R1;
        two.G1 = one.G1;
        two.B1 = one.B1;

        switch (cutDirection)
        {
            case Direction.Red:
                one.R1 = maxRResult.CutLocation;
                two.R0 = one.R1;
                two.G0 = one.G0;
                two.B0 = one.B0;
                break;
            case Direction.Green:
                one.G1 = maxGResult.CutLocation;
                two.R0 = one.R0;
                two.G0 = one.G1;
                two.B0 = one.B0;
                break;
            default:
                one.B1 = maxBResult.CutLocation;
                two.R0 = one.R0;
                two.G0 = one.G0;
                two.B0 = one.B1;
                break;
        }

        one.Vol = (one.R1 - one.R0) * (one.G1 - one.G0) * (one.B1 - one.B0);
        two.Vol = (two.R1 - two.R0) * (two.G1 - two.G0) * (two.B1 - two.B0);
        return true;
    }

    private MaximizeResult Maximize(
        Box cube,
        Direction direction,
        int first,
        int last,
        long wholeR,
        long wholeG,
        long wholeB,
        long wholeW)
    {
        long bottomR = Bottom(cube, direction, _momentsR);
        long bottomG = Bottom(cube, direction, _momentsG);
        long bottomB = Bottom(cube, direction, _momentsB);
        long bottomW = Bottom(cube, direction, _weights);

        double max = 0.0;
        int cut = -1;

        for (int i = first; i < last; i++)
        {
            long halfR = bottomR + Top(cube, direction, i, _momentsR);
            long halfG = bottomG + Top(cube, direction, i, _momentsG);
            long halfB = bottomB + Top(cube, direction, i, _momentsB);
            long halfW = bottomW + Top(cube, direction, i, _weights);
            if (halfW == 0)
            {
                continue;
            }

            double temp = (double)(halfR * halfR + halfG * halfG + halfB * halfB) / halfW;

            halfR = wholeR - halfR;
            halfG = wholeG - halfG;
            halfB = wholeB - halfB;
            halfW = wholeW - halfW;
            if (halfW == 0)
            {
                continue;
            }

            temp += (double)(halfR * halfR + halfG * halfG + halfB * halfB) / halfW;
            if (temp > max)
            {
                max = temp;
                cut = i;
            }
        }

        return new MaximizeResult(cut, max);
    }

    private static long Volume(Box cube, long[] moment) =>
        moment[GetIndex(cube.R1, cube.G1, cube.B1)]
        - moment[GetIndex(cube.R1, cube.G1, cube.B0)]
        - moment[GetIndex(cube.R1, cube.G0, cube.B1)]
        + moment[GetIndex(cube.R1, cube.G0, cube.B0)]
        - moment[GetIndex(cube.R0, cube.G1, cube.B1)]
        + moment[GetIndex(cube.R0, cube.G1, cube.B0)]
        + moment[GetIndex(cube.R0, cube.G0, cube.B1)]
        - moment[GetIndex(cube.R0, cube.G0, cube.B0)];

    private static long Bottom(Box cube, Direction direction, long[] moment) => direction switch
    {
        Direction.Red => -moment[GetIndex(cube.R0, cube.G1, cube.B1)]
                         + moment[GetIndex(cube.R0, cube.G1, cube.B0)]
                         + moment[GetIndex(cube.R0, cube.G0, cube.B1)]
                         - moment[GetIndex(cube.R0, cube.G0, cube.B0)],
        Direction.Green => -moment[GetIndex(cube.R1, cube.G0, cube.B1)]
                           + moment[GetIndex(cube.R1, cube.G0, cube.B0)]
                           + moment[GetIndex(cube.R0, cube.G0, cube.B1)]
                           - moment[GetIndex(cube.R0, cube.G0, cube.B0)],
        _ => -moment[GetIndex(cube.R1, cube.G1, cube.B0)]
             + moment[GetIndex(cube.R1, cube.G0, cube.B0)]
             + moment[GetIndex(cube.R0, cube.G1, cube.B0)]
             - moment[GetIndex(cube.R0, cube.G0, cube.B0)],
    };

    private static long Top(Box cube, Direction direction, int position, long[] moment) => direction switch
    {
        Direction.Red => moment[GetIndex(position, cube.G1, cube.B1)]
                         - moment[GetIndex(position, cube.G1, cube.B0)]
                         - moment[GetIndex(position, cube.G0, cube.B1)]
                         + moment[GetIndex(position, cube.G0, cube.B0)],
        Direction.Green => moment[GetIndex(cube.R1, position, cube.B1)]
                           - moment[GetIndex(cube.R1, position, cube.B0)]
                           - moment[GetIndex(cube.R0, position, cube.B1)]
                           + moment[GetIndex(cube.R0, position, cube.B0)],
        _ => moment[GetIndex(cube.R1, cube.G1, position)]
             - moment[GetIndex(cube.R1, cube.G0, position)]
             - moment[GetIndex(cube.R0, cube.G1, position)]
             + moment[GetIndex(cube.R0, cube.G0, position)],
    };
}

/// <summary>
/// Given a large set of colors, ranks them by how suitable they are for a UI theme: how much of the image has a
/// similar hue, and how colorful each one is. Dart's <c>Score</c>.
/// </summary>
internal static class ColorScore
{
    private const double TargetChroma = 48.0;
    private const double WeightProportion = 0.7;
    private const double WeightChromaAbove = 0.3;
    private const double WeightChromaBelow = 0.1;
    private const double CutoffChroma = 5.0;
    private const double CutoffExcitedProportion = 0.01;

    private readonly record struct ScoredColor(long Argb, double Hue, double Score);

    public static List<long> Score(
        OrderedDictionary<long, int> colorsToPopulation,
        int desired = 4,
        long fallbackColorArgb = 0xff4285F4)
    {
        // The HCT value of each color, and the total population of each hue.
        List<(long Argb, double Hue, double Chroma)> colorsHct = [];
        int[] huePopulation = new int[360];
        int populationSum = 0;
        foreach ((long argb, int population) in colorsToPopulation)
        {
            MaterialTheming.HctColor hct = MaterialTheming.RgbColor.FromArgb(unchecked((int)argb)).ToHct();
            colorsHct.Add((argb, hct.Hue, hct.Chroma));
            huePopulation[(int)Math.Floor(hct.Hue)] += population;
            populationSum += population;
        }

        // Hues with more usage in the neighboring 30 degree slice get a larger number.
        double[] hueExcitedProportions = new double[360];
        for (int hue = 0; hue < 360; hue++)
        {
            double proportion = huePopulation[hue] / (double)populationSum;
            for (int i = hue - 14; i < hue + 16; i++)
            {
                hueExcitedProportions[SanitizeDegrees(i)] += proportion;
            }
        }

        // Scores each color based on usage and chroma, dropping those that are unfit for a theme.
        List<ScoredColor> scored = [];
        foreach ((long argb, double hctHue, double chroma) in colorsHct)
        {
            int hue = SanitizeDegrees((int)Math.Round(hctHue, MidpointRounding.AwayFromZero));
            double proportion = hueExcitedProportions[hue];
            if (chroma < CutoffChroma || proportion <= CutoffExcitedProportion)
            {
                continue;
            }

            double proportionScore = proportion * 100.0 * WeightProportion;
            double chromaWeight = chroma < TargetChroma ? WeightChromaBelow : WeightChromaAbove;
            scored.Add(new ScoredColor(argb, hctHue, proportionScore + (chroma - TargetChroma) * chromaWeight));
        }

        DartListSort.Sort(scored, (a, b) => b.Score.CompareTo(a.Score));

        // Picks colors as far apart in hue as possible, relaxing the distance until there are enough of them.
        List<ScoredColor> chosen = [];
        for (int differenceDegrees = 90; differenceDegrees >= 15; differenceDegrees--)
        {
            chosen.Clear();
            foreach (ScoredColor entry in scored)
            {
                if (!chosen.Exists(other => HueDistance(entry.Hue, other.Hue) < differenceDegrees))
                {
                    chosen.Add(entry);
                }

                if (chosen.Count >= desired)
                {
                    break;
                }
            }

            if (chosen.Count >= desired)
            {
                break;
            }
        }

        return chosen.Count == 0 ? [fallbackColorArgb] : [.. chosen.Select(entry => entry.Argb)];
    }

    private static int SanitizeDegrees(int degrees) => (degrees % 360 + 360) % 360;

    private static double HueDistance(double a, double b) => 180.0 - Math.Abs(Math.Abs(a - b) - 180.0);
}
