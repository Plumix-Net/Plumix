using System.Collections;
using System.Text.RegularExpressions;
using Plumix.Painting;
using Plumix.UI;
using Xunit;

// C#-only test infrastructure: flutter_test's tolerance matchers (`offsetMoreOrLessEquals`,
// `rectMoreOrLessEquals`, `matrixMoreOrLessEquals`, `within`; matchers.dart) and Dart's `..` cascade.

namespace Plumix.Tests;

internal static class DartMatchers
{
    /// <summary>flutter_test's <c>precisionErrorTolerance</c>, the matchers' default epsilon.</summary>
    private const double Epsilon = 1e-10;

    public static void Near(Offset expected, Offset actual, double epsilon = Epsilon)
    {
        Assert.Equal(expected.Dx, actual.Dx, epsilon);
        Assert.Equal(expected.Dy, actual.Dy, epsilon);
    }

    /// <summary><c>within&lt;HSVColor&gt;(distance: ..., from: ...)</c>: the hue counts as a 0..1 component.</summary>
    public static void Near(HSVColor expected, HSVColor actual, double epsilon)
    {
        Assert.Equal(expected.Alpha, actual.Alpha, epsilon);
        Assert.Equal(expected.Hue / 360.0, actual.Hue / 360.0, epsilon);
        Assert.Equal(expected.Saturation, actual.Saturation, epsilon);
        Assert.Equal(expected.Value, actual.Value, epsilon);
    }

    /// <summary><c>within&lt;HSLColor&gt;(distance: ..., from: ...)</c>: the hue counts as a 0..1 component.</summary>
    public static void Near(HSLColor expected, HSLColor actual, double epsilon)
    {
        Assert.Equal(expected.Alpha, actual.Alpha, epsilon);
        Assert.Equal(expected.Hue / 360.0, actual.Hue / 360.0, epsilon);
        Assert.Equal(expected.Saturation, actual.Saturation, epsilon);
        Assert.Equal(expected.Lightness, actual.Lightness, epsilon);
    }

    public static void Near(Size expected, Size actual, double epsilon = Epsilon)
    {
        Assert.Equal(expected.Width, actual.Width, epsilon);
        Assert.Equal(expected.Height, actual.Height, epsilon);
    }

    public static void Near(Rect expected, Rect actual, double epsilon = Epsilon)
    {
        Assert.Equal(expected.Left, actual.Left, epsilon);
        Assert.Equal(expected.Top, actual.Top, epsilon);
        Assert.Equal(expected.Right, actual.Right, epsilon);
        Assert.Equal(expected.Bottom, actual.Bottom, epsilon);
    }

    public static void Near(Matrix4 expected, Matrix4 actual, double epsilon = Epsilon)
    {
        for (int index = 0; index < 16; index += 1)
        {
            Assert.Equal(expected.Storage[index], actual.Storage[index], epsilon);
        }
    }

    /// <summary>A list of numbers, each within <paramref name="epsilon"/> of the expected one.</summary>
    public static void Near(IReadOnlyList<double> expected, IReadOnlyList<double> actual, double epsilon = Epsilon)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i], actual[i], epsilon);
        }
    }

    /// <summary>Dart's <c>value..a()..b()</c> as an expression.</summary>
    public static T Also<T>(T value, Action<T> action)
    {
        action(value);
        return value;
    }

    /// <summary>flutter_test's <c>hasOneLineDescription</c>.</summary>
    public static void HasOneLineDescription(string? description)
    {
        Assert.NotNull(description);
        Assert.NotEmpty(description);
        Assert.DoesNotContain("\n", description);
        Assert.DoesNotContain("Instance of ", description);
        Assert.Equal(description.Trim(), description);
    }

    /// <summary>Dart's <c>containsAllInOrder(expected)</c>: the items in this order, others may lie between.</summary>
    public static void ContainsAllInOrder<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        List<T> items = [.. actual];
        int at = 0;
        foreach (T item in expected)
        {
            int found = items.FindIndex(at, candidate => Equals(candidate, item));
            Assert.True(found >= 0, $"\"{item}\" was not found in order in [{string.Join(", ", items)}].");
            at = found + 1;
        }
    }

    /// <summary>Dart's <c>equalsIgnoringWhitespace(expected)</c>: runs of whitespace compare as one space.</summary>
    public static void EqualsIgnoringWhitespace(string expected, string actual) =>
        Assert.Equal(Regex.Replace(expected, @"\s+", " ").Trim(), Regex.Replace(actual, @"\s+", " ").Trim());

    /// <summary>
    /// Dart's <c>equalsIgnoringHashCodes(expected)</c> for a dump that names private classes: C# type names have
    /// no leading underscore, so the names are compared without it and without the line wraps they change.
    /// </summary>
    public static void DumpEquals(string expected, string actual) =>
        Assert.Equal(NormalizeDump(expected), NormalizeDump(actual));

    private static string NormalizeDump(string dump)
    {
        string text = Regex.Replace(dump, @"#[0-9a-f]{5}", "#00000");
        text = Regex.Replace(text, @"\b_(?=[A-Z])", string.Empty);
        return Regex.Replace(text, @"\n[ │║╎]*(?![├└╞╘╚╠])[ │║╎]*|(?<=←) +", " ");
    }

    /// <summary>Dart's deep <c>equals</c> for nested maps and lists, whatever their C# types.</summary>
    public static void DeepEquals(object? expected, object? actual) =>
        Assert.Equal(Describe(expected), Describe(actual));

    private static string Describe(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        bool or int or long or double => $"{value}",
        IDictionary map => "{" + string.Join(
            ", ",
            map.Keys.Cast<object>()
                .Select(key => $"{Describe(key)}: {Describe(map[key])}")
                .Order(StringComparer.Ordinal)) + "}",
        IEnumerable items => "[" + string.Join(", ", items.Cast<object?>().Select(Describe)) + "]",
        _ => $"{value}",
    };
}
