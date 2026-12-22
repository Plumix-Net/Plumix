// Dart parity sources:
// material_ui/lib/src/shapes/rounded_polygon.dart
// material_ui/lib/src/shapes/morph.dart
// Ports polygon_test.dart, rounded_polygon_test.dart, shapes_test.dart and morph_test.dart of material_ui/test/shapes.

using Plumix.Foundation;
using Plumix.Material;
using Plumix.UI;
using Xunit;
using static Plumix.Tests.ShapeTestUtils;
using Path = Plumix.UI.Path;

namespace Plumix.Tests;

public sealed class RoundedPolygonDartParityTests
{
    private static readonly CornerRounding Rounding = new(0.1);
    private static readonly CornerRounding[] PerVertexRounded = [Rounding, Rounding, Rounding, Rounding];

    private static readonly RoundedPolygon Square = new(4);
    private static readonly RoundedPolygon Poly1 = new(3, center: new Offset(0.5, 0.5));
    private static readonly RoundedPolygon Poly2 = new(4, center: new Offset(0.5, 0.5));
    private static readonly Morph Morph11 = new(Poly1, Poly1);
    private static readonly Morph Morph12 = new(Poly1, Poly2);

    private static readonly Offset MinusOne = new(-1, -1);
    private static readonly Offset One = new(1, 1);

    [Fact]
    public void Construction()
    {
        Assert.Throws<ArgumentException>(() => new RoundedPolygon(2));

        // We can't be too specific on how exactly the square is constructed, but we can at least test whether all
        // points are within the unit square.
        ExpectInBounds(Square.Cubics, MinusOne, One);
        ExpectInBounds(new RoundedPolygon(4, radius: 2).Cubics, MinusOne * 2, One * 2);
        ExpectInBounds(
            new RoundedPolygon(4, center: new Offset(1, 2)).Cubics,
            new Offset(0, 1),
            new Offset(2, 3));
        ExpectInBounds(new RoundedPolygon(4, rounding: Rounding).Cubics, MinusOne, One);
        ExpectInBounds(new RoundedPolygon(4, perVertexRounding: PerVertexRounded).Cubics, MinusOne, One);
    }

    [Fact]
    public void FromVertices()
    {
        Offset[] verts = [new(1, 0), new(0, 1), new(-1, 0), new(0, -1)];

        Assert.Throws<ArgumentException>(() => RoundedPolygon.FromVertices(verts[..2]));

        ExpectInBounds(RoundedPolygon.FromVertices(verts).Cubics, MinusOne, One);

        var offset = new Offset(1, 2);
        ExpectInBounds(
            RoundedPolygon.FromVertices([.. verts.Select(v => v + offset)], center: offset).Cubics,
            new Offset(0, 1),
            new Offset(2, 3));

        ExpectInBounds(RoundedPolygon.FromVertices(verts, rounding: Rounding).Cubics, MinusOne, One);
        ExpectInBounds(RoundedPolygon.FromVertices(verts, perVertexRounding: PerVertexRounded).Cubics, MinusOne, One);
    }

    [Fact]
    public void Rectangle_RequiresPositiveDimensions()
    {
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Rectangle(width: 0));
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Rectangle(width: -1));
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Rectangle(height: 0));
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Rectangle(height: -1));
    }

    [Fact]
    public void StarAndPillStar_RequireAtLeast3VerticesPerRadius()
    {
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Star(numVerticesPerRadius: 2));
        Assert.Throws<ArgumentException>(() => RoundedPolygon.PillStar(numVerticesPerRadius: 2));
    }

    [Fact]
    public void Bounds()
    {
        ExpectUnitBounds(Square.CalculateApproximateBounds());
        ExpectUnitBounds(Square.CalculateBounds());

        // A rounded square's approximate bounds will be larger due to control points.
        var roundedSquare = new RoundedPolygon(4, rounding: new CornerRounding(0.2));
        Assert.True(roundedSquare.CalculateBounds().Width < roundedSquare.CalculateApproximateBounds().Width);

        var pentagon = new RoundedPolygon(5);
        Assert.True(pentagon.CalculateMaxBounds().Width > pentagon.CalculateApproximateBounds().Width);

        static void ExpectUnitBounds(Rect bounds)
        {
            ExpectEqualish(-1, bounds.Left);
            ExpectEqualish(-1, bounds.Top);
            ExpectEqualish(1, bounds.Right);
            ExpectEqualish(1, bounds.Bottom);
        }
    }

    [Fact]
    public void Center()
    {
        ExpectPointsEqualish(Offset.Zero, Square.Center);

        RoundedPolygon polygon = RoundedPolygon.FromVertices([Offset.Zero, new(1, 0), new(0, 1), new(1, 1)]);
        Assert.Equal(new Offset(0.5, 0.5), polygon.Center);
    }

    [Fact]
    public void Transform()
    {
        // First, make sure the shape doesn't change when transformed by the identity.
        ExpectCubicListsEqualish(Square.Cubics, Square.Transformed(IdentityTransform()).Cubics);

        // Now create a function which translates points by (1, 2) and make sure the shape is translated similarly by
        // it.
        ShapePointTransformer translator = TranslateTransform(1, 2);
        ExpectCubicListsEqualish(
            [.. Square.Cubics.Select(cubic => cubic.Transformed(translator))],
            Square.Transformed(translator).Cubics);
    }

    [Fact]
    public void Features_NonZeroCubicsMakeUpThePolygon()
    {
        // Verify that cubics of polygon == nonzero cubics of features of that polygon.
        // Note the Equalish test since some points may be adjusted in conversion from raw cubics in the feature to the
        // cubics list for the shape.
        ExpectCubicListsEqualish(
            Square.Cubics,
            [.. Square.Features.SelectMany(static f => f.Cubics).Where(static c => !c.IsZeroLength)]);
    }

    [Fact]
    public void CubicsAndFeatures_AreUnmodifiable()
    {
        var polygon = new RoundedPolygon(4);
        PolygonFeature edge = PolygonFeature.Edge(CubicBezier.StraightLine(Offset.Zero, new Offset(1, 0)));
        var cubics = (IList<CubicBezier>)polygon.Cubics;
        var features = (IList<PolygonFeature>)polygon.Features;

        Assert.Throws<NotSupportedException>(cubics.Clear);
        Assert.Throws<NotSupportedException>(() => cubics.Add(edge.Cubics[0]));
        Assert.Throws<NotSupportedException>(features.Clear);
        Assert.Throws<NotSupportedException>(() => features.Add(edge));
    }

    [Fact]
    public void FromFeatures_DoesNotAliasTheListItIsGiven()
    {
        IReadOnlyList<PolygonFeature> expected = new RoundedPolygon(4).Features;
        List<PolygonFeature> features = [.. expected];
        RoundedPolygon polygon = RoundedPolygon.FromFeatures(features);
        int cubicCount = polygon.Cubics.Count;

        features.Clear();

        Assert.Equal(expected, polygon.Features);
        Assert.Equal(cubicCount, polygon.Cubics.Count);
    }

    [DebugOnlyFact]
    public void ToString_CountsTheFeaturesAndCubicsInsteadOfListingThem()
    {
        // Four corners and four edges. The sharp corners are zero-length cubics, which the polygon leaves out of its
        // cubics.
        Assert.Equal("RoundedPolygon(center: Offset(0.0, 0.0), features: 8, cubics: 4)", Square.ToString());

        // Rounded corners add curves, but this stays a single short line.
        var rounded = new RoundedPolygon(4, rounding: new CornerRounding(0.2));
        Assert.Equal(
            $"RoundedPolygon(center: Offset(0.0, 0.0), features: 8, cubics: {rounded.Cubics.Count})",
            rounded.ToString());
        Assert.True(rounded.Cubics.Count > 8);
        Assert.True(rounded.ToString().Length < 100);
    }

    [Fact]
    public void Transform_KeepsContiguousAnchorsEqual()
    {
        RoundedPolygon poly = new RoundedPolygon(4, rounding: new CornerRounding(7.0 / 15)).Transformed((x, y) =>
        {
            Offset point = new Offset(x, y).Rotate(45).Scale(648, 648).Translate(540, 1212);
            return (point.Dx, point.Dy);
        });

        for (int i = 0; i < poly.Cubics.Count; i++)
        {
            // It has to be the same point.
            Assert.Equal(poly.Cubics[i].Anchor1, poly.Cubics[(i + 1) % poly.Cubics.Count].Anchor0);
        }
    }

    [Fact]
    public void Empty()
    {
        var poly = new RoundedPolygon(6, radius: 0, rounding: new CornerRounding(0.1));
        Assert.Single(poly.Cubics);

        CubicBezier cubic = Assert.Single(poly.Transformed(ScaleTransform(10, 20)).Cubics);
        Assert.True(cubic.IsZeroLength);
    }

    [Fact]
    public void EmptySide()
    {
        // Triangle with one point repeated.
        RoundedPolygon poly1 = RoundedPolygon.FromVertices([Offset.Zero, new(1, 0), new(1, 0), new(0, 1)]);
        // Triangle.
        RoundedPolygon poly2 = RoundedPolygon.FromVertices([Offset.Zero, new(1, 0), new(0, 1)]);
        ExpectCubicListsEqualish(poly1.Cubics, poly2.Cubics);
    }

    [Fact]
    public void FromFeatures_ThrowsForTooFewFeatures()
    {
        Assert.Throws<ArgumentException>(() => RoundedPolygon.FromFeatures([]));
        Assert.Throws<ArgumentException>(
            () => RoundedPolygon.FromFeatures([new CornerFeature([CubicBezier.Point(Offset.Zero)])]));
    }

    [Fact]
    public void FromFeatures_ThrowsForNonContinuousFeatures()
    {
        CubicBezier cubic1 = CubicBezier.StraightLine(Offset.Zero, new Offset(1, 0));
        CubicBezier cubic2 = CubicBezier.StraightLine(new Offset(10, 10), new Offset(20, 20));
        Assert.Throws<ArgumentException>(
            () => RoundedPolygon.FromFeatures([PolygonFeature.Edge(cubic1), PolygonFeature.Edge(cubic2)]));
    }

    [Fact]
    public void FromFeatures_ReconstructsPolygons()
    {
        var smoothed = new CornerRounding(0.5, 0.2);
        List<RoundedPolygon> polygons =
        [
            RoundedPolygon.Rectangle(),
            RoundedPolygon.Rectangle(rounding: smoothed),
            RoundedPolygon.Pill(),
            RoundedPolygon.PillStar(rounding: smoothed),
        ];
        for (int i = 3; i <= 20; i++)
        {
            polygons.Add(RoundedPolygon.Circle(numVertices: i));
            polygons.Add(RoundedPolygon.Star(numVerticesPerRadius: i));
            polygons.Add(RoundedPolygon.Star(numVerticesPerRadius: i, rounding: smoothed));
        }

        foreach (RoundedPolygon polygon in polygons)
        {
            ExpectPolygonsEqualish(polygon, RoundedPolygon.FromFeatures(polygon.Features));
        }
    }

    [Fact]
    public void Normalized_HandlesADegeneratePointPolygon()
    {
        RoundedPolygon normalized = new RoundedPolygon(4).Transformed(static (_, _) => (0.5, 0.5)).Normalized();

        Assert.All(normalized.Cubics.SelectMany(Coordinates), static c => Assert.False(double.IsNaN(c)));
    }

    [Fact]
    public void Equality_ComparesFeaturesByValue()
    {
        RoundedPolygon circle = RoundedPolygon.Circle();
        RoundedPolygon equalCircle = RoundedPolygon.Circle();

        Assert.NotSame(circle, equalCircle);
        Assert.Equal(circle, equalCircle);
        Assert.True(circle == equalCircle);
        Assert.Equal(circle.GetHashCode(), equalCircle.GetHashCode());
        Assert.NotEqual(circle, RoundedPolygon.Circle(numVertices: 12));
        Assert.True(circle != RoundedPolygon.Circle(numVertices: 12));

        RoundedPolygon first = RoundedPolygon.FromFeatures(circle.Features);
        RoundedPolygon second = RoundedPolygon.FromFeatures([.. circle.Features]);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_DistinguishesCenters()
    {
        IReadOnlyList<PolygonFeature> features = RoundedPolygon.Circle().Features;
        RoundedPolygon basePolygon = RoundedPolygon.FromFeatures(features);
        RoundedPolygon sameCenter = RoundedPolygon.FromFeatures(features, basePolygon.Center);
        RoundedPolygon movedCenter = RoundedPolygon.FromFeatures(features, basePolygon.Center + new Offset(0.1, 0));

        Assert.Equal(basePolygon, sameCenter);
        Assert.Equal(basePolygon.GetHashCode(), sameCenter.GetHashCode());
        Assert.NotEqual(basePolygon, movedCenter);
    }

    [Fact]
    public void ToPath_RotatesAroundThePolygonCenter()
    {
        // A diamond filling the unit square, with its first vertex at angle zero from its center.
        RoundedPolygon diamond = RoundedPolygon.FromVertices([new(1, 0.5), new(0.5, 1), new(0, 0.5), new(0.5, 0)]);
        Assert.Equal(new Offset(0.5, 0.5), diamond.Center);

        Path path = diamond.ToPath(startAngle: Math.PI / 2);

        // A quarter turn gives back the same diamond, so the bounds do not move. Only the start point changes, landing
        // on the next vertex. Rotating about the origin would push the diamond out of the unit square.
        ExpectPointsEqualish(new Offset(0.5, 0.5), path.GetBounds().Center);
        ExpectPointsEqualish(new Offset(0.5, 1), PathStartPoint(path));
    }

    [Fact]
    public void RoundingSpaceUsage()
    {
        RoundedPolygon polygon = RoundedPolygon.FromVertices(
            [Offset.Zero, new(1, 0), new(0.5, 1)],
            perVertexRounding: [new CornerRounding(1), new CornerRounding(1, 1), CornerRounding.Unrounded]);

        // Since there is not enough room in the p0 -> p1 side even for the roundings, we shouldn't take smoothing into
        // account, so the corners should end in the middle point.
        CubicBezier lowerEdge = Assert.Single(polygon.Features.First(static f => f is EdgeFeature).Cubics);
        ExpectEqualish(0.5, lowerEdge.Anchor0X);
        ExpectEqualish(0, lowerEdge.Anchor0Y);
        ExpectEqualish(0.5, lowerEdge.Anchor1X);
        ExpectEqualish(0, lowerEdge.Anchor1Y);
    }

    // In the following tests, we check how much was cut for the top left (vertex 0) and bottom left corner (vertex 3).
    // In particular, both vertex are competing for space in the left side.
    //
    //   Vertex 0            Vertex 1
    //      *---------------------*
    //      |                     |
    //      *---------------------*
    //   Vertex 3            Vertex 2
    private const int Points = 20;

    /// Checks the expected total cut from vertex 0 towards vertex 1, from vertex 0 towards vertex 3, and from vertex 3
    /// towards vertex 0.
    private static void DoUnevenSmoothTest(
        CornerRounding rounding0,
        double expectedV0SX,
        double expectedV0SY,
        double expectedV3SY,
        CornerRounding rounding3)
    {
        RoundedPolygon polygon = RoundedPolygon.FromVertices(
            [Offset.Zero, new(5, 0), new(5, 1), new(0, 1)],
            perVertexRounding: [rounding0, CornerRounding.Unrounded, CornerRounding.Unrounded, rounding3]);

        EdgeFeature[] edges = [.. polygon.Features.OfType<EdgeFeature>()];
        Assert.Equal(4, edges.Length);
        CubicBezier e01 = edges[0].Cubics[0];
        CubicBezier e30 = edges[3].Cubics[0];
        string msg = $"r0 = {rounding0}, r3 = {rounding3}";
        ExpectEqualish(expectedV0SX, e01.Anchor0X, msg);
        ExpectEqualish(expectedV0SY, e30.Anchor1Y, msg);
        ExpectEqualish(expectedV3SY, 1 - e30.Anchor0Y, msg);
    }

    [Fact]
    public void UnevenSmoothing1()
    {
        // Vertex 3 has 0.5 radius, 0 smoothing.
        // Vertex 0 has 0.4 radius, and smoothing varying from 0 to 1.
        for (int i = 0; i <= Points; i++)
        {
            double smooth = (double)i / Points;
            DoUnevenSmoothTest(
                rounding0: new CornerRounding(0.4, smooth),
                expectedV0SX: 0.4 * (1 + smooth),
                expectedV0SY: Math.Min(0.4 * (1 + smooth), 0.5),
                expectedV3SY: 0.5,
                rounding3: new CornerRounding(0.5));
        }
    }

    [Fact]
    public void UnevenSmoothing2()
    {
        // Vertex 3 has 0.2f radius and 0.2f smoothing, so it takes at most 0.4.
        // Vertex 0 has 0.4f radius and smoothing varies from 0 to 1, when it reaches 0.5 it starts competing with
        // vertex 3 for space.
        for (int i = 0; i <= Points; i++)
        {
            double smooth = (double)i / Points;

            double smoothWantedV0 = 0.4 * smooth;
            const double smoothWantedV3 = 0.2;

            // There is 0.4 room for smoothing.
            double factor = Math.Min(0.4 / (smoothWantedV0 + smoothWantedV3), 1.0);
            DoUnevenSmoothTest(
                rounding0: new CornerRounding(0.4, smooth),
                expectedV0SX: 0.4 * (1 + smooth),
                expectedV0SY: 0.4 + factor * smoothWantedV0,
                expectedV3SY: 0.2 + factor * smoothWantedV3,
                rounding3: new CornerRounding(0.2, 1));
        }
    }

    [Fact]
    public void UnevenSmoothing3()
    {
        // Vertex 3 has 0.6 radius.
        // Vertex 0 has 0.4 radius and smoothing varies from 0 to 1. There is no room for smoothing on the segment
        // between these vertices, but vertex 0 can still have smoothing on the top side.
        for (int i = 0; i <= Points; i++)
        {
            double smooth = (double)i / Points;
            DoUnevenSmoothTest(
                rounding0: new CornerRounding(0.4, smooth),
                expectedV0SX: 0.4 * (1 + smooth),
                expectedV0SY: 0.4,
                expectedV3SY: 0.6,
                rounding3: new CornerRounding(0.6));
        }
    }

    [Fact]
    public void FullSizeCreation()
    {
        const double radius = 400;
        const double innerRadiusFactor = 0.35;
        const double roundingFactor = 0.32;

        RoundedPolygon fullSizeShape = RoundedPolygon.Star(
            numVerticesPerRadius: 4,
            radius: radius,
            innerRadius: radius * innerRadiusFactor,
            rounding: new CornerRounding(radius * roundingFactor),
            innerRounding: new CornerRounding(radius * roundingFactor),
            center: new Offset(radius, radius)).Transformed((x, y) => ((x - radius) / radius, (y - radius) / radius));

        RoundedPolygon canonicalShape = RoundedPolygon.Star(
            numVerticesPerRadius: 4,
            innerRadius: innerRadiusFactor,
            rounding: new CornerRounding(roundingFactor),
            innerRounding: new CornerRounding(roundingFactor));

        ExpectCubicListsEqualish(canonicalShape.Cubics, fullSizeShape.Cubics);
    }

    // The circle is only a cubic approximation of the true circle, so its test is very lenient.
    private const double RadiusEpsilon = 0.01;

    // Test that the given point is radius distance away from [center]. If two radii are provided it is sufficient to
    // lie on either one (used for testing points on stars).
    private static void ExpectPointOnRadii(Offset point, double radius1, double radius2, Offset center)
    {
        double dist = (point - center).Distance;
        Assert.True(Math.Abs(radius1 - dist) <= RadiusEpsilon || Math.Abs(radius2 - dist) <= RadiusEpsilon);
    }

    private static void ExpectCircleShape(RoundedPolygon shape, double radius = 1, Offset center = default)
    {
        foreach (CubicBezier cubic in shape.Cubics)
        {
            for (double t = 0.0; t <= 1; t += 0.1)
            {
                ExpectPointOnRadii(cubic.PointAt(t), radius, radius, center);
            }
        }
    }

    [Fact]
    public void Circle()
    {
        Assert.Throws<ArgumentException>(() => RoundedPolygon.Circle(numVertices: 2));

        ExpectCircleShape(RoundedPolygon.Circle());
        ExpectCircleShape(RoundedPolygon.Circle(numVertices: 3));
        ExpectCircleShape(RoundedPolygon.Circle(numVertices: 20));
        ExpectCircleShape(RoundedPolygon.Circle(radius: 3), radius: 3);
        ExpectCircleShape(RoundedPolygon.Circle(center: new Offset(1, 2)), center: new Offset(1, 2));
    }

    // Stars are complicated. For the unrounded version, we can check whether the vertices are the right distance from
    // the center. For the rounded versions, just check that the shape is within the appropriate bounds.
    [Fact]
    public void Star()
    {
        var center = new Offset(1, 2);
        ExpectStar(RoundedPolygon.Star(numVerticesPerRadius: 4), 1, 0.5, Offset.Zero);
        ExpectStar(RoundedPolygon.Star(numVerticesPerRadius: 4, innerRadius: 0.5, center: center), 1, 0.5, center);
        ExpectStar(RoundedPolygon.Star(numVerticesPerRadius: 4, radius: 4, innerRadius: 2), 4, 2, Offset.Zero);

        static void ExpectStar(RoundedPolygon star, double radius, double innerRadius, Offset center)
        {
            foreach (CubicBezier cubic in star.Cubics)
            {
                ExpectPointOnRadii(cubic.Anchor0, radius, innerRadius, center);
                ExpectPointOnRadii(cubic.Anchor1, radius, innerRadius, center);
            }
        }
    }

    [Fact]
    public void RoundedStar()
    {
        var innerRounding = new CornerRounding(0.2);
        CornerRounding[] perVtxRounded =
            [Rounding, innerRounding, Rounding, innerRounding, Rounding, innerRounding, Rounding, innerRounding];

        ExpectInBounds(RoundedPolygon.Star(4, rounding: Rounding).Cubics, MinusOne, One);
        ExpectInBounds(RoundedPolygon.Star(4, innerRounding: innerRounding).Cubics, MinusOne, One);
        ExpectInBounds(RoundedPolygon.Star(4, rounding: Rounding, innerRounding: innerRounding).Cubics, MinusOne, One);
        ExpectInBounds(RoundedPolygon.Star(4, perVertexRounding: perVtxRounded).Cubics, MinusOne, One);

        Assert.Throws<ArgumentException>(() => RoundedPolygon.Star(6, perVertexRounding: perVtxRounded));
    }

    // Simple test to verify that a Morph with the same start and end shape has curves equivalent to those in that
    // shape.
    [Fact]
    public void Morph_Cubics()
    {
        IReadOnlyList<CubicBezier> cubics11 = Morph11.ToCubics(0);
        Assert.NotEmpty(cubics11);

        // The structure of a morph and its component shapes may not match exactly, because morph calculations may
        // optimize some of the zero-length curves out. But in general, every curve in the morph *should* exist
        // somewhere in the shape it is based on, so we do an exhaustive search for such existence. Note that this
        // assertion only works because we constructed the Morph from/to the same shape. A Morph between different
        // shapes may not have the curves replicated exactly.
        Assert.All(cubics11, static morphCubic =>
            Assert.Contains(Poly1.Cubics, p1Cubic => CubicsEqualish(morphCubic, p1Cubic)));
    }

    // This test checks to see whether a morph between two different polygons is correct at the start (progress 0) and
    // end (progress 1). The actual cubics of the morph vs the polygons it was constructed from may differ, due to the
    // way the morph is constructed, but the rendering result should be the same.
    [Fact]
    public void Morph_Drawing()
    {
        ComparePathsVisually(Poly1.ToPath(), Morph12.ToPath(0));
        ComparePathsVisually(Poly2.ToPath(), Morph12.ToPath(1));

        static void ComparePathsVisually(Path a, Path b)
        {
            const double scale = 50;
            const int side = 100;
            // Shapes are in canonical size of 2x2 around center (.5, .5). Translate and scale to get a larger path.
            Matrix4 matrix = Matrix4.Identity();
            matrix.TranslateByDouble(scale / 2, scale / 2, 0, 1);
            matrix.ScaleByDouble(scale, scale, 1, 1);

            using Avalonia.Media.Imaging.RenderTargetBitmap imageA = Draw(a.Transform(matrix.Storage), side);
            using Avalonia.Media.Imaging.RenderTargetBitmap imageB = Draw(b.Transform(matrix.Storage), side);
            bool painted = false;
            for (int y = 0; y < side; y++)
            {
                for (int x = 0; x < side; x++)
                {
                    painted |= RasterBackend.PixelAt(imageA, x, y).A != 0;
                    Assert.Equal(RasterBackend.PixelAt(imageA, x, y), RasterBackend.PixelAt(imageB, x, y));
                }
            }

            Assert.True(painted);
        }

        static Avalonia.Media.Imaging.RenderTargetBitmap Draw(Path path, int side)
        {
            var recorder = new PictureRecorder();
            new Canvas(recorder).DrawPath(path, new Paint { Color = new Color(0xFFFFFFFF) });
            var bitmap = new Avalonia.Media.Imaging.RenderTargetBitmap(new Avalonia.PixelSize(side, side));
            using Avalonia.Media.DrawingContext context = bitmap.CreateDrawingContext();
            CanvasPlayback.Play(recorder.EndRecording(), context, default);
            return bitmap;
        }
    }

    [Fact]
    public void Morph_ZeroPerimeterPolygon()
    {
        var morph = new Morph(new RoundedPolygon(4, radius: 0), Poly2);

        // At progress 0 the morph is collapsed to the single point.
        Assert.All(morph.ToCubics(0), static cubic => ExpectCubicsEqualish(CubicBezier.Point(Offset.Zero), cubic));

        // On the way to the other shape all coordinates stay finite.
        Assert.All(morph.ToCubics(0.5).SelectMany(Coordinates), static c => Assert.True(double.IsFinite(c)));

        // And at progress 1 it stays within the other shape's bounds.
        Rect bounds = Poly2.CalculateBounds();
        ExpectInBounds(
            morph.ToCubics(1),
            new Offset(bounds.Left, bounds.Top),
            new Offset(bounds.Right, bounds.Bottom));
    }

    [Fact]
    public void Morph_PolygonWithDuplicatedVertices()
    {
        Offset[] vertices = [Offset.Zero, Offset.Zero, new(1, 0), new(1, 1), new(0, 1)];
        RoundedPolygon sharp = RoundedPolygon.FromVertices(vertices);
        RoundedPolygon rounded = RoundedPolygon.FromVertices(vertices, rounding: new CornerRounding(0.2));

        // The duplicated vertex puts two concave corners at the same progress, which used to throw while matching them
        // to the concave corners of the star.
        RoundedPolygon star = RoundedPolygon.Star(numVerticesPerRadius: 4, center: new Offset(0.5, 0.5));

        foreach (RoundedPolygon polygon in new[] { sharp, rounded })
        {
            var morph = new Morph(polygon, star);

            foreach (double progress in new[] { 0.0, 0.5, 1.0 })
            {
                Assert.All(
                    morph.ToCubics(progress).SelectMany(Coordinates),
                    static c => Assert.True(double.IsFinite(c)));
            }
        }
    }

    [Fact]
    public void Morph_ExposesTheShapesItMorphsBetween()
    {
        Assert.Equal(Poly1, Morph12.Start);
        Assert.Equal(Poly2, Morph12.End);
    }

    [Fact]
    public void Morph_Equality()
    {
        Assert.Equal(Morph12, new Morph(Poly1, Poly2));
        Assert.Equal(Morph12.GetHashCode(), new Morph(Poly1, Poly2).GetHashCode());

        Assert.Equal(Morph12, new Morph(new RoundedPolygon(3, center: new Offset(0.5, 0.5)), Poly2));

        Assert.NotEqual(Morph12, Morph11);
        Assert.NotEqual(Morph12, new Morph(Poly2, Poly1));
        Assert.NotEqual(Morph12.GetHashCode(), Morph11.GetHashCode());
        Assert.NotEqual(Morph12.GetHashCode(), new Morph(Poly2, Poly1).GetHashCode());
    }

    [DebugOnlyFact]
    public void Morph_ToString()
    {
        Assert.StartsWith("Morph(start: ", Morph12.ToString());
        Assert.Contains(", end: ", Morph12.ToString());
    }
}
