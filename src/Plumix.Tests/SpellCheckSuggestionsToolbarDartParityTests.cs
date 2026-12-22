using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/spell_check_suggestions_toolbar_test.dart (material_ui 1.11.1)
// Dart parity source: material_ui/test/spell_check_suggestions_toolbar_layout_delegate_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SpellCheckSuggestionsToolbarDartParityTests
{
    // Vertical position at which to anchor the toolbar for testing.
    private const double Anchor = 200.0;

    // Amount for toolbar to overlap bottom padding for testing.
    private const double TestToolbarOverlap = 10.0;

    private static List<ContextMenuButtonItem> BuildSuggestionButtons(params string[] suggestions) =>
    [
        .. suggestions.Select(suggestion => new ContextMenuButtonItem(() => { }, label: suggestion)),
        new ContextMenuButtonItem(() => { }, ContextMenuButtonType.Delete, "DELETE"),
    ];

    [Theory]
    // Below the anchor when it fits above bottom view padding.
    [InlineData(Anchor)]
    // Higher when it does not.
    [InlineData(Anchor - TestToolbarOverlap)]
    public void PositionsTheToolbarBelowTheAnchor(double anchor)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SpellCheckSuggestionsToolbar(
            anchor: new Offset(0.0, anchor),
            buttonItems: BuildSuggestionButtons("hello", "yellow", "yell")))));

        Assert.Equal(anchor, tester.GetTopLeft(Find.ByType<SpellCheckSuggestionsToolbarContainer>()).Dy);
    }

    [Fact]
    public void MoreThanThreeSuggestionsThrowsAnError()
    {
        _ = new SpellCheckSuggestionsToolbar(default, BuildSuggestionButtons("hello", "yellow", "yell"));
        Assert.Throws<ArgumentException>(() => new SpellCheckSuggestionsToolbar(
            default,
            BuildSuggestionButtons("hello", "yellow", "yell", "yeller")));
    }

    private static EditableText.EditableTextState PumpField(
        FrameworkDartTester tester,
        TextEditingController controller,
        params string[] suggestions)
    {
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new TextField(
            controller: controller,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: new FakeSpellCheckService(suggestions))))));
        tester.EnterText(Find.ByType<EditableText>(), "a helo b");
        controller.Selection = TextSelection.Collapsed(4);
        tester.Pump();
        return tester.State<EditableText.EditableTextState>();
    }

    [Fact]
    public void BuildButtonItems_OnlyConsidersTheFirstThreeSuggestions()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        EditableText.EditableTextState state = PumpField(tester, controller, "hello", "yellow", "yell", "yeller");

        IReadOnlyList<ContextMenuButtonItem>? buttonItems = SpellCheckSuggestionsToolbar.BuildButtonItems(state);

        // The last one is the delete button.
        Assert.Equal(["hello", "yellow", "yell", null], buttonItems!.Select(item => item.Label));
        Assert.Equal(ContextMenuButtonType.Delete, buttonItems![^1].Type);
    }

    [Fact]
    public void BuildButtonItems_BuildsOnlyADeleteButtonWhenThereAreNoSuggestions()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        EditableText.EditableTextState state = PumpField(tester, controller);

        ContextMenuButtonItem item = Assert.Single(SpellCheckSuggestionsToolbar.BuildButtonItems(state)!);
        Assert.Equal(ContextMenuButtonType.Delete, item.Type);
    }

    [Fact]
    public void SuggestionButtonReplacesTheSpan_AndDeleteButtonTheComposingRange()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        EditableText.EditableTextState state = PumpField(tester, controller, "hello");

        SpellCheckSuggestionsToolbar.BuildButtonItems(state)![0].OnPressed!();
        tester.Pump();
        Assert.Equal("a hello b", controller.Text);

        controller.Value = new TextEditingValue(
            "a hello b",
            TextSelection.Collapsed(4),
            new TextRange(2, 7));
        SpellCheckSuggestionsToolbar.BuildButtonItems(state)![^1].OnPressed!();
        tester.Pump();
        Assert.Equal("a  b", controller.Text);

        // The buttons of a field that is gone do nothing.
        IReadOnlyList<ContextMenuButtonItem> stale = SpellCheckSuggestionsToolbar.BuildButtonItems(state)!;
        tester.PumpWidget(new SizedBox());
        stale[0].OnPressed!();
        Assert.Equal("a  b", controller.Text);
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new SpellCheckSuggestionsToolbar(
                anchor: new Offset(1.0, 1.0),
                buttonItems: BuildSuggestionButtons("X", "Y"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SpellCheckSuggestionsToolbar>()));
    }

    [Fact]
    public void LayoutDelegate_PositionsAtTheAnchorIfItFitsAndShiftsUpWhenNot()
    {
        const double toolbarOverlap = 100.0;
        using var tester = new FrameworkDartTester();
        double PumpToolbar(double anchorY)
        {
            tester.PumpWidget(new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    TextDirection.Ltr,
                    new CustomSingleChildLayout(
                        new SpellCheckSuggestionsToolbarLayoutDelegate(anchor: new Offset(50.0, anchorY)),
                        new Container(width: 200.0, height: 500.0, color: new Color(0xFFFF0000))))));
            return tester.GetTopLeft(Find.ByType<Container>()).Dy;
        }

        // When the toolbar doesn't fit below anchor, it positions itself such that it can just fit. Total height
        // available is 600.
        Assert.Equal(toolbarOverlap, PumpToolbar(200.0));

        // When it does fit below anchor, it positions itself there.
        Assert.Equal(100.0, PumpToolbar(200.0 - toolbarOverlap));
    }

    private sealed class FakeSpellCheckService(IReadOnlyList<string> suggestions) : ISpellCheckService
    {
        public Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(Locale locale, string text) =>
            Task.FromResult<IReadOnlyList<SuggestionSpan>?>([new SuggestionSpan(new TextRange(2, 6), suggestions)]);
    }
}
