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

// Dart parity source: flutter/packages/flutter/test/rendering/slivers_helpers_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversHelpersUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "applyGrowthDirectionToAxisDirection produces expected AxisDirection")]
    public void ApplyGrowthDirectionToAxisDirectionProducesExpectedAxisDirection()
    {
        Assert.Equal(4, Enum.GetValues<AxisDirection>().Length);
        foreach (AxisDirection axisDirection in Enum.GetValues<AxisDirection>())
        {
            Assert.Equal(
                axisDirection,
                ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(axisDirection, GrowthDirection.Forward));
        }
        Assert.Equal(
            AxisDirection.Down,
            ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(AxisDirection.Up, GrowthDirection.Reverse));
        Assert.Equal(
            AxisDirection.Up,
            ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(AxisDirection.Down, GrowthDirection.Reverse));
        Assert.Equal(
            AxisDirection.Right,
            ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(AxisDirection.Left, GrowthDirection.Reverse));
        Assert.Equal(
            AxisDirection.Left,
            ScrollDirectionUtils.ApplyGrowthDirectionToAxisDirection(AxisDirection.Right, GrowthDirection.Reverse));
    }

    [Fact(DisplayName = "SliverGeometry with no arguments is valid")]
    public void SliverGeometryWithNoArgumentsIsValid()
    {
        Assert.True(SliverGeometry.Zero.DebugAssertIsValid());
    }

    [DebugOnlyFact(DisplayName = "SliverGeometry throws error when layoutExtent exceeds paintExtent")]
    public void SliverGeometryThrowsErrorWhenLayoutExtentExceedsPaintExtent()
    {
        Assert.ThrowsAny<FlutterError>(
            () => new SliverGeometry(LayoutExtent: 10.0, PaintExtent: 9.0).DebugAssertIsValid());
    }

    [DebugOnlyFact(DisplayName = "SliverGeometry throws error when maxPaintExtent is less than paintExtent")]
    public void SliverGeometryThrowsErrorWhenMaxPaintExtentIsLessThanPaintExtent()
    {
        Assert.ThrowsAny<FlutterError>(
            () => new SliverGeometry(PaintExtent: 9.0, MaxPaintExtent: 8.0).DebugAssertIsValid());
    }
}
