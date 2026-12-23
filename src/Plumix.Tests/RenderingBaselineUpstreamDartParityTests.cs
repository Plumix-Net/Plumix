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

// Dart parity source: flutter/packages/flutter/test/rendering/baseline_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingBaselineUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderBaseline")]
    public void RenderBaselineTest()
    {
        RenderBaseline parent = null!;
        RenderSizedBox child = null!;
        RenderBox root = new RenderPositionedBox(
            alignment: Alignment.TopLeft,
            child: parent = new RenderBaseline(
                baseline: 0.0,
                baselineType: TextBaseline.Alphabetic,
                child: child = new RenderSizedBox(new Size(100.0, 100.0))));
        var childParentData = (BoxParentData)child.parentData!;

        Layout(root);
        Assert.Equal(0.0, childParentData.offset.Dx);
        Assert.Equal(-100.0, childParentData.offset.Dy);
        Assert.Equal(new Size(100.0, 0.0), parent.Size);

        parent.Baseline = 25.0;
        PumpFrame();
        Assert.Equal(0.0, childParentData.offset.Dx);
        Assert.Equal(-75.0, childParentData.offset.Dy);
        Assert.Equal(new Size(100.0, 25.0), parent.Size);

        parent.Baseline = 90.0;
        PumpFrame();
        Assert.Equal(0.0, childParentData.offset.Dx);
        Assert.Equal(-10.0, childParentData.offset.Dy);
        Assert.Equal(new Size(100.0, 90.0), parent.Size);

        parent.Baseline = 100.0;
        PumpFrame();
        Assert.Equal(0.0, childParentData.offset.Dx);
        Assert.Equal(0.0, childParentData.offset.Dy);
        Assert.Equal(new Size(100.0, 100.0), parent.Size);

        parent.Baseline = 110.0;
        PumpFrame();
        Assert.Equal(0.0, childParentData.offset.Dx);
        Assert.Equal(10.0, childParentData.offset.Dy);
        Assert.Equal(new Size(100.0, 110.0), parent.Size);
    }

    [Fact(DisplayName = "RenderBaseline different baseline types")]
    public void RenderBaselineDifferentBaselineTypes()
    {
        var child = new RenderBaselineTester();
        child.BoxSize = Size.Square(100.0);
        child.AlphabeticBaselineOffset = 50.0;
        child.IdeographicBaselineOffset = 60.0;
        var renderBaseline = new RenderBaseline(baseline: 1.0, baselineType: TextBaseline.Alphabetic, child: child);

        Layout(renderBaseline, phase: EnginePhase.Paint);
        Assert.Equal(1.0, renderBaseline.GetDryBaseline(BoxConstraints.Unbounded, TextBaseline.Alphabetic));
        Assert.Equal(11.0, renderBaseline.GetDryBaseline(BoxConstraints.Unbounded, TextBaseline.Ideographic));

        child.AlphabeticBaselineOffset = null;
        child.IdeographicBaselineOffset = null;
        child.MarkNeedsLayout();
        // Clears baseline cache.
        renderBaseline.MarkNeedsLayout();

        PumpFrame(phase: EnginePhase.Paint);
        Assert.Null(renderBaseline.GetDryBaseline(BoxConstraints.Unbounded, TextBaseline.Alphabetic));
        Assert.Null(renderBaseline.GetDryBaseline(BoxConstraints.Unbounded, TextBaseline.Ideographic));
    }

    [Fact(DisplayName = "RenderFlex and RenderIgnoreBaseline (control test -- with baseline)")]
    public void RenderFlexAndRenderIgnoreBaselineControlTestWithBaseline()
    {
        RenderBox a = null!;
        RenderBox b = null!;
        RenderBox root = new RenderFlex(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            textDirection: TextDirection.Ltr,
            children:
            [
                a = new RenderParagraph(
                    new TextSpan(text: "a", style: new TextStyle(FontSize: 128.0, FontFamily: "FlutterTest")),
                    textDirection: TextDirection.Ltr),
                b = new RenderParagraph(
                    new TextSpan(text: "b", style: new TextStyle(FontSize: 32.0, FontFamily: "FlutterTest")),
                    textDirection: TextDirection.Ltr),
            ]);
        Layout(root);

        Offset aPos = a.LocalToGlobal(Offset.Zero);
        Offset bPos = b.LocalToGlobal(Offset.Zero);
        Assert.Equal(0.0, aPos.Dy);
        Assert.Equal(96.0 - 24.0, bPos.Dy);
    }

    [Fact(DisplayName = "RenderFlex and RenderIgnoreBaseline (with ignored baseline)")]
    public void RenderFlexAndRenderIgnoreBaselineWithIgnoredBaseline()
    {
        RenderBox a = null!;
        RenderBox b = null!;
        RenderBox root = new RenderFlex(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            textDirection: TextDirection.Ltr,
            children:
            [
                new RenderIgnoreBaseline(child: a = new RenderParagraph(
                    new TextSpan(text: "a", style: new TextStyle(FontSize: 128.0, FontFamily: "FlutterTest")),
                    textDirection: TextDirection.Ltr)),
                b = new RenderParagraph(
                    new TextSpan(text: "b", style: new TextStyle(FontSize: 32.0, FontFamily: "FlutterTest")),
                    textDirection: TextDirection.Ltr),
            ]);
        Layout(root);

        Offset aPos = a.LocalToGlobal(Offset.Zero);
        Offset bPos = b.LocalToGlobal(Offset.Zero);
        Assert.Equal(0.0, aPos.Dy);
        Assert.Equal(0.0, bPos.Dy);
    }

    private sealed class RenderBaselineTester : RenderBox
    {
        public Size BoxSize { get; set; } = Size.Zero;

        public double? AlphabeticBaselineOffset { get; set; }

        public double? IdeographicBaselineOffset { get; set; }

        protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
        {
            return baseline switch
            {
                TextBaseline.Alphabetic => AlphabeticBaselineOffset,
                TextBaseline.Ideographic => IdeographicBaselineOffset,
            };
        }

        protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
        {
            return baseline switch
            {
                TextBaseline.Alphabetic => AlphabeticBaselineOffset,
                TextBaseline.Ideographic => IdeographicBaselineOffset,
            };
        }

        protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Constrain(BoxSize);

        protected override void PerformLayout()
        {
            Size = ComputeDryLayout(Constraints);
        }
    }
}
