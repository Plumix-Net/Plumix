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

// Dart parity source: material_ui/test/drawer_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DrawerButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DrawerButton control test")]
    public void DrawerButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DrawerButton(), drawer: new Drawer())));

        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<Drawer>());

        tester.Tap(Find.ByType<DrawerButton>());

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Drawer>());
    }

    [Fact(DisplayName = "DrawerButton onPressed overrides default end drawer open behaviour")]
    public void DrawerButtonOnPressedOverridesDefaultEndDrawerOpenBehaviour()
    {
        using FrameworkDartTester tester = CreateTester();
        bool customCallbackWasCalled = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Center(child: new DrawerButton(onPressed: () => customCallbackWasCalled = true)),
            drawer: new Drawer())));

        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<Drawer>()); // Start off with a closed drawer
        Assert.False(customCallbackWasCalled); // customCallbackWasCalled should still be false.
        tester.Tap(Find.ByType<DrawerButton>());

        tester.PumpAndSettle();

        // Drawer is still closed
        Finds.Nothing(Find.ByType<Drawer>());
        // The custom callback is called, setting customCallbackWasCalled to true.
        Assert.True(customCallbackWasCalled);
    }

    [Fact(DisplayName = "DrawerButton icon")]
    public void DrawerButtonIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        Key androidKey = new UniqueKey();
        Key iOSKey = new UniqueKey();
        Key linuxKey = new UniqueKey();
        Key macOSKey = new UniqueKey();
        Key windowsKey = new UniqueKey();

        tester.PumpWidget(new MaterialApp(home: new Column(children: [
            new Theme(
                data: new ThemeData(platform: TargetPlatform.Android),
                child: new DrawerButtonIcon(key: androidKey)),
            new Theme(data: new ThemeData(platform: TargetPlatform.IOS), child: new DrawerButtonIcon(key: iOSKey)),
            new Theme(
                data: new ThemeData(platform: TargetPlatform.Linux),
                child: new DrawerButtonIcon(key: linuxKey)),
            new Theme(
                data: new ThemeData(platform: TargetPlatform.MacOS),
                child: new DrawerButtonIcon(key: macOSKey)),
            new Theme(
                data: new ThemeData(platform: TargetPlatform.Windows),
                child: new DrawerButtonIcon(key: windowsKey))
        ])));

        Icon androidIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByKey(androidKey),
            matching: Find.ByType<Icon>()));
        Icon iOSIcon = tester.Widget<Icon>(Find.Descendant(of: Find.ByKey(iOSKey), matching: Find.ByType<Icon>()));
        Icon linuxIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByKey(linuxKey),
            matching: Find.ByType<Icon>()));
        Icon macOSIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByKey(macOSKey),
            matching: Find.ByType<Icon>()));
        Icon windowsIcon = tester.Widget<Icon>(Find.Descendant(
            of: Find.ByKey(windowsKey),
            matching: Find.ByType<Icon>()));

        // All icons for drawer are the same
        Assert.True(Equals(iOSIcon.IconData, androidIcon.IconData));
        Assert.True(Equals(linuxIcon.IconData, androidIcon.IconData));
        Assert.True(Equals(macOSIcon.IconData, androidIcon.IconData));
        Assert.True(Equals(windowsIcon.IconData, androidIcon.IconData));
    }

    [Fact(DisplayName = "DrawerButton color")]
    public void DrawerButtonColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new DrawerButton(color: MaterialColors.Red))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "DrawerButton color with ButtonStyle")]
    public void DrawerButtonColorWithButtonStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new DrawerButton(
                        style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<DrawerButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName =
        "DrawerButton and EndDrawerButton update semantics when built while open or when drawer presence changes")]
    public void DrawerButtonAndEndDrawerButtonUpdateSemanticsWhenBuiltWhileOpenOrWhenDrawerPresenceChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        Widget BuildScaffold(bool showAppBar, bool hasDrawer, bool hasEndDrawer)
        {
            return new MaterialApp(home: new Scaffold(
                key: scaffoldKey,
                appBar: showAppBar ? new AppBar() : null,
                body: new Column(children: [new DrawerButton(), new EndDrawerButton()]),
                drawer: hasDrawer ? new Drawer() : null,
                endDrawer: hasEndDrawer ? new Drawer() : null));
        }

        // Start without drawers: neither body button exposes expanded state.
        tester.PumpWidget(BuildScaffold(showAppBar: false, hasDrawer: false, hasEndDrawer: false));
        tester.PumpAndSettle();
        Assert.False(
            tester.Semantics.Find(Find.ByType<DrawerButton>()).GetSemanticsData().Flags.HasFlag(
                SemanticsFlags.HasExpandedState));
        Assert.False(
            tester.Semantics.Find(Find.ByType<EndDrawerButton>()).GetSemanticsData().Flags.HasFlag(
                SemanticsFlags.HasExpandedState));

        // Dynamically add drawers: const body buttons rebuild to report collapsed (Tristate.isFalse).
        tester.PumpWidget(BuildScaffold(showAppBar: false, hasDrawer: true, hasEndDrawer: true));
        tester.PumpAndSettle();
        Assert.Equal(
            SemanticsFlags.HasExpandedState,
            tester.Semantics.Find(Find.ByType<DrawerButton>()).GetSemanticsData().Flags
                & (SemanticsFlags.HasExpandedState | SemanticsFlags.IsExpanded));
        Assert.Equal(
            SemanticsFlags.HasExpandedState,
            tester.Semantics.Find(Find.ByType<EndDrawerButton>()).GetSemanticsData().Flags
                & (SemanticsFlags.HasExpandedState | SemanticsFlags.IsExpanded));

        // Open drawer, mount AppBar while open (so AppBar's DrawerButton builds with isDrawerOpen ==
        // true),
        // then close drawer and verify AppBar's DrawerButton transitions to collapsed.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        tester.PumpWidget(BuildScaffold(showAppBar: true, hasDrawer: true, hasEndDrawer: true));
        tester.PumpAndSettle();

        scaffoldKey.CurrentState!.CloseDrawer();
        tester.PumpAndSettle();

        Finder appBarDrawerButton = Find.Descendant(of: Find.ByType<AppBar>(), matching: Find.ByType<DrawerButton>());
        Assert.Equal(
            SemanticsFlags.HasExpandedState,
            tester.Semantics.Find(appBarDrawerButton).GetSemanticsData().Flags
                & (SemanticsFlags.HasExpandedState | SemanticsFlags.IsExpanded));
    }

    [Fact(DisplayName = "EndDrawerButton control test")]
    public void EndDrawerButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new EndDrawerButton(), endDrawer: new Drawer())));

        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<Drawer>());

        tester.Tap(Find.ByType<EndDrawerButton>());

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Drawer>());
    }

    [Fact(DisplayName = "EndDrawerButton color")]
    public void EndDrawerButtonColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new EndDrawerButton(color: MaterialColors.Red))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "EndDrawerButton color with ButtonStyle")]
    public void EndDrawerButtonColorWithButtonStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new EndDrawerButton(
                        style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<EndDrawerButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "EndDrawerButton onPressed overrides default end drawer open behaviour")]
    public void EndDrawerButtonOnPressedOverridesDefaultEndDrawerOpenBehaviour()
    {
        using FrameworkDartTester tester = CreateTester();
        bool customCallbackWasCalled = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Center(child: new EndDrawerButton(onPressed: () => customCallbackWasCalled = true)),
            endDrawer: new Drawer())));

        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<Drawer>()); // Start off with a closed drawer
        Assert.False(customCallbackWasCalled); // customCallbackWasCalled should still be false.
        tester.Tap(Find.ByType<EndDrawerButton>());

        tester.PumpAndSettle();

        // Drawer is still closed
        Finds.Nothing(Find.ByType<Drawer>());
        // The custom callback is called, setting customCallbackWasCalled to true.
        Assert.True(customCallbackWasCalled);
    }

    [DebugOnlyFact(DisplayName = "DrawerButton has expected default mouse cursor on hover")]
    public void DrawerButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DrawerButton())));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        gesture.MoveTo(tester.GetCenter(Find.ByType<DrawerButton>()));
        tester.PumpAndSettle();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "EndDrawerButton has expected default mouse cursor on hover")]
    public void EndDrawerButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new EndDrawerButton())));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        gesture.MoveTo(tester.GetCenter(Find.ByType<EndDrawerButton>()));
        tester.PumpAndSettle();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "DrawerButton has expected mouse cursor when explicitly configured")]
    public void DrawerButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new DrawerButton(
                        style: new ButtonStyle(
                            MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<DrawerButton>()));

        Assert.Equal(SystemMouseCursors.Cell, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "EndDrawerButton has expected mouse cursor when explicitly configured")]
    public void EndDrawerButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new EndDrawerButton(
                        style: new ButtonStyle(
                            MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<EndDrawerButton>()));

        Assert.Equal(SystemMouseCursors.Cell, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "DrawerButton does not crash at zero area")]
    public void DrawerButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: new DrawerButton())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DrawerButton>()));
    }
}
