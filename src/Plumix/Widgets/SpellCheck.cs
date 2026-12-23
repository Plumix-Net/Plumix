using System.Collections;
using System.Text.RegularExpressions;
using Plumix.Painting;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/services/spell_check.dart
// Dart parity source: flutter/packages/flutter/lib/src/widgets/spell_check.dart

namespace Plumix.Widgets;

/// <summary>
/// A data structure representing a range of misspelled text and the suggested replacements for this range.
/// </summary>
public sealed record SuggestionSpan(TextRange Range, IReadOnlyList<string> Suggestions)
{
    /// <inheritdoc />
    public bool Equals(SuggestionSpan? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null
            && other.Range.Start == Range.Start
            && other.Range.End == Range.End
            && other.Suggestions.SequenceEqual(Suggestions);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Range.Start);
        hash.Add(Range.End);
        foreach (string suggestion in Suggestions)
        {
            hash.Add(suggestion);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc />
    public override string ToString() =>
        $"SuggestionSpan(range: {Range}, suggestions: [{string.Join(", ", Suggestions)}])";
}

/// <summary>
/// A data structure grouping together the <see cref="SuggestionSpan"/>s and related text of results returned by
/// a spell checker.
/// </summary>
public sealed record SpellCheckResults(string SpellCheckedText, IReadOnlyList<SuggestionSpan> SuggestionSpans)
{
    /// <inheritdoc />
    public bool Equals(SpellCheckResults? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null
            && other.SpellCheckedText == SpellCheckedText
            && other.SuggestionSpans.SequenceEqual(SuggestionSpans);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SpellCheckedText);
        foreach (SuggestionSpan span in SuggestionSpans)
        {
            hash.Add(span);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc />
    public override string ToString() =>
        $"SpellCheckResults(spellCheckText: {SpellCheckedText}, "
        + $"suggestionSpans: [{string.Join(", ", SuggestionSpans)}])";
}

/// <summary>Determines how spell check results are received for text input.</summary>
public interface ISpellCheckService
{
    /// <summary>Facilitates a spell check request.</summary>
    /// <remarks>
    /// Returns a task that resolves with the <see cref="SuggestionSpan"/>s for all misspelled words in the given
    /// <paramref name="text"/> for the given <paramref name="locale"/>, or null when the request was canceled.
    /// </remarks>
    Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(Locale locale, string text);
}

/// <summary>The service used by default to fetch spell check results for text input.</summary>
/// <remarks>
/// Any widget may use this service to spell check text by calling <see cref="FetchSpellCheckSuggestions"/>. It
/// asks the host over <see cref="SystemChannels.SpellCheck"/>; a host that answers there also reports so with
/// <see cref="PlatformDispatcher.UpdateNativeSpellCheckServiceDefined"/>.
/// </remarks>
public class DefaultSpellCheckService : ISpellCheckService
{
    /// <summary>
    /// Creates service to spell check text input by default via communication over the spell check
    /// <see cref="MethodChannel"/>.
    /// </summary>
    public DefaultSpellCheckService()
    {
        SpellCheckChannel = SystemChannels.SpellCheck;
    }

    /// <summary>The last received results from the shell side.</summary>
    public SpellCheckResults? LastSavedResults { get; set; }

    /// <summary>The channel used to communicate with the shell side to complete spell check requests.</summary>
    public MethodChannel SpellCheckChannel { get; set; }

    /// <summary>Merges two lists of spell check <see cref="SuggestionSpan"/>s.</summary>
    /// <remarks>
    /// Used in cases where the text has not changed, but the spell check results received from the shell side
    /// have. This case is caused by IMEs (GBoard, for instance) that ignore the composing region when spell
    /// checking text. Assumes that both lists are sorted by range start and apply to the same text.
    /// </remarks>
    public static IReadOnlyList<SuggestionSpan> MergeResults(
        IReadOnlyList<SuggestionSpan> oldResults,
        IReadOnlyList<SuggestionSpan> newResults)
    {
        List<SuggestionSpan> mergedResults = [];
        int oldSpanPointer = 0;
        int newSpanPointer = 0;

        while (oldSpanPointer < oldResults.Count && newSpanPointer < newResults.Count)
        {
            SuggestionSpan oldSpan = oldResults[oldSpanPointer];
            SuggestionSpan newSpan = newResults[newSpanPointer];

            if (oldSpan.Range.Start == newSpan.Range.Start)
            {
                mergedResults.Add(oldSpan);
                oldSpanPointer++;
                newSpanPointer++;
            }
            else if (oldSpan.Range.Start < newSpan.Range.Start)
            {
                mergedResults.Add(oldSpan);
                oldSpanPointer++;
            }
            else
            {
                mergedResults.Add(newSpan);
                newSpanPointer++;
            }
        }

        mergedResults.AddRange(oldResults.Skip(oldSpanPointer));
        mergedResults.AddRange(newResults.Skip(newSpanPointer));

        return mergedResults;
    }

    /// <inheritdoc />
    public virtual async Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(Locale locale, string text)
    {
        IList? rawResults;
        string languageTag = locale.ToLanguageTag();

        try
        {
            rawResults = await SpellCheckChannel.InvokeMethod<IList>(
                "SpellCheck.initiateSpellCheck",
                new List<object?> { languageTag, text });
        }
        catch (Exception)
        {
            // Spell check request canceled due to pending request.
            return null;
        }

        if (rawResults is null)
        {
            return null;
        }

        IReadOnlyList<SuggestionSpan> suggestionSpans = rawResults
            .Cast<IDictionary>()
            .Select(resultMap => new SuggestionSpan(
                new TextRange((int)resultMap["startIndex"]!, (int)resultMap["endIndex"]!),
                ((IList)resultMap["suggestions"]!).Cast<string>().ToList()))
            .ToList();

        if (LastSavedResults is not null)
        {
            // Merge current and previous spell check results if between requests,
            // the text has not changed but the spell check results have.
            bool textHasNotChanged = LastSavedResults.SpellCheckedText == text;
            bool spansHaveChanged = LastSavedResults.SuggestionSpans.SequenceEqual(suggestionSpans);

            if (textHasNotChanged && spansHaveChanged)
            {
                suggestionSpans = MergeResults(LastSavedResults.SuggestionSpans, suggestionSpans);
            }
        }

        LastSavedResults = new SpellCheckResults(text, suggestionSpans);

        return suggestionSpans;
    }
}

public sealed record SpellCheckConfiguration
{
    public SpellCheckConfiguration(
        ISpellCheckService? spellCheckService = null,
        Color? misspelledSelectionColor = null,
        TextStyle? misspelledTextStyle = null,
        EditableTextContextMenuBuilder? spellCheckSuggestionsToolbarBuilder = null)
    {
        SpellCheckService = spellCheckService;
        MisspelledSelectionColor = misspelledSelectionColor;
        MisspelledTextStyle = misspelledTextStyle;
        SpellCheckSuggestionsToolbarBuilder = spellCheckSuggestionsToolbarBuilder;
        SpellCheckEnabled = true;
    }

    private SpellCheckConfiguration(bool enabled)
    {
        SpellCheckEnabled = enabled;
    }

    public ISpellCheckService? SpellCheckService { get; init; }
    public Color? MisspelledSelectionColor { get; init; }
    public TextStyle? MisspelledTextStyle { get; init; }
    public EditableTextContextMenuBuilder? SpellCheckSuggestionsToolbarBuilder { get; init; }
    public bool SpellCheckEnabled { get; init; }

    public static SpellCheckConfiguration Disabled { get; } = new(false);

    public SpellCheckConfiguration CopyWith(
        ISpellCheckService? spellCheckService = null,
        Color? misspelledSelectionColor = null,
        TextStyle? misspelledTextStyle = null,
        EditableTextContextMenuBuilder? spellCheckSuggestionsToolbarBuilder = null)
    {
        if (!SpellCheckEnabled) return Disabled;
        return new SpellCheckConfiguration(
            spellCheckService ?? SpellCheckService,
            misspelledSelectionColor ?? MisspelledSelectionColor,
            misspelledTextStyle ?? MisspelledTextStyle,
            spellCheckSuggestionsToolbarBuilder ?? SpellCheckSuggestionsToolbarBuilder);
    }

    /// <inheritdoc />
    public override string ToString() =>
        $"SpellCheckConfiguration({(SpellCheckEnabled ? "enabled" : "disabled")}, "
        + $"service: {SpellCheckService?.ToString() ?? "null"}, "
        + $"text style: {MisspelledTextStyle?.ToString() ?? "null"}, "
        + $"toolbar builder: {SpellCheckSuggestionsToolbarBuilder?.ToString() ?? "null"})";

    /// <inheritdoc />
    public bool Equals(SpellCheckConfiguration? other) =>
        other is not null
        && Equals(other.SpellCheckService, SpellCheckService)
        && other.MisspelledTextStyle == MisspelledTextStyle
        && other.SpellCheckSuggestionsToolbarBuilder == SpellCheckSuggestionsToolbarBuilder
        && other.SpellCheckEnabled == SpellCheckEnabled;

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(
        SpellCheckService,
        MisspelledTextStyle,
        SpellCheckSuggestionsToolbarBuilder,
        SpellCheckEnabled);
}

/// <summary>
/// Dart's top-level text-span builders of <c>widgets/spell_check.dart</c>: the spans
/// <c>EditableTextState.buildTextSpan</c> draws once spell check results have been received.
/// </summary>
public static class SpellCheckTextSpans
{
    /// <summary>
    /// Adjusts spell check results to correspond to <paramref name="newText"/> if the text has changed
    /// since the spell check was requested. Dart's <c>_correctSpellCheckResults</c>.
    /// </summary>
    internal static List<SuggestionSpan> CorrectSpellCheckResults(
        string newText,
        string resultsText,
        IReadOnlyList<SuggestionSpan> results)
    {
        var correctedSpellCheckResults = new List<SuggestionSpan>();
        int spanPointer = 0;
        int offset = 0;

        // Assumes that the order of spans has not been jumbled for optimization purposes, and will only
        // search since the previously found span.
        int searchStart = 0;

        while (spanPointer < results.Count)
        {
            SuggestionSpan currentSpan = results[spanPointer];
            string currentSpanText = resultsText[currentSpan.Range.Start..currentSpan.Range.End];
            int spanLength = currentSpan.Range.End - currentSpan.Range.Start;

            // Try finding SuggestionSpan from resultsText in new text. Dart's `\b` is an ASCII word
            // boundary, which RegexOptions.ECMAScript reproduces.
            string escapedText = Regex.Escape(currentSpanText);
            var currentSpanTextRegexp = new Regex($"\\b{escapedText}\\b", RegexOptions.ECMAScript);
            Match match = currentSpanTextRegexp.Match(newText[searchStart..]);
            int foundIndex = match.Success ? match.Index : -1;

            // Check whether word was found exactly where expected or elsewhere in the newText.
            bool currentSpanFoundExactly = currentSpan.Range.Start == foundIndex + searchStart;
            bool currentSpanFoundExactlyWithOffset = currentSpan.Range.Start + offset == foundIndex + searchStart;
            bool currentSpanFoundElsewhere = foundIndex >= 0;

            if (currentSpanFoundExactly || currentSpanFoundExactlyWithOffset)
            {
                // currentSpan was found at the same index in newText and resultsText or at the same index
                // with the previously calculated adjustment by the offset value, so apply it to new text by
                // adding it to the list of corrected results.
                var adjustedSpan = new SuggestionSpan(
                    new TextRange(currentSpan.Range.Start + offset, currentSpan.Range.End + offset),
                    currentSpan.Suggestions);

                // Start search for the next misspelled word at the end of currentSpan.
                searchStart = Math.Min(currentSpan.Range.End + 1 + offset, newText.Length);
                correctedSpellCheckResults.Add(adjustedSpan);
            }
            else if (currentSpanFoundElsewhere)
            {
                // Word was pushed forward but not modified.
                int adjustedSpanStart = searchStart + foundIndex;
                int adjustedSpanEnd = adjustedSpanStart + spanLength;
                var adjustedSpan = new SuggestionSpan(
                    new TextRange(adjustedSpanStart, adjustedSpanEnd),
                    currentSpan.Suggestions);

                // Start search for the next misspelled word at the end of the adjusted currentSpan.
                searchStart = Math.Min(adjustedSpanEnd + 1, newText.Length);
                // Adjust offset to reflect the difference between where currentSpan was positioned in
                // resultsText versus in newText.
                offset = adjustedSpanStart - currentSpan.Range.Start;
                correctedSpellCheckResults.Add(adjustedSpan);
            }

            spanPointer++;
        }

        return correctedSpellCheckResults;
    }

    /// <summary>
    /// Builds the <see cref="TextSpan"/> tree given the current state of the text input and spell check
    /// results. Dart's <c>buildTextSpanWithSpellCheckSuggestions</c>.
    /// </summary>
    /// <remarks>
    /// The <paramref name="value"/> is the current <see cref="TextEditingValue"/> requested to be
    /// rendered by a text input widget. The <paramref name="composingWithinCurrentTextRange"/> value
    /// represents whether or not there is a valid composing region in the text input. The
    /// <paramref name="style"/> is the <see cref="TextStyle"/> to render the text input with. The
    /// <paramref name="misspelledTextStyle"/> is the style used to render misspelled words.
    /// </remarks>
    public static TextSpan BuildTextSpanWithSpellCheckSuggestions(
        TextEditingValue value,
        bool composingWithinCurrentTextRange,
        TextStyle? style,
        TextStyle misspelledTextStyle,
        SpellCheckResults spellCheckResults)
    {
        IReadOnlyList<SuggestionSpan> spellCheckResultsSpans = spellCheckResults.SuggestionSpans;
        string spellCheckResultsText = spellCheckResults.SpellCheckedText;

        if (spellCheckResultsText != value.Text)
        {
            spellCheckResultsSpans = CorrectSpellCheckResults(
                value.Text,
                spellCheckResultsText,
                spellCheckResultsSpans);
        }

        // We will draw the TextSpan tree based on the composing region, if it is available.
        bool shouldConsiderComposingRegion = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        if (shouldConsiderComposingRegion)
        {
            return new TextSpan(
                style: style,
                children: BuildSubtreesWithComposingRegion(
                    spellCheckResultsSpans,
                    value,
                    style,
                    misspelledTextStyle,
                    composingWithinCurrentTextRange));
        }

        return new TextSpan(
            style: style,
            children: BuildSubtreesWithoutComposingRegion(
                spellCheckResultsSpans,
                value,
                style,
                misspelledTextStyle,
                value.Selection.BaseOffset));
    }

    /// <summary>Builds the text span tree ignoring the composing region. Dart's
    /// <c>_buildSubtreesWithoutComposingRegion</c>.</summary>
    private static List<InlineSpan> BuildSubtreesWithoutComposingRegion(
        IReadOnlyList<SuggestionSpan>? spellCheckSuggestions,
        TextEditingValue value,
        TextStyle? style,
        TextStyle misspelledStyle,
        int cursorIndex)
    {
        var textSpanTreeChildren = new List<InlineSpan>();

        int textPointer = 0;
        int currentSpanPointer = 0;
        int endIndex;
        string text = value.Text;
        TextStyle misspelledJointStyle = style?.Merge(misspelledStyle) ?? misspelledStyle;
        bool cursorInCurrentSpan;

        // Add text interwoven with any misspelled words to the tree.
        if (spellCheckSuggestions is not null)
        {
            while (textPointer < text.Length && currentSpanPointer < spellCheckSuggestions.Count)
            {
                SuggestionSpan currentSpan = spellCheckSuggestions[currentSpanPointer];

                if (currentSpan.Range.Start > textPointer)
                {
                    endIndex = currentSpan.Range.Start < text.Length ? currentSpan.Range.Start : text.Length;
                    textSpanTreeChildren.Add(new TextSpan(style: style, text: text[textPointer..endIndex]));
                    textPointer = endIndex;
                }
                else
                {
                    endIndex = currentSpan.Range.End < text.Length ? currentSpan.Range.End : text.Length;
                    cursorInCurrentSpan = currentSpan.Range.Start <= cursorIndex
                                          && currentSpan.Range.End >= cursorIndex;
                    textSpanTreeChildren.Add(new TextSpan(
                        style: cursorInCurrentSpan ? style : misspelledJointStyle,
                        text: text[currentSpan.Range.Start..endIndex]));

                    textPointer = endIndex;
                    currentSpanPointer++;
                }
            }
        }

        // Add any remaining text to the tree if applicable.
        if (textPointer < text.Length)
        {
            textSpanTreeChildren.Add(new TextSpan(style: style, text: text[textPointer..]));
        }

        return textSpanTreeChildren;
    }

    /// <summary>Builds the text span tree with the composing region underlined. Dart's
    /// <c>_buildSubtreesWithComposingRegion</c>.</summary>
    private static List<InlineSpan> BuildSubtreesWithComposingRegion(
        IReadOnlyList<SuggestionSpan>? spellCheckSuggestions,
        TextEditingValue value,
        TextStyle? style,
        TextStyle misspelledStyle,
        bool composingWithinCurrentTextRange)
    {
        var textSpanTreeChildren = new List<InlineSpan>();

        int textPointer = 0;
        int currentSpanPointer = 0;
        int endIndex;
        SuggestionSpan currentSpan;
        string text = value.Text;
        TextRange composingRegion = value.Composing;
        var underline = new TextStyle(Decoration: Plumix.UI.TextDecoration.Underline);
        TextStyle composingTextStyle = style?.Merge(underline) ?? underline;
        TextStyle misspelledJointStyle = style?.Merge(misspelledStyle) ?? misspelledStyle;
        bool textPointerWithinComposingRegion;
        bool currentSpanIsComposingRegion;

        // Add text interwoven with any misspelled words to the tree.
        if (spellCheckSuggestions is not null)
        {
            while (textPointer < text.Length && currentSpanPointer < spellCheckSuggestions.Count)
            {
                currentSpan = spellCheckSuggestions[currentSpanPointer];

                if (currentSpan.Range.Start > textPointer)
                {
                    endIndex = currentSpan.Range.Start < text.Length ? currentSpan.Range.Start : text.Length;
                    textPointerWithinComposingRegion = composingRegion.Start >= textPointer
                                                       && composingRegion.End <= endIndex
                                                       && !composingWithinCurrentTextRange;

                    if (textPointerWithinComposingRegion)
                    {
                        AddComposingRegionTextSpans(
                            textSpanTreeChildren,
                            text,
                            textPointer,
                            composingRegion,
                            style,
                            composingTextStyle);
                        textSpanTreeChildren.Add(new TextSpan(
                            style: style,
                            text: text[composingRegion.End..endIndex]));
                    }
                    else
                    {
                        textSpanTreeChildren.Add(new TextSpan(style: style, text: text[textPointer..endIndex]));
                    }

                    textPointer = endIndex;
                }
                else
                {
                    endIndex = currentSpan.Range.End < text.Length ? currentSpan.Range.End : text.Length;
                    currentSpanIsComposingRegion = textPointer >= composingRegion.Start
                                                   && endIndex <= composingRegion.End
                                                   && !composingWithinCurrentTextRange;
                    textSpanTreeChildren.Add(new TextSpan(
                        style: currentSpanIsComposingRegion ? composingTextStyle : misspelledJointStyle,
                        text: text[currentSpan.Range.Start..endIndex]));

                    textPointer = endIndex;
                    currentSpanPointer++;
                }
            }
        }

        // Add any remaining text to the tree if applicable.
        if (textPointer < text.Length)
        {
            if (textPointer < composingRegion.Start && !composingWithinCurrentTextRange)
            {
                AddComposingRegionTextSpans(
                    textSpanTreeChildren,
                    text,
                    textPointer,
                    composingRegion,
                    style,
                    composingTextStyle);

                if (composingRegion.End != text.Length)
                {
                    textSpanTreeChildren.Add(new TextSpan(style: style, text: text[composingRegion.End..]));
                }
            }
            else
            {
                textSpanTreeChildren.Add(new TextSpan(style: style, text: text[textPointer..]));
            }
        }

        return textSpanTreeChildren;
    }

    /// <summary>Helper method to create the composing region text spans. Dart's
    /// <c>_addComposingRegionTextSpans</c>.</summary>
    private static void AddComposingRegionTextSpans(
        List<InlineSpan> treeChildren,
        string text,
        int start,
        TextRange composingRegion,
        TextStyle? style,
        TextStyle composingTextStyle)
    {
        treeChildren.Add(new TextSpan(style: style, text: text[start..composingRegion.Start]));
        treeChildren.Add(new TextSpan(
            style: composingTextStyle,
            text: text[composingRegion.Start..composingRegion.End]));
    }
}
