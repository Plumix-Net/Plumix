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

// Dart parity source: flutter/packages/flutter/test/services/spell_check_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ServicesSpellCheckUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SuggestionSpan.toString")]
    public void SuggestionSpanToString()
    {
        var suggestionSpan = new SuggestionSpan(new TextRange(Start: 12, End: 17), ["weird"]);

        Assert.Equal(
            "SuggestionSpan(range: TextRange(start: 12, end: 17), suggestions: [weird])",
            suggestionSpan.ToString());
    }

    [Fact(DisplayName = "SpellCheckResults.toString")]
    public void SpellCheckResultsToString()
    {
        var suggestionSpan = new SuggestionSpan(new TextRange(Start: 12, End: 17), ["weird"]);
        var spellCheckResults = new SpellCheckResults("i before e except after c is so wierd.", [suggestionSpan]);

        Assert.Equal(
            "SpellCheckResults(spellCheckText: i before e except after c is so wierd., suggestionSpans: "
                + "[SuggestionSpan(range: TextRange(start: 12, end: 17), suggestions: [weird])])",
            spellCheckResults.ToString());
    }
}
