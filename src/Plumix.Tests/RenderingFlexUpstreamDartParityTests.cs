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

// Dart parity source: flutter/packages/flutter/test/rendering/flex_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingFlexUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Inconsequential overflow is ignored")]
    public void InconsequentialOverflowIsIgnored()
    {
        // These values are meant to simulate slight rounding errors in addition
        // or subtraction in the layout code for Flex.
        const double slightlyLarger = 438.8571428571429;
        const double slightlySmaller = 438.85714285714283;
        List<object> exceptions = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => exceptions.Add(details.Exception);
        var square = BoxConstraints.TightFor(width: slightlyLarger, height: 100.0);
        var box1 = new RenderConstrainedBox(additionalConstraints: square);
        var flex = new RenderFlex(textDirection: TextDirection.Ltr, mainAxisSize: MainAxisSize.Min);
        var parent = new RenderConstrainedOverflowBox(
            minWidth: 0.0,
            maxWidth: slightlySmaller,
            minHeight: 0.0,
            maxHeight: 400.0,
            child: flex);
        flex.Add(box1);
        Layout(parent);
        Assert.Equal(new Size(slightlySmaller, 100.0), flex.Size);
        PumpFrame(phase: EnginePhase.Paint);

        Assert.Empty(exceptions);
        FlutterError.OnError = oldHandler;
    }

    [Fact(DisplayName = "MainAxisSize.min inside tightly constrained")]
    public void MainAxisSizeMinInsideTightlyConstrained()
    {
        var square = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        var box1 = new RenderConstrainedBox(additionalConstraints: square);
        var box2 = new RenderConstrainedBox(additionalConstraints: square);
        var box3 = new RenderConstrainedBox(additionalConstraints: square);
        var flex = new RenderFlex(textDirection: TextDirection.Rtl, mainAxisSize: MainAxisSize.Min);
        flex.AddAll([box1, box2, box3]);
        Layout(flex);
        Assert.True(flex.Constraints.HasTightWidth);
        Assert.Equal(new Offset(700.0, 250.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 250.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);
    }

    [Fact(DisplayName = "Flex RTL")]
    public void FlexRTL()
    {
        var square = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        var box1 = new RenderConstrainedBox(additionalConstraints: square);
        var box2 = new RenderConstrainedBox(additionalConstraints: square);
        var box3 = new RenderConstrainedBox(additionalConstraints: square);
        var flex = new RenderFlex(textDirection: TextDirection.Ltr, children: [box1, box2, box3]);
        Layout(flex);
        Assert.Equal(new Offset(0.0, 250.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(100.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(200.0, 250.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.MainAxisAlignment = MainAxisAlignment.End;
        PumpFrame();
        Assert.Equal(new Offset(500.0, 250.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 250.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.TextDirection = TextDirection.Rtl;
        PumpFrame();
        Assert.Equal(new Offset(200.0, 250.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(100.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.MainAxisAlignment = MainAxisAlignment.Start;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 250.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 250.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.Start;
        // vertical direction is down
        PumpFrame();
        Assert.Equal(new Offset(700.0, 0.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 0.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.End;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 500.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 500.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.VerticalDirection = VerticalDirection.Up;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 0.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 0.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.Start;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 500.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(500.0, 500.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.Direction = Axis.Vertical;
        // and main=start, cross=start, up, rtl
        PumpFrame();
        Assert.Equal(new Offset(700.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.End;
        PumpFrame();
        Assert.Equal(new Offset(0.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.Stretch;
        PumpFrame();
        Assert.Equal(new Offset(0.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(800.0, 100.0), box1.Size);
        Assert.Equal(new Size(800.0, 100.0), box2.Size);
        Assert.Equal(new Size(800.0, 100.0), box3.Size);

        flex.TextDirection = TextDirection.Ltr;
        PumpFrame();
        Assert.Equal(new Offset(0.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(800.0, 100.0), box1.Size);
        Assert.Equal(new Size(800.0, 100.0), box2.Size);
        Assert.Equal(new Size(800.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.Start;
        PumpFrame();
        Assert.Equal(new Offset(0.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.CrossAxisAlignment = CrossAxisAlignment.End;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 500.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 300.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.VerticalDirection = VerticalDirection.Down;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 0.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 100.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 200.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);

        flex.MainAxisAlignment = MainAxisAlignment.End;
        PumpFrame();
        Assert.Equal(new Offset(700.0, 300.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 400.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(700.0, 500.0), box3.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 100.0), box1.Size);
        Assert.Equal(new Size(100.0, 100.0), box2.Size);
        Assert.Equal(new Size(100.0, 100.0), box3.Size);
    }

    [Fact(DisplayName = "Intrinsics baseline aligned children cross intrinsic size")]
    public void BaselineAlignedChildrenCrossIntrinsicSize()
    {
        // box1 has its baseline placed at the top of the box.
        var box1 = new RenderFlowBaselineTestBox();
        box1.BaselinePlacer = (height => 0.0);
        box1.GridCount = 10;

        // box2 has its baseline placed at the bottom of the box.
        var box2 = new RenderFlowBaselineTestBox();
        box2.BaselinePlacer = (height => height);
        box2.GridCount = 10;

        var flex = new RenderFlex(
            textDirection: TextDirection.Ltr,
            textBaseline: TextBaseline.Alphabetic,
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            children: [box1, box2]);
        var box1ParentData = (FlexParentData)box1.parentData!;
        box1ParentData.flex = 2;
        box1ParentData.fit = FlexFit.Tight;
        var box2ParentData = (FlexParentData)box2.parentData!;
        box2ParentData.flex = 1;
        box2ParentData.fit = FlexFit.Loose;

        // box 1 one line, box 2 two lines.
        Assert.Equal(30.0, flex.GetMaxIntrinsicHeight(200.0));
        Assert.Equal(30.0, flex.GetMinIntrinsicHeight(200.0));

        // box 1 one line, box 2 one line.
        Assert.Equal(20.0, flex.GetMaxIntrinsicHeight(300.0));
        Assert.Equal(20.0, flex.GetMinIntrinsicHeight(300.0));
    }

    [Fact(DisplayName = "Intrinsics children with no baselines do not affect the baseline location")]
    public void ChildrenWithNoBaselinesDoNotAffectTheBaselineLocation()
    {
        // box1 has its baseline placed at the bottom of the box.
        var box1 = new RenderFlowBaselineTestBox();
        box1.BaselinePlacer = (height => height);
        box1.GridCount = 10;

        // box2 has its baseline placed at the bottom of the box.
        var box2 = new RenderFlowBaselineTestBox();
        box2.BaselinePlacer = (height => null);
        box2.GridCount = 10;

        var flex = new RenderFlex(
            textDirection: TextDirection.Ltr,
            textBaseline: TextBaseline.Alphabetic,
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            children: [box1, box2]);
        var box1ParentData = (FlexParentData)box1.parentData!;
        box1ParentData.flex = 2;
        box1ParentData.fit = FlexFit.Tight;
        var box2ParentData = (FlexParentData)box2.parentData!;
        box2ParentData.flex = 1;
        box2ParentData.fit = FlexFit.Loose;

        var size = new Size(200.0, 100.0);
        // box 1 one line, box 2 two lines.
        Assert.Equal(new Size(200.0, 20.0), flex.GetDryLayout(BoxConstraints.Loose(size)));
        Assert.Equal(10.0, flex.GetDryBaseline(BoxConstraints.Loose(size), TextBaseline.Alphabetic));
        size = new Size(300.0, 100.0);
        // box 1 one line, box 2 one.
        Assert.Equal(new Size(300.0, 10.0), flex.GetDryLayout(BoxConstraints.Loose(size)));
        Assert.Equal(10.0, flex.GetDryBaseline(BoxConstraints.Loose(size), TextBaseline.Alphabetic));
    }

    [DebugOnlyFact(DisplayName = "Can call methods that check overflow even if overflow value is not set")]
    public void CanCallMethodsThatCheckOverflowEvenIfOverflowValueIsNotSet()
    {
        List<object> exceptions = [];
        var flex = new RenderFlex(children: []);
        // This forces a check for _hasOverflow
        Assert.DoesNotContain("OVERFLOWING", flex.ToStringShort());
        Layout(
            flex,
            phase: EnginePhase.Paint,
            onErrors: () => exceptions.AddRange(TestRenderingFlutterBinding.Instance.TakeAllFlutterExceptions()));
        // We expect the RenderFlex to throw during performLayout() for not having
        // a text direction, thus leaving it with a null overflow value. It'll then
        // try to paint(), which also checks _hasOverflow, and it should be able to
        // do so without an ancillary error.
        Assert.Equal(1, exceptions.Count);
        // ignore: avoid_dynamic_calls
        Assert.DoesNotContain("Null check operator", exceptions[0].ToString());
    }

    private sealed class RenderFlowBaselineTestBox : RenderBox
    {
        public static Size GridSize { get; set; } = new Size(10.0, 10.0);

        public int GridCount { get; set; } = 0;

        public Func<double, double?> BaselinePlacer { get; set; } = height => null;

        public int LineGridCount(double width)
        {
            int gridsPerLine = width >= GridCount * GridSize.Width ? GridCount : (int)(width / GridSize.Width);
            return Math.Max(1, gridsPerLine);
        }

        public int LineCount(double width) => (int)Math.Ceiling(((double)GridCount / LineGridCount(width)));

        protected override double ComputeMinIntrinsicWidth(double height) => GridSize.Width;

        protected override double ComputeMaxIntrinsicWidth(double height) => GridSize.Width * GridCount;

        protected override double ComputeMinIntrinsicHeight(double width) => GridSize.Height * LineCount(width);

        protected override double ComputeMaxIntrinsicHeight(double width) => ComputeMinIntrinsicHeight(width);

        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Constrain(new Size(
                GridSize.Width * LineGridCount(constraints.MaxWidth),
                GridSize.Height * LineCount(constraints.MaxWidth)));
        }

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline) =>
            BaselinePlacer(
            GetDryLayout(constraints).Height);

        protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) => BaselinePlacer(
            Size.Height);

        protected override void PerformLayout()
        {
            Size = ComputeDryLayout(Constraints);
        }
    }
}
