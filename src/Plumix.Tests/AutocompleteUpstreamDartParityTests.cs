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

// Dart parity source: material_ui/test/autocomplete_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AutocompleteUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<string> KOptions = [
        "aardvark",
        "bobcat",
        "chameleon",
        "dingo",
        "elephant",
        "flamingo",
        "goose",
        "hippopotamus",
        "iguana",
        "jaguar",
        "koala",
        "lemur",
        "mouse",
        "northern white rhinoceros"
    ];

    private static readonly List<User> KOptionsUsers = [
        new User(name: "Alice", email: "alice@example.com"),
        new User(name: "Bob", email: "bob@example.com"),
        new User(name: "Charlie", email: "charlie123@gmail.com")
    ];

    [Fact(DisplayName = "can filter and select a list of string options")]
    public void CanFilterAndSelectAListOfStringOptions()
    {
        using FrameworkDartTester tester = CreateTester();
        string lastSelection = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            onSelected: selection =>
            {
                lastSelection = selection;
            },
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());

        // Focus the empty field. All the options are displayed.
        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(KOptions.Count, list.SemanticChildCount);

        // Enter text. The options are filtered by the text.
        tester.EnterText(Find.ByType<TextFormField>(), "ele");
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.OneWidget(Find.ByType<ListView>());
        list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        // 'chameleon' and 'elephant' are displayed.
        Assert.Equal(2, list.SemanticChildCount);

        // Select a option. The options hide and the field updates to show the
        // selection.
        tester.Tap(Find.ByType<InkWell>().First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());
        var field = ((TextFormField)Find.ByType<TextFormField>().Evaluate().First().Widget);
        Assert.Equal("chameleon", field.Controller!.Text);
        Assert.Equal("chameleon", lastSelection);

        // Modify the field text. The options appear again and are filtered.
        tester.EnterText(Find.ByType<TextFormField>(), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.OneWidget(Find.ByType<ListView>());
        list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        // 'chameleon', 'elephant', 'goose', 'lemur', 'mouse', and
        // 'northern white rhinoceros' are displayed.
        Assert.Equal(6, list.SemanticChildCount);
    }

    [Fact(DisplayName = "can filter and select a list of custom User options")]
    public void CanFilterAndSelectAListOfCustomUserOptions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<User>(
            optionsBuilder: textEditingValue => KOptionsUsers.Where(option =>
                option.ToString().Contains(textEditingValue.Text.ToLowerInvariant()))))));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());

        // Focus the empty field. All the options are displayed.
        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(KOptionsUsers.Count, list.SemanticChildCount);

        // Enter text. The options are filtered by the text.
        tester.EnterText(Find.ByType<TextFormField>(), "example");
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.OneWidget(Find.ByType<ListView>());
        list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        // 'Alice' and 'Bob' are displayed because they have "example.com" emails.
        Assert.Equal(2, list.SemanticChildCount);

        // Select a option. The options hide and the field updates to show the
        // selection.
        tester.Tap(Find.ByType<InkWell>().First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());
        var field = ((TextFormField)Find.ByType<TextFormField>().Evaluate().First().Widget);
        Assert.Equal("Alice, alice@example.com", field.Controller!.Text);

        // Modify the field text. The options appear again and are filtered.
        tester.EnterText(Find.ByType<TextFormField>(), "B");
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.OneWidget(Find.ByType<ListView>());
        list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        // 'Bob' is displayed.
        Assert.Equal(1, list.SemanticChildCount);
    }

    [Fact(DisplayName = "displayStringForOption is displayed in the options")]
    public void DisplayStringForOptionIsDisplayedInTheOptions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<User>(
            displayStringForOption: option =>
            {
                return option.Name;
            },
            optionsBuilder: textEditingValue =>
            {
                return KOptionsUsers.Where(option =>
                {
                    return option.ToString().Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());

        // Focus the empty field. All the options are displayed, and the string that
        // is used comes from displayStringForOption.
        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(KOptionsUsers.Count, list.SemanticChildCount);
        for (int i = 0; i < KOptionsUsers.Count; i++)
        {
            Finds.OneWidget(Find.Text(KOptionsUsers[i].Name));
        }

        // Select a option. The options hide and the field updates to show the
        // selection. The text in the field is given by displayStringForOption.
        tester.Tap(Find.ByType<InkWell>().First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());
        var field = ((TextFormField)Find.ByType<TextFormField>().Evaluate().First().Widget);
        Assert.Equal(KOptionsUsers.First().Name, field.Controller!.Text);
    }

    [Fact(DisplayName = "can build a custom field")]
    public void CanBuildACustomField()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            },
            fieldViewBuilder: (_, _, _, _) =>
            {
                return new Container(key: fieldKey);
            }))));

        // The custom field is rendered and not the default TextFormField.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByType<TextFormField>());
    }

    [Fact(DisplayName = "can build custom options")]
    public void CanBuildCustomOptions()
    {
        using FrameworkDartTester tester = CreateTester();
        var optionsKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            },
            optionsViewBuilder: (_, _, _) =>
            {
                return new Container(key: optionsKey);
            }))));

        // The default field is rendered but not the options, yet.
        Finds.Nothing(Find.ByKey(optionsKey));
        Finds.OneWidget(Find.ByType<TextFormField>());

        // Focus the empty field. The custom options is displayed.
        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "the default Autocomplete options widget has a maximum height of 200")]
    public void TheDefaultAutocompleteOptionsWidgetHasAMaximumHeightOf200()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsBuilder: textEditingValue => KOptions.Where(option =>
                option.Contains(textEditingValue.Text.ToLowerInvariant()))))));

        Finder listFinder = Find.ByType<ListView>();
        Finder inputFinder = Find.ByType<TextFormField>();
        tester.Tap(inputFinder);
        tester.EnterText(inputFinder, "");
        tester.Pump();
        Size baseSize = tester.GetSize(listFinder);
        double resultingHeight = baseSize.Height;
        Assert.Equal(200.0, resultingHeight);
    }

    [Fact(DisplayName = "the options height restricts to max desired height")]
    public void TheOptionsHeightRestrictsToMaxDesiredHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double desiredHeight = 150.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsMaxHeight: desiredHeight,
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        /// entering "a" returns 9 items from kOptions so basically the
        /// height of 9 options would be beyond `desiredHeight=150`,
        /// so height gets restricted to desiredHeight.
        Finder listFinder = Find.ByType<ListView>();
        Finder inputFinder = Find.ByType<TextFormField>();
        tester.Tap(inputFinder);
        tester.EnterText(inputFinder, "a");
        tester.Pump();
        Size baseSize = tester.GetSize(listFinder);
        double resultingHeight = baseSize.Height;

        /// expected desired Height =150.0
        Assert.Equal(desiredHeight, resultingHeight);
    }

    [Fact(DisplayName = "The height of options shrinks to height of resulting items, if less than maxHeight")]
    public void TheHeightOfOptionsShrinksToHeightOfResultingItemsIfLessThanMaxHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Returns a Future with the height of the default [Autocomplete] options widget
        // after the provided text had been entered into the [Autocomplete] field.
        double GetDefaultOptionsHeight(FrameworkDartTester tester, string enteredText)
        {
            Finder listFinder = Find.ByType<ListView>();
            Finder inputFinder = Find.ByType<TextFormField>();
            var field = ((TextFormField)inputFinder.Evaluate().First().Widget);
            field.Controller!.Clear();
            tester.Tap(inputFinder);
            tester.EnterText(inputFinder, enteredText);
            tester.Pump();
            Size baseSize = tester.GetSize(listFinder);
            return baseSize.Height;
        }

        double maxOptionsHeight = 250.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsMaxHeight: maxOptionsHeight,
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        Finder listFinder = Find.ByType<ListView>();
        Finds.Nothing(listFinder);

        // Entering `a` returns 9 items(height > `maxOptionsHeight`) from the kOptions
        // so height gets restricted to `maxOptionsHeight =250`.
        double nineItemsHeight = GetDefaultOptionsHeight(tester, "a");
        Assert.Equal(maxOptionsHeight, nineItemsHeight);

        // Returns 2 Items (height < `maxOptionsHeight`)
        // so options height shrinks to 2 Items combined height.
        double twoItemsHeight = GetDefaultOptionsHeight(tester, "el");
        Assert.True(twoItemsHeight < maxOptionsHeight);

        // Returns 1 item (height < `maxOptionsHeight`) from `kOptions`
        // so options height shrinks to 1 items height.
        double oneItemsHeight = GetDefaultOptionsHeight(tester, "elep");
        Assert.True(oneItemsHeight < twoItemsHeight);
    }

    [Fact(DisplayName = "initialValue sets initial text field value")]
    public void InitialValueSetsInitialTextFieldValue()
    {
        using FrameworkDartTester tester = CreateTester();
        string lastSelection = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            initialValue: new TextEditingValue(text: "lem"),
            onSelected: selection =>
            {
                lastSelection = selection;
            },
            optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());
        Assert.Equal("lem", tester.Widget<TextFormField>(Find.ByType<TextFormField>()).Controller!.Text);

        // Focus the empty field. All the options are displayed.
        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        // Displays just one option ('lemur').
        Assert.Equal(1, list.SemanticChildCount);

        // Select a option. The options hide and the field updates to show the
        // selection.
        tester.Tap(Find.ByType<InkWell>().First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextFormField>());
        Finds.Nothing(Find.ByType<ListView>());
        var field = ((TextFormField)Find.ByType<TextFormField>().Evaluate().First().Widget);
        Assert.Equal("lemur", field.Controller!.Text);
        Assert.Equal("lemur", lastSelection);
    }

    private static void CheckOptionHighlight(FrameworkDartTester tester, string label, Color? color)
    {
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.Ancestor(
            matching: Find.ByType<Container>(),
            of: Find.Text(label)));
        if (color is not null)
        {
            // Check to see that the container is painted with the highlighted background color.
            PaintAssert.Paints(renderBox, PaintPattern.Paints.Rect(color: color));
        }
        else
        {
            // There should only be a paragraph painted.
            Assert.Equal(0, PaintRecording.Record(renderBox).CountCalls("onst Symbol('drawRect')"));
            PaintAssert.Paints(renderBox, PaintPattern.Paints.Paragraph());
        }
    }

    [Fact(DisplayName = "keyboard navigation of the options properly highlights the option")]
    public void KeyboardNavigationOfTheOptionsProperlyHighlightsTheOption()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xFF112233);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: highlightColor),
            home: new Scaffold(body: new Autocomplete<string>(optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        tester.Tap(Find.ByType<TextFormField>());
        tester.EnterText(Find.ByType<TextFormField>(), "el");
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(2, list.SemanticChildCount);

        // Initially the first option should be highlighted
        CheckOptionHighlight(tester, "chameleon", highlightColor);
        CheckOptionHighlight(tester, "elephant", null);

        // Move the selection down
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        // Highlight should be moved to the second item
        CheckOptionHighlight(tester, "chameleon", null);
        CheckOptionHighlight(tester, "elephant", highlightColor);
    }

    [Fact(DisplayName = "keyboard navigation keeps the highlighted option scrolled into view")]
    public void KeyboardNavigationKeepsTheHighlightedOptionScrolledIntoView()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xFF112233);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: highlightColor),
            home: new Scaffold(body: new Autocomplete<string>(optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        tester.Tap(Find.ByType<TextFormField>());
        tester.EnterText(Find.ByType<TextFormField>(), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(6, list.SemanticChildCount);

        Rect optionsGroupRect = tester.GetRect(Find.ByType<ListView>());
        double optionsGroupPadding = 16.0;

        // Highlighted item should be at the top.
        CheckOptionHighlight(tester, "chameleon", highlightColor);
        Assert.Equal(optionsGroupRect.Top + optionsGroupPadding, tester.GetTopLeft(Find.Text("chameleon")).Dy);

        // Move down the list of options.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Select 'elephant'.
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Select 'goose'.
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Select 'lemur'.
        tester.PumpAndSettle();

        // Highlighted item 'lemur' should be centered in the options popup.
        CheckOptionHighlight(tester, "lemur", highlightColor);
        Assert.Equal(optionsGroupRect.Center.Dy, tester.GetCenter(Find.Text("lemur")).Dy);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Select 'mouse'.
        tester.PumpAndSettle();

        CheckOptionHighlight(tester, "mouse", highlightColor);

        // First item should have scrolled off the top, and not be selected.
        Finds.Nothing(Find.Text("chameleon"));

        // The other items on screen should not be selected.
        CheckOptionHighlight(tester, "goose", null);
        CheckOptionHighlight(tester, "lemur", null);
        CheckOptionHighlight(tester, "northern white rhinoceros", null);
    }

    [Fact(DisplayName = "default (down)")]
    public void DefaultDown()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(optionsBuilder: _ => [
            "a"
        ]))));
        OptionsViewOpenDirection actual = tester.Widget<RawAutocomplete<string>>(
            Find.ByType<RawAutocomplete<string>>()).OptionsViewOpenDirection;
        Assert.Equal(OptionsViewOpenDirection.Down, actual);
    }

    [Fact(DisplayName = "down")]
    public void Down()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Autocomplete<string>(
            optionsViewOpenDirection: OptionsViewOpenDirection.Down,
            optionsBuilder: _ => ["a"]))));
        OptionsViewOpenDirection actual = tester.Widget<RawAutocomplete<string>>(
            Find.ByType<RawAutocomplete<string>>()).OptionsViewOpenDirection;
        Assert.Equal(OptionsViewOpenDirection.Down, actual);
    }

    [Fact(DisplayName = "up")]
    public void Up()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Autocomplete<string>(
            optionsViewOpenDirection: OptionsViewOpenDirection.Up,
            optionsBuilder: _ => ["aa"])))));
        OptionsViewOpenDirection actual = tester.Widget<RawAutocomplete<string>>(
            Find.ByType<RawAutocomplete<string>>()).OptionsViewOpenDirection;
        Assert.Equal(OptionsViewOpenDirection.Up, actual);

        tester.Tap(Find.ByType<RawAutocomplete<string>>());
        tester.EnterText(Find.ByType<RawAutocomplete<string>>(), "a");
        tester.Pump();
        Finds.OneWidget(Find.Text("aa").HitTestable());
    }

    [Fact(DisplayName = "automatic: open in the direction with more space")]
    public void AutomaticOpenInTheDirectionWithMoreSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var optionsKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        StateSetter setState = null!;
        Alignment alignment = Alignment.TopCenter;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setter) =>
        {
            setState = setter;
            return new Align(
                alignment: alignment,
                child: new Autocomplete<string>(
                    optionsViewOpenDirection: OptionsViewOpenDirection.MostSpace,
                    optionsBuilder: _ => ["a", "b", "c"],
                    fieldViewBuilder: (_, controller, focusNode, _) =>
                    {
                        return new TextField(key: fieldKey, controller: controller, focusNode: focusNode);
                    },
                    optionsViewBuilder: (_, _, options) =>
                    {
                        return new Material.Material(child: new ListView(
                            key: optionsKey,
                            children: options.Select<string, Text>(option => new Text(option)).ToList()));
                    }));
        }))));

        // Show the options. It should open downwards since there is more space.
        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();

        Near(tester.GetTopLeft(Find.ByKey(optionsKey)), tester.GetBottomLeft(Find.ByKey(fieldKey)));

        // Move the field to the bottom.
        setState(() =>
        {
            alignment = Alignment.BottomCenter;
        });
        tester.Pump();

        // The options should now open upwards, since there is more space above.
        Near(tester.GetBottomLeft(Find.ByKey(optionsKey)), tester.GetTopLeft(Find.ByKey(fieldKey)));

        // Move the field to the center.
        setState(() =>
        {
            alignment = Alignment.Center;
        });
        tester.Pump();

        // Show the options. It should open downwards since there is more space.
        Near(tester.GetTopLeft(Find.ByKey(optionsKey)), tester.GetBottomLeft(Find.ByKey(fieldKey)));
    }

    [Fact(DisplayName = "can jump to options that are not yet built")]
    public void CanJumpToOptionsThatAreNotYetBuilt()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xFF112233);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: highlightColor),
            home: new Scaffold(body: new Autocomplete<string>(optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));

        tester.Tap(Find.ByType<TextFormField>());
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>());
        var list = ((ListView)Find.ByType<ListView>().Evaluate().First().Widget);
        Assert.Equal(KOptions.Count, list.SemanticChildCount);

        Finder OptionFinder(int index)
        {
            return Find.Ancestor(matching: Find.ByType<Container>(), of: Find.Text(KOptions.ElementAt(index)));
        }

        Finds.OneWidget(OptionFinder(0));
        Finds.Nothing(OptionFinder(KOptions.Count - 1));

        // Jump to the bottom.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.PumpAndSettle();
        Finds.Nothing(OptionFinder(0));
        Finds.OneWidget(OptionFinder(KOptions.Count - 1));
        CheckOptionHighlight(tester, KOptions.Last(), highlightColor);

        // Jump to the top.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.PumpAndSettle();
        Finds.OneWidget(OptionFinder(0));
        Finds.Nothing(OptionFinder(KOptions.Count - 1));
        CheckOptionHighlight(tester, KOptions.First(), highlightColor);
    }

    [Fact(DisplayName = "passes textEditingController, focusNode to textEditingController, focusNode RawAutocomplete")]
    public void PassesTextEditingControllerFocusNodeToTextEditingControllerFocusNodeRawAutocomplete()
    {
        using FrameworkDartTester tester = CreateTester();
        var textEditingController = new TextEditingController();
        var focusNode = new FocusNode();
        AddTearDown(textEditingController.Dispose);
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new Autocomplete<string>(
            focusNode: focusNode,
            textEditingController: textEditingController,
            optionsBuilder: _ => ["a"])))));

        RawAutocomplete<string> rawAutocomplete = tester.Widget<RawAutocomplete<string>>(
            Find.ByType<RawAutocomplete<string>>());
        Assert.Equal(textEditingController, rawAutocomplete.TextEditingController);
        Assert.Equal(focusNode, rawAutocomplete.FocusNode);
    }

    [Fact(DisplayName = "when field scrolled offscreen, reshown selected value when scrolled back")]
    public void WhenFieldScrolledOffscreenReshownSelectedValueWhenScrolledBack()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        var textEditingController = new TextEditingController();
        var focusNode = new FocusNode();
        AddTearDown(textEditingController.Dispose);
        AddTearDown(focusNode.Dispose);
        AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ListView(
            controller: scrollController,
            children: [
                new Autocomplete<string>(
                    focusNode: focusNode,
                    textEditingController: textEditingController,
                    optionsBuilder: textEditingValue =>
                    {
                        return KOptions.Where(option =>
                        {
                            return option.Contains(textEditingValue.Text.ToLowerInvariant());
                        });
                    }),
                new SizedBox(height: 1000.0)
            ]))));

        /// Select an option.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        string textSelection = "chameleon";
        tester.Tap(Find.Text(textSelection));

        // Unfocus and scroll to deconstruct the widge
        var field = ((TextField)Find.ByType<TextField>().Evaluate().First().Widget);
        field.FocusNode?.Unfocus();
        scrollController.JumpTo(2000.0);
        tester.PumpAndSettle();

        /// Scroll to go back to the widget.
        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();

        /// Checks that the option selected is still present.
        var field2 = ((TextField)Find.ByType<TextField>().Evaluate().First().Widget);
        Assert.Equal(textSelection, field2.Controller!.Text);
    }

    [Fact(DisplayName = "Autocomplete suggestions are hit-tested before ListTiles")]
    public void AutocompleteSuggestionsAreHitTestedBeforeListTiles()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
            new Autocomplete<string>(optionsBuilder: textEditingValue =>
            {
                List<string> options = ["Apple", "Banana", "Cherry"];
                return options.Where(option => option.ToLowerInvariant().Contains(textEditingValue.Text));
            }),
            ..Enumerable.Range(0, 3).Select(i => new ListTile(title: new Text($"Item {i}"), onTap: () => { }))
        ]))));

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Finder cherryFinder = Find.Text("Cherry");
        Finds.OneWidget(cherryFinder);

        tester.Tap(cherryFinder);
        tester.Pump();

        Finds.OneWidget(Find.WidgetWithText<TextField>("Cherry"));
        semantics.Dispose();
    }

    [Fact(DisplayName = "autocomplete options have button semantics")]
    public void AutocompleteOptionsHaveButtonSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xFF112233);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: highlightColor),
            home: new Scaffold(body: new Autocomplete<string>(optionsBuilder: textEditingValue =>
            {
                return KOptions.Where(option =>
                {
                    return option.Contains(textEditingValue.Text.ToLowerInvariant());
                });
            }))));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        tester.EnterText(Find.ByType<TextField>(), "a");
        tester.Pump();
        ExpectSemantics(
            tester.GetSemantics(Find.Text("aardvark")),
            MatchesSemantics(
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                isSelected: true,
                hasTapAction: true,
                hasFocusAction: true,
                label: "aardvark"));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("bobcat")),
            MatchesSemantics(
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true,
                label: "bobcat"));
    }

    [Fact(DisplayName = "Same option in Autocomplete should be selectable again after text is cleared")]
    public void SameOptionInAutocompleteShouldBeSelectableAgainAfterTextIsCleared()
    {
        using FrameworkDartTester tester = CreateTester();
        var textCtrl = new TextEditingController();
        AddTearDown(textCtrl.Dispose);
        var textFocus = new FocusNode();
        AddTearDown(textFocus.Dispose);
        List<string> listItem = ["test", "abc", "dexter"];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Row(children: [
            new Expanded(child: new Autocomplete<string>(
                textEditingController: textCtrl,
                focusNode: textFocus,
                optionsBuilder: textEditingValue =>
                {
                    return listItem.Where(e => e.ToLowerInvariant().Contains(textEditingValue.Text.ToLowerInvariant()));
                })),
            new IconButton(
                key: new ValueKey<string>("clear"),
                onPressed: () =>
                {
                    textCtrl.Clear();
                },
                icon: new Icon(Icons.Add))
        ]))));

        // Open the popup menu.
        tester.EnterText(Find.ByType<TextField>(), "");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));

        // Select option 'test'
        tester.Tap(Find.Text("test"));
        tester.PumpAndSettle();
        Assert.Equal("test", textCtrl.Text);

        // Clear text using the icon button
        tester.Tap(Find.ByKey(new ValueKey<string>("clear")));
        textFocus.Unfocus();
        tester.PumpAndSettle();
        Assert.Equal("", textCtrl.Text);

        // Select 'test' again
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Finds.Widgets(Find.Text("test"));
        tester.Tap(Find.Text("test").Last);
        tester.PumpAndSettle();

        // The text field should be updated to 'test'.
        Assert.Equal("test", textCtrl.Text);
    }

    private sealed class User
    {
        public User(string email, string name)
        {
            Email = email;
            Name = name;
        }

        public string Email { get; }

        public string Name { get; }

        public override string ToString()
        {
            return $"{Name}, {Email}";
        }
    }
}
