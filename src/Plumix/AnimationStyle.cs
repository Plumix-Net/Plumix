using Plumix.Foundation;

namespace Plumix;

// Dart parity source: flutter/packages/flutter/lib/src/animation/animation_style.dart

/// Used to override the default parameters of an animation.
///
/// If <see cref="Duration"/> and <see cref="ReverseDuration"/> are set to
/// <see cref="TimeSpan.Zero"/>, the corresponding animation will be disabled.
///
/// All of the parameters are optional. If no parameters are specified, the
/// default animation will be used.
public sealed record AnimationStyle(
    TimeSpan? Duration = null,
    TimeSpan? ReverseDuration = null,
    Curve? Curve = null,
    Curve? ReverseCurve = null) : IDiagnosticable
{
    /// An instance of Animation Style class with no animation.
    public static AnimationStyle NoAnimation { get; } = new(TimeSpan.Zero, TimeSpan.Zero);

    /// Creates a new [AnimationStyle] based on the current selection, with the
    /// provided parameters overridden.
    public AnimationStyle CopyWith(
        TimeSpan? duration = null,
        TimeSpan? reverseDuration = null,
        Curve? curve = null,
        Curve? reverseCurve = null)
    {
        return new AnimationStyle(
            Duration: duration ?? Duration,
            ReverseDuration: reverseDuration ?? ReverseDuration,
            Curve: curve ?? Curve,
            ReverseCurve: reverseCurve ?? ReverseCurve);
    }

    /// Creates a new [AnimationStyle] that is a combination of this animation
    /// style and the given `other` animation style.
    ///
    /// If `other` is non-null, its non-null properties are used to override the
    /// corresponding properties of this style. Returns this animation style if
    /// `other` is null.
    public AnimationStyle Merge(AnimationStyle? other)
    {
        if (other is null)
        {
            return this;
        }

        return CopyWith(
            duration: other.Duration,
            reverseDuration: other.ReverseDuration,
            curve: other.Curve,
            reverseCurve: other.ReverseCurve);
    }

    /// Linearly interpolate between two animation styles.
    public static AnimationStyle? Lerp(AnimationStyle? a, AnimationStyle? b, double t)
    {
        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return new AnimationStyle(
            Duration: LerpValue(a?.Duration, b?.Duration, t, LerpDuration),
            ReverseDuration: LerpValue(a?.ReverseDuration, b?.ReverseDuration, t, LerpDuration),
            Curve: LerpValue(a?.Curve, b?.Curve, t, LerpCurve),
            ReverseCurve: LerpValue(a?.ReverseCurve, b?.ReverseCurve, t, LerpCurve));
    }

    private static TimeSpan? LerpValue(
        TimeSpan? a,
        TimeSpan? b,
        double t,
        Func<TimeSpan?, TimeSpan?, double, TimeSpan> lerp)
    {
        if (a == b || t == 0.0)
        {
            return a;
        }

        return t == 1.0 ? b : lerp(a, b, t);
    }

    private static Curve? LerpValue(
        Curve? a,
        Curve? b,
        double t,
        Func<Curve?, Curve?, double, Curve> lerp)
    {
        if (Equals(a, b) || t == 0.0)
        {
            return a;
        }

        return t == 1.0 ? b : lerp(a, b, t);
    }

    private static TimeSpan LerpDuration(TimeSpan? a, TimeSpan? b, double t)
    {
        long aMicroseconds = (a?.Ticks ?? 0) / TimeSpan.TicksPerMicrosecond;
        long bMicroseconds = (b?.Ticks ?? 0) / TimeSpan.TicksPerMicrosecond;
        double microseconds = (aMicroseconds * (1.0 - t)) + (bMicroseconds * t);
        return TimeSpan.FromTicks((long)Math.Round(microseconds, MidpointRounding.AwayFromZero)
                                  * TimeSpan.TicksPerMicrosecond);
    }

    private static Curve LerpCurve(Curve? a, Curve? b, double t) => new LerpedCurve(a, b, t);

    /// Ports Dart's private `_LerpedCurve`: the weighted average of the two
    /// curves' transforms, with a null curve standing in as `Curves.linear`.
    private sealed class LerpedCurve(Curve? a, Curve? b, double t) : Curve
    {
        public Curve First { get; } = a ?? Curves.Linear;

        public Curve Second { get; } = b ?? Curves.Linear;

        private readonly double _t = t;

        public override double Transform(double t)
        {
            double a = First.Transform(t);
            double b = Second.Transform(t);

            return (a * (1.0 - _t)) + (b * _t);
        }

        public override bool Equals(object? obj)
        {
            return obj is LerpedCurve other
                   && Equals(other.First, First)
                   && Equals(other.Second, Second)
                   && other._t == _t;
        }

        public override int GetHashCode() => HashCode.Combine(First, Second, _t);

        public override string ToString() => $"_LerpedCurve({First}, {Second}, t: {CurveFormat.D(_t)})";
    }

    /// <inheritdoc />
    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);

        properties.Add(new DiagnosticsProperty<Curve>("curve", Curve, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(
            new DiagnosticsProperty<TimeSpan?>("duration", Duration, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(
            new DiagnosticsProperty<Curve>("reverseCurve", ReverseCurve, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(
            new DiagnosticsProperty<TimeSpan?>(
                "reverseDuration", ReverseDuration, defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}
