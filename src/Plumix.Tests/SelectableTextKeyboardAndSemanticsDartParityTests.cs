using System.Collections;
using System.Diagnostics;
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
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/selectable_text_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SelectableTextKeyboardAndSemanticsDartParityTests : SelectableTextDartTestBase
{
    [Fact(DisplayName = "Selectable text identifies as text field in semantics")]
    public void SelectableTextIdentifiesAsTextFieldInSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new SelectableText("some text")))));

        Assert.True(
            semantics.IncludesNodeWith(flags: SemanticsFlags.IsTextField
                | SemanticsFlags.IsFocusable
                | SemanticsFlags.IsReadOnly
                | SemanticsFlags.IsMultiline));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Selectable text rich text with spell out in semantics")]
    public void SelectableTextRichTextWithSpellOutInSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: SelectableText.Rich(new TextSpan(text: "some text", spellOut: true))))));

        Assert.True(
            semantics.IncludesNodeWith(
                attributedValue: new AttributedString(
                    "some text",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 9))]),
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.IsReadOnly
                    | SemanticsFlags.IsMultiline));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Selectable text rich text with locale in semantics")]
    public void SelectableTextRichTextWithLocaleInSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: SelectableText.Rich(new TextSpan(text: "some text", locale: "es-MX"))))));

        Assert.True(
            semantics.IncludesNodeWith(
                attributedValue: new AttributedString(
                    "some text",
                    attributes: [
                        new LocaleStringAttribute(
                            Range: new TextRange(Start: 0, End: 9),
                            Locale: "es-MX")]),
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.IsReadOnly
                    | SemanticsFlags.IsMultiline));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Selectable rich text with gesture recognizer has correct semantics")]
    public void SelectableRichTextWithGestureRecognizerHasCorrectSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        AddTearDown(recognizer.Dispose);

        tester.PumpWidget(
            OverlayWith(
                child: SelectableText.Rich(
                    new TextSpan(children: [
                        new TextSpan(text: "text"),
                        new TextSpan(
                            text: "link",
                            recognizer: With(recognizer, it => it.OnTap = () =>
                            {
                            }))
                    ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            actions: SemanticsActions.LongPress,
                            inputType: SemanticsInputType.Text,
                            children: [
                                new TestSemantics(children: [
                                    new TestSemantics(label: "text", textDirection: TextDirection.Ltr),
                                    new TestSemantics(
                                        flags: SemanticsFlags.IsLink,
                                        actions: SemanticsActions.Tap,
                                        label: "link",
                                        textDirection: TextDirection.Ltr)
                                ])])])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Keyboard Tests Shift test 1")]
    public void KeyboardTestsShiftTest1()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester, string text)
        {
            var focusNode = new FocusNode();
            AddTearDown(focusNode.Dispose);
            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new RawKeyboardListener(
                            focusNode: focusNode,
                            child: new SelectableText(text, maxLines: 3)))));
            tester.Tap(Find.ByType<SelectableText>());
            tester.PumpAndSettle();
            EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            controller = editableTextWidget.Controller;
        }
        SetupWidget(tester, "a big house");

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(-1, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Shift test 2")]
    public void KeyboardTestsShiftTest2()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester, string text)
        {
            var focusNode = new FocusNode();
            AddTearDown(focusNode.Dispose);
            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new RawKeyboardListener(
                            focusNode: focusNode,
                            child: new SelectableText(text, maxLines: 3)))));
            tester.Tap(Find.ByType<SelectableText>());
            tester.PumpAndSettle();
            EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            controller = editableTextWidget.Controller;
        }
        SetupWidget(tester, "abcdefghi");

        controller.Selection = TextSelection.Collapsed(offset: 3);
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(1, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Control Shift test")]
    public void KeyboardTestsControlShiftTest()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester, string text)
        {
            var focusNode = new FocusNode();
            AddTearDown(focusNode.Dispose);
            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new RawKeyboardListener(
                            focusNode: focusNode,
                            child: new SelectableText(text, maxLines: 3)))));
            tester.Tap(Find.ByType<SelectableText>());
            tester.PumpAndSettle();
            EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            controller = editableTextWidget.Controller;
        }
        SetupWidget(tester, "their big house");

        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowLeft);

        tester.PumpAndSettle();

        Assert.Equal(-5, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Down and up test")]
    public void KeyboardTestsDownAndUpTest()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester, string text)
        {
            var focusNode = new FocusNode();
            AddTearDown(focusNode.Dispose);
            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new RawKeyboardListener(
                            focusNode: focusNode,
                            child: new SelectableText(text, maxLines: 3)))));
            tester.Tap(Find.ByType<SelectableText>());
            tester.PumpAndSettle();
            EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            controller = editableTextWidget.Controller;
        }
        SetupWidget(tester, "a big house");

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();

        Assert.Equal(-11, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyUpEvent(LogicalKeyboardKey.ArrowUp);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Down and up test 2")]
    public void KeyboardTestsDownAndUpTest2()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester, string text)
        {
            var focusNode = new FocusNode();
            AddTearDown(focusNode.Dispose);
            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new RawKeyboardListener(
                            focusNode: focusNode,
                            child: new SelectableText(text, maxLines: 3)))));
            tester.Tap(Find.ByType<SelectableText>());
            tester.PumpAndSettle();
            EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            controller = editableTextWidget.Controller;
        }
        SetupWidget(tester, "a big house\njumped over a mouse\nOne more line yay");

        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
        }

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(12, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(32, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(12, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(-5, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Copy test")]
    public void CopyTest()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);

        string clipboardContent = "";
        SetMockPlatformHandler(
            methodCall =>
            {
                if (methodCall.Method == "Clipboard.setData")
                {
                    clipboardContent = (string)((IDictionary)methodCall.Arguments!)["text"]!;
                }
                else if (methodCall.Method == "Clipboard.getData")
                {
                    return new Dictionary<string, object?> { ["text"] = clipboardContent };
                }

                return null;
            });
        const string testValue = "a big house\njumped over a mouse";
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new RawKeyboardListener(
                        focusNode: focusNode,
                        child: new SelectableText(testValue, maxLines: 3)))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;
        focusNode.RequestFocus();
        tester.Pump();

        tester.Tap(Find.ByType<SelectableText>());
        tester.PumpAndSettle();

        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        // Select the first 5 characters.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        // Copy them.
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyC);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        Assert.Equal("a big", clipboardContent);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Select all test")]
    public void SelectAllTest()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        const string testValue = "a big house\njumped over a mouse";
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new RawKeyboardListener(
                        focusNode: focusNode,
                        child: new SelectableText(testValue, maxLines: 3)))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;
        focusNode.RequestFocus();
        tester.Pump();

        tester.Tap(Find.ByType<SelectableText>());
        tester.PumpAndSettle();

        // Select All.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(31, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "keyboard selection should call onSelectionChanged")]
    public void KeyboardSelectionShouldCallOnSelectionChanged()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        TextSelection? newSelection = null;
        const string testValue = "a big house\njumped over a mouse";
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new RawKeyboardListener(
                        focusNode: focusNode,
                        child: new SelectableText(
                            testValue,
                            maxLines: 3,
                            onSelectionChanged: (selection, cause) =>
                            {
                                Assert.Null(newSelection);
                                newSelection = selection;
                            })))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;
        focusNode.RequestFocus();
        tester.Pump();

        tester.Tap(Find.ByType<SelectableText>());
        tester.PumpAndSettle();
        Assert.Equal(31, newSelection!.Value.BaseOffset);
        Assert.Equal(31, newSelection!.Value.ExtentOffset);
        newSelection = null;

        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        // Select the first 5 characters.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
            Assert.Equal(0, newSelection!.Value.BaseOffset);
            Assert.Equal(i + 1, newSelection!.Value.ExtentOffset);
            newSelection = null;
        }
    }

    [Fact(DisplayName = "Changing positions of selectable text")]
    public void ChangingPositionsOfSelectableText()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        List<KeyEvent> events = [];

        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new SelectableText("a big house", key: key1, maxLines: 3),
                                new SelectableText("another big house", key: key2, maxLines: 3)
                            ])))));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController c1 = editableTextWidget.Controller;

        tester.Tap(Find.ByType<EditableText>().First);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new SelectableText("another big house", key: key2, maxLines: 3),
                                new SelectableText("a big house", key: key1, maxLines: 3)
                            ])))));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().Last);
        c1 = editableTextWidget.Controller;

        Assert.Equal(-10, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Changing focus test")]
    public void ChangingFocusTest()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        List<KeyEvent> events = [];

        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new SelectableText("a big house", key: key1, maxLines: 3),
                                new SelectableText("another big house", key: key2, maxLines: 3)
                            ])))));

        EditableText editableTextWidget1 = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController c1 = editableTextWidget1.Controller;

        EditableText editableTextWidget2 = tester.Widget<EditableText>(Find.ByType<EditableText>().Last);
        TextEditingController c2 = editableTextWidget2.Controller;

        tester.Tap(Find.ByType<SelectableText>().First);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
        Assert.Equal(0, c2.Selection.ExtentOffset - c2.Selection.BaseOffset);

        tester.Tap(Find.ByType<SelectableText>().Last);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
        Assert.Equal(-5, c2.Selection.ExtentOffset - c2.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Caret works when maxLines is null")]
    public void CaretWorksWhenMaxLinesIsNull()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("x")));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(-1, controller.Selection.BaseOffset);

        // Tap the selection handle to bring up the "paste / select all" menu.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is

        // Confirm that the selection was updated.
        Assert.Equal(0, controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "SelectableText baseline alignment no-strut")]
    public void SelectableTextBaselineAlignmentNoStrut()
    {
        FrameworkDartTester tester = Tester;
        Key keyA = new UniqueKey();
        Key keyB = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Row(
                    crossAxisAlignment: CrossAxisAlignment.Baseline,
                    textBaseline: TextBaseline.Alphabetic,
                    children: [
                        new Expanded(
                            child: new SelectableText(
                                "A",
                                key: keyA,
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 10.0),
                                strutStyle: StrutStyle.Disabled)),
                        new Text("abc", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0)),
                        new Expanded(
                            child: new SelectableText(
                                "B",
                                key: keyB,
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 30.0),
                                strutStyle: StrutStyle.Disabled))
                    ])));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  A    abc  B
        //  -------------  baseline
        //  2.5  5    7.5  space below the baseline = 0.25 * fontSize
        //  -------------  rowBottomY
        double rowBottomY = tester.GetBottomLeft(Find.ByType<Row>()).Dy;
        Assert.Equal(rowBottomY - 5.0, tester.GetBottomLeft(Find.ByKey(keyA)).Dy);
        Assert.Equal(rowBottomY - 2.5, tester.GetBottomLeft(Find.Text("abc")).Dy);
        Assert.Equal(rowBottomY, tester.GetBottomLeft(Find.ByKey(keyB)).Dy);
    }

    [Fact(DisplayName = "SelectableText baseline alignment")]
    public void SelectableTextBaselineAlignment()
    {
        FrameworkDartTester tester = Tester;
        Key keyA = new UniqueKey();
        Key keyB = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Row(
                    crossAxisAlignment: CrossAxisAlignment.Baseline,
                    textBaseline: TextBaseline.Alphabetic,
                    children: [
                        new Expanded(
                            child: new SelectableText(
                                "A",
                                key: keyA,
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 10.0))),
                        new Text("abc", style: new TextStyle(FontFamily: "FlutterTest", FontSize: 20.0)),
                        new Expanded(
                            child: new SelectableText(
                                "B",
                                key: keyB,
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 30.0)))
                    ])));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  A    abc  B
        //  -------------  baseline
        //  2.5  5    7.5  space below the baseline = 0.25 * fontSize
        //  -------------  rowBottomY
        double rowBottomY = tester.GetBottomLeft(Find.ByType<Row>()).Dy;
        Assert.Equal(rowBottomY - 5.0, tester.GetBottomLeft(Find.ByKey(keyA)).Dy);
        Assert.Equal(rowBottomY - 2.5, tester.GetBottomLeft(Find.Text("abc")).Dy);
        Assert.Equal(rowBottomY, tester.GetBottomLeft(Find.ByKey(keyB)).Dy);
    }

    [Fact(DisplayName = "SelectableText semantics")]
    public void SelectableTextSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new SelectableText("Guten Tag", key: key)));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    TestSemantics.RootChild(
                        textDirection: TextDirection.Ltr,
                        value: "Guten Tag",
                        actions: SemanticsActions.LongPress,
                        inputType: SemanticsInputType.Text,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsMultiline)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        tester.Tap(Find.ByKey(key));
        tester.Pump();

        controller.Selection = TextSelection.Collapsed(offset: 9);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        value: "Guten Tag",
                        textSelection: TextSelection.Collapsed(offset: 9),
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.SetSelection,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Selection = TextSelection.Collapsed(offset: 4);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        textSelection: TextSelection.Collapsed(offset: 4),
                        value: "Guten Tag",
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        textSelection: TextSelection.Collapsed(offset: 0),
                        value: "Guten Tag",
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SelectableText semantics, with semanticsLabel")]
    public void SelectableTextSemanticsWithSemanticsLabel()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new SelectableText("Guten Tag", semanticsLabel: "German greeting for good day", key: key)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        actions: SemanticsActions.LongPress,
                        label: "German greeting for good day",
                        textDirection: TextDirection.Ltr)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SelectableText semantics, enableInteractiveSelection = false")]
    public void SelectableTextSemanticsEnableInteractiveSelectionFalse()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(child: new SelectableText("Guten Tag", key: key, enableInteractiveSelection: false)));

        tester.Tap(Find.ByKey(key));
        tester.Pump();

        // Absent the following because enableInteractiveSelection: false
        // SemanticsAction.moveCursorBackwardByCharacter,
        // SemanticsAction.moveCursorBackwardByWord,
        // SemanticsAction.setSelection,
        // SemanticsAction.paste,
        // SelectableText act like a text widget when enableInteractiveSelection
        // is false. It will not respond to any pointer event.
        // SemanticsFlag.isFocused,
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Guten Tag",
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SelectableText semantics for selections")]
    public void SelectableTextSemanticsForSelections()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new SelectableText("Hello", key: key)));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Hello",
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        // Focus the selectable text
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        controller.Selection = TextSelection.Collapsed(offset: 5);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Hello",
                        textSelection: TextSelection.Collapsed(offset: 5),
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.SetSelection,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Selection = new TextSelection(BaseOffset: 5, ExtentOffset: 3);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Hello",
                        textSelection: new TextSelection(BaseOffset: 5, ExtentOffset: 3),
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        actions: SemanticsActions.LongPress
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.Copy,
                        flags: SemanticsFlags.IsReadOnly
                            | SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsMultiline
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "semantic nodes of offscreen recognizers are marked hidden")]
    public void SemanticNodesOfOffscreenRecognizersAreMarkedHidden()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/100395.
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle(FontSize: 200);
        const string onScreenText = "onscreen\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n";
        const string offScreenText = "off screen";
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        var recognizer = new TapGestureRecognizer();
        AddTearDown(recognizer.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new SingleChildScrollView(
                    controller: controller,
                    child: SelectableText.Rich(
                        new TextSpan(
                            children: [
                                new TextSpan(text: onScreenText),
                                new TextSpan(
                                    text: offScreenText,
                                    recognizer: With(recognizer, it => it.OnTap = () =>
                                    {
                                    }))
                            ],
                            style: textStyle),
                        textDirection: TextDirection.Ltr))));

        var expectedSemantics = TestSemantics.Root(children: [
            new TestSemantics(
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(
                                    flags: SemanticsFlags.HasImplicitScrolling,
                                    actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                                    children: [
                                        new TestSemantics(
                                            actions: SemanticsActions.LongPress,
                                            inputType: SemanticsInputType.Text,
                                            children: [
                                                new TestSemantics(children: [
                                                    new TestSemantics(
                                                        label: "onscreen\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden | SemanticsFlags.IsLink,
                                                        actions: SemanticsActions.Tap,
                                                        label: "off screen",
                                                        textDirection: TextDirection.Ltr)
                                                ])])])])])])]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);

        // Test shows on screen.
        Assert.Equal(0.0, controller.Offset);
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(8, SemanticsActions.ShowOnScreen);
        tester.PumpAndSettle();
        Assert.True(controller.Offset != 0.0);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SelectableText change selection with semantics")]
    public void SelectableTextChangeSelectionWithSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new SelectableText("Hello", key: key)));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Focus the selectable text.
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        controller.Selection = new TextSelection(BaseOffset: 5, ExtentOffset: 5);
        tester.Pump();

        const int inputFieldId = 2;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            value: "Hello",
                            textSelection: TextSelection.Collapsed(offset: 5),
                            textDirection: TextDirection.Ltr,
                            inputType: SemanticsInputType.Text,
                            actions: SemanticsActions.LongPress
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection,
                            flags: SemanticsFlags.IsReadOnly
                                | SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.IsMultiline
                                | SemanticsFlags.IsFocused)])]),
            ignoreTransform: true,
            ignoreRect: true);

        // Move cursor back once.
        semanticsOwner.PerformAction(
            inputFieldId,
            SemanticsActions.SetSelection,
            new Dictionary<object, object?> { ["base"] = 4, ["extent"] = 4 });
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4), controller.Selection);

        // Move cursor to front.
        semanticsOwner.PerformAction(
            inputFieldId,
            SemanticsActions.SetSelection,
            new Dictionary<object, object?> { ["base"] = 0, ["extent"] = 0 });
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 0), controller.Selection);

        // Select all.
        semanticsOwner.PerformAction(
            inputFieldId,
            SemanticsActions.SetSelection,
            new Dictionary<object, object?> { ["base"] = 0, ["extent"] = 5 });
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            value: "Hello",
                            textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 5),
                            textDirection: TextDirection.Ltr,
                            inputType: SemanticsInputType.Text,
                            actions: SemanticsActions.LongPress
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection
                                | SemanticsActions.Copy,
                            flags: SemanticsFlags.IsReadOnly
                                | SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.IsMultiline
                                | SemanticsFlags.IsFocused)])]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Can activate SelectableText with explicit controller via semantics")]
    public void CanActivateSelectableTextWithExplicitControllerViaSemantics()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/17801
        const string testValue = "Hello";

        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new SelectableText(testValue, key: key)));

        const int inputFieldId = 2;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            inputType: SemanticsInputType.Text,
                            flags: SemanticsFlags.IsReadOnly
                                | SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.IsMultiline,
                            actions: SemanticsActions.LongPress,
                            value: testValue,
                            textDirection: TextDirection.Ltr)])]),
            ignoreRect: true,
            ignoreTransform: true);

        semanticsOwner.PerformAction(inputFieldId, SemanticsActions.LongPress);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            inputType: SemanticsInputType.Text,
                            flags: SemanticsFlags.IsReadOnly
                                | SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.IsMultiline
                                | SemanticsFlags.IsFocused,
                            actions: SemanticsActions.LongPress
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection,
                            value: testValue,
                            textDirection: TextDirection.Ltr,
                            textSelection: new TextSelection(
                                BaseOffset: testValue.Length,
                                ExtentOffset: testValue.Length))])]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "default SelectableText debugFillProperties")]
    public void DefaultSelectableTextDebugFillProperties()
    {
        FrameworkDartTester tester = Tester;
        var builder = new DiagnosticPropertiesBuilder();

        new SelectableText("something").DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(["data: something"], description);
    }

    [DebugOnlyFact(DisplayName = "SelectableText implements debugFillProperties")]
    public void SelectableTextImplementsDebugFillProperties()
    {
        FrameworkDartTester tester = Tester;
        var builder = new DiagnosticPropertiesBuilder();

        // Not checking controller, inputFormatters, focusNode.
        new SelectableText(
            "something",
            style: new TextStyle(Color: new Color(0xFF00FF00)),
            textAlign: TextAlign.End,
            textDirection: TextDirection.Ltr,
            textScaler: TextScaler.NoScaling,
            autofocus: true,
            showCursor: true,
            minLines: 2,
            maxLines: 10,
            cursorWidth: 1.0,
            cursorHeight: 1.0,
            cursorRadius: Radius.Zero,
            cursorColor: new Color(0xFF00FF00),
            scrollPhysics: new ClampingScrollPhysics(),
            scrollBehavior: new ScrollBehavior(),
            semanticsLabel: "something else",
            enableInteractiveSelection: false).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(
            [
                "data: something",
                "semanticsLabel: something else",
                $"style: TextStyle(inherit: true, color: {new Color(0xFF00FF00)})",
                "autofocus: true",
                "showCursor: true",
                "minLines: 2",
                "maxLines: 10",
                "textAlign: end",
                "textDirection: ltr",
                "textScaler: no scaling",
                "cursorWidth: 1.0",
                "cursorHeight: 1.0",
                "cursorRadius: Radius.circular(0.0)",
                $"cursorColor: {new Color(0xFF00FF00)}",
                "selection disabled",
                "scrollPhysics: ClampingScrollPhysics",
                "scrollBehavior: ScrollBehavior"
            ],
            description);
    }
}
