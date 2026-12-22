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
public sealed class TextFieldFormattersDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "TextInputFormatter gets correct selection value")]
    public void TextInputFormatterGetsCorrectSelectionValue()
    {
        FrameworkDartTester tester = Tester;
        TextEditingValue actualOldValue = default;
        TextEditingValue actualNewValue = default;
        void Callback(TextEditingValue oldValue, TextEditingValue newValue)
        {
            actualOldValue = oldValue;
            actualNewValue = newValue;
        }

        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController(text: "123");
        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: controller,
                    focusNode: focusNode,
                    inputFormatters: [new TestFormatter(Callback)])));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.Backspace);
        tester.PumpAndSettle();

        Assert.Equal(
            new TextEditingValue(
                text: "123",
                selection: TextSelection.Collapsed(offset: 3, affinity: TextAffinity.Upstream)),
            actualOldValue);
        Assert.Equal(new TextEditingValue(text: "12", selection: TextSelection.Collapsed(offset: 2)), actualNewValue);
    }

    [Fact(DisplayName = "Swapping controllers should update selection")]
    public void SwappingControllersShouldUpdateSelection()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");
        var entry = new OverlayEntry(builder: context =>
        {
            return new Center(
                child: new MaterialWidget(child: new TextField(controller: controller, readOnly: true)));
        });
        AddTearDown(() => RemoveEntry(entry));
        tester.PumpWidget(OverlayWithEntry(entry));
        const int dIndex = 3;
        Offset dPos = TextOffsetToPosition(tester, dIndex);
        tester.LongPressAt(dPos);
        tester.PumpAndSettle();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        TextSelection currentOverlaySelection = state.SelectionOverlay!.Value.Selection;
        Assert.Equal(0, currentOverlaySelection.BaseOffset);
        Assert.Equal(8, currentOverlaySelection.ExtentOffset);

        // Update selection from [0 to 8] to [1 to 7].
        controller = TextEditingController.FromValue(
                controller.Value.CopyWith(selection: new TextSelection(BaseOffset: 1, ExtentOffset: 7)));
        AddTearDown(controller.Dispose);

        // Mark entry to be dirty in order to trigger overlay update.
        entry.MarkNeedsBuild();

        tester.Pump();
        currentOverlaySelection = state.SelectionOverlay!.Value.Selection;
        Assert.Equal(1, currentOverlaySelection.BaseOffset);
        Assert.Equal(7, currentOverlaySelection.ExtentOffset);
    }

    [Fact(DisplayName = "Read only text should not compose")]
    public void ReadOnlyTextShouldNotCompose()
    {
        FrameworkDartTester tester = Tester;
        var controller = TextEditingController.FromValue(
            new TextEditingValue(
                text: "readonly",
                composing: new TextRange(Start: 0, End: 8) // Simulate text composing.
                ));
        AddTearDown(controller.Dispose);

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, readOnly: true)));

        RenderEditable renderEditable = FindRenderEditable(tester);
        // There should be no composing.
        Assert.Equal(new TextSpan(text: "readonly", style: renderEditable.Text!.Style), renderEditable.Text);
    }

    [Fact(DisplayName = "Controller can update server")]
    public void ControllerCanUpdateServer()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller1 = NewTextEditingController(text: "Initial Text");
        TextEditingController controller2 = NewTextEditingController(text: "More Text");

        TextEditingController? currentController = null;
        StateSetter setState = null!;

        tester.PumpWidget(
            OverlayWith(
                child: new StatefulBuilder(builder: (context, setter) =>
                {
                    setState = setter;
                    return new TextField(controller: currentController);
                })));
        Assert.Null(tester.TestTextInput.EditingState);

        // Initial state with null controller.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Assert.Equal("", tester.TestTextInput.EditingState!["text"]);

        // Update the controller from null to controller1.
        setState(() =>
        {
            currentController = controller1;
        });
        tester.Pump();
        Assert.Equal("Initial Text", tester.TestTextInput.EditingState!["text"]);

        // Verify that updates to controller1 are handled.
        controller1.Text = "Updated Text";
        tester.Idle();
        Assert.Equal("Updated Text", tester.TestTextInput.EditingState!["text"]);

        // Verify that switching from controller1 to controller2 is handled.
        setState(() =>
        {
            currentController = controller2;
        });
        tester.Pump();
        Assert.Equal("More Text", tester.TestTextInput.EditingState!["text"]);

        // Verify that updates to controller1 are ignored.
        controller1.Text = "Ignored Text";
        tester.Idle();
        Assert.Equal("More Text", tester.TestTextInput.EditingState!["text"]);

        // Verify that updates to controller text are handled.
        controller2.Text = "Additional Text";
        tester.Idle();
        Assert.Equal("Additional Text", tester.TestTextInput.EditingState!["text"]);

        // Verify that updates to controller selection are handled.
        controller2.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 5);
        tester.Idle();
        Assert.Equal(0, tester.TestTextInput.EditingState!["selectionBase"]);
        Assert.Equal(5, tester.TestTextInput.EditingState!["selectionExtent"]);

        // Verify that calling clear() clears the text.
        controller2.Clear();
        tester.Idle();
        Assert.Equal("", tester.TestTextInput.EditingState!["text"]);

        // Verify that switching from controller2 to null preserves current text.
        controller2.Text = "The Final Cut";
        tester.Idle();
        Assert.Equal("The Final Cut", tester.TestTextInput.EditingState!["text"]);
        setState(() =>
        {
            currentController = null;
        });
        tester.Pump();
        Assert.Equal("The Final Cut", tester.TestTextInput.EditingState!["text"]);

        // Verify that changes to controller2 are ignored.
        controller2.Text = "Goodbye Cruel World";
        Assert.Equal("The Final Cut", tester.TestTextInput.EditingState!["text"]);
    }

    [Fact(DisplayName = "Cannot enter new lines onto single line TextField")]
    public void CannotEnterNewLinesOntoSingleLineTextField()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(child: new TextField(controller: textController, decoration: null, useDecoration: false)));

        tester.EnterText(Find.ByType<TextField>(), "abc\ndef");

        Assert.Equal("abcdef", textController.Text);
    }

    [Fact(DisplayName = "Injected formatters are chained")]
    public void InjectedFormattersAreChained()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    inputFormatters: [FilteringTextInputFormatter.Deny(new Regex("[a-z]"), replacementString: "#")])));

        tester.EnterText(Find.ByType<TextField>(), "a一b二c三\nd四e五f六");
        // The default single line formatter replaces \n with empty string.
        Assert.Equal("#一#二#三#四#五#六", textController.Text);
    }

    [Fact(DisplayName = "Injected formatters are chained (deprecated names)")]
    public void InjectedFormattersAreChainedDeprecatedNames()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    inputFormatters: [FilteringTextInputFormatter.Deny(new Regex("[a-z]"), replacementString: "#")])));

        tester.EnterText(Find.ByType<TextField>(), "a一b二c三\nd四e五f六");
        // The default single line formatter replaces \n with empty string.
        Assert.Equal("#一#二#三#四#五#六", textController.Text);
    }

    [Fact(DisplayName = "Chained formatters are in sequence")]
    public void ChainedFormattersAreInSequence()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    maxLines: 2,
                    inputFormatters: [
                        FilteringTextInputFormatter.Deny(new Regex("[a-z]"), replacementString: "12\n"),
                        FilteringTextInputFormatter.AllowPattern(new Regex("\\n[0-9]"))
                    ])));

        tester.EnterText(Find.ByType<TextField>(), "a1b2c3");
        // The first formatter turns it into
        // 12\n112\n212\n3
        // The second formatter turns it into
        // \n1\n2\n3
        // Multiline is allowed since maxLine != 1.
        Assert.Equal("\n1\n2\n3", textController.Text);
    }

    [Fact(DisplayName = "Chained formatters are in sequence (deprecated names)")]
    public void ChainedFormattersAreInSequenceDeprecatedNames()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    maxLines: 2,
                    inputFormatters: [
                        FilteringTextInputFormatter.Deny(new Regex("[a-z]"), replacementString: "12\n"),
                        FilteringTextInputFormatter.AllowPattern(new Regex("\\n[0-9]"))
                    ])));

        tester.EnterText(Find.ByType<TextField>(), "a1b2c3");
        // The first formatter turns it into
        // 12\n112\n212\n3
        // The second formatter turns it into
        // \n1\n2\n3
        // Multiline is allowed since maxLine != 1.
        Assert.Equal("\n1\n2\n3", textController.Text);
    }

    [Fact(DisplayName = "Pasted values are formatted")]
    public void PastedValuesAreFormatted()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    inputFormatters: [FilteringTextInputFormatter.DigitsOnly])));

        tester.EnterText(Find.ByType<TextField>(), "a1b\n2c3");
        Assert.Equal("123", textController.Text);
        SkipPastScrollingAnimation(tester);

        tester.TapAt(TextOffsetToPosition(tester, "123".IndexOf("2", StringComparison.Ordinal)));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(textController.Selection),
            renderEditable);
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 1.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        Clipboard.SetData(new ClipboardData(text: "一4二\n5三6"));
        tester.Tap(Find.Text("Paste"));
        tester.Pump();
        // Puts 456 before the 2 in 123.
        Assert.Equal("145623", textController.Text);
    }

    [Fact(DisplayName = "Pasted values are formatted (deprecated names)")]
    public void PastedValuesAreFormattedDeprecatedNames()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    inputFormatters: [FilteringTextInputFormatter.DigitsOnly])));

        tester.EnterText(Find.ByType<TextField>(), "a1b\n2c3");
        Assert.Equal("123", textController.Text);
        SkipPastScrollingAnimation(tester);

        tester.TapAt(TextOffsetToPosition(tester, "123".IndexOf("2", StringComparison.Ordinal)));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(textController.Selection),
            renderEditable);
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 1.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        Clipboard.SetData(new ClipboardData(text: "一4二\n5三6"));
        tester.Tap(Find.Text("Paste"));
        tester.Pump();
        // Puts 456 before the 2 in 123.
        Assert.Equal("145623", textController.Text);
    }

    [Fact(DisplayName = "Do not add LengthLimiting formatter to the user supplied list")]
    public void DoNotAddLengthLimitingFormatterToTheUserSuppliedList()
    {
        FrameworkDartTester tester = Tester;
        List<TextInputFormatter> formatters = [];

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: null,
                    useDecoration: false,
                    maxLength: 5,
                    inputFormatters: formatters)));

        Assert.True(formatters.Count == 0);
    }

    [Fact(DisplayName = "haptic feedback")]
    public void HapticFeedback()
    {
        FrameworkDartTester tester = Tester;
        var feedback = new FeedbackTester();
        AddTearDown(feedback.Dispose);
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new SizedBox(width: 100.0, child: new TextField(controller: controller))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(0, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);

        tester.LongPress(Find.ByType<TextField>());
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(0, feedback.ClickSoundCount);
        Assert.Equal(1, feedback.HapticCount);
    }

    [Fact(DisplayName = "Text field drops selection color when losing focus")]
    public void TextFieldDropsSelectionColorWhenLosingFocus()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/103341.
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();
        TextEditingController controller1 = NewTextEditingController();
        Color selectionColor = MaterialColors.Orange;
        Color cursorColor = MaterialColors.Red;

        tester.PumpWidget(
            OverlayWith(
                child: new DefaultSelectionStyle(
                    selectionColor: selectionColor,
                    cursorColor: cursorColor,
                    child: new Column(children: [
                        new TextField(key: key1, controller: controller1),
                        new TextField(key: key2)
                    ]))));

        var selection = new TextSelection(BaseOffset: 0, ExtentOffset: 4);
        EditableText.EditableTextState state1 = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>().First);
        EditableText.EditableTextState state2 = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>().Last);

        tester.Tap(Find.ByKey(key1));
        tester.EnterText(Find.ByKey(key1), "abcd");
        tester.Pump();

        tester.Tap(Find.ByKey(key2));
        tester.EnterText(Find.ByKey(key2), "dcba");
        tester.Pump();

        // Focus and selection is active on first TextField, so the second TextFields
        // selectionColor should be dropped.
        tester.Tap(Find.ByKey(key1));
        controller1.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 4);
        tester.Pump();
        Assert.Equal(selection, controller1.Selection);
        Assert.Equal(selectionColor, state1.Widget.SelectionColor);
        Assert.Null(state2.Widget.SelectionColor);

        // Focus and selection is active on second TextField, so the first TextFields
        // selectionColor should be dropped.
        tester.Tap(Find.ByKey(key2));
        tester.Pump();
        Assert.Null(state1.Widget.SelectionColor);
        Assert.Equal(selectionColor, state2.Widget.SelectionColor);
    }

    [DebugOnlyFact(DisplayName = "Selection is consistent with text length")]
    public void SelectionIsConsistentWithTextLength()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        controller.Text = "abcde";
        controller.Selection = TextSelection.Collapsed(offset: 5);

        controller.Text = "";
        Assert.True(controller.Selection.Start <= 0);
        Assert.True(controller.Selection.End <= 0);

        FlutterError error = null!;
        try
        {
            controller.Selection = TextSelection.Collapsed(offset: 10);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.Equal(1, error.Diagnostics.Count);
            Assert.Equal(
                "FlutterError\n"
                    + "   invalid text selection: TextSelection.collapsed(offset: 10,\n"
                    + "   affinity: TextAffinity.downstream, isDirectional: false)\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/35848
    [Fact(DisplayName = "Clearing text field with suffixIcon does not cause text selection exception")]
    public void ClearingTextFieldWithSuffixIconDoesNotCauseTextSelectionException()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Prefilled text.");

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: controller,
                    decoration: new InputDecoration(
                        suffixIcon: new IconButton(icon: new Icon(Icons.Close), onPressed: controller.Clear)))));

        tester.Tap(Find.ByType<IconButton>());
        Assert.Equal("", controller.Text);
    }

    [Fact(DisplayName = "maxLength limits input in the center of a maxed-out field, with collapsed selection")]
    public void MaxLengthLimitsInputInTheCenterOfAMaxedOutFieldWithCollapsedSelection()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        const string testValue = "0123456789";

        tester.PumpWidget(Boilerplate(child: new TextField(controller: textController, maxLength: 10)));

        // Max out the character limit in the field.
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testValue, selection: TextSelection.Collapsed(offset: 10)));
        tester.Pump();
        Assert.Equal(testValue, textController.Text);

        // Entering more characters at the end does nothing.
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: $"{testValue}9999999", selection: TextSelection.Collapsed(offset: 10 + 7)));
        tester.Pump();

        Assert.Equal(testValue, textController.Text);

        // Entering text in the middle of the field also does nothing.
        // Entering more characters at the end does nothing.
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: "0123455555555556789", selection: TextSelection.Collapsed(offset: 19)));
        tester.Pump();

        Assert.Equal(testValue, textController.Text);
    }

    [Fact(DisplayName = "maxLength limits input in the center of a maxed-out field, with non-collapsed selection")]
    public void MaxLengthLimitsInputInTheCenterOfAMaxedOutFieldWithNonCollapsedSelection()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        const string testValue = "0123456789";

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.Enforced)));

        // Max out the character limit in the field.
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testValue, selection: new TextSelection(BaseOffset: 8, ExtentOffset: 10)));
        tester.Pump();
        Assert.Equal(testValue, textController.Text);

        // Entering more characters at the end does nothing.
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: "01234569999999", selection: TextSelection.Collapsed(offset: 14)));
        tester.Pump();

        Assert.Equal("0123456999", textController.Text);
    }

    [Fact(DisplayName = "maxLength limits input length even if decoration is null.")]
    public void MaxLengthLimitsInputLengthEvenIfDecorationIsNull()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    decoration: null,
                    useDecoration: false,
                    maxLength: 10)));

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        Assert.Equal("0123456789", textController.Text);
    }

    [Fact(DisplayName = "maxLength still works with other formatters (deprecated names)")]
    public void MaxLengthStillWorksWithOtherFormattersDeprecatedNames()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    maxLength: 10,
                    inputFormatters: [FilteringTextInputFormatter.Deny(new Regex("[a-z]"), replacementString: "#")])));

        tester.EnterText(Find.ByType<TextField>(), "a一b二c三\nd四e五f六");
        // The default single line formatter replaces \n with empty string.
        Assert.Equal("#一#二#三#四#五", textController.Text);
    }

    [Fact(DisplayName = "maxLength isn't enforced when maxLengthEnforcement.none.")]
    public void MaxLengthIsntEnforcedWhenMaxLengthEnforcementNone()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.None)));

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        Assert.Equal("0123456789101112", textController.Text);
    }

    [Fact(DisplayName = "maxLength shows warning when maxLengthEnforcement.none.")]
    public void MaxLengthShowsWarningWhenMaxLengthEnforcementNone()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        var testStyle = new TextStyle(Color: MaterialColors.DeepPurpleAccent);

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    decoration: new InputDecoration(errorStyle: testStyle),
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.None)));

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        tester.Pump();

        Assert.Equal("0123456789101112", textController.Text);
        Finds.OneWidget(Find.Text("16/10"));
        Text counterTextWidget = tester.Widget<Text>(Find.Text("16/10"));
        Assert.Equal(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);

        tester.EnterText(Find.ByType<TextField>(), "0123456789");
        tester.Pump();

        Assert.Equal("0123456789", textController.Text);
        Finds.OneWidget(Find.Text("10/10"));
        counterTextWidget = tester.Widget<Text>(Find.Text("10/10"));
        Assert.NotEqual(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);
    }

    [Fact(DisplayName = "maxLength shows warning in Material 3")]
    public void MaxLengthShowsWarningInMaterial3()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        var theme = ThemeData.From(colorScheme: ColorScheme.Light().CopyWith(error: MaterialColors.DeepPurpleAccent));
        tester.PumpWidget(
            Boilerplate(
                theme: theme,
                child: new TextField(
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.None)));

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        tester.Pump();

        Assert.Equal("0123456789101112", textController.Text);
        Finds.OneWidget(Find.Text("16/10"));
        Text counterTextWidget = tester.Widget<Text>(Find.Text("16/10"));
        Assert.Equal(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);

        tester.EnterText(Find.ByType<TextField>(), "0123456789");
        tester.Pump();

        Assert.Equal("0123456789", textController.Text);
        Finds.OneWidget(Find.Text("10/10"));
        counterTextWidget = tester.Widget<Text>(Find.Text("10/10"));
        Assert.NotEqual(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);
    }

    [Fact(DisplayName = "maxLength shows warning when maxLengthEnforcement.none with surrogate pairs.")]
    public void MaxLengthShowsWarningWhenMaxLengthEnforcementNoneWithSurrogatePairs()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        var testStyle = new TextStyle(Color: MaterialColors.DeepPurpleAccent);

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    decoration: new InputDecoration(errorStyle: testStyle),
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.None)));

        tester.EnterText(Find.ByType<TextField>(), "😆012345678910111");
        tester.Pump();

        Assert.Equal("😆012345678910111", textController.Text);
        Finds.OneWidget(Find.Text("16/10"));
        Text counterTextWidget = tester.Widget<Text>(Find.Text("16/10"));
        Assert.Equal(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);

        tester.EnterText(Find.ByType<TextField>(), "😆012345678");
        tester.Pump();

        Assert.Equal("😆012345678", textController.Text);
        Finds.OneWidget(Find.Text("10/10"));
        counterTextWidget = tester.Widget<Text>(Find.Text("10/10"));
        Assert.NotEqual(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);
    }

    [Fact(DisplayName = "maxLength shows warning when maxLengthEnforcement.none with grapheme clusters.")]
    public void MaxLengthShowsWarningWhenMaxLengthEnforcementNoneWithGraphemeClusters()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController textController = NewTextEditingController();
        var testStyle = new TextStyle(Color: MaterialColors.DeepPurpleAccent);

        tester.PumpWidget(
            Boilerplate(
                child: new TextField(
                    decoration: new InputDecoration(errorStyle: testStyle),
                    controller: textController,
                    maxLength: 10,
                    maxLengthEnforcement: MaxLengthEnforcement.None)));

        tester.EnterText(Find.ByType<TextField>(), "👨‍👩‍👦012345678910111");
        tester.Pump();

        Assert.Equal("👨‍👩‍👦012345678910111", textController.Text);
        Finds.OneWidget(Find.Text("16/10"));
        Text counterTextWidget = tester.Widget<Text>(Find.Text("16/10"));
        Assert.Equal(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);

        tester.EnterText(Find.ByType<TextField>(), "👨‍👩‍👦012345678");
        tester.Pump();

        Assert.Equal("👨‍👩‍👦012345678", textController.Text);
        Finds.OneWidget(Find.Text("10/10"));
        counterTextWidget = tester.Widget<Text>(Find.Text("10/10"));
        Assert.NotEqual(MaterialColors.DeepPurpleAccent, counterTextWidget.Style!.Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/78219
    [Fact(DisplayName = "Paste does not crash after calling TextController.text setter")]
    public void PasteDoesNotCrashAfterCallingTextControllerTextSetter()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController();
        var textField = new TextField(controller: controller, obscureText: true);

        const string clipboardContent = "I love Flutter!";
        SetMockPlatformHandler(
            methodCall =>
            {
                if (methodCall.Method == "Clipboard.getData")
                {
                    return new Dictionary<string, object?> { ["text"] = clipboardContent };
                }

                return null;
            });

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new KeyboardListener(focusNode: focusNode, child: textField))));
        focusNode.RequestFocus();
        tester.Pump();

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        // Clear the text.
        controller.Text = "";

        // Paste clipboardContent to the text field.
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyV);
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyV);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        // Clipboard content is correctly pasted.
        Finds.OneWidget(Find.Text(clipboardContent));
    }

    [Fact(DisplayName = "MaxLengthEnforcement using none enforcement.")]
    public void MaxLengthEnforcementUsingNoneEnforcement()
    {
        FrameworkDartTester tester = Tester;
        const int maxLength = 5;

        void SetupWidget(FrameworkDartTester tester, MaxLengthEnforcement? enforcement)
        {
            Widget widget = new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(maxLength: maxLength, maxLengthEnforcement: enforcement)));

            tester.PumpWidget(widget);
            tester.PumpAndSettle();
        }
        MaxLengthEnforcement enforcement = MaxLengthEnforcement.None;

        SetupWidget(tester, enforcement);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal("abc", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal("abcdef", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 6), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef"));
        Assert.Equal("abcdef", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "MaxLengthEnforcement using enforced.")]
    public void MaxLengthEnforcementUsingEnforced()
    {
        FrameworkDartTester tester = Tester;
        const int maxLength = 5;

        void SetupWidget(FrameworkDartTester tester, MaxLengthEnforcement? enforcement)
        {
            Widget widget = new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(maxLength: maxLength, maxLengthEnforcement: enforcement)));

            tester.PumpWidget(widget);
            tester.PumpAndSettle();
        }
        MaxLengthEnforcement enforcement = MaxLengthEnforcement.Enforced;

        SetupWidget(tester, enforcement);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal("abc", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef"));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "MaxLengthEnforcement using truncateAfterCompositionEnds.")]
    public void MaxLengthEnforcementUsingTruncateAfterCompositionEnds()
    {
        FrameworkDartTester tester = Tester;
        const int maxLength = 5;

        void SetupWidget(FrameworkDartTester tester, MaxLengthEnforcement? enforcement)
        {
            Widget widget = new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(maxLength: maxLength, maxLengthEnforcement: enforcement)));

            tester.PumpWidget(widget);
            tester.PumpAndSettle();
        }
        MaxLengthEnforcement enforcement = MaxLengthEnforcement.TruncateAfterCompositionEnds;

        SetupWidget(tester, enforcement);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "abc"));
        Assert.Equal("abc", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcde", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef", composing: new TextRange(Start: 3, End: 6)));
        Assert.Equal("abcdef", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 6), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(new TextEditingValue(text: "abcdef"));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }

    [Fact(DisplayName = "MaxLengthEnforcement using default behavior for different platforms.")]
    public void MaxLengthEnforcementUsingDefaultBehaviorForDifferentPlatforms()
    {
        FrameworkDartTester tester = Tester;
        const int maxLength = 5;

        void SetupWidget(FrameworkDartTester tester, MaxLengthEnforcement? enforcement)
        {
            Widget widget = new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(maxLength: maxLength, maxLengthEnforcement: enforcement)));

            tester.PumpWidget(widget);
            tester.PumpAndSettle();
        }
        SetupWidget(tester, null);

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateEditingValue(new TextEditingValue(text: "侬好啊"));
        Assert.Equal("侬好啊", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(
            new TextEditingValue(text: "侬好啊旁友", composing: new TextRange(Start: 3, End: 5)));
        Assert.Equal("侬好啊旁友", state.CurrentTextEditingValue.Text);
        Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);

        state.UpdateEditingValue(
            new TextEditingValue(text: "侬好啊旁友们", composing: new TextRange(Start: 3, End: 6)));
        if (false
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.Linux
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia)
        {
            Assert.Equal("侬好啊旁友们", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 6), state.CurrentTextEditingValue.Composing);
        }
        else
        {
            Assert.Equal("侬好啊旁友", state.CurrentTextEditingValue.Text);
            Assert.Equal(new TextRange(Start: 3, End: 5), state.CurrentTextEditingValue.Composing);
        }

        state.UpdateEditingValue(new TextEditingValue(text: "侬好啊旁友"));
        Assert.Equal("侬好啊旁友", state.CurrentTextEditingValue.Text);
        Assert.Equal(TextRange.Empty, state.CurrentTextEditingValue.Composing);
    }
}
