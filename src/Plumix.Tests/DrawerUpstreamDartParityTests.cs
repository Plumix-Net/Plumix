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

// Dart parity source: material_ui/test/drawer_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DrawerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Theory(DisplayName = "Drawer dismiss barrier has label")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DrawerDismissBarrierHasLabel(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer())));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.NotEmpty(semantics.NodesWith(
            label: new DefaultMaterialLocalizations().ModalBarrierDismissLabel,
            actions: SemanticsActions.Tap));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Drawer dismiss barrier has no label")]
    public void DrawerDismissBarrierHasNoLabel()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer())));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Empty(semantics.NodesWith(
            label: new DefaultMaterialLocalizations().ModalBarrierDismissLabel,
            actions: SemanticsActions.Tap | SemanticsActions.Focus));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Scaffold.endDrawer - null restorationId ")]
    public void ScaffoldEndDrawerNullRestorationId()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "app",
            home: new Scaffold(key: scaffoldKey, drawer: new Text("endDrawer"), body: new Container())));
        tester.Pump(); // no effect
        Finds.Nothing(Find.Text("endDrawer"));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("endDrawer"));

        tester.RestartAndRestore();
        // Drawer state should not have been saved.
        Finds.Nothing(Find.Text("endDrawer"));
    }

    [Fact(DisplayName = "Both drawer and endDrawer state restoration test")]
    public void BothDrawerAndEndDrawerStateRestorationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "app",
            home: new Scaffold(
                restorationId: "scaffold",
                key: scaffoldKey,
                drawer: new Text("drawer"),
                endDrawer: new Text("endDrawer"),
                body: new Container())));
        tester.Pump(); // no effect
        Finds.Nothing(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        tester.RestartAndRestore();
        Finds.OneWidget(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        TestRestorationData data = tester.GetRestorationData();
        tester.TapAt(new Offset(750.0, 100.0)); // on the mask
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        tester.RestoreFrom(data);
        Finds.OneWidget(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        tester.TapAt(new Offset(750.0, 100.0)); // on the mask
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        scaffoldKey.CurrentState!.OpenEndDrawer();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("drawer"));
        Finds.OneWidget(Find.Text("endDrawer"));

        tester.RestartAndRestore();
        Finds.Nothing(Find.Text("drawer"));
        Finds.OneWidget(Find.Text("endDrawer"));

        data = tester.GetRestorationData();
        tester.TapAt(new Offset(750.0, 100.0)); // on the mask
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("drawer"));
        Finds.Nothing(Find.Text("endDrawer"));

        tester.RestoreFrom(data);
        Finds.Nothing(Find.Text("drawer"));
        Finds.OneWidget(Find.Text("endDrawer"));
    }

    [Fact(DisplayName = "ScaffoldState close drawer do not crash if drawer is already closed")]
    public void ScaffoldStateCloseDrawerDoNotCrashIfDrawerIsAlreadyClosed()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Text("Drawer"),
            body: new Container())));

        Finds.Nothing(Find.Text("Drawer"));

        scaffoldKey.CurrentState!.CloseDrawer();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Drawer"));
    }

    [Fact(DisplayName = "Disposing drawer does not crash if drawer is open and framework is locked")]
    public void DisposingDrawerDoesNotCrashIfDrawerIsOpenAndFrameworkIsLocked()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/34978
        tester.View.PhysicalSize = new Size(1800.0, 2400.0);

        tester.PumpWidget(new MaterialApp(home: new OrientationBuilder(builder: (_, orientation) =>
        {
            return orientation switch
            {
                Orientation.Portrait => new Scaffold(drawer: new Text("drawer"), body: new Container()),
                _ => new Scaffold(appBar: new AppBar(), body: new Container()),
            };
        })));

        Finds.Nothing(Find.Text("drawer"));

        // Using a global key is a workaround for this issue.
        ScaffoldState portraitScaffoldState = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        portraitScaffoldState.OpenDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("drawer"));

        // Change the orientation and cause the drawer controller to be disposed
        // while the framework is locked.
        tester.View.PhysicalSize = new Size(2400.0, 1800.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<BackButton>());
    }

    [Fact(DisplayName = "Disposing endDrawer does not crash if endDrawer is open and framework is locked")]
    public void DisposingEndDrawerDoesNotCrashIfEndDrawerIsOpenAndFrameworkIsLocked()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/34978
        tester.View.PhysicalSize = new Size(1800.0, 2400.0);

        tester.PumpWidget(new MaterialApp(home: new OrientationBuilder(builder: (_, orientation) =>
        {
            return orientation switch
            {
                Orientation.Portrait => new Scaffold(endDrawer: new Text("endDrawer"), body: new Container()),
                _ => new Scaffold(appBar: new AppBar(), body: new Container()),
            };
        })));

        Finds.Nothing(Find.Text("endDrawer"));

        // Using a global key is a workaround for this issue.
        ScaffoldState portraitScaffoldState = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        portraitScaffoldState.OpenEndDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("endDrawer"));

        // Change the orientation and cause the drawer controller to be disposed
        // while the framework is locked.
        tester.View.PhysicalSize = new Size(2400.0, 1800.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<BackButton>());
    }

    [Fact(DisplayName = "Drawer width can be customized by parameter")]
    public void DrawerWidthCanBeCustomizedByParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        double smallWidth = 200;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer(width: smallWidth))));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        state.OpenDrawer();

        tester.PumpAndSettle();

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Drawer>());
        Assert.Equal(smallWidth, box.Size.Width);
    }

    [Fact(DisplayName = "Material3 - Drawer default shape (ltr)")]
    public void Material3DrawerDefaultShapeLtr()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Scaffold(drawer: new Drawer(), endDrawer: new Drawer()))));

        Finder drawerMaterial = Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>());

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());

        // Open the drawer.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the drawer shape.
        Material.Material material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Only(
                topRight: Radius.Circular(16.0),
                bottomRight: Radius.Circular(16.0))),
            material.Shape);

        // Close the opened drawer.
        tester.TapAt(new Offset(750, 300));
        tester.PumpAndSettle();

        // Open the end drawer.
        state.OpenEndDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the end drawer shape.
        material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Only(
                topLeft: Radius.Circular(16.0),
                bottomLeft: Radius.Circular(16.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Material3 - Drawer default shape (rtl)")]
    public void Material3DrawerDefaultShapeRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(drawer: new Drawer(), endDrawer: new Drawer()))));

        Finder drawerMaterial = Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>());

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());

        // Open the drawer.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the drawer shape.
        Material.Material material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Only(
                topLeft: Radius.Circular(16.0),
                bottomLeft: Radius.Circular(16.0))),
            material.Shape);

        // Close the opened drawer.
        tester.TapAt(new Offset(750, 300));
        tester.PumpAndSettle();

        // Open the end drawer.
        state.OpenEndDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the end drawer shape.
        material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Only(
                topRight: Radius.Circular(16.0),
                bottomRight: Radius.Circular(16.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Material3 - Drawer clip behavior")]
    public void Material3DrawerClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer())));

        Finder drawerMaterial = Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>());

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());

        // Open the drawer.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test default clip behavior.
        Material.Material material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(Clip.HardEdge, material.ClipBehavior);

        state.CloseDrawer();
        tester.PumpAndSettle();

        // Provide a custom clip behavior.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(drawer: new Drawer(clipBehavior: Clip.AntiAlias))));

        // Open the drawer again.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Clip behavior is now updated.
        material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(Clip.AntiAlias, material.ClipBehavior);
    }

    [Theory(DisplayName = "Dismissible Drawer includes button in semantic tree")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DismissibleDrawerIncludesButtonInSemanticTree(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(key: scaffoldKey, drawer: new Drawer());
        })));

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(Ms(100));

        Assert.NotEmpty(semantics.NodesWith(actions: SemanticsActions.Tap));
        Assert.NotEmpty(semantics.NodesWith(label: "Dismiss"));

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "Dismissible Drawer barrier is hidden from semantics on Android (back button is used to dismiss)")]
    public void DismissibleDrawerBarrierIsHiddenFromSemanticsOnAndroidBackButtonIsUsedToDismiss()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(key: scaffoldKey, drawer: new Drawer(), body: new Container());
        })));

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(Ms(100));

        Assert.Empty(semantics.NodesWith(actions: SemanticsActions.Tap | SemanticsActions.Focus));
        Assert.Empty(semantics.NodesWith(label: "Dismiss"));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Drawer can be configured as not dismissible")]
    public void DrawerCanBeConfiguredAsNotDismissible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                drawerBarrierDismissible: false,
                appBar: new AppBar(title: new Semantics(headingLevel: 1, child: new Text("Drawer Dismissible"))),
                endDrawer: new Drawer(backgroundColor: MaterialColors.White, width: 300, child: new Text("Drawer")),
                body: new Container(
                    color: MaterialColors.White,
                    width: 600,
                    height: 600,
                    child: new Center(child: new Text("Drawer Dismissible"))))));

        // Make sure the flag is set to false at the Scaffold level.
        Scaffold scaffold = tester.Widget<Scaffold>(Find.ByType<Scaffold>());
        Assert.False(scaffold.DrawerBarrierDismissible);

        // Verify the drawer barrier is not dimissible by checking the state's getter
        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(state.IsDrawerBarrierDismissible);

        // Open the drawer initially.
        state.OpenEndDrawer();

        tester.PumpAndSettle();

        // Check that the drawer is open.
        Finds.NWidgets(Find.ByType<Drawer>(), 1);

        // Close the drawer programmatically.
        state.CloseEndDrawer();
        tester.PumpAndSettle();

        Finds.NWidgets(Find.ByType<Drawer>(), 0);

        // Open it again, and make sure the drawer is available.
        state.OpenEndDrawer();
        tester.PumpAndSettle();

        Finds.NWidgets(Find.ByType<Drawer>(), 1);

        // Find the ModalBarrier.
        Finder modalBarrierFinder = Find.ByType<ModalBarrier>();

        // Get the RenderBox of the ModalBarrier.
        var modalBarrierRenderBox = (RenderBox)tester.RenderObject<RenderObject>(modalBarrierFinder);

        // Calculate a point to tap outside the Drawer.
        // This example taps on the ModalBarrier somewhere outside its boundaries.
        var modalBarrierCenter = new Offset(400, 300);
        Offset tapPosition = modalBarrierRenderBox.LocalToGlobal(modalBarrierCenter);

        // Tap on the ModalBarrier.
        tester.TapAt(tapPosition);
        tester.PumpAndSettle();

        // Make sure the drawer is still present, and that tapping on the modal barrier
        // didn't dismiss it, since the drawerBarrierDismissible property is set to false.
        Finds.NWidgets(Find.ByType<Drawer>(), 1);
    }

    [Fact(DisplayName = "Drawer can be dismissed with the escape key by default")]
    public void DrawerCanBeDismissedWithTheEscapeKeyByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);

        // Test with drawerBarrierDismissible: true (default)
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(child: new Text("drawer")))));

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.True(state.IsDrawerBarrierDismissible);

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("drawer"));

        // Close the drawer with the escape key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("drawer"));
    }

    [Fact(DisplayName = "Drawer cannot be dismissed with the escape key when drawerBarrierDismissible is false")]
    public void DrawerCannotBeDismissedWithTheEscapeKeyWhenDrawerBarrierDismissibleIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(child: new Text("drawer")),
            drawerBarrierDismissible: false)));

        // Verify that the [Scaffold.drawerBarrierDismissible] flag is false
        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());
        Assert.False(state.IsDrawerBarrierDismissible);

        // Open the drawer.
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("drawer"));

        // Try to close the drawer with the escape key, and verify it does not close.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("drawer"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/177005
    [Theory(DisplayName = "Drawer semantics for mismatched platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DrawerSemanticsForMismatchedPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var localizations = new DefaultMaterialLocalizations();

        void PumpDrawerWithTheme(TargetPlatform themePlatform)
        {
            var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: themePlatform),
                home: new Scaffold(
                    key: scaffoldKey,
                    drawer: new Drawer(child: new Text("Drawer")),
                    body: new Container())));

            scaffoldKey.CurrentState!.OpenDrawer();
            tester.PumpAndSettle();

            // Test label semantics.
            Finder drawerLabelFinder = Find.BySemanticsLabel(localizations.DrawerLabel);
            if (!PlatformDefaults.IsWeb
                && (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS))
            {
                Finds.Nothing(drawerLabelFinder); // Native Apple platforms don't show drawer label.
            }
            else
            {
                // Non-Apple platforms and the web show drawer label, which the web
                // uses as the drawer's accessible name.
                Finds.OneWidget(drawerLabelFinder);
            }

            // Test barrier semantics.
            var semantics = new SemanticsTester(tester);
            bool expectBarrierExcluded = PlatformDefaults.TargetPlatform == TargetPlatform.Android;

            if (expectBarrierExcluded)
            {
                Assert.Empty(semantics.NodesWith(
                    label: localizations.ModalBarrierDismissLabel,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus));
            }
            else
            {
                Assert.NotEmpty(semantics.NodesWith(
                    label: localizations.ModalBarrierDismissLabel,
                    actions: SemanticsActions.Tap));
            }

            semantics.Dispose();
        }

        // Test with theme.platform = Android on different real platforms.
        PumpDrawerWithTheme(TargetPlatform.Android);

        // Test with theme.platform = iOS on different real platforms.
        PumpDrawerWithTheme(TargetPlatform.IOS);
    }

    private static Color OpenedScrimColor(
        FrameworkDartTester tester,
        ThemeData? theme = null,
        Color? drawerScrimColor = null)
    {
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                key: scaffoldKey,
                drawerScrimColor: drawerScrimColor,
                drawer: new Drawer(child: SizedBox.Expand()))));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Widget scrim = tester.Widget<Semantics>(Find.Descendant(
            of: Find.ByType<DrawerController>(),
            matching: Find.ByWidgetPredicate(widget => widget is Semantics { Properties.Label: "Dismiss" })))
            .Child!;
        return Assert.IsType<ColoredBox>(scrim).Color;
    }

    private static ThemeData ScrimTheme(Color scrim, Color? themeScrimColor = null, bool useMaterial3 = true) => new(
        useMaterial3: useMaterial3,
        colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.DeepPurple, scrim: scrim),
        drawerTheme: new DrawerThemeData(ScrimColor: themeScrimColor));

    [Fact(DisplayName = "Scaffold drawerScrimColor")]
    public void ScaffoldDrawerScrimColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var specific = new Color(0xFF323232);
        AssertSameColor(new ThemeData().ColorScheme.Scrim.WithValues(alpha: 0.32), OpenedScrimColor(tester));
        AssertSameColor(specific, OpenedScrimColor(tester, drawerScrimColor: specific));
    }

    [Fact(DisplayName = "Drawer scrim uses ColorScheme.scrim")]
    public void DrawerScrimUsesColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Color scrim = MaterialColors.Red;
        AssertSameColor(scrim.WithValues(alpha: 0.32), OpenedScrimColor(tester, ScrimTheme(scrim)));
    }

    [Fact(DisplayName = "DrawerTheme.scrimColor takes precedence over ColorScheme.scrim")]
    public void DrawerThemeScrimColorTakesPrecedenceOverColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        AssertSameColor(
            MaterialColors.Blue,
            OpenedScrimColor(tester, ScrimTheme(MaterialColors.Red, themeScrimColor: MaterialColors.Blue)));
    }

    [Fact(DisplayName = "Scaffold.drawerScrimColor takes precedence over ColorScheme.scrim")]
    public void ScaffoldDrawerScrimColorTakesPrecedenceOverColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        AssertSameColor(
            MaterialColors.Green,
            OpenedScrimColor(
                tester,
                ScrimTheme(MaterialColors.Red, themeScrimColor: MaterialColors.Blue),
                drawerScrimColor: MaterialColors.Green));
    }

    [Fact(DisplayName = "Drawer Material 3 ColorScheme.scrim uses 32% opacity")]
    public void DrawerMaterial3ColorSchemeScrimUses32PercentOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        Color scrim = MaterialColors.Red.WithValues(alpha: 0.2);
        AssertSameColor(scrim.WithValues(alpha: 0.32), OpenedScrimColor(tester, ScrimTheme(scrim)));
    }

    [Fact(DisplayName = "Material 2 drawer scrim uses Colors.black54")]
    public void Material2DrawerScrimUsesColorsBlack54()
    {
        using FrameworkDartTester tester = CreateTester();
        AssertSameColor(
            MaterialColors.Black54,
            OpenedScrimColor(tester, ScrimTheme(MaterialColors.Red, useMaterial3: false)));
    }

    [Fact(DisplayName = "Drawer opened by Scaffold has the dialog semantics role")]
    public void DrawerOpenedByScaffoldHasTheDialogSemanticsRole()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(),
            endDrawer: new Drawer(),
            body: new Container())));

        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Assert.Equal(SemanticsRole.Dialog, tester.GetSemantics(Find.ByType<Drawer>()).Role);

        scaffoldKey.CurrentState!.CloseDrawer();
        tester.PumpAndSettle();
        scaffoldKey.CurrentState!.OpenEndDrawer();
        tester.PumpAndSettle();
        Assert.Equal(SemanticsRole.Dialog, tester.GetSemantics(Find.ByType<Drawer>()).Role);

        handle.Dispose();
    }

    [Fact(DisplayName = "NavigationDrawer opened by Scaffold has the dialog semantics role")]
    public void NavigationDrawerOpenedByScaffoldHasTheDialogSemanticsRole()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new NavigationDrawer(children: [
                new NavigationDrawerDestination(icon: new Icon(Icons.Message), label: new Text("Messages")),
                new NavigationDrawerDestination(icon: new Icon(Icons.Person), label: new Text("Profile"))
            ]),
            body: new Container())));

        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        Assert.Equal(SemanticsRole.Dialog, tester.GetSemantics(Find.ByType<Drawer>()).Role);

        handle.Dispose();
    }

    [Theory(DisplayName = "Modal drawer on Apple platforms is named on the web only")]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void ModalDrawerOnApplePlatformsIsNamedOnTheWebOnly(TargetPlatform platform, bool isWeb)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        bool? previousIsWeb = PlatformDefaults.DebugIsWebOverride;
        PlatformDefaults.DebugIsWebOverride = isWeb;
        AddTearDown(() => PlatformDefaults.DebugIsWebOverride = previousIsWeb);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            drawer: new Drawer(),
            body: new Container())));

        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        // A dialog needs an accessible name on the web. Native Apple platforms
        // keep their convention of not announcing a drawer label.
        SemanticsNode node = tester.GetSemantics(Find.ByType<Drawer>());
        Assert.Equal(SemanticsRole.Dialog, node.Role);
        Assert.Equal(isWeb ? "Navigation menu" : string.Empty, node.Label ?? string.Empty);

        handle.Dispose();
    }

    [Fact(DisplayName = "Drawer outside a DrawerController has no semantics role")]
    public void DrawerOutsideADrawerControllerHasNoSemanticsRole()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Drawer())));

        SemanticsNode node = tester.GetSemantics(Find.ByType<Drawer>());
        Assert.Equal(SemanticsRole.None, node.Role);
        Assert.Equal("Navigation menu", node.Label);

        handle.Dispose();
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material2 - Drawer default shape")]
    public void Material2DrawerDefaultShape()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(drawer: new Drawer(), endDrawer: new Drawer())));

        Finder drawerMaterial = Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>());

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());

        // Open the drawer.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the drawer shape.
        Material.Material material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Null(material.Shape);

        // Close the opened drawer.
        tester.TapAt(new Offset(750, 300));
        tester.PumpAndSettle();

        // Open the end drawer.
        state.OpenEndDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test the end drawer shape.
        material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Null(material.Shape);
    }

    [Fact(DisplayName = "Material2 - Drawer clip behavior")]
    public void Material2DrawerClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(drawer: new Drawer())));

        Finder drawerMaterial = Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>());

        ScaffoldState state = tester.FirstState<ScaffoldState>(Find.ByType<Scaffold>());

        // Open the drawer.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test default clip behavior.
        Material.Material material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(Clip.None, material.ClipBehavior);

        state.CloseDrawer();
        tester.PumpAndSettle();

        // Provide a shape and custom clip behavior.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(drawer: new Drawer(
                clipBehavior: Clip.HardEdge,
                shape: new RoundedRectangleBorder()))));

        // Open the drawer again.
        state.OpenDrawer();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Clip behavior is now updated.
        material = tester.Widget<Material.Material>(drawerMaterial);
        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    // Regression test for https://github.com/flutter/flutter/issues/6537
    [Fact(DisplayName = "Drawer and DrawerHeader do not crash at zero area")]
    public void DrawerAndDrawerHeaderDoNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: SizedBox.Shrink(child: new Drawer(child: new DrawerHeader(child: new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Drawer>()));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DrawerHeader>()));
    }
}
