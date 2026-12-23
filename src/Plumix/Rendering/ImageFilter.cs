
namespace Plumix.Rendering;

// Dart parity source: dart:ui ImageFilter and TileMode.

public enum TileMode
{
    Clamp,
    Repeated,
    Mirror,
    Decal,
}

public abstract record ImageFilter
{
    /// <summary>The filter without its <c>ImageFilter.</c> prefix, as a composition prints its parts.</summary>
    public abstract string DebugShortDescription { get; }

    /// <summary>Dart's <c>ImageFilter.toString</c>.</summary>
    public override string ToString() => $"ImageFilter.{DebugShortDescription}";

    /// <summary>
    /// The engine's <c>ImageFilter::filter(default_tile_mode)</c>: this filter with every unspecified tile mode set.
    /// </summary>
    internal virtual ImageFilter WithDefaultTileMode(TileMode tileMode) => this;

    public sealed record Blur : ImageFilter
    {
        public Blur(
            double sigmaX = 0.0,
            double sigmaY = 0.0,
            TileMode? tileMode = null,
            Rect? bounds = null)
        {
            if (!double.IsFinite(sigmaX) || sigmaX < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(sigmaX));
            }

            if (!double.IsFinite(sigmaY) || sigmaY < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(sigmaY));
            }

            SigmaX = sigmaX;
            SigmaY = sigmaY;
            TileMode = tileMode;
            Bounds = bounds;
        }

        public double SigmaX { get; }

        public double SigmaY { get; }

        /// <summary>How to sample beyond the edges, or null to let the engine choose.</summary>
        public TileMode? TileMode { get; }

        public Rect? Bounds { get; }

        public override string DebugShortDescription =>
            $"blur({DartFormat.Number(SigmaX)}, {DartFormat.Number(SigmaY)}, "
            + $"{(TileMode is { } tileMode ? DiagnosticEnum(tileMode) : "unspecified")}"
            + $"{(Bounds is null ? "" : $", bounds: {Bounds}")})";

        internal override ImageFilter WithDefaultTileMode(TileMode tileMode) =>
            TileMode is null ? new Blur(SigmaX, SigmaY, tileMode, Bounds) : this;

        public override string ToString() => base.ToString();
    }

    public sealed record Matrix : ImageFilter
    {
        public Matrix(
            IReadOnlyList<double> values,
            FilterQuality filterQuality = FilterQuality.Low)
        {
            ArgumentNullException.ThrowIfNull(values);
            if (values.Count != 16)
            {
                throw new ArgumentException("An image-filter matrix must contain 16 values.", nameof(values));
            }

            if (values.Any(static value => !double.IsFinite(value)))
            {
                throw new ArgumentException("Image-filter matrix values must be finite.", nameof(values));
            }

            Values = values.ToArray();
            FilterQuality = filterQuality;
        }

        public Matrix(
            FilterQuality filterQuality = FilterQuality.Low,
            params double[] values) : this((IReadOnlyList<double>)values, filterQuality)
        {
        }

        public IReadOnlyList<double> Values { get; }

        public FilterQuality FilterQuality { get; }

        public override string DebugShortDescription =>
            $"matrix([{string.Join(", ", Values.Select(DartFormat.Number))}], "
            + $"FilterQuality.{DiagnosticEnum(FilterQuality)})";

        public override string ToString() => base.ToString();

        // Dart compares the matrix entries.
        public bool Equals(Matrix? other) =>
            other is not null && FilterQuality == other.FilterQuality && Values.SequenceEqual(other.Values);

        public override int GetHashCode() => HashValues(Values, FilterQuality);
    }

    public sealed record ColorMatrix : ImageFilter
    {
        public ColorMatrix(IReadOnlyList<double> values)
        {
            ArgumentNullException.ThrowIfNull(values);
            if (values.Count != 20)
            {
                throw new ArgumentException("A color-matrix image filter must contain 20 values.", nameof(values));
            }

            Values = values.ToArray();
        }

        public ColorMatrix(params double[] values) : this((IReadOnlyList<double>)values)
        {
        }

        public IReadOnlyList<double> Values { get; }

        public override string DebugShortDescription =>
            $"matrix([{string.Join(", ", Values.Select(DartFormat.Number))}])";

        public override string ToString() => $"ColorFilter.{DebugShortDescription}";

        public bool Equals(ColorMatrix? other) => other is not null && Values.SequenceEqual(other.Values);

        public override int GetHashCode() => HashValues(Values, FilterQuality.None);
    }

    public sealed record Dilate : ImageFilter
    {
        public Dilate(double radiusX = 0.0, double radiusY = 0.0)
        {
            ValidateRadius(radiusX, nameof(radiusX));
            ValidateRadius(radiusY, nameof(radiusY));
            RadiusX = radiusX;
            RadiusY = radiusY;
        }

        public double RadiusX { get; }

        public double RadiusY { get; }

        public override string DebugShortDescription =>
            $"dilate({DartFormat.Number(RadiusX)}, {DartFormat.Number(RadiusY)})";

        public override string ToString() => base.ToString();
    }

    public sealed record Erode : ImageFilter
    {
        public Erode(double radiusX = 0.0, double radiusY = 0.0)
        {
            ValidateRadius(radiusX, nameof(radiusX));
            ValidateRadius(radiusY, nameof(radiusY));
            RadiusX = radiusX;
            RadiusY = radiusY;
        }

        public double RadiusX { get; }

        public double RadiusY { get; }

        public override string DebugShortDescription =>
            $"erode({DartFormat.Number(RadiusX)}, {DartFormat.Number(RadiusY)})";

        public override string ToString() => base.ToString();
    }

    public sealed record Compose : ImageFilter
    {
        public Compose(ImageFilter outer, ImageFilter inner)
        {
            Outer = outer ?? throw new ArgumentNullException(nameof(outer));
            Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public ImageFilter Outer { get; }

        public ImageFilter Inner { get; }

        internal override ImageFilter WithDefaultTileMode(TileMode tileMode)
        {
            ImageFilter outer = Outer.WithDefaultTileMode(tileMode);
            ImageFilter inner = Inner.WithDefaultTileMode(tileMode);
            return ReferenceEquals(outer, Outer) && ReferenceEquals(inner, Inner) ? this : new Compose(outer, inner);
        }

        public override string DebugShortDescription =>
            $"{Inner.DebugShortDescription} -> {Outer.DebugShortDescription}";

        public override string ToString() => $"ImageFilter.compose(source -> {DebugShortDescription} -> result)";
    }

    private static string DiagnosticEnum(Enum value)
    {
        string name = value.ToString();
        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    private static int HashValues(IReadOnlyList<double> values, FilterQuality filterQuality)
    {
        var hash = new HashCode();
        hash.Add(filterQuality);
        foreach (double value in values)
        {
            hash.Add(value);
        }

        return hash.ToHashCode();
    }

    private static void ValidateRadius(double radius, string parameterName)
    {
        if (!double.IsFinite(radius) || radius < 0.0)
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
