using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using Plumix.Cupertino;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/dialog_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DialogUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ShapeBorder DefaultM2DialogShape = new RoundedRectangleBorder(
        borderRadius: BorderRadius.All(Radius.Circular(4.0)));

    private static readonly ShapeBorder DefaultM3DialogShape = new RoundedRectangleBorder(
        borderRadius: BorderRadius.All(Radius.Circular(28.0)));

    private static MaterialApp BuildAppWithDialog(
        Widget dialog,
        ThemeData? theme = null,
        double textScaleFactor = 1.0,
        TraversalEdgeBehavior? traversalEdgeBehavior = null) => new MaterialApp(
        theme: theme,
        home: new Material.Material(
            child: new Builder(
                builder: context => new Center(
                    child: new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            traversalEdgeBehavior: traversalEdgeBehavior,
                            builder: context => MediaQuery.WithClampedTextScaling(
                                minScaleFactor: textScaleFactor,
                                maxScaleFactor: textScaleFactor,
                                child: dialog)))))));

    private static Material.Material GetMaterialFromDialog(FrameworkDartTester tester) => tester
        .Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<Dialog>(),
        matching: Find.ByType<Material.Material>()));

    private static RenderParagraph GetTextRenderObjectFromDialog(FrameworkDartTester tester, string text) =>
        (RenderParagraph)tester
        .Element(Find.Descendant(
        of: Find.ByType<Dialog>(),
        matching: Find.Text(text))).RenderObject!;

    // What was the AlertDialog's ButtonBar when many of these tests were written,
    // is now a Padding widget with an OverflowBar child. The Padding widget's size
    // and location match the original ButtonBar's size and location.
    private static Finder FindOverflowBar() =>
        Find.Ancestor(of: Find.ByType<OverflowBar>(), matching: Find.ByType<Padding>()).First;

    private static ThemeData Material3Theme => new ThemeData(brightness: Brightness.Dark);

    private static ThemeData Material2Theme => new ThemeData(useMaterial3: false, brightness: Brightness.Dark);

    [Fact(DisplayName = "Dialog is scrollable")]
    public void DialogIsScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressOk = false;
        var dialog = new AlertDialog(
            content: new Container(height: 5000.0, width: 300.0, color: MaterialColors.Green[500]),
            actions: [new TextButton(onPressed: () => didPressOk = true, child: new Text("OK"))]);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.False(didPressOk);
        tester.Tap(Find.Text("OK"));
        Assert.True(didPressOk);
    }

    [Fact(DisplayName = "Dialog background color from AlertDialog")]
    public void DialogBackgroundColorFromAlertDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        Color customColor = MaterialColors.Pink;
        var dialog = new AlertDialog(backgroundColor: customColor, actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: new ThemeData(brightness: Brightness.Dark)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(customColor, materialWidget.Color);
    }

    [Fact(DisplayName = "Dialog background defaults to ColorScheme.surfaceContainerHigh")]
    public void DialogBackgroundDefaultsToColorSchemeSurfaceContainerHigh()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            colorScheme: new ThemeData().ColorScheme.CopyWith(
                surface: MaterialColors.Orange,
                background: MaterialColors.Green,
                surfaceContainerHigh: MaterialColors.Red));
        var dialog = new Dialog(child: new SizedBox(width: 200, height: 200));
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(theme.ColorScheme.SurfaceContainerHigh, materialWidget.Color);
    }

    [Fact(DisplayName = "Material2 - Dialog Defaults")]
    public void Material2DialogDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: new Text("Title"), content: new Text("Y"), actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: Material2Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(MaterialColors.Grey[800], materialWidget.Color);
        Assert.Equal(DefaultM2DialogShape, materialWidget.Shape);
        Assert.Equal(24.0, materialWidget.Elevation);

        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(360.0, bottomLeft.Dy);
    }

    [Fact(DisplayName = "Material3 - Dialog Defaults")]
    public void Material3DialogDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: new Text("Title"), content: new Text("Y"), actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: Material3Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material material3Widget = GetMaterialFromDialog(tester);
        Assert.Equal(Material3Theme.ColorScheme.SurfaceContainerHigh, material3Widget.Color);
        Assert.Equal(DefaultM3DialogShape, material3Widget.Shape);
        Assert.Equal(6.0, material3Widget.Elevation);
    }

    [Fact(DisplayName = "Material2 - Dialog.fullscreen Defaults")]
    public void Material2DialogFullscreenDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        const string dialogTextM2 = "Fullscreen Dialog - M2";

        tester.PumpWidget(BuildAppWithDialog(
            Dialog.Fullscreen(child: new Text(dialogTextM2)),
            theme: Material2Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(dialogTextM2));

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(MaterialColors.Grey[800], materialWidget.Color);

        // Try to dismiss the fullscreen dialog with the escape key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text(dialogTextM2));
    }

    [Fact(DisplayName = "Material3 - Dialog.fullscreen Defaults")]
    public void Material3DialogFullscreenDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        const string dialogTextM3 = "Fullscreen Dialog - M3";

        tester.PumpWidget(BuildAppWithDialog(
            Dialog.Fullscreen(child: new Text(dialogTextM3)),
            theme: Material3Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(dialogTextM3));

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(Material3Theme.ColorScheme.Surface, materialWidget.Color);

        // Try to dismiss the fullscreen dialog with the escape key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text(dialogTextM3));
    }

    [Fact(DisplayName = "Custom dialog elevation")]
    public void CustomDialogElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double customElevation = 12.0;
        var shadowColor = new Color(0xFF000001);
        var surfaceTintColor = new Color(0xFF000002);
        var dialog = new AlertDialog(
            actions: [],
            elevation: customElevation,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(customElevation, materialWidget.Elevation);
        Assert.Equal(shadowColor, materialWidget.ShadowColor);
        Assert.Equal(surfaceTintColor, materialWidget.SurfaceTintColor);
    }

    [Fact(DisplayName = "Custom Title Text Style")]
    public void CustomTitleTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(title: new Text(titleText), titleTextStyle: titleTextStyle, actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObjectFromDialog(tester, titleText);
        Assert.Equal(titleTextStyle, title.Text.Style);
    }

    [Fact(DisplayName = "Custom Content Text Style")]
    public void CustomContentTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(
            content: new Text(contentText),
            contentTextStyle: contentTextStyle,
            actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);
    }

    [Fact(DisplayName = "AlertDialog custom clipBehavior")]
    public void AlertDialogCustomClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(actions: [], clipBehavior: Clip.AntiAlias);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
    }

    [Fact(DisplayName = "SimpleDialog custom clipBehavior")]
    public void SimpleDialogCustomClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new SimpleDialog(clipBehavior: Clip.AntiAlias, children: []);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
    }

    [Fact(DisplayName = "SimpleDialog Custom Content Text Style")]
    public void SimpleDialogCustomContentTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new SimpleDialog(contentTextStyle: contentTextStyle, children: [new Text(contentText)]);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);
    }

    [Fact(DisplayName = "SimpleDialog Custom Content Text Style - DialogTheme")]
    public void SimpleDialogCustomContentTextStyleDialogTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Orange);
        var dialog = new SimpleDialog(children: [new Text(contentText)]);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(ContentTextStyle: contentTextStyle));
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);
    }

    [Fact(DisplayName = "Material3 - SimpleDialog Custom Content Text Style - Theme")]
    public void Material3SimpleDialogCustomContentTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Purple);
        var dialog = new SimpleDialog(children: [new Text(contentText)]);
        var theme = new ThemeData(textTheme: new TextTheme(bodyMedium: contentTextStyle));
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle.Color, content.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material2 - SimpleDialog Custom Content Text Style - Theme")]
    public void Material2SimpleDialogCustomContentTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Teal);
        var dialog = new SimpleDialog(children: [new Text(contentText)]);
        var theme = new ThemeData(useMaterial3: false, textTheme: new TextTheme(titleMedium: contentTextStyle));
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle.Color, content.Text.Style!.Color);
    }

    [Fact(DisplayName = "Custom dialog shape")]
    public void CustomDialogShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var customBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0)));
        var dialog = new AlertDialog(actions: [], shape: customBorder);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(customBorder, materialWidget.Shape);
    }

    [Fact(DisplayName = "Null dialog shape")]
    public void NullDialogShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        var dialog = new AlertDialog(actions: []);
        tester.PumpWidget(BuildAppWithDialog(dialog, theme: theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(theme.UseMaterial3 ? DefaultM3DialogShape : DefaultM2DialogShape, materialWidget.Shape);
    }

    [Fact(DisplayName = "Rectangular dialog shape")]
    public void RectangularDialogShape()
    {
        using FrameworkDartTester tester = CreateTester();
        ShapeBorder customBorder = new Border();
        var dialog = new AlertDialog(actions: [], shape: customBorder);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialFromDialog(tester);
        Assert.Equal(customBorder, materialWidget.Shape);
    }

    [Fact(DisplayName = "Custom dialog alignment")]
    public void CustomDialogAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(actions: [], alignment: Alignment.BottomLeft);
        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(40.0, bottomLeft.Dx);
        Assert.Equal(576.0, bottomLeft.Dy);
    }

    [Fact(DisplayName = "Simple dialog control test")]
    public void SimpleDialogControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text("Go"))))));

        BuildContext context = tester.Element(Find.Text("Go"));

        Task<int?> result = MaterialDialogs.ShowDialog<int?>(
            context: context,
            builder: context => new SimpleDialog(
                title: new Text("Title"),
                children: [
                    new SimpleDialogOption(
                        onPressed: () => Navigator.Pop(context, 42),
                        child: new Text("First option")),
                    new SimpleDialogOption(child: new Text("Second option")),
                ]));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Title"));
        tester.Tap(Find.Text("First option"));

        Assert.Equal(42, result.Await());
    }

    [Fact(DisplayName = "Can show dialog using navigator global key")]
    public void CanShowDialogUsingNavigatorGlobalKey()
    {
        using FrameworkDartTester tester = CreateTester();
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigator,
            home: new Material.Material(child: new Center(child: new Text("Go")))));

        Task<int?> result = MaterialDialogs.ShowDialog<int?>(
            context: navigator.CurrentContext!,
            builder: context => new SimpleDialog(
                title: new Text("Title"),
                children: [
                    new SimpleDialogOption(
                        onPressed: () => Navigator.Pop(context, 42),
                        child: new Text("First option")),
                    new SimpleDialogOption(child: new Text("Second option")),
                ]));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Title"));
        tester.Tap(Find.Text("First option"));

        Assert.Equal(42, result.Await());
    }

    [Fact(DisplayName = "Custom padding on SimpleDialogOption")]
    public void CustomPaddingOnSimpleDialogOption()
    {
        using FrameworkDartTester tester = CreateTester();
        var customPadding = EdgeInsets.FromLTRB(4, 10, 8, 6);
        var dialog = new SimpleDialog(
            title: new Text("Title"),
            children: [
                new SimpleDialogOption(
                    onPressed: () => { },
                    padding: customPadding,
                    child: new Text("First option")),
            ]);

        tester.PumpWidget(BuildAppWithDialog(dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Rect dialogRect = tester.GetRect(Find.ByType<SimpleDialogOption>());
        Rect textRect = tester.GetRect(Find.Text("First option"));

        Assert.Equal(dialogRect.Left + customPadding.Left, textRect.Left);
        Assert.Equal(dialogRect.Top + customPadding.Top, textRect.Top);
        Assert.Equal(dialogRect.Right - customPadding.Right, textRect.Right);
        Assert.Equal(dialogRect.Bottom - customPadding.Bottom, textRect.Bottom);
    }

    [Fact(DisplayName = "Barrier dismissible")]
    public void BarrierDismissible()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text("Go"))))));

        BuildContext context = tester.Element(Find.Text("Go"));

        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new Container(
                width: 100.0,
                height: 100.0,
                alignment: Alignment.Center,
                child: new Text("Dialog1")));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog1"));

        // Tap on the barrier.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Dialog1"));

        MaterialDialogs.ShowDialog<object?>(
            context: context,
            barrierDismissible: false,
            builder: context => new Container(
                width: 100.0,
                height: 100.0,
                alignment: Alignment.Center,
                child: new Text("Dialog2")));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog2"));

        // Tap on the barrier, which shouldn't do anything this time.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog2"));
    }

    [Fact(DisplayName = "Barrier color")]
    public void BarrierColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        // Test default barrier color
        MaterialDialogs.ShowDialog<object?>(context: context, builder: context => new Text("Dialog"));
        tester.PumpAndSettle();
        Assert.Equal(
            Theme.Of(context).ColorScheme.Scrim.WithAlpha(0x52),
            tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);

        // Dismiss it and test a custom barrier color
        tester.TapAt(new Offset(10.0, 10.0));
        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new Text("Dialog"),
            barrierColor: MaterialColors.Pink);
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Pink, tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);
    }

    private static Color? ShownBarrierColor(
        FrameworkDartTester tester,
        Color scrim,
        Color? themeBarrierColor = null,
        Color? barrierColor = null,
        bool useMaterial3 = true)
    {
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: useMaterial3,
                colorScheme: ColorScheme.FromSeed(seedColor: MaterialColors.DeepPurple, scrim: scrim),
                dialogTheme: new DialogThemeData(BarrierColor: themeBarrierColor)),
            home: new Center(child: new Text("Test"))));

        MaterialDialogs.ShowDialog<object?>(
            context: tester.Element(Find.Text("Test")),
            barrierColor: barrierColor,
            builder: _ => new Text("Dialog"));
        tester.PumpAndSettle();
        return tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color;
    }

    [Fact(DisplayName = "Barrier color uses ColorScheme.scrim")]
    public void BarrierColorUsesColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(
            MaterialColors.Red.WithAlpha(0x52),
            ShownBarrierColor(tester, scrim: MaterialColors.Red));
    }

    [Fact(DisplayName = "DialogTheme.barrierColor takes precedence over ColorScheme.scrim")]
    public void DialogThemeBarrierColorTakesPrecedenceOverColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themeBarrierColor = MaterialColors.Blue;
        Assert.Equal(
            themeBarrierColor,
            ShownBarrierColor(tester, scrim: MaterialColors.Red, themeBarrierColor: themeBarrierColor));
    }

    [Fact(DisplayName = "Explicit barrierColor takes precedence over ColorScheme.scrim")]
    public void ExplicitBarrierColorTakesPrecedenceOverColorSchemeScrim()
    {
        using FrameworkDartTester tester = CreateTester();
        Color barrierColor = MaterialColors.Green;
        Assert.Equal(
            barrierColor,
            ShownBarrierColor(
                tester,
                scrim: MaterialColors.Red,
                themeBarrierColor: MaterialColors.Blue,
                barrierColor: barrierColor));
    }

    [Fact(DisplayName = "Material 3 ColorScheme.scrim uses 32% opacity")]
    public void Material3ColorSchemeScrimUses32PercentOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        Color scrim = MaterialColors.Red.WithValues(alpha: 0.2);
        Assert.Equal(scrim.WithAlpha(0x52), ShownBarrierColor(tester, scrim: scrim));
    }

    [Fact(DisplayName = "Material 2 dialog barrier uses Colors.black54")]
    public void Material2DialogBarrierUsesColorsBlack54()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(
            MaterialColors.Black54,
            ShownBarrierColor(tester, scrim: MaterialColors.Red, useMaterial3: false));
    }

    [Fact(DisplayName = "Dialog hides underlying semantics tree")]
    public void DialogHidesUnderlyingSemanticsTree()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        const string buttonText = "A button covered by dialog overlay";
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text(buttonText))))));

        Assert.True(semantics.IncludesNodeWith(label: buttonText));

        BuildContext context = tester.Element(Find.Text(buttonText));

        const string alertText = "A button in an overlay alert";
        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new AlertDialog(title: new Text(alertText)));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        Assert.True(semantics.IncludesNodeWith(label: alertText));
        Assert.False(semantics.IncludesNodeWith(label: buttonText));

        semantics.Dispose();
    }

    [Fact(DisplayName = "AlertDialog.actionsPadding defaults")]
    public void AlertDialogActionsPaddingDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [new ElevatedButton(onPressed: () => { }, child: new Text("button"))]);

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // The [AlertDialog] is the entire screen, since it also contains the scrim.
        // The first [Material] child of [AlertDialog] is the actual dialog
        // itself.
        Size dialogSize = tester.GetSize(
            Find.Descendant(of: Find.ByType<AlertDialog>(), matching: Find.ByType<Material.Material>()).First);
        Size actionsSize = tester.GetSize(FindOverflowBar());

        Assert.Equal(dialogSize.Width, actionsSize.Width);
    }

    [Fact(DisplayName = "AlertDialog.actionsPadding surrounds actions with padding")]
    public void AlertDialogActionsPaddingSurroundsActionsWithPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [new ElevatedButton(onPressed: () => { }, child: new Text("button"))],
            // The OverflowBar is inset by the buttonPadding/2 + actionsPadding
            buttonPadding: EdgeInsets.Zero,
            // custom padding value
            actionsPadding: EdgeInsets.All(30.0));

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // The [AlertDialog] is the entire screen, since it also contains the scrim.
        // The first [Material] child of [AlertDialog] is the actual dialog
        // itself.
        Size dialogSize = tester.GetSize(
            Find.Descendant(of: Find.ByType<AlertDialog>(), matching: Find.ByType<Material.Material>()).First);
        Size actionsSize = tester.GetSize(Find.ByType<OverflowBar>());

        Assert.Equal(dialogSize.Width - (30.0 * 2), actionsSize.Width);
    }

    [Theory(DisplayName =
        "AlertDialog with only actions uses the provided or DialogThemeData actionsPadding as is")]
    [InlineData(false)]
    [InlineData(true)]
    public void AlertDialogWithOnlyActionsUsesTheActionsPaddingAsIs(bool fromTheme)
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry actionsPadding = EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0);
        var dialog = new AlertDialog(
            actions: [new TextButton(onPressed: () => { }, child: new Text("button"))],
            actionsPadding: fromTheme ? null : actionsPadding);

        tester.PumpWidget(BuildAppWithDialog(
            dialog,
            theme: fromTheme
                ? new ThemeData(dialogTheme: new DialogThemeData(ActionsPadding: actionsPadding))
                : null));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(actionsPadding, tester.Widget<Padding>(FindOverflowBar()).Insets);
    }

    [Theory(DisplayName =
        "Material3 - AlertDialog actions have no top padding when something is above them "
        + "with only $above and actions")]
    [InlineData("icon")]
    [InlineData("title")]
    [InlineData("content")]
    public void Material3AlertDialogActionsHaveNoTopPaddingWhenSomethingIsAboveThem(string above)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(
            icon: above == "icon" ? new Icon(Icons.AcUnit) : null,
            title: above == "title" ? new Text("title") : null,
            content: above == "content" ? new Text("content") : null,
            actions: [new TextButton(onPressed: () => { }, child: new Text("button"))]);

        tester.PumpWidget(BuildAppWithDialog(dialog, theme: new ThemeData(useMaterial3: true)));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(
            EdgeInsets.Only(left: 24.0, right: 24.0, bottom: 24.0),
            tester.Widget<Padding>(FindOverflowBar()).Insets);
    }

    [Fact(DisplayName = "Material2 - AlertDialog.buttonPadding defaults")]
    public void Material2AlertDialogButtonPaddingDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("button 2")),
            ]);

        tester.PumpWidget(BuildAppWithDialog(dialog, theme: Material2Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Padding between both buttons
        Assert.Equal(tester.GetBottomRight(Find.ByKey(key1)).Dx + 8.0, tester.GetBottomLeft(Find.ByKey(key2)).Dx);

        // Padding between button and edges of the button bar
        // First button
        // top
        Assert.Equal(tester.GetTopRight(FindOverflowBar()).Dy + 8.0, tester.GetTopRight(Find.ByKey(key1)).Dy);
        // bottom
        Assert.Equal(tester.GetBottomRight(FindOverflowBar()).Dy - 8.0, tester.GetBottomRight(Find.ByKey(key1)).Dy);

        // Second button
        // top
        Assert.Equal(tester.GetTopRight(FindOverflowBar()).Dy + 8.0, tester.GetTopRight(Find.ByKey(key2)).Dy);
        // bottom
        Assert.Equal(tester.GetBottomRight(FindOverflowBar()).Dy - 8.0, tester.GetBottomRight(Find.ByKey(key2)).Dy);
        // right
        Assert.Equal(tester.GetBottomRight(FindOverflowBar()).Dx - 8.0, tester.GetBottomRight(Find.ByKey(key2)).Dx);
    }

    [Fact(DisplayName = "Material3 - AlertDialog.buttonPadding defaults")]
    public void Material3AlertDialogButtonPaddingDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("button 2")),
            ]);

        tester.PumpWidget(BuildAppWithDialog(dialog, theme: Material3Theme));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Padding between both buttons
        Assert.Equal(tester.GetBottomRight(Find.ByKey(key1)).Dx + 8.0, tester.GetBottomLeft(Find.ByKey(key2)).Dx);

        // Padding between button and edges of the button bar
        // First button
        Assert.Equal(tester.GetTopRight(FindOverflowBar()).Dy, tester.GetTopRight(Find.ByKey(key1)).Dy); // top
        // bottom
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dy - 24.0,
            tester.GetBottomRight(Find.ByKey(key1)).Dy);

        // // Second button
        Assert.Equal(tester.GetTopRight(FindOverflowBar()).Dy, tester.GetTopRight(Find.ByKey(key2)).Dy); // top
        // bottom
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dy - 24.0,
            tester.GetBottomRight(Find.ByKey(key2)).Dy);
        // right
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dx - 24.0,
            tester.GetBottomRight(Find.ByKey(key2)).Dx);
    }

    [Fact(DisplayName = "AlertDialog.buttonPadding custom values")]
    public void AlertDialogButtonPaddingCustomValues()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("button 2")),
            ],
            buttonPadding: EdgeInsets.Only(left: 10.0, right: 20.0));

        tester.PumpWidget(BuildAppWithDialog(dialog, theme: new ThemeData(useMaterial3: false)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Padding between both buttons
        Assert.Equal(
            tester.GetBottomRight(Find.ByKey(key1)).Dx + ((10.0 + 20.0) / 2),
            tester.GetBottomLeft(Find.ByKey(key2)).Dx);

        // Padding between button and edges of the button bar
        // First button
        // top
        Assert.Equal(
            tester.GetTopRight(FindOverflowBar()).Dy + ((10.0 + 20.0) / 2),
            tester.GetTopRight(Find.ByKey(key1)).Dy);
        // bottom
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dy - ((10.0 + 20.0) / 2),
            tester.GetBottomRight(Find.ByKey(key1)).Dy);

        // Second button
        // top
        Assert.Equal(
            tester.GetTopRight(FindOverflowBar()).Dy + ((10.0 + 20.0) / 2),
            tester.GetTopRight(Find.ByKey(key2)).Dy);
        // bottom
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dy - ((10.0 + 20.0) / 2),
            tester.GetBottomRight(Find.ByKey(key2)).Dy);
        // right
        Assert.Equal(
            tester.GetBottomRight(FindOverflowBar()).Dx - ((10.0 + 20.0) / 2),
            tester.GetBottomRight(Find.ByKey(key2)).Dx);
    }

    private static readonly List<double> TextScaleFactors = [0.5, 1.0, 1.5, 2.0, 3.0];

    private static readonly Dictionary<double, double> PaddingScaleFactors = new Dictionary<double, double>
    {
        [0.5] = 1.0,
        [1.0] = 1.0,
        [1.5] = 2.0 / 3.0,
        [2.0] = 1.0 / 3.0,
        [3.0] = 1.0 / 3.0,
    };

    private static readonly GlobalKey IconKey = new LabeledGlobalKey<State>(null);

    private static readonly GlobalKey TitleKey = new LabeledGlobalKey<State>(null);

    private static readonly GlobalKey ContentKey = new LabeledGlobalKey<State>(null);

    private static readonly GlobalKey ChildrenKey = new LabeledGlobalKey<State>(null);

    private static readonly Finder DialogFinder =
        Find.Descendant(of: Find.ByType<Dialog>(), matching: Find.ByType<Material.Material>()).First;

    private static readonly Finder IconFinder = Find.ByKey(IconKey);

    private static readonly Finder TitleFinder = Find.ByKey(TitleKey);

    private static readonly Finder ContentFinder = Find.ByKey(ContentKey);

    private static readonly Finder ActionsFinder = FindOverflowBar();

    private static readonly Finder ChildrenFinder = Find.ByKey(ChildrenKey);

    private void OpenDialog(FrameworkDartTester tester, Widget dialog, double textScaleFactor, bool isM3 = false)
    {
        tester.PumpWidget(BuildAppWithDialog(
            dialog,
            textScaleFactor: textScaleFactor,
            theme: new ThemeData(useMaterial3: isM3)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
    }

    private void ExpectLeftEdgePadding(
        FrameworkDartTester tester,
        Finder finder,
        double textScaleFactor,
        double unscaledValue)
    {
        Assert.Equal(
            tester.GetTopLeft(finder).Dx - unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetTopLeft(DialogFinder).Dx,
            1e-10);
        Assert.Equal(
            tester.GetBottomLeft(finder).Dx - unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetBottomLeft(DialogFinder).Dx,
            1e-10);
    }

    private void ExpectRightEdgePadding(
        FrameworkDartTester tester,
        Finder finder,
        double textScaleFactor,
        double unscaledValue)
    {
        Assert.Equal(
            tester.GetTopRight(finder).Dx + unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetTopRight(DialogFinder).Dx,
            1e-10);
        Assert.Equal(
            tester.GetBottomRight(finder).Dx + unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetBottomRight(DialogFinder).Dx,
            1e-10);
    }

    private void ExpectTopEdgePadding(
        FrameworkDartTester tester,
        Finder finder,
        double textScaleFactor,
        double unscaledValue)
    {
        Assert.Equal(
            tester.GetTopLeft(finder).Dy - unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetTopLeft(DialogFinder).Dy,
            1e-10);
        Assert.Equal(
            tester.GetTopRight(finder).Dy - unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetTopRight(DialogFinder).Dy,
            1e-10);
    }

    private void ExpectBottomEdgePadding(
        FrameworkDartTester tester,
        Finder finder,
        double textScaleFactor,
        double unscaledValue)
    {
        Assert.Equal(
            tester.GetBottomRight(finder).Dy + unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetBottomLeft(DialogFinder).Dy,
            1e-10);
        Assert.Equal(
            tester.GetBottomRight(finder).Dy + unscaledValue * PaddingScaleFactors[textScaleFactor]!,
            tester.GetBottomRight(DialogFinder).Dy,
            1e-10);
    }

    private void ExpectVerticalInnerPadding(FrameworkDartTester tester, Finder top, Finder bottom, double value)
    {
        Assert.Equal(tester.GetTopLeft(bottom).Dy - value, tester.GetBottomLeft(top).Dy);
        Assert.Equal(tester.GetTopRight(bottom).Dy - value, tester.GetBottomRight(top).Dy);
    }

    private static readonly Widget IconValue = new Icon(Icons.AcUnit, key: IconKey);

    private static readonly Widget TitleValue = new Text("title", key: TitleKey);

    private static readonly Widget Content = new Text("content", key: ContentKey);

    private static readonly List<Widget> ActionsValue =
        [new ElevatedButton(onPressed: () => { }, child: new Text("button"))];

    private static readonly List<Widget> Children = [
        new SimpleDialogOption(key: ChildrenKey, child: new Text("child"), onPressed: () => { }),
    ];

    [Theory(DisplayName = "AlertDialog padding is correct when only actions are specified")]
    [InlineData(0.5, true)]
    [InlineData(1.0, true)]
    [InlineData(1.5, true)]
    [InlineData(2.0, true)]
    [InlineData(3.0, true)]
    [InlineData(0.5, false)]
    [InlineData(1.0, false)]
    [InlineData(1.5, false)]
    [InlineData(2.0, false)]
    [InlineData(3.0, false)]
    public void AlertDialogPaddingIsCorrectWhenOnlyActionsAreSpecified(double textScaleFactor, bool isM3)
    {
        using FrameworkDartTester tester = CreateTester();
        OpenDialog(tester, new AlertDialog(actions: ActionsValue), textScaleFactor, isM3: isM3);

        Rect dialogRect = tester.GetRect(DialogFinder);
        Rect overflowBarRect = tester.GetRect(Find.ByType<OverflowBar>());
        double inset = isM3 ? 24.0 : 8.0;
        Assert.Equal(inset, overflowBarRect.Top - dialogRect.Top, 1e-10);
        Assert.Equal(inset, overflowBarRect.Left - dialogRect.Left, 1e-10);
        Assert.Equal(inset, dialogRect.Right - overflowBarRect.Right, 1e-10);
        Assert.Equal(inset, dialogRect.Bottom - overflowBarRect.Bottom, 1e-10);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when only icon and "
            + "actions are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectOnlyIconActionsSpecifiedTex(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(icon: IconValue, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: IconFinder, bottom: ActionsFinder, value: 24.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when only icon, title "
            + "and actions are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectOnlyIconTitleActionsSpecifi(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(icon: IconValue, title: TitleValue, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: IconFinder, bottom: TitleFinder, value: 16.0);
        ExpectLeftEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: TitleFinder, bottom: ActionsFinder, value: 20.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when only icon, "
            + "content and actions are specified [textScaleFactor]=$textScaleFactor [isM3]=$isM3")]
    [InlineData(0.5, true)]
    [InlineData(0.5, false)]
    [InlineData(1.0, true)]
    [InlineData(1.0, false)]
    [InlineData(1.5, true)]
    [InlineData(1.5, false)]
    [InlineData(2.0, true)]
    [InlineData(2.0, false)]
    [InlineData(3.0, true)]
    [InlineData(3.0, false)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectOnlyIconContentA(double textScaleFactor, bool isM3)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(icon: IconValue, content: Content, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor, isM3: isM3);

        ExpectTopEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: IconFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: IconFinder, bottom: ContentFinder, value: isM3 ? 16.0 : 20.0);
        ExpectLeftEdgePadding(tester, finder: ContentFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(
            tester,
            finder: ContentFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: ContentFinder, bottom: ActionsFinder, value: 24.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when only title and "
            + "actions are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectOnlyTitleActionsSpecifiedTe(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: TitleValue, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: TitleFinder, bottom: ActionsFinder, value: 20.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when only content and "
            + "actions are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectOnlyContentActionsSpecified(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(content: Content, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: ContentFinder, textScaleFactor: textScaleFactor, unscaledValue: 20.0);
        ExpectLeftEdgePadding(tester, finder: ContentFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(
            tester,
            finder: ContentFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: ContentFinder, bottom: ActionsFinder, value: 24.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct AlertDialog padding is correct when title, content, "
            + "and actions are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectAlertDialogPaddingCorrectTitleContentActionsSpecifie(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: TitleValue, content: Content, actions: ActionsValue);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: TitleFinder, bottom: ContentFinder, value: 20.0);
        ExpectLeftEdgePadding(tester, finder: ContentFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(
            tester,
            finder: ContentFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: ContentFinder, bottom: ActionsFinder, value: 24.0);
        ExpectLeftEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(tester, finder: ActionsFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ActionsFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct SimpleDialog padding is correct when only children "
            + "are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectSimpleDialogPaddingCorrectOnlyChildrenSpecifiedTextS(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new SimpleDialog(children: Children);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: ChildrenFinder, textScaleFactor: textScaleFactor, unscaledValue: 12.0);
        ExpectLeftEdgePadding(tester, finder: ChildrenFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(
            tester,
            finder: ChildrenFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ChildrenFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 16.0);
    }

    [Theory(
        DisplayName = "Dialog children padding is correct SimpleDialog padding is correct when title and "
            + "children are specified [textScaleFactor]=$textScaleFactor")]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void DialogChildrenPaddingCorrectSimpleDialogPaddingCorrectTitleChildrenSpecifiedText(double textScaleFactor)
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new SimpleDialog(title: TitleValue, children: Children);

        OpenDialog(tester, dialog, textScaleFactor);

        ExpectTopEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectLeftEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectRightEdgePadding(tester, finder: TitleFinder, textScaleFactor: textScaleFactor, unscaledValue: 24.0);
        ExpectVerticalInnerPadding(tester, top: TitleFinder, bottom: ChildrenFinder, value: 12.0);
        ExpectLeftEdgePadding(tester, finder: ChildrenFinder, textScaleFactor: textScaleFactor, unscaledValue: 0.0);
        ExpectRightEdgePadding(
            tester,
            finder: ChildrenFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 0.0);
        ExpectBottomEdgePadding(
            tester,
            finder: ChildrenFinder,
            textScaleFactor: textScaleFactor,
            unscaledValue: 16.0);
    }

    [Fact(DisplayName = "Dialogs can set the vertical direction of overflowing actions")]
    public void DialogsCanSetTheVerticalDirectionOfOverflowingActions()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("Looooooooooooooong button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("Looooooooooooooong button 2")),
            ],
            actionsOverflowDirection: VerticalDirection.Up);

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Rect buttonOneRect = tester.GetRect(Find.ByKey(key1));
        Rect buttonTwoRect = tester.GetRect(Find.ByKey(key2));
        // Second [ElevatedButton] should appear above the first.
        Assert.True(buttonTwoRect.Bottom <= buttonOneRect.Top);
    }

    [Fact(DisplayName = "Dialogs have no spacing by default for overflowing actions")]
    public void DialogsHaveNoSpacingByDefaultForOverflowingActions()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("Looooooooooooooong button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("Looooooooooooooong button 2")),
            ]);

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Rect buttonOneRect = tester.GetRect(Find.ByKey(key1));
        Rect buttonTwoRect = tester.GetRect(Find.ByKey(key2));
        Assert.Equal(buttonTwoRect.Top, buttonOneRect.Bottom);
    }

    [Fact(DisplayName = "Dialogs can set the button spacing of overflowing actions")]
    public void DialogsCanSetTheButtonSpacingOfOverflowingActions()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("Looooooooooooooong button 1")),
                new ElevatedButton(key: key2, onPressed: () => { }, child: new Text("Looooooooooooooong button 2")),
            ],
            actionsOverflowButtonSpacing: 10.0);

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Rect buttonOneRect = tester.GetRect(Find.ByKey(key1));
        Rect buttonTwoRect = tester.GetRect(Find.ByKey(key2));
        Assert.Equal(buttonTwoRect.Top - 10.0, buttonOneRect.Bottom);
    }

    [Fact(DisplayName = "Dialogs can set the alignment of the OverflowBar")]
    public void DialogsCanSetTheAlignmentOfTheOverflowBar()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey key1 = new LabeledGlobalKey<State>(null);
        GlobalKey key2 = new LabeledGlobalKey<State>(null);

        var dialog = new AlertDialog(
            title: new Text("title"),
            content: new Text("content"),
            actions: [
                new ElevatedButton(key: key1, onPressed: () => { }, child: new Text("Loooooooooong button 1")),
                new ElevatedButton(
                    key: key2,
                    onPressed: () => { },
                    child: new Text("Loooooooooooooonger button 2")),
            ],
            actionsOverflowAlignment: OverflowBarAlignment.Center);

        tester.PumpWidget(BuildAppWithDialog(dialog));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Rect buttonOneRect = tester.GetRect(Find.ByKey(key1));
        Rect buttonTwoRect = tester.GetRect(Find.ByKey(key2));
        Assert.Equal(buttonTwoRect.Center.Dx, buttonOneRect.Center.Dx);
    }

    [Fact(DisplayName = "Dialogs removes MediaQuery padding and view insets")]
    public void DialogsRemovesMediaQueryPaddingAndViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext outerContext = null!;
        BuildContext routeContext = null!;
        BuildContext dialogContext = null!;

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.All(50.0),
                    ViewInsets: EdgeInsets.Only(left: 25.0, bottom: 75.0)),
                child: new Navigator(
                    onGenerateRoute: _ => new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) =>
                    {
                        outerContext = context;
                        return new Container();
                    })))));

        MaterialDialogs.ShowDialog<object?>(
            context: outerContext,
            barrierDismissible: false,
            builder: context =>
            {
                routeContext = context;
                return new Dialog(
                    child: new Builder(builder: context =>
                    {
                        dialogContext = context;
                        return new Placeholder();
                    }));
            });

        tester.Pump();

        Assert.Equal(EdgeInsets.All(50.0), MediaQuery.Of(outerContext).Padding);
        Assert.Equal(EdgeInsets.Zero, MediaQuery.Of(routeContext).Padding);
        Assert.Equal(EdgeInsets.Zero, MediaQuery.Of(dialogContext).Padding);
        Assert.Equal(EdgeInsets.Only(left: 25.0, bottom: 75.0), MediaQuery.Of(outerContext).ViewInsets);
        Assert.Equal(EdgeInsets.Only(left: 25.0, bottom: 75.0), MediaQuery.Of(routeContext).ViewInsets);
        Assert.Equal(EdgeInsets.Zero, MediaQuery.Of(dialogContext).ViewInsets);
    }

    [Fact(DisplayName = "Dialog widget insets by viewInsets")]
    public void DialogWidgetInsetsByViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0)),
            child: new Dialog(child: new Placeholder())));
        Assert.Equal(
            Rect.FromLTRB(10.0 + 40.0, 20.0 + 24.0, 800.0 - (40.0 + 30.0), 600.0 - (24.0 + 40.0)),
            tester.GetRect(Find.ByType<Placeholder>()));
        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(), child: new Dialog(child: new Placeholder())));
        Assert.Equal(
            Rect.FromLTRB(10.0 + 40.0, 20.0 + 24.0, 800.0 - (40.0 + 30.0), 600.0 - (24.0 + 40.0)),
            tester.GetRect(Find.ByType<Placeholder>()));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(
            Rect.FromLTRB(40.0, 24.0, 800.0 - 40.0, 600.0 - 24.0),
            tester.GetRect(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "Dialog insetPadding added to outside of dialog")]
    public void DialogInsetPaddingAddedToOutsideOfDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        // The default testing screen (800, 600)
        var screenRect = Rect.FromLTRB(0.0, 0.0, 800.0, 600.0);

        // Test with no padding.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Dialog(insetPadding: EdgeInsets.Zero, child: new Placeholder())));
        tester.PumpAndSettle();
        Assert.Equal(screenRect, tester.GetRect(Find.ByType<Placeholder>()));

        // Test with an insetPadding.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Dialog(
                insetPadding: EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0),
                child: new Placeholder())));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(
                screenRect.Left + 10.0,
                screenRect.Top + 20.0,
                screenRect.Right - 30.0,
                screenRect.Bottom - 40.0),
            tester.GetRect(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "Dialog.fullscreen Material extends behind the keyboard, child stays above it")]
    public void DialogFullscreenMaterialExtendsBehindTheKeyboardChildStaysAboveIt()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext childContext = null!;
        Widget dialog = Dialog.Fullscreen(
            child: new Builder(builder: context =>
            {
                childContext = context;
                return new Placeholder();
            }));
        Finder material = Find.Descendant(of: Find.ByType<Dialog>(), matching: Find.ByType<Material.Material>());

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200.0)),
            child: dialog));
        tester.PumpAndSettle();
        // The child is kept above the keyboard and does not see the inset.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 400.0), tester.GetRect(Find.ByType<Placeholder>()));
        Assert.Equal(EdgeInsets.Zero, MediaQuery.ViewInsetsOf(childContext));
        // The dialog's surface keeps covering the whole screen, including the
        // area behind the keyboard.
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 600.0), tester.GetRect(material));

        // Hiding the keyboard gives the child the whole screen back.
        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(), child: dialog));
        tester.PumpAndSettle();
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 600.0), tester.GetRect(Find.ByType<Placeholder>()));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 600.0), tester.GetRect(material));
    }

    // Regression test for https://github.com/flutter/flutter/issues/78229.
    [Fact(DisplayName = "AlertDialog has correct semantics for content in iOS")]
    public void AlertDialogHasCorrectSemanticsForContentInIOS()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var localizations = new DefaultMaterialLocalizations();

        // With the change to defaultTargetPlatform
        // (see https://github.com/flutter/flutter/issues/176566),
        // the actual platform (not theme.platform) determines the semantics.
        // By default:
        // On iOS/macOS, no "Alert" label should be added in title.
        // On other platforms, an "Alert" label is added.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new AlertDialog(
                title: new Text("title"),
                content: new Column(children: [new Text("some content"), new Text("more content")]),
                actions: [new TextButton(onPressed: null, child: new Text("action"))])));

        bool isIOSorMacOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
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
                                                role: SemanticsRole.AlertDialog,
                                                children: isIOSorMacOS
                                                    ? [
                                                        new TestSemantics(
                                                            id: 5,
                                                            label: "title",
                                                            textDirection: TextDirection.Ltr),
                                                        // The content semantics does not merge into the semantics
                                                        // node 4.
                                                        new TestSemantics(
                                                            id: 6,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 7,
                                                                    label: "some content",
                                                                    textDirection: TextDirection.Ltr),
                                                                new TestSemantics(
                                                                    id: 8,
                                                                    label: "more content",
                                                                    textDirection: TextDirection.Ltr),
                                                            ]),
                                                        new TestSemantics(
                                                            id: 9,
                                                            flags: SemanticsFlags.IsButton
                                                                | SemanticsFlags.HasEnabledState,
                                                            label: "action",
                                                            textDirection: TextDirection.Ltr),
                                                    ]
                                                    : [
                                                        new TestSemantics(
                                                            id: 5,
                                                            flags: SemanticsFlags.ScopesRoute
                                                                | SemanticsFlags.NamesRoute,
                                                            label: localizations.AlertDialogLabel,
                                                            textDirection: TextDirection.Ltr,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 6,
                                                                    label: "title",
                                                                    textDirection: TextDirection.Ltr),
                                                                new TestSemantics(
                                                                    id: 7,
                                                                    children: [
                                                                        new TestSemantics(
                                                                            id: 8,
                                                                            label: "some content",
                                                                            textDirection: TextDirection.Ltr),
                                                                        new TestSemantics(
                                                                            id: 9,
                                                                            label: "more content",
                                                                            textDirection: TextDirection.Ltr),
                                                                    ]),
                                                                new TestSemantics(
                                                                    id: 10,
                                                                    flags: SemanticsFlags.IsButton
                                                                        | SemanticsFlags.HasEnabledState,
                                                                    label: "action",
                                                                    textDirection: TextDirection.Ltr),
                                                            ]),
                                                    ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AlertDialog widget always contains alert route semantics for android")]
    public void AlertDialogWidgetAlwaysContainsAlertRouteSemanticsForAndroid()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Material.Material(
                child: new Builder(
                    builder: context => new Center(
                        child: new ElevatedButton(
                            child: new Text("X"),
                            onPressed: () => MaterialDialogs.ShowDialog<object?>(
                                context: context,
                                builder: context => new AlertDialog(
                                    title: new Text("Title"),
                                    content: new Text("Y"),
                                    actions: []))))))));

        Assert.False(semantics.IncludesNodeWith(label: "Title", flags: SemanticsFlags.NamesRoute));
        Assert.False(
            semantics.IncludesNodeWith(
                label: "Alert",
                flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
        // It does not use 'Title' as route semantics
        Assert.False(semantics.IncludesNodeWith(label: "Title", flags: SemanticsFlags.NamesRoute));
        Assert.True(
            semantics.IncludesNodeWith(
                label: "Alert",
                flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));

        semantics.Dispose();
    }

    [Fact(DisplayName = "SimpleDialog does not introduce additional node")]
    public void SimpleDialogDoesNotIntroduceAdditionalNode()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Material.Material(
                child: new Builder(
                    builder: context => new Center(
                        child: new ElevatedButton(
                            child: new Text("X"),
                            onPressed: () => MaterialDialogs.ShowDialog<object?>(
                                context: context,
                                builder: context =>
                                    new SimpleDialog(title: new Text("Title"), semanticLabel: "label"))))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
        // A scope route is not focusable in accessibility service.
        Assert.True(
            semantics.IncludesNodeWith(
                label: "label",
                flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));

        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/78229.
    [Fact(DisplayName = "SimpleDialog has correct semantics for title in iOS")]
    public void SimpleDialogHasCorrectSemanticsForTitleInIOS()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var localizations = new DefaultMaterialLocalizations();

        // With the change to defaultTargetPlatform
        // (see https://github.com/flutter/flutter/issues/176566),
        // the actual platform (not theme.platform) determines the semantics.
        // By default:
        // On iOS/macOS, no "Alert" label should be added in title.
        // On other platforms, an "Alert" label is added.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new SimpleDialog(
                title: new Text("title"),
                children: [new Text("content"), new TextButton(onPressed: null, child: new Text("action"))])));

        bool isIOSorMacOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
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
                                                role: SemanticsRole.Dialog,
                                                children: isIOSorMacOS
                                                    ? [
                                                        // Title semantics does not merge into the semantics
                                                        // node 4.
                                                        new TestSemantics(
                                                            id: 5,
                                                            label: "title",
                                                            textDirection: TextDirection.Ltr),
                                                        new TestSemantics(
                                                            id: 6,
                                                            flags: SemanticsFlags.HasImplicitScrolling,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 7,
                                                                    label: "content",
                                                                    textDirection: TextDirection.Ltr),
                                                                new TestSemantics(
                                                                    id: 8,
                                                                    flags: SemanticsFlags.IsButton
                                                                        | SemanticsFlags.HasEnabledState,
                                                                    label: "action",
                                                                    textDirection: TextDirection.Ltr),
                                                            ]),
                                                    ]
                                                    : [
                                                        new TestSemantics(
                                                            id: 5,
                                                            flags: SemanticsFlags.ScopesRoute
                                                                | SemanticsFlags.NamesRoute,
                                                            label: localizations.DialogLabel,
                                                            textDirection: TextDirection.Ltr,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 6,
                                                                    label: "title",
                                                                    textDirection: TextDirection.Ltr),
                                                                new TestSemantics(
                                                                    id: 7,
                                                                    flags: SemanticsFlags.HasImplicitScrolling,
                                                                    children: [
                                                                        new TestSemantics(
                                                                            id: 8,
                                                                            label: "content",
                                                                            textDirection: TextDirection.Ltr),
                                                                        new TestSemantics(
                                                                            id: 9,
                                                                            flags: SemanticsFlags.IsButton
                                                                                | SemanticsFlags.HasEnabledState,
                                                                            label: "action",
                                                                            textDirection: TextDirection.Ltr),
                                                                    ]),
                                                            ]),
                                                    ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Dismissible.confirmDismiss defers to an AlertDialog")]
    public void DismissibleConfirmDismissDefersToAnAlertDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        List<int> dismissedItems = [];

        // Dismiss is confirmed IFF confirmDismiss() returns true.
        Task<bool?> ConfirmDismiss(DismissDirection dismissDirection) => MaterialDialogs.ShowDialog<bool?>(
            context: scaffoldKey.CurrentContext!,
            builder: context => new AlertDialog(
                actions: [
                    new TextButton(child: new Text("TRUE"), onPressed: () => Navigator.Pop(context, true)),
                    new TextButton(child: new Text("FALSE"), onPressed: () => Navigator.Pop(context, false)),
                ]));

        Widget BuildDismissibleItem(int item, StateSetter setState) => new Dismissible(
            key: new ValueKey<int>(item),
            confirmDismiss: ConfirmDismiss,
            onDismissed: direction => setState(() =>
            {
                Assert.False(dismissedItems.Contains(item));
                dismissedItems.Add(item);
            }),
            child: new SizedBox(height: 100.0, child: new Text(item.ToString())));

        Widget BuildFrame() => new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    key: scaffoldKey,
                    body: new Padding(
                        insets: EdgeInsets.All(16.0),
                        child: new ListView(
                            itemExtent: 100.0,
                            children: new int[] { 0, 1, 2, 3, 4 }.Where(i => !dismissedItems.Contains(i)).Select(
                                Widget (int item) => BuildDismissibleItem(item, setState)).ToList())))));

        void DismissItem(FrameworkDartTester tester, int item)
        {
            tester.Fling(Find.Text(item.ToString()), new Offset(300.0, 0.0), 1000.0); // fling to the right
            tester.Pump(); // start the slide
            tester.Pump(TimeSpan.FromSeconds(1)); // finish the slide and start shrinking...
            tester.Pump(); // first frame of shrinking animation
            tester.Pump(TimeSpan.FromSeconds(1)); // finish the shrinking and call the callback...
            tester.Pump(); // rebuild after the callback removes the entry
        }

        // Dismiss item 0 is confirmed via the AlertDialog
        tester.PumpWidget(BuildFrame());
        Assert.Empty(dismissedItems);
        DismissItem(tester, 0); // Causes the AlertDialog to appear per confirmDismiss
        tester.PumpAndSettle();
        tester.Tap(Find.Text("TRUE")); // AlertDialog action
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("TRUE")); // Dialog was dismissed
        Finds.Nothing(Find.Text("FALSE"));
        Assert.Equal(new int[] { 0 }, dismissedItems);
        Finds.Nothing(Find.Text("0"));

        // Dismiss item 1 is not confirmed via the AlertDialog
        tester.PumpWidget(BuildFrame());
        Assert.Equal(new int[] { 0 }, dismissedItems);
        DismissItem(tester, 1); // Causes the AlertDialog to appear per confirmDismiss
        tester.PumpAndSettle();
        tester.Tap(Find.Text("FALSE")); // AlertDialog action
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("TRUE")); // Dialog was dismissed
        Finds.Nothing(Find.Text("FALSE"));
        Assert.Equal(new int[] { 0 }, dismissedItems);
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));

        // Dismiss item 1 is not confirmed via the AlertDialog
        tester.PumpWidget(BuildFrame());
        Assert.Equal(new int[] { 0 }, dismissedItems);
        DismissItem(tester, 1); // Causes the AlertDialog to appear per confirmDismiss
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("FALSE"));
        Finds.OneWidget(Find.Text("TRUE"));
        tester.TapAt(Offset.Zero); // Tap outside of the AlertDialog
        tester.PumpAndSettle();
        Assert.Equal(new int[] { 0 }, dismissedItems);
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("TRUE")); // Dialog was dismissed
        Finds.Nothing(Find.Text("FALSE"));

        // Dismiss item 1 is confirmed via the AlertDialog
        tester.PumpWidget(BuildFrame());
        Assert.Equal(new int[] { 0 }, dismissedItems);
        DismissItem(tester, 1); // Causes the AlertDialog to appear per confirmDismiss
        tester.PumpAndSettle();
        tester.Tap(Find.Text("TRUE")); // AlertDialog action
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("TRUE")); // Dialog was dismissed
        Finds.Nothing(Find.Text("FALSE"));
        Assert.Equal(new int[] { 0, 1 }, dismissedItems);
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/28505.
    [Fact(DisplayName = "showDialog only gets Theme from context on the first call")]
    public void ShowDialogOnlyGetsThemeFromContextOnTheFirstCall()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(Key builderKey) => new MaterialApp(
            home: new Center(
                child: new Builder(
                    key: builderKey,
                    builder: outerContext => new ElevatedButton(
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: outerContext,
                            builder: innerContext => new AlertDialog(title: new Text("Title"))),
                        child: new Text("Show Dialog")))));

        tester.PumpWidget(BuildFrame(new UniqueKey()));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();

        // Force the Builder to be recreated (new key) which causes outerContext to
        // be deactivated. If showDialog()'s implementation were to refer to
        // outerContext again, it would crash.
        tester.PumpWidget(BuildFrame(new UniqueKey()));
        tester.Pump();
    }

    [Fact(DisplayName = "showDialog safe area")]
    public void ShowDialogSafeArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (context, child) => new MediaQuery(
                // Set up the safe area to be 20 pixels in from each side
                data: new MediaQueryData(Padding: EdgeInsets.All(20.0)),
                child: child!),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        // By default it should honor the safe area
        MaterialDialogs.ShowDialog<object?>(context: context, builder: context => new Placeholder());
        tester.PumpAndSettle();
        Assert.Equal(new Offset(20.0, 20.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 580.0), tester.GetBottomRight(Find.ByType<Placeholder>()));

        // Dismiss it and test with useSafeArea off
        tester.TapAt(new Offset(10.0, 10.0));
        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new Placeholder(),
            useSafeArea: false);
        tester.PumpAndSettle();
        // Should take up the whole screen
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "showDialog uses root navigator by default")]
    public void ShowDialogUsesRootNavigatorByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new DialogObserver();
        var nestedObserver = new DialogObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: settings => new MaterialPageRoute<object?>(
                    builder: context => new ElevatedButton(
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            builder: innerContext => new AlertDialog(title: new Text("Title"))),
                        child: new Text("Show Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(1, rootObserver.DialogCount);
        Assert.Equal(0, nestedObserver.DialogCount);
    }

    [Fact(DisplayName = "showDialog uses nested navigator if useRootNavigator is false")]
    public void ShowDialogUsesNestedNavigatorIfUseRootNavigatorIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var rootObserver = new DialogObserver();
        var nestedObserver = new DialogObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [rootObserver],
            home: new Navigator(
                observers: [nestedObserver],
                onGenerateRoute: settings => new MaterialPageRoute<object?>(
                    builder: context => new ElevatedButton(
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            useRootNavigator: false,
                            builder: innerContext => new AlertDialog(title: new Text("Title"))),
                        child: new Text("Show Dialog"))))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());

        Assert.Equal(0, rootObserver.DialogCount);
        Assert.Equal(1, nestedObserver.DialogCount);
    }

    [DebugOnlyFact(DisplayName = "showDialog throws a friendly user message when context is not active")]
    public void ShowDialogThrowsAFriendlyUserMessageWhenContextIsNotActive()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/12467
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        tester.PumpWidget(new MaterialApp(home: new Center()));

        object? error = null;
        try
        {
            MaterialDialogs.ShowDialog<object?>(
                context: context,
                builder: innerContext => new AlertDialog(title: new Text("Title")));
        }
        catch (Exception exception)
        {
            error = exception;
        }

        Assert.NotNull(error);
        Assert.IsAssignableFrom<FlutterError>(error);
        if (error is FlutterError flutterError)
        {
            var summary = (ErrorSummary)flutterError.Diagnostics[0];
            Assert.Equal("This BuildContext is no longer valid.", summary.ToString());
        }
    }

    [Fact(DisplayName = "showDialog avoids overlapping display features positioning with anchorPoint")]
    public void ShowDialogAvoidsOverlappingDisplayFeaturesPositioningWithAnchorPoint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (context, child) => new MediaQuery(
                // Display has a vertical hinge down the middle
                data: new MediaQueryData(
                    Size: new Size(800, 600),
                    DisplayFeatures: [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390, 0, 410, 600),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: child!),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new Placeholder(),
            anchorPoint: new Offset(1000, 0));
        tester.PumpAndSettle();

        // Should take the right side of the screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "showDialog avoids overlapping display features positioning with Directionality")]
    public void ShowDialogAvoidsOverlappingDisplayFeaturesPositioningWithDirectionality()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (context, child) => new MediaQuery(
                // Display has a vertical hinge down the middle
                data: new MediaQueryData(
                    Size: new Size(800, 600),
                    DisplayFeatures: [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390, 0, 410, 600),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: new Directionality(textDirection: TextDirection.Rtl, child: child!)),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        MaterialDialogs.ShowDialog<object?>(context: context, builder: context => new Placeholder());
        tester.PumpAndSettle();

        // Since this is RTL, it should place the dialog on the right screen
        Assert.Equal(new Offset(410.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "showDialog avoids overlapping display features positioning by default")]
    public void ShowDialogAvoidsOverlappingDisplayFeaturesPositioningByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            builder: (context, child) => new MediaQuery(
                // Display has a vertical hinge down the middle
                data: new MediaQueryData(
                    Size: new Size(800, 600),
                    DisplayFeatures: [
                        new DisplayFeature(
                            Bounds: Rect.FromLTRB(390, 0, 410, 600),
                            Type: DisplayFeatureType.Hinge,
                            State: DisplayFeatureState.Unknown),
                    ]),
                child: child!),
            home: new Center(child: new Text("Test"))));
        BuildContext context = tester.Element(Find.Text("Test"));

        MaterialDialogs.ShowDialog<object?>(context: context, builder: context => new Placeholder());
        tester.PumpAndSettle();

        // By default it should place the dialog on the left screen
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(390.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "AlertDialog.scrollable:  Title is scrollable")]
    public void AlertDialogScrollableTitleIsScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        Key titleKey = new UniqueKey();
        var dialog = new AlertDialog(
            title: new Container(key: titleKey, color: MaterialColors.Green, height: 1000),
            scrollable: true);
        tester.PumpWidget(BuildAppWithDialog(dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(titleKey));
        Offset originalOffset = box.LocalToGlobal(Offset.Zero);
        tester.Drag(Find.ByKey(titleKey), new Offset(0.0, -200.0));
        Assert.Equal(originalOffset.Translate(0.0, -200.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "AlertDialog.scrollable:  Content is scrollable")]
    public void AlertDialogScrollableContentIsScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        Key contentKey = new UniqueKey();
        var dialog = new AlertDialog(
            content: new Container(key: contentKey, color: MaterialColors.Orange, height: 1000),
            scrollable: true);
        tester.PumpWidget(BuildAppWithDialog(dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(contentKey));
        Offset originalOffset = box.LocalToGlobal(Offset.Zero);
        tester.Drag(Find.ByKey(contentKey), new Offset(0.0, -200.0));
        Assert.Equal(originalOffset.Translate(0.0, -200.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "AlertDialog.scrollable:  Title and content are scrollable")]
    public void AlertDialogScrollableTitleAndContentAreScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        Key titleKey = new UniqueKey();
        Key contentKey = new UniqueKey();
        var dialog = new AlertDialog(
            title: new Container(key: titleKey, color: MaterialColors.Green, height: 400),
            content: new Container(key: contentKey, color: MaterialColors.Orange, height: 400),
            scrollable: true);
        tester.PumpWidget(BuildAppWithDialog(dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderBox title = tester.RenderObject<RenderBox>(Find.ByKey(titleKey));
        RenderBox content = tester.RenderObject<RenderBox>(Find.ByKey(contentKey));
        Offset titleOriginalOffset = title.LocalToGlobal(Offset.Zero);
        Offset contentOriginalOffset = content.LocalToGlobal(Offset.Zero);

        // Dragging the title widget should scroll both the title
        // and the content widgets.
        tester.Drag(Find.ByKey(titleKey), new Offset(0.0, -200.0));
        Assert.Equal(titleOriginalOffset.Translate(0.0, -200.0), title.LocalToGlobal(Offset.Zero));
        Assert.Equal(contentOriginalOffset.Translate(0.0, -200.0), content.LocalToGlobal(Offset.Zero));

        // Dragging the content widget should scroll both the title
        // and the content widgets.
        tester.Drag(Find.ByKey(contentKey), new Offset(0.0, 200.0));
        Assert.Equal(titleOriginalOffset, title.LocalToGlobal(Offset.Zero));
        Assert.Equal(contentOriginalOffset, content.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Dialog with RouteSettings")]
    public void DialogWithRouteSettings()
    {
        using FrameworkDartTester tester = CreateTester();
        RouteSettings currentRouteSetting = null!;

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [
                new ClosureNavigatorObserver(onDidChange: newRoute => currentRouteSetting = newRoute.Settings),
            ],
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text("Go"))))));

        BuildContext context = tester.Element(Find.Text("Go"));
        var exampleSetting = new RouteSettings(Name: "simple");

        Task<int?> result = MaterialDialogs.ShowDialog<int?>(
            context: context,
            builder: context => new SimpleDialog(
                title: new Text("Title"),
                children: [
                    new SimpleDialogOption(child: new Text("X"), onPressed: () => Navigator.Of(context).Pop()),
                ]),
            routeSettings: exampleSetting);

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Title"));
        Assert.Equal(exampleSetting, currentRouteSetting);

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Null(result.Await());
        tester.PumpAndSettle();
        Assert.Equal("/", currentRouteSetting.Name);
    }

    [Fact(DisplayName = "showDialog - custom barrierLabel")]
    public void ShowDialogCustomBarrierLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Material.Material(
                child: new Builder(
                    builder: context => new Center(
                        child: new ElevatedButton(
                            child: new Text("X"),
                            onPressed: () => MaterialDialogs.ShowDialog<object?>(
                                context: context,
                                barrierLabel: "Custom label",
                                builder: context => new AlertDialog(
                                    title: new Text("Title"),
                                    content: new Text("Y"),
                                    actions: []))))))));

        Assert.False(semantics.IncludesNodeWith(label: "Custom label", flags: SemanticsFlags.NamesRoute));
        semantics.Dispose();
    }

    [Fact(DisplayName = "DialogRoute is state restorable")]
    public void DialogRouteIsStateRestorable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(restorationScopeId: "app", home: new RestorableDialogTestWidget()));

        Finds.Nothing(Find.ByType<AlertDialog>());

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AlertDialog>());
        TestRestorationData restorationData = tester.GetRestorationData();

        tester.RestartAndRestore();

        Finds.OneWidget(Find.ByType<AlertDialog>());

        // Tap on the barrier.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AlertDialog>());

        tester.RestoreFrom(restorationData);
        Finds.OneWidget(Find.ByType<AlertDialog>());
    }

    [Fact(DisplayName = "AlertDialog.actionsAlignment")]
    public void AlertDialogActionsAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Key actionKey = new UniqueKey();

        Widget BuildFrame(MainAxisAlignment? alignment) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new AlertDialog(
                    content: new SizedBox(width: 800),
                    actionsAlignment: alignment,
                    actions: [new SizedBox(key: actionKey, width: 20, height: 20)],
                    buttonPadding: EdgeInsets.Zero,
                    insetPadding: EdgeInsets.Zero)));

        // Default configuration
        tester.PumpWidget(BuildFrame(null));
        Assert.Equal(0, tester.GetTopLeft(Find.ByType<AlertDialog>()).Dx);
        Assert.Equal(800, tester.GetTopRight(Find.ByType<AlertDialog>()).Dx);
        Assert.Equal(800, tester.GetSize(Find.ByType<OverflowBar>()).Width);
        Assert.Equal(800 - 20, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal(800, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        // All possible alignment values
        tester.PumpWidget(BuildFrame(MainAxisAlignment.Start));
        Assert.Equal(0, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal(20, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        tester.PumpWidget(BuildFrame(MainAxisAlignment.Center));
        Assert.Equal((800 - 20) / 2.0, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal((800 - 20) / 2.0 + 20, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        tester.PumpWidget(BuildFrame(MainAxisAlignment.End));
        Assert.Equal(800 - 20, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal(800, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        tester.PumpWidget(BuildFrame(MainAxisAlignment.SpaceBetween));
        Assert.Equal(0, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal(20, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        tester.PumpWidget(BuildFrame(MainAxisAlignment.SpaceAround));
        Assert.Equal((800 - 20) / 2.0, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal((800 - 20) / 2.0 + 20, tester.GetTopRight(Find.ByKey(actionKey)).Dx);

        tester.PumpWidget(BuildFrame(MainAxisAlignment.SpaceEvenly));
        Assert.Equal((800 - 20) / 2.0, tester.GetTopLeft(Find.ByKey(actionKey)).Dx);
        Assert.Equal((800 - 20) / 2.0 + 20, tester.GetTopRight(Find.ByKey(actionKey)).Dx);
    }

    [Fact(DisplayName = "Uses closed loop focus traversal")]
    public void UsesClosedLoopFocusTraversal()
    {
        using FrameworkDartTester tester = CreateTester();
        var okNode = new FocusNode();
        var cancelNode = new FocusNode();

        bool NextFocus()
        {
            bool result = (bool)Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new NextFocusIntent())!;
            tester.Pump();
            return result;
        }

        bool PreviousFocus()
        {
            bool result =
                (bool)Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new PreviousFocusIntent())!;
            tester.Pump();
            return result;
        }

        var dialog = new AlertDialog(
            content: new Text("Test dialog"),
            actions: [
                new TextButton(focusNode: okNode, onPressed: () => { }, child: new Text("OK")),
                new TextButton(focusNode: cancelNode, onPressed: () => { }, child: new Text("Cancel")),
            ]);
        tester.PumpWidget(BuildAppWithDialog(dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Start at OK
        okNode.RequestFocus();
        tester.Pump();
        Assert.True(okNode.HasFocus);
        Assert.False(cancelNode.HasFocus);

        // OK -> Cancel
        Assert.True(NextFocus());
        Assert.False(okNode.HasFocus);
        Assert.True(cancelNode.HasFocus);

        // Cancel -> OK
        Assert.True(NextFocus());
        Assert.True(okNode.HasFocus);
        Assert.False(cancelNode.HasFocus);

        // Cancel <- OK
        Assert.True(PreviousFocus());
        Assert.False(okNode.HasFocus);
        Assert.True(cancelNode.HasFocus);

        // OK <- Cancel
        Assert.True(PreviousFocus());
        Assert.True(okNode.HasFocus);
        Assert.False(cancelNode.HasFocus);

        cancelNode.Dispose();
        okNode.Dispose();
    }

    [Fact(DisplayName = "Adaptive AlertDialog shows correct widget on each platform")]
    public void AdaptiveAlertDialogShowsCorrectWidgetOnEachPlatform()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = AlertDialog.Adaptive(
            content: new Container(height: 5000.0, width: 300.0, color: MaterialColors.Green[500]),
            actions: [new TextButton(onPressed: () => { }, child: new Text("OK"))]);

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildAppWithDialog(dialog, theme: new ThemeData(platform: platform)));
            tester.PumpAndSettle();

            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Finds.OneWidget(Find.ByType<CupertinoAlertDialog>());

            tester.TapAt(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
        }

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            tester.PumpWidget(BuildAppWithDialog(dialog, theme: new ThemeData(platform: platform)));
            tester.PumpAndSettle();

            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Finds.Nothing(Find.ByType<CupertinoAlertDialog>());

            tester.TapAt(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
        }
    }

    [Fact(DisplayName = "showAdaptiveDialog should not allow dismiss on barrier on iOS by default")]
    public void ShowAdaptiveDialogShouldNotAllowDismissOnBarrierOnIOSByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text("Go"))))));

        BuildContext context = tester.Element(Find.Text("Go"));

        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new Container(
                width: 100.0,
                height: 100.0,
                alignment: Alignment.Center,
                child: new Text("Dialog1")));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog1"));

        // Tap on the barrier.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Dialog1"));

        MaterialDialogs.ShowAdaptiveDialog<object?>(
            context: context,
            builder: context => new Container(
                width: 100.0,
                height: 100.0,
                alignment: Alignment.Center,
                child: new Text("Dialog2")));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog2"));

        // Tap on the barrier, which shouldn't do anything this time.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog2"));
    }

    [Fact(DisplayName = "Applies AnimationStyle to showAdaptiveDialog")]
    public void AppliesAnimationStyleToShowAdaptiveDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationStyle = new AnimationStyle(Duration: TimeSpan.FromSeconds(1), Curve: Curves.EaseInOut);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new ElevatedButton(onPressed: null, child: new Text("Go"))))));
        BuildContext context = tester.Element(Find.Text("Go"));
        MaterialDialogs.ShowAdaptiveDialog<object?>(
            context: context,
            builder: context =>
                new Container(width: 100.0, height: 100.0, alignment: Alignment.Center, child: new Text("Dialog1")),
            animationStyle: animationStyle);

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Dialog1"));

        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Dialog1"));
    }

    [Fact(DisplayName = "Uses open focus traversal when overridden")]
    public void UsesOpenFocusTraversalWhenOverridden()
    {
        using FrameworkDartTester tester = CreateTester();
        var okNode = new FocusNode();
        AddTearDown(() => okNode.Dispose());
        var cancelNode = new FocusNode();
        AddTearDown(() => cancelNode.Dispose());

        bool NextFocus()
        {
            bool result = (bool)Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new NextFocusIntent())!;
            tester.Pump();
            return result;
        }

        var dialog = new AlertDialog(
            content: new Text("Test dialog"),
            actions: [
                new TextButton(focusNode: okNode, onPressed: () => { }, child: new Text("OK")),
                new TextButton(focusNode: cancelNode, onPressed: () => { }, child: new Text("Cancel")),
            ]);
        tester.PumpWidget(BuildAppWithDialog(
            dialog,
            traversalEdgeBehavior: TraversalEdgeBehavior.LeaveFlutterView));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Start at OK
        okNode.RequestFocus();
        tester.Pump();
        Assert.True(okNode.HasFocus);
        Assert.False(cancelNode.HasFocus);

        // OK -> Cancel
        Assert.True(NextFocus());
        Assert.False(okNode.HasFocus);
        Assert.True(cancelNode.HasFocus);

        // Cancel -> nothing
        Assert.False(NextFocus());
        Assert.False(okNode.HasFocus);
        Assert.False(cancelNode.HasFocus);
    }

    [Fact(DisplayName = "Dialog.insetPadding is nullable")]
    public void DialogInsetPaddingIsNullable()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new Dialog();
        Assert.Null(dialog.InsetPadding);
    }

    [Fact(DisplayName = "AlertDialog.insetPadding is nullable")]
    public void AlertDialogInsetPaddingIsNullable()
    {
        using FrameworkDartTester tester = CreateTester();
        var alertDialog = new AlertDialog();
        Assert.Null(alertDialog.InsetPadding);
    }

    [Fact(DisplayName = "SimpleDialog.insetPadding is nullable")]
    public void SimpleDialogInsetPaddingIsNullable()
    {
        using FrameworkDartTester tester = CreateTester();
        var simpleDialog = new SimpleDialog();
        Assert.Null(simpleDialog.InsetPadding);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153983.
    [Fact(DisplayName = "Can pass a null value to AlertDialog.adaptive clip behavior")]
    public void CanPassANullValueToAlertDialogAdaptiveClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (Clip? clipBehavior in (Clip?[])[null, .. Enum.GetValues<Clip>().Cast<Clip?>()])
        {
            AlertDialog.Adaptive(clipBehavior: clipBehavior);
        }
    }

    [Fact(DisplayName = "Setting DialogRoute.requestFocus to false does not request focus on the dialog")]
    public void SettingDialogRouteRequestFocusToFalseDoesNotRequestFocusOnTheDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext savedContext = null!;
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        const string dialogText = "Dialog Text";
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Builder(builder: context =>
                {
                    savedContext = context;
                    return new TextField(focusNode: focusNode);
                }))));
        tester.Pump();

        FocusNode? GetTextFieldFocusNode() => tester.Widget<Focus>(Find.Descendant(
            of: Find.ByType<TextField>(),
            matching: Find.ByType<Focus>())).FocusNode;

        // Initially, there is no dialog and the text field has no focus.
        Finds.Nothing(Find.Text(dialogText));
        Assert.False(GetTextFieldFocusNode()?.HasFocus);

        // Request focus on the text field.
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(GetTextFieldFocusNode()?.HasFocus);

        // Bring up dialog.
        NavigatorState navigator = Navigator.Of(savedContext);
        navigator.Push(new DialogRoute<object?>(context: savedContext, builder: context => new Text(dialogText)));
        tester.Pump();

        // The dialog is showing and the text field has lost focus.
        Finds.OneWidget(Find.Text(dialogText));
        Assert.False(GetTextFieldFocusNode()?.HasFocus);

        // Dismiss the dialog.
        navigator.Pop();
        tester.Pump();

        // The dialog is dismissed and the focus is shifted back to the text field.
        Finds.Nothing(Find.Text(dialogText));
        Assert.True(GetTextFieldFocusNode()?.HasFocus);

        // Bring up dialog again with requestFocus to false.
        navigator.Push(new ModalBottomSheetRoute<object?>(
            requestFocus: false,
            isScrollControlled: false,
            builder: context => new Text(dialogText)));
        tester.Pump();

        // The dialog is showing and the text field still has focus.
        Finds.OneWidget(Find.Text(dialogText));
        Assert.True(GetTextFieldFocusNode()?.HasFocus);
    }

    [Fact(DisplayName = "requestFocus works correctly in showDialog.")]
    public void RequestFocusWorksCorrectlyInShowDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new MaterialApp(
            navigatorKey: navigatorKey,
            home: new Scaffold(body: new TextField(focusNode: focusNode))));
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);

        MaterialDialogs.ShowDialog<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: true,
            builder: context => new Text("dialog"));
        tester.PumpAndSettle();
        Assert.True(FocusScope.Of(tester.Element(Find.Text("dialog"))).HasFocus);
        Assert.False(focusNode.HasFocus);

        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        MaterialDialogs.ShowDialog<object?>(
            context: navigatorKey.CurrentContext!,
            requestFocus: false,
            builder: context => new Text("dialog"));
        tester.PumpAndSettle();
        Assert.False(FocusScope.Of(tester.Element(Find.Text("dialog"))).HasFocus);
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "Dialog respects the given constraints")]
    public void DialogRespectsTheGivenConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppWithDialog(new Dialog(
            constraints: new BoxConstraints(MaxWidth: 560),
            child: new SizedBox(width: 1000, height: 100))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(560, tester.GetSize(Find.ByType<SizedBox>()).Width);
    }

    [Fact(DisplayName = "AlertDialog respects the default constraints")]
    public void AlertDialogRespectsTheDefaultConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppWithDialog(new AlertDialog(
            content: new SizedBox(),
            contentPadding: EdgeInsets.Zero)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(280, tester.GetSize(Find.ByType<SizedBox>()).Width);
    }

    [Fact(DisplayName = "AlertDialog respects the given constraints")]
    public void AlertDialogRespectsTheGivenConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppWithDialog(new AlertDialog(
            constraints: new BoxConstraints(MaxWidth: 560),
            content: new SizedBox(width: 1000, height: 100),
            contentPadding: EdgeInsets.Zero)));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(560, tester.GetSize(Find.ByType<SizedBox>()).Width);
    }

    [Fact(DisplayName = "SimpleDialog respects the default constraints")]
    public void SimpleDialogRespectsTheDefaultConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppWithDialog(new SimpleDialog(
            contentPadding: EdgeInsets.Zero,
            children: [new SizedBox()])));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(280, tester.GetSize(Find.ByType<SizedBox>()).Width);
    }

    [Fact(DisplayName = "SimpleDialog respects the given constraints")]
    public void SimpleDialogRespectsTheGivenConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildAppWithDialog(new SimpleDialog(
            constraints: new BoxConstraints(MaxWidth: 560),
            contentPadding: EdgeInsets.Zero,
            children: [new SizedBox(width: 1000, height: 100)])));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Assert.Equal(560, tester.GetSize(Find.ByType<SizedBox>()).Width);
    }

    [Fact(DisplayName = "test no back gesture on fullscreen dialogs")]
    public void TestNoBackGestureOnFullscreenDialogs()
    {
        using FrameworkDartTester tester = CreateTester();
        // no back button in app bar for RawDialogRoute with full screen dialog set to true
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Builder(
                    builder: context => new TextButton(
                        child: new Text("X"),
                        onPressed: () => Navigator.Of(context).Push(new RawDialogRoute<object?>(
                            pageBuilder: (context, animation, secondaryAnimation) =>
                                new Scaffold(appBar: new AppBar(title: new Text("title")), body: new Text("body")),
                            fullscreenDialog: true)))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<BackButton>());
        Finds.OneWidget(Find.ByType<CloseButton>());
    }

    [Fact(DisplayName = "SimpleDialog does not crash at zero area")]
    public void SimpleDialogDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: SizedBox.Shrink(child: new SimpleDialog(title: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SimpleDialog>()));
    }

    [Fact(DisplayName = "SimpleDialogOption does not crash at zero area")]
    public void SimpleDialogOptionDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: SizedBox.Shrink(child: new SimpleDialogOption(child: new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SimpleDialogOption>()));
    }

    [Fact(DisplayName = "Dialog does not crash at zero area")]
    public void DialogDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: SizedBox.Shrink(child: new Dialog(child: new Text("X"))))));
        Assert.True(tester.GetSize(Find.ByType<Dialog>()).IsEmpty);
    }

    [Fact(DisplayName = "AlertDialog does not crash at zero area")]
    public void AlertDialogDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: SizedBox.Shrink(child: new AlertDialog(content: new Text("X"))))));
        Assert.True(tester.GetSize(Find.ByType<AlertDialog>()).IsEmpty);
    }

    private void PumpDialogWithTheme(FrameworkDartTester tester, Widget dialog, TargetPlatform themePlatform)
    {
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: themePlatform),
            home: new Material.Material(
                child: new Builder(
                    builder: context => new Center(
                        child: new ElevatedButton(
                            child: new Text("X"),
                            onPressed: () => MaterialDialogs.ShowDialog<object?>(
                                context: context,
                                builder: context => dialog)))))));

        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();
    }

    [Theory(DisplayName = "Dialog semantics for mismatched platforms AlertDialog")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DialogSemanticsForMismatchedPlatformsAlertDialog(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var localizations = new DefaultMaterialLocalizations();

        bool isIOSorMacOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;

        // Test with theme.platform = Android on different real platforms.
        PumpDialogWithTheme(
            tester: tester,
            themePlatform: TargetPlatform.Android,
            dialog: new AlertDialog(title: new Text("Title"), content: new Text("Y"), actions: []));

        // Dismiss the first dialog.
        Navigator.Of(tester.Element(Find.Text("Title"))).Pop();
        tester.PumpAndSettle();

        // Test with theme.platform = iOS on different real platforms.
        PumpDialogWithTheme(
            tester: tester,
            themePlatform: TargetPlatform.IOS,
            dialog: new AlertDialog(title: new Text("Title"), content: new Text("Y"), actions: []));

        if (isIOSorMacOS)
        {
            // On iOS/macOS, semantic label should be omitted and namesRoute flag should not exist.
            Assert.False(
                semantics.IncludesNodeWith(
                    label: localizations.AlertDialogLabel,
                    flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));
        }
        else
        {
            // On other platforms, semantic label should be added and namesRoute should exist.
            Assert.True(
                semantics.IncludesNodeWith(
                    label: localizations.AlertDialogLabel,
                    flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));
        }

        semantics.Dispose();
    }

    [Theory(DisplayName = "Dialog semantics for mismatched platforms SimpleDialog")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DialogSemanticsForMismatchedPlatformsSimpleDialog(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var localizations = new DefaultMaterialLocalizations();

        bool isIOSorMacOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS;

        // Test with theme.platform = Android on different real platforms.
        PumpDialogWithTheme(
            tester: tester,
            themePlatform: TargetPlatform.Android,
            dialog: new SimpleDialog(
                title: new Text("Title"),
                children: [new Text("content"), new TextButton(onPressed: null, child: new Text("action"))]));

        // Dismiss the first dialog.
        Navigator.Of(tester.Element(Find.Text("Title"))).Pop();
        tester.PumpAndSettle();

        // Test with theme.platform = iOS on different real platforms.
        PumpDialogWithTheme(
            tester: tester,
            themePlatform: TargetPlatform.IOS,
            dialog: new SimpleDialog(
                title: new Text("Title"),
                children: [new Text("content"), new TextButton(onPressed: null, child: new Text("action"))]));

        if (isIOSorMacOS)
        {
            // On iOS/macOS, semantic label should be omitted and namesRoute flag should not exist.
            Assert.False(
                semantics.IncludesNodeWith(
                    label: localizations.DialogLabel,
                    flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));
        }
        else
        {
            // On other platforms, semantic label should be added and namesRoute should exist.
            Assert.True(
                semantics.IncludesNodeWith(
                    label: localizations.DialogLabel,
                    flags: SemanticsFlags.NamesRoute | SemanticsFlags.ScopesRoute));
        }

        semantics.Dispose();
    }

    [Fact(DisplayName = "Dialog has hitTestBehavior.opaque to prevent dismissal on empty areas")]
    public void DialogHasHitTestBehaviorOpaqueToPreventDismissalOnEmptyAreas()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Builder(
                    builder: context => new ElevatedButton(
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            builder: context => new Dialog(child: new SizedBox(width: 200, height: 200))),
                        child: new Text("Show Dialog"))))));

        tester.Tap(Find.Text("Show Dialog"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Dialog>());

        Semantics routeSemantics = tester.Widget<Semantics>(
            Find.Ancestor(of: Find.ByType<Dialog>(), matching: Find.ByType<Semantics>()).First);

        Assert.Equal(SemanticsHitTestBehavior.Opaque, routeSemantics.Properties.HitTestBehavior);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AlertDialog has hitTestBehavior.opaque via Dialog")]
    public void AlertDialogHasHitTestBehaviorOpaqueViaDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Builder(
                    builder: context => new ElevatedButton(
                        onPressed: () => MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            builder: context => new AlertDialog(
                                title: new Text("Test Dialog"),
                                content: new SizedBox(width: 200, height: 100),
                                actions: [
                                    new TextButton(onPressed: () => Navigator.Pop(context), child: new Text("OK")),
                                ])),
                        child: new Text("Show Dialog"))))));

        tester.Tap(Find.Text("Show Dialog"));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AlertDialog>());
        Finds.OneWidget(Find.ByType<Dialog>());

        // Find the route-level Semantics with hitTestBehavior.opaque
        // (wraps the entire dialog content, above the Dialog widget)
        Semantics routeSemantics = tester.Widget<Semantics>(
            Find.Ancestor(of: Find.ByType<Dialog>(), matching: Find.ByType<Semantics>()).First);

        Assert.Equal(SemanticsHitTestBehavior.Opaque, routeSemantics.Properties.HitTestBehavior);

        semantics.Dispose();
    }

    private sealed class RestorableDialogTestWidget : StatelessWidget
    {
        public RestorableDialogTestWidget()
        {
        }

        private static Route MaterialDialogBuilder(BuildContext context, object? arguments) => new DialogRoute<object?>(
            context: context,
            builder: context => new AlertDialog(title: new Text("Material Alert!")));

        public override Widget Build(BuildContext context) => new Scaffold(
            body: new Center(
                child: new OutlinedButton(
                    onPressed: () => Navigator.Of(context).RestorablePush(MaterialDialogBuilder),
                    child: new Text("X"))));
    }

    private sealed class DialogObserver : NavigatorObserver
    {
        public int DialogCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route is DialogRoute<object?>)
            {
                DialogCount++;
            }

            base.DidPush(route, previousRoute);
        }
    }

    private sealed class ClosureNavigatorObserver : NavigatorObserver
    {
        public ClosureNavigatorObserver(Action<Route> onDidChange)
        {
            OnDidChange = onDidChange;
        }

        public Action<Route> OnDidChange { get; }

        public override void DidPush(Route route, Route? previousRoute) => OnDidChange(route);

        public override void DidPop(Route route, Route? previousRoute) =>
            OnDidChange(previousRoute!);

        public override void DidRemove(Route route, Route? previousRoute) =>
            OnDidChange(previousRoute!);

        public override void DidReplace(Route? newRoute, Route? oldRoute) =>
            OnDidChange(newRoute!);
    }
}
