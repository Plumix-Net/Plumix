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

// Dart parity source: flutter/packages/flutter/test/rendering/cached_intrinsics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CachedIntrinsicsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Intrinsics cache")]
    public void IntrinsicsCache()
    {
        RenderBox test = new RenderTestBox();

        Assert.Equal(1.0, test.GetMinIntrinsicWidth(0.0));
        Assert.Equal(2.0, test.GetMinIntrinsicWidth(100.0));
        Assert.Equal(3.0, test.GetMinIntrinsicWidth(200.0));
        Assert.Equal(1.0, test.GetMinIntrinsicWidth(0.0));
        Assert.Equal(2.0, test.GetMinIntrinsicWidth(100.0));
        Assert.Equal(3.0, test.GetMinIntrinsicWidth(200.0));

        Assert.Equal(4.0, test.GetMaxIntrinsicWidth(0.0));
        Assert.Equal(5.0, test.GetMaxIntrinsicWidth(100.0));
        Assert.Equal(6.0, test.GetMaxIntrinsicWidth(200.0));
        Assert.Equal(4.0, test.GetMaxIntrinsicWidth(0.0));
        Assert.Equal(5.0, test.GetMaxIntrinsicWidth(100.0));
        Assert.Equal(6.0, test.GetMaxIntrinsicWidth(200.0));

        Assert.Equal(7.0, test.GetMinIntrinsicHeight(0.0));
        Assert.Equal(8.0, test.GetMinIntrinsicHeight(100.0));
        Assert.Equal(9.0, test.GetMinIntrinsicHeight(200.0));
        Assert.Equal(7.0, test.GetMinIntrinsicHeight(0.0));
        Assert.Equal(8.0, test.GetMinIntrinsicHeight(100.0));
        Assert.Equal(9.0, test.GetMinIntrinsicHeight(200.0));

        Assert.Equal(10.0, test.GetMaxIntrinsicHeight(0.0));
        Assert.Equal(11.0, test.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(12.0, test.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(10.0, test.GetMaxIntrinsicHeight(0.0));
        Assert.Equal(11.0, test.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(12.0, test.GetMaxIntrinsicHeight(200.0));

        // now read them all again backwards
        Assert.Equal(12.0, test.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(11.0, test.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(10.0, test.GetMaxIntrinsicHeight(0.0));
        Assert.Equal(9.0, test.GetMinIntrinsicHeight(200.0));
        Assert.Equal(8.0, test.GetMinIntrinsicHeight(100.0));
        Assert.Equal(7.0, test.GetMinIntrinsicHeight(0.0));
        Assert.Equal(6.0, test.GetMaxIntrinsicWidth(200.0));
        Assert.Equal(5.0, test.GetMaxIntrinsicWidth(100.0));
        Assert.Equal(4.0, test.GetMaxIntrinsicWidth(0.0));
        Assert.Equal(3.0, test.GetMinIntrinsicWidth(200.0));
        Assert.Equal(2.0, test.GetMinIntrinsicWidth(100.0));
        Assert.Equal(1.0, test.GetMinIntrinsicWidth(0.0));
    }

    [DebugOnlyFact(DisplayName = "Cached baselines should be cleared if its parent re-layout")]
    public void CachedBaselinesShouldBeClearedIfItsParentReLayout()
    {
        double viewHeight = 200.0;
        var test = new RenderTestBox();
        RenderBox baseline = new RenderBaseline(baseline: 0.0, baselineType: TextBaseline.Alphabetic, child: test);
        var root = new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.TightFor(width: 200.0, height: viewHeight),
            child: baseline);

        Layout(new RenderPositionedBox(child: root));

        var parentData = (BoxParentData?)test.parentData;
        Assert.Equal(-(viewHeight / 2.0), parentData!.offset.Dy);
        Assert.Equal(1, test.Calls);

        // Trigger the root render re-layout.
        viewHeight = 300.0;
        root.AdditionalConstraints = BoxConstraints.TightFor(width: 200.0, height: viewHeight);
        PumpFrame();

        parentData = (BoxParentData?)test.parentData;
        Assert.Equal(-(viewHeight / 2.0), parentData!.offset.Dy);
        Assert.Equal(2, test.Calls);
        // The layout constraints change will clear the cached data.
        RenderObject parent = test.Parent!;
        Assert.False(parent.DebugNeedsLayout);

        // Do not forget notify parent dirty after the cached data be cleared by `layout()`
        test.MarkNeedsLayout();
        Assert.True(parent.DebugNeedsLayout);

        PumpFrame();
        Assert.False(parent.DebugNeedsLayout);
        Assert.Equal(3, test.Calls);
        // Self dirty will clear the cached data.
        parent.MarkNeedsLayout();
        PumpFrame();

        Assert.Equal(3, test.Calls);
    }

    [DebugOnlyFact(DisplayName = "Dry baseline Asserts when a RenderBox cannot compute dry baseline")]
    public void AssertsWhenARenderBoxCannotComputeDryBaseline()
    {
        var test = new RenderCannotComputeDryBaselineTestBox();
        Layout(new RenderBaseline(baseline: 0.0, baselineType: TextBaseline.Alphabetic, child: test));

        BoxConstraints incomingConstraints = test.Constraints;
        Assert.True(incomingConstraints != BoxConstraints.Unbounded);
        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => test.GetDryBaseline(
            BoxConstraints.Unbounded,
            TextBaseline.Alphabetic));
        Assert.Contains("no dry baseline for you", error1.Message);

        // Still throws when there is cache.
        AssertionError error2 = Assert.ThrowsAny<AssertionError>(() => test.GetDryBaseline(
            incomingConstraints,
            TextBaseline.Alphabetic));
        Assert.Contains("no dry baseline for you", error2.Message);
    }

    [DebugOnlyFact(DisplayName =
        "Dry baseline Catches inconsistencies between computeDryBaseline and computeDistanceToActualBaseline")]
    public void CatchesInconsistenciesBetweenComputeDryBaselineAndComputeDistanceToActualBaselin()
    {
        var test = new RenderDryBaselineTestBox();
        Layout(test, phase: EnginePhase.Composite);

        FlutterErrorDetails? error = null;
        test.MarkNeedsLayout();
        test.BaselineOverride = 123.0;
        PumpFrame(
            phase: EnginePhase.Composite,
            onErrors: () => error = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails());

        Assert.Contains(
            "differs from the baseline location computed by computeDryBaseline",
            error?.ExceptionAsString());
    }

    [DebugOnlyFact(DisplayName = "Dry baseline Accessing RenderBox.size in computeDryBaseline is not allowed")]
    public void AccessingRenderBoxSizeInComputeDryBaselineIsNotAllowed()
    {
        var test = new RenderBadDryBaselineTestBox();
        FlutterErrorDetails? error = null;
        Layout(
            test,
            phase: EnginePhase.Composite,
            onErrors: () => error = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails());

        Assert.Contains(
            "RenderBox.size accessed in RenderBadDryBaselineTestBox.computeDryBaseline.",
            error?.ExceptionAsString());
    }

    [DebugOnlyFact(DisplayName =
        "Dry baseline debug baseline checks do not freak out when debugCannotComputeDryLayout is called")]
    public void DebugBaselineChecksDoNotFreakOutWhenDebugCannotComputeDryLayoutIsCalled()
    {
        FlutterErrorDetails? error = null;
        void OnErrors()
        {
            error = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails();
        }

        var test = new RenderCannotComputeDryBaselineTestBox();
        Layout(test, phase: EnginePhase.Composite, onErrors: OnErrors);
        Assert.Null(error);

        test.ShouldAssert = false;
        test.MarkNeedsLayout();
        PumpFrame(phase: EnginePhase.Composite, onErrors: OnErrors);
        Assert.Contains(
            "differs from the baseline location computed by computeDryBaseline",
            error?.ExceptionAsString());
    }

    private class RenderTestBox : RenderBox
    {
        public Size BoxSize { get; set; }

        public int Calls { get; set; } = 0;

        public double Value { get; set; } = 0.0;

        public double Next()
        {
            Value += 1.0;
            return Value;
        }

        protected override double ComputeMinIntrinsicWidth(double height) => Next();

        protected override double ComputeMaxIntrinsicWidth(double height) => Next();

        protected override double ComputeMinIntrinsicHeight(double width) => Next();

        protected override double ComputeMaxIntrinsicHeight(double width) => Next();

        protected override void PerformLayout()
        {
            Size = Constraints.Biggest;
            BoxSize = Size;
        }

        protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                Calls += 1;
            }
            return BoxSize.Height / 2.0;
        }
    }

    private sealed class RenderDryBaselineTestBox : RenderTestBox
    {
        public double? BaselineOverride { get; set; }

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            if (!RenderObject.DebugCheckingIntrinsics)
            {
                Calls += 1;
            }
            return BaselineOverride ?? constraints.Biggest.Height / 2.0;
        }
    }

    private sealed class RenderBadDryBaselineTestBox : RenderTestBox
    {
        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            return Size.Height / 2.0;
        }
    }

    private sealed class RenderCannotComputeDryBaselineTestBox : RenderTestBox
    {
        public bool ShouldAssert { get; set; } = true;

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            if (ShouldAssert)
            {
                Assert.True(DebugCannotComputeDryLayout(reason: "no dry baseline for you"));
            }
            return null;
        }
    }
}
