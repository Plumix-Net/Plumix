// Dart parity source: flutter/packages/flutter/lib/src/painting/text_scaler.dart

using System.Globalization;

namespace Plumix.Painting;

/// A class that describes how textual contents should be scaled for better
/// readability.
///
/// The [Scale] function computes the scaled font size given the original
/// unscaled font size specified by app developers.
public abstract record TextScaler
{
    /// A [TextScaler] that doesn't scale the input font size.
    ///
    /// This is the default [TextScaler] everywhere.
    public static TextScaler NoScaling { get; } = new LinearTextScaler(1.0);

    /// Creates a proportional [TextScaler] that scales the incoming font size by
    /// multiplying it with the given `textScaleFactor`.
    public static TextScaler Linear(double textScaleFactor) => new LinearTextScaler(textScaleFactor);

    /// Computes the scaled font size (in logical pixels) with the given unscaled
    /// `fontSize` (in logical pixels).
    ///
    /// The input `fontSize` must be finite and non-negative.
    public abstract double Scale(double fontSize);

    /// The default font size multiplier this [TextScaler] applies, when it scales
    /// text proportionally.
    public abstract double TextScaleFactor { get; }

    // Dart's `double.toString`: always with a fraction digit.
    private protected static string DescribeDouble(double value) => double.IsPositiveInfinity(value)
        ? "Infinity"
        : value.ToString("0.0###############", CultureInfo.InvariantCulture);

    /// Returns a [TextScaler] that restricts the scaled font size to within the
    /// range `[minScaleFactor * fontSize, maxScaleFactor * fontSize]`.
    public virtual TextScaler Clamp(double minScaleFactor = 0, double maxScaleFactor = double.PositiveInfinity)
    {
        DebugCheckClamp(minScaleFactor, maxScaleFactor);
        if (minScaleFactor == 0 && double.IsPositiveInfinity(maxScaleFactor))
        {
            return this;
        }

        return minScaleFactor == maxScaleFactor
            ? Linear(minScaleFactor)
            : new ClampedTextScaler(this, minScaleFactor, maxScaleFactor);
    }

    private protected static void DebugCheckClamp(double minScaleFactor, double maxScaleFactor)
    {
        DebugAssertions.Assert(maxScaleFactor >= minScaleFactor, "maxScaleFactor >= minScaleFactor");
        DebugAssertions.Assert(!double.IsNaN(maxScaleFactor), "!maxScaleFactor.isNaN");
        DebugAssertions.Assert(double.IsFinite(minScaleFactor), "minScaleFactor.isFinite");
        DebugAssertions.Assert(minScaleFactor >= 0, "minScaleFactor >= 0");
    }

    private protected static void DebugCheckFontSize(double fontSize)
    {
        DebugAssertions.Assert(fontSize >= 0, "fontSize >= 0");
        DebugAssertions.Assert(double.IsFinite(fontSize), "fontSize.isFinite");
    }
}

/// A [TextScaler] that clamps the scaled font size of an inner scaler.
internal sealed record ClampedTextScaler : TextScaler
{
    public ClampedTextScaler(TextScaler scaler, double minScale, double maxScale)
    {
        DebugAssertions.Assert(maxScale > minScale, "maxScale > minScale");
        Scaler = scaler;
        MinScale = minScale;
        MaxScale = maxScale;
    }

    public TextScaler Scaler { get; }

    public double MinScale { get; }

    public double MaxScale { get; }

    public override double TextScaleFactor => Math.Clamp(Scaler.TextScaleFactor, MinScale, MaxScale);

    public override double Scale(double fontSize)
    {
        DebugCheckFontSize(fontSize);
        // An unbounded scale of an empty font is not a number.
        double upper = double.IsPositiveInfinity(MaxScale) ? double.PositiveInfinity : MaxScale * fontSize;
        return Math.Clamp(Scaler.Scale(fontSize), MinScale * fontSize, upper);
    }

    public override TextScaler Clamp(double minScaleFactor = 0, double maxScaleFactor = double.PositiveInfinity)
    {
        DebugCheckClamp(minScaleFactor, maxScaleFactor);
        double newMinScale = Math.Max(MinScale, minScaleFactor);
        double newMaxScale = Math.Min(MaxScale, maxScaleFactor);
        return newMaxScale <= newMinScale
            // Ranges don't overlap or collapse to a single point.
            ? Linear(Math.Clamp(MinScale, minScaleFactor, maxScaleFactor))
            : new ClampedTextScaler(Scaler, newMinScale, newMaxScale);
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"{Scaler} clamped [{DescribeDouble(MinScale)}, {DescribeDouble(MaxScale)}]";
}

/// A [TextScaler] that scales the incoming font size by a constant factor.
internal sealed record LinearTextScaler : TextScaler
{
    public LinearTextScaler(double textScaleFactor)
    {
        DebugAssertions.Assert(textScaleFactor >= 0, "textScaleFactor >= 0");
        TextScaleFactor = textScaleFactor;
    }

    public override double TextScaleFactor { get; }

    public override double Scale(double fontSize)
    {
        DebugCheckFontSize(fontSize);
        return fontSize * TextScaleFactor;
    }

    public override TextScaler Clamp(double minScaleFactor = 0, double maxScaleFactor = double.PositiveInfinity)
    {
        DebugCheckClamp(minScaleFactor, maxScaleFactor);
        double newScaleFactor = Math.Clamp(TextScaleFactor, minScaleFactor, maxScaleFactor);
        return newScaleFactor == TextScaleFactor ? this : new LinearTextScaler(newScaleFactor);
    }

    /// <inheritdoc/>
    public override string ToString() => TextScaleFactor == 1.0
        ? "no scaling"
        : $"linear ({DescribeDouble(TextScaleFactor)}x)";
}

/// Constants shared by the text stack.
public static class TextDefaults
{
    /// The default font size if none is specified.
    ///
    /// This should be kept in sync with the default values of the engine.
    public const double DefaultFontSize = 14.0;

    /// Dart's `kTextHeightNone`: a text height multiplier that resets an inherited height to the
    /// font-defined line height.
    public const double TextHeightNone = 0.0;
}
