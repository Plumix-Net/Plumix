using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/text_scaler_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextScalerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Linear TextScaler equality")]
    public void Equality()
    {
        var a = TextScaler.Linear(3.0);
        TextScaler b = TextScaler.NoScaling.Clamp(minScaleFactor: 3.0);
        // Creates a non-const TextScaler instance.
        var c = TextScaler.Linear(3.0);
        // ignore: prefer_const_constructors
        TextScaler d = TextScaler.NoScaling.Clamp(minScaleFactor: 1.0, maxScaleFactor: 5.0).Clamp(
            minScaleFactor: 3.0,
            maxScaleFactor: 6.0);

        List<TextScaler> list = [a, b, c, d];
        foreach (var lhs in list)
        {
            Assert.All(list, rhs => Assert.Equal(lhs, rhs));
        }
    }

    [DebugOnlyFact(DisplayName = "Linear TextScaler clamping")]
    public void Clamping()
    {
        Assert.Equal(TextScaler.Linear(3.0), TextScaler.NoScaling.Clamp(minScaleFactor: 3.0));
        Assert.Equal(TextScaler.Linear(3.0), TextScaler.Linear(5.0).Clamp(maxScaleFactor: 3.0));
        Assert.Equal(TextScaler.Linear(3.0), TextScaler.Linear(5.0).Clamp(maxScaleFactor: 3.0));
        Assert.Equal(TextScaler.Linear(3.0), TextScaler.Linear(5.0).Clamp(minScaleFactor: 3.0, maxScaleFactor: 3.0));
        // Asserts when min > max.
        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => TextScaler.NoScaling.Clamp(
            minScaleFactor: 5.0,
            maxScaleFactor: 4.0));
        Assert.Contains("maxScaleFactor >= minScaleFactor", error1.ToString());
    }

    [Fact(DisplayName = "SystemTextScaler equality")]
    public void SystemTextScalerEquality()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(() => tester.PlatformDispatcher.ClearAllTestValues());

        tester.PlatformDispatcher.TextScaleFactorTestValue = 123.0;
        TextScaler scaler1 = MediaQueryData.FromView(tester.View).TextScaler;
        tester.PlatformDispatcher.TextScaleFactorTestValue = 345.0;
        TextScaler scaler2 = MediaQueryData.FromView(tester.View).TextScaler;
        tester.PlatformDispatcher.TextScaleFactorTestValue = 123.0;
        TextScaler scaler3 = MediaQueryData.FromView(tester.View).TextScaler;
        Assert.Equal(scaler3, scaler1);
        Assert.NotEqual(scaler2, scaler1);
    }

    [Fact(DisplayName = "SystemTextScaler Reclamping")]
    public void Reclamping()
    {
        using FrameworkDartTester tester = CreateTester();
        TextScaler defaultScaler = MediaQueryData.FromView(tester.View).TextScaler;

        // Does not raise maxScale > minScale
        TextScaler scaler1 = defaultScaler.Clamp(minScaleFactor: 1.0, maxScaleFactor: 1.5);
        TextScaler scaler2 = scaler1.Clamp(minScaleFactor: 0.5, maxScaleFactor: 1.0);
        Assert.Equal(TextScaler.NoScaling, scaler2);

        // No overlap, first scaler < second scaler. uses new minScale of last clamp
        TextScaler scaler3 = defaultScaler.Clamp(minScaleFactor: 1.0, maxScaleFactor: 2.0);
        TextScaler scaler4 = scaler3.Clamp(minScaleFactor: 3.0, maxScaleFactor: 4.0);
        Assert.Equal(TextScaler.Linear(3.0), scaler4);

        // No overlap, first scaler > second scaler. uses new maxScale of last clamp
        TextScaler scaler5 = defaultScaler.Clamp(minScaleFactor: 5.0, maxScaleFactor: 6.0);
        TextScaler scaler6 = scaler5.Clamp(minScaleFactor: 3.0, maxScaleFactor: 4.0);
        Assert.Equal(TextScaler.Linear(4.0), scaler6);

        // Overlap, combine clamps
        TextScaler scaler7 = defaultScaler.Clamp(minScaleFactor: 1.0, maxScaleFactor: 3.0);
        TextScaler scaler8 = scaler7.Clamp(minScaleFactor: 2.0, maxScaleFactor: 4.0);
        Assert.Equal(defaultScaler.Clamp(minScaleFactor: 2.0, maxScaleFactor: 3.0), scaler8);
    }

    [DebugOnlyFact(DisplayName = "ClampedScaler asserts")]
    public void ClampedScalerAsserts()
    {
        using FrameworkDartTester tester = CreateTester();
        TextScaler defaultScaler = MediaQueryData.FromView(tester.View).TextScaler;
        TextScaler clampedScaler = defaultScaler.Clamp(minScaleFactor: 1.0, maxScaleFactor: 5.0);
        AssertionError error2 = Assert.ThrowsAny<AssertionError>(() => clampedScaler.Clamp(
            minScaleFactor: 3.0,
            maxScaleFactor: 2.0));
        Assert.Contains("maxScaleFactor >= minScaleFactor", error2.ToString());

        AssertionError error3 = Assert.ThrowsAny<AssertionError>(() => clampedScaler.Clamp(
            minScaleFactor: 3.0,
            maxScaleFactor: double.NaN));
        Assert.Contains("maxScaleFactor >= minScaleFactor", error3.ToString());

        AssertionError error4 = Assert.ThrowsAny<AssertionError>(() => clampedScaler.Clamp(
            minScaleFactor: -1.0,
            maxScaleFactor: 2.0));
        Assert.Contains("minScaleFactor >= 0", error4.ToString());

        AssertionError error5 = Assert.ThrowsAny<AssertionError>(() => clampedScaler.Clamp(
            minScaleFactor: double.PositiveInfinity));
        Assert.Contains("minScaleFactor.isFinite", error5.ToString());
    }
}
