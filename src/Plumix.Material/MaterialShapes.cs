using System.Collections.ObjectModel;
using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/material_shapes.dart

/// Holds predefined Material Design shapes as [RoundedPolygon]s that can be used at various components as they are, or
/// with a [MaterialShapeBorder] to animate between them.
///
/// Note that each [RoundedPolygon] in this class is normalized. Each is built on first use, like Dart's lazy statics.
///
/// https://developer.android.com/images/reference/androidx/compose/material3/shapes.png
public static class MaterialShapes
{
    private static readonly CornerRounding CornerRound15 = new(0.15);
    private static readonly CornerRounding CornerRound20 = new(0.2);
    private static readonly CornerRounding CornerRound30 = new(0.3);
    private static readonly CornerRounding CornerRound50 = new(0.5);
    private static readonly CornerRounding CornerRound100 = new(1);

    private const double Negative45Radians = -45 * Math.PI / 180;
    private const double Negative90Radians = -90 * Math.PI / 180;
    private const double Negative135Radians = -135 * Math.PI / 180;

    /// A circle shape.
    public static RoundedPolygon Circle => field ??= RoundedPolygon.Circle(
        numVertices: 10,
        radius: 0.5,
        center: new Offset(0.5, 0.5));

    /// A square shape.
    public static RoundedPolygon Square => field ??= RoundedPolygon.Rectangle(
        width: 1,
        height: 1,
        rounding: CornerRound30,
        center: new Offset(0.5, 0.5));

    /// A slanted square shape.
    public static RoundedPolygon Slanted => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.926, 0.970), new CornerRounding(0.189, 0.811)),
            new PointNRound(new Offset(-0.021, 0.967), new CornerRounding(0.187, 0.057)),
        ],
        2).Normalized();

    /// An arch shape.
    public static RoundedPolygon Arch => field ??= new RoundedPolygon(
            4,
            perVertexRounding: [CornerRound100, CornerRound100, CornerRound20, CornerRound20])
        .Transformed(Rotation(Negative135Radians))
        .Normalized();

    /// A semi-circle shape.
    public static RoundedPolygon SemiCircle => field ??= RoundedPolygon.Rectangle(
        width: 1.6,
        height: 1,
        perVertexRounding: [CornerRound20, CornerRound20, CornerRound100, CornerRound100]).Normalized();

    /// An oval shape.
    public static RoundedPolygon Oval => field ??= RoundedPolygon.Circle()
        .Transformed(RotationAndScale(Negative45Radians, 1.0, 0.64))
        .Normalized();

    /// A pill shape.
    public static RoundedPolygon Pill => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.961, 0.039), new CornerRounding(0.426)),
            new PointNRound(new Offset(1.001, 0.428)),
            new PointNRound(new Offset(1, 0.609), new CornerRounding(1)),
        ],
        2, mirroring: true).Normalized();

    /// A triangle shape.
    public static RoundedPolygon Triangle => field ??= new RoundedPolygon(3, rounding: CornerRound20)
        .Transformed(Rotation(Negative90Radians))
        .Normalized();

    /// An arrow shape.
    public static RoundedPolygon Arrow => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0.892), new CornerRounding(0.313)),
            new PointNRound(new Offset(-0.216, 1.05), new CornerRounding(0.207)),
            new PointNRound(new Offset(0.499, -0.16), new CornerRounding(0.215, 1)),
            new PointNRound(new Offset(1.225, 1.06), new CornerRounding(0.211)),
        ],
        1).Normalized();

    /// A fan shape.
    public static RoundedPolygon Fan => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(1.004, 1), new CornerRounding(0.148, 0.417)),
            new PointNRound(new Offset(0, 1), new CornerRounding(0.151)),
            new PointNRound(new Offset(0, -0.003), new CornerRounding(0.148)),
            new PointNRound(new Offset(0.978, 0.02), new CornerRounding(0.803)),
        ],
        1).Normalized();

    /// A diamond shape.
    public static RoundedPolygon Diamond => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 1.096), new CornerRounding(0.151, 0.524)),
            new PointNRound(new Offset(0.04, 0.5), new CornerRounding(0.159)),
        ],
        2).Normalized();

    /// A clam-shell shape.
    public static RoundedPolygon ClamShell => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.171, 0.841), new CornerRounding(0.159)),
            new PointNRound(new Offset(-0.02, 0.5), new CornerRounding(0.140)),
            new PointNRound(new Offset(0.17, 0.159), new CornerRounding(0.159)),
        ],
        2).Normalized();

    /// A pentagon shape.
    public static RoundedPolygon Pentagon => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, -0.009), new CornerRounding(0.172)),
            new PointNRound(new Offset(1.03, 0.365), new CornerRounding(0.164)),
            new PointNRound(new Offset(0.828, 0.97), new CornerRounding(0.169)),
        ],
        1, mirroring: true).Normalized();

    /// A gem shape.
    public static RoundedPolygon Gem => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.499, 1.023), new CornerRounding(0.241, 0.778)),
            new PointNRound(new Offset(-0.005, 0.792), new CornerRounding(0.208)),
            new PointNRound(new Offset(0.073, 0.258), new CornerRounding(0.228)),
            new PointNRound(new Offset(0.433, -0.0), new CornerRounding(0.491)),
        ],
        1, mirroring: true).Normalized();

    /// A sunny shape.
    public static RoundedPolygon Sunny => field ??= RoundedPolygon.Star(
        numVerticesPerRadius: 8,
        innerRadius: 0.8,
        rounding: CornerRound15).Normalized();

    /// A very-sunny shape.
    public static RoundedPolygon VerySunny => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 1.080), new CornerRounding(0.085)),
            new PointNRound(new Offset(0.358, 0.843), new CornerRounding(0.085)),
        ],
        8).Normalized();

    /// A 4-sided cookie shape.
    public static RoundedPolygon Cookie4Sided => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(1.237, 1.236), new CornerRounding(0.258)),
            new PointNRound(new Offset(0.5, 0.918), new CornerRounding(0.233)),
        ],
        4).Normalized();

    /// A 6-sided cookie shape.
    public static RoundedPolygon Cookie6Sided => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.723, 0.884), new CornerRounding(0.394)),
            new PointNRound(new Offset(0.5, 1.099), new CornerRounding(0.398)),
        ],
        6).Normalized();

    /// A 7-sided cookie shape.
    public static RoundedPolygon Cookie7Sided => field ??= RoundedPolygon
        .Star(numVerticesPerRadius: 7, innerRadius: 0.75, rounding: CornerRound50)
        .Transformed(Rotation(Negative90Radians))
        .Normalized();

    /// A 9-sided cookie shape.
    public static RoundedPolygon Cookie9Sided => field ??= RoundedPolygon
        .Star(numVerticesPerRadius: 9, innerRadius: 0.8, rounding: CornerRound50)
        .Transformed(Rotation(Negative90Radians))
        .Normalized();

    /// A 12-sided cookie shape.
    public static RoundedPolygon Cookie12Sided => field ??= RoundedPolygon
        .Star(numVerticesPerRadius: 12, innerRadius: 0.8, rounding: CornerRound50)
        .Transformed(Rotation(Negative90Radians))
        .Normalized();

    /// A 4-leaf clover shape.
    public static RoundedPolygon Clover4Leaf => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0.074)),
            new PointNRound(new Offset(0.725, -0.099), new CornerRounding(0.476)),
        ],
        4, mirroring: true).Normalized();

    /// An 8-leaf clover shape.
    public static RoundedPolygon Clover8Leaf => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0.036)),
            new PointNRound(new Offset(0.758, -0.101), new CornerRounding(0.209)),
        ],
        8).Normalized();

    /// A burst shape.
    public static RoundedPolygon Burst => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, -0.006), new CornerRounding(0.006)),
            new PointNRound(new Offset(0.592, 0.158), new CornerRounding(0.006)),
        ],
        12).Normalized();

    /// A soft-burst shape.
    public static RoundedPolygon SoftBurst => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.193, 0.277), new CornerRounding(0.053)),
            new PointNRound(new Offset(0.176, 0.055), new CornerRounding(0.053)),
        ],
        10).Normalized();

    /// A boom shape.
    public static RoundedPolygon Boom => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.457, 0.296), new CornerRounding(0.007)),
            new PointNRound(new Offset(0.5, -0.051), new CornerRounding(0.007)),
        ],
        15).Normalized();

    /// A soft-boom shape.
    public static RoundedPolygon SoftBoom => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.733, 0.454)),
            new PointNRound(new Offset(0.839, 0.437), new CornerRounding(0.532)),
            new PointNRound(new Offset(0.949, 0.449), new CornerRounding(0.439, 1)),
            new PointNRound(new Offset(0.998, 0.478), new CornerRounding(0.174)),
        ],
        16, mirroring: true).Normalized();

    /// A flower shape.
    public static RoundedPolygon Flower => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.370, 0.187)),
            new PointNRound(new Offset(0.416, 0.049), new CornerRounding(0.381)),
            new PointNRound(new Offset(0.479, 0.001), new CornerRounding(0.095)),
        ],
        8, mirroring: true).Normalized();

    /// A puffy shape.
    public static RoundedPolygon Puffy => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0.053)),
            new PointNRound(new Offset(0.545, -0.04), new CornerRounding(0.405)),
            new PointNRound(new Offset(0.670, -0.035), new CornerRounding(0.426)),
            new PointNRound(new Offset(0.717, 0.066), new CornerRounding(0.574)),
            new PointNRound(new Offset(0.722, 0.128)),
            new PointNRound(new Offset(0.777, 0.002), new CornerRounding(0.36)),
            new PointNRound(new Offset(0.914, 0.149), new CornerRounding(0.66)),
            new PointNRound(new Offset(0.926, 0.289), new CornerRounding(0.66)),
            new PointNRound(new Offset(0.881, 0.346)),
            new PointNRound(new Offset(0.940, 0.344), new CornerRounding(0.126)),
            new PointNRound(new Offset(1.003, 0.437), new CornerRounding(0.255)),
        ],
        2, mirroring: true).Transformed(RotationAndScale(0, 1.0, 0.742)).Normalized();

    /// A puffy-diamond shape.
    public static RoundedPolygon PuffyDiamond => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.87, 0.13), new CornerRounding(0.146)),
            new PointNRound(new Offset(0.818, 0.357)),
            new PointNRound(new Offset(1, 0.332), new CornerRounding(0.853)),
        ],
        4, mirroring: true).Normalized();

    /// A ghostish shape.
    public static RoundedPolygon Ghostish => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0), new CornerRounding(1)),
            new PointNRound(new Offset(1, 0), new CornerRounding(1)),
            new PointNRound(new Offset(1, 1.14), new CornerRounding(0.254, 0.106)),
            new PointNRound(new Offset(0.575, 0.906), new CornerRounding(0.253)),
        ],
        1, mirroring: true).Normalized();

    /// A pixel-circle shape.
    public static RoundedPolygon PixelCircle => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0)),
            new PointNRound(new Offset(0.704, 0)),
            new PointNRound(new Offset(0.704, 0.065)),
            new PointNRound(new Offset(0.843, 0.065)),
            new PointNRound(new Offset(0.843, 0.148)),
            new PointNRound(new Offset(0.926, 0.148)),
            new PointNRound(new Offset(0.926, 0.296)),
            new PointNRound(new Offset(1, 0.296)),
        ],
        2, mirroring: true).Normalized();

    /// A pixel-triangle shape.
    public static RoundedPolygon PixelTriangle => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.11, 0.5)),
            new PointNRound(new Offset(0.113, 0)),
            new PointNRound(new Offset(0.287, 0)),
            new PointNRound(new Offset(0.287, 0.087)),
            new PointNRound(new Offset(0.421, 0.087)),
            new PointNRound(new Offset(0.421, 0.17)),
            new PointNRound(new Offset(0.56, 0.17)),
            new PointNRound(new Offset(0.56, 0.265)),
            new PointNRound(new Offset(0.674, 0.265)),
            new PointNRound(new Offset(0.675, 0.344)),
            new PointNRound(new Offset(0.789, 0.344)),
            new PointNRound(new Offset(0.789, 0.439)),
            new PointNRound(new Offset(0.888, 0.439)),
        ],
        1, mirroring: true).Normalized();

    /// A bun shape.
    public static RoundedPolygon Bun => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.796, 0.5)),
            new PointNRound(new Offset(0.853, 0.518), new CornerRounding(1)),
            new PointNRound(new Offset(0.992, 0.631), new CornerRounding(1)),
            new PointNRound(new Offset(0.968, 1), new CornerRounding(1)),
        ],
        2, mirroring: true).Normalized();

    /// A heart shape.
    public static RoundedPolygon Heart => field ??= CustomPolygon(
        [
            new PointNRound(new Offset(0.5, 0.268), new CornerRounding(0.016)),
            new PointNRound(new Offset(0.792, -0.066), new CornerRounding(0.958)),
            new PointNRound(new Offset(1.064, 0.276), new CornerRounding(1)),
            new PointNRound(new Offset(0.501, 0.946), new CornerRounding(0.129)),
        ],
        1, mirroring: true).Normalized();

    /// A list of all available shapes.
    ///
    /// The list is unmodifiable.
    public static IReadOnlyList<RoundedPolygon> All => field ??= new ReadOnlyCollection<RoundedPolygon>(
    [
        Circle,
        Square,
        Slanted,
        Arch,
        SemiCircle,
        Oval,
        Pill,
        Triangle,
        Arrow,
        Fan,
        Diamond,
        ClamShell,
        Pentagon,
        Gem,
        Sunny,
        VerySunny,
        Cookie4Sided,
        Cookie6Sided,
        Cookie7Sided,
        Cookie9Sided,
        Cookie12Sided,
        Clover4Leaf,
        Clover8Leaf,
        Burst,
        SoftBurst,
        Boom,
        SoftBoom,
        Flower,
        Puffy,
        PuffyDiamond,
        Ghostish,
        PixelCircle,
        PixelTriangle,
        Bun,
        Heart,
    ]);

    private static ShapePointTransformer Rotation(double radians)
    {
        Matrix4 matrix = Matrix4.Identity();
        matrix.RotateZ(radians);
        return matrix.AsPointTransformer();
    }

    private static ShapePointTransformer RotationAndScale(double radians, double scaleX, double scaleY)
    {
        Matrix4 matrix = Matrix4.Identity();
        matrix.RotateZ(radians);
        matrix.ScaleByDouble(scaleX, scaleY, 1, 1);
        return matrix.AsPointTransformer();
    }

    private static RoundedPolygon CustomPolygon(IReadOnlyList<PointNRound> pnr, int reps, bool mirroring = false)
    {
        var center = new Offset(0.5, 0.5);
        List<PointNRound> actualPoints = DoRepeat(pnr, reps, center, mirroring);

        return RoundedPolygon.FromVertices(
            [.. actualPoints.Select(static ap => ap.P)],
            perVertexRounding: [.. actualPoints.Select(static ap => ap.R)],
            center: center);
    }

    private static List<PointNRound> DoRepeat(
        IReadOnlyList<PointNRound> points,
        int reps,
        Offset center,
        bool mirroring)
    {
        var result = new List<PointNRound>();

        if (mirroring)
        {
            var measures = new (double Angle, double Distance)[points.Count];
            for (int i = 0; i < measures.Length; i++)
            {
                Offset off = points[i].P - center;
                measures[i] = (off.Direction, off.Distance);
            }

            int actualReps = reps * 2;
            double sectionAngle = Math.PI * 2 / actualReps;

            for (int r = 0; r < actualReps; r++)
            {
                bool isEven = r % 2 == 0;
                for (int index = 0; index < points.Count; index++)
                {
                    int i = isEven ? index : points.Count - 1 - index;
                    if (i > 0 || isEven)
                    {
                        double a = sectionAngle * r
                                   + (isEven
                                       ? measures[i].Angle
                                       : sectionAngle - measures[i].Angle + 2 * measures[0].Angle);

                        Offset finalPoint = new Offset(Math.Cos(a), Math.Sin(a)) * measures[i].Distance + center;

                        result.Add(new PointNRound(finalPoint, points[i].R));
                    }
                }
            }
        }
        else
        {
            int np = points.Count;
            for (int i = 0; i < np * reps; i++)
            {
                Offset point = points[i % np].P.Rotate(i / np * 360 / (double)reps, center);
                result.Add(new PointNRound(point, points[i % np].R));
            }
        }

        return result;
    }

    private sealed class PointNRound(Offset p, CornerRounding? r = null)
    {
        public Offset P { get; } = p;

        public CornerRounding R { get; } = r ?? CornerRounding.Unrounded;
    }
}
