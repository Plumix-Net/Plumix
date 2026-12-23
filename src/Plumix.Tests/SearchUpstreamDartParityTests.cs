using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/search_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SearchUpstreamDartParityTests : UpstreamDartTestBase
{
    // Dart's `if (defaultTargetPlatform != TargetPlatform.iOS) SemanticsAction.focus`.
    private static SemanticsActions FocusUnlessIOS =>
        PlatformDefaults.TargetPlatform != TargetPlatform.IOS ? SemanticsActions.Focus : SemanticsActions.None;

    private static readonly MockClipboard MockClipboard = new MockClipboard();

    private static void SetUp1()
    {
        // Fill the clipboard so that the Paste option is available in the text selection menu.
        var mockClipboard = new MockClipboard { Text = "Clipboard data" };
        AddTearDown(mockClipboard.Dispose);
    }

    [Fact(DisplayName = "Changing query moves cursor to the end of query")]
    public void ChangingQueryMovesCursorToTheEndOfQuery()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.Pump();
        tester.Pump(Ms(300));

        @delegate.Query = "Foo";

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        Assert.Equal(
            new TextSelection(BaseOffset: @delegate.Query.Length, ExtentOffset: @delegate.Query.Length),
            textField.Controller!.Selection);

        @delegate.Query = "";
        Assert.Equal(TextSelection.Collapsed(offset: 0), textField.Controller!.Selection);
    }

    [Fact(DisplayName = "Can open and close search")]
    public void CanOpenAndCloseSearch()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // We are on the homepage
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open search
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Assert.Equal(0, selectedResults.Count);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.FocusNode!.HasFocus);

        // Close search
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));
        Assert.Equal(new List<string?> { "Result" }, selectedResults);
    }

    [Fact(DisplayName = "Can close search with system back button to return null")]
    public void CanCloseSearchWithSystemBackButtonToReturnNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // regression test for https://github.com/flutter/flutter/issues/18145
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // We are on the homepage
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open search
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Bottom"));

        // Simulate system back button
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute"));
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, _ => { });
        tester.PumpAndSettle();

        Assert.Equal(new List<string?> { null }, selectedResults);

        // We are on the homepage again
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open search again
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
    }

    [Fact(DisplayName = "Can close search with escape button and return null")]
    public void CanCloseSearchWithEscapeButtonAndReturnNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // We are on the homepage.
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open search.
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Bottom"));

        // Simulate escape button.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();

        Assert.Equal(new List<string?> { null }, selectedResults);

        // We are on the homepage again.
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open search again.
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
    }

    [Fact(DisplayName = "Hint text color overridden")]
    public void HintTextColorOverridden()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string searchHintText = "Enter search terms";
        var @delegate = new TestSearchDelegate(searchHint: searchHintText);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Text hintText = tester.Widget<Text>(Find.Text(searchHintText));
        Assert.Equal(TestSearchDelegate.HintTextColor, hintText.Style!.Color);
    }

    [Fact(DisplayName = "Requests suggestions")]
    public void RequestsSuggestions()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Assert.Equal("", @delegate.Query);
        Assert.Equal("", @delegate.QueriesForSuggestions.Last());
        Assert.Equal(0, @delegate.QueriesForResults.Count);

        // Type W o w into search field
        @delegate.QueriesForSuggestions.Clear();
        tester.EnterText(Find.ByType<TextField>(), "W");
        tester.PumpAndSettle();
        Assert.Equal("W", @delegate.Query);
        tester.EnterText(Find.ByType<TextField>(), "Wo");
        tester.PumpAndSettle();
        Assert.Equal("Wo", @delegate.Query);
        tester.EnterText(Find.ByType<TextField>(), "Wow");
        tester.PumpAndSettle();
        Assert.Equal("Wow", @delegate.Query);

        Assert.Equal(new List<string> { "W", "Wo", "Wow" }, @delegate.QueriesForSuggestions);
        Assert.Equal(0, @delegate.QueriesForResults.Count);
    }

    [Fact(DisplayName = "Shows Results and closes search")]
    public void ShowsResultsAndClosesSearch()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();
        tester.EnterText(Find.ByType<TextField>(), "Wow");
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Suggestions"));
        tester.PumpAndSettle();

        // We are on the results page for Wow
        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Results"));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.FocusNode!.HasFocus);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForResults);

        // Close search
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Results"));
        Assert.Equal(new List<string?> { "Result" }, selectedResults);
    }

    [Fact(DisplayName = "Can switch between results and suggestions")]
    public void CanSwitchBetweenResultsAndSuggestions()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        // Showing suggestions
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Results"));

        // Typing query Wow
        @delegate.QueriesForSuggestions.Clear();
        tester.EnterText(Find.ByType<TextField>(), "Wow");
        tester.PumpAndSettle();

        Assert.Equal("Wow", @delegate.Query);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForSuggestions);
        Assert.Equal(0, @delegate.QueriesForResults.Count);

        tester.Tap(Find.Text("Suggestions"));
        tester.PumpAndSettle();

        // Showing Results
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Results"));

        Assert.Equal("Wow", @delegate.Query);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForSuggestions);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForResults);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.FocusNode!.HasFocus);

        // Tapping search field to go back to suggestions
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.FocusNode!.HasFocus);

        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Results"));
        Assert.Equal(new List<string> { "Wow", "Wow" }, @delegate.QueriesForSuggestions);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForResults);

        tester.EnterText(Find.ByType<TextField>(), "Foo");
        tester.PumpAndSettle();

        Assert.Equal("Foo", @delegate.Query);
        Assert.Equal(new List<string> { "Wow", "Wow", "Foo" }, @delegate.QueriesForSuggestions);
        Assert.Equal(new List<string> { "Wow" }, @delegate.QueriesForResults);

        // Go to results again
        tester.Tap(Find.Text("Suggestions"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Results"));

        Assert.Equal("Foo", @delegate.Query);
        Assert.Equal(new List<string> { "Wow", "Wow", "Foo" }, @delegate.QueriesForSuggestions);
        Assert.Equal(new List<string> { "Wow", "Foo" }, @delegate.QueriesForResults);

        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.FocusNode!.HasFocus);
    }

    [Fact(DisplayName = "Fresh search always starts with empty query")]
    public void FreshSearchAlwaysStartsWithEmptyQuery()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Assert.Equal("", @delegate.Query);

        @delegate.Query = "Foo";
        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Assert.Equal("", @delegate.Query);
    }

    [Fact(DisplayName = "Initial queries are honored")]
    public void InitialQueriesAreHonored()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        Assert.Equal("", @delegate.Query);

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, passInInitialQuery: true, initialQuery: "Foo"));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Assert.Equal("Foo", @delegate.Query);
    }

    [Fact(DisplayName = "Initial query null re-used previous query")]
    public void InitialQueryNullReUsedPreviousQuery()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        @delegate.Query = "Foo";

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, passInInitialQuery: true));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Assert.Equal("Foo", @delegate.Query);
    }

    [Fact(DisplayName = "Changing query shows up in search field")]
    public void ChangingQueryShowsUpInSearchField()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, passInInitialQuery: true));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        @delegate.Query = "Foo";

        Finds.OneWidget(Find.Text("Foo"));
        Finds.Nothing(Find.Text("Bar"));

        @delegate.Query = "Bar";

        Finds.Nothing(Find.Text("Foo"));
        Finds.OneWidget(Find.Text("Bar"));
    }

    [Fact(DisplayName = "transitionAnimation runs while search fades in/out")]
    public void TransitionAnimationRunsWhileSearchFadesInOut()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, passInInitialQuery: true));

        // runs while search fades in
        Assert.Equal(AnimationStatus.Dismissed, @delegate.TransitionAnimation.Status);
        tester.Tap(Find.ByTooltip("Search"));
        Assert.Equal(AnimationStatus.Forward, @delegate.TransitionAnimation.Status);
        tester.PumpAndSettle();
        Assert.Equal(AnimationStatus.Completed, @delegate.TransitionAnimation.Status);

        // does not run while switching to results
        tester.Tap(Find.Text("Suggestions"));
        Assert.Equal(AnimationStatus.Completed, @delegate.TransitionAnimation.Status);
        tester.PumpAndSettle();
        Assert.Equal(AnimationStatus.Completed, @delegate.TransitionAnimation.Status);

        // runs while search fades out
        tester.Tap(Find.ByTooltip("Back"));
        Assert.Equal(AnimationStatus.Reverse, @delegate.TransitionAnimation.Status);
        tester.PumpAndSettle();
        Assert.Equal(AnimationStatus.Dismissed, @delegate.TransitionAnimation.Status);
    }

    [Fact(DisplayName = "Closing nested search returns to search")]
    public void ClosingNestedSearchReturnsToSearch()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<string?> nestedSearchResults = [];
        var nestedSearchDelegate = new TestSearchDelegate(suggestions: "Nested Suggestions", result: "Nested Result");
        AddTearDown(() => nestedSearchDelegate.Dispose());

        List<string?> selectedResults = [];
        var @delegate = new TestSearchDelegate(actions: [
            new Builder(builder: context =>
            {
                return new IconButton(
                    tooltip: "Nested Search",
                    icon: new Icon(Icons.Search),
                    onPressed: async () =>
                    {
                        string? result = await MaterialSearch.ShowSearch(
                            context: context,
                            searchDelegate: nestedSearchDelegate);
                        nestedSearchResults.Add(result);
                    });
            })
        ]);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));
        Finds.OneWidget(Find.Text("HomeBody"));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Nested Suggestions"));

        tester.Tap(Find.ByTooltip("Nested Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Nested Suggestions"));

        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();
        Assert.Equal(new List<string?> { "Nested Result" }, nestedSearchResults);

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Nested Suggestions"));

        tester.Tap(Find.ByTooltip("Back"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Nested Suggestions"));
        Assert.Equal(new List<string?> { "Result" }, selectedResults);
    }

    [Fact(DisplayName = "Closing search with nested search shown goes back to underlying route")]
    public void ClosingSearchWithNestedSearchShownGoesBackToUnderlyingRoute()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        TestSearchDelegate @delegate = null!;
        AddTearDown(() => @delegate.Dispose());
        List<string?> nestedSearchResults = [];
        var nestedSearchDelegate = new TestSearchDelegate(
            suggestions: "Nested Suggestions",
            result: "Nested Result",
            actions: [
                new Builder(builder: context =>
                {
                    return new IconButton(
                        tooltip: "Close Search",
                        icon: new Icon(Icons.Close),
                        onPressed: () =>
                        {
                            @delegate.Close(context, "Result Foo");
                        });
                })
            ]);
        AddTearDown(() => nestedSearchDelegate.Dispose());

        List<string?> selectedResults = [];
        @delegate = new TestSearchDelegate(actions: [
            new Builder(builder: context =>
            {
                return new IconButton(
                    tooltip: "Nested Search",
                    icon: new Icon(Icons.Search),
                    onPressed: async () =>
                    {
                        string? result = await MaterialSearch.ShowSearch(
                            context: context,
                            searchDelegate: nestedSearchDelegate);
                        nestedSearchResults.Add(result);
                    });
            })
        ]);

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        Finds.OneWidget(Find.Text("HomeBody"));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Nested Suggestions"));

        tester.Tap(Find.ByTooltip("Nested Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("Nested Suggestions"));

        tester.Tap(Find.ByTooltip("Close Search"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.Nothing(Find.Text("Nested Suggestions"));
        Assert.Equal(new List<string?> { null }, nestedSearchResults);
        Assert.Equal(new List<string?> { "Result Foo" }, selectedResults);
    }

    [Fact(DisplayName = "Custom searchFieldLabel value")]
    public void CustomSearchFieldLabelValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string searchHint = "custom search hint";
        string defaultSearchHint = new DefaultMaterialLocalizations().SearchFieldLabel;

        var @delegate = new TestSearchDelegate(searchHint: searchHint);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(searchHint));
        Finds.Nothing(Find.Text(defaultSearchHint));
    }

    [Fact(DisplayName = "Default searchFieldLabel is used when it is set to null")]
    public void DefaultSearchFieldLabelIsUsedWhenItIsSetToNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string searchHint = new DefaultMaterialLocalizations().SearchFieldLabel;

        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(searchHint));
    }

    [Fact(DisplayName = "Custom searchFieldStyle value")]
    public void CustomSearchFieldStyleValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string searchHintText = "Enter search terms";
        var searchFieldStyle = new TextStyle(Color: MaterialColors.Red, FontSize: 3);

        var @delegate = new TestSearchDelegate(searchHint: searchHintText, searchFieldStyle: searchFieldStyle);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Text hintText = tester.Widget<Text>(Find.Text(searchHintText));
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        Assert.Equal(@delegate.SearchFieldStyle?.Color, hintText.Style?.Color);
        Assert.Equal(@delegate.SearchFieldStyle?.FontSize, hintText.Style?.FontSize);
        Assert.Equal(@delegate.SearchFieldStyle?.Color, textField.Style?.Color);
        Assert.Equal(@delegate.SearchFieldStyle?.FontSize, textField.Style?.FontSize);
    }

    [Fact(DisplayName = "Default autocorrect and enableSuggestions value")]
    public void DefaultAutocorrectAndEnableSuggestionsValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        Assert.True(textField.Autocorrect);
        Assert.True(textField.EnableSuggestions);
    }

    [Fact(DisplayName = "Custom autocorrect value")]
    public void CustomAutocorrectValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate(autocorrect: false);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        Assert.False(textField.Autocorrect);
    }

    [Fact(DisplayName = "Custom enableSuggestions value")]
    public void CustomEnableSuggestionsValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate(enableSuggestions: false);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        Assert.False(textField.EnableSuggestions);
    }

    [Fact(DisplayName = "keyboard show search button by default")]
    public void KeyboardShowSearchButtonByDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        tester.ShowKeyboard(Find.ByType<TextField>());

        Assert.Equal("TextInputAction.search", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Custom textInputAction results in keyboard with corresponding button")]
    public void CustomTextInputActionResultsInKeyboardWithCorrespondingButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate(textInputAction: TextInputAction.Done);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();
        tester.ShowKeyboard(Find.ByType<TextField>());
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Custom flexibleSpace value")]
    public void CustomFlexibleSpaceValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget flexibleSpace = new Text("custom flexibleSpace");
        var @delegate = new TestSearchDelegate(flexibleSpace: flexibleSpace);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByWidget(flexibleSpace));
    }

    private static readonly Widget FlexibleSpace = new Text("FlexibleSpace");

    private static TestSemantics BuildExpected(string routeName)
    {
        bool isDesktop = PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.MacOS
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.Windows
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.Linux;
        bool isCupertino = PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.IOS
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.MacOS;
        var textField = false
            ? new TestSemantics(
                flags: SemanticsFlags.IsHeader | (!isCupertino ? SemanticsFlags.NamesRoute : SemanticsFlags.None),
                children: [
                    new TestSemantics(
                        id: 9,
                        flags: SemanticsFlags.IsTextField
                        | SemanticsFlags.HasEnabledState
                        | SemanticsFlags.IsEnabled
                        | SemanticsFlags.IsFocused
                        | SemanticsFlags.IsFocusable,
                        actions: (isDesktop ? SemanticsActions.DidGainAccessibilityFocus : SemanticsActions.None)
                        | (isDesktop ? SemanticsActions.DidLoseAccessibilityFocus : SemanticsActions.None)
                        | SemanticsActions.Tap
                        | SemanticsActions.Focus
                        | SemanticsActions.SetSelection
                        | SemanticsActions.SetText
                        | SemanticsActions.Paste,
                        label: "Search",
                        currentValueLength: 0,
                        inputType: SemanticsInputType.Search,
                        textDirection: TextDirection.Ltr,
                        textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 0))
                ])
            : new TestSemantics(
                id: 9,
                flags: SemanticsFlags.IsTextField
                | SemanticsFlags.HasEnabledState
                | SemanticsFlags.IsEnabled
                | SemanticsFlags.IsFocused
                | SemanticsFlags.IsFocusable
                | SemanticsFlags.IsHeader
                | (!isCupertino ? SemanticsFlags.NamesRoute : SemanticsFlags.None),
                actions: (isDesktop ? SemanticsActions.DidGainAccessibilityFocus : SemanticsActions.None)
                | (isDesktop ? SemanticsActions.DidLoseAccessibilityFocus : SemanticsActions.None)
                | SemanticsActions.Tap
                | SemanticsActions.Focus
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Paste,
                label: "Search",
                currentValueLength: 0,
                inputType: SemanticsInputType.Search,
                textDirection: TextDirection.Ltr,
                textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 0));

        return TestSemantics.Root(children: [
            new TestSemantics(
                id: 1,
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(
                        id: 2,
                        children: [
                            new TestSemantics(
                                id: 3,
                                flags: SemanticsFlags.ScopesRoute | SemanticsFlags.NamesRoute,
                                label: routeName,
                                textDirection: TextDirection.Ltr,
                                children: [
                                    new TestSemantics(
                                        id: 4,
                                        children: [
                                            new TestSemantics(
                                                id: 6,
                                                children: [
                                                    new TestSemantics(
                                                        id: 8,
                                                        flags: SemanticsFlags.HasEnabledState
                                                        | SemanticsFlags.IsButton
                                                        | SemanticsFlags.IsEnabled
                                                        | SemanticsFlags.IsFocusable,
                                                        actions: SemanticsActions.Tap
                                                        | FocusUnlessIOS,
                                                        tooltip: "Back",
                                                        textDirection: TextDirection.Ltr),
                                                    textField,
                                                    new TestSemantics(
                                                        id: 10,
                                                        label: "Bottom",
                                                        textDirection: TextDirection.Ltr)
                                                ]),
                                            new TestSemantics(
                                                id: 7,
                                                children: [
                                                    new TestSemantics(
                                                        id: 11,
                                                        label: "FlexibleSpace",
                                                        textDirection: TextDirection.Ltr)
                                                ])
                                        ]),
                                    new TestSemantics(
                                        id: 5,
                                        flags: SemanticsFlags.HasEnabledState
                                        | SemanticsFlags.IsButton
                                        | SemanticsFlags.IsEnabled
                                        | SemanticsFlags.IsFocusable,
                                        actions: SemanticsActions.Tap
                                        | FocusUnlessIOS,
                                        label: "Suggestions",
                                        textDirection: TextDirection.Ltr)
                                ])
                        ])
                ])
        ]);
    }

    [Fact(DisplayName = "includes routeName on Android")]
    public void IncludesRouteNameOnAndroid()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var @delegate = new TestSearchDelegate(flexibleSpace: FlexibleSpace);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            BuildExpected(routeName: "Search"),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Theory(DisplayName = "does not include routeName")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoesNotIncludeRouteName(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var @delegate = new TestSearchDelegate(flexibleSpace: FlexibleSpace);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            BuildExpected(routeName: ""),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    private static TestSemantics BuildExpected2(string routeName)
    {
        bool isDesktop = PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.MacOS
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.Windows
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.Linux;
        bool isCupertino = PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.IOS
            || PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.MacOS;
        var textField = false
            ? new TestSemantics(
                flags: SemanticsFlags.IsHeader | (!isCupertino ? SemanticsFlags.NamesRoute : SemanticsFlags.None),
                children: [
                    new TestSemantics(
                        id: 11,
                        flags: SemanticsFlags.IsTextField
                        | SemanticsFlags.HasEnabledState
                        | SemanticsFlags.IsEnabled
                        | SemanticsFlags.IsFocused
                        | SemanticsFlags.IsFocusable,
                        actions: (isDesktop ? SemanticsActions.DidGainAccessibilityFocus : SemanticsActions.None)
                        | (isDesktop ? SemanticsActions.DidLoseAccessibilityFocus : SemanticsActions.None)
                        | SemanticsActions.Tap
                        | SemanticsActions.Focus
                        | SemanticsActions.SetSelection
                        | SemanticsActions.SetText
                        | SemanticsActions.Paste,
                        label: "Search",
                        inputType: SemanticsInputType.Search,
                        currentValueLength: 0,
                        textDirection: TextDirection.Ltr,
                        textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 0))
                ])
            : new TestSemantics(
                id: 11,
                flags: SemanticsFlags.IsTextField
                | SemanticsFlags.HasEnabledState
                | SemanticsFlags.IsEnabled
                | SemanticsFlags.IsFocused
                | SemanticsFlags.IsFocusable
                | SemanticsFlags.IsHeader
                | (!isCupertino ? SemanticsFlags.NamesRoute : SemanticsFlags.None),
                actions: (isDesktop ? SemanticsActions.DidGainAccessibilityFocus : SemanticsActions.None)
                | (isDesktop ? SemanticsActions.DidLoseAccessibilityFocus : SemanticsActions.None)
                | SemanticsActions.Tap
                | SemanticsActions.Focus
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Paste,
                label: "Search",
                inputType: SemanticsInputType.Search,
                currentValueLength: 0,
                textDirection: TextDirection.Ltr,
                textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 0));
        return TestSemantics.Root(children: [
            new TestSemantics(
                id: 1,
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(
                        id: 2,
                        children: [
                            new TestSemantics(
                                id: 7,
                                flags: SemanticsFlags.ScopesRoute | SemanticsFlags.NamesRoute,
                                label: routeName,
                                textDirection: TextDirection.Ltr,
                                children: [
                                    new TestSemantics(
                                        id: 9,
                                        children: [
                                            new TestSemantics(
                                                id: 10,
                                                flags: SemanticsFlags.HasEnabledState
                                                | SemanticsFlags.IsButton
                                                | SemanticsFlags.IsEnabled
                                                | SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap
                                                | FocusUnlessIOS,
                                                tooltip: "Back",
                                                textDirection: TextDirection.Ltr),
                                            textField,
                                            new TestSemantics(
                                                id: 14,
                                                label: "Bottom",
                                                textDirection: TextDirection.Ltr)
                                        ]),
                                    new TestSemantics(
                                        id: 8,
                                        flags: SemanticsFlags.HasEnabledState
                                        | SemanticsFlags.IsButton
                                        | SemanticsFlags.IsEnabled
                                        | SemanticsFlags.IsFocusable,
                                        actions: SemanticsActions.Tap
                                        | FocusUnlessIOS,
                                        label: "Suggestions",
                                        textDirection: TextDirection.Ltr)
                                ])
                        ])
                ])
        ]);
    }

    [Fact(DisplayName = "includes routeName on Android")]
    public void IncludesRouteNameOnAndroid2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            BuildExpected2(routeName: "Search"),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Theory(DisplayName = "does not include routeName")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoesNotIncludeRouteName2(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            BuildExpected2(routeName: ""),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Custom searchFieldDecorationTheme value")]
    public void CustomSearchFieldDecorationThemeValue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var searchFieldDecorationTheme = new InputDecorationThemeData(
            hintStyle: new TextStyle(Color: TestSearchDelegate.HintTextColor));
        var @delegate = new TestSearchDelegate(searchFieldDecorationTheme: searchFieldDecorationTheme);
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new TestHomePage(@delegate: @delegate));
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        ThemeData textFieldTheme = Theme.Of(tester.Element(Find.ByType<TextField>()));
        Assert.Equal(searchFieldDecorationTheme, textFieldTheme.InputDecorationTheme);
    }

    // Regression test for: https://github.com/flutter/flutter/issues/66781
    [Fact(DisplayName = "text in search bar contrasts background (light mode)")]
    public void TextInSearchBarContrastsBackgroundLightMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(useMaterial3: false);
        var @delegate = new TestSearchDelegate(defaultAppBarTheme: true);
        AddTearDown(() => @delegate.Dispose());
        string query = "search query";

        tester.PumpWidget(new TestHomePage(
            @delegate: @delegate,
            passInInitialQuery: true,
            initialQuery: query,
            themeData: themeData));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Material.Material appBarBackground = tester.WidgetList<Material.Material>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<Material.Material>())).First();
        Assert.Equal(MaterialColors.White, appBarBackground.Color);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(themeData.TextTheme.BodyLarge!.Color, textField.Style!.Color);
        Assert.NotEqual(MaterialColors.White, textField.Style!.Color);
    }

    // Regression test for: https://github.com/flutter/flutter/issues/66781
    [Fact(DisplayName = "text in search bar contrasts background (dark mode)")]
    public void TextInSearchBarContrastsBackgroundDarkMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(brightness: Brightness.Dark, useMaterial3: false);
        var @delegate = new TestSearchDelegate(defaultAppBarTheme: true);
        AddTearDown(() => @delegate.Dispose());
        string query = "search query";

        tester.PumpWidget(new TestHomePage(
            @delegate: @delegate,
            passInInitialQuery: true,
            initialQuery: query,
            themeData: themeData));

        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Material.Material appBarBackground = tester.WidgetList<Material.Material>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<Material.Material>())).First();
        Assert.Equal(themeData.PrimaryColor, appBarBackground.Color);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(themeData.TextTheme.BodyLarge!.Color, textField.Style!.Color);
        Assert.NotEqual(themeData.PrimaryColor, textField.Style!.Color);
    }

    // Regression test for: https://github.com/flutter/flutter/issues/78144
    [Fact(DisplayName = "`Leading`, `Actions` and `FlexibleSpace` nullable test")]
    public void LeadingActionsAndFlexibleSpaceNullableTest()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // The search delegate page is displayed with no issues
        // even with a null return values for [buildLeading], [buildActions] and [flexibleSpace].
        var @delegate = new TestEmptySearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // We are on the homepage.
        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));

        // Open the search page.
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("HomeBody"));
        Finds.Nothing(Find.Text("HomeTitle"));
        Finds.OneWidget(Find.Text("Suggestions"));
        Assert.Equal(0, selectedResults.Count);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.FocusNode!.HasFocus);

        // Close the search page.
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("HomeBody"));
        Finds.OneWidget(Find.Text("HomeTitle"));
        Finds.Nothing(Find.Text("Suggestions"));
        Assert.Equal(new List<string?> { "Result" }, selectedResults);
    }

    [Fact(DisplayName = "Leading width size is 16")]
    public void LeadingWidthSizeIs16()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var @delegate = new TestSearchDelegate();
        List<string?> selectedResults = [];
        @delegate.LeadingWidth = 16;

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // Open the search page with check leading width smaller than 16.
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();
        tester.TapAt(new Offset(16, 16));
        Finds.OneWidget(Find.Text("Suggestions"));
        Finder appBarFinder = Find.ByType<AppBar>();
        AppBar appBar = tester.Widget<AppBar>(appBarFinder);
        Assert.Equal(16.0, appBar.LeadingWidth);
        tester.TapAt(new Offset(8, 16));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Suggestions"));
        Finds.OneWidget(Find.Text("HomeBody"));
    }

    [Fact(DisplayName = "showSearch with useRootNavigator")]
    public void ShowSearchWithUseRootNavigator()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new MyNavigatorObserver();
        var localObserver = new MyNavigatorObserver();

        var @delegate = new TestEmptySearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [localObserver],
                onGenerateRoute: settings =>
                {
                    if (settings.Name == "nested")
                    {
                        return new MaterialPageRoute<object?>(
                            builder: context => new Column(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                children: [
                                    new TextButton(
                                        onPressed: async () =>
                                        {
                                            await MaterialSearch.ShowSearch(
                                                context: context,
                                                searchDelegate: @delegate,
                                                useRootNavigator: true);
                                        },
                                        child: new Text("showSearchRootNavigator")),
                                    new TextButton(
                                        onPressed: async () =>
                                        {
                                            await MaterialSearch.ShowSearch(
                                                context: context,
                                                searchDelegate: @delegate);
                                        },
                                        child: new Text("showSearchLocalNavigator"))
                                ]),
                            settings: settings);
                    }
                    throw new NotImplementedException();
                },
                initialRouteName: "nested")));

        Assert.Equal(0, rootObserver.PushCount);
        Assert.Equal(0, localObserver.PushCount);

        // showSearch normal and back.
        tester.Tap(Find.Text("showSearchLocalNavigator"));
        tester.PumpAndSettle();
        Finder backButtonFinder = Find.ByType<BackButton>();
        Finds.Widgets(backButtonFinder);
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();
        Assert.Equal(0, rootObserver.PushCount);
        Assert.Equal(1, localObserver.PushCount);

        // showSearch with rootNavigator.
        tester.Tap(Find.Text("showSearchRootNavigator"));
        tester.PumpAndSettle();
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();

        // showSearch without back button.
        @delegate.AutomaticallyImplyLeading = false;
        tester.Tap(Find.Text("showSearchRootNavigator"));
        tester.PumpAndSettle();
        Finder appBarFinder = Find.ByType<AppBar>();
        AppBar appBar = tester.Widget<AppBar>(appBarFinder);
        Assert.False(appBar.AutomaticallyImplyLeading);
        Finds.Nothing(Find.ByTooltip("Back"));
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();
        Assert.Equal(2, rootObserver.PushCount);
        Assert.Equal(1, localObserver.PushCount);
    }

    // skip: kIsWeb
    [Fact(DisplayName = "Query text field shows toolbar initially")]
    public void QueryTextFieldShowsToolbarInitially()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/95588
        var @delegate = new TestSearchDelegate();
        AddTearDown(() => @delegate.Dispose());
        List<string?> selectedResults = [];

        tester.PumpWidget(new TestHomePage(@delegate: @delegate, results: selectedResults));

        // Open search.
        tester.Tap(Find.ByTooltip("Search"));
        tester.PumpAndSettle();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField textField = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(0, textField.Controller!.Text.Length);

        MockClipboard.HandleMethodCall(new MethodCall(
            "Clipboard.setData",
            new Dictionary<string, object?> { ["text"] = "pasteablestring" }));

        // Long press shows toolbar.
        tester.LongPress(textFieldFinder);
        tester.Pump();
        Finds.OneWidget(Find.Text("Paste"));

        tester.Tap(Find.Text("Paste"));
        tester.Pump();
        Assert.Equal(15, textField.Controller!.Text.Length);
    }

    [Fact(DisplayName = "showSearch with maintainState on the route")]
    public void ShowSearchWithMaintainStateOnTheRoute()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var navigationObserver = new MyNavigatorObserver();

        var @delegate = new TestEmptySearchDelegate();
        AddTearDown(() => @delegate.Dispose());

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [navigationObserver],
            home: new Builder(builder: context => new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                children: [
                    new TextButton(
                        onPressed: async () =>
                        {
                            await MaterialSearch.ShowSearch(context: context, searchDelegate: @delegate);
                        },
                        child: new Text("showSearch")),
                    new TextButton(
                        onPressed: async () =>
                        {
                            await MaterialSearch.ShowSearch(
                                context: context,
                                searchDelegate: @delegate,
                                maintainState: true);
                        },
                        child: new Text("showSearchWithMaintainState"))
                ]))));

        Assert.Equal(0, navigationObserver.PushCount);
        Assert.False(navigationObserver.MaintainState);

        // showSearch normal and back.
        tester.Tap(Find.Text("showSearch"));
        tester.PumpAndSettle();
        Finder backButtonFinder = Find.ByType<BackButton>();
        Finds.Widgets(backButtonFinder);
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();
        Assert.Equal(1, navigationObserver.PushCount);
        Assert.False(navigationObserver.MaintainState);

        // showSearch with maintainState.
        tester.Tap(Find.Text("showSearchWithMaintainState"));
        tester.PumpAndSettle();
        Finds.Widgets(backButtonFinder);
        tester.Tap(Find.ByTooltip("Close"));
        tester.PumpAndSettle();
        Assert.Equal(2, navigationObserver.PushCount);
        Assert.True(navigationObserver.MaintainState);
    }

    private sealed class TestHomePage : StatelessWidget
    {
        public TestHomePage(
            SearchDelegate<string> @delegate,
            Key? key = null,
            List<string?>? results = null,
            bool passInInitialQuery = false,
            string? initialQuery = null,
            ThemeData? themeData = null) : base(key: key)
        {
            Results = results;
            Delegate = @delegate;
            PassInInitialQuery = passInInitialQuery;
            InitialQuery = initialQuery;
            ThemeData = themeData;
        }

        public List<string?>? Results { get; }

        public SearchDelegate<string> Delegate { get; }

        public bool PassInInitialQuery { get; }

        public ThemeData? ThemeData { get; }

        public string? InitialQuery { get; }

        public override Widget Build(BuildContext context)
        {
            return new MaterialApp(
                theme: ThemeData,
                home: new Builder(builder: context =>
                {
                    return new Scaffold(
                        appBar: new AppBar(
                            title: new Text("HomeTitle"),
                            actions: [
                                new IconButton(
                                    tooltip: "Search",
                                    icon: new Icon(Icons.Search),
                                    onPressed: async () =>
                                    {
                                        string? selectedResult = null;
                                        if (PassInInitialQuery)
                                        {
                                            selectedResult = await MaterialSearch.ShowSearch<string>(
                                                context: context,
                                                searchDelegate: Delegate,
                                                query: InitialQuery);
                                        }
                                        else
                                        {
                                            selectedResult = await MaterialSearch.ShowSearch<string>(
                                                context: context,
                                                searchDelegate: Delegate);
                                        }
                                        Results?.Add(selectedResult);
                                    })
                            ]),
                        body: new Text("HomeBody"));
                }));
        }
    }

    private sealed class TestSearchDelegate : SearchDelegate<string>
    {
        public TestSearchDelegate(
            string suggestions = "Suggestions",
            string result = "Result",
            List<Widget>? actions = null,
            Widget? flexibleSpace = null,
            bool defaultAppBarTheme = false,
            InputDecorationThemeData? searchFieldDecorationTheme = null,
            TextStyle? searchFieldStyle = null,
            string? searchHint = null,
            TextInputAction textInputAction = TextInputAction.Search,
            bool autocorrect = true,
            bool enableSuggestions = true) : base(
                searchFieldDecorationTheme: searchFieldDecorationTheme,
                searchFieldStyle: searchFieldStyle,
                textInputAction: textInputAction,
                autocorrect: autocorrect,
                enableSuggestions: enableSuggestions,
                searchFieldLabel: searchHint)
        {
            Suggestions = suggestions;
            Result = result;
            Actions = actions ?? [];
            FlexibleSpace = flexibleSpace;
            DefaultAppBarTheme = defaultAppBarTheme;
        }

        public bool DefaultAppBarTheme { get; }

        public string Suggestions { get; }

        public string Result { get; }

        public List<Widget> Actions { get; }

        public Widget? FlexibleSpace { get; }

        public static Color HintTextColor { get; set; } = MaterialColors.Green;

        public override ThemeData AppBarTheme(BuildContext context)
        {
            if (DefaultAppBarTheme)
            {
                return base.AppBarTheme(context);
            }
            ThemeData theme = Theme.Of(context);
            return (theme with
            {
                InputDecorationTheme = SearchFieldDecorationTheme
                    ?? new InputDecorationThemeData(hintStyle: SearchFieldStyle
                        ?? new TextStyle(Color: HintTextColor))
            });
        }

        public override Widget BuildLeading(BuildContext context)
        {
            return new IconButton(
                tooltip: "Back",
                icon: new Icon(Icons.ArrowBack),
                onPressed: () =>
                {
                    Close(context, Result);
                });
        }

        public List<string> QueriesForSuggestions { get; } = [];

        public List<string> QueriesForResults { get; } = [];

        public override Widget BuildSuggestions(BuildContext context)
        {
            QueriesForSuggestions.Add(Query);
            return new ElevatedButton(
                onPressed: () =>
                {
                    ShowResults(context);
                },
                child: new Text(Suggestions));
        }

        public override Widget BuildResults(BuildContext context)
        {
            QueriesForResults.Add(Query);
            return new Text("Results");
        }

        public override List<Widget> BuildActions(BuildContext context)
        {
            return Actions;
        }

        public override Widget? BuildFlexibleSpace(BuildContext context)
        {
            return FlexibleSpace;
        }

        public override IPreferredSizeWidget BuildBottom(BuildContext context)
        {
            return new PreferredSize(preferredSize: Size.FromHeight(56.0), child: new Text("Bottom"));
        }
    }

    private sealed class TestEmptySearchDelegate : SearchDelegate<string>
    {
        public override Widget? BuildLeading(BuildContext context) => null;

        public override List<Widget>? BuildActions(BuildContext context) => null;

        public override Widget BuildSuggestions(BuildContext context)
        {
            return new ElevatedButton(
                onPressed: () =>
                {
                    ShowResults(context);
                },
                child: new Text("Suggestions"));
        }

        public override Widget BuildResults(BuildContext context)
        {
            return new Text("Results");
        }

        public override IPreferredSizeWidget BuildBottom(BuildContext context)
        {
            return new PreferredSize(
                preferredSize: Size.FromHeight(56.0),
                child: new IconButton(
                    tooltip: "Close",
                    icon: new Icon(Icons.ArrowBack),
                    onPressed: () =>
                    {
                        Close(context, "Result");
                    }));
        }
    }

    private sealed class MyNavigatorObserver : NavigatorObserver
    {
        public bool MaintainState { get; set; } = false;

        public int PushCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            // don't count the root route
            if (((string[])["nested", "/"]).Contains(route.Settings.Name))
            {
                return;
            }
            if (route is PageRoute pageRoute)
            {
                MaintainState = pageRoute.MaintainState;
            }
            PushCount++;
        }
    }
}
