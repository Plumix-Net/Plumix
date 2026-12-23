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

// Dart parity source: flutter/packages/flutter/test/rendering/paragraph_intrinsics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ParagraphIntrinsicsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "list body and paragraph intrinsics")]
    public void ListBodyAndParagraphIntrinsics()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(style: new TextStyle(Height: 1.0), text: "Hello World"),
            textDirection: TextDirection.Ltr);
        var testBlock = new RenderListBody(children: [paragraph]);

        double textWidth = paragraph.GetMaxIntrinsicWidth(double.PositiveInfinity);
        double oneLineTextHeight = paragraph.GetMinIntrinsicHeight(double.PositiveInfinity);
        double constrainedWidth = textWidth * 0.9;
        double wrappedTextWidth = paragraph.GetMinIntrinsicWidth(double.PositiveInfinity);
        double twoLinesTextHeight = paragraph.GetMinIntrinsicHeight(constrainedWidth);
        double manyLinesTextHeight = paragraph.GetMinIntrinsicHeight(0.0);

        // paragraph
        Assert.True(wrappedTextWidth > 0.0);
        Assert.True(wrappedTextWidth < textWidth);
        Assert.True(oneLineTextHeight < twoLinesTextHeight);
        Assert.True(twoLinesTextHeight < oneLineTextHeight * 3.0);
        Assert.True(manyLinesTextHeight > twoLinesTextHeight);
        Assert.Equal(oneLineTextHeight, paragraph.GetMaxIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(twoLinesTextHeight, paragraph.GetMaxIntrinsicHeight(constrainedWidth));
        Assert.Equal(manyLinesTextHeight, paragraph.GetMaxIntrinsicHeight(0.0));

        // vertical block (same expectations)
        Assert.Equal(wrappedTextWidth, testBlock.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(textWidth, testBlock.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(oneLineTextHeight, testBlock.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMinIntrinsicHeight(constrainedWidth));
        Assert.Equal(oneLineTextHeight, testBlock.GetMaxIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMaxIntrinsicHeight(constrainedWidth));
        Assert.Equal(wrappedTextWidth, testBlock.GetMinIntrinsicWidth(0.0));
        Assert.Equal(textWidth, testBlock.GetMaxIntrinsicWidth(0.0));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMinIntrinsicHeight(wrappedTextWidth));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMaxIntrinsicHeight(wrappedTextWidth));
        Assert.Equal(manyLinesTextHeight, testBlock.GetMinIntrinsicHeight(0.0));
        Assert.Equal(manyLinesTextHeight, testBlock.GetMaxIntrinsicHeight(0.0));

        // horizontal block (same expectations again)
        testBlock.AxisDirection = AxisDirection.Right;
        Assert.Equal(wrappedTextWidth, testBlock.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(textWidth, testBlock.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(oneLineTextHeight, testBlock.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMinIntrinsicHeight(constrainedWidth));
        Assert.Equal(oneLineTextHeight, testBlock.GetMaxIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMaxIntrinsicHeight(constrainedWidth));
        Assert.Equal(wrappedTextWidth, testBlock.GetMinIntrinsicWidth(0.0));
        Assert.Equal(textWidth, testBlock.GetMaxIntrinsicWidth(0.0));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMinIntrinsicHeight(wrappedTextWidth));
        Assert.Equal(twoLinesTextHeight, testBlock.GetMaxIntrinsicHeight(wrappedTextWidth));
        Assert.Equal(manyLinesTextHeight, testBlock.GetMinIntrinsicHeight(0.0));
        Assert.Equal(manyLinesTextHeight, testBlock.GetMaxIntrinsicHeight(0.0));
    }

    [Fact(DisplayName = "textScaler affects intrinsics")]
    public void TextScalerAffectsIntrinsics()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(style: new TextStyle(FontSize: 10.0), text: "Hello World"),
            textDirection: TextDirection.Ltr);

        Assert.Equal(110.0, paragraph.GetMaxIntrinsicWidth(double.PositiveInfinity));

        paragraph.TextScaler = TextScaler.Linear(2.0);
        Assert.Equal(220.0, paragraph.GetMaxIntrinsicWidth(double.PositiveInfinity));
    }

    [Fact(DisplayName = "maxLines affects intrinsics")]
    public void MaxLinesAffectsIntrinsics()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(
                style: new TextStyle(FontSize: 10.0),
                text: string.Join("\n", Enumerable.Repeat("A", 5).ToList())),
            textDirection: TextDirection.Ltr);

        Assert.Equal(50.0, paragraph.GetMaxIntrinsicHeight(double.PositiveInfinity));

        paragraph.MaxLines = 1;
        Assert.Equal(10.0, paragraph.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    [Fact(DisplayName = "strutStyle affects intrinsics")]
    public void StrutStyleAffectsIntrinsics()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(style: new TextStyle(FontSize: 10.0), text: "Hello World"),
            textDirection: TextDirection.Ltr);

        Assert.Equal(10.0, paragraph.GetMaxIntrinsicHeight(double.PositiveInfinity));

        paragraph.StrutStyle = new StrutStyle(FontSize: 100.0, ForceStrutHeight: true);
        Assert.Equal(100.0, paragraph.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }
}
