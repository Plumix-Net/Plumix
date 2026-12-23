using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.NavigationTestHelpers;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/navigation_drawer_test.dart (material_ui 1.11.1).

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationDrawerDartParityTests
{
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);

    private static NavigationDrawerDestination Destination(
        IconData icon,
        string label,
        bool enabled = true,
        Color? backgroundColor = null) => new(
        icon: new Icon(icon),
        label: new Text(label),
        enabled: enabled,
        backgroundColor: backgroundColor);

    private static Widget[] TwoDestinations() =>
    [
        new Text("Headline"),
        Destination(Icons.AcUnit, "AC"),
        Destination(Icons.AccessAlarm, "Alarm"),
    ];

    private static Widget[] Items(int count, string label) =>
        [.. Enumerable.Range(0, count).Select(i => Destination(Icons.AcUnit, $"{label}{i}"))];

    private static Widget BuildWidget(GlobalKey<ScaffoldState> scaffoldKey, Widget child) => new MaterialApp(
        theme: new ThemeData(),
        home: new Scaffold(key: scaffoldKey, drawer: child, body: new Container()));

    private static GlobalKey<ScaffoldState> PumpDrawer(FrameworkDartTester tester, Widget drawer)
    {
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(BuildWidget(scaffoldKey, drawer));
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.Pump();
        tester.Pump(OneSecond);
        return scaffoldKey;
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester) =>
        tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationDrawer>(),
            matching: Find.ByType<Material.Material>()));

    private static ShapeDecoration? Indicator(FrameworkDartTester tester) =>
        (ShapeDecoration?)tester.FirstWidget<Ink>(Find.Descendant(
            of: Find.ByType<NavigationIndicator>(),
            matching: Find.ByType<Ink>())).Decoration;

    [Fact]
    public void NavigationDrawerUpdatesDestinationsWhenTapped()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(3000, 3000));
        int mutatedIndex = -1;
        PumpDrawer(tester, new NavigationDrawer(
            children: TwoDestinations(),
            onDestinationSelected: i => mutatedIndex = i));
        Finds.OneWidget(Find.Text("Headline"));
        tester.Tap(Find.Text("Alarm"));
        Assert.Equal(1, mutatedIndex);
        tester.Tap(Find.Text("AC"));
        Assert.Equal(0, mutatedIndex);
    }

    [Fact]
    public void NavigationDrawerCanUpdateBackgroundColorAndElevation()
    {
        using var tester = new FrameworkDartTester();
        PumpDrawer(tester, new NavigationDrawer(
            backgroundColor: Colors.Yellow,
            elevation: 42.0,
            children: TwoDestinations()));
        Assert.Equal(Colors.Yellow, GetMaterial(tester).Color);
        Assert.Equal(42.0, GetMaterial(tester).Elevation);
    }

    [Fact]
    public void NavigationDrawerDestinationBackgroundColorIsCustomizable()
    {
        using var tester = new FrameworkDartTester();
        PumpDrawer(tester, new NavigationDrawer(
            children:
            [
                Destination(Icons.AcUnit, "AC"),
                Destination(Icons.AccessAlarm, "Alarm", backgroundColor: Colors.Yellow),
            ],
            onDestinationSelected: _ => { }));

        static Finder DestinationInk(string label) => Find.Descendant(
            of: Find.Ancestor(of: Find.Text(label), matching: Find.ByType<NavigationDrawerDestination>()),
            matching: Find.ByType<Ink>());

        // One `Ink` for the indicator.
        Finds.OneWidget(DestinationInk("AC"));
        // One `Ink` for the background color and one for the indicator.
        Finds.NWidgets(DestinationInk("Alarm"), 2);
        var decoration = (BoxDecoration)tester.FirstWidget<Ink>(DestinationInk("Alarm")).Decoration!;
        Assert.Equal(Colors.Yellow, decoration.Color);
    }

    [Fact]
    public void NavigationDrawerUsesProperDefaults()
    {
        using var tester = new FrameworkDartTester();
        ColorScheme colors = new ThemeData().ColorScheme;
        PumpDrawer(tester, new NavigationDrawer(children: TwoDestinations(), onDestinationSelected: _ => { }));
        Assert.Equal(colors.SurfaceContainerLow, GetMaterial(tester).Color);
        Assert.Equal(MaterialColors.Transparent, GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(MaterialColors.Transparent, GetMaterial(tester).ShadowColor);
        Assert.Equal(1, GetMaterial(tester).Elevation);
        Assert.Equal(colors.SecondaryContainer, Indicator(tester)?.Color);
        Assert.Equal(new StadiumBorder(), Indicator(tester)?.Shape);

        void Check(IconData icon, string label, Color color)
        {
            Assert.Equal(color, ((TextSpan)tester.Widget<RichText>(Find.Descendant(
                of: Find.ByIcon(icon),
                matching: Find.ByType<RichText>())).Text).Style?.Color);
            Assert.Equal(color, LabelStyle(tester, label).Color);
            Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByIcon(icon)));
        }

        Check(Icons.AcUnit, "AC", colors.OnSecondaryContainer);
        Check(Icons.AccessAlarm, "Alarm", colors.OnSurfaceVariant);
        Assert.Equal(
            EdgeInsets.Symmetric(horizontal: 12.0),
            tester.Widget<NavigationDrawer>(Find.ByType<NavigationDrawer>()).TilePadding);
    }

    [Fact]
    public void NavigationDrawerIsScrollable()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(500, 300));
        PumpDrawer(tester, new NavigationDrawer(
            children: Items(100, "Label"),
            onDestinationSelected: _ => { }));

        void ExpectVisible(int first, int last)
        {
            for (int i = 0; i < 11; i++)
            {
                Finds.NWidgets(Find.Text($"Label{i}"), i >= first && i <= last ? 1 : 0);
            }
        }

        ExpectVisible(0, 5);
        tester.DragFrom(new Offset(0, 200), new Offset(0.0, -200));
        tester.Pump();
        ExpectVisible(3, 8);
    }

    [Fact]
    public void SafeArea()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(500, 300));
        tester.View.Padding = new ViewPadding(20, 20, 20, 20);
        PumpDrawer(tester, new NavigationDrawer(children: Items(10, "Label"), onDestinationSelected: _ => { }));
        Assert.Equal(
            new Offset(20, 20),
            tester.GetTopLeft(Find.WidgetWithText<NavigationDrawerDestination>("Label0")));
        Assert.Equal(300, tester.GetRect(Find.WidgetWithText<NavigationDrawerDestination>("Label4")).Bottom);
    }

    [Fact]
    public void NavigationDrawerSemantics()
    {
        using var tester = new FrameworkDartTester();
        GlobalKey<ScaffoldState> key = PumpDrawer(tester, new NavigationDrawer(children: TwoDestinations()));

        void Expect(string text, string label, bool selected) =>
            ExpectSemantics(tester.GetSemantics(Find.Text(text)), MatchesSemantics(
                label: label,
                textDirection: TextDirection.Ltr,
                isFocusable: true,
                isSelected: selected,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));

        Expect("AC", "AC\nTab 1 of 2", selected: true);
        Expect("Alarm", "Alarm\nTab 2 of 2", selected: false);
        tester.PumpWidget(BuildWidget(key, new NavigationDrawer(selectedIndex: 1, children: TwoDestinations())));
        Expect("AC", "AC\nTab 1 of 2", selected: false);
        Expect("Alarm", "Alarm\nTab 2 of 2", selected: true);
    }

    [Fact]
    public void NavigationDestinationUpdatesIndicatorColorAndShape()
    {
        using var tester = new FrameworkDartTester();
        var color = new Color(0xff0000ff);
        ShapeBorder shape = new RoundedRectangleBorder();

        void Check(Color expectedColor, ShapeBorder expectedShape)
        {
            Assert.Equal(expectedColor, Indicator(tester)?.Color);
            Assert.Equal(expectedShape, Indicator(tester)?.Shape);
            Assert.Equal(expectedShape, tester.FirstWidget<InkWell>(Find.Descendant(
                of: Find.ByType<NavigationDrawer>(),
                matching: Find.ByType<InkWell>())).CustomBorder);
        }

        GlobalKey<ScaffoldState> key = PumpDrawer(tester, new NavigationDrawer(children: TwoDestinations()));
        Check(new ThemeData().ColorScheme.SecondaryContainer, new StadiumBorder());
        tester.PumpWidget(BuildWidget(key, new NavigationDrawer(
            indicatorColor: color,
            indicatorShape: shape,
            children: TwoDestinations())));
        Check(color, shape);
    }

    [Fact]
    public void DestinationsRespectTheirDisabledState()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(800, 1000));
        int selectedIndex = 0;
        PumpDrawer(tester, new NavigationDrawer(
            children: [.. TwoDestinations(), Destination(Icons.Accessible, "Accessible", enabled: false)],
            onDestinationSelected: i => selectedIndex = i));
        tester.Tap(Find.Text("Alarm"));
        Assert.Equal(1, selectedIndex);
        tester.Tap(Find.Text("Accessible"));
        Assert.Equal(1, selectedIndex);
        tester.PumpAndSettle();
    }

    [Fact]
    public void NavigationDrawerCanDisplayHeaderAndFooter()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(3000, 3000));
        PumpDrawer(tester, new NavigationDrawer(
            header: new DrawerHeader(child: new Center(child: new Column(
                mainAxisAlignment: MainAxisAlignment.Center,
                spacing: 8,
                children: [new Icon(Icons.FlutterDash), new Text("Header")]))),
            footer: new ListTile(
                leading: new Icon(Icons.FlutterDash),
                title: new Text("Footer"),
                trailing: new Icon(Icons.Settings),
                onTap: () => { }),
            children: Items(10, "Item ")));
        Finds.OneWidget(Find.ByType<DrawerHeader>());
        Finds.OneWidget(Find.Text("Header"));
        Finds.NWidgets(Find.ByIcon(Icons.FlutterDash), 2);
        Finds.OneWidget(Find.ByType<ListTile>());
        Finds.OneWidget(Find.Text("Footer"));
        Finds.OneWidget(Find.ByIcon(Icons.Settings));
    }

    // Regression test for https://github.com/flutter/flutter/issues/181155.
    [Fact]
    public void InkEffectsAreBoundedWithinTheScrollableAreaWhenAFooterIsPresent()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(800, 400));
        PumpDrawer(tester, new NavigationDrawer(
            footer: new Padding(EdgeInsets.All(16.0), child: new Text("Footer")),
            children: Items(10, "Item ")));
        Rect footer = tester.GetRect(
            Find.Ancestor(of: Find.Text("Footer"), matching: Find.ByType<Padding>()).First);
        Finder inkWell = Find.Descendant(
            of: Find.ByType<NavigationDrawerDestination>().First,
            matching: Find.ByType<InkWell>());
        Finds.OneWidget(inkWell);
        Finder material = Find.Ancestor(of: inkWell, matching: Find.ByType<Material.Material>()).First;
        Assert.Equal(footer.Top, tester.GetRect(material).Bottom);
    }

    // Regression test for https://github.com/flutter/flutter/issues/180359.
    [DebugOnlyFact]
    public void IndicatorRepaintsWhenSelectedIndexChangesWithoutPointerInteraction()
    {
        using var tester = new FrameworkDartTester();
        GlobalKey<ScaffoldState> key = PumpDrawer(tester, new NavigationDrawer(children: TwoDestinations()));
        RenderObject inkController = tester.AllRenderObjects.Last(renderObject =>
            renderObject is RenderInkFeatures { InkFeaturesForTests.Count: > 0 });
        tester.PumpWidget(
            BuildWidget(key, new NavigationDrawer(selectedIndex: 1, children: TwoDestinations())),
            phase: EnginePhase.Layout);
        Assert.True(inkController.DebugNeedsPaint);
        tester.PumpAndSettle();
    }

    [Fact]
    public void NavigationDrawerDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new NavigationDrawer(children: [Destination(Icons.Inbox, "Inbox")])))));
        Assert.Equal(new Size(0, 0), tester.GetSize(Find.ByType<NavigationDrawer>()));
    }
}
