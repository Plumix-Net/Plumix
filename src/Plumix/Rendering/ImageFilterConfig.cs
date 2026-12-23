
namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/image_filter_config.dart

/// <summary>The layout information an <see cref="ImageFilterConfig"/> needs to resolve its filter.</summary>
public readonly record struct ImageFilterContext(Rect Bounds);

/// <summary>A description of an <see cref="ImageFilter"/>, resolved with layout information when it paints.</summary>
/// <remarks>Dart's <c>ImageFilterConfig(filter)</c>, <c>.blur</c> and <c>.compose</c> are nested records.</remarks>
public record ImageFilterConfig
{
    private readonly ImageFilter? _filter;

    private protected ImageFilterConfig()
    {
    }

    /// <summary>A configuration that always resolves to <paramref name="filter"/>.</summary>
    public ImageFilterConfig(ImageFilter filter)
    {
        _filter = filter;
    }

    /// <summary>The filter this configuration was created with, or null when it depends on the layout.</summary>
    public ImageFilter? Filter => _filter;

    /// <summary>Creates the filter for the given layout information.</summary>
    public virtual ImageFilter Resolve(ImageFilterContext context) => _filter!;

    /// <summary>The description to show in <see cref="ToString"/> of a composition.</summary>
    public virtual string DebugShortDescription => _filter!.DebugShortDescription;

    public override string ToString() => $"ImageFilterConfig({DebugShortDescription})";

    /// <summary>A Gaussian blur, which may be bounded by the layout bounds.</summary>
    public sealed record Blur : ImageFilterConfig
    {
        public Blur(
            double sigmaX = 0.0,
            double sigmaY = 0.0,
            TileMode tileMode = TileMode.Clamp,
            bool bounded = false)
        {
            SigmaX = sigmaX;
            SigmaY = sigmaY;
            TileMode = tileMode;
            Bounded = bounded;
        }

        public double SigmaX { get; }

        public double SigmaY { get; }

        public TileMode TileMode { get; }

        public bool Bounded { get; }

        public override ImageFilter Resolve(ImageFilterContext context) =>
            new ImageFilter.Blur(SigmaX, SigmaY, TileMode, Bounded ? context.Bounds : null);

        public override string DebugShortDescription =>
            $"blur({DartFormat.Number(SigmaX)}, {DartFormat.Number(SigmaY)}, {TileMode.ToString().ToLowerInvariant()}, "
            + $"{(Bounded ? "bounded" : "unbounded")})";

        public override string ToString() => $"ImageFilterConfig.{DebugShortDescription}";
    }

    /// <summary>The composition of two configurations: <see cref="Inner"/> is applied first.</summary>
    public sealed record Compose : ImageFilterConfig
    {
        public Compose(ImageFilterConfig outer, ImageFilterConfig inner)
        {
            Outer = outer;
            Inner = inner;
        }

        public ImageFilterConfig Outer { get; }

        public ImageFilterConfig Inner { get; }

        public override ImageFilter Resolve(ImageFilterContext context) =>
            new ImageFilter.Compose(outer: Outer.Resolve(context), inner: Inner.Resolve(context));

        public override string DebugShortDescription =>
            $"{Inner.DebugShortDescription} -> {Outer.DebugShortDescription}";

        public override string ToString() =>
            $"ImageFilterConfig.compose(source -> {DebugShortDescription} -> result)";
    }
}
