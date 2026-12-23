using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/form_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FormUpstreamDartParityTests
{
    [Fact(DisplayName = "onSaved callback is called")]
    public void OnSavedCallbackIsCalled()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? fieldValue = null;

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        child: new TextFormField(onSaved: value => fieldValue = value)))))));
        }

        tester.PumpWidget(BuildBuilder());

        Assert.Null(fieldValue);

        void CheckText(string testValue)
        {
            tester.EnterText(Find.ByType<TextFormField>(), testValue);
            formKey.CurrentState!.Save();
            // Pumping is unnecessary because callback happens regardless of frames.
            Assert.Equal(testValue, fieldValue);
        }

        CheckText("Test");
        CheckText("");
    }

    [Fact(DisplayName = "onChanged callback is called")]
    public void OnChangedCallbackIsCalled()
    {
        using var tester = new FrameworkDartTester();
        string? fieldValue = null;

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(child: new TestTextField(
                        onChanged: value => fieldValue = value)))))));
        }

        tester.PumpWidget(BuildBuilder());

        Assert.Null(fieldValue);

        void CheckText(string testValue)
        {
            tester.EnterText(Find.ByType<TestTextField>(), testValue);
            // Pumping is unnecessary because callback happens regardless of frames.
            Assert.Equal(testValue, fieldValue);
        }

        CheckText("Test");
        CheckText("");
    }

    [Fact(DisplayName = "onReset callback is called")]
    public void OnResetCallbackIsCalled()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        bool resetCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Form(
            key: formKey,
            child: new FormField<string>(builder: _ => SizedBox.Shrink(), onReset: () => resetCalled = true))));

        Assert.False(resetCalled);

        formKey.CurrentState!.Reset();
        tester.Pump();

        Assert.True(resetCalled);
    }

    [Fact(DisplayName = "Validator sets the error text only when validate is called")]
    public void ValidatorSetsTheErrorTextOnlyWhenValidateIsCalled()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? ErrorText(string? value) => $"{value ?? ""}/error";

        Widget BuildBuilder(AutovalidateMode autovalidateMode)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        autovalidateMode: autovalidateMode,
                        child: new TextFormField(validator: ErrorText)))))));
        }

        // Start off not autovalidating.
        tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled));

        void CheckErrorText(string testValue)
        {
            formKey.CurrentState!.Reset();
            tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled));
            tester.EnterText(Find.ByType<TextFormField>(), testValue);
            tester.Pump();

            // We have to manually validate if we're not autovalidating.
            Finds.Nothing(Find.Text(ErrorText(testValue)!));
            formKey.CurrentState!.Validate();
            tester.Pump();
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));

            // Try again with autovalidation. Should validate immediately.
            formKey.CurrentState!.Reset();
            tester.PumpWidget(BuildBuilder(AutovalidateMode.Always));
            tester.EnterText(Find.ByType<TextFormField>(), testValue);
            tester.Pump();

            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
        }

        CheckErrorText("Test");
        CheckErrorText("");
    }

    [Theory(DisplayName = "test.testName")]
    [InlineData(0)]
    [InlineData(1)]
    public void TestTestName(int index)
    {
        PlatformAnnounceScenario test = new PlatformAnnounceScenario[]
        {
            new PlatformAnnounceScenario(supportsAnnounce: false,
                testName: "Should announce only the first error message when validate returns errors "
                    + "and announce = false"),
            new PlatformAnnounceScenario(supportsAnnounce: true,
                testName: "Should not announce error message when validate returns errors and announce = true"),
        }[index];
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(SupportsAnnounce: test.SupportsAnnounce),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    key: formKey,
                    child: new Column(
                        children:
                        [
                            new TextFormField(validator: _ => "First error message"),
                            new TextFormField(validator: _ => "Second error message"),
                        ]))))))));
        formKey.CurrentState!.Reset();
        tester.EnterText(Find.ByType<TextFormField>().First, "");
        tester.Pump();

        // Manually validate.
        Finds.Nothing(Find.Text("First error message"));
        Finds.Nothing(Find.Text("Second error message"));
        formKey.CurrentState!.Validate();
        tester.Pump();
        Finds.OneWidget(Find.Text("First error message"));
        Finds.OneWidget(Find.Text("Second error message"));

        if (test.SupportsAnnounce)
        {
            Assert.Collection(
                tester.TakeAnnouncements(),
                item => SemanticsMatchers.ExpectAnnouncement(
                    item,
                    "First error message",
                    textDirection: TextDirection.Ltr,
                    assertiveness: Assertiveness.Assertive));
        }
        else
        {
            Assert.Empty(tester.TakeAnnouncements());
        }
    }

    [Fact(DisplayName = "isValid returns true when a field is valid")]
    public void IsValidReturnsTrueWhenAFieldIsValid()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey1 = new LabeledGlobalKey<FormFieldState<string>>(null);
        var fieldKey2 = new LabeledGlobalKey<FormFieldState<string>>(null);
        const string validString = "Valid string";
        string? Validator(string? s) => s == validString ? null : "Error text";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(child: new ListView(
                        children:
                        [
                            new TextFormField(
                                key: fieldKey1,
                                initialValue: validString,
                                validator: Validator,
                                autovalidateMode: AutovalidateMode.Always),
                            new TextFormField(
                                key: fieldKey2,
                                initialValue: validString,
                                validator: Validator,
                                autovalidateMode: AutovalidateMode.Always),
                        ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        Assert.True(fieldKey1.CurrentState!.IsValid);
        Assert.True(fieldKey2.CurrentState!.IsValid);
    }

    [Fact(DisplayName = "isValid returns false when the field is invalid and does not change error display")]
    public void IsValidReturnsFalseWhenTheFieldIsInvalidAndDoesNotChangeErrorDisplay()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey1 = new LabeledGlobalKey<FormFieldState<string>>(null);
        var fieldKey2 = new LabeledGlobalKey<FormFieldState<string>>(null);
        const string validString = "Valid string";
        string? Validator(string? s) => s == validString ? null : "Error text";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(child: new ListView(
                        children:
                        [
                            new TextFormField(
                                key: fieldKey1,
                                initialValue: validString,
                                validator: Validator,
                                autovalidateMode: AutovalidateMode.Disabled),
                            new TextFormField(
                                key: fieldKey2,
                                initialValue: "",
                                validator: Validator,
                                autovalidateMode: AutovalidateMode.Disabled),
                        ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        Assert.True(fieldKey1.CurrentState!.IsValid);
        Assert.False(fieldKey2.CurrentState!.IsValid);
        Assert.False(fieldKey2.CurrentState!.HasError);
    }

    [Fact(DisplayName = "validateGranularly returns a set containing all, and only, invalid fields")]
    public void ValidateGranularlyReturnsASetContainingAllAndOnlyInvalidFields()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        var validFieldsKey = new UniqueKey();
        var invalidFieldsKey = new UniqueKey();

        const string validString = "Valid string";
        const string invalidString = "Invalid string";
        string? Validator(string? s) => s == validString ? null : "Error text";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        child: new ListView(
                            children:
                            [
                                new TextFormField(
                                    key: validFieldsKey,
                                    initialValue: validString,
                                    validator: Validator,
                                    autovalidateMode: AutovalidateMode.Disabled),
                                new TextFormField(
                                    key: invalidFieldsKey,
                                    initialValue: invalidString,
                                    validator: Validator,
                                    autovalidateMode: AutovalidateMode.Disabled),
                                new TextFormField(
                                    key: invalidFieldsKey,
                                    initialValue: invalidString,
                                    validator: Validator,
                                    autovalidateMode: AutovalidateMode.Disabled),
                            ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        IReadOnlySet<FormFieldState> validationResult = formKey.CurrentState!.ValidateGranularly();

        Assert.Equal(2, validationResult.Count);
        Assert.Equal(2, validationResult.Where(@field => @field.Widget.Key == invalidFieldsKey).Count());
        Assert.Equal(0, validationResult.Where(@field => @field.Widget.Key == validFieldsKey).Count());
    }

    [Fact(DisplayName = "Multiple TextFormFields communicate")]
    public void MultipleTextFormFieldsCommunicate()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        // Input 2's validator depends on a input 1's value.
        string? ErrorText(string? input) => $"{fieldKey.CurrentState!.Value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        autovalidateMode: AutovalidateMode.Always,
                        child: new ListView(
                            children:
                            [
                                new TextFormField(key: fieldKey),
                                new TextFormField(validator: ErrorText),
                            ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        void CheckErrorText(string testValue)
        {
            tester.EnterText(Find.ByType<TextFormField>().First, testValue);
            tester.Pump();

            // Check for a new Text widget with our error text.
            Finds.OneWidget(Find.Text($"{testValue}/error"));
            return;
        }

        CheckErrorText("Test");
        CheckErrorText("");
    }

    [Fact(DisplayName = "Provide initial value to input when no controller is specified")]
    public void ProvideInitialValueToInputWhenNoControllerIsSpecified()
    {
        using var tester = new FrameworkDartTester();
        const string initialValue = "hello";
        var inputKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(child: new TextFormField(
                        key: inputKey,
                        initialValue: "hello")))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<TextFormField>());

        // initial value should be loaded into keyboard editing state
        Assert.NotNull(tester.TestTextInput.EditingState);
        Assert.Equal(initialValue, tester.TestTextInput.EditingState!["text"]);

        // initial value should also be visible in the raw input line
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(initialValue, editableText.Widget.Controller.Text);

        // sanity check, make sure we can still edit the text and everything updates
        Assert.Equal(initialValue, inputKey.CurrentState!.Value);
        tester.EnterText(Find.ByType<TextFormField>(), "world");
        tester.Pump();
        Assert.Equal("world", inputKey.CurrentState!.Value);
        Assert.Equal("world", editableText.Widget.Controller.Text);
    }

    [Fact(DisplayName = "Controller defines initial value")]
    public void ControllerDefinesInitialValue()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController(text: "hello");
        tester.AddTearDown(() => controller.Dispose());
        const string initialValue = "hello";
        var inputKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(child: new TextFormField(
                        key: inputKey,
                        controller: controller)))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<TextFormField>());

        // initial value should be loaded into keyboard editing state
        Assert.NotNull(tester.TestTextInput.EditingState);
        Assert.Equal(initialValue, tester.TestTextInput.EditingState!["text"]);

        // initial value should also be visible in the raw input line
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(initialValue, editableText.Widget.Controller.Text);
        Assert.Equal(initialValue, controller.Text);

        // sanity check, make sure we can still edit the text and everything updates
        Assert.Equal(initialValue, inputKey.CurrentState!.Value);
        tester.EnterText(Find.ByType<TextFormField>(), "world");
        tester.Pump();
        Assert.Equal("world", inputKey.CurrentState!.Value);
        Assert.Equal("world", editableText.Widget.Controller.Text);
        Assert.Equal("world", controller.Text);
    }

    [Fact(DisplayName = "TextFormField resets to its initial value")]
    public void TextFormFieldResetsToItsInitialValue()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        var inputKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        var controller = new TextEditingController(text: "Plover");
        tester.AddTearDown(() => controller.Dispose());

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        child: new TextFormField(key: inputKey, controller: controller)))))));
        }

        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<TextFormField>());
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // overwrite initial value.
        controller.Text = "Xyzzy";
        tester.Idle();
        Assert.Equal("Xyzzy", editableText.Widget.Controller.Text);
        Assert.Equal("Xyzzy", inputKey.CurrentState!.Value);
        Assert.Equal("Xyzzy", controller.Text);

        // verify value resets to initialValue on reset.
        formKey.CurrentState!.Reset();
        tester.Idle();
        Assert.Equal("Plover", inputKey.CurrentState!.Value);
        Assert.Equal("Plover", editableText.Widget.Controller.Text);
        Assert.Equal("Plover", controller.Text);
    }

    [Fact(DisplayName = "TextEditingController updates to/from form field value")]
    public void TextEditingControllerUpdatesToFromFormFieldValue()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new TextEditingController(text: "Foo");
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController(text: "Bar");
        tester.AddTearDown(() => controller2.Dispose());
        var inputKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        TextEditingController? currentController = null;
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
                        child: new Center(child: new Plumix.Material.Material(child: new Form(child: new TextFormField(
                            key: inputKey,
                            controller: currentController)))))));
            });
        }

        tester.PumpWidget(BuildBuilder());
        tester.ShowKeyboard(Find.ByType<TextFormField>());

        // verify initially empty.
        Assert.NotNull(tester.TestTextInput.EditingState);
        Assert.Equal("", tester.TestTextInput.EditingState!["text"]);
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Empty(editableText.Widget.Controller.Text);

        // verify changing the controller from null to controller1 sets the value.
        setState(() => currentController = controller1);
        tester.Pump();
        Assert.Equal("Foo", editableText.Widget.Controller.Text);
        Assert.Equal("Foo", inputKey.CurrentState!.Value);

        // verify changes to controller1 text are visible in text field and set in form value.
        controller1.Text = "Wobble";
        tester.Idle();
        Assert.Equal("Wobble", editableText.Widget.Controller.Text);
        Assert.Equal("Wobble", inputKey.CurrentState!.Value);

        // verify changes to the field text update the form value and controller1.
        tester.EnterText(Find.ByType<TextFormField>(), "Wibble");
        tester.Pump();
        Assert.Equal("Wibble", inputKey.CurrentState!.Value);
        Assert.Equal("Wibble", editableText.Widget.Controller.Text);
        Assert.Equal("Wibble", controller1.Text);

        // verify that switching from controller1 to controller2 is handled.
        setState(() => currentController = controller2);
        tester.Pump();
        Assert.Equal("Bar", inputKey.CurrentState!.Value);
        Assert.Equal("Bar", editableText.Widget.Controller.Text);
        Assert.Equal("Bar", controller2.Text);
        Assert.Equal("Wibble", controller1.Text);

        // verify changes to controller2 text are visible in text field and set in form value.
        controller2.Text = "Xyzzy";
        tester.Idle();
        Assert.Equal("Xyzzy", editableText.Widget.Controller.Text);
        Assert.Equal("Xyzzy", inputKey.CurrentState!.Value);
        Assert.Equal("Wibble", controller1.Text);

        // verify changes to controller1 text are not visible in text field or set in form value.
        controller1.Text = "Plugh";
        tester.Idle();
        Assert.Equal("Xyzzy", editableText.Widget.Controller.Text);
        Assert.Equal("Xyzzy", inputKey.CurrentState!.Value);
        Assert.Equal("Plugh", controller1.Text);

        // verify that switching from controller2 to null is handled.
        setState(() => currentController = null);
        tester.Pump();
        Assert.Equal("Xyzzy", inputKey.CurrentState!.Value);
        Assert.Equal("Xyzzy", editableText.Widget.Controller.Text);
        Assert.Equal("Xyzzy", controller2.Text);
        Assert.Equal("Plugh", controller1.Text);

        // verify that changes to the field text update the form value but not the previous controllers.
        tester.EnterText(Find.ByType<TextFormField>(), "Plover");
        tester.Pump();
        Assert.Equal("Plover", inputKey.CurrentState!.Value);
        Assert.Equal("Plover", editableText.Widget.Controller.Text);
        Assert.Equal("Plugh", controller1.Text);
        Assert.Equal("Xyzzy", controller2.Text);
    }

    [Fact(DisplayName = "No crash when a TextFormField is removed from the tree")]
    public void NoCrashWhenATextFormFieldIsRemovedFromTheTree()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? fieldValue = null;

        Widget BuildBuilder(bool remove)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        child: remove
                            ? new Container()
                            : new TextFormField(
                                autofocus: true,
                                onSaved: value => fieldValue = value,
                                validator: value => (value == null || value.Length == 0) ? null : "yes")))))));
        }

        tester.PumpWidget(BuildBuilder(false));

        Assert.Null(fieldValue);
        Assert.True(formKey.CurrentState!.Validate());

        tester.EnterText(Find.ByType<TextFormField>(), "Test");
        tester.PumpWidget(BuildBuilder(false));

        // Form wasn't saved yet.
        Assert.Null(fieldValue);
        Assert.False(formKey.CurrentState!.Validate());

        formKey.CurrentState!.Save();

        // Now fieldValue is saved.
        Assert.Equal("Test", fieldValue);
        Assert.False(formKey.CurrentState!.Validate());

        // Now remove the field with an error.
        tester.PumpWidget(BuildBuilder(true));

        // Reset the form. Should not crash.
        formKey.CurrentState!.Reset();
        formKey.CurrentState!.Save();
        Assert.True(formKey.CurrentState!.Validate());
    }

    [Fact(DisplayName =
        "Does not auto-validate before value changes when autovalidateMode is set to onUserInteraction")]
    public void DoesNotAutoValidateBeforeValueChangesWhenAutovalidateModeIsSetToOnUserInteractio()
    {
        using var tester = new FrameworkDartTester();
        FormFieldState<string> formFieldState = null!;

        string? ErrorText(string? value) => $"{value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new FormField<string>(
                        initialValue: "foo",
                        autovalidateMode: AutovalidateMode.OnUserInteraction,
                        builder: state =>
                        {
                            formFieldState = state;
                            return new Container();
                        },
                        validator: ErrorText))))));
        }

        tester.PumpWidget(BuildBuilder());
        // The form field has no error.
        Assert.False(formFieldState.HasError);
        // No error widget is visible.
        Finds.Nothing(Find.Text(ErrorText("foo")!));
    }

    [Fact(DisplayName =
        "Does not auto-validate before value changes when autovalidateMode is set to onUserInteractionIfError")]
    public void DoesNotAutoValidateBeforeValueChangesWhenAutovalidateModeIsSetToOnUserInteractio2()
    {
        using var tester = new FrameworkDartTester();
        FormFieldState<string> formFieldState = null!;

        string? ErrorText(string? value) => (value == null || value.Length == 0) ? "Required" : null;

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new FormField<string>(
                        initialValue: "foo",
                        autovalidateMode: AutovalidateMode.OnUserInteractionIfError,
                        builder: state =>
                        {
                            formFieldState = state;
                            return new Container();
                        },
                        validator: ErrorText))))));
        }

        tester.PumpWidget(BuildBuilder());

        // The form field has no error.
        Assert.False(formFieldState.HasError);
        // No "Required" error is visible.
        Finds.Nothing(Find.Text("Required"));
    }

    [Fact(DisplayName =
        "Does not auto-validate before value changes even when initialValue is empty and autovalidateMode "
        + "is set to onUserInteractionIfError")]
    public void DoesNotAutoValidateBeforeValueChangesEvenWhenInitialValueIsEmptyAndAutovalidateM()
    {
        using var tester = new FrameworkDartTester();
        FormFieldState<string> formFieldState = null!;

        string? ErrorText(string? value) => (value == null || value.Length == 0) ? "Required" : null;

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new FormField<string>(
                        autovalidateMode: AutovalidateMode.OnUserInteractionIfError,
                        builder: state =>
                        {
                            formFieldState = state;
                            return new Column(
                                mainAxisSize: MainAxisSize.Min,
                                children:
                                [
                                    new Container(),
                                    .. state.ErrorText != null ? (Text[])[new Text(state.ErrorText!)] : [],
                                ]);
                        },
                        validator: ErrorText))))));
        }

        tester.PumpWidget(BuildBuilder());

        Assert.False(formFieldState.HasError);

        Finds.Nothing(Find.Text("Required"));

        Assert.Null(formFieldState.ErrorText);

        formFieldState.Validate();
        tester.Pump();

        Assert.True(formFieldState.HasError);

        Finds.OneWidget(Find.Text("Required"));
    }

    [Fact(DisplayName = "auto-validate before value changes if autovalidateMode was set to always")]
    public void AutoValidateBeforeValueChangesIfAutovalidateModeWasSetToAlways()
    {
        using var tester = new FrameworkDartTester();
        FormFieldState<string> formFieldState = null!;

        string? ErrorText(string? value) => $"{value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new FormField<string>(
                        initialValue: "foo",
                        autovalidateMode: AutovalidateMode.Always,
                        builder: state =>
                        {
                            formFieldState = state;
                            return new Container();
                        },
                        validator: ErrorText))))));
        }

        tester.PumpWidget(BuildBuilder());
        Assert.True(formFieldState.HasError);
    }

    [Fact(DisplayName =
        "Form auto-validates form fields only after one of them changes if autovalidateMode is onUserInteraction")]
    public void FormAutoValidatesFormFieldsOnlyAfterOneOfThemChangesIfAutovalidateModeIsOnUserIn()
    {
        using var tester = new FrameworkDartTester();
        const string initialValue = "foo";
        string? ErrorText(string? value) => $"error/{value}";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    autovalidateMode: AutovalidateMode.OnUserInteraction,
                    child: new Column(
                        children:
                        [
                            new TextFormField(initialValue: initialValue, validator: ErrorText),
                            new TextFormField(initialValue: initialValue, validator: ErrorText),
                            new TextFormField(initialValue: initialValue, validator: ErrorText),
                        ]))))));
        }

        // Makes sure the Form widget won't auto-validate the form fields
        // after rebuilds if there is not user interaction.
        tester.PumpWidget(BuildBuilder());
        tester.PumpWidget(BuildBuilder());

        // We expect no validation error text being shown.
        Finds.Nothing(Find.Text(ErrorText(initialValue)!));

        // Set a empty string into the first form field to
        // trigger the fields validators.
        tester.EnterText(Find.ByType<TextFormField>().First, "");
        tester.Pump();

        // Now we expect the errors to be shown for the first Text Field and
        // for the next two form fields that have their contents unchanged.
        Finds.OneWidget(Find.Text(ErrorText("")!));
        Finds.NWidgets(Find.Text(ErrorText(initialValue)!), 2);
    }

    [Fact(DisplayName =
        "Form auto-validates form fields even before any have changed if autovalidateMode is set to always")]
    public void FormAutoValidatesFormFieldsEvenBeforeAnyHaveChangedIfAutovalidateModeIsSetToAlwa()
    {
        using var tester = new FrameworkDartTester();
        string? ErrorText(string? value) => $"error/{value}";

        Widget BuildBuilder()
        {
            return new MaterialApp(home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    autovalidateMode: AutovalidateMode.Always,
                    child: new TextFormField(validator: ErrorText))))));
        }

        // The issue only happens on the second build so we
        // need to rebuild the tree twice.
        tester.PumpWidget(BuildBuilder());
        tester.PumpWidget(BuildBuilder());

        // We expect validation error text being shown.
        Finds.OneWidget(Find.Text(ErrorText("")!));
    }

    [Fact(DisplayName =
        "Form.reset() resets form fields, and auto validation will only happen on the next user interaction "
        + "if autovalidateMode is onUserInteraction")]
    public void FormResetResetsFormFieldsAndAutoValidationWillOnlyHappenOnTheNextUserInteraction()
    {
        using var tester = new FrameworkDartTester();
        var formState = new LabeledGlobalKey<FormState>(null);
        string? ErrorText(string? value) => $"{value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(
                theme: new ThemeData(),
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Form(
                            key: formState,
                            autovalidateMode: AutovalidateMode.OnUserInteraction,
                            child: new Plumix.Material.Material(child: new TextFormField(
                                initialValue: "foo",
                                validator: ErrorText)))))));
        }

        tester.PumpWidget(BuildBuilder());

        // No error text is visible yet.
        Finds.Nothing(Find.Text(ErrorText("foo")!));

        tester.EnterText(Find.ByType<TextFormField>(), "bar");
        tester.PumpAndSettle();
        tester.Pump();
        Finds.OneWidget(Find.Text(ErrorText("bar")!));

        // Resetting the form state should remove the error text.
        formState.CurrentState!.Reset();
        tester.Pump();
        Finds.Nothing(Find.Text(ErrorText("bar")!));
    }

    [Fact(DisplayName =
        "Form with AutovalidateMode.onUserInteractionIfError only revalidates when user interacts after an "
        + "error exists")]
    public void FormWithAutovalidateModeOnUserInteractionIfErrorOnlyRevalidatesWhenUserInteracts()
    {
        using var tester = new FrameworkDartTester();
        var formState = new LabeledGlobalKey<FormState>(null);
        string? ErrorText(string? value) => (value == null || value.Length == 0) ? "Required" : null;

        Widget BuildBuilder()
        {
            return new MaterialApp(
                theme: new ThemeData(),
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Form(
                            key: formState,
                            autovalidateMode: AutovalidateMode.OnUserInteractionIfError,
                            child: new Plumix.Material.Material(child: new TextFormField(
                                initialValue: "foo",
                                validator: ErrorText)))))));
        }

        tester.PumpWidget(BuildBuilder());

        // No error text is visible yet. (Initial valid state).
        Finds.Nothing(Find.Text("Required"));

        // User types valid input 'bar' → autovalidate is disabled → still no error.
        tester.EnterText(Find.ByType<TextFormField>(), "bar");
        tester.Pump();
        Finds.Nothing(Find.Text("Required"));

        // Clear the input (invalid).
        tester.EnterText(Find.ByType<TextFormField>(), "");
        tester.Pump();

        // Manually submit form to show the initial error (AutovalidateMode is now active).
        formState.CurrentState!.Validate();
        Finds.Nothing(Find.Text("Required"));
        tester.Pump();

        // Verify error is shown.
        Finds.OneWidget(Find.Text("Required"));

        // Now user interacts again with valid text ('baz') → validation auto-runs and clears the error.
        tester.EnterText(Find.ByType<TextFormField>(), "baz");
        tester.Pump();
        Finds.Nothing(Find.Text("Required"));

        // Check the behavior of a manual validate when the text is already valid.
        // This should *confirm* the error is cleared, not re-introduce it.
        formState.CurrentState!.Validate();
        tester.Pump();
        Finds.Nothing(Find.Text("Required"));

        // Resetting should clear form (already cleared, but a safety check).
        tester.EnterText(Find.ByType<TextFormField>(), "");
        formState.CurrentState!.Reset();
        tester.Pump();
        Finds.Nothing(Find.Text("Required"));
    }

    [Fact(DisplayName = "Validate form should return correct validation if the value is composing")]
    public void ValidateFormShouldReturnCorrectValidationIfTheValueIsComposing()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? fieldValue = null;

        Widget widget = new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    key: formKey,
                    child: new TextFormField(
                        maxLength: 5,
                        maxLengthEnforcement: MaxLengthEnforcement.TruncateAfterCompositionEnds,
                        onSaved: value => fieldValue = value,
                        validator: value => (value != null && value.Length > 5) ? "Exceeded" : null)))))));

        tester.PumpWidget(widget);

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableText.UpdateEditingValue(new TextEditingValue(
            text: "123456",
            composing: new TextRange(Start: 2, End: 5)));
        Assert.Equal(new TextRange(Start: 2, End: 5), editableText.CurrentTextEditingValue.Composing);

        formKey.CurrentState!.Save();
        Assert.Equal("123456", fieldValue);
        Assert.False(formKey.CurrentState!.Validate());
    }

    [Fact(DisplayName = "hasInteractedByUser returns false when the input has not changed")]
    public void HasInteractedByUserReturnsFalseWhenTheInputHasNotChanged()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        Widget widget = new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new TextFormField(key: fieldKey))))));

        tester.PumpWidget(widget);

        Assert.False(fieldKey.CurrentState!.HasInteractedByUser);
    }

    [Fact(DisplayName = "hasInteractedByUser returns true after the input has changed")]
    public void HasInteractedByUserReturnsTrueAfterTheInputHasChanged()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        Widget widget = new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new TextFormField(key: fieldKey))))));

        tester.PumpWidget(widget);

        // initially, the field has not been interacted with
        Assert.False(fieldKey.CurrentState!.HasInteractedByUser);

        // after entering text, the field has been interacted with
        tester.EnterText(Find.ByType<TextFormField>(), "foo");
        Assert.True(fieldKey.CurrentState!.HasInteractedByUser);
    }

    [Fact(DisplayName = "hasInteractedByUser returns false after the field is reset")]
    public void HasInteractedByUserReturnsFalseAfterTheFieldIsReset()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);

        Widget widget = new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new TextFormField(key: fieldKey))))));

        tester.PumpWidget(widget);

        // initially, the field has not been interacted with
        Assert.False(fieldKey.CurrentState!.HasInteractedByUser);

        // after entering text, the field has been interacted with
        tester.EnterText(Find.ByType<TextFormField>(), "foo");
        Assert.True(fieldKey.CurrentState!.HasInteractedByUser);

        // after resetting the field, it has not been interacted with again
        fieldKey.CurrentState!.Reset();
        Assert.False(fieldKey.CurrentState!.HasInteractedByUser);
    }

    [Fact(DisplayName = "forceErrorText forces an error state when first init")]
    public void ForceErrorTextForcesAnErrorStateWhenFirstInit()
    {
        using var tester = new FrameworkDartTester();
        const string forceErrorText = "Forcing error.";

        Widget BuildBuilder(AutovalidateMode autovalidateMode)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        autovalidateMode: autovalidateMode,
                        child: new TextFormField(forceErrorText: forceErrorText)))))));
        }

        tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled));
        Finds.OneWidget(Find.Text(forceErrorText));
    }

    [Fact(DisplayName =
        "Validate returns false when forceErrorText is non-null even when validator returns a null value")]
    public void ValidateReturnsFalseWhenForceErrorTextIsNonNullEvenWhenValidatorReturnsANullValu()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        const string forceErrorText = "Forcing error";

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    key: formKey,
                    child: new TextFormField(forceErrorText: forceErrorText, validator: value => null))))))));

        Finds.OneWidget(Find.Text(forceErrorText));
        bool isValid = formKey.CurrentState!.Validate();
        Assert.False(isValid);

        tester.Pump();
        Finds.OneWidget(Find.Text(forceErrorText));
    }

    [Fact(DisplayName = "forceErrorText forces an error state only after setting it to a non-null value")]
    public void ForceErrorTextForcesAnErrorStateOnlyAfterSettingItToANonNullValue()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        const string errorText = "Forcing Error Text";
        Widget BuildBuilder(AutovalidateMode autovalidateMode, string? forceErrorText)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        autovalidateMode: autovalidateMode,
                        child: new TextFormField(forceErrorText: forceErrorText)))))));
        }

        tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled, null));
        bool isValid = formKey.CurrentState!.Validate();
        Assert.True(isValid);
        Finds.Nothing(Find.Text(errorText));
        tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled, errorText));
        Finds.OneWidget(Find.Text(errorText));
    }

    [Fact(DisplayName = "Validator will not be called if forceErrorText is provided")]
    public void ValidatorWillNotBeCalledIfForceErrorTextIsProvided()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        const string forceErrorText = "Forcing error.";
        const string validatorErrorText = "this error should not appear as we override it with forceErrorText";
        bool didCallValidator = false;

        Widget BuildBuilder(AutovalidateMode autovalidateMode)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        autovalidateMode: autovalidateMode,
                        child: new TextFormField(
                            forceErrorText: forceErrorText,
                            validator: value =>
                            {
                                didCallValidator = true;
                                return validatorErrorText;
                            })))))));
        }

        // Start off not autovalidating.
        tester.PumpWidget(BuildBuilder(AutovalidateMode.Disabled));
        Finds.OneWidget(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(validatorErrorText));

        formKey.CurrentState!.Reset();
        tester.Pump();
        Finds.Nothing(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(validatorErrorText));

        // We have to manually validate if we're not autovalidating.
        formKey.CurrentState!.Validate();
        tester.Pump();

        Assert.False(didCallValidator);
        Finds.OneWidget(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(validatorErrorText));

        // Try again with autovalidation. Should validate immediately.
        tester.PumpWidget(BuildBuilder(AutovalidateMode.Always));

        Assert.False(didCallValidator);
        Finds.OneWidget(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(validatorErrorText));
    }

    [Fact(DisplayName = "Validator is nullified and error text behaves accordingly")]
    public void ValidatorIsNullifiedAndErrorTextBehavesAccordingly()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        bool useValidator = false;
        StateSetter setState = null!;

        string? Validator(string? value)
        {
            if (value == null || value.Length == 0)
            {
                return "test_error";
            }
            return null;
        }

        Widget BuildBuilder()
        {
            return new StatefulBuilder(builder: (context, setter) =>
            {
                setState = setter;
                return new MaterialApp(home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Plumix.Material.Material(child: new Form(
                            key: formKey,
                            child: new TextFormField(validator: useValidator ? Validator : null)))))));
            });
        }

        tester.PumpWidget(BuildBuilder());

        // Start with no validator.
        tester.EnterText(Find.ByType<TextFormField>(), "");
        tester.Pump();
        formKey.CurrentState!.Validate();
        tester.Pump();
        Finds.Nothing(Find.Text("test_error"));

        // Now use the validator.
        setState(() => useValidator = true);
        tester.Pump();
        formKey.CurrentState!.Validate();
        tester.Pump();
        Finds.OneWidget(Find.Text("test_error"));

        // Remove the validator again and expect the error to disappear.
        setState(() => useValidator = false);
        tester.Pump();
        formKey.CurrentState!.Validate();
        tester.Pump();
        Finds.Nothing(Find.Text("test_error"));
    }

    [Fact(DisplayName = "AutovalidateMode.onUnfocus")]
    public void AutovalidateModeOnUnfocus()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? ErrorText(string? value) => $"{value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(
                theme: new ThemeData(),
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Form(
                            key: formKey,
                            autovalidateMode: AutovalidateMode.OnUnfocus,
                            child: new Plumix.Material.Material(child: new Column(
                                children:
                                [
                                    new TextFormField(initialValue: "bar", validator: ErrorText),
                                    new TextFormField(initialValue: "bar", validator: ErrorText),
                                ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        // No error text is visible yet.
        Finds.Nothing(Find.Text(ErrorText("foo")!));

        // Enter text in the first TextFormField.
        tester.EnterText(Find.ByType<TextFormField>().First, "foo");
        tester.PumpAndSettle();

        // No error text is visible yet.
        Finds.Nothing(Find.Text(ErrorText("foo")!));

        // Tap on the second TextFormField to trigger validation.
        // This should trigger validation for the first TextFormField as well.
        tester.Tap(Find.ByType<TextFormField>().Last);
        tester.PumpAndSettle();

        // Verify that the error text is displayed for the first TextFormField.
        Finds.OneWidget(Find.Text(ErrorText("foo")!));
        Finds.Nothing(Find.Text(ErrorText("bar")!));

        // Tap on the first TextFormField to trigger validation.
        tester.Tap(Find.ByType<TextFormField>().First);
        tester.PumpAndSettle();

        // Verify that the both error texts are displayed.
        Finds.OneWidget(Find.Text(ErrorText("foo")!));
        Finds.OneWidget(Find.Text(ErrorText("bar")!));
    }

    [Fact(DisplayName = "Validate conflicting AutovalidateModes")]
    public void ValidateConflictingAutovalidateModes()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? ErrorText(string? value) => $"{value}/error";

        Widget BuildBuilder()
        {
            return new MaterialApp(
                theme: new ThemeData(),
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new Form(
                            key: formKey,
                            autovalidateMode: AutovalidateMode.OnUnfocus,
                            child: new Plumix.Material.Material(child: new Column(
                                children:
                                [
                                    new TextFormField(
                                        autovalidateMode: AutovalidateMode.Always,
                                        initialValue: "foo",
                                        validator: ErrorText),
                                    new TextFormField(
                                        autovalidateMode: AutovalidateMode.Disabled,
                                        initialValue: "bar",
                                        validator: ErrorText),
                                ])))))));
        }

        tester.PumpWidget(BuildBuilder());

        // Verify that the error text is displayed for the first TextFormField.
        Finds.OneWidget(Find.Text(ErrorText("foo")!));

        // Enter text in the TextFormField.
        tester.EnterText(Find.ByType<TextFormField>().First, "foo");
        tester.PumpAndSettle();

        // Click in the second TextFormField to trigger validation.
        tester.Tap(Find.ByType<TextFormField>().Last);
        tester.PumpAndSettle();

        // No error text is visible yet for the second TextFormField.
        Finds.Nothing(Find.Text(ErrorText("bar")!));

        // Now click in the first TextFormField to trigger validation for the second TextFormField.
        tester.Tap(Find.ByType<TextFormField>().First);
        tester.PumpAndSettle();

        // Verify that the error text is displayed for the second TextFormField.
        Finds.OneWidget(Find.Text(ErrorText("bar")!));
    }

    [Fact(DisplayName = "FocusNode should move to next field when TextInputAction.next is received")]
    public void FocusNodeShouldMoveToNextFieldWhenTextInputActionNextIsReceived()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        var focusNode1 = new FocusNode();
        tester.AddTearDown(() => focusNode1.Dispose());
        var focusNode2 = new FocusNode();
        tester.AddTearDown(() => focusNode2.Dispose());
        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());

        Widget widget = new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Plumix.Material.Material(child: new Form(
                    key: formKey,
                    child: new Column(
                        children:
                        [
                            new TextFormField(
                                focusNode: focusNode1,
                                controller: controller1,
                                textInputAction: TextInputAction.Next),
                            new TextFormField(focusNode: focusNode2, controller: controller2),
                        ])))))));

        tester.PumpWidget(widget);

        tester.ShowKeyboard(Find.ByType<TextFormField>().First);
        tester.TestTextInput.ReceiveAction(TextInputAction.Next);
        tester.PumpAndSettle();

        Assert.True(focusNode2.HasFocus);
    }

    [Fact(DisplayName = "AutovalidateMode.always should validate on second build")]
    public void AutovalidateModeAlwaysShouldValidateOnSecondBuild()
    {
        using var tester = new FrameworkDartTester();
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Center(child: new Form(
                autovalidateMode: AutovalidateMode.Always,
                child: new Plumix.Material.Material(child: new Column(
                    children:
                    [
                        new TextFormField(initialValue: "foo", validator: ErrorText),
                        new TextFormField(initialValue: "bar", validator: ErrorText),
                    ]))))));

        // The validation happens in a post frame callback, so the error
        // doesn't show up until the second frame.
        Finds.Nothing(Find.Text(ErrorText("foo")));
        Finds.Nothing(Find.Text(ErrorText("bar")));

        tester.Pump();

        // The error shows up on the second frame.
        Finds.OneWidget(Find.Text(ErrorText("foo")));
        Finds.OneWidget(Find.Text(ErrorText("bar")));
    }

    [Fact(DisplayName = "AutovalidateMode.onUnfocus should validate all fields manually with FormState")]
    public void AutovalidateModeOnUnfocusShouldValidateAllFieldsManuallyWithFormState()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        var fieldKey = new ValueKey<string>("form field");
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Form(
            key: formKey,
            autovalidateMode: AutovalidateMode.OnUnfocus,
            child: new Plumix.Material.Material(child: new Column(
                children:
                [
                    new TextFormField(key: fieldKey, initialValue: "foo", validator: ErrorText),
                    new TextFormField(initialValue: "bar", validator: ErrorText),
                ]))))));

        // Focus on the first field.
        tester.Tap(Find.ByKey(fieldKey));
        tester.Pump();

        // Check no error messages are displayed initially.
        Finds.Nothing(Find.Text("foo/error"));
        Finds.Nothing(Find.Text("bar/error"));

        // Validate all fields manually using FormState.
        Assert.False(formKey.CurrentState!.Validate());
        tester.Pump();

        // Check error messages are displayed.
        Finds.OneWidget(Find.Text("foo/error"));
        Finds.OneWidget(Find.Text("bar/error"));
    }

    [Fact(DisplayName = "FormField adds validation result to the semantics of the child")]
    public void FormFieldAddsValidationResultToTheSemanticsOfTheChild()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);

        string? errorText = null;

        void PumpWidget()
        {
            formKey.CurrentState?.Reset();
            tester.PumpWidget(new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new Plumix.Material.Material(child: new Form(
                        key: formKey,
                        autovalidateMode: AutovalidateMode.Always,
                        child: new TextFormField(validator: value => errorText))))))));

            tester.EnterText(Find.ByType<TextFormField>(), "Hello");
            tester.Pump();
        }

        // Test valid case
        PumpWidget();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<TextFormField>().Last),
            SemanticsMatchers.ContainsSemantics(
                isTextField: true,
                isFocusable: true,
                validationResult: SemanticsValidationResult.Valid));

        // Test invalid case
        errorText = "Error";
        PumpWidget();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<TextFormField>().Last),
            SemanticsMatchers.ContainsSemantics(
                isTextField: true,
                isFocusable: true,
                validationResult: SemanticsValidationResult.Invalid));
    }

    [Fact(DisplayName = "Form does not crash at zero area")]
    public void FormDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new Form(child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Form>()));
    }

    [Fact(DisplayName = "FormField does not crash at zero area")]
    public void FormFieldDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new FormField<string>(builder: @field => new Text(
                "X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType(typeof(FormField<string>))));
    }

    [Fact(DisplayName = "clearError() clears error but keeps value")]
    public void ClearErrorClearsErrorButKeepsValue()
    {
        using var tester = new FrameworkDartTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(child: new TextFormField(
            key: fieldKey,
            initialValue: "foo",
            validator: ErrorText)))));

        fieldKey.CurrentState?.Validate();
        tester.Pump();
        Finds.OneWidget(Find.Text(ErrorText("foo")));

        fieldKey.CurrentState?.ClearError();
        tester.Pump();

        Finds.Nothing(Find.Text(ErrorText("foo")));

        // Value is preserved.
        Finds.OneWidget(Find.Text("foo"));
    }

    [Fact(DisplayName = "clearError() clears all field errors")]
    public void ClearErrorClearsAllFieldErrors()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new Column(
                children:
                [
                    new TextFormField(initialValue: "foo", validator: ErrorText),
                    new TextFormField(initialValue: "bar", validator: ErrorText),
                ])))));

        formKey.CurrentState?.Validate();
        tester.Pump();

        Finds.OneWidget(Find.Text(ErrorText("foo")));
        Finds.OneWidget(Find.Text(ErrorText("bar")));

        formKey.CurrentState?.ClearError();
        tester.Pump();

        Finds.Nothing(Find.Text(ErrorText("foo")));
        Finds.Nothing(Find.Text(ErrorText("bar")));

        // Values are preserved.
        Finds.OneWidget(Find.Text("foo"));
        Finds.OneWidget(Find.Text("bar"));
    }

    [Fact(DisplayName = "exposes all registered FormFieldStates with their values")]
    public void ExposesAllRegisteredFormFieldStatesWithTheirValues()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new Column(
                children: [new TextFormField(initialValue: "A"), new TextFormField(initialValue: "B")])))));

        FormState formState = formKey.CurrentState!;

        Assert.Equal(2, formState.Fields.Count());
        Assert.Equal((string[])["A", "B"], formState.Fields.Select(@field => @field.Value));
    }

    [Fact(DisplayName = "reports all fields as invalid after validation errors")]
    public void ReportsAllFieldsAsInvalidAfterValidationErrors()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new Column(
                children:
                [
                    new TextFormField(initialValue: "foo", validator: ErrorText),
                    new TextFormField(initialValue: "bar", validator: ErrorText),
                ])))));

        formKey.CurrentState?.Validate();
        tester.Pump();

        Finds.OneWidget(Find.Text(ErrorText("foo")));
        Finds.OneWidget(Find.Text(ErrorText("bar")));

        List<FormFieldState> fields = formKey.CurrentState!.Fields.ToList();

        // Expect all fields to be invalid.
        Assert.True(fields.All(@field => !@field.IsValid));
    }

    [Fact(DisplayName = "isValid evaluates validity without updating error UI")]
    public void IsValidEvaluatesValidityWithoutUpdatingErrorUI()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string ErrorText(string? value) => $"{value}/error";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new TextFormField(initialValue: "foo", validator: ErrorText)))));

        FormFieldState @field = formKey.CurrentState!.Fields.Single();

        Assert.False(@field.IsValid);

        // No error UI should be shown.
        Finds.Nothing(Find.Text(ErrorText("foo")));
        Assert.False(@field.HasError);
    }

    [Fact(DisplayName = "allows collecting and updating values from all field types")]
    public void AllowsCollectingAndUpdatingValuesFromAllFieldTypes()
    {
        using var tester = new FrameworkDartTester();
        var formKey = new LabeledGlobalKey<FormState>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new Column(
                children:
                [
                    new TextFormField(key: new ValueKey<string>("name"), initialValue: "Name"),
                    new TextFormField(key: new ValueKey<string>("email"), initialValue: "Email"),
                    new FormField<int>(
                        key: new ValueKey<string>("age"),
                        initialValue: 18,
                        builder: @field => SizedBox.Shrink()),
                    new DropdownButtonFormField<string>(
                        key: new ValueKey<string>("animal"),
                        initialValue: "cat",
                        items:
                        [
                            new DropdownMenuItem<string>(value: "dog", child: SizedBox.Shrink()),
                            new DropdownMenuItem<string>(value: "cat", child: SizedBox.Shrink()),
                            new DropdownMenuItem<string>(value: "bird", child: SizedBox.Shrink()),
                        ],
                        onChanged: _ => { }),
                ])))));

        Dictionary<string, object?> CollectData()
        {
            return
            formKey.CurrentState!.Fields.Where(field => field.Widget.Key is ValueKey<string>).ToDictionary(
                field => ((ValueKey<string>)field.Widget.Key!).Value,
                field => field.Value);
        }

        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["name"] = "Name",
                ["email"] = "Email",
                ["age"] = 18,
                ["animal"] = "cat",
            },
            CollectData());

        FormFieldState<T> BuildField<T>(string key) =>
            formKey.CurrentState!.Fields.OfType<FormFieldState<T>>().Single(f => f.Widget.Key == new ValueKey<string>(
            key));

        BuildField<string>("name").DidChange("New Name");
        BuildField<string>("email").DidChange("new@email.com");
        BuildField<int>("age").DidChange(30);
        BuildField<string>("animal").DidChange("dog");

        tester.Pump();

        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["name"] = "New Name",
                ["email"] = "new@email.com",
                ["age"] = 30,
                ["animal"] = "dog",
            },
            CollectData());
    }

    private sealed class PlatformAnnounceScenario
    {
        public bool SupportsAnnounce { get; }

        public string TestName { get; }

        public PlatformAnnounceScenario(bool supportsAnnounce, string testName)
        {
            SupportsAnnounce = supportsAnnounce;
            TestName = testName;
        }
    }
}
