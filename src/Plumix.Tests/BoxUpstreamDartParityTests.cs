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

// Dart parity source: flutter/packages/flutter/test/rendering/box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "UnconstrainedBox expands to fit children")]
    public void UnconstrainedBoxExpandsToFitChildren()
    {
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.WidthUnconstrained,
            textDirection: TextDirection.Ltr,
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
                width: 200.0,
                height: 200.0)),
            alignment: Alignment.Center);
        Layout(
            unconstrained,
            constraints: new BoxConstraints(MinWidth: 200.0, MaxWidth: 200.0, MinHeight: 200.0, MaxHeight: 200.0));
        // Check that we can update the constrained axis to null.
        unconstrained.ConstraintsTransform = ConstraintsTransformBox.Unconstrained;
        BindingBase.ReassembleApplication();

        Assert.Equal(200.0, unconstrained.Size.Width);
        Assert.Equal(200.0, unconstrained.Size.Height);
    }

    [Fact(DisplayName = "UnconstrainedBox handles vertical overflow")]
    public void UnconstrainedBoxHandlesVerticalOverflow()
    {
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.Unconstrained,
            textDirection: TextDirection.Ltr,
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(height: 200.0)),
            alignment: Alignment.Center);
        var viewport = new BoxConstraints(MaxHeight: 100.0, MaxWidth: 100.0);
        Layout(unconstrained, constraints: viewport);
        Assert.Equal(200.0, unconstrained.GetMinIntrinsicHeight(100.0));
        Assert.Equal(200.0, unconstrained.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(0.0, unconstrained.GetMinIntrinsicWidth(100.0));
        Assert.Equal(0.0, unconstrained.GetMaxIntrinsicWidth(100.0));
    }

    [Fact(DisplayName = "UnconstrainedBox handles horizontal overflow")]
    public void UnconstrainedBoxHandlesHorizontalOverflow()
    {
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.Unconstrained,
            textDirection: TextDirection.Ltr,
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(width: 200.0)),
            alignment: Alignment.Center);
        var viewport = new BoxConstraints(MaxHeight: 100.0, MaxWidth: 100.0);
        Layout(unconstrained, constraints: viewport);
        Assert.Equal(0.0, unconstrained.GetMinIntrinsicHeight(100.0));
        Assert.Equal(0.0, unconstrained.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(200.0, unconstrained.GetMinIntrinsicWidth(100.0));
        Assert.Equal(200.0, unconstrained.GetMaxIntrinsicWidth(100.0));
    }

    private FlutterErrorDetails? _firstErrorDetails;

    private void ExhaustErrors()
    {
        FlutterErrorDetails? next = null;
        do
        {
            next = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails();
            _firstErrorDetails ??= next;
        }
        while (next != null);
    }

    private void ConstraintsTransformBoxTearDown()
    {
        _firstErrorDetails = null;
        RenderObject.DebugCheckingIntrinsics = false;
    }

    [DebugOnlyFact(DisplayName = "ConstraintsTransformBox throws if the resulting constraints are not normalized")]
    public void ThrowsIfTheResultingConstraintsAreNotNormalized()
    {
        try
        {
            var child = new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(height: 0.0));
            var box = new RenderConstraintsTransformBox(
                alignment: Alignment.Center,
                textDirection: TextDirection.Ltr,
                constraintsTransform: constraints => new BoxConstraints(MaxHeight: -1.0, MinHeight: 200.0),
                child: child);

            Layout(box, constraints: BoxConstraints.Unbounded, onErrors: ExhaustErrors);

            Assert.Contains("is not normalized", _firstErrorDetails?.ToString());
        }
        finally
        {
            ConstraintsTransformBoxTearDown();
        }
    }

    [DebugOnlyFact(DisplayName =
        "ConstraintsTransformBox overflow is reported when insufficient size is given and clipBehavior is Clip.none")]
    public void OverflowIsReportedWhenInsufficientSizeIsGivenAndClipBehaviorIsClipNone()
    {
        try
        {
            bool hadErrors = false;
            void ExpectOverflowedErrors()
            {
                AbsorbOverflowedErrors();
                hadErrors = true;
            }

            var context = new TestClipPaintingContext();
            foreach (var clip in (Clip?[])[null, .. Enum.GetValues<Clip>()])
            {
                RenderConstraintsTransformBox box = null!;
                switch (clip)
                {
                    case Clip.None:
                    case Clip.HardEdge:
                    case Clip.AntiAlias:
                    case Clip.AntiAliasWithSaveLayer:
                    {
                        box = new RenderConstraintsTransformBox(
                            alignment: Alignment.Center,
                            textDirection: TextDirection.Ltr,
                            constraintsTransform: constraints => constraints.CopyWith(
                                maxWidth: double.PositiveInfinity),
                            clipBehavior: clip.Value,
                            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
                                width: double.MaxValue,
                                height: double.MaxValue)));
                        break;
                    }
                    case null:
                    {
                        box = new RenderConstraintsTransformBox(
                            alignment: Alignment.Center,
                            textDirection: TextDirection.Ltr,
                            constraintsTransform: constraints => constraints.CopyWith(
                                maxWidth: double.PositiveInfinity),
                            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
                                width: double.MaxValue,
                                height: double.MaxValue)));
                        break;
                    }
                }
                Layout(
                    box,
                    constraints: BoxConstraints.Unbounded,
                    phase: EnginePhase.Composite,
                    onErrors: ExpectOverflowedErrors);
                context.PaintChild(box, Offset.Zero);
                // By default, clipBehavior should be Clip.none
                Assert.Equal(clip ?? Clip.None, context.ClipBehavior);
                switch (clip)
                {
                    case null:
                    case Clip.None:
                    {
                        Assert.True(hadErrors, $"Should have had overflow errors for {clip}");
                        break;
                    }
                    case Clip.HardEdge:
                    case Clip.AntiAlias:
                    case Clip.AntiAliasWithSaveLayer:
                    {
                        Assert.False(hadErrors, $"Should not have had overflow errors for {clip}");
                        break;
                    }
                }
                hadErrors = false;
            }
        }
        finally
        {
            ConstraintsTransformBoxTearDown();
        }
    }

    [Fact(DisplayName = "ConstraintsTransformBox handles flow layout")]
    public void HandlesFlowLayout()
    {
        try
        {
            var child = new RenderParagraph(
                new TextSpan(text: string.Concat(Enumerable.Repeat("a", 100))),
                textDirection: TextDirection.Ltr);
            var box = new RenderConstraintsTransformBox(
                alignment: Alignment.Center,
                textDirection: TextDirection.Ltr,
                constraintsTransform: constraints => constraints.CopyWith(maxWidth: double.PositiveInfinity),
                child: child);

            // With a width of 30, the RenderParagraph would have wrapped, but the
            // RenderConstraintsTransformBox allows the paragraph to expand regardless
            // of the width constraint:
            // unconstrainedHeight * numberOfLines = constrainedHeight.
            double constrainedHeight = child.GetMinIntrinsicHeight(30.0);
            double unconstrainedHeight = box.GetMinIntrinsicHeight(30.0);

            // At least 2 lines.
            Assert.True(constrainedHeight >= 2.0 * unconstrainedHeight);
        }
        finally
        {
            ConstraintsTransformBoxTearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "UnconstrainedBox.toStringDeep returns useful information")]
    public void UnconstrainedBoxToStringDeepReturnsUsefulInformation()
    {
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.Unconstrained,
            textDirection: TextDirection.Ltr,
            alignment: Alignment.Center);
        Assert.Equal(Alignment.Center, unconstrained.Alignment);
        Assert.Equal(TextDirection.Ltr, unconstrained.TextDirection);
        Assert.Equal(
            "RenderConstraintsTransformBox#00000 NEEDS-LAYOUT NEEDS-PAINT DETACHED\n"
                + "   parentData: MISSING\n"
                + "   constraints: MISSING\n"
                + "   size: MISSING\n"
                + "   alignment: Alignment.center\n"
                + "   textDirection: ltr\n",
            FrameworkDartTester.IgnoringHashCodes(unconstrained.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [Fact(DisplayName = "UnconstrainedBox honors constrainedAxis=Axis.horizontal")]
    public void UnconstrainedBoxHonorsConstrainedAxisAxisHorizontal()
    {
        var flexible = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Expand(height: 200.0));
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.HeightUnconstrained,
            textDirection: TextDirection.Ltr,
            child: new RenderFlex(textDirection: TextDirection.Ltr, children: [flexible]),
            alignment: Alignment.Center);
        var flexParentData = (FlexParentData)flexible.parentData!;
        flexParentData.flex = 1;
        flexParentData.fit = FlexFit.Tight;

        var viewport = new BoxConstraints(MaxWidth: 100.0);
        Layout(unconstrained, constraints: viewport);

        Assert.Equal(100.0, unconstrained.Size.Width);
        Assert.Equal(200.0, unconstrained.Size.Height);
    }

    [Fact(DisplayName = "UnconstrainedBox honors constrainedAxis=Axis.vertical")]
    public void UnconstrainedBoxHonorsConstrainedAxisAxisVertical()
    {
        var flexible = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Expand(width: 200.0));
        var unconstrained = new RenderConstraintsTransformBox(
            constraintsTransform: ConstraintsTransformBox.WidthUnconstrained,
            textDirection: TextDirection.Ltr,
            child: new RenderFlex(direction: Axis.Vertical, textDirection: TextDirection.Ltr, children: [flexible]),
            alignment: Alignment.Center);
        var flexParentData = (FlexParentData)flexible.parentData!;
        flexParentData.flex = 1;
        flexParentData.fit = FlexFit.Tight;

        var viewport = new BoxConstraints(MaxHeight: 100.0);
        Layout(unconstrained, constraints: viewport);

        Assert.Equal(200.0, unconstrained.Size.Width);
        Assert.Equal(100.0, unconstrained.Size.Height);
    }

    [Fact(DisplayName = "BaselineOffset +")]
    public void BaselineOffsetPlus()
    {
        Assert.Equal(BaselineOffset.NoBaseline, BaselineOffset.NoBaseline + 2.0);
        Assert.Equal(new BaselineOffset(3.0), new BaselineOffset(1.0) + 2.0);
    }
}
