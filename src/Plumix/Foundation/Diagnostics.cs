using System.Globalization;
using System.Text;

// Dart parity source: flutter/packages/flutter/lib/src/foundation/diagnostics.dart

namespace Plumix.Foundation;

/// <summary>
/// Module-level helpers from Flutter's `foundation/diagnostics.dart` (plus `objectRuntimeType`
/// from `foundation/object.dart`, which the diagnostics layer is the only real consumer of).
/// </summary>
public static class Diagnostics
{
    /// Returns a 5 character long hexadecimal string generated from
    /// [Object.hashCode]'s 20 least-significant bits.
    public static string ShortHash(object? obj)
    {
        uint hash = unchecked((uint)(obj?.GetHashCode() ?? 0));

        return (hash & 0xFFFFFu).ToString("x5", CultureInfo.InvariantCulture);
    }

    /// Returns a summary of the runtime type and hash code of `object`.
    ///
    /// See also:
    ///
    ///  * [Object.hashCode], a value used when placing an object in a [Map] or
    ///    other similar data structure, and which is also used in debug output to
    ///    distinguish instances of the same class (hash collisions are
    ///    possible, but rare enough that its use in debug output is useful).
    ///  * [Object.runtimeType], the [Type] of an object.
    public static string DescribeIdentity(object? obj)
        => $"{ObjectRuntimeType(obj, "<optimized out>")}#{ShortHash(obj)}";

    /// <summary>
    /// Dart's <c>Diagnosticable.toString</c>, for the records and classes that implement
    /// <see cref="IDiagnosticable"/> without deriving from <see cref="Diagnosticable"/>.
    /// </summary>
    internal static string DiagnosticableToString(IDiagnosticable self) => Constants.KDebugMode
        ? self.ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, DiagnosticLevel.Info)
        : self.ToStringShort();

    /// Framework counterpart of Dart's `objectRuntimeType(object, optimizedValue)`.
    ///
    /// Dart returns `optimizedValue` outside debug builds so obtaining the runtime type does not
    /// add diagnostic-only work to profile and release binaries.
    public static string ObjectRuntimeType(object? obj, string optimizedValue)
    {
        ArgumentNullException.ThrowIfNull(optimizedValue);

        if (!Constants.KDebugMode)
        {
            return optimizedValue;
        }

        return obj is null ? "Null" : DescribeType(obj.GetType());
    }

    /// Renders `type` the way Dart renders `runtimeType`: the bare name plus angle-bracketed
    /// generic arguments, with no CLR arity suffix and no namespace.
    public static string DescribeType(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        // The CLR spellings of Dart's core types (`System.Boolean` is Dart's `bool`, ...).
        Type? nullableType = Nullable.GetUnderlyingType(type);
        if (nullableType is not null)
        {
            return $"{DescribeType(nullableType)}?";
        }

        if (type == typeof(bool))
        {
            return "bool";
        }

        if (type == typeof(int) || type == typeof(long))
        {
            return "int";
        }

        if (type == typeof(double))
        {
            return "double";
        }

        if (type == typeof(string))
        {
            return "String";
        }

        if (type == typeof(object))
        {
            return "Object";
        }

        if (!type.IsGenericType)
        {
            return type.Name;
        }

        string name = type.Name;
        int arity = name.IndexOf('`', StringComparison.Ordinal);
        if (arity >= 0)
        {
            name = name[..arity];
        }

        var builder = new StringBuilder(name);
        builder.Append('<');
        Type[] arguments = type.GetGenericArguments();
        for (int i = 0; i < arguments.Length; i++)
        {
            if (i > 0)
            {
                builder.Append(", ");
            }

            builder.Append(DescribeType(arguments[i]));
        }

        builder.Append('>');
        return builder.ToString();
    }

    /// Returns the name of an enum value the way Dart's `Enum.name` does: the declared member name
    /// in lower camel case, so serialized diagnostics stay wire-compatible with Dart's.
    public static string EnumName(Enum value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return ToLowerCamelCase(value.ToString());
    }

    /// Returns a short description of an enum value.
    ///
    /// Strips off the enum name from the `enumEntry.toString()`.
    [Obsolete("Use the Name getter on enums instead. This feature was deprecated after v3.14.0-2.0.pre.")]
    public static string DescribeEnum(object enumEntry)
    {
        ArgumentNullException.ThrowIfNull(enumEntry);

        if (enumEntry is Enum value)
        {
            return EnumName(value);
        }

        string description = enumEntry.ToString() ?? string.Empty;
        int indexOfDot = description.IndexOf('.', StringComparison.Ordinal);
        if (Constants.KDebugMode && (indexOfDot == -1 || indexOfDot >= description.Length - 1))
        {
            throw new ArgumentException(
                $"The provided object \"{enumEntry}\" is not an enum.",
                nameof(enumEntry));
        }

        return description[(indexOfDot + 1)..];
    }

    internal static bool IsSingleLine(DiagnosticsTreeStyle? style) => style == DiagnosticsTreeStyle.SingleLine;

    /// Renders `value` the way Dart's `Object.toString()` would.
    ///
    /// `bool` prints lower case and numbers print with the invariant culture, so diagnostics read
    /// the same regardless of the ambient culture.
    internal static string DescribeValue(object? value)
    {
        return value switch
        {
            null => "null",
            bool flag => flag ? "true" : "false",
            string literal => literal,
            TimeSpan duration => DescribeDuration(duration),
            // dart:ui's `Size.toString` and `Offset.toString`; Avalonia's own spell them `w, h`.
            Size size => $"Size({Fixed(size.Width)}, {Fixed(size.Height)})",
            Offset offset => $"Offset({Fixed(offset.Dx)}, {Fixed(offset.Dy)})",
            Rect rect =>
                $"Rect.fromLTRB({Fixed(rect.Left)}, {Fixed(rect.Top)}, {Fixed(rect.Right)}, {Fixed(rect.Bottom)})",
            // Dart's enum `toString` is `EnumType.member`.
            Enum enumValue when Enum.IsDefined(enumValue.GetType(), enumValue) =>
                $"{enumValue.GetType().Name}.{EnumName(enumValue)}",
            Type type => DescribeType(type),
            // Dart's `Map.toString`.
            System.Collections.IDictionary map =>
                $"{{{string.Join(", ", map.Keys.Cast<object>().Select(key =>
                    $"{DescribeValue(key)}: {DescribeValue(map[key])}"))}}}",
            // Dart's `List.toString`.
            System.Collections.IList list => $"[{string.Join(", ", list.Cast<object?>().Select(DescribeValue))}]",
            IFormattable formattable when value is not Enum =>
                formattable.ToString(null, CultureInfo.InvariantCulture),
            // Dart's default `Object.toString`; .NET's prints the full type name.
            _ => value.ToString() is { } text && text != value.GetType().ToString()
                ? text
                : $"Instance of '{DescribeType(value.GetType())}'",
        };
    }

    // Dart's Duration.toString uses total hours and six microsecond digits, even at zero.
    private static string DescribeDuration(TimeSpan duration)
    {
        long microseconds = duration.Ticks / TimeSpan.TicksPerMicrosecond;
        string sign = microseconds < 0 ? "-" : string.Empty;
        microseconds = Math.Abs(microseconds);
        long hours = microseconds / 3_600_000_000;
        long minutes = microseconds / 60_000_000 % 60;
        long seconds = microseconds / 1_000_000 % 60;
        long fraction = microseconds % 1_000_000;
        return string.Create(
            CultureInfo.InvariantCulture, $"{sign}{hours}:{minutes:00}:{seconds:00}.{fraction:000000}");
    }

    /// <summary>Dart's <c>toStringAsFixed(1)</c>.</summary>
    private static string Fixed(double value) => ToStringAsFixed(value, 1);

    /// <summary>Dart's <c>double.toStringAsFixed(fractionDigits)</c>.</summary>
    /// <remarks>
    /// .NET's <c>"F"</c> format is correctly rounded but breaks an exact tie to even (0.125 → "0.12"),
    /// while Dart, like JavaScript's <c>toFixed</c>, picks the larger magnitude (0.125 → "0.13"). A tie
    /// is only possible when the double's exact expansion ends one digit past
    /// <paramref name="fractionDigits"/> with a 5, so that case is detected and rounded away from zero.
    /// </remarks>
    internal static string ToStringAsFixed(double value, int fractionDigits)
    {
        string format = "F" + fractionDigits.ToString(CultureInfo.InvariantCulture);
        if (!double.IsFinite(value))
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        string exact = value.ToString(
            "F" + (fractionDigits + 40).ToString(CultureInfo.InvariantCulture),
            CultureInfo.InvariantCulture);
        int dot = exact.IndexOf('.', StringComparison.Ordinal);
        string tail = exact[(dot + 1 + fractionDigits)..];
        if (tail[0] == '5' && tail.AsSpan(1).Trim('0').IsEmpty)
        {
            decimal step = 1m;
            for (int i = 0; i < fractionDigits; i++)
            {
                step /= 10m;
            }

            decimal truncated = decimal.Parse(
                exact[..(dot + 1 + fractionDigits)].TrimEnd('.'),
                CultureInfo.InvariantCulture);
            decimal rounded = truncated + (value < 0 ? -step : step);
            return rounded.ToString(format, CultureInfo.InvariantCulture);
        }

        return value.ToString(format, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Dart's <c>double.toStringAsPrecision(precision)</c>: <paramref name="precision"/> significant
    /// digits, in exponential notation when the decimal exponent is below -6 or at least the precision.
    /// </summary>
    internal static string ToStringAsPrecision(double value, int precision)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // The "E" format rounds to the requested significant digits first, so a carry into the next
        // decade (9.995 -> 1.00e1) is already reflected in the exponent.
        string exponential = value.ToString(
            "E" + (precision - 1).ToString(CultureInfo.InvariantCulture),
            CultureInfo.InvariantCulture);
        int split = exponential.IndexOf('E');
        int exponent = int.Parse(exponential.AsSpan(split + 1), CultureInfo.InvariantCulture);
        if (exponent < -6 || exponent >= precision)
        {
            string sign = exponent < 0 ? "-" : "+";
            return $"{exponential[..split]}e{sign}{Math.Abs(exponent).ToString(CultureInfo.InvariantCulture)}";
        }

        return ToStringAsFixed(value, precision - 1 - exponent);
    }

    private static string ToLowerCamelCase(string name)
    {
        if (name.Length == 0 || !char.IsUpper(name[0]))
        {
            return name;
        }

        return string.Create(
            name.Length,
            name,
            static (span, source) =>
            {
                source.AsSpan().CopyTo(span);
                span[0] = char.ToLowerInvariant(span[0]);
            });
    }
}

/// Marker type for the `kNoDefaultValue` sentinel; see <see cref="DiagnosticsDefaults"/>.
internal sealed class NoDefaultValueMarker
{
    internal static readonly NoDefaultValueMarker Instance = new();

    private NoDefaultValueMarker()
    {
    }

    public override string ToString() => "no default value";
}

/// Marker type for an explicitly null default value; see <see cref="DiagnosticsDefaults"/>.
internal sealed class NullDefaultValueMarker
{
    internal static readonly NullDefaultValueMarker Instance = new();

    private NullDefaultValueMarker()
    {
    }

    public override string ToString() => "null";
}

/// <summary>
/// Hosts the two markers a property's `defaultValue` slot can carry.
///
/// Dart defaults the parameter to the `kNoDefaultValue` sentinel and lets `defaultValue: null`
/// mean "null is the boring value". C# forbids a non-constant default parameter value, so an
/// omitted argument means [NoDefaultValue] and Dart's explicit `defaultValue: null` is written as
/// [NullValue].
/// </summary>
public static class DiagnosticsDefaults
{
    /// Marker object indicating that a [DiagnosticsNode] has no default value.
    public static object NoDefaultValue => NoDefaultValueMarker.Instance;

    /// Marker object indicating that a [DiagnosticsNode]'s default value is null.
    public static object NullValue => NullDefaultValueMarker.Instance;
}
