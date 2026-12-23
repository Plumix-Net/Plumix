using System.Collections;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/services/delta_text_input_test.dart
// "DeltaTextInputClient send the correct configuration ..." is covered by
// TextInputServiceTests.TextInput_UpdateEditingStateWithDeltasDeliversEveryDelta.

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DeltaTextInputDartParityTests
{
    /// <summary>
    /// The "Invalid TextRange fails loudly when being converted to JSON" group: NonTextUpdate, Faulty
    /// deltaStart and deltaEnd, Faulty Selection, Faulty Composing Region.
    /// </summary>
    [DebugOnlyTheory(DisplayName = "Invalid TextRange fails loudly when being converted to JSON")]
    [InlineData(
        "1", "", -1, -1, 3, -1, -1,
        "The selection range: TextSelection.collapsed(offset: 3, affinity: TextAffinity.downstream, "
        + "isDirectional: false)",
        "is not within the bounds of text: 1 of length: 1")]
    [InlineData(
        "", "hello", 0, 1, 5, -1, -1,
        "The delta range: TextRange(start: 0, end: 5)",
        "is not within the bounds of text:  of length: 0")]
    [InlineData(
        "", "hello", 0, 0, 6, -1, -1,
        "The selection range: TextSelection.collapsed(offset: 6, affinity: TextAffinity.downstream, "
        + "isDirectional: false)",
        "is not within the bounds of text: hello of length: 5")]
    [InlineData(
        "worl", "world", 0, 4, 5, 0, 6,
        "The composing range: TextRange(start: 0, end: 6)",
        "is not within the bounds of text: world of length: 5")]
    public void InvalidTextRangeFailsLoudly(
        string oldText,
        string deltaText,
        int deltaStart,
        int deltaEnd,
        int selection,
        int composingBase,
        int composingExtent,
        string range,
        string reason)
    {
        IDictionary json = new Dictionary<string, object?>
        {
            ["oldText"] = oldText,
            ["deltaText"] = deltaText,
            ["deltaStart"] = deltaStart,
            ["deltaEnd"] = deltaEnd,
            ["selectionBase"] = selection,
            ["selectionExtent"] = selection,
            ["selectionAffinity"] = "TextAffinity.downstream",
            ["selectionIsDirectional"] = false,
            ["composingBase"] = composingBase,
            ["composingExtent"] = composingExtent,
        };

        Exception error = Assert.ThrowsAny<Exception>(() => TextEditingDelta.FromJson(json).Apply(
            new TextEditingValue(text: oldText)));

        Assert.Contains(range, error.Message, StringComparison.Ordinal);
        Assert.Contains(reason, error.Message, StringComparison.Ordinal);
    }
}
