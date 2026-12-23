using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/drawer_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsDrawerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Drawer navigator back button")]
    public void DrawerNavigatorBackButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        bool buttonPressed = false;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context => new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(child: new ListView(
                children:
                [
                    new Text("drawer"),
                    new TextButton(child: new Text("close"), onPressed: () => Navigator.Pop(context)),
                ])),
            body: new TextButton(child: new Text("button"), onPressed: () => buttonPressed = true)))));

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump();
        // drawer should be starting to animate in
        Finds.OneWidget(Find.Text("drawer"));

        // Tap the close button to pop the drawer route.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Tap(Find.Text("close"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("drawer"));

        // Confirm that a button in the scaffold body is still clickable.
        tester.Tap(Find.Text("button"));
        Assert.True(buttonPressed);
    }

    [Theory(DisplayName = "Dismissible ModalBarrier includes button in semantic tree")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DismissibleModalBarrierIncludesButtonInSemanticTree(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context => new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer()))));

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.Tap);
        semantics.ExpectIncludesNodeWith(label: "Dismiss");

        semantics.Dispose();
    }

    [Theory(DisplayName = "Dismissible ModalBarrier is hidden on Android (back button is used to dismiss)")]
    [InlineData(TargetPlatform.Android)]
    public void DismissibleModalBarrierIsHiddenOnAndroidBackButtonIsUsedToDismiss(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context => new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(),
            body: new Container()))));

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.False(semantics.IncludesNodeWith(actions: SemanticsActions.Tap | SemanticsActions.Focus));
        Assert.False(semantics.IncludesNodeWith(label: "Dismiss"));

        semantics.Dispose();
    }
}
