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

// Dart parity source: cupertino_ui/test/text_form_field_row_restoration_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFormFieldRowRestorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CupertinoTextFormFieldRow restoration")]
    public void CupertinoTextFormFieldRowRestoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(restorationScopeId: "app", home: new RestorableTestWidget()));

        RestoreAndVerify(tester);
    }

    [Fact(DisplayName = "CupertinoTextFormFieldRow restoration with external controller")]
    public void CupertinoTextFormFieldRowRestorationWithExternalController()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "root",
            home: new RestorableTestWidget(useExternalController: true)));

        RestoreAndVerify(tester);
    }

    [Fact(DisplayName = "State restoration (No Form ancestor) - onUserInteraction error text validation")]
    public void StateRestorationNoFormAncestorOnUserInteractionErrorTextValidation()
    {
        using FrameworkDartTester tester = CreateTester();
        string? ErrorText(string? value) => $"{value}/error";
        GlobalKey<FormFieldState<string>> formState = null!;

        Widget Builder()
        {
            return new CupertinoApp(
                restorationScopeId: "app",
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new StatefulBuilder(builder: (_, _) =>
                        {
                            formState = new LabeledGlobalKey<FormFieldState<string>>(null);
                            return new CupertinoTextFormFieldRow(
                                key: formState,
                                autovalidateMode: AutovalidateMode.OnUserInteraction,
                                restorationId: "text_form_field",
                                initialValue: "foo",
                                validator: ErrorText);
                        })))));
        }

        tester.PumpWidget(Builder());

        // No error text is visible yet.
        Finds.Nothing(Find.Text(ErrorText("foo")!));

        tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), "bar");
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
            return new CupertinoApp(
                restorationScopeId: "app",
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(child: new StatefulBuilder(builder: (_, _) =>
                        {
                            formState = new LabeledGlobalKey<FormFieldState<string>>(null);
                            return new CupertinoTextFormFieldRow(
                                key: formState,
                                restorationId: "form_field",
                                autovalidateMode: mode,
                                initialValue: "foo",
                                validator: ErrorText);
                        })))));
        }

        // Start off not autovalidating.
        tester.PumpWidget(Builder(AutovalidateMode.Disabled));

        void CheckErrorText(string testValue)
        {
            formState.CurrentState!.Reset();
            tester.PumpWidget(Builder(AutovalidateMode.Disabled));
            tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), testValue);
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
            tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), testValue);
            tester.Pump();

            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
            tester.RestartAndRestore();
            // Error text should be present after restart and restore.
            Finds.OneWidget(Find.Text(ErrorText(testValue)!));
        }

        CheckErrorText("Test");
        CheckErrorText("");
    }

    private static readonly string Text = "Hello World! How are you? Life is good!";

    private static readonly string AlternativeText = "Everything is awesome!!";

    private static void RestoreAndVerify(FrameworkDartTester tester)
    {
        Finds.Nothing(Find.Text(Text));
        Assert.Equal(0.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), Text);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(0.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0, -80.0));
        SkipPastScrollingAnimation(tester);

        Finds.OneWidget(Find.Text(Text));
        Assert.Equal(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.RestartAndRestore();

        Finds.OneWidget(Find.Text(Text));
        Assert.Equal(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        TestRestorationData data = tester.GetRestorationData();

        tester.EnterText(Find.ByType<CupertinoTextFormFieldRow>(), AlternativeText);
        SkipPastScrollingAnimation(tester);
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0, 80));
        SkipPastScrollingAnimation(tester);

        Finds.Nothing(Find.Text(Text));
        Assert.NotEqual(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.RestoreFrom(data);

        Finds.OneWidget(Find.Text(Text));
        Assert.Equal(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);
    }

    private sealed class RestorableTestWidget : StatefulWidget
    {
        public RestorableTestWidget(Key? key = null, bool useExternalController = false) : base(key: key)
        {
            UseExternalController = useExternalController;
        }

        public bool UseExternalController { get; }

        public override RestorableTestWidgetState CreateState() => new RestorableTestWidgetState();
    }

    private sealed class RestorableTestWidgetState : RestorationState<RestorableTestWidget>
    {
        public RestorableTextEditingController Controller { get; } = new RestorableTextEditingController();

        protected override string? RestorationId => "widget";

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(Controller, "controller");
        }

        public override void Dispose()
        {
            Controller.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Align(child: new SizedBox(
                width: 50,
                child: new CupertinoTextFormFieldRow(
                    restorationId: "text",
                    maxLines: 3,
                    controller: Widget.UseExternalController ? Controller.Value : null)));
        }
    }

    private static void SkipPastScrollingAnimation(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(Ms(200));
    }
}
