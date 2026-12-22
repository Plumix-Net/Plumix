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
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldLayoutDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "TextField has consistent size")]
    public void TextFieldHasConsistentSize()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        string? textFieldValue = null;

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: textFieldKey,
                    decoration: new InputDecoration(hintText: "Placeholder"),
                    onChanged: value =>
                    {
                        textFieldValue = value;
                    })));

        RenderBox FindTextFieldBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindTextFieldBox();
        Size emptyInputSize = inputBox.Size;

        void CheckText(string testValue)
        {
            Assert.Null(textFieldValue);
            tester.EnterText(Find.ByType<TextField>(), testValue);
            // Check that the onChanged event handler fired.
            Assert.Equal(testValue, textFieldValue);
            textFieldValue = null;
            SkipPastScrollingAnimation(tester);
        }

        CheckText(" ");
        Assert.Equal(inputBox, FindTextFieldBox());
        Assert.Equal(emptyInputSize, inputBox.Size);

        CheckText("Test");
        Assert.Equal(inputBox, FindTextFieldBox());
        Assert.Equal(emptyInputSize, inputBox.Size);
    }

    [Fact(DisplayName = "TextField height with minLines unset")]
    public void TextFieldHeightWithMinLinesUnset()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        Widget TextFieldBuilder(int? maxLines = 1, int? minLines = null)
        {
            return Boilerplate(
                child: new TextField(
                    key: textFieldKey,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: maxLines,
                    minLines: minLines,
                    decoration: new InputDecoration(hintText: "Placeholder")));
        }
        tester.PumpWidget(TextFieldBuilder());

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();
        Size emptyInputSize = inputBox.Size;

        tester.EnterText(Find.ByType<TextField>(), "No wrapping here.");
        tester.PumpWidget(TextFieldBuilder());
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(emptyInputSize, inputBox.Size);

        // Even when entering multiline text, TextField doesn't grow. It's a single
        // line input.
        tester.EnterText(Find.ByType<TextField>(), ThreeLines);
        tester.PumpWidget(TextFieldBuilder());
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(emptyInputSize, inputBox.Size);

        // maxLines: 3 makes the TextField 3 lines tall
        tester.EnterText(Find.ByType<TextField>(), "");
        tester.PumpWidget(TextFieldBuilder(maxLines: 3));
        Assert.Equal(inputBox, FindInputBox());
        Assert.True(inputBox.Size.Height > emptyInputSize.Height);
        Assert.Equal(emptyInputSize.Width, inputBox.Size.Width);

        Size threeLineInputSize = inputBox.Size;

        // Filling with 3 lines of text stays the same size
        tester.EnterText(Find.ByType<TextField>(), ThreeLines);
        tester.PumpWidget(TextFieldBuilder(maxLines: 3));
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(threeLineInputSize, inputBox.Size);

        // An extra line won't increase the size because we max at 3.
        tester.EnterText(Find.ByType<TextField>(), MoreThanFourLines);
        tester.PumpWidget(TextFieldBuilder(maxLines: 3));
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(threeLineInputSize, inputBox.Size);

        // But now it will... but it will max at four
        tester.EnterText(Find.ByType<TextField>(), MoreThanFourLines);
        tester.PumpWidget(TextFieldBuilder(maxLines: 4));
        Assert.Equal(inputBox, FindInputBox());
        Assert.True(inputBox.Size.Height > threeLineInputSize.Height);
        Assert.Equal(threeLineInputSize.Width, inputBox.Size.Width);

        Size fourLineInputSize = inputBox.Size;

        // Now it won't max out until the end
        tester.EnterText(Find.ByType<TextField>(), "");
        tester.PumpWidget(TextFieldBuilder(maxLines: null));
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(emptyInputSize, inputBox.Size);
        tester.EnterText(Find.ByType<TextField>(), ThreeLines);
        tester.Pump();
        Assert.Equal(threeLineInputSize, inputBox.Size);
        tester.EnterText(Find.ByType<TextField>(), MoreThanFourLines);
        tester.Pump();
        Assert.True(inputBox.Size.Height > fourLineInputSize.Height);
        Assert.Equal(fourLineInputSize.Width, inputBox.Size.Width);
    }

    [Fact(DisplayName = "TextField height with minLines and maxLines")]
    public void TextFieldHeightWithMinLinesAndMaxLines()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        Widget TextFieldBuilder(int? maxLines = 1, int? minLines = null)
        {
            return Boilerplate(
                child: new TextField(
                    key: textFieldKey,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: maxLines,
                    minLines: minLines,
                    decoration: new InputDecoration(hintText: "Placeholder")));
        }
        tester.PumpWidget(TextFieldBuilder());

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();
        Size emptyInputSize = inputBox.Size;

        tester.EnterText(Find.ByType<TextField>(), "No wrapping here.");
        tester.PumpWidget(TextFieldBuilder());
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(emptyInputSize, inputBox.Size);

        // min and max set to same value locks height to value.
        tester.PumpWidget(TextFieldBuilder(minLines: 3, maxLines: 3));
        Assert.Equal(inputBox, FindInputBox());
        Assert.True(inputBox.Size.Height > emptyInputSize.Height);
        Assert.Equal(emptyInputSize.Width, inputBox.Size.Width);

        Size threeLineInputSize = inputBox.Size;

        // maxLines: null with minLines set grows beyond minLines
        tester.PumpWidget(TextFieldBuilder(minLines: 3, maxLines: null));
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(threeLineInputSize, inputBox.Size);
        tester.EnterText(Find.ByType<TextField>(), MoreThanFourLines);
        tester.Pump();
        Assert.True(inputBox.Size.Height > threeLineInputSize.Height);
        Assert.Equal(threeLineInputSize.Width, inputBox.Size.Width);

        // With minLines and maxLines set, input will expand through the range
        tester.EnterText(Find.ByType<TextField>(), "");
        tester.PumpWidget(TextFieldBuilder(minLines: 3, maxLines: 4));
        Assert.Equal(inputBox, FindInputBox());
        Assert.Equal(threeLineInputSize, inputBox.Size);
        tester.EnterText(Find.ByType<TextField>(), MoreThanFourLines);
        tester.Pump();
        Assert.True(inputBox.Size.Height > threeLineInputSize.Height);
        Assert.Equal(threeLineInputSize.Width, inputBox.Size.Width);

        // minLines can't be greater than maxLines.
        Assert.ThrowsAny<Exception>(
            () =>
            {
                tester.PumpWidget(TextFieldBuilder(minLines: 3, maxLines: 2));
            });

        // maxLines defaults to 1 and can't be less than minLines
        Assert.ThrowsAny<Exception>(
            () =>
            {
                tester.PumpWidget(TextFieldBuilder(minLines: 3));
            });
    }

    [Fact(DisplayName = "Multiline text when wrapped in Expanded")]
    public void MultilineTextWhenWrappedInExpanded()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        Widget ExpandedTextFieldBuilder(int? maxLines = 1, int? minLines = null, bool expands = false)
        {
            return Boilerplate(
                child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children: [
                        new Expanded(
                            child: new TextField(
                                key: textFieldKey,
                                style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                                maxLines: maxLines,
                                minLines: minLines,
                                expands: expands,
                                decoration: new InputDecoration(hintText: "Placeholder")))]));
        }

        tester.PumpWidget(ExpandedTextFieldBuilder());

        RenderBox FindBorder()
        {
            return tester.RenderObject<RenderBox>(
                Find.Descendant(
                    of: Find.ByType<InputDecorator>(),
                    matching: Find.ByWidgetPredicate(w => w.GetType().Name == "BorderContainer")));
        }

        RenderBox border = FindBorder();

        // Without expanded: true and maxLines: null, the TextField does not expand
        // to fill its parent when wrapped in an Expanded widget.
        Size unexpandedInputSize = border.Size;

        // It does expand to fill its parent when expands: true, maxLines: null, and
        // it's wrapped in an Expanded widget.
        tester.PumpWidget(ExpandedTextFieldBuilder(expands: true, maxLines: null));
        Assert.True(border.Size.Height > unexpandedInputSize.Height);
        Assert.Equal(unexpandedInputSize.Width, border.Size.Width);

        // min/maxLines that is not null and expands: true contradict each other.
        Assert.ThrowsAny<Exception>(
            () =>
            {
                tester.PumpWidget(ExpandedTextFieldBuilder(expands: true, maxLines: 4));
            });
        Assert.ThrowsAny<Exception>(
            () =>
            {
                tester.PumpWidget(ExpandedTextFieldBuilder(expands: true, minLines: 1, maxLines: null));
            });
    }

    // Regression test for https://github.com/flutter/flutter/pull/29093
    [Fact(DisplayName = "Multiline text when wrapped in IntrinsicHeight")]
    public void MultilineTextWhenWrappedInIntrinsicHeight()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        Key intrinsicHeightKey = new UniqueKey();
        Widget IntrinsicTextFieldBuilder(bool wrapInIntrinsic)
        {
            var textField = new TextFormField(
                key: textFieldKey,
                style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                maxLines: null,
                decoration: new InputDecoration(counterText: "I am counter"));
            Widget widget = wrapInIntrinsic
                ? new IntrinsicHeight(key: intrinsicHeightKey, child: textField)
                : textField;
            return Boilerplate(child: new Column(mainAxisAlignment: MainAxisAlignment.Center, children: [widget]));
        }

        tester.PumpWidget(IntrinsicTextFieldBuilder(false));
        Finds.Nothing(Find.ByKey(intrinsicHeightKey));

        RenderBox FindEditableText() => tester.RenderObject<RenderBox>(Find.ByType<EditableText>());

        RenderBox editableText = FindEditableText();
        Size unwrappedEditableTextSize = editableText.Size;

        // Wrapping in IntrinsicHeight should not affect the height of the input
        tester.PumpWidget(IntrinsicTextFieldBuilder(true));
        editableText = FindEditableText();
        Assert.Equal(unwrappedEditableTextSize.Height, editableText.Size.Height);
        Assert.Equal(unwrappedEditableTextSize.Width, editableText.Size.Width);
    }

    [Fact(DisplayName = "Growable TextField when content height exceeds parent")]
    public void GrowableTextFieldWhenContentHeightExceedsParent()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        const double height = 200.0;
        const double padding = 24.0;

        Widget ContainedTextFieldBuilder(
            Widget? counter = null,
            string? helperText = null,
            string? labelText = null,
            Widget? prefix = null)
        {
            return Boilerplate(
                theme: new ThemeData(useMaterial3: false),
                child: new SizedBox(
                    height: height,
                    child: new TextField(
                        key: textFieldKey,
                        maxLines: null,
                        decoration: new InputDecoration(
                            counter: counter,
                            helperText: helperText,
                            labelText: labelText,
                            prefix: prefix))));
        }

        tester.PumpWidget(ContainedTextFieldBuilder());
        RenderBox FindEditableText() => tester.RenderObject<RenderBox>(Find.ByType<EditableText>());

        RenderBox inputBox = FindEditableText();

        // With no decoration and when overflowing with content, the EditableText
        // takes up the full height minus the padding, so the input fits perfectly
        // inside the parent.
        tester.EnterText(Find.ByType<TextField>(), string.Concat(Enumerable.Repeat("a\n", 11)));
        tester.Pump();
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding, inputBox.Size.Height);

        // Adding a counter causes the EditableText to shrink to fit the counter
        // inside the parent as well.
        const double counterHeight = 40.0;
        const double supportingTextGap = 8.0;
        double counterSpace = counterHeight + supportingTextGap;
        tester.PumpWidget(ContainedTextFieldBuilder(counter: new Container(height: counterHeight)));
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding - counterSpace, inputBox.Size.Height);

        // Including helperText causes the EditableText to shrink to fit the text
        // inside the parent as well.
        tester.PumpWidget(ContainedTextFieldBuilder(helperText: "I am helperText"));
        Assert.Equal(inputBox, FindEditableText());
        const double helperTextSpace = 12.0;
        Assert.Equal(height - padding - helperTextSpace - supportingTextGap, inputBox.Size.Height);

        // When both helperText and counter are present, EditableText shrinks by the
        // height of the taller of the two in order to fit both within the parent.
        tester.PumpWidget(
            ContainedTextFieldBuilder(counter: new Container(height: counterHeight), helperText: "I am helperText"));
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding - counterSpace, inputBox.Size.Height);

        // When a label is present, EditableText shrinks to fit it at the top so
        // that the bottom of the input still lines up perfectly with the parent.
        tester.PumpWidget(ContainedTextFieldBuilder(labelText: "I am labelText"));
        const double labelSpace = 16.0;
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding - labelSpace, inputBox.Size.Height);

        // When decoration is present on the top and bottom, EditableText shrinks to
        // fit both inside the parent independently.
        tester.PumpWidget(
            ContainedTextFieldBuilder(counter: new Container(height: counterHeight), labelText: "I am labelText"));
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding - counterSpace - labelSpace, inputBox.Size.Height);

        // When a prefix or suffix is present in an input that's full of content,
        // it is ignored and allowed to expand beyond the top of the input. Other
        // top and bottom decoration is still respected.
        tester.PumpWidget(
            ContainedTextFieldBuilder(
                counter: new Container(height: counterHeight),
                labelText: "I am labelText",
                prefix: new SizedBox(width: 10, height: 60)));
        Assert.Equal(inputBox, FindEditableText());
        Assert.Equal(height - padding - labelSpace - counterSpace, inputBox.Size.Height);
    }

    [Fact(DisplayName = "Can scroll multiline input")]
    public void CanScrollMultilineInput()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        TextEditingController controller = NewTextEditingController(text: MoreThanFourLines);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    dragStartBehavior: DragStartBehavior.Down,
                    key: textFieldKey,
                    controller: controller,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 2)));

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();

        // Check that the last line of text is not displayed.
        Offset firstPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset fourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));
        Assert.Equal(fourthPos.Dx, firstPos.Dx);
        Assert.True(firstPos.Dy < fourthPos.Dy);
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(firstPos)));
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(fourthPos)));

        TestGesture gesture = tester.StartGesture(firstPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        // Wait and drag again to trigger https://github.com/flutter/flutter/issues/6329
        // (No idea why this is necessary, but the bug wouldn't repro without it.)
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Now the first line is scrolled up, and the fourth line is visible.
        Offset newFirstPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset newFourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));

        Assert.True(newFirstPos.Dy < firstPos.Dy);
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFirstPos)));
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFourthPos)));

        // Now try scrolling by dragging the selection handle.
        // Long press the middle of the word "won't" in the fourth line.
        Offset selectedWordPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth line", StringComparison.Ordinal) + 14);

        gesture = tester.StartGesture(selectedWordPos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(77, controller.Selection.Base.Offset);
        Assert.Equal(82, controller.Selection.Extent.Offset);
        // Sanity check for the word selected is the intended one.
        Assert.Equal("won't", controller.Text[controller.Selection.BaseOffset..controller.Selection.ExtentOffset]);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the left handle to the first line, just after 'First'.
        Offset handlePos = endpoints[0].Point + new Offset(-1, 1);
        Offset newHandlePos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("First", StringComparison.Ordinal) + 5);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.MoveTo(newHandlePos + new Offset(0.0, -10.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump(TimeSpan.FromSeconds(1));

        // The text should have scrolled up with the handle to keep the active
        // cursor visible, back to its original position.
        newFirstPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        newFourthPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));
        Assert.Equal(firstPos.Dy, newFirstPos.Dy);
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFirstPos)));
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFourthPos)));
    }

    [Fact(DisplayName = "TextField smoke test")]
    public void TextFieldSmokeTest()
    {
        FrameworkDartTester tester = Tester;
        string textFieldValue = null!;

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: null,
                    useDecoration: false,
                    onChanged: value =>
                    {
                        textFieldValue = value;
                    })));

        void CheckText(string testValue)
        {
            tester.EnterText(Find.ByType<TextField>(), testValue);

            // Check that the onChanged event handler fired.
            Assert.Equal(testValue, textFieldValue);

            tester.Pump();
        }

        CheckText("Hello World");
    }

    [Fact(DisplayName = "TextField with global key")]
    public void TextFieldWithGlobalKey()
    {
        FrameworkDartTester tester = Tester;
        GlobalKey textFieldKey = new LabeledGlobalKey<State>("textFieldKey");
        string textFieldValue = null!;

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: textFieldKey,
                    decoration: new InputDecoration(hintText: "Placeholder"),
                    onChanged: value =>
                    {
                        textFieldValue = value;
                    })));

        void CheckText(string testValue)
        {
            tester.EnterText(Find.ByType<TextField>(), testValue);

            // Check that the onChanged event handler fired.
            Assert.Equal(testValue, textFieldValue);

            tester.Pump();
        }

        CheckText("Hello World");
    }

    [Fact(DisplayName = "Can align to center")]
    public void CanAlignToCenter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(
                    width: 300.0,
                    child: new TextField(textAlign: TextAlign.Center, decoration: null, useDecoration: false))));

        RenderEditable editable = FindRenderEditable(tester);
        Debug.Assert(editable.Size.Width == 300);
        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 0)).TopLeft);

        // The overlay() function centers its child within a 800x600 view.
        // Default cursorWidth is 2.0, test viewWidth is 800
        // Centered cursor topLeft.dx: 399 == viewWidth/2 - cursorWidth/2
        Assert.Equal(399.0, topLeft.Dx);

        tester.EnterText(Find.ByType<TextField>(), "abcd");
        tester.Pump();

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);

        // TextPosition(offset: 2) - center of 'abcd'
        Assert.Equal(399.0, topLeft.Dx);
    }

    [Fact(DisplayName = "Can align to center within center")]
    public void CanAlignToCenterWithinCenter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(
                    width: 300.0,
                    child: new Center(
                        child: new TextField(textAlign: TextAlign.Center, decoration: null, useDecoration: false)))));

        RenderEditable editable = FindRenderEditable(tester);
        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 0)).TopLeft);

        // The overlay() function centers its child within a 800x600 view.
        // Default cursorWidth is 2.0, test viewWidth is 800
        // Centered cursor topLeft.dx: 399 == viewWidth/2 - cursorWidth/2
        Assert.Equal(399.0, topLeft.Dx);

        tester.EnterText(Find.ByType<TextField>(), "abcd");
        tester.Pump();

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);

        // TextPosition(offset: 2) - center of 'abcd'
        Assert.Equal(399.0, topLeft.Dx);
    }

    [Fact(DisplayName = "Text field scrolls the caret into view")]
    public void TextFieldScrollsTheCaretIntoView()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(child: new SizedBox(width: 100.0, child: new TextField(controller: controller)))));

        string longText = string.Concat(Enumerable.Repeat("a", 20));
        tester.EnterText(Find.ByType<TextField>(), longText);
        SkipPastScrollingAnimation(tester);

        ScrollableState scrollableState = tester.FirstState<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(0.0, scrollableState.Position.Pixels);

        // Move the caret to the end of the text and check that the text field
        // scrolls to make the caret visible.
        scrollableState = tester.FirstState<ScrollableState>(Find.ByType<Scrollable>());
        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.UserUpdateTextEditingValue(
            editableTextState.TextEditingValue.CopyWith(selection: TextSelection.Collapsed(offset: longText.Length)),
            null);

        tester.Pump(); // TODO(ianh): Figure out why this extra pump is needed.
        SkipPastScrollingAnimation(tester);

        scrollableState = tester.FirstState<ScrollableState>(Find.ByType<Scrollable>());
        // For a horizontal input, scrolls to the exact position of the caret.
        Assert.Equal(222.0, scrollableState.Position.Pixels);
    }

    [Fact(DisplayName = "Multiline text field scrolls the caret into view")]
    public void MultilineTextFieldScrollsTheCaretIntoView()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, maxLines: 6)));

        const string tallText = "a\nb\nc\nd\ne\nf\ng"; // One line over max
        tester.EnterText(Find.ByType<TextField>(), tallText);
        SkipPastScrollingAnimation(tester);

        ScrollableState scrollableState = tester.FirstState<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(0.0, scrollableState.Position.Pixels);

        // Move the caret to the end of the text and check that the text field
        // scrolls to make the caret visible.
        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.UserUpdateTextEditingValue(
            editableTextState.TextEditingValue.CopyWith(selection: TextSelection.Collapsed(offset: tallText.Length)),
            null);
        tester.Pump();
        SkipPastScrollingAnimation(tester);

        // Should have scrolled down exactly one line height (7 lines of text in 6
        // line text field).
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        scrollableState = tester.FirstState<ScrollableState>(Find.ByType<Scrollable>());
        MoreOrLessEquals(lineHeight, scrollableState.Position.Pixels, epsilon: 0.1);
    }

    [Fact(DisplayName = "Can scroll multiline input when disabled")]
    public void CanScrollMultilineInputWhenDisabled()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        TextEditingController controller = NewTextEditingController(text: MoreThanFourLines);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    dragStartBehavior: DragStartBehavior.Down,
                    key: textFieldKey,
                    controller: controller,
                    ignorePointers: false,
                    enabled: false,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 2)));

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();

        // Check that the last line of text is not displayed.
        Offset firstPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset fourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));
        Assert.Equal(fourthPos.Dx, firstPos.Dx);
        Assert.True(firstPos.Dy < fourthPos.Dy);
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(firstPos)));
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(fourthPos)));

        TestGesture gesture = tester.StartGesture(firstPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.PumpAndSettle();
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();

        // Now the first line is scrolled up, and the fourth line is visible.
        Offset finalFirstPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset finalFourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));

        Assert.True(finalFirstPos.Dy < firstPos.Dy);
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(finalFirstPos)));
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(finalFourthPos)));
    }

    [Fact(DisplayName = "TextField baseline alignment no-strut")]
    public void TextFieldBaselineAlignmentNoStrut()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controllerA = NewTextEditingController(text: "A");
        TextEditingController controllerB = NewTextEditingController(text: "B");
        Key keyA = new UniqueKey();
        Key keyB = new UniqueKey();

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new Row(
                        crossAxisAlignment: CrossAxisAlignment.Baseline,
                        textBaseline: TextBaseline.Alphabetic,
                        children: [
                            new Expanded(
                                child: new TextField(
                                    key: keyA,
                                    decoration: null,
                                    useDecoration: false,
                                    controller: controllerA,
                                    // The point size of the font must be a multiple of 4 until
                                    // https://github.com/flutter/flutter/issues/122066 is resolved.
                                    style: new TextStyle(FontFamily: "FlutterTest", FontSize: 12.0),
                                    strutStyle: StrutStyle.Disabled)),
                            new Text(
                                "abc",
                                // The point size of the font must be a multiple of 4 until
                                // https://github.com/flutter/flutter/issues/122066 is resolved.
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 24.0)),
                            new Expanded(
                                child: new TextField(
                                    key: keyB,
                                    decoration: null,
                                    useDecoration: false,
                                    controller: controllerB,
                                    // The point size of the font must be a multiple of 4 until
                                    // https://github.com/flutter/flutter/issues/122066 is resolved.
                                    style: new TextStyle(FontFamily: "FlutterTest", FontSize: 36.0),
                                    strutStyle: StrutStyle.Disabled))
                        ]))));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  A  abc  B
        //  ---------  baseline
        //  3   6   9  space below the baseline = 0.25 * fontSize
        //  ---------  rowBottomY
        double rowBottomY = tester.GetBottomLeft(Find.ByType<Row>()).Dy;
        Assert.Equal(rowBottomY - 6.0, tester.GetBottomLeft(Find.ByKey(keyA)).Dy);
        Assert.Equal(rowBottomY - 3.0, tester.GetBottomLeft(Find.Text("abc")).Dy);
        Assert.Equal(rowBottomY, tester.GetBottomLeft(Find.ByKey(keyB)).Dy);
    }

    [Fact(DisplayName = "TextField baseline alignment")]
    public void TextFieldBaselineAlignment()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controllerA = NewTextEditingController(text: "A");
        TextEditingController controllerB = NewTextEditingController(text: "B");
        Key keyA = new UniqueKey();
        Key keyB = new UniqueKey();

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new Row(
                        crossAxisAlignment: CrossAxisAlignment.Baseline,
                        textBaseline: TextBaseline.Alphabetic,
                        children: [
                            new Expanded(
                                child: new TextField(
                                    key: keyA,
                                    decoration: null,
                                    useDecoration: false,
                                    controller: controllerA,
                                    // The point size of the font must be a multiple of 4 until
                                    // https://github.com/flutter/flutter/issues/122066 is resolved.
                                    style: new TextStyle(FontFamily: "FlutterTest", FontSize: 12.0))),
                            new Text(
                                "abc",
                                // The point size of the font must be a multiple of 4 until
                                // https://github.com/flutter/flutter/issues/122066 is resolved.
                                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 24.0)),
                            new Expanded(
                                child: new TextField(
                                    key: keyB,
                                    decoration: null,
                                    useDecoration: false,
                                    controller: controllerB,
                                    // The point size of the font must be a multiple of 4 until
                                    // https://github.com/flutter/flutter/issues/122066 is resolved.
                                    style: new TextStyle(FontFamily: "FlutterTest", FontSize: 36.0)))
                        ]))));

        // The test font extends 0.25 * fontSize below the baseline.
        // So the three row elements line up like this:
        //
        //  A  abc  B
        //  ---------  baseline
        //  3   6   9  space below the baseline = 0.25 * fontSize
        //  ---------  rowBottomY
        double rowBottomY = tester.GetBottomLeft(Find.ByType<Row>()).Dy;
        // The values here should match the version with strut disabled ('TextField baseline alignment no-strut')
        Assert.Equal(rowBottomY - 6.0, tester.GetBottomLeft(Find.ByKey(keyA)).Dy);
        Assert.Equal(rowBottomY - 3.0, tester.GetBottomLeft(Find.Text("abc")).Dy);
        Assert.Equal(rowBottomY, tester.GetBottomLeft(Find.ByKey(keyB)).Dy);
    }

    [Fact(DisplayName = "floating label does not overlap with value at large textScaleFactors")]
    public void FloatingLabelDoesNotOverlapWithValueAtLargeTextScaleFactors()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Just some text");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new MediaQuery(
                        data: new MediaQueryData(TextScaler: TextScaler.Linear(4.0)),
                        child: new Center(
                            child: new TextField(
                                decoration: new InputDecoration(
                                    labelText: "Label",
                                    border: new UnderlineInputBorder()),
                                controller: controller))))));

        tester.Tap(Find.ByType<TextField>());
        Rect labelRect = tester.GetRect(Find.Text("Label"));
        Rect fieldRect = tester.GetRect(Find.Text("Just some text"));
        Assert.True(labelRect.Bottom <= fieldRect.Top);
    }

    [Fact(DisplayName = "TextField scrolls into view but does not bounce (SingleChildScrollView)")]
    public void TextFieldScrollsIntoViewButDoesNotBounceSingleChildScrollView()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/20485
        Key textField1 = new UniqueKey();
        Key textField2 = new UniqueKey();
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        double? minOffset = null;
        double? maxOffset = null;

        scrollController.AddListener(() =>
        {
            double offset = scrollController.Offset;
            minOffset = Math.Min(minOffset ?? offset, offset);
            maxOffset = Math.Max(maxOffset ?? offset, offset);
        });

        Widget BuildFrame(Axis scrollDirection)
        {
            return new MaterialApp(
                home: new Scaffold(
                    body: new SafeArea(
                        child: new SingleChildScrollView(
                            physics: new BouncingScrollPhysics(),
                            controller: scrollController,
                            child: new Column(children: [
                                new SizedBox(
                                    // visible when scrollOffset is 0.0
                                    height: 100.0,
                                    width: 100.0,
                                    child: new TextField(key: textField1, scrollPadding: EdgeInsets.All(200.0))),
                                new SizedBox(
                                    height: 600.0, // Same size as the frame. Initially
                                    width: 800.0 // textField2 is not visible
                                    ),
                                new SizedBox(
                                    // visible when scrollOffset is 200.0
                                    height: 100.0,
                                    width: 100.0,
                                    child: new TextField(key: textField2, scrollPadding: EdgeInsets.All(200.0)))
                            ])))));
        }

        tester.PumpWidget(BuildFrame(Axis.Vertical));
        tester.EnterText(Find.ByKey(textField1), "1");
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField2), "2"); //scroll textField2 into view
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField1), "3"); //scroll textField1 back into view
        tester.PumpAndSettle();

        Assert.Equal(0.0, minOffset);
        Assert.Equal(200.0, maxOffset);

        minOffset = null;
        maxOffset = null;

        tester.PumpWidget(BuildFrame(Axis.Horizontal));
        tester.EnterText(Find.ByKey(textField1), "1");
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField2), "2"); //scroll textField2 into view
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField1), "3"); //scroll textField1 back into view
        tester.PumpAndSettle();

        Assert.Equal(0.0, minOffset);
        Assert.Equal(200.0, maxOffset);
    }

    [Fact(DisplayName = "TextField scrolls into view but does not bounce (ListView)")]
    public void TextFieldScrollsIntoViewButDoesNotBounceListView()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/20485
        Key textField1 = new UniqueKey();
        Key textField2 = new UniqueKey();
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        double? minOffset = null;
        double? maxOffset = null;

        scrollController.AddListener(() =>
        {
            double offset = scrollController.Offset;
            minOffset = Math.Min(minOffset ?? offset, offset);
            maxOffset = Math.Max(maxOffset ?? offset, offset);
        });

        Widget BuildFrame(Axis scrollDirection)
        {
            return new MaterialApp(
                home: new Scaffold(
                    body: new SafeArea(
                        child: new ListView(
                            physics: new BouncingScrollPhysics(),
                            controller: scrollController,
                            children: [
                                new SizedBox(
                                    // visible when scrollOffset is 0.0
                                    height: 100.0,
                                    width: 100.0,
                                    child: new TextField(key: textField1, scrollPadding: EdgeInsets.All(200.0))),
                                new SizedBox(
                                    height: 450.0, // 50.0 smaller than the overall frame so that both
                                    width: 650.0 // textfields are always partially visible.
                                    ),
                                new SizedBox(
                                    // visible when scrollOffset = 50.0
                                    height: 100.0,
                                    width: 100.0,
                                    child: new TextField(key: textField2, scrollPadding: EdgeInsets.All(200.0)))
                            ]))));
        }

        tester.PumpWidget(BuildFrame(Axis.Vertical));
        tester.EnterText(Find.ByKey(textField1), "1"); // textfield1 is visible
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField2), "2"); //scroll textField2 into view
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField1), "3"); //scroll textField1 back into view
        tester.PumpAndSettle();

        Assert.Equal(0.0, minOffset);
        Assert.Equal(50.0, maxOffset);

        minOffset = null;
        maxOffset = null;

        tester.PumpWidget(BuildFrame(Axis.Horizontal));
        tester.EnterText(Find.ByKey(textField1), "1"); // textfield1 is visible
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField2), "2"); //scroll textField2 into view
        tester.PumpAndSettle();
        tester.EnterText(Find.ByKey(textField1), "3"); //scroll textField1 back into view
        tester.PumpAndSettle();

        Assert.Equal(0.0, minOffset);
        Assert.Equal(50.0, maxOffset);
    }

    [Fact(DisplayName = "strut basic single line")]
    public void StrutBasicSingleLine()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android),
                home: new MaterialWidget(child: new Center(child: new TextField()))));

        Assert.Equal(
            new Size(800, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut TextStyle increases height")]
    public void StrutTextStyleIncreasesHeight()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(style: new TextStyle(FontSize: 20))))));

        Assert.Equal(
            new Size(800, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<TextField>()));

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(style: new TextStyle(FontSize: 20), strutStyle: StrutStyle.Disabled)))));

        Assert.Equal(
            new Size(800, WidgetConstants.MinInteractiveDimension),
            tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut basic multi line")]
    public void StrutBasicMultiLine()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(maxLines: 6)))));

        Assert.Equal(new Size(800, 120), tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut no force small strut")]
    public void StrutNoForceSmallStrut()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            maxLines: 6,
                            strutStyle: new StrutStyle(
                                // The small strut is overtaken by the larger
                                // TextStyle fontSize.
                                FontSize: 5))))));

        Assert.Equal(new Size(800, 120), tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut no force large strut")]
    public void StrutNoForceLargeStrut()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(maxLines: 6, strutStyle: new StrutStyle(FontSize: 25))))));

        Assert.Equal(new Size(800, 174), tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut height override")]
    public void StrutHeightOverride()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            maxLines: 3,
                            strutStyle: new StrutStyle(FontSize: 8, ForceStrutHeight: true))))));

        Assert.Equal(new Size(800, 48), tester.GetSize(Find.ByType<TextField>()));
    }

    [Fact(DisplayName = "strut forces field taller")]
    public void StrutForcesFieldTaller()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            maxLines: 3,
                            style: new TextStyle(FontSize: 10),
                            strutStyle: new StrutStyle(FontSize: 18, ForceStrutHeight: true))))));

        Assert.Equal(new Size(800, 78), tester.GetSize(Find.ByType<TextField>()));
    }

    // Regression test for https://github.com/flutter/flutter/issues/74566
    [Fact(DisplayName = "TextField and last input character are visible on the screen when the cursor is not shown")]
    public void TextFieldAndLastInputCharacterAreVisibleOnTheScreenWhenTheCursorIsNotShown()
    {
        FrameworkDartTester tester = Tester;
        var scrollController = new ScrollController();
        var textFieldScrollController = new ScrollController();
        AddTearDown(() =>
        {
            scrollController.Dispose();
            textFieldScrollController.Dispose();
        });

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Center(
                        child: new ListView(
                            controller: scrollController,
                            children: [
                                new Container(height: 579), // Push field almost off screen.
                                new TextField(scrollController: textFieldScrollController, showCursor: false),
                                new Container(height: 1000)
                            ])))));

        // Tap the TextField to bring it into view.
        Assert.Equal(0.0, scrollController.Offset);
        tester.TapAt(tester.GetTopLeft(Find.ByType<TextField>()));
        tester.PumpAndSettle();

        // The ListView has scrolled to keep the TextField visible.
        Assert.Equal(50.0, scrollController.Offset);
        Assert.Equal(0.0, textFieldScrollController.Offset);

        // After entering some long text, the last input character remains on the screen.
        string testValue = string.Concat(Enumerable.Repeat("I love Flutter!", 10));
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testValue, selection: TextSelection.Collapsed(offset: testValue.Length)));
        tester.Pump();
        tester.PumpAndSettle(); // Text scroll animation.

        Assert.Equal(1602.0, textFieldScrollController.Offset);
    }

    [Fact(DisplayName = "height By default, TextField is at least kMinInteractiveDimension high")]
    public void HeightByDefaultTextFieldIsAtLeastKMinInteractiveDimensionHigh()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(theme: new ThemeData(), home: new Scaffold(body: new Center(child: new TextField()))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.True(renderBox.Size.Height >= WidgetConstants.MinInteractiveDimension);
    }

    [Fact(
        DisplayName = "height When text is very small, TextField still doesn't go below "
            + "kMinInteractiveDimension height")]
    public void HeightWhenTextIsVerySmallTextFieldStillDoesntGoBelowKMinInteractiveDimensionHeight()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(),
                home: new Scaffold(body: new Center(child: new TextField(style: new TextStyle(FontSize: 2.0))))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.Equal(WidgetConstants.MinInteractiveDimension, renderBox.Size.Height);
    }

    [Fact(DisplayName = "height When isDense, TextField can go below kMinInteractiveDimension height")]
    public void HeightWhenIsDenseTextFieldCanGoBelowKMinInteractiveDimensionHeight()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(),
                home: new Scaffold(
                    body: new Center(child: new TextField(decoration: new InputDecoration(isDense: true))))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.True(renderBox.Size.Height < WidgetConstants.MinInteractiveDimension);
    }

    [Fact(DisplayName = "height intrinsics By default, intrinsic height is at least kMinInteractiveDimension high")]
    public void HeightIntrinsicsByDefaultIntrinsicHeightIsAtLeastKMinInteractiveDimensionHigh()
    {
        FrameworkDartTester tester = Tester;
        Widget BuildTest(bool isDense)
        {
            return new MaterialApp(
                home: new Scaffold(
                    body: new CustomScrollView(slivers: [
                        new SliverFillRemaining(
                            hasScrollBody: false,
                            child: new Column(children: [
                                new TextField(decoration: new InputDecoration(isDense: isDense)),
                                new Container(height: 1000)
                            ]))])));
        }
        // Regression test for https://github.com/flutter/flutter/issues/54729
        // If the intrinsic height does not match that of the height after
        // performLayout, this will fail.
        tester.PumpWidget(BuildTest(isDense: false));
    }

    [Fact(
        DisplayName = "height intrinsics When isDense, intrinsic height can go below kMinInteractiveDimension height")]
    public void HeightIntrinsicsWhenIsDenseIntrinsicHeightCanGoBelowKMinInteractiveDimensionHeight()
    {
        FrameworkDartTester tester = Tester;
        Widget BuildTest(bool isDense)
        {
            return new MaterialApp(
                home: new Scaffold(
                    body: new CustomScrollView(slivers: [
                        new SliverFillRemaining(
                            hasScrollBody: false,
                            child: new Column(children: [
                                new TextField(decoration: new InputDecoration(isDense: isDense)),
                                new Container(height: 1000)
                            ]))])));
        }
        // Regression test for https://github.com/flutter/flutter/issues/54729
        // If the intrinsic height does not match that of the height after
        // performLayout, this will fail.
        tester.PumpWidget(BuildTest(isDense: true));
    }

    [Fact(DisplayName = "A buildCounter that returns null doesn't affect the size of the TextField")]
    public void ABuildCounterThatReturnsNullDoesntAffectTheSizeOfTheTextField()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/44909
        GlobalKey textField1Key = new LabeledGlobalKey<State>(null);
        GlobalKey textField2Key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Column(children: [
                        new TextField(key: textField1Key),
                        new TextField(
                            key: textField2Key,
                            maxLength: 1,
                            buildCounter: (context, currentLength, isFocused, maxLength) => null)
                    ]))));

        tester.PumpAndSettle();
        Size textFieldSize1 = tester.GetSize(Find.ByKey(textField1Key));
        Size textFieldSize2 = tester.GetSize(Find.ByKey(textField2Key));

        Assert.Equal(textFieldSize2, textFieldSize1);
    }

    [Fact(DisplayName = "TextField does not crash at zero area")]
    public void TextFieldDoesNotCrashAtZeroArea()
    {
        FrameworkDartTester tester = Tester;
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        AddTearDown(tester.View.Reset);
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new Center(child: new TextField(controller: controller)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TextField>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
    }
}
