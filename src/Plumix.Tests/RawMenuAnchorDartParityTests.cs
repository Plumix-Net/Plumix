using System.Runtime.CompilerServices;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/raw_menu_anchor_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RawMenuAnchorDartParityTests
{
    private MenuController _controller = null!;

    private string? _focusedMenu;

    private readonly List<Tag> _selected = [];

    private readonly List<Tag> _opened = [];

    private readonly List<Tag> _closed = [];

    private void OnPressed(Tag item)
    {
        _selected.Add(item);
    }

    private void OnOpen(Tag item)
    {
        _opened.Add(item);
    }

    private void OnClose(Tag item)
    {
        _opened.Remove(item);
        _closed.Add(item);
    }

    private void HandleFocusChange()
    {
        _focusedMenu = FocusManager.Instance.PrimaryFocus?.DebugLabel ?? FocusManager.Instance.PrimaryFocus?.ToString();
    }

    private void SetUp()
    {
        _focusedMenu = null;
        _selected.Clear();
        _opened.Clear();
        _closed.Clear();
        _controller = new MenuController();
        _focusedMenu = null;
    }

    private static void ChangeSurfaceSize(FrameworkDartTester tester, Size size)
    {
        tester.Binding.SetSurfaceSize(size);
        tester.AddTearDown(() => tester.Binding.SetSurfaceSize(null));
    }

    private void ListenForFocusChanges()
    {
        FocusManager.Instance.AddListener(HandleFocusChange);
        FrameworkDartTester.RequireCurrent().AddTearDown(() => FocusManager.Instance.RemoveListener(HandleFocusChange));
    }

    private static T FindMenuPanelDescendent<T>(FrameworkDartTester tester) where T : Widget
    {
        return tester.FirstWidget<T>(Find.Descendant(of: Find.ByType<Panel>(), matching: Find.ByType<T>()));
    }

    private static List<RenderObject> FindAncestorRenderTheaters(RenderObject child)
    {
        List<RenderObject> results = [];
        RenderObject? node = child;
        while (node != null)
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

    [Fact(DisplayName = "[Default] MenuController.isOpen is true when a menu's overlay is shown")]
    public void DefaultMenuControllerIsOpenIsTrueWhenAMenusOverlayIsShown()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
            child: new AnchorButton(Tag.Anchor))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.Text));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "[Default] MenuController.open() and .close() toggle overlay visibility")]
    public void DefaultMenuControllerOpenAndCloseToggleOverlayVisibility()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var nestedController = new MenuController();
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new Panel(
                children:
                [
                    new Text(Tag.A.Text),
                    new Menu(
                        controller: nestedController,
                        menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                        child: new AnchorButton(Tag.B)),
                ]),
            child: new AnchorButton(Tag.Anchor))));

        // Create the menu. The menu is closed, so no menu items should be found in
        // the widget tree.
        Assert.False(_controller.IsOpen);
        Finds.OneWidget(Find.Text(Tag.Anchor.Text));
        Finds.Nothing(Find.Text(Tag.A.Text));

        // Open the menu.
        _controller.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.False(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        // Open the nested menu.
        nestedController.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.True(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        // Close the menu from the root controller.
        _controller.Close();
        tester.Pump();

        // All menus should be closed.
        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        // Open the nested menu.
        _controller.Open();
        tester.Pump();

        nestedController.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.True(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        // Close the nested menu, but not the root menu.
        nestedController.Close();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.False(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Default] MenuController.closeChildren closes submenu children")]
    public void DefaultMenuControllerCloseChildrenClosesSubmenuChildren()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);

        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new Panel(
                children:
                [
                    new Text(Tag.A.Text),
                    new Menu(
                        focusNode: focusNode,
                        menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                        child: new AnchorButton(Tag.B, focusNode: focusNode)),
                ]),
            child: new AnchorButton(Tag.Anchor))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();

        focusNode.RequestFocus();
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        _controller.CloseChildren();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        // Focus should stay on the anchor button.
        Assert.Equal(focusNode, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "[Default] Can only have one open child anchor")]
    public void DefaultCanOnlyHaveOneOpenChildAnchor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchor(
            controller: _controller,
            overlayBuilder: (context, position) => new Column(
                children:
                [
                    new Menu(menuPanel: new Panel(children: [new Text(Tag.A.A.Text)]), child: new AnchorButton(Tag.A)),
                    new Menu(menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]), child: new AnchorButton(Tag.B)),
                ]),
            child: new AnchorButton(Tag.Anchor))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.A.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();

        Finds.Nothing(Find.Text(Tag.A.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Default] Context menus can be nested")]
    public void DefaultContextMenusCanBeNested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Menu(
            menuPanel: new Panel(children: [Button.FromTag(Tag.A.A)]),
            builder: (context, controller, child) => new Column(
                mainAxisSize: MainAxisSize.Min,
                children:
                [
                    new AnchorButton(Tag.A),
                    new Menu(menuPanel: new Panel(children: [Button.FromTag(Tag.B.A)]), child: new AnchorButton(Tag.B)),
                ]))));

        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Group] MenuController.isOpen is true when a descendent menu is open")]
    public void GroupMenuControllerIsOpenIsTrueWhenADescendentMenuIsOpen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Row(
                children:
                [
                    new Menu(menuPanel: new Panel(children: [new Text(Tag.A.A.Text)]), child: new AnchorButton(Tag.A)),
                    new Padding(
                        insets: EdgeInsets.All(8.0),
                        child: new Menu(
                            menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                            child: new AnchorButton(Tag.B))),
                ]))));

        Assert.False(_controller.IsOpen);

        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Finds.OneWidget(Find.Text(Tag.A.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Group] MenuController.open does nothing")]
    public void GroupMenuControllerOpenDoesNothing()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var nestedController = new MenuController();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Column(
                children:
                [
                    new Menu(
                        controller: nestedController,
                        menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                        child: new AnchorButton(Tag.B)),
                ]))));

        // Create the menu. The menu is closed, so no menu items should be found in
        // the widget tree.
        Assert.False(_controller.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        // Open the menu (which should do nothing).
        _controller.Open();
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Assert.False(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Group] MenuController.close closes children")]
    public void GroupMenuControllerCloseClosesChildren()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var nestedController = new MenuController();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Column(
                children:
                [
                    new Menu(
                        controller: nestedController,
                        menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                        child: new AnchorButton(Tag.B)),
                ]))));

        // Open the nested anchor.
        nestedController.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.True(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        // Close the root menu panel
        _controller.Close();
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Assert.False(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "[Group] MenuController.closeChildren closes children")]
    public void GroupMenuControllerCloseChildrenClosesChildren()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var nestedController = new MenuController();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Column(
                children:
                [
                    new Menu(
                        controller: nestedController,
                        menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]),
                        child: new AnchorButton(Tag.B)),
                ]))));

        // Open the nested anchor.
        nestedController.Open();
        tester.Pump();

        Assert.True(_controller.IsOpen);
        Assert.True(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        // Close the root menu panel.
        _controller.CloseChildren();
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Assert.False(nestedController.IsOpen);
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "Submenus call onClose before their parents")]
    public void SubmenusCallOnCloseBeforeTheirParents()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<NestedTag> closeOrder = [];
        var controller = new MenuController();

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onClose: () => closeOrder.Add(Tag.A),
            menuPanel: new Panel(
                children:
                [
                    new Menu(
                        onClose: () => closeOrder.Add(Tag.A.A),
                        onCloseRequested: hideMenu => { },
                        menuPanel: new Panel(children: [new SizedBox()]),
                        child: new AnchorButton(Tag.A.A)),
                ]))));

        // Open parent menu.
        controller.Open();
        tester.Pump();

        // Open child menu.
        tester.Tap(Find.Text(Tag.A.A.Text));
        tester.Pump();

        // Close the root menu panel, which should close all submenus.
        controller.Close();
        tester.Pump();

        Assert.Equal((NestedTag[])[Tag.A.A, Tag.A], closeOrder);
    }

    [Fact(DisplayName = "[Group] Submenus call onClose before their parents")]
    public void GroupSubmenusCallOnCloseBeforeTheirParents()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<NestedTag> closeOrder = [];
        var controller = new MenuController();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: controller,
            child: new Menu(
                onClose: () => closeOrder.Add(Tag.A),
                menuPanel: new Panel(
                    children:
                    [
                        new Menu(
                            onClose: () => closeOrder.Add(Tag.A.A),
                            menuPanel: new Panel(children: [new SizedBox()]),
                            child: new AnchorButton(Tag.A.A)),
                    ]),
                child: new AnchorButton(Tag.A)))));

        // Open parent menu.
        controller.Open();
        tester.Pump();

        // Open child menu.
        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        tester.Tap(Find.Text(Tag.A.A.Text));
        tester.Pump();

        // Close the group, which should close all submenus.
        controller.Close();
        tester.Pump();

        Assert.Equal((NestedTag[])[Tag.A.A, Tag.A], closeOrder);
    }

    [Fact(DisplayName = "[Group] Should only display one open child anchor at a time")]
    public void GroupShouldOnlyDisplayOneOpenChildAnchorAtATime()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Row(
                children:
                [
                    new Menu(menuPanel: new Panel(children: [new Text(Tag.A.A.Text)]), child: new AnchorButton(Tag.A)),
                    new Menu(menuPanel: new Panel(children: [new Text(Tag.B.A.Text)]), child: new AnchorButton(Tag.B)),
                ]))));

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.Text));
        Finds.Nothing(Find.Text(Tag.A.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.A.Text));
        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();

        Finds.Nothing(Find.Text(Tag.A.A.Text));
        Finds.OneWidget(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "MenuController.maybeIsOpenOf notifies dependents when isOpen changes")]
    public void MenuControllerMaybeIsOpenOfNotifiesDependentsWhenIsOpenChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var groupController = new MenuController();
        var controller = new MenuController();
        var nestedController = new MenuController();
        bool? panelIsOpen = null;
        bool? overlayIsOpen = null;
        bool? anchorIsOpen = null;
        int panelBuilds = 0;
        int anchorBuilds = 0;
        int overlayBuilds = 0;

        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: groupController,
            child: new Column(
                children:
                [
                    new Builder(builder: context =>
                    {
                        panelIsOpen = MenuController.MaybeIsOpenOf(context);
                        panelBuilds += 1;
                        return new Text(Tag.A.Text);
                    }),
                    new Menu(
                        controller: controller,
                        menuPanel: new Panel(
                            children:
                            [
                                new Builder(builder: context =>
                                {
                                    overlayIsOpen = MenuController.MaybeIsOpenOf(context);
                                    overlayBuilds += 1;
                                    return new Text(Tag.B.A.A.Text);
                                }),
                                new Menu(
                                    controller: nestedController,
                                    menuPanel: new Panel(children: [Button.FromTag(Tag.B.A.B.A)]),
                                    child: Button.FromTag(Tag.B.A.B)),
                            ]),
                        child: new Builder(builder: context =>
                        {
                            anchorIsOpen = MenuController.MaybeIsOpenOf(context);
                            anchorBuilds += 1;
                            return new Text(Tag.B.A.Text);
                        })),
                ]))));

        Assert.False(panelIsOpen);
        Assert.False(anchorIsOpen);
        Assert.Equal(1, panelBuilds);
        Assert.Equal(1, anchorBuilds);
        Assert.Equal(0, overlayBuilds);

        controller.Open();
        tester.Pump();

        Assert.True(panelIsOpen);
        Assert.True(anchorIsOpen);
        Assert.True(overlayIsOpen);
        Assert.Equal(2, panelBuilds);
        Assert.Equal(2, anchorBuilds);
        Assert.Equal(1, overlayBuilds);

        nestedController.Open();
        tester.Pump();

        // No new builds should have occurred since all controllers are already open.
        Assert.True(panelIsOpen);
        Assert.True(anchorIsOpen);
        Assert.True(overlayIsOpen);
        Assert.Equal(2, panelBuilds);
        Assert.Equal(2, anchorBuilds);
        Assert.Equal(1, overlayBuilds);

        controller.Close();
        tester.Pump();

        Assert.False(panelIsOpen);
        Assert.False(anchorIsOpen);

        // Will be true because builder cannot rebuild when the menu is closed.
        Assert.True(overlayIsOpen);
        Assert.Equal(3, panelBuilds);
        Assert.Equal(3, anchorBuilds);
        Assert.Equal(1, overlayBuilds);
    }

    [Fact(DisplayName = "MenuController can be changed")]
    public void MenuControllerCanBeChanged()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        var groupController = new MenuController();

        var newController = new MenuController();
        var newGroupController = new MenuController();

        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: controller,
            child: new Menu(
                controller: groupController,
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(controller.IsOpen);
        Assert.True(groupController.IsOpen);
        Assert.False(newController.IsOpen);
        Assert.False(newGroupController.IsOpen);

        // Swap the controllers.
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: newController,
            child: new Menu(
                controller: newGroupController,
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.False(controller.IsOpen);
        Assert.False(groupController.IsOpen);
        Assert.True(newController.IsOpen);
        Assert.True(newGroupController.IsOpen);

        // Close the new controller.
        newController.Close();
        tester.Pump();

        Assert.False(newController.IsOpen);
        Assert.False(newGroupController.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "[Group] MenuController can be moved to a different menu")]
    public void GroupMenuControllerCanBeMovedToADifferentMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Menu(
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(_controller.IsOpen);

        // Swap the controllers.
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            key: new UniqueKey(),
            controller: _controller,
            child: new Menu(
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        Finds.Nothing(Find.Text(Tag.A.Text));
        Assert.False(_controller.IsOpen);

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(_controller.IsOpen);

        // Close the menu.
        _controller.Close();
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "[Default] MenuController can be moved to a different menu")]
    public void DefaultMenuControllerCanBeMovedToADifferentMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: new MenuController(),
            child: new Menu(
                controller: _controller,
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(_controller.IsOpen);

        // Swap the controllers.
        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: new MenuController(),
            child: new Menu(
                key: new UniqueKey(),
                controller: _controller,
                menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                child: new AnchorButton(Tag.Anchor)))));

        Finds.Nothing(Find.Text(Tag.A.Text));
        Assert.False(_controller.IsOpen);

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(_controller.IsOpen);

        // Close the menu.
        _controller.Close();
        tester.Pump();

        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "MenuController.maybeOf does not notify dependents when MenuController changes")]
    public void MenuControllerMaybeOfDoesNotNotifyDependentsWhenMenuControllerChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var anchorKey = new LabeledGlobalKey<State>(null);
        var demoControllerOne = new MenuController();
        var demoControllerTwo = new MenuController();

        MenuController? panelController = null;
        MenuController? overlayController = null;
        MenuController? anchorController = null;
        int panelBuilds = 0;
        int anchorBuilds = 0;
        int overlayBuilds = 0;

        Widget BuildAnchor(MenuController panel, MenuController overlay)
        {
            return new App(new RawMenuAnchorGroup(
                controller: panel,
                child: new Column(
                    children:
                    [
                        new Builder(builder: context =>
                        {
                            panelController = MenuController.MaybeOf(context);
                            panelBuilds += 1;
                            return new Text(Tag.A.Text);
                        }),
                        new Menu(
                            controller: overlay,
                            menuPanel: new Panel(
                                children:
                                [
                                    new Builder(builder: context =>
                                    {
                                        overlayController = MenuController.MaybeOf(context);
                                        overlayBuilds += 1;
                                        return new Text(Tag.B.A.A.Text);
                                    }),
                                ]),
                            child: new Builder(
                                key: anchorKey,
                                builder: context =>
                                {
                                    anchorController = MenuController.MaybeOf(context);
                                    anchorBuilds += 1;
                                    return new Text(Tag.B.A.Text);
                                })),
                    ])));
        }

        tester.PumpWidget(BuildAnchor(panel: demoControllerOne, overlay: demoControllerTwo));

        Assert.NotEqual(_controller, panelController);
        Assert.NotEqual(_controller, anchorController);

        tester.PumpWidget(BuildAnchor(panel: _controller, overlay: demoControllerTwo));

        Assert.Equal(_controller, panelController);
        Assert.NotEqual(_controller, anchorController);
        Assert.Equal(2, panelBuilds);
        Assert.Equal(2, anchorBuilds);

        MenuController.MaybeOf(anchorKey.CurrentContext!)?.Open();
        tester.Pump();

        Assert.Equal(2, panelBuilds);
        Assert.Equal(2, anchorBuilds);
        Assert.Equal(1, overlayBuilds);

        tester.PumpWidget(BuildAnchor(panel: demoControllerOne, overlay: _controller));

        Assert.NotEqual(_controller, panelController);
        Assert.Equal(_controller, anchorController);
        Assert.Equal(_controller, overlayController);
        Assert.Equal(3, panelBuilds);
        Assert.Equal(3, anchorBuilds);
        Assert.Equal(2, overlayBuilds);
    }

    [Fact(DisplayName = "Detached MenuController does not throw when calling close")]
    public void DetachedMenuControllerDoesNotThrowWhenCallingClose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        controller.Close();
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Detached MenuController returns false when calling isOpen")]
    public void DetachedMenuControllerReturnsFalseWhenCallingIsOpen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        Assert.False(controller.IsOpen);
    }

    [DebugOnlyFact(DisplayName = "[Default] MenuController is detached on update")]
    public void DefaultMenuControllerIsDetachedOnUpdate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: SizedBox.Shrink(),
            child: SizedBox.Shrink())));

        // Should not throw because the controller is attached to the menu.
        _controller.CloseChildren();

        tester.PumpWidget(new App(new Menu(menuPanel: SizedBox.Shrink(), child: SizedBox.Shrink())));

        var exception = Assert.Throws<AssertionError>(_controller.CloseChildren);
        Assert.Contains("_anchor != null", exception.ToString());
    }

    [DebugOnlyFact(DisplayName = "[Group] MenuController is detached on update")]
    public void GroupMenuControllerIsDetachedOnUpdate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(controller: _controller, child: SizedBox.Shrink())));

        // Should not throw because the controller is attached to the menu.
        _controller.CloseChildren();

        tester.PumpWidget(new App(new RawMenuAnchorGroup(controller: new MenuController(), child: SizedBox.Shrink())));

        var exception = Assert.Throws<AssertionError>(_controller.CloseChildren);
        Assert.Contains("_anchor != null", exception.ToString());
    }

    [DebugOnlyFact(DisplayName = "[Default] MenuController is detached on dispose")]
    public void DefaultMenuControllerIsDetachedOnDispose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new SizedBox(),
            child: new SizedBox())));

        // Should not throw because the controller is attached to the menu.
        _controller.CloseChildren();

        tester.PumpWidget(new App(new SizedBox()));

        var exception = Assert.Throws<AssertionError>(_controller.CloseChildren);
        Assert.Contains("_anchor != null", exception.ToString());
    }

    [DebugOnlyFact(DisplayName = "[Group] MenuController is detached on dispose")]
    public void GroupMenuControllerIsDetachedOnDispose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchorGroup(controller: _controller, child: new SizedBox())));

        // Should not throw because the controller is attached to the menu.
        _controller.CloseChildren();

        tester.PumpWidget(new App(new SizedBox()));

        var exception = Assert.Throws<AssertionError>(_controller.CloseChildren);
        Assert.Contains("_anchor != null", exception.ToString());
    }

    [Fact(DisplayName = "[Default] MenuOverlayPosition.anchorRect applies transformations to panel")]
    public void DefaultMenuOverlayPositionAnchorRectAppliesTransformationsToPanel()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RawMenuOverlayInfo? builderPosition = null;
        var anchorKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new App(new Transform(
            transform: DartMatchers.Also(
                Matrix4.TranslationValues(-50.0, 50.0, 0.0),
                it =>
                {
                    it.ScaleByDouble(1.2, 1.2, 1.2, 1.0);
                }),
            child: new RawMenuAnchor(
                controller: _controller,
                overlayBuilder: (context, position) =>
                {
                    builderPosition = position;
                    return Positioned.FromRect(
                        rect: position.AnchorRect,
                        child: new Container(color: new Color(0xFF0000FF)));
                },
                child: new AnchorButton(Tag.B, key: anchorKey)))));

        _controller.Open();
        tester.Pump();

        Assert.Equal(builderPosition?.AnchorRect, tester.GetRect(Find.ByType<AnchorButton>()));
    }

    [Fact(DisplayName = "Escape key closes menus")]
    public void EscapeKeyClosesMenus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var aFocusNode = new FocusNode();
        var baaFocusNode = new FocusNode();
        var menuController = new MenuController();
        tester.AddTearDown(aFocusNode.Dispose);
        tester.AddTearDown(baaFocusNode.Dispose);

        tester.PumpWidget(new App(new RawMenuAnchorGroup(
            controller: _controller,
            child: new Row(
                children:
                [
                    Button.FromTag(Tag.A, focusNode: aFocusNode),
                    new Menu(
                        controller: menuController,
                        menuPanel: new Panel(
                            children:
                            [
                                new Menu(
                                    menuPanel: new Panel(
                                        children: [Button.FromTag(Tag.B.A.A, focusNode: baaFocusNode)]),
                                    child: new AnchorButton(Tag.B.A)),
                            ]),
                        child: new AnchorButton(Tag.B)),
                ]))));

        menuController.Open();
        tester.Pump();

        aFocusNode.RequestFocus();
        tester.Pump();

        Assert.Equal(aFocusNode, FocusManager.Instance.PrimaryFocus);
        Finds.OneWidget(Find.Text(Tag.B.A.Text));

        // Test panel child can close siblings with escape key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();

        Finds.Nothing(Find.Text(Tag.B.A.Text));

        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.B.A.Text));
        tester.Pump();
        baaFocusNode.RequestFocus();
        tester.Pump();

        Assert.Equal(baaFocusNode, FocusManager.Instance.PrimaryFocus);

        // Test ancestors menus are closed with escape key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();

        Finds.Nothing(Find.Text(Tag.B.A.Text));
    }

    [Fact(DisplayName = "Intents are not blocked by closed anchor")]
    public void IntentsAreNotBlockedByClosedAnchor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<Intent> invokedIntents = [];
        var aFocusNode = new FocusNode();
        tester.AddTearDown(aFocusNode.Dispose);

        tester.PumpWidget(new App(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(DirectionalFocusIntent)] = new CallbackAction<DirectionalFocusIntent>(onInvoke: intent =>
                {
                    invokedIntents.Add(intent);
                    return null;
                }),
                [typeof(NextFocusIntent)] = new CallbackAction<NextFocusIntent>(onInvoke: intent =>
                {
                    invokedIntents.Add(intent);
                    return null;
                }),
                [typeof(PreviousFocusIntent)] = new CallbackAction<PreviousFocusIntent>(onInvoke: intent =>
                {
                    invokedIntents.Add(intent);
                    return null;
                }),
                [typeof(DismissIntent)] = new CallbackAction<DismissIntent>(onInvoke: intent =>
                {
                    invokedIntents.Add(intent);
                    return null;
                }),
            },
            child: new RawMenuAnchorGroup(
                controller: _controller,
                child: new Row(
                    children:
                    [
                        new Menu(
                            menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                            child: new AnchorButton(Tag.Anchor, focusNode: aFocusNode)),
                    ])))));

        aFocusNode.RequestFocus();
        tester.Pump();
        Actions.Invoke(aFocusNode.Context!, new DirectionalFocusIntent(TraversalDirection.Up));
        Actions.Invoke(aFocusNode.Context!, new NextFocusIntent());
        Actions.Invoke(aFocusNode.Context!, new PreviousFocusIntent());
        Actions.Invoke(aFocusNode.Context!, new DismissIntent());
        tester.Pump();

        Assert.Equal(
            (Intent[])
            [
                new DirectionalFocusIntent(TraversalDirection.Up),
                new NextFocusIntent(),
                new PreviousFocusIntent(),
                new DismissIntent(),
            ],
            invokedIntents,
            IntentComparer);
    }

    [Fact(DisplayName = "[Default] Focus traversal shortcuts are not bound to actions")]
    public void DefaultFocusTraversalShortcutsAreNotBoundToActions()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var anchorFocusNode = new FocusNode(debugLabel: Tag.Anchor.FocusNode);
        var bFocusNode = new FocusNode(debugLabel: Tag.B.FocusNode);
        tester.AddTearDown(anchorFocusNode.Dispose);
        tester.AddTearDown(bFocusNode.Dispose);

        Dictionary<ShortcutActivator, Intent> traversalShortcuts = new Dictionary<ShortcutActivator, Intent>
        {
            [new LogicalKeySet(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
            [new LogicalKeySet(LogicalKeyboardKey.Shift, LogicalKeyboardKey.Tab)] = new PreviousFocusIntent(),
            [new LogicalKeySet(LogicalKeyboardKey.ArrowLeft)] = new DirectionalFocusIntent(TraversalDirection.Left),
        };

        List<Intent> invokedIntents = [];
        tester.PumpWidget(new App(new Column(
            children:
            [
                Button.FromTag(Tag.A),
                new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(DirectionalFocusIntent)] =
                            new CallbackAction<DirectionalFocusIntent>(onInvoke: intent =>
                        {
                            invokedIntents.Add(intent);
                            return null;
                        }),
                        [typeof(NextFocusIntent)] = new CallbackAction<NextFocusIntent>(onInvoke: intent =>
                        {
                            invokedIntents.Add(intent);
                            return null;
                        }),
                        [typeof(PreviousFocusIntent)] = new CallbackAction<PreviousFocusIntent>(onInvoke: intent =>
                        {
                            invokedIntents.Add(intent);
                            return null;
                        }),
                    },
                    child: new RawMenuAnchor(
                        controller: _controller,
                        overlayBuilder: (context, position) => new Column(
                            children:
                            [
                                Button.FromTag(Tag.A),
                                new Shortcuts(
                                    shortcuts: traversalShortcuts,
                                    child: Button.FromTag(Tag.B, focusNode: bFocusNode)),
                                Button.FromTag(Tag.D),
                            ]),
                        child: new AnchorButton(Tag.Anchor, focusNode: anchorFocusNode))),
                Button.FromTag(Tag.C),
            ])));

        ListenForFocusChanges();

        _controller.Open();
        tester.Pump();

        anchorFocusNode.RequestFocus();
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(Tag.Anchor.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.Equal(Tag.Anchor.FocusNode, _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(Tag.Anchor.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Home);
        Assert.Equal(Tag.Anchor.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.End);
        Assert.Equal(Tag.Anchor.FocusNode, _focusedMenu);

        bFocusNode.RequestFocus();
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Home);
        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.End);
        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        Assert.Equal(
            (Intent[])
            [
                new DirectionalFocusIntent(TraversalDirection.Left),
                new NextFocusIntent(),
                new PreviousFocusIntent(),
                new DirectionalFocusIntent(TraversalDirection.Left),
                new NextFocusIntent(),
                new PreviousFocusIntent(),
            ],
            invokedIntents,
            IntentComparer);
    }

    [Fact(DisplayName = "Actions that wrap Menu are invoked by both anchor and overlay")]
    public void ActionsThatWrapMenuAreInvokedByBothAnchorAndOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var anchorFocusNode = new FocusNode();
        var aFocusNode = new FocusNode();
        tester.AddTearDown(anchorFocusNode.Dispose);
        tester.AddTearDown(aFocusNode.Dispose);
        bool invokedAnchor = false;
        bool invokedOverlay = false;

        tester.PumpWidget(new App(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(VoidCallbackIntent)] = new CallbackAction<VoidCallbackIntent>(onInvoke: intent =>
                {
                    intent.Callback();
                    return null;
                }),
            },
            child: new Menu(
                focusNode: anchorFocusNode,
                menuPanel: new Panel(children: [Button.FromTag(Tag.A, focusNode: aFocusNode)]),
                child: new AnchorButton(Tag.Anchor, focusNode: anchorFocusNode)))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Actions.Invoke(anchorFocusNode.Context!, new VoidCallbackIntent(() => invokedAnchor = true));
        Actions.Invoke(aFocusNode.Context!, new VoidCallbackIntent(() => invokedOverlay = true));

        tester.Pump();

        // DismissIntent should not close the menu.
        Assert.True(invokedAnchor);
        Assert.True(invokedOverlay);
    }

    [Fact(DisplayName = "DismissMenuAction closes menus")]
    public void DismissMenuActionClosesMenus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new App(new Menu(
            menuPanel: new Panel(
                children:
                [
                    new Text(Tag.A.Text),
                    new Menu(
                        menuPanel: new Panel(
                            children:
                            [
                                new Text(Tag.B.A.Text),
                                new Menu(
                                    controller: _controller,
                                    menuPanel: new Panel(children: [new Text(Tag.B.B.A.Text)]),
                                    child: new AnchorButton(Tag.B.B, focusNode: focusNode)),
                            ]),
                        child: new AnchorButton(Tag.B)),
                ]),
            child: new AnchorButton(Tag.Anchor))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.B.B.Text));
        tester.Pump();

        Assert.True(_controller.IsOpen);

        focusNode.RequestFocus();
        tester.Pump();

        new ActionDispatcher().InvokeAction(
            new DismissMenuAction(controller: _controller),
            new DismissIntent(),
            focusNode.Context);

        tester.Pump();

        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "[Group] Menu panel builder")]
    public void GroupMenuPanelBuilder()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(
            new RawMenuAnchorGroup(
                controller: _controller,
                child: new Padding(
                    key: Tag.Anchor.Key,
                    insets: EdgeInsets.All(8.0),
                    child: new Row(
                        mainAxisSize: MainAxisSize.Min,
                        children:
                        [
                            new Container(width: 100.0, height: 100.0, color: new Color(0xff0000ff)),
                            new Container(width: 100.0, height: 100.0, color: new Color(0xFFFF00D4)),
                        ]))),
            alignment: AlignmentDirectional.TopStart));

        Finds.OneWidget(Find.ByKey(Tag.Anchor.Key));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 216.0, 116.0), tester.GetRect(Find.ByKey(Tag.Anchor.Key)));
    }

    [Fact(DisplayName = "[Default] Overlay builder is passed anchor rect")]
    public void DefaultOverlayBuilderIsPassedAnchorRect()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RawMenuOverlayInfo? overlayPosition = null;
        tester.PumpWidget(new App(new RawMenuAnchor(
            overlayBuilder: (context, position) =>
            {
                overlayPosition = position;
                return new SizedBox();
            },
            controller: _controller,
            child: new AnchorButton(Tag.Anchor, onPressed: OnPressed))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.Equal(tester.GetRect(Find.ByType<Button>()), overlayPosition!.AnchorRect);
    }

    [Fact(DisplayName = "[Default] Overlay contents can be positioned")]
    public void DefaultOverlayContentsCanBePositioned()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new RawMenuAnchor(
            controller: _controller,
            overlayBuilder: (context, position) => new Positioned(
                top: position.AnchorRect.Top,
                left: position.AnchorRect.Left,
                child: new Container(key: Tag.A.Key, width: 200.0, height: 200.0, color: new Color(0xFF00FF00))),
            child: new AnchorButton(Tag.Anchor, onPressed: OnPressed))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Offset anchorCorner = tester.GetTopLeft(Find.ByType<Button>());
        Rect contentRect = tester.GetRect(Find.ByKey(Tag.A.Key));

        Assert.Equal(anchorCorner & new Size(200.0, 200.0), contentRect);
    }

    [Fact(DisplayName = "[Default] TapRegion group ID is passed to overlay")]
    public void DefaultTapRegionGroupIDIsPassedToOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool? insideTap = null;

        tester.PumpWidget(new App(new RawMenuAnchor(
            controller: _controller,
            overlayBuilder: (context, position) => Positioned.FromRect(
                rect: position.AnchorRect.Translate(200.0, 200.0),
                child: new TapRegion(
                    onTapInside: @event => insideTap = true,
                    onTapOutside: @event => insideTap = false,
                    groupId: insideTap ?? false ? null : position.TapRegionGroupId,
                    child: Button.FromTag(Tag.A))),
            child: new AnchorButton(Tag.Anchor, onPressed: OnPressed))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));

        // Start by testing that the tap region has the correct group ID.
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.True(insideTap);

        // The menu should close when the tap region is tapped, so we need to
        // reopen.
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.True(insideTap);

        // Now test that setting the tap region group ID to null will cause the
        // tap to be considered outside the tap region.
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.False(insideTap);
    }

    [Fact(DisplayName = "[Default] Menus close and consume tap when consumesOutsideTap is true")]
    public void DefaultMenusCloseAndConsumeTapWhenConsumesOutsideTapIsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Column(
            children:
            [
                Button.FromTag(Tag.Outside, onPressed: () => _selected.Add(Tag.Outside)),
                new RawMenuAnchorGroup(
                    controller: _controller,
                    child: new Column(
                        children:
                        [
                            new Menu(
                                consumeOutsideTaps: true,
                                onOpen: () => OnOpen(Tag.Anchor),
                                onClose: () => OnClose(Tag.Anchor),
                                menuPanel: new Panel(
                                    children:
                                    [
                                        new Menu(
                                            consumeOutsideTaps: true,
                                            onOpen: () => OnOpen(Tag.A),
                                            onClose: () => OnClose(Tag.A),
                                            menuPanel: new Panel(children: [new Text(Tag.A.A.Text)]),
                                            child: new AnchorButton(Tag.A, onPressed: OnPressed)),
                                    ]),
                                child: new AnchorButton(Tag.Anchor, onPressed: OnPressed)),
                        ])),
            ])));

        Assert.Empty(_opened);
        Assert.Empty(_closed);

        // Doesn't consume tap when the menu is closed.
        tester.Tap(Find.Text(Tag.Outside.Text));
        tester.Pump();

        Assert.Equal((NestedTag[])[Tag.Outside], _selected);
        _selected.Clear();

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Assert.Equal((NestedTag[])[Tag.Anchor, Tag.A], _opened);
        Assert.Empty(_closed);
        Assert.Equal((NestedTag[])[Tag.Anchor, Tag.A], _selected);
        _opened.Clear();
        _closed.Clear();
        _selected.Clear();

        tester.Tap(Find.Text(Tag.Outside.Text));
        tester.Pump();

        // When the menu is open, outside taps are consumed. As a result, tapping
        // outside the menu will close it and not select the outside button.
        Assert.Empty(_selected);
        Assert.Empty(_opened);
        Assert.Equal((NestedTag[])[Tag.A, Tag.Anchor], _closed);

        _selected.Clear();
        _opened.Clear();
        _closed.Clear();
    }

    [Fact(DisplayName = "[Default] Menus close and do not consume tap when consumesOutsideTap is false")]
    public void DefaultMenusCloseAndDoNotConsumeTapWhenConsumesOutsideTapIsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Column(
            children:
            [
                Button.FromTag(Tag.Outside, onPressed: () => _selected.Add(Tag.Outside)),
                new RawMenuAnchorGroup(
                    controller: _controller,
                    child: new Column(
                        children:
                        [
                            new Menu(
                                onOpen: () => OnOpen(Tag.Anchor),
                                onClose: () => OnClose(Tag.Anchor),
                                consumeOutsideTaps: false,
                                menuPanel: new Panel(
                                    children:
                                    [
                                        new Menu(
                                            onOpen: () => OnOpen(Tag.A),
                                            onClose: () => OnClose(Tag.A),
                                            menuPanel: new Panel(children: [new Text(Tag.A.A.Text)]),
                                            child: new AnchorButton(Tag.A, onPressed: OnPressed)),
                                    ]),
                                child: new AnchorButton(Tag.Anchor, onPressed: OnPressed)),
                        ])),
            ])));

        Assert.Empty(_opened);
        Assert.Empty(_closed);

        tester.Tap(Find.Text(Tag.Outside.Text));
        tester.Pump();

        // Doesn't consume tap when the menu is closed.
        Assert.Equal((Tag[])[Tag.Outside], _selected);

        _selected.Clear();

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();

        Assert.Equal((Tag[])[Tag.Anchor, Tag.A], _opened);
        Assert.Empty(_closed);
        Assert.Equal((Tag[])[Tag.Anchor, Tag.A], _selected);

        _opened.Clear();
        _closed.Clear();
        _selected.Clear();

        tester.Tap(Find.Text(Tag.Outside.Text));
        tester.PumpAndSettle();

        // Because consumesOutsideTap is false, outsideButton is expected to
        // receive a tap.
        Assert.Empty(_opened);
        Assert.Equal((Tag[])[Tag.A, Tag.Anchor], _closed);
        Assert.Equal((Tag[])[Tag.Outside], _selected);

        _selected.Clear();
        _opened.Clear();
        _closed.Clear();
    }

    [Fact(DisplayName = "onOpen is called when the menu is opened")]
    public void OnOpenIsCalledWhenTheMenuIsOpened()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool opened = false;
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            onOpen: () => opened = true,
            menuPanel: new Panel(children: []),
            child: new AnchorButton(Tag.Anchor))));
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.True(opened);

        opened = false;
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        // onOpen should not be called again.
        Assert.False(opened);

        _controller.Open();
        tester.Pump();

        Assert.True(opened);
    }

    [Fact(DisplayName = "onClose is called when the menu is closed")]
    public void OnCloseIsCalledWhenTheMenuIsClosed()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool closed = true;
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            onOpen: () => closed = false,
            onClose: () => closed = true,
            menuPanel: new Panel(children: []),
            child: new AnchorButton(Tag.Anchor))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.False(closed);

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.True(closed);

        _controller.Open();
        tester.Pump();

        Assert.False(closed);

        _controller.Close();
        tester.Pump();

        Assert.True(closed);
    }

    [DebugOnlyFact(DisplayName = "[Default] diagnostics")]
    public void DefaultDiagnostics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        Widget menuAnchor = new RawMenuAnchor(
            controller: _controller,
            childFocusNode: focusNode,
            overlayBuilder: (context, info) => new SizedBox());

        tester.PumpWidget(new App(menuAnchor));
        _controller.Open();
        tester.Pump();

        var builder = new DiagnosticPropertiesBuilder();
        menuAnchor.DebugFillProperties(builder);
        List<string> properties = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal((string[])["has focusNode", "use nearest overlay"], properties);
    }

    [DebugOnlyFact(DisplayName = "[Group] diagnostics")]
    public void GroupDiagnostics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget menuNode = new RawMenuAnchorGroup(
            controller: _controller,
            child: new SizedBox(height: 30.0, width: 30.0));

        tester.PumpWidget(new App(menuNode));
        tester.Pump();

        var builder = new DiagnosticPropertiesBuilder();
        menuNode.DebugFillProperties(builder);
        IEnumerable<string> properties =
            builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString());
        Assert.Equal((string[])["has controller"], properties);
    }

    [Fact(DisplayName = "Surface clip behavior")]
    public void SurfaceClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        _controller.Open();
        tester.Pump();

        // Test default clip behavior.
        Assert.Equal(Clip.AntiAlias, FindMenuPanelDescendent<Container>(tester).ClipBehavior);

        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            menuPanel: new Panel(clipBehavior: Clip.HardEdge, children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        // Test custom clip behavior.
        Assert.Equal(Clip.HardEdge, FindMenuPanelDescendent<Container>(tester).ClipBehavior);
    }

    [Fact(DisplayName = "Tab traversal is not handled")]
    public void TabTraversalIsNotHandled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var bFocusNode = new FocusNode(debugLabel: Tag.B.FocusNode);
        var bbFocusNode = new FocusNode(debugLabel: Tag.B.B.FocusNode);
        tester.AddTearDown(bFocusNode.Dispose);
        tester.AddTearDown(bbFocusNode.Dispose);
        List<Intent> invokedIntents = [];

        tester.PumpWidget(new App(new Row(
            children:
            [
                new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(NextFocusIntent)] = new CallbackAction<NextFocusIntent>(onInvoke: intent =>
                        {
                            invokedIntents.Add(intent);
                            return null;
                        }),
                        [typeof(PreviousFocusIntent)] = new CallbackAction<PreviousFocusIntent>(onInvoke: intent =>
                        {
                            invokedIntents.Add(intent);
                            return null;
                        }),
                    },
                    child: new RawMenuAnchorGroup(
                        controller: _controller,
                        child: new Column(
                            children:
                            [
                                Button.FromTag(Tag.A),
                                new Menu(
                                    menuPanel: new Panel(
                                        children:
                                        [
                                            Button.FromTag(Tag.B.A),
                                            Button.FromTag(Tag.B.B, focusNode: bbFocusNode),
                                            Button.FromTag(Tag.B.C),
                                        ]),
                                    child: new AnchorButton(Tag.B, focusNode: bFocusNode)),
                                Button.FromTag(Tag.C),
                            ]))),
            ])));

        ListenForFocusChanges();

        bFocusNode.RequestFocus();
        tester.Pump();

        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();

        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.Pump();

        Assert.Equal(Tag.B.FocusNode, _focusedMenu);

        // Open and move focus to nested menu
        tester.Tap(Find.Text(Tag.B.Text));
        tester.Pump();
        bbFocusNode.RequestFocus();
        tester.Pump();

        Assert.Equal(Tag.B.B.FocusNode, _focusedMenu);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();

        Assert.Equal(Tag.B.B.FocusNode, _focusedMenu);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.Pump();

        Assert.Equal(Tag.B.B.FocusNode, _focusedMenu);
        Assert.Equal(
            (Intent[])
            [
                new NextFocusIntent(),
                new PreviousFocusIntent(),
                new NextFocusIntent(),
                new PreviousFocusIntent(),
            ],
            invokedIntents,
            IntentComparer);
    }

    [Fact(DisplayName = "Menu closes on view size change")]
    public void MenuClosesOnViewSizeChange()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var mediaQueryData = MediaQueryData.FromView(tester.View);

        bool opened = false;
        bool closed = false;

        Widget Build(Size size)
        {
            return new MediaQuery(
                data: mediaQueryData.CopyWith(size: size),
                child: new App(new Menu(
                    onOpen: () =>
                    {
                        opened = true;
                        closed = false;
                    },
                    onClose: () =>
                    {
                        opened = false;
                        closed = true;
                    },
                    controller: _controller,
                    menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                    child: new AnchorButton(Tag.Anchor))));
        }

        tester.PumpWidget(Build(mediaQueryData.Size));
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.True(opened);
        Assert.False(closed);

        var smallSize = new Size(200.0, 200.0);
        ChangeSurfaceSize(tester, smallSize);
        tester.PumpWidget(Build(smallSize));

        Assert.False(opened);
        Assert.True(closed);
    }

    [Fact(DisplayName = "Menu closes on ancestor scroll")]
    public void MenuClosesOnAncestorScroll()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new App(new SingleChildScrollView(
            controller: scrollController,
            child: new Menu(
                onOpen: () => OnOpen(Tag.Anchor),
                onClose: () => OnClose(Tag.Anchor),
                menuPanel: new Panel(
                    children:
                    [
                        Button.FromTag(Tag.A),
                        Button.FromTag(Tag.B),
                        Button.FromTag(Tag.C),
                        Button.FromTag(Tag.D),
                    ]),
                child: new AnchorButton(Tag.Anchor)))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.NotEmpty(_opened);
        Assert.Empty(_closed);
        _opened.Clear();

        scrollController.JumpTo(1000.0);
        tester.Pump();

        Assert.Empty(_opened);
        Assert.NotEmpty(_closed);
    }

    [Fact(DisplayName = "Menus do not close on root menu internal scroll")]
    public void MenusDoNotCloseOnRootMenuInternalScroll()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/122168.
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        bool rootOpened = false;
        var largeButtonConstraints = BoxConstraints.TightFor(width: 200.0, height: 300.0);

        tester.PumpWidget(new App(new SingleChildScrollView(
            controller: scrollController,
            child: new Container(
                height: 700.0,
                alignment: Alignment.TopLeft,
                child: new Menu(
                    onOpen: () => rootOpened = true,
                    onClose: () => rootOpened = false,
                    menuPanel: new Panel(
                        children:
                        [
                            new Menu(
                                onOpen: () => OnOpen(Tag.A),
                                onClose: () => OnClose(Tag.A),
                                menuPanel: new Panel(
                                    children: [Button.FromTag(Tag.A.A, constraints: largeButtonConstraints)]),
                                child: new AnchorButton(Tag.A, constraints: largeButtonConstraints)),
                            Button.FromTag(Tag.B, constraints: largeButtonConstraints),
                            Button.FromTag(Tag.C, constraints: largeButtonConstraints),
                            Button.FromTag(Tag.D, constraints: largeButtonConstraints),
                        ]),
                    child: new AnchorButton(Tag.Anchor))))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();
        Assert.True(rootOpened);

        // Hover the first submenu anchor.
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        tester.Tap(Find.Text(Tag.A.Text));
        tester.SendEventToBinding(pointer.Hover(tester.GetCenter(Find.Text(Tag.A.Text))));
        tester.Pump();
        Assert.Equal((Tag[])[Tag.A], _opened);

        // Menus do not close on internal scroll.
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 30.0)));
        tester.Pump();
        Assert.True(rootOpened);
        Assert.Empty(_closed);

        // Menus close on external scroll.
        scrollController.JumpTo(700.0);
        tester.Pump();
        Assert.False(rootOpened);
        Assert.Equal((Tag[])[Tag.A], _closed);
    }

    /// <summary>Dart's const intents are canonicalized; here they are equal by type and direction.</summary>
    private static bool IntentComparer(Intent expected, Intent actual) =>
        expected.GetType() == actual.GetType()
        && (expected as DirectionalFocusIntent)?.Direction == (actual as DirectionalFocusIntent)?.Direction;

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_HasListeners")]
    private static extern bool HasListeners(ChangeNotifier notifier);

    [Fact(DisplayName = "Ancestor scroll listener is removed on dispose")]
    public void AncestorScrollListenerIsRemovedOnDispose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/187853.
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                controller: scrollController,
                child: new RawMenuAnchor(
                    controller: new MenuController(),
                    overlayBuilder: (context, info) => new SizedBox()))));

        ValueNotifier<bool> notifier = scrollController.Position.IsScrollingNotifier;

        Assert.True(HasListeners(notifier));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(controller: scrollController, child: new SizedBox())));

        Assert.False(HasListeners(notifier));
    }

    [Fact(DisplayName = "Menu builder rebuilds when isOpen state changes")]
    public void MenuBuilderRebuildsWhenIsOpenStateChanges()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool isOpen = false;
        int openCount = 0;
        int closeCount = 0;

        tester.PumpWidget(new App(new Menu(
            menuPanel: new Panel(children: [Button.FromText("Menu Item")]),
            builder: (context, controller, child) =>
            {
                isOpen = controller.IsOpen;
                return new Button(
                    new Text(isOpen ? "close" : "open"),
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
                    });
            },
            onOpen: () => openCount++,
            onClose: () => closeCount++)));

        Finds.OneWidget(Find.Text("open"));
        Assert.False(isOpen);
        Assert.Equal(0, openCount);
        Assert.Equal(0, closeCount);

        tester.Tap(Find.Text("open"));
        tester.Pump();

        Finds.OneWidget(Find.Text("close"));
        Assert.True(isOpen);
        Assert.Equal(1, openCount);
        Assert.Equal(0, closeCount);

        tester.Tap(Find.Text("close"));
        tester.Pump();

        Finds.OneWidget(Find.Text("open"));
        Assert.False(isOpen);
        Assert.Equal(1, openCount);
        Assert.Equal(1, closeCount);
    }

    [Fact(DisplayName = "Content is shown in the root overlay when useRootOverlay is true")]
    public void ContentIsShownInTheRootOverlayWhenUseRootOverlayIsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        var overlayKey = new UniqueKey();
        Finder a = Find.Text(Tag.A.Text);
        Finder aa = Find.Text(Tag.A.A.Text);

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });

        tester.PumpWidget(new App(new Overlay(
            key: overlayKey,
            initialEntries:
            [
                overlayEntry = new OverlayEntry(builder: context => new Center(child: new Menu(
                    useRootOverlay: true,
                    controller: controller,
                    menuPanel: new Panel(
                        children:
                        [
                            new Menu(
                                menuPanel: new Panel(children: [Button.FromTag(Tag.A.A)]),
                                child: new AnchorButton(Tag.A)),
                        ])))),
            ])));

        Finds.Nothing(a);

        // Open the menu.
        controller.Open();
        tester.Pump();
        tester.Tap(a);
        tester.Pump();

        Finds.OneWidget(a);
        Finds.OneWidget(aa);

        // Expect two overlays: the root overlay created by WidgetsApp and the
        // overlay created by the boilerplate code.
        Finds.NWidgets(Find.ByType<Overlay>(), 2);

        IEnumerable<Overlay> overlays = tester.WidgetList<Overlay>(Find.ByType<Overlay>());
        Overlay nonRootOverlay = tester.Widget<Overlay>(Find.ByKey(overlayKey));
        Overlay rootOverlay = overlays.First(overlay => overlay != nonRootOverlay);

        RenderObject menuTheater = FindAncestorRenderTheaters(tester.RenderObject<RenderObject>(a))[0];
        RenderObject submenuTheater = FindAncestorRenderTheaters(tester.RenderObject<RenderObject>(aa))[0];

        // Check that the ancestor _RenderTheater for the menu item is the one
        // from the root overlay.
        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByWidget(rootOverlay)), menuTheater);
        Assert.Equal(submenuTheater, menuTheater);
    }

    [Fact(DisplayName = "Content is shown in the nearest ancestor overlay when useRootOverlay is false")]
    public void ContentIsShownInTheNearestAncestorOverlayWhenUseRootOverlayIsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        var overlayKey = new UniqueKey();
        Finder a = Find.Text(Tag.A.Text);
        Finder aa = Find.Text(Tag.A.A.Text);

        OverlayEntry overlayEntry = null!;
        tester.AddTearDown(() =>
        {
            overlayEntry.Remove();
            overlayEntry.Dispose();
        });

        tester.PumpWidget(new App(new Overlay(
            key: overlayKey,
            initialEntries:
            [
                overlayEntry = new OverlayEntry(builder: context => new Center(child: new Menu(
                    controller: controller,
                    menuPanel: new Panel(
                        children:
                        [
                            new Menu(
                                useRootOverlay: true,
                                menuPanel: new Panel(children: [Button.FromTag(Tag.A.A)]),
                                child: new AnchorButton(Tag.A)),
                        ])))),
            ])));

        Finds.Nothing(a);

        // Open the menu.
        controller.Open();
        tester.Pump();
        tester.Tap(a);
        tester.Pump();

        Finds.OneWidget(a);
        Finds.OneWidget(aa);

        // Expect two overlays: the root overlay created by WidgetsApp and the
        // overlay created by the boilerplate code.
        Finds.NWidgets(Find.ByType<Overlay>(), 2);

        Overlay nonRootOverlay = tester.Widget<Overlay>(Find.ByKey(overlayKey));
        RenderObject menuTheater = FindAncestorRenderTheaters(tester.RenderObject<RenderObject>(a))[0];
        RenderObject submenuTheater = FindAncestorRenderTheaters(tester.RenderObject<RenderObject>(aa))[0];

        // Check that the ancestor _RenderTheater for the menu item is the one
        // from the root overlay.
        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByWidget(nonRootOverlay)), menuTheater);
        Assert.Equal(submenuTheater, menuTheater);
    }

    [Fact(DisplayName = "Parent updates are not triggered during builds")]
    public void ParentUpdatesAreNotTriggeredDuringBuilds()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // This test ensures that _MenuAnchor._childChangedOpenState does not
        // rebuild a child's parent if that parent is currently building.
        var mediaQueryData = MediaQueryData.FromView(tester.View);

        Widget Build(Size size)
        {
            return new App(new MediaQuery(
                data: mediaQueryData.CopyWith(size: size),
                child: new RawMenuAnchorGroup(
                    controller: _controller,
                    child: new Menu(menuPanel: new Panel(children: []), child: new AnchorButton(Tag.Anchor)))));
        }

        tester.PumpWidget(Build(mediaQueryData.Size));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        var smallSize = new Size(200.0, 200.0);
        ChangeSurfaceSize(tester, smallSize);

        tester.PumpWidget(Build(smallSize));
        tester.Pump();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "onOpenRequested Triggered by MenuController.open")]
    public void TriggeredByMenuControllerOpen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        int onOpenCalled = 0;
        int onOpenRequestedCalled = 0;

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onOpen: () => onOpenCalled += 1,
            onOpenRequested: (position, showMenu) => onOpenRequestedCalled += 1,
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        Assert.Equal(0, onOpenCalled);
        Assert.Equal(0, onOpenRequestedCalled);

        controller.Open();
        tester.Pump();

        Assert.Equal(0, onOpenCalled);
        Assert.Equal(1, onOpenRequestedCalled);
    }

    [Fact(DisplayName = "onOpenRequested Is passed a position")]
    public void IsPassedAPosition()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        Offset? menuPosition = null;

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onOpenRequested: (position, showOverlay) => menuPosition = position,
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        Assert.Null(menuPosition);

        controller.Open();
        tester.Pump();

        Assert.Null(menuPosition);

        controller.Close();
        tester.Pump();

        Assert.Null(menuPosition);

        controller.Open(position: new Offset(10.0, 15.0));
        tester.Pump();

        Assert.Equal(new Offset(10.0, 15.0), menuPosition);
    }

    [Fact(DisplayName = "onOpenRequested showOverlay triggers onOpen")]
    public void ShowOverlayTriggersOnOpen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        int onOpenCalled = 0;
        int onOpenRequestedCalled = 0;
        Action? showMenuOverlay = null;

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onOpen: () => onOpenCalled += 1,
            onOpenRequested: (position, showOverlay) =>
            {
                onOpenRequestedCalled += 1;
                showMenuOverlay = showOverlay;
            },
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        Assert.Equal(0, onOpenRequestedCalled);
        Assert.Equal(0, onOpenCalled);

        controller.Open();
        tester.Pump();

        Assert.Equal(1, onOpenRequestedCalled);
        Assert.Equal(0, onOpenCalled);

        controller.Open();
        tester.Pump();

        // Calling open again will trigger onOpenRequested again.
        Assert.Equal(2, onOpenRequestedCalled);
        Assert.Equal(0, onOpenCalled);

        showMenuOverlay!();
        tester.Pump();

        Assert.Equal(2, onOpenRequestedCalled);
        Assert.Equal(1, onOpenCalled);

        // Calling showOverlay again will trigger onOpen again.
        showMenuOverlay!();
        tester.Pump();

        Assert.Equal(2, onOpenRequestedCalled);
        Assert.Equal(2, onOpenCalled);
    }

    [Fact(DisplayName = "onOpenRequested showOverlay shows the menu at a position")]
    public void ShowOverlayShowsTheMenuAtAPosition()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onOpenRequested: (position, showOverlay) => new Timer(TimeSpan.FromMilliseconds(100), () => showOverlay()),
            overlayBuilder: (context, info) => new Positioned(
                top: info.Position?.Dy ?? 0.0,
                left: info.Position?.Dx ?? 0.0,
                child: SizedBox.Square(key: Tag.A.Key, dimension: 300.0)),
            child: new AnchorButton(Tag.Anchor))));

        Finds.Nothing(Find.ByKey(Tag.A.Key));

        controller.Open();
        tester.Pump();

        Finds.Nothing(Find.ByKey(Tag.A.Key));

        tester.Pump(TimeSpan.FromMilliseconds(101));

        Finds.OneWidget(Find.ByKey(Tag.A.Key));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(Tag.A.Key)));

        controller.Open(position: new Offset(50.0, 50.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(101));

        Finds.OneWidget(Find.ByKey(Tag.A.Key));
        Assert.Equal(new Offset(50.0, 50.0), tester.GetTopLeft(Find.ByKey(Tag.A.Key)));
    }

    [Fact(DisplayName = "onOpenRequested showOverlay does nothing after the menu is disposed")]
    public void ShowOverlayDoesNothingAfterTheMenuIsDisposed()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Action? showMenuOverlay = null;
        int onOpenCalled = 0;
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            onOpen: () => onOpenCalled += 1,
            onOpenRequested: (position, showOverlay) => showMenuOverlay = showOverlay,
            overlayBuilder: (context, info) => SizedBox.Square(dimension: 300.0, child: new Text("Overlay")),
            child: new AnchorButton(Tag.Anchor))));

        _controller.Open();
        showMenuOverlay!();
        tester.Pump();

        Assert.Equal(1, onOpenCalled);
        Finds.OneWidget(Find.Text("Overlay"));

        _controller.Close();
        tester.Pump();
        tester.PumpWidget(new App(new SizedBox()));

        showMenuOverlay!();

        Assert.Equal(1, onOpenCalled);
    }

    [Fact(DisplayName = "onCloseRequested Triggered by MenuController.close")]
    public void TriggeredByMenuControllerClose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        int onCloseRequestedCalled = 0;

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onCloseRequested: hideOverlay => onCloseRequestedCalled += 1,
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        Assert.Equal(0, onCloseRequestedCalled);

        controller.Open();
        tester.Pump();

        Assert.Equal(0, onCloseRequestedCalled);

        controller.Close();
        tester.Pump();

        Assert.Equal(1, onCloseRequestedCalled);
    }

    [Fact(DisplayName = "onCloseRequested hideOverlay triggers onClose")]
    public void HideOverlayTriggersOnClose()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();
        int onCloseCalled = 0;

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onClose: () => onCloseCalled += 1,
            onCloseRequested: hideOverlay => new Timer(TimeSpan.FromMilliseconds(100), hideOverlay),
            menuPanel: new Panel(children: [new Text("Button 1")]),
            child: new AnchorButton(Tag.Anchor))));

        controller.Open();
        tester.Pump();

        controller.Close();
        tester.Pump();

        Assert.Equal(0, onCloseCalled);

        tester.Pump(TimeSpan.FromMilliseconds(99));

        Assert.Equal(0, onCloseCalled);

        tester.Pump(TimeSpan.FromMilliseconds(2));

        Assert.Equal(1, onCloseCalled);
    }

    [Fact(DisplayName = "onCloseRequested hideOverlay hides the menu overlay")]
    public void HideOverlayHidesTheMenuOverlay()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new MenuController();

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onCloseRequested: hideOverlay => new Timer(TimeSpan.FromMilliseconds(100), hideOverlay),
            overlayBuilder: (context, info) => SizedBox.Square(dimension: 300.0, child: new Text("Overlay")),
            child: new AnchorButton(Tag.Anchor))));

        Finds.Nothing(Find.Text("Overlay"));

        controller.Open();
        tester.Pump();

        Finds.OneWidget(Find.Text("Overlay"));

        controller.Close();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(99));

        Finds.OneWidget(Find.Text("Overlay"));

        tester.Pump(TimeSpan.FromMilliseconds(2));

        Finds.Nothing(Find.Text("Overlay"));
    }

    [Fact(DisplayName = "onCloseRequested hideOverlay does nothing when called after disposal")]
    public void HideOverlayDoesNothingWhenCalledAfterDisposal()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Action? hideMenuOverlay = null;
        int onCloseCalled = 0;
        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            onClose: () => onCloseCalled += 1,
            onCloseRequested: hideOverlay => hideMenuOverlay = hideOverlay,
            overlayBuilder: (context, info) => SizedBox.Square(dimension: 300.0, child: new Text("Overlay")),
            child: new AnchorButton(Tag.Anchor))));

        _controller.Open();
        tester.Pump();

        Finds.OneWidget(Find.Text("Overlay"));

        _controller.Close();
        hideMenuOverlay!();
        tester.Pump();

        Assert.Equal(1, onCloseCalled);
        Finds.Nothing(Find.Text("Overlay"));

        _controller.Open();
        tester.Pump();

        Finds.OneWidget(Find.Text("Overlay"));

        tester.PumpWidget(new App(new SizedBox()));

        hideMenuOverlay!();

        Assert.Equal(1, onCloseCalled);
    }

    [Fact(DisplayName = "onCloseRequested onCloseRequested is called on descendants before parent")]
    public void OnCloseRequestedIsCalledOnDescendantsBeforeParent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<NestedTag> closeOrder = [];
        var controller = new MenuController();

        tester.PumpWidget(new App(new Menu(
            controller: controller,
            onCloseRequested: hideOverlay => closeOrder.Add(Tag.A),
            menuPanel: new Panel(
                children:
                [
                    new Menu(
                        onCloseRequested: hideMenu => closeOrder.Add(Tag.A.A),
                        menuPanel: new Panel(
                            children:
                            [
                                new Menu(
                                    onCloseRequested: hideMenu => closeOrder.Add(Tag.A.A.A),
                                    menuPanel: new Panel(children: [new SizedBox()]),
                                    child: new AnchorButton(Tag.A.A.A)),
                            ]),
                        child: new AnchorButton(Tag.A.A)),
                ]))));

        // Open parent menu.
        controller.Open();
        tester.Pump();

        // Open submenu.
        tester.Tap(Find.Text(Tag.A.A.Text));
        tester.Pump();

        // Open sub-submenu.
        tester.Tap(Find.Text(Tag.A.A.A.Text));
        tester.Pump();

        // Menus call onCloseRequested on their children when opening, so clear
        // previous close events.
        closeOrder.Clear();

        controller.Close();
        tester.Pump();

        Assert.Equal((NestedTag[])[Tag.A, Tag.A.A, Tag.A.A.A], closeOrder);
    }

    [Fact(DisplayName = "onCloseRequested Async onClose is called on descendants before parent")]
    public void AsyncOnCloseIsCalledOnDescendantsBeforeParent()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<NestedTag> closeOrder = [];

        tester.PumpWidget(new App(new Menu(
            controller: _controller,
            onCloseRequested: hideOverlay =>
            {
                // Called second
                new Timer(TimeSpan.FromMilliseconds(35), hideOverlay);
            },
            onClose: () => closeOrder.Add(Tag.A),
            menuPanel: new Panel(
                children:
                [
                    new Menu(
                        onCloseRequested: hideOverlay => new Timer(TimeSpan.FromMilliseconds(50), hideOverlay),
                        onClose: () => closeOrder.Add(Tag.A.A),
                        menuPanel: new Panel(
                            children:
                            [
                                new Menu(
                                    onCloseRequested: hideOverlay =>
                                    {
                                        // Called first
                                        new Timer(TimeSpan.FromMilliseconds(10), hideOverlay);
                                    },
                                    onClose: () => closeOrder.Add(Tag.A.A.A),
                                    menuPanel: new Panel(
                                        children:
                                        [
                                            new Menu(
                                                onCloseRequested: hideOverlay => new Timer(
                                                    TimeSpan.FromMilliseconds(25),
                                                    hideOverlay),
                                                onClose: () => closeOrder.Add(Tag.A.A.A.A),
                                                menuPanel: new Panel(children: [new Text(Tag.A.A.A.A.A.Text)]),
                                                child: new AnchorButton(Tag.A.A.A.A)),
                                        ]),
                                    child: new AnchorButton(Tag.A.A.A)),
                            ]),
                        child: new AnchorButton(Tag.A.A)),
                ]))));

        // Open parent menu.
        _controller.Open();
        tester.Pump();

        // Open submenu.
        tester.Tap(Find.Text(Tag.A.A.Text));
        tester.Pump();

        // Open sub-submenu.
        tester.Tap(Find.Text(Tag.A.A.A.Text));
        tester.Pump();

        tester.Tap(Find.Text(Tag.A.A.A.A.Text));
        tester.Pump();

        // Menus call onCloseRequested on their children when opening, so clear
        // previous close events.
        closeOrder.Clear();

        _controller.Close();
        tester.Pump();

        tester.Pump(TimeSpan.FromMilliseconds(9));

        Assert.Empty(closeOrder);

        // 11 milliseconds.
        tester.Pump(TimeSpan.FromMilliseconds(2));

        Assert.Equal((NestedTag[])[Tag.A.A.A.A, Tag.A.A.A], closeOrder);

        // 34 milliseconds.
        tester.Pump(TimeSpan.FromMilliseconds(23));

        Assert.Equal((NestedTag[])[Tag.A.A.A.A, Tag.A.A.A], closeOrder);

        // 36 milliseconds.
        tester.Pump(TimeSpan.FromMilliseconds(2));

        Assert.Equal((NestedTag[])[Tag.A.A.A.A, Tag.A.A.A, Tag.A.A, Tag.A], closeOrder);

        // The test framework checks for pending timers at the end of the
        // testWidgets function body, before the teardown callbacks run.
        //
        // Pump enough time for all timers to complete to ensure that any pending
        // timers are from the test and not from the teardown.
        tester.Pump(TimeSpan.FromMilliseconds(20));
    }

    [Fact(DisplayName = "onCloseRequested DismissMenuAction triggers onCloseRequested")]
    public void DismissMenuActionTriggersOnCloseRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var focusNode = new FocusNode();
        tester.AddTearDown(focusNode.Dispose);
        List<Tag> closeRequests = [];

        tester.PumpWidget(new App(new Menu(
            onCloseRequested: hideOverlay => closeRequests.Add(Tag.A),
            menuPanel: new Panel(
                children:
                [
                    new Menu(
                        onCloseRequested: hideOverlay => closeRequests.Add(Tag.A.A),
                        menuPanel: new Panel(
                            children:
                            [
                                new Menu(
                                    controller: _controller,
                                    onCloseRequested: hideOverlay => closeRequests.Add(Tag.A.A.A),
                                    menuPanel: new Panel(children: [new Text(Tag.A.A.A.A.Text)]),
                                    child: new AnchorButton(Tag.A.A.A, focusNode: focusNode)),
                            ]),
                        child: new AnchorButton(Tag.A.A)),
                ]),
            child: new AnchorButton(Tag.A))));

        tester.Tap(Find.Text(Tag.A.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.A.A.Text));
        tester.Pump();
        tester.Tap(Find.Text(Tag.A.A.A.Text));
        tester.Pump();

        focusNode.RequestFocus();
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.A.A.A.Text));
        Assert.Equal((Tag[])[Tag.A.A, Tag.A.A.A], closeRequests);

        closeRequests.Clear();

        new ActionDispatcher().InvokeAction(
            new DismissMenuAction(controller: _controller),
            new DismissIntent(),
            focusNode.Context);

        tester.Pump();

        Assert.Equal((Tag[])[Tag.A, Tag.A.A, Tag.A.A.A], closeRequests);
        Finds.OneWidget(Find.Text(Tag.A.A.A.A.Text));
    }

    [Fact(DisplayName = "onCloseRequested Outside tap triggers onCloseRequested")]
    public void OutsideTapTriggersOnCloseRequested()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        int closeRequests = 0;
        tester.PumpWidget(new App(new Menu(
            onCloseRequested: hideOverlay =>
            {
                closeRequests += 1;
                hideOverlay();
            },
            child: new AnchorButton(Tag.Anchor),
            overlayBuilder: (context, info) => new Positioned(
                left: info.AnchorRect.Left,
                top: info.AnchorRect.Bottom,
                child: new TapRegion(
                    groupId: info.TapRegionGroupId,
                    onTapOutside: @event => MenuController.MaybeOf(context)?.Close(),
                    child: new Text(Tag.A.Text))))));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.Equal(0, closeRequests);

        // Tap outside the menu to trigger the close request.
        tester.TapAt(Offset.Zero);
        tester.Pump();

        Assert.Equal(1, closeRequests);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "onCloseRequested View size change triggers onCloseRequested on open menu")]
    public void ViewSizeChangeTriggersOnCloseRequestedOnOpenMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var mediaQueryData = MediaQueryData.FromView(tester.View);

        int onCloseRequestedCalled = 0;

        Widget Build(Size size)
        {
            return new MediaQuery(
                data: mediaQueryData.CopyWith(size: size),
                child: new App(new Menu(
                    onCloseRequested: hideOverlay =>
                    {
                        onCloseRequestedCalled += 1;
                        hideOverlay();
                    },
                    controller: _controller,
                    menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
                    child: new AnchorButton(Tag.Anchor))));
        }

        tester.PumpWidget(Build(mediaQueryData.Size));
        tester.Pump();

        // Test menu resize before first open.
        tester.PumpWidget(Build(new Size(250.0, 250.0)));
        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.Equal(0, onCloseRequestedCalled);
        Finds.OneWidget(Find.Text(Tag.A.Text));

        tester.PumpWidget(Build(new Size(200.0, 200.0)));

        Assert.Equal(1, onCloseRequestedCalled);

        tester.Pump();

        Assert.False(_controller.IsOpen);

        // Test menu resize after close.
        tester.PumpWidget(Build(new Size(300.0, 300.0)));

        Assert.Equal(1, onCloseRequestedCalled);
    }

    [Fact(DisplayName = "onCloseRequested Ancestor scroll triggers onCloseRequested on open menu")]
    public void AncestorScrollTriggersOnCloseRequestedOnOpenMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        int onCloseRequestedCalled = 0;

        tester.PumpWidget(new App(new SingleChildScrollView(
            controller: scrollController,
            child: new SizedBox(
                height: 1000.0,
                child: new Menu(
                    onCloseRequested: hideOverlay =>
                    {
                        onCloseRequestedCalled += 1;
                        hideOverlay();
                    },
                    menuPanel: new Panel(
                        children:
                        [
                            Button.FromTag(Tag.A),
                            Button.FromTag(Tag.B),
                            Button.FromTag(Tag.C),
                            Button.FromTag(Tag.D),
                        ]),
                    child: new AnchorButton(Tag.Anchor))))));

        scrollController.JumpTo(10.0);
        tester.Pump();

        // The menu is not open, so onCloseRequested should not be called.
        Assert.Equal(0, onCloseRequestedCalled);

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.A.Text));
        Assert.Equal(0, onCloseRequestedCalled);

        scrollController.JumpTo(500.0);
        tester.Pump();

        // Make sure we didn't just scroll the menu off-screen.
        Finds.OneWidget(Find.Text(Tag.Anchor.Text));
        Assert.Equal(1, onCloseRequestedCalled);
        Finds.Nothing(Find.Text(Tag.A.Text));

        scrollController.JumpTo(5.0);
        tester.Pump();

        Finds.OneWidget(Find.Text(Tag.Anchor.Text));
        Assert.Equal(1, onCloseRequestedCalled);
    }

    [Fact(DisplayName = "MenuController can be overridden after removing final modifier")]
    public void MenuControllerCanBeOverriddenAfterRemovingFinalModifier()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var customController = new CustomMenuController();

        tester.PumpWidget(new App(new Menu(
            controller: customController,
            menuPanel: new Panel(children: [new Text(Tag.A.Text)]),
            child: new AnchorButton(Tag.Anchor))));

        customController.Open();
        tester.Pump();

        Assert.True(customController.IsOpen);
        Assert.Equal(1, customController.OpenCallCount);
        Finds.OneWidget(Find.Text(Tag.A.Text));

        customController.Close();
        tester.Pump();

        Assert.False(customController.IsOpen);
        Assert.Equal(1, customController.CloseCallCount);
        Finds.Nothing(Find.Text(Tag.A.Text));
    }

    [Fact(DisplayName = "RawMenuAnchor correctly updates anchorRect for overlayBuilder when anchor moves")]
    public void RawMenuAnchorCorrectlyUpdatesAnchorRectForOverlayBuilderWhenAnchorMoves()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        RawMenuOverlayInfo? overlayPosition = null;
        StateSetter setState = null!;
        bool showAdditionalWidget = true;

        tester.PumpWidget(new App(new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new Column(
                children:
                [
                    .. showAdditionalWidget ? (SizedBox[])[new SizedBox(width: 100.0, height: 100.0)] : [],
                    new RawMenuAnchor(
                        overlayBuilder: (context, position) =>
                        {
                            overlayPosition = position;
                            return new SizedBox();
                        },
                        controller: _controller,
                        child: new AnchorButton(Tag.Anchor, onPressed: OnPressed)),
                ]);
        })));

        tester.Tap(Find.Text(Tag.Anchor.Text));
        tester.Pump();

        Assert.Equal(tester.GetRect(Find.ByType<Button>()), overlayPosition!.AnchorRect);

        setState(() => showAdditionalWidget = false);

        tester.PumpAndSettle();

        Assert.Equal(tester.GetRect(Find.ByType<Button>()), overlayPosition!.AnchorRect);
    }

    [Fact(DisplayName = "RawMenuAnchor does not crash at zero area")]
    public void RawMenuAnchorDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new MenuController();
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new RawMenuAnchor(
                controller: controller,
                overlayBuilder: (_, _) => new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RawMenuAnchor>()));
        controller.Open();
    }

    [Fact(DisplayName = "RawMenuAnchorGroup does not crash at zero area")]
    public void RawMenuAnchorGroupDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new MenuController();
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new RawMenuAnchorGroup(controller: controller, child: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RawMenuAnchorGroup>()));
        controller.Open();
    }

    private sealed class CustomMenuController : MenuController
    {
        public int OpenCallCount { get; set; } = 0;

        public int CloseCallCount { get; set; } = 0;

        public override void Open(Offset? position = null)
        {
            OpenCallCount++;
            base.Open(position: position);
        }

        public override void Close()
        {
            CloseCallCount++;
            base.Close();
        }
    }

    private abstract class Tag
    {
        public static NestedTag Anchor { get; } = new NestedTag("anchor");

        public static NestedTag Outside { get; } = new NestedTag("outside");

        public static NestedTag A { get; } = new NestedTag("a");

        public static NestedTag B { get; } = new NestedTag("b");

        public static NestedTag C { get; } = new NestedTag("c");

        public static NestedTag D { get; } = new NestedTag("d");

        public Tag()
        {
        }

        public abstract string Text { get; }

        public abstract string FocusNode { get; }

        public abstract int Level { get; }

        public override string ToString()
        {
            return $"Tag({Text}, level: {Level})";
        }

        public override bool Equals(object? obj) =>
            obj is Tag other && Text == other.Text && Level == other.Level;

        public override int GetHashCode() => HashCode.Combine(Text, Level);
    }

    private sealed class NestedTag : Tag
    {
        private readonly string _name;

        private readonly Tag? _prefix;

        public override int Level { get; }

        public NestedTag(string name, Tag? prefix = null, int level = 0)
        {
            Level = level;
            _name = name;
            _prefix = prefix;
        }

        public NestedTag A => new NestedTag("a", prefix: this, level: Level + 1);

        public NestedTag B => new NestedTag("b", prefix: this, level: Level + 1);

        public NestedTag C => new NestedTag("c", prefix: this, level: Level + 1);

        public override string Text
        {
            get
            {
                if (Level == 0 || _prefix == null)
                {
                    return _name;
                }
                return $"{_prefix.Text}.{_name}";
            }
        }

        public override string FocusNode => $"Focus[{Text}]";

        public Key Key => new ValueKey<string>($"{Text}_Key");
    }

    private sealed class Button : StatefulWidget
    {
        public Widget Child { get; }

        public Action? OnPressed { get; }

        public Action<bool>? OnFocusChange { get; }

        public FocusNode? FocusNode { get; }

        public bool Autofocus { get; }

        public BoxConstraints? Constraints { get; }

        public string? FocusNodeLabel { get; }

        public Button(
            Widget child,
            Key? key = null,
            Action? onPressed = null,
            FocusNode? focusNode = null,
            bool autofocus = false,
            Action<bool>? onFocusChange = null,
            string? focusNodeLabel = null,
            BoxConstraints? constraints = null) : base(key: key)
        {
            Child = child;
            OnPressed = onPressed;
            FocusNode = focusNode;
            Autofocus = autofocus;
            OnFocusChange = onFocusChange;
            FocusNodeLabel = focusNodeLabel;
            Constraints = constraints ?? BoxConstraints.TightFor(width: 225.0, height: 32.0);
        }

        public static Button FromText(
            string text,
            Action? onPressed = null,
            FocusNode? focusNode = null,
            bool autofocus = false,
            BoxConstraints? constraints = null,
            Action<bool>? onFocusChange = null) => new(
            new Text(text),
            onPressed: onPressed,
            focusNode: focusNode,
            autofocus: autofocus,
            constraints: constraints,
            onFocusChange: onFocusChange);

        public static Button FromTag(
            Tag tag,
            Action? onPressed = null,
            FocusNode? focusNode = null,
            bool autofocus = false,
            BoxConstraints? constraints = null,
            Action<bool>? onFocusChange = null) => new(
            new Text(tag.Text),
            onPressed: onPressed,
            focusNode: focusNode,
            autofocus: autofocus,
            constraints: constraints,
            onFocusChange: onFocusChange,
            focusNodeLabel: tag.FocusNode);

        public override State CreateState() => new ButtonState();
    }

    private sealed class ButtonState : State<Button>
    {
        private Dictionary<Type, FlutterAction> ButtonActions => new()
        {
            [typeof(ActivateIntent)] = new CallbackAction<ActivateIntent>(onInvoke: ActivateOnIntent),
            [typeof(ButtonActivateIntent)] = new CallbackAction<ButtonActivateIntent>(onInvoke: ActivateOnIntent),
        };

        private FocusNode? _internalFocusNode;

        private readonly WidgetStatesController _states = new WidgetStatesController();

        private Brightness _brightness = Brightness.Light;

        private FocusNode FocusNode => Widget.FocusNode ?? _internalFocusNode!;

        public override void InitState()
        {
            base.InitState();
            if (Widget.FocusNode == null)
            {
                _internalFocusNode = new FocusNode(debugLabel: Widget.FocusNodeLabel);
            }
            _states.AddListener(() => SetState(() => { }));
        }

        public override void DidUpdateWidget(Button oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.FocusNode != Widget.FocusNode)
            {
                if (Widget.FocusNode == null)
                {
                    _internalFocusNode = new FocusNode(debugLabel: Widget.FocusNodeLabel);
                }
                else
                {
                    _internalFocusNode?.Dispose();
                    _internalFocusNode = null;
                }
            }
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _brightness = MediaQuery.MaybePlatformBrightnessOf(Context) ?? _brightness;
        }

        public override void Dispose()
        {
            _internalFocusNode?.Dispose();
            _states.Dispose();
            _internalFocusNode = null;
            base.Dispose();
        }

        private object? ActivateOnIntent(Intent intent)
        {
            HandlePressed();
            return null;
        }

        private void HandlePressed()
        {
            Widget.OnPressed?.Invoke();
            _states.Update(WidgetState.Pressed, true);
        }

        private void HandleTapDown(TapDownDetails details)
        {
            _states.Update(WidgetState.Pressed, true);
        }

        private void HandleFocusChange(bool value)
        {
            _states.Update(WidgetState.Focused, value);
            Widget.OnFocusChange?.Invoke(value);
        }

        private void HandleExit(PointerExitEvent @event)
        {
            _states.Update(WidgetState.Hovered, false);
        }

        private void HandleHover(PointerHoverEvent @event)
        {
            _states.Update(WidgetState.Hovered, true);
        }

        private void HandleTapUp(TapUpDetails details)
        {
            _states.Update(WidgetState.Pressed, false);
            HandlePressed();
        }

        private void HandleTapCancel()
        {
            _states.Update(WidgetState.Pressed, false);
        }

        public override Widget Build(BuildContext context)
        {
            return DefaultTextStyle.Merge(
                style: TextStyle,
                child: new MergeSemantics(child: new Semantics(
                    button: true,
                    child: new Actions(
                        actions: ButtonActions,
                        child: new Focus(
                            debugLabel: Widget.FocusNodeLabel,
                            onFocusChange: HandleFocusChange,
                            autofocus: Widget.Autofocus,
                            focusNode: FocusNode,
                            child: new MouseRegion(
                                onHover: HandleHover,
                                onExit: HandleExit,
                                child: new GestureDetector(
                                    onTapDown: HandleTapDown,
                                    onTapCancel: HandleTapCancel,
                                    onTapUp: HandleTapUp,
                                    child: new Container(
                                        constraints: Widget.Constraints,
                                        decoration: Decoration,
                                        padding: EdgeInsets.Symmetric(horizontal: 12.0),
                                        child: new Align(
                                            alignment: AlignmentDirectional.CenterStart,
                                            child: Widget.Child)))))))));
        }

        private BoxDecoration? Decoration
        {
            get
            {
                if (_states.Value.Contains(WidgetState.Pressed))
                {
                    return new BoxDecoration(Color: new Color(0xFF007BFF));
                }
                if (_states.Value.Contains(WidgetState.Focused))
                {
                    return _brightness switch
                    {
                        Brightness.Dark => new BoxDecoration(Color: new Color(0x95007BFF)),
                        Brightness.Light => new BoxDecoration(Color: new Color(0x95007BFF)),
                    };
                }
                if (_states.Value.Contains(WidgetState.Hovered))
                {
                    return new BoxDecoration(Color: new Color(0x22BBBBBB));
                }
                return null;
            }
        }

        private TextStyle TextStyle
        {
            get
            {
                if (_states.Value.Contains(WidgetState.Pressed))
                {
                    return new TextStyle(Color: Color.FromARGB(255, 255, 255, 255));
                }
                return _brightness switch
                {
                    Brightness.Dark => new TextStyle(Color: new Color(0xFFFFFFFF)),
                    Brightness.Light => new TextStyle(Color: new Color(0xFF000000)),
                };
            }
        }
    }

    private sealed class Panel : StatelessWidget
    {
        public Decoration? Decoration { get; }

        public Clip ClipBehavior { get; }

        public BoxConstraints? Constraints { get; }

        public List<Widget> Children { get; }

        public Panel(
            List<Widget> children,
            Key? key = null,
            Clip clipBehavior = Clip.AntiAlias,
            BoxConstraints? constraints = null,
            Decoration? decoration = null) : base(key: key)
        {
            decoration ??= new BoxDecoration(Color: new Color(0xFFFFFFFF));
            ClipBehavior = clipBehavior;
            Constraints = constraints;
            Decoration = decoration;
            Children = children;
        }

        public override Widget Build(BuildContext context)
        {
            Widget body = new SingleChildScrollView(clipBehavior: Clip.None, child: new ListBody(children: Children));

            Widget child = new IntrinsicWidth(child: new Builder(builder: context => new Container(
                clipBehavior: ClipBehavior,
                decoration: Decoration,
                child: body)));

            if (Constraints != null)
            {
                child = new ConstrainedBox(constraints: Constraints.Value, child: child);
            }

            // The menu's items can grow beyond the size of the overlay, but will be
            // clipped by the overlay's bounds.
            return new UnconstrainedBox(
                clipBehavior: Clip.HardEdge,
                alignment: AlignmentDirectional.CenterStart,
                constrainedAxis: Axis.Vertical,
                child: child);
        }
    }

    private sealed class Menu : StatefulWidget
    {
        public Widget? MenuPanel { get; }

        public Widget? Child { get; }

        public bool UseRootOverlay { get; }

        public Action? OnOpen { get; }

        public Action? OnClose { get; }

        public FocusNode? FocusNode { get; }

        public RawMenuAnchorChildBuilder? Builder { get; }

        public RawMenuAnchorOverlayBuilder? OverlayBuilder { get; }

        public RawMenuAnchorOpenRequestedCallback OnOpenRequested { get; }

        public RawMenuAnchorCloseRequestedCallback OnCloseRequested { get; }

        public MenuController? Controller { get; }

        public bool ConsumeOutsideTaps { get; }

        public Menu(
            Key? key = null,
            Widget? menuPanel = null,
            MenuController? controller = null,
            Widget? child = null,
            RawMenuAnchorChildBuilder? builder = null,
            FocusNode? focusNode = null,
            Action? onOpen = null,
            Action? onClose = null,
            bool useRootOverlay = false,
            bool consumeOutsideTaps = false,
            RawMenuAnchorOverlayBuilder? overlayBuilder = null,
            RawMenuAnchorOpenRequestedCallback? onOpenRequested = null,
            RawMenuAnchorCloseRequestedCallback? onCloseRequested = null) : base(key: key)
        {
            onOpenRequested ??= DefaultOnOpenRequested;
            onCloseRequested ??= DefaultOnCloseRequested;
            MenuPanel = menuPanel;
            Controller = controller;
            Child = child;
            Builder = builder;
            FocusNode = focusNode;
            OnOpen = onOpen;
            OnClose = onClose;
            UseRootOverlay = useRootOverlay;
            ConsumeOutsideTaps = consumeOutsideTaps;
            OverlayBuilder = overlayBuilder;
            OnOpenRequested = onOpenRequested;
            OnCloseRequested = onCloseRequested;
        }

        private static void DefaultOnOpenRequested(Offset? position, Action showOverlay)
        {
            showOverlay();
        }

        private static void DefaultOnCloseRequested(Action hideOverlay)
        {
            hideOverlay();
        }

        public override State CreateState() => new MenuState();
    }

    private sealed class MenuState : State<Menu>
    {
        private MenuController? _controller;

        public override Widget Build(BuildContext context)
        {
            return new RawMenuAnchor(
                childFocusNode: Widget.FocusNode,
                controller: Widget.Controller ?? (_controller ??= new MenuController()),
                onOpen: Widget.OnOpen,
                onClose: Widget.OnClose,
                onOpenRequested: Widget.OnOpenRequested,
                onCloseRequested: Widget.OnCloseRequested,
                consumeOutsideTaps: Widget.ConsumeOutsideTaps,
                useRootOverlay: Widget.UseRootOverlay,
                builder: Widget.Builder,
                overlayBuilder: Widget.OverlayBuilder ?? ((_, info) => new Positioned(
                    top: info.AnchorRect.Bottom,
                    left: info.AnchorRect.Left,
                    child: Widget.MenuPanel!)),
                child: Widget.Child);
        }
    }

    private sealed class AnchorButton : StatelessWidget
    {
        public Tag Tag { get; }

        public Action<Tag>? OnPressed { get; }

        public bool Autofocus { get; }

        public BoxConstraints? Constraints { get; }

        public FocusNode? FocusNode { get; }

        public AnchorButton(
            Tag tag,
            Key? key = null,
            Action<Tag>? onPressed = null,
            BoxConstraints? constraints = null,
            bool autofocus = false,
            FocusNode? focusNode = null) : base(key: key)
        {
            Tag = tag;
            OnPressed = onPressed;
            Constraints = constraints;
            Autofocus = autofocus;
            FocusNode = focusNode;
        }

        public override Widget Build(BuildContext context)
        {
            MenuController? controller = MenuController.MaybeOf(context);
            return Button.FromTag(
                Tag,
                onPressed: () =>
                {
                    OnPressed?.Invoke(Tag);
                    if (controller != null)
                    {
                        if (controller.IsOpen)
                        {
                            controller.Close();
                        }
                        else
                        {
                            controller.Open();
                        }
                    }
                },
                focusNode: FocusNode,
                constraints: Constraints,
                autofocus: Autofocus);
        }
    }

    private sealed class App : StatefulWidget
    {
        public Widget Child { get; }

        public TextDirection? TextDirection { get; }

        public AlignmentGeometry Alignment { get; }

        public App(
            Widget child,
            Key? key = null,
            TextDirection? textDirection = null,
            AlignmentGeometry? alignment = null) : base(key: key)
        {
            AlignmentGeometry effectiveAlignment = alignment ?? AlignmentGeometry.Center;
            Child = child;
            TextDirection = textDirection;
            Alignment = effectiveAlignment;
        }

        public override State CreateState() => new AppState();
    }

    private sealed class AppState : State<App>
    {
        private TextDirection? _directionality;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _directionality = Directionality.MaybeOf(Context);
        }

        public override Widget Build(BuildContext context)
        {
            return new ColoredBox(
                color: new Color(0xff000000),
                child: new WidgetsApp(
                    color: new Color(0xff000000),
                    onGenerateRoute: settings => new PageRouteBuilder(settings: settings, pageBuilder: BuildPage)));
        }

        private Widget BuildPage(
            BuildContext context,
            Animation<double> animation,
            Animation<double> secondaryAnimation)
        {
            return new Directionality(
                textDirection: Widget.TextDirection ?? _directionality ?? TextDirection.Ltr,
                child: new Align(alignment: Widget.Alignment, child: Widget.Child));
        }
    }
}
