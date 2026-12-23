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

// Dart parity source: flutter/packages/flutter/test/foundation/basic_types_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BasicTypesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "lerp Duration linearly interpolates between positive Durations")]
    public void LinearlyInterpolatesBetweenPositiveDurations()
    {
        Assert.Equal(
            TimeSpan.FromMilliseconds(1500),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), 0.5));
    }

    [Fact(DisplayName = "lerp Duration linearly interpolates between negative Durations")]
    public void LinearlyInterpolatesBetweenNegativeDurations()
    {
        Assert.Equal(
            TimeSpan.FromMilliseconds(-1500),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(-1), TimeSpan.FromSeconds(-2), 0.5));
    }

    [Fact(DisplayName = "lerp Duration linearly interpolates between positive and negative Durations")]
    public void LinearlyInterpolatesBetweenPositiveAndNegativeDurations()
    {
        Assert.Equal(
            TimeSpan.FromMilliseconds(500),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(-1), TimeSpan.FromSeconds(2), 0.5));
    }

    [Fact(DisplayName = "lerp Duration starts at first Duration")]
    public void StartsAtFirstDuration()
    {
        Assert.Equal(TimeSpan.FromSeconds(1),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), 0.0));
    }

    [Fact(DisplayName = "lerp Duration ends at second Duration")]
    public void EndsAtSecondDuration()
    {
        Assert.Equal(TimeSpan.FromSeconds(2),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), 1.0));
    }

    [Fact(DisplayName = "lerp Duration time values beyond 1.0 have a multiplier effect")]
    public void TimeValuesBeyond10HaveAMultiplierEffect()
    {
        Assert.Equal(TimeSpan.FromSeconds(6),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), 5.0));

        Assert.Equal(TimeSpan.FromSeconds(-6),
            FoundationBasicTypes.LerpDuration(TimeSpan.FromSeconds(-1), TimeSpan.FromSeconds(-2), 5.0));
    }
}
