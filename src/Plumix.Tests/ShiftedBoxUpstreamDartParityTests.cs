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

// Dart parity source: flutter/packages/flutter/test/rendering/shifted_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShiftedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderAligningShiftedBox RenderAligningShiftedBox has computeDryBaseline method implemented")]
    public void RenderAligningShiftedBoxHasComputeDryBaselineMethodImplemented()
    {
        var positionedBox = new RenderPositionedBox();

        // Verify the method exists and can be called
        positionedBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        // Test with no child - should return null
        double? baseline = positionedBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);
        Assert.Null(baseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline returns null when child is null")]
    public void ComputeDryBaselineReturnsNullWhenChildIsNull()
    {
        var positioner = new RenderPositionedBox(alignment: Alignment.TopLeft);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        Assert.Null(baseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline returns null when child has no baseline")]
    public void ComputeDryBaselineReturnsNullWhenChildHasNoBaseline()
    {
        var child = new MockRenderBoxNoBaseline();
        var positioner = new RenderPositionedBox(child: child);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        Assert.Null(baseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline works with center alignment")]
    public void ComputeDryBaselineWorksWithCenterAlignment()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(child: child);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        // Should return child's baseline (40.0) plus the vertical offset from centering
        Assert.NotNull(baseline);
        Assert.True(baseline! > 40.0);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline works with top-left alignment")]
    public void ComputeDryBaselineWorksWithTopLeftAlignment()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(alignment: Alignment.TopLeft, child: child);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        // Should return exactly child's baseline (40.0) since no vertical offset with topLeft
        Assert.Equal(40.0, baseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline works with bottom-right alignment")]
    public void ComputeDryBaselineWorksWithBottomRightAlignment()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(alignment: Alignment.BottomRight, child: child);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        // Should return child's baseline plus significant vertical offset from bottom alignment
        Assert.NotNull(baseline);
        Assert.True(baseline! > 100.0);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline with different TextBaseline types")]
    public void ComputeDryBaselineWithDifferentTextBaselineTypes()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(alignment: Alignment.TopLeft, child: child);

        // Test alphabetic baseline
        double? alphabeticBaseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        // Test ideographic baseline
        double? ideographicBaseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Ideographic);

        Assert.NotNull(alphabeticBaseline);
        Assert.NotNull(ideographicBaseline);
        // Both should return the same value since our mock returns 40.0 for both
        Assert.Equal(ideographicBaseline, alphabeticBaseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline works with width and height factors")]
    public void ComputeDryBaselineWorksWithWidthAndHeightFactors()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(
            alignment: Alignment.TopLeft,
            widthFactor: 2.0,
            heightFactor: 1.5,
            child: child);

        double? baseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        // Should return child's baseline since topLeft alignment
        Assert.Equal(40.0, baseline);
    }

    [Fact(DisplayName = "RenderAligningShiftedBox computeDryBaseline works with infinite constraints")]
    public void ComputeDryBaselineWorksWithInfiniteConstraints()
    {
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(alignment: Alignment.TopLeft, child: child);

        double? baseline = positioner.GetDryBaseline(BoxConstraints.Unbounded, TextBaseline.Alphabetic);

        Assert.Equal(40.0, baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes RenderConstrainedOverflowBox computeDryBaseline")]
    public void RenderConstrainedOverflowBoxComputeDryBaseline()
    {
        var child = new MockRenderBox();
        var constrainedBox = new RenderConstrainedOverflowBox(alignment: Alignment.TopLeft, child: child);

        double? baseline = constrainedBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes RenderSizedOverflowBox computeDryBaseline")]
    public void RenderSizedOverflowBoxComputeDryBaseline()
    {
        var child = new MockRenderBox();
        var sizedBox = new RenderSizedOverflowBox(
            requestedSize: new Size(100.0, 100.0),
            alignment: Alignment.TopLeft,
            child: child);

        double? baseline = sizedBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes RenderFractionallySizedOverflowBox computeDryBaseline")]
    public void RenderFractionallySizedOverflowBoxComputeDryBaseline()
    {
        var child = new MockRenderBox();
        var fractionalBox = new RenderFractionallySizedOverflowBox(
            alignment: Alignment.TopLeft,
            widthFactor: 0.5,
            heightFactor: 0.5,
            child: child);

        double? baseline = fractionalBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 200.0, MaxHeight: 200.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes RenderPadding computeDryBaseline")]
    public void RenderPaddingComputeDryBaseline()
    {
        var child = new MockRenderBox();
        var padding = new RenderPadding(padding: EdgeInsets.All(10.0), child: child);

        double? baseline = padding.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes RenderBaseline computeDryBaseline")]
    public void RenderBaselineComputeDryBaseline()
    {
        var child = new MockRenderBox();
        var baselineBox = new RenderBaseline(baseline: 30.0, baselineType: TextBaseline.Alphabetic, child: child);

        double? baseline = baselineBox.GetDryBaseline(
            new BoxConstraints(MaxWidth: 100.0, MaxHeight: 100.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(baseline);
    }

    [Fact(DisplayName = "Other RenderShiftedBox classes computeDryBaseline handles edge cases consistently")]
    public void ComputeDryBaselineHandlesEdgeCasesConsistently()
    {
        // Test with very small constraints
        var child = new MockRenderBox();
        var positioner = new RenderPositionedBox(child: child);

        double? smallBaseline = positioner.GetDryBaseline(
            new BoxConstraints(MaxWidth: 1.0, MaxHeight: 1.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(smallBaseline);

        // Test with zero constraints
        double? zeroBaseline = positioner.GetDryBaseline(
            BoxConstraints.TightFor(width: 0.0, height: 0.0),
            TextBaseline.Alphabetic);

        Assert.NotNull(zeroBaseline);
    }

    private sealed class MockRenderBox : RenderBox
    {
        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Constrain(new Size(50.0, 50.0));
        }

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            return 40.0;
        }

        protected override void PerformLayout()
        {
            Size = Constraints.Constrain(new Size(50.0, 50.0));
        }
    }

    private sealed class MockRenderBoxNoBaseline : RenderBox
    {
        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Constrain(new Size(50.0, 50.0));
        }

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            return null;
        }

        protected override void PerformLayout()
        {
            Size = Constraints.Constrain(new Size(50.0, 50.0));
        }
    }
}
