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

// Dart parity source: flutter/packages/flutter/test/foundation/licenses_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LicensesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "LicenseEntryWithLineBreaks - most cases")]
    public void LicenseEntryWithLineBreaksMostCases()
    {
        // There's some trailing spaces in this string.
        // To avoid IDEs stripping them, I've escaped them as \u0020.
        List<LicenseParagraph> paragraphs = new LicenseEntryWithLineBreaks(
            [],
            "A\n"
                + "A\n"
                + "A\n"
                + "  B\n"
                + "B\n"
                + "B\n"
                + "   C\n"
                + "C\n"
                + "C\n"
                + "                  D\n"
                + "D\n"
                + "D\n"
                + "\n"
                + "E\n"
                + "E\n"
                + " F\n"
                + "  G\n"
                + " G\n"
                + "G\n"
                + "\n"
                + "[H\n"
                + " H\n"
                + " H]\n"
                + "  \n"
                + "IJ\n"
                + "K\n"
                + "K\n"
                + "\n"
                + "L\n"
                + "L L\n"
                + "L  L\n"
                + "L   L\n"
                + "L    L\n"
                + "L     L\n"
                + "\n"
                + "   M\n"
                + "M   \n"
                + "M    \n"
                + "\n"
                + "N\n"
                + "\n"
                + "O\n"
                + "O\n"
                + "\n"
                + "\n"
                + "P\n"
                + "\n"
                + "\n"
                + "\n"
                + "QQQ\n"
                + "\n"
                + "RR RRR RRRR RRRRR\n"
                + "R\n"
                + "\n"
                + "S\n"
                + "\n"
                + "   T\n"
                + "\n"
                + "      U\n"
                + "         V\n"
                + "\n"
                + "        W\n"
                + "\n"
                + "       X\n"
                + "      \n"
                + "      Y").Paragraphs.ToList();

        int index = 0;
        Assert.Equal("A A A", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("B B B", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("C C C", paragraphs[index].Text);
        Assert.Equal(1, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("D D D", paragraphs[index].Text);
        Assert.Equal(LicenseParagraph.CenteredIndent, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("E E", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("F", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("G G G", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("[H H H]", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("I", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("J", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("K K", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("L L L L  L L   L L    L L     L", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("M M    M    ", paragraphs[index].Text);
        Assert.Equal(1, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("N", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("O O", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("P", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("QQQ", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("RR RRR RRRR RRRRR R", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("S", paragraphs[index].Text);
        Assert.Equal(0, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("T", paragraphs[index].Text);
        Assert.Equal(1, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("U", paragraphs[index].Text);
        Assert.Equal(2, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("V", paragraphs[index].Text);
        Assert.Equal(3, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("W", paragraphs[index].Text);
        Assert.Equal(2, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("X", paragraphs[index].Text);
        Assert.Equal(2, paragraphs[index].Indent);
        index += 1;
        Assert.Equal("Y", paragraphs[index].Text);
        Assert.Equal(2, paragraphs[index].Indent);
        index += 1;
        Assert.Equal(index, paragraphs.Count);
    }

    [Fact(DisplayName = "LicenseEntryWithLineBreaks - leading and trailing whitespace")]
    public void LicenseEntryWithLineBreaksLeadingAndTrailingWhitespace()
    {
        Assert.Empty(new LicenseEntryWithLineBreaks([], "    \n" + "\n" + "    ").Paragraphs.ToList());
        Assert.Empty(new LicenseEntryWithLineBreaks([], "    \r\n" + "\r\n" + "    ").Paragraphs.ToList());

        List<LicenseParagraph> paragraphs = null!;

        paragraphs = new LicenseEntryWithLineBreaks([], "    \n" + "A\n" + "    ").Paragraphs.ToList();
        Assert.Equal("A", paragraphs[0].Text);
        Assert.Equal(0, paragraphs[0].Indent);
        Assert.Equal(1, paragraphs.Count);

        paragraphs = new LicenseEntryWithLineBreaks([], "\n" + "\n" + "\n" + "A\n" + "\n" + "\n").Paragraphs.ToList();
        Assert.Equal("A", paragraphs[0].Text);
        Assert.Equal(0, paragraphs[0].Indent);
        Assert.Equal(1, paragraphs.Count);
    }

    [Fact(DisplayName = "LicenseRegistry")]
    public void LicenseRegistryTest()
    {
        LicenseRegistry.Reset();
        AddTearDown(LicenseRegistry.Reset);
        Assert.Empty(Await(LicenseList()));
        LicenseRegistry.AddLicense(() =>
        [
            new LicenseEntryWithLineBreaks([], "A"),
            new LicenseEntryWithLineBreaks([], "B"),
        ]);
        LicenseRegistry.AddLicense(() =>
        [
            new LicenseEntryWithLineBreaks([], "C"),
            new LicenseEntryWithLineBreaks([], "D"),
        ]);
        Assert.Equal(4, Await(LicenseList()).Count);
        List<LicenseEntry> licenses = Await(LicenseList());
        Assert.Equal(4, licenses.Count);
        Assert.Equal("A", licenses[0].Paragraphs.Single().Text);
        Assert.Equal("B", licenses[1].Paragraphs.Single().Text);
        Assert.Equal("C", licenses[2].Paragraphs.Single().Text);
        Assert.Equal("D", licenses[3].Paragraphs.Single().Text);
    }

    private static async Task<List<LicenseEntry>> LicenseList()
    {
        var licenses = new List<LicenseEntry>();
        await foreach (LicenseEntry entry in LicenseRegistry.Licenses())
        {
            licenses.Add(entry);
        }

        return licenses;
    }
}
