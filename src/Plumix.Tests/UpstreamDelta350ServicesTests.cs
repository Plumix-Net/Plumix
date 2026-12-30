using System.Collections;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using TextStyle = Plumix.Widgets.TextStyle;

// Regression coverage for the Flutter 3.47.0 -> 3.50.4 upstream deltas of the services and text layers.
//
// Dart parity sources:
// flutter/packages/flutter/lib/src/foundation/licenses.dart
// flutter/packages/flutter/lib/src/painting/text_painter.dart
// flutter/packages/flutter/lib/src/rendering/paragraph.dart
// flutter/packages/flutter/lib/src/rendering/platform_view.dart
// flutter/packages/flutter/lib/src/services/platform_views.dart
// flutter/packages/flutter/lib/src/widgets/text.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class UpstreamDelta350ServicesTests : UpstreamDartTestBase
{
    [Fact]
    public void LicenseEntryWithLineBreaks_CrlfLineEndingsInsideParagraphs()
    {
        List<LicenseParagraph> paragraphs =
            new LicenseEntryWithLineBreaks([], "A\r\nB\r\nC\r\n\r\nD\r\nE").Paragraphs.ToList();
        Assert.Equal(["A B C", "D E"], paragraphs.Select(paragraph => paragraph.Text));
        Assert.All(paragraphs, paragraph => Assert.Equal(0, paragraph.Indent));
    }

    // -- Hyphens ----------------------------------------------------------------------

    // "abc" + soft hyphen + "de" is 50 wide unbroken, so a max width of 49 breaks it at the soft hyphen. The first
    // line is then 30 wide, or 40 with a hyphen.
    private static TextPainter SoftHyphenPainter(
        Hyphens hyphens, string text = "abc\u00ADde", TextDirection direction = TextDirection.Ltr,
        TextAlign align = TextAlign.Start, TextWidthBasis widthBasis = TextWidthBasis.LongestLine) => new(
        text: new TextSpan(text: text, style: new TextStyle(FontSize: 10.0)),
        textDirection: direction,
        textAlign: align,
        textWidthBasis: widthBasis,
        hyphens: hyphens);

    [Fact]
    public void TextPainter_SetHyphens()
    {
        var painter = new TextPainter(textDirection: TextDirection.Ltr);
        Assert.Equal(Hyphens.Manual, painter.Hyphens);
        painter.Hyphens = Hyphens.Hidden;
        Assert.Equal(Hyphens.Hidden, painter.Hyphens);
        painter.Dispose();
    }

    [Fact]
    public void TextPainter_RendersAHyphenAtASoftHyphenLineBreak()
    {
        TextPainter manual = SoftHyphenPainter(Hyphens.Manual);
        manual.Layout(maxWidth: 49);
        TextPainter hidden = SoftHyphenPainter(Hyphens.Hidden);
        hidden.Layout(maxWidth: 49);

        Assert.Equal(2, manual.ComputeLineMetrics().Count);
        Assert.Equal(2, hidden.ComputeLineMetrics().Count);
        Assert.Equal(40.0, manual.Width);
        Assert.Equal(30.0, hidden.Width);
        manual.Dispose();
        hidden.Dispose();
    }

    [Fact]
    public void TextPainter_ChangingHyphensAfterLayoutChangesTheWidth()
    {
        TextPainter painter = SoftHyphenPainter(Hyphens.Hidden);
        painter.Layout(maxWidth: 49);
        Assert.Equal(30.0, painter.Width);

        painter.Hyphens = Hyphens.Manual;
        painter.Layout(maxWidth: 49);
        Assert.Equal(40.0, painter.Width);
        painter.Dispose();
    }

    [Theory]
    [InlineData("abc\u00ADde", 100.0)] // Fits: the soft hyphen stays invisible.
    [InlineData("abc\u00AD\nde", 100.0)] // A hard break is not a break on the soft hyphen.
    [InlineData("abc\u00AD", 100.0)]
    public void SoftHyphenThatDoesNotBreakTheLineStaysInvisible(string text, double maxWidth)
    {
        TextPainter manual = SoftHyphenPainter(Hyphens.Manual, text);
        manual.Layout(maxWidth: maxWidth);
        TextPainter hidden = SoftHyphenPainter(Hyphens.Hidden, text);
        hidden.Layout(maxWidth: maxWidth);
        Assert.Equal(hidden.Width, manual.Width);
        manual.Dispose();
        hidden.Dispose();
    }

    [Fact]
    public void HyphenIsAlignedWithItsLineAndHasNoSelectionBox()
    {
        TextPainter right = SoftHyphenPainter(
            Hyphens.Manual, align: TextAlign.Right, widthBasis: TextWidthBasis.Parent);
        right.Layout(minWidth: 49, maxWidth: 49);
        LineMetrics line = right.ComputeLineMetrics()[0];
        Assert.Equal(9.0, line.Left);
        Assert.Equal(40.0, line.Width);
        TextBox box = right.GetBoxesForSelection(new TextSelection(0, 3)).Single();
        Assert.Equal((9.0, 39.0), (box.Left, box.Right));
        right.Dispose();
    }

    [Fact]
    public void AvaloniaParagraph_RendersAHyphenAtASoftHyphenLineBreak()
    {
        foreach ((TextAlign align, double left) in
                 new[] { (TextAlign.Left, 0.0), (TextAlign.Right, 9.0), (TextAlign.Center, 4.5) })
        {
            using AvaloniaParagraph manual = BuildAvalonia(align, Hyphens.Manual, TextDirection.Ltr);
            using AvaloniaParagraph hidden = BuildAvalonia(align, Hyphens.Hidden, TextDirection.Ltr);
            Assert.Equal(2, manual.NumberOfLines);
            Assert.Equal(2, hidden.NumberOfLines);
            Assert.Equal(30.0, hidden.LongestLine, 5);
            Assert.Equal(40.0, manual.LongestLine, 5);
            LineMetrics line = manual.ComputeLineMetrics()[0];
            Assert.Equal(left, line.Left, 5);
            Assert.Equal(40.0, line.Width, 5);
            TextBox box = manual.GetBoxesForRange(0, 3)[0];
            Assert.Equal(left, box.Left, 5);
            Assert.Equal(left + 30.0, box.Right, 5);
            Assert.Equal(1, manual.GetPositionForOffset(new Offset(left + 9.0, 5.0)).Offset);
        }

        // In a right-to-left paragraph the hyphen ends the line at its left edge.
        using AvaloniaParagraph rtl = BuildAvalonia(TextAlign.Start, Hyphens.Manual, TextDirection.Rtl);
        Assert.Equal(9.0, rtl.ComputeLineMetrics()[0].Left, 5);
        Assert.Equal(49.0, rtl.GetBoxesForRange(0, 3).Max(box => box.Right), 5);
    }

    private static AvaloniaParagraph BuildAvalonia(TextAlign align, Hyphens hyphens, TextDirection direction)
    {
        const string text = "abc\u00ADde";
        var style = new ParagraphStyle(
            FontSize: 10, FontFamily: TestFonts.Ahem, TextAlign: align, TextDirection: direction, Hyphens: hyphens);
        ResolvedTextStyle resolved = ResolvedTextStyle.FromParagraphStyle(style);
        var paragraph = new AvaloniaParagraph(new ParagraphContent(
            style, text, [new StyledRange(0, text.Length, resolved)], [], resolved, resolved));
        paragraph.Layout(new ParagraphConstraints(49));
        return paragraph;
    }

    [Fact]
    public void ParagraphStyle_DescribesHyphens()
    {
        Assert.EndsWith("hyphens: unspecified)", new ParagraphStyle().ToString());
        Assert.EndsWith("hyphens: Hyphens.hidden)", new ParagraphStyle(Hyphens: Hyphens.Hidden).ToString());
    }

    [Fact]
    public void Text_ForwardsHyphensToRenderParagraph()
    {
        using FrameworkDartTester tester = CreateTester();
        Hyphens Pump(Widget text)
        {
            tester.PumpWidget(new Directionality(TextDirection.Ltr, text));
            return tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Hyphens;
        }

        Assert.Equal(Hyphens.Hidden, Pump(new Text("hy\u00ADphenation", hyphens: Hyphens.Hidden)));
        Assert.Equal(Hyphens.Manual, Pump(new Text("hy\u00ADphenation")));
        Assert.Equal(Hyphens.Hidden, Pump(Text.Rich(new TextSpan("hy\u00ADphenation"), hyphens: Hyphens.Hidden)));
    }

    [Fact]
    public void SelectableText_ForwardsHyphensToRenderParagraph()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: new EmptyTextSelectionControls(),
            focusNode: focusNode,
            child: new Text("hy\u00ADphenation", hyphens: Hyphens.Hidden))));
        Assert.Equal(
            Hyphens.Hidden, tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Hyphens);
    }

    // -- Platform views ---------------------------------------------------------------

    private static PlatformViewRenderBox LaidOutPlatformView(FakePlatformViewController controller)
    {
        var box = new PlatformViewRenderBox(
            controller: controller,
            hitTestBehavior: PlatformViewHitTestBehavior.Opaque,
            gestureRecognizers: new HashSet<IFactory<OneSequenceGestureRecognizer>>
            {
                new Factory<VerticalDragGestureRecognizer>(() => new VerticalDragGestureRecognizer()),
            });
        box.Layout(BoxConstraints.Tight(new Size(100, 100)));
        return box;
    }

    private static void Down(PlatformViewRenderBox box, int pointer, int embedderId)
    {
        var position = new Offset(10, 10);
        box.HandleEvent(
            new PointerDownEvent(pointer: pointer, position: position, embedderId: embedderId),
            new BoxHitTestEntry(box, position));
    }

    private static void LoseArena(int pointer)
    {
        GestureArenaManager arena = GestureBinding.Instance.GestureArena;
        GestureArenaEntry entry = arena.Add(pointer, new WinningGestureArenaMember());
        arena.Close(pointer);
        entry.Resolve(GestureDisposition.Accepted);
    }

    [Fact]
    public void PlatformViewRenderBox_RejectGestureReachesTheControllerWithTheEmbedderId()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        var controller = new FakePlatformViewController(0);
        PlatformViewRenderBox box = LaidOutPlatformView(controller);
        Assert.Equal(0, controller.RejectGestureCount);

        // The first finger wins its arena, the second one loses to a parent.
        Down(box, pointer: 1, embedderId: 101);
        GestureBinding.Instance.GestureArena.Close(1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Down(box, pointer: 2, embedderId: 102);
        LoseArena(2);

        Assert.Equal(1, controller.RejectGestureCount);
        Assert.Equal(102, controller.LastRejectGestureId);
    }

    [Fact]
    public void PlatformViewRenderBox_RejectGestureNeedsAnEmbedderId()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        var controller = new FakePlatformViewController(0);
        PlatformViewRenderBox box = LaidOutPlatformView(controller);
        Down(box, pointer: 1, embedderId: 0);
        LoseArena(1);
        Assert.Equal(0, controller.RejectGestureCount);
    }

    [Fact]
    public async Task AndroidControllers_SendRejectGestureOnTheirChannel()
    {
        var calls = new List<(string Channel, MethodCall Call)>();
        Task<object?> Log(string channel, MethodCall call)
        {
            calls.Add((channel, call));
            return Task.FromResult<object?>(null);
        }

        SystemChannels.PlatformViews.SetPlatformMethodCallHandler(call => Log("1", call));
        SystemChannels.PlatformViews2.SetPlatformMethodCallHandler(call => Log("2", call));
        try
        {
            await PlatformViewsService
                .InitHybridAndroidView(id: 42, viewType: "test_view", layoutDirection: TextDirection.Ltr)
                .RejectGesture(gestureId: 999);
            await PlatformViewsService
                .InitExpensiveAndroidView(id: 43, viewType: "test_view", layoutDirection: TextDirection.Ltr)
                .RejectGesture();
        }
        finally
        {
            SystemChannels.PlatformViews.SetPlatformMethodCallHandler(null);
            SystemChannels.PlatformViews2.SetPlatformMethodCallHandler(null);
        }

        Assert.Equal(["2", "1"], calls.Select(call => call.Channel));
        Assert.All(calls, call => Assert.Equal("rejectGesture", call.Call.Method));
        var hybrid = (IDictionary)calls[0].Call.Arguments!;
        Assert.Equal(42, Convert.ToInt32(hybrid["id"]));
        Assert.Equal(999, Convert.ToInt32(hybrid["gestureId"]));
        var expensive = (IDictionary)calls[1].Call.Arguments!;
        Assert.Equal(["id"], expensive.Keys.Cast<string>());
    }

    [Fact]
    public async Task MotionEventConverter_OrdersPointersByAndroidPointerId()
    {
        var log = new List<MethodCall>();
        SystemChannels.PlatformViews.SetPlatformMethodCallHandler(call =>
        {
            log.Add(call);
            return Task.FromResult<object?>(null);
        });
        try
        {
            AndroidViewController controller = PlatformViewsService.InitSurfaceAndroidView(
                id: 7, viewType: "web", layoutDirection: TextDirection.Ltr);
            controller.PointTransformer = offset => offset;

            // Flutter pointer 1 takes Android pointer id 0, Flutter pointer 2 takes id 1; lifting pointer 1
            // releases id 0, which pointer 3 then takes.
            await controller.DispatchPointerEvent(new PointerDownEvent(pointer: 1, position: new Offset(10, 10)));
            await controller.DispatchPointerEvent(new PointerDownEvent(pointer: 2, position: new Offset(20, 20)));
            await controller.DispatchPointerEvent(new PointerUpEvent(pointer: 1, position: new Offset(10, 10)));
            log.Clear();
            await controller.DispatchPointerEvent(new PointerDownEvent(pointer: 3, position: new Offset(30, 30)));

            var down = (IList)Assert.Single(log, call => call.Method == "touch").Arguments!;
            Assert.Equal(2, Convert.ToInt32(down[4]));
            Assert.Equal(
                AndroidViewController.PointerAction(0, AndroidViewController.ActionPointerDown),
                Convert.ToInt32(down[3]));
            Assert.Equal([0, 1], ((IList)down[5]!).Cast<IList>().Select(item => Convert.ToInt32(item[0])));
            Assert.Equal([30.0, 20.0], XOf(down));

            const int platformData = 2 | (2 << 8);
            log.Clear();
            await controller.DispatchPointerEvent(new PointerMoveEvent(
                pointer: 3, position: new Offset(31, 31), platformData: platformData));
            await controller.DispatchPointerEvent(new PointerMoveEvent(
                pointer: 2, position: new Offset(21, 21), platformData: platformData));
            var move = (IList)Assert.Single(log, call => call.Method == "touch").Arguments!;
            Assert.Equal(AndroidViewController.ActionMove, Convert.ToInt32(move[3]));
            Assert.Equal([31.0, 21.0], XOf(move));
        }
        finally
        {
            SystemChannels.PlatformViews.SetPlatformMethodCallHandler(null);
        }

        static IEnumerable<double> XOf(IList arguments) =>
            ((IList)arguments[6]!).Cast<IList>().Select(coords => Convert.ToDouble(coords[7]));
    }

    private sealed class WinningGestureArenaMember : IGestureArenaMember
    {
        public void AcceptGesture(int pointer)
        {
        }

        public void RejectGesture(int pointer)
        {
        }
    }
}
