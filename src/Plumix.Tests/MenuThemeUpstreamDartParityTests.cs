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

// Dart parity source: material_ui/test/menu_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MenuThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void OnPressed(TestMenu item)
    {
    }

    private static Finder FindMenuPanels(Axis orientation)
    {
        return Find.ByWidgetPredicate(widget =>
        {
            return widget is MenuPanel
                && Equals((((MenuPanel)widget)).Orientation, orientation);
        });
    }

    private static Finder FindMenuBarPanel()
    {
        return FindMenuPanels(Axis.Horizontal);
    }

    private static Finder FindSubmenuPanel()
    {
        return FindMenuPanels(Axis.Vertical);
    }

    private static Finder FindSubMenuItem()
    {
        return Find.Descendant(of: FindSubmenuPanel().Last, matching: Find.ByType<MenuItemButton>());
    }

    private static Material.Material GetMenuBarPanelMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuBarPanel(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Material.Material GetSubmenuPanelMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindSubmenuPanel(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static DefaultTextStyle GetLabelStyle(FrameworkDartTester tester, string labelText)
    {
        return tester.Widget<DefaultTextStyle>(Find.Ancestor(
            of: Find.Text(labelText),
            matching: Find.ByType<DefaultTextStyle>()).First);
    }

    private static TestGesture HoverOver(FrameworkDartTester tester, Finder finder)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(finder));
        tester.PumpAndSettle();
        return gesture;
    }

    [Fact(DisplayName = "MenuThemeData defaults")]
    public void MenuThemeDataDefaults()
    {
        var menuThemeData = new MenuThemeData();
        Assert.Null(menuThemeData.Style);
        Assert.Null(menuThemeData.SubmenuIcon);
    }

    [DebugOnlyFact(DisplayName = "Default MenuThemeData debugFillProperties")]
    public void DefaultMenuThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new MenuThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "MenuThemeData debugFillProperties")]
    public void MenuThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new MenuThemeData(
            style: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1))),
            submenuIcon: new WidgetStatePropertyAll<Widget?>(new Icon(Icons.Add))).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            [
                "style: MenuStyle#00000(backgroundColor: WidgetStatePropertyAll(Color(alpha: 1.0000, red: "
                    + "1.0000, green: 1.0000, blue: 0.9451, colorSpace: ColorSpace.sRGB)))",
                "submenuIcon: WidgetStatePropertyAll(Icon(IconData(U+0E047)))"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "MenuThemeData lerp special cases")]
    public void MenuThemeDataLerpSpecialCases()
    {
        Assert.Null(MenuThemeData.Lerp(null, null, 0));
        var data = new MenuThemeData();
        Assert.True(ReferenceEquals(MenuThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "theme is honored")]
    public void ThemeIsHonored()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Builder(builder: _ =>
            {
                return new MenuBarTheme(
                    data: new MenuBarThemeData(style: new MenuStyle(
                        backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green),
                        elevation: new WidgetStatePropertyAll<double?>(20.0))),
                    child: new MenuTheme(
                        data: new MenuThemeData(style: new MenuStyle(
                            backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red),
                            elevation: new WidgetStatePropertyAll<double?>(15.0),
                            shape: new WidgetStatePropertyAll<OutlinedBorder?>(new StadiumBorder()),
                            padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsetsDirectional.All(10.0)))),
                        child: new Column(children: [
                            new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
                            new Expanded(child: new Placeholder())
                        ])));
            }))));

        // Open a test menu.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(234.0, 0.0, 566.0, 48.0), tester.GetRect(FindMenuBarPanel().First));
        Material.Material menuBarMaterial = GetMenuBarPanelMaterial(tester);
        Assert.Equal(20.0, menuBarMaterial.Elevation);
        Assert.Equal(MaterialColors.Green, menuBarMaterial.Color);

        Material.Material subMenuMaterial = GetSubmenuPanelMaterial(tester);
        Assert.Equal(Rect.FromLTRB(336.0, 48.0, 570.0, 212.0), tester.GetRect(FindSubmenuPanel()));
        Assert.Equal(15.0, subMenuMaterial.Elevation);
        Assert.Equal(MaterialColors.Red, subMenuMaterial.Color);
    }

    [Fact(DisplayName = "Constructor parameters override theme parameters")]
    public void ConstructorParametersOverrideThemeParameters()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Builder(builder: _ =>
            {
                return new MenuBarTheme(
                    data: new MenuBarThemeData(style: new MenuStyle(
                        backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green),
                        elevation: new WidgetStatePropertyAll<double?>(20.0))),
                    child: new MenuTheme(
                        data: new MenuThemeData(style: new MenuStyle(
                            backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red),
                            elevation: new WidgetStatePropertyAll<double?>(15.0),
                            shape: new WidgetStatePropertyAll<OutlinedBorder?>(new StadiumBorder()),
                            padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsetsDirectional.All(10.0)))),
                        child: new Column(children: [
                            new MenuBar(
                                style: new MenuStyle(
                                    backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Blue),
                                    elevation: new WidgetStatePropertyAll<double?>(10.0),
                                    padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(
                                        EdgeInsetsDirectional.All(12.0))),
                                children: CreateTestMenus(
                                    onPressed: OnPressed,
                                    menuBackground: MaterialColors.Cyan,
                                    menuElevation: 18.0,
                                    menuPadding: EdgeInsetsDirectional.All(14.0),
                                    menuShape: new BeveledRectangleBorder(),
                                    itemBackground: MaterialColors.Amber,
                                    itemForeground: MaterialColors.Grey,
                                    itemOverlay: MaterialColors.BlueGrey,
                                    itemPadding: EdgeInsetsDirectional.All(11.0),
                                    itemShape: new StadiumBorder())),
                            new Expanded(child: new Placeholder())
                        ])));
            }))));

        // Open a test menu.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(226.0, 0.0, 574.0, 72.0), tester.GetRect(FindMenuBarPanel().First));
        Material.Material menuBarMaterial = GetMenuBarPanelMaterial(tester);
        Assert.Equal(10.0, menuBarMaterial.Elevation);
        Assert.Equal(MaterialColors.Blue, menuBarMaterial.Color);

        Material.Material subMenuMaterial = GetSubmenuPanelMaterial(tester);
        Assert.Equal(Rect.FromLTRB(332.0, 60.0, 574.0, 232.0), tester.GetRect(FindSubmenuPanel()));
        Assert.Equal(18.0, subMenuMaterial.Elevation);
        Assert.Equal(MaterialColors.Cyan, subMenuMaterial.Color);
        Assert.Equal(new BeveledRectangleBorder(), subMenuMaterial.Shape);

        Finder menuItem = FindSubMenuItem();
        Assert.Equal(Rect.FromLTRB(346.0, 74.0, 560.0, 122.0), tester.GetRect(menuItem.First));
        Material.Material menuItemMaterial = tester.Widget<Material.Material>(Find.Ancestor(
            of: Find.Text(TestMenu.SubMenu10.Label),
            matching: Find.ByType<Material.Material>()).First);
        Assert.Equal(MaterialColors.Amber, menuItemMaterial.Color);
        Assert.Equal(0.0, menuItemMaterial.Elevation);
        Assert.Equal(new StadiumBorder(), menuItemMaterial.Shape);
        Assert.Equal(MaterialColors.Grey, GetLabelStyle(tester, TestMenu.SubMenu10.Label).Style.Color);
        ButtonStyle? textButtonStyle = tester.Widget<TextButton>(Find.Ancestor(
            of: Find.Text(TestMenu.SubMenu10.Label),
            matching: Find.ByType<TextButton>()).First).Style;
        Assert.Equal(
            MaterialColors.BlueGrey,
            textButtonStyle?.OverlayColor?.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
    }

    [Fact(DisplayName = "SubmenuButton.submenuIcon updates default arrow icon")]
    public void SubmenuButtonSubmenuIconUpdatesDefaultArrowIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        IconData disabledIcon = Icons.CloseFullscreen;
        IconData hoveredIcon = Icons.AcUnit;
        IconData focusedIcon = Icons.ZoomOut;
        IconData defaultIcon = Icons.Minimize;
        WidgetStateProperty<Widget?> submenuIcon = WidgetStateProperty<Widget?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return new Icon(disabledIcon);
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return new Icon(hoveredIcon);
            }
            if (states.Contains(WidgetState.Focused))
            {
                return new Icon(focusedIcon);
            }
            return new Icon(defaultIcon);
        });

        Widget BuildMenu(WidgetStateProperty<Widget?>? icon = null, bool enabled = true)
        {
            return new MaterialApp(
                theme: new ThemeData(menuTheme: new MenuThemeData(submenuIcon: icon)),
                home: new Material.Material(child: new MenuBar(
                    controller: controller,
                    children: [
                        new SubmenuButton(
                            menuChildren: [
                                new SubmenuButton(
                                    menuChildren: enabled
                                        ? [new MenuItemButton(child: new Text(TestMenu.MainMenu0.Label))]
                                        : [],
                                    child: new Text(TestMenu.SubSubMenu110.Label))
                            ],
                            child: new Text(TestMenu.SubMenu00.Label))
                    ])));
        }

        tester.PumpWidget(BuildMenu());
        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();

        Finds.OneWidget(Find.ByIcon(Icons.ArrowRight));

        controller.Close();
        tester.Pump();

        tester.PumpWidget(BuildMenu(icon: submenuIcon));
        tester.PumpAndSettle();

        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(defaultIcon));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(focusedIcon));

        controller.Close();
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        HoverOver(tester, Find.Text(TestMenu.SubSubMenu110.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(hoveredIcon));

        controller.Close();
        tester.Pump();

        tester.PumpWidget(BuildMenu(icon: submenuIcon, enabled: false));
        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(disabledIcon));
    }

    private static List<Widget> CreateTestMenus(
        Action<TestMenu>? onPressed = null,
        Action<TestMenu>? onOpen = null,
        Action<TestMenu>? onClose = null,
        Dictionary<TestMenu, IMenuSerializableShortcut>? shortcuts = null,
        bool includeStandard = false,
        Color? itemOverlay = null,
        Color? itemBackground = null,
        Color? itemForeground = null,
        EdgeInsetsDirectional? itemPadding = null,
        Color? menuBackground = null,
        EdgeInsetsDirectional? menuPadding = null,
        OutlinedBorder? menuShape = null,
        double? menuElevation = null,
        OutlinedBorder? itemShape = null)
    {
        Dictionary<TestMenu, IMenuSerializableShortcut> shortcutsValue =
            shortcuts ?? new Dictionary<TestMenu, IMenuSerializableShortcut>();
        var menuStyle = new MenuStyle(
            padding: menuPadding is { } menuPaddingValue ? new WidgetStatePropertyAll<EdgeInsetsGeometry?>(
                menuPaddingValue) : null,
            backgroundColor: menuBackground is not null ? new WidgetStatePropertyAll<Color>(menuBackground) : null,
            elevation: menuElevation is { } menuElevationValue ? new WidgetStatePropertyAll<double?>(
                menuElevationValue) : null,
            shape: menuShape is not null ? new WidgetStatePropertyAll<OutlinedBorder?>(menuShape) : null);
        var itemStyle = new ButtonStyle(
            Padding: itemPadding is { } itemPaddingValue ? new WidgetStatePropertyAll<EdgeInsetsGeometry?>(
                itemPaddingValue) : null,
            Shape: itemShape is not null ? new WidgetStatePropertyAll<OutlinedBorder?>(itemShape) : null,
            ForegroundColor: itemForeground is not null ? new WidgetStatePropertyAll<Color>(itemForeground) : null,
            BackgroundColor: itemBackground is not null ? new WidgetStatePropertyAll<Color>(itemBackground) : null,
            OverlayColor: itemOverlay is not null ? new WidgetStatePropertyAll<Color>(itemOverlay) : null);
        List<Widget> result = [
            new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu0) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu0) : null,
                menuChildren: [
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu00) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu00),
                        child: new Text(TestMenu.SubMenu00.Label))
                ],
                child: new Text(TestMenu.MainMenu0.Label)),
            new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(TestMenu.MainMenu1) : null,
                onClose: onClose is not null ? () => onClose(TestMenu.MainMenu1) : null,
                menuStyle: menuStyle,
                menuChildren: [
                    new MenuItemButton(
                        onPressed: onPressed is not null ? () => onPressed(TestMenu.SubMenu10) : null,
                        shortcut: shortcutsValue.GetValueOrDefault(TestMenu.SubMenu10),
                        style: itemStyle,
                        child: new Text(TestMenu.SubMenu10.Label)),
                    new SubmenuButton(
                        onOpen: onOpen is not null ? () => onOpen(TestMenu.SubMenu11) : null,
                        onClose: onClose is not null ? () => onClose(TestMenu.SubMenu11) : null,
                        menuChildren: [
                            new MenuItemButton(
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
                child: new Text(TestMenu.MainMenu2.Label))
        ];
        return result;
    }

    private sealed class TestMenu(string name, string label)
    {
        public static readonly TestMenu MainMenu0 = new("mainMenu0", "Menu 0");
        public static readonly TestMenu MainMenu1 = new("mainMenu1", "Menu 1");
        public static readonly TestMenu MainMenu2 = new("mainMenu2", "Menu 2");
        public static readonly TestMenu SubMenu00 = new("subMenu00", "Sub Menu 00");
        public static readonly TestMenu SubMenu10 = new("subMenu10", "Sub Menu 10");
        public static readonly TestMenu SubMenu11 = new("subMenu11", "Sub Menu 11");
        public static readonly TestMenu SubMenu12 = new("subMenu12", "Sub Menu 12");
        public static readonly TestMenu SubMenu20 = new("subMenu20", "Sub Menu 20");
        public static readonly TestMenu SubSubMenu110 = new("subSubMenu110", "Sub Sub Menu 110");
        public static readonly TestMenu SubSubMenu111 = new("subSubMenu111", "Sub Sub Menu 111");
        public static readonly TestMenu SubSubMenu112 = new("subSubMenu112", "Sub Sub Menu 112");
        public static readonly TestMenu SubSubMenu113 = new("subSubMenu113", "Sub Sub Menu 113");
        public static readonly TestMenu[] Values =
        [
            MainMenu0,
            MainMenu1,
            MainMenu2,
            SubMenu00,
            SubMenu10,
            SubMenu11,
            SubMenu12,
            SubMenu20,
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
