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

// Dart parity source: material_ui/test/menu_anchor_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MenuAnchorUpstreamDartParityTests : UpstreamDartTestBase
{
    private MenuController _controller = null!;

    private string? _focusedMenu;

    private static readonly List<TestMenu> Selected = [];

    private static readonly List<TestMenu> Opened = [];

    private static readonly List<TestMenu> Closed = [];

    private static readonly GlobalKey<State<StatefulWidget>> MenuItemKey =
        new LabeledGlobalKey<State<StatefulWidget>>(null);

    private static void OnPressed(TestMenu item)
    {
        Selected.Add(item);
    }

    private static void OnOpen(TestMenu item)
    {
        Opened.Add(item);
    }

    private static void OnClose(TestMenu item)
    {
        Closed.Add(item);
    }

    private void HandleFocusChange()
    {
        _focusedMenu = FocusManager.Instance.PrimaryFocus?.DebugLabel
            ?? FocusManager.Instance.PrimaryFocus?.ToString();
    }

    private void SetUp1()
    {
        _focusedMenu = null;
        Selected.Clear();
        Opened.Clear();
        Closed.Clear();
        _controller = new MenuController();
        _focusedMenu = null;
    }

    private static void ChangeSurfaceSize(FrameworkDartTester tester, Size size)
    {
        tester.Binding.SetSurfaceSize(size);
        AddTearDown(() => tester.Binding.SetSurfaceSize(null));
    }

    private void ListenForFocusChanges()
    {
        FocusManager.Instance.AddListener(HandleFocusChange);
        AddTearDown(() => FocusManager.Instance.RemoveListener(HandleFocusChange));
    }

    private static Finder FindMenuPanels()
    {
        return Find.ByWidgetPredicate(widget => widget is MenuPanel);
    }

    private static List<RenderObject> AncestorRenderTheaters(RenderObject child)
    {
        List<RenderObject> results = [];
        RenderObject? node = child;
        while (node is not null)
        {
            if (node is RenderOverlayTheater)
            {
                results.Add(node);
            }
            RenderObject? parent = node.Parent;
            node = parent is RenderObject ? parent : null;
        }
        return results;
    }

    private static Finder FindMenuBarItemLabels()
    {
        return Find.ByWidgetPredicate(widget => widget is MenuItemLabel);
    }

    private static Finder FindMnemonic(string label)
    {
        return Find.Descendant(
            of: Find.Ancestor(of: Find.Text(label), matching: FindMenuBarItemLabels()),
            matching: Find.ByType<Text>()).Last;
    }

    private Widget BuildTestApp(
        AlignmentGeometry? alignment = null,
        Offset? alignmentOffset = null,
        TextDirection textDirection = TextDirection.Ltr,
        bool consumesOutsideTap = false,
        Action<TestMenu>? onPressed = null,
        Action<TestMenu>? onOpen = null,
        Action<TestMenu>? onClose = null)
    {
        Offset alignmentOffsetValue = alignmentOffset ?? Offset.Zero;
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Directionality(
                textDirection: textDirection,
                child: new Column(children: [
                    new GestureDetector(
                        onTap: () =>
                        {
                            onPressed?.Invoke(TestMenu.OutsideButton);
                        },
                        child: new Text(TestMenu.OutsideButton.Label)),
                    new MenuAnchor(
                        childFocusNode: focusNode,
                        controller: _controller,
                        alignmentOffset: alignmentOffsetValue,
                        consumeOutsideTap: consumesOutsideTap,
                        style: new MenuStyle(alignment: alignment),
                        onOpen: () =>
                        {
                            onOpen?.Invoke(TestMenu.AnchorButton);
                        },
                        onClose: () =>
                        {
                            onClose?.Invoke(TestMenu.AnchorButton);
                        },
                        menuChildren: [
                            new MenuItemButton(
                                key: MenuItemKey,
                                shortcut: new SingleActivator(LogicalKeyboardKey.KeyB, control: true),
                                onPressed: () =>
                                {
                                    onPressed?.Invoke(TestMenu.SubMenu00);
                                },
                                child: new Text(TestMenu.SubMenu00.Label)),
                            new MenuItemButton(
                                leadingIcon: new Icon(Icons.Send),
                                trailingIcon: new Icon(Icons.Mail),
                                onPressed: () =>
                                {
                                    onPressed?.Invoke(TestMenu.SubMenu01);
                                },
                                child: new Text(TestMenu.SubMenu01.Label))
                        ],
                        builder: (_, controller, child) =>
                        {
                            return new ElevatedButton(
                                focusNode: focusNode,
                                onPressed: () =>
                                {
                                    if (controller.IsOpen)
                                    {
                                        controller.Close();
                                    }
                                    else
                                    {
                                        controller.Open();
                                    }
                                    onPressed?.Invoke(TestMenu.AnchorButton);
                                },
                                child: child!);
                        },
                        child: new Text(TestMenu.AnchorButton.Label))
                ]))));
    }

    private static TestGesture HoverOver(FrameworkDartTester tester, Finder finder)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse, device: 1);
        gesture.MoveTo(tester.GetCenter(finder));
        tester.Pump();
        return gesture;
    }

    private static Material.Material GetMenuBarMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuPanels(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }

    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    [Fact(DisplayName = "Menu responds to density changes")]
    public void MenuRespondsToDensityChanges()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildMenu(VisualDensity? visualDensity = null)
        {
            VisualDensity? visualDensityValue = visualDensity ?? VisualDensity.Standard;
            return new MaterialApp(
                theme: new ThemeData(visualDensity: visualDensityValue, useMaterial3: false),
                home: new Material.Material(child: new Column(children: [
                    new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
                    new Expanded(child: new Placeholder())
                ])));
        }

        tester.PumpWidget(BuildMenu());
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(145.0, 0.0, 655.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(145.0, 0.0, 655.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(145.0, 0.0, 655.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(
            Rect.FromLTRB(257.0, 56.0, 471.0, 104.0),
            tester.GetRect(Find.WidgetWithText<MenuItemButton>(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(257.0, 48.0, 471.0, 208.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        // Test compact visual density (-2, -2).
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildMenu(visualDensity: VisualDensity.Compact));
        tester.Pump();

        // The original horizontal padding with standard visual density for menu buttons are 12 px, and
        // the total length
        // for the menu bar is (655 - 145) = 510.
        // There are 4 buttons in the test menu bar, and with compact visual density,
        // the padding will reduce by abs(2 * (-2)) = 4. So the total length
        // now should reduce by abs(4 * 2 * (-4)) = 32, which would be 510 - 32 = 478, and
        // 478 = 639 - 161
        Assert.Equal(Rect.FromLTRB(161.0, 0.0, 639.0, 40.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(161.0, 0.0, 639.0, 40.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(161.0, 0.0, 639.0, 40.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(
            Rect.FromLTRB(265.0, 48.0, 467.0, 88.0),
            tester.GetRect(Find.WidgetWithText<MenuItemButton>(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(265.0, 40.0, 467.0, 176.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildMenu(visualDensity: new VisualDensity(horizontal: 2.0, vertical: 2.0)));
        tester.Pump();

        // Similarly, there are 4 buttons in the test menu bar, and with (2, 2) visual density,
        // the padding will increase by abs(2 * 4) = 8. So the total length for buttons
        // should increase by abs(4 * 2 * 8) = 64. The horizontal padding for the menu bar
        // increases by 2 * 8, so the total width increases to 510 + 64 + 16 = 590, and
        // 590 = 695 - 105
        Assert.Equal(Rect.FromLTRB(105.0, 0.0, 695.0, 56.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(105.0, 0.0, 695.0, 56.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(
            Rect.FromLTRB(257.0, 64.0, 491.0, 120.0),
            tester.GetRect(Find.WidgetWithText<MenuItemButton>(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(249.0, 56.0, 499.0, 240.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));
    }

    [Fact(DisplayName = "Menu defaults")]
    public void MenuDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Material.Material(child: new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        // Menu bar (horizontal menu).
        Finder menuMaterial = Find.Ancestor(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Material.Material>()).First;

        Material.Material material = tester.Widget<Material.Material>(menuMaterial);
        Assert.Empty(Opened);
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Material.Material>()).First;
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface, material.TextStyle?.Color);
        Assert.Equal(14.0, material.TextStyle?.FontSize);
        Assert.Equal(1.43, material.TextStyle?.Height);

        // Vertical menu.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        menuMaterial = Find.Ancestor(
            of: Find.WidgetWithText<TextButton>(TestMenu.SubMenu10.Label),
            matching: Find.ByType<Material.Material>()).First;

        material = tester.Widget<Material.Material>(menuMaterial);
        Assert.Equal(TestMenu.MainMenu1, Opened.Last());
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        buttonMaterial = Find.Descendant(
            of: Find.WidgetWithText<TextButton>(TestMenu.SubMenu10.Label),
            matching: Find.ByType<Material.Material>()).First;
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface, material.TextStyle?.Color);
        Assert.Equal(14.0, material.TextStyle?.FontSize);
        Assert.Equal(1.43, material.TextStyle?.Height);

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(Icons.Add));
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(Icons.Add),
            matching: Find.ByType<RichText>()));
        Assert.Equal(themeData.ColorScheme.OnSurfaceVariant, iconRichText.Text.Style?.Color);
    }

    [Fact(DisplayName = "Menu defaults - disabled")]
    public void MenuDefaultsDisabled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Material.Material(child: new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        // Menu bar (horizontal menu).
        Finder menuMaterial = Find.Ancestor(
            of: Find.WidgetWithText<TextButton>(TestMenu.MainMenu5.Label),
            matching: Find.ByType<Material.Material>()).First;

        Material.Material material = tester.Widget<Material.Material>(menuMaterial);
        Assert.Empty(Opened);
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        Finder buttonMaterial = Find.Descendant(
            of: Find.WidgetWithText<TextButton>(TestMenu.MainMenu5.Label),
            matching: Find.ByType<Material.Material>()).First;
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface.WithOpacity(0.38), material.TextStyle?.Color);

        // Vertical menu.
        tester.Tap(Find.Text(TestMenu.MainMenu2.Label));
        tester.Pump();

        menuMaterial = Find.Ancestor(
            of: Find.WidgetWithText<TextButton>(TestMenu.SubMenu20.Label),
            matching: Find.ByType<Material.Material>()).First;

        material = tester.Widget<Material.Material>(menuMaterial);
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        buttonMaterial = Find.Descendant(
            of: Find.WidgetWithText<TextButton>(TestMenu.SubMenu20.Label),
            matching: Find.ByType<Material.Material>()).First;
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface.WithOpacity(0.38), material.TextStyle?.Color);

        Finds.OneWidget(Find.ByIcon(Icons.AcUnit));
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<RichText>()));
        Assert.Equal(themeData.ColorScheme.OnSurface.WithOpacity(0.38), iconRichText.Text.Style?.Color);
    }

    [Theory(DisplayName = "Menu scrollbar inherits ScrollbarTheme")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MenuScrollbarInheritsScrollbarTheme(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var scrollbarTheme = new ScrollbarThemeData(
            thumbColor: new WidgetStatePropertyAll<Color?>(new Color(0xffff0000)),
            thumbVisibility: new WidgetStatePropertyAll<bool?>(true));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scrollbarTheme: scrollbarTheme),
            home: new Material.Material(child: new MenuBar(children: [
                new SubmenuButton(
                    menuChildren: [
                        new MenuItemButton(
                            style: new ButtonStyle(MinimumSize: WidgetStateProperty<Size?>.All(Size.FromHeight(1000))),
                            onPressed: () => { },
                            child: new Text("Category"))
                    ],
                    child: new Text("Main Menu"))
            ]))));

        tester.Tap(Find.Text("Main Menu"));
        tester.PumpAndSettle();

        // Test Scrollbar thumb color.
        PaintAssert.Paints(Find.ByType<Scrollbar>().Last, PaintPattern.Paints.RRect(color: new Color(0xffff0000)));

        // Close the menu.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scrollbarTheme: scrollbarTheme),
            home: new Material.Material(child: new ScrollbarTheme(
                data: scrollbarTheme.CopyWith(thumbColor: new WidgetStatePropertyAll<Color?>(new Color(0xff00ff00))),
                child: new MenuBar(children: [
                    new SubmenuButton(
                        menuChildren: [
                            new MenuItemButton(
                                style: new ButtonStyle(
                                    MinimumSize: WidgetStateProperty<Size?>.All(Size.FromHeight(1000))),
                                onPressed: () => { },
                                child: new Text("Category"))
                        ],
                        child: new Text("Main Menu"))
                ])))));

        tester.Tap(Find.Text("Main Menu"));
        tester.PumpAndSettle();

        // Scrollbar thumb color should be updated.
        PaintAssert.Paints(Find.ByType<Scrollbar>().Last, PaintPattern.Paints.RRect(color: new Color(0xff00ff00)));
    }

    [Fact(DisplayName = "Focus is returned to previous focus before invoking onPressed")]
    public void FocusIsReturnedToPreviousFocusBeforeInvokingOnPressed()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var buttonFocus = new FocusNode(debugLabel: "Button Focus");
        AddTearDown(() => buttonFocus.Dispose());
        FocusNode? focusInOnPressed = null;

        void OnMenuSelected(TestMenu item)
        {
            focusInOnPressed = FocusManager.Instance.PrimaryFocus;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBar(controller: _controller, children: CreateTestMenus(onPressed: OnMenuSelected)),
            new ElevatedButton(
                autofocus: true,
                onPressed: () => { },
                focusNode: buttonFocus,
                child: new Text("Press Me"))
        ]))));

        tester.Pump();
        Assert.Equal(buttonFocus, FocusManager.Instance.PrimaryFocus);

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubSubMenu110.Label));
        tester.Pump();

        Assert.Equal(buttonFocus, focusInOnPressed);
        Assert.Equal(buttonFocus, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "basic menu structure")]
    public void BasicMenuStructure()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        Finds.OneWidget(Find.Text(TestMenu.MainMenu0.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu1.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu2.Label));
        Finds.Nothing(Find.Text(TestMenu.SubMenu10.Label));
        Finds.Nothing(Find.Text(TestMenu.SubSubMenu110.Label));
        Assert.Empty(Opened);

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Finds.OneWidget(Find.Text(TestMenu.MainMenu0.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu1.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu2.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu10.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu11.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu12.Label));
        Finds.Nothing(Find.Text(TestMenu.SubSubMenu110.Label));
        Finds.Nothing(Find.Text(TestMenu.SubSubMenu111.Label));
        Finds.Nothing(Find.Text(TestMenu.SubSubMenu112.Label));
        Assert.Equal(TestMenu.MainMenu1, Opened.Last());
        Opened.Clear();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Finds.OneWidget(Find.Text(TestMenu.MainMenu0.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu1.Label));
        Finds.OneWidget(Find.Text(TestMenu.MainMenu2.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu10.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu11.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubMenu12.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubSubMenu110.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubSubMenu111.Label));
        Finds.OneWidget(Find.Text(TestMenu.SubSubMenu112.Label));
        Assert.Equal(TestMenu.SubMenu11, Opened.Last());
    }

    [Fact(DisplayName = "geometry")]
    public void Geometry()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Column(children: [
                new Row(children: [
                    new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                ]),
                new Expanded(child: new Placeholder())
            ]))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(0, 0, 800, 48), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(0, 0, 800, 48), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(124.0, 73.0, 314.0, 87.0), tester.GetRect(Find.Text(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(112.0, 48.0, 326.0, 208.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        // Test menu bar size when not expanded.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
            new Expanded(child: new Placeholder())
        ]))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(145.0, 0.0, 655.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));
    }

    [Fact(DisplayName = "geometry with RTL direction")]
    public void GeometryWithRTLDirection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Column(children: [
                    new Row(children: [
                        new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                    ]),
                    new Expanded(child: new Placeholder())
                ])))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(0, 0, 800, 48), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(0, 0, 800, 48), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(486.0, 73.0, 676.0, 87.0), tester.GetRect(Find.Text(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(474.0, 48.0, 688.0, 208.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        // Close and make sure it goes back where it was.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(0, 0, 800, 48), tester.GetRect(Find.ByType<MenuBar>()));

        // Test menu bar size when not expanded.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(children: [
                new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
                new Expanded(child: new Placeholder())
            ])))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(145.0, 0.0, 655.0, 48.0), tester.GetRect(Find.ByType<MenuBar>()));
    }

    [Fact(DisplayName = "menu alignment and offset in LTR")]
    public void MenuAlignmentAndOffsetInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp());

        Rect buttonRect = tester.GetRect(Find.ByType<ElevatedButton>());
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 472.0, 62.0), buttonRect);

        Finder findMenuScope = Find.Ancestor(of: Find.ByKey(MenuItemKey), matching: Find.ByType<FocusScope>()).First;

        // Open the menu and make sure things are the right size, in the right place.
        tester.Tap(Find.Text("Press Me"));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(328.0, 62.0, 602.0, 174.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(alignment: AlignmentDirectional.TopStart));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 602.0, 126.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(alignment: AlignmentDirectional.Center));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(400.0, 38.0, 674.0, 150.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(alignment: AlignmentDirectional.BottomEnd));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(472.0, 62.0, 746.0, 174.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(alignment: AlignmentDirectional.TopStart));
        tester.Pump();

        Rect menuRect = tester.GetRect(findMenuScope);
        tester.PumpWidget(BuildTestApp(
            alignment: AlignmentDirectional.TopStart,
            alignmentOffset: new Offset(10, 20)));
        tester.Pump();
        Rect offsetMenuRect = tester.GetRect(findMenuScope);
        Assert.Equal(new Offset(10, 20), offsetMenuRect.TopLeft - menuRect.TopLeft);
    }

    [Fact(DisplayName = "menu alignment and offset in RTL")]
    public void MenuAlignmentAndOffsetInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp(textDirection: TextDirection.Rtl));

        Rect buttonRect = tester.GetRect(Find.ByType<ElevatedButton>());
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 472.0, 62.0), buttonRect);

        Finder findMenuScope = Find.Ancestor(
            of: Find.Text(TestMenu.SubMenu00.Label),
            matching: Find.ByType<FocusScope>()).First;

        // Open the menu and make sure things are the right size, in the right place.
        tester.Tap(Find.Text("Press Me"));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(198.0, 62.0, 472.0, 174.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(textDirection: TextDirection.Rtl, alignment: AlignmentDirectional.TopStart));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(198.0, 14.0, 472.0, 126.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(textDirection: TextDirection.Rtl, alignment: AlignmentDirectional.Center));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(126.0, 38.0, 400.0, 150.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(textDirection: TextDirection.Rtl, alignment: AlignmentDirectional.BottomEnd));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(54.0, 62.0, 328.0, 174.0), tester.GetRect(findMenuScope));

        tester.PumpWidget(BuildTestApp(textDirection: TextDirection.Rtl, alignment: AlignmentDirectional.TopStart));
        tester.Pump();

        Rect menuRect = tester.GetRect(findMenuScope);
        tester.PumpWidget(BuildTestApp(
            textDirection: TextDirection.Rtl,
            alignment: AlignmentDirectional.TopStart,
            alignmentOffset: new Offset(10, 20)));
        tester.Pump();
        Assert.Equal(new Offset(-10.0, 20), tester.GetRect(findMenuScope).TopLeft - menuRect.TopLeft);
    }

    [Fact(DisplayName = "menu position in LTR")]
    public void MenuPositionInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp(alignmentOffset: new Offset(100, 50)));

        Rect buttonRect = tester.GetRect(Find.ByType<ElevatedButton>());
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 472.0, 62.0), buttonRect);

        Finder findMenuScope = Find.Ancestor(
            of: Find.Text(TestMenu.SubMenu00.Label),
            matching: Find.ByType<FocusScope>()).First;

        // Open the menu and make sure things are the right size, in the right place.
        tester.Tap(Find.Text("Press Me"));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(428.0, 112.0, 702.0, 224.0), tester.GetRect(findMenuScope));

        // Now move the menu by calling open() again with a local position on the
        // anchor.
        _controller.Open(position: new Offset(200, 200));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(526.0, 214.0, 800.0, 326.0), tester.GetRect(findMenuScope));
    }

    [Fact(DisplayName = "menu position in RTL")]
    public void MenuPositionInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp(alignmentOffset: new Offset(100, 50), textDirection: TextDirection.Rtl));

        Rect buttonRect = tester.GetRect(Find.ByType<ElevatedButton>());
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 472.0, 62.0), buttonRect);
        Assert.Equal(Rect.FromLTRB(328.0, 14.0, 472.0, 62.0), buttonRect);

        Finder findMenuScope = Find.Ancestor(
            of: Find.Text(TestMenu.SubMenu00.Label),
            matching: Find.ByType<FocusScope>()).First;

        // Open the menu and make sure things are the right size, in the right place.
        tester.Tap(Find.Text("Press Me"));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(98.0, 112.0, 372.0, 224.0), tester.GetRect(findMenuScope));

        // Now move the menu by calling open() again with a local position on the
        // anchor.
        _controller.Open(position: new Offset(400, 200));
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(526.0, 214.0, 800.0, 326.0), tester.GetRect(findMenuScope));
    }

    [Fact(DisplayName = "works with Padding around menu and overlay")]
    public void WorksWithPaddingAroundMenuAndOverlay()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Padding(
            EdgeInsets.All(10.0),
            child: new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Column(children: [
                    new Padding(
                        EdgeInsets.All(12.0),
                        child: new Row(children: [
                            new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                        ])),
                    new Expanded(child: new Placeholder())
                ])))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(146.0, 95.0, 336.0, 109.0), tester.GetRect(Find.Text(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(134.0, 70.0, 348.0, 230.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        // Close and make sure it goes back where it was.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));
    }

    [Fact(DisplayName = "works with Padding around menu and overlay with RTL direction")]
    public void WorksWithPaddingAroundMenuAndOverlayWithRTLDirection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Padding(
            EdgeInsets.All(10.0),
            child: new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Column(children: [
                        new Padding(
                            EdgeInsets.All(12.0),
                            child: new Row(children: [
                                new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                            ])),
                        new Expanded(child: new Placeholder())
                    ]))))));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));

        // Open and make sure things are the right size.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));
        Assert.Equal(Rect.FromLTRB(464.0, 95.0, 654.0, 109.0), tester.GetRect(Find.Text(TestMenu.SubMenu10.Label)));
        Assert.Equal(
            Rect.FromLTRB(452.0, 70.0, 666.0, 230.0),
            tester.GetRect(Find.Ancestor(
                of: Find.Text(TestMenu.SubMenu10.Label),
                matching: Find.ByType<Material.Material>()).At(1)));

        // Close and make sure it goes back where it was.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(22.0, 22.0, 778.0, 70.0), tester.GetRect(Find.ByType<MenuBar>()));
    }

    [Fact(DisplayName = "visual attributes can be set")]
    public void VisualAttributesCanBeSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new Row(children: [
                new Expanded(child: new MenuBar(
                    style: new MenuStyle(
                        elevation: WidgetStateProperty<double?>.All(10),
                        backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red)),
                    children: CreateTestMenus(onPressed: OnPressed)))
            ]),
            new Expanded(child: new Placeholder())
        ]))));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 48.0), tester.GetRect(FindMenuPanels()));
        Material.Material material = GetMenuBarMaterial(tester);
        Assert.Equal(10.0, material.Elevation);
        Assert.Equal(MaterialColors.Red, material.Color);
    }

    [Fact(DisplayName = "MenuAnchor clip behavior")]
    public void MenuAnchorClipBehavior()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            menuChildren: [new MenuItemButton(child: new Text("Button 1"))],
            builder: (_, controller, _) =>
            {
                return new FilledButton(
                    onPressed: () =>
                    {
                        controller.Open();
                    },
                    child: new Text("Tap me"));
            })))));
        tester.Tap(Find.Text("Tap me"));
        tester.Pump();

        // Test default clip behavior.
        Assert.Equal(Clip.HardEdge, GetMenuBarMaterial(tester).ClipBehavior);

        // Close the menu.
        tester.TapAt(new Offset(10.0, 10.0));
        tester.PumpAndSettle();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            clipBehavior: Clip.AntiAlias,
            menuChildren: [new MenuItemButton(child: new Text("Button 1"))],
            builder: (_, controller, _) =>
            {
                return new FilledButton(
                    onPressed: () =>
                    {
                        controller.Open();
                    },
                    child: new Text("Tap me"));
            })))));
        tester.Tap(Find.Text("Tap me"));
        tester.Pump();

        // Test custom clip behavior.
        Assert.Equal(Clip.AntiAlias, GetMenuBarMaterial(tester).ClipBehavior);
    }

    [Fact(DisplayName = "open and close works")]
    public void OpenAndCloseWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        Assert.Empty(Opened);
        Assert.Empty(Closed);

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1 }, Opened);
        Assert.Empty(Closed);
        Opened.Clear();
        Closed.Clear();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu11 }, Opened);
        Assert.Empty(Closed);
        Opened.Clear();
        Closed.Clear();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu11 }, Closed);
        Opened.Clear();
        Closed.Clear();

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu0 }, Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1 }, Closed);
    }

    [Fact(DisplayName = "Menus close and consume tap when open and tapped outside")]
    public void MenusCloseAndConsumeTapWhenOpenAndTappedOutside()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp(
            consumesOutsideTap: true,
            onPressed: OnPressed,
            onOpen: OnOpen,
            onClose: OnClose));

        Assert.Empty(Opened);
        Assert.Empty(Closed);

        // Doesn't consume tap when the menu is closed.
        tester.Tap(Find.Text(TestMenu.OutsideButton.Label));
        tester.Pump();
        Assert.Equal(new List<TestMenu> { TestMenu.OutsideButton }, Selected);
        Selected.Clear();

        tester.Tap(Find.Text(TestMenu.AnchorButton.Label));
        tester.Pump();
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Opened);
        Assert.Empty(Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Selected);
        Opened.Clear();
        Closed.Clear();
        Selected.Clear();

        tester.Tap(Find.Text(TestMenu.OutsideButton.Label));
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Closed);
        // When the menu is open, don't expect the outside button to be selected:
        // it's supposed to consume the key down.
        Assert.Empty(Selected);
        Selected.Clear();
        Opened.Clear();
        Closed.Clear();
    }

    [Fact(DisplayName = "Menus close and don't consume tap when open and tapped outside")]
    public void MenusCloseAndDonTConsumeTapWhenOpenAndTappedOutside()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildTestApp(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose));

        Assert.Empty(Opened);
        Assert.Empty(Closed);

        // Doesn't consume tap when the menu is closed.
        tester.Tap(Find.Text(TestMenu.OutsideButton.Label));
        tester.Pump();
        Assert.Equal(new List<TestMenu> { TestMenu.OutsideButton }, Selected);
        Selected.Clear();

        tester.Tap(Find.Text(TestMenu.AnchorButton.Label));
        tester.Pump();
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Opened);
        Assert.Empty(Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Selected);
        Opened.Clear();
        Closed.Clear();
        Selected.Clear();

        tester.Tap(Find.Text(TestMenu.OutsideButton.Label));
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.AnchorButton }, Closed);
        // Because consumesOutsideTap is false, this is expected to receive its
        // tap.
        Assert.Equal(new List<TestMenu> { TestMenu.OutsideButton }, Selected);
        Selected.Clear();
        Opened.Clear();
        Closed.Clear();
    }

    [Fact(DisplayName = "select works")]
    public void SelectWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1, TestMenu.SubMenu11 }, Opened);
        Opened.Clear();
        tester.Tap(Find.Text(TestMenu.SubSubMenu110.Label));
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.SubSubMenu110 }, Selected);

        // Selecting a non-submenu item should close all the menus.
        Assert.Empty(Opened);
        Finds.Nothing(Find.Text(TestMenu.SubSubMenu110.Label));
        Finds.Nothing(Find.Text(TestMenu.SubMenu11.Label));
    }

    [DebugOnlyFact(DisplayName = "diagnostics")]
    public void Diagnostics()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var item = new MenuItemButton(
            shortcut: new SingleActivator(LogicalKeyboardKey.KeyA),
            child: new Text("label2"));
        var menuBar = new MenuBar(
            controller: _controller,
            style: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red),
                elevation: new WidgetStatePropertyAll<double?>(10.0)),
            children: [item]);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: menuBar)));
        tester.Pump();

        var builder = new DiagnosticPropertiesBuilder();
        menuBar.DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        var red = new Color(0xfff44336);
        Assert.Equal(
            $"style: MenuStyle#00000(backgroundColor: WidgetStatePropertyAll(MaterialColor(primary value: {red})), "
            + "elevation: WidgetStatePropertyAll(10.0))\n"
            + "clipBehavior: Clip.none",
            FrameworkDartTester.IgnoringHashCodes(string.Join("\n", description)));
    }

    [DebugOnlyFact(DisplayName = "menus can be traversed multiple times")]
    public void MenusCanBeTraversedMultipleTimes()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/150334
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuItemButton(autofocus: true, onPressed: () => { }, child: new Text("External Focus")),
            new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose))
        ]))));

        ListenForFocusChanges();

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"External Focus\"))", _focusedMenu);

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "keyboard tab traversal works")]
    public void KeyboardTabTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)),
            new Expanded(child: new Placeholder())
        ]))));

        ListenForFocusChanges();

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.PumpAndSettle();

        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Opened.Clear();
        Closed.Clear();

        // Test closing a menu with enter.
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.Empty(Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu0 }, Closed);
    }

    [DebugOnlyFact(DisplayName = "keyboard directional traversal works")]
    public void KeyboardDirectionalTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        ListenForFocusChanges();

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Open the next submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        // Go back, close the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Move up, should close the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        // Move down, should reopen the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Open the next submenu again.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 111\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 112\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 113\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 113\"))", _focusedMenu);

        // Since this is a leaf off of a vertical menu, moving left should
        // return to this menu's parent button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Moving left while in a first-level submenu should focus the
        // previous top-level menubar anchor.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        // Pressing arrowup from a top-level menubar anchor should focus the last
        // item in that anchor's submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);
        tester.Pump();

        // Enter the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        // Move to next top-level menu button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "keyboard directional traversal works in RTL mode")]
    public void KeyboardDirectionalTraversalWorksInRTLMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Material.Material(child: new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose))))));

        ListenForFocusChanges();

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Open the next submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        // Go back, close the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Move up, should close the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        // Move down, should reopen the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Open the next submenu again.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 111\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 112\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 113\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 113\"))", _focusedMenu);

        // Since this is a leaf off of a vertical menu, moving right should
        // return to this menu's parent button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Moving left while in a first-level submenu should focus the
        // previous top-level menubar anchor.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        // Pressing arrowup from a top-level menubar anchor should focus the last
        // item in that anchor's submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        // Enter the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);

        // Move to next top-level menu button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "MenuAnchor tab traversal works")]
    public void MenuAnchorTabTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/144381
        var buttonFocusNode = new FocusNode(debugLabel: TestMenu.AnchorButton.Label);
        AddTearDown(() => buttonFocusNode.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuAnchor(
                childFocusNode: buttonFocusNode,
                menuChildren: [
                    new MenuItemButton(onPressed: () => { }, child: new Text("start")),
                    ..CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)
                ],
                builder: (_, controller, _) =>
                {
                    return new TextButton(
                        focusNode: buttonFocusNode,
                        onPressed: () =>
                        {
                            if (controller.IsOpen)
                            {
                                controller.Close();
                            }
                            else
                            {
                                controller.Open();
                            }
                        },
                        child: new Text(TestMenu.AnchorButton.Label));
                })
        ]))));

        ListenForFocusChanges();

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);

        // Directional traversal doesn't work until a menu item is focused.
        // To start focusing, hover over the first menu item.
        HoverOver(tester, Find.Text("start"));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"start\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"start\"))", _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
        Opened.Clear();
        Closed.Clear();

        // Test closing a menu with enter.
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.Empty(Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu0 }, Closed);
    }

    [DebugOnlyFact(DisplayName = "MenuAnchor LTR directional traversal works")]
    public void MenuAnchorLTRDirectionalTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var buttonFocusNode = new FocusNode(debugLabel: TestMenu.AnchorButton.Label);
        AddTearDown(() => buttonFocusNode.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuAnchor(
                childFocusNode: buttonFocusNode,
                menuChildren: [
                    new MenuItemButton(onPressed: () => { }, child: new Text("start")),
                    ..CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)
                ],
                builder: (_, controller, _) =>
                {
                    return new TextButton(
                        focusNode: buttonFocusNode,
                        onPressed: () =>
                        {
                            if (controller.IsOpen)
                            {
                                controller.Close();
                            }
                            else
                            {
                                controller.Open();
                            }
                        },
                        child: new Text("Open"));
                })
        ]))));

        ListenForFocusChanges();

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);
        Finds.OneWidget(Find.Text("start"));

        // Directional traversal doesn't work until a menu item is focused.
        // To start focusing, hover over the first menu item.
        HoverOver(tester, Find.Text("start"));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"start\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.OneWidget(Find.Text("Sub Menu 00"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 00\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 01\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 02\"))", _focusedMenu);

        // We're at the deepest menu on a LTR menu, so arrow right should not change focus.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 02\"))", _focusedMenu);

        // Arrow left should move focus to the parent anchor.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.Nothing(Find.Text("Sub Menu 00"));

        // We're at the root menu, so arrow left should not change focus and
        // should not open the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.Nothing(Find.Text("Sub Menu 00"));

        // Open the submenu again.
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.OneWidget(Find.Text("Sub Menu 00"));

        // Close all menus.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);
        Finds.Nothing(Find.ByType<MenuItemButton>());
    }

    [DebugOnlyFact(DisplayName = "MenuAnchor RTL directional traversal works")]
    public void MenuAnchorRTLDirectionalTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/119532
        var buttonFocusNode = new FocusNode(debugLabel: TestMenu.AnchorButton.Label);
        AddTearDown(() => buttonFocusNode.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Material.Material(child: new Column(children: [
                new MenuAnchor(
                    childFocusNode: buttonFocusNode,
                    menuChildren: [
                        new MenuItemButton(onPressed: () => { }, child: new Text("start")),
                        ..CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)
                    ],
                    builder: (_, controller, _) =>
                    {
                        return new TextButton(
                            focusNode: buttonFocusNode,
                            onPressed: () =>
                            {
                                if (controller.IsOpen)
                                {
                                    controller.Close();
                                }
                                else
                                {
                                    controller.Open();
                                }
                            },
                            child: new Text("Open"));
                    })
            ])))));

        ListenForFocusChanges();

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);
        Finds.OneWidget(Find.Text("start"));

        // Directional traversal doesn't work until a menu item is focused.
        // To start focusing, hover over the first menu item.
        HoverOver(tester, Find.Text("start"));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"start\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.OneWidget(Find.Text("Sub Menu 00"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 00\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 01\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 02\"))", _focusedMenu);

        // We're at the deepest menu on a RTL menu, so arrow left should not change focus.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 02\"))", _focusedMenu);

        // Arrow right should move focus to the parent anchor.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.Nothing(Find.Text("Sub Menu 00"));

        // We're at the root menu, so arrow right should not change focus and
        // should not open the submenu.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.Nothing(Find.Text("Sub Menu 00"));

        // Open the submenu again.
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);
        Finds.OneWidget(Find.Text("Sub Menu 00"));

        // Close all menus.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Assert.Equal(TestMenu.AnchorButton.Label, _focusedMenu);
        Finds.Nothing(Find.ByType<MenuItemButton>());
    }

    [DebugOnlyFact(DisplayName = "hover traversal works")]
    public void HoverTraversalWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        ListenForFocusChanges();

        // Hovering when the menu is not yet open does nothing.
        HoverOver(tester, Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();
        Assert.Null(_focusedMenu);

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        // Hovering when the menu is already  open does nothing.
        HoverOver(tester, Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 0\"))", _focusedMenu);

        // Hovering over the other main menu items opens them now.
        HoverOver(tester, Find.Text(TestMenu.MainMenu2.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);

        HoverOver(tester, Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        // Hovering over the menu items focuses them.
        HoverOver(tester, Find.Text(TestMenu.SubMenu10.Label));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        HoverOver(tester, Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        HoverOver(tester, Find.Text(TestMenu.SubSubMenu110.Label));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Sub Menu 110\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "hover traversal invalidates directional focus scope data")]
    public void HoverTraversalInvalidatesDirectionalFocusScopeData()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/150910.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        ListenForFocusChanges();

        // Have to open a menu initially to start things going.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        HoverOver(tester, Find.Text(TestMenu.SubMenu12.Label));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        // Move pointer to disabled menu.
        HoverOver(tester, Find.Text(TestMenu.MainMenu5.Label));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal("SubmenuButton(Text(\"Sub Menu 11\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 10\"))", _focusedMenu);

        HoverOver(tester, Find.Text(TestMenu.SubMenu12.Label));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.Equal("MenuItemButton(Text(\"Sub Menu 12\"))", _focusedMenu);
    }

    [Fact(DisplayName = "hoverOpenDelay delays when a SubmenuButton opens")]
    public void HoverOpenDelayDelaysWhenASubmenuButtonOpens()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SubmenuButton(
            hoverOpenDelay: Ms(500),
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))],
            child: new Text("Submenu")))));

        // Hover over the submenu button
        HoverOver(tester, Find.Text("Submenu"));
        tester.Pump(Ms(499));

        Finds.Nothing(Find.Text("Item 0"));

        tester.Pump(Ms(1));

        // Menu should now be open
        Finds.OneWidget(Find.Text("Item 0"));
    }

    [Fact(DisplayName = "hoverOpenDelay can be cancelled")]
    public void HoverOpenDelayCanBeCancelled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new Text("Outside"),
            new SubmenuButton(
                hoverOpenDelay: Ms(500),
                menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))],
                child: new Text("Submenu"))
        ]))));

        // Hover over the submenu button
        HoverOver(tester, Find.Text("Submenu"));
        tester.Pump(Ms(499));

        Finds.Nothing(Find.Text("Item 0"));

        // Move hover away before the delay completes
        HoverOver(tester, Find.Text("Outside"));
        tester.Pump(Ms(1));

        Finds.Nothing(Find.Text("Item 0"));
    }

    [Fact(DisplayName = "hoverOpenDelay restarts after cancellation")]
    public void HoverOpenDelayRestartsAfterCancellation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new Text("Outside"),
            new SubmenuButton(
                hoverOpenDelay: Ms(500),
                menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))],
                child: new Text("Submenu"))
        ]))));

        HoverOver(tester, Find.Text("Submenu"));
        tester.Pump(Ms(499));

        Finds.Nothing(Find.Text("Item 0"));

        HoverOver(tester, Find.Text("Outside"));
        tester.Pump(Ms(1));

        Finds.Nothing(Find.Text("Item 0"));

        HoverOver(tester, Find.Text("Submenu"));
        tester.Pump(Ms(500));

        Finds.OneWidget(Find.Text("Item 0"));
    }

    [DebugOnlyFact(DisplayName = "Throws if non-zero hoverOpenDelay is applied to MenuBar items")]
    public void ThrowsIfNonZeroHoverOpenDelayIsAppliedToMenuBarItems()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(children: [
            new SubmenuButton(
                hoverOpenDelay: Ms(1),
                menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))],
                child: new Text("Submenu"))
        ]))));

        // Should throw because MenuBar items cannot have a hoverOpenDelay
        FlutterError value1 = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Contains(
            "A non-zero hoverOpenDelay was used in a top-level SubmenuButton situated in a MenuBar",
            value1.Message);
    }

    [DebugOnlyFact(DisplayName = "scrolling does not trigger hover traversal")]
    public void ScrollingDoesNotTriggerHoverTraversal()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/150911.
        var scrolledMenuItemKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            style: new MenuStyle(fixedSize: new WidgetStatePropertyAll<Size?>(Size.FromHeight(200))),
            controller: _controller,
            menuChildren: [
                ..Enumerable.Range(0, 20).Select(i => new MenuItemButton(
                    key: i == 15 ? scrolledMenuItemKey : null,
                    onPressed: () => { },
                    child: new Text($"Item {i}")))
            ]))));

        ListenForFocusChanges();

        _controller.Open();
        tester.PumpAndSettle();

        HoverOver(tester, Find.Text("Item 1"));
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Item 1\"))", _focusedMenu);

        // Scroll the menu while the pointer is over a menu item. The focus should
        // not change.
        tester.RenderObject<RenderObject>(Find.Text("Item 15")).ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal("MenuItemButton(Text(\"Item 1\"))", _focusedMenu);

        // Traverse with the keyboard to test that the menu scrolls without hover
        // focus affecting the focused menu.
        for (int i = 2; i < 20; i++)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
            tester.Pump();
            Assert.Equal($"MenuItemButton(Text(\"Item {i}\"))", _focusedMenu);
        }
    }

    [Fact(DisplayName = "menus close on ancestor scroll")]
    public void MenusCloseOnAncestorScroll()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SingleChildScrollView(
            controller: scrollController,
            child: new Container(
                height: 1000,
                alignment: Alignment.Center,
                child: new MenuBar(
                    controller: _controller,
                    children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))))));

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Assert.NotEmpty(Opened);
        Assert.Empty(Closed);
        Opened.Clear();

        scrollController.JumpTo(1000);
        tester.Pump();

        Assert.Empty(Opened);
        Assert.NotEmpty(Closed);
    }

    [Fact(DisplayName = "menus do not close on root menu internal scroll")]
    public void MenusDoNotCloseOnRootMenuInternalScroll()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/122168.
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        bool rootOpened = false;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                menuButtonTheme: new MenuButtonThemeData(
                    style: TextButton.StyleFrom(minimumSize: Size.FromHeight(200)))),
            home: new Material.Material(child: new SingleChildScrollView(
                controller: scrollController,
                child: new Container(
                    height: 1000,
                    alignment: Alignment.TopLeft,
                    child: new MenuAnchor(
                        controller: _controller,
                        alignmentOffset: new Offset(0, 10),
                        builder: (_, controller, _) =>
                        {
                            return FilledButton.Tonal(
                                onPressed: () =>
                                {
                                    if (controller.IsOpen)
                                    {
                                        controller.Close();
                                    }
                                    else
                                    {
                                        controller.Open();
                                    }
                                },
                                child: new Text("Show menu"));
                        },
                        onOpen: () =>
                        {
                            rootOpened = true;
                        },
                        onClose: () =>
                        {
                            rootOpened = false;
                        },
                        menuChildren: CreateTestMenus(
                            onPressed: OnPressed,
                            onOpen: OnOpen,
                            onClose: OnClose,
                            includeExtraGroups: true)))))));

        tester.Tap(Find.Text("Show menu"));
        tester.Pump();
        Assert.True(rootOpened);

        // Hover the first item.
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        tester.SendEventToBinding(pointer.Hover(tester.GetCenter(Find.Text(TestMenu.MainMenu0.Label))));
        tester.Pump();
        Assert.NotEmpty(Opened);

        // Menus do not close on internal scroll.
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 30.0)));
        tester.Pump();
        Assert.True(rootOpened);
        Assert.Empty(Closed);

        // Menus close on external scroll.
        scrollController.JumpTo(1000);
        tester.Pump();
        Assert.False(rootOpened);
        Assert.NotEmpty(Closed);
    }

    [Fact(DisplayName = "menus close on view size change")]
    public void MenusCloseOnViewSizeChange()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        var mediaQueryData = MediaQueryData.FromView(tester.View);

        Widget Build(Size size)
        {
            return new MaterialApp(home: new Material.Material(child: new MediaQuery(
                data: mediaQueryData.CopyWith(size: size),
                child: new SingleChildScrollView(
                    controller: scrollController,
                    child: new Container(
                        height: 1000,
                        alignment: Alignment.Center,
                        child: new MenuBar(
                            controller: _controller,
                            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))))));
        }

        tester.PumpWidget(Build(mediaQueryData.Size));

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Assert.NotEmpty(Opened);
        Assert.Empty(Closed);
        Opened.Clear();

        var smallSize = new Size(200, 200);
        ChangeSurfaceSize(tester, smallSize);

        tester.PumpWidget(Build(smallSize));
        tester.Pump();

        Assert.Empty(Opened);
        Assert.NotEmpty(Closed);
    }

    // Regression test for
    // https://github.com/flutter/flutter/issues/119532#issuecomment-2274705565.
    [DebugOnlyFact(DisplayName = "Shortcuts of MenuAnchor do not rely on WidgetsApp.shortcuts")]
    public void ShortcutsOfMenuAnchorDoNotRelyOnWidgetsAppShortcuts()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // MenuAnchor used to rely on WidgetsApp.shortcuts for menu navigation,
        // which is a problem for Web because the Web uses a special set of
        // default shortcuts that define arrow keys as scrolling instead of
        // traversing, and therefore arrow keys won't enter submenus when the
        // focus is on MenuAnchor.
        //
        // This test verifies that `MenuAnchor`'s shortcuts continues to work even
        // when `WidgetsApp.shortcuts` contains nothing.
        var childNode = new FocusNode(debugLabel: "Dropdown Inkwell");
        AddTearDown(() => childNode.Dispose());

        tester.PumpWidget(new MaterialApp(
            shortcuts: new Dictionary<ShortcutActivator, Intent>(),
            home: new Scaffold(body: new MenuAnchor(
                childFocusNode: childNode,
                menuChildren: Enumerable.Range(0, 3)
                    .Select<int, Widget>(i => new MenuItemButton(
                        child: new Text($"Submenu item {i}"),
                        onPressed: () => { }))
                    .ToList(),
                builder: (_, controller, _) =>
                {
                    return new InkWell(
                        focusNode: childNode,
                        onTap: () => controller.Open(),
                        child: new Text("Main button"));
                }))));

        ListenForFocusChanges();

        // Open the drop down menu and focus on the MenuAnchor.
        tester.Tap(Find.Text("Main button"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Submenu item 0"));

        // Press arrowDown, and the first submenu button should be focused.
        // This is the critical part. It used to not work on Web.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Submenu item 0\"))", _focusedMenu);

        // Press arrowDown, and the second submenu button should be focused.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal("MenuItemButton(Text(\"Submenu item 1\"))", _focusedMenu);
    }

    private static readonly HashSet<TargetPlatform> Apple = new HashSet<TargetPlatform>
    {
        TargetPlatform.MacOS,
        TargetPlatform.IOS
    };

    private static readonly HashSet<TargetPlatform> NonApple = [.. Enum.GetValues<TargetPlatform>().Except(Apple)];

    public static TheoryData<TargetPlatform> AppleData => [.. Apple];

    public static TheoryData<TargetPlatform> NonAppleData => [.. NonApple];

    [Fact(DisplayName = "Accelerator markers are stripped properly")]
    public void AcceleratorMarkersAreStrippedProperly()
    {
        SetUp1();
        var expected = new Dictionary<string, string>
        {
            ["Plain String"] = "Plain String",
            ["&Simple Accelerator"] = "Simple Accelerator",
            ["&Multiple &Accelerators"] = "Multiple Accelerators",
            ["Whitespace & Accelerators"] = "Whitespace  Accelerators",
            ["&Quoted && Ampersand"] = "Quoted & Ampersand",
            ["Ampersand at End &"] = "Ampersand at End ",
            ["&&Multiple Ampersands &&& &&&A &&&&B &&&&"] = "&Multiple Ampersands & &A &&B &&",
            ["Bohrium 𨨏 Code point U+28A0F"] = "Bohrium 𨨏 Code point U+28A0F"
        };
        List<int> expectedIndices = [-1, 0, 0, -1, 0, -1, 24, -1];
        List<bool> expectedHasAccelerator = [false, true, true, false, true, false, true, false];
        int acceleratorIndex = -1;
        int count = 0;
        foreach (string key in expected.Keys)
        {
            Assert.Equal(
                expected[key],
                MenuAcceleratorLabel.StripAcceleratorMarkers(
                    key,
                    setIndex: index =>
                    {
                        acceleratorIndex = index;
                    }));
            Assert.Equal(expectedIndices[count], acceleratorIndex);
            Assert.Equal(expectedHasAccelerator[count], new MenuAcceleratorLabel(key).HasAccelerator);
            count += 1;
        }
    }

    [Theory(DisplayName = "can invoke menu items")]
    [MemberData(nameof(NonAppleData))]
    public void CanInvokeMenuItems(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose, accelerators: true)))));

        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "m");
        tester.Pump();
        // Makes sure that identical accelerators in parent menu items don't
        // shadow the ones in the children.
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "m");
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu0 }, Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu0 }, Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu00 }, Selected);
        // Selecting a non-submenu item should close all the menus.
        Finds.Nothing(Find.Text(TestMenu.SubMenu00.Label));
        Opened.Clear();
        Closed.Clear();
        Selected.Clear();

        // Invoking several levels deep.
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltRight);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "e");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "1");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "1");
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltRight);
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1, TestMenu.SubMenu11 }, Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu11, TestMenu.MainMenu1 }, Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.SubSubMenu111 }, Selected);
        Opened.Clear();
        Closed.Clear();
        Selected.Clear();
    }

    [Theory(DisplayName = "can combine with regular keyboard navigation")]
    [MemberData(nameof(NonAppleData))]
    public void CanCombineWithRegularKeyboardNavigation(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose, accelerators: true)))));

        // Combining accelerators and regular keyboard navigation works.
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "e");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "1");
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1, TestMenu.SubMenu11 }, Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu11, TestMenu.MainMenu1 }, Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.SubSubMenu110 }, Selected);
    }

    [Theory(DisplayName = "can combine with mouse")]
    [MemberData(nameof(NonAppleData))]
    public void CanCombineWithMouse(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose, accelerators: true)))));

        // Combining accelerators and regular keyboard navigation works.
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "e");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "1");
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubSubMenu112.Label));
        tester.Pump();

        Assert.Equal(new List<TestMenu> { TestMenu.MainMenu1, TestMenu.SubMenu11 }, Opened);
        Assert.Equal(new List<TestMenu> { TestMenu.SubMenu11, TestMenu.MainMenu1 }, Closed);
        Assert.Equal(new List<TestMenu> { TestMenu.SubSubMenu112 }, Selected);
    }

    [Theory(DisplayName = "disabled items don't respond to accelerators")]
    [MemberData(nameof(NonAppleData))]
    public void DisabledItemsDonTRespondToAccelerators(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose, accelerators: true)))));

        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "5");
        tester.Pump();
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Empty(Closed);
        Assert.Empty(Selected);
        // Selecting a non-submenu item should close all the menus.
        Finds.Nothing(Find.Text(TestMenu.SubMenu00.Label));
    }

    [Theory(DisplayName = "Apple platforms don't react to accelerators")]
    [MemberData(nameof(AppleData))]
    public void ApplePlatformsDonTReactToAccelerators(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose, accelerators: true)))));

        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "m");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "m");
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Empty(Closed);
        Assert.Empty(Selected);

        // Or with the option key equivalents.
        tester.SendKeyDownEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "µ");
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.KeyM, character: "µ");
        tester.SendKeyUpEvent(LogicalKeyboardKey.AltLeft);
        tester.Pump();

        Assert.Empty(Opened);
        Assert.Empty(Closed);
        Assert.Empty(Selected);
    }

    [Fact(DisplayName = "Moving a controller to a new instance works")]
    public void MovingAControllerToANewInstanceWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus()))));

        // Open a menu initially.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        // Now pump a new menu with a different UniqueKey to dispose of the opened
        // menu's node, but keep the existing controller.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            key: new UniqueKey(),
            controller: _controller,
            children: CreateTestMenus(includeExtraGroups: true)))));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "closing via controller works")]
    public void ClosingViaControllerWorks()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(
                onPressed: OnPressed,
                onOpen: OnOpen,
                onClose: OnClose,
                shortcuts: new Dictionary<TestMenu, IMenuSerializableShortcut>
                {
                    [TestMenu.SubSubMenu110] = new SingleActivator(LogicalKeyboardKey.KeyA, control: true)
                })))));

        // Open a menu initially.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();
        UnorderedEquals([TestMenu.MainMenu1, TestMenu.SubMenu11], Opened);
        Opened.Clear();
        Closed.Clear();

        // Close menus using the controller.
        _controller.Close();
        tester.Pump();

        // The menu should go away,
        UnorderedEquals([TestMenu.MainMenu1, TestMenu.SubMenu11], Closed);
        Assert.Empty(Opened);
    }

    // Regression test for https://github.com/flutter/flutter/issues/176374.
    [Fact(DisplayName = "internal controller is created when the controller is null")]
    public void InternalControllerIsCreatedWhenTheControllerIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        MenuController? testController = null;

        tester.PumpWidget(new MaterialApp(home: new MenuAnchor(
            controller: _controller,
            menuChildren: [],
            builder: (_, controller, _) =>
            {
                testController = controller;
                return new Text("Anchor");
            })));

        Assert.Equal(_controller, testController);

        tester.PumpWidget(new MaterialApp(home: new MenuAnchor(
            menuChildren: [],
            builder: (_, controller, _) =>
            {
                testController = controller;
                return new Text("Anchor");
            })));

        Assert.NotNull(testController);
        Assert.NotEqual(_controller, testController);
    }

    [Theory(DisplayName = "Shortcut mnemonics are displayed")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShortcutMnemonicsAreDisplayed(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(shortcuts: new Dictionary<TestMenu, IMenuSerializableShortcut>
            {
                [TestMenu.SubSubMenu110] = new SingleActivator(LogicalKeyboardKey.KeyA, control: true),
                [TestMenu.SubSubMenu111] = new SingleActivator(LogicalKeyboardKey.KeyB, shift: true),
                [TestMenu.SubSubMenu112] = new SingleActivator(LogicalKeyboardKey.KeyC, alt: true),
                [TestMenu.SubSubMenu113] = new SingleActivator(LogicalKeyboardKey.KeyD, meta: true)
            })))));

        // Open a menu initially.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Text mnemonic0 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu110.Label));
        Text mnemonic1 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu111.Label));
        Text mnemonic2 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu112.Label));
        Text mnemonic3 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu113.Label));

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
                Assert.Equal("Ctrl+A", mnemonic0.Data);
                Assert.Equal("Shift+B", mnemonic1.Data);
                Assert.Equal("Alt+C", mnemonic2.Data);
                Assert.Equal("Meta+D", mnemonic3.Data);
                break;
            case TargetPlatform.Windows:
                Assert.Equal("Ctrl+A", mnemonic0.Data);
                Assert.Equal("Shift+B", mnemonic1.Data);
                Assert.Equal("Alt+C", mnemonic2.Data);
                Assert.Equal("Win+D", mnemonic3.Data);
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal("⌃ A", mnemonic0.Data);
                Assert.Equal("⇧ B", mnemonic1.Data);
                Assert.Equal("⌥ C", mnemonic2.Data);
                Assert.Equal("⌘ D", mnemonic3.Data);
                break;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(
                includeExtraGroups: true,
                shortcuts: new Dictionary<TestMenu, IMenuSerializableShortcut>
                {
                    [TestMenu.SubSubMenu110] = new SingleActivator(LogicalKeyboardKey.ArrowRight),
                    [TestMenu.SubSubMenu111] = new SingleActivator(LogicalKeyboardKey.ArrowLeft),
                    [TestMenu.SubSubMenu112] = new SingleActivator(LogicalKeyboardKey.ArrowUp),
                    [TestMenu.SubSubMenu113] = new SingleActivator(LogicalKeyboardKey.ArrowDown)
                })))));
        tester.PumpAndSettle();

        mnemonic0 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu110.Label));
        Assert.Equal("→", mnemonic0.Data);
        mnemonic1 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu111.Label));
        Assert.Equal("←", mnemonic1.Data);
        mnemonic2 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu112.Label));
        Assert.Equal("↑", mnemonic2.Data);
        mnemonic3 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu113.Label));
        Assert.Equal("↓", mnemonic3.Data);

        // Try some weirder ones.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(shortcuts: new Dictionary<TestMenu, IMenuSerializableShortcut>
            {
                [TestMenu.SubSubMenu110] = new SingleActivator(LogicalKeyboardKey.Escape),
                [TestMenu.SubSubMenu111] = new SingleActivator(LogicalKeyboardKey.Fn),
                [TestMenu.SubSubMenu112] = new SingleActivator(LogicalKeyboardKey.Enter)
            })))));
        tester.PumpAndSettle();

        mnemonic0 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu110.Label));
        Assert.Equal("Esc", mnemonic0.Data);
        mnemonic1 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu111.Label));
        Assert.Equal("Fn", mnemonic1.Data);
        mnemonic2 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu112.Label));
        Assert.Equal("↵", mnemonic2.Data);
    }

    // Regression test for https://github.com/flutter/flutter/issues/145040.
    [Theory(DisplayName = "CharacterActivator shortcut mnemonics include modifiers")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CharacterActivatorShortcutMnemonicsIncludeModifiers(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: CreateTestMenus(shortcuts: new Dictionary<TestMenu, IMenuSerializableShortcut>
            {
                [TestMenu.SubSubMenu110] = new CharacterActivator("A", control: true),
                [TestMenu.SubSubMenu111] = new CharacterActivator("B", alt: true),
                [TestMenu.SubSubMenu112] = new CharacterActivator("C", meta: true)
            })))));

        // Open a menu initially.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Text mnemonic0 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu110.Label));
        Text mnemonic1 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu111.Label));
        Text mnemonic2 = tester.Widget<Text>(FindMnemonic(TestMenu.SubSubMenu112.Label));

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
                Assert.Equal("Ctrl+A", mnemonic0.Data);
                Assert.Equal("Alt+B", mnemonic1.Data);
                Assert.Equal("Meta+C", mnemonic2.Data);
                break;
            case TargetPlatform.Windows:
                Assert.Equal("Ctrl+A", mnemonic0.Data);
                Assert.Equal("Alt+B", mnemonic1.Data);
                Assert.Equal("Win+C", mnemonic2.Data);
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal("⌃ A", mnemonic0.Data);
                Assert.Equal("⌥ B", mnemonic1.Data);
                Assert.Equal("⌘ C", mnemonic2.Data);
                break;
        }
    }

    [Fact(DisplayName = "leadingIcon is used when set")]
    public void LeadingIconIsUsedWhenSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    menuChildren: [
                        new MenuItemButton(
                            leadingIcon: new Text("leadingIcon"),
                            child: new Text(TestMenu.SubMenu00.Label))
                    ],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Finds.OneWidget(Find.Text("leadingIcon"));
    }

    [DebugOnlyFact(DisplayName = "autofocus is used when set and widget is enabled")]
    public void AutofocusIsUsedWhenSetAndWidgetIsEnabled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ListenForFocusChanges();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new MenuAnchor(
                controller: _controller,
                menuChildren: [
                    new MenuItemButton(
                        autofocus: true,
                        onPressed: () => { },
                        child: new Text(TestMenu.MainMenu0.Label)),
                    new MenuItemButton(onPressed: () => { }, child: new Text(TestMenu.MainMenu1.Label))
                ]),
            new Expanded(child: new Placeholder())
        ]))));

        _controller.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.Equal($"MenuItemButton(Text(\"{TestMenu.MainMenu0.Label}\"))", _focusedMenu);
    }

    [Fact(DisplayName = "trailingIcon is used when set")]
    public void TrailingIconIsUsedWhenSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    menuChildren: [
                        new MenuItemButton(
                            trailingIcon: new Text("trailingIcon"),
                            child: new Text(TestMenu.SubMenu00.Label))
                    ],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Finds.OneWidget(Find.Text("trailingIcon"));
    }

    [DebugOnlyFact(DisplayName = "SubmenuButton uses supplied controller")]
    public void SubmenuButtonUsesSuppliedController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var submenuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    controller: submenuController,
                    menuChildren: [new MenuItemButton(child: new Text(TestMenu.SubMenu00.Label))],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));

        submenuController.Open();
        tester.Pump();
        Finds.OneWidget(Find.Text(TestMenu.SubMenu00.Label));

        submenuController.Close();
        tester.Pump();
        Finds.Nothing(Find.Text(TestMenu.SubMenu00.Label));

        // Now remove the controller and try to control it.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    menuChildren: [new MenuItemButton(child: new Text(TestMenu.SubMenu00.Label))],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));

        Assert.Throws<AssertionError>(() => submenuController.Open());
        tester.Pump();
        Finds.Nothing(Find.Text(TestMenu.SubMenu00.Label));
    }

    [DebugOnlyFact(DisplayName = "diagnostics")]
    public void Diagnostics2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var style = new ButtonStyle(
            Shape: WidgetStateProperty<OutlinedBorder?>.All(new StadiumBorder()),
            Elevation: WidgetStateProperty<double?>.All(10.0),
            BackgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red));
        var menuStyle = new MenuStyle(
            shape: WidgetStateProperty<OutlinedBorder?>.All(new RoundedRectangleBorder()),
            elevation: WidgetStateProperty<double?>.All(20.0),
            backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green));
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    style: style,
                    menuStyle: menuStyle,
                    menuChildren: [new MenuItemButton(style: style, child: new Text(TestMenu.SubMenu00.Label))],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));

        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        SubmenuButton submenu = tester.Widget<SubmenuButton>(Find.ByType<SubmenuButton>());
        var builder = new DiagnosticPropertiesBuilder();
        submenu.DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            [
                "focusNode: null",
                "menuStyle: MenuStyle#00000(backgroundColor: WidgetStatePropertyAll(MaterialColor(primary "
                    + $"value: {new Color(0xff4caf50)})), elevation: WidgetStatePropertyAll(20.0), shape: "
                    + "WidgetStatePropertyAll(RoundedRectangleBorder(BorderSide(width: 0.0, style: none), "
                    + "BorderRadius.zero)))",
                "alignmentOffset: null",
                "clipBehavior: hardEdge"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "MenuItemButton respects closeOnActivate property")]
    public void MenuItemButtonRespectsCloseOnActivateProperty()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            controller: controller,
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Button 1"))],
            builder: (_, controller, _) =>
            {
                return new FilledButton(
                    onPressed: () =>
                    {
                        controller.Open();
                    },
                    child: new Text("Tap me"));
            })))));

        tester.Tap(Find.Text("Tap me"));
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 1);

        // Taps the MenuItemButton which should close the menu.
        tester.Tap(Find.Text("Button 1"));
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 0);

        tester.PumpAndSettle();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            controller: controller,
            menuChildren: [
                new MenuItemButton(closeOnActivate: false, onPressed: () => { }, child: new Text("Button 1"))
            ],
            builder: (_, controller, _) =>
            {
                return new FilledButton(
                    onPressed: () =>
                    {
                        controller.Open();
                    },
                    child: new Text("Tap me"));
            })))));

        tester.Tap(Find.Text("Tap me"));
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 1);

        // Taps the MenuItemButton which shouldn't close the menu.
        tester.Tap(Find.Text("Button 1"));
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 1);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/129439.
    [Fact(DisplayName = "MenuItemButton does not overflow when child is long")]
    public void MenuItemButtonDoesNotOverflowWhenChildIsLong()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            child: new MenuItemButton(
                overflowAxis: Axis.Vertical,
                onPressed: () => { },
                child: new Text("MenuItem Button does not overflow when child is long"))))));

        // No exception should be thrown.
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "MenuItemButton layout is updated by overflowAxis")]
    public void MenuItemButtonLayoutIsUpdatedByOverflowAxis()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildMenuButton(Axis overflowAxis, bool constrainedLayout = false)
        {
            return new MaterialApp(home: new Scaffold(body: new SizedBox(
                width: constrainedLayout ? 200.0 : null,
                child: new MenuItemButton(
                    overflowAxis: overflowAxis,
                    onPressed: () => { },
                    child: new Text("This is a very long text that will wrap to the multiple lines.")))));
        }

        // Test a long MenuItemButton in an unconstrained layout with vertical overflow axis.
        tester.PumpWidget(BuildMenuButton(overflowAxis: Axis.Vertical));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<MenuItemButton>()));

        // Test a long MenuItemButton in an unconstrained layout with horizontal overflow axis.
        tester.PumpWidget(BuildMenuButton(overflowAxis: Axis.Horizontal));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<MenuItemButton>()));

        // Test a long MenuItemButton in a constrained layout with vertical overflow axis.
        tester.PumpWidget(BuildMenuButton(overflowAxis: Axis.Vertical, constrainedLayout: true));
        Assert.Equal(new Size(200.0, 120.0), tester.GetSize(Find.ByType<MenuItemButton>()));

        // Test a long MenuItemButton in a constrained layout with horizontal overflow axis.
        tester.PumpWidget(BuildMenuButton(overflowAxis: Axis.Horizontal, constrainedLayout: true));
        Assert.Equal(new Size(200.0, 48.0), tester.GetSize(Find.ByType<MenuItemButton>()));
        // This should throw an error.
        object exception = tester.TakeException()!;
        Assert.IsAssignableFrom<AssertionError>(exception);
    }

    [Fact(DisplayName = "MenuItemButton.styleFrom overlayColor overrides default overlay color")]
    public void MenuItemButtonStyleFromOverlayColorOverridesDefaultOverlayColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var overlayColor = new Color(0xffff0000);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new MenuItemButton(
            style: MenuItemButton.StyleFrom(overlayColor: overlayColor),
            onPressed: () => { },
            child: new Text("MenuItem")))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<MenuItemButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
    }

    // Regression test for https://github.com/flutter/flutter/issues/147479.
    [Fact(DisplayName = "MenuItemButton can build when its child is null")]
    public void MenuItemButtonCanBuildWhenItsChildIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            child: new MenuItemButton()))));

        Assert.Null(tester.TakeException());
    }

    private static List<Rect> CollectMenuItemRects()
    {
        List<Rect> menuRects = [];
        List<Element> candidates = Find.ByType<SubmenuButton>().Evaluate().ToList();
        foreach (var candidate in candidates)
        {
            var box = ((RenderBox)candidate.RenderObject!);
            Offset topLeft = box.LocalToGlobal(box.Size.TopLeft(Offset.Zero));
            Offset bottomRight = box.LocalToGlobal(box.Size.BottomRight(Offset.Zero));
            menuRects.Add(Rect.FromPoints(topLeft, bottomRight));
        }
        return menuRects;
    }

    private static List<Rect> CollectSubmenuRects()
    {
        List<Rect> menuRects = [];
        List<Element> candidates = FindMenuPanels().Evaluate().ToList();
        foreach (var candidate in candidates)
        {
            var box = ((RenderBox)candidate.RenderObject!);
            Offset topLeft = box.LocalToGlobal(box.Size.TopLeft(Offset.Zero));
            Offset bottomRight = box.LocalToGlobal(box.Size.BottomRight(Offset.Zero));
            menuRects.Add(Rect.FromPoints(topLeft, bottomRight));
        }
        return menuRects;
    }

    [Fact(DisplayName = "unconstrained menus show up in the right place in LTR")]
    public void UnconstrainedMenusShowUpInTheRightPlaceInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Column(children: [
                new Row(children: [
                    new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                ]),
                new Expanded(child: new Placeholder())
            ]))));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Finds.NWidgets(Find.ByType<SubmenuButton>(), 5);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(4.0, 0.0, 112.0, 48.0),
                Rect.FromLTRB(112.0, 0.0, 220.0, 48.0),
                Rect.FromLTRB(112.0, 104.0, 326.0, 152.0),
                Rect.FromLTRB(220.0, 0.0, 328.0, 48.0),
                Rect.FromLTRB(328.0, 0.0, 506.0, 48.0)
             },
            CollectMenuItemRects());
    }

    [Fact(DisplayName = "unconstrained menus show up in the right place in RTL")]
    public void UnconstrainedMenusShowUpInTheRightPlaceInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(child: new Column(children: [
                    new Row(children: [
                        new Expanded(child: new MenuBar(children: CreateTestMenus(onPressed: OnPressed)))
                    ]),
                    new Expanded(child: new Placeholder())
                ])))));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Finds.NWidgets(Find.ByType<SubmenuButton>(), 5);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(688.0, 0.0, 796.0, 48.0),
                Rect.FromLTRB(580.0, 0.0, 688.0, 48.0),
                Rect.FromLTRB(474.0, 104.0, 688.0, 152.0),
                Rect.FromLTRB(472.0, 0.0, 580.0, 48.0),
                Rect.FromLTRB(294.0, 0.0, 472.0, 48.0)
             },
            CollectMenuItemRects());
    }

    [Fact(DisplayName = "constrained menus show up in the right place in LTR")]
    public void ConstrainedMenusShowUpInTheRightPlaceInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(300, 300));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Column(children: [
                        new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
                        new Expanded(child: new Placeholder())
                    ])));
            })));
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Finds.NWidgets(Find.ByType<SubmenuButton>(), 5);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(4.0, 0.0, 112.0, 48.0),
                Rect.FromLTRB(112.0, 0.0, 220.0, 48.0),
                Rect.FromLTRB(86.0, 104.0, 300.0, 152.0),
                Rect.FromLTRB(220.0, 0.0, 328.0, 48.0),
                Rect.FromLTRB(328.0, 0.0, 506.0, 48.0)
             },
            CollectMenuItemRects());
    }

    [Fact(DisplayName = "tapping MenuItemButton with null focus node")]
    public void TappingMenuItemButtonWithNullFocusNode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        FocusNode? buttonFocusNode = new FocusNode();

        // Build our app and trigger a frame.
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new MenuAnchor(
                menuChildren: [
                    new MenuItemButton(
                        focusNode: buttonFocusNode,
                        closeOnActivate: false,
                        child: new Text("Set focus to null"),
                        onPressed: () =>
                        {
                            setState(() =>
                            {
                                buttonFocusNode?.Dispose();
                                buttonFocusNode = null;
                            });
                        })
                ],
                builder: (_, controller, _) =>
                {
                    return new TextButton(
                        onPressed: () =>
                        {
                            if (controller.IsOpen)
                            {
                                controller.Close();
                            }
                            else
                            {
                                controller.Open();
                            }
                        },
                        child: new Text("OPEN MENU"));
                });
        })));

        tester.Tap(Find.Text("OPEN MENU"));
        tester.Pump();

        Finds.OneWidget(Find.Text("Set focus to null"));

        tester.Tap(Find.Text("Set focus to null"));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "constrained menus show up in the right place in RTL")]
    public void ConstrainedMenusShowUpInTheRightPlaceInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(300, 300));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Material.Material(child: new Column(children: [
                        new MenuBar(children: CreateTestMenus(onPressed: OnPressed)),
                        new Expanded(child: new Placeholder())
                    ])));
            })));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Finds.NWidgets(Find.ByType<SubmenuButton>(), 5);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(188.0, 0.0, 296.0, 48.0),
                Rect.FromLTRB(80.0, 0.0, 188.0, 48.0),
                Rect.FromLTRB(0.0, 104.0, 214.0, 152.0),
                Rect.FromLTRB(-28.0, 0.0, 80.0, 48.0),
                Rect.FromLTRB(-206.0, 0.0, -28.0, 48.0)
             },
            CollectMenuItemRects());
    }

    [Fact(DisplayName = "constrained menus show up in the right place with offset in LTR")]
    public void ConstrainedMenusShowUpInTheRightPlaceWithOffsetInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new MenuAnchor(
                            menuChildren: [
                                new SubmenuButton(
                                    alignmentOffset: new Offset(10, 0),
                                    menuChildren: [
                                        new SubmenuButton(
                                            menuChildren: [
                                                new SubmenuButton(
                                                    alignmentOffset: new Offset(10, 0),
                                                    menuChildren: [
                                                        new SubmenuButton(
                                                            menuChildren: [],
                                                            child: new Text("SubMenuButton4"))
                                                    ],
                                                    child: new Text("SubMenuButton3"))
                                            ],
                                            child: new Text("SubMenuButton2"))
                                    ],
                                    child: new Text("SubMenuButton1"))
                            ],
                            builder: (_, controller, _) =>
                            {
                                return new FilledButton(
                                    onPressed: () =>
                                    {
                                        if (controller.IsOpen)
                                        {
                                            controller.Close();
                                        }
                                        else
                                        {
                                            controller.Open();
                                        }
                                    },
                                    child: new Text("Tap me"));
                            })));
            })));
        tester.Pump();

        tester.Tap(Find.Text("Tap me"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton1"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton2"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton3"));
        tester.Pump();

        Finds.NWidgets(Find.ByType<SubmenuButton>(), 4);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(0.0, 48.0, 256.0, 112.0),
                Rect.FromLTRB(266.0, 48.0, 522.0, 112.0),
                Rect.FromLTRB(522.0, 48.0, 778.0, 112.0),
                Rect.FromLTRB(256.0, 48.0, 512.0, 112.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "constrained menus show up in the right place with offset in RTL")]
    public void ConstrainedMenusShowUpInTheRightPlaceWithOffsetInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Align(
                        alignment: Alignment.TopRight,
                        child: new MenuAnchor(
                            menuChildren: [
                                new SubmenuButton(
                                    alignmentOffset: new Offset(10, 0),
                                    menuChildren: [
                                        new SubmenuButton(
                                            menuChildren: [
                                                new SubmenuButton(
                                                    alignmentOffset: new Offset(10, 0),
                                                    menuChildren: [
                                                        new SubmenuButton(
                                                            menuChildren: [],
                                                            child: new Text("SubMenuButton4"))
                                                    ],
                                                    child: new Text("SubMenuButton3"))
                                            ],
                                            child: new Text("SubMenuButton2"))
                                    ],
                                    child: new Text("SubMenuButton1"))
                            ],
                            builder: (_, controller, _) =>
                            {
                                return new FilledButton(
                                    onPressed: () =>
                                    {
                                        if (controller.IsOpen)
                                        {
                                            controller.Close();
                                        }
                                        else
                                        {
                                            controller.Open();
                                        }
                                    },
                                    child: new Text("Tap me"));
                            })));
            })));
        tester.Pump();

        tester.Tap(Find.Text("Tap me"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton1"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton2"));
        tester.Pump();
        tester.Tap(Find.Text("SubMenuButton3"));
        tester.Pump();

        Finds.NWidgets(Find.ByType<SubmenuButton>(), 4);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(544.0, 48.0, 800.0, 112.0),
                Rect.FromLTRB(278.0, 48.0, 534.0, 112.0),
                Rect.FromLTRB(22.0, 48.0, 278.0, 112.0),
                Rect.FromLTRB(288.0, 48.0, 544.0, 112.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "vertically constrained menus are positioned above the anchor by default")]
    public void VerticallyConstrainedMenusArePositionedAboveTheAnchorByDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Align(
                        alignment: Alignment.BottomLeft,
                        child: new MenuAnchor(
                            menuChildren: [new MenuItemButton(child: new Text("Button1"))],
                            builder: (_, controller, _) =>
                            {
                                return new FilledButton(
                                    onPressed: () =>
                                    {
                                        if (controller.IsOpen)
                                        {
                                            controller.Close();
                                        }
                                        else
                                        {
                                            controller.Open();
                                        }
                                    },
                                    child: new Text("Tap me"));
                            })));
            })));

        tester.Pump();
        tester.Tap(Find.Text("Tap me"));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 1);
        // Test the default offset (0, 0) vertical position.
        Assert.Equal(new List<Rect> { Rect.FromLTRB(0.0, 488.0, 122.0, 552.0) }, CollectSubmenuRects());
    }

    [Fact(DisplayName = "vertically constrained menus are positioned above the anchor with the provided offset")]
    public void VerticallyConstrainedMenusArePositionedAboveTheAnchorWithTheProvidedOffset()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ChangeSurfaceSize(tester, new Size(800, 600));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Align(
                        alignment: Alignment.BottomLeft,
                        child: new MenuAnchor(
                            alignmentOffset: new Offset(0, 50),
                            menuChildren: [new MenuItemButton(child: new Text("Button1"))],
                            builder: (_, controller, _) =>
                            {
                                return new FilledButton(
                                    onPressed: () =>
                                    {
                                        if (controller.IsOpen)
                                        {
                                            controller.Close();
                                        }
                                        else
                                        {
                                            controller.Open();
                                        }
                                    },
                                    child: new Text("Tap me"));
                            })));
            })));

        tester.Pump();
        tester.Tap(Find.Text("Tap me"));
        tester.Pump();

        Finds.NWidgets(Find.ByType<MenuItemButton>(), 1);
        // Test the offset (0, 50) vertical position.
        Assert.Equal(new List<Rect> { Rect.FromLTRB(0.0, 438.0, 122.0, 502.0) }, CollectSubmenuRects());
    }

    private static void BuildDensityPaddingApp(
        FrameworkDartTester tester,
        TextDirection textDirection,
        VisualDensity? visualDensity = null,
        EdgeInsetsGeometry? menuPadding = null)
    {
        VisualDensity visualDensityValue = visualDensity ?? VisualDensity.Standard;
        tester.PumpWidget(new MaterialApp(
            theme: (new ThemeData(useMaterial3: false) with { VisualDensity = visualDensityValue }),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(child: new Column(children: [
                    new MenuBar(
                        style: menuPadding is not null
                            ? new MenuStyle(padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(menuPadding))
                            : null,
                        children: CreateTestMenus(onPressed: OnPressed)),
                    new Expanded(child: new Placeholder())
                ])))));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();
        tester.Tap(Find.Text(TestMenu.SubMenu11.Label));
        tester.Pump();
    }

    [Fact(DisplayName = "submenus account for density in LTR")]
    public void SubmenusAccountForDensityInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(tester, textDirection: TextDirection.Ltr);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(145.0, 0.0, 655.0, 48.0),
                Rect.FromLTRB(257.0, 48.0, 471.0, 208.0),
                Rect.FromLTRB(471.0, 96.0, 719.0, 304.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "submenus account for menu density in RTL")]
    public void SubmenusAccountForMenuDensityInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(tester, textDirection: TextDirection.Rtl);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(145.0, 0.0, 655.0, 48.0),
                Rect.FromLTRB(329.0, 48.0, 543.0, 208.0),
                Rect.FromLTRB(81.0, 96.0, 329.0, 304.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "submenus account for compact menu density in LTR")]
    public void SubmenusAccountForCompactMenuDensityInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(tester, visualDensity: VisualDensity.Compact, textDirection: TextDirection.Ltr);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(161.0, 0.0, 639.0, 40.0),
                Rect.FromLTRB(265.0, 40.0, 467.0, 176.0),
                Rect.FromLTRB(467.0, 80.0, 707.0, 256.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "submenus account for compact menu density in RTL")]
    public void SubmenusAccountForCompactMenuDensityInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(tester, visualDensity: VisualDensity.Compact, textDirection: TextDirection.Rtl);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(161.0, 0.0, 639.0, 40.0),
                Rect.FromLTRB(333.0, 40.0, 535.0, 176.0),
                Rect.FromLTRB(93.0, 80.0, 333.0, 256.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "submenus account for padding in LTR")]
    public void SubmenusAccountForPaddingInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(
            tester,
            menuPadding: EdgeInsetsDirectional.Only(start: 10, end: 11, top: 12, bottom: 13),
            textDirection: TextDirection.Ltr);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(138.5, 0.0, 661.5, 73.0),
                Rect.FromLTRB(256.5, 60.0, 470.5, 220.0),
                Rect.FromLTRB(470.5, 108.0, 718.5, 316.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "submenus account for padding in RTL")]
    public void SubmenusAccountForPaddingInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildDensityPaddingApp(
            tester,
            menuPadding: EdgeInsetsDirectional.Only(start: 10, end: 11, top: 12, bottom: 13),
            textDirection: TextDirection.Rtl);
        Assert.Equal(
            new List<Rect> {
                Rect.FromLTRB(138.5, 0.0, 661.5, 73.0),
                Rect.FromLTRB(329.5, 60.0, 543.5, 220.0),
                Rect.FromLTRB(81.5, 108.0, 329.5, 316.0)
             },
            CollectSubmenuRects());
    }

    [Fact(DisplayName = "Menu follows content position when a LayerLink is provided")]
    public void MenuFollowsContentPositionWhenALayerLinkIsProvided()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        var contentKey = new UniqueKey();

        Widget Boilerplate(double bottomInsets)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: bottomInsets)),
                child: new Scaffold(body: new Center(child: new MenuAnchor(
                    controller: controller,
                    layerLink: new LayerLink(),
                    menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Button 1"))],
                    builder: (_, _, _) =>
                    {
                        return new SizedBox(key: contentKey, width: 100, height: 100);
                    })))));
        }

        // Build once without bottom insets and open the menu.
        tester.PumpWidget(Boilerplate(0.0));
        controller.Open();
        tester.Pump();

        // Menu vertical position is just under the content.
        Assert.Equal(tester.GetRect(Find.ByKey(contentKey)).Bottom, tester.GetRect(FindMenuPanels()).Top);

        // Simulate the keyboard opening resizing the view.
        tester.PumpWidget(Boilerplate(100.0));
        tester.Pump();

        // Menu vertical position is just under the content.
        Assert.Equal(tester.GetRect(Find.ByKey(contentKey)).Bottom, tester.GetRect(FindMenuPanels()).Top);
    }

    [Fact(DisplayName = "menu is positioned to avoid the software keyboard")]
    public void MenuIsPositionedToAvoidTheSoftwareKeyboard()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/142921
        // The menu should not extend into the area occupied by the software keyboard.
        var screenSize = new Size(600, 800);
        ChangeSurfaceSize(tester, screenSize);
        double keyboardHeight = 200.0;
        var controller = new MenuController();

        tester.PumpWidget(new MaterialApp(
            builder: (context, child) =>
            {
                return new MediaQuery(
                    data: MediaQuery.Of(context).CopyWith(viewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
                    child: child!);
            },
            home: new Material.Material(child: new Stack(children: [
                new Positioned(
                    left: 100,
                    bottom: keyboardHeight + 100,
                    child: new MenuAnchor(
                        controller: controller,
                        menuChildren: Enumerable.Range(0, 5)
                            .Select<int, Widget>(index =>
                            {
                                return new MenuItemButton(onPressed: () => { }, child: new Text($"Item {index}"));
                            })
                            .ToList(),
                        builder: (_, controller, _) =>
                        {
                            return new FilledButton(onPressed: () => controller.Open(), child: new Text("Open Menu"));
                        }))
            ]))));

        controller.Open();
        tester.PumpAndSettle();

        Rect menuRect = tester.GetRect(FindMenuPanels());
        // Menu should not extend into the keyboard area (bottom 200px of screen).
        Assert.True(menuRect.Bottom <= screenSize.Height - keyboardHeight);
    }

    [Fact(DisplayName = "Menu is correctly offset when a LayerLink is provided and alignmentOffset is set")]
    public void MenuIsCorrectlyOffsetWhenALayerLinkIsProvidedAndAlignmentOffsetIsSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        var contentKey = new UniqueKey();
        double horizontalOffset = 16.0;
        double verticalOffset = 20.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new MenuAnchor(
            controller: controller,
            layerLink: new LayerLink(),
            alignmentOffset: new Offset(horizontalOffset, verticalOffset),
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Button 1"))],
            builder: (_, _, _) =>
            {
                return new SizedBox(key: contentKey, width: 100, height: 100);
            })))));

        controller.Open();
        tester.Pump();

        Assert.Equal(
            tester.GetRect(Find.ByKey(contentKey)).Bottom + verticalOffset,
            tester.GetRect(FindMenuPanels()).Top);
        Assert.Equal(
            tester.GetRect(Find.ByKey(contentKey)).Left + horizontalOffset,
            tester.GetRect(FindMenuPanels()).Left);
    }

    // Regression test for https://github.com/flutter/flutter/issues/171608
    [Fact(DisplayName = "Menu vertical padding should not be reduced with compact visual density")]
    public void MenuVerticalPaddingShouldNotBeReducedWithCompactVisualDensity()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Helper function to get menu padding by measuring first/last items.
        (double, double) GetMenuPadding()
        {
            // Find any menu items that are available.
            Finder menuItems = Find.ByType<SubmenuButton>();
            if (menuItems.Evaluate().Count < 2)
            {
                return (0.0, 0.0);
            }

            Rect firstItem = tester.GetRect(menuItems.First);
            Rect lastItem = tester.GetRect(menuItems.Last);
            Rect menuPanel = tester.GetRect(Find.ByType<Material.Material>().Last);

            double topPadding = firstItem.Top - menuPanel.Top;
            double bottomPadding = menuPanel.Bottom - lastItem.Bottom;
            return (topPadding, bottomPadding);
        }

        void BuildSimpleMenuAnchor(TextDirection textDirection, VisualDensity? visualDensity = null)
        {
            VisualDensity visualDensityValue = visualDensity ?? VisualDensity.Standard;
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(visualDensity: visualDensityValue),
                home: new Directionality(
                    textDirection: textDirection,
                    child: new Scaffold(body: new MenuAnchor(
                        style: new MenuStyle(padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(
                            EdgeInsets.Symmetric(
                            vertical: 12,
                            horizontal: 4))),
                        menuChildren: [
                            new DecoratedBox(
                                decoration: new BoxDecoration(Color: MaterialColors.Blue),
                                child: new Text("Text 1")),
                            new DecoratedBox(
                                decoration: new BoxDecoration(Color: MaterialColors.Blue),
                                child: new Text("Text 2"))
                        ],
                        builder: (_, controller, _) =>
                        {
                            return new TextButton(
                                onPressed: () =>
                                {
                                    if (controller.IsOpen)
                                    {
                                        controller.Close();
                                    }
                                    else
                                    {
                                        controller.Open();
                                    }
                                },
                                child: new Text("OPEN MENU"));
                        })))));

            tester.Tap(Find.Text("OPEN MENU"));
            tester.Pump();
        }

        // Pump widget with standard visual density.
        BuildSimpleMenuAnchor(TextDirection.Ltr);

        (double topStandard, double bottomStandard) = GetMenuPadding();

        // Pump widget with compact visual density.
        BuildSimpleMenuAnchor(TextDirection.Ltr, visualDensity: VisualDensity.Compact);

        (double topCompact, double bottomCompact) = GetMenuPadding();

        // Compare standard vs compact padding.
        Assert.Equal(topStandard, topCompact);

        Assert.Equal(bottomStandard, bottomCompact);
    }

    [Theory(DisplayName = "getShortcutLabel returns the right labels")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void GetShortcutLabelReturnsTheRightLabels(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string expectedMeta = null!;
        string expectedCtrl = null!;
        string expectedAlt = null!;
        string expectedSeparator = null!;
        string expectedShift = null!;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                expectedCtrl = "Ctrl";
                expectedMeta = PlatformDefaults.TargetPlatform == TargetPlatform.Windows ? "Win" : "Meta";
                expectedAlt = "Alt";
                expectedShift = "Shift";
                expectedSeparator = "+";
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                expectedCtrl = "⌃";
                expectedMeta = "⌘";
                expectedAlt = "⌥";
                expectedShift = "⇧";
                expectedSeparator = " ";
                break;
        }

        var allModifiers = new SingleActivator(
            LogicalKeyboardKey.KeyA,
            control: true,
            meta: true,
            shift: true,
            alt: true);
        string allExpected = null!;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                allExpected = string.Join(expectedSeparator, ((string[])[
                    expectedAlt,
                    expectedCtrl,
                    expectedMeta,
                    expectedShift,
                    "A"
                ]));
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                allExpected = string.Join(expectedSeparator, ((string[])[
                    expectedCtrl,
                    expectedAlt,
                    expectedShift,
                    expectedMeta,
                    "A"
                ]));
                break;
        }
        var charShortcuts = new CharacterActivator("ñ");
        string charExpected = "ñ";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    menuChildren: [
                        new MenuItemButton(shortcut: allModifiers, child: new Text(TestMenu.SubMenu10.Label)),
                        new MenuItemButton(shortcut: charShortcuts, child: new Text(TestMenu.SubMenu11.Label))
                    ],
                    child: new Text(TestMenu.MainMenu0.Label))
            ]))));
        tester.Tap(Find.Text(TestMenu.MainMenu0.Label));
        tester.Pump();

        Finds.OneWidget(Find.Text(allExpected));
        Finds.OneWidget(Find.Text(charExpected));
    }

    [Fact(DisplayName = "tapping toggles checkbox")]
    public void TappingTogglesCheckbox()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool? checkBoxValue = null;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new MenuBar(children: [
                new SubmenuButton(
                    menuChildren: [
                        new CheckboxMenuButton(
                            value: checkBoxValue,
                            onChanged: value =>
                            {
                                setState(() =>
                                {
                                    checkBoxValue = value;
                                });
                            },
                            tristate: true,
                            child: new Text("checkbox"))
                    ],
                    child: new Text("submenu"))
            ]);
        })));

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();

        Assert.Null(tester.Widget<CheckboxMenuButton>(Find.ByType<CheckboxMenuButton>()).Value);

        tester.Tap(Find.ByType<CheckboxMenuButton>());
        tester.PumpAndSettle();
        Assert.False(checkBoxValue);

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();
        tester.Tap(Find.ByType<CheckboxMenuButton>());
        tester.PumpAndSettle();
        Assert.True(checkBoxValue);

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();
        tester.Tap(Find.ByType<CheckboxMenuButton>());
        tester.PumpAndSettle();
        Assert.Null(checkBoxValue);
    }

    [Fact(DisplayName = "tapping toggles radio button")]
    public void TappingTogglesRadioButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        int? radioValue = null;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new MenuBar(children: [
                new SubmenuButton(
                    menuChildren: [
                        new RadioMenuButton<int?>(
                            value: 0,
                            groupValue: radioValue,
                            onChanged: value =>
                            {
                                setState(() =>
                                {
                                    radioValue = value;
                                });
                            },
                            toggleable: true,
                            child: new Text("radio 0")),
                        new RadioMenuButton<int?>(
                            value: 1,
                            groupValue: radioValue,
                            onChanged: value =>
                            {
                                setState(() =>
                                {
                                    radioValue = value;
                                });
                            },
                            toggleable: true,
                            child: new Text("radio 1"))
                    ],
                    child: new Text("submenu"))
            ]);
        })));

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();

        Assert.Null(tester.Widget<RadioMenuButton<int?>>(Find.ByType<RadioMenuButton<int?>>().First).GroupValue);

        tester.Tap(Find.ByType<RadioMenuButton<int?>>().First);
        tester.PumpAndSettle();
        Assert.Equal(0, radioValue);

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();
        tester.Tap(Find.ByType<RadioMenuButton<int?>>().First);
        tester.PumpAndSettle();
        Assert.Null(radioValue);

        tester.Tap(Find.ByType<SubmenuButton>());
        tester.Pump();
        tester.Tap(Find.ByType<RadioMenuButton<int?>>().Last);
        tester.PumpAndSettle();
        Assert.Equal(1, radioValue);
    }

    [Fact(DisplayName = "MenuItemButton has platform-adaptive button semantics")]
    public void MenuItemButtonHasPlatformAdaptiveButtonSemantics()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new MenuItemButton(
                style: MenuItemButton.StyleFrom(fixedSize: new Size(88.0, 36.0)),
                onPressed: () => { },
                child: new Text("ABC")))));

        // On web, menu items should have SemanticsFlag.isButton.
        // On other platforms, they should NOT have the isButton flag.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    label: "ABC",
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0),
                    transform: Matrix4.TranslationValues(356.0, 276.0, 0.0),
                    flags: SemanticsFlags.None | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable,
                    textDirection: TextDirection.Ltr)
            ]),
            ignoreId: true);

        semantics.Dispose();
    }

    [Theory(DisplayName = "MenuItemButton semantics respects label")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void MenuItemButtonSemanticsRespectsLabel(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new MenuItemButton(
            semanticsLabel: "TestWidget",
            shortcut: new SingleActivator(LogicalKeyboardKey.Comma),
            style: MenuItemButton.StyleFrom(fixedSize: new Size(88.0, 36.0)),
            onPressed: () => { },
            child: new Text("ABC")))));

        Finds.OneWidget(Find.BySemanticsLabel("TestWidget"));
        semantics.Dispose();
    }

    [Fact(DisplayName = "SubmenuButton has platform-adaptive button semantics")]
    public void SubmenuButtonHasPlatformAdaptiveButtonSemantics()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SubmenuButton(
                onHover: _ => { },
                style: SubmenuButton.StyleFrom(fixedSize: new Size(88.0, 36.0)),
                menuChildren: [],
                child: new Text("ABC")))));

        // On web, submenu buttons should have SemanticsFlag.isButton.
        // On other platforms, they should NOT have the isButton flag.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0),
                    children: [
                        new TestSemantics(
                            rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0),
                            flags: SemanticsFlags.None | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.HasExpandedState,
                            label: "ABC",
                            textDirection: TextDirection.Ltr)
                    ])
            ]),
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SubmenuButton expanded/collapsed state")]
    public void SubmenuButtonExpandedCollapsedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new SubmenuButton(
            style: SubmenuButton.StyleFrom(fixedSize: new Size(88.0, 36.0)),
            menuChildren: [
                new MenuItemButton(
                    style: MenuItemButton.StyleFrom(fixedSize: new Size(120.0, 36.0)),
                    child: new Text("Item 0"),
                    onPressed: () => { })
            ],
            child: new Text("ABC")))));

        // Test expanded state.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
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
                                            children: [
                                                new TestSemantics(
                                                    id: 7,
                                                    children: [
                                                        new TestSemantics(
                                                            id: 8,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 9,
                                                                    flags: SemanticsFlags.HasImplicitScrolling,
                                                                    children: [
                                                                        new TestSemantics(
                                                                            id: 10,
                                                                            label: "Item 0",
                                                                            flags: SemanticsFlags.HasEnabledState
                                                                            | SemanticsFlags.IsEnabled
                                                                            | SemanticsFlags.IsFocusable,
                                                                            actions: SemanticsActions.Tap
                                                                            | SemanticsActions.Focus)
                                                                    ])
                                                            ])
                                                    ]),
                                                new TestSemantics(
                                                    id: 5,
                                                    label: "ABC",
                                                    flags: SemanticsFlags.IsFocused
                                                    | SemanticsFlags.None | SemanticsFlags.HasEnabledState
                                                    | SemanticsFlags.IsEnabled
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.HasExpandedState
                                                    | SemanticsFlags.IsExpanded,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreTransform: true,
            ignoreRect: true);
        // Test collapsed state.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<MenuItemButton>());
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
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
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    label: "ABC",
                                                    textDirection: TextDirection.Ltr,
                                                    flags: SemanticsFlags.None | SemanticsFlags.IsFocused
                                                    | SemanticsFlags.HasEnabledState
                                                    | SemanticsFlags.IsEnabled
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.HasExpandedState,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Animated SubmenuButton expanded/collapsed state")]
    public void AnimatedSubmenuButtonExpandedCollapsedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new SubmenuButton(
            animated: true,
            style: SubmenuButton.StyleFrom(fixedSize: new Size(88.0, 36.0)),
            menuChildren: [
                new MenuItemButton(
                    style: MenuItemButton.StyleFrom(fixedSize: new Size(120.0, 36.0)),
                    child: new Text("Item 0"),
                    onPressed: () => { })
            ],
            child: new Text("ABC")))));

        // Test expanded state.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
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
                                            children: [
                                                new TestSemantics(
                                                    id: 7,
                                                    children: [
                                                        new TestSemantics(
                                                            id: 8,
                                                            children: [
                                                                new TestSemantics(
                                                                    id: 9,
                                                                    flags: SemanticsFlags.HasImplicitScrolling,
                                                                    children: [
                                                                        new TestSemantics(
                                                                            id: 10,
                                                                            label: "Item 0",
                                                                            flags: SemanticsFlags.HasEnabledState
                                                                            | SemanticsFlags.IsEnabled
                                                                            | SemanticsFlags.IsFocusable,
                                                                            actions: SemanticsActions.Tap
                                                                            | SemanticsActions.Focus)
                                                                    ])
                                                            ])
                                                    ]),
                                                new TestSemantics(
                                                    id: 5,
                                                    label: "ABC",
                                                    flags: SemanticsFlags.IsFocused
                                                    | SemanticsFlags.None | SemanticsFlags.HasEnabledState
                                                    | SemanticsFlags.IsEnabled
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.HasExpandedState
                                                    | SemanticsFlags.IsExpanded,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreTransform: true,
            ignoreRect: true);
        // Test collapsed state.
        tester.Tap(Find.Text("ABC"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<MenuItemButton>());
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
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
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    label: "ABC",
                                                    textDirection: TextDirection.Ltr,
                                                    flags: SemanticsFlags.None | SemanticsFlags.IsFocused
                                                    | SemanticsFlags.HasEnabledState
                                                    | SemanticsFlags.IsEnabled
                                                    | SemanticsFlags.IsFocusable
                                                    | SemanticsFlags.HasExpandedState,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                            ])
                                    ])
                            ])
                    ])
            ]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/131676.
    [Fact(DisplayName = "Material3 - Menu uses correct text styles")]
    public void Material3MenuUsesCorrectTextStyles()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var menuTextStyle = new TextStyle(
            FontSize: 18.5,
            FontStyle: FontStyle.Italic,
            WordSpacing: 1.2,
            Decoration: TextDecoration.LineThrough);
        var themeData = new ThemeData(textTheme: new TextTheme(labelLarge: menuTextStyle));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Material.Material(child: new MenuBar(
                controller: _controller,
                children: CreateTestMenus(onPressed: OnPressed, onOpen: OnOpen, onClose: OnClose)))));

        // Test menu button text style uses the TextTheme.labelLarge.
        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Material.Material>()).First;
        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(menuTextStyle.FontSize, material.TextStyle?.FontSize);
        Assert.Equal(menuTextStyle.FontStyle, material.TextStyle?.FontStyle);
        Assert.Equal(menuTextStyle.WordSpacing, material.TextStyle?.WordSpacing);
        Assert.Equal(menuTextStyle.Decoration, material.TextStyle?.Decoration);

        // Open the menu.
        tester.Tap(Find.Text(TestMenu.MainMenu1.Label));
        tester.Pump();

        // Test menu item text style uses the TextTheme.labelLarge.
        buttonMaterial = Find.Descendant(
            of: Find.WidgetWithText<TextButton>(TestMenu.SubMenu10.Label),
            matching: Find.ByType<Material.Material>()).First;
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(menuTextStyle.FontSize, material.TextStyle?.FontSize);
        Assert.Equal(menuTextStyle.FontStyle, material.TextStyle?.FontStyle);
        Assert.Equal(menuTextStyle.WordSpacing, material.TextStyle?.WordSpacing);
        Assert.Equal(menuTextStyle.Decoration, material.TextStyle?.Decoration);
    }

    [Fact(DisplayName = "SubmenuButton.onFocusChange is respected")]
    public void SubmenuButtonOnFocusChangeIsRespected()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        int onFocusChangeCalled = 0;
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new SubmenuButton(
                focusNode: focusNode,
                onFocusChange: _ =>
                {
                    setState(() =>
                    {
                        onFocusChangeCalled += 1;
                    });
                },
                menuChildren: [new MenuItemButton(child: new Text("item 0"))],
                child: new Text("Submenu 0"));
        }))));

        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        Assert.Equal(1, onFocusChangeCalled);

        focusNode.Unfocus();
        tester.Pump();
        Assert.False(focusNode.HasFocus);
        Assert.Equal(2, onFocusChangeCalled);
    }

    [Fact(DisplayName = "Horizontal _MenuPanel wraps children with IntrinsicWidth")]
    public void HorizontalMenuPanelWrapsChildrenWithIntrinsicWidth()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(children: [
            new MenuItemButton(onPressed: () => { }, child: new Text("Menu Item"))
        ]))));

        // Horizontal _MenuPanel wraps children with IntrinsicWidth to ensure MenuItemButton
        // with vertical overflow axis is as wide as the widest child.
        Finder intrinsicWidthFinder = Find.Ancestor(
            of: Find.ByType<MenuItemButton>(),
            matching: Find.ByType<IntrinsicWidth>());
        Finds.OneWidget(intrinsicWidthFinder);
    }

    [Fact(DisplayName = "SubmenuButton.styleFrom overlayColor overrides default overlay color")]
    public void SubmenuButtonStyleFromOverlayColorOverridesDefaultOverlayColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var overlayColor = new Color(0xffff00ff);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SubmenuButton(
            style: SubmenuButton.StyleFrom(overlayColor: overlayColor),
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("MenuItemButton"))],
            child: new Text("Submenu")))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<SubmenuButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
    }

    // Regression test for https://github.com/flutter/flutter/issues/154798.
    [Fact(DisplayName = "MenuItemButton.styleFrom can customize the button icon")]
    public void MenuItemButtonStyleFromCanCustomizeTheButtonIcon()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xFFF000FF);
        double iconSize = 32.0;
        var disabledIconColor = new Color(0xFFFFF000);
        Widget BuildButton(bool enabled = true)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: new MenuItemButton(
                style: MenuItemButton.StyleFrom(
                    iconColor: iconColor,
                    iconSize: iconSize,
                    disabledIconColor: disabledIconColor),
                onPressed: enabled ? () => { } : null,
                trailingIcon: new Icon(Icons.Add),
                child: new Text("Button")))));
        }

        // Test enabled button.
        tester.PumpWidget(BuildButton());
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Add)));
        Assert.Equal(iconColor, IconStyle(tester, Icons.Add).Color);

        // Test disabled button.
        tester.PumpWidget(BuildButton(enabled: false));
        Assert.Equal(disabledIconColor, IconStyle(tester, Icons.Add).Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/154798.
    [Fact(DisplayName = "SubmenuButton.styleFrom can customize the button icon")]
    public void SubmenuButtonStyleFromCanCustomizeTheButtonIcon()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xFFF000FF);
        double iconSize = 32.0;
        var disabledIconColor = new Color(0xFFFFF000);
        Widget BuildButton(bool enabled = true)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: new SubmenuButton(
                style: SubmenuButton.StyleFrom(
                    iconColor: iconColor,
                    iconSize: iconSize,
                    disabledIconColor: disabledIconColor),
                trailingIcon: new Icon(Icons.Add),
                menuChildren: [..(enabled ? (IEnumerable<Widget>)[new Text("Item")] : [])],
                child: new Text("SubmenuButton")))));
        }

        // Test enabled button.
        tester.PumpWidget(BuildButton());
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Add)));
        Assert.Equal(iconColor, IconStyle(tester, Icons.Add).Color);

        // Test disabled button.
        tester.PumpWidget(BuildButton(enabled: false));
        Assert.Equal(disabledIconColor, IconStyle(tester, Icons.Add).Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/155034.
    [Fact(DisplayName = "Content is shown in the root overlay when useRootOverlay is true")]
    public void ContentIsShownInTheRootOverlayWhenUseRootOverlayIsTrue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        var overlayKey = new UniqueKey();
        var menuItemKey = new UniqueKey();

        OverlayEntry overlayEntry = null!;
        AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });

        Widget Boilerplate()
        {
            return new MaterialApp(home: new Overlay(
                key: overlayKey,
                initialEntries: [
                    overlayEntry = new OverlayEntry(builder: _ =>
                    {
                        return new Scaffold(body: new Center(child: new MenuAnchor(
                            useRootOverlay: true,
                            controller: controller,
                            menuChildren: [
                                new MenuItemButton(key: menuItemKey, onPressed: () => { }, child: new Text("Item 1"))
                            ])));
                    })
                ]));
        }

        tester.PumpWidget(Boilerplate());
        Finds.Nothing(Find.ByKey(menuItemKey));

        // Open the menu.
        controller.Open();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(menuItemKey));

        // Expect two overlays: the root overlay created by MaterialApp and the
        // overlay created by the boilerplate code.
        Finds.NWidgets(Find.ByType<Overlay>(), 2);

        IEnumerable<Overlay> overlays = tester.WidgetList<Overlay>(Find.ByType<Overlay>());
        Overlay nonRootOverlay = tester.Widget<Overlay>(Find.ByKey(overlayKey));
        Overlay rootOverlay = overlays.First(overlay => !Equals(overlay, nonRootOverlay));

        // Check that the ancestor _RenderTheater for the menu item is the one
        // from the root overlay.
        Assert.Equal(
            tester.RenderObject<RenderObject>(Find.ByWidget(rootOverlay)),
            AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(menuItemKey))).Single());
    }

    [Fact(DisplayName = "Content is shown in the nearest ancestor overlay when useRootOverlay is false")]
    public void ContentIsShownInTheNearestAncestorOverlayWhenUseRootOverlayIsFalse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        var overlayKey = new UniqueKey();
        var menuItemKey = new UniqueKey();

        OverlayEntry overlayEntry = null!;
        AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });

        Widget Boilerplate()
        {
            return new MaterialApp(home: new Overlay(
                key: overlayKey,
                initialEntries: [
                    overlayEntry = new OverlayEntry(builder: _ =>
                    {
                        return new Scaffold(body: new Center(child: new MenuAnchor(
                            controller: controller,
                            menuChildren: [
                                new MenuItemButton(key: menuItemKey, onPressed: () => { }, child: new Text("Item 1"))
                            ])));
                    })
                ]));
        }

        tester.PumpWidget(Boilerplate());
        Finds.Nothing(Find.ByKey(menuItemKey));

        // Open the menu.
        controller.Open();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(menuItemKey));

        // Expect two overlays: the root overlay created by MaterialApp and the
        // overlay created by the boilerplate code.
        Finds.NWidgets(Find.ByType<Overlay>(), 2);

        Overlay nonRootOverlay = tester.Widget<Overlay>(Find.ByKey(overlayKey));

        // Check that the ancestor _RenderTheater for the menu item is the one
        // from the root overlay.
        Assert.Equal(
            tester.RenderObject<RenderObject>(Find.ByWidget(nonRootOverlay)),
            AncestorRenderTheaters(tester.RenderObject<RenderObject>(Find.ByKey(menuItemKey))).First());
    }

    // Regression test for https://github.com/flutter/flutter/issues/156572.
    [Fact(DisplayName = "Unattached MenuController does not throw when calling close")]
    public void UnattachedMenuControllerDoesNotThrowWhenCallingClose()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        controller.Close();
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Unattached MenuController returns false when calling isOpen")]
    public void UnattachedMenuControllerReturnsFalseWhenCallingIsOpen()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        Assert.False(controller.IsOpen);
    }

    // Regression test for https://github.com/flutter/flutter/issues/157606.
    [Fact(DisplayName = "MenuAnchor updates isOpen state correctly")]
    public void MenuAnchorUpdatesIsOpenStateCorrectly()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isOpen = false;
        int openCount = 0;
        int closeCount = 0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new MenuAnchor(
            menuChildren: [new MenuItemButton(child: new Text("menu item"))],
            builder: (_, controller, _) =>
            {
                isOpen = controller.IsOpen;
                return new FilledButton(
                    onPressed: () =>
                    {
                        if (controller.IsOpen)
                        {
                            controller.Close();
                        }
                        else
                        {
                            controller.Open();
                        }
                    },
                    child: new Text(isOpen ? "close" : "open"));
            },
            onOpen: () => openCount++,
            onClose: () => closeCount++)))));

        Finds.OneWidget(Find.Text("open"));
        Assert.False(isOpen);
        Assert.Equal(0, openCount);
        Assert.Equal(0, closeCount);

        tester.Tap(Find.ByType<FilledButton>());
        tester.Pump();

        Finds.OneWidget(Find.Text("close"));
        Assert.True(isOpen);
        Assert.Equal(1, openCount);
        Assert.Equal(0, closeCount);

        tester.Tap(Find.ByType<FilledButton>());
        tester.Pump();

        Finds.OneWidget(Find.Text("open"));
        Assert.False(isOpen);
        Assert.Equal(1, openCount);
        Assert.Equal(1, closeCount);
    }

    [Fact(DisplayName = "SubmenuButton.submenuIcon updates default arrow icon")]
    public void SubmenuButtonSubmenuIconUpdatesDefaultArrowIcon()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        IconData disabledIcon = Icons.Close;
        IconData hoveredIcon = Icons.Bolt;
        IconData focusedIcon = Icons.Favorite;
        IconData defaultIcon = Icons.Add;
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
            return new MaterialApp(home: new Material.Material(child: new MenuBar(
                controller: _controller,
                children: [
                    new SubmenuButton(
                        menuChildren: [
                            new SubmenuButton(
                                submenuIcon: icon,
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

        _controller.Close();
        tester.Pump();

        tester.PumpWidget(BuildMenu(icon: submenuIcon));
        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(defaultIcon));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(focusedIcon));

        _controller.Close();
        tester.Pump();

        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        HoverOver(tester, Find.Text(TestMenu.SubSubMenu110.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(hoveredIcon));

        _controller.Close();
        tester.Pump();

        tester.PumpWidget(BuildMenu(icon: submenuIcon, enabled: false));
        tester.Tap(Find.Text(TestMenu.SubMenu00.Label));
        tester.Pump();
        Finds.OneWidget(Find.ByIcon(disabledIcon));
    }

    [DebugOnlyFact(DisplayName = "SubmenuButton has expected default mouse cursor on hover")]
    public void SubmenuButtonHasExpectedDefaultMouseCursorOnHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SubmenuButton(
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Test menu button item"))],
            child: new Text("Main Menu")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        gesture.MoveTo(tester.GetCenter(Find.ByType<SubmenuButton>()));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "MenuItemButton has expected default mouse cursor on hover")]
    public void MenuItemButtonHasExpectedDefaultMouseCursorOnHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(children: [
            new SubmenuButton(
                menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Test menu item"))],
                child: new Text("File"))
        ]))));

        // Open SubmenuButton.
        tester.Tap(Find.Text("File"));
        tester.PumpAndSettle();

        Finder menuItemFinder = Find.ByType<MenuItemButton>();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        // Move to MenuItemButton.
        gesture.MoveTo(tester.GetCenter(menuItemFinder));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "CheckboxMenuButton has expected default mouse cursor on hover")]
    public void CheckboxMenuButtonHasExpectedDefaultMouseCursorOnHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool? value = false;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CheckboxMenuButton(
            value: value,
            onChanged: newValue =>
            {
                value = newValue;
            },
            child: new Text("Checkbox")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        gesture.MoveTo(tester.GetCenter(Find.ByType<CheckboxMenuButton>()));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "RadioMenuButton has expected default mouse cursor on hover")]
    public void RadioMenuButtonHasExpectedDefaultMouseCursorOnHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        int? groupValue = 0;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new RadioMenuButton<int?>(
            value: 1,
            groupValue: groupValue,
            onChanged: newValue =>
            {
                groupValue = newValue;
            },
            child: new Text("Radio")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));

        gesture.MoveTo(tester.GetCenter(Find.ByType<RadioMenuButton<int?>>()));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "MenuItemButton has expected mouse cursor when explicitly configured")]
    public void MenuItemButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuItemButton(
            onPressed: () => { },
            style: new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell)),
            child: new Text("Menu Item")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<MenuItemButton>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "CheckboxMenuButton has expected mouse cursor when explicitly configured")]
    public void CheckboxMenuButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CheckboxMenuButton(
            style: new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell)),
            value: true,
            onChanged: _ => { },
            child: new Text("Menu Item")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<CheckboxMenuButton>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "RadioMenuButton has expected mouse cursor when explicitly configured")]
    public void RadioMenuButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new RadioMenuButton<bool?>(
            style: new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell)),
            value: false,
            onChanged: _ => { },
            groupValue: null,
            child: new Text("Menu Item")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<RadioMenuButton<bool?>>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [DebugOnlyFact(DisplayName = "SubmenuButton has expected mouse cursor when explicitly configured")]
    public void SubmenuButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(children: [
            new SubmenuButton(
                style: new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell)),
                menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Test menu item"))],
                child: new Text("File"))
        ]))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<SubmenuButton>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Device));
    }

    [Fact(DisplayName = "Animations can be disabled")]
    public void AnimationsCanBeDisabled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))]))));

        // When animations are enabled, this will return the opacity of the
        // FadeTransition wrapping the MenuItemButton.
        //
        // When animations are disabled, this will return the opacity of the
        // FadeTransition wrapping the MenuAnchor's surface.
        double GetOpacity(string text)
        {
            return tester.FirstWidget<FadeTransition>(Find.Ancestor(
                of: Find.WidgetWithText<MenuItemButton>(text),
                matching: Find.ByType<FadeTransition>())).Opacity.Value;
        }

        // Open the menu and verify animations are enabled.
        _controller.Open();
        tester.Pump();
        tester.Pump(Ms(50));

        Near(0.2, GetOpacity("Item 0"), 0.05);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))]))));

        Assert.Equal(1.0, GetOpacity("Item 0"));
    }

    [Fact(DisplayName = "MenuAnchor children can be changed")]
    public void MenuAnchorChildrenCanBeChanged()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))]))));

        // When animations are enabled, this will return the opacity of the
        // FadeTransition wrapping the MenuItemButton.
        //
        // When animations are disabled, this will return the opacity of the
        // FadeTransition wrapping the MenuAnchor's surface.
        double GetOpacity(string text)
        {
            return tester.FirstWidget<FadeTransition>(Find.Ancestor(
                of: Find.WidgetWithText<MenuItemButton>(text),
                matching: Find.ByType<FadeTransition>())).Opacity.Value;
        }

        _controller.Open();
        tester.Pump();
        tester.Pump(Ms(50));

        Near(0.2, GetOpacity("Item 0"), 0.05);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 1"))]))));

        Near(0.2, GetOpacity("Item 1"), 0.05);
    }

    [Fact(DisplayName = "Menu panel fades in")]
    public void MenuPanelFadesIn()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2"))
            ]))));

        _controller.Open();
        tester.Pump();

        double GetOpacity()
        {
            return tester.FirstWidget<FadeTransition>(Find.Ancestor(
                of: FindMenuPanels(),
                matching: Find.ByType<FadeTransition>())).Opacity.Value;
        }

        // Opacity values at different millisecond offsets during the 50 ms fade-in animation.
        var animationOpacities = new Dictionary<int, double>
        {
            [0] = 0.0,
            [10] = 0.2,
            [20] = 0.4,
            [30] = 0.6,
            [40] = 0.8,
            [50] = 1.0
        };

        foreach (int ms in animationOpacities.Keys)
        {
            Near(animationOpacities[ms], GetOpacity(), 0.05);
            tester.Pump(Ms(10));
        }
    }

    [Fact(DisplayName = "Menu panel fades out")]
    public void MenuPanelFadesOut()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2"))
            ]))));

        _controller.Open();
        tester.Pump();
        tester.PumpAndSettle();
        _controller.Close();
        tester.Pump();

        double GetOpacity()
        {
            return tester.FirstWidget<FadeTransition>(Find.Ancestor(
                of: FindMenuPanels(),
                matching: Find.ByType<FadeTransition>())).Opacity.Value;
        }

        // Opacity values at different millisecond offsets during the 50 ms fade-in animation.
        var animationOpacities = new Dictionary<int, double>
        {
            [110] = 1.0,
            [120] = 0.8,
            [130] = 0.6,
            [140] = 0.4,
            [150] = 0.2
        };

        Near(1.0, GetOpacity(), 0.05);

        tester.Pump(Ms(100));

        foreach (int ms in animationOpacities.Keys)
        {
            Near(animationOpacities[ms], GetOpacity(), 0.05);
            tester.Pump(Ms(10));
        }
    }

    [Fact(DisplayName = "Menu panel height eases out while opening")]
    public void MenuPanelHeightEasesOutWhileOpening()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            style: new MenuStyle(padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.Zero)),
            controller: _controller,
            animated: true,
            menuChildren: [new SizedBox(height: 160)]))));

        _controller.Open();
        tester.Pump();

        var animatedHeights = new Dictionary<int, double>
        {
            [0] = 0.0,
            [100] = 60.5,
            [200] = 125.5,
            [300] = 148,
            [400] = 157.5,
            [500] = 160
        };

        Finder panel = Find.Descendant(of: Find.ByType<MenuAnchor>(), matching: Find.ByType<FocusScope>());
        foreach (int key in animatedHeights.Keys)
        {
            double height = tester.GetSize(panel).Height;
            Near(animatedHeights[key], height, 1);
            tester.Pump(Ms(100));
        }
    }

    [Fact(DisplayName = "Menu panel height eases in while closing")]
    public void MenuPanelHeightEasesInWhileClosing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            style: new MenuStyle(padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.Zero)),
            controller: _controller,
            animated: true,
            menuChildren: [new SizedBox(height: 160)]))));

        _controller.Open();
        tester.Pump();
        tester.PumpAndSettle();
        _controller.Close();
        tester.Pump();

        var animatedHeights = new Dictionary<int, double>
        {
            [100] = 129,
            [110] = 120,
            [120] = 110,
            [130] = 97,
            [140] = 80,
            [150] = 0.0
        };

        double GetHeight()
        {
            Finder panel = Find.Descendant(of: Find.ByType<MenuAnchor>(), matching: Find.ByType<FocusScope>());
            return tester.GetSize(panel).Height;
        }

        Assert.Equal(160.0, GetHeight());

        tester.Pump(Ms(50));

        Near(153, GetHeight(), 2.0);

        tester.Pump(Ms(50));

        foreach (int ms in animatedHeights.Keys)
        {
            Near(animatedHeights[ms], GetHeight(), 2.0);
            tester.Pump(Ms(10));
        }
    }

    [Fact(DisplayName = "Item fade-in animation staggers over 500 ms")]
    public void ItemFadeInAnimationStaggersOver500Ms()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 3"))
            ]))));

        _controller.Open();
        tester.Pump();

        // Get opacity values at the start of animation
        double GetOpacity(string text)
        {
            return tester.FirstWidget<FadeTransition>(Find.Ancestor(
                of: Find.WidgetWithText<MenuItemButton>(text),
                matching: Find.ByType<FadeTransition>())).Opacity.Value;
        }

        // Opacity values at different millisecond offsets during the 500ms opening animation.
        var values = new Dictionary<int, List<double>>
        {
            [100] = [0.400, 0.0667, 0.00, 0.00],
            [200] = [0.800, 0.467, 0.133, 0.00],
            [300] = [1.00, 0.867, 0.533, 0.200],
            [400] = [1.00, 1.00, 0.933, 0.600],
            [500] = [1.00, 1.00, 1.00, 1.00]
        };

        foreach (int time in values.Keys)
        {
            tester.Pump(Ms(100));
            List<double> expected = values[time];
            Near(expected[0], GetOpacity("Item 0"), 0.05);
            Near(expected[1], GetOpacity("Item 1"), 0.05);
            Near(expected[2], GetOpacity("Item 2"), 0.05);
            Near(expected[3], GetOpacity("Item 3"), 0.05);
        }
    }

    [Fact(DisplayName = "Item fade-out animation staggers over 150 ms with 50 ms delay")]
    public void ItemFadeOutAnimationStaggersOver150MsWith50MsDelay()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            builder: (_, controller, _) =>
            {
                return new TextButton(
                    onPressed: () =>
                    {
                        if (controller.IsOpen)
                        {
                            controller.Close();
                        }
                        else
                        {
                            controller.Open();
                        }
                    },
                    child: new Text("Open Menu"));
            },
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 3"))
            ]))));

        tester.Tap(Find.Text("Open Menu"));
        tester.Pump();
        tester.Pump(Ms(501));
        _controller.Close();
        tester.Pump();

        // Get opacity values at the start of animation
        double GetOpacity(string text)
        {
            Finder fadeTransition = Find.WidgetWithText<FadeTransition>(text);
            return tester.FirstWidget<FadeTransition>(fadeTransition).Opacity.Value;
        }

        // Opacity values at different millisecond offsets during the 150ms close animation.
        var menuItemOpacities = new Dictionary<int, List<double>>
        {
            [0] = [1.00, 1.00, 1.00, 1.00],
            [25] = [1.00, 1.00, 1.00, 1.00],
            [50] = [1.00, 1.00, 1.00, 1.00],
            [75] = [1.00, 1.00, 0.833, 0.500],
            [100] = [1.00, 0.667, 0.333, 0.00],
            [125] = [0.500, 0.167, 0.00, 0.00],
            [150] = [0.00, 0.00, 0.00, 0.00]
        };

        foreach (int time in menuItemOpacities.Keys)
        {
            List<double> expected = menuItemOpacities[time];
            Near(expected[0], GetOpacity("Item 0"), 0.05);
            Near(expected[1], GetOpacity("Item 1"), 0.05);
            Near(expected[2], GetOpacity("Item 2"), 0.05);
            Near(expected[3], GetOpacity("Item 3"), 0.05);
            tester.Pump(Ms(25));
        }
    }

    [Fact(DisplayName = "MenuAnchor calls onAnimationStatusChanged with correct values")]
    public void MenuAnchorCallsOnAnimationStatusChangedWithCorrectValues()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        AnimationStatus? animationStatus = null;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            onAnimationStatusChanged: status =>
            {
                animationStatus = status;
            },
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))]))));

        // Open the menu
        _controller.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        tester.Pump(Ms(200));

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        _controller.Close();
        tester.Pump();

        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        tester.Pump(Ms(50));

        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        _controller.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Completed, animationStatus);

        _controller.Close();

        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Dismissed, animationStatus);
    }

    [Fact(DisplayName = "MenuAnchor without animations calls onAnimationStatusChanged with correct values")]
    public void MenuAnchorWithoutAnimationsCallsOnAnimationStatusChangedWithCorrectValues()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        AnimationStatus? animationStatus = null;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            onAnimationStatusChanged: status =>
            {
                animationStatus = status;
            },
            menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))]))));

        // Open the menu
        _controller.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Completed, animationStatus);

        _controller.Close();
        tester.Pump();

        Assert.Equal(AnimationStatus.Dismissed, animationStatus);

        _controller.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Completed, animationStatus);
    }

    [Fact(DisplayName = "SubmenuButton onAnimationStatusChanged is invoked with correct values")]
    public void SubmenuButtonOnAnimationStatusChangedIsInvokedWithCorrectValues()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        AnimationStatus? animationStatus = null;
        var submenuController = new MenuController();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new SubmenuButton(
                    controller: submenuController,
                    animated: true,
                    onAnimationStatusChanged: status =>
                    {
                        animationStatus = status;
                    },
                    menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Item 0"))],
                    child: new Text("Submenu"))
            ]))));

        // Open the menu
        _controller.Open();
        tester.Pump();
        submenuController.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        tester.Pump(Ms(200));

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        submenuController.Close();
        tester.Pump();

        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        tester.Pump(Ms(50));

        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        submenuController.Open();
        tester.Pump();

        Assert.Equal(AnimationStatus.Forward, animationStatus);

        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Completed, animationStatus);

        submenuController.Close();

        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Dismissed, animationStatus);

        submenuController.Open();
        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Completed, animationStatus);

        _controller.Close();
        tester.Pump();

        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        tester.Pump(Ms(50));

        submenuController.Open();
        tester.Pump();
        tester.Pump(Ms(25));

        // Reopen request should be ignored since the parent menu is closing.
        Assert.Equal(AnimationStatus.Reverse, animationStatus);

        tester.Pump();
        tester.PumpAndSettle();

        Assert.Equal(AnimationStatus.Dismissed, animationStatus);
    }

    [Fact(DisplayName = "Menu items can be pressed during opening animation")]
    public void MenuItemsCanBePressedDuringOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        int pressCount = 0;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(
                    onPressed: () =>
                    {
                        pressCount += 1;
                    },
                    child: new Text("Item 0")),
                new MenuItemButton(
                    onPressed: () =>
                    {
                        pressCount += 1;
                    },
                    child: new Text("Item 1"))
            ]))));

        _controller.Open();
        tester.Pump();
        tester.Pump(Ms(100));

        tester.Tap(Find.Text("Item 0"));
        tester.Pump();

        Assert.Equal(1, pressCount);

        _controller.Open();
        tester.Pump();
        tester.Pump(Ms(250));
        tester.Tap(Find.Text("Item 1"));
        tester.Pump();

        Assert.Equal(2, pressCount);
    }

    [Fact(DisplayName = "Pointer is blocked while menu is closing")]
    public void PointerIsBlockedWhileMenuIsClosing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool itemPressed = false;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(
                    onPressed: () =>
                    {
                        itemPressed = true;
                    },
                    child: new Text("Item 0"))
            ]))));

        // Open and wait for animation to complete
        _controller.Open();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Item 0"));

        // Start closing
        _controller.Close();
        tester.Pump();

        // Try to tap the item while closing
        tester.Tap(Find.Text("Item 0"));
        tester.Pump();

        // Item should not have been pressed
        Assert.False(itemPressed);
    }

    [Fact(DisplayName = "Menu items can be focused during opening animation")]
    public void MenuItemsCanBeFocusedDuringOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var item0FocusNode = new FocusNode();
        var item1FocusNode = new FocusNode();
        AddTearDown(() => item0FocusNode.Dispose());
        AddTearDown(() => item1FocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(focusNode: item0FocusNode, onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(focusNode: item1FocusNode, onPressed: () => { }, child: new Text("Item 1"))
            ]))));

        _controller.Open();
        tester.Pump();

        item0FocusNode.RequestFocus();
        tester.Pump();

        Assert.True(item0FocusNode.HasFocus);

        item1FocusNode.RequestFocus();
        tester.Pump();

        Assert.True(item1FocusNode.HasFocus);
    }

    [Fact(DisplayName = "Focus returns to parent scope during closing animation")]
    public void FocusReturnsToParentScopeDuringClosingAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var submenuFocusNode = new FocusNode();
        var outsideFocusNode = new FocusNode();
        AddTearDown(() => submenuFocusNode.Dispose());
        AddTearDown(() => outsideFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new ConstrainedBox(
            constraints: new BoxConstraints(MinWidth: 400, MinHeight: 400),
            child: new Column(children: [
                new TextButton(onPressed: () => { }, focusNode: outsideFocusNode, child: new Text("Outside")),
                new MenuAnchor(
                    controller: _controller,
                    animated: true,
                    builder: (_, controller, _) =>
                    {
                        return new TextButton(
                            autofocus: true,
                            onPressed: () =>
                            {
                                if (controller.IsOpen)
                                {
                                    controller.Close();
                                }
                                else
                                {
                                    controller.Open();
                                }
                            },
                            child: new Text("Open Menu"));
                    },
                    menuChildren: [
                        new MenuItemButton(autofocus: true, onPressed: () => { }, child: new Text("Item 0")),
                        new SubmenuButton(
                            animated: true,
                            menuChildren: [
                                new MenuItemButton(
                                    focusNode: submenuFocusNode,
                                    onPressed: () => { },
                                    child: new Text("Nested"))
                            ],
                            child: new Text("Submenu"))
                    ])
            ])))));

        outsideFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(outsideFocusNode.HasPrimaryFocus);

        tester.Tap(Find.Text("Open Menu"));
        tester.Pump();
        tester.Pump(Ms(500));

        HoverOver(tester, Find.Text("Submenu"));
        tester.Pump();
        tester.Pump(Ms(500));

        Finds.OneWidget(Find.Text("Nested"));

        submenuFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(submenuFocusNode.HasPrimaryFocus);

        _controller.Close();
        tester.Pump();

        Assert.True(outsideFocusNode.HasPrimaryFocus);

        tester.Pump(Ms(50));

        Assert.True(outsideFocusNode.HasPrimaryFocus);

        tester.PumpAndSettle();

        Assert.True(outsideFocusNode.HasPrimaryFocus);
    }

    [DebugOnlyFact(DisplayName = "Submenu items can be traversed during opening animation")]
    public void SubmenuItemsCanBeTraversedDuringOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    animated: true,
                    menuChildren: [
                        new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                        new SubmenuButton(
                            animated: true,
                            menuChildren: [
                                new MenuItemButton(onPressed: () => { }, child: new Text("Sub Item 0")),
                                new MenuItemButton(onPressed: () => { }, child: new Text("Sub Item 1"))
                            ],
                            child: new Text("Submenu"))
                    ],
                    child: new Text("Menu"))
            ]))));

        ListenForFocusChanges();

        tester.Tap(Find.Text("Menu"));
        tester.Pump();
        tester.Pump(Ms(100));

        Assert.Equal("SubmenuButton(Text(\"Menu\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);

        Assert.Equal("MenuItemButton(Text(\"Item 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        Assert.Equal("SubmenuButton(Text(\"Submenu\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Sub Item 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Sub Item 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();

        Assert.Equal("SubmenuButton(Text(\"Submenu\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Sub Item 0\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Item 0\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "Hover traversal works during opening animation")]
    public void HoverTraversalWorksDuringOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 0")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 1")),
                new MenuItemButton(onPressed: () => { }, child: new Text("Item 2"))
            ]))));

        ListenForFocusChanges();

        _controller.Open();
        tester.Pump();
        tester.Pump(Ms(100));

        HoverOver(tester, Find.Text("Item 0"));
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Item 0\"))", _focusedMenu);

        tester.Pump(Ms(100));
        HoverOver(tester, Find.Text("Item 1"));
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Item 1\"))", _focusedMenu);

        tester.Pump(Ms(100));
        HoverOver(tester, Find.Text("Item 2"));
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Item 2\"))", _focusedMenu);

        tester.Pump(Ms(200));
        HoverOver(tester, Find.Text("Item 0"));
        tester.Pump();

        Assert.Equal("MenuItemButton(Text(\"Item 0\"))", _focusedMenu);
    }

    [DebugOnlyFact(DisplayName = "MenuBar items can be traversed during submenu opening animation")]
    public void MenuBarItemsCanBeTraversedDuringSubmenuOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuBar(
            controller: _controller,
            children: [
                new SubmenuButton(
                    animated: true,
                    menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Menu 0 Item"))],
                    child: new Text("Menu 0")),
                new SubmenuButton(
                    animated: true,
                    menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Menu 1 Item"))],
                    child: new Text("Menu 1")),
                new SubmenuButton(
                    animated: true,
                    menuChildren: [new MenuItemButton(onPressed: () => { }, child: new Text("Menu 2 Item"))],
                    child: new Text("Menu 2"))
            ]))));

        ListenForFocusChanges();

        tester.Tap(Find.Text("Menu 0"));
        tester.Pump();
        tester.Pump(Ms(20));
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();

        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();

        Assert.Equal("SubmenuButton(Text(\"Menu 2\"))", _focusedMenu);

        tester.Pump(Ms(20));
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();

        Assert.Equal("SubmenuButton(Text(\"Menu 1\"))", _focusedMenu);
    }

    [Fact(DisplayName = "Focus state remains consistent throughout opening animation")]
    public void FocusStateRemainsConsistentThroughoutOpeningAnimation()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var itemFocusNode = new FocusNode();
        AddTearDown(() => itemFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new TextButton(onPressed: () => { }, autofocus: true, child: new Text("Outside")),
            new MenuAnchor(
                controller: _controller,
                animated: true,
                menuChildren: [
                    new MenuItemButton(focusNode: itemFocusNode, onPressed: () => { }, child: new Text("Item 0")),
                    new MenuItemButton(autofocus: true, onPressed: () => { }, child: new Text("Item 1"))
                ])
        ]))));

        _controller.Open();
        tester.Pump();

        itemFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(itemFocusNode.HasPrimaryFocus);

        tester.Pump(Ms(200));

        Assert.True(itemFocusNode.HasPrimaryFocus);

        tester.PumpAndSettle();

        Assert.True(itemFocusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Scrollbar thumb is not shown while animated menu is opening")]
    public void ScrollbarThumbIsNotShownWhileAnimatedMenuIsOpening()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            controller: _controller,
            animated: true,
            menuChildren: [
                ..Enumerable.Range(0, 20).Select(i => new MenuItemButton(
                    onPressed: () => { },
                    child: new Text($"Item {i}")))
            ]))));

        _controller.Open();
        tester.Pump();

        Assert.False(tester.Widget<Scrollbar>(Find.ByType<Scrollbar>()).ThumbVisibility);

        // Progress the animation to the middle.
        tester.Pump(Ms(250));

        Assert.False(tester.Widget<Scrollbar>(Find.ByType<Scrollbar>()).ThumbVisibility);

        tester.PumpAndSettle();

        Assert.True(tester.Widget<Scrollbar>(Find.ByType<Scrollbar>()).ThumbVisibility);
    }

    // Regression test for https://github.com/flutter/flutter/issues/182929.
    [Fact(DisplayName = "Positioned menus always begin animating at the target position")]
    public void PositionedMenusAlwaysBeginAnimatingAtTheTargetPosition()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new MenuController();
        var targetPosition = new Offset(400.0, 400.0);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new MenuAnchor(
            style: new MenuStyle(padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.Zero)),
            controller: controller,
            animated: true,
            menuChildren: [new SizedBox(height: 160)]))));

        controller.Open(position: targetPosition);

        tester.Pump();
        tester.Pump(Ms(2));

        Finder panel = Find.Descendant(of: Find.ByType<MenuAnchor>(), matching: Find.ByType<FocusScope>());
        Assert.Equal(targetPosition, tester.GetTopLeft(panel));

        tester.PumpAndSettle();

        Assert.Equal(targetPosition, tester.GetTopLeft(panel));
    }

    [Fact(DisplayName = "Menu panel default reserved padding")]
    public void MenuPanelDefaultReservedPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            controller: _controller,
            menuChildren: [new SizedBox(width: 800, height: 24)],
            builder: (_, _, _) =>
            {
                return new SizedBox(width: 800, height: 24);
            })))));

        _controller.Open();
        tester.Pump();

        double defaultReservedPadding = 8.0; // See _kMenuViewPadding.
        Assert.Equal(800.0 - defaultReservedPadding * 2, tester.GetRect(FindMenuPanels()).Width);
    }

    [Fact(DisplayName = "Menu panel accepts custom reserved padding")]
    public void MenuPanelAcceptsCustomReservedPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry reservedPadding = EdgeInsets.Symmetric(horizontal: 13.0);
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new MenuAnchor(
            controller: _controller,
            reservedPadding: reservedPadding,
            menuChildren: [new SizedBox(width: 800, height: 24)],
            builder: (_, _, _) =>
            {
                return new SizedBox(width: 800, height: 24);
            })))));

        _controller.Open();
        tester.Pump();

        Assert.Equal(800.0 - reservedPadding.Horizontal, tester.GetRect(FindMenuPanels()).Width);
    }

    [Fact(DisplayName = "MenuAcceleratorLabel does not crash at zero area")]
    public void MenuAcceleratorLabelDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new MenuAcceleratorLabel("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MenuAcceleratorLabel>()));
    }

    [Fact(DisplayName = "Layout updates when reserved padding changes")]
    public void LayoutUpdatesWhenReservedPaddingChanges()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry reservedPadding = EdgeInsets.Symmetric(horizontal: 13.0);

        tester.PumpWidget(new MaterialApp(home: new MenuAnchor(
            controller: _controller,
            menuChildren: [new SizedBox(width: 800, height: 24)])));

        _controller.Open(position: Offset.Zero);
        tester.Pump();

        tester.PumpWidget(new MaterialApp(home: new MenuAnchor(
            controller: _controller,
            reservedPadding: reservedPadding,
            menuChildren: [new SizedBox(width: 800, height: 24)])));

        Assert.Equal(800.0 - reservedPadding.Horizontal, tester.GetRect(FindMenuPanels()).Width);
    }

    [Fact(DisplayName = "SubmenuButton does not crash at zero area")]
    public void SubmenuButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new SubmenuButton(
            menuChildren: [],
            child: null)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SubmenuButton>()));
    }

    [Fact(DisplayName = "MenuBar does not crash at zero area")]
    public void MenuBarDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new MenuBar(children: [
            new Text("X")
        ])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MenuBar>()));
    }

    [Fact(DisplayName = "MenuItemButton does not crash at zero area")]
    public void MenuItemButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new MenuItemButton()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MenuItemButton>()));
    }

    [Fact(DisplayName = "RadioMenuButton does not crash at zero area")]
    public void RadioMenuButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new RadioMenuButton<bool>(
            value: true,
            groupValue: true,
            onChanged: _ => { },
            child: null)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RadioMenuButton<bool>>()));
    }

    [Fact(DisplayName = "CheckboxMenuButton does not crash at zero area")]
    public void CheckboxMenuButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new CheckboxMenuButton(
            value: true,
            onChanged: _ => { },
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CheckboxMenuButton>()));
    }

    [Fact(DisplayName = "MenuAnchor does not crash at zero area")]
    public void MenuAnchorDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var menuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new MenuAnchor(
            menuChildren: [new Text("X")],
            controller: menuController)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MenuAnchor>()));
        menuController.Open();
        tester.Pump();
        Finds.OneWidget(Find.Text("X"));
    }

    private static List<Widget> CreateTestMenus(
        Action<TestMenu>? onPressed = null,
        Action<TestMenu>? onOpen = null,
        Action<TestMenu>? onClose = null,
        Dictionary<TestMenu, IMenuSerializableShortcut>? shortcuts = null,
        bool includeExtraGroups = false,
        bool accelerators = false)
    {
        Dictionary<TestMenu, IMenuSerializableShortcut> shortcutsValue =
            shortcuts ?? new Dictionary<TestMenu, IMenuSerializableShortcut>();
        Widget SubmenuButton(TestMenu menu, List<Widget> menuChildren)
        {
            return new SubmenuButton(
                onOpen: onOpen is not null ? () => onOpen(menu) : null,
                onClose: onClose is not null ? () => onClose(menu) : null,
                menuChildren: menuChildren,
                child: accelerators ? new MenuAcceleratorLabel(menu.AcceleratorLabel) : new Text(menu.Label));
        }

        Widget MenuItemButton(
            TestMenu menu,
            bool enabled = true,
            Widget? leadingIcon = null,
            Widget? trailingIcon = null,
            Key? key = null)
        {
            return new MenuItemButton(
                key: key,
                onPressed: enabled && onPressed is not null ? () => onPressed(menu) : null,
                shortcut: shortcutsValue.GetValueOrDefault(menu),
                leadingIcon: leadingIcon,
                trailingIcon: trailingIcon,
                child: accelerators ? new MenuAcceleratorLabel(menu.AcceleratorLabel) : new Text(menu.Label));
        }

        List<Widget> result = [
            SubmenuButton(
                TestMenu.MainMenu0,
                menuChildren: [
                    MenuItemButton(TestMenu.SubMenu00, leadingIcon: new Icon(Icons.Add)),
                    MenuItemButton(TestMenu.SubMenu01),
                    MenuItemButton(TestMenu.SubMenu02)
                ]),
            SubmenuButton(
                TestMenu.MainMenu1,
                menuChildren: [
                    MenuItemButton(TestMenu.SubMenu10),
                    SubmenuButton(
                        TestMenu.SubMenu11,
                        menuChildren: [
                            MenuItemButton(TestMenu.SubSubMenu110, key: new UniqueKey()),
                            MenuItemButton(TestMenu.SubSubMenu111),
                            MenuItemButton(TestMenu.SubSubMenu112),
                            MenuItemButton(TestMenu.SubSubMenu113)
                        ]),
                    MenuItemButton(TestMenu.SubMenu12)
                ]),
            SubmenuButton(
                TestMenu.MainMenu2,
                menuChildren: [
                    MenuItemButton(TestMenu.SubMenu20, leadingIcon: new Icon(Icons.AcUnit), enabled: false)
                ]),
            ..(includeExtraGroups ? (IEnumerable<Widget>)[SubmenuButton(
                TestMenu.MainMenu3,
                menuChildren: [MenuItemButton(TestMenu.SubMenu30, enabled: false)])] : []),
            ..(includeExtraGroups ? (IEnumerable<Widget>)[SubmenuButton(
                TestMenu.MainMenu4,
                menuChildren: [
                    MenuItemButton(TestMenu.SubMenu40, enabled: false),
                    MenuItemButton(TestMenu.SubMenu41, enabled: false),
                    MenuItemButton(TestMenu.SubMenu42, enabled: false)
                ])] : []),
            SubmenuButton(TestMenu.MainMenu5, menuChildren: [])
        ];
        return result;
    }

    private sealed class TestMenu(string name, string acceleratorLabel)
    {
        public static readonly TestMenu MainMenu0 = new("mainMenu0", "&Menu 0");
        public static readonly TestMenu MainMenu1 = new("mainMenu1", "M&enu &1");
        public static readonly TestMenu MainMenu2 = new("mainMenu2", "Me&nu 2");
        public static readonly TestMenu MainMenu3 = new("mainMenu3", "Men&u 3");
        public static readonly TestMenu MainMenu4 = new("mainMenu4", "Menu &4");
        public static readonly TestMenu MainMenu5 = new("mainMenu5", "Menu &5 && &6 &");
        public static readonly TestMenu SubMenu00 = new("subMenu00", "Sub &Menu 0&0");
        public static readonly TestMenu SubMenu01 = new("subMenu01", "Sub Menu 0&1");
        public static readonly TestMenu SubMenu02 = new("subMenu02", "Sub Menu 0&2");
        public static readonly TestMenu SubMenu10 = new("subMenu10", "Sub Menu 1&0");
        public static readonly TestMenu SubMenu11 = new("subMenu11", "Sub Menu 1&1");
        public static readonly TestMenu SubMenu12 = new("subMenu12", "Sub Menu 1&2");
        public static readonly TestMenu SubMenu20 = new("subMenu20", "Sub Menu 2&0");
        public static readonly TestMenu SubMenu30 = new("subMenu30", "Sub Menu 3&0");
        public static readonly TestMenu SubMenu40 = new("subMenu40", "Sub Menu 4&0");
        public static readonly TestMenu SubMenu41 = new("subMenu41", "Sub Menu 4&1");
        public static readonly TestMenu SubMenu42 = new("subMenu42", "Sub Menu 4&2");
        public static readonly TestMenu SubSubMenu110 = new("subSubMenu110", "Sub Sub Menu 11&0");
        public static readonly TestMenu SubSubMenu111 = new("subSubMenu111", "Sub Sub Menu 11&1");
        public static readonly TestMenu SubSubMenu112 = new("subSubMenu112", "Sub Sub Menu 11&2");
        public static readonly TestMenu SubSubMenu113 = new("subSubMenu113", "Sub Sub Menu 11&3");
        public static readonly TestMenu AnchorButton = new("anchorButton", "Press Me");
        public static readonly TestMenu OutsideButton = new("outsideButton", "Outside");
        public static readonly TestMenu[] Values =
        [
            MainMenu0,
            MainMenu1,
            MainMenu2,
            MainMenu3,
            MainMenu4,
            MainMenu5,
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
            AnchorButton,
            OutsideButton,
        ];
        public string AcceleratorLabel { get; } = acceleratorLabel;

        // Strip the accelerator markers.
        public string Label => MenuAcceleratorLabel.StripAcceleratorMarkers(AcceleratorLabel);

        public override string ToString() => $"TestMenu.{name}";
    }
}
