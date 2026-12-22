using Plumix.Rendering;
using Plumix.Widgets;
using TileMode = Plumix.Rendering.TileMode;

namespace Plumix.UI;

// Dart parity source: flutter/engine/src/flutter/lib/ui/painting.dart (Gradient)
// Engine adapter: engine/src/flutter/lib/ui/painting/gradient.cc and
// engine/src/flutter/display_list/skia/dl_sk_conversions.cc.

/// <summary>
/// Dart's <c>ui.Gradient</c>: a linear, radial, two-point conical or sweep gradient, as data. The
/// backend builds the native gradient from it (Plumix.Avalonia's SkiaShaders).
/// </summary>
/// <remarks>
/// Assign it to <see cref="Paint.Shader"/>. The name differs from Dart's because painting's
/// <see cref="Gradient"/>, the description a decoration takes, would clash with it.
/// </remarks>
public sealed class GradientShader : Shader
{
    private GradientShader(
        GradientKind kind,
        Offset start,
        Offset end,
        double radius,
        double focalRadius,
        IReadOnlyList<Color> colors,
        IReadOnlyList<double>? stops,
        TileMode tileMode,
        Matrix4? matrix,
        double startAngle = 0.0,
        double endAngle = 0.0)
    {
        ArgumentNullException.ThrowIfNull(colors);
        if (stops is null)
        {
            if (colors.Count != 2)
            {
                throw new ArgumentException("\"colors\" must have length 2 if \"colorStops\" is omitted.");
            }

            stops = [0.0, 1.0];
        }

        if (colors.Count != stops.Count)
        {
            throw new ArgumentException("\"colors\" and \"colorStops\" arguments must have equal length.");
        }

        Kind = kind;
        Start = start;
        End = end;
        Radius = radius;
        FocalRadius = focalRadius;
        TileMode = tileMode;
        StartAngle = startAngle;
        EndAngle = endAngle;
        Colors = [.. colors];
        Stops = [.. stops];
        // The engine hands Skia extended-sRGB 32-bit colours and float stops.
        ColorValues = [.. colors.Select(color => color.WithValues(colorSpace: ColorSpace.ExtendedSRGB).ToARGB32())];
        StopValues = [.. stops.Select(value => (float)value)];
        if (matrix is not null)
        {
            double[] values = matrix.Storage;
            DebugAssertions.Assert(values.Length == 16 && values.All(double.IsFinite),
                "'matrix4' must have 16 finite entries.");
            // The 3x3 local matrix, row-major (Skia's SkMatrix order).
            LocalMatrix =
            [
                Path.Narrow(values[0]), Path.Narrow(values[4]), Path.Narrow(values[12]),
                Path.Narrow(values[1]), Path.Narrow(values[5]), Path.Narrow(values[13]),
                Path.Narrow(values[3]), Path.Narrow(values[7]), Path.Narrow(values[15]),
            ];
        }
    }

    internal IReadOnlyList<Color> Colors { get; }
    internal IReadOnlyList<double> Stops { get; }

    /// <summary>The colours as extended-sRGB ARGB32 values.</summary>
    internal uint[] ColorValues { get; }

    internal float[] StopValues { get; }

    /// <summary>The local matrix as nine row-major floats, or null for the identity.</summary>
    internal float[]? LocalMatrix { get; }

    internal GradientKind Kind { get; }
    internal Offset Start { get; }
    internal Offset End { get; }
    internal double Radius { get; }
    internal double FocalRadius { get; }
    internal TileMode TileMode { get; }
    internal double StartAngle { get; }
    internal double EndAngle { get; }

    /// <summary>Creates a linear gradient from <paramref name="from"/> to <paramref name="to"/>.</summary>
    /// <param name="from">Where the first color stop is.</param>
    /// <param name="to">Where the last color stop is.</param>
    /// <param name="colors">The colors.</param>
    /// <param name="stops">
    /// The fraction along the line of each color; it may be omitted when there are exactly two colors.
    /// </param>
    /// <param name="tileMode">What happens before the first and after the last stop.</param>
    /// <param name="matrix">A transformation applied to the gradient.</param>
    public static GradientShader Linear(
        Offset from, Offset to, IReadOnlyList<Color> colors, IReadOnlyList<double>? stops = null,
        TileMode tileMode = TileMode.Clamp, Matrix4? matrix = null)
    {
        CheckPoint(from);
        CheckPoint(to);
        return new GradientShader(GradientKind.Linear, from, to, 0.0, 0.0, colors, stops, tileMode, matrix);
    }

    /// <summary>
    /// Creates a radial gradient centered at <paramref name="center"/> that ends at <paramref name="radius"/>
    /// distance from it; with a <paramref name="focal"/> point it is a two-point conical gradient.
    /// </summary>
    public static GradientShader Radial(
        Offset center, double radius, IReadOnlyList<Color> colors, IReadOnlyList<double>? stops = null,
        TileMode tileMode = TileMode.Clamp, Matrix4? matrix = null, Offset? focal = null, double focalRadius = 0.0)
    {
        CheckPoint(center);
        bool radial = focal is null || (focal == center && focalRadius == 0.0);
        DebugAssertions.Assert(radial || center != default || focal != default(Offset),
            "center != Offset.zero || focal != Offset.zero");
        return new GradientShader(radial ? GradientKind.Radial : GradientKind.Conical,
            focal ?? center, center, radius, focalRadius, colors, stops, tileMode, matrix);
    }

    /// <summary>
    /// Creates a sweep gradient centered at <paramref name="center"/> that starts at <paramref name="startAngle"/>
    /// and ends at <paramref name="endAngle"/>, both in radians.
    /// </summary>
    public static GradientShader Sweep(
        Offset center, IReadOnlyList<Color> colors, IReadOnlyList<double>? stops = null,
        TileMode tileMode = TileMode.Clamp, double startAngle = 0.0, double endAngle = Math.PI * 2,
        Matrix4? matrix = null)
    {
        CheckPoint(center);
        DebugAssertions.Assert(startAngle < endAngle, "startAngle < endAngle");
        return new GradientShader(GradientKind.Sweep, center, center, 0.0, 0.0,
            colors, stops, tileMode, matrix, startAngle, endAngle);
    }

    private static void CheckPoint(Offset point) => DebugAssertions.Assert(
        !double.IsNaN(point.Dx) && !double.IsNaN(point.Dy), "Offset argument contained a NaN value.");
}

internal enum GradientKind
{
    Linear,
    Radial,
    Conical,
    Sweep,
}
