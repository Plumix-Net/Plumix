// Dart parity sources:
// material_ui/lib/src/shapes/corner_rounding.dart
// material_ui/lib/src/shapes/cubic.dart
// material_ui/lib/src/shapes/features.dart
// material_ui/lib/src/shapes/double_mapping.dart
// material_ui/lib/src/shapes/feature_mapping.dart
// material_ui/lib/src/shapes/polygon_measure.dart
// Ports the tests of the same names in material_ui/test/shapes.

using Plumix.Foundation;
using Plumix.Material;
using Plumix.UI;
using Xunit;
using static Plumix.Tests.ShapeTestUtils;
using Path = Plumix.UI.Path;

namespace Plumix.Tests;

public sealed class ShapeGeometryDartParityTests
{
    // These points create a roughly circular arc in the upper-right quadrant around (0,0).
    private static readonly Offset P0 = new(1, 0);
    private static readonly Offset P1 = new(1, 0.5);
    private static readonly Offset P2 = new(0.5, 1);
    private static readonly Offset P3 = new(0, 1);
    private static readonly CubicBezier Cubic = new(P0, P1, P2, P3);

    // A triangle whose first curve starts one unit along the positive X-axis, so its start angle around the origin is
    // zero.
    private static readonly CubicBezier[] TriangleCubics =
    [
        CubicBezier.StraightLine(new Offset(1, 0), new Offset(0, 1)),
        CubicBezier.StraightLine(new Offset(0, 1), new Offset(0, -1)),
        CubicBezier.StraightLine(new Offset(0, -1), new Offset(1, 0)),
    ];

    private static readonly CubicBezier UnitLine = CubicBezier.StraightLine(Offset.Zero, new Offset(1, 0));

    [Fact]
    public void CornerRounding_Constructor()
    {
        var defaultCorner = new CornerRounding();
        Assert.Equal(0, defaultCorner.Radius);
        Assert.Equal(0, defaultCorner.Smoothing);

        CornerRounding unrounded = CornerRounding.Unrounded;
        Assert.Equal(0, unrounded.Radius);
        Assert.Equal(0, unrounded.Smoothing);

        var rounded = new CornerRounding(radius: 5);
        Assert.Equal(5, rounded.Radius);
        Assert.Equal(0, rounded.Smoothing);

        var smoothed = new CornerRounding(smoothing: 0.5);
        Assert.Equal(0, smoothed.Radius);
        Assert.Equal(0.5, smoothed.Smoothing);

        var roundedAndSmoothed = new CornerRounding(radius: 5, smoothing: 0.5);
        Assert.Equal(5, roundedAndSmoothed.Radius);
        Assert.Equal(0.5, roundedAndSmoothed.Smoothing);
    }

    [Fact]
    public void CornerRounding_RejectsOutOfRangeValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CornerRounding(radius: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CornerRounding(smoothing: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CornerRounding(smoothing: 1.1));
    }

    [Fact]
    public void CornerRounding_Equality()
    {
        Assert.Equal(new CornerRounding(5, 0.5), new CornerRounding(5, 0.5));
        Assert.Equal(new CornerRounding(5, 0.5).GetHashCode(), new CornerRounding(5, 0.5).GetHashCode());

        Assert.Equal(CornerRounding.Unrounded, new CornerRounding());

        Assert.NotEqual(new CornerRounding(radius: 5), new CornerRounding(radius: 6));
        Assert.NotEqual(new CornerRounding(smoothing: 0.5), new CornerRounding(smoothing: 0.6));
        Assert.NotEqual(new CornerRounding(radius: 1), new CornerRounding(smoothing: 1));

        Assert.NotEqual(new CornerRounding(1, 0.5).GetHashCode(), new CornerRounding(1, 0.6).GetHashCode());
        Assert.NotEqual(new CornerRounding(1, 0.5).GetHashCode(), new CornerRounding(2, 0.5).GetHashCode());
    }

    [DebugOnlyFact]
    public void CornerRounding_ToString()
    {
        Assert.Equal("CornerRounding(radius: 5.00, smoothing: 0.50)", new CornerRounding(5, 0.5).ToString());
        Assert.Equal("CornerRounding(radius: 0.25, smoothing: 0.75)", new CornerRounding(0.25, 0.75).ToString());
    }

    [Fact]
    public void Cubic_AnchorsAndControls()
    {
        Assert.Equal(P0, Cubic.Anchor0);
        Assert.Equal(P1, Cubic.Control0);
        Assert.Equal(P2, Cubic.Control1);
        Assert.Equal(P3, Cubic.Anchor1);
    }

    [Fact]
    public void Cubic_CircularArc()
    {
        CubicBezier arcCubic = CubicBezier.CircularArc(Offset.Zero, P0, P3);
        Assert.Equal(P0, arcCubic.Anchor0);
        Assert.Equal(P3, arcCubic.Anchor1);
    }

    [Fact]
    public void Cubic_Reversed()
    {
        CubicBezier reverseCubic = Cubic.Reversed;
        Assert.Equal(P3, reverseCubic.Anchor0);
        Assert.Equal(P2, reverseCubic.Control0);
        Assert.Equal(P1, reverseCubic.Control1);
        Assert.Equal(P0, reverseCubic.Anchor1);
    }

    private static void ExpectBetween(Offset end0, Offset end1, Offset actual)
    {
        Assert.InRange(actual.Dx, Math.Min(end0.Dx, end1.Dx), Math.Max(end0.Dx, end1.Dx));
        Assert.InRange(actual.Dy, Math.Min(end0.Dy, end1.Dy), Math.Max(end0.Dy, end1.Dy));
    }

    [Fact]
    public void Cubic_StraightLine()
    {
        CubicBezier lineCubic = CubicBezier.StraightLine(P0, P3);
        Assert.Equal(P0, lineCubic.Anchor0);
        Assert.Equal(P3, lineCubic.Anchor1);
        ExpectBetween(P0, P3, lineCubic.Control0);
        ExpectBetween(P0, P3, lineCubic.Control1);
    }

    [Fact]
    public void Cubic_Split()
    {
        (CubicBezier split0, CubicBezier split1) = Cubic.Split(0.5);
        Assert.Equal(Cubic.Anchor0, split0.Anchor0);
        Assert.Equal(Cubic.Anchor1, split1.Anchor1);
        ExpectBetween(Cubic.Anchor0, Cubic.Anchor1, split0.Anchor1);
        ExpectBetween(Cubic.Anchor0, Cubic.Anchor1, split1.Anchor0);
    }

    [Fact]
    public void Cubic_PointAt()
    {
        ExpectBetween(Cubic.Anchor0, Cubic.Anchor1, Cubic.PointAt(0.5));
        Offset halfway = CubicBezier.StraightLine(P0, P3).PointAt(0.5);
        ExpectPointsEqualish(new Offset(P0.Dx + 0.5 * (P3.Dx - P0.Dx), P0.Dy + 0.5 * (P3.Dy - P0.Dy)), halfway);
    }

    [Fact]
    public void Cubic_Transform()
    {
        ExpectCubicsEqualish(Cubic, Cubic.Transformed(IdentityTransform()));

        CubicBezier transformedCubic = Cubic.Transformed(ScaleTransform(3, 3));
        ExpectPointsEqualish(P0 * 3, transformedCubic.Anchor0);
        ExpectPointsEqualish(P1 * 3, transformedCubic.Control0);
        ExpectPointsEqualish(P2 * 3, transformedCubic.Control1);
        ExpectPointsEqualish(P3 * 3, transformedCubic.Anchor1);

        var translationVector = new Offset(200, 300);
        transformedCubic = Cubic.Transformed(TranslateTransform(200, 300));
        ExpectPointsEqualish(Cubic.Anchor0 + translationVector, transformedCubic.Anchor0);
        ExpectPointsEqualish(Cubic.Control0 + translationVector, transformedCubic.Control0);
        ExpectPointsEqualish(Cubic.Control1 + translationVector, transformedCubic.Control1);
        ExpectPointsEqualish(Cubic.Anchor1 + translationVector, transformedCubic.Anchor1);
    }

    [Fact]
    public void Cubic_PointHasZeroLength()
    {
        Assert.True(CubicBezier.Point(new Offset(10, 10)).IsZeroLength);
    }

    [Fact]
    public void Cubic_EqualityComparesPointsByValue()
    {
        var equalCubic = new CubicBezier(P0, P1, P2, P3);

        Assert.NotSame(Cubic, equalCubic);
        Assert.Equal(Cubic, equalCubic);
        Assert.Equal(Cubic.GetHashCode(), equalCubic.GetHashCode());
        Assert.NotEqual(Cubic, new CubicBezier(P0, P1, P2, Offset.Zero));
    }

    [DebugOnlyFact]
    public void Cubic_ToString()
    {
        Assert.Equal(
            "CubicBezier(anchor0: (0.00, 0.00), control0: (1.00, 0.00), "
            + "control1: (2.00, 0.00), anchor1: (3.00, 0.00))",
            LineCubic(0, 1, 2, 3).ToString());
        Assert.Equal(
            "CubicBezier(anchor0: (0.00, 0.00), control0: (0.25, 0.50), "
            + "control1: (0.75, 0.12), anchor1: (1.00, 1.00))",
            new CubicBezier(Offset.Zero, new Offset(0.25, 0.5), new Offset(0.75, 0.123), new Offset(1, 1)).ToString());
    }

    [Fact]
    public void PathFromCubics_StartAngleIsInRadians()
    {
        // A quarter turn moves the start point to one unit along the positive Y-axis.
        Path path = CubicBezier.PathFromCubics(TriangleCubics, startAngle: Math.PI / 2);
        ExpectPointsEqualish(new Offset(0, 1), PathStartPoint(path));
    }

    [Fact]
    public void PathFromCubics_StartAngleRotatesAroundRotationPivot()
    {
        var pivot = new Offset(5, 5);
        // A diamond around the pivot, whose first curve starts at angle zero from it.
        CubicBezier[] diamond =
        [
            CubicBezier.StraightLine(new Offset(6, 5), new Offset(5, 6)),
            CubicBezier.StraightLine(new Offset(5, 6), new Offset(4, 5)),
            CubicBezier.StraightLine(new Offset(4, 5), new Offset(5, 4)),
            CubicBezier.StraightLine(new Offset(5, 4), new Offset(6, 5)),
        ];

        Path path = CubicBezier.PathFromCubics(diamond, startAngle: Math.PI / 2, rotationPivot: pivot);

        // A quarter turn gives back the same diamond, so the bounds stay centered on the pivot. Only the start point
        // changes, landing on the next vertex. Rotating about the origin would move the bounds instead.
        ExpectPointsEqualish(pivot, path.GetBounds().Center);
        ExpectPointsEqualish(new Offset(5, 6), PathStartPoint(path));
    }

    [Fact]
    public void PathFromCubics_RepeatPathDoublesTheContour()
    {
        double single = CubicBezier.PathFromCubics(TriangleCubics).ComputeMetrics().First().Length;
        double doubled = CubicBezier.PathFromCubics(TriangleCubics, repeatPath: true).ComputeMetrics().First().Length;
        ExpectEqualish(single * 2, doubled);
    }

    [Fact]
    public void PathFromCubics_ClosePathClosesTheContour()
    {
        Assert.True(CubicBezier.PathFromCubics(TriangleCubics).ComputeMetrics().First().IsClosed);
        Assert.False(CubicBezier.PathFromCubics(TriangleCubics, closePath: false).ComputeMetrics().First().IsClosed);
    }

    [Fact]
    public void Feature_CannotBuildEmptyFeatures()
    {
        Assert.Throws<ArgumentException>(() => PolygonFeature.ConvexCorner([]));
        Assert.Throws<ArgumentException>(() => PolygonFeature.ConcaveCorner([]));
        Assert.Throws<ArgumentException>(() => PolygonFeature.Ignorable([]));
    }

    [Fact]
    public void Feature_CannotBuildNonContinuousFeatures()
    {
        CubicBezier cubic1 = CubicBezier.StraightLine(Offset.Zero, new Offset(1, 1));
        CubicBezier cubic2 = CubicBezier.StraightLine(new Offset(10, 10), new Offset(11, 11));

        Assert.Throws<ArgumentException>(() => PolygonFeature.ConvexCorner([cubic1, cubic2]));
        Assert.Throws<ArgumentException>(() => PolygonFeature.ConcaveCorner([cubic1, cubic2]));
        Assert.Throws<ArgumentException>(() => PolygonFeature.Ignorable([cubic1, cubic2]));
    }

    [Fact]
    public void Feature_FactoriesBuildTheirKind()
    {
        ExpectFeaturesEqualish(
            new CornerFeature([UnitLine], convex: false),
            PolygonFeature.ConcaveCorner([UnitLine]));
        ExpectFeaturesEqualish(new CornerFeature([UnitLine]), PolygonFeature.ConvexCorner([UnitLine]));
        ExpectFeaturesEqualish(new EdgeFeature([UnitLine]), PolygonFeature.Edge(UnitLine));
        ExpectFeaturesEqualish(new EdgeFeature([UnitLine]), PolygonFeature.Ignorable([UnitLine]));
    }

    [Fact]
    public void Feature_EqualityComparesCubicsByValue()
    {
        CubicBezier cubic = LineCubic(0, 1, 2, 3);
        CubicBezier equalCubic = LineCubic(0, 1, 2, 3);
        CubicBezier otherCubic = LineCubic(0, 1, 2, 4);

        Assert.Equal(new EdgeFeature([cubic]), new EdgeFeature([equalCubic]));
        Assert.Equal(new EdgeFeature([cubic]).GetHashCode(), new EdgeFeature([equalCubic]).GetHashCode());
        Assert.NotEqual(new EdgeFeature([cubic]), new EdgeFeature([otherCubic]));
        Assert.NotEqual(new EdgeFeature([cubic]), new EdgeFeature([cubic, otherCubic]));

        Assert.Equal(new CornerFeature([cubic]), new CornerFeature([equalCubic]));
        Assert.Equal(new CornerFeature([cubic]).GetHashCode(), new CornerFeature([equalCubic]).GetHashCode());
        Assert.NotEqual(new CornerFeature([cubic]), new CornerFeature([otherCubic]));
    }

    [Fact]
    public void Feature_EqualityDistinguishesEdgesFromCorners()
    {
        PolygonFeature edge = new EdgeFeature([UnitLine]);
        PolygonFeature corner = new CornerFeature([UnitLine]);

        // Asserted in both directions because only CornerFeature overrides equality to check for its own type, so the
        // edge side is what pins the runtime type check on the base class.
        Assert.False(edge.Equals(corner));
        Assert.False(corner.Equals(edge));
    }

    [Fact]
    public void Feature_EqualityDistinguishesConvexFromConcaveCorners()
    {
        var convex = new CornerFeature([UnitLine]);
        var concave = new CornerFeature([UnitLine], convex: false);

        Assert.NotEqual(convex, concave);
        Assert.NotEqual(convex.GetHashCode(), concave.GetHashCode());
    }

    [Fact]
    public void Feature_EqualityComparesReversedAndTransformedFeaturesByValue()
    {
        CubicBezier cubic = LineCubic(0, 1, 2, 3);
        CubicBezier reversedCubic = LineCubic(3, 2, 1, 0);
        CubicBezier translatedCubic = LineCubic(1, 2, 3, 4, y: 2);

        Assert.Equal(new EdgeFeature([reversedCubic]), new EdgeFeature([cubic]).Reversed);
        Assert.Equal(
            new EdgeFeature([translatedCubic]),
            new EdgeFeature([cubic]).Transformed(TranslateTransform(1, 2)));

        Assert.Equal(new CornerFeature([reversedCubic], convex: false), new CornerFeature([cubic]).Reversed);
        Assert.Equal(
            new CornerFeature([translatedCubic]),
            new CornerFeature([cubic]).Transformed(TranslateTransform(1, 2)));
    }

    [DebugOnlyFact]
    public void Feature_ToStringNamesTheFeatureType()
    {
        CubicBezier cubic = LineCubic(0, 1, 2, 3);
        const string cubicString =
            "CubicBezier(anchor0: (0.00, 0.00), control0: (1.00, 0.00), "
            + "control1: (2.00, 0.00), anchor1: (3.00, 0.00))";

        Assert.Equal($"EdgeFeature(cubics: [{cubicString}])", new EdgeFeature([cubic]).ToString());
        Assert.Equal(
            $"CornerFeature(cubics: [{cubicString}], convex: false)",
            new CornerFeature([cubic], convex: false).ToString());
    }

    private static CubicBezier LineCubic(double x0, double x1, double x2, double x3, double y = 0) =>
        new(new Offset(x0, y), new Offset(x1, y), new Offset(x2, y), new Offset(x3, y));

    private static void ValidateMapping(DoubleMapper mapper, Func<double, double> expectedFunction)
    {
        for (int i = 0; i < 10000; i++)
        {
            double source = i / 10000.0;
            double target = expectedFunction(source);

            ExpectEqualish(target, mapper.Map(source));
            ExpectEqualish(source, mapper.MapBack(target));
        }
    }

    [Fact]
    public void DoubleMapper_IdentityMapping()
    {
        ValidateMapping(DoubleMapper.Identity, static x => x);
    }

    [Fact]
    public void DoubleMapper_SimpleMapping()
    {
        // Map the first half of the start source to the first quarter of the target.
        ValidateMapping(
            new DoubleMapper([(0, 0), (0.5, 0.25)]),
            static x => x < 0.5 ? x / 2 : (3 * x - 1) / 2);
    }

    [Fact]
    public void DoubleMapper_TargetWraps()
    {
        // mapping applies a "+ 0.5".
        ValidateMapping(new DoubleMapper([(0, 0.5), (0.1, 0.6)]), static x => (x + 0.5) % 1);
    }

    [Fact]
    public void DoubleMapper_SourceWraps()
    {
        // Values on the source wrap (this is still the "+ 0.5" function).
        ValidateMapping(new DoubleMapper([(0.5, 0), (0.1, 0.6)]), static x => (x + 0.5) % 1);
    }

    [Fact]
    public void DoubleMapper_BothWrap()
    {
        // Just the identity function.
        ValidateMapping(
            new DoubleMapper([(0.5, 0.5), (0.75, 0.75), (0.1, 0.1), (0.49, 0.49)]),
            static x => x);
    }

    [Fact]
    public void DoubleMapper_MultiplePoint()
    {
        ValidateMapping(new DoubleMapper([(0.4, 0.2), (0.5, 0.22), (0, 0.8)]), static x =>
        {
            if (x < 0.4)
            {
                return (0.8 + x) % 1;
            }

            if (x < 0.5)
            {
                return 0.2 + (x - 0.4) / 5;
            }

            // maps a change of 0.5 in the source to a change 0.58 in the target, hence the 1.16.
            return 0.22 + (x - 0.5) * 1.16;
        });
    }

    [Fact]
    public void DoubleMapper_TargetDoubleWrapThrows()
    {
        Assert.Throws<ArgumentException>(
            () => new DoubleMapper([(0.0, 0.0), (0.3, 0.6), (0.6, 0.3), (0.9, 0.9)]));
    }

    [Fact]
    public void DoubleMapper_SourceDoubleWrapThrows()
    {
        Assert.Throws<ArgumentException>(
            () => new DoubleMapper([(0.0, 0.0), (0.6, 0.3), (0.3, 0.6), (0.9, 0.9)]));
    }

    // Returns the distances between the representative points of the features that were mapped, largest first.
    private static double[] MappedDistances(RoundedPolygon p1, RoundedPolygon p2)
    {
        IReadOnlyList<ProgressableFeature> f1 = MeasuredPolygon.Measure(LengthMeasurer.Instance, p1).Features;
        IReadOnlyList<ProgressableFeature> f2 = MeasuredPolygon.Measure(LengthMeasurer.Instance, p2).Features;

        // Maps progress in p1 to progress in p2.
        return
        [
            .. FeatureMapping.DoMapping(f1, f2)
                .Select(pair => FeatureMapping.FeatureDistSquared(
                    f1.First(f => f.Progress == pair.Item1).Feature,
                    f2.First(f => f.Progress == pair.Item2).Feature))
                .OrderDescending(),
        ];
    }

    [Fact]
    public void FeatureMapping_Triangles()
    {
        double[] distances = MappedDistances(
            new RoundedPolygon(3, rounding: new CornerRounding(0.2)),
            new RoundedPolygon(3));
        Assert.All(distances, static d => Assert.True(d < 0.1));
    }

    [Theory]
    [InlineData(3, 4)]
    [InlineData(4, 3)]
    public void FeatureMapping_BetweenTriangleAndSquare(int startVertices, int endVertices)
    {
        // We have one exact match (both have points at 0 degrees), and 2 close ones.
        double[] distances = MappedDistances(new RoundedPolygon(startVertices), new RoundedPolygon(endVertices));
        Assert.Equal(3, distances.Length);
        ExpectEqualish(distances[0], distances[1]);
        Assert.True(distances[0] < 0.3);
        Assert.True(distances[2] < 1e-6);
    }

    [Fact]
    public void FeatureMapping_SquareRotatedToTriangle()
    {
        // We have a very bad mapping (the triangle vertex just in the middle of one of the square's sides) and 2 decent
        // ones.
        double[] distances = MappedDistances(
            new RoundedPolygon(4).Transformed(PointRotator(45)),
            new RoundedPolygon(3));
        Assert.Equal(3, distances.Length);
        Assert.True(distances[0] > 0.5);
        ExpectEqualish(distances[1], distances[2]);
        Assert.True(distances[2] < 0.1);
    }

    [Fact]
    public void FeatureMapping_DoesNotCrash()
    {
        // Verify that complicated shapes can me matched (this used to crash before).
        RoundedPolygon checkmark = RoundedPolygon.FromVertices(
        [
            new Offset(400, -304),
            new Offset(240, -464),
            new Offset(296, -520),
            new Offset(400, -416),
            new Offset(664, -680),
            new Offset(720, -624),
            new Offset(400, -304),
        ]).Normalized();
        RoundedPolygon verySunny = RoundedPolygon.Star(
            numVerticesPerRadius: 8,
            innerRadius: 0.65,
            rounding: new CornerRounding(0.15)).Normalized();

        double[] distances = MappedDistances(checkmark, verySunny);

        // Most vertices on the checkmark map to a feature in the second shape.
        Assert.Equal(6, distances.Length);
        // And they are close enough
        Assert.True(distances[0] < 0.15);
    }

    [Fact]
    public void FeatureMapping_DoesNotCrashWhenAllButOneCandidatePairIsRejected()
    {
        // Both shapes have two corners, and the corners of the first shape sit almost at the same progress. After the
        // closest candidate pair is mapped, the remaining one is rejected for being within the distance epsilon of the
        // existing mapping, leaving a single pair, which is not enough for a valid mapping on its own.
        PolygonFeature corner1 =
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(Offset.Zero, new Offset(0.1, 0))]);
        PolygonFeature corner2 =
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(new Offset(1, 1), new Offset(1.1, 1))]);

        ProgressableFeature[] features1 = [new(0, corner1), new(0.000001, corner2)];
        ProgressableFeature[] features2 = [new(0, corner1), new(0.5, corner2)];

        Assert.Equal(2, FeatureMapping.DoMapping(features1, features2).Count);
        FeatureMapping.FeatureMapper(features1, features2);
    }

    [Fact]
    public void FeatureMapping_SkipsASecondFeatureAtExactlyTheSameProgress()
    {
        // A polygon with a duplicated vertex has two sharp corners at the same point, and so at the same progress. Only
        // one of them can be mapped.
        PolygonFeature corner1 = PolygonFeature.ConvexCorner([CubicBezier.Point(Offset.Zero)]);
        PolygonFeature corner2 = PolygonFeature.ConvexCorner([CubicBezier.Point(Offset.Zero)]);
        PolygonFeature corner3 =
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(new Offset(1, 1), new Offset(1.1, 1))]);

        ProgressableFeature[] features1 = [new(0, corner1), new(0, corner2), new(0.5, corner3)];
        ProgressableFeature[] features2 = [new(0, corner1), new(0.25, corner2), new(0.5, corner3)];

        Assert.Equal([(0.0, 0.0), (0.5, 0.5)], FeatureMapping.DoMapping(features1, features2));
        FeatureMapping.FeatureMapper(features1, features2);
    }

    private static MeasuredPolygon MeasureIrregular(RoundedPolygon polygon)
    {
        MeasuredPolygon measuredPolygon = MeasuredPolygon.Measure(LengthMeasurer.Instance, polygon);

        Assert.Equal(0, measuredPolygon.First.StartOutlineProgress);
        Assert.Equal(1, measuredPolygon.Last.EndOutlineProgress);

        for (int index = 0; index < measuredPolygon.Length; index++)
        {
            MeasuredCubic measuredCubic = measuredPolygon[index];

            if (index > 0)
            {
                Assert.Equal(measuredPolygon[index - 1].EndOutlineProgress, measuredCubic.StartOutlineProgress);
            }

            Assert.True(measuredCubic.EndOutlineProgress >= measuredCubic.StartOutlineProgress);
        }

        for (int index = 0; index < measuredPolygon.Features.Count; index++)
        {
            double progress = measuredPolygon.Features[index].Progress;
            Assert.True(progress is >= 0 and < 1, $"Feature #{index} has invalid progress: {progress}");
        }

        return measuredPolygon;
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(20)]
    public void Measure_SharpRegularPolygon(int sides)
    {
        MeasuredPolygon measuredPolygon = MeasureIrregular(new RoundedPolygon(sides));
        Assert.Equal(sides, measuredPolygon.Length);

        for (int index = 0; index < measuredPolygon.Length; index++)
        {
            ExpectEqualish((double)index / sides, measuredPolygon[index].StartOutlineProgress);
        }
    }

    [Theory]
    [InlineData(0.15)]
    [InlineData(0.5)]
    [InlineData(1)]
    public void Measure_RoundedHexagon(double radius)
    {
        MeasureIrregular(new RoundedPolygon(6, rounding: new CornerRounding(radius)));
    }

    [Fact]
    public void Measure_Circle()
    {
        // White box test: As the length measurer approximates arcs by linear segments, this test validates if the
        // chosen segment count approximates the arc length up to an error of 1.5% from the true length.
        RoundedPolygon polygon = RoundedPolygon.Circle(numVertices: 4);
        double actualLength = polygon.Cubics.Sum(LengthMeasurer.Instance.MeasureCubic);
        const double expectedLength = 2 * Math.PI;

        Assert.InRange(actualLength, expectedLength * (1 - 0.015), expectedLength * (1 + 0.015));
    }

    [Fact]
    public void Measure_IrregularTriangleAngle()
    {
        MeasureIrregular(RoundedPolygon.FromVertices(
            [new Offset(0, -1), new Offset(1, 1), new Offset(0, 0.5), new Offset(-1, 1)],
            perVertexRounding:
            [
                new CornerRounding(0.2, 0.5),
                new CornerRounding(0.2, 0.5),
                new CornerRounding(0.4),
                new CornerRounding(0.2, 0.5),
            ]));
    }

    [Fact]
    public void Measure_QuarterAngle()
    {
        MeasureIrregular(RoundedPolygon.FromVertices(
            [new Offset(-1, -1), new Offset(1, -1), new Offset(1, 1), new Offset(-1, 1)],
            perVertexRounding:
            [
                CornerRounding.Unrounded,
                CornerRounding.Unrounded,
                new CornerRounding(0.5, 0.5),
                CornerRounding.Unrounded,
            ]));
    }

    [Fact]
    public void Measure_HourGlass()
    {
        // Regression test: Legacy measurer (AngleMeasurer) would skip the diagonal sides as they are 0 degrees from the
        // center.
        RoundedPolygon polygon = RoundedPolygon.FromVertices(
        [
            // lower glass
            Offset.Zero,
            new Offset(1, 1),
            new Offset(-1, 1),
            // upper glass
            Offset.Zero,
            new Offset(-1, -1),
            new Offset(1, -1),
        ]);

        double diagonal = Math.Sqrt(2);
        const double horizontal = 2;
        double total = 4 * diagonal + 2 * horizontal;
        double[] progresses =
        [
            diagonal / total,
            horizontal / total,
            diagonal / total,
            diagonal / total,
            horizontal / total,
            diagonal / total,
        ];

        MeasuredPolygon measuredPolygon = MeasureIrregular(polygon);
        Assert.Equal(progresses.Length, measuredPolygon.Length);
        for (int index = 0; index < measuredPolygon.Length; index++)
        {
            ExpectEqualish(progresses[index], ProgressSpan(measuredPolygon[index]));
        }
    }

    private static double ProgressSpan(MeasuredCubic cubic) => cubic.EndOutlineProgress - cubic.StartOutlineProgress;

    [Fact]
    public void Measure_HandlesEmptyFeatureLast()
    {
        MeasureIrregular(RoundedPolygon.FromFeatures(
        [
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(Offset.Zero, new Offset(1, 1))]),
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(new Offset(1, 1), new Offset(1, 0))]),
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(new Offset(1, 0), Offset.Zero)]),
            // Empty feature at the end.
            PolygonFeature.ConvexCorner([CubicBezier.StraightLine(Offset.Zero, Offset.Zero)]),
        ]));
    }

    [Fact]
    public void Measure_ZeroPerimeterPolygon()
    {
        MeasuredPolygon measuredPolygon = MeasureIrregular(new RoundedPolygon(4, radius: 0));

        // With no lengths to go by, the cubics are spaced evenly instead.
        double expectedSpan = 1.0 / measuredPolygon.Length;
        for (int index = 0; index < measuredPolygon.Length; index++)
        {
            ExpectEqualish(expectedSpan, ProgressSpan(measuredPolygon[index]));
        }
    }

    [Fact]
    public void Measure_CutAndShiftKeepsACubicThatEndsARoundingErrorBeforeTheCut()
    {
        MeasuredPolygon measured = MeasuredPolygon.Measure(LengthMeasurer.Instance, new RoundedPolygon(3));
        double boundary = measured[0].EndOutlineProgress;

        // The smallest double above the boundary. The cut then falls on the second cubic, and the first one ends a
        // rounding error before it, so close that its shifted end wraps around to 0 instead of 1.
        double cut = boundary + 1e-16;
        Assert.True(cut > boundary);
        Assert.Equal(0, ShapeUtils.PositiveModulo(boundary - cut, 1));

        MeasuredPolygon shifted = measured.CutAndShift(cut);

        // All three edges survive, starting from the second one.
        Assert.Equal(3, shifted.Length);
        ExpectCubicsEqualish(measured[1].Cubic, shifted[0].Cubic);
        ExpectCubicsEqualish(measured[2].Cubic, shifted[1].Cubic);
        ExpectCubicsEqualish(measured[0].Cubic, shifted[2].Cubic);
        for (int index = 0; index < shifted.Length; index++)
        {
            ExpectEqualish(1.0 / 3, ProgressSpan(shifted[index]));
        }
    }

    [Fact]
    public void Measure_FindCubicCutPointAtMeasureZeroReturnsTheCurveStart()
    {
        Assert.Equal(0, LengthMeasurer.Instance.FindCubicCutPoint(CubicBezier.Point(Offset.Zero), 0));
        Assert.Equal(0, LengthMeasurer.Instance.FindCubicCutPoint(UnitLine, 0));
    }

    // C#-only: `DartListSort` replaces `List.sort`, so check it sorts at every length its branches depend on.
    [Fact]
    public void DartListSort_SortsShortAndLongLists()
    {
        var random = new Random(1);
        foreach (int length in new[] { 0, 1, 2, 32, 33, 34, 100, 1000 })
        {
            foreach (int range in new[] { 1, 2, 10, 100000 })
            {
                List<int> list = [.. Enumerable.Range(0, length).Select(_ => random.Next(range))];
                List<int> expected = [.. list.Order()];
                DartListSort.Sort(list, static (a, b) => a.CompareTo(b));
                Assert.Equal(expected, list);
            }
        }
    }
}
