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

// Dart parity source: material_ui/test/drawer_theme_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DrawerThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "copyWith, ==, hashCode basics")]
    public void CopyWithHashCodeBasics()
    {
        Assert.Equal(new DrawerThemeData().CopyWith(), new DrawerThemeData());
        Assert.Equal(new DrawerThemeData().CopyWith().GetHashCode(), new DrawerThemeData().GetHashCode());
    }

    [Fact(DisplayName = "DrawerThemeData lerp special cases")]
    public void DrawerThemeDataLerpSpecialCases()
    {
        Assert.Null(DrawerThemeData.Lerp(null, null, 0));
        var data = new DrawerThemeData();
        Assert.True(ReferenceEquals(DrawerThemeData.Lerp(data, data, 0.5), data));
    }

    [DebugOnlyFact(DisplayName = "Default debugFillProperties")]
    public void DefaultDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DrawerThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "Custom debugFillProperties")]
    public void CustomDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DrawerThemeData(
            BackgroundColor: new Color(0x00000099),
            ScrimColor: new Color(0x00000098),
            Elevation: 5.0,
            ShadowColor: new Color(0x00000097),
            SurfaceTintColor: new Color(0x00000096),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            Width: 200.0,
            ClipBehavior: Clip.HardEdge).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                $"backgroundColor: {new Color(0x00000099)}",
                $"scrimColor: {new Color(0x00000098)}",
                "elevation: 5.0",
                $"shadowColor: {new Color(0x00000097)}",
                $"surfaceTintColor: {new Color(0x00000096)}",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(2.0))",
                "width: 200.0",
                "clipBehavior: Clip.hardEdge"
             },
            description);
    }

    [Fact(DisplayName =
        "Material2 - Default values are used when no Drawer or DrawerThemeData properties are specified")]
    public void Material2DefaultValuesAreUsedWhenNoDrawerOrDrawerThemeDataPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(key: scaffoldKey, drawer: new Drawer())));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.Null(DrawerMaterial(tester).Color);
        Assert.Equal(16.0, DrawerMaterial(tester).Elevation);
        Assert.Equal(theme.ShadowColor, DrawerMaterial(tester).ShadowColor);
        Assert.Null(DrawerMaterial(tester).SurfaceTintColor);
        Assert.Null(DrawerMaterial(tester).Shape);
        Assert.Equal(MaterialColors.Black54, Scrim(tester).Color);
        Assert.Equal(304.0, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(Clip.None, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName =
        "Material3 - Default values are used when no Drawer or DrawerThemeData properties are specified")]
    public void Material3DefaultValuesAreUsedWhenNoDrawerOrDrawerThemeDataPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(key: scaffoldKey, drawer: new Drawer())));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, DrawerMaterial(tester).Color);
        Assert.Equal(1.0, DrawerMaterial(tester).Elevation);
        Assert.Equal(MaterialColors.Transparent, DrawerMaterial(tester).ShadowColor);
        Assert.Equal(MaterialColors.Transparent, DrawerMaterial(tester).SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Horizontal(right: Radius.Circular(16.0))),
            DrawerMaterial(tester).Shape);
        Assert.Equal(theme.ColorScheme.Scrim.WithAlpha(0x52), Scrim(tester).Color);
        Assert.Equal(304.0, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(Clip.HardEdge, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName =
        "Material2 - Default values are used when no Drawer or DrawerThemeData properties are specified in end drawer")]
    public void Material2DefaultValuesAreUsedWhenNoDrawerOrDrawerThemeDataPropertiesAreSpecifiedInEndDrawe()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(key: scaffoldKey, endDrawer: new Drawer())));
        scaffoldKey.CurrentState!.OpenEndDrawer();
        tester.PumpAndSettle();

        Assert.Null(DrawerMaterial(tester).Color);
        Assert.Equal(16.0, DrawerMaterial(tester).Elevation);
        Assert.Equal(theme.ShadowColor, DrawerMaterial(tester).ShadowColor);
        Assert.Null(DrawerMaterial(tester).SurfaceTintColor);
        Assert.Null(DrawerMaterial(tester).Shape);
        Assert.Equal(MaterialColors.Black54, Scrim(tester).Color);
        Assert.Equal(304.0, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(Clip.None, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName =
        "Material3 - Default values are used when no Drawer or DrawerThemeData properties are specified in end drawer")]
    public void Material3DefaultValuesAreUsedWhenNoDrawerOrDrawerThemeDataPropertiesAreSpecifiedInEndDrawe()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(key: scaffoldKey, endDrawer: new Drawer())));
        scaffoldKey.CurrentState!.OpenEndDrawer();
        tester.PumpAndSettle();

        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, DrawerMaterial(tester).Color);
        Assert.Equal(1.0, DrawerMaterial(tester).Elevation);
        Assert.Equal(MaterialColors.Transparent, DrawerMaterial(tester).ShadowColor);
        Assert.Equal(MaterialColors.Transparent, DrawerMaterial(tester).SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Horizontal(left: Radius.Circular(16.0))),
            DrawerMaterial(tester).Shape);
        Assert.Equal(theme.ColorScheme.Scrim.WithAlpha(0x52), Scrim(tester).Color);
        Assert.Equal(304.0, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(Clip.HardEdge, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName = "DrawerThemeData values are used when no Drawer properties are specified")]
    public void DrawerThemeDataValuesAreUsedWhenNoDrawerPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var scrimColor = new Color(0x00000002);
        double elevation = 7.0;
        var shadowColor = new Color(0x00000003);
        var surfaceTintColor = new Color(0x00000004);
        var shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0)));
        double width = 200.0;
        Clip clipBehavior = Clip.AntiAlias;

        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(drawerTheme: new DrawerThemeData(
                BackgroundColor: backgroundColor,
                ScrimColor: scrimColor,
                Elevation: elevation,
                ShadowColor: shadowColor,
                SurfaceTintColor: surfaceTintColor,
                Shape: shape,
                Width: width,
                ClipBehavior: clipBehavior)),
            home: new Scaffold(key: scaffoldKey, drawer: new Drawer())));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.Equal(backgroundColor, DrawerMaterial(tester).Color);
        Assert.Equal(elevation, DrawerMaterial(tester).Elevation);
        Assert.Equal(shadowColor, DrawerMaterial(tester).ShadowColor);
        Assert.Equal(surfaceTintColor, DrawerMaterial(tester).SurfaceTintColor);
        Assert.Equal(shape, DrawerMaterial(tester).Shape);
        Assert.Equal(scrimColor, Scrim(tester).Color);
        Assert.Equal(width, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(clipBehavior, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName = "Drawer values take priority over DrawerThemeData values when both properties are specified")]
    public void DrawerValuesTakePriorityOverDrawerThemeDataValuesWhenBothPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var scrimColor = new Color(0x00000002);
        double elevation = 7.0;
        var shadowColor = new Color(0x00000003);
        var surfaceTintColor = new Color(0x00000004);
        var shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0)));
        double width = 200.0;
        Clip clipBehavior = Clip.AntiAlias;

        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(drawerTheme: new DrawerThemeData(
                BackgroundColor: new Color(0x00000005),
                ScrimColor: new Color(0x00000006),
                Elevation: 13.0,
                Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(29.0))),
                Width: 400.0,
                ClipBehavior: Clip.AntiAliasWithSaveLayer)),
            home: new Scaffold(
                key: scaffoldKey,
                drawerScrimColor: scrimColor,
                drawer: new Drawer(
                    backgroundColor: backgroundColor,
                    elevation: elevation,
                    shadowColor: shadowColor,
                    surfaceTintColor: surfaceTintColor,
                    shape: shape,
                    width: width,
                    clipBehavior: clipBehavior))));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.Equal(backgroundColor, DrawerMaterial(tester).Color);
        Assert.Equal(elevation, DrawerMaterial(tester).Elevation);
        Assert.Equal(shadowColor, DrawerMaterial(tester).ShadowColor);
        Assert.Equal(surfaceTintColor, DrawerMaterial(tester).SurfaceTintColor);
        Assert.Equal(shape, DrawerMaterial(tester).Shape);
        Assert.Equal(scrimColor, Scrim(tester).Color);
        Assert.Equal(width, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(clipBehavior, DrawerMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName =
        "DrawerTheme values take priority over ThemeData.drawerTheme values when both properties are specified")]
    public void DrawerThemeValuesTakePriorityOverThemeDataDrawerThemeValuesWhenBothPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var scrimColor = new Color(0x00000002);
        double elevation = 7.0;
        var shadowColor = new Color(0x00000003);
        var surfaceTintColor = new Color(0x00000004);
        var shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0)));
        double width = 200.0;
        Clip clipBehavior = Clip.AntiAlias;

        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(drawerTheme: new DrawerThemeData(
                BackgroundColor: new Color(0x00000005),
                ScrimColor: new Color(0x00000006),
                Elevation: 13.0,
                ShadowColor: new Color(0x00000007),
                SurfaceTintColor: new Color(0x00000007),
                Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(29.0))),
                Width: 400.0,
                ClipBehavior: Clip.AntiAliasWithSaveLayer)),
            home: new DrawerTheme(
                data: new DrawerThemeData(
                    BackgroundColor: backgroundColor,
                    ScrimColor: scrimColor,
                    Elevation: elevation,
                    ShadowColor: shadowColor,
                    SurfaceTintColor: surfaceTintColor,
                    Shape: shape,
                    Width: width,
                    ClipBehavior: clipBehavior),
                child: new Scaffold(key: scaffoldKey, drawer: new Drawer()))));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();

        Assert.Equal(backgroundColor, DrawerMaterial(tester).Color);
        Assert.Equal(elevation, DrawerMaterial(tester).Elevation);
        Assert.Equal(shadowColor, DrawerMaterial(tester).ShadowColor);
        Assert.Equal(surfaceTintColor, DrawerMaterial(tester).SurfaceTintColor);
        Assert.Equal(shape, DrawerMaterial(tester).Shape);
        Assert.Equal(scrimColor, Scrim(tester).Color);
        Assert.Equal(width, DrawerRenderBox(tester).Size.Width);
        Assert.Equal(clipBehavior, DrawerMaterial(tester).ClipBehavior);
    }

    private static Material.Material DrawerMaterial(FrameworkDartTester tester)
    {
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<Drawer>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static ColoredBox Scrim(FrameworkDartTester tester)
    {
        return tester.Widget<ColoredBox>(Find.Descendant(
            of: Find.Descendant(
                of: Find.ByType<DrawerController>(),
                matching: Find.ByWidgetPredicate(widget =>
                {
                    return widget is Semantics semantics && semantics.Properties.Label == "Dismiss";
                })),
            matching: Find.ByType<ColoredBox>()));
    }

    private static RenderBox DrawerRenderBox(FrameworkDartTester tester)
    {
        return tester.RenderObject<RenderBox>(Find.ByType<Drawer>());
    }
}
