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
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_form_field_restoration_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TextFormFieldRestorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TextFormField restorationId is passed to inner TextField")]
    public void TextFormFieldRestorationIdIsPassedToInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        var formState = new LabeledGlobalKey<FormFieldState<string>>(null);
        string restorationId = "text_form_field";

        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "app",
            home: new Material.Material(child: new TextFormField(
                key: formState,
                autovalidateMode: AutovalidateMode.OnUserInteraction,
                restorationId: restorationId,
                initialValue: "foo"))));

        Finds.OneWidget(Find.ByType<TextField>());

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.Equal(restorationId, textField.RestorationId);
    }

    [Fact(DisplayName = "TextFormField value is restorable")]
    public void TextFormFieldValueIsRestorable()
    {
        using FrameworkDartTester tester = CreateTester();
        var formState = new LabeledGlobalKey<FormFieldState<string>>(null);

        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "app",
            home: new Material.Material(child: new TextFormField(
                key: formState,
                autovalidateMode: AutovalidateMode.OnUserInteraction,
                restorationId: "text_form_field",
                initialValue: "foo"))));

        Finds.OneWidget(Find.Text("foo"));
        Finds.Nothing(Find.Text("bar"));

        tester.EnterText(Find.ByKey(formState), "bar");
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("foo"));
        Finds.OneWidget(Find.Text("bar"));

        TestRestorationData data = tester.GetRestorationData();
        tester.RestartAndRestore();

        Finds.Nothing(Find.Text("foo"));
        Finds.OneWidget(Find.Text("bar"));

        formState.CurrentState!.Reset();

        Finds.OneWidget(Find.Text("foo"));
        Finds.Nothing(Find.Text("bar"));

        tester.RestoreFrom(data);

        Finds.Nothing(Find.Text("foo"));
        Finds.OneWidget(Find.Text("bar"));
    }

    [Fact(DisplayName = "State restoration (No Form ancestor) - onUserInteraction error text validation")]
    public void StateRestorationNoFormAncestorOnUserInteractionErrorTextValidation()
    {
        using FrameworkDartTester tester = CreateTester();
        string? ErrorText(string? value) => $"{value}/error";
        GlobalKey<FormFieldState<string>> formState = null!;

        Widget Builder()
        {
            return new MaterialApp(
                restorationScopeId: "app",
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new StatefulBuilder(builder: (_, _) =>
                        {
                            formState = new LabeledGlobalKey<FormFieldState<string>>(null);
                            return new Material.Material(child: new TextFormField(
                                key: formState,
                                autovalidateMode: AutovalidateMode.OnUserInteraction,
                                restorationId: "text_form_field",
                                initialValue: "foo",
                                validator: ErrorText));
                        })))));
        }

        tester.PumpWidget(Builder());

        // No error text is visible yet.
        Finds.Nothing(Find.Text(ErrorText("foo")!));

        tester.EnterText(Find.ByType<TextFormField>(), "bar");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(ErrorText("bar")!));

        TestRestorationData data = tester.GetRestorationData();
        tester.RestartAndRestore();
        // Error text should be present after restart and restore.
        Finds.OneWidget(Find.Text(ErrorText("bar")!));

        // Resetting the form state should remove the error text.
        formState.CurrentState!.Reset();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(ErrorText("bar")!));
        tester.RestartAndRestore();
        // Error text should still be removed after restart and restore.
        Finds.Nothing(Find.Text(ErrorText("bar")!));

        tester.RestoreFrom(data);
        Finds.OneWidget(Find.Text(ErrorText("bar")!));
    }

    [Fact(DisplayName =
        "State Restoration (No Form ancestor) - validator sets the error text only when validate is called")]
    public void StateRestorationNoFormAncestorValidatorSetsTheErrorTextOnlyWhenValidateIsCalled()
    {
        using FrameworkDartTester tester = CreateTester();
        string? ErrorText(string? value) => $"{value}/error";
        GlobalKey<FormFieldState<string>> formState = null!;

        Widget Builder(AutovalidateMode mode)
        {
            return new MaterialApp(
                restorationScopeId: "app",
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new StatefulBuilder(builder: (_, _) =>
                        {
                            formState = new LabeledGlobalKey<FormFieldState<string>>(null);
                            return new Material.Material(child: new TextFormField(
                                key: formState,
                                restorationId: "form_field",
                                autovalidateMode: mode,
                                initialValue: "foo",
                                validator: ErrorText));
                        })))));
        }

        // Start off not autovalidating.
        tester.PumpWidget(Builder(AutovalidateMode.Disabled));

        void CheckErrorText(string testValue)
        {
            formState.CurrentState!.Reset();
            tester.PumpWidget(Builder(AutovalidateMode.Disabled));
            tester.EnterText(Find.ByType<TextFormField>(), testValue);
            tester.Pump();

            // We have to manually validate if we're not autovalidating.
            Finds.Nothing(Find.Text(ErrorText(testValue)!));
            formState.CurrentState!.Validate();
            tester.Pump();
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
            TestRestorationData data = tester.GetRestorationData();
            tester.RestartAndRestore();
            // Error text should be present after restart and restore.
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));

            formState.CurrentState!.Reset();
            tester.PumpAndSettle();
            Finds.Nothing(Find.Text(ErrorText(testValue)!));

            tester.RestoreFrom(data);
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));

            // Try again with autovalidation. Should validate immediately.
            formState.CurrentState!.Reset();
            tester.PumpWidget(Builder(AutovalidateMode.Always));
            tester.EnterText(Find.ByType<TextFormField>(), testValue);
            tester.Pump();

            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
            tester.RestartAndRestore();
            // Error text should be present after restart and restore.
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
        }

        CheckErrorText("Test");
        CheckErrorText("");
    }
}
