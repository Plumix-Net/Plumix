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

// Dart parity source: cupertino_ui/test/text_field_restoration_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFieldRestorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CupertinoTextField restoration")]
    public void CupertinoTextFieldRestoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(restorationScopeId: "app", home: new TestWidget()));

        RestoreAndVerify(tester);
    }

    [Fact(DisplayName = "CupertinoTextField restoration with external controller")]
    public void CupertinoTextFieldRestorationWithExternalController()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(restorationScopeId: "app", home: new TestWidget(useExternal: true)));

        RestoreAndVerify(tester);
    }

    private static readonly string Text = "Hello World! How are you? Life is good!";

    private static readonly string AlternativeText = "Everything is awesome!!";

    private static void RestoreAndVerify(FrameworkDartTester tester)
    {
        Finds.Nothing(Find.Text(Text));
        Assert.Equal(0.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.EnterText(Find.ByType<CupertinoTextField>(), Text);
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

        tester.EnterText(Find.ByType<CupertinoTextField>(), AlternativeText);
        SkipPastScrollingAnimation(tester);
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0, 80));
        SkipPastScrollingAnimation(tester);

        Finds.Nothing(Find.Text(Text));
        Assert.NotEqual(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);

        tester.RestoreFrom(data);

        Finds.OneWidget(Find.Text(Text));
        Assert.Equal(60.0, tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels);
    }

    private sealed class TestWidget : StatefulWidget
    {
        public TestWidget(Key? key = null, bool useExternal = false) : base(key: key)
        {
            UseExternal = useExternal;
        }

        public bool UseExternal { get; }

        public override TestWidgetState CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : RestorationState<TestWidget>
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
                child: new CupertinoTextField(
                    restorationId: "text",
                    maxLines: 3,
                    controller: Widget.UseExternal ? Controller.Value : null)));
        }
    }

    private static void SkipPastScrollingAnimation(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(Ms(200));
    }
}
