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

// Dart parity source: flutter/packages/flutter/test/rendering/wrap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingWrapUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Compute intrinsic height test")]
    public void ComputeIntrinsicHeightTest()
    {
        List<RenderBox> children =
        [
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
        ];

        var renderWrap = new RenderWrap();

        children.ForEach(renderWrap.Add);

        renderWrap.Spacing = 5.0;
        renderWrap.RunSpacing = 5.0;
        renderWrap.Direction = Axis.Horizontal;

        Assert.Equal(165.0, renderWrap.GetMaxIntrinsicHeight(245.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicHeight(250.0));
        Assert.Equal(250.0, renderWrap.GetMaxIntrinsicHeight(80.0));
        Assert.Equal(250.0, renderWrap.GetMaxIntrinsicHeight(79.0));
        Assert.Equal(165.0, renderWrap.GetMinIntrinsicHeight(245.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicHeight(250.0));
        Assert.Equal(250.0, renderWrap.GetMinIntrinsicHeight(80.0));
        Assert.Equal(250.0, renderWrap.GetMinIntrinsicHeight(79.0));
    }

    [Fact(DisplayName = "Compute intrinsic height test for width-in-height-out children")]
    public void ComputeIntrinsicHeightTestForWidthInHeightOutChildren()
    {
        const double lineHeight = 15.0;
        var renderWrap = new RenderWrap();
        renderWrap.Add(new RenderParagraph(
            new TextSpan(
                text: "A very very very very very very very very long text",
                style: new TextStyle(FontSize: lineHeight)),
            textDirection: TextDirection.Ltr));

        renderWrap.Spacing = 0.0;
        renderWrap.RunSpacing = 0.0;
        renderWrap.Direction = Axis.Horizontal;

        Assert.Equal(lineHeight, renderWrap.GetMaxIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(2.0 * lineHeight, renderWrap.GetMaxIntrinsicHeight(600.0));
        Assert.Equal(3.0 * lineHeight, renderWrap.GetMaxIntrinsicHeight(300.0));
    }

    [Fact(DisplayName = "Compute intrinsic width test for height-in-width-out children")]
    public void ComputeIntrinsicWidthTestForHeightInWidthOutChildren()
    {
        const double lineHeight = 15.0;
        var renderWrap = new RenderWrap();
        renderWrap.Add(new RenderRotatedBox(
            quarterTurns: 1,
            child: new RenderParagraph(
                new TextSpan(
                    text: "A very very very very very very very very long text",
                    style: new TextStyle(FontSize: lineHeight)),
                textDirection: TextDirection.Ltr)));

        renderWrap.Spacing = 0.0;
        renderWrap.RunSpacing = 0.0;
        renderWrap.Direction = Axis.Vertical;

        Assert.Equal(lineHeight, renderWrap.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(2.0 * lineHeight, renderWrap.GetMaxIntrinsicWidth(600.0));
        Assert.Equal(3.0 * lineHeight, renderWrap.GetMaxIntrinsicWidth(300.0));
    }

    [Fact(DisplayName = "Compute intrinsic width test")]
    public void ComputeIntrinsicWidthTest()
    {
        List<RenderBox> children =
        [
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
            new RenderConstrainedBox(additionalConstraints: new BoxConstraints(MinWidth: 80.0, MinHeight: 80.0)),
        ];

        var renderWrap = new RenderWrap();

        children.ForEach(renderWrap.Add);

        renderWrap.Spacing = 5.0;
        renderWrap.RunSpacing = 5.0;
        renderWrap.Direction = Axis.Vertical;

        Assert.Equal(165.0, renderWrap.GetMaxIntrinsicWidth(245.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicWidth(250.0));
        Assert.Equal(250.0, renderWrap.GetMaxIntrinsicWidth(80.0));
        Assert.Equal(250.0, renderWrap.GetMaxIntrinsicWidth(79.0));
        Assert.Equal(165.0, renderWrap.GetMinIntrinsicWidth(245.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicWidth(250.0));
        Assert.Equal(250.0, renderWrap.GetMinIntrinsicWidth(80.0));
        Assert.Equal(250.0, renderWrap.GetMinIntrinsicWidth(79.0));
    }

    [Fact(DisplayName = "Compute intrinsic height for only one run")]
    public void ComputeIntrinsicHeightForOnlyOneRun()
    {
        RenderBox child = new RenderConstrainedBox(additionalConstraints: new BoxConstraints(
            MinWidth: 80.0,
            MinHeight: 80.0));

        var renderWrap = new RenderWrap();
        renderWrap.Add(child);

        renderWrap.Spacing = 5.0;
        renderWrap.RunSpacing = 5.0;
        renderWrap.Direction = Axis.Horizontal;

        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicHeight(100.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicHeight(79.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicHeight(80.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicHeight(100.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicHeight(79.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicHeight(80.0));
    }

    [Fact(DisplayName = "Compute intrinsic width for only one run")]
    public void ComputeIntrinsicWidthForOnlyOneRun()
    {
        RenderBox child = new RenderConstrainedBox(additionalConstraints: new BoxConstraints(
            MinWidth: 80.0,
            MinHeight: 80.0));

        var renderWrap = new RenderWrap();
        renderWrap.Add(child);

        renderWrap.Spacing = 5.0;
        renderWrap.RunSpacing = 5.0;
        renderWrap.Direction = Axis.Vertical;

        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicWidth(100.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicWidth(79.0));
        Assert.Equal(80.0, renderWrap.GetMaxIntrinsicWidth(80.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicWidth(100.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicWidth(79.0));
        Assert.Equal(80.0, renderWrap.GetMinIntrinsicWidth(80.0));
    }
}
