using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/dialog_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DialogThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Key PainterKey = new UniqueKey();

    private static MaterialApp AppWithDialog(
        FrameworkDartTester tester,
        Widget dialog,
        ThemeData? theme = null,
        DialogThemeData? dialogTheme = null)
    {
        Widget dialogBuilder = new Builder(
            builder: context => new Center(
                child: new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () => MaterialDialogs.ShowDialog<object?>(
                        context: context,
                        builder: context => new RepaintBoundary(key: PainterKey, child: dialog)))));

        if (dialogTheme != null)
        {
            dialogBuilder = new DialogTheme(data: dialogTheme, child: dialogBuilder);
        }

        return new MaterialApp(theme: theme, home: new Material.Material(child: dialogBuilder));
    }

    private static Material.Material GetMaterialAlertDialog(FrameworkDartTester tester) => tester
        .Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<AlertDialog>(),
        matching: Find.ByType<Material.Material>()));

    private static Material.Material GetMaterialDialog(FrameworkDartTester tester) => tester
        .Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<Dialog>(),
        matching: Find.ByType<Material.Material>()));

    private static RenderParagraph GetTextRenderObject(FrameworkDartTester tester, string text) =>
        (RenderParagraph)tester.Element(Find.Text(text)).RenderObject!;

    private static RenderParagraph GetIconRenderObject(FrameworkDartTester tester, IconData icon) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByIcon(icon), matching: Find.ByType<RichText>()));

    [Fact(DisplayName = "DialogThemeData copyWith, ==, hashCode basics")]
    public void DialogThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new DialogThemeData().CopyWith(), new DialogThemeData());
        Assert.Equal(new DialogThemeData().CopyWith().GetHashCode(), new DialogThemeData().GetHashCode());
    }

    [Fact(DisplayName = "DialogThemeData lerp special cases")]
    public void DialogThemeDataLerpSpecialCases()
    {
        Assert.Equal(new DialogThemeData(), DialogThemeData.Lerp(null, null, 0));
        var theme = new DialogThemeData();
        Assert.Same(theme, DialogThemeData.Lerp(theme, theme, 0.5));
    }

    [Fact(DisplayName = "DialogThemeData defaults")]
    public void DialogThemeDataDefaults()
    {
        var dialogThemeData = new DialogThemeData();

        Assert.Null(dialogThemeData.BackgroundColor);
        Assert.Null(dialogThemeData.Elevation);
        Assert.Null(dialogThemeData.ShadowColor);
        Assert.Null(dialogThemeData.SurfaceTintColor);
        Assert.Null(dialogThemeData.Shape);
        Assert.Null(dialogThemeData.Alignment);
        Assert.Null(dialogThemeData.IconColor);
        Assert.Null(dialogThemeData.TitleTextStyle);
        Assert.Null(dialogThemeData.ContentTextStyle);
        Assert.Null(dialogThemeData.ActionsPadding);
        Assert.Null(dialogThemeData.BarrierColor);
        Assert.Null(dialogThemeData.InsetPadding);
        Assert.Null(dialogThemeData.ClipBehavior);
        Assert.Null(dialogThemeData.Constraints);

        var dialogTheme = new DialogTheme(data: new DialogThemeData(), child: new SizedBox());
        Assert.Null(dialogTheme.BackgroundColor);
        Assert.Null(dialogTheme.Elevation);
        Assert.Null(dialogTheme.ShadowColor);
        Assert.Null(dialogTheme.SurfaceTintColor);
        Assert.Null(dialogTheme.Shape);
        Assert.Null(dialogTheme.Alignment);
        Assert.Null(dialogTheme.IconColor);
        Assert.Null(dialogTheme.TitleTextStyle);
        Assert.Null(dialogTheme.ContentTextStyle);
        Assert.Null(dialogTheme.ActionsPadding);
        Assert.Null(dialogTheme.BarrierColor);
        Assert.Null(dialogTheme.InsetPadding);
        Assert.Null(dialogTheme.ClipBehavior);
        Assert.Null(dialogThemeData.Constraints);
    }

    [DebugOnlyFact(DisplayName = "Default DialogThemeData debugFillProperties")]
    public void DefaultDialogThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DialogThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "DialogThemeData implements debugFillProperties")]
    public void DialogThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DialogThemeData(
            BackgroundColor: new Color(0xff123456),
            Elevation: 8.0,
            ShadowColor: new Color(0xff000001),
            SurfaceTintColor: new Color(0xff000002),
            Shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(20.5))),
            Alignment: Alignment.BottomLeft,
            IconColor: new Color(0xff654321),
            TitleTextStyle: new TextStyle(Color: new Color(0xffffffff)),
            ContentTextStyle: new TextStyle(Color: new Color(0xff000000)),
            ActionsPadding: EdgeInsets.All(8.0),
            BarrierColor: new Color(0xff000005),
            InsetPadding: EdgeInsets.All(20.0),
            ClipBehavior: Clip.AntiAlias).DebugFillProperties(
            builder);
        List<string> description = DescriptionOf(builder);
        Assert.Equal(
            new string[]
            {
                $"backgroundColor: {new Color(0xff123456)}",
                "elevation: 8.0",
                $"shadowColor: {new Color(0xff000001)}",
                $"surfaceTintColor: {new Color(0xff000002)}",
                "shape: BeveledRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(20.5))",
                "alignment: Alignment.bottomLeft",
                $"iconColor: {new Color(0xff654321)}",
                $"titleTextStyle: TextStyle(inherit: true, color: {new Color(0xffffffff)})",
                $"contentTextStyle: TextStyle(inherit: true, color: {new Color(0xff000000)})",
                "actionsPadding: EdgeInsets.all(8.0)",
                $"barrierColor: {new Color(0xff000005)}",
                "insetPadding: EdgeInsets.all(20.0)",
                "clipBehavior: Clip.antiAlias",
            },
            description);
    }

    [Fact(DisplayName = "Local DialogThemeData overrides dialog defaults")]
    public void LocalDialogThemeDataOverridesDialogDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeBackgroundColor = new Color(0xff123456);
        const double themeElevation = 8.0;
        var themeShadowColor = new Color(0xff000001);
        var themeSurfaceTintColor = new Color(0xff000002);
        var themeShape = new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(20.5)));
        AlignmentGeometry themeAlignment = Alignment.BottomLeft;
        var themeIconColor = new Color(0xff654321);
        var themeTitleTextStyle = new TextStyle(Color: new Color(0xffffffff));
        var themeContentTextStyle = new TextStyle(Color: new Color(0xff000000));
        EdgeInsetsGeometry themeActionsPadding = EdgeInsets.All(8.0);
        var themeBarrierColor = new Color(0xff000005);
        var themeInsetPadding = EdgeInsets.All(30.0);
        Clip themeClipBehavior = Clip.AntiAlias;
        var dialog = new AlertDialog(
            title: new Text("Title"),
            content: new Text("Content"),
            icon: new Icon(Icons.Search),
            actions: [new Icon(Icons.Cancel)]);

        var dialogTheme = new DialogThemeData(
            BackgroundColor: themeBackgroundColor,
            Elevation: themeElevation,
            ShadowColor: themeShadowColor,
            SurfaceTintColor: themeSurfaceTintColor,
            Shape: themeShape,
            Alignment: themeAlignment,
            IconColor: themeIconColor,
            TitleTextStyle: themeTitleTextStyle,
            ContentTextStyle: themeContentTextStyle,
            ActionsPadding: themeActionsPadding,
            BarrierColor: themeBarrierColor,
            InsetPadding: themeInsetPadding,
            ClipBehavior: themeClipBehavior);

        tester.PumpWidget(AppWithDialog(tester, dialog, dialogTheme: dialogTheme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialAlertDialog(tester);
        Assert.Equal(themeBackgroundColor, materialWidget.Color);
        Assert.Equal(themeElevation, materialWidget.Elevation);
        Assert.Equal(themeShadowColor, materialWidget.ShadowColor);
        Assert.Equal(themeSurfaceTintColor, materialWidget.SurfaceTintColor);
        Assert.Equal(themeShape, materialWidget.Shape);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(30.0, bottomLeft.Dx); // 30 is the padding value.
        Assert.Equal(570.0, bottomLeft.Dy); // 600 - 30
        Assert.Equal(themeIconColor, GetIconRenderObject(tester, Icons.Search).Text.Style?.Color);
        Assert.Equal(themeTitleTextStyle.Color, GetTextRenderObject(tester, "Title").Text.Style?.Color);
        Assert.Equal(themeContentTextStyle.Color, GetTextRenderObject(tester, "Content").Text.Style?.Color);
        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(themeBarrierColor, modalBarrier.Color);

        Finder findPadding = Find.Ancestor(of: Find.ByIcon(Icons.Cancel), matching: Find.ByType<Padding>()).First;
        Padding padding = tester.Widget<Padding>(findPadding);
        Assert.Equal(themeActionsPadding, padding.Insets);
    }

    [Fact(DisplayName = "Local DialogThemeData overrides global dialogTheme")]
    public void LocalDialogThemeDataOverridesGlobalDialogTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeBackgroundColor = new Color(0xff123456);
        const double themeElevation = 8.0;
        var themeShadowColor = new Color(0xff000001);
        var themeSurfaceTintColor = new Color(0xff000002);
        var themeShape = new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(20.5)));
        AlignmentGeometry themeAlignment = Alignment.BottomLeft;
        var themeIconColor = new Color(0xff654321);
        var themeTitleTextStyle = new TextStyle(Color: new Color(0xffffffff));
        var themeContentTextStyle = new TextStyle(Color: new Color(0xff000000));
        EdgeInsetsGeometry themeActionsPadding = EdgeInsets.All(8.0);
        var themeBarrierColor = new Color(0xff000005);
        var themeInsetPadding = EdgeInsets.All(30.0);
        Clip themeClipBehavior = Clip.AntiAlias;

        var globalBackgroundColor = new Color(0xff654321);
        const double globalElevation = 7.0;
        var globalShadowColor = new Color(0xff200001);
        var globalSurfaceTintColor = new Color(0xff222002);
        var globalShape = new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(25.5)));
        AlignmentGeometry globalAlignment = Alignment.CenterRight;
        var globalIconColor = new Color(0xff666666);
        var globalTitleTextStyle = new TextStyle(Color: new Color(0xff000000));
        var globalContentTextStyle = new TextStyle(Color: new Color(0xffdddddd));
        EdgeInsetsGeometry globalActionsPadding = EdgeInsets.All(18.0);
        var globalBarrierColor = new Color(0xff111115);
        var globalInsetPadding = EdgeInsets.All(35.0);
        Clip globalClipBehavior = Clip.HardEdge;
        var dialog = new AlertDialog(
            title: new Text("Title"),
            content: new Text("Content"),
            icon: new Icon(Icons.Search),
            actions: [new Icon(Icons.Cancel)]);

        var dialogTheme = new DialogThemeData(
            BackgroundColor: themeBackgroundColor,
            Elevation: themeElevation,
            ShadowColor: themeShadowColor,
            SurfaceTintColor: themeSurfaceTintColor,
            Shape: themeShape,
            Alignment: themeAlignment,
            IconColor: themeIconColor,
            TitleTextStyle: themeTitleTextStyle,
            ContentTextStyle: themeContentTextStyle,
            ActionsPadding: themeActionsPadding,
            BarrierColor: themeBarrierColor,
            InsetPadding: themeInsetPadding,
            ClipBehavior: themeClipBehavior);

        var globalDialogTheme = new DialogThemeData(
            BackgroundColor: globalBackgroundColor,
            Elevation: globalElevation,
            ShadowColor: globalShadowColor,
            SurfaceTintColor: globalSurfaceTintColor,
            Shape: globalShape,
            Alignment: globalAlignment,
            IconColor: globalIconColor,
            TitleTextStyle: globalTitleTextStyle,
            ContentTextStyle: globalContentTextStyle,
            ActionsPadding: globalActionsPadding,
            BarrierColor: globalBarrierColor,
            InsetPadding: globalInsetPadding,
            ClipBehavior: globalClipBehavior);

        tester.PumpWidget(AppWithDialog(
            tester,
            dialog,
            dialogTheme: dialogTheme,
            theme: new ThemeData(dialogTheme: globalDialogTheme)));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialAlertDialog(tester);
        Assert.Equal(themeBackgroundColor, materialWidget.Color);
        Assert.Equal(themeElevation, materialWidget.Elevation);
        Assert.Equal(themeShadowColor, materialWidget.ShadowColor);
        Assert.Equal(themeSurfaceTintColor, materialWidget.SurfaceTintColor);
        Assert.Equal(themeShape, materialWidget.Shape);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(30.0, bottomLeft.Dx); // 30 is the padding value.
        Assert.Equal(570.0, bottomLeft.Dy); // 600 - 30
        Assert.Equal(themeIconColor, GetIconRenderObject(tester, Icons.Search).Text.Style?.Color);
        Assert.Equal(themeTitleTextStyle.Color, GetTextRenderObject(tester, "Title").Text.Style?.Color);
        Assert.Equal(themeContentTextStyle.Color, GetTextRenderObject(tester, "Content").Text.Style?.Color);
        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(themeBarrierColor, modalBarrier.Color);

        Finder findPadding = Find.Ancestor(of: Find.ByIcon(Icons.Cancel), matching: Find.ByType<Padding>()).First;
        Padding padding = tester.Widget<Padding>(findPadding);
        Assert.Equal(themeActionsPadding, padding.Insets);
    }

    [Fact(DisplayName = "Dialog background color")]
    public void DialogBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color customColor = MaterialColors.Pink;
        var dialog = new AlertDialog(title: new Text("Title"), actions: []);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(BackgroundColor: customColor));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialAlertDialog(tester);
        Assert.Equal(customColor, materialWidget.Color);
    }

    [Fact(DisplayName = "Custom dialog elevation")]
    public void CustomDialogElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double customElevation = 12.0;
        var shadowColor = new Color(0xFF000001);
        var surfaceTintColor = new Color(0xFF000002);
        var dialog = new AlertDialog(title: new Text("Title"), actions: []);
        var theme = new ThemeData(
            dialogTheme: new DialogThemeData(
                Elevation: customElevation,
                ShadowColor: shadowColor,
                SurfaceTintColor: surfaceTintColor));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialAlertDialog(tester);
        Assert.Equal(customElevation, materialWidget.Elevation);
        Assert.Equal(shadowColor, materialWidget.ShadowColor);
        Assert.Equal(surfaceTintColor, materialWidget.SurfaceTintColor);
    }

    [Fact(DisplayName = "Custom dialog shape")]
    public void CustomDialogShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var customBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0)));
        var dialog = new AlertDialog(title: new Text("Title"), actions: []);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(Shape: customBorder));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialAlertDialog(tester);
        Assert.Equal(customBorder, materialWidget.Shape);
    }

    [Fact(DisplayName = "Custom dialog alignment")]
    public void CustomDialogAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: new Text("Title"), actions: []);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(Alignment: Alignment.BottomLeft));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(40.0, bottomLeft.Dx);
        Assert.Equal(576.0, bottomLeft.Dy);
    }

    [Fact(DisplayName = "Material3 - Dialog alignment takes priority over theme")]
    public void Material3DialogAlignmentTakesPriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: new Text("Title"), actions: [], alignment: Alignment.TopRight);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(Alignment: Alignment.BottomLeft));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(480.0, bottomLeft.Dx);
        Assert.Equal(124.0, bottomLeft.Dy);
    }

    [Fact(DisplayName = "Material2 - Dialog alignment takes priority over theme")]
    public void Material2DialogAlignmentTakesPriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new AlertDialog(title: new Text("Title"), actions: [], alignment: Alignment.TopRight);
        var theme = new ThemeData(
            useMaterial3: false,
            dialogTheme: new DialogThemeData(Alignment: Alignment.BottomLeft));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Offset bottomLeft = tester.GetBottomLeft(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(480.0, bottomLeft.Dx);
        Assert.Equal(104.0, bottomLeft.Dy);
    }

    [Fact(DisplayName = "Custom Icon Color - Constructor Param - highest preference")]
    public void CustomIconColorConstructorParamHighestPreference()
    {
        using FrameworkDartTester tester = CreateTester();
        Color iconColor = MaterialColors.Pink;
        Color dialogThemeColor = MaterialColors.Green;
        Color iconThemeColor = MaterialColors.Yellow;
        var theme = new ThemeData(
            iconTheme: new IconThemeData(Color: iconThemeColor),
            dialogTheme: new DialogThemeData(IconColor: dialogThemeColor));
        var dialog = new AlertDialog(icon: new Icon(Icons.AcUnit), iconColor: iconColor, actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // first is Text('X')
        RichText text = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(iconColor, text.Text.Style!.Color);
    }

    [Fact(DisplayName = "Custom Icon Color - Dialog Theme - preference over Theme")]
    public void CustomIconColorDialogThemePreferenceOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dialogThemeColor = MaterialColors.Green;
        Color iconThemeColor = MaterialColors.Yellow;
        var theme = new ThemeData(
            iconTheme: new IconThemeData(Color: iconThemeColor),
            dialogTheme: new DialogThemeData(IconColor: dialogThemeColor));
        var dialog = new AlertDialog(icon: new Icon(Icons.AcUnit), actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // first is Text('X')
        RichText text = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(dialogThemeColor, text.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material3 - Custom Icon Color - Theme - lowest preference")]
    public void Material3CustomIconColorThemeLowestPreference()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        var dialog = new AlertDialog(icon: new Icon(Icons.AcUnit), actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // first is Text('X')
        RichText text = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(theme.ColorScheme.Secondary, text.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material2 - Custom Icon Color - Theme - lowest preference")]
    public void Material2CustomIconColorThemeLowestPreference()
    {
        using FrameworkDartTester tester = CreateTester();
        Color iconThemeColor = MaterialColors.Yellow;
        var theme = new ThemeData(useMaterial3: false, iconTheme: new IconThemeData(Color: iconThemeColor));
        var dialog = new AlertDialog(icon: new Icon(Icons.AcUnit), actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // first is Text('X')
        RichText text = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(iconThemeColor, text.Text.Style!.Color);
    }

    [Fact(DisplayName = "Custom Title Text Style - Constructor Param")]
    public void CustomTitleTextStyleConstructorParam()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(title: new Text(titleText), titleTextStyle: titleTextStyle, actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle, title.Text.Style);
    }

    [Fact(DisplayName = "Custom Title Text Style - Dialog Theme")]
    public void CustomTitleTextStyleDialogTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(title: new Text(titleText), actions: []);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(TitleTextStyle: titleTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle, title.Text.Style);
    }

    [Fact(DisplayName = "Material3 - Custom Title Text Style - Theme")]
    public void Material3CustomTitleTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(title: new Text(titleText));
        var theme = new ThemeData(textTheme: new TextTheme(headlineSmall: titleTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material2 - Custom Title Text Style - Theme")]
    public void Material2CustomTitleTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(title: new Text(titleText));
        var theme = new ThemeData(useMaterial3: false, textTheme: new TextTheme(titleLarge: titleTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
    }

    [Fact(DisplayName = "Simple Dialog - Custom Title Text Style - Constructor Param")]
    public void SimpleDialogCustomTitleTextStyleConstructorParam()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new SimpleDialog(title: new Text(titleText), titleTextStyle: titleTextStyle);

        tester.PumpWidget(AppWithDialog(tester, dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle, title.Text.Style);
    }

    [Fact(DisplayName = "Simple Dialog - Custom Title Text Style - Dialog Theme")]
    public void SimpleDialogCustomTitleTextStyleDialogTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new SimpleDialog(title: new Text(titleText));
        var theme = new ThemeData(dialogTheme: new DialogThemeData(TitleTextStyle: titleTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle, title.Text.Style);
    }

    [Fact(DisplayName = "Simple Dialog - Custom Title Text Style - Theme")]
    public void SimpleDialogCustomTitleTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string titleText = "Title";
        var titleTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new SimpleDialog(title: new Text(titleText));
        var theme = new ThemeData(textTheme: new TextTheme(titleLarge: titleTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph title = GetTextRenderObject(tester, titleText);
        Assert.Equal(titleTextStyle.Color, title.Text.Style!.Color);
    }

    [Fact(DisplayName = "Custom Content Text Style - Constructor Param")]
    public void CustomContentTextStyleConstructorParam()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(
            content: new Text(contentText),
            contentTextStyle: contentTextStyle,
            actions: []);

        tester.PumpWidget(AppWithDialog(tester, dialog));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObject(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);
    }

    [Fact(DisplayName = "Custom Content Text Style - Dialog Theme")]
    public void CustomContentTextStyleDialogTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(content: new Text(contentText), actions: []);
        var theme = new ThemeData(dialogTheme: new DialogThemeData(ContentTextStyle: contentTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObject(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);
    }

    [Fact(DisplayName = "Material3 - Custom Content Text Style - Theme")]
    public void Material3CustomContentTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(content: new Text(contentText));
        var theme = new ThemeData(textTheme: new TextTheme(bodyMedium: contentTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObject(tester, contentText);
        Assert.Equal(contentTextStyle.Color, content.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material2 - Custom Content Text Style - Theme")]
    public void Material2CustomContentTextStyleTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        const string contentText = "Content";
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var dialog = new AlertDialog(content: new Text(contentText));
        var theme = new ThemeData(useMaterial3: false, textTheme: new TextTheme(titleMedium: contentTextStyle));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        RenderParagraph content = GetTextRenderObject(tester, contentText);
        Assert.Equal(contentTextStyle.Color, content.Text.Style!.Color);
    }

    [Fact(DisplayName = "Custom barrierColor - Theme")]
    public void CustomBarrierColorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color barrierColor = MaterialColors.Blue;
        var dialog = new SimpleDialog();
        var theme = new ThemeData(dialogTheme: new DialogThemeData(BarrierColor: barrierColor));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(barrierColor, modalBarrier.Color);
    }

    [Fact(DisplayName = "DialogTheme.insetPadding updates Dialog insetPadding")]
    public void DialogThemeInsetPaddingUpdatesDialogInsetPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        // The default testing screen (800, 600)
        var screenRect = Rect.FromLTRB(0.0, 0.0, 800.0, 600.0);
        var dialogTheme = new DialogThemeData(InsetPadding: EdgeInsets.FromLTRB(10, 15, 20, 25));
        var dialog = new Dialog(child: new Placeholder());

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: new ThemeData(dialogTheme: dialogTheme)));
        tester.Tap(Find.Text("X"));
        tester.Pump();

        Assert.Equal(
            Rect.FromLTRB(
                screenRect.Left + dialogTheme.InsetPadding!.Value.Left,
                screenRect.Top + dialogTheme.InsetPadding!.Value.Top,
                screenRect.Right - dialogTheme.InsetPadding!.Value.Right,
                screenRect.Bottom - dialogTheme.InsetPadding!.Value.Bottom),
            tester.GetRect(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "DialogTheme.clipBehavior updates the dialogs clip behavior")]
    public void DialogThemeClipBehaviorUpdatesTheDialogsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialogTheme = new DialogThemeData(ClipBehavior: Clip.HardEdge);
        var dialog = new Dialog(child: new Placeholder());

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: new ThemeData(dialogTheme: dialogTheme)));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialDialog(tester);
        Assert.Equal(dialogTheme.ClipBehavior, materialWidget.ClipBehavior);
    }

    [Fact(DisplayName = "Dialog.clipBehavior takes priority over theme")]
    public void DialogClipBehaviorTakesPriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new Dialog(clipBehavior: Clip.AntiAlias, child: new Placeholder());
        var theme = new ThemeData(dialogTheme: new DialogThemeData(ClipBehavior: Clip.HardEdge));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialDialog(tester);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
    }

    [Fact(DisplayName = "Material2 - Dialog.clipBehavior takes priority over theme")]
    public void Material2DialogClipBehaviorTakesPriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var dialog = new Dialog(clipBehavior: Clip.AntiAlias, child: new Placeholder());
        var theme = new ThemeData(
            useMaterial3: false,
            dialogTheme: new DialogThemeData(ClipBehavior: Clip.HardEdge));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: theme));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        Material.Material materialWidget = GetMaterialDialog(tester);
        Assert.Equal(Clip.AntiAlias, materialWidget.ClipBehavior);
    }

    [Fact(DisplayName = "DialogThemeData.constraints is respected if Dialog.constraints is null")]
    public void DialogThemeDataConstraintsIsRespectedIfDialogConstraintsIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeConstraints = new BoxConstraints(MaxWidth: 500, MaxHeight: 500);
        var dialogTheme = new DialogThemeData(Alignment: Alignment.Center, Constraints: themeConstraints);

        var dialog = new Dialog(child: SizedBox.Expand(child: new Container(color: MaterialColors.Amber)));

        tester.PumpWidget(AppWithDialog(tester, dialog, theme: new ThemeData(dialogTheme: dialogTheme)));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Verify that the dialog respects the constraints from the theme
        Finder dialogFinder = Find.ByType<Container>();
        RenderBox renderBox = tester.RenderObject<RenderBox>(dialogFinder);

        Assert.Equal(themeConstraints.MaxWidth, renderBox.Constraints.MaxWidth);
        Assert.Equal(themeConstraints.MaxHeight, renderBox.Constraints.MaxHeight);
    }
}
