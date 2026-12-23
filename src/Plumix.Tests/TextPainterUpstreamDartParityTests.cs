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

// Dart parity source: flutter/packages/flutter/test/painting/text_painter_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextPainterUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "caret TextPainter caret Devanagari test")]
    public void TextPainterCaretDevanagariTest()
    {
        // Regression test for https://github.com/flutter/flutter/issues/118403
        CheckCaretOffsetsLtrFromPieces(
            ["प्रा", "प्त", " ", "व", "र्ण", "न", " ", "प्र", "व्रु", "ति"]);
    }

    [Fact(DisplayName = "caret TextPainter caret center space test")]
    public void TextPainterCaretCenterSpaceTest()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        const string text = "test text with space at end   ";
        painter.Text = new TextSpan(text: text);
        painter.TextAlign = TextAlign.Center;
        painter.Layout();

        Offset caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 0), Rect.Zero);
        Assert.Equal(21.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: text.Length), Rect.Zero);
        // The end of the line is 441, but the width is only 420, so the cursor is
        // stopped there without overflowing.
        Assert.Equal(painter.Width, caretOffset.Dx);

        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 1), Rect.Zero);
        Assert.Equal(35.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 2), Rect.Zero);
        Assert.Equal(49.0, caretOffset.Dx);
        painter.Dispose();
    }

    [Fact(DisplayName = "caret TextPainter caret height and line height")]
    public void TextPainterCaretHeightAndLineHeight()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;
        painter.StrutStyle = new StrutStyle(FontSize: 50.0);

        const string text = "A";
        painter.Text = new TextSpan(text: text, style: new TextStyle(Height: 1.0));
        painter.Layout();

        double caretHeight = painter.GetFullHeightForCaret(new TextPosition(Offset: 0), Rect.Zero);
        Assert.Equal(50.0, caretHeight);
        painter.Dispose();
    }

    [Fact(DisplayName = "caret upstream downstream makes no difference in the same line within the same bidi run")]
    public void UpstreamDownstreamMakesNoDifferenceInTheSameLineWithinTheSameBidiRun()
    {
        var painter = new TextPainter(textDirection: TextDirection.Ltr);
        painter.Text = new TextSpan(text: "aa");
        painter.Layout();

        Rect largeRect = Offset.Zero & Size.Square(5.0);
        Assert.Equal(
            painter.GetOffsetForCaret(new TextPosition(Offset: 1, Affinity: TextAffinity.Upstream), largeRect),
            painter.GetOffsetForCaret(new TextPosition(Offset: 1), largeRect));
    }

    [Fact(DisplayName = "caret trailing newlines")]
    public void TrailingNewlines()
    {
        const double fontSize = 14.0;
        var painter = new TextPainter();
        Rect largeRect = Offset.Zero & Size.Square(5.0);
        string text = "a    ";
        painter.Text = new TextSpan(text: text);
        painter.TextDirection = TextDirection.Ltr;
        painter.Layout(minWidth: 1000.0, maxWidth: 1000.0);
        Assert.Equal(
            text.Length * fontSize,
            painter.GetOffsetForCaret(new TextPosition(Offset: text.Length), largeRect).Dx);

        text = "ل    ";
        painter.Text = new TextSpan(text: text);
        painter.TextDirection = TextDirection.Rtl;
        painter.Layout(minWidth: 1000.0, maxWidth: 1000.0);
        Assert.Equal(
            1000.0 - text.Length * fontSize - largeRect.Width,
            painter.GetOffsetForCaret(new TextPosition(Offset: text.Length), largeRect).Dx);
    }

    [Fact(DisplayName = "TextPainter error test")]
    public void TextPainterErrorTest()
    {
        var painter = new TextPainter(textDirection: TextDirection.Ltr);

        InvalidOperationException error1 = Assert.ThrowsAny<InvalidOperationException>(() => painter.Paint(
            new MockCanvas(),
            Offset.Zero));
        Assert.Contains("TextPainter.paint called when text geometry was not yet calculated", error1.Message);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter size test")]
    public void TextPainterSizeTest()
    {
        var painter = new TextPainter(
            text: new TextSpan(text: "X", style: new TextStyle(Inherit: false, FontSize: 123.0)),
            textDirection: TextDirection.Ltr);
        painter.Layout();
        Assert.Equal(new Size(123.0, 123.0), painter.Size);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter textScaler null style test")]
    public void TextPainterTextScalerNullStyleTest()
    {
        var painter = new TextPainter(
            text: new TextSpan(text: "X"),
            textDirection: TextDirection.Ltr,
            textScaler: TextScaler.Linear(2.0));
        painter.Layout();
        Assert.Equal(new Size(28.0, 28.0), painter.Size);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter default text height is 14 pixels")]
    public void TextPainterDefaultTextHeightIs14Pixels()
    {
        var painter = new TextPainter(text: new TextSpan(text: "x"), textDirection: TextDirection.Ltr);
        painter.Layout();
        Assert.Equal(14.0, painter.PreferredLineHeight);
        Assert.Equal(new Size(14.0, 14.0), painter.Size);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter sets paragraph size from root")]
    public void TextPainterSetsParagraphSizeFromRoot()
    {
        var painter = new TextPainter(
            text: new TextSpan(text: "x", style: new TextStyle(FontSize: 100.0)),
            textDirection: TextDirection.Ltr);
        painter.Layout();
        Assert.Equal(100.0, painter.PreferredLineHeight);
        Assert.Equal(new Size(100.0, 100.0), painter.Size);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter widget span")]
    public void TextPainterWidgetSpan()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        const string text = "test";
        painter.Text = new TextSpan(
            text: text,
            children:
            [
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new TextSpan(text: text),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new TextSpan(text: text),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
                new WidgetSpan(child: new SizedBox(width: 50.0, height: 30.0)),
            ]);

        // We provide dimensions for the widgets
        painter.SetPlaceholderDimensions(
            [
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(51.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(
                    size: new Size(50.0, 30.0),
                    baselineOffset: 25.0,
                    alignment: PlaceholderAlignment.Bottom),
            ]);

        painter.Layout(maxWidth: 500.0);

        // Now, each of the WidgetSpans will have their own placeholder 'hole'.
        Offset caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 1), Rect.Zero);
        Assert.Equal(14.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 4), Rect.Zero);
        Assert.Equal(56.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 5), Rect.Zero);
        Assert.Equal(106.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 6), Rect.Zero);
        Assert.Equal(120.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 10), Rect.Zero);
        Assert.Equal(212.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 11), Rect.Zero);
        Assert.Equal(262.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 12), Rect.Zero);
        Assert.Equal(276.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 13), Rect.Zero);
        Assert.Equal(290.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 14), Rect.Zero);
        Assert.Equal(304.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 15), Rect.Zero);
        Assert.Equal(318.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 16), Rect.Zero);
        Assert.Equal(368.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 17), Rect.Zero);
        Assert.Equal(418.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 18), Rect.Zero);
        Assert.Equal(0.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 19), Rect.Zero);
        Assert.Equal(50.0, caretOffset.Dx);
        caretOffset = painter.GetOffsetForCaret(new TextPosition(Offset: 23), Rect.Zero);
        Assert.Equal(250.0, caretOffset.Dx);

        Assert.Equal(14, painter.InlinePlaceholderBoxes!.Count);
        Assert.Equal(TextBox.FromLTRBD(56.0, 0.0, 106.0, 30.0, TextDirection.Ltr), painter.InlinePlaceholderBoxes![0]);
        Assert.Equal(
            TextBox.FromLTRBD(212.0, 0.0, 262.0, 30.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![2]);
        Assert.Equal(
            TextBox.FromLTRBD(318.0, 0.0, 368.0, 30.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![3]);
        Assert.Equal(
            TextBox.FromLTRBD(368.0, 0.0, 418.0, 30.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![4]);
        Assert.Equal(
            TextBox.FromLTRBD(418.0, 0.0, 468.0, 30.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![5]);
        // line should break here
        Assert.Equal(TextBox.FromLTRBD(0.0, 30.0, 50.0, 60.0, TextDirection.Ltr), painter.InlinePlaceholderBoxes![6]);
        Assert.Equal(
            TextBox.FromLTRBD(50.0, 30.0, 100.0, 60.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![7]);
        Assert.Equal(
            TextBox.FromLTRBD(200.0, 30.0, 250.0, 60.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![10]);
        Assert.Equal(
            TextBox.FromLTRBD(250.0, 30.0, 300.0, 60.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![11]);
        Assert.Equal(
            TextBox.FromLTRBD(300.0, 30.0, 351.0, 60.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![12]);
        Assert.Equal(
            TextBox.FromLTRBD(351.0, 30.0, 401.0, 60.0, TextDirection.Ltr),
            painter.InlinePlaceholderBoxes![13]);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter line metrics")]
    public void TextPainterLineMetrics()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        const string text = "test1\n" + "hello line two really long for soft break\n" + "final line 4";
        painter.Text = new TextSpan(text: text);

        painter.Layout(maxWidth: 300.0);

        Assert.Equal(new TextSpan(text: text), painter.Text);
        Assert.Equal(14.0, painter.PreferredLineHeight);

        IReadOnlyList<LineMetrics> lines = painter.ComputeLineMetrics();

        Assert.Equal(4, lines.Count);

        Assert.True(lines[0].HardBreak);
        Assert.False(lines[1].HardBreak);
        Assert.True(lines[2].HardBreak);
        Assert.True(lines[3].HardBreak);

        Assert.Equal(10.5, lines[0].Ascent);
        Assert.Equal(10.5, lines[1].Ascent);
        Assert.Equal(10.5, lines[2].Ascent);
        Assert.Equal(10.5, lines[3].Ascent);

        Assert.Equal(3.5, lines[0].Descent);
        Assert.Equal(3.5, lines[1].Descent);
        Assert.Equal(3.5, lines[2].Descent);
        Assert.Equal(3.5, lines[3].Descent);

        Assert.Equal(10.5, lines[0].UnscaledAscent);
        Assert.Equal(10.5, lines[1].UnscaledAscent);
        Assert.Equal(10.5, lines[2].UnscaledAscent);
        Assert.Equal(10.5, lines[3].UnscaledAscent);

        Assert.Equal(10.5, lines[0].Baseline);
        Assert.Equal(24.5, lines[1].Baseline);
        Assert.Equal(38.5, lines[2].Baseline);
        Assert.Equal(52.5, lines[3].Baseline);

        Assert.Equal(14.0, lines[0].Height);
        Assert.Equal(14.0, lines[1].Height);
        Assert.Equal(14.0, lines[2].Height);
        Assert.Equal(14.0, lines[3].Height);

        Assert.Equal(70.0, lines[0].Width);
        Assert.Equal(294.0, lines[1].Width);
        Assert.Equal(266.0, lines[2].Width);
        Assert.Equal(168.0, lines[3].Width);

        Assert.Equal(0.0, lines[0].Left);
        Assert.Equal(0.0, lines[1].Left);
        Assert.Equal(0.0, lines[2].Left);
        Assert.Equal(0.0, lines[3].Left);

        Assert.Equal(0, lines[0].LineNumber);
        Assert.Equal(1, lines[1].LineNumber);
        Assert.Equal(2, lines[2].LineNumber);
        Assert.Equal(3, lines[3].LineNumber);
        painter.Dispose();
    }

    [DebugOnlyFact(DisplayName = "TextPainter handles invalid UTF-16")]
    public void TextPainterHandlesInvalidUTF16()
    {
        FlutterErrorDetails? error = null;
        FlutterError.OnError = details => error = details;

        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        const string text = "Hello\ud83dWorld";
        const double fontSize = 20.0;
        painter.Text = new TextSpan(text: text, style: new TextStyle(FontSize: fontSize));
        painter.Layout();
        // The layout should include one replacement character.
        Assert.Equal(fontSize, painter.Width);
        Assert.NotNull(error!.Exception);
        Assert.True(error!.Silent);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter line metrics update after layout")]
    public void TextPainterLineMetricsUpdateAfterLayout()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        const string text = "word1 word2 word3";
        painter.Text = new TextSpan(text: text);

        painter.Layout(maxWidth: 80.0);

        IReadOnlyList<LineMetrics> lines = painter.ComputeLineMetrics();
        Assert.Equal(3, lines.Count);

        painter.Layout(maxWidth: 1000.0);

        lines = painter.ComputeLineMetrics();
        Assert.Equal(1, lines.Count);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter requires layout after providing different placeholder dimensions")]
    public void TextPainterRequiresLayoutAfterProvidingDifferentPlaceholderDimensions()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        painter.Text = new TextSpan(
            children:
            [
                new TextSpan(text: "before"),
                new WidgetSpan(child: new Text("widget1")),
                new WidgetSpan(child: new Text("widget2")),
                new WidgetSpan(child: new Text("widget3")),
                new TextSpan(text: "after"),
            ]);

        painter.SetPlaceholderDimensions(
            [
                new PlaceholderDimensions(size: new Size(30.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(40.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(50.0, 30.0), alignment: PlaceholderAlignment.Bottom),
            ]);
        painter.Layout();

        painter.SetPlaceholderDimensions(
            [
                new PlaceholderDimensions(size: new Size(30.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(40.0, 20.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(50.0, 30.0), alignment: PlaceholderAlignment.Bottom),
            ]);

        InvalidOperationException error2 = Assert.ThrowsAny<InvalidOperationException>(() => painter.Paint(
            new MockCanvas(),
            Offset.Zero));
        Assert.Contains("TextPainter.paint called when text geometry was not yet calculated", error2.Message);
        painter.Dispose();
    }

    [Fact(DisplayName = "TextPainter does not require layout after providing identical placeholder dimensions")]
    public void TextPainterDoesNotRequireLayoutAfterProvidingIdenticalPlaceholderDimensions()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        painter.Text = new TextSpan(
            children:
            [
                new TextSpan(text: "before"),
                new WidgetSpan(child: new Text("widget1")),
                new WidgetSpan(child: new Text("widget2")),
                new WidgetSpan(child: new Text("widget3")),
                new TextSpan(text: "after"),
            ]);

        painter.SetPlaceholderDimensions(
            [
                new PlaceholderDimensions(size: new Size(30.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(40.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(50.0, 30.0), alignment: PlaceholderAlignment.Bottom),
            ]);
        painter.Layout();

        painter.SetPlaceholderDimensions(
            [
                new PlaceholderDimensions(size: new Size(30.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(40.0, 30.0), alignment: PlaceholderAlignment.Bottom),
                new PlaceholderDimensions(size: new Size(50.0, 30.0), alignment: PlaceholderAlignment.Bottom),
            ]);

        // In tests, paint() will throw an UnimplementedError due to missing drawParagraph method.
        Assert.IsNotType<InvalidOperationException>(
            Record.Exception(() => painter.Paint(new MockCanvas(), Offset.Zero)));
        painter.Dispose();
    }

    [DebugOnlyFact(DisplayName = "TextPainter - debugDisposed")]
    public void TextPainterDebugDisposed()
    {
        var painter = new TextPainter();
        Assert.False(painter.DebugDisposed);
        painter.Dispose();
        Assert.True(painter.DebugDisposed);
    }

    [DebugOnlyFact(DisplayName = "TextPainter - asserts if disposed more than once")]
    public void TextPainterAssertsIfDisposedMoreThanOnce()
    {
        var painter = new TextPainter();
        painter.Dispose();
        Assert.True(painter.DebugDisposed);
        Assert.ThrowsAny<AssertionError>(painter.Dispose);
    }

    [Fact(DisplayName = "TextPainter.getWordBoundary works")]
    public void TextPainterGetWordBoundaryWorks()
    {
        // Regression test for https://github.com/flutter/flutter/issues/93493 .
        const string testCluster = "👨\u200d👩\u200d👦👨\u200d👩\u200d👦👨\u200d👩\u200d👦";
        // 8 * 3
        var textPainter = new TextPainter(text: new TextSpan(text: testCluster), textDirection: TextDirection.Ltr);

        textPainter.Layout();
        Assert.Equal(new TextRange(Start: 8, End: 16), textPainter.GetWordBoundary(new TextPosition(Offset: 8)));
    }

    [Fact(DisplayName = "TextPainter plainText getter")]
    public void TextPainterPlainTextGetter()
    {
        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        Assert.Equal("", painter.PlainText);

        painter.Text = new TextSpan(
            children:
            [
                new TextSpan(text: "before\n"),
                new WidgetSpan(child: new Text("widget")),
                new TextSpan(text: "after"),
            ]);
        Assert.Equal("before\n" + "\ufffcafter", painter.PlainText);

        painter.SetPlaceholderDimensions(
            [new PlaceholderDimensions(size: new Size(50.0, 30.0), alignment: PlaceholderAlignment.Bottom)]);
        painter.Layout();
        Assert.Equal("before\n" + "\ufffcafter", painter.PlainText);

        painter.Text = new TextSpan(
            children:
            [
                new TextSpan(text: "be\n" + "fo\n" + "re\n"),
                new WidgetSpan(child: new Text("widget")),
                new TextSpan(text: "af\n" + "ter"),
            ]);
        Assert.Equal("be\n" + "fo\n" + "re\n" + "\ufffcaf\n" + "ter", painter.PlainText);
        painter.Layout();
        Assert.Equal("be\n" + "fo\n" + "re\n" + "\ufffcaf\n" + "ter", painter.PlainText);

        painter.Dispose();
    }

    private static void CheckCaretOffsetsLtrAt(string text, List<int> boundaries)
    {
        Assert.Equal(0, boundaries[0]);
        Assert.Equal(text.Length, boundaries[^1]);

        var painter = new TextPainter();
        painter.TextDirection = TextDirection.Ltr;

        // Lay out the string up to each boundary, and record the width.
        List<double> prefixWidths = [];
        foreach (int boundary in boundaries)
        {
            painter.Text = new TextSpan(text: text[0..boundary]);
            painter.Layout();
            prefixWidths.Add(painter.Width);
        }

        // The painter has the full text laid out.  Check the caret offsets.
        double CaretOffset(int offset)
        {
            var position = new TextPosition(Offset: offset);
            return painter.GetOffsetForCaret(position, Rect.Zero).Dx;
        }

        Assert.Equal(prefixWidths, boundaries.Select(CaretOffset).ToList());
        double lastOffset = CaretOffset(0);
        for (int i = 1; i <= text.Length; i++)
        {
            double offset = CaretOffset(i);
            Assert.True(offset >= lastOffset);
            lastOffset = offset;
        }
        painter.Dispose();
    }

    private static void CheckCaretOffsetsLtrFromPieces(List<string> clusters)
    {
        var buffer = new System.Text.StringBuilder();
        List<int> boundaries = [];
        boundaries.Add(buffer.Length);
        foreach (string cluster in clusters)
        {
            buffer.Append(cluster);
            boundaries.Add(buffer.Length);
        }
        CheckCaretOffsetsLtrAt(buffer.ToString(), boundaries);
    }

    private sealed class MockCanvas() : Canvas(new PictureRecorder())
    {
    }
}
