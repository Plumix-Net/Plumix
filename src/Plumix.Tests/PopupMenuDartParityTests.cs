using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.PageTransitionTestHelpers;
using static Plumix.Tests.SemanticsMatchers;
using RelativeRect = Plumix.Rendering.RelativeRect;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/popup_menu_test.dart (material_ui 1.11.1). Repeated scenarios are condensed
// into theories; MaterialPopupMenuTests covers the rest.

[Collection(SchedulerTestCollection.Name)]
public sealed class PopupMenuDartParityTests
{
    private static readonly Offset OutsideTheMenu = new(20, 20);

    private static PopupMenuItem<int> Item(int value, string text, bool enabled = true) =>
        new(value: value, enabled: enabled, child: new Text(text));

    private static PopupMenuItem<string> Item(string value, string text) => new(value: value, child: new Text(text));

    private static Widget MaterialHome(Widget child, ThemeData? theme = null) => new MaterialApp(
        theme: theme,
        home: new Material.Material(child: new Column(children: [child])));

    private static Widget ScaffoldBody(Widget body, bool useMaterial3 = true) => new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3),
        home: new Scaffold(body: body));

    // Dart's TestApp: the button fills a page of its own navigator, without a MaterialApp.
    private static Widget TestApp(TextDirection textDirection, Widget child) => new Localizations(
        locale: new Locale("en", "US"),
        delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
        child: new MediaQuery(
            data: new MediaQueryData(Size: new Size(800, 600)),
            child: new Directionality(
                textDirection,
                new Navigator(onGenerateRoute: settings => new MaterialPageRoute(
                    settings: settings,
                    builder: _ => new Material.Material(child: child))))));

    private static Finder Menu<T>() => Find.ByType<PopupMenu<T>>();

    private static TextStyle LabelStyle(FrameworkDartTester tester, string label) =>
        ((TextSpan)tester.FirstWidget<RichText>(
            Find.Descendant(of: Find.Text(label), matching: Find.ByType<RichText>())).Text).Style!;

    // Flutter: 'Navigator.push works within a PopupMenuButton'
    [Fact]
    public void NavigatorPushWorksWithinAPopupMenuButton()
    {
        using var tester = new FrameworkDartTester();
        var targetKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            routes: new Dictionary<string, WidgetBuilder> { ["/next"] = _ => new Text("Next") },
            home: new Material.Material(child: new Center(child: new Builder(
                key: targetKey,
                builder: context => new PopupMenuButton<int>(
                    onSelected: _ => Navigator.PushNamed(context, "/next"),
                    itemBuilder: _ => [Item(1, "One")]))))));

        tester.Tap(Find.ByKey(targetKey));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("One"));
        Finds.Nothing(Find.Text("Next"));

        tester.Tap(Find.Text("One"));
        tester.Pump();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("One"));
        Finds.OneWidget(Find.Text("Next"));
    }

    // Flutter: 'PopupMenuButton calls onOpened callback when the menu is opened' and '... calls onCanceled ...'
    [Fact]
    public void CallsOnOpenedAndOnCanceled()
    {
        using var tester = new FrameworkDartTester();
        int opens = 0;
        int cancels = 0;
        var emptyKey = new UniqueKey();
        var key = new UniqueKey();
        BuildContext popupContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children:
        [
            new PopupMenuButton<int>(key: emptyKey, itemBuilder: _ => [], onOpened: () => opens++),
            new PopupMenuButton<int>(
                key: key,
                onOpened: () => opens++,
                onCanceled: () => cancels++,
                itemBuilder: context =>
                {
                    popupContext = context;
                    return [Item(1, "Tap me, too!")];
                }),
        ]))));

        tester.Tap(Find.ByKey(emptyKey));
        tester.Pump();
        Assert.Equal(0, opens);

        tester.Tap(Find.ByKey(key));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, opens);
        tester.TapAt(Offset.Zero);
        tester.Pump();
        Assert.Equal(1, cancels);

        tester.Tap(Find.ByKey(key));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Navigator.Of(popupContext).Pop();
        tester.Pump();
        Assert.Equal(2, cancels);
    }

    // Flutter: 'Disabled PopupMenuButton will not call itemBuilder, onOpened, onSelected or onCanceled',
    // 'disabled PopupMenuButton is not focusable' and 'Disabled PopupMenuButton is focusable with directional ...'
    [Theory]
    [InlineData(NavigationMode.Traditional)]
    [InlineData(NavigationMode.Directional)]
    public void DisabledButtonDoesNothingAndIsFocusableOnlyWithDirectionalNavigation(NavigationMode navigationMode)
    {
        using var tester = new FrameworkDartTester();
        var childKey = new LabeledGlobalKey<State>(null);
        var calls = new List<string>();
        tester.PumpWidget(new MaterialApp(home: new Builder(context => new MediaQuery(
            data: MediaQuery.Of(context) with { NavigationMode = navigationMode },
            child: new Material.Material(child: new Column(children:
            [
                new PopupMenuButton<int>(
                    enabled: false,
                    child: new Text("Tap Me", key: childKey),
                    itemBuilder: _ =>
                    {
                        calls.Add("itemBuilder");
                        return [Item(1, "Tap me please!")];
                    },
                    onOpened: () => calls.Add("opened"),
                    onSelected: _ => calls.Add("selected"),
                    onCanceled: () => calls.Add("canceled")),
            ]))))));

        Focus.Of(childKey.CurrentContext!).RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(
            navigationMode == NavigationMode.Directional,
            Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);

        tester.Tap(Find.ByKey(childKey));
        tester.PumpAndSettle();
        tester.TapAt(Offset.Zero);
        tester.PumpAndSettle();
        Assert.Empty(calls);
    }

    // Flutter: 'PopupMenuItem onTap callback is called when defined', 'PopupMenuItem can have both onTap and value'
    // and 'CheckedPopupMenuItem.onTap callback is called when defined'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ItemsCanHaveBothOnTapAndValue(bool checkedItems)
    {
        using var tester = new FrameworkDartTester();
        int first = 0;
        int second = 0;
        string? selected = null;
        PopupMenuItem<string> Entry(string value, string text, Action? onTap) => checkedItems
            ? new CheckedPopupMenuItem<string>(value: value, onTap: onTap, child: new Text(text))
            : new PopupMenuItem<string>(value: value, onTap: onTap, child: new Text(text));
        tester.PumpWidget(TestApp(TextDirection.Ltr, new RepaintBoundary(child: new PopupMenuButton<string>(
            child: new Text("Actions"),
            onSelected: value => selected = value,
            itemBuilder: _ =>
            [
                Entry("first", "First option", () => first++),
                Entry("second", "Second option", () => second++),
                Entry("third", "Option without onTap", null),
            ]))));

        void Select(string text)
        {
            tester.Tap(Find.Text("Actions"));
            tester.PumpAndSettle();
            tester.Tap(Find.Text(text));
            tester.PumpAndSettle();
        }

        Select("First option");
        Assert.Equal((1, 0, "first"), (first, second, selected));
        Select("First option");
        Assert.Equal((2, 0, "first"), (first, second, selected));
        Select("Second option");
        Assert.Equal((2, 1, "second"), (first, second, selected));
        Select("Option without onTap");
        Assert.Equal((2, 1, "third"), (first, second, selected));
    }

    // Flutter: 'PopupMenuItem is only focusable when enabled'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ItemIsOnlyFocusableWhenEnabled(bool enabled)
    {
        using var tester = new FrameworkDartTester();
        var buttonKey = new UniqueKey();
        var childKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(MaterialHome(new PopupMenuButton<int>(
            key: buttonKey,
            itemBuilder: _ =>
            [
                new PopupMenuItem<int>(value: 1, enabled: enabled, child: new Text("Tap me please!", key: childKey)),
            ])));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Focus.Of(childKey.CurrentContext!).RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(enabled, Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    // Flutter: 'PopupMenuButton is horizontal on iOS'
    [Theory]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void IconIsHorizontalOnApplePlatforms(TargetPlatform platform, bool horizontal)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(appBar: new AppBar(actions:
        [
            new PopupMenuButton<int>(itemBuilder: _ => [Item(1, "One")]),
        ]))));
        Finds.OneWidget(Find.ByIcon(horizontal ? Icons.MoreHoriz : Icons.MoreVert));
        Finds.Nothing(Find.ByIcon(horizontal ? Icons.MoreVert : Icons.MoreHoriz));
    }

    // Flutter: 'PopupMenuButton fails when given both child and icon' and 'showMenu' asserts
    [DebugOnlyFact]
    public void AssertsItsContracts()
    {
        Assert.Throws<AssertionError>(() => new PopupMenuButton<int>(
            icon: new Icon(Icons.ViewCarousel),
            itemBuilder: _ => [Item(1, "1")],
            child: new Text("heyo")));

        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Text("home")));
        BuildContext context = tester.Element(Find.Text("home"));
        Assert.Throws<AssertionError>(() => { _ = PopupMenus.ShowMenu<int>(context, [], RelativeRect.Fill); });
        Assert.Throws<AssertionError>(() => { _ = PopupMenus.ShowMenu<int>(context, [Item(1, "1")]); });
        Assert.Throws<AssertionError>(() =>
        {
            _ = PopupMenus.ShowMenu<int>(context, [Item(1, "1")], RelativeRect.Fill, (_, _) => RelativeRect.Fill);
        });
    }

    // Flutter: 'PopupMenuButton creates IconButton when given an icon', 'Allow Widget for PopupMenuButton.icon'
    [Fact]
    public void CreatesAnIconButtonWithTheMoreButtonKeyForAnIcon()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new PopupMenuButton<int>(
            icon: new Text("PopupMenuButton icon"),
            itemBuilder: _ => [Item(1, "1")])));
        Finds.OneWidget(Find.ByType<IconButton>());
        Finds.OneWidget(Find.Text("PopupMenuButton icon"));
        Assert.Equal(
            StandardComponentType.MoreButton.Key(),
            tester.Widget<IconButton>(Find.ByType<IconButton>()).Key);
    }

    // Flutter: 'PopupMenu positioning'
    [Theory]
    [InlineData(TextDirection.Ltr, 1, -1, true, 792, 8)]
    [InlineData(TextDirection.Rtl, 1, -1, true, 792, 8)]
    [InlineData(TextDirection.Ltr, -1, -1, false, 8, 8)]
    [InlineData(TextDirection.Rtl, -1, -1, false, 8, 8)]
    [InlineData(TextDirection.Ltr, 0, -1, false, 350, 8)]
    [InlineData(TextDirection.Rtl, 0, -1, true, 450, 8)]
    [InlineData(TextDirection.Ltr, 1, 0, true, 792, 250)]
    [InlineData(TextDirection.Rtl, -1, 0, false, 8, 250)]
    [InlineData(TextDirection.Ltr, 0, 0, false, 350, 250)]
    [InlineData(TextDirection.Rtl, 0, 0, true, 450, 250)]
    [InlineData(TextDirection.Ltr, 1, 1, true, 792, 500)]
    [InlineData(TextDirection.Rtl, 1, 1, true, 792, 500)]
    [InlineData(TextDirection.Ltr, -1, 1, false, 8, 500)]
    [InlineData(TextDirection.Ltr, 0, 1, false, 350, 500)]
    [InlineData(TextDirection.Rtl, 0, 1, true, 450, 500)]
    public void Positioning(
        TextDirection textDirection,
        double x,
        double y,
        bool growsLeft,
        double startLeft,
        double startTop)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TestApp(textDirection, new Align(
            alignment: new Alignment(x, y),
            child: new PopupMenuButton<int>(
                itemBuilder: _ => [Item(1, "AAA"), Item(2, "BBB"), Item(3, "CCC")],
                child: new SizedBox(height: 100, width: 100, child: new Text("XXX"))))));
        tester.Tap(Find.Text("XXX"));
        tester.Pump();
        Rect rect = tester.GetRect(Menu<int>());
        Assert.Equal(Rect.FromLTWH(startLeft, startTop, 0, 0), rect);

        bool movedUp = false;
        for (int i = 0; i < 25; i++)
        {
            tester.Pump(Ms(20));
            Rect next = tester.GetRect(Menu<int>());
            // The edge the menu grows from stays put; the other one only moves away until it is done.
            Assert.Equal(growsLeft ? rect.Right : rect.Left, growsLeft ? next.Right : next.Left);
            Assert.True(growsLeft ? next.Left <= rect.Left : next.Right >= rect.Right);
            Assert.True(next.Bottom >= rect.Bottom);
            Assert.True(next.Top <= rect.Top);
            movedUp |= next.Top < rect.Top;
            rect = next;
        }

        // Only the menus at the bottom edge grow down first and then up.
        Assert.Equal(y > 0, movedUp);
        Assert.Equal((3 * 48) + 16, rect.Height);
        Assert.Equal(112, rect.Width);
    }

    // Flutter: 'PopupMenu positioning inside nested Overlay' and '... inside nested Navigator (when useRootNavigator)'
    [Theory]
    [InlineData("overlay", false)]
    [InlineData("navigator", false)]
    [InlineData("navigator", true)]
    public void PositioningInsideANestedOverlay(string nested, bool useRootNavigator)
    {
        using var tester = new FrameworkDartTester();
        var buttonKey = new UniqueKey();
        Widget Button() => new Center(child: new PopupMenuButton<int>(
            key: buttonKey,
            useRootNavigator: useRootNavigator,
            itemBuilder: _ => [Item(1, "Item 1"), Item(2, "Item 2")],
            child: new Text("Show Menu")));
        Widget host = nested == "overlay"
            ? new Overlay(initialEntries: [new OverlayEntry(_ => Button())])
            : new Navigator(onGenerateRoute: _ => new MaterialPageRoute(
                builder: _ => new Padding(EdgeInsets.All(8), child: Button())));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(title: new Text("Example")),
            body: new Padding(EdgeInsets.All(8), child: host))));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Assert.Equal(
            tester.GetTopLeft(Find.ByKey(buttonKey)),
            tester.GetTopLeft(Find.BySemanticsLabel("Popup menu")));
    }

    // Flutter: 'PopupMenu positioning around display features'
    [Fact]
    public void PositioningAroundDisplayFeatures()
    {
        using var tester = new FrameworkDartTester();
        var buttonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(
                Size: new Size(800, 600),
                DisplayFeatures: [new DisplayFeature(Rect.FromLTRB(390, 0, 410, 600), DisplayFeatureType.Cutout)]),
            child: new Scaffold(body: new Navigator(onGenerateRoute: _ => new MaterialPageRoute(
                builder: _ => new Padding(EdgeInsets.Only(right: 390), child: new Align(
                    alignment: Alignment.TopRight,
                    child: new PopupMenuButton<int>(
                        key: buttonKey,
                        itemBuilder: _ => [Item(1, "Item 1"), Item(2, "Item 2")],
                        child: new Text("Show Menu"))))))))));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        // Since the display feature splits the display into 2 sub-screens, the popup menu is on the first one.
        Rect menu = tester.GetRect(Find.BySemanticsLabel("Popup menu"));
        Assert.Equal(new Offset(390 - 8, 8), new Offset(menu.Right, menu.Top));
    }

    // Flutter: 'PopupMenu removes MediaQuery padding'
    [Fact]
    public void RemovesMediaQueryPadding()
    {
        using var tester = new FrameworkDartTester();
        BuildContext popupContext = null!;
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(50)),
            child: new Material.Material(child: new PopupMenuButton<int>(
                itemBuilder: _ =>
                [
                    new PopupMenuItem<int>(value: 1, child: new Builder(context =>
                    {
                        popupContext = context;
                        return new Text("AAA");
                    })),
                ],
                child: new SizedBox(height: 100, width: 100, child: new Text("XXX")))))));
        tester.Tap(Find.Text("XXX"));
        tester.Pump();
        Assert.Equal(EdgeInsets.Zero, MediaQuery.Of(popupContext).Padding);
    }

    // Flutter: 'Popup Menu Offset Test' and 'Can change menu position and offset'
    [Theory]
    [InlineData(null, 0, 0, 8, 8)]
    [InlineData(null, 50, 50, 50, 50)]
    [InlineData(null, 0, 50, 8, 50)]
    [InlineData(PopupMenuPosition.Over, 0, 0, 8, 8)]
    [InlineData(PopupMenuPosition.Under, 0, 0, 8, 40)]
    [InlineData(PopupMenuPosition.Under, 0, 50, 8, 90)]
    public void PositionAndOffset(PopupMenuPosition? position, double dx, double dy, double left, double top)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Material.Material(child: new PopupMenuButton<int>(
            position: position,
            offset: new Offset(dx, dy),
            itemBuilder: _ => [Item(1, "AAA")]))));
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Assert.Equal(new Offset(left, top), tester.GetTopLeft(Menu<int>()));
    }

    // Flutter: 'Popup menu is positioned under the child'
    [Fact]
    public void IsPositionedUnderTheChild()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new UniqueKey();
        tester.PumpWidget(MaterialHome(new PopupMenuButton<int>(
            position: PopupMenuPosition.Under,
            itemBuilder: _ => [new PopupMenuItem<int>(child: new Text("Example"))],
            child: new SizedBox(key: childKey, height: 50, width: 50))));
        tester.Tap(Find.ByKey(childKey));
        tester.PumpAndSettle();
        Rect child = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(
            new Offset(child.Left, child.Bottom),
            tester.GetTopLeft(Find.BySemanticsLabel("Popup menu")));
    }

    // Flutter: 'Opened PopupMenu has correct semantics', 'Disabled PopupMenuItem has correct semantics' and
    // 'PopupMenuItem merges the semantics of its descendants'
    [Fact]
    public void OpenedMenuHasCorrectSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(MaterialHome(new PopupMenuButton<int>(
            itemBuilder: _ =>
            [
                Item(1, "1"),
                Item(2, "2", enabled: false),
                new PopupMenuItem<int>(value: 3, child: new Row(children:
                [
                    new Semantics(child: new Text("test1")),
                    new Semantics(child: new Text("test2")),
                ])),
            ],
            child: new SizedBox(height: 100, width: 100, child: new Text("XXX")))));
        tester.Tap(Find.Text("XXX"));
        tester.PumpAndSettle();

        SemanticsNode menu = tester.GetSemantics(Find.BySemanticsLabel("Popup menu"));
        Assert.Equal(SemanticsRole.Menu, menu.Role);
        ExpectSemantics(menu, MatchesSemantics(scopesRoute: true, namesRoute: true, label: "Popup menu"));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("1")),
            MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                label: "1"));
        Assert.Equal(SemanticsRole.MenuItem, tester.GetSemantics(Find.Text("1")).Role);
        ExpectSemantics(
            tester.GetSemantics(Find.Text("2")),
            MatchesSemantics(isButton: true, hasEnabledState: true, label: "2"));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("test1")),
            MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                label: "test1\ntest2"));
        ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("Dismiss menu")),
            ContainsSemantics(hasTapAction: true, hasDismissAction: true, label: "Dismiss menu"));
    }

    // Flutter: 'CheckedPopupMenuItem has correct semantics'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CheckedItemHasCorrectSemantics(bool isChecked)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(MaterialHome(new PopupMenuButton<int>(
            itemBuilder: _ => [new CheckedPopupMenuItem<int>(value: 1, @checked: isChecked, child: new Text("Item"))],
            child: new Text("XXX"))));
        tester.Tap(Find.Text("XXX"));
        tester.PumpAndSettle();
        SemanticsNode node = tester.GetSemantics(Find.Text("Item"));
        Assert.Equal(SemanticsRole.MenuItemCheckbox, node.Role);
        ExpectSemantics(node, ContainsSemantics(isButton: true, hasCheckedState: true, isChecked: isChecked));
    }

    // Flutter: 'PopupMenuButton Semantics expanded state updates when menu opens and closes', 'PopupMenuButton with a
    // child has button semantics', 'Disabled PopupMenuButton with a child ...' and '... with a padded tap target ...'
    [Theory]
    [InlineData(true, MaterialTapTargetSize.ShrinkWrap)]
    [InlineData(true, MaterialTapTargetSize.Padded)]
    [InlineData(false, MaterialTapTargetSize.ShrinkWrap)]
    public void ButtonWithAChildHasButtonSemantics(bool enabled, MaterialTapTargetSize tapTargetSize)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PopupMenuButton<int>(
            enabled: enabled,
            style: new ButtonStyle(TapTargetSize: tapTargetSize),
            itemBuilder: _ => [Item(1, "Item 1"), Item(2, "Item 2")],
            child: new Text("XXX")))));

        void ExpectCollapsed() => ExpectSemantics(
            tester.GetSemantics(Find.ByType<PopupMenuButton<int>>()),
            MatchesSemantics(
                isButton: true,
                hasEnabledState: true,
                isEnabled: enabled,
                hasExpandedState: true,
                label: "XXX",
                tooltip: "Show menu",
                hasTapAction: enabled,
                hasFocusAction: enabled,
                isFocusable: enabled));

        ExpectCollapsed();
        if (!enabled)
        {
            return;
        }

        tester.Tap(Find.Text("XXX"));
        tester.PumpAndSettle();
        Assert.True(tester.Widget<Semantics>(Find.Descendant(
            of: Find.ByType<PopupMenuButton<int>>(),
            matching: Find.ByWidgetPredicate(widget => widget is Semantics { Properties.Expanded: not null })))
            .Properties.Expanded);
        tester.Tap(Find.Text("Item 1").Last);
        tester.PumpAndSettle();
        ExpectCollapsed();
    }

    // Flutter: 'PopupMenuButton PopupMenuDivider'
    [Fact]
    public void MenuWithADividerSelects()
    {
        using var tester = new FrameworkDartTester();
        string? selected = null;
        tester.PumpWidget(ScaffoldBody(new Center(child: new PopupMenuButton<string>(
            onSelected: value => selected = value,
            initialValue: "1",
            child: new Text("Menu Button"),
            itemBuilder: _ => [Item("1", "1"), new PopupMenuDivider(), Item("2", "2")]))));
        foreach (string value in new[] { "1", "2" })
        {
            tester.Tap(Find.Text("Menu Button"));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.ByType<PopupMenuDivider>());
            // Only the initial value is highlighted.
            Finds.OneWidget(Find.Descendant(
                of: Menu<string>(),
                matching: Find.ByWidgetPredicate(widget => widget is ColoredBox { Child: PopupMenuEntry })));
            tester.Tap(Find.Text(value));
            tester.PumpAndSettle();
            Assert.Equal(value, selected);
        }
    }

    // Flutter: 'PopupMenuItem child height is a minimum, child is vertically centered', 'PopupMenuItem custom padding'
    // and the two CheckedPopupMenuItem counterparts
    [Theory]
    [InlineData(false, 48.0, null, null, 48.0)]
    [InlineData(false, 50.0, 40.0, null, 50.0)]
    [InlineData(false, 75.0, null, null, 75.0)]
    [InlineData(false, 48.0, 100.0, null, 100.0)]
    [InlineData(false, 48.0, null, 0.0, 48.0)]
    [InlineData(false, 0.0, null, 0.0, 16.0)]
    [InlineData(false, 48.0, null, 20.0, 56.0)]
    [InlineData(false, 100.0, null, 20.0, 100.0)]
    [InlineData(true, 48.0, null, null, 56.0)]
    [InlineData(true, 60.0, 40.0, null, 60.0)]
    [InlineData(true, 75.0, null, null, 75.0)]
    [InlineData(true, 0.0, null, 0.0, 56.0)]
    [InlineData(true, 48.0, null, 20.0, 96.0)]
    [InlineData(true, 100.0, null, 20.0, 100.0)]
    public void ItemHeightIsAMinimumAndTheChildIsCentered(
        bool isChecked,
        double height,
        double? childHeight,
        double? padding,
        double expected)
    {
        using var tester = new FrameworkDartTester();
        EdgeInsets? insets = padding is { } value ? EdgeInsets.All(value) : null;
        Widget child = new SizedBox(height: childHeight, child: new Text("Item"));
        tester.PumpWidget(ScaffoldBody(
            new Center(child: new PopupMenuButton<string>(
                child: new Text("button"),
                itemBuilder: _ =>
                [
                    isChecked
                        ? new CheckedPopupMenuItem<string>(
                            @checked: true,
                            height: height,
                            padding: insets,
                            child: child)
                        : new PopupMenuItem<string>(height: height, padding: insets, child: child),
                ])),
            useMaterial3: false));
        tester.Tap(Find.Text("button"));
        tester.PumpAndSettle();
        Rect item = tester.GetRect(Find.ByWidgetPredicate(widget => widget is PopupMenuEntry));
        Assert.Equal(expected, item.Height);
        if (childHeight is null)
        {
            Assert.Equal(item.Center.Dy, tester.GetRect(Find.Text("Item")).Center.Dy);
        }

        Padding inner = Assert.IsType<Padding>(tester.Widget<ConstrainedBox>(Find.Ancestor(
            of: Find.Text("Item"),
            matching: Find.ByWidgetPredicate(widget => widget is ConstrainedBox { Child: Padding }))).Child);
        Assert.Equal(insets ?? EdgeInsets.Symmetric(horizontal: 16), inner.Insets);
    }

    // Flutter: 'Material3/Material2 - PopupMenuItem default padding' and 'PopupMenu default padding'
    [Theory]
    [InlineData(true, 12.0)]
    [InlineData(false, 16.0)]
    public void DefaultPadding(bool useMaterial3, double horizontal)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(
            new Center(child: new PopupMenuButton<string>(
                child: new Text("button"),
                itemBuilder: _ => [new PopupMenuItem<string>(enabled: false, child: new Text("Item 0"))])),
            useMaterial3));
        tester.Tap(Find.Text("button"));
        tester.PumpAndSettle();
        Assert.Equal(
            EdgeInsets.Symmetric(horizontal: horizontal),
            tester.Widget<Padding>(Find.WidgetWithText<Padding>("Item 0").First).Insets);
        Assert.Equal(
            EdgeInsets.Symmetric(vertical: 8),
            tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>()).Padding);
    }

    // Flutter: 'Update PopupMenuItem layout while the menu is visible'
    [Fact]
    public void UpdatesItemLayoutWhileTheMenuIsVisible()
    {
        using var tester = new FrameworkDartTester();
        Widget Frame(TextDirection textDirection = TextDirection.Ltr, double fontSize = 24) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            builder: (context, child) => new Directionality(
                textDirection,
                new PopupMenuTheme(
                    data: PopupMenuTheme.Of(context).CopyWith(
                        textStyle: Theme.Of(context).TextTheme.TitleMedium!.CopyWith(fontSize: fontSize)),
                    child: child!)),
            home: new Scaffold(body: new PopupMenuButton<string>(
                child: new Text("button"),
                itemBuilder: _ => [Item("0", "Item 0"), Item("1", "Item 1")])));

        void ExpectItems(double height, double left)
        {
            for (int i = 0; i < 2; i++)
            {
                Assert.Equal(height, tester.GetSize(Find.WidgetWithText<PopupMenuItem<string>>($"Item {i}")).Height);
                Assert.Equal(left, tester.GetTopLeft(Find.Text($"Item {i}")).Dx);
            }
        }

        tester.PumpWidget(Frame());
        tester.Tap(Find.Text("button"));
        tester.PumpAndSettle();
        ExpectItems(48, 24);

        // While the menu is up, change its font size to 64 (default is 16).
        tester.PumpWidget(Frame(fontSize: 64));
        tester.PumpAndSettle();
        ExpectItems(128, 24);

        // While the menu is up, change the textDirection to rtl. Now menu items will be aligned right.
        tester.PumpWidget(Frame(TextDirection.Rtl));
        tester.PumpAndSettle();
        ExpectItems(48, 72);
    }

    // Flutter: 'PopupMenuButton default tooltip' and 'PopupMenuButton custom tooltip'
    [Theory]
    [InlineData(null, "Show menu")]
    [InlineData("Test tooltip", "Test tooltip")]
    public void TooltipDefaultsToShowMenu(string? tooltip, string expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Column(children:
        [
            new PopupMenuButton<int>(tooltip: tooltip, itemBuilder: _ => [Item(1, "1")], child: new Text("child")),
            new PopupMenuButton<int>(tooltip: tooltip, itemBuilder: _ => [Item(1, "1")]),
            new PopupMenuButton<int>(
                tooltip: tooltip,
                icon: new Icon(Icons.ViewCarousel),
                itemBuilder: _ => [Item(1, "1")]),
        ])));
        Finds.NWidgets(Find.ByTooltip(expected), 3);
    }

    // Flutter: 'showMenu uses nested navigator by default' / '... root navigator if useRootNavigator is true' and
    // 'PopupMenuButton uses root navigator if useRootNavigator is true' / '... does not use ...'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UsesTheRootNavigatorOnlyWhenAsked(bool useRootNavigator)
    {
        using var tester = new FrameworkDartTester();
        var root = new RouteObserver();
        var nested = new RouteObserver();
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [root],
            home: new Navigator(
                observers: [nested],
                onGenerateRoute: _ => new MaterialPageRoute(builder: _ => new Material.Material(
                    child: new PopupMenuButton<string>(
                        useRootNavigator: useRootNavigator,
                        child: new Text("button"),
                        itemBuilder: _ => [Item("item1", "item 1")]))))));
        tester.Tap(Find.Text("button"));
        Assert.Equal(useRootNavigator ? 1 : 0, root.Menus);
        Assert.Equal(useRootNavigator ? 0 : 1, nested.Menus);
    }

    // Flutter: 'PopupMenuButton calling showButtonMenu manually'
    [Fact]
    public void ShowButtonMenuCanBeCalledManually()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<PopupMenuButtonState<int>>(null);
        tester.PumpWidget(MaterialHome(new PopupMenuButton<int>(key: key, itemBuilder: _ => [Item(1, "Tap me")])));
        Finds.Nothing(Find.Text("Tap me"));
        key.CurrentState!.ShowButtonMenu();
        tester.Pump();
        Finds.OneWidget(Find.Text("Tap me"));
    }

    // Flutter: 'PopupMenuItem changes mouse cursor when hovered' and 'CheckedPopupMenuItem changes mouse cursor ...'
    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void ItemChangesMouseCursorWhenHovered(bool isChecked)
    {
        using var tester = new FrameworkDartTester();
        MouseCursor themed = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden : SystemMouseCursors.Grab);

        MouseCursor? Hover(MouseCursor? cursor, bool enabled)
        {
            tester.PumpWidget(new SizedBox());
            Widget child = new Container(width: 100, height: 100);
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Align(
                alignment: Alignment.TopLeft,
                child: new MouseRegion(
                    cursor: SystemMouseCursors.Alias,
                    // The menu role is added here to make sure the item's parent role is menu.
                    child: new Semantics(role: SemanticsRole.Menu, explicitChildNodes: true, child: isChecked
                        ? new CheckedPopupMenuItem<int>(mouseCursor: cursor, enabled: enabled, child: child)
                        : new PopupMenuItem<int>(mouseCursor: cursor, enabled: enabled, child: child)))))));
            TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
            gesture.AddPointer(new Offset(10, 10));
            tester.Pump();
            return RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        }

        Assert.Equal(SystemMouseCursors.Text, Hover(SystemMouseCursors.Text, enabled: true));
        Assert.Equal(SystemMouseCursors.Grab, Hover(themed, enabled: true));
        Assert.Equal(SystemMouseCursors.Forbidden, Hover(themed, enabled: false));
        // Test default cursor.
        Assert.Equal(SystemMouseCursors.Basic, Hover(null, enabled: true));
        Assert.Equal(SystemMouseCursors.Basic, Hover(null, enabled: false));
    }

    // Flutter: 'PopupMenu in AppBar does not overlap with the status bar'
    [Fact]
    public void MenuInAnAppBarDoesNotOverlapTheStatusBar()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            builder: (_, child) => new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(top: 24)),
                child: child!),
            home: new Scaffold(appBar: new AppBar(
                title: new Text("PopupMenu Test"),
                actions:
                [
                    new PopupMenuButton<int>(
                        initialValue: 3,
                        itemBuilder: _ => [Item(1, "Item 1"), Item(2, "Item 2"), Item(3, "Item 3")]),
                ]))));
        tester.Tap(Find.ByIcon(Icons.MoreVert));
        tester.PumpAndSettle();
        Assert.True(tester.GetTopLeft(Find.WidgetWithText<PopupMenuItem<int>>("Item 1")).Dy > 24);
    }

    // Flutter: 'Vertically long PopupMenu does not overlap ...', 'PopupMenu position test when have unsafe area' and
    // '... - left/right padding'
    [Fact]
    public void LongMenuStaysInsideTheSafeArea()
    {
        using var tester = new FrameworkDartTester();
        EdgeInsets padding = EdgeInsets.FromLTRB(300, 32, 310, 64);
        EdgeInsets? menuPadding = null;
        var buttonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            builder: (_, child) => new MediaQuery(data: new MediaQueryData(Padding: padding), child: child!),
            home: new Scaffold(
                appBar: new AppBar(
                    title: new Text("PopupMenu Test"),
                    actions:
                    [
                        new PopupMenuButton<int>(
                            child: new SizedBox(key: buttonKey, height: 20, width: 20),
                            itemBuilder: _ =>
                            [
                                new PopupMenuItem<int>(value: 1, child: new Builder(context =>
                                {
                                    menuPadding = MediaQuery.Of(context).Padding;
                                    return new Text(string.Concat(Enumerable.Repeat("-1-", 500)));
                                })),
                                Item(2, "-2-"),
                            ]),
                    ]),
                body: new SizedBox())));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Rect button = tester.GetRect(Find.ByKey(buttonKey));
        Assert.Equal(new Offset(490, 32), new Offset(button.Right, button.Top));
        Assert.Equal(
            Rect.FromLTRB(300 + 8, 32 + 8, 490 - 8, 600 - 64 - 8),
            tester.GetRect(Find.ByType<SingleChildScrollView>()));
        Assert.Equal(EdgeInsets.Zero, menuPadding);
    }

    // Flutter: "PopupMenu's overlay can be rebuilt even when the button is unmounted"
    [Fact]
    public void OverlayCanBeRebuiltWhenTheButtonIsUnmounted()
    {
        using var tester = new FrameworkDartTester();
        var buttonKey = new LabeledGlobalKey<State>(null);
        Widget App(Size viewSize, bool showButton) => new Center(child: new SizedBox(
            width: viewSize.Width,
            height: viewSize.Height,
            child: new MaterialApp(home: new Material.Material(child: showButton
                ? new PopupMenuButton<int>(
                    key: buttonKey,
                    popUpAnimationStyle: new AnimationStyle(ReverseDuration: Ms(400)),
                    itemBuilder: _ => [Item(1, "ACTION")])
                : new Container()))));
        tester.PumpWidget(App(new Size(500, 500), showButton: true));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("ACTION"));

        tester.PumpWidget(App(new Size(500, 500), showButton: false));
        Finds.OneWidget(Find.Text("ACTION"));
        Finds.Nothing(Find.ByKey(buttonKey));

        tester.PumpWidget(App(new Size(300, 300), showButton: false));
        Assert.Null(tester.TakeException());
    }

    // Flutter: 'PopupMenuButton enableFeedback works properly'
    [Theory]
    [InlineData(true, null, 1)]
    [InlineData(false, null, 0)]
    [InlineData(null, null, 1)]
    [InlineData(null, false, 0)]
    [InlineData(false, true, 0)]
    public void EnableFeedback(bool? widgetValue, bool? themeValue, int clicks)
    {
        using var tester = new FrameworkDartTester();
        using var feedback = new FeedbackTester();
        tester.PumpWidget(ScaffoldBody(new PopupMenuTheme(
            new PopupMenuThemeData(EnableFeedback: themeValue),
            new PopupMenuButton<int>(
                enableFeedback: widgetValue,
                child: new Text("Show Menu"),
                itemBuilder: _ => [Item(1, "One")]))));
        tester.Tap(Find.Text("Show Menu"));
        tester.PumpAndSettle();
        Assert.Equal(clicks, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);
    }

    // Flutter: 'Can customize PopupMenuButton icon' and "PopupMenuButton icon inherits IconTheme's size"
    [Theory]
    [InlineData(null, null, 24.0)]
    [InlineData(30.0, null, 30.0)]
    [InlineData(30.0, 50.0, 50.0)]
    public void IconSizeInheritsTheIconTheme(double? themeSize, double? iconSize, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(iconTheme: new IconThemeData(Size: themeSize)),
            home: new Scaffold(body: new Center(child: new PopupMenuButton<string>(
                iconSize: iconSize,
                iconColor: Colors.Yellow,
                itemBuilder: _ => [Item("value", "Item 0")])))));
        Assert.Equal(new Size(expected, expected), tester.GetSize(Find.ByIcon(Icons.Adaptive.More)));
        RichText icon = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByIcon(Icons.Adaptive.More),
            matching: Find.ByType<RichText>()));
        Assert.Equal(Colors.Yellow, ((TextSpan)icon.Text).Style!.Color);
    }

    // Flutter: 'does not crash in small overlay'
    [Fact]
    public void DoesNotCrashInASmallOverlay()
    {
        using var tester = new FrameworkDartTester();
        var navigator = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(ScaffoldBody(new Column(children:
        [
            new OutlinedButton(
                onPressed: () => _ = PopupMenus.ShowMenu<string>(
                    navigator.CurrentContext!,
                    [new PopupMenuItem<string>(child: new Text("foo"))],
                    RelativeRect.Fill),
                child: new Text("press")),
            new SizedBox(width: 10, height: 10, child: new Navigator(
                key: navigator,
                onGenerateRoute: _ => new MaterialPageRoute(builder: _ => new Container(color: Colors.Red)))),
        ])));
        tester.Tap(Find.Text("press"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("foo"));
    }

    // Flutter: 'The menu position test in the scrollable widget'
    [Fact]
    public void PositionFollowsAScrolledButton()
    {
        using var tester = new FrameworkDartTester();
        var buttonKey = new UniqueKey();
        tester.PumpWidget(ScaffoldBody(new SingleChildScrollView(child: new Column(children:
        [
            new SizedBox(height: 100),
            new PopupMenuButton<int>(
                child: new SizedBox(
                    key: buttonKey,
                    height: 10,
                    width: 10,
                    child: new ColoredBox(color: Colors.Pink)),
                itemBuilder: _ => [Item(1, "-1-"), Item(2, "-2-")]),
            new SizedBox(height: 600),
        ]))));
        // Open the popup menu.
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0, 100), tester.GetTopLeft(Find.ByKey(buttonKey)));
        Assert.Equal(new Offset(8, 100), tester.GetTopLeft(Find.ByType<SingleChildScrollView>().Last));
        // Close the popup menu.
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        // Scroll the scroll view and open the menu again.
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0, -50));
        tester.Pump();
        Assert.Equal(new Offset(0, 50), tester.GetTopLeft(Find.ByKey(buttonKey)));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();
        Assert.Equal(new Offset(8, 50), tester.GetTopLeft(Find.ByType<SingleChildScrollView>().Last));
    }

    // Flutter: 'PopupMenuButton custom splash radius' and "Popup menu child's InkWell borderRadius"
    [Fact]
    public void SplashRadiusAndBorderRadiusReachTheInkWell()
    {
        using var tester = new FrameworkDartTester();
        BorderRadius borderRadius = BorderRadius.Circular(20);
        tester.PumpWidget(ScaffoldBody(new PopupMenuButton<string>(
            itemBuilder: _ => [new PopupMenuDivider()],
            child: new Text("An item"))));
        InkWell inkWell = tester.Widget<InkWell>(Find.ByType<InkWell>());
        Assert.Null(inkWell.Radius);
        Assert.Null(inkWell.BorderRadius);

        tester.PumpWidget(ScaffoldBody(new PopupMenuButton<string>(
            splashRadius: 50,
            borderRadius: borderRadius,
            itemBuilder: _ => [new PopupMenuDivider()],
            child: new Text("An item"))));
        inkWell = tester.Widget<InkWell>(Find.ByType<InkWell>());
        Assert.Equal(50, inkWell.Radius);
        Assert.Equal(borderRadius, inkWell.BorderRadius);
    }

    // Flutter: 'Can override menu size constraints'
    [Fact]
    public void ConstraintsOverrideTheMenuSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Center(child: new PopupMenuButton<string>(
            constraints: new BoxConstraints(MinWidth: 500),
            itemBuilder: _ => [Item("value", "Item 0")]))));
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();
        Assert.Equal(new Size(500, 48), tester.GetSize(Find.WidgetWithText<PopupMenuItem<string>>("Item 0")));
    }

    // Flutter: 'Uses closed loop focus traversal'
    [Fact]
    public void UsesClosedLoopFocusTraversal()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Center(child: new PopupMenuButton<string>(
            itemBuilder: _ => [Item("a", "A"), Item("b", "B")]))));
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();
        FocusNode Node(string text) => Focus.Of(tester.Element(Find.Text(text)));
        void Move(Intent intent, string expected)
        {
            Assert.Equal(true, Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, intent));
            tester.Pump();
            Assert.Equal(expected == "A", Node("A").HasFocus);
            Assert.Equal(expected == "B", Node("B").HasFocus);
        }

        Node("A").RequestFocus();
        tester.Pump();
        Assert.True(Node("A").HasFocus);
        Move(new NextFocusIntent(), "B");
        Move(new NextFocusIntent(), "A");
        Move(new PreviousFocusIntent(), "B");
        Move(new PreviousFocusIntent(), "A");
    }

    // Flutter: 'Popup menu scrollbar inherits ScrollbarTheme'
    [Theory]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    public void ScrollbarInheritsTheScrollbarTheme(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        var data = new ScrollbarThemeData(
            thumbColor: WidgetStateProperty<Color?>.All(Colors.Blue),
            thumbVisibility: WidgetStateProperty<bool?>.All(true));
        tester.PumpWidget(MaterialHome(new ScrollbarTheme(data: data, child: new PopupMenuButton<string>(
            itemBuilder: _ => [new PopupMenuItem<string>(height: 1000, child: new Text("Example"))]))));
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<Scrollbar>()),
            PaintPattern.Paints.RRect(color: Colors.Blue));
    }

    // Flutter: 'Popup menu with RouteSettings' (both)
    [Fact]
    public void RouteSettingsReachTheRoute()
    {
        using var tester = new FrameworkDartTester();
        var observer = new RouteObserver();
        var settings = new RouteSettings(Name: "/popup");
        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new PopupMenuButton<int>(
                routeSettings: settings,
                itemBuilder: _ => [Item(1, "Item 1")],
                child: new Text("Show Menu")))));
        tester.Tap(Find.Text("Show Menu"));
        tester.PumpAndSettle();
        Assert.Equal(settings, observer.Current!.Settings);
        tester.Tap(Find.Text("Item 1"));
        tester.PumpAndSettle();
        Assert.Equal("/", observer.Current!.Settings.Name);
    }

    // Flutter: 'Material3 - CheckedPopupMenuItem.labelTextStyle uses correct text style' and
    // 'CheckedPopupMenuItem.labelTextStyle resolve material states'
    [Fact]
    public void CheckedItemLabelTextStyle()
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData();
        WidgetStateProperty<TextStyle?> custom = WidgetStateProperty<TextStyle?>.ResolveWith(states =>
            states.Contains(WidgetState.Selected)
                ? new TextStyle(Color: Colors.Red, FontSize: 24)
                : new TextStyle(Color: Colors.Orange, FontSize: 20));
        tester.PumpWidget(MaterialHome(
            new PopupMenuButton<int>(itemBuilder: _ =>
            [
                new CheckedPopupMenuItem<int>(child: new Text("Default")),
                new CheckedPopupMenuItem<int>(labelTextStyle: custom, child: new Text("Unchecked")),
                new CheckedPopupMenuItem<int>(@checked: true, labelTextStyle: custom, child: new Text("Checked")),
            ]),
            theme));
        tester.Tap(Find.ByType<PopupMenuButton<int>>());
        tester.PumpAndSettle();
        Assert.Equal(14, LabelStyle(tester, "Default").FontSize);
        Assert.Equal(theme.ColorScheme.OnSurface, LabelStyle(tester, "Default").Color);
        Assert.Equal(20, LabelStyle(tester, "Unchecked").FontSize);
        Assert.Equal(Colors.Orange, LabelStyle(tester, "Unchecked").Color);
        Assert.Equal(24, LabelStyle(tester, "Checked").FontSize);
        Assert.Equal(Colors.Red, LabelStyle(tester, "Checked").Color);
    }

    // Flutter: '(Checked)PopupMenuItem overrides redundant ListTile.contentPadding' and
    // 'Material3/Material2 - PopupMenuItem overrides ListTile.titleTextStyle'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ItemsOverrideTheListTileTheme(bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        var style = new TextStyle(FontSize: 20, FontStyle: FontStyle.Italic);
        PopupMenuThemeData menuTheme = useMaterial3
            ? new PopupMenuThemeData(LabelTextStyle: WidgetStateProperty<TextStyle?>.All(style))
            : new PopupMenuThemeData(TextStyle: style);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3, popupMenuTheme: menuTheme),
            home: new Scaffold(body: new PopupMenuButton<string>(
                child: new Text("button"),
                itemBuilder: _ =>
                [
                    new PopupMenuItem<string>(child: new ListTile(title: new Text("Item 0"))),
                    new CheckedPopupMenuItem<string>(child: new Text("Item 1")),
                ]))));
        tester.Tap(Find.Text("button"));
        tester.PumpAndSettle();
        foreach (string label in new[] { "Item 0", "Item 1" })
        {
            Assert.Equal(EdgeInsets.Zero, tester.Widget<SafeArea>(
                Find.Ancestor(of: Find.Text(label), matching: Find.ByType<SafeArea>())).Minimum);
        }

        Assert.Equal(20, LabelStyle(tester, "Item 0").FontSize);
        Assert.Equal(FontStyle.Italic, LabelStyle(tester, "Item 0").FontStyle);
    }

    // Flutter: 'Override Popup Menu animation using AnimationStyle'
    [Fact]
    public void AnimationStyleOverridesTheMenuAnimation()
    {
        using var tester = new FrameworkDartTester();
        Widget App(AnimationStyle? style = null) => new MaterialApp(home: new Material.Material(child: new Center(
            child: new PopupMenuButton<int>(
                popUpAnimationStyle: style,
                itemBuilder: _ => [Item(1, "One"), Item(2, "Two"), Item(3, "Three")]))));
        void ExpectSize(double width, double height)
        {
            Size size = tester.GetSize(Find.ByType<Material.Material>().Last);
            Assert.InRange(size.Width, width - 0.1, width + 0.1);
            Assert.InRange(size.Height, height - 0.1, height + 0.1);
        }

        void Open()
        {
            tester.Tap(Find.ByType<PopupMenuButton<int>>());
            tester.Pump();
        }

        void Close()
        {
            tester.TapAt(OutsideTheMenu);
            tester.PumpAndSettle();
        }

        // Test default animation.
        tester.PumpWidget(App());
        Open();
        tester.Pump(Ms(100));
        ExpectSize(112, 80);
        tester.Pump(Ms(100));
        ExpectSize(112, 160);
        Close();

        // Override the animation duration.
        tester.PumpWidget(App(new AnimationStyle(Duration: TimeSpan.Zero)));
        Open();
        tester.Pump(Ms(1));
        ExpectSize(112, 160);
        Close();

        // Override the animation curve.
        tester.PumpWidget(App(new AnimationStyle(Curve: Easing.EmphasizedAccelerate)));
        Open();
        tester.Pump(Ms(100));
        ExpectSize(32.4, 15.4);
        tester.Pump(Ms(100));
        ExpectSize(112, 72.2);
        tester.PumpAndSettle();
        ExpectSize(112, 160);
    }

    // Flutter: 'PopupMenuButton scrolls initial value/selected value to visible' and
    // 'PopupMenuButton properly positions a constrained-size popup'
    [Fact]
    public void ScrollsTheInitialValueToVisibleInAConstrainedMenu()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScaffoldBody(new Padding(EdgeInsets.All(50), child: new Align(
            alignment: Alignment.BottomCenter,
            child: new PopupMenuButton<int>(
                itemBuilder: _ => [.. Enumerable.Range(0, 50).Select(index => Item(index, $"item #{index}"))],
                constraints: new BoxConstraints(MaxHeight: 200),
                popUpAnimationStyle: AnimationStyle.NoAnimation,
                initialValue: 49,
                child: new Text("click here"))))));
        tester.Tap(Find.Text("click here"));
        tester.Pump();
        tester.Pump();
        Rect viewport = tester.GetRect(Find.ByType<SingleChildScrollView>());
        Assert.True(viewport.Bottom <= 600);
        Assert.True(viewport.Overlaps(tester.GetRect(Find.ByType<PopupMenuButton<int>>())));
        Rect item = tester.GetRect(Find.Text("item #49"));
        Assert.True(item.Top >= viewport.Top && item.Bottom <= viewport.Bottom);
    }

    // Flutter: 'PopupMenuButton honors style' and 'PopupMenuButton respects materialTapTargetSize'
    [Theory]
    [InlineData(MaterialTapTargetSize.Padded, 48)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, 10)]
    public void HonorsStyle(MaterialTapTargetSize tapTargetSize, double expected)
    {
        using var tester = new FrameworkDartTester();
        var style = new ButtonStyle(
            TapTargetSize: tapTargetSize,
            IconColor: WidgetStateProperty<Color?>.All(Colors.Red));
        tester.PumpWidget(ScaffoldBody(new Column(children:
        [
            new PopupMenuButton<string>(
                style: style,
                itemBuilder: _ => [Item("value", "Item 0")],
                child: new SizedBox(height: 10, width: 10)),
            new PopupMenuButton<int>(style: style, itemBuilder: _ => [Item(1, "One")]),
        ])));
        Assert.Equal(
            new Size(expected, expected),
            tester.GetSize(Find.Descendant(
                of: Find.ByType<PopupMenuButton<string>>(),
                matching: Find.ByType<InkWell>())));
        RichText icon = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<PopupMenuButton<int>>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(Colors.Red, ((TextSpan)icon.Text).Style!.Color);
    }

    // Flutter: 'If requestFocus is false, the original focus should be preserved upon menu appearance.'
    [Fact]
    public void RequestFocusFalsePreservesTheOriginalFocus()
    {
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        tester.PumpWidget(ScaffoldBody(new Column(children:
        [
            new TextField(focusNode: focusNode, autofocus: true),
            new PopupMenuButton<int>(
                requestFocus: false,
                itemBuilder: _ => [Item(1, "One")],
                child: new Text("click here")),
        ])));
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        tester.Tap(Find.Text("click here"));
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        tester.PumpWidget(new SizedBox());
        focusNode.Dispose();
    }

    // Flutter: 'PopupMenuButton updates position on orientation change'
    [Fact]
    public void UpdatesPositionOnOrientationChange()
    {
        using var tester = new FrameworkDartTester();
        tester.SetSurfaceSize(new Size(400, 800));
        tester.PumpWidget(ScaffoldBody(new Center(
            child: new PopupMenuButton<int>(itemBuilder: _ => [Item(1, "Option 1")]))));
        tester.Tap(Find.ByType<PopupMenuButton<int>>());
        tester.PumpAndSettle();
        Rect initialButton = tester.GetRect(Find.ByType<PopupMenuButton<int>>());
        Rect initialMenu = tester.GetRect(Find.Text("Option 1"));

        tester.SetSurfaceSize(new Size(1024, 768));
        tester.PumpAndSettle();
        Rect button = tester.GetRect(Find.ByType<PopupMenuButton<int>>());
        Rect menu = tester.GetRect(Find.Text("Option 1"));
        Assert.NotEqual(initialButton, button);
        Assert.Equal(initialMenu.TopLeft - initialButton.TopLeft, menu.TopLeft - button.TopLeft);
        tester.SetSurfaceSize(null);
    }

    // Flutter: 'PopupMenuButton should not crash when being hidden immediately'
    [Fact]
    public void DoesNotCrashWhenHiddenImmediately()
    {
        using var tester = new FrameworkDartTester();
        bool showButton = true;
        Widget App() => new MaterialApp(home: new Scaffold(appBar: new AppBar(actions: showButton
            ?
            [
                new PopupMenuButton<string>(
                    itemBuilder: _ => [Item("add", "Add"), Item("hide", "Hide")],
                    onSelected: value => showButton = value != "hide"),
            ]
            : [])));
        tester.PumpWidget(App());
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Hide"));
        tester.PumpWidget(App());
        Assert.False(showButton);
        Assert.Null(tester.TakeException());
    }

    // Flutter: 'PopupMenu updates when PopupMenuTheme in Theme changes' and 'Popup menu clip behavior'
    [Fact]
    public void UpdatesWhenTheThemeChanges()
    {
        using var tester = new FrameworkDartTester();
        Widget App(PopupMenuThemeData theme) => new MaterialApp(
            theme: new ThemeData(popupMenuTheme: theme),
            home: new Scaffold(appBar: new AppBar(actions:
            [
                new PopupMenuButton<string>(clipBehavior: Clip.HardEdge, itemBuilder: _ => [Item("0", "Item 0")]),
            ])));
        void Check(PopupMenuThemeData theme)
        {
            Material.Material material = tester.Widget<Material.Material>(Find.ByType<Material.Material>().Last);
            Assert.Equal(theme.Elevation, material.Elevation);
            Assert.Equal(theme.Color, material.Color);
            Assert.Equal(theme.ShadowColor, material.ShadowColor);
            Assert.Equal(theme.SurfaceTintColor, material.SurfaceTintColor);
            Assert.Equal(theme.Shape, material.Shape);
            Assert.Equal(Clip.HardEdge, material.ClipBehavior);
            Assert.Equal(
                theme.MenuPadding,
                tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>()).Padding);
        }

        PopupMenuThemeData Data(double value, Color color, Color shadow) => new(
            Elevation: value,
            Color: color,
            ShadowColor: shadow,
            SurfaceTintColor: shadow,
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(value)),
            MenuPadding: EdgeInsets.All(value));

        PopupMenuThemeData first = Data(10, Colors.Red, Colors.Black);
        PopupMenuThemeData second = Data(20, Colors.Blue, Colors.White);
        tester.PumpWidget(App(first));
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();
        Check(first);
        tester.PumpWidget(App(second));
        tester.PumpAndSettle();
        Check(second);
    }

    // Flutter: '... does not crash at zero area' (all four)
    [Theory]
    [InlineData("item")]
    [InlineData("checked")]
    [InlineData("button")]
    [InlineData("divider")]
    public void DoesNotCrashAtZeroArea(string kind)
    {
        using var tester = new FrameworkDartTester();
        var key = new UniqueKey();
        Widget child = kind switch
        {
            "item" => new PopupMenuItem<string>(key: key, child: new Text("X")),
            "checked" => new CheckedPopupMenuItem<string>(key: key, child: new Text("X")),
            "button" => new PopupMenuButton<string>(key: key, itemBuilder: _ => [Item("X", "X")]),
            _ => new PopupMenuDivider(key: key),
        };
        tester.PumpWidget(ScaffoldBody(new Center(child: new SizedBox(width: 0, height: 0, child: child))));
        Assert.Equal(default, tester.GetSize(Find.ByKey(key)));
    }

    // Flutter: 'PopupMenu semantics for mismatched platforms'
    [Theory]
    [InlineData(TargetPlatform.Android, TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.IOS, TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.MacOS, TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.Windows, TargetPlatform.IOS, true)]
    public void SemanticsForMismatchedPlatforms(TargetPlatform platform, TargetPlatform themePlatform, bool labelled)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: themePlatform),
            home: new Scaffold(body: new Builder(context => new OutlinedButton(
                onPressed: () => _ = PopupMenus.ShowMenu<string>(
                    context,
                    [new PopupMenuItem<string>(child: new Text("foo"))],
                    RelativeRect.Fill),
                child: new Text("open"))))));
        tester.Tap(Find.Text("open"));
        tester.PumpAndSettle();
        Assert.Equal(labelled ? 1 : 0, Find.BySemanticsLabel("Popup menu").Evaluate().Count());
    }

    /// <summary>Dart's MenuObserver and _ClosureNavigatorObserver.</summary>
    private sealed class RouteObserver : NavigatorObserver
    {
        public int Menus { get; private set; }

        public Route? Current { get; private set; }

        public override void DidPush(Route route, Route? previousRoute)
        {
            Current = route;
            if (route.GetType().Name.StartsWith("PopupMenuRoute", StringComparison.Ordinal))
            {
                Menus++;
            }
        }

        public override void DidPop(Route route, Route? previousRoute) => Current = previousRoute;
    }
}
