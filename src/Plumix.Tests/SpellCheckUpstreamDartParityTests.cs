using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/spell_check_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SpellCheckUpstreamDartParityTests
{
    private static TextStyle ComposingStyle = null!;

    private static TextStyle MisspelledTextStyle = null!;

    private void SetUp()
    {
        ComposingStyle = new TextStyle(Decoration: TextDecoration.Underline);

        // Using Android handling for testing.
        MisspelledTextStyle = new TextStyle(
            Decoration: TextDecoration.Underline,
            DecorationColor: new Color(0xFFFF0000),
            DecorationStyle: TextDecorationStyle.Wavy);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions ignores composing region when composing region out of range")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsIgnoresComposingRegionWhenComposingRegionO(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = true;
        var spellCheckResults = new SpellCheckResults(
            text,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions, isolated misspelled word with separate composing region example")]
    [InlineData(TargetPlatform.Android)]
    public void BuildTextSpanWithSpellCheckSuggestionsIsolatedMisspelledWordWithSeparateComposin(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        var value = new TextEditingValue(text: text, composing: new TextRange(Start: 14, End: 17));
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            text,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! "),
                new TextSpan(style: ComposingStyle, text: "Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions, composing region and misspelled words overlap example")]
    [InlineData(TargetPlatform.Android)]
    public void BuildTextSpanWithSpellCheckSuggestionsComposingRegionAndMisspelledWordsOverlapEx(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Right worng worng right";
        var value = new TextEditingValue(text: text, composing: new TextRange(Start: 12, End: 17));
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            text,
            [
                new SuggestionSpan(new TextRange(Start: 6, End: 11), ["wrong", "worn", "wrung"]),
                new SuggestionSpan(new TextRange(Start: 12, End: 17), ["wrong", "worn", "wrung"]),
            ]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Right "),
                new TextSpan(style: MisspelledTextStyle, text: "worng"),
                new TextSpan(text: " "),
                new TextSpan(style: ComposingStyle, text: "worng"),
                new TextSpan(text: " right"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName = "buildTextSpanWithSpellCheckSuggestions, consecutive misspelled words example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsConsecutiveMisspelledWordsExample(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Right worng worng right";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = true;
        var spellCheckResults = new SpellCheckResults(
            text,
            [
                new SuggestionSpan(new TextRange(Start: 6, End: 11), ["wrong", "worn", "wrung"]),
                new SuggestionSpan(new TextRange(Start: 12, End: 17), ["wrong", "worn", "wrung"]),
            ]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Right "),
                new TextSpan(style: MisspelledTextStyle, text: "worng"),
                new TextSpan(text: " "),
                new TextSpan(style: MisspelledTextStyle, text: "worng"),
                new TextSpan(text: " right"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results text shorter than "
        + "actual text example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsTextShort(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        const string resultsText = "Hello, wrold!";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results text longer with "
        + "more misspelled words than actual text example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsTextLonge(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        const string resultsText = "Hello, wrold Hey feirnd!";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [
                new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"]),
                new SuggestionSpan(new TextRange(Start: 17, End: 23), ["friend", "fiend", "fern"]),
            ]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results text mismatched example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsTextMisma(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        const string resultsText = "Hello, wrild! Hey";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["wild", "world"])]);

        var expectedTextSpanTree = new TextSpan(children: [new TextSpan(text: "Hello, wrold! Hey")]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results shifted forward example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsShiftedFo(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, there wrold! Hey";
        const string resultsText = "Hello, wrold! Hey";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, there "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results shifted backwards example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsShiftedBa(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! Hey";
        const string resultsText = "Hello, great wrold! Hey";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! Hey"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions corrects results when they lag, results shifted backwards "
        + "and forwards example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsCorrectsResultsWhenTheyLagResultsShiftedBa2(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wrold! And Hye!";
        const string resultsText = "Hello, great wrold! Hye!";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [
                new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"]),
                new SuggestionSpan(new TextRange(Start: 20, End: 23), ["Hey", "He"]),
            ]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Hello, "),
                new TextSpan(style: MisspelledTextStyle, text: "wrold"),
                new TextSpan(text: "! And "),
                new TextSpan(style: MisspelledTextStyle, text: "Hye"),
                new TextSpan(text: "!"),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions discards result when additions are made to misspelled word example")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsDiscardsResultWhenAdditionsAreMadeToMisspe(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        const string text = "Hello, wroldd!";
        const string resultsText = "Hello, wrold!";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["world", "word", "old"])]);

        var expectedTextSpanTree = new TextSpan(children: [new TextSpan(text: "Hello, wroldd!")]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName =
        "buildTextSpanWithSpellCheckSuggestions does not throw when text contains regex reserved characters")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsDoesNotThrowWhenTextContainsRegexReservedC(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/136032.
        const string text = "Hello, *ãresaa";
        const string resultsText = "Hello, *ãresa";
        var value = new TextEditingValue(text: text);
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [new SuggestionSpan(new TextRange(Start: 7, End: 12), ["*rangesa"])]);

        var expectedTextSpanTree = new TextSpan(children: [new TextSpan(text: "Hello, *ãresaa")]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Null(tester.TakeException());
        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }

    [Theory(DisplayName = "buildTextSpanWithSpellCheckSuggestions does not throw when text is being deleted")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildTextSpanWithSpellCheckSuggestionsDoesNotThrowWhenTextIsBeingDeleted(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/152272.
        const string text = "Lorem ipsum dolor ";
        const string resultsText = "Lorem ipsum dolor sit ";
        var value = new TextEditingValue(text: text, selection: TextSelection.Collapsed(offset: text.Length));
        const bool composingRegionOutOfRange = false;
        var spellCheckResults = new SpellCheckResults(
            resultsText,
            [
                new SuggestionSpan(new TextRange(Start: 0, End: 5), ["suggestion1", "suggestion2"]),
                new SuggestionSpan(new TextRange(Start: 6, End: 11), ["suggestion1", "suggestion2"]),
                new SuggestionSpan(new TextRange(Start: 12, End: 17), ["suggestion1", "suggestion2"]),
                new SuggestionSpan(new TextRange(Start: 18, End: 21), ["suggestion1", "suggestion2"]),
            ]);

        var expectedTextSpanTree = new TextSpan(
            children:
            [
                new TextSpan(text: "Lorem", style: MisspelledTextStyle),
                new TextSpan(text: " "),
                new TextSpan(text: "ipsum", style: MisspelledTextStyle),
                new TextSpan(text: " "),
                new TextSpan(text: "dolor", style: MisspelledTextStyle),
                new TextSpan(text: " "),
            ]);
        TextSpan textSpanTree = SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
            value,
            composingRegionOutOfRange,
            null,
            MisspelledTextStyle,
            spellCheckResults);

        Assert.Null(tester.TakeException());
        Assert.Equal(expectedTextSpanTree, textSpanTree);
    }
}
