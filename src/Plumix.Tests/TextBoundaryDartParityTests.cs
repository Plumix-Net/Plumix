using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/services/text_boundary_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextBoundaryDartParityTests
{
    [Fact(DisplayName = "Character boundary works")]
    public void CharacterBoundaryWorks()
    {
        var boundary = new CharacterBoundary("abc");
        HasConsistentTextRangeImplementationWithinRange(3, boundary);

        Assert.Null(boundary.GetLeadingTextBoundaryAt(-1));
        Assert.Equal(0, boundary.GetTrailingTextBoundaryAt(-1));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(0));
        Assert.Equal(1, boundary.GetTrailingTextBoundaryAt(0));

        Assert.Equal(1, boundary.GetLeadingTextBoundaryAt(1));
        Assert.Equal(2, boundary.GetTrailingTextBoundaryAt(1));

        Assert.Equal(2, boundary.GetLeadingTextBoundaryAt(2));
        Assert.Equal(3, boundary.GetTrailingTextBoundaryAt(2));

        Assert.Equal(3, boundary.GetLeadingTextBoundaryAt(3));
        Assert.Null(boundary.GetTrailingTextBoundaryAt(3));

        Assert.Equal(3, boundary.GetLeadingTextBoundaryAt(4));
        Assert.Null(boundary.GetTrailingTextBoundaryAt(4));
    }

    [Fact(DisplayName = "Character boundary works with grapheme")]
    public void CharacterBoundaryWorksWithGrapheme()
    {
        const string text = "a❄︎c";
        var boundary = new CharacterBoundary(text);
        HasConsistentTextRangeImplementationWithinRange(text.Length, boundary);

        Assert.Null(boundary.GetLeadingTextBoundaryAt(-1));
        Assert.Equal(0, boundary.GetTrailingTextBoundaryAt(-1));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(0));
        Assert.Equal(1, boundary.GetTrailingTextBoundaryAt(0));

        // The `❄` takes two character length.
        Assert.Equal(1, boundary.GetLeadingTextBoundaryAt(1));
        Assert.Equal(3, boundary.GetTrailingTextBoundaryAt(1));

        Assert.Equal(1, boundary.GetLeadingTextBoundaryAt(2));
        Assert.Equal(3, boundary.GetTrailingTextBoundaryAt(2));

        Assert.Equal(3, boundary.GetLeadingTextBoundaryAt(3));
        Assert.Equal(4, boundary.GetTrailingTextBoundaryAt(3));

        Assert.Equal(text.Length, boundary.GetLeadingTextBoundaryAt(text.Length));
        Assert.Null(boundary.GetTrailingTextBoundaryAt(text.Length));
    }

    [Fact(DisplayName = "wordBoundary.moveByWordBoundary")]
    public void WordBoundaryMoveByWordBoundary()
    {
        const string text = "ABC   ABC\n"
            + "AÁ    Á\n"
            + "         \n"
            + "ABC!!!ABC\n"
            + "  !ABC !!\n"
            + "A  𑗋𑗋 A\n";
        // [50, 60)
        var textPainter = new TextPainter();
        textPainter.TextDirection = TextDirection.Ltr;
        textPainter.Text = new TextSpan(text: text);
        textPainter.Layout();

        TextBoundary boundary = textPainter.WordBoundaries.MoveByWordBoundary;

        // 4 points to the 2nd whitespace in the first line.
        // Don't break between horizontal spaces and letters/numbers.
        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(4));
        Assert.Equal(9, boundary.GetTrailingTextBoundaryAt(4));

        // Works when words are starting/ending with a combining diacritical mark.
        Assert.Equal(10, boundary.GetLeadingTextBoundaryAt(14));
        Assert.Equal(19, boundary.GetTrailingTextBoundaryAt(14));

        // Do break before and after newlines.
        Assert.Equal(20, boundary.GetLeadingTextBoundaryAt(24));
        Assert.Equal(29, boundary.GetTrailingTextBoundaryAt(24));

        // Do not break on punctuations.
        Assert.Equal(30, boundary.GetLeadingTextBoundaryAt(34));
        Assert.Equal(39, boundary.GetTrailingTextBoundaryAt(34));

        // Ok to break if next to punctuations or separating spaces.
        Assert.Equal(43, boundary.GetLeadingTextBoundaryAt(44));
        Assert.Equal(46, boundary.GetTrailingTextBoundaryAt(44));

        // 44 points to a low surrogate of a punctuation.
        Assert.Equal(50, boundary.GetLeadingTextBoundaryAt(54));
        Assert.Equal(59, boundary.GetTrailingTextBoundaryAt(54));
    }

    [Fact(DisplayName = "line boundary works")]
    public void LineBoundaryWorks()
    {
        var boundary = new LineBoundary(new TestTextLayoutMetrics());
        Assert.Equal(TestTextLayoutMetrics.LineAt3.Start, boundary.GetLeadingTextBoundaryAt(3));
        Assert.Equal(TestTextLayoutMetrics.LineAt3.End, boundary.GetTrailingTextBoundaryAt(3));
        Assert.Equal(
            new TextRange(TestTextLayoutMetrics.LineAt3.Start, TestTextLayoutMetrics.LineAt3.End),
            boundary.GetTextBoundaryAt(3));
    }

    [Fact(DisplayName = "paragraph boundary works for simple cases")]
    public void WorksForSimpleCases()
    {
        const string textA = "abcd efg hi\n" + "jklmno\n" + "pqrstuv";
        var boundaryA = new ParagraphBoundary(textA);

        // Position enclosed inside of paragraph, 'abcd efg h|i\n'.
        const int position = 10;

        // The range includes the line terminator.
        Assert.Equal(0, boundaryA.GetLeadingTextBoundaryAt(position));
        Assert.Equal(12, boundaryA.GetTrailingTextBoundaryAt(position));

        // This text includes a carriage return followed by a line feed.
        const string textB = "abcd efg hi\r\n" + "jklmno\n" + "pqrstuv";
        var boundaryB = new ParagraphBoundary(textB);
        Assert.Equal(0, boundaryB.GetLeadingTextBoundaryAt(position));
        Assert.Equal(13, boundaryB.GetTrailingTextBoundaryAt(position));

        const string textF = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country.";
        // 55 + 17 => 72
        var boundaryF = new ParagraphBoundary(textF);
        const int positionF = 11;
        Assert.Equal(0, boundaryF.GetLeadingTextBoundaryAt(positionF));
        Assert.Equal(20, boundaryF.GetTrailingTextBoundaryAt(positionF));
    }

    [Fact(DisplayName = "paragraph boundary works for consecutive line terminators involving CRLF")]
    public void WorksForConsecutiveLineTerminatorsInvolvingCRLF()
    {
        const string textI = "Now is the time for\n"
            + "all good people\n" + "\r\n"
            + "to come to the aid\n"
            + "of their country.";
        // 57 + 17 => 74
        var boundaryI = new ParagraphBoundary(textI);
        const int positionI = 56;
        // \n at the end of the third line.
        const int positionJ = 38;
        // t at beginning of third line.
        const int positionK = 37;
        // \n at end of second line.
        Assert.Equal(38, boundaryI.GetLeadingTextBoundaryAt(positionI));
        Assert.Equal(57, boundaryI.GetTrailingTextBoundaryAt(positionI));
        Assert.Equal(38, boundaryI.GetLeadingTextBoundaryAt(positionJ));
        Assert.Equal(57, boundaryI.GetTrailingTextBoundaryAt(positionJ));
        Assert.Equal(36, boundaryI.GetLeadingTextBoundaryAt(positionK));
        Assert.Equal(38, boundaryI.GetTrailingTextBoundaryAt(positionK));
    }

    [Fact(DisplayName = "paragraph boundary works for consecutive line terminators")]
    public void WorksForConsecutiveLineTerminators()
    {
        const string textI = "Now is the time for\n"
            + "all good people\n" + "\n"
            + "to come to the aid\n"
            + "of their country.";
        // 56 + 17 => 73
        var boundaryI = new ParagraphBoundary(textI);
        const int positionI = 55;
        // \n at the end of the third line.
        const int positionJ = 37;
        // t at beginning of third line.
        const int positionK = 36;
        // \n at end of second line.
        Assert.Equal(37, boundaryI.GetLeadingTextBoundaryAt(positionI));
        Assert.Equal(56, boundaryI.GetTrailingTextBoundaryAt(positionI));
        Assert.Equal(37, boundaryI.GetLeadingTextBoundaryAt(positionJ));
        Assert.Equal(56, boundaryI.GetTrailingTextBoundaryAt(positionJ));
        Assert.Equal(36, boundaryI.GetLeadingTextBoundaryAt(positionK));
        Assert.Equal(37, boundaryI.GetTrailingTextBoundaryAt(positionK));
    }

    [Fact(DisplayName = "paragraph boundary leading boundary works for consecutive CRLF")]
    public void LeadingBoundaryWorksForConsecutiveCRLF()
    {
        // This text includes multiple consecutive carriage returns followed by line feeds (CRLF).
        const string textH = "abcd efg hi\r\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "jklmno\n"
            + "pqrstuv";
        var boundaryH = new ParagraphBoundary(textH);
        const int positionH = 18;
        Assert.Equal(17, boundaryH.GetLeadingTextBoundaryAt(positionH));
        Assert.Equal(19, boundaryH.GetTrailingTextBoundaryAt(positionH));
    }

    [Fact(DisplayName = "paragraph boundary trailing boundary works for consecutive CRLF")]
    public void TrailingBoundaryWorksForConsecutiveCRLF()
    {
        // This text includes multiple consecutive carriage returns followed by line feeds (CRLF).
        const string textG = "abcd efg hi\r\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\r\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "jklmno\n"
            + "pqrstuv";
        var boundaryG = new ParagraphBoundary(textG);
        const int positionG = 18;
        Assert.Equal(18, boundaryG.GetLeadingTextBoundaryAt(positionG));
        Assert.Equal(20, boundaryG.GetTrailingTextBoundaryAt(positionG));
    }

    [Fact(DisplayName = "paragraph boundary works when position is between two CRLF")]
    public void WorksWhenPositionIsBetweenTwoCRLF()
    {
        const string textE = "abcd efg hi\r\n" + "hello\r\n" + "\n";
        var boundaryE = new ParagraphBoundary(textE);
        // Position enclosed inside of paragraph, 'abcd efg hi\r\nhello\r\n\n'.
        const int positionE = 16;
        Assert.Equal(13, boundaryE.GetLeadingTextBoundaryAt(positionE));
        Assert.Equal(20, boundaryE.GetTrailingTextBoundaryAt(positionE));
    }

    [Fact(DisplayName = "paragraph boundary works for multiple consecutive line terminators")]
    public void WorksForMultipleConsecutiveLineTerminators()
    {
        // This text includes multiple consecutive line terminators.
        const string textC = "abcd efg hi\r\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "jklmno\n"
            + "pqrstuv";
        var boundaryC = new ParagraphBoundary(textC);
        // Position enclosed inside of paragraph, 'abcd efg hi\r\n\n\n\n\n\n|\n\n\n\n\n\njklmno\npqrstuv'.
        const int positionC = 18;
        Assert.Equal(18, boundaryC.GetLeadingTextBoundaryAt(positionC));
        Assert.Equal(19, boundaryC.GetTrailingTextBoundaryAt(positionC));

        const string textD = "abcd efg hi\r\n" + "\n" + "\n" + "\n";
        var boundaryD = new ParagraphBoundary(textD);
        // Position enclosed inside of paragraph, 'abcd efg hi\r\n\n|\n\n'.
        const int positionD = 14;
        Assert.Equal(14, boundaryD.GetLeadingTextBoundaryAt(positionD));
        Assert.Equal(15, boundaryD.GetTrailingTextBoundaryAt(positionD));
    }

    [Fact(DisplayName = "document boundary works")]
    public void DocumentBoundaryWorks()
    {
        const string text = "abcd efg hi\n" + "jklmno\n" + "pqrstuv";
        var boundary = new DocumentBoundary(text);
        HasConsistentTextRangeImplementationWithinRange(text.Length, boundary);

        Assert.Null(boundary.GetLeadingTextBoundaryAt(-1));
        Assert.Equal(text.Length, boundary.GetTrailingTextBoundaryAt(-1));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(0));
        Assert.Equal(text.Length, boundary.GetTrailingTextBoundaryAt(0));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(10));
        Assert.Equal(text.Length, boundary.GetTrailingTextBoundaryAt(10));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(text.Length));
        Assert.Null(boundary.GetTrailingTextBoundaryAt(text.Length));

        Assert.Equal(0, boundary.GetLeadingTextBoundaryAt(text.Length + 1));
        Assert.Null(boundary.GetTrailingTextBoundaryAt(text.Length + 1));
    }

    /// <summary>Dart's <c>hasConsistentTextRangeImplementationWithinRange</c> matcher.</summary>
    private static void HasConsistentTextRangeImplementationWithinRange(int length, TextBoundary boundary)
    {
        for (int position = -1; position <= length + 1; position++)
        {
            int leading = boundary.GetLeadingTextBoundaryAt(position) ?? -1;
            int trailing = boundary.GetTrailingTextBoundaryAt(position) ?? -1;
            Assert.Equal((leading, trailing), (
                boundary.GetTextBoundaryAt(position).Start,
                boundary.GetTextBoundaryAt(position).End));
        }
    }

    private sealed class TestTextLayoutMetrics : ITextLayoutMetrics
    {
        public static TextSelection LineAt3 { get; set; } = new TextSelection(BaseOffset: 0, ExtentOffset: 10);

        public static TextRange WordBoundaryAt3 { get; set; } = new TextRange(Start: 4, End: 7);

        public TextSelection GetLineAtOffset(TextPosition position)
        {
            if (position.Offset == 3)
            {
                return LineAt3;
            }
            throw new NotImplementedException();
        }

        public TextPosition GetTextPositionAbove(TextPosition position)
        {
            throw new NotImplementedException();
        }

        public TextPosition GetTextPositionBelow(TextPosition position)
        {
            throw new NotImplementedException();
        }

        public TextRange GetWordBoundary(TextPosition position)
        {
            if (position.Offset == 3)
            {
                return WordBoundaryAt3;
            }
            throw new NotImplementedException();
        }
    }
}
