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

// Dart parity source: flutter/packages/flutter/test/animation/animation_style_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimationStyleUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "copyWith, ==, hashCode basics")]
    public void CopyWithHashCodeBasics()
    {
        Assert.Equal(new AnimationStyle().CopyWith(), new AnimationStyle());
        Assert.Equal(new AnimationStyle().CopyWith().GetHashCode(), new AnimationStyle().GetHashCode());
    }

    [Fact(DisplayName = "AnimationStyle.copyWith() overrides all properties")]
    public void AnimationStyleCopyWithOverridesAllProperties()
    {
        var original = new AnimationStyle(
            Curve: Curves.Ease,
            Duration: TimeSpan.FromSeconds(1),
            ReverseCurve: Curves.Ease,
            ReverseDuration: TimeSpan.FromSeconds(1));
        AnimationStyle copy = original.CopyWith(
            curve: Curves.Linear,
            duration: TimeSpan.FromSeconds(2),
            reverseCurve: Curves.Linear,
            reverseDuration: TimeSpan.FromSeconds(2));
        Assert.Equal(Curves.Linear, copy.Curve);
        Assert.Equal(TimeSpan.FromSeconds(2), copy.Duration);
        Assert.Equal(Curves.Linear, copy.ReverseCurve);
        Assert.Equal(TimeSpan.FromSeconds(2), copy.ReverseDuration);
    }

    [Fact(DisplayName = "AnimationStyle.merge() fills in null properties")]
    public void AnimationStyleMergeFillsInNullProperties()
    {
        var original = new AnimationStyle(
            Curve: Curves.Ease,
            Duration: TimeSpan.FromSeconds(1),
            ReverseCurve: Curves.Ease,
            ReverseDuration: TimeSpan.FromSeconds(1));
        var other = new AnimationStyle(Curve: Curves.Linear, Duration: TimeSpan.FromSeconds(2));
        AnimationStyle merged = original.Merge(other);
        Assert.Equal(Curves.Linear, merged.Curve);
        Assert.Equal(TimeSpan.FromSeconds(2), merged.Duration);
        Assert.Equal(Curves.Ease, merged.ReverseCurve);
        Assert.Equal(TimeSpan.FromSeconds(1), merged.ReverseDuration);
    }

    [Fact(DisplayName = "AnimationStyle.lerp identical a,b")]
    public void AnimationStyleLerpIdenticalAB()
    {
        Assert.Null(AnimationStyle.Lerp(null, null, 0.0));
        var data = new AnimationStyle();
        Assert.True(ReferenceEquals(AnimationStyle.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "AnimationStyle.lerp with null property")]
    public void AnimationStyleLerpWithNullProperty()
    {
        var a = new AnimationStyle(Duration: TimeSpan.FromSeconds(2));
        var b = new AnimationStyle();

        // Assuming null is treated as Duration.zero for interpolation.
        Assert.Equal(TimeSpan.FromSeconds(1), AnimationStyle.Lerp(a, b, (double)1 / 2)?.Duration);
        Assert.Equal(TimeSpan.FromMilliseconds(1500), AnimationStyle.Lerp(a, b, (double)1 / 4)?.Duration);
    }

    [DebugOnlyFact(DisplayName = "default AnimationStyle debugFillProperties")]
    public void DefaultAnimationStyleDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new AnimationStyle().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal((string[])[], description);
    }

    [DebugOnlyFact(DisplayName = "AnimationStyle implements debugFillProperties")]
    public void AnimationStyleImplementsDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();

        new AnimationStyle(
            Curve: Curves.EaseInOut,
            Duration: TimeSpan.FromSeconds(1),
            ReverseCurve: Curves.BounceInOut,
            ReverseDuration: TimeSpan.FromSeconds(2)).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal(
            (string[])
            [
                "curve: Cubic(0.42, 0.00, 0.58, 1.00)",
                "duration: 0:00:01.000000",
                "reverseCurve: _BounceInOutCurve",
                "reverseDuration: 0:00:02.000000",
            ],
            description);
    }
}
