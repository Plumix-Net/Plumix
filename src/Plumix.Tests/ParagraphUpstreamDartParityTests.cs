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

// Dart parity source: flutter/packages/flutter/test/rendering/paragraph_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ParagraphUpstreamDartParityTests : UpstreamDartTestBase
{
    private const string KText = "I polished up that handle so carefullee\n"
        + "That now I am the Ruler of the Queen's Navee!";

    [Fact(DisplayName = "RenderParagraph devicePixelRatio control test")]
    public void RenderParagraphDevicePixelRatioControlTest()
    {
        var paragraph = new RenderParagraph(new TextSpan(text: "Hello"), textDirection: TextDirection.Ltr);
        Layout(paragraph);
        PumpFrame(phase: EnginePhase.Paint);

        Assert.False(paragraph.DebugNeedsLayout);
        Assert.False(paragraph.DebugNeedsPaint);
        Assert.Equal(1.0, paragraph.DevicePixelRatio);

        paragraph.DevicePixelRatio = 2.0;
        Assert.Equal(2.0, paragraph.DevicePixelRatio);
        Assert.False(paragraph.DebugNeedsLayout);
        // On the web, changing devicePixelRatio triggers a repaint.
        Assert.Equal(false, paragraph.DebugNeedsPaint);
    }

    [Fact(DisplayName = "RenderParagraph devicePixelRatio constructor test")]
    public void RenderParagraphDevicePixelRatioConstructorTest()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(text: "Hello"),
            textDirection: TextDirection.Ltr,
            devicePixelRatio: 2.0);
        Assert.Equal(2.0, paragraph.DevicePixelRatio);
    }

    [DebugOnlyFact(DisplayName = "RenderParagraph.debugFillProperties")]
    public void RenderParagraphDebugFillProperties()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(text: "Hello"),
            textDirection: TextDirection.Ltr,
            devicePixelRatio: 2.5);
        var builder = new DiagnosticPropertiesBuilder();
        paragraph.DebugFillProperties(builder);

        List<DiagnosticsNode> nodes = builder.Properties;
        Assert.True(nodes.Any(node => node.Name == "devicePixelRatio" && Equals(node.Value, 2.5)));
    }

    private static RenderParagraph CreateRenderParagraph(
        int? maxLines = null,
        TextOverflow overflow = TextOverflow.Clip)
    {
        return new RenderParagraph(
            new TextSpan(text: "Here is a long text, maybe exceed maxlines", style: new TextStyle(FontSize: 10.0)),
            textDirection: TextDirection.Ltr,
            overflow: overflow,
            maxLines: maxLines);
    }

    [Fact(DisplayName = "didExceedMaxLines none limited")]
    public void NoneLimited()
    {
        RenderParagraph paragraph = CreateRenderParagraph();
        Layout(paragraph, constraints: new BoxConstraints(MaxWidth: 100.0));
        Assert.False(paragraph.DidExceedMaxLines);
    }

    [Fact(DisplayName = "didExceedMaxLines limited by ellipsis")]
    public void LimitedByEllipsis()
    {
        RenderParagraph paragraph = CreateRenderParagraph(overflow: TextOverflow.Ellipsis);
        Layout(paragraph, constraints: new BoxConstraints(MaxWidth: 100.0));
        Assert.True(paragraph.DidExceedMaxLines);
    }

    [DebugOnlyFact(DisplayName = "toStringDeep")]
    public void ToStringDeep()
    {
        var paragraph = new RenderParagraph(
            new TextSpan(text: KText),
            textDirection: TextDirection.Ltr,
            locale: "ja-JP");
        Assert.Equal(
            "RenderParagraph#00000 NEEDS-LAYOUT NEEDS-PAINT DETACHED\n"
                + " │ parentData: MISSING\n"
                + " │ constraints: MISSING\n"
                + " │ size: MISSING\n"
                + " │ textAlign: start\n"
                + " │ textDirection: ltr\n"
                + " │ softWrap: wrapping at box width\n"
                + " │ overflow: clip\n"
                + " │ locale: ja-JP\n"
                + " │ maxLines: unlimited\n"
                + " ╘═╦══ text ═══\n"
                + "   ║ TextSpan:\n"
                + "   ║   \"I polished up that handle so carefullee\n"
                + "   ║   That now I am the Ruler of the Queen's Navee!\"\n"
                + "   ╚═══════════\n",
            FrameworkDartTester.IgnoringHashCodes(paragraph.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [Fact(DisplayName = "Does not include the semantics node of truncated rendering children")]
    public void DoesNotIncludeTheSemanticsNodeOfTruncatedRenderingChildren()
    {
        // Regression test for https://github.com/flutter/flutter/issues/88180
        const double screenWidth = 100.0;
        const string sentence = "truncated";
        List<RenderBox> renderBoxes =
        [
            new RenderParagraph(new TextSpan(text: sentence), textDirection: TextDirection.Ltr),
        ];
        var paragraph = new RenderParagraph(
            new TextSpan(text: "a long line to be truncated.", children: [new WidgetSpan(child: new Text(sentence))]),
            overflow: TextOverflow.Ellipsis,
            children: renderBoxes,
            textDirection: TextDirection.Ltr);
        ApplyParentData(renderBoxes, paragraph.Text);
        Layout(paragraph, constraints: new BoxConstraints(MaxWidth: screenWidth));
        var result = new SemanticsNode();
        var truncatedChild = new SemanticsNode();
        truncatedChild.Tags = [new PlaceholderSpanIndexSemanticsTag(0)];
        InvokeProtected(paragraph, "AssembleSemanticsNode", result, new SemanticsConfiguration(),
            (IReadOnlyList<SemanticsNode>)[truncatedChild]);
        // It should only contain the semantics node of the TextSpan.
        Assert.Equal(1, result.Children.Count);
        result.VisitChildren(node =>
        {
            Assert.True(node != truncatedChild);
            return true;
        });
    }

    [Fact(DisplayName = "assembleSemanticsNode handles text spans that do not yield selection boxes")]
    public void AssembleSemanticsNodeHandlesTextSpansThatDoNotYieldSelectionBoxes()
    {
        RenderParagraph paragraph = new RenderParagraphWithEmptySelectionBoxList(
            new TextSpan(
                text: "",
                children:
                [
                    new TextSpan(text: "A", recognizer: new TapGestureRecognizer() { OnTap = () => { } }),
                    new TextSpan(text: "B", recognizer: new TapGestureRecognizer() { OnTap = () => { } }),
                    new TextSpan(text: "C", recognizer: new TapGestureRecognizer() { OnTap = () => { } }),
                ]),
            textDirection: TextDirection.Rtl,
            emptyListSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 1));
        Layout(paragraph);

        var node = new SemanticsNode();
        InvokeProtected(
            paragraph, "AssembleSemanticsNode", node, new SemanticsConfiguration(), (IReadOnlyList<SemanticsNode>)[]);
        Assert.Equal(2, node.Children.Count);
    }

    [Fact(DisplayName = "assembleSemanticsNode handles empty WidgetSpans that do not yield selection boxes")]
    public void AssembleSemanticsNodeHandlesEmptyWidgetSpansThatDoNotYieldSelectionBoxes()
    {
        var text = new TextSpan(
            text: "",
            children:
            [
                new TextSpan(text: "A", recognizer: new TapGestureRecognizer() { OnTap = () => { } }),
                new WidgetSpan(child: SizedBox.Shrink()),
                new TextSpan(text: "C", recognizer: new TapGestureRecognizer() { OnTap = () => { } }),
            ]);
        List<RenderBox> renderBoxes = [new RenderParagraph(new TextSpan(text: "b"), textDirection: TextDirection.Ltr)];
        RenderParagraph paragraph = new RenderParagraphWithEmptyBoxListForWidgetSpan(
            text,
            children: renderBoxes,
            textDirection: TextDirection.Ltr);
        ApplyParentData(renderBoxes, paragraph.Text);
        Layout(paragraph);

        var node = new SemanticsNode();
        InvokeProtected(
            paragraph, "AssembleSemanticsNode", node, new SemanticsConfiguration(), (IReadOnlyList<SemanticsNode>)[]);
        Assert.Equal(2, node.Children.Count);
    }

    private static void SelectionParagraph(RenderParagraph paragraph, TextPosition start, TextPosition end)
    {
        foreach (ISelectable selectable in ((TestSelectionRegistrar)paragraph.Registrar!).Selectables)
        {
            selectable.DispatchSelectionEvent(SelectionEdgeUpdateEvent.ForStart(
                globalPosition: paragraph.GetOffsetForCaret(start, Rect.Zero) + new Offset(0.0, 5.0)));
            selectable.DispatchSelectionEvent(SelectionEdgeUpdateEvent.ForEnd(
                globalPosition: paragraph.GetOffsetForCaret(end, Rect.Zero) + new Offset(0.0, 5.0)));
        }
    }

    [Fact(DisplayName = "Selection subscribe to SelectionRegistrar")]
    public void SubscribeToSelectionRegistrar()
    {
        var registrar = new TestSelectionRegistrar();
        var paragraph = new RenderParagraph(
            new TextSpan(text: "1234567"),
            textDirection: TextDirection.Ltr,
            registrar: registrar);
        Assert.Equal(1, registrar.Selectables.Count);

        paragraph.Text = new TextSpan(text: "");
        Assert.Equal(0, registrar.Selectables.Count);
    }

    [Fact(DisplayName = "Selection paints selection highlight")]
    public void PaintsSelectionHighlight()
    {
        var registrar = new TestSelectionRegistrar();
        var selectionColor = new Color(0xAF6694e8);
        var paragraph = new RenderParagraph(
            new TextSpan(text: "1234567"),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            selectionColor: selectionColor);
        Layout(paragraph);
        var paintingContext = new MockPaintingContext();
        paragraph.Paint(paintingContext, Offset.Zero);
        Assert.Null(paintingContext.Canvas.DrawnRect);
        Assert.Null(paintingContext.Canvas.DrawnRectPaint);
        SelectionParagraph(paragraph, new TextPosition(Offset: 1), new TextPosition(Offset: 5));

        paintingContext.Canvas.Clear();
        paragraph.Paint(paintingContext, Offset.Zero);
        Assert.Equal(Rect.FromLTWH(14.0, 0.0, 56.0, 14.0), paintingContext.Canvas.DrawnRect);
        Assert.Equal(PaintingStyle.Fill, paintingContext.Canvas.DrawnRectPaint!.Style);
        AssertSameColor(selectionColor, paintingContext.Canvas.DrawnRectPaint!.Color);
        // Selection highlight is painted before text.
        Assert.Equal((Type[])[typeof(Rect), typeof(Paragraph)], paintingContext.Canvas.DrawnItemTypes);

        SelectionParagraph(paragraph, new TextPosition(Offset: 2), new TextPosition(Offset: 4));
        paragraph.Paint(paintingContext, Offset.Zero);
        Assert.Equal(Rect.FromLTWH(28.0, 0.0, 28.0, 14.0), paintingContext.Canvas.DrawnRect);
        Assert.Equal(PaintingStyle.Fill, paintingContext.Canvas.DrawnRectPaint!.Style);
        AssertSameColor(selectionColor, paintingContext.Canvas.DrawnRectPaint!.Color);
    }

    [Fact(DisplayName = "Selection paints selection highlights outside fade layer and handles after text")]
    public void PaintsSelectionHighlightsOutsideFadeLayerAndHandlesAfterText()
    {
        var registrar = new TestSelectionRegistrar();
        var selectionColor = new Color(0xAF6694e8);
        var paragraph = new RenderParagraph(
            new TextSpan(text: "a\n" + "a\n" + "a\n" + "a"),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            selectionColor: selectionColor,
            maxLines: 3,
            overflow: TextOverflow.Fade);
        Layout(paragraph, constraints: new BoxConstraints(MaxWidth: 100.0));
        Assert.True(paragraph.DebugHasOverflowShader);

        foreach (ISelectable selectable in registrar.Selectables)
        {
            selectable.DispatchSelectionEvent(new SelectAllSelectionEvent());
            selectable.PushHandleLayers(new LayerLink(), new LayerLink());
        }

        var paintingContext = new MockPaintingContext();
        paragraph.Paint(paintingContext, Offset.Zero);

        List<string> operations = paintingContext.Operations;
        int saveLayerIndex = operations.IndexOf("saveLayer");
        int paragraphIndex = operations.IndexOf("paragraph");
        int firstPushLayerIndex = operations.IndexOf("pushLayer");

        Assert.True(saveLayerIndex >= 0);
        Assert.True(paragraphIndex > saveLayerIndex);
        Assert.True(firstPushLayerIndex > paragraphIndex);
        Assert.Contains("selectionRect", operations.Take(saveLayerIndex));
        Assert.DoesNotContain("selectionRect", operations.Skip(saveLayerIndex));
        Assert.Equal(2, paintingContext.PushedLayers.OfType<LeaderLayer>().Count());
    }

    [Fact(DisplayName = "Selection paints selection when tap at chinese character")]
    public void PaintsSelectionWhenTapAtChineseCharacter()
    {
        var registrar = new TestSelectionRegistrar();
        var selectionColor = new Color(0xAF6694e8);
        var paragraph = new RenderParagraph(
            new TextSpan(text: "你好"),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            selectionColor: selectionColor);
        Layout(paragraph);
        var paintingContext = new MockPaintingContext();
        paragraph.Paint(paintingContext, Offset.Zero);
        Assert.Null(paintingContext.Canvas.DrawnRect);
        Assert.Null(paintingContext.Canvas.DrawnRectPaint);

        foreach (ISelectable selectable in ((TestSelectionRegistrar)paragraph.Registrar!).Selectables)
        {
            selectable.DispatchSelectionEvent(new SelectWordSelectionEvent(globalPosition: new Offset(7.0, 0.0)));
        }

        paintingContext.Canvas.Clear();
        paragraph.Paint(paintingContext, Offset.Zero);
        Assert.False(paintingContext.Canvas.DrawnRect!.Value.IsEmpty);
        Assert.Equal(PaintingStyle.Fill, paintingContext.Canvas.DrawnRectPaint!.Style);
        AssertSameColor(selectionColor, paintingContext.Canvas.DrawnRectPaint!.Color);
    }

    [Fact(DisplayName = "Selection can handle select all when contains widget span")]
    public void CanHandleSelectAllWhenContainsWidgetSpan()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes =
        [
            new RenderParagraph(new TextSpan(text: "widget"), textDirection: TextDirection.Ltr),
        ];
        var paragraph = new RenderParagraph(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "before the span"),
                    new WidgetSpan(child: new Text("widget")),
                    new TextSpan(text: "after the span"),
                ]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        ApplyParentData(renderBoxes, paragraph.Text);
        Layout(paragraph);
        // The widget span will register to the selection container without going
        // through the render paragraph.
        Assert.Equal(2, registrar.Selectables.Count);
        ISelectable segment1 = registrar.Selectables[0];
        segment1.DispatchSelectionEvent(new SelectAllSelectionEvent());
        SelectionGeometry geometry1 = segment1.Value;
        Assert.True(geometry1.HasContent);
        Assert.Equal(SelectionStatus.Uncollapsed, geometry1.Status);

        ISelectable segment2 = registrar.Selectables[1];
        segment2.DispatchSelectionEvent(new SelectAllSelectionEvent());
        SelectionGeometry geometry2 = segment2.Value;
        Assert.True(geometry2.HasContent);
        Assert.Equal(SelectionStatus.Uncollapsed, geometry2.Status);
    }

    [Fact(DisplayName = "Selection can granularly extend selection - character")]
    public void CanGranularlyExtendSelectionCharacter()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        SelectionParagraph(paragraph, new TextPosition(Offset: 4), new TextPosition(Offset: 5));
        Assert.Equal(1, paragraph.Selections.Count);
        TextSelection selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [a]re you
        Assert.Equal(5, selection.End);

        // Equivalent to sending shift + arrow-right
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: true,
            isEnd: true,
            granularity: TextGranularity.Character));
        selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [ar]e you
        Assert.Equal(6, selection.End);

        // Equivalent to sending shift + arrow-left
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Character));
        selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [a]re you
        Assert.Equal(5, selection.End);
    }

    [Fact(DisplayName = "Selection can granularly extend selection - word")]
    public void CanGranularlyExtendSelectionWord()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        SelectionParagraph(paragraph, new TextPosition(Offset: 4), new TextPosition(Offset: 5));
        Assert.Equal(1, paragraph.Selections.Count);
        TextSelection selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [a]re you
        Assert.Equal(5, selection.End);

        // Equivalent to sending shift + alt + arrow-right.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: true,
            isEnd: true,
            granularity: TextGranularity.Word));
        selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [are] you
        Assert.Equal(7, selection.End);

        // Equivalent to sending shift + alt + arrow-left.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Word));
        Assert.Equal(1, paragraph.Selections.Count);
        // how []are you
        Assert.Equal(TextSelection.Collapsed(offset: 4), paragraph.Selections[0]);

        // Equivalent to sending shift + alt + arrow-left.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Word));
        selection = paragraph.Selections[0];
        Assert.Equal(0, selection.Start);
        // [how ]are you
        Assert.Equal(4, selection.End);
    }

    [Fact(DisplayName = "Selection can granularly extend selection - line")]
    public void CanGranularlyExtendSelectionLine()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        SelectionParagraph(paragraph, new TextPosition(Offset: 4), new TextPosition(Offset: 5));
        Assert.Equal(1, paragraph.Selections.Count);
        TextSelection selection = paragraph.Selections[0];
        Assert.Equal(4, selection.Start);
        // how [a]re you
        Assert.Equal(5, selection.End);

        // Equivalent to sending shift + meta + arrow-right.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: true,
            isEnd: true,
            granularity: TextGranularity.Line));
        selection = paragraph.Selections[0];
        // how [are you]
        Assert.Equal((4, 11), (selection.Start, selection.End));

        // Equivalent to sending shift + meta + arrow-left.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Line));
        selection = paragraph.Selections[0];
        // [how ]are you
        Assert.Equal((0, 4), (selection.Start, selection.End));
    }

    [Fact(DisplayName = "Selection can granularly extend selection - document")]
    public void CanGranularlyExtendSelectionDocument()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        SelectionParagraph(paragraph, new TextPosition(Offset: 14), new TextPosition(Offset: 15));
        Assert.Equal(1, paragraph.Selections.Count);
        TextSelection selection = paragraph.Selections[0];
        // how are you
        // I [a]m fine
        Assert.Equal(14, selection.Start);
        Assert.Equal(15, selection.End);

        // Equivalent to sending shift + meta + arrow-down.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: true,
            isEnd: true,
            granularity: TextGranularity.Document));
        selection = paragraph.Selections[0];
        // how are you
        // I [am fine
        // Thank you]
        Assert.Equal(14, selection.Start);
        Assert.Equal(31, selection.End);

        // Equivalent to sending shift + meta + arrow-up.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Document));
        selection = paragraph.Selections[0];
        // [how are you
        // I ]am fine
        // Thank you
        Assert.Equal(0, selection.Start);
        Assert.Equal(14, selection.End);
    }

    [Fact(DisplayName = "Selection can granularly extend selection when no active selection")]
    public void CanGranularlyExtendSelectionWhenNoActiveSelection()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        Assert.Equal(0, paragraph.Selections.Count);

        // Equivalent to sending shift + alt + right.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: true,
            isEnd: true,
            granularity: TextGranularity.Word));
        TextSelection selection = paragraph.Selections[0];
        // [how] are you
        // I am fine
        // Thank you
        Assert.Equal(0, selection.Start);
        Assert.Equal(3, selection.End);

        // Remove selection
        registrar.Selectables[0].DispatchSelectionEvent(new ClearSelectionEvent());
        Assert.Equal(0, paragraph.Selections.Count);

        // Equivalent to sending shift + alt + left.
        registrar.Selectables[0].DispatchSelectionEvent(new GranularlyExtendSelectionEvent(
            forward: false,
            isEnd: true,
            granularity: TextGranularity.Word));
        selection = paragraph.Selections[0];
        // how are you
        // I am fine
        // Thank [you]
        Assert.Equal(28, selection.Start);
        Assert.Equal(31, selection.End);
    }

    [Fact(DisplayName = "Selection can directionally extend selection")]
    public void CanDirectionallyExtendSelection()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        SelectionParagraph(paragraph, new TextPosition(Offset: 14), new TextPosition(Offset: 15));
        Assert.Equal(1, paragraph.Selections.Count);
        TextSelection selection = paragraph.Selections[0];
        // how are you
        // I [a]m fine
        Assert.Equal(14, selection.Start);
        Assert.Equal(15, selection.End);

        Matrix4 transform = registrar.Selectables[0].GetTransformTo(null);
        double baseline = MatrixUtils.TransformPoint(
            transform,
            registrar.Selectables[0].Value.EndSelectionPoint!.LocalPosition).Dx;

        // Equivalent to sending shift + arrow-down.
        registrar.Selectables[0].DispatchSelectionEvent(new DirectionallyExtendSelectionEvent(
            isEnd: true,
            dx: baseline,
            direction: SelectionExtendDirection.NextLine));
        selection = paragraph.Selections[0];
        // how are you
        // I [am fine
        // Tha]nk you
        Assert.Equal(14, selection.Start);
        Assert.Equal(25, selection.End);

        // Equivalent to sending shift + arrow-up.
        registrar.Selectables[0].DispatchSelectionEvent(new DirectionallyExtendSelectionEvent(
            isEnd: true,
            dx: baseline,
            direction: SelectionExtendDirection.PreviousLine));
        selection = paragraph.Selections[0];
        // how are you
        // I [a]m fine
        // Thank you
        Assert.Equal(14, selection.Start);
        Assert.Equal(15, selection.End);
    }

    [Fact(DisplayName = "Selection can directionally extend selection when no selection")]
    public void CanDirectionallyExtendSelectionWhenNoSelection()
    {
        var registrar = new TestSelectionRegistrar();
        List<RenderBox> renderBoxes = [];
        var paragraph = new RenderParagraph(
            new TextSpan(children: [new TextSpan(text: "how are you\n" + "I am fine\n" + "Thank you")]),
            textDirection: TextDirection.Ltr,
            registrar: registrar,
            children: renderBoxes);
        Layout(paragraph);

        Assert.Equal(1, registrar.Selectables.Count);
        Assert.Equal(0, paragraph.Selections.Count);

        Matrix4 transform = registrar.Selectables[0].GetTransformTo(null);
        double baseline = MatrixUtils.TransformPoint(
            transform,
            new Offset(registrar.Selectables[0].Size.Width / 2.0, 0.0)).Dx;

        // Equivalent to sending shift + arrow-down.
        registrar.Selectables[0].DispatchSelectionEvent(new DirectionallyExtendSelectionEvent(
            isEnd: true,
            dx: baseline,
            direction: SelectionExtendDirection.Forward));
        TextSelection selection = paragraph.Selections[0];
        // [how ar]e you
        // I am fine
        // Thank you
        Assert.Equal(0, selection.Start);
        Assert.Equal(6, selection.End);

        registrar.Selectables[0].DispatchSelectionEvent(new ClearSelectionEvent());
        Assert.Equal(0, paragraph.Selections.Count);

        // Equivalent to sending shift + arrow-up.
        registrar.Selectables[0].DispatchSelectionEvent(new DirectionallyExtendSelectionEvent(
            isEnd: true,
            dx: baseline,
            direction: SelectionExtendDirection.Backward));
        selection = paragraph.Selections[0];
        // how are you
        // I am fine
        // Thank [you]
        Assert.Equal(28, selection.Start);
        Assert.Equal(31, selection.End);
    }

    [Fact(DisplayName = "can just update the gesture recognizer")]
    public void CanJustUpdateTheGestureRecognizer()
    {
        var recognizerBefore = new TapGestureRecognizer();
        recognizerBefore.OnTap = () => { };
        var paragraph = new RenderParagraph(
            new TextSpan(text: "How are you \n", recognizer: recognizerBefore),
            textDirection: TextDirection.Ltr);

        int semanticsUpdateCount = 0;
        SemanticsHandle semanticsHandle = TestRenderingFlutterBinding.Instance.EnsureSemantics();
        TestRenderingFlutterBinding.Instance.PipelineOwner.SemanticsOwner!.AddListener(() => ++semanticsUpdateCount);

        Layout(paragraph);

        Assert.Same(recognizerBefore, ((TextSpan)paragraph.Text).Recognizer);
        var nodeBefore = new SemanticsNode();
        InvokeProtected(paragraph, "AssembleSemanticsNode", nodeBefore, new SemanticsConfiguration(),
            (IReadOnlyList<SemanticsNode>)[]);
        Assert.Equal(0, semanticsUpdateCount);
        List<SemanticsNode> children = [];
        nodeBefore.VisitChildren(child =>
        {
            children.Add(child);
            return true;
        });
        SemanticsData data = children.Single().GetSemanticsData();
        Assert.False(data.HasAction(SemanticsActions.LongPress));
        Assert.True(data.HasAction(SemanticsActions.Tap));

        var recognizerAfter = new LongPressGestureRecognizer();
        recognizerAfter.OnLongPress = () => { };
        paragraph.Text = new TextSpan(text: "How are you \n", recognizer: recognizerAfter);

        PumpFrame(phase: EnginePhase.FlushSemantics);

        Assert.Same(recognizerAfter, ((TextSpan)paragraph.Text).Recognizer);
        var nodeAfter = new SemanticsNode();
        InvokeProtected(paragraph, "AssembleSemanticsNode", nodeAfter, new SemanticsConfiguration(),
            (IReadOnlyList<SemanticsNode>)[]);
        Assert.Equal(1, semanticsUpdateCount);
        children = [];
        nodeAfter.VisitChildren(child =>
        {
            children.Add(child);
            return true;
        });
        data = children.Single().GetSemanticsData();
        Assert.True(data.HasAction(SemanticsActions.LongPress));
        Assert.False(data.HasAction(SemanticsActions.Tap));

        semanticsHandle.Dispose();
    }

    [DebugOnlyFact(DisplayName = "positionInlineChildren asserts when boxes length exceeds childCount")]
    public void AssertsWhenBoxesLengthExceedsChildCount()
    {
        var paragraph = new RenderParagraph(new TextSpan(text: "How are you \n"), textDirection: TextDirection.Ltr);

        // Manually add two child RenderBoxes
        var children = Enumerable.Range(0, 2)
            .Select<int, RenderBox>(_ => new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
            width: 10.0,
            height: 10.0))).ToList();
        children.ForEach(paragraph.Add);
        // Now childCount == 2
        // Create 3 TextBoxes (more than children)
        var boxes = Enumerable.Range(0, 3).Select<int, TextBox>(i => TextBox.FromLTRBD(
            i * 10.0,
            0.0,
            (i + 1) * 10.0,
            10.0,
            TextDirection.Ltr)).ToList();

        FlutterError error1 = Assert.ThrowsAny<FlutterError>(
            () => RenderInlineChildrenContainerDefaults.PositionInlineChildren(paragraph, children, boxes));
        Assert.Contains("Invalid number of boxes provided", error1.Message);
    }

    [Fact(DisplayName = "positionInlineChildren does not assert when boxes length is less than or equal to childCount")]
    public void DoesNotAssertWhenBoxesLengthIsLessThanOrEqualToChildCount()
    {
        var paragraph = new RenderParagraph(new TextSpan(text: "How are you \n"), textDirection: TextDirection.Ltr);

        // Adding three children
        var children = Enumerable.Range(0, 3)
            .Select<int, RenderBox>(_ => new RenderConstrainedBox(additionalConstraints: BoxConstraints.TightFor(
            width: 10.0,
            height: 10.0))).ToList();
        children.ForEach(paragraph.Add);
        // childCount == 3
        // Create 2 TextBoxes (less than the number of children)
        var boxes = Enumerable.Range(0, 2).Select<int, TextBox>(i => TextBox.FromLTRBD(
            i * 10.0,
            0.0,
            (i + 1) * 10.0,
            10.0,
            TextDirection.Ltr)).ToList();

        // We expect the function to not throw an exception
        // ignore: invalid_use_of_protected_member
        RenderInlineChildrenContainerDefaults.PositionInlineChildren(paragraph, children, boxes);
    }

    private static void ApplyParentData(List<RenderBox> inlineRenderBoxes, InlineSpan span)
    {
        int index = 0;
        RenderBox? previousBox = null;
        span.VisitChildren(span =>
        {
            if (span is not WidgetSpan)
            {
                return true;
            }

            RenderBox box = inlineRenderBoxes[index];
            box.parentData = new TextParentData() { Span = ((WidgetSpan)span), previousSibling = previousBox };
            ((TextParentData?)previousBox?.parentData)?.nextSibling = box;
            index += 1;
            previousBox = box;
            return true;
        });
    }

    private sealed class RenderParagraphWithEmptySelectionBoxList : RenderParagraph
    {
        public TextSelection EmptyListSelection { get; set; }

        public RenderParagraphWithEmptySelectionBoxList(
            InlineSpan text,
            TextDirection textDirection,
            TextSelection emptyListSelection) : base(text: text, textDirection: textDirection)
        {
            EmptyListSelection = emptyListSelection;
        }

        public override IReadOnlyList<TextBox> GetBoxesForSelection(
            TextSelection selection,
            BoxHeightStyle boxHeightStyle = BoxHeightStyle.Tight,
            BoxWidthStyle boxWidthStyle = BoxWidthStyle.Tight)
        {
            if (selection == EmptyListSelection)
            {
                return [];
            }
            return base.GetBoxesForSelection(selection, boxHeightStyle: boxHeightStyle, boxWidthStyle: boxWidthStyle);
        }
    }

    private sealed class RenderParagraphWithEmptyBoxListForWidgetSpan : RenderParagraph
    {
        public RenderParagraphWithEmptyBoxListForWidgetSpan(
            InlineSpan text,
            List<RenderBox> children,
            TextDirection textDirection) : base(text: text, children: children, textDirection: textDirection)
        {
        }

        public override IReadOnlyList<TextBox> GetBoxesForSelection(
            TextSelection selection,
            BoxHeightStyle boxHeightStyle = BoxHeightStyle.Tight,
            BoxWidthStyle boxWidthStyle = BoxWidthStyle.Tight)
        {
            if (Text.GetSpanForPosition(selection.Base) is WidgetSpan)
            {
                return [];
            }
            return base.GetBoxesForSelection(selection, boxHeightStyle: boxHeightStyle, boxWidthStyle: boxWidthStyle);
        }
    }

    private sealed class MockCanvas(List<string> operations) : Canvas(new PictureRecorder())
    {
        public List<string> Operations { get; } = operations;

        public Rect? DrawnRect { get; set; }

        public Paint? DrawnRectPaint { get; set; }

        public List<Type> DrawnItemTypes { get; set; } = [];

        public override void Save()
        {
            Operations.Add("save");
        }

        public override void SaveLayer(Rect? bounds, Paint paint)
        {
            Operations.Add("saveLayer");
        }

        // The fade is a mask pushed before the text (DIVERGENCES.md) rather than a layer that a shader modulates.
        internal override void PushFadeMask(Offset from, Offset to, Size size, Rect bounds)
        {
            Operations.Add("saveLayer");
        }

        public override void ClipRect(Rect rect, bool doAntiAlias = true, ClipOp clipOp = ClipOp.Intersect)
        {
            Operations.Add("clipRect");
        }

        public override void DrawRect(Rect rect, Paint paint)
        {
            DrawnRect = rect;
            DrawnRectPaint = paint;
            DrawnItemTypes.Add(typeof(Rect));
            Operations.Add(paint.Shader == null ? "selectionRect" : "shaderRect");
        }

        public override void DrawParagraph(Paragraph paragraph, Offset offset)
        {
            DrawnItemTypes.Add(typeof(Paragraph));
            Operations.Add("paragraph");
        }

        public override void Restore()
        {
            Operations.Add("restore");
        }

        public override void Translate(double dx, double dy)
        {
            Operations.Add("translate");
        }

        public void Clear()
        {
            DrawnRect = null;
            DrawnRectPaint = null;
            DrawnItemTypes.Clear();
            Operations.Clear();
        }
    }

    private sealed class MockPaintingContext : PaintingContext
    {
        public MockPaintingContext() : base(new OffsetLayer(), default)
        {
            Canvas = new MockCanvas(Operations);
        }

        public List<string> Operations { get; } = [];

        public override MockCanvas Canvas { get; }

        public List<ContainerLayer> PushedLayers { get; } = [];

        public override void PushLayer(
            ContainerLayer childLayer,
            PaintingContextCallback painter,
            Offset offset,
            Rect? childPaintBounds = null)
        {
            Operations.Add("pushLayer");
            PushedLayers.Add(childLayer);
        }
    }

    private sealed class TestSelectionRegistrar : ISelectionRegistrar
    {
        public List<ISelectable> Selectables { get; } = [];

        public void Add(ISelectable selectable)
        {
            Selectables.Add(selectable);
        }

        public void Remove(ISelectable selectable)
        {
            Assert.True(Selectables.Remove(selectable));
        }
    }
}
