using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_form_field_row_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFormFieldRowUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Passes textAlign to underlying CupertinoTextField")]
    public void PassesTextAlignToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        TextAlign alignment = TextAlign.Center;

        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(textAlign: alignment))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(alignment, textFieldWidget.TextAlign);
    }

    [Fact(DisplayName = "Passes spellCheckConfiguration to underlying CupertinoTextField")]
    public void PassesSpellCheckConfigurationToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        var spellCheckConfig = new SpellCheckConfiguration(
            spellCheckService: new DefaultSpellCheckService(),
            misspelledSelectionColor: Color.FromARGB(255, 255, 255, 0));

        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoTextFormFieldRow(spellCheckConfiguration: spellCheckConfig))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(spellCheckConfig, textFieldWidget.SpellCheckConfiguration);
    }

    [Fact(DisplayName = "Passes scrollPhysics to underlying TextField")]
    public void PassesScrollPhysicsToUnderlyingTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollPhysics = new ScrollPhysics();

        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(scrollPhysics: scrollPhysics))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(scrollPhysics, textFieldWidget.ScrollPhysics);
    }

    [Fact(DisplayName = "Passes textAlignVertical to underlying CupertinoTextField")]
    public void PassesTextAlignVerticalToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        TextAlignVertical textAlignVertical = TextAlignVertical.Bottom;

        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoTextFormFieldRow(textAlignVertical: textAlignVertical))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(textAlignVertical, textFieldWidget.TextAlignVertical);
    }

    [Fact(DisplayName = "Passes textInputAction to underlying CupertinoTextField")]
    public void PassesTextInputActionToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoTextFormFieldRow(textInputAction: TextInputAction.Next))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(TextInputAction.Next, textFieldWidget.TextInputAction);
    }

    [Fact(DisplayName = "Passes onEditingComplete to underlying CupertinoTextField")]
    public void PassesOnEditingCompleteToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        void OnEditingComplete()
        {
        }

        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoTextFormFieldRow(onEditingComplete: OnEditingComplete))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(OnEditingComplete, textFieldWidget.OnEditingComplete);
    }

    [Fact(DisplayName = "Passes cursor attributes to underlying CupertinoTextField")]
    public void PassesCursorAttributesToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        double cursorWidth = 3.14;
        double cursorHeight = 6.28;
        var cursorRadius = Radius.Circular(2);
        Color cursorColor = CupertinoColors.SystemPurple;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            cursorWidth: cursorWidth,
            cursorHeight: cursorHeight,
            cursorColor: cursorColor))));

        Finder textFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(textFieldFinder);

        CupertinoTextField textFieldWidget = tester.Widget<CupertinoTextField>(textFieldFinder);
        Assert.Equal(cursorWidth, textFieldWidget.CursorWidth);
        Assert.Equal(cursorHeight, textFieldWidget.CursorHeight);
        Assert.Equal(cursorRadius, textFieldWidget.CursorRadius);
        Assert.Equal(cursorColor, textFieldWidget.CursorColor);
    }

    [Fact(DisplayName = "onFieldSubmit callbacks are called")]
    public void OnFieldSubmitCallbacksAreCalled()
    {
        using FrameworkDartTester tester = CreateTester();
        bool called = false;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(onFieldSubmitted: _ =>
        {
            called = true;
        }))));

        tester.ShowKeyboard(Find.ByType<CupertinoTextField>());
        tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        tester.Pump();
        Assert.True(called);
    }

    [Fact(DisplayName = "onChanged callbacks are called")]
    public void OnChangedCallbacksAreCalled()
    {
        using FrameworkDartTester tester = CreateTester();
        string value = null!;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(onChanged: v =>
        {
            value = v;
        }))));

        tester.EnterText(Find.ByType<CupertinoTextField>(), "Soup");
        tester.Pump();
        Assert.Equal("Soup", value);
    }

    [Fact(DisplayName = "autovalidateMode is passed to super")]
    public void AutovalidateModeIsPassedToSuper()
    {
        using FrameworkDartTester tester = CreateTester();
        int validateCalled = 0;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            autovalidateMode: AutovalidateMode.Always,
            validator: _ =>
            {
                validateCalled++;
                return null;
            }))));

        Assert.Equal(1, validateCalled);
        tester.EnterText(Find.ByType<CupertinoTextField>(), "a");
        tester.Pump();
        Assert.Equal(2, validateCalled);
    }

    [Fact(DisplayName = "validate is called if widget is enabled")]
    public void ValidateIsCalledIfWidgetIsEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        int validateCalled = 0;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            enabled: true,
            autovalidateMode: AutovalidateMode.Always,
            validator: _ =>
            {
                validateCalled += 1;
                return null;
            }))));

        Assert.Equal(1, validateCalled);
        tester.EnterText(Find.ByType<CupertinoTextField>(), "a");
        tester.Pump();
        Assert.Equal(2, validateCalled);
    }

    // skip: isBrowser
    [Fact(DisplayName = "readonly text form field will hide cursor by default")]
    public void ReadonlyTextFormFieldWillHideCursorByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            initialValue: "readonly",
            readOnly: true))));

        tester.ShowKeyboard(Find.ByType<CupertinoTextFormFieldRow>());
        Assert.False(tester.TestTextInput.HasAnyClients);

        tester.Tap(Find.ByType<CupertinoTextField>());
        tester.Pump();
        Assert.False(tester.TestTextInput.HasAnyClients);

        tester.LongPress(Find.Text("readonly"));
        tester.Pump();

        // Context menu should not have paste.
        Finds.OneWidget(Find.ByType<CupertinoTextSelectionToolbar>());
        Finds.Nothing(Find.Text("Paste"));

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        // Make sure it does not paint caret for a period of time.
        tester.Pump(Ms(200));
        Assert.Equal(0, PaintRecording.Record(renderEditable).CountCalls("drawRect"));

        tester.Pump(Ms(200));
        Assert.Equal(0, PaintRecording.Record(renderEditable).CountCalls("drawRect"));

        tester.Pump(Ms(200));
        Assert.Equal(0, PaintRecording.Record(renderEditable).CountCalls("drawRect"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/54472.
    [Fact(DisplayName = "reset resets the text fields value to the initialValue")]
    public void ResetResetsTheTextFieldsValueToTheInitialValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(initialValue: "initialValue"))));

        tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), "changedValue");

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<CupertinoTextFormFieldRow>());
        state.Reset();

        Finds.Nothing(Find.Text("changedValue"));
        Finds.OneWidget(Find.Text("initialValue"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/54472.
    [Fact(DisplayName = "didChange changes text fields value")]
    public void DidChangeChangesTextFieldsValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(initialValue: "initialValue"))));

        Finds.OneWidget(Find.Text("initialValue"));

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<CupertinoTextFormFieldRow>());
        state.DidChange("changedValue");

        Finds.Nothing(Find.Text("initialValue"));
        Finds.OneWidget(Find.Text("changedValue"));
    }

    [Fact(DisplayName = "onChanged callbacks value and FormFieldState.value are sync")]
    public void OnChangedCallbacksValueAndFormFieldStateValueAreSync()
    {
        using FrameworkDartTester tester = CreateTester();
        bool called = false;

        FormFieldState<string> state = null!;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(onChanged: value =>
        {
            called = true;
            Assert.Equal(state.Value, value);
        }))));

        state = tester.State<FormFieldState<string>>(Find.ByType<CupertinoTextFormFieldRow>());

        tester.EnterText(Find.ByType<CupertinoTextField>(), "Soup");

        Assert.True(called);
    }

    [Fact(DisplayName = "autofillHints is passed to super")]
    public void AutofillHintsIsPassedToSuper()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(autofillHints: [
            AutofillHints.CountryName
        ]))));

        CupertinoTextField widget = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.Equal(new List<string> { AutofillHints.CountryName }, widget.AutofillHints);
    }

    [Fact(DisplayName = "autovalidateMode is passed to super")]
    public void AutovalidateModeIsPassedToSuper2()
    {
        using FrameworkDartTester tester = CreateTester();
        int validateCalled = 0;

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CupertinoTextFormFieldRow(
            autovalidateMode: AutovalidateMode.OnUserInteraction,
            validator: _ =>
            {
                validateCalled++;
                return null;
            }))));

        Assert.Equal(0, validateCalled);
        tester.EnterText(Find.ByType<CupertinoTextField>(), "a");
        tester.Pump();
        Assert.Equal(1, validateCalled);
    }

    [Fact(DisplayName = "AutovalidateMode.always mode shows error from the start")]
    public void AutovalidateModeAlwaysModeShowsErrorFromTheStart()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            initialValue: "Value",
            autovalidateMode: AutovalidateMode.Always,
            validator: _ => "Error"))));

        Finder errorTextFinder = Find.ByType<Text>();
        Finds.OneWidget(errorTextFinder);

        Text errorText = tester.Widget<Text>(errorTextFinder);
        Assert.Equal("Error", errorText.Data);
    }

    [Fact(DisplayName = "Shows error text upon invalid input")]
    public void ShowsErrorTextUponInvalidInput()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(
            controller: controller,
            autovalidateMode: AutovalidateMode.OnUserInteraction,
            validator: _ => "Error"))));

        Finds.Nothing(Find.ByType<Text>());

        controller.Text = "Value";

        tester.PumpAndSettle();

        Finder errorTextFinder = Find.ByType<Text>();
        Finds.OneWidget(errorTextFinder);

        Text errorText = tester.Widget<Text>(errorTextFinder);
        Assert.Equal("Error", errorText.Data);
    }

    [Fact(DisplayName = "Shows prefix")]
    public void ShowsPrefix()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(prefix: new Text("Enter Value")))));

        Finder errorTextFinder = Find.ByType<Text>();
        Finds.OneWidget(errorTextFinder);

        Text errorText = tester.Widget<Text>(errorTextFinder);
        Assert.Equal("Enter Value", errorText.Data);
    }

    [Fact(DisplayName = "Passes textDirection to underlying CupertinoTextField")]
    public void PassesTextDirectionToUnderlyingCupertinoTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(textDirection: TextDirection.Ltr))));

        Finder ltrTextFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(ltrTextFieldFinder);

        CupertinoTextField ltrTextFieldWidget = tester.Widget<CupertinoTextField>(ltrTextFieldFinder);
        Assert.Equal(TextDirection.Ltr, ltrTextFieldWidget.TextDirection);

        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(textDirection: TextDirection.Rtl))));

        Finder rtlTextFieldFinder = Find.ByType<CupertinoTextField>();
        Finds.OneWidget(rtlTextFieldFinder);

        CupertinoTextField rtlTextFieldWidget = tester.Widget<CupertinoTextField>(rtlTextFieldFinder);
        Assert.Equal(TextDirection.Rtl, rtlTextFieldWidget.TextDirection);
    }

    [Fact(DisplayName = "CupertinoTextFormFieldRow onChanged is called when the form is reset")]
    public void CupertinoTextFormFieldRowOnChangedIsCalledWhenTheFormIsReset()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/123009.
        var stateKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        var formKey = new LabeledGlobalKey<FormState>(null);
        string value = "initialValue";

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Form(
            key: formKey,
            child: new CupertinoTextFormFieldRow(
                key: stateKey,
                initialValue: value,
                onChanged: newValue =>
                {
                    value = newValue;
                })))));

        // Initial value is 'initialValue'.
        Assert.Equal("initialValue", stateKey.CurrentState!.Value);
        Assert.Equal("initialValue", value);

        // Change value to 'changedValue'.
        tester.EnterText(Find.ByType<CupertinoTextField>(), "changedValue");
        Assert.Equal("changedValue", stateKey.CurrentState!.Value);
        Assert.Equal("changedValue", value);

        // Should be back to 'initialValue' when the form is reset.
        formKey.CurrentState!.Reset();
        tester.Pump();
        Assert.Equal("initialValue", stateKey.CurrentState!.Value);
        Assert.Equal("initialValue", value);
    }

    [Fact(DisplayName = "CupertinoTextFormFieldRow does not crash at zero area")]
    public void CupertinoTextFormFieldRowDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoTextFormFieldRow(controller: controller))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoTextFormFieldRow>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
    }
}
