using System.Collections;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/autocomplete_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AutocompleteDartParityTests
{
    private const double KMinInteractiveDimension = 48.0;

    private List<string> _kOptions =
    [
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
        "northern white rhinoceros",
    ];

    private List<User> _kOptionsUsers =
    [
        new User(name: "Alice", email: "alice@example.com"),
        new User(name: "Bob", email: "bob@example.com"),
        new User(name: "Charlie", email: "charlie123@gmail.com"),
    ];

    [Fact(DisplayName = "can filter and select a list of string options")]
    public void CanFilterAndSelectAListOfStringOptions()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        AutocompleteOnSelected<string> lastOnSelected = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Focus the empty field. All the options are displayed.
        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(_kOptions.Count, lastOptions.Count());

        // Enter text. The options are filtered by the text.
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Select an option. The options hide and the field updates to show the
        // selection.
        string selection = lastOptions.ElementAt(1);
        lastOnSelected(selection);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(selection, textEditingController.Text);

        // Modify the field text. The options appear again and are filtered.
        textEditingController.Value = new TextEditingValue(
            text: "e",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));
    }

    [Fact(DisplayName = "can split the field and options")]
    public void CanSplitTheFieldAndOptions()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        AutocompleteOnSelected<string> lastOnSelected = null!;

        var autocompleteKey = new LabeledGlobalKey<State>(null);
        var textEditingController = new TextEditingController();
        var focusNode = new FocusNode();
        tester.AddTearDown(textEditingController.Dispose);
        tester.AddTearDown(focusNode.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new TestTextField(
                    key: fieldKey,
                    controller: textEditingController,
                    focusNode: focusNode,
                    onSubmitted: value => RawAutocomplete<string>.OnFieldSubmitted(autocompleteKey)),
                new Expanded(child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new RawAutocomplete<string>(
                        key: autocompleteKey,
                        focusNode: focusNode,
                        textEditingController: textEditingController,
                        optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                            textEditingValue.Text.ToLowerInvariant())).ToList(),
                        optionsViewBuilder: (context, onSelected, options) =>
                        {
                            lastOptions = options;
                            lastOnSelected = onSelected;
                            return new ListView(
                                key: optionsKey,
                                children: options.Select(option => new GestureDetector(
                                    onTap: () => onSelected(option),
                                    child: new TestListTile(title: new Text(option)))).ToList());
                        }))),
            ])));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Focus the empty field. All the options are displayed.
        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(_kOptions.Count, lastOptions.Count());
        Assert.True(tester.GetSize(Find.ByKey(optionsKey)).Width > 0.0);

        // Enter text. The options are filtered by the text.
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Select an option. The options hide and the field updates to show the
        // selection.
        string selection = lastOptions.ElementAt(1);
        lastOnSelected(selection);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(selection, textEditingController.Text);

        // Modify the field text. The options appear again and are filtered.
        textEditingController.Value = new TextEditingValue(
            text: "e",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));
    }

    [Theory(DisplayName = "tapping on an option selects it (X)")]
    [InlineData(OptionsViewOpenDirection.Up)]
    [InlineData(OptionsViewOpenDirection.Down)]
    [InlineData(OptionsViewOpenDirection.MostSpace)]
    public void TappingOnAnOptionSelectsItX(OptionsViewOpenDirection openDirection)
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new SizedBox(height: 200.0),
                new RawAutocomplete<string>(
                    optionsViewOpenDirection: openDirection,
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                    {
                        focusNode = fieldFocusNode;
                        textEditingController = fieldTextEditingController;
                        return new TestTextField(
                            key: fieldKey,
                            focusNode: focusNode,
                            controller: textEditingController);
                    },
                    optionsViewBuilder: (context, onSelected, options) =>
                    {
                        lastOptions = options;
                        return ListView.Builder(
                            key: optionsKey,
                            padding: EdgeInsets.All(8.0),
                            itemCount: options.Count(),
                            itemBuilder: (context, index) =>
                            {
                                string option = options.ElementAt(index);
                                return new GestureDetector(
                                    onTap: () => onSelected(option),
                                    child: new TestListTile(title: new Text(option)));
                            });
                    }),
            ])));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Tap on the text field to open the options.
        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(_kOptions.Count, lastOptions.Count());

        tester.Tap(Find.Text(_kOptions[2]));
        tester.Pump();

        Finds.Nothing(Find.ByKey(optionsKey));

        Assert.Equal(_kOptions[2], textEditingController.Text);
    }

    [Theory(DisplayName = "when not enough room for options, options cover field (X)")]
    [InlineData(OptionsViewOpenDirection.Up)]
    [InlineData(OptionsViewOpenDirection.Down)]
    [InlineData(OptionsViewOpenDirection.MostSpace)]
    public void WhenNotEnoughRoomForOptionsOptionsCoverFieldX(OptionsViewOpenDirection openDirection)
    {
        using var tester = new FrameworkDartTester();
        const double padding = 32.0;
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        StateSetter setState = null!;
        Alignment alignment = Alignment.BottomCenter;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new Padding(
                insets: EdgeInsets.Symmetric(horizontal: padding),
                child: new Align(
                    alignment: alignment,
                    child: new RawAutocomplete<string>(
                        optionsViewOpenDirection: openDirection,
                        optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                            textEditingValue.Text.ToLowerInvariant())),
                        optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                            key: optionsKey,
                            padding: EdgeInsets.Zero,
                            shrinkWrap: true,
                            itemCount: options.Count(),
                            itemBuilder: (context, index) =>
                            {
                                string option = options.ElementAt(index);
                                return new OptionTile(
                                    onTap: () => onSelected(option),
                                    child: new Padding(insets: EdgeInsets.All(16.0), child: new Text(option)));
                            }),
                        fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                            key: fieldKey,
                            focusNode: focusNode,
                            controller: textEditingController))));
        })));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), "go");
        // 3 results.
        tester.Pump();

        switch (openDirection)
        {
            case OptionsViewOpenDirection.Up:
            {
                // Options are positioned and sized like normal.
                Finds.NWidgets(Find.ByType<OptionTile>(), 3);
                double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
                double topOfField = tester.GetTopLeft(Find.ByKey(fieldKey)).Dy;
                Assert.Equal(
                    new Offset(padding, topOfField - 3.0 * optionHeight),
                    tester.GetTopLeft(Find.ByType<OptionTile>().First));
                Assert.Equal(new Offset(padding, topOfField), tester.GetBottomLeft(Find.ByType<OptionTile>().At(2)));
                break;
            }
            case OptionsViewOpenDirection.Down:
            {
                Finds.NWidgets(Find.ByType<OptionTile>(), 1);
                Size optionsSize = tester.GetSize(Find.ByKey(optionsKey));
                Assert.Equal(KMinInteractiveDimension, optionsSize.Height);
                // Options are positioned as low as possible while still fitting on screen.
                double bottomOfField = tester.GetBottomLeft(Find.ByKey(optionsKey)).Dy;
                Assert.Equal(
                    new Offset(padding, bottomOfField - optionsSize.Height),
                    tester.GetTopLeft(Find.ByKey(optionsKey)));
                break;
            }
            case OptionsViewOpenDirection.MostSpace:
            {
                // Behaves like OptionsViewOpenDirection.up.
                Finds.NWidgets(Find.ByType<OptionTile>(), 3);
                double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
                double topOfField = tester.GetTopLeft(Find.ByKey(fieldKey)).Dy;
                Assert.Equal(
                    new Offset(padding, topOfField - 3.0 * optionHeight),
                    tester.GetTopLeft(Find.ByType<OptionTile>().First));
                Assert.Equal(new Offset(padding, topOfField), tester.GetBottomLeft(Find.ByType<OptionTile>().At(2)));
                break;
            }
        }

        setState(() => alignment = Alignment.TopCenter);

        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        switch (openDirection)
        {
            case OptionsViewOpenDirection.Up:
            {
                // Options are positioned as high as possible while still fitting on
                // the screen.
                Finds.NWidgets(Find.ByType<OptionTile>(), 1);
                Size optionsSize = tester.GetSize(Find.ByKey(optionsKey));
                Assert.Equal(KMinInteractiveDimension, optionsSize.Height);
                Assert.Equal(new Offset(padding, 0.0), tester.GetTopLeft(Find.ByKey(optionsKey)));
                Assert.Equal(new Offset(padding, optionsSize.Height), tester.GetBottomLeft(Find.ByKey(optionsKey)));
                break;
            }
            case OptionsViewOpenDirection.Down:
            {
                // Options are positioned and sized like normal.
                Finds.NWidgets(Find.ByType<OptionTile>(), 3);
                double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
                double bottomOfField = tester.GetBottomLeft(Find.ByKey(fieldKey)).Dy;
                Assert.Equal(new Offset(padding, bottomOfField), tester.GetTopLeft(Find.ByType<OptionTile>().First));
                Assert.Equal(
                    new Offset(padding, bottomOfField + 3.0 * optionHeight),
                    tester.GetBottomLeft(Find.ByType<OptionTile>().At(2)));
                break;
            }
            case OptionsViewOpenDirection.MostSpace:
            {
                // Behaves like OptionsViewOpenDirection.down.
                Finds.NWidgets(Find.ByType<OptionTile>(), 3);
                double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
                double bottomOfField = tester.GetBottomLeft(Find.ByKey(fieldKey)).Dy;
                Assert.Equal(new Offset(padding, bottomOfField), tester.GetTopLeft(Find.ByType<OptionTile>().First));
                Assert.Equal(
                    new Offset(padding, bottomOfField + 3.0 * optionHeight),
                    tester.GetBottomLeft(Find.ByType<OptionTile>().At(2)));
                break;
            }
        }
    }

    [Theory(DisplayName = "correct options alignment for RTL in direction X")]
    [InlineData(OptionsViewOpenDirection.Up)]
    [InlineData(OptionsViewOpenDirection.Down)]
    [InlineData(OptionsViewOpenDirection.MostSpace)]
    public void CorrectOptionsAlignmentForRTLInDirectionX(OptionsViewOpenDirection openDirection)
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        const double kOptionsWidth = 100.0;
        tester.PumpWidget(new TestWidgetsApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Padding(
                insets: EdgeInsets.Symmetric(horizontal: 32.0),
                child: new RawAutocomplete<string>(
                    optionsViewOpenDirection: openDirection,
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                        key: fieldKey,
                        focusNode: focusNode,
                        controller: textEditingController),
                    optionsViewBuilder: (context, onSelected, options) => new SizedBox(
                        width: kOptionsWidth,
                        key: optionsKey))))));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        RenderBox optionsBox = tester.RenderObject<RenderBox>(Find.ByKey(optionsKey));
        Assert.Equal(kOptionsWidth, optionsBox.Size.Width);
        Assert.Equal(tester.GetTopRight(Find.ByKey(fieldKey)).Dx, tester.GetTopRight(Find.ByKey(optionsKey)).Dx);
    }

    [Theory(DisplayName = "options width matches field width with open direction X")]
    [InlineData(OptionsViewOpenDirection.Up)]
    [InlineData(OptionsViewOpenDirection.Down)]
    [InlineData(OptionsViewOpenDirection.MostSpace)]
    public void OptionsWidthMatchesFieldWidthWithOpenDirectionX(OptionsViewOpenDirection openDirection)
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new TestWidgetsApp(home: new Padding(
            insets: EdgeInsets.Symmetric(horizontal: 32.0),
            child: new Center(child: new RawAutocomplete<string>(
                optionsViewOpenDirection: openDirection,
                optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant())),
                fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController),
                optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey))))));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        RenderBox fieldBox = tester.RenderObject<RenderBox>(Find.ByKey(fieldKey));
        RenderBox optionsBox = tester.RenderObject<RenderBox>(Find.ByKey(optionsKey));
        Assert.Equal(fieldBox.Size.Width, optionsBox.Size.Width);
        Assert.Equal(
            openDirection switch
            {
                OptionsViewOpenDirection.Down => tester.GetTopLeft(Find.ByKey(fieldKey)).Dy + fieldBox.Size.Height,
                OptionsViewOpenDirection.Up => tester.GetTopLeft(Find.ByKey(fieldKey)).Dy - optionsBox.Size.Height,
                OptionsViewOpenDirection.MostSpace => tester.GetTopLeft(Find.ByKey(fieldKey)).Dy
                    + fieldBox.Size.Height,
            },
            tester.GetTopLeft(Find.ByKey(optionsKey)).Dy);
    }

    [Fact(DisplayName = "can filter and select a list of custom User options")]
    public void CanFilterAndSelectAListOfCustomUserOptions()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<User> lastOptions = null!;
        AutocompleteOnSelected<User> lastOnSelected = null!;
        User lastUserSelected = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<User>(
            optionsBuilder: textEditingValue => _kOptionsUsers.Where(option => option.ToString().Contains(
                textEditingValue.Text.ToLowerInvariant())),
            onSelected: selected => lastUserSelected = selected,
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: fieldTextEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(
            text: "example",
            selection: new TextSelection(BaseOffset: 7, ExtentOffset: 7));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal(_kOptionsUsers[0], lastOptions.ElementAt(0));
        Assert.Equal(_kOptionsUsers[1], lastOptions.ElementAt(1));

        // Select an option. The options hide and onSelected is called.
        User selection = lastOptions.ElementAt(1);
        lastOnSelected(selection);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(selection, lastUserSelected);
        Assert.Equal(selection.ToString(), textEditingController.Text);

        // Modify the field text. The options appear again and are filtered, this
        // time by name instead of email.
        textEditingController.Value = new TextEditingValue(
            text: "B",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(1, lastOptions.Count());
        Assert.Equal(_kOptionsUsers[1], lastOptions.ElementAt(0));
    }

    [Fact(DisplayName = "can specify a custom display string for a list of custom User options")]
    public void CanSpecifyACustomDisplayStringForAListOfCustomUserOptions()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<User> lastOptions = null!;
        AutocompleteOnSelected<User> lastOnSelected = null!;
        User lastUserSelected = null!;
        string DisplayStringForOption(User option) => option.Name;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<User>(
            optionsBuilder: textEditingValue => _kOptionsUsers.Where(option => option.ToString().Contains(
                textEditingValue.Text.ToLowerInvariant())),
            displayStringForOption: DisplayStringForOption,
            onSelected: selected => lastUserSelected = selected,
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                textEditingController = fieldTextEditingController;
                focusNode = fieldFocusNode;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: fieldTextEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(
            text: "example",
            selection: new TextSelection(BaseOffset: 7, ExtentOffset: 7));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal(_kOptionsUsers[0], lastOptions.ElementAt(0));
        Assert.Equal(_kOptionsUsers[1], lastOptions.ElementAt(1));

        // Select an option. The options hide and onSelected is called. The field
        // has its text set to the selection's display string.
        User selection = lastOptions.ElementAt(1);
        lastOnSelected(selection);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(selection, lastUserSelected);
        Assert.Equal(selection.Name, textEditingController.Text);

        // Modify the field text. The options appear again and are filtered, this
        // time by name instead of email.
        textEditingController.Value = new TextEditingValue(
            text: "B",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(1, lastOptions.Count());
        Assert.Equal(_kOptionsUsers[1], lastOptions.ElementAt(0));
    }

    [Fact(DisplayName = "onFieldSubmitted selects the first option")]
    public void OnFieldSubmittedSelectsTheFirstOption()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        Action lastOnFieldSubmitted = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                textEditingController = fieldTextEditingController;
                focusNode = fieldFocusNode;
                lastOnFieldSubmitted = onFieldSubmitted;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: fieldTextEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Select the current string, as if the field was submitted. The options
        // hide and the field updates to show the selection.
        lastOnFieldSubmitted();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(lastOptions.ElementAt(0), textEditingController.Text);
    }

    [Fact(DisplayName = "optionsViewOpenDirection unset (default behavior): open downward")]
    public void UnsetDefaultBehaviorOpenDownward()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => ["a"],
            fieldViewBuilder: (context, controller, focusNode, onFieldSubmitted) => new TestTextField(
                controller: controller,
                focusNode: focusNode),
            optionsViewBuilder: (context, onSelected, options) => new Text("a")))));
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.Pump();
        DartMatchers.Near(tester.GetTopLeft(Find.Text("a")), tester.GetBottomLeft(Find.ByType<TestTextField>()));
    }

    [Fact(DisplayName = "optionsViewOpenDirection down: open downward")]
    public void DownOpenDownward()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawAutocomplete<string>(
            optionsViewOpenDirection: OptionsViewOpenDirection.Down,
            optionsBuilder: textEditingValue => ["a"],
            fieldViewBuilder: (context, controller, focusNode, onFieldSubmitted) => new TestTextField(
                controller: controller,
                focusNode: focusNode),
            optionsViewBuilder: (context, onSelected, options) => new Text("a")))));
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.Pump();
        DartMatchers.Near(tester.GetTopLeft(Find.Text("a")), tester.GetBottomLeft(Find.ByType<TestTextField>()));
    }

    [Fact(DisplayName = "optionsViewOpenDirection up: open upward")]
    public void UpOpenUpward()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawAutocomplete<string>(
            optionsViewOpenDirection: OptionsViewOpenDirection.Up,
            optionsBuilder: textEditingValue => ["a"],
            fieldViewBuilder: (context, controller, focusNode, onFieldSubmitted) => new TestTextField(
                controller: controller,
                focusNode: focusNode),
            optionsViewBuilder: (context, onSelected, options) => new Text("a")))));
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.Pump();
        DartMatchers.Near(tester.GetBottomLeft(Find.Text("a")), tester.GetTopLeft(Find.ByType<TestTextField>()));
    }

    [Fact(DisplayName = "optionsViewOpenDirection auto: open in the direction with more space")]
    public void AutoOpenInTheDirectionWithMoreSpace()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        StateSetter setState = null!;
        Alignment alignment = Alignment.TopCenter;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new Align(
                alignment: alignment,
                child: new RawAutocomplete<string>(
                    key: fieldKey,
                    optionsViewOpenDirection: OptionsViewOpenDirection.MostSpace,
                    optionsBuilder: textEditingValue => ["a", "b", "c"],
                    fieldViewBuilder: (context, controller, focusNode, onFieldSubmitted) => new TestTextField(
                        controller: controller,
                        focusNode: focusNode),
                    optionsViewBuilder: (context, onSelected, options) => new ListView(
                        key: optionsKey,
                        children: options.Select(option => new Text(option)).ToList())));
        })));

        // Show the options. It should open downwards since there is more space.
        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        DartMatchers.Near(tester.GetTopLeft(Find.ByKey(optionsKey)), tester.GetBottomLeft(Find.ByKey(fieldKey)));

        // Move the field to the bottom.
        setState(() => alignment = Alignment.BottomCenter);
        tester.Pump();

        // The options should now open upwards, since there is more space above.
        DartMatchers.Near(tester.GetBottomLeft(Find.ByKey(optionsKey)), tester.GetTopLeft(Find.ByKey(fieldKey)));
    }

    [Fact(DisplayName = "optionsViewOpenDirection fieldViewBuilder not passed down")]
    public void OptionsViewOpenDirectionFieldViewBuilderNotPassedDown()
    {
        using var tester = new FrameworkDartTester();
        var autocompleteKey = new LabeledGlobalKey<State>(null);
        var controller = new TextEditingController();
        tester.AddTearDown(controller.Dispose);
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            crossAxisAlignment: CrossAxisAlignment.Start,
            children:
            [
                new TestTextField(controller: controller, focusNode: focusNode),
                new RawAutocomplete<string>(
                    key: autocompleteKey,
                    textEditingController: controller,
                    focusNode: focusNode,
                    optionsViewOpenDirection: OptionsViewOpenDirection.Down,
                    optionsBuilder: textEditingValue => ["a"],
                    optionsViewBuilder: (context, onSelected, options) => new Text("a")),
            ])));
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.Pump();
        DartMatchers.Near(tester.GetTopLeft(Find.Text("a")), tester.GetBottomLeft(Find.ByKey(autocompleteKey)));
    }

    [Fact(DisplayName = "optionsViewOpenDirection fieldViewBuilder not passed up")]
    public void OptionsViewOpenDirectionFieldViewBuilderNotPassedUp()
    {
        using var tester = new FrameworkDartTester();
        var autocompleteKey = new LabeledGlobalKey<State>(null);
        var controller = new TextEditingController();
        tester.AddTearDown(controller.Dispose);
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            mainAxisAlignment: MainAxisAlignment.End,
            crossAxisAlignment: CrossAxisAlignment.Start,
            children:
            [
                new RawAutocomplete<string>(
                    key: autocompleteKey,
                    textEditingController: controller,
                    focusNode: focusNode,
                    optionsViewOpenDirection: OptionsViewOpenDirection.Up,
                    optionsBuilder: textEditingValue => ["a"],
                    optionsViewBuilder: (context, onSelected, options) => new Text("a")),
                new TestTextField(controller: controller, focusNode: focusNode),
            ])));
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.Pump();
        DartMatchers.Near(tester.GetBottomLeft(Find.Text("a")), tester.GetTopLeft(Find.ByKey(autocompleteKey)));
    }

    [Fact(DisplayName = "options follow field when it moves")]
    public void OptionsFollowFieldWhenItMoves()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        StateSetter setState = null!;
        Alignment alignment = Alignment.Center;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new Align(
                alignment: alignment,
                child: new RawAutocomplete<string>(
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                    {
                        focusNode = fieldFocusNode;
                        textEditingController = fieldTextEditingController;
                        return new TestTextField(
                            controller: fieldTextEditingController,
                            focusNode: focusNode,
                            key: fieldKey);
                    },
                    optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey)));
        })));

        // Field is shown but not options.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text to show the options.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Options are just below the field.
        Offset optionsTopLeft = tester.GetTopLeft(Find.ByKey(optionsKey));
        Offset fieldOffset = tester.GetTopLeft(Find.ByKey(fieldKey));
        Size fieldSize = tester.GetSize(Find.ByKey(fieldKey));
        Assert.Equal(fieldOffset.Dy + fieldSize.Height, optionsTopLeft.Dy);

        // Move the field (similar to as if the keyboard opened). The options move
        // to follow the field.
        setState(() => alignment = Alignment.TopCenter);
        tester.Pump();
        Offset fieldOffsetFrame1 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Offset optionsTopLeftOpenFrame1 = tester.GetTopLeft(Find.ByKey(optionsKey));

        Assert.True(fieldOffsetFrame1.Dy < fieldOffset.Dy);
        Assert.NotEqual(optionsTopLeft.Dy, optionsTopLeftOpenFrame1.Dy);
        Assert.Equal(fieldOffsetFrame1.Dy + fieldSize.Height, optionsTopLeftOpenFrame1.Dy);
    }

    [Fact(DisplayName = "options are shown one frame after tapping in field")]
    public void OptionsAreShownOneFrameAfterTappingInField()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopCenter,
            child: new RawAutocomplete<string>(
                optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant())),
                fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                    new TestTextField(
                    controller: fieldTextEditingController,
                    focusNode: fieldFocusNode,
                    key: fieldKey),
                optionsViewBuilder: (context, onSelected, options) => new ListView(
                    key: optionsKey,
                    children: options.Select(option => new Text(option)).ToList())))));

        // Field is shown but not options.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Finds.Nothing(Find.Text("aardvark"));

        // Tap to show the options.
        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Finds.OneWidget(Find.Text("aardvark"));
    }

    [Fact(DisplayName = "can prevent options from showing by returning an empty iterable")]
    public void CanPreventOptionsFromShowingByReturningAnEmptyIterable()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                if (textEditingValue.Text == "")
                {
                    return Enumerable.Empty<string>();
                }
                return _kOptions.Where(option => option.Contains(textEditingValue.Text.ToLowerInvariant()));
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: fieldTextEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Focus the empty field. The options are not displayed because
        // optionsBuilder returns nothing for an empty field query.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(selection: new TextSelection(
            BaseOffset: 0,
            ExtentOffset: 0));
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text. Now the options appear, filtered by the text.
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
    }

    [Fact(DisplayName = "can create a field outside of fieldViewBuilder")]
    public void CanCreateAFieldOutsideOfFieldViewBuilder()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        var autocompleteKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        var textEditingController = new TextEditingController();
        tester.AddTearDown(textEditingController.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new TestTextField(
                    key: fieldKey,
                    controller: textEditingController,
                    focusNode: focusNode,
                    onSubmitted: value => RawAutocomplete<string>.OnFieldSubmitted(autocompleteKey)),
                new Expanded(child: new RawAutocomplete<string>(
                    key: autocompleteKey,
                    focusNode: focusNode,
                    textEditingController: textEditingController,
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    optionsViewBuilder: (context, onSelected, options) =>
                    {
                        lastOptions = options;
                        return new Container(key: optionsKey);
                    })),
            ])));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Value = new TextEditingValue(
            text: "ele",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 3));
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Submit the field. The options hide and the field updates to show the
        // selection.
        tester.ShowKeyboard(Find.ByType<TestTextField>());
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(lastOptions.ElementAt(0), textEditingController.Text);
    }

    [Fact(DisplayName = "initialValue sets initial text field value")]
    public void InitialValueSetsInitialTextFieldValue()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        AutocompleteOnSelected<string> lastOnSelected = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            initialValue: new TextEditingValue(text: "lem"),
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        // The text editing controller value starts off with initialized value.
        Assert.Equal("lem", textEditingController.Text);

        // Focus the empty field. All the options are displayed.
        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal("lemur", lastOptions.ElementAt(0));

        // Select an option. The options hide and the field updates to show the
        // selection.
        string selection = lastOptions.ElementAt(0);
        lastOnSelected(selection);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(selection, textEditingController.Text);
    }

    [DebugOnlyFact(DisplayName = "initialValue cannot be defined if TextEditingController is defined")]
    public void InitialValueCannotBeDefinedIfTextEditingControllerIsDefined()
    {
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        var textEditingController = new TextEditingController();
        tester.AddTearDown(textEditingController.Dispose);

        Assert.ThrowsAny<AssertionError>(() => new RawAutocomplete<string>(
            focusNode: focusNode,
            initialValue: new TextEditingValue(text: "lemur"),
            textEditingController: textEditingController,
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            optionsViewBuilder: (context, onSelected, options) => new Container(),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                new TestTextField(
                focusNode: focusNode,
                controller: textEditingController)));
    }

    [Fact(DisplayName = "support asynchronous options builder")]
    public void SupportAsynchronousOptionsBuilder()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        IEnumerable<string>? lastOptions = null;
        TimeSpan? delay = null;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                IEnumerable<string> options = _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant()));
                if (delay == null)
                {
                    return Task.FromResult(options);
                }
                return Delayed(delay.Value, options);
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Enter text to build the options with delay.
        focusNode.RequestFocus();
        delay = TimeSpan.FromMilliseconds(500);
        tester.EnterText(Find.ByKey(fieldKey), "go");
        tester.PumpAndSettle();

        // The options have not yet been built.
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Null(lastOptions);

        // Await asynchronous options builder.
        tester.PumpAndSettle(delay.Value);
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal((string[])["dingo", "flamingo", "goose"], lastOptions);

        // Enter text to rebuild the options without delay.
        delay = null;
        tester.EnterText(Find.ByKey(fieldKey), "ngo");
        tester.Pump();
        Assert.Equal((string[])["dingo", "flamingo"], lastOptions);
    }

    [Fact(DisplayName = "can navigate options with the arrow keys")]
    public void CanNavigateOptionsWithTheArrowKeys()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        int lastHighlighted = default;
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController,
                    onSubmitted: value => onFieldSubmitted());
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastHighlighted = AutocompleteHighlightedOption.Of(context);
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Move the highlighted option to the second item 'elephant' and select it
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        // Can't use the key event for enter to submit to the text field using
        // the test framework, so this appears to be the equivalent.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal("elephant", textEditingController.Text);

        // Modify the field text. The options appear again and are filtered.
        focusNode.RequestFocus();
        textEditingController.Clear();
        tester.EnterText(Find.ByKey(fieldKey), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));

        // Selection does not wrap (going up).
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);

        // Selection does not wrap (going down).
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(1, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(2, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(3, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(4, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);
    }

    [Fact(DisplayName = "can jump to ends with keyboard")]
    public void CanJumpToEndsWithKeyboard()
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        int lastHighlighted = default;
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController,
                    onSubmitted: value => onFieldSubmitted());
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastHighlighted = AutocompleteHighlightedOption.Of(context);
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Clear();
        tester.EnterText(Find.ByKey(fieldKey), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));

        // Jump to the bottom.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);

        // Doesn't wrap down.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);

        // Jump to the top.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);

        // Doesn't wrap up.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);
    }

    [Fact(DisplayName = "can navigate with page up/down keys")]
    public void CanNavigateWithPageUpDownKeys()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        int lastHighlighted = default;
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController,
                    onSubmitted: value => onFieldSubmitted());
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastHighlighted = AutocompleteHighlightedOption.Of(context);
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        textEditingController.Clear();
        tester.EnterText(Find.ByKey(fieldKey), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));

        // Jump down. Stops at the bottom and doesn't wrap.
        tester.SendKeyEvent(LogicalKeyboardKey.PageDown);
        tester.Pump();
        Assert.Equal(4, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.PageDown);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.PageDown);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);

        // Jump to the bottom and then jump up a page.
        tester.SendKeyEvent(LogicalKeyboardKey.PageUp);
        tester.Pump();
        Assert.Equal(1, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.PageUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.PageUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);
    }

    [Fact(DisplayName = "can hide and show options with the keyboard")]
    public void CanHideAndShowOptionsWithTheKeyboard()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController,
                    onSubmitted: value => onFieldSubmitted());
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(2, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));

        // Hide the options.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Show the options again by pressing arrow keys
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        // Show the options again by re-focusing the field.
        focusNode.Unfocus();
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        // Show the options again by editing the text (but not when selecting text
        // or moving the caret).
        tester.EnterText(Find.ByKey(fieldKey), "elep");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
        textEditingController.Selection = TextSelection.FromPosition(new TextPosition(Offset: 3));
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "re-invokes DismissIntent if options not shown")]
    public void ReInvokesDismissIntentIfOptionsNotShown()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        bool wrappingActionInvoked = false;
        tester.PumpWidget(new TestWidgetsApp(home: new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(DismissIntent)] = new CallbackAction<DismissIntent>(
                    onInvoke: _ => wrappingActionInvoked = true),
            },
            child: new RawAutocomplete<string>(
                optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant())),
                fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                {
                    focusNode = fieldFocusNode;
                    return new TestTextField(
                        key: fieldKey,
                        focusNode: focusNode,
                        controller: fieldTextEditingController,
                        onSubmitted: value => onFieldSubmitted());
                },
                optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey)))));

        // Enter text to show options.
        focusNode.RequestFocus();
        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Hide the options.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.False(wrappingActionInvoked);

        // Ensure the wrapping Actions can receive the DismissIntent.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        Assert.True(wrappingActionInvoked);
    }

    [Fact(DisplayName = "optionsViewBuilders can use AutocompleteHighlightedOption to highlight selected option")]
    public void OptionsViewBuildersCanUseAutocompleteHighlightedOptionToHighlightSelectedOption()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        int lastHighlighted = default;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: focusNode,
                    controller: textEditingController,
                    onSubmitted: value => onFieldSubmitted());
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                lastHighlighted = AutocompleteHighlightedOption.Of(context);
                return new Container(key: optionsKey);
            })));

        // Enter text. The options are filtered by the text.
        focusNode.RequestFocus();
        tester.EnterText(Find.ByKey(fieldKey), "e");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(6, lastOptions.Count());
        Assert.Equal("chameleon", lastOptions.ElementAt(0));
        Assert.Equal("elephant", lastOptions.ElementAt(1));
        Assert.Equal("goose", lastOptions.ElementAt(2));
        Assert.Equal("lemur", lastOptions.ElementAt(3));
        Assert.Equal("mouse", lastOptions.ElementAt(4));
        Assert.Equal("northern white rhinoceros", lastOptions.ElementAt(5));

        // Move the highlighted option down and check the highlighted index
        Assert.Equal(0, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(1, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(2, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(3, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(4, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal(5, lastHighlighted);

        // And move it back up
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(4, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(3, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(2, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(1, lastHighlighted);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);

        // Arrow keys do not wrap.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal(0, lastHighlighted);
    }

    [Fact(DisplayName = "floating menu goes away on select")]
    public void FloatingMenuGoesAwayOnSelect()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/99749.
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        AutocompleteOnSelected<string> lastOnSelected = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                new TestTextField(
                key: fieldKey,
                focusNode: fieldFocusNode,
                controller: fieldTextEditingController),
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), _kOptions[0]);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Pretend that the only option is selected. This does not change the
        // text in the text field.
        lastOnSelected(_kOptions[0]);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "options width matches field width after rebuilding")]
    public void OptionsWidthMatchesFieldWidthAfterRebuilding()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        StateSetter setState = null!;
        double width = 100.0;

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Padding(
                insets: EdgeInsets.Symmetric(horizontal: 32.0),
                child: new StatefulBuilder(builder: (context, localStateSetter) =>
                {
                    setState = localStateSetter;
                    return new SizedBox(
                        width: width,
                        child: new RawAutocomplete<string>(
                            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                                textEditingValue.Text.ToLowerInvariant())),
                            optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey),
                            fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) =>
                                new TestTextField(
                                key: fieldKey,
                                focusNode: focusNode,
                                controller: textEditingController)));
                })))));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        RenderBox fieldBox = tester.RenderObject<RenderBox>(Find.ByKey(fieldKey));
        Assert.Equal(100.0, fieldBox.Size.Width);

        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        RenderBox optionsBox = tester.RenderObject<RenderBox>(Find.ByKey(optionsKey));
        Assert.Equal(100.0, optionsBox.Size.Width);

        setState(() => width = 200.0);
        tester.Pump();

        // The options width changes to match the field width.
        Assert.Equal(200.0, fieldBox.Size.Width);
        Assert.Equal(200.0, optionsBox.Size.Width);
    }

    [Fact(DisplayName = "options width matches field width after changing")]
    public void OptionsWidthMatchesFieldWidthAfterChanging()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        StateSetter setState = null!;
        double width = 100.0;

        var autocomplete = new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey),
            fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) =>
                new StatefulBuilder(builder: (context, localStateSetter) =>
            {
                setState = localStateSetter;
                return new SizedBox(
                    width: width,
                    child: new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController));
            }));

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Padding(insets: EdgeInsets.Symmetric(horizontal: 32.0), child: autocomplete))));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        RenderBox fieldBox = tester.RenderObject<RenderBox>(Find.ByKey(fieldKey));
        Assert.Equal(100.0, fieldBox.Size.Width);

        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        RenderBox optionsBox = tester.RenderObject<RenderBox>(Find.ByKey(optionsKey));
        Assert.Equal(100.0, fieldBox.Size.Width);
        Assert.Equal(100.0, optionsBox.Size.Width);

        setState(() => width = 200.0);
        tester.Pump();

        // The options width changes to match the field width.
        Assert.Equal(200.0, fieldBox.Size.Width);
        Assert.Equal(200.0, optionsBox.Size.Width);
    }

    private void PumpRawAutocomplete(
        FrameworkDartTester tester,
        GlobalKey? fieldKey = null,
        GlobalKey? optionsKey = null,
        OptionsViewOpenDirection optionsViewOpenDirection = OptionsViewOpenDirection.Down,
        Alignment? alignment = null)
    {
        Alignment effectiveAlignment = alignment ?? Alignment.TopLeft;
        tester.PumpWidget(new TestWidgetsApp(home: new Padding(
            insets: EdgeInsets.Symmetric(horizontal: 32.0),
            child: new Align(
                alignment: effectiveAlignment,
                child: new RawAutocomplete<string>(
                    optionsViewOpenDirection: optionsViewOpenDirection,
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                        key: optionsKey,
                        padding: EdgeInsets.Zero,
                        shrinkWrap: true,
                        itemCount: options.Count(),
                        itemBuilder: (context, index) =>
                        {
                            string option = options.ElementAt(index);
                            return new OptionTile(
                                onTap: () => onSelected(option),
                                child: new Padding(insets: EdgeInsets.All(16.0), child: new Text(option)));
                        }),
                    fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                        key: fieldKey,
                        focusNode: focusNode,
                        controller: textEditingController))))));
    }

    [Fact(DisplayName = "screen size options when screen changes landscape to portrait")]
    public void OptionsWhenScreenChangesLandscapeToPortrait()
    {
        using var tester = new FrameworkDartTester();
        // Start with a portrait-sized window, with enough space for all of the
        // options.
        var wideWindowSize = new Size(1920.0, 1080.0);
        tester.View.PhysicalSize = wideWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);

        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        PumpRawAutocomplete(tester, fieldKey: fieldKey, optionsKey: optionsKey);

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Finds.NWidgets(Find.ByType<OptionTile>(), _kOptions.Count);

        Size fieldSize1 = tester.GetSize(Find.ByKey(fieldKey));
        Offset optionsTopLeft1 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Assert.Equal(
            new Offset(
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dx,
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dy + fieldSize1.Height),
            optionsTopLeft1);
        Offset optionsBottomRight1 = tester.GetBottomRight(Find.ByKey(optionsKey));
        double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
        Assert.Equal(
            new Offset(
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dx + fieldSize1.Width,
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dy + fieldSize1.Height + optionHeight * _kOptions.Count),
            optionsBottomRight1);

        // Change the screen size to portrait.
        var narrowWindowSize = new Size(1070.0, 1770.0);
        tester.View.PhysicalSize = narrowWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.NWidgets(Find.ByType<OptionTile>(), _kOptions.Count);
        Assert.Equal(optionsTopLeft1, tester.GetTopLeft(Find.ByKey(optionsKey)));
        Size fieldSize2 = tester.GetSize(Find.ByKey(fieldKey));
        Assert.True(fieldSize1.Width > fieldSize2.Width);
        Assert.Equal(fieldSize2.Height, fieldSize1.Height);
        Offset optionsBottomRight2 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Offset fieldTopLeft2 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.True(optionsBottomRight2.Dx < optionsBottomRight1.Dx);
        Assert.Equal(optionsBottomRight1.Dy, optionsBottomRight2.Dy);
        Assert.Equal(
            new Offset(
                fieldTopLeft2.Dx + fieldSize2.Width,
                fieldTopLeft2.Dy + fieldSize2.Height + optionHeight * _kOptions.Count),
            optionsBottomRight2);
    }

    [Fact(DisplayName = "screen size options when screen changes portrait to landscape and overflows")]
    public void OptionsWhenScreenChangesPortraitToLandscapeAndOverflows()
    {
        using var tester = new FrameworkDartTester();
        // Start with a portrait-sized window, with enough space for all of the
        // options.
        var narrowWindowSize = new Size(1070.0, 1770.0);
        tester.View.PhysicalSize = narrowWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);

        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        PumpRawAutocomplete(tester, fieldKey: fieldKey, optionsKey: optionsKey);

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));
        Finds.NWidgets(Find.ByType<OptionTile>(), _kOptions.Count);

        Size fieldSize1 = tester.GetSize(Find.ByKey(fieldKey));
        Offset optionsTopLeft1 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Assert.Equal(
            new Offset(
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dx,
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dy + fieldSize1.Height),
            optionsTopLeft1);
        Offset optionsBottomRight1 = tester.GetBottomRight(Find.ByKey(optionsKey));
        double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
        Assert.Equal(
            new Offset(
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dx + fieldSize1.Width,
                tester.GetTopLeft(Find.ByKey(fieldKey)).Dy + fieldSize1.Height + optionHeight * _kOptions.Count),
            optionsBottomRight1);

        // Change the screen size to landscape where the options can't all fit on
        // the screen.
        var wideWindowSize = new Size(1920.0, 580.0);
        tester.View.PhysicalSize = wideWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));

        int visibleOptions = (int)Math.Floor((wideWindowSize.Height / optionHeight));
        Assert.True(visibleOptions < _kOptions.Count);
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions);
        Assert.Equal(optionsTopLeft1, tester.GetTopLeft(Find.ByKey(optionsKey)));
        Size fieldSize2 = tester.GetSize(Find.ByKey(fieldKey));
        Assert.True(fieldSize1.Width < fieldSize2.Width);
        Assert.Equal(fieldSize2.Height, fieldSize1.Height);
        Offset optionsBottomRight2 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Offset fieldTopLeft2 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.True(optionsBottomRight2.Dx > optionsBottomRight1.Dx);
        Assert.True(optionsBottomRight2.Dy < optionsBottomRight1.Dy);
        Assert.Equal(new Offset(fieldTopLeft2.Dx + fieldSize2.Width, wideWindowSize.Height), optionsBottomRight2);
    }

    [Fact(DisplayName = "screen size screen changes portrait to landscape and overflows")]
    public void ScreenChangesPortraitToLandscapeAndOverflows()
    {
        using var tester = new FrameworkDartTester();
        // Start with a portrait-sized window, with enough space for all of the
        // options.
        var narrowWindowSize = new Size(1070.0, 1770.0);
        tester.View.PhysicalSize = narrowWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);

        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        PumpRawAutocomplete(tester, fieldKey: fieldKey, optionsKey: optionsKey);

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
        double optionsHeight1 = tester.GetSize(Find.ByKey(optionsKey)).Height;
        int visibleOptions1 = (int)Math.Ceiling((optionsHeight1 / optionHeight));
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions1);
        Size fieldSize1 = tester.GetSize(Find.ByKey(fieldKey));
        Offset optionsTopLeft1 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Offset fieldTopLeft1 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.Equal(new Offset(fieldTopLeft1.Dx, fieldTopLeft1.Dy + fieldSize1.Height), optionsTopLeft1);
        Offset optionsBottomRight1 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Assert.Equal(
            new Offset(fieldTopLeft1.Dx + fieldSize1.Width, fieldTopLeft1.Dy + fieldSize1.Height + optionsHeight1),
            optionsBottomRight1);

        // Change the screen size to landscape where the options can't all fit on
        // the screen.
        var wideWindowSize = new Size(1920.0, 580.0);
        tester.View.PhysicalSize = wideWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));

        double optionsHeight2 = tester.GetSize(Find.ByKey(optionsKey)).Height;
        int visibleOptions2 = (int)Math.Ceiling((optionsHeight2 / optionHeight));
        Assert.True(visibleOptions2 < _kOptions.Count);
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions2);
        Offset optionsTopLeft2 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Assert.Equal(optionsTopLeft1, optionsTopLeft2);
        Size fieldSize2 = tester.GetSize(Find.ByKey(fieldKey));
        Assert.True(fieldSize1.Width < fieldSize2.Width);
        Assert.Equal(fieldSize2.Height, fieldSize1.Height);
        Offset optionsBottomRight2 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Offset fieldTopLeft2 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.True(optionsBottomRight2.Dx > optionsBottomRight1.Dx);
        Assert.Equal(new Offset(fieldTopLeft2.Dx + fieldSize2.Width, wideWindowSize.Height), optionsBottomRight2);

        // Shrink the screen further so that the options become smaller than
        // _kMinInteractiveDimension and move to overlap the field.
        var shortWindowSize = new Size(1920.0, 48.0);
        tester.View.PhysicalSize = shortWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));

        const int visibleOptions3 = 1;
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions3);
        Offset optionsTopLeft3 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Assert.Equal(optionsTopLeft1.Dx, optionsTopLeft3.Dx);
        // The options have moved up, overlapping the field, to still be able to
        // show _kMinInteractiveDimension.
        Assert.True(optionsTopLeft3.Dy < optionsTopLeft1.Dy);
        Size fieldSize3 = tester.GetSize(Find.ByKey(fieldKey));
        Offset fieldTopLeft3 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.True(optionsTopLeft3.Dy < fieldTopLeft3.Dy + fieldSize3.Height);
        Assert.Equal(fieldSize2.Width, fieldSize3.Width);
        Assert.Equal(fieldSize3.Height, fieldSize1.Height);
        Offset optionsBottomRight3 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Assert.True(optionsBottomRight3.Dx > optionsBottomRight1.Dx);
        Assert.Equal(new Offset(fieldTopLeft3.Dx + fieldSize3.Width, shortWindowSize.Height), optionsBottomRight3);
    }

    [Fact(DisplayName = "screen size when opening up screen changes portrait to landscape and overflows")]
    public void WhenOpeningUpScreenChangesPortraitToLandscapeAndOverflows()
    {
        using var tester = new FrameworkDartTester();
        // Start with a portrait-sized window, with enough space for all of the
        // options.
        var narrowWindowSize = new Size(1070.0, 1770.0);
        tester.View.PhysicalSize = narrowWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);

        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);

        PumpRawAutocomplete(
            tester,
            fieldKey: fieldKey,
            optionsKey: optionsKey,
            optionsViewOpenDirection: OptionsViewOpenDirection.Up,
            alignment: Alignment.Center);

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByType<TestTextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        double optionHeight = tester.GetSize(Find.ByType<OptionTile>().First).Height;
        double optionsHeight1 = tester.GetSize(Find.ByKey(optionsKey)).Height;
        int visibleOptions1 = (int)Math.Ceiling((optionsHeight1 / optionHeight));
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions1);
        Size fieldSize1 = tester.GetSize(Find.ByKey(fieldKey));
        Offset optionsTopLeft1 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Offset fieldTopLeft1 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.Equal(new Offset(fieldTopLeft1.Dx, fieldTopLeft1.Dy - optionsHeight1), optionsTopLeft1);
        Assert.True(optionsTopLeft1.Dy > 0.0);
        Offset optionsBottomRight1 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Assert.Equal(new Offset(fieldTopLeft1.Dx + fieldSize1.Width, fieldTopLeft1.Dy), optionsBottomRight1);

        // Change the screen size to landscape where the options can't all fit on
        // the screen.
        var wideWindowSize = new Size(1920.0, 580.0);
        tester.View.PhysicalSize = wideWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(fieldKey));

        double optionsHeight2 = tester.GetSize(Find.ByKey(optionsKey)).Height;
        Assert.True(optionsHeight2 < optionsHeight1);
        int visibleOptions2 = (int)Math.Ceiling((optionsHeight2 / optionHeight));
        Assert.True(visibleOptions2 < visibleOptions1);
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions2);
        Offset optionsTopLeft2 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Offset fieldTopLeft2 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.Equal(new Offset(optionsTopLeft1.Dx, fieldTopLeft2.Dy - optionsHeight2), optionsTopLeft2);
        Size fieldSize2 = tester.GetSize(Find.ByKey(fieldKey));
        Assert.True(fieldSize1.Width < fieldSize2.Width);
        Assert.Equal(fieldSize2.Height, fieldSize1.Height);
        Offset optionsBottomRight2 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Assert.True(optionsBottomRight2.Dx > optionsBottomRight1.Dx);
        Assert.Equal(new Offset(fieldTopLeft2.Dx + fieldSize2.Width, fieldTopLeft2.Dy), optionsBottomRight2);

        // Shrink the screen further so that the options become smaller than
        // _kMinInteractiveDimension and move to overlap the field.
        var shortWindowSize = new Size(1920.0, 90.0);
        tester.View.PhysicalSize = shortWindowSize;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        const int visibleOptions3 = 1;
        Finds.NWidgets(Find.ByType<OptionTile>(), visibleOptions3);
        Offset optionsTopLeft3 = tester.GetTopLeft(Find.ByKey(optionsKey));
        Assert.Equal(optionsTopLeft1.Dx, optionsTopLeft3.Dx);
        // The options have moved down, overlapping the field, to still be able to
        // show _kMinInteractiveDimension.
        Assert.True(optionsTopLeft3.Dy < optionsTopLeft1.Dy);
        Size fieldSize3 = tester.GetSize(Find.ByKey(fieldKey));
        Offset fieldTopLeft3 = tester.GetTopLeft(Find.ByKey(fieldKey));
        Assert.True(optionsTopLeft3.Dy < fieldTopLeft3.Dy + fieldSize3.Height);
        Assert.Equal(fieldSize2.Width, fieldSize3.Width);
        Assert.Equal(fieldSize3.Height, fieldSize1.Height);
        Offset optionsBottomRight3 = tester.GetBottomRight(Find.ByKey(optionsKey));
        Assert.True(optionsBottomRight3.Dx > optionsBottomRight1.Dx);
        Assert.True(optionsBottomRight3.Dy > fieldTopLeft3.Dy);
        Assert.Equal(fieldTopLeft3.Dx + fieldSize3.Width, optionsBottomRight3.Dx);
    }

    [Theory(DisplayName =
        "when field scrolled offscreen, options are hidden and not reshown when scrolled back on desktop and web")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenFieldScrolledOffscreenOptionsAreHiddenAndNotReshownWhenScrolledBackOnDesktop(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new ListView(
            controller: scrollController,
            children:
            [
                new SizedBox(height: 1000.0),
                new RawAutocomplete<string>(
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                        key: optionsKey,
                        padding: EdgeInsets.Zero,
                        shrinkWrap: true,
                        itemCount: options.Count(),
                        itemBuilder: (context, index) =>
                        {
                            string option = options.ElementAt(index);
                            return new OptionTile(
                                onTap: () => onSelected(option),
                                child: new Padding(insets: EdgeInsets.All(16.0), child: new Text(option)));
                        }),
                    fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                        key: fieldKey,
                        focusNode: focusNode,
                        controller: textEditingController)),
                new SizedBox(height: 1000.0),
            ])));

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.ScrollUntilVisible(Find.ByKey(fieldKey), 500.0);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Jump to the beginning. The field is off screen and the options are not
        // showing either.
        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Scroll back to the field and ensure it is visible.
        tester.ScrollUntilVisible(Find.ByKey(fieldKey), 500.0);
        tester.PumpAndSettle();

        // The options are no longer visible on desktop and web.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Jump to the end. The field is hidden again.
        scrollController.JumpTo(2000.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
    }

    [Theory(DisplayName = "when field scrolled offscreen, options are hidden and reshown when scrolled back on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenFieldScrolledOffscreenOptionsAreHiddenAndReshownWhenScrolledBackOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new ListView(
            controller: scrollController,
            children:
            [
                new SizedBox(height: 1000.0),
                new RawAutocomplete<string>(
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                        key: optionsKey,
                        padding: EdgeInsets.Zero,
                        shrinkWrap: true,
                        itemCount: options.Count(),
                        itemBuilder: (context, index) =>
                        {
                            string option = options.ElementAt(index);
                            return new OptionTile(
                                onTap: () => onSelected(option),
                                child: new Padding(insets: EdgeInsets.All(16.0), child: new Text(option)));
                        }),
                    fieldViewBuilder: (context, textEditingController, focusNode, onSubmitted) => new TestTextField(
                        key: fieldKey,
                        focusNode: focusNode,
                        controller: textEditingController)),
                new SizedBox(height: 1000.0),
            ])));

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.ScrollUntilVisible(Find.ByKey(fieldKey), 500.0);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Jump to the beginning. The field is off screen and the options are not
        // showing either.
        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        // Scroll back to the field and ensure it is visible.
        tester.ScrollUntilVisible(Find.ByKey(fieldKey), 500.0);
        tester.PumpAndSettle();

        // The options remain visible on mobile, but not on web.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Jump to the end. The field is hidden again.
        scrollController.JumpTo(2000.0);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "can prevent older optionsBuilder results from replacing the new ones")]
    public void CanPreventOlderOptionsBuilderResultsFromReplacingTheNewOnes()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        IEnumerable<string>? lastOptions = null;
        TimeSpan? delay = null;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                IEnumerable<string> options = _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant()));
                if (delay == null)
                {
                    return Task.FromResult(options);
                }
                return Delayed(delay.Value, options);
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        var longRequestDelay = TimeSpan.FromMilliseconds(5000);
        var shortRequestDelay = TimeSpan.FromMilliseconds(1000);
        focusNode.RequestFocus();

        // Enter the first letter.
        delay = longRequestDelay;
        tester.EnterText(Find.ByKey(fieldKey), "c");
        tester.Pump();
        Assert.Null(lastOptions);

        // Enter the second letter which resolves faster.
        delay = shortRequestDelay;
        tester.EnterText(Find.ByKey(fieldKey), "ch");
        tester.Pump();
        Assert.Null(lastOptions);

        // Wait for the short request to resolve.
        tester.Pump(shortRequestDelay);

        // lastOptions must contain results from the last request.
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal((string[])["chameleon"], lastOptions);

        // Wait for the last timer to finish.
        tester.Pump(longRequestDelay - shortRequestDelay);
        Assert.Equal((string[])["chameleon"], lastOptions);
    }

    [Fact(DisplayName = "updates result only from the last call made to optionsBuilder")]
    public void UpdatesResultOnlyFromTheLastCallMadeToOptionsBuilder()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        IEnumerable<string>? lastOptions = null;
        TimeSpan? delay = null;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                IEnumerable<string> options = _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant()));
                if (delay == null)
                {
                    return Task.FromResult(options);
                }
                return Delayed(delay.Value, options);
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        focusNode.RequestFocus();
        var firstRequestDelay = TimeSpan.FromMilliseconds(1000);
        var secondRequestDelay = TimeSpan.FromMilliseconds(2000);
        var thirdRequestDelay = TimeSpan.FromMilliseconds(3000);

        // Enter the first letter.
        delay = firstRequestDelay;
        tester.EnterText(Find.ByKey(fieldKey), "l");
        tester.Pump();
        Assert.Null(lastOptions);

        // Enter the second letter which resolves slower.
        delay = secondRequestDelay;
        tester.EnterText(Find.ByKey(fieldKey), "le");
        tester.Pump();
        Assert.Null(lastOptions);

        // Enter the third letter which resolves the slowest.
        delay = thirdRequestDelay;
        tester.EnterText(Find.ByKey(fieldKey), "lem");
        tester.Pump();
        Assert.Null(lastOptions);

        // lastOptions should get updated only from the last request.
        tester.Pump(firstRequestDelay);
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Null(lastOptions);

        tester.Pump(secondRequestDelay - firstRequestDelay);
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Null(lastOptions);

        tester.Pump(thirdRequestDelay - secondRequestDelay);
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal((string[])["lemur"], lastOptions);
    }

    [Fact(DisplayName = "update options view when field input changes return to the starting keyword")]
    public void UpdateOptionsViewWhenFieldInputChangesReturnToTheStartingKeyword()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        IEnumerable<string>? lastOptions = null;
        var delay = TimeSpan.FromMilliseconds(100);

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                IEnumerable<string> options = _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant()));
                return Delayed(delay, options);
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        // Setup starting point.
        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.Pump(delay);
        Assert.Equal((string[])["chameleon", "elephant"], lastOptions);
        Finds.OneWidget(Find.ByKey(optionsKey));

        // Hide options.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        // Enter another letter and then immediately erase it.
        tester.EnterText(Find.ByKey(fieldKey), "eleo");
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.Pump(delay);
        Assert.Equal((string[])["chameleon", "elephant"], lastOptions);

        // Options dropdown should be visible after the last optionsBuilder
        // call is resolved.
        Finds.OneWidget(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "optionsBuilder does not have to be a pure function")]
    public void OptionsBuilderDoesNotHaveToBeAPureFunction()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        IEnumerable<string>? lastOptions = null;
        var delay = TimeSpan.FromMilliseconds(100);

        // This is used to tell optionsBuilder to return something different after
        // being called with "ele" the second time. I.e. it is not a pure function.
        int timesOptionsBuilderCalledWithEle = 0;
        IEnumerable<string> altEleOptions = ["something new and crazy for ele!"];

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue =>
            {
                if (textEditingValue.Text == "ele")
                {
                    timesOptionsBuilderCalledWithEle += 1;
                    if (timesOptionsBuilderCalledWithEle > 1)
                    {
                        return Delayed(delay, altEleOptions);
                    }
                }
                IEnumerable<string> options = _kOptions.Where(option => option.Contains(
                    textEditingValue.Text.ToLowerInvariant()));
                return Delayed(delay, options);
            },
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.Pump(delay);
        Assert.Equal((string[])["chameleon", "elephant"], lastOptions);
        Finds.OneWidget(Find.ByKey(optionsKey));

        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), "eleo");
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), "ele");
        tester.Pump(delay);
        Assert.Equal(altEleOptions, lastOptions);
        Finds.OneWidget(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "Autocomplete Semantics announcement")]
    public void AutocompleteSemanticsAnnouncement()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        var localizations = new DefaultWidgetsLocalizations();

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOptions = options;
                return new Container(key: optionsKey);
            })));

        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        Assert.Empty(tester.TakeAnnouncements());

        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(_kOptions.Count, lastOptions.Count());
        Assert.Equal(localizations.SearchResultsFound, tester.TakeAnnouncements()[0].Message);

        tester.EnterText(Find.ByKey(fieldKey), "a");
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.True(lastOptions.Count() > 0);
        Assert.Empty(tester.TakeAnnouncements());

        tester.EnterText(Find.ByKey(fieldKey), "zzzz");
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));
        Assert.Equal(localizations.NoResultsFound, tester.TakeAnnouncements()[0].Message);

        handle.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Autocomplete reports error when SemanticsService.sendAnnouncement fails")]
    public void AutocompleteReportsErrorWhenSemanticsServiceSendAnnouncementFails()
    {
        using var tester = new FrameworkDartTester();
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.MacOS);
        SemanticsHandle handle = tester.EnsureSemantics();
        var fieldKey = new LabeledGlobalKey<State>(null);
        var optionsKey = new LabeledGlobalKey<State>(null);
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? originalOnError = FlutterError.OnError;
        FlutterError.OnError = details =>
        {
            string contextStr = details.Context?.ToString() ?? "";
            if (contextStr.Contains("while sending semantics announcement"))
            {
                errors.Add(details);
                return;
            }
            originalOnError?.Invoke(details);
        };
        tester.AddTearDown(() =>
        {
            FlutterError.OnError = originalOnError;
            tester.Binding.SetMockMessageHandler(
                SystemChannels.Accessibility.Name,
                null);
        });

        tester.Binding.SetMockMessageHandler(
            SystemChannels.Accessibility.Name,
            message =>
            {
                var codec = new StandardMessageCodec();
                object? decoded = codec.DecodeMessage(message);
                if (decoded is IDictionary map && Equals(map["type"], "announce"))
                {
                    var data = new ByteData(1);
                    data.Buffer[0] = 255; // Invalid type byte
                    return Task.FromResult<ByteData?>(data);
                }
                return Task.FromResult<ByteData?>(null);
            });

        var entry = new OverlayEntry(builder: context => new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                textEditingController = fieldTextEditingController;
                return new TestTextField(key: fieldKey, focusNode: focusNode, controller: textEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) => new Container(key: optionsKey)));
        tester.AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Overlay(initialEntries: [entry]))));

        focusNode.RequestFocus();
        tester.Pump();

        Assert.NotEmpty(errors);
        bool hasAnnouncementError = errors.Any(
            e => e.Exception.ToString()!.Contains("FormatException")
                && e.Context!.ToString().Contains("while sending semantics announcement"));
        Assert.True(hasAnnouncementError);

        handle.Dispose();
    }

    [Fact(DisplayName = "Autocomplete Semantics announce in multi-view")]
    public void AutocompleteSemanticsAnnounceInMultiView()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var optionsKey = new LabeledGlobalKey<State>(null);
        IEnumerable<string> lastOptions = null!;
        FocusNode focusNode = null!;
        TextEditingController textEditingController = null!;
        var localizations = new DefaultWidgetsLocalizations();
        const int viewId = 1;

        tester.PumpWidget(new ViewAnchor(
            view: new View(
                view: FakeView.Create(tester.View, viewId: viewId),
                child: new TestWidgetsApp(home: new RawAutocomplete<string>(
                    optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                        textEditingValue.Text.ToLowerInvariant())),
                    fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                    {
                        focusNode = fieldFocusNode;
                        textEditingController = fieldTextEditingController;
                        return new TestTextField(focusNode: focusNode, controller: textEditingController);
                    },
                    optionsViewBuilder: (context, onSelected, options) =>
                    {
                        lastOptions = options;
                        return new Container(key: optionsKey);
                    }))),
            child: new SizedBox()));

        Finds.Nothing(Find.ByKey(optionsKey));

        Assert.Empty(tester.TakeAnnouncements());

        focusNode.RequestFocus();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(optionsKey));
        Assert.Equal(_kOptions.Count, lastOptions.Count());
        CapturedAccessibilityAnnouncement announcement = tester.TakeAnnouncements()[0];
        Assert.Equal(localizations.SearchResultsFound, announcement.Message);
        Assert.Equal(viewId, announcement.ViewId);

        handle.Dispose();
    }

    [Fact(DisplayName = "RawAutocomplete renders at zero area")]
    public void RawAutocompleteRendersAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: SizedBox.Shrink(child: new RawAutocomplete<string>(
            initialValue: new TextEditingValue(text: "X"),
            optionsBuilder: textEditingValue => ["Y"],
            fieldViewBuilder: (context, textEditingController, focusNode, voidCallBack) => new TestTextField(
                controller: textEditingController),
            optionsViewBuilder: (context, onSelected, options) => new Container())))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    [Fact(DisplayName = "floating menu is displayed when the field is focused and already has a selected value")]
    public void FloatingMenuIsDisplayedWhenTheFieldIsFocusedAndAlreadyHasASelectedValue()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/177429.
        var fieldKey = new ValueKey<string>("field");
        var optionsKey = new ValueKey<string>("options");
        AutocompleteOnSelected<string> lastOnSelected = null!;
        FocusNode focusNode = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            optionsBuilder: textEditingValue => _kOptions.Where(option => option.Contains(
                textEditingValue.Text.ToLowerInvariant())),
            fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
            {
                focusNode = fieldFocusNode;
                return new TestTextField(
                    key: fieldKey,
                    focusNode: fieldFocusNode,
                    controller: fieldTextEditingController);
            },
            optionsViewBuilder: (context, onSelected, options) =>
            {
                lastOnSelected = onSelected;
                return new Container(key: optionsKey);
            })));

        // The field is always rendered, but the options are not unless needed.
        Finds.OneWidget(Find.ByKey(fieldKey));
        Finds.Nothing(Find.ByKey(optionsKey));

        tester.EnterText(Find.ByKey(fieldKey), _kOptions[0]);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(optionsKey));

        lastOnSelected(_kOptions[0]);
        tester.Pump();
        Finds.Nothing(Find.ByKey(optionsKey));

        focusNode.Unfocus();
        tester.Pump();
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(optionsKey));
    }

    [Fact(DisplayName = "does not crash when disposed during async optionsBuilder")]
    public void DoesNotCrashWhenDisposedDuringAsyncOptionsBuilder()
    {
        using var tester = new FrameworkDartTester();
        var optionsCompleter = new TaskCompletionSource<List<string>>();
        StateSetter setState = null!;
        bool showAutocomplete = true;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, innerSetState) =>
        {
            setState = innerSetState;
            if (!showAutocomplete)
            {
                return SizedBox.Shrink();
            }
            return new RawAutocomplete<string>(
                optionsBuilder: async textEditingValue => await optionsCompleter.Task,
                fieldViewBuilder: (context, fieldTextEditingController, fieldFocusNode, onFieldSubmitted) =>
                    new TestTextField(
                    focusNode: fieldFocusNode,
                    controller: fieldTextEditingController),
                optionsViewBuilder: (context, onSelected, options) => new Container());
        })));

        // Focus the field to trigger optionsBuilder.
        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        // Dispose the widget while optionsBuilder is still pending.
        setState(() => showAutocomplete = false);
        tester.Pump();

        optionsCompleter.SetResult(["option1", "option2"]);
        tester.Pump();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Options view is constrained by MediaQuery bottom padding and view insets")]
    public void OptionsViewIsConstrainedByMediaQueryBottomPaddingAndViewInsets()
    {
        using var tester = new FrameworkDartTester();
        const double padding = 50.0;
        const double bottomInsets = 70.0;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new SizedBox(height: 200.0),
                new RawAutocomplete<string>(
                    optionsBuilder: textEditingValue => ["abcd"],
                    fieldViewBuilder: (context, textEditingController, focusNode, onFieldSubmitted) =>
                        new TestTextField(
                        controller: textEditingController,
                        focusNode: focusNode),
                    optionsViewBuilder: (context, onSelected, options) => new Placeholder()),
                new SizedBox(height: 200.0),
            ])));

        tester.Tap(Find.ByType<TestTextField>());
        tester.EnterText(Find.ByType<TestTextField>(), "a");
        tester.Pump();

        double initialSize = tester.GetSize(Find.ByType<Placeholder>()).Height;
        tester.View.Padding = FakeViewPadding.Create(bottom: padding);
        tester.Pump();

        // The options view has shrunk to the available height.
        Assert.Equal(padding, tester.View.Padding.Bottom);
        Assert.Equal(initialSize - padding, tester.GetSize(Find.ByType<Placeholder>()).Height, 0.1);

        tester.View.ViewInsets = FakeViewPadding.Create(bottom: bottomInsets);
        tester.Pump();

        // The options view has shrunk to the available height.
        Assert.Equal(padding, tester.View.Padding.Bottom);
        Assert.Equal(bottomInsets, tester.View.ViewInsets.Bottom);

        tester.Tap(Find.ByType<TestTextField>());
        tester.EnterText(Find.ByType<TestTextField>(), "abc");
        tester.Pump();

        // The options view has shrunk to the available height.
        Assert.Equal(initialSize - bottomInsets - padding, tester.GetSize(Find.ByType<Placeholder>()).Height, 0.1);
    }

    [Fact(DisplayName = "Options view is constrained by MediaQuery top padding")]
    public void OptionsViewIsConstrainedByMediaQueryTopPadding()
    {
        using var tester = new FrameworkDartTester();
        const double padding = 100.0;
        tester.View.DevicePixelRatio = 1.0;
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new SizedBox(height: 200.0),
                new RawAutocomplete<string>(
                    optionsViewOpenDirection: OptionsViewOpenDirection.Up,
                    optionsBuilder: textEditingValue => ["abcd"],
                    fieldViewBuilder: (context, textEditingController, focusNode, onFieldSubmitted) =>
                        new TestTextField(
                        controller: textEditingController,
                        focusNode: focusNode),
                    optionsViewBuilder: (context, onSelected, options) => new Placeholder()),
                new SizedBox(height: 200.0),
            ])));

        tester.Tap(Find.ByType<TestTextField>());
        tester.EnterText(Find.ByType<TestTextField>(), "a");
        tester.Pump();

        double initialSize = tester.GetSize(Find.ByType<Placeholder>()).Height;
        tester.View.Padding = FakeViewPadding.Create(top: padding);
        tester.Pump();

        // The options view has shrunk to the available height.
        Assert.Equal(initialSize - padding, tester.GetSize(Find.ByType<Placeholder>()).Height, 0.1);
    }

    [Fact(DisplayName = "RawAutocomplete does not crash when hiding non-displayed overlay")]
    public void RawAutocompleteDoesNotCrashWhenHidingNonDisplayedOverlay()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        var focusNode = new FocusNode();

        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(focusNode.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            key: new ValueKey<string>("initial"),
            textEditingController: controller,
            focusNode: focusNode,
            optionsBuilder: value => [],
            fieldViewBuilder: (context, ctrl, node, onFieldSubmitted) => new TestTextField(
                controller: ctrl,
                focusNode: node),
            optionsViewBuilder: (context, onSelected, options) => new SizedBox())));

        // Change the key to force the RawAutocomplete to dispose and re-initialize.
        tester.PumpWidget(new TestWidgetsApp(home: new RawAutocomplete<string>(
            key: new ValueKey<string>("new-key"),
            textEditingController: controller,
            focusNode: focusNode,
            optionsBuilder: value => [],
            fieldViewBuilder: (context, ctrl, node, onFieldSubmitted) => new TestTextField(
                controller: ctrl,
                focusNode: node),
            optionsViewBuilder: (context, onSelected, options) => new SizedBox())));

        tester.EnterText(Find.ByType<TestTextField>(), "trigger");
        tester.Pump();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Same option in RawAutocomplete should be selectable again after text is cleared")]
    public void SameOptionInRawAutocompleteShouldBeSelectableAgainAfterTextIsCleared()
    {
        using var tester = new FrameworkDartTester();
        var textCtrl = new TextEditingController();
        tester.AddTearDown(textCtrl.Dispose);
        var textFocus = new FocusNode();
        tester.AddTearDown(textFocus.Dispose);
        List<string> listItem = ["test", "abc", "dexter"];

        tester.PumpWidget(new TestWidgetsApp(home: new Row(
            children:
            [
                new Expanded(child: new RawAutocomplete<string>(
                    textEditingController: textCtrl,
                    focusNode: textFocus,
                    optionsBuilder: textEditingValue => listItem.Where(e => e.Contains(textEditingValue.Text)),
                    fieldViewBuilder: (context, textEditingController, focusNode, onFieldSubmitted) =>
                        new TestTextField(
                        controller: textEditingController,
                        focusNode: focusNode),
                    optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                        itemCount: options.Count(),
                        itemBuilder: (context, index) =>
                        {
                            string option = options.ElementAt(index);
                            return new GestureDetector(onTap: () => onSelected(option), child: new Text(option));
                        }))),
                new GestureDetector(onTap: () => textCtrl.Clear(), child: new Text("Clear")),
            ])));

        // Open the popup menu.
        tester.EnterText(Find.ByType<TestTextField>(), "");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));

        // Select option 'test'
        tester.Tap(Find.Text("test"));
        tester.PumpAndSettle();
        Assert.Equal("test", textCtrl.Text);

        // Clear text
        tester.Tap(Find.Text("Clear"));
        textFocus.Unfocus();
        tester.PumpAndSettle();
        Assert.Equal("", textCtrl.Text);

        // Select 'test' again
        tester.Tap(Find.ByType<TestTextField>());
        tester.PumpAndSettle();
        Finds.Widgets(Find.Text("test"));
        tester.Tap(Find.Text("test").Last);
        tester.PumpAndSettle();

        // The text field should be updated to 'test'.
        Assert.Equal("test", textCtrl.Text);
    }

    [Fact(DisplayName = "TAB from field skips the options overlay and advances to the next focusable sibling")]
    public void TABFromFieldSkipsTheOptionsOverlayAndAdvancesToTheNextFocusableSibling()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/183456.
        var targetFocus = new FocusNode(debugLabel: "target");
        tester.AddTearDown(targetFocus.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new RawAutocomplete<string>(
                    optionsBuilder: value => _kOptions.Where(option => option.Contains(value.Text.ToLowerInvariant())),
                    fieldViewBuilder: (context, textEditingController, focusNode, onFieldSubmitted) =>
                        new TestTextField(
                        controller: textEditingController,
                        focusNode: focusNode),
                    optionsViewBuilder: (context, onSelected, options) => ListView.Builder(
                        shrinkWrap: true,
                        itemCount: options.Count(),
                        itemBuilder: (context, index) =>
                        {
                            string option = options.ElementAt(index);
                            return new GestureDetector(
                                onTap: () => onSelected(option),
                                child: new Focus(child: new Text(option)));
                        })),
                new ExcludeFocus(child: new TestTextField()),
                new TestTextField(focusNode: targetFocus),
            ])));

        // Focus the autocomplete field by tapping it, then TAB.
        tester.Tap(Find.ByType<TestTextField>().First);
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();

        Assert.True(targetFocus.HasFocus);
    }

    private sealed class User
    {
        public string Email { get; }

        public string Name { get; }

        public User(string email, string name)
        {
            Email = email;
            Name = name;
        }

        public override string ToString()
        {
            return $"{Name}, {Email}";
        }
    }

    private sealed class OptionTile : StatelessWidget
    {
        public Action OnTap { get; }

        public Widget Child { get; }

        public OptionTile(Action onTap, Widget child)
        {
            OnTap = onTap;
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(
                onTap: OnTap,
                child: new ConstrainedBox(constraints: new BoxConstraints(MinHeight: 48.0), child: Child));
        }
    }

    private static async Task<IEnumerable<string>> Delayed(TimeSpan delay, IEnumerable<string> options)
    {
        var completer = new TaskCompletionSource();
        _ = new Plumix.Timer(delay, completer.SetResult);
        await completer.Task;
        return options;
    }
}
