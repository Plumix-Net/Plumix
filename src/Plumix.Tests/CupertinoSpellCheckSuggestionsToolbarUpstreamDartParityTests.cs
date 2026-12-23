using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/spell_check_suggestions_toolbar_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSpellCheckSuggestionsToolbarUpstreamDartParityTests : UpstreamDartTestBase
{

    [Fact(DisplayName = "CupertinoSpellCheckSuggestionsToolbar does not crash at zero area")]
    public void CupertinoSpellCheckSuggestionsToolbarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(
            child: new CupertinoSpellCheckSuggestionsToolbar(
            anchors: new TextSelectionToolbarAnchors(PrimaryAnchor: new Offset(1, 1)),
            buttonItems: [])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoSpellCheckSuggestionsToolbar>()));
    }
}
