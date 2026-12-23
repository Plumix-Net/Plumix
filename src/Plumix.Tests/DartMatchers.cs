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
}
