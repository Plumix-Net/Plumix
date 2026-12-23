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

// Dart parity source: material_ui/test/menu_style_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MenuStyleUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Finder FindMenuPanels()
    {
        return Find.ByWidgetPredicate(widget => widget is MenuPanel);
    }

    private static Material.Material GetMenuBarMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuPanels(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Padding GetMenuBarPadding(FrameworkDartTester tester)
    {
        return tester.Widget<Padding>(Find.Descendant(of: FindMenuPanels(), matching: Find.ByType<Padding>()).First);
    }

    private static Material.Material GetMenuMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuPanels().At(1),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Padding GetMenuPadding(FrameworkDartTester tester)
    {
        return tester.Widget<Padding>(Find.Descendant(
            of: FindMenuPanels().At(1),
            matching: Find.ByType<Padding>()).First);
    }

    [Fact(DisplayName = "MenuStyle lerp special cases")]
    public void MenuStyleLerpSpecialCases()
    {
        Assert.Null(MenuStyle.Lerp(null, null, 0));
        var data = new MenuStyle();
        Assert.True(ReferenceEquals(MenuStyle.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "fixedSize affects geometry")]
    public void FixedSizeAffectsGeometry()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBarTheme(
                data: new MenuBarThemeData(style: new MenuStyle(fixedSize: new WidgetStatePropertyAll<Size?>(new Size(
                    600,
                    60)))),
                child: new MenuTheme(
                    data: new MenuThemeData(style: new MenuStyle(fixedSize: new WidgetStatePropertyAll<Size?>(new Size(
                        100,
                        100)))),
                    child: new MenuBar(children: CreateTestMenus(onPressed: _ => { })))),
            new Expanded(child: new Placeholder())
        ]))));

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        // MenuBarTheme affects MenuBar.
        Assert.Equal(Rect.FromLTRB(100.0, 0.0, 700.0, 60.0), tester.GetRect(FindMenuPanels().First));
        Assert.Equal(new Size(600.0, 60.0), tester.GetRect(FindMenuPanels().First).Size);

        // MenuTheme affects menus.
        Near(Rect.FromLTRB(104.0, 54.0, 204.0, 154.0), tester.GetRect(FindMenuPanels().At(1)));
        Near(new Offset(100.0, 100.0), tester.GetRect(FindMenuPanels().At(1)).Size.BottomRight(Offset.Zero));
    }

    [Fact(DisplayName = "maximumSize affects geometry")]
    public void MaximumSizeAffectsGeometry()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBarTheme(
                data: new MenuBarThemeData(style: new MenuStyle(maximumSize: new WidgetStatePropertyAll<Size?>(new Size(
                    250,
                    40)))),
                child: new MenuTheme(
                    data: new MenuThemeData(style: new MenuStyle(maximumSize: new WidgetStatePropertyAll<Size?>(
                        new Size(
                        100,
                        100)))),
                    child: new MenuBar(children: CreateTestMenus(onPressed: _ => { })))),
            new Expanded(child: new Placeholder())
        ]))));

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        // MenuBarTheme affects MenuBar.
        Assert.Equal(Rect.FromLTRB(275.0, 0.0, 525.0, 40.0), tester.GetRect(FindMenuPanels().First));
        Assert.Equal(new Size(250.0, 40.0), tester.GetRect(FindMenuPanels().First).Size);

        // MenuTheme affects menus.
        Assert.Equal(Rect.FromLTRB(279.0, 44.0, 379.0, 144.0), tester.GetRect(FindMenuPanels().At(1)));
        Assert.Equal(new Size(100.0, 100.0), tester.GetRect(FindMenuPanels().At(1)).Size);
    }

    [Fact(DisplayName = "minimumSize affects geometry")]
    public void MinimumSizeAffectsGeometry()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBarTheme(
                data: new MenuBarThemeData(style: new MenuStyle(minimumSize: new WidgetStatePropertyAll<Size?>(new Size(
                    400,
                    60)))),
                child: new MenuTheme(
                    data: new MenuThemeData(style: new MenuStyle(minimumSize: new WidgetStatePropertyAll<Size?>(
                        new Size(
                        300,
                        300)))),
                    child: new MenuBar(children: CreateTestMenus(onPressed: _ => { })))),
            new Expanded(child: new Placeholder())
        ]))));

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        // MenuBarTheme affects MenuBar.
        Assert.Equal(Rect.FromLTRB(200.0, 0.0, 600.0, 60.0), tester.GetRect(FindMenuPanels().First));
        Assert.Equal(new Size(400.0, 60.0), tester.GetRect(FindMenuPanels().First).Size);

        // MenuTheme affects menus.
        Assert.Equal(Rect.FromLTRB(204.0, 54.0, 504.0, 354.0), tester.GetRect(FindMenuPanels().At(1)));
        Assert.Equal(new Size(300.0, 300.0), tester.GetRect(FindMenuPanels().At(1)).Size);
    }

    [Fact(DisplayName = "Material parameters are honored")]
    public void MaterialParametersAreHonored()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBarTheme(
                data: new MenuBarThemeData(style: new MenuStyle(
                    backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red),
                    shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green),
                    surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Blue),
                    padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.All(10)),
                    elevation: new WidgetStatePropertyAll<double?>(10),
                    side: new WidgetStatePropertyAll<BorderSide?>(new BorderSide(color: MaterialColors.RedAccent)),
                    shape: new WidgetStatePropertyAll<OutlinedBorder?>(new StadiumBorder()))),
                child: new MenuTheme(
                    data: new MenuThemeData(style: new MenuStyle(
                        backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Cyan),
                        shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Purple),
                        surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
                        padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.All(20)),
                        elevation: new WidgetStatePropertyAll<double?>(20),
                        side: new WidgetStatePropertyAll<BorderSide?>(new BorderSide(color: MaterialColors.CyanAccent)),
                        shape: new WidgetStatePropertyAll<OutlinedBorder?>(new StarBorder()))),
                    child: new MenuBar(children: CreateTestMenus(onPressed: _ => { })))),
            new Expanded(child: new Placeholder())
        ]))));

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Material.Material menuBarMaterial = GetMenuBarMaterial(tester);
        Padding menuBarPadding = GetMenuBarPadding(tester);
        Material.Material panelMaterial = GetMenuMaterial(tester);
        Padding panelPadding = GetMenuPadding(tester);

        // MenuBarTheme affects MenuBar.
        Assert.Equal(MaterialColors.Red, menuBarMaterial.Color);
        Assert.Equal(MaterialColors.Green, menuBarMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Blue, menuBarMaterial.SurfaceTintColor);
        Assert.Equal(new StadiumBorder(side: new BorderSide(color: MaterialColors.RedAccent)), menuBarMaterial.Shape);
        Assert.Equal(EdgeInsets.All(10), menuBarPadding.Insets);

        // MenuBarTheme affects menus.
        Assert.Equal(MaterialColors.Cyan, panelMaterial.Color);
        Assert.Equal(MaterialColors.Purple, panelMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Yellow, panelMaterial.SurfaceTintColor);
        Assert.Equal(new StarBorder(side: new BorderSide(color: MaterialColors.CyanAccent)), panelMaterial.Shape);
        Assert.Equal(EdgeInsets.All(20), panelPadding.Insets);
    }

    [Fact(DisplayName = "visual density")]
    public void VisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Column(children: [
                new MenuBarTheme(
                    data: new MenuBarThemeData(style: new MenuStyle(visualDensity: new VisualDensity(
                        horizontal: 1.5,
                        vertical: -1.5))),
                    child: new MenuTheme(
                        data: new MenuThemeData(style: new MenuStyle(visualDensity: new VisualDensity(
                            horizontal: 0.5,
                            vertical: -0.5))),
                        child: new MenuBar(children: CreateTestMenus(onPressed: _ => { })))),
                new Expanded(child: new Placeholder())
            ]))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(228.0, 0.0, 572.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(228.0, 0.0, 572.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(372.0, 70.0, 565.0, 84.0), tester.GetRect(Find.Text(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(352.0, 48.0, 585.0, 190.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));
    }

    private static List<Widget> CreateTestMenus(
        Action<TestMenu>? onPressed = null,
        Action<TestMenu>? onOpen = null,
        Action<TestMenu>? onClose = null,
        Dictionary<TestMenu, IMenuSerializableShortcut>? shortcuts = null,
        bool includeStandard = false,
        bool includeExtraGroups = false)
    {
        Dictionary<TestMenu, IMenuSerializableShortcut> shortcutsValue =
            shortcuts ?? new Dictionary<TestMenu, IMenuSerializableShortcut>();
        List<Widget> result = [
            new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu0) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu0) : null,
                menuChildren: [
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu00) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu00),
                        child: new Text(TestMenu.SubMenu00.Label)),
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu01) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu01),
                        child: new Text(TestMenu.SubMenu01.Label)),
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu02) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu02),
                        child: new Text(TestMenu.SubMenu02.Label))
                ],
                child: new Text(TestMenu.MainMenu0.Label)),
            new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu1) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu1) : null,
                menuChildren: [
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu10) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu10),
                        child: new Text(TestMenu.SubMenu10.Label)),
                    new SubmenuButton(
                        onOpen: onOpen is not null ? () => onOpen(TestMenu.SubMenu11) : null,
                        onClose: onClose is not null ? () => onClose(TestMenu.SubMenu11) : null,
                        menuChildren: [
                            new MenuItemButton(
                                key: new UniqueKey(),
                                onPressed: onPressed is not null ? () => onPressed(TestMenu.SubSubMenu110) : null,
                                shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubSubMenu110),
                                child: new Text(TestMenu.SubSubMenu110.Label)),
                            new MenuItemButton(
                                onPressed: onPressed is not null ? () => onPressed(TestMenu.SubSubMenu111) : null,
                                shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubSubMenu111),
                                child: new Text(TestMenu.SubSubMenu111.Label)),
                            new MenuItemButton(
                                onPressed: onPressed is not null ? () => onPressed(TestMenu.SubSubMenu112) : null,
                                shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubSubMenu112),
                                child: new Text(TestMenu.SubSubMenu112.Label)),
                            new MenuItemButton(
                                onPressed: onPressed is not null ? () => onPressed(TestMenu.SubSubMenu113) : null,
                                shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubSubMenu113),
                                child: new Text(TestMenu.SubSubMenu113.Label))
                        ],
                        child: new Text(TestMenu.SubMenu11.Label)),
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu12) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu12),
                        child: new Text(TestMenu.SubMenu12.Label))
                ],
                child: new Text(TestMenu.MainMenu1.Label)),
            new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu2) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu2) : null,
                menuChildren: [
                    new MenuItemButton(
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu20),
                        child: new Text(TestMenu.SubMenu20.Label))
                ],
                child: new Text(TestMenu.MainMenu2.Label)),
            ..(includeExtraGroups ? (IEnumerable<Widget>)[new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu3) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu3) : null,
                menuChildren: [
                    new MenuItemButton(
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu30),
                        child: new Text(TestMenu.SubMenu30.Label))
                ],
                child: new Text(TestMenu.MainMenu3.Label))] : []),
            ..(includeExtraGroups ? (IEnumerable<Widget>)[new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu4) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu4) : null,
                menuChildren: [
                    new MenuItemButton(
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu40),
                        child: new Text(TestMenu.SubMenu40.Label)),
                    new MenuItemButton(
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu41),
                        child: new Text(TestMenu.SubMenu41.Label)),
                    new MenuItemButton(
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu42),
                        child: new Text(TestMenu.SubMenu42.Label))
                ],
                child: new Text(TestMenu.MainMenu4.Label))] : [])
        ];
        return result;
    }

    private sealed class TestMenu(string name, string label)
    {
        public static readonly TestMenu MainMenu0 = new("mainMenu0", "Menu 0");
        public static readonly TestMenu MainMenu1 = new("mainMenu1", "Menu 1");
        public static readonly TestMenu MainMenu2 = new("mainMenu2", "Menu 2");
        public static readonly TestMenu MainMenu3 = new("mainMenu3", "Menu 3");
        public static readonly TestMenu MainMenu4 = new("mainMenu4", "Menu 4");
        public static readonly TestMenu SubMenu00 = new("subMenu00", "Sub Menu 00");
        public static readonly TestMenu SubMenu01 = new("subMenu01", "Sub Menu 01");
        public static readonly TestMenu SubMenu02 = new("subMenu02", "Sub Menu 02");
        public static readonly TestMenu SubMenu10 = new("subMenu10", "Sub Menu 10");
        public static readonly TestMenu SubMenu11 = new("subMenu11", "Sub Menu 11");
        public static readonly TestMenu SubMenu12 = new("subMenu12", "Sub Menu 12");
        public static readonly TestMenu SubMenu20 = new("subMenu20", "Sub Menu 20");
        public static readonly TestMenu SubMenu30 = new("subMenu30", "Sub Menu 30");
        public static readonly TestMenu SubMenu40 = new("subMenu40", "Sub Menu 40");
        public static readonly TestMenu SubMenu41 = new("subMenu41", "Sub Menu 41");
        public static readonly TestMenu SubMenu42 = new("subMenu42", "Sub Menu 42");
        public static readonly TestMenu SubSubMenu110 = new("subSubMenu110", "Sub Sub Menu 110");
        public static readonly TestMenu SubSubMenu111 = new("subSubMenu111", "Sub Sub Menu 111");
        public static readonly TestMenu SubSubMenu112 = new("subSubMenu112", "Sub Sub Menu 112");
        public static readonly TestMenu SubSubMenu113 = new("subSubMenu113", "Sub Sub Menu 113");
        public static readonly TestMenu[] Values =
        [
            MainMenu0,
            MainMenu1,
            MainMenu2,
            MainMenu3,
            MainMenu4,
            SubMenu00,
            SubMenu01,
            SubMenu02,
            SubMenu10,
            SubMenu11,
            SubMenu12,
            SubMenu20,
            SubMenu30,
            SubMenu40,
            SubMenu41,
            SubMenu42,
            SubSubMenu110,
            SubSubMenu111,
            SubSubMenu112,
            SubSubMenu113,
        ];
        public string Label { get; } = label;
        public int Index => Array.IndexOf(Values, this);
        public override string ToString() => $"TestMenu.{name}";
    }
}
