using System.Globalization;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextUpstreamDartParityTests
{
    private static readonly TextStyle TextStyle = new TextStyle();

    private static readonly Color CursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);

    private delegate Task VoidFutureCallback();

    private TextEditingController _controller = null!;

    private FocusNode _focusNode = null!;

    private FocusScopeNode _focusScopeNode = null!;

    private void SetUp()
    {
        var mockClipboard = new MockClipboard();
        SystemChannels.Platform.SetMockMethodCallHandler(mockClipboard.HandleMethodCall);
        SemanticsNode.DebugResetSemanticsIdCounter();
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData(text: "Clipboard data")).Await();
        _controller = new TextEditingController();
        _focusNode = new FocusNode(debugLabel: "EditableText Node");
        _focusScopeNode = new FocusScopeNode(debugLabel: "EditableText Scope Node");
    }

    private void TearDown()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(null);
        _controller.Dispose();
        _focusNode.Dispose();
        _focusScopeNode.Dispose();
    }

    private void DesiredKeyboardActionIsRequested(
        FrameworkDartTester tester,
        TextInputAction? action = null,
        string serializedActionName = "")
    {
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        textInputAction: action,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(serializedActionName, tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Tapping the Live Text button calls onLiveTextInput")]
    public void TappingTheLiveTextButtonCallsOnLiveTextInput()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool invokedLiveTextInputSuccessfully = false;
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    selectionControls: MaterialTextSelectionHandleControls.Instance,
                    contextMenuBuilder: (context, editableTextState) => CupertinoAdaptiveTextSelectionToolbar.Editable(
                        key: key,
                        clipboardStatus: ClipboardStatus.Pasteable,
                        onCopy: null,
                        onCut: null,
                        onPaste: null,
                        onSelectAll: null,
                        onLookUp: null,
                        onSearchWeb: null,
                        onShare: null,
                        onLiveTextInput: () => invokedLiveTextInputSuccessfully = true,
                        anchors: new TextSelectionToolbarAnchors(PrimaryAnchor: Offset.Zero)))))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Finds.Nothing(Find.ByKey(key));

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(key));
        Finds.OneWidget(TextFieldDartTestBase.FindLiveTextButton());
        tester.Tap(TextFieldDartTestBase.FindLiveTextButton());
        tester.Pump();
        Assert.True(invokedLiveTextInputSuccessfully);
    }

    [Fact(DisplayName =
        "Check the passed groupId value The value of the passed-in groupId should match the groupId of the "
        + "EditableText")]
    public void TheValueOfThePassedInGroupIdShouldMatchTheGroupIdOfTheEditableText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<string> groupIds = ["Group A", "Group B", "Group C"];
        var keys = Enumerable.Range(0, 3).Select(_ => new LabeledGlobalKey<State>(null)).ToList();
        List<Widget> inputFields =
        [
            new TestTextField(key: keys[0], groupId: groupIds[0]),
            new TestTextField(key: keys[1], groupId: groupIds[1]),
            new TestTextField(key: keys[2], groupId: groupIds[2]),
        ];

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Column(
                children: inputFields.Select(child => new Plumix.Material.Material(child: child)).ToList()))));

        tester.Pump();

        for (int i = 0; i < 3; i++)
        {
            EditableText editableText = tester.Widget<EditableText>(Find.Descendant(
                of: Find.ByKey(keys[i]),
                matching: Find.ByType<EditableText>()));
            Assert.Equal(groupIds[i], editableText.GroupId);
        }
    }

    [Fact(DisplayName =
        "Check the passed groupId value When the value of groupId is not passed in, the default type should "
        + "be EditableText")]
    public void WhenTheValueOfGroupIdIsNotPassedInTheDefaultTypeShouldBeEditableText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var keys = Enumerable.Range(0, 3).Select(_ => new LabeledGlobalKey<State>(null)).ToList();
        List<Widget> inputFields =
        [
            new TestTextField(key: keys[0]),
            new TestTextField(key: keys[1]),
            new TestTextField(key: keys[2]),
        ];

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Column(
                children: inputFields.Select(child => new Plumix.Material.Material(child: child)).ToList()))));

        tester.Pump();

        for (int i = 0; i < 3; i++)
        {
            EditableText editableText = tester.Widget<EditableText>(Find.Descendant(
                of: Find.ByKey(keys[i]),
                matching: Find.ByType<EditableText>()));
            Assert.True(editableText.GroupId == typeof(EditableText));
        }
    }

    [Fact(DisplayName = "when open input connection in didUpdateWidget, should not throw")]
    public void WhenOpenInputConnectionInDidUpdateWidgetShouldNotThrow()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Key key = new LabeledGlobalKey<State>(null);

        var controller1 = new TextEditingController(text: "blah blah");
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController(text: "blah blah");
        tester.AddTearDown(() => controller2.Dispose());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: key,
            backgroundCursorColor: MaterialColors.Grey,
            controller: controller1,
            focusNode: _focusNode,
            readOnly: true,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        _focusNode.RequestFocus();
        tester.Pump();

        // Reparent the EditableText, so that the parent has not yet been laid
        // out when didUpdateWidget is called.
        tester.PumpWidget(new MaterialApp(home: new FractionalTranslation(
            translation: new Offset(0.1, 0.1),
            child: new EditableText(
                key: key,
                backgroundCursorColor: MaterialColors.Grey,
                controller: controller2,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                selectionControls: MaterialTextSelectionControls.Instance))));
    }

    [Fact(DisplayName = "Text with selection can be shown on the screen when the keyboard shown")]
    public void TextWithSelectionCanBeShownOnTheScreenWhenTheKeyboardShown()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/119628
        tester.AddTearDown(() => tester.View.Reset());

        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        _controller.Value = new TextEditingValue(text: "I love flutter");

        Widget widget = new MaterialApp(home: new Scaffold(body: new SingleChildScrollView(
            controller: scrollController,
            child: new Column(
                children:
                [
                    new SizedBox(height: 1000.0),
                    new SizedBox(
                        height: 20.0,
                        child: new EditableText(
                            controller: _controller,
                            backgroundCursorColor: MaterialColors.Grey,
                            focusNode: _focusNode,
                            style: new TextStyle(),
                            cursorColor: MaterialColors.Red)),
                ]))));
        tester.PumpWidget(widget);

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length);

        tester.Pump();

        // The offset of the scrollController should change immediately after view changes its metrics.
        double offsetAfter = scrollController.Offset;
        Assert.NotEqual(0.0, offsetAfter);
    }

    [Fact(DisplayName = "ScheduleShowCaretOnScreen with no animation when the view changes metrics")]
    public void ScheduleShowCaretOnScreenWithNoAnimationWhenTheViewChangesMetrics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.AddTearDown(() => tester.View.Reset());

        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        Widget widget = new MaterialApp(home: new Scaffold(body: new SingleChildScrollView(
            controller: scrollController,
            child: new Column(
                children:
                [
                    new Column(
                        children: Enumerable.Range(0, 5).Select(_ => new Container(
                            height: 1200.0,
                            color: MaterialColors.Black12)).ToList()),
                    new SizedBox(
                        height: 20.0,
                        child: new EditableText(
                            controller: _controller,
                            backgroundCursorColor: MaterialColors.Grey,
                            focusNode: _focusNode,
                            style: new TextStyle(),
                            cursorColor: MaterialColors.Red)),
                ]))));
        tester.PumpWidget(widget);
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        tester.Pump();

        // The offset of the scrollController should change immediately after view changes its metrics.
        double offsetAfter = scrollController.Offset;
        Assert.NotEqual(0.0, offsetAfter);
    }

    [Fact(DisplayName = "RTL arabic correct caret placement after trailing whitespace")]
    public void RTLArabicCorrectCaretPlacementAfterTrailingWhitespace()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Blue,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Simulates Gboard Persian input.
        state.UpdateEditingValue(new TextEditingValue(text: "گ", selection: TextSelection.Collapsed(offset: 1)));
        tester.Pump();
        double previousCaretXPosition = state.RenderEditableObject.GetLocalRectForCaret(
            state.TextEditingValue.Selection.Base).Left;

        state.UpdateEditingValue(new TextEditingValue(text: "گی", selection: TextSelection.Collapsed(offset: 2)));
        tester.Pump();
        double caretXPosition =
            state.RenderEditableObject.GetLocalRectForCaret(state.TextEditingValue.Selection.Base).Left;
        Assert.True(caretXPosition < previousCaretXPosition);
        previousCaretXPosition = caretXPosition;

        state.UpdateEditingValue(new TextEditingValue(text: "گیگ", selection: TextSelection.Collapsed(offset: 3)));
        tester.Pump();
        caretXPosition = state.RenderEditableObject.GetLocalRectForCaret(state.TextEditingValue.Selection.Base).Left;
        Assert.True(caretXPosition < previousCaretXPosition);
        previousCaretXPosition = caretXPosition;

        // Enter a whitespace in a RTL input field moves the caret to the left.
        state.UpdateEditingValue(new TextEditingValue(text: "گیگ ", selection: TextSelection.Collapsed(offset: 4)));
        tester.Pump();
        caretXPosition = state.RenderEditableObject.GetLocalRectForCaret(state.TextEditingValue.Selection.Base).Left;
        Assert.True(caretXPosition < previousCaretXPosition);

        Assert.Equal("گیگ ", state.CurrentTextEditingValue.Text);
    }

    [Fact(DisplayName = "has expected defaults")]
    public void HasExpectedDefaults()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor))));

        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(1, editableText.MaxLines);
        Assert.False(editableText.ObscureText);
        Assert.True(editableText.Autocorrect);
        Assert.True(editableText.EnableSuggestions);
        Assert.True(editableText.EnableIMEPersonalizedLearning);
        Assert.Equal(TextAlign.Start, editableText.TextAlign);
        Assert.Equal(2.0, editableText.CursorWidth);
        Assert.Null(editableText.CursorHeight);
        Assert.Null(editableText.TextHeightBehavior);
        Assert.Null(editableText.HintLocales);
    }

    [Fact(DisplayName = "when backgroundCursorColor is updated, RenderEditable should be updated")]
    public void WhenBackgroundCursorColorIsUpdatedRenderEditableShouldBeUpdated()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget BuildWidget(Color backgroundCursorColor)
        {
            return new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: backgroundCursorColor,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)));
        }

        tester.PumpWidget(BuildWidget(MaterialColors.Red));
        tester.PumpWidget(BuildWidget(MaterialColors.Green));

        RenderEditable render = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.Equal(MaterialColors.Green, render.BackgroundCursorColor);
    }

    [Fact(DisplayName = "text keyboard is requested when maxLines is default")]
    public void TextKeyboardIsRequestedWhenMaxLinesIsDefault()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));
        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(1, editableText.MaxLines);
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Keyboard is configured for \"unspecified\" action when explicitly requested")]
    public void KeyboardIsConfiguredForUnspecifiedActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Unspecified,
            serializedActionName: "TextInputAction.unspecified");
    }

    [Fact(DisplayName = "Keyboard is configured for \"none\" action when explicitly requested")]
    public void KeyboardIsConfiguredForNoneActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.None,
            serializedActionName: "TextInputAction.none");
    }

    [Fact(DisplayName = "Keyboard is configured for \"done\" action when explicitly requested")]
    public void KeyboardIsConfiguredForDoneActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Done,
            serializedActionName: "TextInputAction.done");
    }

    [Fact(DisplayName = "Keyboard is configured for \"send\" action when explicitly requested")]
    public void KeyboardIsConfiguredForSendActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Send,
            serializedActionName: "TextInputAction.send");
    }

    [Fact(DisplayName = "Keyboard is configured for \"go\" action when explicitly requested")]
    public void KeyboardIsConfiguredForGoActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Go,
            serializedActionName: "TextInputAction.go");
    }

    [Fact(DisplayName = "Keyboard is configured for \"search\" action when explicitly requested")]
    public void KeyboardIsConfiguredForSearchActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Search,
            serializedActionName: "TextInputAction.search");
    }

    [Fact(DisplayName = "Keyboard is configured for \"send\" action when explicitly requested")]
    public void KeyboardIsConfiguredForSendActionWhenExplicitlyRequested2()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Send,
            serializedActionName: "TextInputAction.send");
    }

    [Fact(DisplayName = "Keyboard is configured for \"next\" action when explicitly requested")]
    public void KeyboardIsConfiguredForNextActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Next,
            serializedActionName: "TextInputAction.next");
    }

    [Fact(DisplayName = "Keyboard is configured for \"previous\" action when explicitly requested")]
    public void KeyboardIsConfiguredForPreviousActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Previous,
            serializedActionName: "TextInputAction.previous");
    }

    [Fact(DisplayName = "Keyboard is configured for \"continue\" action when explicitly requested")]
    public void KeyboardIsConfiguredForContinueActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.ContinueAction,
            serializedActionName: "TextInputAction.continueAction");
    }

    [Fact(DisplayName = "Keyboard is configured for \"join\" action when explicitly requested")]
    public void KeyboardIsConfiguredForJoinActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Join,
            serializedActionName: "TextInputAction.join");
    }

    [Fact(DisplayName = "Keyboard is configured for \"route\" action when explicitly requested")]
    public void KeyboardIsConfiguredForRouteActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.Route,
            serializedActionName: "TextInputAction.route");
    }

    [Fact(DisplayName = "Keyboard is configured for \"emergencyCall\" action when explicitly requested")]
    public void KeyboardIsConfiguredForEmergencyCallActionWhenExplicitlyRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        DesiredKeyboardActionIsRequested(
            tester: tester,
            action: TextInputAction.EmergencyCall,
            serializedActionName: "TextInputAction.emergencyCall");
    }

    [DebugOnlyFact(DisplayName = "insertContent does not throw and parses data correctly")]
    public void InsertContentDoesNotThrowAndParsesDataCorrectly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        string? latestUri = null;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        contentInsertionConfiguration: new ContentInsertionConfiguration(
                            onContentInserted: content => latestUri = content.Uri,
                            allowedMimeTypes: ["image/gif"]))))));

        tester.Tap(Find.ByType<EditableText>());
        tester.EnterText(Find.ByType<EditableText>(), "test");
        tester.Idle();

        const string uri = "content://com.google.android.inputmethod.latin.fileprovider/test.gif";
        ByteData? messageBytes = new JsonMessageCodec().EncodeMessage(new Dictionary<string, object?>
        {
            ["args"] = new List<object?>
            {
                -1,
                "TextInputAction.commitContent",
                new JsonMessageCodec().DecodeMessage(
                    new StringCodec().EncodeMessage(
                        $"{{\"mimeType\": \"image/gif\", \"data\": [0,1,0,1,0,1,0,0,0], \"uri\": \"{uri}\"}}")),
            },
            ["method"] = "TextInputClient.performAction",
        });

        WidgetsTestUtils.HandlePlatformMessage("flutter/textinput", messageBytes, _ => { });

        Assert.Equal(uri, latestUri);
    }

    [Theory(DisplayName = "Infer keyboardType from autofillHints infer keyboard types from autofillHints: ios")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void InferKeyboardTypesFromAutofillHintsIos(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        autofillHints: [AutofillHints.StreetAddressLine1])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.name",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
    }

    [Fact(DisplayName = "Infer keyboardType from autofillHints infer keyboard types from autofillHints: non-ios")]
    public void InferKeyboardTypesFromAutofillHintsNonIos()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        autofillHints: [AutofillHints.StreetAddressLine1])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.address",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
    }

    [Theory(DisplayName = "Infer keyboardType from autofillHints inferred keyboard types can be overridden: ios")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void InferredKeyboardTypesCanBeOverriddenIos(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        keyboardType: TextInputType.Text,
                        autofillHints: [AutofillHints.StreetAddressLine1])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
    }

    [Fact(DisplayName = "Infer keyboardType from autofillHints inferred keyboard types can be overridden: non-ios")]
    public void InferredKeyboardTypesCanBeOverriddenNonIos()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        keyboardType: TextInputType.Text,
                        autofillHints: [AutofillHints.StreetAddressLine1])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
    }

    [Fact(DisplayName = "multiline keyboard is requested when set explicitly")]
    public void MultilineKeyboardIsRequestedWhenSetExplicitly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.Multiline,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.multiline",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.newline", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "EditableText sends enableInteractiveSelection to config")]
    public void EditableTextSendsEnableInteractiveSelectionToConfig()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        enableInteractiveSelection: true,
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.Multiline,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(state.TextInputConfiguration.EnableInteractiveSelection);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        enableInteractiveSelection: false,
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.Multiline,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        state = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.False(state.TextInputConfiguration.EnableInteractiveSelection);
    }

    [Fact(DisplayName = "selection persists when unfocused")]
    public void SelectionPersistsWhenUnfocused()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var value = new TextEditingValue(
            text: "test test",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 5, ExtentOffset: 7));
        _controller.Value = value;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    keyboardType: TextInputType.Multiline,
                    style: TextStyle,
                    cursorColor: CursorColor))));

        Assert.Equal(value, _controller.Value);
        Assert.False(_focusNode.HasFocus);

        _focusNode.RequestFocus();
        tester.Pump();

        // On web, focusing a single-line input selects the entire field.
        TextEditingValue webValue = value.CopyWith(selection: new TextSelection(
            BaseOffset: 0,
            ExtentOffset: _controller.Value.Text.Length));
        Assert.Equal(value, _controller.Value);
        Assert.True(_focusNode.HasFocus);

        _focusNode.Unfocus();
        tester.Pump();

        Assert.Equal(value, _controller.Value);
        Assert.False(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "EditableText does not derive selection color from DefaultSelectionStyle")]
    public void EditableTextDoesNotDeriveSelectionColorFromDefaultSelectionStyle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/103341.
        var value = new TextEditingValue(
            text: "test test",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 5, ExtentOffset: 7));
        Color selectionColor = MaterialColors.Orange;
        _controller.Value = value;
        tester.PumpWidget(new DefaultSelectionStyle(
            selectionColor: selectionColor,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.Multiline,
                        style: TextStyle,
                        cursorColor: CursorColor)))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Null(state.RenderEditableObject.SelectionColor);
    }

    [Fact(DisplayName = "visiblePassword keyboard is requested when set explicitly")]
    public void VisiblePasswordKeyboardIsRequestedWhenSetExplicitly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.VisiblePassword,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.visiblePassword",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "enableSuggestions flag is sent to the engine properly")]
    public void EnableSuggestionsFlagIsSentToTheEngineProperly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const bool enableSuggestions = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        enableSuggestions: enableSuggestions,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Equal(enableSuggestions, tester.TestTextInput.SetClientArgs!["enableSuggestions"]);
    }

    [Fact(DisplayName = "enableIMEPersonalizedLearning flag is sent to the engine properly")]
    public void EnableIMEPersonalizedLearningFlagIsSentToTheEngineProperly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const bool enableIMEPersonalizedLearning = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        enableIMEPersonalizedLearning: enableIMEPersonalizedLearning,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Equal(
            enableIMEPersonalizedLearning,
            tester.TestTextInput.SetClientArgs!["enableIMEPersonalizedLearning"]);
    }

    [Fact(DisplayName = "hintLocales is sent to the engine")]
    public void HintLocalesIsSentToTheEngine()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<Locale> hintLocales = [new Locale("en"), new Locale("fr")];
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        hintLocales: hintLocales,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();

        // hintLocales is sent to the engine as a list of language tags.
        List<string> localesLanguageTags = hintLocales.Select(locale => locale.ToLanguageTag()).ToList();
        Assert.Equal(localesLanguageTags, tester.TestTextInput.SetClientArgs!["hintLocales"]);
    }

    [Fact(DisplayName = "enableInlinePrediction is sent to the engine properly")]
    public void EnableInlinePredictionIsSentToTheEngineProperly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        enableInlinePrediction: true,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.True((bool)tester.TestTextInput.SetClientArgs!["enableInlinePrediction"]!);
    }

    [Fact(DisplayName = "enableInlinePrediction defaults to null in engine args")]
    public void EnableInlinePredictionDefaultsToNullInEngineArgs()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Null(tester.TestTextInput.SetClientArgs!["enableInlinePrediction"]);
    }

    [Fact(DisplayName = "smartDashesType and smartQuotesType sent to the engine properly")]
    public void SentToTheEngineProperly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SmartDashesType smartDashesType = SmartDashesType.Disabled;
        SmartQuotesType smartQuotesType = SmartQuotesType.Disabled;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        smartDashesType: smartDashesType,
                        smartQuotesType: smartQuotesType,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Equal(
            ((int)smartDashesType).ToString(),
            tester.TestTextInput.SetClientArgs!["smartDashesType"]);
        Assert.Equal(
            ((int)smartQuotesType).ToString(),
            tester.TestTextInput.SetClientArgs!["smartQuotesType"]);
    }

    [Fact(DisplayName = "smartDashesType and smartQuotesType default to true when obscureText is false")]
    public void DefaultToTrueWhenObscureTextIsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Equal("1", tester.TestTextInput.SetClientArgs!["smartDashesType"]);
        Assert.Equal("1", tester.TestTextInput.SetClientArgs!["smartQuotesType"]);
    }

    [Fact(DisplayName = "smartDashesType and smartQuotesType default to false when obscureText is true")]
    public void DefaultToFalseWhenObscureTextIsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        obscureText: true)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();
        Assert.Equal("0", tester.TestTextInput.SetClientArgs!["smartDashesType"]);
        Assert.Equal("0", tester.TestTextInput.SetClientArgs!["smartQuotesType"]);
    }

    [Fact(DisplayName = "selection overlay will update when text grow bigger")]
    public void SelectionOverlayWillUpdateWhenTextGrowBigger()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(text: "initial value");

        void PumpEditableTextWithTextStyle(TextStyle style)
        {
            tester.PumpWidget(new MaterialApp(home: new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                style: style,
                cursorColor: CursorColor,
                selectionControls: MaterialTextSelectionControls.Instance,
                showSelectionHandles: true)));
        }

        PumpEditableTextWithTextStyle(new TextStyle(FontSize: 18.0));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.LongPress);
        tester.PumpAndSettle();
        tester.Idle();

        var handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.ByType<Padding>())).ToList();

        Assert.Equal(new Offset(-35.0, 5.0), handles[0].LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(113.0, 5.0), handles[1].LocalToGlobal(Offset.Zero));

        PumpEditableTextWithTextStyle(new TextStyle(FontSize: 30.0));
        tester.PumpAndSettle();

        // Handles should be updated with bigger font size.
        handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.ByType<Padding>())).ToList();
        // First handle should have the same dx but bigger dy.
        Assert.Equal(new Offset(-35.0, 17.0), handles[0].LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(197.0, 17.0), handles[1].LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "can update style of previous activated EditableText")]
    public void CanUpdateStyleOfPreviousActivatedEditableText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var controller3 = new TextEditingController();
        tester.AddTearDown(() => controller3.Dispose());
        var controller4 = new TextEditingController();
        tester.AddTearDown(() => controller4.Dispose());
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new Column(
                        children:
                        [
                            new EditableText(
                                key: key1,
                                controller: controller1,
                                backgroundCursorColor: MaterialColors.Grey,
                                focusNode: _focusNode,
                                style: new TextStyle(FontSize: 9.0),
                                cursorColor: CursorColor),
                            new EditableText(
                                key: key2,
                                controller: controller2,
                                backgroundCursorColor: MaterialColors.Grey,
                                focusNode: _focusNode,
                                style: new TextStyle(FontSize: 9.0),
                                cursorColor: CursorColor),
                        ])))));

        tester.Tap(Find.ByKey(key1));
        tester.ShowKeyboard(Find.ByKey(key1));
        _controller.Text = "test";
        tester.Idle();
        RenderBox renderEditable = tester.RenderObject<RenderBox>(Find.ByKey(key1));
        Assert.Equal(9.0, renderEditable.Size.Height);
        // Taps the other EditableText to deactivate the first one.
        tester.Tap(Find.ByKey(key2));
        tester.ShowKeyboard(Find.ByKey(key2));
        // Updates the style.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new Column(
                        children:
                        [
                            new EditableText(
                                key: key1,
                                controller: controller3,
                                backgroundCursorColor: MaterialColors.Grey,
                                focusNode: _focusNode,
                                style: new TextStyle(FontSize: 20.0),
                                cursorColor: CursorColor),
                            new EditableText(
                                key: key2,
                                controller: controller4,
                                backgroundCursorColor: MaterialColors.Grey,
                                focusNode: _focusNode,
                                style: new TextStyle(FontSize: 9.0),
                                cursorColor: CursorColor),
                        ])))));
        renderEditable = tester.RenderObject<RenderBox>(Find.ByKey(key1));
        Assert.Equal(20.0, renderEditable.Size.Height);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Multiline keyboard with newline action is requested when maxLines = null")]
    public void MultilineKeyboardWithNewlineActionIsRequestedWhenMaxLinesNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        controller: _controller,
                        backgroundCursorColor: MaterialColors.Grey,
                        focusNode: _focusNode,
                        maxLines: null,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.multiline",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.newline", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Text keyboard is requested when explicitly set and maxLines = null")]
    public void TextKeyboardIsRequestedWhenExplicitlySetAndMaxLinesNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        maxLines: null,
                        keyboardType: TextInputType.Text,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "Correct keyboard is requested when set explicitly and maxLines > 1")]
    public void CorrectKeyboardIsRequestedWhenSetExplicitlyAndMaxLines1()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        keyboardType: TextInputType.Phone,
                        maxLines: 3,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.phone",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "multiline keyboard is requested when set implicitly")]
    public void MultilineKeyboardIsRequestedWhenSetImplicitly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        maxLines: 3,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.multiline",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.newline", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "single line inputs have correct default keyboard")]
    public void SingleLineInputsHaveCorrectDefaultKeyboard()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
        Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
    }

    [Fact(DisplayName = "can re-acquire focus when the platform sends onFocusReceived")]
    public void CanReAcquireFocusWhenThePlatformSendsOnFocusReceived()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        autofocus: true,
                        cursorColor: CursorColor)))));

        Assert.True(_focusNode.HasFocus);
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableText.ConnectionClosed();
        tester.Pump();

        Assert.False(_focusNode.HasFocus);

        bool acquiredFocus = editableText.OnFocusReceived();
        Assert.True(acquiredFocus);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "can re-acquire focus in Offstage")]
    public void CanReAcquireFocusInOffstage()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Offstage(child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        key: editableTextKey,
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        autofocus: true,
                        cursorColor: CursorColor))))));

        Assert.True(_focusNode.HasFocus);
        EditableText.EditableTextState editableText = editableTextKey.CurrentState!;
        editableText.ConnectionClosed();
        tester.Pump();

        Assert.False(_focusNode.HasFocus);

        bool acquiredFocus = editableText.OnFocusReceived();
        Assert.True(acquiredFocus);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "does not refocus when it is unmounted")]
    public void DoesNotRefocusWhenItIsUnmounted()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        autofocus: true,
                        cursorColor: CursorColor)))));

        Assert.True(_focusNode.HasFocus);
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableText.ConnectionClosed();
        tester.Pump();

        Assert.False(_focusNode.HasFocus);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Text("Text field does not exist anymore!"))));

        bool acquiredFocus = editableText.OnFocusReceived();
        Assert.False(acquiredFocus);
        tester.Pump();

        Assert.False(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "does not refocus when scrolled away in a ListView")]
    public void DoesNotRefocusWhenScrolledAwayInAListView()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var focusNode = new FocusNode(debugLabel: "EditableText Node");
        var scrollController = new ScrollController();
        tester.AddTearDown(() =>
        {
            focusNode.Dispose();
            scrollController.Dispose();
        });

        tester.PumpWidget(new MaterialApp(home: new Center(child: new SizedBox(
            width: 500.0,
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor),
                    .. Enumerable.Range(0, 50).Select(i => new Text(
                        $"Line of text {i}",
                        style: new TextStyle(FontSize: 20.0, Height: 2.0))),
                ])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.Widget.FocusNode.HasFocus);
        editableText.ConnectionClosed();
        tester.Pump();

        Assert.False(editableText.Widget.FocusNode.HasFocus);

        // Scroll far away from the text field.
        ScrollPosition position = scrollController.Position;
        scrollController.JumpTo(position.MaxScrollExtent);
        tester.PumpAndSettle();

        // The text field is unmounted, so it should not regain focus.
        bool acquiredFocus = editableText.OnFocusReceived();
        Assert.False(acquiredFocus);
        tester.Pump();
        Assert.False(editableText.Widget.FocusNode.HasFocus);

        // Scroll back to the text field.
        scrollController.JumpTo(position.MinScrollExtent);
        tester.PumpAndSettle();

        // The text field is visible again, so it should regain focus this time.
        editableText = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        acquiredFocus = editableText.OnFocusReceived();
        Assert.True(acquiredFocus);
        tester.Pump();
        Assert.True(editableText.Widget.FocusNode.HasFocus);
    }

    [Fact(DisplayName =
        "The focus and callback behavior are correct when TextInputClient.onConnectionClosed message received")]
    public void TheFocusAndCallbackBehaviorAreCorrectWhenTextInputClientOnConnectionClosedMessag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool onSubmittedInvoked = false;
        bool onEditingCompleteInvoked = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        autofocus: true,
                        cursorColor: CursorColor,
                        onSubmitted: text => onSubmittedInvoked = true,
                        onEditingComplete: () => onEditingCompleteInvoked = true)))));

        Assert.True(_focusNode.HasFocus);
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableText.ConnectionClosed();
        tester.Pump();

        Assert.False(_focusNode.HasFocus);
        Assert.False(onEditingCompleteInvoked);
        Assert.False(onSubmittedInvoked);
    }

    [Fact(DisplayName = "connection is closed when TextInputClient.onConnectionClosed message received")]
    public void ConnectionIsClosedWhenTextInputClientOnConnectionClosedMessageReceived()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.True(state.WantKeepAlive);

        tester.TestTextInput.Log.Clear();
        tester.TestTextInput.CloseConnection();
        tester.Idle();

        // Widget does not have focus anymore.
        Assert.False(state.WantKeepAlive);
        // No method calls are sent from the framework.
        // This makes sure hide/clearClient methods are not called after connection
        // closed.
        Assert.Empty(tester.TestTextInput.Log);
    }

    [Fact(DisplayName = "closed connection reopened when user focused")]
    public void ClosedConnectionReopenedWhenUserFocused()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test3";
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("test3", tester.TestTextInput.EditingState!["text"]);
        Assert.True(state.WantKeepAlive);

        tester.TestTextInput.Log.Clear();
        tester.TestTextInput.CloseConnection();
        tester.PumpAndSettle();

        // Widget does not have focus anymore.
        Assert.False(state.WantKeepAlive);
        // No method calls are sent from the framework.
        // This makes sure hide/clearClient methods are not called after connection
        // closed.
        Assert.Empty(tester.TestTextInput.Log);

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Pump();
        _controller.Text = "test2";
        Assert.Equal("test2", tester.TestTextInput.EditingState!["text"]);
        // Widget regained the focus.
        Assert.True(state.WantKeepAlive);
    }

    [Fact(DisplayName = "closed connection reopened when user focused on another field")]
    public void ClosedConnectionReopenedWhenUserFocusedOnAnotherField()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var testNameField = new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            maxLines: null,
            keyboardType: TextInputType.Text,
            style: TextStyle,
            cursorColor: CursorColor);

        var testPhoneField = new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            keyboardType: TextInputType.Phone,
            maxLines: 3,
            style: TextStyle,
            cursorColor: CursorColor);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new ListView(children: [testNameField, testPhoneField])))));

        // Tap, enter text.
        tester.Tap(Find.ByWidget(testNameField));
        tester.ShowKeyboard(Find.ByWidget(testNameField));
        _controller.Text = "test";
        tester.Idle();

        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(Find.ByWidget(
            testNameField));
        Assert.True(state.WantKeepAlive);

        tester.TestTextInput.Log.Clear();
        tester.TestTextInput.CloseConnection();
        // A pump is needed to allow the focus change (unfocus) to be resolved.
        tester.Pump();

        // Widget does not have focus anymore.
        Assert.False(state.WantKeepAlive);
        // No method calls are sent from the framework.
        // This makes sure hide/clearClient methods are not called after connection
        // closed.
        Assert.Empty(tester.TestTextInput.Log);

        // For the next fields, tap, enter text.
        tester.Tap(Find.ByWidget(testPhoneField));
        tester.ShowKeyboard(Find.ByWidget(testPhoneField));
        _controller.Text = "650123123";
        tester.Idle();
        Assert.Equal("650123123", tester.TestTextInput.EditingState!["text"]);
        // Widget regained the focus.
        Assert.True(state.WantKeepAlive);
    }

    [Fact(DisplayName = "kept-alive EditableText does not crash when layout is skipped")]
    public void KeptAliveEditableTextDoesNotCrashWhenLayoutIsSkipped()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/84896.
        EditableText.DebugDeterministicCursor = true;
        Key key = new ValueKey<string>("EditableText");
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(
                    children:
                    [
                        new EditableText(
                            key: key,
                            backgroundCursorColor: MaterialColors.Grey,
                            controller: _controller,
                            focusNode: _focusNode,
                            autofocus: true,
                            maxLines: null,
                            keyboardType: TextInputType.Text,
                            style: TextStyle,
                            textAlign: TextAlign.Left,
                            cursorColor: CursorColor,
                            showCursor: false),
                    ]))));

        // Wait for autofocus.
        tester.Pump();
        Assert.True(_focusNode.HasFocus);

        // Prepend an additional item to make EditableText invisible. It's still
        // kept in the tree via the keepalive mechanism. Change the text alignment
        // and showCursor. The RenderEditable now needs to relayout and repaint.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(
                    children:
                    [
                        new SizedBox(height: 6000.0),
                        new EditableText(
                            key: key,
                            backgroundCursorColor: MaterialColors.Grey,
                            controller: _controller,
                            focusNode: _focusNode,
                            autofocus: true,
                            maxLines: null,
                            keyboardType: TextInputType.Text,
                            style: TextStyle,
                            textAlign: TextAlign.Right,
                            cursorColor: CursorColor,
                            showCursor: true),
                    ]))));

        EditableText.DebugDeterministicCursor = false;
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "can show toolbar when there is text and a selection")]
    public void CanShowToolbarWhenThereIsTextAndASelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Can't show the toolbar when there's no focus.
        Assert.False(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Paste"));

        // Can show the toolbar when focused even though there's no text.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Paste"), 1);

        // Hide the menu again.
        state.HideToolbar();
        tester.Pump();
        Finds.Nothing(Find.Text("Paste"));

        // Can show the menu with text and a selection.
        _controller.Text = "blah";
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Paste"), 1);
    }

    private void BrowserContextMenuSetUp()
    {
        SystemChannels.ContextMenu.SetMockMethodCallHandler((MethodCall call) =>
        {
            // Just complete successfully, so that BrowserContextMenu thinks that
            // the engine successfully received its call.
            return null;
        });
        BrowserContextMenu.DisableContextMenu().Await();
    }

    private void BrowserContextMenuTearDown()
    {
        BrowserContextMenu.EnableContextMenu().Await();
        SystemChannels.ContextMenu.SetMockMethodCallHandler(null);
    }

    [Fact(DisplayName = "can hide toolbar with DismissIntent")]
    public void CanHideToolbarWithDismissIntent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Show the toolbar
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Paste"), 1);

        // Hide the menu using the DismissIntent.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(Find.Text("Paste"));
    }

    [Theory(DisplayName = "toolbar hidden on mobile when orientation changes")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void ToolbarHiddenOnMobileWhenOrientationChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.AddTearDown(() => tester.View.Reset());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Show the toolbar
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        // Hide the menu by changing orientation.
        tester.View.PhysicalSize = new Size(1800.0, 2400.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Paste"));

        // Handles should be hidden as well on Android
        Finds.NWidgets(
            Find.Descendant(of: Find.ByType<CompositedTransformFollower>(), matching: Find.ByType<Padding>()),
            PlatformDefaults.TargetPlatform == TargetPlatform.Android ? 0 : 1);
    }

    [Fact(DisplayName = "Paste is shown only when there is something to paste")]
    public void PasteIsShownOnlyWhenThereIsSomethingToPaste()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Make sure the clipboard has a valid string on it.
        Clipboard.SetData(new ClipboardData(text: "Clipboard data")).Await();

        // Show the toolbar.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        // The Paste button is shown (except on web, which doesn't show the Flutter
        // toolbar).
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Paste"), 1);

        // Hide the menu again.
        state.HideToolbar();
        tester.Pump();
        Finds.Nothing(Find.Text("Paste"));

        // Clear the clipboard
        Clipboard.SetData(new ClipboardData(text: "")).Await();

        // Show the toolbar again.
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();

        // Paste is not shown.
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Paste"));
    }

    [DebugOnlyFact(DisplayName = "pasteText reports error to FlutterError when Clipboard.getData throws")]
    public void PasteTextReportsErrorToFlutterErrorWhenClipboardGetDataThrows()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldOnError = FlutterError.OnError;
        FlutterError.OnError = details => errors.Add(details);

        try
        {
            SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
            {
                if (methodCall.Method == "Clipboard.getData")
                {
                    throw new PlatformException(code: "CLIPBOARD_ERROR", message: "Failed to read clipboard");
                }
                return null;
            });

            var controller = new TextEditingController(text: "text");
            controller.Selection = TextSelection.Collapsed(offset: 0);
            tester.AddTearDown(() => controller.Dispose());
            var focusNode = new FocusNode();
            tester.AddTearDown(() => focusNode.Dispose());

            tester.PumpWidget(new MaterialApp(home: new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: controller,
                focusNode: focusNode,
                style: new TextStyle(),
                cursorColor: MaterialColors.Red,
                enableInteractiveSelection: true)));

            // Get a context inside EditableText to access its internal Actions
            BuildContext childContext = tester.Element(
                Find.Descendant(of: Find.ByType<EditableText>(), matching: Find.ByType<RawGestureDetector>()).First);
            Actions.Invoke(childContext, new PasteTextIntent(SelectionChangedCause.Toolbar));

            tester.Idle();
            // Allow async work to complete (like platform channels)
            Assert.NotEmpty(errors);
            Assert.IsAssignableFrom<PlatformException>(errors[0].Exception);
            Assert.Equal("CLIPBOARD_ERROR", ((PlatformException)errors[0].Exception).Code);
        }
        finally
        {
            FlutterError.OnError = oldOnError;
            SystemChannels.Platform.SetMockMethodCallHandler(null);
        }
    }

    [Theory(DisplayName = "Copy selection does not collapse selection on desktop and iOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CopySelectionDoesNotCollapseSelectionOnDesktopAndIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var localController = new TextEditingController(text: "Hello world");
        tester.AddTearDown(() => localController.Dispose());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: localController,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Show the toolbar.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        TextSelection copySelectionRange = localController.Selection;

        state.ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Copy"));

        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();
        Assert.Equal(localController.Selection, copySelectionRange);
        Finds.Nothing(Find.Text("Copy"));
    }

    [Theory(DisplayName = "Copy selection collapses selection and hides the toolbar on Android and Fuchsia")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CopySelectionCollapsesSelectionAndHidesTheToolbarOnAndroidAndFuchsia(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var localController = new TextEditingController(text: "Hello world");
        tester.AddTearDown(() => localController.Dispose());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: localController,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Show the toolbar.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        TextSelection copySelectionRange = localController.Selection;

        Finds.Nothing(Find.ByType<TextSelectionToolbar>());
        state.ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<TextSelectionToolbar>());
        Finds.OneWidget(Find.Text("Copy"));

        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: copySelectionRange.ExtentOffset), localController.Selection);
        Finds.Nothing(Find.Text("Copy"));
    }

    [Fact(DisplayName = "can show the toolbar after clearing all text")]
    public void CanShowTheToolbarAfterClearingAllText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/35998.
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Add text and an empty selection.
        _controller.Text = "blah";
        tester.Pump();
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();

        // Clear the text and selection.
        Finds.Nothing(Find.Text("Paste"));
        state.UpdateEditingValue(TextEditingValue.Empty);
        tester.Pump();

        // Should be able to show the toolbar.
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Paste"), 1);
    }

    [Fact(DisplayName = "can dynamically disable options in toolbar")]
    public void CanDynamicallyDisableOptionsInToolbar()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            toolbarOptions: new ToolbarOptions(Copy: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select something. Doesn't really matter what.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.Pump();
        Finds.NWidgets(Find.Text("Select all"), 1);
        Finds.NWidgets(Find.Text("Copy"), 1);
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "can dynamically disable select all option in toolbar - cupertino")]
    public void CanDynamicallyDisableSelectAllOptionInToolbarCupertino()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test: https://github.com/flutter/flutter/issues/40711
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            toolbarOptions: ToolbarOptions.Empty,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: CupertinoTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.Pump();
        Finds.Nothing(Find.Text("Select All"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "can dynamically disable select all option in toolbar - material")]
    public void CanDynamicallyDisableSelectAllOptionInToolbarMaterial()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test: https://github.com/flutter/flutter/issues/40711
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            toolbarOptions: new ToolbarOptions(Copy: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select something. Doesn't really matter what.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.Pump();
        Finds.Nothing(Find.Text("Select all"));
        Finds.NWidgets(Find.Text("Copy"), 1);
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "cut and paste are disabled in read only mode even if explicitly set")]
    public void CutAndPasteAreDisabledInReadOnlyModeEvenIfExplicitlySet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            readOnly: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select something. Doesn't really matter what.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();
        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.Pump();
        Finds.NWidgets(Find.Text("Select all"), 1);
        Finds.NWidgets(Find.Text("Copy"), 1);
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "cut and copy are disabled in obscured mode even if explicitly set")]
    public void CutAndCopyAreDisabledInObscuredModeEvenIfExplicitlySet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();
        // Select something, but not the whole thing.
        state.RenderEditableObject.SelectWord(cause: SelectionChangedCause.Tap);
        tester.Pump();
        Assert.True(state.SelectAllEnabled);
        Assert.True(state.PasteEnabled);
        Assert.False(state.CutEnabled);
        Assert.False(state.CopyEnabled);

        // On web, we don't let Flutter show the toolbar.
        Assert.True(state.ShowToolbar());
        tester.Pump();
        Finds.NWidgets(Find.Text("Select all"), 1);
        Finds.Nothing(Find.Text("Copy"));
        Finds.NWidgets(Find.Text("Paste"), 1);
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "cut and copy do nothing in obscured mode even if explicitly called")]
    public void CutAndCopyDoNothingInObscuredModeEvenIfExplicitlyCalled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(state.SelectAllEnabled);
        Assert.True(state.PasteEnabled);
        Assert.False(state.CutEnabled);
        Assert.False(state.CopyEnabled);

        // Select all.
        state.SelectAll(SelectionChangedCause.Toolbar);
        tester.Pump();
        Clipboard.SetData(new ClipboardData(text: "")).Await();
        state.CutSelection(SelectionChangedCause.Toolbar);
        ClipboardData? data = Clipboard.GetData("text/plain").Await();
        Assert.NotNull(data);
        Assert.Equal(string.Empty, data!.Text);

        state.SelectAll(SelectionChangedCause.Toolbar);
        tester.Pump();
        Clipboard.SetData(new ClipboardData(text: "")).Await();
        state.CopySelection(SelectionChangedCause.Toolbar);
        data = Clipboard.GetData("text/plain").Await();
        Assert.NotNull(data);
        Assert.Equal(string.Empty, data!.Text);
    }

    [Fact(DisplayName = "select all does nothing if obscured and read-only, even if explicitly called")]
    public void SelectAllDoesNothingIfObscuredAndReadOnlyEvenIfExplicitlyCalled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            readOnly: true,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select all.
        state.SelectAll(SelectionChangedCause.Toolbar);
        Assert.False(state.SelectAllEnabled);
        Assert.True(state.TextEditingValue.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "buttonItemsForToolbarOptions returns null when toolbarOptions are empty")]
    public void ReturnsNullWhenToolbarOptionsAreEmpty()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "TEXT";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: ToolbarOptions.Empty,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.Null(state.ButtonItemsForToolbarOptions());
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns empty array when only cut is selected in toolbarOptions but "
        + "cut is not enabled")]
    public void ReturnsEmptyArrayWhenOnlyCutIsSelectedInToolbarOptionsButCutIsNotEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "TEXT";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Cut: true),
            readOnly: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.False(state.CutEnabled);
        Assert.Empty(state.ButtonItemsForToolbarOptions()!);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns only cut button when only cut is selected in toolbarOptions "
        + "and cut is enabled")]
    public void ReturnsOnlyCutButtonWhenOnlyCutIsSelectedInToolbarOptionsAndCutIsEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "TEXT";
        _controller.Text = text;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Cut: true),
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Selecting all.
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length);
        Assert.True(state.CutEnabled);

        List<ContextMenuButtonItem>? items = state.ButtonItemsForToolbarOptions();

        Assert.NotNull(items);
        Assert.Equal(1, items.Count);

        ContextMenuButtonItem cutButton = items![0];
        Assert.Equal(ContextMenuButtonType.Cut, cutButton.Type);

        cutButton.OnPressed?.Invoke();
        tester.Pump();

        Assert.Empty(_controller.Text);
        ClipboardData? data = Clipboard.GetData("text/plain").Await();
        Assert.NotNull(data);
        Assert.Equal(text, data!.Text);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns empty array when only copy is selected in toolbarOptions but "
        + "copy is not enabled")]
    public void ReturnsEmptyArrayWhenOnlyCopyIsSelectedInToolbarOptionsButCopyIsNotEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "TEXT";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Copy: true),
            obscureText: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.False(state.CopyEnabled);
        Assert.Empty(state.ButtonItemsForToolbarOptions()!);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns only copy button when only copy is selected in toolbarOptions "
        + "and copy is enabled")]
    public void ReturnsOnlyCopyButtonWhenOnlyCopyIsSelectedInToolbarOptionsAndCopyIsEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "TEXT";
        _controller.Text = text;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Copy: true),
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Selecting all.
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length);
        Assert.True(state.CopyEnabled);

        List<ContextMenuButtonItem>? items = state.ButtonItemsForToolbarOptions();

        Assert.NotNull(items);
        Assert.Equal(1, items.Count);

        ContextMenuButtonItem copyButton = items![0];
        Assert.Equal(ContextMenuButtonType.Copy, copyButton.Type);

        copyButton.OnPressed?.Invoke();
        tester.Pump();

        Assert.Equal(text, _controller.Text);
        ClipboardData? data = Clipboard.GetData("text/plain").Await();
        Assert.NotNull(data);
        Assert.Equal(text, data!.Text);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns empty array when only paste is selected in toolbarOptions but "
        + "paste is not enabled")]
    public void ReturnsEmptyArrayWhenOnlyPasteIsSelectedInToolbarOptionsButPasteIsNotEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "TEXT";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Paste: true),
            readOnly: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.False(state.PasteEnabled);
        Assert.Empty(state.ButtonItemsForToolbarOptions()!);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns only paste button when only paste is selected in "
        + "toolbarOptions and paste is enabled")]
    public void ReturnsOnlyPasteButtonWhenOnlyPasteIsSelectedInToolbarOptionsAndPasteIsEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "TEXT";
        _controller.Text = text;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(Paste: true),
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Moving caret to the end.
        _controller.Selection = TextSelection.Collapsed(offset: _controller.Text.Length);
        Assert.True(state.PasteEnabled);

        List<ContextMenuButtonItem>? items = state.ButtonItemsForToolbarOptions();

        Assert.NotNull(items);
        Assert.Equal(1, items.Count);

        ContextMenuButtonItem pasteButton = items![0];
        Assert.Equal(ContextMenuButtonType.Paste, pasteButton.Type);

        // Setting data which will be pasted into the clipboard.
        Clipboard.SetData(new ClipboardData(text: text)).Await();

        pasteButton.OnPressed?.Invoke();
        tester.Pump();

        Assert.Equal(text + text, _controller.Text);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns empty array when only selectAll is selected in toolbarOptions "
        + "but selectAll is not enabled")]
    public void ReturnsEmptyArrayWhenOnlySelectAllIsSelectedInToolbarOptionsButSelectAllIsNotEna()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "TEXT";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(SelectAll: true),
            readOnly: true,
            obscureText: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.False(state.SelectAllEnabled);
        Assert.Empty(state.ButtonItemsForToolbarOptions()!);
    }

    [Fact(DisplayName =
        "buttonItemsForToolbarOptions returns only selectAll button when only selectAll is selected in "
        + "toolbarOptions and selectAll is enabled")]
    public void ReturnsOnlySelectAllButtonWhenOnlySelectAllIsSelectedInToolbarOptionsAndSelectAl()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "TEXT";
        _controller.Text = text;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            toolbarOptions: new ToolbarOptions(SelectAll: true),
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        List<ContextMenuButtonItem>? items = state.ButtonItemsForToolbarOptions();

        Assert.NotNull(items);
        Assert.Equal(1, items.Count);

        ContextMenuButtonItem selectAllButton = items![0];
        Assert.Equal(ContextMenuButtonType.SelectAll, selectAllButton.Type);

        selectAllButton.OnPressed?.Invoke();
        tester.Pump();

        Assert.Equal(text, _controller.Text);
        Assert.Equal(text, state.TextEditingValue.Selection.TextInside(text));
    }

    [Fact(DisplayName = "Handles the read-only flag correctly")]
    public void HandlesTheReadOnlyFlagCorrectly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Lorem ipsum dolor sit amet";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            readOnly: true,
            controller: _controller,
            backgroundCursorColor: MaterialColors.Grey,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 5);
        tester.Pump();

        // On non-web platforms, a read-only field doesn't need a connection with
        // the platform.
        Assert.False(tester.TestTextInput.HasAnyClients);
    }

    [Fact(DisplayName = "Does not accept updates when read-only")]
    public void DoesNotAcceptUpdatesWhenReadOnly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Lorem ipsum dolor sit amet";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            readOnly: true,
            controller: _controller,
            backgroundCursorColor: MaterialColors.Grey,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        Assert.False(tester.TestTextInput.HasAnyClients);
    }

    [Fact(DisplayName = "Read-only fields do not format text")]
    public void ReadOnlyFieldsDoNotFormatText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Lorem ipsum dolor sit amet";
        SelectionChangedCause selectionCause = default;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            readOnly: true,
            controller: _controller,
            backgroundCursorColor: MaterialColors.Grey,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            onSelectionChanged: (selection, cause) => selectionCause = cause!.Value)));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        Assert.False(tester.TestTextInput.HasAnyClients);
    }

    [Theory(DisplayName = "Read-only fields can be traversed on all platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ReadOnlyFieldsCanBeTraversedOnAllPlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Column(
            children:
            [
                new EditableText(
                    focusNode: focusNode1,
                    autofocus: true,
                    controller: controller1,
                    backgroundCursorColor: MaterialColors.Grey,
                    style: TextStyle,
                    cursorColor: CursorColor),
                new EditableText(
                    readOnly: true,
                    focusNode: focusNode2,
                    controller: controller2,
                    backgroundCursorColor: MaterialColors.Grey,
                    style: TextStyle,
                    cursorColor: CursorColor),
            ])));

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        // Change focus to the readonly EditableText.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);

        Assert.False(focusNode1.HasPrimaryFocus);
        Assert.True(focusNode2.HasPrimaryFocus);

        // Change focus back to the first EditableText.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Sends \"updateConfig\" when read-only flag is flipped")]
    public void SendsUpdateConfigWhenReadOnlyFlagIsFlipped()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool readOnly = true;
        StateSetter setState = null!;
        _controller.Text = "Lorem ipsum dolor sit amet";

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new EditableText(
                readOnly: readOnly,
                controller: _controller,
                backgroundCursorColor: MaterialColors.Grey,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor);
        })));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        Assert.False(tester.TestTextInput.HasAnyClients);

        setState(() => readOnly = false);
        tester.Pump();

        Assert.True(tester.TestTextInput.HasAnyClients);
        Assert.False((bool)tester.TestTextInput.SetClientArgs!["readOnly"]!);
    }

    [Fact(DisplayName = "Sends \"updateConfig\" when obscureText is flipped")]
    public void SendsUpdateConfigWhenObscureTextIsFlipped()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool obscureText = true;
        StateSetter setState = null!;
        _controller.Text = "Lorem";

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new EditableText(
                obscureText: obscureText,
                controller: _controller,
                backgroundCursorColor: MaterialColors.Grey,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor);
        })));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        Assert.True((bool)tester.TestTextInput.SetClientArgs!["obscureText"]!);

        setState(() => obscureText = false);
        tester.Pump();

        Assert.False((bool)tester.TestTextInput.SetClientArgs!["obscureText"]!);
    }

    [Fact(DisplayName = "Sends \"updateConfig\" when keyboardType is changed")]
    public void SendsUpdateConfigWhenKeyboardTypeIsChanged()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        TextInputType keyboardType = TextInputType.Text;
        StateSetter setState = null!;
        _controller.Text = "Lorem";

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new EditableText(
                keyboardType: keyboardType,
                controller: _controller,
                backgroundCursorColor: MaterialColors.Grey,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor);
        })));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        Assert.Equal(
            "TextInputType.text",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!).GetValueOrDefault("name"));

        setState(() => keyboardType = TextInputType.Number);
        tester.Pump();

        Assert.Equal(
            "TextInputType.number",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!).GetValueOrDefault("name"));
    }

    [Fact(DisplayName = "Sends viewId and updates config when it changes")]
    public void SendsViewIdAndUpdatesConfigWhenItChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        int viewId = 14;
        StateSetter setState = null!;
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(
            new StatefulBuilder(builder: (context, stateSetter) =>
            {
                setState = stateSetter;
                return new View(
                    view: FakeView.Create(tester.View, viewId: viewId),
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new Directionality(
                            textDirection: TextDirection.Ltr,
                            child: new EditableText(
                                key: key,
                                controller: _controller,
                                backgroundCursorColor: MaterialColors.Grey,
                                focusNode: _focusNode,
                                style: TextStyle,
                                cursorColor: CursorColor))));
            }),
            wrapWithView: false);

        // Focus the field to establish the input connection.
        _focusNode.RequestFocus();
        tester.Pump();

        Assert.Equal(14, tester.TestTextInput.SetClientArgs!["viewId"]);
        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall("TextInput.setClient"));
        tester.TestTextInput.Log.Clear();

        setState(() => viewId = 15);
        tester.Pump();

        Assert.Equal(15, tester.TestTextInput.SetClientArgs!["viewId"]);
        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall("TextInput.updateConfig"));
        tester.TestTextInput.Log.Clear();
    }

    [Fact(DisplayName = "Fires onChanged when text changes via TextSelectionOverlay")]
    public void FiresOnChangedWhenTextChangesViaTextSelectionOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        string? changedValue = null;
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            onChanged: value => changedValue = value));
        tester.PumpWidget(widget);

        // Populate a fake clipboard.
        const string clipboardContent = "Dobunezumi mitai ni utsukushiku naritai";
        Clipboard.SetData(new ClipboardData(text: clipboardContent)).Await();

        // Long-press to bring up the text editing controls.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Paste"));
        tester.Pump();

        Assert.Equal(clipboardContent, changedValue);
    }

    public static TheoryData<TextInputAction> FocusVariants => new(Enum.GetValues<TextInputAction>());

    [Theory(DisplayName = "Handles focus correctly when action is invoked")]
    [MemberData(nameof(FocusVariants))]
    public void HandlesFocusCorrectlyWhenActionIsInvoked(TextInputAction action)
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // The expectations for each of the types of TextInputAction.
        Dictionary<TextInputAction, bool> actionShouldLoseFocus = new Dictionary<TextInputAction, bool>
        {
            [TextInputAction.None] = false,
            [TextInputAction.Unspecified] = false,
            [TextInputAction.Done] = true,
            [TextInputAction.Go] = true,
            [TextInputAction.Search] = true,
            [TextInputAction.Send] = true,
            [TextInputAction.ContinueAction] = false,
            [TextInputAction.Join] = false,
            [TextInputAction.Route] = false,
            [TextInputAction.EmergencyCall] = false,
            [TextInputAction.Newline] = true,
            [TextInputAction.Next] = true,
            [TextInputAction.Previous] = true,
        };

        Assert.True(actionShouldLoseFocus.ContainsKey(action));

        void EnsureCorrectFocusHandlingForAction(
            TextInputAction action,
            bool shouldLoseFocus,
            bool shouldFocusNext = false,
            bool shouldFocusPrevious = false)
        {
            var previousKey = new LabeledGlobalKey<State>(null);
            var nextKey = new LabeledGlobalKey<State>(null);

            Widget widget = new MaterialApp(home: new Column(
                children:
                [
                    new TextButton(child: new Text("Previous Widget", key: previousKey), onPressed: () => { }),
                    new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        selectionControls: MaterialTextSelectionControls.Instance,
                        keyboardType: TextInputType.Text,
                        autofocus: true),
                    new TextButton(child: new Text("Next Widget", key: nextKey), onPressed: () => { }),
                ]));
            tester.PumpWidget(widget);

            Assert.True(_focusNode.HasFocus);

            tester.TestTextInput.ReceiveAction(action);
            tester.Pump();

            Assert.Equal(shouldFocusNext, Focus.Of(nextKey.CurrentContext!).HasFocus);
            Assert.Equal(shouldFocusPrevious, Focus.Of(previousKey.CurrentContext!).HasFocus);
            Assert.Equal(!shouldLoseFocus, _focusNode.HasFocus);
        }

        try
        {
            EnsureCorrectFocusHandlingForAction(
                action,
                shouldLoseFocus: actionShouldLoseFocus[action]!,
                shouldFocusNext: action == TextInputAction.Next,
                shouldFocusPrevious: action == TextInputAction.Previous);
        }
        catch (PlatformException )
        {
            // on Android, continueAction isn't supported.
            Assert.Equal(TextInputAction.ContinueAction, action);
        }
    }

    [Fact(DisplayName =
        "Does not lose focus by default when \"done\" action is pressed and onEditingComplete is provided")]
    public void DoesNotLoseFocusByDefaultWhenDoneActionIsPressedAndOnEditingCompleteIsProvided()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            onEditingComplete: () => { }));
        tester.PumpWidget(widget);

        // Select EditableText to give it focus.
        Finder textFinder = Find.ByType<EditableText>();
        tester.Tap(textFinder);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);

        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        tester.Pump();

        // Still has focus even though "done" was pressed because onEditingComplete
        // was provided and it overrides the default behavior.
        Assert.True(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "When \"done\" is pressed callbacks are invoked: onEditingComplete > onSubmitted")]
    public void WhenDoneIsPressedCallbacksAreInvokedOnEditingCompleteOnSubmitted()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool onEditingCompleteCalled = false;
        bool onSubmittedCalled = false;

        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            onEditingComplete: () =>
            {
                onEditingCompleteCalled = true;
                Assert.False(onSubmittedCalled);
            },
            onSubmitted: value =>
            {
                onSubmittedCalled = true;
                Assert.True(onEditingCompleteCalled);
            }));
        tester.PumpWidget(widget);

        // Select EditableText to give it focus.
        Finder textFinder = Find.ByType<EditableText>();
        tester.Tap(textFinder);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);

        // The execution path starting with receiveAction() will trigger the
        // onEditingComplete and onSubmission callbacks.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
    }

    [Fact(DisplayName = "When \"next\" is pressed callbacks are invoked: onEditingComplete > onSubmitted")]
    public void WhenNextIsPressedCallbacksAreInvokedOnEditingCompleteOnSubmitted()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool onEditingCompleteCalled = false;
        bool onSubmittedCalled = false;

        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            onEditingComplete: () =>
            {
                onEditingCompleteCalled = true;
                Assert.True(!onSubmittedCalled);
            },
            onSubmitted: value =>
            {
                onSubmittedCalled = true;
                Assert.True(onEditingCompleteCalled);
            }));
        tester.PumpWidget(widget);

        // Select EditableText to give it focus.
        Finder textFinder = Find.ByType<EditableText>();
        tester.Tap(textFinder);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);

        // The execution path starting with receiveAction() will trigger the
        // onEditingComplete and onSubmission callbacks.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
    }

    [Fact(DisplayName =
        "When \"newline\" action is called on a Editable text with maxLines == 1 callbacks are invoked: "
        + "onEditingComplete > onSubmitted")]
    public void WhenNewlineActionIsCalledOnAEditableTextWithMaxLines1CallbacksAreInvokedOnEditin()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool onEditingCompleteCalled = false;
        bool onSubmittedCalled = false;

        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            onEditingComplete: () =>
            {
                onEditingCompleteCalled = true;
                Assert.True(!onSubmittedCalled);
            },
            onSubmitted: value =>
            {
                onSubmittedCalled = true;
                Assert.True(onEditingCompleteCalled);
            }));
        tester.PumpWidget(widget);

        // Select EditableText to give it focus.
        Finder textFinder = Find.ByType<EditableText>();
        tester.Tap(textFinder);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);

        // The execution path starting with receiveAction() will trigger the
        // onEditingComplete and onSubmission callbacks.
        tester.TestTextInput.ReceiveAction(TextInputAction.Newline);
    }

    [Fact(DisplayName =
        "When \"newline\" action is called on a Editable text with maxLines != 1, onEditingComplete and "
        + "onSubmitted callbacks are not invoked.")]
    public void WhenNewlineActionIsCalledOnAEditableTextWithMaxLines1OnEditingCompleteAndOnSubmi()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool onEditingCompleteCalled = false;
        bool onSubmittedCalled = false;

        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            maxLines: 3,
            onEditingComplete: () => onEditingCompleteCalled = true,
            onSubmitted: value => onSubmittedCalled = true));
        tester.PumpWidget(widget);

        // Select EditableText to give it focus.
        Finder textFinder = Find.ByType<EditableText>();
        tester.Tap(textFinder);
        tester.Pump();

        Assert.True(_focusNode.HasFocus);

        // The execution path starting with receiveAction() will trigger the
        // onEditingComplete and onSubmission callbacks.
        tester.TestTextInput.ReceiveAction(TextInputAction.Newline);

        // These callbacks shouldn't have been triggered.
        Assert.True(!onSubmittedCalled);
        Assert.True(!onEditingCompleteCalled);
    }

    [Fact(DisplayName =
        "finalizeEditing should reset the input connection when shouldUnfocus is true but the unfocus is cancelled")]
    public void FinalizeEditingShouldResetTheInputConnectionWhenShouldUnfocusIsTrueButTheUnfocus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/84240 .
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            focusNode: _focusNode,
            controller: _controller,
            onSubmitted: value => { }));
        tester.PumpWidget(widget);
        _focusNode.RequestFocus();
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
        tester.TestTextInput.Log.Clear();

        // This should unfocus the field. Don't restart the input.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.False(ContainsAllInOrder(tester.TestTextInput.Log, [MatchesMethodCall(
            "TextInput.clearClient"), MatchesMethodCall("TextInput.setClient")]));

        widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            focusNode: _focusNode,
            controller: _controller,
            onSubmitted: value => _focusNode.RequestFocus()));
        tester.PumpWidget(widget);

        _focusNode.RequestFocus();
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
        tester.TestTextInput.Log.Clear();

        // This will attempt to unfocus the field but the onSubmitted callback
        // will cancel that. Restart the input connection in this case.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.True(ContainsAllInOrder(
            tester.TestTextInput.Log,
            [MatchesMethodCall("TextInput.clearClient"), MatchesMethodCall("TextInput.setClient")]));

        tester.TestTextInput.Log.Clear();
        // TextInputAction.unspecified does not unfocus the input field by default.
        tester.TestTextInput.ReceiveAction(TextInputAction.Unspecified);
        Assert.False(ContainsAllInOrder(tester.TestTextInput.Log, [MatchesMethodCall(
            "TextInput.clearClient"), MatchesMethodCall("TextInput.setClient")]));
    }

    [Fact(DisplayName = "requesting focus in the onSubmitted callback should keep the onscreen keyboard visible")]
    public void RequestingFocusInTheOnSubmittedCallbackShouldKeepTheOnscreenKeyboardVisible()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/95154 .
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            focusNode: _focusNode,
            controller: _controller,
            onSubmitted: value => _focusNode.RequestFocus()));
        tester.PumpWidget(widget);

        _focusNode.RequestFocus();
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
        tester.TestTextInput.Log.Clear();

        // This will attempt to unfocus the field but the onSubmitted callback
        // will cancel that. Restart the input connection in this case.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.True(ContainsAllInOrder(
            tester.TestTextInput.Log,
            [MatchesMethodCall("TextInput.clearClient"), MatchesMethodCall(
                "TextInput.setClient"), MatchesMethodCall("TextInput.show")]));

        tester.TestTextInput.Log.Clear();
        // TextInputAction.unspecified does not unfocus the input field by default.
        tester.TestTextInput.ReceiveAction(TextInputAction.Unspecified);
        Assert.False(ContainsAllInOrder(tester.TestTextInput.Log, [
                    MatchesMethodCall("TextInput.clearClient"),
                    MatchesMethodCall("TextInput.setClient"),
                    MatchesMethodCall("TextInput.show"),
                ]));
    }

    [Fact(DisplayName = "does not request keyboard after the keyboard changes the selection")]
    public void DoesNotRequestKeyboardAfterTheKeyboardChangesTheSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/154156.
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            focusNode: _focusNode,
            controller: _controller));
        _controller.Value = new TextEditingValue(text: "123", selection: TextSelection.Collapsed(offset: 0));
        tester.PumpWidget(widget);

        _focusNode.RequestFocus();
        tester.Pump();

        Assert.True(_focusNode.HasFocus);
        tester.TestTextInput.Log.Clear();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UserUpdateTextEditingValue(
            new TextEditingValue(text: "123", selection: TextSelection.Collapsed(offset: 1)),
            SelectionChangedCause.Keyboard);

        Assert.DoesNotContain("TextInput.show", tester.TestTextInput.Log.Select(m => m.Method));
    }

    [Fact(DisplayName =
        "iOS autocorrection rectangle should appear on demand and dismiss when the text changes or when focus is lost")]
    public void IOSAutocorrectionRectangleShouldAppearOnDemandAndDismissWhenTheTextChangesOrWhen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var rectColor = new Color(0xFFFF0000);
        _controller.Text = "ABCDEFG";

        void VerifyAutocorrectionRectVisibility(bool expectVisible)
        {
            PaintPattern Evaluate()
            {
                if (expectVisible)
                {
                    return PaintPattern.Paints
                        .Something(call =>
                        {
                            if (call.Method != "drawRect")
                            {
                                return false;
                            }
                            var paint = call.Paint!;
                            return paint.Color == rectColor;
                        });
                }
                else
                {
                    return PaintPattern.Paints
                        .Everything(call =>
                        {
                            if (call.Method != "drawRect")
                            {
                                return true;
                            }
                            var paint = call.Paint!;
                            if (paint.Color != rectColor)
                            {
                                return true;
                            }
                            throw new InvalidOperationException(
                                $"Expected: autocorrection rect not visible, found: {call.Rect}");
                        });
                }
            }

            PaintAssert.Paints(WidgetsTestUtils.FindRenderEditable(tester), Evaluate());
        }

        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            autocorrectionTextRectColor: rectColor,
            showCursor: false,
            onEditingComplete: () => { }));

        tester.PumpWidget(widget);

        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.True(_focusNode.HasFocus);

        // The prompt rect should be invisible initially.
        VerifyAutocorrectionRectVisibility(expectVisible: false);

        state.ShowAutocorrectionPromptRect(0, 1);
        tester.Pump();

        // Show prompt rect when told to.
        VerifyAutocorrectionRectVisibility(expectVisible: true);

        tester.EnterText(Find.ByType<EditableText>(), "12345");
        tester.Pump();
        VerifyAutocorrectionRectVisibility(expectVisible: false);

        state.ShowAutocorrectionPromptRect(0, 1);
        tester.Pump();

        VerifyAutocorrectionRectVisibility(expectVisible: true);

        // Unfocus, prompt rect should go away.
        _focusNode.Unfocus();
        tester.PumpAndSettle();

        VerifyAutocorrectionRectVisibility(expectVisible: false);
    }

    [Theory(DisplayName = "iOS autocorrect value is inferred from AutofillHints - username")]
    [InlineData(TargetPlatform.IOS)]
    public void IOSAutocorrectValueIsInferredFromAutofillHintsUsername(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor,
                    autofillHints: [AutofillHints.Username]))));

        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.Autocorrect);
    }

    [Theory(DisplayName = "iOS autocorrect value is inferred from AutofillHints - password")]
    [InlineData(TargetPlatform.IOS)]
    public void IOSAutocorrectValueIsInferredFromAutofillHintsPassword(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor,
                    autofillHints: [AutofillHints.Password]))));

        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.Autocorrect);
    }

    [Theory(DisplayName = "iOS autocorrect value is inferred from AutofillHints - newPassword")]
    [InlineData(TargetPlatform.IOS)]
    public void IOSAutocorrectValueIsInferredFromAutofillHintsNewPassword(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor,
                    autofillHints: [AutofillHints.NewPassword]))));

        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.Autocorrect);
    }

    [Fact(DisplayName = "Changing controller updates EditableText")]
    public void ChangingControllerUpdatesEditableText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller1 = new TextEditingController(text: "Wibble");
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController(text: "Wobble");
        tester.AddTearDown(() => controller2.Dispose());
        var currentController = controller1;
        StateSetter setState = null!;

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) =>
            {
                setState = setter;
                return new MaterialApp(home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                            backgroundCursorColor: MaterialColors.Grey,
                            controller: currentController,
                            focusNode: _focusNode,
                            style: Typography.Material2018().Black.TitleMedium!,
                            cursorColor: MaterialColors.Blue,
                            selectionControls: MaterialTextSelectionControls.Instance,
                            keyboardType: TextInputType.Text,
                            onChanged: value => { }))))));
            });
        }

        tester.PumpWidget(BuildBuilder());
        tester.Pump();
        // An extra pump to allow focus request to go through.
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        tester.ShowKeyboard(Find.ByType<EditableText>());

        // Verify TextInput.setEditingState and TextInput.setEditableSizeAndTransform are
        // both fired with updated text when controller is replaced.
        setState(() => currentController = controller2);
        tester.Pump();

        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditingState",
            new Dictionary<string, object?>
            {
                ["text"] = "Wobble",
                ["selectionBase"] = -1,
                ["selectionExtent"] = -1,
                ["selectionAffinity"] = "TextAffinity.downstream",
                ["selectionIsDirectional"] = false,
                ["composingBase"] = -1,
                ["composingExtent"] = -1,
            },
            log.Last(m => m.Method == "TextInput.setEditingState"));
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 14,
                ["transform"] = Matrix4.TranslationValues(0.0, 293.0, 0.0).Storage.ToList(),
            },
            log.Last(m => m.Method == "TextInput.setEditableSizeAndTransform"));
    }

    [Fact(DisplayName = "EditableText identifies as text field (w/ focus) in semantics")]
    public void EditableTextIdentifiesAsTextFieldWFocusInSemantics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable);

        tester.Tap(Find.ByType<EditableText>());
        tester.Idle();
        tester.Pump();

        semantics.ExpectIncludesNodeWith(
            flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable | SemanticsFlags.IsFocused);

        semantics.Dispose();
    }

    [Fact(DisplayName = "EditableText sets multi-line flag in semantics")]
    public void EditableTextSetsMultiLineFlagInSemantics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        maxLines: 3)))));

        semantics.ExpectIncludesNodeWith(
            flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable | SemanticsFlags.IsMultiline);

        semantics.Dispose();
    }

    [Fact(DisplayName = "EditableText includes text as value in semantics")]
    public void EditableTextIncludesTextAsValueInSemantics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);

        const string value1 = "EditableText content";
        _controller.Text = value1;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        semantics.ExpectIncludesNodeWith(
            flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable,
            value: value1);

        const string value2 = "Changed the EditableText content";
        _controller.Text = value2;
        tester.Idle();
        tester.Pump();

        semantics.ExpectIncludesNodeWith(
            flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable,
            value: value2);

        semantics.Dispose();
    }

    [Fact(DisplayName = "password fields become obscured with the right semantics when set")]
    public void PasswordFieldsBecomeObscuredWithTheRightSemanticsWhenSet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);

        const string originalText = "super-secret-password!!1";
        _controller.Text = originalText;

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        string expectedValue = string.Concat(Enumerable.Repeat("•", originalText.Length));

        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    TestSemantics.RootChild(
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        flags: SemanticsFlags.ScopesRoute,
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.IsTextField | SemanticsFlags.IsFocusable,
                                                value: originalText,
                                                inputType: SemanticsInputType.Text,
                                                textDirection: TextDirection.Ltr),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        _focusNode.RequestFocus();

        // Now change it to make it obscure text.
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            obscureText: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        Assert.Equal(expectedValue, ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);

        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    TestSemantics.RootChild(
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        flags: SemanticsFlags.ScopesRoute,
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.IsTextField
                                                    | SemanticsFlags.IsObscured
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.IsFocused,
                                                actions: SemanticsActions.MoveCursorBackwardByCharacter
                                                    | SemanticsActions.SetSelection
                                                    | SemanticsActions.SetText
                                                    | SemanticsActions.MoveCursorBackwardByWord,
                                                value: expectedValue,
                                                inputType: SemanticsInputType.Text,
                                                textDirection: TextDirection.Ltr,
                                                textSelection: false
                                                    ? new TextSelection(BaseOffset: 0, ExtentOffset: 24)
                                                    : TextSelection.Collapsed(offset: 24)),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "password fields can have their obscuring character customized")]
    public void PasswordFieldsCanHaveTheirObscuringCharacterCustomized()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string originalText = "super-secret-password!!1";
        _controller.Text = originalText;

        const string obscuringCharacter = "#";
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            obscuringCharacter: obscuringCharacter,
            obscureText: true,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        string expectedValue = string.Concat(Enumerable.Repeat(obscuringCharacter, originalText.Length));
        Assert.Equal(expectedValue, ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);
    }

    private void BuildApp(MockTextSelectionControls controls, FrameworkDartTester tester)
    {
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: controls)));
    }

    private MockTextSelectionControls _controls = null!;

    private void A11yCopyCutPasteSetUp()
    {
        _controller.Text = "test";
        _controller.Selection = TextSelection.Collapsed(offset: _controller.Text.Length);

        _controls = new MockTextSelectionControls();
    }

    [Fact(DisplayName = "a11y copy/cut/paste are exposed")]
    public void AreExposed()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        A11yCopyCutPasteSetUp();
        var semantics = new SemanticsTester(tester);

        _controls.TestCanCopy = false;
        _controls.TestCanCut = false;
        _controls.TestCanPaste = false;

        BuildApp(_controls, tester);
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        semantics.ExpectIncludesNodeWith(
            value: "test",
            actions: SemanticsActions.MoveCursorBackwardByCharacter
                | SemanticsActions.MoveCursorBackwardByWord
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText);

        _controls.TestCanCopy = true;
        BuildApp(_controls, tester);
        semantics.ExpectIncludesNodeWith(
            value: "test",
            actions: SemanticsActions.MoveCursorBackwardByCharacter
                | SemanticsActions.MoveCursorBackwardByWord
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Copy);

        _controls.TestCanCopy = false;
        _controls.TestCanPaste = true;
        BuildApp(_controls, tester);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(
            value: "test",
            actions: SemanticsActions.MoveCursorBackwardByCharacter
                | SemanticsActions.MoveCursorBackwardByWord
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Paste);

        _controls.TestCanPaste = false;
        _controls.TestCanCut = true;
        BuildApp(_controls, tester);
        semantics.ExpectIncludesNodeWith(
            value: "test",
            actions: SemanticsActions.MoveCursorBackwardByCharacter
                | SemanticsActions.MoveCursorBackwardByWord
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Cut);

        _controls.TestCanCopy = true;
        _controls.TestCanCut = true;
        _controls.TestCanPaste = true;
        BuildApp(_controls, tester);
        semantics.ExpectIncludesNodeWith(
            value: "test",
            actions: SemanticsActions.MoveCursorBackwardByCharacter
                | SemanticsActions.MoveCursorBackwardByWord
                | SemanticsActions.SetSelection
                | SemanticsActions.SetText
                | SemanticsActions.Cut
                | SemanticsActions.Copy
                | SemanticsActions.Paste);
        semantics.Dispose();
    }

    [Fact(DisplayName = "a11y copy/cut/paste can copy/cut/paste with a11y")]
    public void CanCopyCutPasteWithA11y()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        A11yCopyCutPasteSetUp();
        var semantics = new SemanticsTester(tester);

        _controls.TestCanCopy = true;
        _controls.TestCanCut = true;
        _controls.TestCanPaste = true;
        BuildApp(_controls, tester);
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;
        const int expectedNodeId = 4;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                children:
                                [
                                    new TestSemantics(
                                        id: 3,
                                        flags: SemanticsFlags.ScopesRoute,
                                        children:
                                        [
                                            TestSemantics.RootChild(
                                                id: expectedNodeId,
                                                flags: SemanticsFlags.IsTextField
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.IsFocused,
                                                actions: SemanticsActions.MoveCursorBackwardByCharacter
                                                    | SemanticsActions.MoveCursorBackwardByWord
                                                    | SemanticsActions.SetSelection
                                                    | SemanticsActions.SetText
                                                    | SemanticsActions.Copy
                                                    | SemanticsActions.Cut
                                                    | SemanticsActions.Paste,
                                                value: "test",
                                                inputType: SemanticsInputType.Text,
                                                textSelection: TextSelection.Collapsed(offset: _controller.Text.Length),
                                                textDirection: TextDirection.Ltr),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        owner.PerformAction(expectedNodeId, SemanticsActions.Copy);
        Assert.Equal(1, _controls.CopyCount);

        owner.PerformAction(expectedNodeId, SemanticsActions.Cut);
        Assert.Equal(1, _controls.CutCount);

        owner.PerformAction(expectedNodeId, SemanticsActions.Paste);
        Assert.Equal(1, _controls.PasteCount);

        semantics.Dispose();
    }

    [Fact(DisplayName = "a11y copy/cut/paste copying with a11y works even when toolbar is hidden")]
    public void CopyingWithA11yWorksEvenWhenToolbarIsHidden()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        A11yCopyCutPasteSetUp();
        void TestByControls(TextSelectionControls controls)
        {
            var semantics = new SemanticsTester(tester);
            var controller = new TextEditingController(text: "ABCDEFG");
            tester.AddTearDown(() => controller.Dispose());

            tester.PumpWidget(new MaterialApp(home: new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                selectionControls: controls)));
            tester.Tap(Find.ByType<EditableText>());
            tester.Pump();

            SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;
            SemanticsNode node = Find.Semantics.ByValue("ABCDEFG").Evaluate().First();
            int expectedNodeId = node.Id;

            Assert.True(controller.Value.Selection.IsCollapsed);

            controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: controller.Value.Text.Length);
            tester.Pump();

            Finds.Nothing(Find.Text("Copy"));

            owner.PerformAction(expectedNodeId, SemanticsActions.Copy);
            Assert.Null(tester.TakeException());
            Assert.Equal("ABCDEFG", Clipboard.GetData(Clipboard.KTextPlain).Await()!.Text);

            semantics.Dispose();
        }

        TestByControls(MaterialTextSelectionControls.Instance);
        TestByControls(CupertinoTextSelectionControls.Instance);
    }

    [DebugOnlyFact(DisplayName = "reporting error when Clipboard.setData fails in copySelection")]
    public void ReportingErrorWhenClipboardSetDataFailsInCopySelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? originalOnError = FlutterError.OnError;
        FlutterError.OnError = details => errors.Add(details);
        tester.AddTearDown(() => FlutterError.OnError = originalOnError);

        var controller = new TextEditingController(text: "test data");
        tester.AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: controller,
            focusNode: focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 4);
        tester.Pump();

        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.setData")
            {
                throw new Exception("Clipboard error");
            }
            return null;
        });

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.CopySelection(SelectionChangedCause.Toolbar);

        tester.Idle();

        Assert.NotEmpty(errors);
        Assert.Contains("Clipboard error", errors[0].Exception.ToString()!);
        Assert.Contains("while copying selection", errors[0].Context!.ToString()!);
    }

    [Fact(DisplayName = "can set text with a11y")]
    public void CanSetTextWithA11y()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;
        const int expectedNodeId = 4;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                children:
                                [
                                    new TestSemantics(
                                        id: 3,
                                        flags: SemanticsFlags.ScopesRoute,
                                        children:
                                        [
                                            TestSemantics.RootChild(
                                                id: expectedNodeId,
                                                flags: SemanticsFlags.IsTextField
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.IsFocused,
                                                actions: SemanticsActions.SetSelection | SemanticsActions.SetText,
                                                inputType: SemanticsInputType.Text,
                                                textSelection: TextSelection.Collapsed(offset: _controller.Text.Length),
                                                textDirection: TextDirection.Ltr),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        Assert.Equal("", _controller.Text);
        owner.PerformAction(expectedNodeId, SemanticsActions.SetText, "how are you");
        Assert.Equal("how are you", _controller.Text);

        semantics.Dispose();
    }

    [Fact(DisplayName = "allows customizing text style in subclasses")]
    public void AllowsCustomizingTextStyleInSubclasses()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Hello World";

        tester.PumpWidget(new MaterialApp(home: new CustomStyleEditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor)));

        // Simulate selection change via tap to show handles.
        RenderEditable render = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.Equal(FontStyle.Italic, render.Text!.Style!.FontStyle);
    }

    [Fact(DisplayName = "default keyboardAppearance is respected")]
    public void DefaultKeyboardAppearanceIsRespected()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/22212.
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        MethodCall setClient = log[0];
        Assert.Equal("TextInput.setClient", setClient.Method);
        Assert.Equal(
            "Brightness.light",
            ((Dictionary<string, object?>)((IEnumerable<object?>)setClient.Arguments!).Last()!)
                .GetValueOrDefault("keyboardAppearance"));
    }

    [Fact(DisplayName = "location of widget is sent on show keyboard")]
    public void LocationOfWidgetIsSentOnShowKeyboard()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        MethodCall methodCall = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 600,
                ["transform"] = Matrix4.Identity().Storage.ToList(),
            },
            methodCall);
    }

    [Fact(DisplayName = "transform and size is reset when text connection opens")]
    public void TransformAndSizeIsResetWhenTextConnectionOpens()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());
        controller1.Text = "Text1";
        controller2.Text = "Text2";

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(
                    crossAxisAlignment: CrossAxisAlignment.Start,
                    children:
                    [
                        new EditableText(
                            key: new ValueKey<string>(controller1.Text),
                            controller: controller1,
                            focusNode: focusNode1,
                            style: Typography.Material2018().Black.TitleMedium!,
                            cursorColor: MaterialColors.Blue,
                            backgroundCursorColor: MaterialColors.Grey),
                        new SizedBox(height: 200.0),
                        new EditableText(
                            key: new ValueKey<string>(controller2.Text),
                            controller: controller2,
                            focusNode: focusNode2,
                            style: Typography.Material2018().Black.TitleMedium!,
                            cursorColor: MaterialColors.Blue,
                            backgroundCursorColor: MaterialColors.Grey,
                            minLines: 10,
                            maxLines: 20),
                        new SizedBox(height: 100.0),
                    ]))));

        tester.ShowKeyboard(Find.ByKey(new ValueKey<string>(controller1.Text)));
        MethodCall methodCall = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 14,
                ["transform"] = Matrix4.Identity().Storage.ToList(),
            },
            methodCall);

        log.Clear();

        // Move to the next editable text.
        tester.ShowKeyboard(Find.ByKey(new ValueKey<string>(controller2.Text)));
        MethodCall methodCall2 = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 140.0,
                ["transform"] = new List<double> { 1.0,
                    0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 214.0, 0.0, 1.0 },
            },
            methodCall2);

        log.Clear();

        // Move back to the first editable text.
        tester.ShowKeyboard(Find.ByKey(new ValueKey<string>(controller1.Text)));
        MethodCall methodCall3 = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 14,
                ["transform"] = Matrix4.Identity().Storage.ToList(),
            },
            methodCall3);
    }

    [Fact(DisplayName = "size and transform are sent when they change")]
    public void SizeAndTransformAreSentWhenTheyChange()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        var offset = new Offset(10.0, 20.0);
        var transformButtonKey = new ValueKey<string>("transformButton");
        tester.PumpWidget(new TransformedEditableText(offset: offset, transformButtonKey: transformButtonKey));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        MethodCall methodCall = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 14,
                ["transform"] = Matrix4.Identity().Storage.ToList(),
            },
            methodCall);

        log.Clear();
        tester.Tap(Find.ByKey(transformButtonKey));
        tester.PumpAndSettle();

        // There should be a new platform message updating the transform.
        methodCall = log.First(m => m.Method == "TextInput.setEditableSizeAndTransform");
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditableSizeAndTransform",
            new Dictionary<string, object?>
            {
                ["width"] = 800,
                ["height"] = 14,
                ["transform"] = Matrix4.TranslationValues(offset.Dx, offset.Dy, 0.0).Storage.ToList(),
            },
            methodCall);
    }

    private Widget BuildBuilder()
    {
        return new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                    backgroundCursorColor: MaterialColors.Grey,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: MaterialColors.Blue,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    onChanged: value => { }))))));
    }

    [Fact(DisplayName = "setCaretRect called with proper coordinates")]
    public void CalledWithProperCoordinates()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(text: string.Concat(Enumerable.Repeat("a", 50)));
        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setCaretRect",
                args: [
                    ContainsPair("x", EqualTo(700)),
                    ContainsPair("y", EqualTo(0)),
                    ContainsPair("width", EqualTo(2)),
                    ContainsPair("height", EqualTo(14))]));

        tester.TestTextInput.Log.Clear();

        _controller.Value = new TextEditingValue(
            text: string.Concat(Enumerable.Repeat("a", 50)),
            selection: new TextSelection(BaseOffset: 0, ExtentOffset: 0));
        tester.Pump();

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setCaretRect",
                args: [
                    ContainsPair("x", EqualTo(0)),
                    ContainsPair("y", EqualTo(0))]));
    }

    [Fact(DisplayName = "setCaretRect only send updates when necessary")]
    public void OnlySendUpdatesWhenNecessary()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(text: string.Concat(Enumerable.Repeat("a", 100)));
        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall("TextInput.setCaretRect"));

        tester.TestTextInput.Log.Clear();

        // Should not send updates every frame.
        tester.Pump();

        Assert.DoesNotContain(tester.TestTextInput.Log, MatchesMethodCall("TextInput.setCaretRect"));
    }

    [Fact(DisplayName = "setCaretRect set to selection start on forward selection")]
    public void SetToSelectionStartOnForwardSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(
            text: string.Concat(Enumerable.Repeat("a", 100)),
            selection: new TextSelection(BaseOffset: 10, ExtentOffset: 30));
        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setCaretRect",
                args: [
                    ContainsPair("x", EqualTo(140)),
                    ContainsPair("y", EqualTo(0))]));
    }

    [Fact(DisplayName = "setCaretRect set to selection start on reversed selection")]
    public void SetToSelectionStartOnReversedSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(
            text: string.Concat(Enumerable.Repeat("a", 100)),
            selection: new TextSelection(BaseOffset: 30, ExtentOffset: 10));
        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setCaretRect",
                args: [
                    ContainsPair("x", EqualTo(140)),
                    ContainsPair("y", EqualTo(0))]));
    }

    private Widget SetMarkedTextRectBuildBuilder()
    {
        return new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                    backgroundCursorColor: MaterialColors.Grey,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: MaterialColors.Blue,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    onChanged: value => { }))))));
    }

    [Fact(DisplayName = "setMarkedTextRect called when the composing range changes")]
    public void CalledWhenTheComposingRangeChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(text: string.Concat(Enumerable.Repeat("a", 100)));
        tester.PumpWidget(SetMarkedTextRectBuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setMarkedTextRect",
                args: [ContainsPair("width", LessThanOrEqualTo(5)), ContainsPair("x", LessThanOrEqualTo(1))]));

        tester.TestTextInput.Log.Clear();

        _controller.Value =
            CollapsedAtEnd(string.Concat(Enumerable.Repeat("a", 100))).CopyWith(composing: new TextRange(
            Start: 0,
            End: 10));
        tester.Pump();

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
            "TextInput.setMarkedTextRect", args: [ContainsPair("width", GreaterThanOrEqualTo(10))]));
    }

    [Fact(DisplayName = "setMarkedTextRect only send updates when necessary")]
    public void SetMarkedTextRectOnlySendUpdatesWhenNecessary()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(
            text: string.Concat(Enumerable.Repeat("a", 100)),
            composing: new TextRange(Start: 0, End: 10));
        tester.PumpWidget(SetMarkedTextRectBuildBuilder());
        tester.ShowKeyboard(Find.ByType<EditableText>());

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall("TextInput.setMarkedTextRect"));

        tester.TestTextInput.Log.Clear();

        // Should not send updates every frame.
        tester.Pump();

        Assert.DoesNotContain(tester.TestTextInput.Log, MatchesMethodCall("TextInput.setMarkedTextRect"));
    }

    [Fact(DisplayName = "setMarkedTextRect zero matrix paint transform")]
    public void ZeroMatrixPaintTransform()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(
            text: string.Concat(Enumerable.Repeat("a", 100)),
            composing: new TextRange(Start: 0, End: 10));
        // Use a FittedBox with an zero-sized child to set the paint transform
        // to the zero matrix.
        tester.PumpWidget(new FittedBox(child: SizedBox.FromSize(
            size: Size.Zero,
            child: SetMarkedTextRectBuildBuilder())));
        tester.ShowKeyboard(Find.ByType<EditableText>());
        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setMarkedTextRect",
                args: [
                    ContainsPair("width", IsNotNaN()),
                    ContainsPair("height", IsNotNaN()),
                    ContainsPair("x", IsNotNaN()),
                    ContainsPair("y", IsNotNaN())]));
    }

    [Fact(DisplayName = "custom keyboardAppearance is respected")]
    public void CustomKeyboardAppearanceIsRespected()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/22212.
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardAppearance: Brightness.Dark))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        MethodCall setClient = log[0];
        Assert.Equal("TextInput.setClient", setClient.Method);
        Assert.Equal(
            "Brightness.dark",
            ((Dictionary<string, object?>)((IEnumerable<object?>)setClient.Arguments!).Last()!)
                .GetValueOrDefault("keyboardAppearance"));
    }

    [Fact(DisplayName = "Composing text is underlined and underline is cleared when losing focus")]
    public void ComposingTextIsUnderlinedAndUnderlineIsClearedWhenLosingFocus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(
            text: "text composing text",
            selection: TextSelection.Collapsed(offset: 14),
            composing: new TextRange(Start: 5, End: 14));

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            autofocus: true,
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            onEditingComplete: () => { })));

        Assert.True(_focusNode.HasFocus);
        // Autofocus has a one frame delay.
        tester.Pump();

        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        // The actual text span is split into 3 parts with the middle part underlined.
        Assert.Equal(3, ((TextSpan)renderEditable.Text!).Children!.Count);
        var textSpan = (TextSpan)((TextSpan)renderEditable.Text!).Children![1];
        Assert.Equal("composing", textSpan.Text);
        Assert.Equal(TextDecoration.Underline, textSpan.Style!.Decoration);

        _focusNode.Unfocus();
        // Drain microtasks.
        tester.Idle();
        tester.Pump();

        Assert.Null(((TextSpan)renderEditable.Text!).Children);
        // Everything's just formatted the same way now.
        Assert.Equal("text composing text", ((TextSpan)renderEditable.Text!).Text);
        Assert.Null(renderEditable.Text!.Style!.Decoration);
    }

    [Fact(DisplayName = "text selection toolbar visibility")]
    public void TextSelectionToolbarVisibility()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "hello \n" + " world \n" + " this \n" + " is \n" + " text";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Container(
                height: 50.0,
                color: MaterialColors.White,
                child: new EditableText(
                    showSelectionHandles: true,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    selectionColor: MaterialColors.LightBlueAccent,
                    maxLines: 3)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());

        // Select the first word. And show the toolbar.
        tester.TapAt(new Offset(20.0, 10.0));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();

        // Find the toolbar fade transition while the toolbar is still visible.
        List<FadeTransition> transitionsBefore = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionToolbarWrapper"),
            matching: Find.ByType<FadeTransition>()).Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();

        Assert.Equal(1, transitionsBefore.Count);

        FadeTransition toolbarBefore = transitionsBefore[0];

        Assert.Equal(1.0, toolbarBefore.Opacity.Value);

        // Scroll until the selection is no longer within view.
        scrollable.Controller!.JumpTo(50.0);
        tester.PumpAndSettle();

        // Try to find the toolbar fade transition after the toolbar has been hidden
        // as a result of a scroll. This removes the toolbar overlay entry so no fade
        // transition should be found.
        List<FadeTransition> transitionsAfter = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionToolbarWrapper"),
            matching: Find.ByType<FadeTransition>()).Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();
        Assert.Equal(0, transitionsAfter.Count);
        Assert.NotNull(state.SelectionOverlay);
        Assert.False(state.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "text selection handle visibility")]
    public void TextSelectionHandleVisibility()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Text with two separate words to select.
        _controller.Text = "XXXXX          XXXXX";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    showSelectionHandles: true,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());

        bool expectedLeftVisibleBefore = false;
        bool expectedRightVisibleBefore = false;

        void VerifyVisibility(
            HandlePositionInViewport leftPosition,
            bool expectedLeftVisible,
            HandlePositionInViewport rightPosition,
            bool expectedRightVisible)
        {
            tester.Pump();

            // Check the signal from RenderEditable about whether they're within the
            // viewport.
            Assert.Equal(expectedLeftVisible, renderEditable.SelectionStartInViewport.Value);
            Assert.Equal(expectedRightVisible, renderEditable.SelectionEndInViewport.Value);

            // Check that the animations are functional and going in the right
            // direction.
            List<FadeTransition> transitions = Find.Descendant(
                of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
                matching: Find.ByType<FadeTransition>()).Evaluate().Select(e =>
                    e.Widget).Cast<FadeTransition>().ToList();
            Assert.Equal(2, transitions.Count);
            FadeTransition left = transitions[0];
            FadeTransition right = transitions[1];

            if (expectedLeftVisibleBefore)
            {
                Assert.Equal(1.0, left.Opacity.Value);
            }
            if (expectedRightVisibleBefore)
            {
                Assert.Equal(1.0, right.Opacity.Value);
            }

            tester.Pump(SelectionOverlay.FadeDuration / 2);

            if (expectedLeftVisible != expectedLeftVisibleBefore)
            {
                Assert.Equal(0.5, left.Opacity.Value);
            }
            if (expectedRightVisible != expectedRightVisibleBefore)
            {
                Assert.Equal(0.5, right.Opacity.Value);
            }

            tester.Pump(SelectionOverlay.FadeDuration / 2);

            if (expectedLeftVisible)
            {
                Assert.Equal(1.0, left.Opacity.Value);
            }
            if (expectedRightVisible)
            {
                Assert.Equal(1.0, right.Opacity.Value);
            }

            expectedLeftVisibleBefore = expectedLeftVisible;
            expectedRightVisibleBefore = expectedRightVisible;

            // Check that the handles' positions are correct.
            var handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
                of: Find.ByType<CompositedTransformFollower>(),
                matching: Find.ByType<Padding>())).ToList();

            Size viewport = renderEditable.Size;

            void TestPosition(double pos, HandlePositionInViewport expected)
            {
                switch (expected)
                {
                    case HandlePositionInViewport.LeftEdge:
                    {
                        Assert.InRange(pos, 0.0 - 48.0, 0.0 + 48.0);
                        break;
                    }
                    case HandlePositionInViewport.RightEdge:
                    {
                        Assert.InRange(
                            pos,
                            viewport.Width - 48.0,
                            viewport.Width + 48.0);
                        break;
                    }
                    case HandlePositionInViewport.Within:
                    {
                        Assert.InRange(pos, 0.0 - 48.0, viewport.Width + 48.0);
                        break;
                    }
                }
            }

            Assert.True(state.SelectionOverlay!.HandlesAreVisible);
            TestPosition(handles[0].LocalToGlobal(Offset.Zero).Dx, leftPosition);
            TestPosition(handles[1].LocalToGlobal(Offset.Zero).Dx, rightPosition);
        }

        // Select the first word. Both handles should be visible.
        tester.TapAt(new Offset(20.0, 10.0));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        VerifyVisibility(HandlePositionInViewport.LeftEdge, true, HandlePositionInViewport.Within, true);

        // Drag the text slightly so the first word is partially visible. Only the
        // right handle should be visible.
        scrollable.Controller!.JumpTo(20.0);
        VerifyVisibility(HandlePositionInViewport.LeftEdge, false, HandlePositionInViewport.Within, true);

        // Drag the text all the way to the left so the first word is not visible at
        // all (and the second word is fully visible). Both handles should be
        // invisible now.
        scrollable.Controller!.JumpTo(200.0);
        VerifyVisibility(HandlePositionInViewport.LeftEdge, false, HandlePositionInViewport.LeftEdge, false);

        // Tap to unselect.
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        // Now that the second word has been dragged fully into view, select it.
        tester.TapAt(new Offset(80.0, 10.0));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        VerifyVisibility(HandlePositionInViewport.Within, true, HandlePositionInViewport.Within, true);

        // Drag the text slightly to the right. Only the left handle should be
        // visible.
        scrollable.Controller!.JumpTo(150.0);
        VerifyVisibility(HandlePositionInViewport.Within, true, HandlePositionInViewport.RightEdge, false);

        // Drag the text all the way to the right, so the second word is not visible
        // at all. Again, both handles should be invisible.
        scrollable.Controller!.JumpTo(0.0);
        VerifyVisibility(HandlePositionInViewport.RightEdge, false, HandlePositionInViewport.RightEdge, false);
    }

    [Fact(DisplayName = "text selection handle visibility RTL")]
    public void TextSelectionHandleVisibilityRTL()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Text with two separate words to select.
        _controller.Text = "XXXXX          XXXXX";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    controller: _controller,
                    showSelectionHandles: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select the first word. Both handles should be visible.
        tester.TapAt(new Offset(20.0, 10.0));
        state.RenderEditableObject.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        var handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.ByType<Padding>())).ToList();
        Assert.InRange(handles[0].LocalToGlobal(Offset.Zero).Dx, -48.0, 48.0);
        Assert.InRange(
            handles[1].LocalToGlobal(Offset.Zero).Dx,
            70.0 - 48.0,
            70.0 + 48.0);
        Assert.True(state.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(0, _controller.Selection.Base.Offset);
        Assert.Equal(5, _controller.Selection.Extent.Offset);
    }

    private const string TestText = "Now is the time for\n"
        + "all good people\n"
        + "to come to the aid\n"
        + "of their country.";

    private void TestTextEditing(FrameworkDartTester tester, TargetPlatform targetPlatform)
    {
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        SelectionChangedCause cause = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) =>
                    {
                        selection = newSelection;
                        cause = newCause!.Value;
                    })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        // Select a few characters using shift right arrow
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(SelectionChangedCause.Keyboard, cause);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 3, Affinity: TextAffinity.Upstream), selection);

        // Select fewer characters using shift left arrow
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft],
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), selection);

        // Try to select before the first character, nothing should change.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowLeft], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), selection);

        // Select the first two words.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 6), selection);

        // Unselect the second word.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4, Affinity: TextAffinity.Upstream), selection);

        // Select the next line.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowDown], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20, Affinity: TextAffinity.Upstream), selection);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowRight], targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 20, ExtentOffset: 20), selection);

        // Select the next line.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowDown], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 20, ExtentOffset: 39), selection);

        // Select to the end of the string by going down.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowDown,
            ],
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 20, ExtentOffset: TestText.Length), selection);

        // Go back up one line to set selection up to part of the last line.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowUp], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 20, ExtentOffset: 39), selection);

        // Select to the end of the selection.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 20, ExtentOffset: 54, Affinity: TextAffinity.Upstream), selection);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 20, ExtentOffset: 36, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 20, ExtentOffset: 54, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
        }

        // Select All
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyA],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: TestText.Length, Affinity: TextAffinity.Upstream),
            selection);

        // Jump to beginning of selection.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowLeft], targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), selection);

        // Jump to end.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: TestText.Length), selection);
        Assert.Equal(TestText, _controller.Text);

        // Jump to start.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: 0), selection);
        Assert.Equal(TestText, _controller.Text);

        // Move forward a few letters
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: 3), selection);

        // Select to end.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 3, ExtentOffset: TestText.Length), selection);

        // Select to start, which extends the selection.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 3, ExtentOffset: 0, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(new TextSelection(BaseOffset: 72, ExtentOffset: 0), selection);
                break;
            }
        }

        // Move to start again.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.ArrowUp], targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: 0), selection);

        // Move down by page.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageDown], targetPlatform: PlatformDefaults.TargetPlatform);

        // On macOS, pageDown/Up don't change selection.
        Assert.Equal(
            PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
                || PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                ? TextSelection.Collapsed(offset: 0)
                : TextSelection.Collapsed(offset: 55),
            selection);

        // Move up by page (to start).
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: 0), selection);

        // Select towards end by page.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageDown], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 55, Affinity: TextAffinity.Upstream), selection);

        // Change selection extent towards start by page.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(TextSelection.Collapsed(offset: 0), selection);

        // Jump forward three words.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 10), selection);

        // Select some characters backward.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft],
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 7, Affinity: TextAffinity.Upstream), selection);

        // Select a word backward.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 4, Affinity: TextAffinity.Upstream), selection);
        Assert.Equal(TestText, _controller.Text);

        // Cut
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyX],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 4), selection);
        Assert.Equal(
            "Now  time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);
        Assert.Equal("is the", Clipboard.GetData(Clipboard.KTextPlain).Await()!.Text);

        // Paste
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyV],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 10), selection);
        Assert.Equal(TestText, _controller.Text);

        bool platformIsApple = PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;
        // Move down one paragraph.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 20), selection);

        // Move down another paragraph.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 36), selection);

        // Move down another paragraph.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 55), selection);

        // Move up a paragraph.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 36), selection);

        // Move up a paragraph.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 20), selection);

        // Move up. This will collapse the selection to the origin on Apple platforms, and
        // extend to the previous paragraph boundary on other platforms.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: platformIsApple ? 10 : 0), selection);

        // Move up, extending the selection backwards to the previous paragraph on Apple platforms.
        // On other platforms this does nothing since our extent is already at 0 from the previous
        // set of keys sent.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowUp],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(new TextSelection(BaseOffset: 10, ExtentOffset: 0), selection);

        // Move down, collapsing the selection to the origin on Apple platforms.
        // On other platforms this moves the selection's extent to the next paragraph boundary.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowDown],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(
            new TextSelection(
                BaseOffset: 10,
                ExtentOffset: platformIsApple ? 10 : 20,
                Affinity: platformIsApple ? TextAffinity.Upstream : TextAffinity.Downstream),
            selection);

        // Copy All
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyA, LogicalKeyboardKey.KeyC],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: TestText.Length, Affinity: TextAffinity.Upstream),
            selection);
        Assert.Equal(TestText, _controller.Text);
        Assert.Equal(TestText, Clipboard.GetData(Clipboard.KTextPlain).Await()!.Text);

        if (PlatformDefaults.TargetPlatform != TargetPlatform.IOS)
        {
            // Delete
            TextFieldDartTestBase.SendKeys(
                tester, [LogicalKeyboardKey.Delete], targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), selection);
            Assert.Empty(_controller.Text);

            _controller.Text = "abc";
            _controller.Selection = new TextSelection(BaseOffset: 2, ExtentOffset: 2);

            // Backspace
            TextFieldDartTestBase.SendKeys(
                tester, [LogicalKeyboardKey.Backspace], targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(new TextSelection(BaseOffset: 1, ExtentOffset: 1), selection);
            Assert.Equal("ac", _controller.Text);

            // Shift-backspace (same as backspace)
            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.Backspace],
                shift: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), selection);
            Assert.Equal("c", _controller.Text);
        }
    }

    [Theory(DisplayName = "keyboard text selection works (RawKeyEvent)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void KeyboardTextSelectionWorksRawKeyEvent(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        KeyboardDebug.DebugKeyEventSimulatorTransitModeOverride = KeyDataTransitMode.RawKeyData;

        TestTextEditing(tester, targetPlatform: PlatformDefaults.TargetPlatform);

        KeyboardDebug.DebugKeyEventSimulatorTransitModeOverride = null;
    }

    [Theory(DisplayName = "keyboard text selection works (ui.KeyData then RawKeyEvent)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void KeyboardTextSelectionWorksUiKeyDataThenRawKeyEvent(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        KeyboardDebug.DebugKeyEventSimulatorTransitModeOverride = KeyDataTransitMode.KeyDataThenRawKeyData;

        TestTextEditing(tester, targetPlatform: PlatformDefaults.TargetPlatform);

        KeyboardDebug.DebugKeyEventSimulatorTransitModeOverride = null;
    }

    [Theory(DisplayName = "home keys and wordwraps")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void HomeKeysAndWordwraps(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        SelectionChangedCause cause = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) =>
                    {
                        selection = newSelection;
                        cause = newCause!.Value;
                    })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        // Move near the middle of the document.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(SelectionChangedCause.Keyboard, cause);
        Assert.Equal(TextSelection.Collapsed(offset: 32), selection);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 32), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 29), selection);
                break;
            }
        }

        Assert.Equal(testText, _controller.Text);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 32), selection);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 29), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 0), selection);
                break;
            }
        }
    }

    [Theory(DisplayName = "end keys and wordwraps")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void EndKeysAndWordwraps(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        SelectionChangedCause cause = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) =>
                    {
                        selection = newSelection;
                        cause = newCause!.Value;
                    })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        // Move near the middle of the document.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(SelectionChangedCause.Keyboard, cause);
        Assert.Equal(TextSelection.Collapsed(offset: 32), selection);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 32), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 58, affinity: TextAffinity.Upstream), selection);
                break;
            }
        }
        Assert.Equal(testText, _controller.Text);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 32), selection);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 58, affinity: TextAffinity.Upstream), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.Equal(TextSelection.Collapsed(offset: 84, affinity: TextAffinity.Upstream), selection);
                break;
            }
        }
    }

    [Theory(DisplayName = "shift + home/end keys (Windows only)")]
    [InlineData(TargetPlatform.Windows)]
    public void ShiftHomeEndKeysWindowsOnly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();

        // Move the selection away from the start so it can invert.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4), _controller.Selection);

        // Press shift + end and extend the selection to the end of the line.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        Assert.Equal(
            new TextSelection(BaseOffset: 4, ExtentOffset: 19, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // Press shift + home and the selection inverts and extends to the start, it
        // does not collapse and stop at the inversion.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 0), _controller.Selection);

        // Press shift + end again and the selection inverts and extends to the end,
        // again it does not stop at the inversion.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 19), _controller.Selection);
    }

    [Theory(DisplayName = "home/end keys scrolling (Mac only)")]
    [InlineData(TargetPlatform.MacOS)]
    public void HomeEndKeysScrollingMacOnly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());

        Assert.Equal(0.0, scrollable.Controller!.Offset);

        // Scroll to the end of the document with the end key.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], targetPlatform: PlatformDefaults.TargetPlatform);
        double maxScrollExtent = scrollable.Controller!.Position.MaxScrollExtent;
        Assert.Equal(maxScrollExtent, scrollable.Controller!.Offset);

        // Scroll back to the beginning of the document with the home key.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(0.0, scrollable.Controller!.Offset);
    }

    [Theory(DisplayName = "shift + home keys and wordwraps")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShiftHomeKeysAndWordwraps(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        SelectionChangedCause cause = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) =>
                    {
                        selection = newSelection;
                        cause = newCause!.Value;
                    })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        // Move near the middle of the document.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(SelectionChangedCause.Keyboard, cause);
        Assert.Equal(TextSelection.Collapsed(offset: 32), selection);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 0), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 29), selection);
                break;
            }
        }

        Assert.Equal(testText, _controller.Text);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 0), selection);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 29), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 0), selection);
                break;
            }
        }
    }

    [Theory(DisplayName = "shift + end keys and wordwraps")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShiftEndKeysAndWordwraps(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        SelectionChangedCause cause = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) =>
                    {
                        selection = newSelection;
                        cause = newCause!.Value;
                    })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        // Move near the middle of the document.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);

        Assert.Equal(SelectionChangedCause.Keyboard, cause);
        Assert.Equal(TextSelection.Collapsed(offset: 32), selection);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 145), selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 32, ExtentOffset: 58, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
        }
        Assert.Equal(testText, _controller.Text);

        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 145), selection);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 32, ExtentOffset: 58, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.Equal(
                    new TextSelection(BaseOffset: 32, ExtentOffset: 84, Affinity: TextAffinity.Upstream),
                    selection);
                break;
            }
        }
    }

    [Theory(DisplayName = "shift + home/end keys to document boundary (Mac only)")]
    [InlineData(TargetPlatform.MacOS)]
    public void ShiftHomeEndKeysToDocumentBoundaryMacOnly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string testText = "Now is the time for all good people to come to the aid of their country. Now "
            + "is the time for all good people to come to the aid of their country.";
        _controller.Text = testText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        TextSelection selection = default;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    onSelectionChanged: (newSelection, newCause) => selection = newSelection)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        Assert.Equal(0.0, scrollable.Controller!.Offset);

        // Move near the middle of the document.
        TextFieldDartTestBase.SendKeys(
            tester,
            [
                LogicalKeyboardKey.ArrowDown,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
                LogicalKeyboardKey.ArrowRight,
            ],
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(TextSelection.Collapsed(offset: 32), selection);

        // Expand to the start of the document with the home key.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(0.0, scrollable.Controller!.Offset);
        Assert.Equal(new TextSelection(BaseOffset: 32, ExtentOffset: 0), selection);

        // Expand to the end of the document with the end key.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);
        double maxScrollExtent = scrollable.Controller!.Position.MaxScrollExtent;
        Assert.Equal(maxScrollExtent, scrollable.Controller!.Offset);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 145), selection);
    }

    [Theory(DisplayName = "control + shift + home/end keys")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ControlShiftHomeEndKeys(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.End],
            shortcutModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(
                    TextSelection.Collapsed(offset: 0, affinity: TextAffinity.Upstream),
                    _controller.Selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: TestText.Length), _controller.Selection);
                break;
            }
        }

        // Set the selection to collapsed at the end to test the home key.
        _controller.Selection = TextSelection.Collapsed(offset: TestText.Length);
        tester.Pump();

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.Home],
            shortcutModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(TextSelection.Collapsed(offset: TestText.Length), _controller.Selection);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(new TextSelection(BaseOffset: TestText.Length, ExtentOffset: 0), _controller.Selection);
                break;
            }
        }
    }

    [Theory(DisplayName = "pageup/pagedown keys on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void PageupPagedownKeysOnApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        const int lines = 2;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    minLines: lines,
                    maxLines: lines,
                    controller: _controller,
                    scrollController: scrollController,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Value.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Value.Selection.BaseOffset);
        Assert.Equal(0.0, scrollController.Position.Pixels);
        double lineHeight = WidgetsTestUtils.FindRenderEditable(tester).PreferredLineHeight;
        Assert.Equal(lineHeight * lines, scrollController.Position.ViewportDimension);

        // Page Up does nothing at the top.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(0.0, scrollController.Position.Pixels);

        // Page Down scrolls proportionally to the height of the viewport.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageDown], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(lineHeight * lines * 0.8, scrollController.Position.Pixels);

        // Another Page Down reaches the bottom.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageDown], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(lineHeight * lines, scrollController.Position.Pixels);

        // Page Up now scrolls back up proportionally to the height of the viewport.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(lineHeight * lines - lineHeight * lines * 0.8, scrollController.Position.Pixels);

        // Another Page Up reaches the top.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(0.0, scrollController.Position.Pixels);
    }

    [Theory(DisplayName = "pageup/pagedown keys in a one line field on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void PageupPagedownKeysInAOneLineFieldOnApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    minLines: 1,
                    controller: _controller,
                    scrollController: scrollController,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Value.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Value.Selection.BaseOffset);
        Assert.Equal(0.0, scrollController.Position.Pixels);

        // Page Up scrolls to the end.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageUp], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(scrollController.Position.MaxScrollExtent, scrollController.Position.Pixels);
        Assert.True(_controller.Value.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Value.Selection.BaseOffset);

        // Return scroll to the start.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(0.0, scrollController.Position.Pixels);
        Assert.True(_controller.Value.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Value.Selection.BaseOffset);

        // Page Down also scrolls to the end.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.PageDown], targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(scrollController.Position.MaxScrollExtent, scrollController.Position.Pixels);
        Assert.True(_controller.Value.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Value.Selection.BaseOffset);
    }

    [Theory(DisplayName = "text selection handle visibility")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TextSelectionHandleVisibility2(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Text with two separate words to select.
        _controller.Text = "XXXXX          XXXXX";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    showSelectionHandles: true,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018(platform: TargetPlatform.IOS).Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: CupertinoTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());

        bool expectedLeftVisibleBefore = false;
        bool expectedRightVisibleBefore = false;

        void VerifyVisibility(
            HandlePositionInViewport leftPosition,
            bool expectedLeftVisible,
            HandlePositionInViewport rightPosition,
            bool expectedRightVisible)
        {
            tester.Pump();

            // Check the signal from RenderEditable about whether they're within the
            // viewport.
            Assert.Equal(expectedLeftVisible, renderEditable.SelectionStartInViewport.Value);
            Assert.Equal(expectedRightVisible, renderEditable.SelectionEndInViewport.Value);

            // Check that the animations are functional and going in the right
            // direction.
            List<FadeTransition> transitions =
                Find.ByType<FadeTransition>().Evaluate().Select(e => e.Widget).Cast<FadeTransition>().ToList();
            FadeTransition left = transitions[0];
            FadeTransition right = transitions[1];

            if (expectedLeftVisibleBefore)
            {
                Assert.Equal(1.0, left.Opacity.Value);
            }
            if (expectedRightVisibleBefore)
            {
                Assert.Equal(1.0, right.Opacity.Value);
            }

            tester.Pump(SelectionOverlay.FadeDuration / 2);

            if (expectedLeftVisible != expectedLeftVisibleBefore)
            {
                Assert.Equal(0.5, left.Opacity.Value);
            }
            if (expectedRightVisible != expectedRightVisibleBefore)
            {
                Assert.Equal(0.5, right.Opacity.Value);
            }

            tester.Pump(SelectionOverlay.FadeDuration / 2);

            if (expectedLeftVisible)
            {
                Assert.Equal(1.0, left.Opacity.Value);
            }
            if (expectedRightVisible)
            {
                Assert.Equal(1.0, right.Opacity.Value);
            }

            expectedLeftVisibleBefore = expectedLeftVisible;
            expectedRightVisibleBefore = expectedRightVisible;

            // Check that the handles' positions are correct.
            var handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
                of: Find.ByType<CompositedTransformFollower>(),
                matching: Find.ByType<Padding>())).ToList();

            Size viewport = renderEditable.Size;

            void TestPosition(double pos, HandlePositionInViewport expected)
            {
                switch (expected)
                {
                    case HandlePositionInViewport.LeftEdge:
                    {
                        Assert.InRange(pos, 0.0 - 48.0, 0.0 + 48.0);
                        break;
                    }
                    case HandlePositionInViewport.RightEdge:
                    {
                        Assert.InRange(
                            pos,
                            viewport.Width - 48.0,
                            viewport.Width + 48.0);
                        break;
                    }
                    case HandlePositionInViewport.Within:
                    {
                        Assert.InRange(pos, 0.0 - 48.0, viewport.Width + 48.0);
                        break;
                    }
                }
            }

            Assert.True(state.SelectionOverlay!.HandlesAreVisible);
            TestPosition(handles[0].LocalToGlobal(Offset.Zero).Dx, leftPosition);
            TestPosition(handles[1].LocalToGlobal(Offset.Zero).Dx, rightPosition);
        }

        // Select the first word. Both handles should be visible.
        tester.TapAt(new Offset(20.0, 10.0));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        VerifyVisibility(HandlePositionInViewport.LeftEdge, true, HandlePositionInViewport.Within, true);

        // Drag the text slightly so the first word is partially visible. Only the
        // right handle should be visible.
        scrollable.Controller!.JumpTo(20.0);
        VerifyVisibility(HandlePositionInViewport.LeftEdge, false, HandlePositionInViewport.Within, true);

        // Drag the text all the way to the left so the first word is not visible at
        // all (and the second word is fully visible). Both handles should be
        // invisible now.
        scrollable.Controller!.JumpTo(200.0);
        VerifyVisibility(HandlePositionInViewport.LeftEdge, false, HandlePositionInViewport.LeftEdge, false);

        // Tap to unselect.
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        // Now that the second word has been dragged fully into view, select it.
        tester.TapAt(new Offset(80.0, 10.0));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        VerifyVisibility(HandlePositionInViewport.Within, true, HandlePositionInViewport.Within, true);

        // Drag the text slightly to the right. Only the left handle should be
        // visible.
        scrollable.Controller!.JumpTo(150.0);
        VerifyVisibility(HandlePositionInViewport.Within, true, HandlePositionInViewport.RightEdge, false);

        // Drag the text all the way to the right, so the second word is not visible
        // at all. Again, both handles should be invisible.
        scrollable.Controller!.JumpTo(0.0);
        VerifyVisibility(HandlePositionInViewport.RightEdge, false, HandlePositionInViewport.RightEdge, false);
    }

    [Theory(DisplayName = "single-line field cannot be scrolled with touch on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void SingleLineFieldCannotBeScrolledWithTouchOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "This is a long string that should overflow the TextField.";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    showSelectionHandles: true,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text)))));

        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        double initialScrollOffset = scrollable.Controller!.Position.Pixels;

        tester.Drag(Find.ByType<EditableText>(), new Offset(-100.0, 0.0));
        tester.PumpAndSettle();

        Assert.Equal(initialScrollOffset, scrollable.Controller!.Position.Pixels);
    }

    [Theory(DisplayName = "default text selection height style")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultTextSelectionHeightStyle(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "a b c d e f g";

        TextStyle style = Typography.Material2018().Black.TitleMedium!.CopyWith(
            fontFamily: "Roboto",
            fontSize: 14.0,
            height: 3.0);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new EditableText(
            showSelectionHandles: true,
            controller: _controller,
            focusNode: _focusNode,
            style: style,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            selectionControls: MaterialTextSelectionControls.Instance,
            selectionColor: MaterialColors.DeepPurpleAccent.WithOpacity(0.40),
            keyboardType: TextInputType.Text))));

        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 13);
        // select the entire text.
        tester.PumpAndSettle();

        _ = 0 /* golden 'editable_text_golden.TextSelectionStyle.1.png' */;
    }

    [Theory(DisplayName = "multi-line field can scroll with touch on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void MultiLineFieldCanScrollWithTouchOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // 3 lines of text, where the last line overflows and requires scrolling.
        _controller.Text = "XXXXX\n" + "XXXXX\n" + "XXXXX";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    maxLines: 2,
                    showSelectionHandles: true,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text)))));

        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());
        double initialScrollOffset = scrollable.Controller!.Position.Pixels;

        tester.Drag(Find.ByType<EditableText>(), new Offset(0.0, -100.0));
        tester.PumpAndSettle();

        Assert.NotEqual(initialScrollOffset, scrollable.Controller!.Position.Pixels);
    }

    [Fact(DisplayName = "scrolling doesn't bounce")]
    public void ScrollingDoesntBounce()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // 3 lines of text, where the last line overflows and requires scrolling.
        _controller.Text = "XXXXX\n" + "XXXXX\n" + "XXXXX";

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new EditableText(
                    showSelectionHandles: true,
                    maxLines: 2,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;
        Scrollable scrollable = tester.Widget<Scrollable>(Find.ByType<Scrollable>());

        Assert.Equal(28.0, scrollable.Controller!.Position.ViewportDimension);
        Assert.Equal(0.0, scrollable.Controller!.Position.Pixels);

        Assert.Equal(14.0, renderEditable.MaxScrollExtent);

        scrollable.Controller!.JumpTo(20.0);
        tester.Pump();
        Assert.Equal(20.0, scrollable.Controller!.Position.Pixels);

        state.BringIntoView(new TextPosition(Offset: 0));
        tester.Pump();
        Assert.Equal(0.0, scrollable.Controller!.Position.Pixels);

        state.BringIntoView(new TextPosition(Offset: 13));
        tester.Pump();
        Assert.Equal(14.0, scrollable.Controller!.Position.Pixels);
        Assert.Equal(renderEditable.MaxScrollExtent, scrollable.Controller!.Position.Pixels);
    }

    [Fact(DisplayName = "Deleting text with keyboard backspace does not trigger assertion on CupertinoPageRoute")]
    public void DeletingTextWithKeyboardBackspaceDoesNotTriggerAssertionOnCupertinoPageRoute()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/153003.
        _controller.Text = string.Concat(Enumerable.Repeat(TestText, 20));
        var editableScrollController = new ScrollController();
        tester.AddTearDown(() => editableScrollController.Dispose());
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);

        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            home: new Center(child: new TextButton(
                onPressed: () =>
                {
                    if (navigatorKey.CurrentState == null)
                    {
                        return;
                    }
                    navigatorKey.CurrentState!.Push(new CupertinoPageRoute<object?>(
                        settings: new RouteSettings(Name: "/TestCupertinoRoute"),
                        builder: innerContext => new Align(
                            alignment: Alignment.TopLeft,
                            child: SizedBox.Square(
                                dimension: 200.0,
                                child: new EditableText(
                                    maxLines: null,
                                    controller: _controller,
                                    scrollController: editableScrollController,
                                    focusNode: _focusNode,
                                    style: TextStyle,
                                    cursorColor: MaterialColors.Blue,
                                    backgroundCursorColor: MaterialColors.Grey,
                                    showSelectionHandles: true,
                                    selectionControls: MaterialTextSelectionControls.Instance,
                                    selectionColor: MaterialColors.LightBlueAccent)))));
                },
                child: new Text("Push Route")))));

        // Push cupertino route.
        tester.Tap(Find.Text("Push Route"));
        tester.PumpAndSettle();

        Assert.Equal(0.0, editableScrollController.Offset);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.BringIntoView(new TextPosition(Offset: _controller.Text.Length));

        tester.PumpAndSettle();
        Assert.Equal(editableScrollController.Position.MaxScrollExtent, editableScrollController.Offset);

        // Select a word near the end of the text. And show the toolbar.
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, _controller.Text.Length - 10));
        state.RenderEditableObject.SelectWord(cause: SelectionChangedCause.LongPress);
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 1426, ExtentOffset: 1431), _controller.Selection);
        Assert.NotNull(state.SelectionOverlay);
        Assert.True(state.SelectionOverlay!.ToolbarIsVisible);

        // Send backspace key event to delete the selected word. This will cause
        // the EditableText to scroll the new position into view, but this
        // should not cause an exception, and the toolbar should no longer be visible.
        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 1426), _controller.Selection);
        Assert.Null(tester.TakeException());
        Assert.NotNull(state.SelectionOverlay);
        Assert.False(state.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "can change scroll controller")]
    public void CanChangeScrollController()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = string.Concat(Enumerable.Repeat("A", 1000));
        var scrollController1 = new TestScrollController();
        tester.AddTearDown(() => scrollController1.Dispose());
        var scrollController2 = new TestScrollController();
        tester.AddTearDown(() => scrollController2.Dispose());

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            scrollController: scrollController1)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(scrollController1, state.Widget.ScrollController);

        // Change scrollController to controller 2.
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            scrollController: scrollController2)));

        Assert.Equal(scrollController2, state.Widget.ScrollController);

        // Changing scrollController to null.
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey)));

        Assert.Null(state.Widget.ScrollController);

        // Change scrollController to back controller 2.
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            scrollController: scrollController2)));

        Assert.Equal(scrollController2, state.Widget.ScrollController);
    }

    [Fact(DisplayName = "getLocalRectForCaret does not throw when it sees an infinite point")]
    public void GetLocalRectForCaretDoesNotThrowWhenItSeesAnInfinitePoint()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new SkipPainting(child: new Transform(
            transform: Matrix4.Zero(),
            child: new EditableText(
                controller: _controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: MaterialColors.Blue,
                backgroundCursorColor: MaterialColors.Grey)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Rect rect = state.RenderEditableObject.GetLocalRectForCaret(new TextPosition(Offset: 0));
        Assert.True(rect.IsFinite);
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "obscured multiline fields throw an exception")]
    public void ObscuredMultilineFieldsThrowAnException()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Assert.Null(Record.Exception(() => new EditableText(
            backgroundCursorColor: CursorColor,
            controller: _controller,
            cursorColor: CursorColor,
            focusNode: _focusNode,
            obscureText: true,
            style: TextStyle)));
        Assert.ThrowsAny<AssertionError>(() => new EditableText(
            backgroundCursorColor: CursorColor,
            controller: _controller,
            cursorColor: CursorColor,
            focusNode: _focusNode,
            maxLines: 2,
            obscureText: true,
            style: TextStyle));
    }

    private Widget BuildWidget()
    {
        return new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    showSelectionHandles: true,
                    maxLines: 2,
                    controller: _controller,
                    focusNode: _focusNode,
                    cursorColor: MaterialColors.Red,
                    backgroundCursorColor: MaterialColors.Blue,
                    style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
                    keyboardType: TextInputType.Text)));
    }

    [DebugOnlyFact(DisplayName = "batch editing catch unfinished batch edits on disposal")]
    public void CatchUnfinishedBatchEditsOnDisposal()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(BuildWidget());

        // Connect.
        tester.ShowKeyboard(Find.ByType<EditableText>());

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(text: "remote value"));
        tester.TestTextInput.Log.Clear();

        state.BeginBatchEdit();
        Assert.Null(tester.TakeException());

        tester.PumpWidget(new Container());
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    private Widget Boilerplate()
    {
        var editableText = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text,
            inputFormatters: [new LengthLimitingTextInputFormatter(6)],
            onChanged: s => _controller.Value = CollapsedAtEnd($"{_controller.Text} onChanged"));

        _controller.AddListener(() =>
        {
            if (!_controller.Text.EndsWith("listener"))
            {
                _controller.Value = CollapsedAtEnd($"{_controller.Text} listener");
            }
        });

        return new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(textDirection: TextDirection.Ltr, child: editableText));
    }

    [Fact(DisplayName = "EditableText does not send editing values more than once input from text input plugin")]
    public void InputFromTextInputPlugin()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        tester.PumpWidget(Boilerplate());

        // Connect.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.TestTextInput.Log.Clear();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(CollapsedAtEnd("remoteremoteremote"));

        // Apply in order: length formatter -> listener -> onChanged -> listener.
        const string expectedText = "remote listener onChanged listener";
        Assert.Equal(expectedText, _controller.Text);
        List<TextEditingValue> updates = tester.TestTextInput.Log.Where(
            call => call.Method == "TextInput.setEditingState").Select(call =>
                TextEditingValue.FromJson((Dictionary<string, object?>)call.Arguments!)).ToList();

        Assert.Equal([CollapsedAtEnd(expectedText)], updates);

        tester.TestTextInput.Log.Clear();

        // If by coincidence the text input plugin sends the same value back,
        // do nothing.
        state.UpdateEditingValue(CollapsedAtEnd(expectedText));
        Assert.Equal("remote listener onChanged listener", _controller.Text);
        Assert.Empty(tester.TestTextInput.Log);
    }

    [Fact(DisplayName = "EditableText does not send editing values more than once input from text selection menu")]
    public void InputFromTextSelectionMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        tester.PumpWidget(Boilerplate());

        // Connect.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.TestTextInput.Log.Clear();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UserUpdateTextEditingValue(CollapsedAtEnd("remoteremoteremote"), SelectionChangedCause.Keyboard);

        List<TextEditingValue> updates = tester.TestTextInput.Log.Where(
            call => call.Method == "TextInput.setEditingState").Select(call =>
                TextEditingValue.FromJson((Dictionary<string, object?>)call.Arguments!)).ToList();

        const string expectedText = "remote listener onChanged listener";
        Assert.Equal([CollapsedAtEnd(expectedText)], updates);

        tester.TestTextInput.Log.Clear();
    }

    [Fact(DisplayName = "EditableText does not send editing values more than once input from controller")]
    public void InputFromController()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        tester.PumpWidget(Boilerplate());

        // Connect.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.TestTextInput.Log.Clear();

        _controller.Text = "remoteremoteremote";
        List<TextEditingValue> updates = tester.TestTextInput.Log.Where(
            call => call.Method == "TextInput.setEditingState").Select(call =>
                TextEditingValue.FromJson((Dictionary<string, object?>)call.Arguments!)).ToList();

        Assert.Equal([CollapsedAtEnd("remoteremoteremote listener")], updates);
    }

    [Fact(DisplayName = "EditableText does not send editing values more than once input from changing controller")]
    public void InputFromChangingController()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget Build(TextEditingController? textEditingController = null)
        {
            return new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new EditableText(
                        showSelectionHandles: true,
                        maxLines: 2,
                        controller: textEditingController ?? _controller,
                        focusNode: _focusNode,
                        cursorColor: MaterialColors.Red,
                        backgroundCursorColor: MaterialColors.Blue,
                        style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
                        keyboardType: TextInputType.Text,
                        inputFormatters: [new LengthLimitingTextInputFormatter(6)])));
        }

        tester.PumpWidget(Build());

        // Connect.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.TestTextInput.Log.Clear();
        var controller1 = new TextEditingController(text: "new text");
        tester.AddTearDown(() => controller1.Dispose());
        tester.PumpWidget(Build(textEditingController: controller1));

        List<TextEditingValue> updates = tester.TestTextInput.Log.Where(
            call => call.Method == "TextInput.setEditingState").Select(call =>
                TextEditingValue.FromJson((Dictionary<string, object?>)call.Arguments!)).ToList();

        Assert.Equal([new TextEditingValue(text: "new text")], updates);

        tester.TestTextInput.Log.Clear();
        var controller2 = new TextEditingController(text: "new new text");
        tester.AddTearDown(() => controller2.Dispose());
        tester.PumpWidget(Build(textEditingController: controller2));

        updates = tester.TestTextInput.Log.Where(call => call.Method == "TextInput.setEditingState")
            .Select(call => TextEditingValue.FromJson((Dictionary<string, object?>)call.Arguments!)).ToList();

        Assert.Equal([new TextEditingValue(text: "new new text")], updates);
    }

    [Fact(DisplayName = "input imm channel calls are ordered correctly")]
    public void InputImmChannelCallsAreOrderedCorrectly()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "flutter is the best!";
        var et = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(width: 100.0, child: et))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        // TextInput.show should be after TextInput.setEditingState.
        // On Android setEditingState triggers an IME restart which may prevent
        // the keyboard from showing if the show keyboard request comes before the
        // restart.
        // See: https://github.com/flutter/flutter/issues/68571.
        List<string> logOrder =
        [
            "TextInput.setClient",
            "TextInput.setEditableSizeAndTransform",
            "TextInput.setMarkedTextRect",
            "TextInput.setStyle",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.requestAutofill",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.setCaretRect",
        ];
        Assert.Equal(logOrder, tester.TestTextInput.Log.Select(m => m.Method));
    }

    [Fact(DisplayName = "keyboard is requested after setEditingState after switching to a new text field")]
    public void KeyboardIsRequestedAfterSetEditingStateAfterSwitchingToANewTextField()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/68571.
        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var editableText1 = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: controller1,
            focusNode: focusNode1,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());
        var editableText2 = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: controller2,
            focusNode: focusNode2,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Column(
            children: [editableText1, editableText2]))));

        tester.Tap(Find.ByWidget(editableText1));
        tester.PumpAndSettle();

        tester.TestTextInput.Log.Clear();
        tester.Tap(Find.ByWidget(editableText2));
        tester.PumpAndSettle();

        // Send TextInput.show after TextInput.setEditingState. Otherwise
        // some Android keyboards ignore the "show keyboard" request, as the
        // Android text input plugin restarts the input method when setEditingState
        // is sent by the framework.
        List<string> logOrder =
        [
            "TextInput.clearClient",
            "TextInput.setClient",
            "TextInput.setEditableSizeAndTransform",
            "TextInput.setMarkedTextRect",
            "TextInput.setStyle",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.requestAutofill",
            "TextInput.setCaretRect",
        ];
        Assert.Equal(logOrder, tester.TestTextInput.Log.Select(m => m.Method));
    }

    [Fact(DisplayName = "Autofill does not request focus")]
    public void AutofillDoesNotRequestFocus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/91354 .
        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var editableText1 = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: controller1,
            focusNode: focusNode1,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());
        var editableText2 = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: controller2,
            focusNode: focusNode2,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Column(
            children: [editableText1, editableText2]))));

        // editableText1 has the focus.
        tester.Tap(Find.ByWidget(editableText1));
        tester.PumpAndSettle();

        EditableText.EditableTextState state2 = tester.State<EditableText.EditableTextState>(Find.ByWidget(
            editableText2));
        // Update editableText2 when it's not focused. It should not request focus.
        state2.UpdateEditingValue(new TextEditingValue(
            text: "password",
            selection: TextSelection.Collapsed(offset: 8)));
        tester.PumpAndSettle();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
    }

    [Fact(DisplayName = "setEditingState is not called when text changes")]
    public void SetEditingStateIsNotCalledWhenTextChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // We shouldn't get a message here because this change is owned by the platform side.
        _controller.Text = "flutter is the best!";
        var et = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(width: 100.0, child: et))));

        tester.EnterText(Find.ByType<EditableText>(), "...");

        List<string> logOrder =
        [
            "TextInput.setClient",
            "TextInput.setEditableSizeAndTransform",
            "TextInput.setMarkedTextRect",
            "TextInput.setStyle",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.requestAutofill",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.setCaretRect",
        ];
        Assert.Equal(logOrder, tester.TestTextInput.Log.Select(m => m.Method));
        Assert.Equal("flutter is the best!", tester.TestTextInput.EditingState!["text"]);
    }

    [Fact(DisplayName = "setEditingState is called when text changes on controller")]
    public void SetEditingStateIsCalledWhenTextChangesOnController()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // We should get a message here because this change is owned by the framework side.
        _controller.Text = "flutter is the best!";
        var et = new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text);

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(width: 100.0, child: et))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Value = CollapsedAtEnd($"{_controller.Text}...");
        tester.Idle();

        List<string> logOrder =
        [
            "TextInput.setClient",
            "TextInput.setEditableSizeAndTransform",
            "TextInput.setMarkedTextRect",
            "TextInput.setStyle",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.requestAutofill",
            "TextInput.setEditingState",
            "TextInput.show",
            "TextInput.setCaretRect",
            "TextInput.setEditingState",
        ];

        Assert.Equal(logOrder, tester.TestTextInput.Log.Select(m => m.Method));
        Assert.Equal("flutter is the best!...", tester.TestTextInput.EditingState!["text"]);
    }

    [Fact(DisplayName = "Synchronous test of local and remote editing values")]
    public void SynchronousTestOfLocalAndRemoteEditingValues()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/65059
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });
        var formatter = TextInputFormatter.WithFunction((oldValue, newValue) =>
        {
            if (newValue.Text == "I will be modified by the formatter.")
            {
                newValue = CollapsedAtEnd("Flutter is the best!");
            }
            return newValue;
        });
        StateSetter setState = null!;

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) =>
            {
                setState = setter;
                return new MaterialApp(home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                            controller: _controller,
                            focusNode: _focusNode,
                            style: TextStyle,
                            cursorColor: MaterialColors.Red,
                            backgroundCursorColor: MaterialColors.Red,
                            keyboardType: TextInputType.Multiline,
                            inputFormatters: [formatter],
                            onChanged: value => { }))))));
            });
        }

        tester.PumpWidget(BuildBuilder());
        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Pump();

        log.Clear();

        EditableText.EditableTextState state = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // setEditingState is not called when only the remote changes
        state.UpdateEditingValue(new TextEditingValue(text: "a", selection: _controller.Selection));

        Assert.Equal(0, log.Count);

        // setEditingState is called when remote value modified by the formatter.
        state.UpdateEditingValue(new TextEditingValue(
            text: "I will be modified by the formatter.",
            selection: _controller.Selection));
        Assert.Equal(1, log.Count);
        MethodCall methodCall = log[0];
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditingState",
            new Dictionary<string, object?>
            {
                ["text"] = "Flutter is the best!",
                ["selectionBase"] = 20,
                ["selectionExtent"] = 20,
                ["selectionAffinity"] = "TextAffinity.downstream",
                ["selectionIsDirectional"] = false,
                ["composingBase"] = -1,
                ["composingExtent"] = -1,
            },
            methodCall);

        log.Clear();

        // setEditingState is called when the [controller.value] is modified by local.
        string text = "I love flutter!";
        setState(() => _controller.Value = CollapsedAtEnd(text));
        Assert.Equal(1, log.Count);
        methodCall = log[0];
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditingState",
            new Dictionary<string, object?>
            {
                ["text"] = "I love flutter!",
                ["selectionBase"] = text.Length,
                ["selectionExtent"] = text.Length,
                ["selectionAffinity"] = "TextAffinity.downstream",
                ["selectionIsDirectional"] = false,
                ["composingBase"] = -1,
                ["composingExtent"] = -1,
            },
            methodCall);

        log.Clear();

        // Currently `_receivedRemoteTextEditingValue` equals 'I will be modified by the formatter.',
        // setEditingState will be called when set the [controller.value] to `_receivedRemoteTextEditingValue` by local.
        text = "I will be modified by the formatter.";
        setState(() => _controller.Value = CollapsedAtEnd(text));
        Assert.Equal(1, log.Count);
        methodCall = log[0];
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditingState",
            new Dictionary<string, object?>
            {
                ["text"] = "I will be modified by the formatter.",
                ["selectionBase"] = text.Length,
                ["selectionExtent"] = text.Length,
                ["selectionAffinity"] = "TextAffinity.downstream",
                ["selectionIsDirectional"] = false,
                ["composingBase"] = -1,
                ["composingExtent"] = -1,
            },
            methodCall);
    }

    [Fact(DisplayName = "Send text input state to engine when the input formatter rejects user input")]
    public void SendTextInputStateToEngineWhenTheInputFormatterRejectsUserInput()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/67828
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });
        var formatter = TextInputFormatter.WithFunction((oldValue, newValue) => CollapsedAtEnd(
            "Flutter is the best!"));

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) => new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: MaterialColors.Red,
                        backgroundCursorColor: MaterialColors.Red,
                        keyboardType: TextInputType.Multiline,
                        inputFormatters: [formatter],
                        onChanged: value => { })))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Pump();

        log.Clear();

        EditableText.EditableTextState state = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // setEditingState is called when remote value modified by the formatter.
        state.UpdateEditingValue(CollapsedAtEnd("I will be modified by the formatter."));
        Assert.Contains(
            log, MatchesMethodCall("TextInput.setEditingState", args: [ContainsPair("text", "Flutter is the best!")]));

        log.Clear();

        state.UpdateEditingValue(CollapsedAtEnd("I will be modified by the formatter."));
        Assert.Contains(
            log, MatchesMethodCall("TextInput.setEditingState", args: [ContainsPair("text", "Flutter is the best!")]));
    }

    [Fact(DisplayName = "Repeatedly receiving [TextEditingValue] will not trigger a keyboard request")]
    public void RepeatedlyReceivingTextEditingValueWillNotTriggerAKeyboardRequest()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/66036
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) => new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: MaterialColors.Red,
                        backgroundCursorColor: MaterialColors.Red,
                        keyboardType: TextInputType.Multiline,
                        onChanged: value => { })))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        // The keyboard is shown after tap the EditableText.
        Assert.True(_focusNode.HasFocus);

        log.Clear();

        EditableText.EditableTextState state = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "a", selection: _controller.Selection));
        tester.Pump();

        // Nothing called when only the remote changes.
        Assert.Equal(0, log.Count);

        // Hide the keyboard.
        _focusNode.Unfocus();
        tester.Pump();

        Assert.Equal(2, log.Count);
        MethodCall methodCall = log[0];
        // Close the InputConnection.
        WidgetsTestUtils.AssertMethodCall("TextInput.clearClient", null, methodCall);
        methodCall = log[1];
        WidgetsTestUtils.AssertMethodCall("TextInput.hide", null, methodCall);
        // The keyboard loses focus.
        Assert.False(_focusNode.HasFocus);

        log.Clear();

        // Send repeat value from the engine.
        state.UpdateEditingValue(new TextEditingValue(text: "a", selection: _controller.Selection));
        tester.Pump();

        // Nothing called when only the remote changes.
        Assert.Equal(0, log.Count);
        // The keyboard is not be requested after a repeat value from the engine.
        Assert.False(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "TextEditingController TextEditingController.text set to empty string clears field")]
    public void TextEditingControllerTextSetToEmptyStringClearsField()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: MaterialColors.Red,
                    backgroundCursorColor: MaterialColors.Red,
                    keyboardType: TextInputType.Multiline,
                    onChanged: value => { })))))));

        _controller.Text = "...";
        tester.Pump();
        Finds.OneWidget(Find.Text("..."));

        _controller.Text = "";
        tester.Pump();
        Finds.Nothing(Find.Text("..."));
    }

    [Fact(DisplayName = "TextEditingController TextEditingController.clear() behavior test")]
    public void TextEditingControllerClearBehaviorTest()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/66316
        List<MethodCall> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return null;
        });

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) => new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new EditableText(
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: MaterialColors.Red,
                        backgroundCursorColor: MaterialColors.Red,
                        keyboardType: TextInputType.Multiline,
                        onChanged: value => { })))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        // The keyboard is shown after tap the EditableText.
        Assert.True(_focusNode.HasFocus);

        log.Clear();

        EditableText.EditableTextState state = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "a", selection: _controller.Selection));
        tester.Pump();

        // Nothing called when only the remote changes.
        Assert.Empty(log);

        _controller.Clear();

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "TextInput.setEditingState",
            new Dictionary<string, object?>
            {
                ["text"] = "",
                ["selectionBase"] = 0,
                ["selectionExtent"] = 0,
                ["selectionAffinity"] = "TextAffinity.downstream",
                ["selectionIsDirectional"] = false,
                ["composingBase"] = -1,
                ["composingExtent"] = -1,
            },
            log[0]);
    }

    [Fact(DisplayName = "TextEditingController TextEditingController.buildTextSpan receives build context")]
    public void TextEditingControllerBuildTextSpanReceivesBuildContext()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller = new AccentColorTextEditingController("a");
        tester.AddTearDown(() => controller.Dispose());
        var color = Color.FromARGB(255, 1, 2, 3);
        var lightTheme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: lightTheme.CopyWith(colorScheme: lightTheme.ColorScheme.CopyWith(secondary: color)),
            home: new EditableText(
                controller: controller,
                focusNode: _focusNode,
                style: Typography.Material2018().Black.TitleMedium!,
                cursorColor: MaterialColors.Blue,
                backgroundCursorColor: MaterialColors.Grey)));

        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        var textSpan = (TextSpan)renderEditable.Text!;
        Assert.Equal(color, textSpan.Style!.Color);
    }

    [Fact(DisplayName = "TextEditingController controller listener changes value")]
    public void ControllerListenerChangesValue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const double maxValue = 5.5555;

        _controller.AddListener(() =>
        {
            double value = double.TryParse(
                _controller.Text.Trim(), CultureInfo.InvariantCulture, out double parsed) ? parsed : 0.0;
            if (value > maxValue)
            {
                _controller.Text = maxValue.ToString(CultureInfo.InvariantCulture);
                _controller.Selection = TextSelection.FromPosition(new TextPosition(
                    Offset: maxValue.ToString()!.Length));
            }
        });
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)));
        tester.Pump();
        state.UpdateEditingValue(new TextEditingValue(text: "12", selection: TextSelection.Collapsed(offset: 2)));
        tester.Pump();

        Assert.Equal("5.5555", _controller.Text);
        Assert.Equal(6, _controller.Selection.BaseOffset);
        Assert.Equal(6, _controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "autofocus:true on first frame does not throw")]
    public void AutofocusTrueOnFirstFrameDoesNotThrow()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            maxLines: 10,
            controller: _controller,
            showSelectionHandles: true,
            autofocus: true,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            textAlign: TextAlign.Right)));

        tester.PumpAndSettle();
        // Wait for autofocus to take effect.
        object? exception = tester.TakeException();
        Assert.Null(exception);
    }

    [Fact(DisplayName = "updateEditingValue filters multiple calls from formatter")]
    public void UpdateEditingValueFiltersMultipleCallsFromFormatter()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var formatter = new MockTextFormatter();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        inputFormatters: [formatter])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "";
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("", tester.TestTextInput.EditingState!["text"]);
        Assert.True(state.WantKeepAlive);

        state.UpdateEditingValue(TextEditingValue.Empty);
        state.UpdateEditingValue(new TextEditingValue(text: "a"));
        state.UpdateEditingValue(new TextEditingValue(text: "aa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaaa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaaaaaa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaaaaaaaa"));
        state.UpdateEditingValue(new TextEditingValue(text: "aaaaaaaaa"));
        // Skipped
        List<string> referenceLog =
        [
            "[1]: , a",
            "[1]: normal aa",
            "[2]: a, aa",
            "[2]: normal aaaa",
            "[3]: aa, aaa",
            "[3]: normal aaaaaa",
            "[4]: aaa, aa",
            "[4]: deleting aa",
            "[5]: aa, aaa",
            "[5]: normal aaaaaaaaaa",
            "[6]: aaa, aaaa",
            "[6]: normal aaaaaaaaaaaa",
            "[7]: aaaa, aa",
            "[7]: deleting aaaaa",
            "[8]: aa, aaaaaaa",
            "[8]: normal aaaaaaaaaaaaaaaa",
            "[9]: aaaaaaa, aa",
            "[9]: deleting aaaaaaa",
            "[10]: aa, aaaaaaaaa",
            "[10]: normal aaaaaaaaaaaaaaaaaaaa",
        ];

        Assert.Equal(referenceLog, formatter.Log);
    }

    [Fact(DisplayName = "formatter logic handles repeat filtering")]
    public void FormatterLogicHandlesRepeatFiltering()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var formatter = new MockTextFormatter();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        inputFormatters: [formatter])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "";
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("", tester.TestTextInput.EditingState!["text"]);
        Assert.True(state.WantKeepAlive);

        // We no longer perform full repeat filtering in framework, it is now left
        // to the engine to prevent repeat calls from being sent in the first place.
        // Engine preventing repeats is far more reliable and avoids many of the ambiguous
        // filtering we performed before.
        Assert.Equal(0, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "01"));
        Assert.Equal(1, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "012"));
        Assert.Equal(2, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123"));
        // Text change causes reformat
        Assert.Equal(3, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123"));
        // No text change, does not format
        Assert.Equal(3, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123"));
        // No text change, does not format
        Assert.Equal(3, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123", selection: TextSelection.Collapsed(offset: 2)));
        // Selection change does not reformat
        Assert.Equal(3, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123", selection: TextSelection.Collapsed(offset: 2)));
        // No text change, does not format
        Assert.Equal(3, formatter.FormatCallCount);
        state.UpdateEditingValue(new TextEditingValue(text: "0123", selection: TextSelection.Collapsed(offset: 2)));
        // No text change, does not format
        Assert.Equal(3, formatter.FormatCallCount);

        // Composing changes should not trigger reformat, as it could cause infinite loops on some IMEs.
        state.UpdateEditingValue(new TextEditingValue(
            text: "0123",
            selection: TextSelection.Collapsed(offset: 2),
            composing: new TextRange(Start: 1, End: 2)));
        Assert.Equal(3, formatter.FormatCallCount);
        Assert.Equal(TextRange.Empty, formatter.LastOldValue.Composing);
        Assert.Equal(TextRange.Empty, formatter.LastNewValue.Composing);
        // The new composing was registered in formatter.
        // Clearing composing region should trigger reformat.
        state.UpdateEditingValue(new TextEditingValue(text: "01234", selection: TextSelection.Collapsed(offset: 2)));
        // Formats, with oldValue containing composing region.
        Assert.Equal(4, formatter.FormatCallCount);
        Assert.Equal(new TextRange(Start: 1, End: 2), formatter.LastOldValue.Composing);
        Assert.Equal(TextRange.Empty, formatter.LastNewValue.Composing);

        List<string> referenceLog =
        [
            "[1]: , 01",
            "[1]: normal aa",
            "[2]: 01, 012",
            "[2]: normal aaaa",
            "[3]: 012, 0123",
            "[3]: normal aaaaaa",
            "[4]: 0123, 01234",
            "[4]: normal aaaaaaaa",
        ];

        Assert.Equal(referenceLog, formatter.Log);
    }

    [Fact(DisplayName = "formatter logic handles initial repeat edge case")]
    public void FormatterLogicHandlesInitialRepeatEdgeCase()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var formatter = new MockTextFormatter();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        inputFormatters: [formatter])))));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        _controller.Text = "test";
        tester.Idle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("test", tester.TestTextInput.EditingState!["text"]);
        Assert.True(state.WantKeepAlive);

        Assert.Equal(0, formatter.FormatCallCount);
        state.UpdateEditingValue(CollapsedAtEnd("test"));
        state.UpdateEditingValue(CollapsedAtEnd("test").CopyWith(composing: new TextRange(Start: 1, End: 2)));
        // Pass to formatter once to check the values.
        state.UpdateEditingValue(CollapsedAtEnd("test"));
        Assert.Equal(new TextRange(Start: 1, End: 2), formatter.LastOldValue.Composing);
        Assert.Equal("test", formatter.LastOldValue.Text);
    }

    [DebugOnlyFact(DisplayName = "EditableText changes mouse cursor when hovered")]
    public void EditableTextChangesMouseCursorWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new EditableText(
                            controller: _controller,
                            backgroundCursorColor: MaterialColors.Grey,
                            focusNode: _focusNode,
                            style: TextStyle,
                            cursorColor: CursorColor,
                            mouseCursor: SystemMouseCursors.Click))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse, pointer: 1);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<EditableText>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Click, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        // Test default cursor
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new EditableText(
                            controller: _controller,
                            backgroundCursorColor: MaterialColors.Grey,
                            focusNode: _focusNode,
                            style: TextStyle,
                            cursorColor: CursorColor))))));

        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Fact(DisplayName = "Can access characters on editing string")]
    public void CanAccessCharactersOnEditingString()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        int charactersLength = default;
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            onChanged: value => charactersLength = new StringInfo(value).LengthInTextElements));
        tester.PumpWidget(widget);

        // Enter an extended grapheme cluster whose string length is different than
        // its characters length.
        tester.EnterText(Find.ByType<EditableText>(), "👨\u200d👩\u200d👦");
        tester.Pump();

        Assert.Equal(1, charactersLength);
    }

    [Fact(DisplayName = "EditableText can set and update clipBehavior")]
    public void EditableTextCanSetAndUpdateClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));
        RenderEditable renderObject = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: MaterialColors.Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor,
                        clipBehavior: Clip.AntiAlias)))));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [Fact(DisplayName = "EditableText inherits DefaultTextHeightBehavior")]
    public void EditableTextInheritsDefaultTextHeightBehavior()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var customTextHeightBehavior = new TextHeightBehavior(ApplyHeightToFirstAscent: false);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new DefaultTextHeightBehavior(
                        textHeightBehavior: customTextHeightBehavior,
                        child: new EditableText(
                            backgroundCursorColor: MaterialColors.Grey,
                            controller: _controller,
                            focusNode: _focusNode,
                            style: TextStyle,
                            cursorColor: CursorColor))))));
        RenderEditable renderObject = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.Equal(customTextHeightBehavior, renderObject.TextHeightBehavior);
    }

    [Fact(DisplayName = "EditableText defaultTextHeightBehavior is used over inherited widget")]
    public void EditableTextDefaultTextHeightBehaviorIsUsedOverInheritedWidget()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var inheritedTextHeightBehavior = new TextHeightBehavior(ApplyHeightToFirstAscent: false);
        var customTextHeightBehavior = new TextHeightBehavior(
            ApplyHeightToLastDescent: false,
            ApplyHeightToFirstAscent: false);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new DefaultTextHeightBehavior(
                        textHeightBehavior: inheritedTextHeightBehavior,
                        child: new EditableText(
                            backgroundCursorColor: MaterialColors.Grey,
                            controller: _controller,
                            focusNode: _focusNode,
                            style: TextStyle,
                            cursorColor: CursorColor,
                            textHeightBehavior: customTextHeightBehavior))))));
        RenderEditable renderObject = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.NotEqual(inheritedTextHeightBehavior, renderObject.TextHeightBehavior);
        Assert.Equal(customTextHeightBehavior, renderObject.TextHeightBehavior);
    }

    [DebugOnlyFact(DisplayName = "Asserts if composing text is not valid")]
    public void AssertsIfComposingTextIsNotValid()
    {
        SetUp();
        try
        {
            void ExpectToAssert(TextEditingValue value, bool shouldAssert)
            {
                object? initException = null!;
                object? updateException = null!;

                var controller = new TextEditingController();
                try
                {
                    controller = TextEditingController.FromValue(value);
                }
                catch (Exception e)
                {
                    initException = e;
                }

                controller = new TextEditingController();
                try
                {
                    controller.Value = value;
                }
                catch (Exception e)
                {
                    updateException = e;
                }

                if (shouldAssert)
                {
                    Assert.Contains("composing range", initException?.ToString());
                }
                else
                {
                    Assert.Null(initException);
                }

                if (shouldAssert)
                {
                    Assert.Contains("composing range", updateException?.ToString());
                }
                else
                {
                    Assert.Null(updateException);
                }

            }

            ExpectToAssert(TextEditingValue.Empty, false);
            ExpectToAssert(new TextEditingValue(text: "test", composing: new TextRange(Start: 1, End: 0)), true);
            ExpectToAssert(new TextEditingValue(text: "test", composing: new TextRange(Start: 1, End: 9)), true);
            ExpectToAssert(new TextEditingValue(text: "test", composing: new TextRange(Start: -1, End: 9)), false);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Preserves composing range if cursor moves within that range")]
    public void PreservesComposingRangeIfCursorMovesWithinThatRange()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance));
        tester.PumpWidget(widget);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = TextSelection.Collapsed(offset: 5);
        Assert.Equal(new TextRange(Start: 4, End: 12), state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Clears composing range if cursor moves outside that range")]
    public void ClearsComposingRangeIfCursorMovesOutsideThatRange()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance));
        tester.PumpWidget(widget);

        // Positioning cursor before the composing range should clear the composing range.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = TextSelection.Collapsed(offset: 2);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Reset the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        Assert.Equal(new TextRange(Start: 4, End: 12), state.CurrentTextEditingValue.Composing);

        // Positioning cursor after the composing range should clear the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = TextSelection.Collapsed(offset: 14);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Clears composing range if cursor moves outside that range - case two")]
    public void ClearsComposingRangeIfCursorMovesOutsideThatRangeCaseTwo()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance));
        tester.PumpWidget(widget);

        // Setting a selection before the composing range clears the composing range.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = new TextSelection(BaseOffset: 1, ExtentOffset: 2);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Reset the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        Assert.Equal(new TextRange(Start: 4, End: 12), state.CurrentTextEditingValue.Composing);

        // Setting a selection within the composing range doesn't clear the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = new TextSelection(BaseOffset: 5, ExtentOffset: 7);
        Assert.Equal(new TextRange(Start: 4, End: 12), state.CurrentTextEditingValue.Composing);
        Assert.Equal(new TextSelection(BaseOffset: 5, ExtentOffset: 7), state.CurrentTextEditingValue.Selection);

        // Reset the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        Assert.Equal(new TextRange(Start: 4, End: 12), state.CurrentTextEditingValue.Composing);

        // Setting a selection after the composing range clears the composing range.
        state.UpdateEditingValue(new TextEditingValue(
            text: "foo composing bar",
            selection: TextSelection.Collapsed(offset: 4),
            composing: new TextRange(Start: 4, End: 12)));
        _controller.Selection = new TextSelection(BaseOffset: 13, ExtentOffset: 15);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    private const int MaxLength = 5;

    private void SetupWidget(FrameworkDartTester tester, LengthLimitingTextInputFormatter formatter)
    {
        Widget widget = new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            inputFormatters: [formatter],
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance));

        tester.PumpWidget(widget);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Length formatter will not cause crash while the TextEditingValue is composing")]
    public void WillNotCauseCrashWhileTheTextEditingValueIsComposing()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(
            tester,
            new LengthLimitingTextInputFormatter(
                MaxLength,
                maxLengthEnforcement: MaxLengthEnforcement.TruncateAfterCompositionEnds));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(text: "abcde"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 2, End: 4)));
        Assert.Equal(new TextRange(Start: 2, End: 4), state.CurrentTextEditingValue.Composing);

        // Formatter will not update format while the editing value is composing.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 2, End: 5)));
        Assert.Equal("abcdef", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 2, End: 5), state.CurrentTextEditingValue.Composing);

        // After composing ends, formatter will update.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdef"));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter handles composing text correctly, continued")]
    public void HandlesComposingTextCorrectlyContinued()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(
            tester,
            new LengthLimitingTextInputFormatter(
                MaxLength,
                maxLengthEnforcement: MaxLengthEnforcement.TruncateAfterCompositionEnds));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're at maxLength with no composing text.
        _controller.Text = "abcde";
        Assert.True(state.CurrentTextEditingValue == new TextEditingValue(text: "abcde"));

        // Should be able to change the editing value if the new value is still shorter
        // than maxLength.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 2, End: 4)));
        Assert.Equal(new TextRange(Start: 2, End: 4), state.CurrentTextEditingValue.Composing);

        // Reset.
        _controller.Text = "abcde";
        Assert.True(state.CurrentTextEditingValue == new TextEditingValue(text: "abcde"));

        // The text should not change when trying to insert when the text is already
        // at maxLength.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 5, End: 6)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter enforced composing truncated")]
    public void EnforcedComposingTruncated()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(
            tester,
            new LengthLimitingTextInputFormatter(MaxLength, maxLengthEnforcement: MaxLengthEnforcement.Enforced));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // When it's not longer than `maxLength`, it can still start composing.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        // `newValue` will be truncated if `composingMaxLengthEnforced`.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        // Reset the value.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Change the value in order to take effects on web test.
        state.UpdateEditingValue(new TextEditingValue(text: "你好啊朋友"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing with a longer value, it should be the same state.
        state.UpdateEditingValue(
            new TextEditingValue(text: "你好啊朋友们", composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter default truncate behaviors with different platforms")]
    public void DefaultTruncateBehaviorsWithDifferentPlatforms()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(tester, new LengthLimitingTextInputFormatter(MaxLength));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: "你好啊朋友"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // When it's not longer than `maxLength`, it can still start composing.
        state.UpdateEditingValue(
            new TextEditingValue(text: "你好啊朋友", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(
            new TextEditingValue(text: "你好啊朋友们", composing: new TextRange(Start: 3, End: 6)));
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia)
        {
            // `newValue` will not be truncated on couple platforms.
            Assert.Equal("你好啊朋友们", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 6), state.CurrentTextEditingValue.Composing);
        }
        else
        {
            // `newValue` on other platforms will be truncated.
            Assert.Equal("你好啊朋友", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);
        }

        // Reset the value.
        state.UpdateEditingValue(new TextEditingValue(text: "你好啊朋友"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing with a longer value, it should be the same state.
        state.UpdateEditingValue(new TextEditingValue(
            text: "你好啊朋友们",
            composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal("你好啊朋友", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter composing range removed if it's overflowed the truncated value's length")]
    public void ComposingRangeRemovedIfItsOverflowedTheTruncatedValuesLength()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(
            tester,
            new LengthLimitingTextInputFormatter(MaxLength, maxLengthEnforcement: MaxLengthEnforcement.Enforced));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're not at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        // Reset the value.
        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing with a range already overflowed the truncated length.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdefgh", composing: new TextRange(Start: 5, End: 7)));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter composing range removed with different platforms")]
    public void ComposingRangeRemovedWithDifferentPlatforms()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(tester, new LengthLimitingTextInputFormatter(MaxLength));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're not at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing.
        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        // Reset the value.
        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start composing with a range already overflowed the truncated length.
        state.UpdateEditingValue(new TextEditingValue(text: "abcdefgh", composing: new TextRange(Start: 5, End: 7)));
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia)
        {
            Assert.Equal(new TextRange(Start: 5, End: 7), state.CurrentTextEditingValue.Composing);
        }
        else
        {
            Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
        }
    }

    [Fact(DisplayName = "Length formatter composing range handled correctly when it's overflowed")]
    public void ComposingRangeHandledCorrectlyWhenItsOverflowed()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string @string = "👨\u200d👩\u200d👦0123456";

        SetupWidget(tester, new LengthLimitingTextInputFormatter(MaxLength));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're not at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: @string));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Clearing composing range if collapsed.
        state.UpdateEditingValue(new TextEditingValue(text: @string, composing: new TextRange(Start: 10, End: 10)));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Clearing composing range if overflowed.
        state.UpdateEditingValue(new TextEditingValue(text: @string, composing: new TextRange(Start: 10, End: 11)));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "Length formatter typing in the middle with different platforms.")]
    public void TypingInTheMiddleWithDifferentPlatforms()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        SetupWidget(tester, new LengthLimitingTextInputFormatter(MaxLength));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Initially we're not at maxLength with no composing text.
        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        // Start typing in the middle.
        state.UpdateEditingValue(new TextEditingValue(text: "abDEc", composing: new TextRange(Start: 3, End: 4)));
        Assert.Equal("abDEc", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 4), state.CurrentTextEditingValue.Composing);

        // Keep typing when the value has exceed the limitation.
        state.UpdateEditingValue(new TextEditingValue(text: "abDEFc", composing: new TextRange(Start: 3, End: 5)));
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia)
        {
            Assert.Equal("abDEFc", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);
        }
        else
        {
            Assert.Equal("abDEc", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 4), state.CurrentTextEditingValue.Composing);
        }

        // Reset the value according to the limit.
        state.UpdateEditingValue(new TextEditingValue(text: "abDEc"));
        Assert.Equal("abDEc", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abDEFc", composing: new TextRange(Start: 4, End: 5)));
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    private const string ErrorText = "Test EditableText callback error";

    [DebugOnlyFact(DisplayName = "callback errors onSelectionChanged can throw errors")]
    public void OnSelectionChangedCanThrowErrors()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "flutter is the best!";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text,
            selectionControls: MaterialTextSelectionControls.Instance,
            onSelectionChanged: (selection, cause) => throw new FlutterError(ErrorText))));

        // Interact with the field to establish the input connection.
        tester.Tap(Find.ByType<EditableText>());
        object? error = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Contains(ErrorText, error!.ToString()!);
    }

    [DebugOnlyFact(DisplayName = "callback errors onChanged can throw errors")]
    public void OnChangedCanThrowErrors()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "flutter is the best!";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text,
            onChanged: text => throw new FlutterError(ErrorText))));

        // Modify the text and expect an error from onChanged.
        tester.EnterText(Find.ByType<EditableText>(), "...");
        object? error = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Contains(ErrorText, error!.ToString()!);
    }

    [DebugOnlyFact(DisplayName = "callback errors onEditingComplete can throw errors")]
    public void OnEditingCompleteCanThrowErrors()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "flutter is the best!";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text,
            onEditingComplete: () => throw new FlutterError(ErrorText))));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        // Submit and expect an error from onEditingComplete.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        object? error = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Contains(ErrorText, error!.ToString()!);
    }

    [DebugOnlyFact(DisplayName = "callback errors onSubmitted can throw errors")]
    public void OnSubmittedCanThrowErrors()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "flutter is the best!";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            showSelectionHandles: true,
            maxLines: 2,
            controller: _controller,
            focusNode: _focusNode,
            cursorColor: MaterialColors.Red,
            backgroundCursorColor: MaterialColors.Blue,
            style: Typography.Material2018().Black.TitleMedium!.CopyWith(fontFamily: "Roboto"),
            keyboardType: TextInputType.Text,
            onSubmitted: text => throw new FlutterError(ErrorText))));

        // Interact with the field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(topLeft + new Offset(0.0, 5.0));
        tester.Pump();

        // Submit and expect an error from onSubmitted.
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        object? error = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Contains(ErrorText, error!.ToString()!);
    }

    [Fact(DisplayName = "delete doesn't cause crash when selection is -1,-1")]
    public void DeleteDoesntCauseCrashWhenSelectionIs11()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var unsettableController = new UnsettableController();
        tester.AddTearDown(() => unsettableController.Dispose());

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    autofocus: true,
                    controller: unsettableController,
                    backgroundCursorColor: MaterialColors.Grey,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor))));

        tester.Pump();
        // Wait for the autofocus to take effect.
        // Delete
        TextFieldDartTestBase.SendKeys(tester, [LogicalKeyboardKey.Delete], targetPlatform: TargetPlatform.Android);

        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "navigating by word")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void NavigatingByWord(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "word word word";
        // word wo|rd| word
        _controller.Selection = new TextSelection(BaseOffset: 7, ExtentOffset: 9, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(9, _controller.Selection.ExtentOffset);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        // word wo|rd word|
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(14, _controller.Selection.ExtentOffset);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        // word wo|rd |word
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(10, _controller.Selection.ExtentOffset);
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        if (PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
        {
            // word wo|rd word
            Assert.True(_controller.Selection.IsCollapsed);
            Assert.Equal(7, _controller.Selection.BaseOffset);
            Assert.Equal(7, _controller.Selection.ExtentOffset);

            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.ArrowLeft],
                shift: true,
                wordModifier: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
        }

        // word |wo|rd word
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(5, _controller.Selection.ExtentOffset);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        // |word wo|rd word
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(0, _controller.Selection.ExtentOffset);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        // word| wo|rd word
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(4, _controller.Selection.ExtentOffset);

        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            wordModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        if (PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
        {
            // word wo|rd word
            Assert.True(_controller.Selection.IsCollapsed);
            Assert.Equal(7, _controller.Selection.BaseOffset);
            Assert.Equal(7, _controller.Selection.ExtentOffset);

            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.ArrowRight],
                shift: true,
                wordModifier: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
        }

        // word wo|rd| word
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(9, _controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "navigating multiline text")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void NavigatingMultilineText(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "word word word\n" + "word word\n" + "word";
        // 15 + 10 + 4;
        // wo|rd wo|rd
        _controller.Selection = new TextSelection(BaseOffset: 17, ExtentOffset: 22, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(17, _controller.Selection.BaseOffset);
        Assert.Equal(22, _controller.Selection.ExtentOffset);

        // Multiple expandRightByLine shortcuts only move to the end of the line and
        // not to the next line.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(17, _controller.Selection.BaseOffset);
        Assert.Equal(24, _controller.Selection.ExtentOffset);

        // Multiple expandLeftByLine shortcuts only move to the start of the line
        // and not to the previous line.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.Equal(17, _controller.Selection.BaseOffset);
                Assert.Equal(15, _controller.Selection.ExtentOffset);
                break;
            }
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(15, _controller.Selection.BaseOffset);
                Assert.Equal(24, _controller.Selection.ExtentOffset);
                break;
            }
        }

        // Set the caret to the end of a line.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 24, Affinity: TextAffinity.Upstream);
        tester.Pump();
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(24, _controller.Selection.BaseOffset);
        Assert.Equal(24, _controller.Selection.ExtentOffset);

        // Can't expand right by line any further.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(24, _controller.Selection.BaseOffset);
        Assert.Equal(24, _controller.Selection.ExtentOffset);

        // Can select the entire line from the end.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(24, _controller.Selection.BaseOffset);
        Assert.Equal(15, _controller.Selection.ExtentOffset);

        // Set the caret to the start of a line.
        _controller.Selection = new TextSelection(BaseOffset: 15, ExtentOffset: 15);
        tester.Pump();
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(15, _controller.Selection.BaseOffset);
        Assert.Equal(15, _controller.Selection.ExtentOffset);

        // Can't expand let any further.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(15, _controller.Selection.BaseOffset);
        Assert.Equal(15, _controller.Selection.ExtentOffset);

        // Can select the entire line from the start.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(15, _controller.Selection.BaseOffset);
        Assert.Equal(24, _controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Mac's expand by line behavior on multiple lines")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacsExpandByLineBehaviorOnMultipleLines(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "word word word\n" + "word word\n" + "word";
        // 15 + 10 + 4;
        // word word word
        // wo|rd word
        // w|ord
        _controller.Selection = new TextSelection(BaseOffset: 17, ExtentOffset: 26, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(17, _controller.Selection.BaseOffset);
        Assert.Equal(26, _controller.Selection.ExtentOffset);

        // Expanding right to the end of the line moves the extent on the second
        // selected line.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(17, _controller.Selection.BaseOffset);
        Assert.Equal(29, _controller.Selection.ExtentOffset);

        // Expanding right again does nothing.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight, LogicalKeyboardKey.ArrowRight],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(17, _controller.Selection.BaseOffset);
        Assert.Equal(29, _controller.Selection.ExtentOffset);

        // Expanding left by line moves the base on the first selected line to the
        // beginning of that line.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(15, _controller.Selection.BaseOffset);
        Assert.Equal(29, _controller.Selection.ExtentOffset);

        // Expanding left again does nothing.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowLeft],
            shift: true,
            lineModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(15, _controller.Selection.BaseOffset);
        Assert.Equal(29, _controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Mac's expand extent position")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacsExpandExtentPosition(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Now is the time for all good people to come to the aid of their country";
        // Start the selection in the middle somewhere.
        _controller.Selection = TextSelection.Collapsed(offset: 10);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(10, _controller.Selection.BaseOffset);

        // With cursor in the middle of the line, cmd + left. Left end is the extent.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 10, ExtentOffset: 0, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With cursor in the middle of the line, cmd + right. Right end is the extent.
        _controller.Selection = TextSelection.Collapsed(offset: 10);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 10, ExtentOffset: 29, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With cursor in the middle of the line, cmd + left then cmd + right. Left end is the extent.
        _controller.Selection = TextSelection.Collapsed(offset: 10);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(new TextSelection(BaseOffset: 29, ExtentOffset: 0), _controller.Selection);

        // With cursor in the middle of the line, cmd + right then cmd + left. Right end is the extent.
        _controller.Selection = TextSelection.Collapsed(offset: 10);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 29, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With an RTL selection in the middle of the line, cmd + left. Left end is the extent.
        _controller.Selection = new TextSelection(BaseOffset: 12, ExtentOffset: 8);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 12, ExtentOffset: 0, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With an RTL selection in the middle of the line, cmd + right. Left end is the extent.
        _controller.Selection = new TextSelection(BaseOffset: 12, ExtentOffset: 8);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 29, ExtentOffset: 8, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With an LTR selection in the middle of the line, cmd + right. Right end is the extent.
        _controller.Selection = new TextSelection(BaseOffset: 8, ExtentOffset: 12);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowRight],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 8, ExtentOffset: 29, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // With an LTR selection in the middle of the line, cmd + left. Right end is the extent.
        _controller.Selection = new TextSelection(BaseOffset: 8, ExtentOffset: 12);
        tester.Pump();
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.ArrowLeft],
            lineModifier: true,
            shift: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 12, Affinity: TextAffinity.Upstream),
            _controller.Selection);
    }

    [Theory(DisplayName = "expanding selection to start/end single line")]
    [InlineData(TargetPlatform.MacOS)]
    public void ExpandingSelectionToStartEndSingleLine(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "word word word";
        // word wo|rd| word
        _controller.Selection = new TextSelection(BaseOffset: 7, ExtentOffset: 9, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal(9, _controller.Selection.ExtentOffset);

        // Select to the start.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.Home], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        // |word word| word
        Assert.Equal(
            new TextSelection(BaseOffset: 9, ExtentOffset: 0, Affinity: TextAffinity.Upstream),
            _controller.Selection);

        // Select to the end.
        TextFieldDartTestBase.SendKeys(
            tester, [LogicalKeyboardKey.End], shift: true, targetPlatform: PlatformDefaults.TargetPlatform);

        // |word word word|
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 14, Affinity: TextAffinity.Upstream),
            _controller.Selection);
    }

    [Fact(DisplayName = "can change tap outside behavior by overriding actions")]
    public void CanChangeTapOutsideBehaviorByOverridingActions()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool myIntentWasCalled = false;
        var overrideAction = new CallbackAction<EditableTextTapOutsideIntent>(onInvoke: intent =>
        {
            myIntentWasCalled = true;
            return null;
        });
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(home: new Column(
            children:
            [
                new SizedBox(key: key, width: 200.0, height: 200.0),
                new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(EditableTextTapOutsideIntent)] = overrideAction,
                    },
                    child: new EditableText(
                        autofocus: true,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey)),
            ])));
        tester.Pump();
        tester.Tap(Find.ByKey(key));
        tester.PumpAndSettle();
        Assert.True(myIntentWasCalled);
        Assert.True(_focusNode.HasFocus);
    }

    [Fact(DisplayName = "can change tap up outside behavior by overriding actions")]
    public void CanChangeTapUpOutsideBehaviorByOverridingActions()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool myIntentWasCalled = false;
        var overrideAction = new CallbackAction<EditableTextTapUpOutsideIntent>(onInvoke: intent =>
        {
            myIntentWasCalled = true;
            return null;
        });
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(home: new Column(
            children:
            [
                new SizedBox(key: key, width: 200.0, height: 200.0),
                new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(EditableTextTapUpOutsideIntent)] = overrideAction,
                    },
                    child: new EditableText(
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        autofocus: true)),
            ])));
        tester.Pump();
        tester.Tap(Find.ByKey(key));
        tester.Pump();
        Assert.True(myIntentWasCalled);
    }

    [Fact(DisplayName = "ignore key event from web platform")]
    public void IgnoreKeyEventFromWebPlatform()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "test\n" + "test";
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        bool myIntentWasCalled = false;
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(ExtendSelectionByCharacterIntent)] =
                            new CallbackAction<ExtendSelectionByCharacterIntent>(onInvoke: intent =>
                        {
                            myIntentWasCalled = true;
                            return null;
                        }),
                    },
                    child: new EditableText(
                        maxLines: 10,
                        controller: _controller,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        selectionControls: MaterialTextSelectionControls.Instance,
                        keyboardType: TextInputType.Text,
                        textAlign: TextAlign.Right))))));

        tester.Pump();
        // Wait for autofocus to take effect.
        KeyEventSimulator.SimulateKeyDownEvent(LogicalKeyboardKey.ArrowRight, platform: "android");
        tester.Pump();
        Assert.True(myIntentWasCalled);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
    }

    [DebugOnlyFact(DisplayName = "the toolbar is disposed when selection changes and there is no selectionControls")]
    public void TheToolbarIsDisposedWhenSelectionChangesAndThereIsNoSelectionControls()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        StateSetter setState = null!;
        bool enableInteractiveSelection = true;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new Center(child: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new EditableText(
                focusNode: _focusNode,
                style: Typography.Material2018().Black.TitleMedium!,
                cursorColor: MaterialColors.Blue,
                backgroundCursorColor: MaterialColors.Grey,
                selectionControls: enableInteractiveSelection ? MaterialTextSelectionControls.Instance : null,
                controller: _controller,
                enableInteractiveSelection: enableInteractiveSelection);
        })))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Can't show the toolbar when there's no focus.
        Assert.False(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Paste"));

        // Can show the toolbar when focused even though there's no text.
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.Pump();
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        // Find the FadeTransition in the toolbar and expect that it has not been
        // disposed.
        FadeTransition fadeTransition = Find.ByType<FadeTransition>().Evaluate().Select(
            element => (FadeTransition)element.Widget).First(
            fadeTransition => fadeTransition.Child is CompositedTransformFollower);
        Assert.DoesNotContain("DISPOSED", fadeTransition.ToString()!);

        // Turn off interactive selection and change the text, which triggers the
        // toolbar to be disposed.
        setState(() => enableInteractiveSelection = false);
        tester.Pump();
        tester.EnterText(Find.ByType<EditableText>(), "abc");
        tester.Pump();

        Assert.Contains("DISPOSED", fadeTransition.ToString()!);
    }

    [Fact(DisplayName = "EditableText does not leak animation controllers")]
    public void EditableTextDoesNotLeakAnimationControllers()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true)));

        Assert.True(_focusNode.HasPrimaryFocus);
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));

        // Start the cursor blink opacity animation controller.
        // _kCursorBlinkWaitForStart
        tester.Pump(TimeSpan.FromMilliseconds(150));
        // _kCursorBlinkHalfPeriod
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Start the floating cursor reset animation controller.
        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.End,
            offset: Offset.Zero));

        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);

        tester.PumpWidget(new SizedBox());
        Assert.False(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "Floating cursor affinity")]
    public void FloatingCursorAffinity()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var key = new LabeledGlobalKey<State>(null);
        // Set it up so that there will be word-wrap.
        _controller.Text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz";

        tester.PumpWidget(new MaterialApp(home: new Center(child: new ConstrainedBox(
            constraints: new BoxConstraints(MaxWidth: 500.0),
            child: new EditableText(
                key: key,
                autofocus: true,
                maxLines: 2,
                controller: _controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: MaterialColors.Blue,
                backgroundCursorColor: MaterialColors.Grey,
                cursorOpacityAnimates: true)))));

        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Select after the first word, with default affinity (downstream).
        _controller.Selection = TextSelection.Collapsed(offset: 27);
        tester.Pump();
        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The floating cursor should be drawn at the end of the first line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(0.5, 15.0, 3.0, 12.0), Radius.Circular(1.0))));

        // Select after the first word, with upstream affinity.
        _controller.Selection = TextSelection.Collapsed(offset: 27, affinity: TextAffinity.Upstream);
        tester.Pump();

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The floating cursor should be drawn at the beginning of the second line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(378.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        EditableText.DebugDeterministicCursor = false;
    }

    [Fact(DisplayName = "Floating cursor ending with selection")]
    public void FloatingCursorEndingWithSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var key = new LabeledGlobalKey<State>(null);
        SelectionChangedCause? lastSelectionChangedCause = null;
        _controller.Text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ\n" + "1234567890";
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: key,
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            onSelectionChanged: (selection, cause) => lastSelectionChangedCause = cause,
            maxLines: 2)));

        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The cursor should be drawn at the start of the line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(0.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(50.0, 0.0)));
        tester.Pump();

        // The cursor should be drawn somewhere in the middle of the line
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(50.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.End,
            offset: Offset.Zero));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(125));
        // Floating cursor has an end animation.
        // Selection should be updated based on the floating cursor location.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(4, _controller.Selection.BaseOffset);
        Assert.Equal(SelectionChangedCause.ForcePress, lastSelectionChangedCause);
        lastSelectionChangedCause = null;

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The cursor should be drawn near to the previous position.
        // It's different because it's snapped to exactly between characters.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(56.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-56.0, 0.0)));
        tester.Pump();

        // The cursor should be drawn at the start of the line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(0.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        // Simulate UIKit setting the selection using keyboard selection.
        state.UpdateEditingValue(state.CurrentTextEditingValue.CopyWith(selection: new TextSelection(
            BaseOffset: 0,
            ExtentOffset: 4)));
        tester.Pump();

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.End,
            offset: Offset.Zero));
        tester.Pump();

        // Selection should not be changed since it wasn't previously collapsed.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
        Assert.Equal(4, _controller.Selection.ExtentOffset);
        Assert.Equal(SelectionChangedCause.ForcePress, lastSelectionChangedCause);
        lastSelectionChangedCause = null;

        // Now test using keyboard selection in a forwards direction.
        state.UpdateEditingValue(state.CurrentTextEditingValue.CopyWith(selection: TextSelection.Collapsed(
            offset: 0)));
        tester.Pump();
        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The cursor should be drawn in the same (start) position.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(0.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(56.0, 0.0)));
        tester.Pump();

        // The cursor should be drawn somewhere in the middle of the line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(56.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        // Simulate UIKit setting the selection using keyboard selection.
        state.UpdateEditingValue(state.CurrentTextEditingValue.CopyWith(selection: new TextSelection(
            BaseOffset: 0,
            ExtentOffset: 4)));
        tester.Pump();

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.End,
            offset: Offset.Zero));
        tester.Pump();

        // Selection should not be changed since it wasn't previously collapsed.
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
        Assert.Equal(4, _controller.Selection.ExtentOffset);
        Assert.Equal(SelectionChangedCause.ForcePress, lastSelectionChangedCause);
        lastSelectionChangedCause = null;

        // Test that the affinity is updated in case the floating cursor ends at the same offset.
        // Put the selection at the beginning of the second line.
        state.UpdateEditingValue(state.CurrentTextEditingValue.CopyWith(selection: TextSelection.Collapsed(
            offset: 27)));
        tester.Pump();

        // Now test using keyboard selection in a forwards direction.
        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero));
        tester.Pump();

        // The cursor should be drawn at the start of the second line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(0.5, 15.0, 3.0, 12.0), Radius.Circular(1.0))));

        // Move the cursor to the end of the first line.
        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(9999.0, -14.0)));
        tester.Pump();

        // The cursor should be drawn at the end of the first line.
        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(800.5, 1.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.End,
            offset: Offset.Zero));
        tester.Pump();

        // Selection should be changed as it was previously collapsed.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(27, _controller.Selection.BaseOffset);
        Assert.Equal(27, _controller.Selection.ExtentOffset);
        Assert.Equal(SelectionChangedCause.ForcePress, lastSelectionChangedCause);
        lastSelectionChangedCause = null;

        EditableText.DebugDeterministicCursor = false;
    }

    private static readonly string Text = string.Join(
        "\n",
        Enumerable.Range(0, 64).Select((int index) => index).ToList());

    private readonly TextEditingController _selectionChangedScrollIntoViewController = new TextEditingController(
        text: Text);

    private readonly ScrollController _scrollController = new ScrollController();

    private double _maxScrollExtent;

    private void SelectionChangedScrollIntoViewTearDownAll()
    {
        _selectionChangedScrollIntoViewController.Dispose();
        _scrollController.Dispose();
    }

    private void ResetSelectionAndScrollOffset(FrameworkDartTester tester, bool setMaxScrollExtent)
    {
        _selectionChangedScrollIntoViewController.Value = _selectionChangedScrollIntoViewController.Value.CopyWith(
            text: Text,
            selection: _selectionChangedScrollIntoViewController.Selection.CopyWith(baseOffset: 0, extentOffset: 1));
        tester.Pump();
        double targetOffset = setMaxScrollExtent ? _scrollController.Position.MaxScrollExtent : 0.0;
        _scrollController.JumpTo(targetOffset);
        tester.PumpAndSettle();
        _maxScrollExtent = _scrollController.Position.MaxScrollExtent;
        Assert.Equal(targetOffset, _scrollController.Offset);
    }

    private ITextSelectionDelegate PumpLongScrollableText(FrameworkDartTester tester)
    {
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SizedBox(
            height: 32.0,
            child: new EditableText(
                key: key,
                focusNode: _focusNode,
                style: Typography.Material2018().Black.TitleMedium!,
                cursorColor: MaterialColors.Blue,
                backgroundCursorColor: MaterialColors.Grey,
                controller: _selectionChangedScrollIntoViewController,
                scrollController: _scrollController,
                maxLines: 2))))));

        // Populate [maxScrollExtent].
        ResetSelectionAndScrollOffset(tester, setMaxScrollExtent: false);
        return key.CurrentState!;
    }

    [Theory(DisplayName =
        "Selection changed scroll into view SelectAll toolbar action will not set max scroll on designated platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SelectAllToolbarActionWillNotSetMaxScrollOnDesignatedPlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.AddTearDown(SelectionChangedScrollIntoViewTearDownAll);
        ITextSelectionDelegate textSelectionDelegate = PumpLongScrollableText(tester);

        ResetSelectionAndScrollOffset(tester, setMaxScrollExtent: false);
        textSelectionDelegate.SelectAll(SelectionChangedCause.Toolbar);
        tester.Pump();
        Assert.Equal(0.0, _scrollController.Offset);
    }

    [Fact(DisplayName = "Should not scroll on paste if caret already visible")]
    public void ShouldNotScrollOnPasteIfCaretAlreadyVisible()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/96658.
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        _controller.Text = $"Lorem ipsum please paste here: \n{string.Concat(Enumerable.Repeat(".\n", 50))}";

        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Square(
            dimension: 600.0,
            child: new EditableText(
                controller: _controller,
                scrollController: scrollController,
                focusNode: _focusNode,
                maxLines: null,
                style: new TextStyle(FontSize: 36.0),
                backgroundCursorColor: MaterialColors.Grey,
                cursorColor: CursorColor)))));

        Clipboard.SetData(new ClipboardData(text: "Fairly long text to be pasted")).Await();
        _focusNode.RequestFocus();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.Equal(0.0, scrollController.Offset);

        _controller.Selection = TextSelection.Collapsed(offset: 31);
        state.PasteText(SelectionChangedCause.Toolbar);
        tester.PumpAndSettle();

        // No scroll should happen as the caret is in the viewport all the time.
        Assert.Equal(0.0, scrollController.Offset);
    }

    [Fact(DisplayName = "Autofill enabled by default")]
    public void AutofillEnabledByDefault()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true)));

        Assert.True(_focusNode.HasFocus);
        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall("TextInput.requestAutofill"));
    }

    [Fact(DisplayName = "Autofill can be disabled")]
    public void AutofillCanBeDisabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.True(_focusNode.HasFocus);
        Assert.DoesNotContain(tester.TestTextInput.Log, MatchesMethodCall("TextInput.requestAutofill"));
    }

    private static void SendUndoRedo(FrameworkDartTester tester, bool redo = false)
    {
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyZ],
            shortcutModifier: true,
            shift: redo,
            targetPlatform: PlatformDefaults.TargetPlatform);
    }

    private static void SendUndo(FrameworkDartTester tester) => SendUndoRedo(tester);

    private static void SendRedo(FrameworkDartTester tester) => SendUndoRedo(tester, true);

    private static TextEditingValue EmptyComposingOnAndroid(TextEditingValue value)
    {
        if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
        {
            return value.CopyWith(composing: TextRange.Empty);
        }
        return value;
    }

    private Widget TextEditingHistoryBoilerplate()
    {
        return new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null));
    }

    private static void WaitForThrottling(FrameworkDartTester tester)
    {
        tester.Pump(TimeSpan.FromMilliseconds(500));
    }

    private TextEditingValue _emptyTextCollapsed = new TextEditingValue(selection: TextSelection.Collapsed(offset: 0));

    private const string TextA = "A";

    private const string TextAB = "AB";

    private const string TextAC = "AC";

    private TextEditingValue _textACollapsedAtEnd = new TextEditingValue(
        text: TextA,
        selection: TextSelection.Collapsed(offset: TextA.Length));

    private TextEditingValue _textASelected = new TextEditingValue(
        text: TextA,
        selection: new TextSelection(BaseOffset: 0, ExtentOffset: TextA.Length));

    private TextEditingValue _textABCollapsedAtEnd = new TextEditingValue(
        text: TextAB,
        selection: TextSelection.Collapsed(offset: TextAB.Length));

    private TextEditingValue _textACCollapsedAtEnd = new TextEditingValue(
        text: TextAC,
        selection: TextSelection.Collapsed(offset: TextAC.Length));

    private static bool IsDesktop()
    {
        return PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Windows
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux;
    }

    [Theory(DisplayName = "TextEditingHistory Should have no effect on an empty and non-focused field")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShouldHaveNoEffectOnAnEmptyAndNonFocusedField(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());
        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        // Undo/redo have no effect on an empty field that has never been edited.
        SendUndo(tester);
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        SendRedo(tester);
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        tester.Pump();
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Should have no effect on an empty and focused field")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShouldHaveNoEffectOnAnEmptyAndFocusedField(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());
        WaitForThrottling(tester);
        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        Assert.Equal(_emptyTextCollapsed, _controller.Value);
        WaitForThrottling(tester);

        // Undo/redo should have no effect. The field is focused and the value has
        // changed, but the text remains empty.
        SendUndo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        SendRedo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Can undo/redo a single insertion")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUndoRedoASingleInsertion(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        WaitForThrottling(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // First insertion.
        tester.EnterText(Find.ByType<EditableText>(), TextA);
        WaitForThrottling(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // A redo before any undo has no effect.
        SendRedo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Can undo a single insertion.
        SendUndo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // A second undo has no effect.
        SendUndo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // Can redo a single insertion.
        SendRedo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // A second redo has no effect.
        SendRedo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Can undo/redo multiple insertions")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanUndoRedoMultipleInsertions(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        WaitForThrottling(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // First insertion.
        tester.EnterText(Find.ByType<EditableText>(), TextA);
        WaitForThrottling(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Second insertion.
        tester.EnterText(Find.ByType<EditableText>(), TextAB);
        WaitForThrottling(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Undo the first insertion.
        SendUndo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Undo the second insertion.
        SendUndo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // Redo the second insertion.
        SendRedo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Redo the first insertion.
        SendRedo(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Can undo as intented when adding a delay between undos")]
    [InlineData(TargetPlatform.Android)]
    public void CanUndoAsIntentedWhenAddingADelayBetweenUndos(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        WaitForThrottling(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        var composingStep1 = new TextEditingValue(
            text: "1 ni",
            composing: new TextRange(Start: 2, End: 4),
            selection: TextSelection.Collapsed(offset: 4));

        var composingStep2 = new TextEditingValue(
            text: "1 nihao",
            composing: new TextRange(Start: 2, End: 7),
            selection: TextSelection.Collapsed(offset: 7));

        var composingStep3 = new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4));

        // Enter some composing text.
        state.UserUpdateTextEditingValue(composingStep1, SelectionChangedCause.Keyboard);
        WaitForThrottling(tester);

        state.UserUpdateTextEditingValue(composingStep2, SelectionChangedCause.Keyboard);
        WaitForThrottling(tester);

        state.UserUpdateTextEditingValue(composingStep3, SelectionChangedCause.Keyboard);
        WaitForThrottling(tester);

        // Undo first insertion.
        SendUndo(tester);
        Assert.Equal(EmptyComposingOnAndroid(composingStep2), _controller.Value);

        // Waiting for the throttling between undos should have no effect.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Undo second insertion.
        SendUndo(tester);
        Assert.Equal(EmptyComposingOnAndroid(composingStep1), _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Cursor does not jump after undo")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CursorDoesNotJumpAfterUndo(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Initialize the controller with a non empty text.
        _controller.Text = TextA;
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        WaitForThrottling(tester);
        Assert.Equal(IsDesktop() ? _textASelected : _textACollapsedAtEnd, _controller.Value);

        // Insert some text.
        tester.EnterText(Find.ByType<EditableText>(), TextAB);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Undo the insertion without waiting for the throttling delay.
        SendUndo(tester);
        Assert.True(_controller.Value.Selection.IsValid);
        Assert.Equal(IsDesktop() ? _textASelected : _textACollapsedAtEnd, _controller.Value);
    }

    [Theory(DisplayName =
        "TextEditingHistory Initial value is recorded when an undo is received just after getting the focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void InitialValueIsRecordedWhenAnUndoIsReceivedJustAfterGettingTheFocus(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Initialize the controller with a non empty text.
        _controller.Text = TextA;
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and do not wait for throttling delay before calling undo.
        _focusNode.RequestFocus();
        tester.Pump();
        SendUndo(tester);
        WaitForThrottling(tester);
        Assert.Equal(IsDesktop() ? _textASelected : _textACollapsedAtEnd, _controller.Value);

        // Insert some text.
        tester.EnterText(Find.ByType<EditableText>(), TextAB);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Undo the insertion.
        SendUndo(tester);

        // Initial text should have been recorded and restored.
        Assert.Equal(IsDesktop() ? _textASelected : _textACollapsedAtEnd, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory Can make changes in the middle of the history")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanMakeChangesInTheMiddleOfTheHistory(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(TextEditingHistoryBoilerplate());

        // Focus the field and wait for throttling delay to get the initial
        // state saved in text editing history.
        _focusNode.RequestFocus();
        tester.Pump();
        WaitForThrottling(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // First insertion.
        tester.EnterText(Find.ByType<EditableText>(), TextA);
        WaitForThrottling(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Second insertion.
        tester.EnterText(Find.ByType<EditableText>(), TextAC);
        WaitForThrottling(tester);
        Assert.Equal(_textACCollapsedAtEnd, _controller.Value);

        // Undo and make a change.
        SendUndo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);
        tester.EnterText(Find.ByType<EditableText>(), TextAB);
        WaitForThrottling(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Try a redo, state should not change because of the previous undo.
        SendRedo(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Trying again will have no effect.
        SendRedo(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);

        // Undo should restore state as it was before second insertion.
        SendUndo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);

        // Another undo will restore state as before first insertion.
        SendUndo(tester);
        Assert.Equal(_emptyTextCollapsed, _controller.Value);

        // Redo all changes.
        SendRedo(tester);
        Assert.Equal(_textACollapsedAtEnd, _controller.Value);
        SendRedo(tester);
        Assert.Equal(_textABCollapsedAtEnd, _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory inside EditableText, duplicate changes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void InsideEditableTextDuplicateChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        _focusNode.RequestFocus();
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        tester.Pump();
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        // Wait for the throttling.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.EnterText(Find.ByType<EditableText>(), "1");
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Can undo/redo a single insertion.
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);

        // Changes that result in the same state won't be saved on the undo stack.
        tester.EnterText(Find.ByType<EditableText>(), "12");
        Assert.Equal(
            new TextEditingValue(text: "12", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        tester.EnterText(Find.ByType<EditableText>(), "1");
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory inside EditableText, autofocus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void InsideEditableTextAutofocus(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        tester.Pump();
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        // Wait for the throttling.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.EnterText(Find.ByType<EditableText>(), "1");
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1", selection: TextSelection.Collapsed(offset: 1)),
            _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory does not save composing changes (except Android)")]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void DoesNotSaveComposingChangesExceptAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        _focusNode.RequestFocus();
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        tester.Pump();
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        // Wait for the throttling.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some regular non-composing text that is undoable.
        tester.EnterText(Find.ByType<EditableText>(), "1 ");
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some composing text.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UserUpdateTextEditingValue(
            new TextEditingValue(
                text: "1 ni",
                composing: new TextRange(Start: 2, End: 4),
                selection: TextSelection.Collapsed(offset: 4)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some more composing text.
        state.UserUpdateTextEditingValue(
            new TextEditingValue(
                text: "1 nihao",
                composing: new TextRange(Start: 2, End: 7),
                selection: TextSelection.Collapsed(offset: 7)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Commit the composing text.
        state.UserUpdateTextEditingValue(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);

        // Undo/redo ignores the composing changes.
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);

        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);

        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory does save composing changes on Android")]
    [InlineData(TargetPlatform.Android)]
    public void DoesSaveComposingChangesOnAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        _focusNode.RequestFocus();
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        tester.Pump();
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        // Wait for the throttling.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some regular non-composing text that is undoable.
        tester.EnterText(Find.ByType<EditableText>(), "1 ");
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some composing text.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UserUpdateTextEditingValue(
            new TextEditingValue(
                text: "1 ni",
                composing: new TextRange(Start: 2, End: 4),
                selection: TextSelection.Collapsed(offset: 4)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some more composing text.
        state.UserUpdateTextEditingValue(
            new TextEditingValue(
                text: "1 nihao",
                composing: new TextRange(Start: 2, End: 7),
                selection: TextSelection.Collapsed(offset: 7)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Commit the composing text.
        state.UserUpdateTextEditingValue(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);

        // Undo/redo includes the composing changes.
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 nihao", selection: TextSelection.Collapsed(offset: 7)),
            _controller.Value);

        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ni", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);

        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ni", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 nihao", selection: TextSelection.Collapsed(offset: 7)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);

        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 nihao", selection: TextSelection.Collapsed(offset: 7)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ni", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ni", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 nihao", selection: TextSelection.Collapsed(offset: 7)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 你好", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
    }

    [Theory(DisplayName = "TextEditingHistory saves right up to composing change even when throttled")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SavesRightUpToComposingChangeEvenWhenThrottled(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        Assert.Equal(TextEditingValue.Empty, _controller.Value);

        _focusNode.RequestFocus();
        Assert.Equal(TextEditingValue.Empty, _controller.Value);
        tester.Pump();
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        // Wait for the throttling.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some regular non-composing text that is undoable.
        tester.EnterText(Find.ByType<EditableText>(), "1 ");
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Enter some regular non-composing text and then immediately enter some
        // composing text.
        tester.EnterText(Find.ByType<EditableText>(), "1 2 ");
        Assert.Equal(
            new TextEditingValue(text: "1 2 ", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UserUpdateTextEditingValue(
            new TextEditingValue(
                text: "1 2 ni",
                composing: new TextRange(Start: 4, End: 6),
                selection: TextSelection.Collapsed(offset: 6)),
            SelectionChangedCause.Keyboard);
        Assert.Equal(
            new TextEditingValue(
                text: "1 2 ni",
                composing: new TextRange(Start: 4, End: 6),
                selection: TextSelection.Collapsed(offset: 6)),
            _controller.Value);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Commit the composing text.
        state.UserUpdateTextEditingValue(
            new TextEditingValue(text: "1 2 你", selection: TextSelection.Collapsed(offset: 5)),
            SelectionChangedCause.Keyboard);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            new TextEditingValue(text: "1 2 你", selection: TextSelection.Collapsed(offset: 5)),
            _controller.Value);

        // Undo/redo still gets the second non-composing change.
        SendUndo(tester);
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            {
                Assert.Equal(
                    EmptyComposingOnAndroid(new TextEditingValue(
                        text: "1 2 ni",
                        composing: new TextRange(Start: 4, End: 6),
                        selection: TextSelection.Collapsed(offset: 6))),
                    _controller.Value);
                break;
            }
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(
                    new TextEditingValue(text: "1 2 ", selection: TextSelection.Collapsed(offset: 4)),
                    _controller.Value);
                break;
            }
        }
        SendUndo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);
        SendUndo(tester);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), _controller.Value);

        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 ", selection: TextSelection.Collapsed(offset: 2)),
            _controller.Value);
        SendRedo(tester);
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            {
                Assert.Equal(
                    EmptyComposingOnAndroid(new TextEditingValue(
                        text: "1 2 ni",
                        composing: new TextRange(Start: 4, End: 6),
                        selection: TextSelection.Collapsed(offset: 6))),
                    _controller.Value);
                break;
            }
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Equal(
                    new TextEditingValue(text: "1 2 ", selection: TextSelection.Collapsed(offset: 4)),
                    _controller.Value);
                break;
            }
        }
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 2 你", selection: TextSelection.Collapsed(offset: 5)),
            _controller.Value);
        SendRedo(tester);
        Assert.Equal(
            new TextEditingValue(text: "1 2 你", selection: TextSelection.Collapsed(offset: 5)),
            _controller.Value);
    }

    [Fact(DisplayName = "pasting with the keyboard collapses the selection and places it after the pasted content")]
    public void PastingWithTheKeyboardCollapsesTheSelectionAndPlacesItAfterThePastedContent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        void TestPasteSelection(FrameworkDartTester tester, VoidFutureCallback paste)
        {
            var controller = new TextEditingController();
            tester.AddTearDown(() => controller.Dispose());

            tester.PumpWidget(new MaterialApp(home: new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                selectionControls: MaterialTextSelectionControls.Instance)));

            tester.Pump();
            Assert.Equal("", controller.Text);

            tester.EnterText(Find.ByType<EditableText>(), "12345");
            Assert.Equal(
                new TextEditingValue(text: "12345", selection: TextSelection.Collapsed(offset: 5)),
                controller.Value);

            TextFieldDartTestBase.SendKeys(
                tester,
                [
                    LogicalKeyboardKey.ArrowLeft,
                    LogicalKeyboardKey.ArrowLeft,
                    LogicalKeyboardKey.ArrowLeft,
                    LogicalKeyboardKey.ArrowLeft,
                    LogicalKeyboardKey.ArrowLeft,
                ],
                shift: true,
                targetPlatform: PlatformDefaults.TargetPlatform);

            Assert.Equal(
                new TextEditingValue(text: "12345", selection: new TextSelection(BaseOffset: 5, ExtentOffset: 0)),
                controller.Value);

            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.KeyC],
                shortcutModifier: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(
                new TextEditingValue(text: "12345", selection: new TextSelection(BaseOffset: 5, ExtentOffset: 0)),
                controller.Value);

            // Pasting content of equal length, reversed selection.
            paste();
            Assert.Equal(
                new TextEditingValue(text: "12345", selection: TextSelection.Collapsed(offset: 5)),
                controller.Value);

            // Pasting content of longer length, forward selection.
            TextFieldDartTestBase.SendKeys(
                tester, [LogicalKeyboardKey.ArrowLeft], targetPlatform: PlatformDefaults.TargetPlatform);
            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.ArrowRight],
                shift: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(
                new TextEditingValue(text: "12345", selection: new TextSelection(BaseOffset: 4, ExtentOffset: 5)),
                controller.Value);
            paste();
            Assert.Equal(
                new TextEditingValue(text: "123412345", selection: TextSelection.Collapsed(offset: 9)),
                controller.Value);

            // Pasting content of shorter length, forward selection.
            TextFieldDartTestBase.SendKeys(
                tester,
                [LogicalKeyboardKey.KeyA],
                shortcutModifier: true,
                targetPlatform: PlatformDefaults.TargetPlatform);
            Assert.Equal(
                new TextEditingValue(text: "123412345", selection: new TextSelection(BaseOffset: 0, ExtentOffset: 9)),
                controller.Value);
            paste();
            // Pump to allow postFrameCallbacks to finish before dispose.
            tester.Pump();
            Assert.Equal(
                new TextEditingValue(text: "12345", selection: TextSelection.Collapsed(offset: 5)),
                controller.Value);
        }

        // Test pasting with the keyboard.
        TestPasteSelection(
            tester,
            () =>
            {
                TextFieldDartTestBase.SendKeys(
                    tester,
                    [LogicalKeyboardKey.KeyV],
                    shortcutModifier: true,
                    targetPlatform: PlatformDefaults.TargetPlatform);
                return Task.CompletedTask;
            });

        // Test pasting with the toolbar.
        TestPasteSelection(
            tester,
            () =>
            {
                EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
                    Find.ByType<EditableText>());
                Assert.True(state.ShowToolbar());
                tester.PumpAndSettle();
                Finds.OneWidget(Find.Text("Paste"));
                tester.Tap(Find.Text("Paste"));
                return Task.CompletedTask;
            });
    }

    [Fact(DisplayName = "EditableText consumes ActivateIntent and ButtonActivateIntent")]
    public void EditableTextConsumesActivateIntentAndButtonActivateIntent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool receivedIntent = false;
        tester.PumpWidget(new MaterialApp(home: new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(ActivateIntent)] = new CallbackAction<ActivateIntent>(onInvoke: _ =>
                {
                    receivedIntent = true;
                    return null;
                }),
                [typeof(ButtonActivateIntent)] = new CallbackAction<ActivateIntent>(onInvoke: _ =>
                {
                    receivedIntent = true;
                    return null;
                }),
            },
            child: new EditableText(
                autofocus: true,
                backgroundCursorColor: MaterialColors.Blue,
                controller: _controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor))));

        tester.Pump();
        Assert.True(_focusNode.HasFocus);

        // ActivateIntent, which is triggered by space and enter in WidgetsApp, is
        // consumed by EditableText so that the space/enter reach the IME.
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.Pump();
        Assert.False(receivedIntent);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.False(receivedIntent);
    }

    [Fact(DisplayName = "can paste and remove field")]
    public void CanPasteAndRemoveField()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "text";
        StateSetter setState = null!;
        bool showField = true;
        var controls = new CustomTextSelectionControls(onPaste: () => setState(() => showField = false));
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            if (!showField)
            {
                return new Placeholder();
            }
            return new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                selectionControls: controls);
        })));

        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        tester.LongPress(Find.ByType<EditableText>());
        tester.Pump();
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        tester.Tap(Find.Text("Paste"));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "can cut and remove field")]
    public void CanCutAndRemoveField()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "text";
        StateSetter setState = null!;
        bool showField = true;
        var controls = new CustomTextSelectionControls(onCut: () => setState(() => showField = false));
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            if (!showField)
            {
                return new Placeholder();
            }
            return new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                selectionControls: controls);
        })));

        tester.Tap(Find.ByType<EditableText>());
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 2));
        state.RenderEditableObject.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.Pump();
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));

        tester.Tap(Find.Text("Cut"));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "Mac document shortcuts ctrl-A/E")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CtrlAE(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyE);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 19, affinity: TextAffinity.Upstream), _controller.Selection);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Mac document shortcuts ctrl-F/B")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CtrlFB(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyF);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(1, _controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyB);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Mac document shortcuts ctrl-N/P")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CtrlNP(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyN);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(20, _controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyP);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();

        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
    }

    private static void CtrlT(FrameworkDartTester tester)
    {
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyT);
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlLeft);
        tester.Pump();
    }

    [Theory(DisplayName = "Mac document shortcuts ctrl-T to transpose with normal characters")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void WithNormalCharacters(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);

        _controller.Text = TestText;
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        // ctrl-T does nothing at the start of the field.
        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        _controller.Selection = new TextSelection(BaseOffset: 1, ExtentOffset: 4);
        tester.Pump();
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(1, _controller.Selection.BaseOffset);
        Assert.Equal(4, _controller.Selection.ExtentOffset);

        // ctrl-T does nothing when the selection isn't collapsed.
        CtrlT(tester);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(1, _controller.Selection.BaseOffset);
        Assert.Equal(4, _controller.Selection.ExtentOffset);

        _controller.Selection = TextSelection.Collapsed(offset: 5);
        tester.Pump();
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(5, _controller.Selection.BaseOffset);

        // ctrl-T swaps the previous and next characters when they exist.
        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(6, _controller.Selection.BaseOffset);
        Assert.Equal("Now si the time for", _controller.Text[0..19]);

        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(7, _controller.Selection.BaseOffset);
        Assert.Equal("Now s ithe time for", _controller.Text[0..19]);

        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(8, _controller.Selection.BaseOffset);
        Assert.Equal("Now s tihe time for", _controller.Text[0..19]);

        _controller.Selection = TextSelection.Collapsed(offset: _controller.Text.Length);
        tester.Pump();
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(_controller.Text.Length, _controller.Selection.BaseOffset);
        Assert.Equal("of their country.", _controller.Text[55..72]);

        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(_controller.Text.Length, _controller.Selection.BaseOffset);
        Assert.Equal("of their countr.y", _controller.Text[55..72]);
    }

    [Theory(DisplayName = "Mac document shortcuts ctrl-T to transpose with extended grapheme clusters")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void WithExtendedGraphemeClusters(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);

        // One extended grapheme cluster of length 8 and one surrogate pair of
        // length 2.
        _controller.Text = "👨\u200d👩\u200d👦😆";
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 0, Affinity: TextAffinity.Upstream);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    selectionControls: MaterialTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right)))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);

        // ctrl-T does nothing at the start of the field.
        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(0, _controller.Selection.BaseOffset);
        Assert.Equal("👨\u200d👩\u200d👦😆", _controller.Text);

        _controller.Selection = new TextSelection(BaseOffset: 8, ExtentOffset: 10);
        tester.Pump();
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(8, _controller.Selection.BaseOffset);
        Assert.Equal(10, _controller.Selection.ExtentOffset);

        // ctrl-T does nothing when the selection isn't collapsed.
        CtrlT(tester);
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(8, _controller.Selection.BaseOffset);
        Assert.Equal(10, _controller.Selection.ExtentOffset);
        Assert.Equal("👨\u200d👩\u200d👦😆", _controller.Text);

        _controller.Selection = TextSelection.Collapsed(offset: 8);
        tester.Pump();
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(8, _controller.Selection.BaseOffset);

        // ctrl-T swaps the previous and next characters when they exist.
        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(10, _controller.Selection.BaseOffset);
        Assert.Equal("😆👨\u200d👩\u200d👦", _controller.Text);

        CtrlT(tester);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(10, _controller.Selection.BaseOffset);
        Assert.Equal("👨\u200d👩\u200d👦😆", _controller.Text);
    }

    [Fact(DisplayName = "contextMenuBuilder is used in place of the default text selection toolbar")]
    public void ContextMenuBuilderIsUsedInPlaceOfTheDefaultTextSelectionToolbar()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new EditableText(
                    maxLines: 10,
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    keyboardType: TextInputType.Text,
                    textAlign: TextAlign.Right,
                    selectionControls: MaterialTextSelectionHandleControls.Instance,
                    contextMenuBuilder: (context, editableTextState) => new SizedBox(
                        key: key,
                        width: 10.0,
                        height: 10.0))))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Finds.Nothing(Find.ByKey(key));

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(key));
    }

    [Fact(DisplayName = "contextMenuBuilder can be updated to display a new menu")]
    public void ContextMenuBuilderCanBeUpdatedToDisplayANewMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/142077.
        StateSetter setState = null!;
        var keyOne = new LabeledGlobalKey<State>(null);
        var keyTwo = new LabeledGlobalKey<State>(null);
        var key = keyOne;

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new StatefulBuilder(builder: (context, localSetState) =>
                {
                    setState = localSetState;
                    return new EditableText(
                        maxLines: 10,
                        controller: _controller,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        keyboardType: TextInputType.Text,
                        textAlign: TextAlign.Right,
                        selectionControls: MaterialTextSelectionHandleControls.Instance,
                        contextMenuBuilder: (context, editableTextState) => new SizedBox(
                            key: key,
                            width: 10.0,
                            height: 10.0));
                })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Finds.Nothing(Find.ByKey(keyOne));
        Finds.Nothing(Find.ByKey(keyTwo));

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(keyOne));
        Finds.Nothing(Find.ByKey(keyTwo));

        setState(() => key = keyTwo);
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(keyOne));
        Finds.OneWidget(Find.ByKey(keyTwo));
    }

    [Fact(DisplayName = "contextMenuBuilder can be updated with inline lambda without crash")]
    public void ContextMenuBuilderCanBeUpdatedWithInlineLambdaWithoutCrash()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/155514.
        StateSetter setState = null!;
        int buildCount = 0;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return new TestTextField(
                autofocus: true,
                contextMenuBuilder: (context, editableTextState) =>
                {
                    buildCount++;
                    return new EditableTextStatefulMenu(value: buildCount);
                });
        })));

        tester.Pump();

        Finder textFinder = Find.ByType<EditableText>();
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Initial: 1, Current: 1"));

        // First rebuild: the inline lambda produces a new function reference.
        // With the fix the entry is updated in-place and initState is never
        // called again.
        setState(() => { });

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Initial: 1, Current: 2"));
    }

    [Fact(DisplayName = "selectionControls can be updated")]
    public void SelectionControlsCanBeUpdated()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/142077.
        _controller.Text = "test";
        StateSetter setState = null!;
        TextSelectionControls selectionControls = MaterialTextSelectionControls.Instance;

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new StatefulBuilder(builder: (context, localSetState) =>
                {
                    setState = localSetState;
                    return new EditableText(
                        maxLines: 10,
                        controller: _controller,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        keyboardType: TextInputType.Text,
                        textAlign: TextAlign.Right,
                        selectionControls: selectionControls);
                })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        Finder materialHandleFinder = Find.ByWidgetPredicate(widget =>
        {
            if (widget.GetType() != typeof(CustomPaint))
            {
                return false;
            }
            var customPaint = (CustomPaint)widget;
            return customPaint.Painter?.GetType().Name == "TextSelectionHandlePainter";
        });
        Finder cupertinoHandleFinder = Find.ByWidgetPredicate(widget =>
        {
            if (widget.GetType() != typeof(CustomPaint))
            {
                return false;
            }
            var customPaint = (CustomPaint)widget;
            return customPaint.Painter?.GetType().Name == "CupertinoTextSelectionHandlePainter";
        });
        Finds.OneWidget(materialHandleFinder);
        Finds.Nothing(cupertinoHandleFinder);

        // Long-press to select the text because Cupertino doesn't show a selection
        // handle when the selection is collapsed.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.NWidgets(materialHandleFinder, 2);
        Finds.Nothing(cupertinoHandleFinder);

        setState(() => selectionControls = CupertinoTextSelectionControls.Instance);
        tester.PumpAndSettle();

        Finds.Nothing(materialHandleFinder);
        Finds.NWidgets(cupertinoHandleFinder, 2);
    }

    [Fact(DisplayName = "magnifierConfiguration can be updated to display a new magnifier")]
    public void MagnifierConfigurationCanBeUpdatedToDisplayANewMagnifier()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/142077.
        StateSetter setState = null!;
        var keyOne = new LabeledGlobalKey<State>(null);
        var keyTwo = new LabeledGlobalKey<State>(null);
        var key = keyOne;

        var magnifierConfiguration =
            new TextMagnifierConfiguration(magnifierBuilder: (context, controller, info) => new Placeholder(
            key: key));

        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400.0,
                child: new StatefulBuilder(builder: (context, localSetState) =>
                {
                    setState = localSetState;
                    return new EditableText(
                        maxLines: 10,
                        controller: _controller,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        keyboardType: TextInputType.Text,
                        textAlign: TextAlign.Right,
                        selectionControls: MaterialTextSelectionHandleControls.Instance,
                        magnifierConfiguration: magnifierConfiguration);
                })))));

        tester.Pump();
        // Wait for autofocus to take effect.
        void CheckMagnifierKey(Key testKey)
        {
            EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
            BuildContext context = tester.FirstElement(Find.ByType<EditableText>());
            var magnifierInfo = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
            tester.AddTearDown(() => magnifierInfo.Dispose());
            Assert.Same(
                testKey,
                editableText.MagnifierConfiguration.MagnifierBuilder(
                    context,
                    new MagnifierController(),
                    magnifierInfo)!.Key);
        }

        CheckMagnifierKey(keyOne);

        setState(() => key = keyTwo);
        tester.PumpAndSettle();

        CheckMagnifierKey(keyTwo);
    }

    [Fact(DisplayName = "Spell check Spell check configured properly when spell check disabled by default")]
    public void SpellCheckConfiguredProperlyWhenSpellCheckDisabledByDefault()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: EditableText.AutofillDisabled)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
    }

    [Fact(DisplayName = "Spell check Spell check configured properly when spell check disabled manually")]
    public void SpellCheckConfiguredProperlyWhenSpellCheckDisabledManually()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: SpellCheckConfiguration.Disabled)));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
    }

    [DebugOnlyFact(DisplayName =
        "Spell check Error thrown when spell check configuration defined without specifying misspelled text style")]
    public void ErrorThrownWhenSpellCheckConfigurationDefinedWithoutSpecifyingMisspelledTextStyl()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "A";

        Assert.ThrowsAny<AssertionError>(() => new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration()));
    }

    [Fact(DisplayName =
        "Spell check Spell check configured properly when spell check enabled without specified spell check "
        + "service and native spell check service defined")]
    public void SpellCheckConfiguredProperlyWhenSpellCheckEnabledWithoutSpecifiedSpellCheckServi()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(state.SpellCheckEnabled);
        Assert.Equal(typeof(DefaultSpellCheckService), state.SpellCheckConfiguration.SpellCheckService!.GetType());
        tester.Binding.PlatformDispatcher.ClearNativeSpellCheckServiceDefined();
    }

    [Fact(DisplayName = "Spell check Spell check configured properly with specified spell check service")]
    public void SpellCheckConfiguredProperlyWithSpecifiedSpellCheckService()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: fakeSpellCheckService,
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(typeof(FakeSpellCheckService), state.SpellCheckConfiguration.SpellCheckService!.GetType());
    }

    [Fact(DisplayName = "Spell check Spell check disabled when obscureText is true")]
    public void SpellCheckDisabledWhenObscureTextIsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            style: new TextStyle(),
            cursorColor: new Color(0xFF0000FF),
            backgroundCursorColor: new Color(0xFF808080),
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: fakeSpellCheckService,
                misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
    }

    [Fact(DisplayName = "Spell check Spell check disabled for visible password input type")]
    public void SpellCheckDisabledForVisiblePasswordInputType()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            keyboardType: TextInputType.VisiblePassword,
            style: new TextStyle(),
            cursorColor: new Color(0xFF0000FF),
            backgroundCursorColor: new Color(0xFF808080),
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: fakeSpellCheckService,
                misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
    }

    [Fact(DisplayName = "Spell check Spell check disabled for numeric password input type")]
    public void SpellCheckDisabledForNumericPasswordInputType()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            keyboardType: TextInputType.NumberWithOptions(password: true),
            style: new TextStyle(),
            cursorColor: new Color(0xFF0000FF),
            backgroundCursorColor: new Color(0xFF808080),
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: fakeSpellCheckService,
                misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
    }

    [Fact(DisplayName = "Spell check Spell check disabled for password autofill hints")]
    public void SpellCheckDisabledForPasswordAutofillHints()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: new Color(0xFF0000FF),
            backgroundCursorColor: new Color(0xFF808080),
            cursorOpacityAnimates: true,
            autofillHints: [AutofillHints.Password],
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: fakeSpellCheckService,
                misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
    }

    [Fact(DisplayName = "Spell check Spell check updates when non-password obscureText changes")]
    public void SpellCheckUpdatesWhenNonPasswordObscureTextChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<SuggestionSpan> suggestionSpans = [new SuggestionSpan(new TextRange(Start: 0, End: 1), ["a"])];
        var fakeSpellCheckService =
            new FakeSpellCheckService(suggestionSpansByText: new Dictionary<string, List<SuggestionSpan>?>
        {
            ["A"] = suggestionSpans,
        });
        _controller.Text = "A";
        bool obscureText = false;
        StateSetter setState = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return new EditableText(
                controller: _controller,
                focusNode: _focusNode,
                obscureText: obscureText,
                style: new TextStyle(),
                cursorColor: new Color(0xFF0000FF),
                backgroundCursorColor: new Color(0xFF808080),
                cursorOpacityAnimates: true,
                autofillHints: null,
                spellCheckConfiguration: new SpellCheckConfiguration(
                    spellCheckService: fakeSpellCheckService,
                    misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)));
        })));

        void SetObscureText(bool value)
        {
            setState(() => obscureText = value);
        }

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(state.SpellCheckEnabled);
        state.SpellCheckResults = new SpellCheckResults("A", suggestionSpans);

        SetObscureText(true);
        tester.Pump();

        state = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
        Assert.Null(state.SpellCheckResults);
        Assert.Equal(0, fakeSpellCheckService.FetchSpellCheckSuggestionsCallCount);

        SetObscureText(false);
        tester.Pump();

        state = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.True(state.SpellCheckEnabled);
        Assert.Equal(1, fakeSpellCheckService.FetchSpellCheckSuggestionsCallCount);
        Assert.Equal("A", fakeSpellCheckService.LastSpellCheckText);
        Assert.Equal(new SpellCheckResults("A", suggestionSpans), state.SpellCheckResults);
    }

    [Fact(DisplayName = "Spell check Spell check stays disabled for visible password when obscureText changes")]
    public void SpellCheckStaysDisabledForVisiblePasswordWhenObscureTextChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var fakeSpellCheckService = new FakeSpellCheckService();
        _controller.Text = "A";
        bool obscureText = true;
        StateSetter setState = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, localSetState) =>
        {
            setState = localSetState;
            return new EditableText(
                controller: _controller,
                focusNode: _focusNode,
                keyboardType: TextInputType.VisiblePassword,
                obscureText: obscureText,
                style: new TextStyle(),
                cursorColor: new Color(0xFF0000FF),
                backgroundCursorColor: new Color(0xFF808080),
                cursorOpacityAnimates: true,
                autofillHints: null,
                spellCheckConfiguration: new SpellCheckConfiguration(
                    spellCheckService: fakeSpellCheckService,
                    misspelledTextStyle: new TextStyle(Decoration: TextDecoration.Underline)));
        })));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);

        setState(() => obscureText = false);
        tester.Pump();

        state = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.False(state.SpellCheckEnabled);
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
        Assert.Equal(0, fakeSpellCheckService.FetchSpellCheckSuggestionsCallCount);
    }

    [DebugOnlyFact(DisplayName =
        "Spell check Spell check disabled when spell check configuration specified but no default spell "
        + "check service available")]
    public void SpellCheckDisabledWhenSpellCheckConfigurationSpecifiedButNoDefaultSpellCheckServ()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = false;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(
            SpellCheckConfiguration.Disabled,
            state.SpellCheckConfiguration);
        tester.Binding.PlatformDispatcher.ClearNativeSpellCheckServiceDefined();
    }

    [Fact(DisplayName =
        "Spell check findSuggestionSpanAtCursorIndex finds correct span with cursor in middle of a word")]
    public void FindSuggestionSpanAtCursorIndexFindsCorrectSpanWithCursorInMiddleOfAWord()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        const int cursorIndex = 21;
        var expectedSpan = new SuggestionSpan(new TextRange(Start: 20, End: 23), ["Hey", "He"]);
        List<SuggestionSpan> suggestionSpans =
        [
            new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"]),
            expectedSpan,
            new SuggestionSpan(new TextRange(Start: 25, End: 30), ["green", "grey", "great"]),
        ];

        // Omitting actual text in results for brevity. Same for following tests that test the
        // findSuggestionSpanAtCursorIndex method.
        state.SpellCheckResults = new SpellCheckResults("", suggestionSpans);
        SuggestionSpan? suggestionSpan = state.FindSuggestionSpanAtCursorIndex(cursorIndex);

        Assert.Equal(expectedSpan, suggestionSpan);
    }

    [Fact(DisplayName = "Spell check findSuggestionSpanAtCursorIndex finds correct span with cursor on edge of a word")]
    public void FindSuggestionSpanAtCursorIndexFindsCorrectSpanWithCursorOnEdgeOfAWord()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        const int cursorIndex = 23;
        var expectedSpan = new SuggestionSpan(new TextRange(Start: 20, End: 23), ["Hey", "He"]);
        List<SuggestionSpan> suggestionSpans =
        [
            new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"]),
            expectedSpan,
            new SuggestionSpan(new TextRange(Start: 25, End: 30), ["green", "grey", "great"]),
        ];

        state.SpellCheckResults = new SpellCheckResults("", suggestionSpans);
        SuggestionSpan? suggestionSpan = state.FindSuggestionSpanAtCursorIndex(cursorIndex);

        Assert.Equal(expectedSpan, suggestionSpan);
    }

    [Fact(DisplayName = "Spell check findSuggestionSpanAtCursorIndex finds no span when cursor out of range of spans")]
    public void FindSuggestionSpanAtCursorIndexFindsNoSpanWhenCursorOutOfRangeOfSpans()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        const int cursorIndex = 33;
        var expectedSpan = new SuggestionSpan(new TextRange(Start: 20, End: 23), ["Hey", "He"]);
        List<SuggestionSpan> suggestionSpans =
        [
            new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"]),
            expectedSpan,
            new SuggestionSpan(new TextRange(Start: 25, End: 30), ["green", "grey", "great"]),
        ];

        state.SpellCheckResults = new SpellCheckResults("", suggestionSpans);
        SuggestionSpan? suggestionSpan = state.FindSuggestionSpanAtCursorIndex(cursorIndex);

        Assert.Null(suggestionSpan);
    }

    [Fact(DisplayName = "Spell check findSuggestionSpanAtCursorIndex finds no span when word correctly spelled")]
    public void FindSuggestionSpanAtCursorIndexFindsNoSpanWhenWordCorrectlySpelled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Text = "A";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            controller: _controller,
            focusNode: _focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            cursorOpacityAnimates: true,
            autofillHints: null,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        const int cursorIndex = 5;
        var expectedSpan = new SuggestionSpan(new TextRange(Start: 20, End: 23), ["Hey", "He"]);
        List<SuggestionSpan> suggestionSpans =
        [
            new SuggestionSpan(new TextRange(Start: 13, End: 18), ["world", "word", "old"]),
            expectedSpan,
            new SuggestionSpan(new TextRange(Start: 25, End: 30), ["green", "grey", "great"]),
        ];

        state.SpellCheckResults = new SpellCheckResults("", suggestionSpans);
        SuggestionSpan? suggestionSpan = state.FindSuggestionSpanAtCursorIndex(cursorIndex);

        Assert.Null(suggestionSpan);
    }

    [Fact(DisplayName = "Spell check can show spell check suggestions toolbar when there are spell check results")]
    public void CanShowSpellCheckSuggestionsToolbarWhenThereAreSpellCheckResults()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        var value = new TextEditingValue(
            text: "tset test test",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        _controller.Value = value;
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: TextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Can't show the toolbar when there's no focus.
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("DELETE"));

        // Can't show the toolbar when there are no spell check results.
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("test"));
        Finds.Nothing(Find.Text("sets"));
        Finds.Nothing(Find.Text("set"));
        Finds.Nothing(Find.Text("DELETE"));

        // Can show the toolbar when there are spell check results.
        state.SpellCheckResults = new SpellCheckResults(
            "test tset test",
            [new SuggestionSpan(new TextRange(Start: 0, End: 4), ["test", "sets", "set"])]);
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        tester.PumpAndSettle();
        // Toolbar will only show on non-web platforms.
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("test"));
        Finds.OneWidget(Find.Text("sets"));
        Finds.OneWidget(Find.Text("set"));
        Finds.OneWidget(Find.Text("DELETE"));
    }

    [Theory(DisplayName =
        "Spell check can show spell check suggestions toolbar when there are no spell check results on iOS")]
    [InlineData(TargetPlatform.IOS)]
    public void CanShowSpellCheckSuggestionsToolbarWhenThereAreNoSpellCheckResultsOnIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        var value = new TextEditingValue(
            text: "tset test test",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        _controller.Value = value;
        tester.PumpWidget(new CupertinoApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: CupertinoTextField.CupertinoMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: CupertinoTextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Can't show the toolbar when there's no focus.
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());

        // Can't show the toolbar when there are no spell check results.
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());

        // Shows 'No Replacements Found' when there are spell check results but no
        // suggestions.
        state.SpellCheckResults = new SpellCheckResults(
            "test tset test",
            [new SuggestionSpan(new TextRange(Start: 0, End: 4), [])]);
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        tester.PumpAndSettle();
        // Toolbar will only show on non-web platforms.
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<CupertinoTextSelectionToolbarButton>());
        Finds.OneWidget(Find.ByType<CupertinoButton>());
        Finds.OneWidget(Find.Text("No Replacements Found"));
        CupertinoButton button = tester.Widget<CupertinoButton>(Find.ByType<CupertinoButton>());
        Assert.False(button.Enabled);
    }

    [Fact(DisplayName =
        "Spell check cupertino spell check suggestions toolbar buttons correctly change the composing region")]
    public void CupertinoSpellCheckSuggestionsToolbarButtonsCorrectlyChangeTheComposingRegion()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        var value = new TextEditingValue(
            text: "tset test test",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        _controller.Value = value;
        tester.PumpWidget(new CupertinoApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: CupertinoTextSelectionControls.Instance,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: CupertinoTextField.CupertinoMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: CupertinoTextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.SpellCheckResults = new SpellCheckResults(
            "tset test test",
            [new SuggestionSpan(new TextRange(Start: 0, End: 4), ["test", "sets", "set"])]);
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.PumpAndSettle();

        // Set last tap down position so that selecting the word edge will be
        // a valid operation.
        Offset pos1 = WidgetsTestUtils.TextOffsetToPosition(tester, 1);
        TestGesture gesture = tester.StartGesture(pos1, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(1, state.CurrentTextEditingValue.Selection.BaseOffset);

        // Test that tapping misspelled word replacement buttons will replace
        // the correct word and select the word edge.
        state.ShowSpellCheckSuggestionsToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("sets"));
        tester.Tap(Find.Text("sets"));
        tester.PumpAndSettle();
        Assert.Equal("sets test test", state.CurrentTextEditingValue.Text);
        Assert.Equal(4, state.CurrentTextEditingValue.Selection.BaseOffset);
    }

    [Fact(DisplayName =
        "Spell check material spell check suggestions toolbar buttons correctly change the composing region")]
    public void MaterialSpellCheckSuggestionsToolbarButtonsCorrectlyChangeTheComposingRegion()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        var value = new TextEditingValue(
            text: "tset test test",
            composing: new TextRange(Start: 0, End: 4),
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        _controller.Value = value;
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: TextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.SpellCheckResults = new SpellCheckResults(
            "tset test test",
            [new SuggestionSpan(new TextRange(Start: 0, End: 4), ["test", "sets", "set"])]);
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        tester.PumpAndSettle();
        Assert.Equal(0, state.CurrentTextEditingValue.Selection.BaseOffset);

        // Test misspelled word replacement buttons.
        state.ShowSpellCheckSuggestionsToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("sets"));
        tester.Tap(Find.Text("sets"));
        tester.PumpAndSettle();
        Assert.Equal("sets test test", state.CurrentTextEditingValue.Text);
        Assert.Equal(0, state.CurrentTextEditingValue.Selection.BaseOffset);

        // Test delete button.
        state.ShowSpellCheckSuggestionsToolbar();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("DELETE"));
        tester.Tap(Find.Text("DELETE"));
        tester.PumpAndSettle();
        Assert.Equal(" test test", state.CurrentTextEditingValue.Text);
        Assert.Equal(0, state.CurrentTextEditingValue.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Spell check replacing puts cursor at the end of the word")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void ReplacingPutsCursorAtTheEndOfTheWord(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Value = new TextEditingValue(
            text: "tset tst testt",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        tester.PumpWidget(new CupertinoApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: CupertinoTextField.CupertinoMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: CupertinoTextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.SpellCheckResults = new SpellCheckResults(
            _controller.Value.Text,
            [
                new SuggestionSpan(new TextRange(Start: 0, End: 4), ["test"]),
                new SuggestionSpan(new TextRange(Start: 5, End: 8), ["test"]),
                new SuggestionSpan(new TextRange(Start: 9, End: 13), ["test"]),
            ]);
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));

        // Replacing a word of the same length as the replacement puts the cursor
        // at the end of the new word.
        tester.Tap(Find.Text("test"));
        tester.PumpAndSettle();
        Assert.Equal(
            new TextEditingValue(text: "test tst testt", selection: TextSelection.Collapsed(offset: 4)),
            _controller.Value);

        state.SpellCheckResults = new SpellCheckResults(
            _controller.Value.Text,
            [
                new SuggestionSpan(new TextRange(Start: 5, End: 8), ["test"]),
                new SuggestionSpan(new TextRange(Start: 9, End: 13), ["test"]),
            ]);
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));

        // Replacing a word of less length as the replacement puts the cursor at
        // the end of the new word.
        tester.Tap(Find.Text("test"));
        tester.PumpAndSettle();
        Assert.Equal(
            new TextEditingValue(text: "test test testt", selection: TextSelection.Collapsed(offset: 9)),
            _controller.Value);

        state.SpellCheckResults = new SpellCheckResults(
            _controller.Value.Text,
            [new SuggestionSpan(new TextRange(Start: 10, End: 15), ["test"])]);
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 10));
        tester.PumpAndSettle();
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));

        // Replacing a word of greater length as the replacement puts the cursor
        // at the end of the new word.
        tester.Tap(Find.Text("test"));
        tester.PumpAndSettle();
        Assert.Equal(
            new TextEditingValue(text: "test test test", selection: TextSelection.Collapsed(offset: 14)),
            _controller.Value);
    }

    [Theory(DisplayName = "Spell check tapping on a misspelled word hides the handles")]
    [InlineData(TargetPlatform.Android)]
    public void TappingOnAMisspelledWordHidesTheHandles(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        _controller.Value = new TextEditingValue(
            text: "test test testt",
            selection: new TextSelection(Affinity: TextAffinity.Upstream, BaseOffset: 0, ExtentOffset: 4));
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance,
            showSelectionHandles: true,
            spellCheckConfiguration: new SpellCheckConfiguration(
                misspelledTextStyle: TextField.MaterialMisspelledTextStyle,
                spellCheckSuggestionsToolbarBuilder: TextField.DefaultSpellCheckSuggestionsToolbarBuilder))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.SpellCheckResults = new SpellCheckResults(
            _controller.Value.Text,
            [new SuggestionSpan(new TextRange(Start: 10, End: 15), ["test"])]);
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("test"));
        Assert.True(state.SelectionOverlay!.HandlesAreVisible);

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 12));
        tester.PumpAndSettle();
        Assert.True(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("test"));
        Assert.False(state.SelectionOverlay!.HandlesAreVisible);

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.False(state.ShowSpellCheckSuggestionsToolbar());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("test"));
        Assert.True(state.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "magnifier should build nothing by default")]
    public void ShouldBuildNothingByDefault()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var editableText = new EditableText(
            controller: _controller,
            showSelectionHandles: true,
            autofocus: true,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            selectionControls: MaterialTextSelectionControls.Instance,
            keyboardType: TextInputType.Text,
            textAlign: TextAlign.Right);

        tester.PumpWidget(new MaterialApp(home: editableText));

        BuildContext context = tester.FirstElement(Find.ByType<EditableText>());
        var notifier = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        tester.AddTearDown(() => notifier.Dispose());

        Assert.Null(editableText.MagnifierConfiguration.MagnifierBuilder(
            context,
            new MagnifierController(),
            notifier));
    }

    [Fact(DisplayName = "magnifier magnifier is in correct position when EditableText is scaled")]
    public void MagnifierIsInCorrectPositionWhenEditableTextIsScaled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "hello \n" + " world \n" + " this \n" + " is \n" + " text";
        var magnifierKey = new LabeledGlobalKey<State>(null);
        const double scale = 0.5;
        tester.PumpWidget(new MaterialApp(home: new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                Transform.Scale(
                    scale: scale,
                    child: new EditableText(
                        controller: _controller,
                        maxLines: null,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: _focusNode,
                        style: Typography.Material2018().Black.TitleMedium!,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey,
                        selectionControls: MaterialTextSelectionControls.Instance,
                        keyboardType: TextInputType.Text,
                        textAlign: TextAlign.Right,
                        magnifierConfiguration: new TextMagnifierConfiguration(
                            shouldDisplayHandlesInMagnifier: false,
                            magnifierBuilder: (context, controller, notifier) => new TextMagnifier(
                                key: magnifierKey,
                                magnifierInfo: notifier!)))),
            ])));

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 3));
        tester.PumpAndSettle();
        var handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.ByType<Padding>())).ToList();
        Assert.Equal(1, handles.Count);
        RenderBox handle = handles[0];
        Finds.Nothing(Find.ByKey(magnifierKey));

        TestGesture gesture = tester.StartGesture(
            handle.LocalToGlobal(new Offset(handle.Size.Width / 2.0, handle.Size.Height / 2.0)),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Offset magnifierStart = tester.GetTopLeft(Find.ByKey(magnifierKey));

        // Dragging by a quarter of a line height does not move the magnifier.
        // Typically, when not scaled, you need to drag by a full line height to
        // get the magnifier to move vertically.
        double lineHeight = WidgetsTestUtils.FindRenderEditable(tester).PreferredLineHeight;
        gesture.MoveBy(new Offset(0.0, lineHeight / 4.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Assert.Equal(magnifierStart, tester.GetTopLeft(Find.ByKey(magnifierKey)));

        // Dragging by another quarter line height (total half a line height) does
        // move the magnifier, because the text is scaled down by half.
        gesture.MoveBy(new Offset(0.0, lineHeight / 4.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Assert.Equal(magnifierStart.Dy + lineHeight / 2.0, tester.GetTopLeft(Find.ByKey(magnifierKey)).Dy);

        // Drag back up by a quarter line height, cursor doesn't move.
        gesture.MoveBy(new Offset(0.0, -lineHeight / 4.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Assert.Equal(magnifierStart.Dy + lineHeight / 2.0, tester.GetTopLeft(Find.ByKey(magnifierKey)).Dy);

        // Continuing the drag up to a half line height (whole line height scaled)
        // does move the cursor.
        gesture.MoveBy(new Offset(0.0, -lineHeight / 4.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Assert.Equal(magnifierStart, tester.GetTopLeft(Find.ByKey(magnifierKey)));

        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Finds.Nothing(Find.ByKey(magnifierKey));

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "_CompositionCallback widget does not skip frames")]
    public void CompositionCallbackWidgetDoesNotSkipFrames()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        _controller.Value = new TextEditingValue(selection: TextSelection.Collapsed(offset: 0));
        Offset offset = Offset.Zero;
        StateSetter setState = null!;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return Transform.Translate(
                offset: offset,
                child: new TickerMode(
                    enabled: false,
                    child: new RepaintBoundary(child: new EditableText(
                        controller: _controller,
                        focusNode: _focusNode,
                        style: new TextStyle(),
                        showCursor: false,
                        cursorColor: MaterialColors.Blue,
                        backgroundCursorColor: MaterialColors.Grey))));
        })));

        _focusNode.RequestFocus();
        tester.Pump();
        tester.TestTextInput.Log.Clear();

        // The composition callback should be registered. To verify, change the
        // parent layer's transform.
        setState(() => offset = new Offset(42.0, 0.0));
        tester.Pump();

        Assert.Contains(tester.TestTextInput.Log, MatchesMethodCall(
                "TextInput.setEditableSizeAndTransform",
                args: [ContainsPair("transform", Matrix4.TranslationValues(offset.Dx, offset.Dy, 0.0).Storage)]));

        EditableText.DebugDeterministicCursor = false;
    }

    private static void SetAppLifecycleState(AppLifecycleState state)
    {
        ByteData? message = new StringCodec().EncodeMessage(
            $"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
        WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
    }

    [Theory(DisplayName = "selection behavior when receiving focus tabbing between fields")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TabbingBetweenFields(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool isDesktop = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Windows
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux;

        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        controller1.Text = "Text1";
        controller2.Text = "Text2\n" + "Line2";
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Column(
            crossAxisAlignment: CrossAxisAlignment.Start,
            children:
            [
                new EditableText(
                    key: new ValueKey<string>(controller1.Text),
                    controller: controller1,
                    focusNode: focusNode1,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey),
                new SizedBox(height: 200.0),
                new EditableText(
                    key: new ValueKey<string>(controller2.Text),
                    controller: controller2,
                    focusNode: focusNode2,
                    style: Typography.Material2018().Black.TitleMedium!,
                    cursorColor: MaterialColors.Blue,
                    backgroundCursorColor: MaterialColors.Grey,
                    minLines: 10,
                    maxLines: 20),
                new SizedBox(height: 100.0),
            ])));

        Assert.False(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller1.Selection);
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller2.Selection);

        // Tab to the first field (single line).
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(
            false || isDesktop
                ? new TextSelection(BaseOffset: 0, ExtentOffset: controller1.Text.Length)
                : TextSelection.Collapsed(offset: controller1.Text.Length),
            controller1.Selection);

        // Move the cursor to another position in the first field.
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, controller1.Text.Length - 1));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: controller1.Text.Length - 1), controller1.Selection);

        // Tab to the second field (multiline).
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.False(focusNode1.HasFocus);
        Assert.True(focusNode2.HasFocus);
        Assert.Equal(TextSelection.Collapsed(offset: controller2.Text.Length), controller2.Selection);

        // Move the cursor to another position in the second field.
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, controller2.Text.Length - 1, index: 1));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: controller2.Text.Length - 1), controller2.Selection);

        // On web, the document root is also focusable.

        // Tabbing again goes back to the first field and reselects the field.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(
            false || isDesktop
                ? new TextSelection(BaseOffset: 0, ExtentOffset: controller1.Text.Length)
                : TextSelection.Collapsed(offset: controller1.Text.Length - 1),
            controller1.Selection);

        // Tabbing to the second field again retains the moved selection.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.False(focusNode1.HasFocus);
        Assert.True(focusNode2.HasFocus);
        Assert.Equal(TextSelection.Collapsed(offset: controller2.Text.Length - 1), controller2.Selection);
    }

    [Fact(DisplayName =
        "selection behavior when receiving focus Selection is updated when the field has focus and the new "
        + "selection is invalid")]
    public void SelectionIsUpdatedWhenTheFieldHasFocusAndTheNewSelectionIsInvalid()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/120631.
        _controller.Text = "Text";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: new ValueKey<string>(_controller.Text),
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey)));

        Assert.False(_focusNode.HasFocus);
        Assert.Equal(TextSelection.Collapsed(offset: -1), _controller.Selection);

        // Tab to focus the field.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(_focusNode.HasFocus);
        Assert.Equal(
            false
                ? new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length)
                : TextSelection.Collapsed(offset: _controller.Text.Length),
            _controller.Selection);

        // Update text without specifying the selection.
        _controller.Text = "Updated";

        // As the TextField is focused the selection should be automatically adjusted.
        Assert.True(_focusNode.HasFocus);
        Assert.Equal(
            false
                ? new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length)
                : TextSelection.Collapsed(offset: _controller.Text.Length),
            _controller.Selection);
    }

    [Theory(DisplayName = "selection behavior when receiving focus when selectAllOnFocus is turned off")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenSelectAllOnFocusIsTurnedOff(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Text";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: new ValueKey<string>(_controller.Text),
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            selectAllOnFocus: false)));

        Assert.False(_focusNode.HasFocus);
        var initialSelection = TextSelection.Collapsed(offset: 1);
        _controller.Selection = initialSelection;

        // Tab to focus the field.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(_focusNode.HasFocus);
        Assert.Equal(initialSelection, _controller.Selection);
    }

    [Theory(DisplayName = "selection behavior when receiving focus when selectAllOnFocus is turned on")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenSelectAllOnFocusIsTurnedOn(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Text";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: new ValueKey<string>(_controller.Text),
            controller: _controller,
            focusNode: _focusNode,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            selectAllOnFocus: true)));

        Assert.False(_focusNode.HasFocus);
        var initialSelection = TextSelection.Collapsed(offset: 1);
        _controller.Selection = initialSelection;

        // Tab to focus the field.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(_focusNode.HasFocus);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length), _controller.Selection);
    }

    [Theory(DisplayName = "selection behavior when receiving focus when having focus regained after the app resumed")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenHavingFocusRegainedAfterTheAppResumed(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller = new TextEditingController(text: "Flutter!");
        tester.AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Center(child: new EditableText(
            key: new ValueKey<string>(controller.Text),
            controller: controller,
            focusNode: focusNode,
            autofocus: true,
            style: Typography.Material2018().Black.TitleMedium!,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey))));

        Assert.True(focusNode.HasFocus);
        Assert.Equal(CollapsedAtEnd("Flutter!").Selection, controller.Selection);

        SetAppLifecycleState(AppLifecycleState.Inactive);
        SetAppLifecycleState(AppLifecycleState.Resumed);

        Assert.True(focusNode.HasFocus);
        Assert.Equal(CollapsedAtEnd("Flutter!").Selection, controller.Selection);
    }

    [Fact(DisplayName =
        "EditableText respects MediaQueryData.lineHeightScaleFactorOverride, "
        + "MediaQueryData.letterSpacingOverride, and MediaQueryData.wordSpacingOverride")]
    public void EditableTextRespectsMediaQueryDataLineHeightScaleFactorOverrideMediaQueryDataLet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(
                    LineHeightScaleFactorOverride: 2.0,
                    LetterSpacingOverride: 2.0,
                    WordSpacingOverride: 2.0),
                child: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    style: new TextStyle(FontWeight: FontWeight.Normal),
                    strutStyle: new StrutStyle(Height: 0.9),
                    cursorColor: MaterialColors.Red,
                    backgroundCursorColor: MaterialColors.Green))));

        _controller.Text = "foo";
        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        TextStyle? resultTextStyle = renderEditable.Text?.Style;
        Assert.Equal(2.0, resultTextStyle?.Height);
        Assert.Equal(2.0, resultTextStyle?.LetterSpacing);
        Assert.Equal(2.0, resultTextStyle?.WordSpacing);
        Assert.Equal(2.0, renderEditable.StrutStyle?.Height);
    }

    [Fact(DisplayName = "when manually placing the cursor in the middle of a code point")]
    public void WhenManuallyPlacingTheCursorInTheMiddleOfACodePoint()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        tester.Tap(Find.ByType<EditableText>());
        tester.EnterText(Find.ByType<EditableText>(), "👨\u200d👩\u200d👦");
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("👨\u200d👩\u200d👦", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 8), state.TextEditingValue.Selection);

        // Place the cursor in the middle of the last code point, which consists of
        // two code units.
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7), state.TextEditingValue.Selection);

        // Using the arrow keys moves out of the code unit.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 8), state.TextEditingValue.Selection);

        // Pressing delete doesn't delete only the left code unit, it deletes the
        // entire code point (both code units, one to the left and one to the right
        // of the cursor).
        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.Pump();
        Assert.Equal("👨\u200d👩\u200d", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "when inserting a malformed string")]
    public void WhenInsertingAMalformedString()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        tester.Tap(Find.ByType<EditableText>());
        // This malformed string is the result of removing the final code unit from
        // the extended grapheme cluster "👨‍👩‍👦", so that the final
        // surrogate pair (the "👦" emoji or "\uD83D\uDC66"), only has its high
        // surrogate.
        tester.EnterText(Find.ByType<EditableText>(), "👨\u200d👩\u200d�");
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("👨\u200d👩\u200d�", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 7), state.TextEditingValue.Selection);

        // The dangling high surrogate is treated as a single rune.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.Pump();
        Assert.Equal("👨\u200d👩\u200d", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "when inserting a malformed string that is a sequence of dangling high surrogates")]
    public void WhenInsertingAMalformedStringThatIsASequenceOfDanglingHighSurrogates()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        tester.Tap(Find.ByType<EditableText>());
        // This string is the high surrogate from the emoji "👦" ("\uD83D\uDC66"),
        // repeated.
        tester.EnterText(Find.ByType<EditableText>(), "������");
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("������", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        // Each dangling high surrogate is treated as a single character.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 5), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.Pump();
        Assert.Equal("�����", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 5), state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "when inserting a malformed string that is a sequence of dangling low surrogates")]
    public void WhenInsertingAMalformedStringThatIsASequenceOfDanglingLowSurrogates()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MaterialApp(home: new EditableText(
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            obscureText: true,
            toolbarOptions: new ToolbarOptions(Copy: true, Cut: true, Paste: true, SelectAll: true),
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionControls.Instance)));

        tester.Tap(Find.ByType<EditableText>());
        // This string is the low surrogate from the emoji "👦" ("\uD83D\uDC66"),
        // repeated.
        tester.EnterText(Find.ByType<EditableText>(), "������");
        tester.Pump();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal("������", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        // Each dangling high surrogate is treated as a single character.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 5), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 6), state.TextEditingValue.Selection);

        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.Pump();
        Assert.Equal("�����", state.TextEditingValue.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 5), state.TextEditingValue.Selection);
    }

    private int _calls;

    private void HasStringsSetUp()
    {
        _calls = 0;
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.hasStrings")
            {
                _calls += 1;
            }
            return null;
        });
    }

    private void HasStringsTearDown()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(null);
    }

    [Fact(DisplayName = "Cursor color with an opacity is respected")]
    public void CursorColorWithAnOpacityIsRespected()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        const double opacity = 0.55;
        _controller.Text = "blah blah";

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: key,
            cursorColor: CursorColor.WithOpacity(opacity),
            backgroundCursorColor: MaterialColors.Grey,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle)));

        // Tap to show the cursor.
        tester.Tap(Find.ByKey(key));
        tester.PumpAndSettle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(CursorColor.WithOpacity(opacity), state.RenderEditableObject.CursorColor);
    }

    [Fact(DisplayName = "should notify on size change")]
    public void ShouldNotifyOnSizeChange()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        int notifyCount = 0;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new NotificationListener<SizeChangedLayoutNotification>(
            onNotification: notification =>
            {
                notifyCount += 1;
                return false;
            },
            child: new EditableText(
                backgroundCursorColor: MaterialColors.Grey,
                cursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                maxLines: 3,
                minLines: 1,
                style: TextStyle)))));

        Assert.Equal(0, notifyCount);
        tester.EnterText(Find.ByType<EditableText>(), "\n");
        tester.PumpAndSettle();
        Assert.Equal(1, notifyCount);
    }

    [Fact(DisplayName = "ShowCaretOnScreen is correctly scheduled within a SliverMainAxisGroup")]
    public void ShowCaretOnScreenIsCorrectlyScheduledWithinASliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        Widget widget = new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            controller: scrollController,
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                        new SliverToBoxAdapter(child: new SizedBox(height: 44.0, child: new TestTextField())),
                        new SliverToBoxAdapter(child: new SizedBox(height: 500.0)),
                    ]),
            ])));

        tester.PumpWidget(widget);
        Finds.Nothing(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>(skipOffstage: false));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<EditableText>());
        // Verify scroll offset.
        RenderSliverMainAxisGroup groupRenderer = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        RenderSliver sliverWithTextField = tester.RenderObject<RenderSliver>(Find.Ancestor(
            of: Find.ByType<TestTextField>(),
            matching: Find.ByType<SliverToBoxAdapter>()));

        // Calculate scroll offset of the sliver containing the input field relative to
        // the parent SliverMainAxisGroup.
        double childScrollOffset = groupRenderer.ChildScrollOffset(sliverWithTextField)!.Value;
        // The sliver before the input field has a height of 600, so the scroll offset of the sliver
        // with the input field is 600.
        Assert.Equal(600.0, childScrollOffset);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        // Calculate offset of EditableText relative to its SliverToBoxAdapter parent.
        // This value varies depending on the padding added by decorators. TestTextField
        // does not have any additional padding so this should be 0.0.
        double editableOffsetInParentSliver =
            renderEditable.LocalToGlobal(Offset.Zero, ancestor: sliverWithTextField).Dy;
        Assert.Equal(0.0, editableOffsetInParentSliver);

        // Calculate the height of the caret and selection handle. The input field
        // should be scrolled so that the bottom of the selection handle is visible.
        double lineHeight = renderEditable.PreferredLineHeight;
        double handleHeight = state.SelectionOverlay!.SelectionControls!.GetHandleSize(lineHeight).Height;
        double interactiveHandleHeight = Math.Max(handleHeight, 48.0);
        Offset anchor = state.SelectionOverlay!.SelectionControls!.GetHandleAnchor(
            TextSelectionHandleType.Collapsed,
            lineHeight);
        double handleCenter = handleHeight / 2.0 - anchor.Dy;
        double bottomSpacing = Math.Max(
            handleCenter + interactiveHandleHeight / 2.0,
            state.Widget.ScrollPadding.Bottom);

        Rect caretRect = renderEditable.GetLocalRectForCaret(new TextPosition(Offset: 0));
        double caretBottomFromEditableTop = caretRect.Bottom + bottomSpacing;

        // Calculate the total scroll offset required to bring the bottom of the
        // selection handle to the bottom of the viewport.
        double totalTargetY = childScrollOffset + editableOffsetInParentSliver + caretBottomFromEditableTop;
        Assert.Equal(totalTargetY - scrollController.Position.ViewportDimension, scrollController.Offset);
    }

    [Fact(DisplayName = "getPositionForPoint is correct when EditableText is scaled")]
    public void GetPositionForPointIsCorrectWhenEditableTextIsScaled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        _controller.Text = "Line1\n" + "Line2\n" + "Line3\n" + "Line4\n" + "Line5\n" + "Line6\n" + "Line7\n" + "Line8";

        tester.PumpWidget(new MaterialApp(home: new Center(child: Transform.Scale(
            scale: 0.5,
            child: new EditableText(
                key: key,
                cursorColor: CursorColor,
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                maxLines: 2,
                minLines: 2,
                style: TextStyle)))));

        // With no scroll, the top left is the first character.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        Assert.Equal(new TextPosition(Offset: 0), state.RenderEditableObject.GetPositionForPoint(topLeft));

        // After scrolling to view the fourth line, the top left is the start of the
        // third line.
        state.BringIntoView(new TextPosition(Offset: 18));
        tester.PumpAndSettle();
        Assert.Equal(new TextPosition(Offset: 12), state.RenderEditableObject.GetPositionForPoint(topLeft));
    }

    [Fact(DisplayName = "selectPositionAt is correct when EditableText is scaled")]
    public void SelectPositionAtIsCorrectWhenEditableTextIsScaled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        _controller.Text = "Line1\n" + "Line2\n" + "Line3\n" + "Line4\n" + "Line5\n" + "Line6\n" + "Line7\n" + "Line8";

        tester.PumpWidget(new MaterialApp(home: new Center(child: Transform.Scale(
            scale: 0.5,
            child: new EditableText(
                key: key,
                cursorColor: CursorColor,
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                maxLines: 2,
                minLines: 2,
                style: TextStyle)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        Assert.Equal(TextSelection.Collapsed(offset: -1), state.TextEditingValue.Selection);

        // Scroll to the fourth line and select the full line above that.
        state.BringIntoView(new TextPosition(Offset: 18));
        tester.PumpAndSettle();
        state.RenderEditableObject.SelectPositionAt(
            from: topLeft,
            to: topLeft + new Offset(100.0, 0.0),
            cause: SelectionChangedCause.Drag);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 12, ExtentOffset: 17), state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "selectWordsInRange is correct when EditableText is scaled")]
    public void SelectWordsInRangeIsCorrectWhenEditableTextIsScaled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        _controller.Text = "Line1\n" + "Line2\n" + "Line3\n" + "Line4\n" + "Line5\n" + "Line6\n" + "Line7\n" + "Line8";

        tester.PumpWidget(new MaterialApp(home: new Center(child: Transform.Scale(
            scale: 0.5,
            child: new EditableText(
                key: key,
                cursorColor: CursorColor,
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                maxLines: 2,
                minLines: 2,
                style: TextStyle)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        Assert.Equal(TextSelection.Collapsed(offset: -1), state.TextEditingValue.Selection);

        // Scroll to the fourth line and select the full line above that.
        state.BringIntoView(new TextPosition(Offset: 18));
        tester.PumpAndSettle();
        state.RenderEditableObject.SelectWordsInRange(
            from: topLeft,
            to: topLeft + new Offset(100.0, 0.0),
            cause: SelectionChangedCause.Drag);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 12, ExtentOffset: 17), state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "selectWordEdge is correct when EditableText is scaled")]
    public void SelectWordEdgeIsCorrectWhenEditableTextIsScaled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var key = new LabeledGlobalKey<State>(null);
        _controller.Text = "Line1\n" + "Line2\n" + "Line3\n" + "Line4\n" + "Line5\n" + "Line6\n" + "Line7\n" + "Line8";

        tester.PumpWidget(new MaterialApp(home: new Center(child: Transform.Scale(
            scale: 0.5,
            child: new EditableText(
                key: key,
                cursorColor: CursorColor,
                backgroundCursorColor: MaterialColors.Grey,
                controller: _controller,
                focusNode: _focusNode,
                maxLines: 2,
                minLines: 2,
                style: TextStyle)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        //final Offset topLeft = tester.getTopLeft(find.byType(EditableText));
        Assert.Equal(TextSelection.Collapsed(offset: -1), state.TextEditingValue.Selection);

        // Scroll to the fourth line.
        state.BringIntoView(new TextPosition(Offset: 18));
        tester.PumpAndSettle();

        // Secondary tap inside of the 3rd line.
        state.RenderEditableObject.HandleSecondaryTapDown(
            new TapDownDetails(globalPosition: WidgetsTestUtils.TextOffsetToPosition(
            tester,
            13)));
        Assert.Equal(TextSelection.Collapsed(offset: -1), state.TextEditingValue.Selection);

        // selectWordEdge moves the selection to the end of the 3rd line.
        state.RenderEditableObject.SelectWordEdge(cause: SelectionChangedCause.Tap);
        Assert.Equal(
            TextSelection.Collapsed(offset: 17, affinity: TextAffinity.Upstream),
            state.TextEditingValue.Selection);
    }

    [Fact(DisplayName = "Composing region can truncate grapheme")]
    public void ComposingRegionCanTruncateGrapheme()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    autofocus: true,
                    backgroundCursorColor: MaterialColors.Grey,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor))));

        tester.PumpAndSettle();
        Assert.True(_focusNode.HasFocus);

        _controller.Value = new TextEditingValue(
            text: "Á",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 2),
            composing: new TextRange(Start: 1, End: 2));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Can implement TextEditingController")]
    public void CanImplementTextEditingController()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var controller = new TextEditingControllerImpl();
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    autofocus: true,
                    backgroundCursorColor: MaterialColors.Grey,
                    controller: controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor))));

        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "showToolbar does nothing and returns false when already shown")]
    [InlineData(TargetPlatform.IOS)]
    public void ShowToolbarDoesNothingAndReturnsFalseWhenAlreadyShown(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Lorem ipsum dolor sit amet";
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        tester.PumpWidget(new MaterialApp(home: new EditableText(
            key: editableTextKey,
            autofocus: true,
            controller: _controller,
            backgroundCursorColor: MaterialColors.Grey,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: CursorColor,
            selectionControls: MaterialTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, editableTextState) => AdaptiveTextSelectionToolbar.EditableText(
                editableTextState: editableTextState))));

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        Assert.True(editableTextKey.CurrentState!.ShowToolbar());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());

        Assert.False(editableTextKey.CurrentState!.ShowToolbar());
        tester.Pump();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());
    }

    [Fact(DisplayName = "Disabling interactive selection disables shortcuts")]
    public void DisablingInteractiveSelectionDisablesShortcuts()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Hello world";

        TextSelection? selection = null;
        tester.PumpWidget(new MaterialApp(home: new Plumix.Material.Material(child: new EditableText(
            controller: _controller,
            autofocus: true,
            focusNode: _focusNode,
            enableInteractiveSelection: false,
            style: TextStyle,
            cursorColor: MaterialColors.Blue,
            backgroundCursorColor: MaterialColors.Grey,
            onSelectionChanged: (newSelection, newCause) => selection = newSelection))));
        tester.Pump();

        Assert.Equal(11, selection?.Start);
        Assert.Equal(11, selection?.End);

        // Select all shortcut should be ignored.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyA],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal(11, selection?.Start);
        Assert.Equal(11, selection?.End);

        // Select all programatically.
        _controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: _controller.Text.Length);

        // Set the clipboard.
        Clipboard.SetData(new ClipboardData(text: "foo")).Await();

        // Paste shortcut should be ignored.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyV],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);
        Assert.Equal("Hello world", _controller.Text);

        // Copy shortcut.
        TextFieldDartTestBase.SendKeys(
            tester,
            [LogicalKeyboardKey.KeyC],
            shortcutModifier: true,
            targetPlatform: PlatformDefaults.TargetPlatform);

        ClipboardData? data = Clipboard.GetData("text/plain").Await();
        Assert.Equal("Hello world", _controller.Text);
        Assert.Equal("foo", data?.Text);
    }

    [Theory(DisplayName = "Does not crash when editing value changes between consecutive scrolls")]
    [InlineData(TargetPlatform.Android)]
    public void DoesNotCrashWhenEditingValueChangesBetweenConsecutiveScrolls(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/179164.
        _controller.Value = new TextEditingValue(text: string.Concat(Enumerable.Repeat("text ", 10000)));
        Widget editable = new EditableText(
            maxLines: null,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: new Color(0xFF424242),
            focusNode: _focusNode,
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, editableTextState) => SizedBox.Shrink(),
            controller: _controller);
        var entry = new OverlayEntry(builder: context => new Center(child: editable));
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new Overlay(initialEntries: [entry]))));
        tester.PumpAndSettle();

        Finder editableText = Find.ByType<EditableText>();
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Long press to select the first word and show the toolbar.
        tester.LongPressAt(WidgetsTestUtils.TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.True(editableTextState.ShowToolbar());
        tester.PumpAndSettle();
        Assert.True(editableTextState.SelectionOverlay?.ToolbarIsVisible);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4), _controller.Selection);

        // Scroll down so selection is not visible, and toolbar is scheduled to be shown
        // when the selection is once again visible.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(editableText), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.Pump();
        gesture.Up();

        // Scroll again before the post-frame callback from the first scroll is run to invalidate
        // the data from the first scroll.
        _controller.Value = new TextEditingValue(text: "a different value");

        gesture.Down(tester.GetCenter(editableText));
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "EditableText does not crash at zero area")]
    public void EditableTextDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        tester.AddTearDown(() => tester.View.Reset());
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new EditableText(
                controller: controller,
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                backgroundCursorColor: new Color(0xFFAABBCC)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<EditableText>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
    }

    [Theory(DisplayName = "Prevent last character visibility in obscure text when obscureText is toggled on mobile")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void PreventLastCharacterVisibilityInObscureTextWhenObscureTextIsToggledOnMobile(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/184483.
        bool obscureText = true;
        StateSetter setState = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, stateSetter) =>
        {
            setState = stateSetter;
            return new EditableText(
                controller: _controller,
                backgroundCursorColor: new Color(0xFFF7F7F7),
                focusNode: _focusNode,
                style: TextStyle,
                cursorColor: CursorColor,
                obscureText: obscureText);
        })));

        tester.Tap(Find.ByType<EditableText>());
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.Idle();

        tester.EnterText(Find.ByType<EditableText>(), "H");
        tester.Pump();
        tester.EnterText(Find.ByType<EditableText>(), "HH");
        tester.Pump();

        Assert.Equal("•H", ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal("••", ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);

        tester.EnterText(Find.ByType<EditableText>(), "HHH");
        tester.Pump();

        Assert.Equal("••H", ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);

        // set obscureText = false.
        setState(() => obscureText = false);
        tester.Pump();
        Assert.Equal("HHH", ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);

        // set obscureText = true.
        setState(() => obscureText = true);
        tester.Pump();
        Assert.Equal("•••", ((TextSpan)WidgetsTestUtils.FindRenderEditable(tester).Text!).Text);
    }

    [Theory(DisplayName =
        "context menu reappears after a non-fling scroll that keeps selection in view while semantics are disabled")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void ContextMenuReappearsAfterANonFlingScrollThatKeepsSelectionInViewWhileSemanticsAr(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/185052.
        _controller.Text = string.Concat(Enumerable.Repeat("Lorem ipsum dolor sit amet ", 200));
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new EditableText(
            maxLines: null,
            style: TextStyle,
            cursorColor: CursorColor,
            backgroundCursorColor: new Color(0xFF424242),
            focusNode: _focusNode,
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, editableTextState) => SizedBox.Shrink(),
            controller: _controller))));
        tester.PumpAndSettle();

        Finder editableText = Find.ByType<EditableText>();
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(editableText);

        // Long press at the center of the widget to select a word that is
        // well within the viewport.
        tester.LongPressAt(tester.GetCenter(editableText));
        tester.PumpAndSettle();
        Assert.True(editableTextState.ShowToolbar());
        tester.PumpAndSettle();
        Assert.True(editableTextState.SelectionOverlay?.ToolbarIsVisible);

        // Perform a short scroll that keeps the selection in view.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(editableText), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.Pump();

        // The toolbar should be hidden during the scroll.
        Assert.False(editableTextState.SelectionOverlay?.ToolbarIsVisible);

        // Release the gesture / end the scroll.
        gesture.Up();
        tester.PumpAndSettle();

        // The toolbar should re-appear since the selection is still in view.
        Assert.True(editableTextState.SelectionOverlay?.ToolbarIsVisible);
    }

    private static Predicate<MethodCall> MatchesMethodCall(
        string method,
        (string Key, Predicate<object?> Value)[]? args = null) => call =>
    {
        if (call.Method != method)
        {
            return false;
        }

        var map = args is null ? null : (Dictionary<string, object?>)call.Arguments!;
        return args is null || args.All(pair => map!.TryGetValue(pair.Key, out object? value) && pair.Value(value));
    };

    private static (string Key, Predicate<object?> Value) ContainsPair(string key, Predicate<object?> value) =>
        (key, value);

    private static (string Key, Predicate<object?> Value) ContainsPair(string key, string value) =>
        (key, actual => Equals(value, actual));

    private static (string Key, Predicate<object?> Value) ContainsPair(string key, IReadOnlyList<double> value) =>
        (key, actual => WidgetsTestUtils.Describe(value) == WidgetsTestUtils.Describe(actual));

    private static Predicate<object?> EqualTo(double expected) => actual => Convert.ToDouble(actual) == expected;

    private static Predicate<object?> LessThanOrEqualTo(double limit) => actual => Convert.ToDouble(actual) <= limit;

    private static Predicate<object?> GreaterThanOrEqualTo(double limit) => actual => Convert.ToDouble(actual) >= limit;

    private static Predicate<object?> IsNotNaN() => actual => !double.IsNaN(Convert.ToDouble(actual));

    // Dart's `containsAllInOrder`: a subsequence match.
    private static bool ContainsAllInOrder(IEnumerable<MethodCall> log, IReadOnlyList<Predicate<MethodCall>> expected)
    {
        int next = 0;
        foreach (MethodCall call in log)
        {
            if (next < expected.Count && expected[next](call))
            {
                next++;
            }
        }

        return next == expected.Count;
    }

    public enum HandlePositionInViewport
    {
        LeftEdge,
        RightEdge,
        Within,
    }

    private static TextEditingValue CollapsedAtEnd(string text)
    {
        return new TextEditingValue(text: text, selection: TextSelection.Collapsed(offset: text.Length));
    }

    private sealed class UnsettableController : TextEditingController
    {
        public override TextEditingValue Value
        {
            get => base.Value;
            set
            {
            }
        }
    }

    private sealed class MockTextFormatter : TextInputFormatter
    {
        public int FormatCallCount { get; set; }

        public List<string> Log { get; set; }

        public TextEditingValue LastOldValue { get; set; }

        public TextEditingValue LastNewValue { get; set; }

        public MockTextFormatter()
        {
            FormatCallCount = 0;
            Log = [];
        }

        public override TextEditingValue FormatEditUpdate(TextEditingValue oldValue, TextEditingValue newValue)
        {
            LastOldValue = oldValue;
            LastNewValue = newValue;
            FormatCallCount++;
            Log.Add($"[{FormatCallCount}]: {oldValue.Text}, {newValue.Text}");
            TextEditingValue finalValue = default;
            if (newValue.Text.Length < oldValue.Text.Length)
            {
                finalValue = HandleTextDeletion(oldValue, newValue);
            }
            else
            {
                finalValue = FormatText(newValue);
            }
            return finalValue;
        }

        private TextEditingValue HandleTextDeletion(TextEditingValue oldValue, TextEditingValue newValue)
        {
            string result = string.Concat(Enumerable.Repeat("a", (FormatCallCount - 2)));
            Log.Add($"[{FormatCallCount}]: deleting {result}");
            return new TextEditingValue(
                text: newValue.Text,
                selection: newValue.Selection,
                composing: newValue.Composing);
        }

        private TextEditingValue FormatText(TextEditingValue value)
        {
            string result = string.Concat(Enumerable.Repeat(
                string.Concat(Enumerable.Repeat("a", FormatCallCount)),
                2));
            Log.Add($"[{FormatCallCount}]: normal {result}");
            return new TextEditingValue(text: value.Text, selection: value.Selection, composing: value.Composing);
        }
    }

    private sealed class MockTextSelectionControls : TextSelectionControls
    {
        public bool TestCanCut { get; set; } = false;

        public bool TestCanCopy { get; set; } = false;

        public bool TestCanPaste { get; set; } = false;

        public int CutCount { get; set; } = 0;

        public int PasteCount { get; set; } = 0;

        public int CopyCount { get; set; } = 0;

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset position,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            return new SizedBox();
        }

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            return new SizedBox();
        }

        public override Size GetHandleSize(double textLineHeight)
        {
            return Size.Zero;
        }

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            return Offset.Zero;
        }

        public override void HandleCopy(ITextSelectionDelegate @delegate)
        {
            CopyCount += 1;
        }

        public override void HandlePaste(ITextSelectionDelegate @delegate)
        {
            PasteCount += 1;
        }

        public override void HandleCut(ITextSelectionDelegate @delegate)
        {
            CutCount += 1;
        }

        public override bool CanCut(ITextSelectionDelegate @delegate)
        {
            return TestCanCut;
        }

        public override bool CanCopy(ITextSelectionDelegate @delegate)
        {
            return TestCanCopy;
        }

        public override bool CanPaste(ITextSelectionDelegate @delegate)
        {
            return TestCanPaste;
        }
    }

    private sealed class CustomTextSelectionControls : TextSelectionControls
    {
        private static double _kToolbarContentDistance = 8.0;

        public Action? OnPaste { get; }

        public Action? OnCut { get; }

        public CustomTextSelectionControls(Action? onPaste = null, Action? onCut = null)
        {
            OnPaste = onPaste;
            OnCut = onCut;
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset position,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            var selectionMidpoint = position;
            TextSelectionPoint startTextSelectionPoint = endpoints[0];
            TextSelectionPoint endTextSelectionPoint = endpoints.Count > 1 ? endpoints[1] : endpoints[0];
            var anchorAbove = new Offset(
                globalEditableRegion.Left + selectionMidpoint.Dx,
                globalEditableRegion.Top
                    + startTextSelectionPoint.Point.Dy - textLineHeight - _kToolbarContentDistance);
            var anchorBelow = new Offset(
                globalEditableRegion.Left + selectionMidpoint.Dx,
                globalEditableRegion.Top
                    + endTextSelectionPoint.Point.Dy
                    + TextSelectionToolbar.ToolbarContentDistanceBelow);
            return new CustomTextSelectionToolbar(
                anchorAbove: anchorAbove,
                anchorBelow: anchorBelow,
                handlePaste: () => HandlePaste(@delegate),
                handleCut: () => HandleCut(@delegate));
        }

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            return new Container();
        }

        public override Size GetHandleSize(double textLineHeight)
        {
            return Size.Zero;
        }

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            return Offset.Zero;
        }

        public override bool CanCut(ITextSelectionDelegate @delegate)
        {
            return true;
        }

        public override bool CanPaste(ITextSelectionDelegate @delegate)
        {
            return true;
        }

        public override void HandlePaste(ITextSelectionDelegate @delegate)
        {
            OnPaste?.Invoke();
            base.HandlePaste(@delegate);
        }

        public override void HandleCut(ITextSelectionDelegate @delegate)
        {
            OnCut?.Invoke();
            base.HandleCut(@delegate);
        }
    }

    private sealed class CustomTextSelectionToolbar : StatelessWidget
    {
        public Offset AnchorAbove { get; }

        public Offset AnchorBelow { get; }

        public Action? HandlePaste { get; }

        public Action? HandleCut { get; }

        public CustomTextSelectionToolbar(
            Offset anchorAbove,
            Offset anchorBelow,
            Action? handlePaste = null,
            Action? handleCut = null)
        {
            AnchorAbove = anchorAbove;
            AnchorBelow = anchorBelow;
            HandlePaste = handlePaste;
            HandleCut = handleCut;
        }

        public override Widget Build(BuildContext context)
        {
            return new TextSelectionToolbar(
                anchorAbove: AnchorAbove,
                anchorBelow: AnchorBelow,
                toolbarBuilder: (context, child) => new ColoredBox(color: MaterialColors.Pink, child: child),
                children:
                [
                    new TextSelectionToolbarTextButton(
                        padding: TextSelectionToolbarTextButton.GetPadding(0, 2),
                        onPressed: HandleCut,
                        child: new Text("Cut")),
                    new TextSelectionToolbarTextButton(
                        padding: TextSelectionToolbarTextButton.GetPadding(1, 2),
                        onPressed: HandlePaste,
                        child: new Text("Paste")),
                ]);
        }
    }

    private sealed class CustomStyleEditableText : EditableText
    {
        public CustomStyleEditableText(
            TextEditingController controller,
            Color cursorColor,
            FocusNode focusNode,
            TextStyle style,
            Key? key = null) : base(backgroundCursorColor: MaterialColors.Grey, key: key, controller: controller,
                cursorColor: cursorColor, focusNode: focusNode, style: style)
        {
        }

        public override State CreateState() => new CustomStyleEditableTextState();
    }

    private sealed class CustomStyleEditableTextState : EditableText.EditableTextState
    {
        public override TextSpan BuildTextSpan()
        {
            return new TextSpan(style: new TextStyle(FontStyle: FontStyle.Italic), text: Widget.Controller.Value.Text);
        }
    }

    private sealed class TransformedEditableText : StatefulWidget
    {
        public Offset Offset { get; }

        public Key TransformButtonKey { get; }

        public TransformedEditableText(Offset offset, Key transformButtonKey, Key? key = null) : base(key: key)
        {
            Offset = offset;
            TransformButtonKey = transformButtonKey;
        }

        public override State CreateState() => new TransformedEditableTextState();
    }

    private sealed class TransformedEditableTextState : State<TransformedEditableText>
    {
        private bool _isTransformed = false;

        private readonly TextEditingController _controller = new TextEditingController();

        private readonly FocusNode _focusNode = new FocusNode();

        public override void Dispose()
        {
            _controller.Dispose();
            _focusNode.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Column(
                        crossAxisAlignment: CrossAxisAlignment.Start,
                        children:
                        [
                            Transform.Translate(
                                offset: _isTransformed ? Widget.Offset : Offset.Zero,
                                child: new EditableText(
                                    controller: _controller,
                                    focusNode: _focusNode,
                                    style: Typography.Material2018().Black.TitleMedium!,
                                    cursorColor: MaterialColors.Blue,
                                    backgroundCursorColor: MaterialColors.Grey)),
                            new ElevatedButton(
                                key: Widget.TransformButtonKey,
                                onPressed: () => SetState(() => _isTransformed = !_isTransformed),
                                child: new Text("Toggle Transform")),
                        ])));
        }
    }

    private sealed class NoImplicitScrollPhysics : AlwaysScrollableScrollPhysics
    {
        public NoImplicitScrollPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override bool AllowImplicitScrolling => false;

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor)
        {
            return new NoImplicitScrollPhysics(parent: BuildParent(ancestor));
        }
    }

    private sealed class SkipPainting : SingleChildRenderObjectWidget
    {
        public SkipPainting(Widget child, Key? key = null) : base(key: key, child: child)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context) => new SkipPaintingRenderObject();
    }

    private sealed class SkipPaintingRenderObject : RenderProxyBox
    {
        public override void Paint(PaintingContext context, Offset offset)
        {
        }
    }

    private sealed class AccentColorTextEditingController : TextEditingController
    {
        public AccentColorTextEditingController(string text) : base(text: text)
        {
        }

        public override TextSpan BuildTextSpan(
            BuildContext context,
            TextStyle? style,
            bool withComposing)
        {
            Color color = Theme.Of(context).ColorScheme.Secondary;
            return base.BuildTextSpan(
                context: context,
                style: new TextStyle(Color: color),
                withComposing: withComposing);
        }
    }

    private sealed class TextEditingControllerImpl : TextEditingController
    {
        private readonly TextEditingController _innerController = new TextEditingController();

        public override void Clear() => _innerController.Clear();

        public override void ClearComposing() => _innerController.ClearComposing();

        public override TextSelection Selection
        {
            get => _innerController.Selection;
            set => _innerController.Selection = value;
        }

        public override string Text
        {
            get => _innerController.Text;
            set => _innerController.Text = value;
        }

        // The base constructor sets nothing, but reads the value before the inner controller exists.
        public override TextEditingValue Value
        {
            get => _innerController?.Value ?? TextEditingValue.Empty;
            set => _innerController.Value = value;
        }

        public override TextSpan BuildTextSpan(BuildContext context, TextStyle? style, bool withComposing) =>
            _innerController.BuildTextSpan(context, style, withComposing);
    }

    private sealed class TestScrollController : ScrollController
    {
        public bool Attached => HasListeners;
    }

    private sealed class FakeSpellCheckService : DefaultSpellCheckService
    {
        public Dictionary<string, List<SuggestionSpan>?> SuggestionSpansByText { get; }

        public int FetchSpellCheckSuggestionsCallCount { get; set; } = 0;

        public string? LastSpellCheckText { get; set; }

        public FakeSpellCheckService(Dictionary<string, List<SuggestionSpan>?>? suggestionSpansByText = null)
        {
            suggestionSpansByText ??= new Dictionary<string, List<SuggestionSpan>?>();
            SuggestionSpansByText = suggestionSpansByText;
        }

        public override async Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(
            Locale locale, string text)
        {
            FetchSpellCheckSuggestionsCallCount += 1;
            LastSpellCheckText = text;
            return SuggestionSpansByText.ContainsKey(text) ? SuggestionSpansByText.GetValueOrDefault(text) : [];
        }
    }

    private sealed class EditableTextStatefulMenu : StatefulWidget
    {
        public int Value { get; }

        public EditableTextStatefulMenu(int value)
        {
            Value = value;
        }

        public override State CreateState() => new EditableTextStatefulMenuState();
    }

    private sealed class EditableTextStatefulMenuState : State<EditableTextStatefulMenu>
    {
        public int InitialValue { get; set; }

        public override void InitState()
        {
            base.InitState();
            InitialValue = Widget.Value;
        }

        public override Widget Build(BuildContext context)
        {
            return new Text($"Initial: {InitialValue}, Current: {Widget.Value}", textDirection: TextDirection.Ltr);
        }
    }
}
