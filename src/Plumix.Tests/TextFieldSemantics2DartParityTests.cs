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
public sealed class TextFieldSemantics2DartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "suffix has correct semantics")]
    public void SuffixHasCorrectSemantics()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/169499.
        var suffix = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Scaffold(
                        body: new Center(
                            child: new TextField(
                                autofocus: true,
                                decoration: new InputDecoration(
                                    suffix: new Semantics(
                                        key: suffix,
                                        identifier: "myId",
                                        container: true,
                                        child: new SizedBox(width: 50, height: 50, child: new Text("suffix"))))))))));
        tester.PumpAndSettle(); // Wait for autofocus and suffix animation.
        Finds.OneWidget(Find.Text("suffix"));
        ExpectSemantics(
            tester.Semantics.Find(Find.ByKey(suffix)),
            ContainsSemantics(label: "suffix", identifier: "myId", rect: Rect.FromLTWH(0, 0, 50, 50)));
    }

    [Theory(DisplayName = "Activates the text field when receives semantics focus on desktops")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    public void ActivatesTheTextFieldWhenReceivesSemanticsFocusOnDesktops(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(focusNode: focusNode))));
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            flags: SemanticsFlags.IsTextField
                                                | SemanticsFlags.IsFocusable
                                                | SemanticsFlags.HasEnabledState
                                                | SemanticsFlags.IsEnabled,
                                            actions: SemanticsActions.Tap
                                                | SemanticsActions.Focus
                                                | SemanticsActions.DidGainAccessibilityFocus
                                                | SemanticsActions.DidLoseAccessibilityFocus,
                                            inputType: SemanticsInputType.Text,
                                            currentValueLength: 0,
                                            textDirection: TextDirection.Ltr)])])])]),
            ignoreRect: true,
            ignoreTransform: true);

        Assert.False(focusNode.HasFocus);
        semanticsOwner.PerformAction(4, SemanticsActions.DidGainAccessibilityFocus);
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        semanticsOwner.PerformAction(4, SemanticsActions.DidLoseAccessibilityFocus);
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        semantics.Dispose();
    }

    [Fact(DisplayName = "multiple text fields with prefix and suffix have correct semantics order.")]
    public void MultipleTextFieldsWithPrefixAndSuffixHaveCorrectSemanticsOrder()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller1 = NewTextEditingController(text: "abc");
        TextEditingController controller2 = NewTextEditingController(text: "def");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Column(children: [
                        new TextField(
                            decoration: new InputDecoration(prefixText: "prefix1", suffixText: "suffix1"),
                            enabled: false,
                            controller: controller1),
                        new TextField(
                            decoration: new InputDecoration(prefixText: "prefix2", suffixText: "suffix2"),
                            enabled: false,
                            controller: controller2)
                    ]))));
        List<string> orders = tester.Semantics.SimulatedAccessibilityTraversal("prefix1")
            .Select(node => node.Label + node.Value)
            .ToList();
        Assert.Equal(["prefix1", "abc", "suffix1", "prefix2", "def", "suffix2"], orders);
    }

    [Fact(DisplayName = "selection handles are excluded from the semantics")]
    public void SelectionHandlesAreExcludedFromTheSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abcdefghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);
        // Tap on the text field to show the handle.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        // The semantics should only have the text field.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.SetSelection
                            | SemanticsActions.Paste
                            | SemanticsActions.SetText
                            | SemanticsActions.MoveCursorBackwardByWord,
                        value: "abcdefghi",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 9,
                        textDirection: TextDirection.Ltr,
                        textSelection: TextSelection.Collapsed(offset: 9))])]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "An obscured TextField is selectable by default")]
    public void AnObscuredTextFieldIsSelectableByDefault()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/32845
        TextEditingController controller = NewTextEditingController();
        Widget BuildFrame(bool obscureText)
        {
            return OverlayWith(child: new TextField(controller: controller, obscureText: obscureText));
        }

        // Obscure text and don't enable or disable selection.
        tester.PumpWidget(BuildFrame(true));
        tester.EnterText(Find.ByType<TextField>(), "abcdefghi");
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);

        // Long press does select text.
        Offset ePos = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();
        Assert.False(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "An obscured TextField is not selectable when disabled")]
    public void AnObscuredTextFieldIsNotSelectableWhenDisabled()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/32845
        TextEditingController controller = NewTextEditingController();
        Widget BuildFrame(bool obscureText, bool enableInteractiveSelection)
        {
            return OverlayWith(
                child: new TextField(
                    controller: controller,
                    obscureText: obscureText,
                    enableInteractiveSelection: enableInteractiveSelection));
        }

        // Explicitly disabled selection on obscured text.
        tester.PumpWidget(BuildFrame(true, false));
        tester.EnterText(Find.ByType<TextField>(), "abcdefghi");
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);

        // Long press doesn't select text.
        Offset ePos2 = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(ePos2);
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "An obscured TextField is not selectable when read-only")]
    public void AnObscuredTextFieldIsNotSelectableWhenReadOnly()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/32845
        TextEditingController controller = NewTextEditingController();
        Widget BuildFrame(bool obscureText, bool readOnly)
        {
            return OverlayWith(
                child: new TextField(controller: controller, obscureText: obscureText, readOnly: readOnly));
        }

        // Explicitly disabled selection on obscured text that is read-only.
        tester.PumpWidget(BuildFrame(true, true));
        tester.EnterText(Find.ByType<TextField>(), "abcdefghi");
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);

        // Long press doesn't select text.
        Offset ePos2 = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(ePos2);
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "An obscured TextField is selected as one word")]
    public void AnObscuredTextFieldIsSelectedAsOneWord()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, obscureText: true)));
        tester.EnterText(Find.ByType<TextField>(), "abcde fghi");
        SkipPastScrollingAnimation(tester);

        // Long press does select text.
        Offset bPos = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(bPos);
        tester.PumpAndSettle();
        TextSelection selection = controller.Selection;
        Assert.False(selection.IsCollapsed);
        Assert.Equal(0, selection.BaseOffset);
        Assert.Equal(10, selection.ExtentOffset);
    }

    [Fact(DisplayName = "currentValueLength/maxValueLength are in the tree")]
    public void CurrentValueLengthMaxValueLengthAreInTheTree()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLength: 10)))));

        Assert.True(
            semantics.IncludesNodeWith(
                inputType: SemanticsInputType.Text,
                currentValueLength: 0,
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled,
                maxValueLength: 10));

        tester.ShowKeyboard(Find.ByType<TextField>());
        const string testValue = "123";
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(
                text: testValue,
                selection: TextSelection.Collapsed(offset: 3),
                composing: new TextRange(Start: 0, End: testValue.Length)));
        tester.Pump();

        Assert.True(
            semantics.IncludesNodeWith(
                inputType: SemanticsInputType.Text,
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocused,
                maxValueLength: 10,
                currentValueLength: 3));

        semantics.Dispose();
    }

    [Fact(
        DisplayName = "TextField semantics include label when unfocused and label/hint when focused if input is empty")]
    public void TextFieldSemanticsIncludeLabelWhenUnfocusedAndLabelHintWhenFocusedIfInputIsEmpty()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: key,
                    controller: controller,
                    decoration: new InputDecoration(hintText: "hint", labelText: "label"))));

        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));

        Assert.Equal("label", node.Label);
        Assert.Equal("", node.Value);

        // Focus text field.
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        Assert.Equal("label", node.Label);
        Assert.Equal("", node.Value);
        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField semantics always include label and not hint when input value is not empty")]
    public void TextFieldSemanticsAlwaysIncludeLabelAndNotHintWhenInputValueIsNotEmpty()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController(text: "value");
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: key,
                    controller: controller,
                    decoration: new InputDecoration(hintText: "hint", labelText: "label"))));

        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));

        Assert.Equal("label", node.Label);
        Assert.Equal("value", node.Value);

        // Focus text field.
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        Assert.Equal("label", node.Label);
        Assert.Equal("value", node.Value);
        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField semantics")]
    public void TextFieldSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new TextField(key: key, controller: controller)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 0,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Text = "Guten Tag";
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        value: "Guten Tag",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 9,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        tester.Tap(Find.ByKey(key));
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        value: "Guten Tag",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 9,
                        textSelection: TextSelection.Collapsed(offset: 9),
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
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
                        currentValueLength: 9,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Text = "Schönen Feierabend";
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        textSelection: TextSelection.Collapsed(offset: 0),
                        value: "Schönen Feierabend",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 18,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    // Regressing test for https://github.com/flutter/flutter/issues/99763
    [Fact(DisplayName = "Update textField semantics when obscureText changes")]
    public void UpdateTextFieldSemanticsWhenObscureTextChanges()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(new ObscureTextTestWidget(controller: controller));

        controller.Text = "Hello";
        tester.Pump();

        Assert.True(
            semantics.IncludesNodeWith(
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                textDirection: TextDirection.Ltr,
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled,
                value: "Hello",
                inputType: SemanticsInputType.Text));

        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();

        Assert.True(
            semantics.IncludesNodeWith(
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                textDirection: TextDirection.Ltr,
                inputType: SemanticsInputType.Text,
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsObscured));

        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();

        Assert.True(
            semantics.IncludesNodeWith(
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                textDirection: TextDirection.Ltr,
                flags: SemanticsFlags.IsTextField
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled,
                value: "Hello",
                inputType: SemanticsInputType.Text));

        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField semantics, enableInteractiveSelection = false")]
    public void TextFieldSemanticsEnableInteractiveSelectionFalse()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(child: new TextField(key: key, controller: controller, enableInteractiveSelection: false)));

        tester.Tap(Find.ByKey(key));
        tester.Pump();

        // Absent the following because enableInteractiveSelection: false
        // SemanticsAction.moveCursorBackwardByCharacter,
        // SemanticsAction.moveCursorBackwardByWord,
        // SemanticsAction.setSelection,
        // SemanticsAction.paste,
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    TestSemantics.RootChild(
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 0,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus | SemanticsActions.SetText,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField semantics for selections")]
    public void TextFieldSemanticsForSelections()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        controller.Text = "Hello";
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new TextField(key: key, controller: controller)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Hello",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 5,
                        textDirection: TextDirection.Ltr,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        // Focus the text field
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        value: "Hello",
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 5,
                        textSelection: TextSelection.Collapsed(offset: 5),
                        textDirection: TextDirection.Ltr,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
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
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 5,
                        textSelection: new TextSelection(BaseOffset: 5, ExtentOffset: 3),
                        textDirection: TextDirection.Ltr,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.MoveCursorBackwardByCharacter
                            | SemanticsActions.MoveCursorForwardByCharacter
                            | SemanticsActions.MoveCursorBackwardByWord
                            | SemanticsActions.MoveCursorForwardByWord
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste
                            | SemanticsActions.Cut
                            | SemanticsActions.Copy,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused)])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField change selection with semantics")]
    public void TextFieldChangeSelectionWithSemantics()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        TextEditingController controller = NewTextEditingController();
        controller.Text = "Hello";
        Key key = new UniqueKey();

        tester.PumpWidget(OverlayWith(child: new TextField(key: key, controller: controller)));

        // Focus the text field
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        const int inputFieldId = 2;

        Assert.Equal(TextSelection.Collapsed(offset: 5, affinity: TextAffinity.Upstream), controller.Selection);
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            value: "Hello",
                            inputType: SemanticsInputType.Text,
                            currentValueLength: 5,
                            textSelection: TextSelection.Collapsed(offset: 5),
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap
                                | SemanticsActions.Focus
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection
                                | SemanticsActions.SetText
                                | SemanticsActions.Paste,
                            flags: SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.HasEnabledState
                                | SemanticsFlags.IsEnabled
                                | SemanticsFlags.IsFocused)])]),
            ignoreTransform: true,
            ignoreRect: true);

        // move cursor back once
        semanticsOwner.PerformAction(
            inputFieldId,
            SemanticsActions.SetSelection,
            new Dictionary<object, object?> { ["base"] = 4, ["extent"] = 4 });
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4), controller.Selection);

        // move cursor to front
        semanticsOwner.PerformAction(
            inputFieldId,
            SemanticsActions.SetSelection,
            new Dictionary<object, object?> { ["base"] = 0, ["extent"] = 0 });
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 0), controller.Selection);

        // select all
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
                            inputType: SemanticsInputType.Text,
                            currentValueLength: 5,
                            textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 5),
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap
                                | SemanticsActions.Focus
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection
                                | SemanticsActions.SetText
                                | SemanticsActions.Paste
                                | SemanticsActions.Cut
                                | SemanticsActions.Copy,
                            flags: SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.HasEnabledState
                                | SemanticsFlags.IsEnabled
                                | SemanticsFlags.IsFocused)])]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "When clipboard empty, no semantics paste option")]
    public void WhenClipboardEmptyNoSemanticsPasteOption()
    {
        FrameworkDartTester tester = Tester;
        const string textInTextField = "Hello";

        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        TextEditingController controller = NewTextEditingController();
        controller.Text = textInTextField;
        Key key = new UniqueKey();

        // Clear the clipboard.
        Clipboard.SetData(new ClipboardData(text: ""));

        tester.PumpWidget(OverlayWith(child: new TextField(key: key, controller: controller)));

        const int inputFieldId = 2;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            flags: SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.HasEnabledState
                                | SemanticsFlags.IsEnabled,
                            actions: SemanticsActions.Tap | SemanticsActions.Focus,
                            value: textInTextField,
                            inputType: SemanticsInputType.Text,
                            currentValueLength: 5,
                            textDirection: TextDirection.Ltr)])]),
            ignoreRect: true,
            ignoreTransform: true);

        semanticsOwner.PerformAction(inputFieldId, SemanticsActions.Tap);
        tester.Pump();

        // No paste option.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: inputFieldId,
                            flags: SemanticsFlags.IsTextField
                                | SemanticsFlags.IsFocusable
                                | SemanticsFlags.HasEnabledState
                                | SemanticsFlags.IsEnabled
                                | SemanticsFlags.IsFocused,
                            actions: SemanticsActions.Tap
                                | SemanticsActions.Focus
                                | SemanticsActions.MoveCursorBackwardByCharacter
                                | SemanticsActions.MoveCursorBackwardByWord
                                | SemanticsActions.SetSelection
                                | SemanticsActions.SetText,
                            value: textInTextField,
                            inputType: SemanticsInputType.Text,
                            currentValueLength: 5,
                            textDirection: TextDirection.Ltr,
                            textSelection: new TextSelection(
                                BaseOffset: textInTextField.Length,
                                ExtentOffset: textInTextField.Length))])]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
        // On web, we don't check for pasteability because that triggers a
        // permission dialog in the browser.
        // https://github.com/flutter/flutter/pull/57139#issuecomment-629048058
    }

    [Fact(DisplayName = "TextField semantics")]
    public void TextFieldSemantics2()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: key,
                    controller: controller,
                    maxLength: 10,
                    decoration: new InputDecoration(labelText: "label", hintText: "hint", helperText: "helper"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        label: "label",
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        maxValueLength: 10,
                        currentValueLength: 0,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled,
                        children: [
                            new TestSemantics(label: "helper", textDirection: TextDirection.Ltr),
                            new TestSemantics(label: "10 characters remaining", textDirection: TextDirection.Ltr)
                        ])])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    TestSemantics.RootChild(
                        label: "label",
                        textDirection: TextDirection.Ltr,
                        textSelection: new TextSelection(BaseOffset: 0, ExtentOffset: 0),
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 0,
                        maxValueLength: 10,
                        actions: SemanticsActions.Tap
                            | SemanticsActions.Focus
                            | SemanticsActions.SetSelection
                            | SemanticsActions.SetText
                            | SemanticsActions.Paste,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocused,
                        children: [
                            new TestSemantics(id: 2, label: "helper", textDirection: TextDirection.Ltr),
                            new TestSemantics(
                                label: "10 characters remaining",
                                flags: SemanticsFlags.IsLiveRegion,
                                textDirection: TextDirection.Ltr)
                        ])])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);

        controller.Text = "hello";
        tester.Pump();
        semantics.Dispose();
    }
}
