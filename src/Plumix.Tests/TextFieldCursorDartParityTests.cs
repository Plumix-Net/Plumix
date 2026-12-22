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

// Dart parity source: material_ui/test/text_field_test.dart
// Dart parity source: material_ui/test/text_field_cursor_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldCursorDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "uses DefaultSelectionStyle for selection and cursor colors if provided")]
    public void UsesDefaultSelectionStyleForSelectionAndCursorColorsIfProvided()
    {
        FrameworkDartTester tester = Tester;
        Color selectionColor = MaterialColors.Orange;
        Color cursorColor = MaterialColors.Red;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new DefaultSelectionStyle(
                        selectionColor: selectionColor,
                        cursorColor: cursorColor,
                        child: new TextField(autofocus: true)))));
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(selectionColor, state.Widget.SelectionColor);
        Assert.Equal(cursorColor, state.Widget.CursorColor);
    }

    [Fact(DisplayName = "Use error cursor color when an InputDecoration with an errorText or error widget is provided")]
    public void UseErrorCursorColorWhenAnInputDecorationWithAnErrorTextOrErrorWidgetIsProvided()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        autofocus: true,
                        decoration: new InputDecoration(
                            error: new Text("error"),
                            errorStyle: new TextStyle(Color: MaterialColors.Teal))))));
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Teal, state.Widget.CursorColor);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        autofocus: true,
                        decoration: new InputDecoration(
                            errorText: "error",
                            errorStyle: new TextStyle(Color: MaterialColors.Teal))))));
        tester.Pump();
        state = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Teal, state.Widget.CursorColor);
    }

    [Fact(DisplayName = "sets cursorOpacityAnimates on EditableText correctly")]
    public void SetsCursorOpacityAnimatesOnEditableTextCorrectly()
    {
        FrameworkDartTester tester = Tester;
        // True
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new TextField(autofocus: true, cursorOpacityAnimates: true))));
        tester.Pump();
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.True(editableText.CursorOpacityAnimates);

        // False
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new TextField(autofocus: true, cursorOpacityAnimates: false))));
        tester.Pump();
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.CursorOpacityAnimates);
    }

    [Fact(DisplayName = "Cursor blinks")]
    public void CursorBlinks()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(child: new TextField(decoration: new InputDecoration(hintText: "Placeholder"))));
        tester.ShowKeyboard(Find.ByType<TextField>());

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Check that the cursor visibility toggles after each blink interval.
        void CheckCursorToggle()
        {
            bool initialShowCursor = editableText.CursorCurrentlyVisible;
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(!initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval / 10);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(!initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
        }

        CheckCursorToggle();
        tester.ShowKeyboard(Find.ByType<TextField>());

        // Try the test again with a nonempty EditableText.
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: "X", selection: TextSelection.Collapsed(offset: 1)));
        tester.Idle();
        Assert.Equal(editableText, tester.State<State>(Find.ByType<EditableText>()));
        CheckCursorToggle();
    }

    // Regression test for https://github.com/flutter/flutter/issues/78918.
    [Fact(DisplayName = "RenderEditable sets correct text editing value")]
    public void RenderEditableSetsCorrectTextEditingValue()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "how are you");
        var icon = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        controller: controller,
                        decoration: new InputDecoration(
                            suffixIcon: new IconButton(
                                key: icon,
                                icon: new Icon(Icons.Cancel),
                                onPressed: () => controller.Clear()))))));

        tester.Tap(Find.ByKey(icon));
        tester.Pump();
        Assert.Equal("", controller.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 0), controller.Selection);
    }

    [Theory(DisplayName = "Cursor radius is 2.0")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CursorRadiusIs20(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField())));

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        Assert.Equal(Radius.Circular(2.0), renderEditable.CursorRadius);
    }

    [Fact(DisplayName = "cursor has expected defaults")]
    public void CursorHasExpectedDefaults()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new TextField()));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.Equal(2.0, textField.CursorWidth);
        Assert.Null(textField.CursorHeight);
        Assert.Null(textField.CursorRadius);
    }

    [Fact(DisplayName = "cursor has expected radius value")]
    public void CursorHasExpectedRadiusValue()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new TextField(cursorRadius: Radius.Circular(3.0))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.Equal(2.0, textField.CursorWidth);
        Assert.Equal(Radius.Circular(3.0), textField.CursorRadius);
    }

    [Fact(DisplayName = "clipBehavior has expected defaults")]
    public void ClipBehaviorHasExpectedDefaults()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new TextField()));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.Equal(Clip.HardEdge, textField.ClipBehavior);
    }

    [Fact(DisplayName = "Overflowing a line with spaces stops the cursor at the end")]
    public void OverflowingALineWithSpacesStopsTheCursorAtTheEnd()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(child: new TextField(key: textFieldKey, controller: controller, maxLines: null))));
        Assert.Equal(-1, controller.Selection.BaseOffset);
        Assert.Equal(-1, controller.Selection.ExtentOffset);

        const string testValueOneLine = "enough text to be exactly at the end of the line.";
        tester.EnterText(Find.ByType<TextField>(), testValueOneLine);
        SkipPastScrollingAnimation(tester);

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();
        Size oneLineInputSize = inputBox.Size;

        tester.TapAt(TextOffsetToPosition(tester, testValueOneLine.Length));
        tester.Pump();

        const string testValueTwoLines = "enough text to overflow the first line and go to the second";
        tester.EnterText(Find.ByType<TextField>(), testValueTwoLines);
        SkipPastScrollingAnimation(tester);

        Assert.Equal(FindInputBox(), inputBox);
        inputBox = FindInputBox();
        Assert.True(inputBox.Size.Height > oneLineInputSize.Height);
        Size twoLineInputSize = inputBox.Size;

        // Enter a string with the same number of characters as testValueTwoLines,
        // but where the overflowing part is all spaces. Assert that it only renders
        // on one line.
        string testValueSpaces = $"{testValueOneLine}          ";
        Assert.Equal(testValueTwoLines.Length, testValueSpaces.Length);
        tester.EnterText(Find.ByType<TextField>(), testValueSpaces);
        SkipPastScrollingAnimation(tester);

        Assert.Equal(FindInputBox(), inputBox);
        inputBox = FindInputBox();
        Assert.Equal(oneLineInputSize.Height, inputBox.Size.Height);

        // Swapping the final space for a letter causes it to wrap to 2 lines.
        string testValueSpacesOverflow = $"{testValueOneLine}         a";
        Assert.Equal(testValueTwoLines.Length, testValueSpacesOverflow.Length);
        tester.EnterText(Find.ByType<TextField>(), testValueSpacesOverflow);
        SkipPastScrollingAnimation(tester);

        Assert.Equal(FindInputBox(), inputBox);
        inputBox = FindInputBox();
        Assert.Equal(twoLineInputSize.Height, inputBox.Size.Height);

        // Positioning the cursor at the end of a line overflowing with spaces puts
        // it inside the input still.
        tester.EnterText(Find.ByType<TextField>(), testValueSpaces);
        SkipPastScrollingAnimation(tester);
        tester.TapAt(TextOffsetToPosition(tester, testValueSpaces.Length));
        tester.Pump();

        double inputWidth = FindRenderEditable(tester).Size.Width;
        Offset cursorOffsetSpaces = FindRenderEditable(tester).GetLocalRectForCaret(
            new TextPosition(Offset: testValueSpaces.Length)).BottomRight;

        Assert.Equal(inputWidth - CaretGap, cursorOffsetSpaces.Dx);
    }

    [Fact(DisplayName = "Overflowing a line with spaces stops the cursor at the end (rtl direction)")]
    public void OverflowingALineWithSpacesStopsTheCursorAtTheEndRtlDirection()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new TextField(textDirection: TextDirection.Rtl, maxLines: null)));

        const string testValueOneLine = "enough text to be exactly at the end of the line.";
        string testValueSpaces = $"{testValueOneLine}          ";

        // Positioning the cursor at the end of a line overflowing with spaces puts
        // it inside the input still.
        tester.EnterText(Find.ByType<TextField>(), testValueSpaces);
        SkipPastScrollingAnimation(tester);
        tester.TapAt(TextOffsetToPosition(tester, testValueSpaces.Length));
        tester.Pump();

        Offset cursorOffsetSpaces = FindRenderEditable(tester).GetLocalRectForCaret(
            new TextPosition(Offset: testValueSpaces.Length)).TopLeft;

        Assert.True(cursorOffsetSpaces.Dx >= 0);
    }

    [Fact(DisplayName = "Caret center position")]
    public void CaretCenterPosition()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new Theme(
                    data: new ThemeData(useMaterial3: false),
                    child: new SizedBox(
                        width: 300.0,
                        child: new TextField(textAlign: TextAlign.Center, decoration: null, useDecoration: false)))));

        RenderEditable editable = FindRenderEditable(tester);

        tester.EnterText(Find.ByType<TextField>(), "abcd");
        tester.Pump();

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 4)).TopLeft);
        Assert.Equal(431, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 3)).TopLeft);
        Assert.Equal(415, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);
        Assert.Equal(399, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 1)).TopLeft);
        Assert.Equal(383, topLeft.Dx);
    }

    [Fact(DisplayName = "Caret indexes into trailing whitespace center align")]
    public void CaretIndexesIntoTrailingWhitespaceCenterAlign()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new Theme(
                    data: new ThemeData(useMaterial3: false),
                    child: new SizedBox(
                        width: 300.0,
                        child: new TextField(textAlign: TextAlign.Center, decoration: null, useDecoration: false)))));

        RenderEditable editable = FindRenderEditable(tester);

        tester.EnterText(Find.ByType<TextField>(), "abcd    ");
        tester.Pump();

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 7)).TopLeft);
        Assert.Equal(479, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 8)).TopLeft);
        Assert.Equal(495, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 4)).TopLeft);
        Assert.Equal(431, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 3)).TopLeft);
        Assert.Equal(415, topLeft.Dx); // Should be same as equivalent in 'Caret center position'

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);
        Assert.Equal(399, topLeft.Dx); // Should be same as equivalent in 'Caret center position'

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 1)).TopLeft);
        Assert.Equal(383, topLeft.Dx); // Should be same as equivalent in 'Caret center position'
    }

    [Fact(DisplayName = "Caret rtl with changing width")]
    public void CaretRtlWithChangingWidth()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        StateSetter setState = null!;
        bool isWide = false;
        const double wideWidth = 300.0;
        const double narrowWidth = 200.0;
        var style = new TextStyle(FontSize: 10, Height: 1.0, LetterSpacing: 0.0, WordSpacing: 0.0);
        const double caretWidth = 2.0;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            Boilerplate(
                child: new StatefulBuilder(builder: (context, setter) =>
                {
                    setState = setter;
                    return new SizedBox(
                        width: isWide ? wideWidth : narrowWidth,
                        child: new TextField(
                            key: textFieldKey,
                            controller: controller,
                            textDirection: TextDirection.Rtl,
                            style: style));
                })));

        // The cursor is on the right of the input because it's RTL.
        RenderEditable editable = FindRenderEditable(tester);
        double cursorRight = editable.GetLocalRectForCaret(
            new TextPosition(Offset: controller.Value.Text.Length)).TopRight.Dx;
        double inputWidth = editable.Size.Width;
        Assert.Equal(narrowWidth, inputWidth);
        Assert.Equal(inputWidth - CaretGap, cursorRight);

        const string text = "12345";
        // After entering some text, the cursor is placed to the left of the text
        // because the paragraph's writing direction is RTL.
        tester.EnterText(Find.ByType<TextField>(), text);
        tester.Pump();
        editable = FindRenderEditable(tester);
        cursorRight = editable.GetLocalRectForCaret(new TextPosition(Offset: controller.Value.Text.Length)).TopRight.Dx;
        inputWidth = editable.Size.Width;
        Assert.Equal(inputWidth - CaretGap - text.Length * 10 - caretWidth, cursorRight);

        // Since increasing the width of the input moves its right edge further to
        // the right, the cursor has followed this change and still appears on the
        // right of the input.
        setState(() =>
        {
            isWide = true;
        });
        tester.Pump();
        editable = FindRenderEditable(tester);
        cursorRight = editable.GetLocalRectForCaret(new TextPosition(Offset: controller.Value.Text.Length)).TopRight.Dx;
        inputWidth = editable.Size.Width;
        Assert.Equal(wideWidth, inputWidth);
        Assert.Equal(inputWidth - CaretGap - text.Length * 10 - caretWidth, cursorRight);
    }

    [DebugOnlyFact(DisplayName = "TextField at rest does not push any layers with alwaysNeedsAddToScene")]
    public void TextFieldAtRestDoesNotPushAnyLayersWithAlwaysNeedsAddToScene()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField()))));

        Assert.False(tester.Layers.Any(layer => layer.DebugSubtreeNeedsAddToScene!.Value));
    }

    [DebugOnlyFact(DisplayName = "Focused TextField does not push any layers with alwaysNeedsAddToScene")]
    public void FocusedTextFieldDoesNotPushAnyLayersWithAlwaysNeedsAddToScene()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(focusNode: focusNode)))));
        tester.ShowKeyboard(Find.ByType<TextField>());

        Assert.True(focusNode.HasFocus);
        Assert.False(tester.Layers.Any(layer => layer.DebugSubtreeNeedsAddToScene!.Value));
    }

    [DebugOnlyFact(
        DisplayName = "TextField does not push any layers with alwaysNeedsAddToScene after toolbar is dismissed")]
    public void TextFieldDoesNotPushAnyLayersWithAlwaysNeedsAddToSceneAfterToolbarIsDismissed()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(focusNode: focusNode)))));

        tester.ShowKeyboard(Find.ByType<TextField>());

        // Bring up the toolbar.
        const string testValue = "A B C";
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(text: testValue));
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);
        Assert.True(state.ShowToolbar());
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Copy")); // Toolbar is visible

        // Hide the toolbar
        focusNode.Unfocus();
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Copy")); // Toolbar is not visible

        Assert.False(tester.Layers.Any(layer => layer.DebugSubtreeNeedsAddToScene!.Value));
    }

    [Fact(DisplayName = "cursor blinking respects TickerMode")]
    public void CursorBlinkingRespectsTickerMode()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        Widget Builder(bool tickerMode)
        {
            return new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TickerMode(enabled: tickerMode, child: new TextField(focusNode: focusNode)))));
        }

        // TickerMode is on, cursor is blinking.
        tester.PumpWidget(Builder(tickerMode: true));
        tester.ShowKeyboard(Find.ByType<TextField>());
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable editable = state.RenderEditableObject;
        Assert.True(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.True(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);

        // TickerMode is off, cursor does not blink.
        tester.PumpWidget(Builder(tickerMode: false));
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);

        // TickerMode is on, cursor blinks again.
        tester.PumpWidget(Builder(tickerMode: true));
        Assert.True(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.True(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);

        // Dismissing focus while tickerMode is off does not start cursor blinking
        // when tickerMode is turned on again.
        tester.PumpWidget(Builder(tickerMode: false));
        focusNode.Unfocus();
        tester.Pump();
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.PumpWidget(Builder(tickerMode: true));
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);

        // Focusing while tickerMode is off does not start cursor blinking...
        tester.PumpWidget(Builder(tickerMode: false));
        tester.ShowKeyboard(Find.ByType<TextField>());
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);

        // ... but it does start when tickerMode is switched on again.
        tester.PumpWidget(Builder(tickerMode: true));
        Assert.True(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.False(editable.ShowCursor.Value);
        tester.Pump(state.CursorBlinkInterval);
        Assert.True(editable.ShowCursor.Value);
    }

    [Theory(DisplayName = "magnifier TextField cursor appears only when focused")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void MagnifierTextFieldCursorAppearsOnlyWhenFocused(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        var focusNode = new FocusNode(debugLabel: "Test Node");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            focusNode: focusNode,
                            dragStartBehavior: DragStartBehavior.Down,
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierInfo = localMagnifierInfo;
                                    return fakeMagnifier;
                                }))))));

        Offset fieldCenter = tester.GetCenter(Find.ByType<EditableText>());
        TestGesture gesture = tester.StartGesture(fieldCenter, kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(30, 0));
        tester.PumpAndSettle();

        // The blinking cursor should NOT be shown.
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(focusNode.HasFocus);
        Assert.False(editableTextState.CursorCurrentlyVisible);

        // Simulate long press again.
        tester.Pump();
        tester.LongPress(Find.ByType<EditableText>());
        tester.PumpAndSettle();

        // The blinking cursor should now be shown.
        Assert.True(focusNode.HasFocus);
        Assert.True(editableTextState.CursorCurrentlyVisible);
    }

    [Fact(DisplayName = "Cursor should not blink when long-pressing to show floating cursor.")]
    public void CursorShouldNotBlinkWhenLongPressingToShowFloatingCursor()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abcdefghijklmnopqr");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(autofocus: true, controller: controller, cursorOpacityAnimates: false)))));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        void CheckCursorBlinking(bool isBlinking = true)
        {
            bool initialShowCursor = true;
            if (isBlinking)
            {
                initialShowCursor = state.RenderEditableObject.ShowCursor.Value;
            }

            tester.Pump(state.CursorBlinkInterval);
            Assert.Equal(isBlinking ? !initialShowCursor : initialShowCursor, state.CursorCurrentlyVisible);
            tester.Pump(state.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, state.CursorCurrentlyVisible);
            tester.Pump(state.CursorBlinkInterval);
            Assert.Equal(isBlinking ? !initialShowCursor : initialShowCursor, state.CursorCurrentlyVisible);
            tester.Pump(state.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, state.CursorCurrentlyVisible);
        }

        // Wait for autofocus.
        tester.PumpAndSettle();
        // Before long-pressing, the cursor should blink.
        CheckCursorBlinking();

        TestGesture gesture = tester.StartGesture(
            tester.GetTopLeft(Find.ByType<TextField>()),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);
        // When long-pressing, the cursor shouldn't blink.
        CheckCursorBlinking(isBlinking: false);
        gesture.MoveBy(new Offset(20, 0));
        tester.Pump();
        // When long-pressing and dragging to move the cursor, the cursor shouldn't blink.
        CheckCursorBlinking(isBlinking: false);
        gesture.Up();
        // After finishing the long-press, the cursor should blink.
        CheckCursorBlinking();
    }

    [Fact(DisplayName = "Cursor does not show when not focused")]
    public void CursorDoesNotShowWhenNotFocused()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/106512 .
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new TextField(focusNode: focusNode, autofocus: true))));
        Debug.Assert(focusNode.HasFocus);
        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        focusNode.Unfocus();
        tester.Pump();

        for (int i = 0; i < 10; i += 10)
        {
            // Make sure it does not paint for a period of time.
            PaintsExactlyCountTimes(renderEditable, "drawRect", 0);
            Assert.False(tester.HasRunningAnimations);
            tester.Pump(TimeSpan.FromMilliseconds(29));
        }

        // Refocus and it should paint the caret.
        focusNode.RequestFocus();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.ThrowsAny<Exception>(() => PaintsExactlyCountTimes(renderEditable, "drawRect", 0));
    }

    [Fact(DisplayName = "Cursor animates on iOS")]
    public void CursorAnimatesOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField())));

        Finder textFinder = Find.ByType<TextField>();
        tester.Tap(textFinder);
        tester.Pump();

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        Assert.Equal(1.0, renderEditable.CursorColor!.Opacity);

        int walltimeMicrosecond = 0;
        double lastVerifiedOpacity = 1.0;

        void VerifyKeyFrame(double opacity, int at)
        {
            const int delta = 1;
            Debug.Assert(at - delta > walltimeMicrosecond);
            tester.Pump(TimeSpan.FromMicroseconds(at - delta - walltimeMicrosecond));

            // Instead of verifying the opacity at each key frame, this function
            // verifies the opacity immediately *before* each key frame to avoid
            // fp precision issues.
            MoreOrLessEquals(lastVerifiedOpacity, renderEditable.CursorColor!.Opacity, 0.01);

            walltimeMicrosecond = at - delta;
            lastVerifiedOpacity = opacity;
        }

        VerifyKeyFrame(opacity: 1.0, at: 500000);
        VerifyKeyFrame(opacity: 0.75, at: 537500);
        VerifyKeyFrame(opacity: 0.5, at: 575000);
        VerifyKeyFrame(opacity: 0.25, at: 612500);
        VerifyKeyFrame(opacity: 0.0, at: 650000);
        VerifyKeyFrame(opacity: 0.0, at: 850000);
        VerifyKeyFrame(opacity: 0.25, at: 887500);
        VerifyKeyFrame(opacity: 0.5, at: 925000);
        VerifyKeyFrame(opacity: 0.75, at: 962500);
        VerifyKeyFrame(opacity: 1.0, at: 1000000);
    }

    [Theory(DisplayName = "Cursor does not animate on non-iOS platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CursorDoesNotAnimateOnNonIOSPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(maxLines: 3))));

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        // Wait for the current animation to finish. If the cursor never stops its
        // blinking animation the test will timeout.
        tester.PumpAndSettle();

        for (int i = 0; i < 40; i += 1)
        {
            tester.Pump(TimeSpan.FromMilliseconds(100));
            Assert.False(tester.HasRunningAnimations);
        }
    }

    [Fact(DisplayName = "Cursor does not animate on Android")]
    public void CursorDoesNotAnimateOnAndroid()
    {
        FrameworkDartTester tester = Tester;
        var defaultCursorColor = new Color(ThemeData.Fallback.ColorScheme.Primary.Value);
        Widget widget = new MaterialApp(
            home: new MaterialWidget(child: new TextField(maxLines: 3, cursorColor: defaultCursorColor)));
        tester.PumpWidget(widget);

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        tester.Pump();
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        // Android cursor goes from exactly on to exactly off on the 500ms dot.
        tester.Pump(TimeSpan.FromMilliseconds(499));
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.Equal(0, renderEditable.CursorColor!.Alpha);
        // Don't try to draw the cursor.
        PaintsExactlyCountTimes(renderEditable, "drawRect", 0);

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(0, renderEditable.CursorColor!.Alpha);
        PaintsExactlyCountTimes(renderEditable, "drawRect", 0);
    }

    [Theory(DisplayName = "Cursor radius is 2.0 on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CursorRadiusIs20OnApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        Widget widget = new MaterialApp(home: new MaterialWidget(child: new TextField(maxLines: 3)));
        tester.PumpWidget(widget);

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        Assert.Equal(Radius.Circular(2.0), renderEditable.CursorRadius);
    }
}
