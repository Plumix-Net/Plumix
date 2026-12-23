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

// Dart parity source: material_ui/test/navigation_drawer_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationDrawerThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "NavigationDrawerThemeData copyWith, ==, hashCode, basics")]
    public void NavigationDrawerThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new NavigationDrawerThemeData().CopyWith(), new NavigationDrawerThemeData());
        Assert.Equal(
            new NavigationDrawerThemeData().CopyWith().GetHashCode(),
            new NavigationDrawerThemeData().GetHashCode());
    }

    [Fact(DisplayName = "NavigationDrawerThemeData lerp special cases")]
    public void NavigationDrawerThemeDataLerpSpecialCases()
    {
        Assert.Null(NavigationDrawerThemeData.Lerp(null, null, 0));
        var data = new NavigationDrawerThemeData();
        Assert.True(ReferenceEquals(NavigationDrawerThemeData.Lerp(data, data, 0.5), data));
    }

    [DebugOnlyFact(DisplayName = "Default debugFillProperties")]
    public void DefaultDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationDrawerThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "NavigationDrawerThemeData implements debugFillProperties")]
    public void NavigationDrawerThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationDrawerThemeData(
            TileHeight: 50,
            BackgroundColor: new Color(0x00000099),
            Elevation: 5.0,
            ShadowColor: new Color(0x00000098),
            SurfaceTintColor: new Color(0x00000097),
            IndicatorColor: new Color(0x00000096),
            IndicatorShape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            IndicatorSize: new Size(10, 10),
            LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
            IconTheme: new WidgetStatePropertyAll<IconThemeData?>(
                new IconThemeData(Color: new Color(0x00000095)))).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            [
                "tileHeight: 50.0",
                $"backgroundColor: {new Color(0x00000099)}",
                "elevation: 5.0",
                $"shadowColor: {new Color(0x00000098)}",
                $"surfaceTintColor: {new Color(0x00000097)}",
                $"indicatorColor: {new Color(0x00000096)}",
                "indicatorShape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), "
                    + "BorderRadius.circular(2.0))",
                "indicatorSize: Size(10.0, 10.0)",
                "labelTextStyle: WidgetStatePropertyAll(TextStyle(inherit: true, size: 7.0))",
                $"iconTheme: WidgetStatePropertyAll(IconThemeData#00000(color: {new Color(0x00000095)}))"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "NavigationDrawerThemeData values are used when no NavigationDrawer properties are specified")]
    public void NavigationDrawerThemeDataValuesAreUsedWhenNoNavigationDrawerPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var navigationDrawerTheme = new NavigationDrawerThemeData(
            BackgroundColor: new Color(0x00000001),
            Elevation: 7.0,
            ShadowColor: new Color(0x00000002),
            SurfaceTintColor: new Color(0x00000003),
            IndicatorColor: new Color(0x00000004),
            IndicatorShape: new RoundedRectangleBorder(
                borderRadius: BorderRadius.Only(topRight: Radius.Circular(16.0))),
            LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
            IconTheme: new WidgetStatePropertyAll<IconThemeData?>(new IconThemeData(Color: new Color(0x00000005))));

        tester.PumpWidget(BuildWidget(
            scaffoldKey,
            new NavigationDrawer(
                children: [
                    new Text("Headline"),
                    new NavigationDrawerDestination(icon: new Icon(Icons.AcUnit), label: new Text("AC")),
                    new NavigationDrawerDestination(icon: new Icon(Icons.AccessAlarm), label: new Text("Alarm"))
                ],
                onDestinationSelected: _ => { }),
            theme: new ThemeData(navigationDrawerTheme: navigationDrawerTheme)));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test drawer Material.
        Assert.Equal(navigationDrawerTheme.BackgroundColor, GetMaterial(tester).Color);
        Assert.Equal(navigationDrawerTheme.SurfaceTintColor, GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(navigationDrawerTheme.ShadowColor, GetMaterial(tester).ShadowColor);
        Assert.Equal(7.0, GetMaterial(tester).Elevation);
        // Test indicator decoration.
        Assert.Equal(navigationDrawerTheme.IndicatorColor, GetIndicatorDecoration(tester)?.Color);
        Assert.Equal(navigationDrawerTheme.IndicatorShape, GetIndicatorDecoration(tester)?.Shape);
        // Test icon.
        Assert.Equal(
            navigationDrawerTheme.IconTheme?.Resolve(new HashSet<WidgetState>())?.Color,
            IconStyle(tester, Icons.AcUnit)?.Color);
        Assert.Equal(
            navigationDrawerTheme.IconTheme?.Resolve(new HashSet<WidgetState>())?.Color,
            IconStyle(tester, Icons.AccessAlarm)?.Color);
        // Test label.
        Assert.Equal(
            navigationDrawerTheme.LabelTextStyle?.Resolve(new HashSet<WidgetState>()),
            LabelStyle(tester, "AC"));
        Assert.Equal(
            navigationDrawerTheme.LabelTextStyle?.Resolve(new HashSet<WidgetState>()),
            LabelStyle(tester, "Alarm"));
    }

    [Fact(DisplayName =
        "NavigationDrawer values take priority over NavigationDrawerThemeData values when both properties are "
        + "specified")]
    public void NavigationDrawerValuesTakePriorityOverNavigationDrawerThemeDataValuesWhenBothPropertiesAre()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var navigationDrawerTheme = new NavigationDrawerThemeData(
            BackgroundColor: new Color(0x00000001),
            Elevation: 7.0,
            ShadowColor: new Color(0x00000002),
            SurfaceTintColor: new Color(0x00000003),
            IndicatorColor: new Color(0x00000004),
            IndicatorShape: new RoundedRectangleBorder(
                borderRadius: BorderRadius.Only(topRight: Radius.Circular(16.0))),
            LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
            IconTheme: new WidgetStatePropertyAll<IconThemeData?>(new IconThemeData(Color: new Color(0x00000005))));
        var backgroundColor = new Color(0x00000009);
        double elevation = 14.0;
        var shadowColor = new Color(0x00000008);
        var surfaceTintColor = new Color(0x00000007);
        var indicatorShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(32.0)));
        var indicatorColor = new Color(0x00000006);

        tester.PumpWidget(BuildWidget(
            scaffoldKey,
            new NavigationDrawer(
                backgroundColor: backgroundColor,
                elevation: elevation,
                shadowColor: shadowColor,
                surfaceTintColor: surfaceTintColor,
                indicatorShape: indicatorShape,
                indicatorColor: indicatorColor,
                children: [
                    new Text("Headline"),
                    new NavigationDrawerDestination(icon: new Icon(Icons.AcUnit), label: new Text("AC")),
                    new NavigationDrawerDestination(icon: new Icon(Icons.AccessAlarm), label: new Text("Alarm"))
                ],
                onDestinationSelected: _ => { }),
            theme: new ThemeData(navigationDrawerTheme: navigationDrawerTheme)));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test drawer Material.
        Assert.Equal(backgroundColor, GetMaterial(tester).Color);
        Assert.Equal(surfaceTintColor, GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(shadowColor, GetMaterial(tester).ShadowColor);
        Assert.Equal(elevation, GetMaterial(tester).Elevation);
        // Test indicator decoration.
        Assert.Equal(indicatorColor, GetIndicatorDecoration(tester)?.Color);
        Assert.Equal(indicatorShape, GetIndicatorDecoration(tester)?.Shape);
    }

    [Fact(DisplayName = "Local NavigationDrawerTheme takes priority over ThemeData.navigationDrawerTheme")]
    public void LocalNavigationDrawerThemeTakesPriorityOverThemeDataNavigationDrawerTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        var backgroundColor = new Color(0x00000009);
        double elevation = 7.0;
        var shadowColor = new Color(0x00000008);
        var surfaceTintColor = new Color(0x00000007);
        var iconColor = new Color(0x00000006);
        var labelStyle = new TextStyle(FontSize: 7.0);
        ShapeBorder indicatorShape = new CircleBorder();
        var indicatorColor = new Color(0x00000005);

        tester.PumpWidget(BuildWidget(
            scaffoldKey,
            new NavigationDrawerTheme(
                data: new NavigationDrawerThemeData(
                    BackgroundColor: backgroundColor,
                    Elevation: elevation,
                    ShadowColor: shadowColor,
                    SurfaceTintColor: surfaceTintColor,
                    IndicatorShape: indicatorShape,
                    IndicatorColor: indicatorColor,
                    LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
                    IconTheme: new WidgetStatePropertyAll<IconThemeData?>(new IconThemeData(Color: iconColor))),
                child: new NavigationDrawer(
                    children: [
                        new Text("Headline"),
                        new NavigationDrawerDestination(icon: new Icon(Icons.AcUnit), label: new Text("AC")),
                        new NavigationDrawerDestination(icon: new Icon(Icons.AccessAlarm), label: new Text("Alarm"))
                    ],
                    onDestinationSelected: _ => { })),
            theme: new ThemeData(navigationDrawerTheme: new NavigationDrawerThemeData(
                BackgroundColor: new Color(0x00000001),
                Elevation: 7.0,
                ShadowColor: new Color(0x00000002),
                SurfaceTintColor: new Color(0x00000003),
                IndicatorColor: new Color(0x00000004),
                IndicatorShape: new RoundedRectangleBorder(
                    borderRadius: BorderRadius.Only(topRight: Radius.Circular(16.0))),
                LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
                IconTheme: new WidgetStatePropertyAll<IconThemeData?>(
                    new IconThemeData(Color: new Color(0x00000005)))))));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Test drawer Material.
        Assert.Equal(backgroundColor, GetMaterial(tester).Color);
        Assert.Equal(surfaceTintColor, GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(shadowColor, GetMaterial(tester).ShadowColor);
        Assert.Equal(elevation, GetMaterial(tester).Elevation);
        // Test indicator decoration.
        Assert.Equal(indicatorColor, GetIndicatorDecoration(tester)?.Color);
        Assert.Equal(indicatorShape, GetIndicatorDecoration(tester)?.Shape);
        // Test icon.
        Assert.Equal(iconColor, IconStyle(tester, Icons.AcUnit)?.Color);
        Assert.Equal(iconColor, IconStyle(tester, Icons.AccessAlarm)?.Color);
        // Test label.
        Assert.Equal(labelStyle, LabelStyle(tester, "AC"));
        Assert.Equal(labelStyle, LabelStyle(tester, "Alarm"));
    }

    private static Widget BuildWidget(GlobalKey<ScaffoldState> scaffoldKey, Widget child, ThemeData? theme = null)
    {
        return new MaterialApp(
            theme: theme,
            home: new Scaffold(key: scaffoldKey, drawer: child, body: new Container()));
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationDrawer>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static ShapeDecoration? GetIndicatorDecoration(FrameworkDartTester tester)
    {
        return ((ShapeDecoration?)tester.FirstWidget<Ink>(Find.Descendant(
            of: Find.ByType<NavigationIndicator>(),
            matching: Find.ByType<Ink>())).Decoration);
    }

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>())).Text.Style;
    }

    private static TextStyle? LabelStyle(FrameworkDartTester tester, string label)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(label),
            matching: Find.ByType<RichText>())).Text.Style;
    }
}
